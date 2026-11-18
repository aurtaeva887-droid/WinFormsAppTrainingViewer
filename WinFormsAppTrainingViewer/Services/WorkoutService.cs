using System.Collections.Generic;
using System.Linq;
using WinFormsAppTrainingViewer.Data;

namespace WinFormsAppTrainingViewer.Services
{
    public class WorkoutService
    {
        private readonly WorkoutContext _context;

        public WorkoutService(WorkoutContext context)
        {
            _context = context;
        }

        public List<Workout> GetAll()
        {
            return _context.Workouts.ToList();
        }

        public void Add(Workout workout)
        {
            _context.Workouts.Add(workout);
            _context.SaveChanges();
        }
    }
}