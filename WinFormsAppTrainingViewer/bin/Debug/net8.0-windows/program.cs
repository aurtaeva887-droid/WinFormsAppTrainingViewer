using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using WinFormsAppTrainingViewer.Data;
using WinFormsAppTrainingViewer.Services;

namespace WinFormsAppTrainingViewer
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            var services = new ServiceCollection();

            // Просто регистрируем контекст. 
            // Настройки подключения возьмутся из WorkoutContext.OnConfiguring
            services.AddDbContext<WorkoutContext>();

            // Регистрация обобщенного сервиса
            services.AddTransient(typeof(Service<>));
            services.AddTransient<MainForm>();

            using var serviceProvider = services.BuildServiceProvider();
            var form = serviceProvider.GetRequiredService<MainForm>();
            Application.Run(form);
        }
    }
}