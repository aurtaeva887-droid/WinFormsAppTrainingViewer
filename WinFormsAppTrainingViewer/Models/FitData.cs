using System.Collections.Generic;
using Dynastream.Fit; // Пространство имен из пакета Garmin.FIT.Sdk

namespace WinFormsAppTrainingViewer.Models
{
    public class FitData
    {
        public List<RecordMesg> Records { get; } = new();
        public List<SessionMesg> Sessions { get; } = new();
        public List<LapMesg> Laps { get; } = new();

        // События, которые вызываются при чтении FIT-файла
        public void OnRecordMesg(object sender, MesgEventArgs e)
        {
            Records.Add((RecordMesg)e.mesg);
        }

        public void OnSessionMesg(object sender, MesgEventArgs e)
        {
            Sessions.Add((SessionMesg)e.mesg);
        }

        public void OnLapMesg(object sender, MesgEventArgs e)
        {
            Laps.Add((LapMesg)e.mesg);
        }
    }
}