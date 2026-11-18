using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using WinFormsAppTrainingViewer.Models;

namespace WinFormsAppTrainingViewer.Services
{
    // Класс для одной точки на графике/в таблице
    public class SpeedPoint
    {
        public DateTimeOffset Time { get; set; }
        public double Speed { get; set; }

        // Свойство для красивого вывода времени в таблицу
        public string TimeText => Time.ToString("HH:mm:ss");
    }

    // Класс для хранения результатов анализа
    public class SpeedAnalysisResult
    {
        public List<SpeedPoint> Points { get; set; } = new();
        public double AverageSpeed { get; set; }
        public double MaxSpeed { get; set; }
        public double MinSpeed { get; set; }
        public int Count => Points.Count;
    }

    public static class SpeedAnalyzer
    {
        public static SpeedAnalysisResult Analyze(DeviceLog log)
        {
            var result = new SpeedAnalysisResult();

            // Если данных нет, возвращаем пустой результат
            if (log?.Samples is null) return result;

            foreach (var s in log.Samples)
            {
                // Пропускаем записи, где нет скорости или времени
                if (s.Speed is null || string.IsNullOrWhiteSpace(s.TimeISO8601))
                    continue;

                // Пытаемся распарсить время (если строка битая - пропускаем)
                if (!DateTimeOffset.TryParse(s.TimeISO8601, CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out var time))
                    continue;

                result.Points.Add(new SpeedPoint { Time = time, Speed = s.Speed.Value });
            }

            // Считаем статистику, если есть хотя бы одна точка
            if (result.Points.Count > 0)
            {
                var speeds = result.Points.Select(p => p.Speed);
                result.AverageSpeed = speeds.Average();
                result.MaxSpeed = speeds.Max();
                result.MinSpeed = speeds.Min();
            }

            return result;
        }
    }
}