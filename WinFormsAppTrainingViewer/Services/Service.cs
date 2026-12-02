using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WinFormsAppTrainingViewer.Data;

namespace WinFormsAppTrainingViewer.Services
{
    public class Service<T> where T : class
    {
        private readonly WorkoutContext _context;

        public Service(WorkoutContext context)
        {
            _context = context;
        }

        public List<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }

        public T? GetById(int id)
        {
            return _context.Set<T>().Find(id);
        }

        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
            _context.SaveChanges();
        }

        // Метод фильтрации для ПР №3
        public List<T> Get(Predicate<T> predicate)
        {
            return _context.Set<T>().ToList().FindAll(predicate);
        }
    }
}