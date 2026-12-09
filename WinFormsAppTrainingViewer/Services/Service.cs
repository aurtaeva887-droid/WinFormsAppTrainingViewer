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

        // 1. Получить всё
        public List<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }

        // 2. Получить по ID
        public T? GetById(int id)
        {
            return _context.Set<T>().Find(id);
        }

        // 3. Добавить (возвращает объект с присвоенным Id)
        public T Add(T entity)
        {
            _context.Set<T>().Add(entity);
            _context.SaveChanges();
            return entity;
        }

        // 4. Фильтрация (для Практической №3)
        public List<T> Get(Predicate<T> predicate)
        {
            return _context.Set<T>().ToList().FindAll(predicate);
        }
    }
}