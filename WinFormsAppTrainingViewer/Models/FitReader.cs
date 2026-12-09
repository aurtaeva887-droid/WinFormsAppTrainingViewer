using System;
using System.IO;
using System.Linq;
using Dynastream.Fit;
using DateTime = System.DateTime; 

namespace WinFormsAppTrainingViewer.Models
{
    public class FitReader : IWorkoutReader
    {
        public WorkoutData Read(string fileName)
        {
            var fitData = ReadFitData(fileName);

            // Берем первую сессию (общая информация о тренировке)
            var session = fitData.Sessions.FirstOrDefault();
            if (session == null)
                throw new Exception("В FIT-файле отсутствует информация о тренировке.");

            // Создаем тренировку
            var workout = new Workout
            {
                FileName = Path.GetFileName(fileName),
                Time = session.GetStartTime()?.GetDateTime() ?? DateTime.MinValue,
                Distance = (int)(session.GetTotalDistance() ?? 0) / 1000.0, // В км
                RawJson = "" // FIT-файл мы не сохраняем в JSON
            };

            // Создаем интервалы из кругов (Laps)
            var intervals = fitData.Laps
                .Select(lap => new WorkoutInterval
                {
                    DateTime = lap.GetTimestamp()?.GetDateTime()
                        .ToString("dd.MM.yyyy HH:mm:ss") ?? "",
                    Distance = (int)(lap.GetTotalDistance() ?? 0),
                    Duration = Math.Round(lap.GetTotalElapsedTime() ?? 0, 1)
                })
                .ToList();

            return new WorkoutData
            {
                Workout = workout,
                Intervals = intervals
            };
        }

        // Метод для физического чтения бинарного FIT-файла
        private FitData ReadFitData(string fileName)
        {
            var data = new FitData();
            var decode = new Decode();
            var broadcaster = new MesgBroadcaster();

            decode.MesgEvent += broadcaster.OnMesg;
            decode.MesgDefinitionEvent += broadcaster.OnMesgDefinition;

            broadcaster.RecordMesgEvent += data.OnRecordMesg;
            broadcaster.SessionMesgEvent += data.OnSessionMesg;
            broadcaster.LapMesgEvent += data.OnLapMesg;

            using var stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            decode.Read(stream);

            return data;
        }
    }
}