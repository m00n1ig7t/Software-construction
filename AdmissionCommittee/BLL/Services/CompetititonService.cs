using System.Collections.Generic;
using System.Linq;
using DAL;
using BLL.DTO;

namespace BLL.Services
{
    public class CompetitionService
    {
        ACDbContext db;
        public CompetitionService()
        {
            db = new ACDbContext();
        }

        public List<Speciality> GetAllSpecialities() // все специальности
        {
            return db.specialities.Select(s => new Speciality { Id = s.speciality_id, Name = s.name}).ToList();
        }

        public List<CompetitionItem> GetCompetition(int specialityId) // расчет конкурса
        {
            // сбор данных обо всех заявлениях
            var apps = db.applications
                .Join(db.abiturients, app => app.abiturient_id, ab => ab.abiturient_id, (app, ab) => new { app, ab })
                .Join(db.specialities, x => x.app.speciality_id, spec => spec.speciality_id, (x, spec) => new { x.app, x.ab, spec })
                .Select(x => new CompetitionItem
                {
                    ApplicationId = x.app.application_id,
                    AbiturientId = x.ab.abiturient_id,
                    SpecialityId = x.spec.speciality_id,
                    FullName = $"{x.ab.last_name} {x.ab.first_name} {x.ab.middle_name}".Trim(),
                    Priority = x.app.priority
                }).ToList();

            // профильные предметы по каждой специальности
            var subj = db.subject_specialities
                .GroupBy(ss => ss.speciality_id)
                .ToDictionary(g => g.Key, g => g.Select(ss => ss.subject_id).ToList());

            var achievements = db.abiturients.ToDictionary(a => a.abiturient_id, a => a.achievement);

            // все баллы 
            var allScores = db.exam_score.ToList();

            // баллы только по профильным предметам
            foreach (var item in apps)
            {
                List<int> subjects;
                int score = 0;

                if (subj.TryGetValue(item.SpecialityId, out subjects) && subjects.Count > 0)
                {
                    score = allScores
                        .Where(s => s.abiturient_id == item.AbiturientId && subjects.Contains(s.subject_id))
                        .Sum(s => (int?)s.score) ?? 0;
                }

                item.TotalScore = score + achievements.GetValueOrDefault(item.AbiturientId, 0);
            }

            // распределение мест
            var placesLeft = db.specialities.ToDictionary(s => s.speciality_id, s => s.plan_places);
            var groups = apps.GroupBy(x => x.AbiturientId).OrderByDescending(g => g.Max(x => x.TotalScore)).ToList();

            foreach (var group in groups)
            {
                var sortedApps = group.OrderBy(x => x.Priority).ToList();
                bool enrolled = false;
                foreach (var item in sortedApps)
                {
                    if (enrolled) { item.Status = "Не проходит"; continue; }
                    int left = placesLeft.ContainsKey(item.SpecialityId) ? placesLeft[item.SpecialityId] : 0;
                    if (left > 0) { item.Status = "Проходит"; placesLeft[item.SpecialityId] = left - 1; enrolled = true; }
                    else item.Status = "Не проходит";
                }
            }

            // списки для конкретной специальности
            var result = apps.Where(x => x.SpecialityId == specialityId).OrderByDescending(x => x.TotalScore).ToList();
            int place = 1;
            foreach (var item in result) { item.Place = place++; }
            return result;
        }
    }
}