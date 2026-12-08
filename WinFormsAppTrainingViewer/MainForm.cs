using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Windows.Forms;
using WinFormsAppTrainingViewer.Models;
using WinFormsAppTrainingViewer.Models.Attributes;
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

            // 1. НАСТРОЙКА ТАБЛИЦ ЧЕРЕЗ РЕФЛЕКСИЮ (ПР №4)
            ConfigureGrid<Workout>(dgvWorkouts);
            ConfigureGrid<WorkoutInterval>(dgvSpeedDetails);

            // 2. Подписка на события
            btnLoadJson.Click += BtnLoadJson_Click;
            dgvWorkouts.SelectionChanged += DgvWorkouts_SelectionChanged;

            // 3. Загрузка данных при старте
            LoadDataToGrid();
        }

        // МЕТОД РЕФЛЕКСИИ ДЛЯ НАСТРОЙКИ ТАБЛИЦ (ПР №4) 
        private void ConfigureGrid<T>(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();

            // ОТКЛЮЧАЕМ АВТО-РАСТЯГИВАНИЕ, чтобы работали значения из ColumnWidth!
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            Type type = typeof(T);
            PropertyInfo[] properties = type.GetProperties();

            foreach (PropertyInfo property in properties)
            {
                // Читаем атрибуты свойства через рефлексию
                var title = property.GetCustomAttribute<ColumnTitleAttribute>();
                var width = property.GetCustomAttribute<ColumnWidthAttribute>();
                var visible = property.GetCustomAttribute<ColumnVisibleAttribute>();

                // Если у свойства нет заголовка и нет указания видимости — скрываем его по умолчанию
                if (title == null && visible == null) continue;

                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();

                // Привязка к свойству модели
                column.DataPropertyName = property.Name;

                // Заголовок
                column.HeaderText = title?.Value ?? property.Name;

                // Ширина (если задана)
                if (width != null)
                {
                    column.Width = width.Value;
                    // Явно отключаем авто-режим для этой колонки
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                }

                // Видимость
                column.Visible = visible?.Value ?? true;

                grid.Columns.Add(column);
            }
        }

        //ЗАГРУЗКА СПИСКА ТРЕНИРОВОК ИЗ БД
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

        // ЗАГРУЗКА JSON И СОХРАНЕНИЕ В БД 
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
                    Distance = header.Distance / 1000.0, // В км
                    Time = header.DateTime?.DateTime ?? DateTime.Now,
                    AverageSpeed = avgSpeed,
                    MaxSpeed = maxSpeed,
                    RawJson = content
                };
                _workoutService.Add(workout); // База присвоит workout.Id

                // 2. СОХРАНЯЕМ ИНТЕРВАЛЫ (с расчетом длительности и без нулей)
                if (data.DeviceLog.Samples != null && data.DeviceLog.Samples.Any())
                {
                    // Берем только те точки, где есть реальная дистанция (больше нуля)
                    var validSamples = data.DeviceLog.Samples
                        .Where(s => s.Distance.HasValue && s.Distance > 0 && !string.IsNullOrEmpty(s.TimeISO8601))
                        .ToList();

                    var intervals = new List<WorkoutInterval>();

                    for (int i = 1; i < validSamples.Count; i++)
                    {
                        var prev = validSamples[i - 1];
                        var curr = validSamples[i];

                        double stepDistance = (curr.Distance ?? 0) - (prev.Distance ?? 0);

                        // Если дистанция не изменилась, пропускаем (это уберет нули)
                        if (stepDistance <= 0) continue;

                        double durationSec = 0;

                        // Вычисляем время
                        if (curr.Speed > 0)
                            durationSec = stepDistance / curr.Speed.Value;
                        else if (DateTimeOffset.TryParse(prev.TimeISO8601, out var prevTime) &&
                                 DateTimeOffset.TryParse(curr.TimeISO8601, out var currTime))
                            durationSec = (currTime - prevTime).TotalSeconds;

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

        //  КЛИК ПО ТРЕНИРОВКЕ И ФИЛЬТРАЦИЯ PREDICATE<T> (ПР №3) 
        private void DgvWorkouts_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvWorkouts.CurrentRow?.DataBoundItem is not Workout selectedWorkout) return;

            // Вывод в правую верхнюю панель
            lblDetails.Text = $"Имя файла: {selectedWorkout.FileName}\n" +
                              $"Дистанция: {selectedWorkout.Distance:F2} км\n" +
                              $"Ср. скорость: {selectedWorkout.AverageSpeed:F2} м/с\n" +
                              $"Макс. скорость: {selectedWorkout.MaxSpeed:F2} м/с\n" +
                              $"Время: {selectedWorkout.Time:dd.MM.yyyy HH:mm:ss}";

            // ИСПОЛЬЗУЕМ ФИЛЬТРАЦИЮ PREDICATE<T> (ПР №3)
            var filteredIntervals = _intervalService.Get(x => x.WorkoutId == selectedWorkout.Id);

            if (filteredIntervals.Any())
            {
                dgvSpeedDetails.DataSource = filteredIntervals;
            }
            else
            {
                dgvSpeedDetails.DataSource = null;
            }
        }
    }
}