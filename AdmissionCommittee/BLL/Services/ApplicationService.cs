using System;
using System.Collections.Generic;
using System.Linq;
using DAL;
using BLL.DTO;

namespace BLL.Services
{
    public class ApplicationService
    {
        ACDbContext db;

        public ApplicationService()
        {
            db = new ACDbContext();
        }

        public List<Application> GetAllApplications() // получение всех заявлений для таблицы
        {
            return db.applications
                .Join(db.abiturients, app => app.abiturient_id, ab => ab.abiturient_id, (app, ab) => new { app, ab })
                .Join(db.specialities, x => x.app.speciality_id, spec => spec.speciality_id, (x, spec) => new { x.app, x.ab, spec })
                .Select(x => new Application
                {
                    AppId = x.app.application_id,
                    AbiturientId = x.ab.abiturient_id,
                    FullName = $"{x.ab.last_name} {x.ab.first_name} {x.ab.middle_name}".Trim(),
                    Speciality = x.spec.name,
                    SpecialityId = x.spec.speciality_id,
                    Score = db.exam_scores.Where(s => s.abiturient_id == x.ab.abiturient_id).Sum(s => (int)s.score),
                    Achievement = x.ab.achievement,
                    Priority = x.app.priority
                }).ToList();
        }

        public List<Application> GetAllAbiturientsForCombo()
        {
            return db.abiturients.Select(ab => new Application
            {
                AppId = ab.abiturient_id,
                FullName = $"{ab.last_name} {ab.first_name} {ab.middle_name}".Trim()
            }).ToList();
        }

        public void AddApplication(int abiturientId, int specialityId, int priority)
        {
            var userApps = db.applications.Where(a => a.abiturient_id == abiturientId).ToList(); // все заявления абитуриента

            if (userApps.Any(a => a.priority == priority)) throw new Exception($"У абитуриента уже есть заявление с приоритетом {priority}");
            if (userApps.Count == 0 && priority != 1) throw new Exception("Первое заявление должно иметь приоритет 1");

            db.applications.Add(new application
            {
                abiturient_id = abiturientId,
                speciality_id = specialityId,
                priority = priority,
                date = DateOnly.FromDateTime(DateTime.Now)
            });
            db.SaveChanges();
        }

        public void DeleteApplication(int appId)
        {
            var app = db.applications.FirstOrDefault(a => a.application_id == appId);
            if (app != null)
            {
                int deletedPriority = app.priority;
                int abiturientId = app.abiturient_id;
                db.applications.Remove(app);
                db.SaveChanges();

                if (deletedPriority == 1) // обновление приоритета с 2 на 1 
                {
                    var secondApp = db.applications.FirstOrDefault(a => a.abiturient_id == abiturientId && a.priority == 2);
                    if (secondApp != null) { secondApp.priority = 1; db.SaveChanges(); }
                }
            }
        }

        public void UpdateApplication(int appId, int abiturientId, int specialityId, int priority)
        {
            var app = db.applications.FirstOrDefault(a => a.application_id == appId);
            if (app == null) return;

            var userApps = db.applications.Where(a => a.abiturient_id == abiturientId && a.application_id != appId).ToList();
            if (userApps.Any(a => a.priority == priority)) throw new Exception($"У абитуриента уже есть заявление с приоритетом {priority}");
            if (priority == 2 && app.priority == 1 && !userApps.Any(a => a.priority == 1))
                throw new Exception("Нельзя изменить приоритет на 2, так как у абитуриента нет другого заявления с приоритетом 1");

            app.abiturient_id = abiturientId;
            app.speciality_id = specialityId;
            app.priority = priority;
            db.SaveChanges();
        }
    }
}