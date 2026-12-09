using System;
using System.IO;

namespace WinFormsAppTrainingViewer.Models
{
    public class WorkoutReaderFactory
    {
        public IWorkoutReader Create(string fileName)
        {
            return Path.GetExtension(fileName).ToLower() switch
            {
                ".json" => new JsonReader(),
                ".fit" => new FitReader(),
                _ => throw new NotSupportedException("Формат файла не поддерживается.")
            };
        }
    }
}