using AdmissionCommittee.Services;
using BLL.DTO;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;

namespace AdmissionCommittee.Util
{
    public class PdfService
    {
        private DialogService _dialog;

        public PdfService(DialogService dialog)
        {
            _dialog = dialog;
        }

        // финансовый отчет
        public void GenerateSalaryReport(DateTime start, DateTime end, List<ReportRow> rows)
        {
            if (rows == null || rows.Count == 0)
            {
                _dialog.ShowMessage("Сначала сформируйте отчет");
                return;
            }

            if (!_dialog.SaveFileDialog("Финансовый отчет")) return;
            var fileName = _dialog.FilePath;

            QuestPDF.Settings.License = LicenseType.Community;

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header().Text($"Финансовый отчет \nс {start:dd.MM.yyyy} по {end:dd.MM.yyyy}")
                        .Bold().FontSize(25).FontColor("#001486").AlignCenter();

                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        foreach (var person in rows)
                        {
                            column.Item().PaddingBottom(15);
                            column.Item().Text(text =>
                            {
                                text.Span($"{person.FullName} :").Bold().FontSize(20);
                                text.Span($" итого {person.TotalSalary:F2} руб.").Bold().FontSize(20);
                            });

                            column.Item().PaddingBottom(10);

                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(2);
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Text("Должность").Bold().FontSize(15);
                                    header.Cell().Text("Часы").Bold().FontSize(15);
                                    header.Cell().Text("Ставка").Bold().FontSize(15);
                                    header.Cell().Text("Сумма").Bold().FontSize(15);
                                });

                                foreach (var job in person.Jobs)
                                {
                                    table.Cell().Text(job.JobTitle).FontSize(15);
                                    table.Cell().Text(job.Hours.ToString()).FontSize(15);
                                    table.Cell().Text(job.Rate.ToString()).FontSize(15);
                                    table.Cell().Text(job.TotalSalary.ToString("F2")).FontSize(15);
                                }
                            });
                            column.Item().PaddingBottom(20);
                        }
                    });
                });
            }).GeneratePdf(fileName);

            _dialog.ShowMessage("Отчет сохранен");
        }

        // проходящие по конкурсу
        public void GenerateCompetitionReport(List<FacultyReport> faculties)
        {
            if (faculties == null || faculties.Count == 0)
            {
                _dialog.ShowMessage("Сначала сформируйте отчет");
                return;
            }

            if (!_dialog.SaveFileDialog("Проходящие по конкурсу")) return;
            var fileName = _dialog.FilePath;

            QuestPDF.Settings.License = LicenseType.Community;

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header().Text("Проходящие по конкурсу")
                        .Bold().FontSize(25).FontColor("#001486").AlignCenter();

                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        foreach (var faculty in faculties)
                        {
                            string color = "#001486";
                            if (faculty.FacultyName == "Инженерно-физический факультет") color = "#b92b34";
                            else if (faculty.FacultyName == "Теплоэнергетический факультет") color = "#ef7f22";
                            else if (faculty.FacultyName == "Факультет информатики и вычислительной техники") color = "#2d3b67";
                            else if (faculty.FacultyName == "Факультет экономики и управления") color = "#1c8693";
                            else if (faculty.FacultyName == "Электромеханический факультет") color = "#593063";
                            else if (faculty.FacultyName == "Электроэнергетический факультет") color = "#006cb6";

                            column.Item().Text(text =>
                            {
                                text.Span($"{faculty.FacultyName}").Bold().FontSize(20).FontColor(color);
                            });

                            foreach (var spec in faculty.Specialities)
                            {
                                column.Item().PaddingBottom(15);

                                column.Item().Text(text =>
                                {
                                    text.Span($"{spec.SpecialityName}").Bold().FontSize(18);
                                    text.Span($" (План: {spec.PlanPlaces} мест)").FontSize(18);
                                });

                                column.Item().PaddingBottom(10);

                                column.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(4);
                                        columns.RelativeColumn(1);
                                        columns.RelativeColumn(1);
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Text("ФИО").Bold().FontSize(15);
                                        header.Cell().Text("Баллы").Bold().FontSize(15);
                                        header.Cell().Text("Приоритет").Bold().FontSize(15);
                                    });

                                    foreach (var abit in spec.Abiturients)
                                    {
                                        table.Cell().Text(abit.FullName).FontSize(15);
                                        table.Cell().Text(abit.TotalScore.ToString()).FontSize(15);
                                        table.Cell().Text(abit.Priority.ToString()).FontSize(15);
                                    }
                                });
                            }
                            column.Item().PaddingBottom(20);
                        }
                    });
                });
            }).GeneratePdf(fileName);
        }
    }
}