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
            return db.specialities.Select(s => new Speciality { Id = s.speciality_id, Name = s.name, PlanPlaces = s.plan_places }).ToList();
        }

        public List<CompetitionItem> GetCompetition(int specialityId) // расчет конкурса
        {
            // сбор данных обо всех заявлениях
            var allItems = db.applications
                .Join(db.abiturients, app => app.abiturient_id, ab => ab.abiturient_id, (app, ab) => new { app, ab })
                .Join(db.specialities, x => x.app.speciality_id, spec => spec.speciality_id, (x, spec) => new { x.app, x.ab, spec })
                .Select(x => new CompetitionItem
                {
                    ApplicationId = x.app.application_id,
                    AbiturientId = x.ab.abiturient_id,
                    SpecialityId = x.spec.speciality_id,
                    FullName = $"{x.ab.last_name} {x.ab.first_name} {x.ab.middle_name}".Trim(),
                    TotalScore = (db.exam_scores.Where(s => s.abiturient_id == x.ab.abiturient_id).Sum(s => (int?)s.score) ?? 0) + x.ab.achievement,
                    Priority = x.app.priority
                }).ToList();

            // рапределение мест
            var placesLeft = db.specialities.ToDictionary(s => s.speciality_id, s => s.plan_places); // количество мест на специальность
            var groups = allItems.GroupBy(x => x.AbiturientId).OrderByDescending(g => g.Max(x => x.TotalScore)).ToList(); // группировка по абитуриентам + сортировка

            foreach (var group in groups)
            {
                var sortedApps = group.OrderBy(x => x.Priority).ToList(); // заявления по приоритетам
                bool enrolled = false;
                foreach (var item in sortedApps)
                {
                    if (enrolled) { item.Status = "Не проходит"; continue; }
                    int left = placesLeft.ContainsKey(item.SpecialityId) ? placesLeft[item.SpecialityId] : 0; // оставшиеся места
                    if (left > 0) { item.Status = "Проходит"; placesLeft[item.SpecialityId] = left - 1; enrolled = true; }
                    else item.Status = "Не проходит";
                }
            }

            // списки для конкретной специальности
            var result = allItems.Where(x => x.SpecialityId == specialityId).OrderByDescending(x => x.TotalScore).ToList();
            int place = 1;
            foreach (var item in result) { item.Place = place++; }
            return result;
        }
    }
}