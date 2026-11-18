using System;
using System.Collections.Generic;

namespace WinFormsAppTrainingViewer.Models
{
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
        public double Duration { get; set; }      // секунды
        public double Distance { get; set; }      // метры
        public double? Energy { get; set; }
        public int? StepCount { get; set; }
        public double? Ascent { get; set; }
        public double? Descent { get; set; }
    }

    public class Sample
    {
        public string? TimeISO8601 { get; set; }
        public double? Speed { get; set; }        // м/с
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
}