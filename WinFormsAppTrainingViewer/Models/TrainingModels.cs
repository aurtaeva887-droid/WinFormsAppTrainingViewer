using System;
using System.Collections.Generic;

namespace WinFormsAppTrainingViewer.Models
{
    
    // КЛАССЫ ДЛЯ ЧТЕНИЯ JSON (ПР №1)
    
    public class TrainingDocument
    {
        public DeviceLog? DeviceLog { get; set; }
    }

    public class DeviceLog
    {
        public Header? Header { get; set; }
        public List<Sample>? Samples { get; set; }
    }

    public class Header
    {
        public string? Activity { get; set; }
        public int ActivityType { get; set; }
        public DateTimeOffset? DateTime { get; set; }
        public double Duration { get; set; }
        public double Distance { get; set; } // В метрах
        public double? Energy { get; set; }
        public int? StepCount { get; set; }
        public double? Ascent { get; set; }
        public double? Descent { get; set; }
    }

    public class Sample
    {
        public string? TimeISO8601 { get; set; }
        public double? Speed { get; set; } // В м/с
        public double? Cadence { get; set; }
        public double? Altitude { get; set; }
        public double? GPSAltitude { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public double? Distance { get; set; } // В метрах
        public double? HR { get; set; }
        public double? Temperature { get; set; }
        public double? VerticalSpeed { get; set; }
    }

    
    // КЛАССЫ ДЛЯ БАЗЫ ДАННЫХ (ПР №2 и ПР №3)
    
    public class Workout
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public double Distance { get; set; }
        public DateTime Time { get; set; }
        public double AverageSpeed { get; set; }
        public double MaxSpeed { get; set; }
        public string RawJson { get; set; } = string.Empty; // Храним JSON для вывода деталей
    }

    public class WorkoutInterval
    {
        public int Id { get; set; }
        public int WorkoutId { get; set; }
        public double Duration { get; set; }
        public double Distance { get; set; }
        public string DateTime { get; set; } = string.Empty;
    }
}