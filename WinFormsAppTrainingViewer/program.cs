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

            // Создаем коллекцию сервисов
            var services = new ServiceCollection();

            // Регистрируем контекст базы данных и сервис
            services.AddDbContext<WorkoutContext>();
            services.AddTransient<WorkoutService>();

            // Регистрируем вашу главную форму (MainForm)
            services.AddTransient<MainForm>();

            using var serviceProvider = services.BuildServiceProvider();

            // Запускаем форму через DI
            var form = serviceProvider.GetRequiredService<MainForm>();

            Application.Run(form);
        }
    }
}