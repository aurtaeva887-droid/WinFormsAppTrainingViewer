using System;
using System.Collections.Generic;
using WinFormsAppTrainingViewer.Models.Attributes; // Для атрибутов ПР №4

namespace WinFormsAppTrainingViewer.Models
{
    
    // 1. КЛАССЫ ДЛЯ ЧТЕНИЯ JSON (ПР №1)
   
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
        public double Distance { get; set; }
        public double? Energy { get; set; }
        public int? StepCount { get; set; }
        public double? Ascent { get; set; }
        public double? Descent { get; set; }
    }

    public class Sample
    {
        public string? TimeISO8601 { get; set; }
        public double? Speed { get; set; }
        public double? Cadence { get; set; }
        public double? Altitude { get; set; }
        public double? GPSAltitude { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public double? Distance { get; set; }
        public double? HR { get; set; }
        public double? Temperature { get; set; }
        public double? VerticalSpeed { get; set; }
    }

   
    // 2. КЛАССЫ ДЛЯ БАЗЫ ДАННЫХ (ПР №2, №3, №4)
 
    public class Workout
    {
        [ColumnTitle("Id")]
        [ColumnVisible(false)]
        public int Id { get; set; }

        [ColumnTitle("Имя файла")]
        [ColumnVisible(true)]
        [ColumnWidth(200)]
        public string FileName { get; set; } = string.Empty;

        [ColumnTitle("Дата и время тренировки")]
        [ColumnVisible(true)]
        [ColumnWidth(150)]
        public DateTime Time { get; set; }

        [ColumnTitle("Общая дистанция")]
        [ColumnVisible(true)]
        [ColumnWidth(120)]
        public double Distance { get; set; }

        // Служебные поля, которые не нужно показывать в таблице
        [ColumnVisible(false)]
        public double AverageSpeed { get; set; }

        [ColumnVisible(false)]
        public double MaxSpeed { get; set; }

        [ColumnVisible(false)]
        public string RawJson { get; set; } = string.Empty;
    }

    public class WorkoutInterval
    {
        [ColumnTitle("Id")]
        [ColumnVisible(false)]
        public int Id { get; set; }

        [ColumnVisible(false)]
        public int WorkoutId { get; set; }

        [ColumnTitle("Дата и время")]
        [ColumnVisible(true)]
        [ColumnWidth(150)]
        public string DateTime { get; set; } = string.Empty;

        [ColumnTitle("Дистанция (м)")]
        [ColumnVisible(true)]
        [ColumnWidth(100)]
        public double Distance { get; set; }

        [ColumnTitle("Длительность (сек)")]
        [ColumnVisible(true)]
        [ColumnWidth(120)]
        public double Duration { get; set; }
    }
}