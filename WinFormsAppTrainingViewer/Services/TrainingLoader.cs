using System;
using System.IO;
using System.Text.Json;
using WinFormsAppTrainingViewer.Models;

namespace WinFormsAppTrainingViewer.Services
{
    public static class TrainingLoader
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true, // Игнорируем регистр букв в JSON
            AllowTrailingCommas = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        };

        public static TrainingDocument Load(string path)
        {
            try
            {
                // Читаем весь текст файла (лекция 06)
                string json = File.ReadAllText(path);

                // Десериализуем (преобразуем JSON в объекты C#)
                var doc = JsonSerializer.Deserialize<TrainingDocument>(json, Options);

                // Проверка, что структура файла соответствует ожиданиям
                if (doc?.DeviceLog is null)
                    throw new InvalidDataException("В файле отсутствует раздел DeviceLog.");

                return doc;
            }
            catch (FileNotFoundException)
            {
                throw new IOException("Файл не найден.");
            }
            catch (UnauthorizedAccessException)
            {
                throw new IOException("Нет доступа к файлу.");
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("Некорректный JSON: " + ex.Message, ex);
            }
        }
    }
}