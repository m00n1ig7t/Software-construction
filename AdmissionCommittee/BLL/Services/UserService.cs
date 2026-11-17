using System;
using System.Collections.Generic;
using System.Linq;
using DAL;
using BLL.DTO;

namespace BLL.Services
{
    public class UserService
    {
        ACDbContext db;
        public UserService()
        {
            db = new ACDbContext();
        }
        public List<User> GetAllWorkers() // список всех работников
        {
            return db.users.Select(u => new User
            {
                id = u.id,
                first_name = u.first_name,
                last_name = u.last_name,
                middle_name = u.middle_name
            }).ToList();
        }

        public void RegisterWorker(string firstName, string lastName, string? middleName) // добавление нового работника
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName)) throw new Exception("Имя и фамилия не могут быть пустыми");
            db.users.Add(new user { first_name = firstName, last_name = lastName, middle_name = middleName });
            db.SaveChanges();
        }

        public void DeleteWorker(int userId) // удаление работника
        {
            var u = db.users.FirstOrDefault(x => x.id == userId);
            if (u != null) { db.users.Remove(u); db.SaveChanges(); }
        }

        public void UpdateUser(int userId, string firstName, string lastName, string? middleName) // обновление
        {
            var u = db.users.FirstOrDefault(x => x.id == userId);
            if (u != null) { u.first_name = firstName; u.last_name = lastName; u.middle_name = middleName; db.SaveChanges(); }
        }

        public List<Salary> CalculateSalary(int userId, DateTime start, DateTime end) // подсчет зп
        {
            var result = new List<Salary>();
            var worktimes = db.worktimes.Where(w => w.user_id == userId && w.time_in >= start && w.time_in <= end).ToList(); // все смены
            if (worktimes.Count == 0) return result;

            foreach (var group in worktimes.GroupBy(w => w.job_title_id)) // группировка по должностям
            {
                double totalHoursDouble = group.Sum(w => (w.time_out.Value - w.time_in).TotalHours); // часы
                int totalHours = (int)Math.Round(totalHoursDouble);

                var jobName = db.job_titles.FirstOrDefault(j => j.id == group.Key).name;
                int ratePerHour = db.job_titles.FirstOrDefault(j => j.id == group.Key).rate;

                result.Add(new Salary { JobTitle = jobName, Hours = totalHours, SalarySum = totalHours * ratePerHour });
            }
            return result;
        }
    }
}