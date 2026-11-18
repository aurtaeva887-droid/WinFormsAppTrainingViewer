using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

namespace WinFormsAppTrainingViewer.Data
{
    public class WorkoutContext : DbContext
    {
        // Таблица тренировок в базе данных
        public DbSet<Workout> Workouts { get; set; }

        // Конструктор по умолчанию (нужен для работы с DI)
        public WorkoutContext()
        {
        }

        // Конструктор с опциями (нужен для правильной работы с Dependency Injection)
        public WorkoutContext(DbContextOptions<WorkoutContext> options) : base(options)
        {
        }

        // Настройка подключения к базе данных SQLite
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Если опции еще не заданы (например, при создании базы через консоль), задаем их вручную
            if (!optionsBuilder.IsConfigured)
            {
                // Получаем путь к папке, где лежит скомпилированная программа (bin\Debug\net8.0-windows)
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                // Поднимаемся вверх по папкам на 3 уровня, чтобы попасть в корень проекта (где лежат .cs файлы)
                // Внимание: если вы используете .NET 6/7/8, путь может отличаться. 
                // Если база не находит проект, попробуйте изменить количество @"..\"
                string projectDir = Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\"));

                // Формируем полный путь к файлу базы данных
                string dbPath = Path.Combine(projectDir, "workouts.db");

                // Подключаем SQLite
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }
    }
}