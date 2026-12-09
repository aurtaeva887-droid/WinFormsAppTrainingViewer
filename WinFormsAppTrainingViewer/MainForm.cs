using System;
using System.Reflection;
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
        private readonly WorkoutReaderFactory _readerFactory; // Фабрика для ПР №5

        public MainForm(Service<Workout> workoutService, Service<WorkoutInterval> intervalService)
        {
            InitializeComponent();
            _workoutService = workoutService;
            _intervalService = intervalService;
            _readerFactory = new WorkoutReaderFactory(); // Создаем фабрику

            // Настройка таблиц через рефлексию (ПР №4)
            ConfigureGrid<Workout>(dgvWorkouts);
            ConfigureGrid<WorkoutInterval>(dgvSpeedDetails);

            btnLoadJson.Click += BtnLoadJson_Click;
            dgvWorkouts.SelectionChanged += DgvWorkouts_SelectionChanged;

            LoadDataToGrid();
        }

        //МЕТОД РЕФЛЕКСИИ (ПР №4)
        private void ConfigureGrid<T>(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            Type type = typeof(T);
            PropertyInfo[] properties = type.GetProperties();

            foreach (PropertyInfo property in properties)
            {
                var title = property.GetCustomAttribute<ColumnTitleAttribute>();
                var width = property.GetCustomAttribute<ColumnWidthAttribute>();
                var visible = property.GetCustomAttribute<ColumnVisibleAttribute>();

                if (title == null && visible == null) continue;

                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                column.DataPropertyName = property.Name;
                column.HeaderText = title?.Value ?? property.Name;

                if (width != null)
                {
                    column.Width = width.Value;
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                }

                column.Visible = visible?.Value ?? true;
                grid.Columns.Add(column);
            }
        }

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

        // ОБНОВЛЕННЫЙ МЕТОД ЗАГРУЗКИ ФАЙЛА (ПР №5) 
        private void BtnLoadJson_Click(object? sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog();
            // Обновленный фильтр для поддержки и JSON, и FIT
            openFileDialog.Filter = "Файлы тренировок (*.json;*.fit)|*.json;*.fit|JSON files (*.json)|*.json|FIT files (*.fit)|*.fit|Все файлы (*.*)|*.*";

            if (openFileDialog.ShowDialog() != DialogResult.OK) return;

            string fileName = openFileDialog.FileName;

            try
            {
                // 1. ПОЛУЧАЕМ ДАННЫЕ ЧЕРЕЗ ФАБРИКУ
                var workoutData = _readerFactory.Create(fileName).Read(fileName);

                // 2. СОХРАНЯЕМ ТРЕНИРОВКУ В БД
                // Метод Add должен возвращать добавленный объект с ID (измените Service, если он ничего не возвращает)
                var workout = _workoutService.Add(workoutData.Workout);

                // 3. СОХРАНЯЕМ ИНТЕРВАЛЫ С ПРИВЯЗКОЙ К ID
                foreach (var interval in workoutData.Intervals)
                {
                    interval.WorkoutId = workout.Id;
                    _intervalService.Add(interval);
                }

                // 4. ОБНОВЛЯЕМ ТАБЛИЦУ
                LoadDataToGrid();
                MessageBox.Show("Данные успешно загружены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при чтении файла: {ex.Message}");
            }
        }

        private void DgvWorkouts_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvWorkouts.CurrentRow?.DataBoundItem is not Workout selectedWorkout) return;

            lblDetails.Text = $"Имя файла: {selectedWorkout.FileName}\n" +
                              $"Дистанция: {selectedWorkout.Distance:F2} км\n" +
                              $"Ср. скорость: {selectedWorkout.AverageSpeed:F2} м/с\n" +
                              $"Макс. скорость: {selectedWorkout.MaxSpeed:F2} м/с\n" +
                              $"Время: {selectedWorkout.Time:dd.MM.yyyy HH:mm:ss}";

            var filteredIntervals = _intervalService.Get(x => x.WorkoutId == selectedWorkout.Id);
            dgvSpeedDetails.DataSource = filteredIntervals.Any() ? filteredIntervals : null;
        }
    }
}