using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsAppTrainingViewer.Models
{
    public interface IWorkoutReader
    {
        WorkoutData Read(string fileName);
    }
}