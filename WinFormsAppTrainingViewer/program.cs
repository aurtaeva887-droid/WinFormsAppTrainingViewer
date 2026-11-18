using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WinFormsAppTrainingViewer.Data;
using WinFormsAppTrainingViewer.Services;
using System;
using System.Windows.Forms;

namespace WinFormsAppTrainingViewer
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();

            services.AddDbContext<WorkoutContext>(options =>
                options.UseSqlite("Data Source=workouts.db"));

            services.AddTransient<WorkoutService>();
            services.AddTransient<MainForm>();

            using var serviceProvider = services.BuildServiceProvider();

            // --- ДОБАВЛЯЕМ ЭТИ 5 СТРОК ---
            using (var scope = serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<WorkoutContext>();
                db.Database.EnsureCreated(); // Принудительно создает таблицы, если их нет!
            }
            // ------------------------------

            var form = serviceProvider.GetRequiredService<MainForm>();
            Application.Run(form);
        }
    }
}