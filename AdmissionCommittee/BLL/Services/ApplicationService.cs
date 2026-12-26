using BLL.DTO;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BLL.Services
{
    public class ApplicationService
    {
        ACDbContext db;

        public ApplicationService()
        {
            db = new ACDbContext();
        }

        public List<Application> GetAllApplications()
        {
            var subjectNames = db.subjects.ToDictionary(s => s.subject_id, s => s.name);
            var users = db.users.ToDictionary(u => u.id, u => $"{u.last_name} {u.first_name} {u.middle_name}".Trim());

            var result = new List<Application>();

            var apps = db.applications
                .Join(db.abiturients, app => app.abiturient_id, ab => ab.abiturient_id, (app, ab) => new { app, ab })
                .Join(db.specialities, x => x.app.speciality_id, spec => spec.speciality_id, (x, spec) => new { x.app, x.ab, spec })
                .ToList();

            foreach (var ap in apps)
            {
                var subjects = new List<string>();
                int total = 0;

                var examScores = db.exam_score.Where(s => s.abiturient_id == ap.ab.abiturient_id).ToList();

                foreach (var s in examScores)
                {
                    string name = "";
                    if (subjectNames.ContainsKey(s.subject_id))
                        name = subjectNames[s.subject_id];

                    subjects.Add(name + ": " + s.score);
                    total += s.score;
                }

                string userName = "";
                if (ap.app.user_id.HasValue && users.ContainsKey(ap.app.user_id.Value))
                    userName = users[ap.app.user_id.Value];

                result.Add(new Application
                {
                    AppId = ap.app.application_id,
                    AbiturientId = ap.ab.abiturient_id,
                    FullName = $"{ap.ab.last_name} {ap.ab.first_name} {ap.ab.middle_name}".Trim(),
                    Speciality = ap.spec.name,
                    SpecialityId = ap.spec.speciality_id,
                    Score = total + ap.ab.achievement,
                    Achievement = ap.ab.achievement,
                    Priority = ap.app.priority,
                    Subjects = string.Join("; ", subjects),
                    UserId = ap.app.user_id,
                    UserName = userName,
                    Date = ap.app.date
                });
            }

            return result;
        }


        public List<Application> GetAllAbiturients()
        {
            return db.abiturients.Select(ab => new Application
            {
                AppId = ab.abiturient_id,
                FullName = $"{ab.last_name} {ab.first_name} {ab.middle_name}".Trim()
            }).ToList();
        }

        public void AddApplication(int abiturientId, int specialityId, int priority, int? userId, DateOnly date)
        {
            var userApps = db.applications.Where(a => a.abiturient_id == abiturientId).ToList(); // все заявления абитуриента

            if (userApps.Any(a => a.speciality_id == specialityId)) throw new Exception("У абитуриента уже есть заявление на эту специальность");
            if (userApps.Any(a => a.priority == priority)) throw new Exception($"У абитуриента уже есть заявление с приоритетом {priority}");
            if (userApps.Count == 0 && priority != 1) throw new Exception("Первое заявление должно иметь приоритет 1");

            var today = DateOnly.FromDateTime(DateTime.Now);
            var min = new DateOnly(today.Year, 6, 20);
            var max = new DateOnly(today.Year, 8, 20);

            if (date < min || date > max) throw new Exception("Дата подачи должна быть в период с 20 июня по 20 августа");
            if (date > today) throw new Exception("Дата подачи не может быть позже сегодняшнего дня");

            db.applications.Add(new application
            {
                abiturient_id = abiturientId,
                speciality_id = specialityId,
                priority = priority,
                date = date,
                user_id = userId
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

        public void UpdateApplication(int appId, int abiturientId, int specialityId, int priority, int? userId, DateOnly date)
        {
            var app = db.applications.FirstOrDefault(a => a.application_id == appId);
            if (app == null) return;

            var userApps = db.applications.Where(a => a.abiturient_id == abiturientId && a.application_id != appId).ToList();
            if (userApps.Any(a => a.priority == priority)) throw new Exception($"У абитуриента уже есть заявление с приоритетом {priority}");
            if (priority == 2 && app.priority == 1 && !userApps.Any(a => a.priority == 1)) throw new Exception("Нельзя изменить приоритет на 2, так как у абитуриента нет другого заявления с приоритетом 1");
            if (userApps.Any(a => a.speciality_id == specialityId)) throw new Exception("У абитуриента уже есть заявление на эту специальность");

            var today = DateOnly.FromDateTime(DateTime.Now);
            var min = new DateOnly(today.Year, 6, 20);
            var max = new DateOnly(today.Year, 8, 20);

            if (date < min || date > max) throw new Exception("Дата подачи должна быть в период с 20 июня по 20 августа");
            if (date > today) throw new Exception("Дата подачи не может быть позже сегодняшнего дня");


            app.abiturient_id = abiturientId;
            app.speciality_id = specialityId;
            app.priority = priority;
            app.user_id = userId;
            app.date = date;
            db.SaveChanges();
        }


        // отчет2 кто куда проходит
        public List<FacultyReport> GetSpecialityReport()
        {
            var compService = new CompetitionService();
            var specialities = db.specialities.ToList();

            var facult = new Dictionary<string, FacultyReport>();

            foreach (var spec in specialities)
            {
                // поступающие на специальность
                var list = compService.GetCompetition(spec.speciality_id);

                var s = new SpecialityReport
                {
                    SpecialityName = spec.name,
                    PlanPlaces = spec.plan_places,
                    Abiturients = list.Where(c => c.Status == "Проходит").ToList()
                };

                string f = spec.faculty;
                
                if (!facult.ContainsKey(f)) facult[f] = new FacultyReport { FacultyName = f };

                facult[f].Specialities.Add(s);
            }

            return facult.Values.OrderBy(f => f.FacultyName).ToList();
        }
    }
}