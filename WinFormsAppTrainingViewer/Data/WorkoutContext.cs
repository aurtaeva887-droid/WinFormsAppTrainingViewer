using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using WinFormsAppTrainingViewer.Models;

namespace WinFormsAppTrainingViewer.Data
{
    public class WorkoutContext : DbContext
    {
        public DbSet<Workout> Workouts { get; set; }
        public DbSet<WorkoutInterval> WorkoutIntervals { get; set; }

        public WorkoutContext() { }
        public WorkoutContext(DbContextOptions<WorkoutContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Получаем папку bin\Debug\net8.0-windows
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                // Поднимаемся на 3 уровня вверх (в корень проекта)
                string projectDir = Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\"));

                // Формируем полный путь к базе в корне проекта
                string dbPath = Path.Combine(projectDir, "workouts.db");

                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }
    }
}