using System;

namespace WinFormsAppTrainingViewer.Data
{
    public class Workout
    {
        public int Id { get; set; }
        public string FileName { get; set; } = "";
        public double Distance { get; set; }
        public DateTime Time { get; set; }
        public double AverageSpeed { get; set; }
        public double MaxSpeed { get; set; }
        public int ActivityType { get; set; }

        // ВОТ ЭТА СТРОКА ДОЛЖНА БЫТЬ ОБЯЗАТЕЛЬНО:
        public string RawJson { get; set; } = "";
    }
}