using System;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace WinFormsAppTrainingViewer.Models
{
    public class JsonReader : IWorkoutReader
    {
        public WorkoutData Read(string fileName)
        {
            var content = File.ReadAllText(fileName);
            var data = JsonSerializer.Deserialize<TrainingDocument>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (data == null || data.DeviceLog == null || data.DeviceLog.Header == null)
                throw new Exception("Пустой файл или неверная структура JSON.");

            var header = data.DeviceLog.Header;
            var samplesWithSpeed = data.DeviceLog.Samples?.Where(s => s.Speed.HasValue).ToList();

            double avgSpeed = samplesWithSpeed != null && samplesWithSpeed.Any() ? samplesWithSpeed.Average(s => s.Speed.Value) : 0;
            double maxSpeed = samplesWithSpeed != null && samplesWithSpeed.Any() ? samplesWithSpeed.Max(s => s.Speed.Value) : 0;

            // Создаем тренировку
            var workout = new Workout
            {
                FileName = Path.GetFileName(fileName),
                Distance = header.Distance / 1000.0, // В км
                Time = header.DateTime?.DateTime ?? DateTime.Now,
                AverageSpeed = avgSpeed,
                MaxSpeed = maxSpeed,
                RawJson = content
            };

            // Создаем интервалы (с расчетом длительности)
            var intervals = new List<WorkoutInterval>();
            if (data.DeviceLog.Samples != null && data.DeviceLog.Samples.Any())
            {
                var validSamples = data.DeviceLog.Samples
                    .Where(s => s.Distance.HasValue && s.Distance > 0 && !string.IsNullOrEmpty(s.TimeISO8601))
                    .ToList();

                for (int i = 1; i < validSamples.Count; i++)
                {
                    var prev = validSamples[i - 1];
                    var curr = validSamples[i];

                    double stepDistance = (curr.Distance ?? 0) - (prev.Distance ?? 0);
                    if (stepDistance <= 0) continue;

                    double durationSec = 0;
                    if (curr.Speed > 0)
                        durationSec = stepDistance / curr.Speed.Value;
                    else if (DateTimeOffset.TryParse(prev.TimeISO8601, out var prevTime) &&
                             DateTimeOffset.TryParse(curr.TimeISO8601, out var currTime))
                        durationSec = (currTime - prevTime).TotalSeconds;

                    intervals.Add(new WorkoutInterval
                    {
                        Distance = Math.Round(stepDistance, 1),
                        Duration = Math.Round(durationSec, 1),
                        DateTime = DateTimeOffset.TryParse(curr.TimeISO8601, out var dt)
                                   ? dt.ToString("dd.MM.yyyy HH:mm:ss")
                                   : curr.TimeISO8601
                    });
                }
            }

            return new WorkoutData
            {
                Workout = workout,
                Intervals = intervals
            };
        }
    }
}