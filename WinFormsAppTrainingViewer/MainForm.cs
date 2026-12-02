using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using WinFormsAppTrainingViewer.Models;
using WinFormsAppTrainingViewer.Services;

namespace WinFormsAppTrainingViewer
{
    public partial class MainForm : Form
    {
        private readonly Service<Workout> _workoutService;
        private readonly Service<WorkoutInterval> _intervalService;

        public MainForm(Service<Workout> workoutService, Service<WorkoutInterval> intervalService)
        {
            InitializeComponent();
            _workoutService = workoutService;
            _intervalService = intervalService;

            // Настройка таблиц
            SetupGridColumns();

            // Подписка на события
            btnLoadJson.Click += BtnLoadJson_Click;
            dgvWorkouts.SelectionChanged += DgvWorkouts_SelectionChanged;

            // Загрузка данных при старте
            LoadDataToGrid();
        }

        // Настройка внешнего вида таблиц
        private void SetupGridColumns()
        {
            // Настройка верхней левой таблицы (Список тренировок)
            dgvWorkouts.AutoGenerateColumns = false;
            dgvWorkouts.Columns.Clear();
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Id", Width = 40 });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FileName", HeaderText = "FileName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Time", HeaderText = "Time", Width = 120 });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Distance", HeaderText = "Distance", Width = 80 });

            // Настройка нижней таблицы (Детали тренировки / Интервалы)
            dgvSpeedDetails.AutoGenerateColumns = true;
        }

        // Метод для загрузки списка тренировок из БД
        private void LoadDataToGrid()
        {
            try
            {
                dgvWorkouts.DataSource = _workoutService.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке БД: " + ex.Message);
            }
        }

        // Обработчик кнопки "Загрузить JSON в базу"
        private void BtnLoadJson_Click(object? sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "JSON-файлы (*.json)|*.json";
            if (openFileDialog.ShowDialog() != DialogResult.OK) return;

            string fileName = openFileDialog.FileName;

            try
            {
                string content = File.ReadAllText(fileName);
                var data = JsonSerializer.Deserialize<TrainingDocument>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (data == null || data.DeviceLog == null || data.DeviceLog.Header == null)
                {
                    MessageBox.Show("Пустой файл или неверная структура JSON!");
                    return;
                }

                var header = data.DeviceLog.Header;
                var samplesWithSpeed = data.DeviceLog.Samples?.Where(s => s.Speed.HasValue).ToList();

                double avgSpeed = samplesWithSpeed != null && samplesWithSpeed.Any() ? samplesWithSpeed.Average(s => s.Speed.Value) : 0;
                double maxSpeed = samplesWithSpeed != null && samplesWithSpeed.Any() ? samplesWithSpeed.Max(s => s.Speed.Value) : 0;

                // 1. СОХРАНЯЕМ ТРЕНИРОВКУ В БД
                var workout = new Workout
                {
                    FileName = Path.GetFileName(fileName),
                    Distance = header.Distance / 1000.0, // Переводим в км
                    Time = header.DateTime?.DateTime ?? DateTime.Now,
                    AverageSpeed = avgSpeed,
                    MaxSpeed = maxSpeed,
                    RawJson = content
                };
                _workoutService.Add(workout); // База присвоит workout.Id

                // 2. СОХРАНЯЕМ ИНТЕРВАЛЫ В БД (ПР №3)
                if (data.DeviceLog.Samples != null && data.DeviceLog.Samples.Any())
                {
                    // Берем только те точки, где есть дистанция больше нуля и есть время
                    var validSamples = data.DeviceLog.Samples
                        .Where(s => s.Distance.HasValue && s.Distance > 0 && !string.IsNullOrEmpty(s.TimeISO8601))
                        .ToList();

                    var intervals = new List<WorkoutInterval>();

                    // Идем со второй точки, чтобы вычислить разницу с предыдущей
                    for (int i = 1; i < validSamples.Count; i++)
                    {
                        var prev = validSamples[i - 1];
                        var curr = validSamples[i];

                        // Вычисляем пройденную дистанцию за этот шаг (в метрах)
                        double stepDistance = (curr.Distance ?? 0) - (prev.Distance ?? 0);

                        // Если дистанция не изменилась, пропускаем точку (чтобы не было нулевых интервалов)
                        if (stepDistance <= 0) continue;

                        // Вычисляем время в секундах
                        double durationSec = 0;

                        if (curr.Speed > 0)
                        {
                            // Время = Расстояние / Скорость
                            durationSec = stepDistance / curr.Speed.Value;
                        }
                        else if (DateTimeOffset.TryParse(prev.TimeISO8601, out var prevTime) &&
                                 DateTimeOffset.TryParse(curr.TimeISO8601, out var currTime))
                        {
                            // Если скорости нет, берем разницу времени между точками
                            durationSec = (currTime - prevTime).TotalSeconds;
                        }

                        // Добавляем в список
                        intervals.Add(new WorkoutInterval
                        {
                            WorkoutId = workout.Id,
                            Distance = Math.Round(stepDistance, 1),
                            Duration = Math.Round(durationSec, 1),
                            DateTime = DateTimeOffset.TryParse(curr.TimeISO8601, out var dt)
                                       ? dt.ToString("dd.MM.yyyy HH:mm:ss")
                                       : curr.TimeISO8601
                        });
                    }

                    // Сохраняем все вычисленные интервалы
                    foreach (var interval in intervals)
                    {
                        _intervalService.Add(interval);
                    }
                }

                LoadDataToGrid();
                MessageBox.Show("Тренировка и интервалы успешно добавлены в базу!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при чтении файла: " + ex.Message);
            }
        }

        // Обработчик выбора тренировки в таблице
        private void DgvWorkouts_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvWorkouts.CurrentRow?.DataBoundItem is not Workout selectedWorkout) return;

            // Вывод в правую верхнюю панель (Общая информация)
            lblDetails.Text = $"Имя файла: {selectedWorkout.FileName}\n" +
                              $"Дистанция: {selectedWorkout.Distance:F2} км\n" +
                              $"Ср. скорость: {selectedWorkout.AverageSpeed:F2} м/с\n" +
                              $"Макс. скорость: {selectedWorkout.MaxSpeed:F2} м/с\n" +
                              $"Время: {selectedWorkout.Time:dd.MM.yyyy HH:mm:ss}";

            // (ПР №3)
            // Находим все интервалы, принадлежащие выбранной тренировке
            var filteredIntervals = _intervalService.Get(x => x.WorkoutId == selectedWorkout.Id);

            if (filteredIntervals.Any())
            {
                // Формируем данные для таблицы
                var displayData = filteredIntervals.Select(i => new
                {
                    Дата_и_время = i.DateTime,
                    Дистанция_м = i.Distance.ToString("0"),
                    Длительность_сек = i.Duration.ToString("0.0")
                }).ToList();

                dgvSpeedDetails.DataSource = displayData;

                // Переименовываем заголовки
                if (dgvSpeedDetails.Columns.Count >= 3)
                {
                    dgvSpeedDetails.Columns[0].HeaderText = "Дата и время";
                    dgvSpeedDetails.Columns[1].HeaderText = "Дистанция (м)";
                    dgvSpeedDetails.Columns[2].HeaderText = "Длительность (сек)";
                }
            }
            else
            {
                dgvSpeedDetails.DataSource = null;
            }
        }
    }
}