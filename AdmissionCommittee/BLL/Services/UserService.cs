using BLL.DTO;
using DAL;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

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

        public void DeleteWorker(int userId)
        {
            db.worktimes.Where(w => w.user_id == userId).ExecuteDelete();
            db.users.Where(u => u.id == userId).ExecuteDelete();
        }

        public List<Salary> CalculateSalary(int userId, DateTime start, DateTime end) // подсчет зп
        {
            var result = new List<Salary>();
            var worktimes = db.worktimes.Where(w => w.user_id == userId && w.time_in >= start && w.time_in <= end).ToList(); // все смены
            if (worktimes.Count == 0) return result;

            foreach (var group in worktimes.GroupBy(w => w.job_title_id)) // группировка по должностям
            {
                // учитываются только закрытые смены
                var closed = group.Where(w => w.time_out.HasValue).ToList();
                if (closed.Count == 0) continue;

                double totalHoursDouble = closed.Sum(w => (w.time_out!.Value - w.time_in).TotalHours);
                int totalHours = (int)Math.Round(totalHoursDouble);

                var job = db.job_titles.FirstOrDefault(j => j.id == group.Key);
                if (job == null) continue;

                result.Add(new Salary
                {
                    JobTitle = job.name,
                    Hours = totalHours,
                    Rate = job.rate
                });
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
                    JobTitleId = x.j.id
                }).ToList();
        }


        // сохранить фио и смены
        public void SaveWorkerData(int id, string firstName, string lastName, string middleName, List<Worktime> worktimes)
        {
            var u = db.users.FirstOrDefault(x => x.id == id);
            u.first_name = firstName;
            u.last_name = lastName;
            u.middle_name = middleName;

            var exist = db.worktimes.Where(w => w.user_id == id).ToList();
            foreach (var old in exist)
            {
                if (!worktimes.Any(w => w.Id == old.id)) db.worktimes.Remove(old);
            }

            // обновляем существующие и добавляем новые смены
            foreach (var w in worktimes)
            {
                if (w.TimeOut.HasValue && w.TimeOut.Value <= w.TimeIn) throw new Exception("Время ухода не может быть раньше времени прихода");


                var timeIn = DateTime.SpecifyKind(w.Date.Add(w.TimeIn), DateTimeKind.Utc);
                DateTime? timeOut = null;
                if (w.TimeOut.HasValue) timeOut = DateTime.SpecifyKind(w.Date.Add(w.TimeOut.Value), DateTimeKind.Utc);

                if (w.Id > 0) // существующая смена
                {
                    var wt = db.worktimes.FirstOrDefault(x => x.id == w.Id);
                    if (wt != null)
                    {
                        wt.time_in = timeIn;
                        wt.time_out = timeOut;
                        wt.job_title_id = w.JobTitleId;
                    }
                }
                else // новая смена
                {
                    db.worktimes.Add(new worktime
                    {
                        user_id = id,
                        job_title_id = w.JobTitleId,
                        time_in = timeIn,
                        time_out = timeOut
                    });
                }
            }
            db.SaveChanges();
        }


        // получить все должности
        public List<JobTitle> GetAllJobTitles()
        {
            return db.job_titles.Select(j => new JobTitle
            {
                Id = j.id,
                Name = j.name,
                Rate = j.rate,
                Icon = j.icon == null ? null : System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, j.icon)
            }).ToList();
        }


        // создать должность
        public void AddJobTitle(string name, int rate, string? icon = null)
        {
            db.job_titles.Add(new job_title { name = name, rate = rate, icon = icon});
            db.SaveChanges();
        }


        // обновить должность
        public void UpdateJobTitle(int id, string name, int rate, string? icon = null)
        {
            var job = db.job_titles.FirstOrDefault(j => j.id == id);
            if (job != null)
            {
                job.name = name;
                job.rate = rate;
                job.icon = icon;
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

        public List<User> GetSecr()
        {
            var id = db.job_titles
                .Where(j => j.name == "Секретарь")
                .Select(j => j.id)
                .FirstOrDefault();

            if (id == null) return new List<User>();

            return db.users
                .Where(u => db.worktimes.Any(w => w.user_id == u.id && w.job_title_id == id))
                .Select(u => new User
                {
                    id = u.id,
                    first_name = u.first_name,
                    last_name = u.last_name,
                    middle_name = u.middle_name
                }).ToList();
        }


        public List<Abiturient> SearchAbiturients(string search)
        {
            string s = "";
            if (search != null) s = search.Trim(); 

            var abiturients = db.abiturients
                .Where(a => s == "" || (a.last_name + " " + a.first_name + " " + a.middle_name)
                .Contains(s))
                .OrderBy(a => a.last_name)
                .ThenBy(a => a.first_name)
                .Take(50)
                .ToList();

            var compService = new CompetitionService();
            var result = new List<Abiturient>();

            foreach (var ab in abiturients)
            {
                var abit = new Abiturient
                {
                    Id = ab.abiturient_id,
                    FullName = (ab.last_name + " " + ab.first_name + " " + ab.middle_name).Trim(),
                    Achievement = ab.achievement
                };

                var apps = db.applications
                    .Where(app => app.abiturient_id == ab.abiturient_id)
                    .ToList();

                var score = db.exam_score
                    .Where(s => s.abiturient_id == ab.abiturient_id)
                    .Sum(s => (int?)s.score);

                int sc = 0;
                if (score != null)
                {
                    sc = score.Value;
                }

                foreach (var app in apps)
                {
                    var spec = db.specialities
                        .FirstOrDefault(s => s.speciality_id == app.speciality_id);

                    string specName = spec.name;
                    string faculty = spec.faculty;

                    var compItem = compService
                        .GetCompetition(app.speciality_id)
                        .FirstOrDefault(c => c.ApplicationId == app.application_id);

                    string status = compItem.Status;

                    abit.Applications.Add(new Application
                    {
                        AppId = app.application_id,
                        Speciality = specName,
                        Faculty = faculty,
                        Score = sc,
                        Priority = app.priority,
                        Status = status
                    });
                }

                result.Add(abit);
            }

            return result;
        }


        public List<ReportRow> GetMonthlyReport(DateTime startDate, DateTime endDate)
        {
            var result = new List<ReportRow>();

            // все работники
            var users = db.users.ToList();

            foreach (var u in users)
            {
                // смены за период
                var worktimes = db.worktimes.Where(w => w.user_id == u.id && w.time_in >= startDate && w.time_in <= endDate).ToList();
                if (!worktimes.Any()) continue;

                var report = new ReportRow { FullName = $"{u.last_name} {u.first_name} {u.middle_name}" };

                // группировка по должностям
                foreach (var group in worktimes.GroupBy(w => w.job_title_id))
                {
                    double hours = 0;
                    foreach (var w in group)
                    {
                        if (w.time_out == null) continue; // незавершенные смены
                        hours += (w.time_out.Value - w.time_in).TotalHours;
                    }

                    int totalHours = (int)Math.Round(hours);

                    var job = db.job_titles.FirstOrDefault(j => j.id == group.Key);

                    string jobName = job.name;
                    int rate = job.rate;

                    report.Jobs.Add(new Salary
                    {
                        JobTitle = jobName,
                        Hours = totalHours,
                        Rate = rate
                    });
                }

                result.Add(report);
            }

            return result.OrderBy(x => x.FullName).ToList();
        }
    }
}