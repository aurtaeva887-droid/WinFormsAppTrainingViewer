using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using WinFormsAppTrainingViewer.Data;
using WinFormsAppTrainingViewer.Services;
using WinFormsAppTrainingViewer.Models;

namespace WinFormsAppTrainingViewer
{
    public partial class MainForm : Form
    {
        private readonly WorkoutService _workoutService;

        public MainForm(WorkoutService workoutService)
        {
            InitializeComponent();
            _workoutService = workoutService;

            // Подписка на события
            btnLoadJson.Click += BtnLoadJson_Click;
            dgvWorkouts.SelectionChanged += DgvWorkouts_SelectionChanged;

            // Настройка таблиц и загрузка данных
            SetupGridColumns();
            LoadDataToGrid();
        }

        private void SetupGridColumns()
        {
            // Настройка верхней левой таблицы (База данных)
            dgvWorkouts.AutoGenerateColumns = false;
            dgvWorkouts.Columns.Clear();
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "Id", Width = 40 });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FileName", HeaderText = "FileName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Time", HeaderText = "Time", Width = 120 });
            dgvWorkouts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Distance", HeaderText = "Distance", Width = 80 });

            // Настройка нижней таблицы (Данные из JSON)
            dgvSpeedDetails.AutoGenerateColumns = true;
        }

        private void LoadDataToGrid()
        {
            try
            {
                var workouts = _workoutService.GetAll();
                dgvWorkouts.DataSource = workouts;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке БД: " + ex.Message);
            }
        }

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

                var workout = new Workout
                {
                    FileName = Path.GetFileName(fileName),
                    Distance = header.Distance / 1000.0,
                    Time = header.DateTime?.DateTime ?? DateTime.Now,
                    AverageSpeed = avgSpeed,
                    MaxSpeed = maxSpeed,
                    ActivityType = header.ActivityType,
                    RawJson = content
                };

                _workoutService.Add(workout);
                LoadDataToGrid();
                MessageBox.Show("Тренировка успешно добавлена в базу!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при чтении файла: " + ex.Message);
            }
        }

        private void DgvWorkouts_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvWorkouts.CurrentRow?.DataBoundItem is not Workout selectedWorkout) return;

            // Вывод в правую верхнюю панель (Общая информация)
            lblDetails.Text = $"Имя файла: {selectedWorkout.FileName}\n" +
                              $"Дистанция: {selectedWorkout.Distance:F0}\n" +
                              $"Время тренировки: {selectedWorkout.Time:dd.MM.yyyy HH:mm:ss}";

            if (string.IsNullOrWhiteSpace(selectedWorkout.RawJson))
            {
                dgvSpeedDetails.DataSource = null;
                return;
            }

            try
            {
                // Загружаем данные в нижнюю таблицу
                var data = JsonSerializer.Deserialize<TrainingDocument>(selectedWorkout.RawJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                var samples = data?.DeviceLog?.Samples?.Where(s => s.Speed.HasValue && !string.IsNullOrEmpty(s.TimeISO8601));

                if (samples != null)
                {
                    // Формируем таблицу (Дата и время, Дистанция, Продолжительность)
                    var detailsList = samples.Select(s => new {
                        Дата_и_время = s.TimeISO8601,
                        Дистанция = s.Distance?.ToString("0") ?? "0",
                        Продолжительность = (s.Speed.Value * 3.6).ToString("0.0")
                    }).ToList();

                    dgvSpeedDetails.DataSource = detailsList;

                    if (dgvSpeedDetails.Columns.Count >= 3)
                    {
                        dgvSpeedDetails.Columns[0].HeaderText = "Дата и время";
                        dgvSpeedDetails.Columns[1].HeaderText = "Дистанция";
                        dgvSpeedDetails.Columns[2].HeaderText = "Скорость (км/ч)";
                    }
                }
            }
            catch
            {
                dgvSpeedDetails.DataSource = null;
            }
        }
    }
}