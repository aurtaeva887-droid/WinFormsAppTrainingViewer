using System.Collections.Generic;

namespace WinFormsAppTrainingViewer.Models
{
    // Класс для хранения результата чтения: одна тренировка + список её интервалов
    public class WorkoutData
    {
        public Workout Workout { get; set; }
        public List<WorkoutInterval> Intervals { get; set; }
    }
}