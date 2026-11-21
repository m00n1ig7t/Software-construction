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


        // получить все смены выбранного работника
        public List<Worktime> GetWorktimes(int userId)
        {
            return db.worktimes
                .Where(w => w.user_id == userId)
                .Join(db.job_titles, w => w.job_title_id, j => j.id, (w, j) => new { w, j })
                .OrderBy(x => x.w.time_in)
                .Select(x => new Worktime
                {
                    Id = x.w.id,
                    Date = x.w.time_in.Date,
                    TimeIn = x.w.time_in.TimeOfDay,
                    TimeOut = x.w.time_out.HasValue ? x.w.time_out.Value.TimeOfDay : null,
                    JobTitleId = x.j.id,
                    JobTitleName = x.j.name
                }).ToList();
        }


        // сохранить фио и смены
        public void SaveWorkerData(int userId, string firstName, string lastName, string? middleName, List<Worktime> worktimes)
        {
            var u = db.users.FirstOrDefault(x => x.id == userId);
            if (u != null)
            {
                u.first_name = firstName;
                u.last_name = lastName;
                u.middle_name = middleName;
            }

            // удалить смену
            var existingWorktimes = db.worktimes.Where(w => w.user_id == userId).ToList();
            foreach (var existing in existingWorktimes)
            {
                if (!worktimes.Any(w => w.Id == existing.id))
                {
                    db.worktimes.Remove(existing);
                }
            }

            // обновление/добавление смен
            foreach (var wtDto in worktimes)
            {
                if (wtDto.TimeOut.HasValue && wtDto.TimeOut.Value <= wtDto.TimeIn)
                    throw new Exception($"Время ухода не может быть раньше времени прихода для {wtDto.Date:dd.MM.yyyy}!");

                var timeIn = DateTime.SpecifyKind(wtDto.Date.Add(wtDto.TimeIn), DateTimeKind.Utc);
                var timeOut = wtDto.TimeOut.HasValue
                    ? DateTime.SpecifyKind(wtDto.Date.Add(wtDto.TimeOut.Value), DateTimeKind.Utc)
                    : (DateTime?)null;

                if (wtDto.Id > 0)
                {
                    var wt = db.worktimes.FirstOrDefault(x => x.id == wtDto.Id);
                    if (wt != null)
                    {
                        wt.time_in = timeIn;
                        wt.time_out = timeOut;
                        wt.job_title_id = wtDto.JobTitleId;
                    }
                }
                else
                {
                    db.worktimes.Add(new worktime
                    {
                        user_id = userId,
                        job_title_id = wtDto.JobTitleId,
                        time_in = timeIn,
                        time_out = timeOut
                    });
                }
            }

            try
            {
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                var inner = ex;
                while (inner.InnerException != null) inner = inner.InnerException;
                throw new Exception("ОШИБКА БД: " + inner.Message);
            }
        }


        // получить все должности
        public List<JobTitle> GetAllJobTitles()
        {
            return db.job_titles.Select(j => new JobTitle
            {
                Id = j.id,
                Name = j.name,
                Rate = j.rate
            }).ToList();
        }


        // создать должность
        public void AddJobTitle(string name, int rate)
        {
            db.job_titles.Add(new job_title { name = name, rate = rate });
            db.SaveChanges();
        }


        // обновить должность
        public void UpdateJobTitle(int id, string name, int rate)
        {
            var job = db.job_titles.FirstOrDefault(j => j.id == id);
            if (job != null)
            {
                job.name = name;
                job.rate = rate;
                db.SaveChanges();
            }
        }


        // удалить должность
        public void DeleteJobTitle(int id)
        {

            // есть ли смены привязанные к должности
            bool hasWorktimes = db.worktimes.Any(w => w.job_title_id == id);
            if (hasWorktimes)
            {
                throw new Exception("Нельзя удалить должность, т.к к ней привязаны смены. Сначала удалите или измените смены работников");
            }

            // нет привязанных смен
            var job = db.job_titles.FirstOrDefault(j => j.id == id);
            if (job != null)
            {
                db.job_titles.Remove(job);
                db.SaveChanges();
            }
        }
    }
}