using AdmissionCommittee.Models;
using AdmissionCommittee.Services;
using BLL.DTO;
using BLL.Services;
using QuestPDF.Fluent;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using app = BLL.DTO.Application;

namespace AdmissionCommittee.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private UserService _userService;
        private ApplicationService _appService;
        private CompetitionService _compService;
        private DialogService _dialog;

        // переключение вкладок
        private string _activeTab = "Workers";
        public string ActiveTab // текущая вкладка
        {
            get => _activeTab;
            set
            {
                _activeTab = value;
                OnPropertyChanged(nameof(ActiveTab));
                OnPropertyChanged(nameof(WorkersVisibility));
                OnPropertyChanged(nameof(JobsVisibility));
                OnPropertyChanged(nameof(ReportsVisibility));
                OnPropertyChanged(nameof(AbiturientsVisibility));
                OnPropertyChanged(nameof(CompetitionVisibility));
            }
        }

        public Visibility WorkersVisibility => ActiveTab == "Workers" ? Visibility.Visible : Visibility.Collapsed;
        public Visibility JobsVisibility => ActiveTab == "Jobs" ? Visibility.Visible : Visibility.Collapsed;
        public Visibility AbiturientsVisibility => ActiveTab == "Abiturients" ? Visibility.Visible : Visibility.Collapsed;
        public Visibility CompetitionVisibility => ActiveTab == "Competition" ? Visibility.Visible : Visibility.Collapsed;
        public Visibility ReportsVisibility => ActiveTab == "Reports" ? Visibility.Visible : Visibility.Collapsed;

        public ICommand ShowReportsCommand { get; }
        public ICommand ShowWorkersCommand { get; }
        public ICommand ShowJobsCommand { get; }
        public ICommand ShowAbiturientsCommand { get; }
        public ICommand ShowCompetitionCommand { get; }
        public ICommand AddApplicationCommand { get; }
        public ICommand DeleteApplicationCommand { get; }
        public ICommand EditApplicationCommand { get; }
        public ICommand AddJobCommand { get; }
        public ICommand DeleteJobCommand { get; }
        public ICommand SaveJobCommand { get; }
        public ICommand AddWorktimeCommand { get; }
        public ICommand DeleteWorktimeCommand { get; }


        // вкладка работники
        public ObservableCollection<WorkerModel> Workers { get; set; } = new();
        private WorkerModel _selectedWorker;
        public WorkerModel SelectedWorker
        {
            get => _selectedWorker;
            set
            {
                _selectedWorker = value;
                OnPropertyChanged(nameof(SelectedWorker));
                if (_selectedWorker != null)
                {
                    EditFullName = _selectedWorker.FullName;
                    LoadWorktimes();
                }
            }
        }

        private string _editFullName = "";
        public string EditFullName { get => _editFullName; set { _editFullName = value; OnPropertyChanged(nameof(EditFullName)); } }

        private DateTime? _startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        public DateTime? StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(nameof(StartDate)); }
        }

        private DateTime? _endDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(1).AddDays(-1);
        public DateTime? EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(nameof(EndDate)); }
        }

        private double _totalSalary;
        public double TotalSalary { get => _totalSalary; set { _totalSalary = value; OnPropertyChanged(nameof(TotalSalary)); } }

        private WorktimeModel _selectedWorktime;
        public WorktimeModel SelectedWorktime
        {
            get => _selectedWorktime;
            set { _selectedWorktime = value; OnPropertyChanged(nameof(SelectedWorktime)); }
        }

        public ICommand CalculateCommand { get; }
        public ICommand AddWorkerCommand { get; }
        public ICommand DeleteWorkerCommand { get; }
        public ICommand SaveChangesCommand { get; }


        // вкладка должности
        public ObservableCollection<JobTitle> JobTitles { get; set; } = new();
        private JobTitle _selectedJobTitle;
        public JobTitle SelectedJobTitle
        {
            get => _selectedJobTitle;
            set
            {
                _selectedJobTitle = value;
                OnPropertyChanged(nameof(SelectedJobTitle));
                if (_selectedJobTitle != null)
                {
                    EditJobName = _selectedJobTitle.Name;
                    EditJobRate = _selectedJobTitle.Rate;
                }
            }
        }
        private string _editJobName = "";
        public string EditJobName { get => _editJobName; set { _editJobName = value; OnPropertyChanged(nameof(EditJobName)); } }
        private int _editJobRate;
        public int EditJobRate { get => _editJobRate; set { _editJobRate = value; OnPropertyChanged(nameof(EditJobRate)); } }

        public ObservableCollection<JobTitle> AllJobTitles { get; set; } = new();


        // вкладка отчеты
        private DateTime? _reportStartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        public DateTime? ReportStartDate
        {
            get => _reportStartDate;
            set
            {
                _reportStartDate = value;
                OnPropertyChanged(nameof(ReportStartDate));
                if (_reportStartDate.HasValue)
                {
                    ReportEndDate = _reportStartDate.Value.AddMonths(1).AddDays(-1);
                }
            }
        }

        private DateTime? _reportEndDate = DateTime.Now;
        public DateTime? ReportEndDate
        {
            get => _reportEndDate;
            set { _reportEndDate = value; OnPropertyChanged(nameof(ReportEndDate)); }
        }

        public ObservableCollection<ReportRow> ReportData { get; set; } = new();
        public ICommand SavePdfCommand { get; }
        public ICommand GenerateReportCommand { get; }

        private double _reportTotalSum;
        public double ReportTotalSum { get => _reportTotalSum; set { _reportTotalSum = value; OnPropertyChanged(nameof(ReportTotalSum)); } }

        public ObservableCollection<FacultyReport> FacultyReports { get; set; } = new();
        public ICommand LoadSpecialityReportCommand { get; }
        public ICommand SaveSpecialityPdfCommand { get; }
        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(nameof(SearchText)); }
        }
        public ObservableCollection<Abiturient> FoundAbiturients { get; set; } = new();
        private Abiturient _selectedFoundAbiturient;
        public Abiturient SelectedFoundAbiturient
        {
            get => _selectedFoundAbiturient;
            set { _selectedFoundAbiturient = value; OnPropertyChanged(nameof(SelectedFoundAbiturient)); }
        }
        public ICommand SearchAbiturientCommand { get; }


        // вкладка абитуриенты
        public ObservableCollection<app> Applications { get; set; } = new();
        private app _selectedApplication;
        public app SelectedApplication
        {
            get => _selectedApplication;
            set { _selectedApplication = value; OnPropertyChanged(nameof(SelectedApplication)); }
        }


        // вкладка конкурс
        public ObservableCollection<Speciality> Specialities { get; set; } = new();
        public ObservableCollection<CompetitionItem> CompetitionList { get; set; } = new();
        private Speciality _selectedSpeciality;
        public Speciality SelectedSpeciality
        {
            get => _selectedSpeciality;
            set { _selectedSpeciality = value; OnPropertyChanged(nameof(SelectedSpeciality)); }
        }
        public ICommand LoadCompetitionCommand { get; }
        
        
        public MainViewModel(UserService userService, ApplicationService abitService, CompetitionService compService, DialogService dialogService)
        {
            _userService = userService;
            _appService = abitService;
            _compService = compService;
            _dialog = dialogService;

            LoadJobTitles();

            ShowWorkersCommand = new RelayCommand(_ =>
            {
                ActiveTab = "Workers";
                LoadJobTitles();
                LoadWorktimes();
            });
            ShowJobsCommand = new RelayCommand(_ => ActiveTab = "Jobs");
            ShowAbiturientsCommand = new RelayCommand(_ => { ActiveTab = "Abiturients"; LoadApplications(); });
            ShowCompetitionCommand = new RelayCommand(_ => { ActiveTab = "Competition"; LoadSpecialities(); });
            ShowReportsCommand = new RelayCommand(_ => ActiveTab = "Reports");

            CalculateCommand = new RelayCommand(_ => Calculate());
            AddWorkerCommand = new RelayCommand(_ => AddWorker());
            DeleteWorkerCommand = new RelayCommand(_ => DeleteWorker());
            AddWorktimeCommand = new RelayCommand(_ => AddWorktime());
            DeleteWorktimeCommand = new RelayCommand(_ => DeleteWorktime());
            SaveChangesCommand = new RelayCommand(_ => SaveChanges());
            LoadCompetitionCommand = new RelayCommand(_ => LoadCompetition());
            AddApplicationCommand = new RelayCommand(_ => AddApplication());
            DeleteApplicationCommand = new RelayCommand(_ => DeleteApplication());
            EditApplicationCommand = new RelayCommand(_ => EditApplication());

            AddJobCommand = new RelayCommand(_ => AddJob());
            DeleteJobCommand = new RelayCommand(_ => DeleteJob());
            SaveJobCommand = new RelayCommand(_ => SaveJob());

            GenerateReportCommand = new RelayCommand(_ => GenerateReport());
            SavePdfCommand = new RelayCommand(_ => SavePdf());
            LoadSpecialityReportCommand = new RelayCommand(_ => LoadSpecialityReport());
            SaveSpecialityPdfCommand = new RelayCommand(_ => SaveSpecialityPdf());
            SearchAbiturientCommand = new RelayCommand(_ => SearchAbiturient());

            LoadWorkers();
            SearchAbiturient();
        }

        public MainViewModel()
        {
        }


        private void LoadApplications()
        {
            Applications.Clear();
            foreach (var a in _appService.GetAllApplications()) Applications.Add(a);
        }

        private void LoadSpecialities()
        {
            Specialities.Clear();
            foreach (var s in _compService.GetAllSpecialities()) Specialities.Add(s);
            SelectedSpeciality = Specialities.FirstOrDefault();
        }

        private void LoadCompetition()
        {
            if (SelectedSpeciality == null) return;
            CompetitionList.Clear();
            foreach (var item in _compService.GetCompetition(SelectedSpeciality.Id)) CompetitionList.Add(item);
        }

        private void AddWorker()
        {
            if (_dialog.ShowAddWorkerDialog()) LoadWorkers();
        }

        private void DeleteWorker()
        {
            if (SelectedWorker == null) return;
            if (!_dialog.Confirm($"Удалить {SelectedWorker.FullName}?")) return;
            _userService.DeleteWorker(SelectedWorker.Id);
            LoadWorkers();
            SelectedWorker = null;
        }

        private void LoadWorkers()
        {
            int current = 0;
            if (SelectedWorker != null) current = SelectedWorker.Id;

            Workers.Clear();
            var ws = _userService.GetAllWorkers();
            foreach (var w in ws)
            {
                string fullName = $"{w.last_name} {w.first_name}";
                if (!string.IsNullOrWhiteSpace(w.middle_name)) fullName += $" {w.middle_name}";
                Workers.Add(new WorkerModel { Id = w.id, FullName = fullName });
            }

            if (current > 0) SelectedWorker = Workers.FirstOrDefault(w => w.Id == current);
            else SelectedWorker = null;
        }

        private void SaveChanges()
        {
            if (SelectedWorker == null) return;

            var parts = EditFullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string lastName = parts.Length > 0 ? parts[0] : "";
            string firstName = parts.Length > 1 ? parts[1] : "";
            string middleName = parts.Length > 2 ? parts[2] : "";

            var wt = SelectedWorker.Worktimes.Select(w => new BLL.DTO.Worktime
            {
                Id = w.Id,
                Date = w.Date,
                TimeIn = w.TimeIn,
                TimeOut = w.TimeOut,
                JobTitleId = w.JobTitleId
            }).ToList();

            _userService.SaveWorkerData(SelectedWorker.Id, firstName, lastName, middleName, wt);

            SelectedWorker.FullName = $"{lastName} {firstName} {middleName}".Trim();

            LoadWorktimes();         
            _dialog.ShowMessage("Данные и смены сохранены");
        }

        private void Calculate()
        {
            if (SelectedWorker == null) return;

            DateTime start;
            if (StartDate.HasValue) start = StartDate.Value;
            else start = DateTime.Now.AddDays(-30);

            DateTime end;
            if (EndDate.HasValue) end = EndDate.Value;
            else end = DateTime.Now;

            var startDefault = DateTime.SpecifyKind(start, DateTimeKind.Utc);
            var endDefault = DateTime.SpecifyKind(end.Date.AddDays(1).AddSeconds(-1), DateTimeKind.Utc);

            var results = _userService.CalculateSalary(SelectedWorker.Id, startDefault, endDefault);

            SelectedWorker.SalaryDetails.Clear();
            double sum = 0;
            foreach (var item in results)
            {
                SelectedWorker.SalaryDetails.Add(item);
                sum += item.TotalSalary;
            }
            TotalSalary = sum;

        }

        private void AddApplication()
        {
            if (_dialog.ShowAddApplicationDialog()) LoadApplications();
        }

        private void DeleteApplication()
        {
            if (SelectedApplication == null)
            {
                _dialog.ShowMessage("Выберите заявление в таблице для удаления");
                return;
            }

            if (!_dialog.Confirm($"Удалить заявление №{SelectedApplication.AppId}?")) return;

            _appService.DeleteApplication(SelectedApplication.AppId);
            LoadApplications();
            SelectedApplication = null;
        }

        private void EditApplication()
        {
            if (SelectedApplication == null)
            {
                _dialog.ShowMessage("Выберите заявление в таблице, которое хотите отредактировать");
                return;
            }
            if (_dialog.ShowAddApplicationDialog(SelectedApplication)) LoadApplications();
        }

        private void LoadJobTitles()
        {
            JobTitles.Clear();
            AllJobTitles.Clear();
            foreach (var j in _userService.GetAllJobTitles())
            {
                JobTitles.Add(j);
                AllJobTitles.Add(j);
            }
        }

        private void AddJob()
        {
            if (_dialog.ShowAddJobDialog()) LoadJobTitles();
        }

        private void DeleteJob()
        {
            if (SelectedJobTitle == null) return;
            if (!_dialog.Confirm($"Удалить должность {SelectedJobTitle.Name}?")) return;

            try
            {
                _userService.DeleteJobTitle(SelectedJobTitle.Id);
                LoadJobTitles();
                SelectedJobTitle = null;
            }
            catch (Exception ex) 
            {
                _dialog.ShowMessage(ex.Message);
            }
        }

        private void SaveJob()
        {
            if (SelectedJobTitle == null) return;
            _userService.UpdateJobTitle(SelectedJobTitle.Id, EditJobName, EditJobRate);
            _dialog.ShowMessage("Должность сохранена");
            LoadJobTitles();
        }

        private void LoadWorktimes()
        {
            if (SelectedWorker == null) return;

            SelectedWorker.Worktimes.Clear();

            var wts = _userService.GetWorktimes(SelectedWorker.Id);
            foreach (var wt in wts)
            {
                SelectedWorker.Worktimes.Add(new WorktimeModel
                {
                    Id = wt.Id,
                    Date = wt.Date,
                    TimeIn = wt.TimeIn,
                    TimeOut = wt.TimeOut,
                    JobTitleId = wt.JobTitleId
                });
            }
        }

        private void AddWorktime()
        {
            if (SelectedWorker == null) return;
            if (AllJobTitles.Count == 0) LoadJobTitles();

            int jtId = AllJobTitles[0].Id;
            string jtName = AllJobTitles[0].Name;
            
            SelectedWorker.Worktimes.Add(new WorktimeModel
            {
                Id = 0,
                Date = DateTime.Now.Date,
                TimeIn = new TimeSpan(9, 0, 0),
                TimeOut = null,
                JobTitleId = jtId,
                JobTitleName = jtName
            });
        }

        private void DeleteWorktime()
        {
            if (SelectedWorker == null) return;

            if (SelectedWorktime == null)
            {
                _dialog.ShowMessage("Выберите смену в таблице для удаления");
                return;
            }

            SelectedWorker.Worktimes.Remove(SelectedWorktime);
            SelectedWorktime = null;

            SaveChanges();
        }

        private void GenerateReport()
        {
            if (ReportStartDate == null || ReportEndDate == null)
            {
                _dialog.ShowMessage("Выберите временной период");
                return;
            }

            var start = ReportStartDate.Value;
            var end = ReportEndDate.Value;
            var startUtc = DateTime.SpecifyKind(start.Date, DateTimeKind.Utc);
            var endUtc = DateTime.SpecifyKind(end.Date.AddDays(1).AddSeconds(-1), DateTimeKind.Utc);

            ReportData.Clear();
            var list = _userService.GetMonthlyReport(startUtc, endUtc);

            if (list.Count == 0)
            {
                _dialog.ShowMessage("За выбранный период нет данных");
                ReportTotalSum = 0;
                return;
            }

            double totalSum = 0;
            foreach (var item in list)
            {
                ReportData.Add(item);
                totalSum += item.TotalSalary;
            }
            ReportTotalSum = totalSum;
        }

        private void SavePdf()
        {
            if (ReportData.Count == 0)
            {
                _dialog.ShowMessage("Сначала сформируйте отчет");
                return;
            }

            if (ReportStartDate == null || ReportEndDate == null) return;
            var start = ReportStartDate.Value;
            var end = ReportEndDate.Value;

            if (!_dialog.SaveFileDialog()) return;
            var fileName = _dialog.FilePath;

            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header().Text($"Финансовый отчет с {start:dd.MM.yyyy} по {end:dd.MM.yyyy}").SemiBold().FontSize(20);

                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        column.Spacing(15);

                        foreach (var person in ReportData)
                        {
                            column.Item().Text(text =>
                            {
                                text.Span($"{person.FullName}").Bold().FontSize(14);
                                text.Span($" Итого: {person.TotalSalary:F2} руб.").Bold();
                            });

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
                                    header.Cell().Text("Должность").Bold().FontSize(12);
                                    header.Cell().Text("Часы").Bold().FontSize(12);
                                    header.Cell().Text("Ставка").Bold().FontSize(12);
                                    header.Cell().Text("Сумма").Bold().FontSize(12);
                                });

                                foreach (var job in person.Jobs)
                                {
                                    table.Cell().Text(job.JobTitle).FontSize(11);
                                    table.Cell().Text(job.Hours.ToString()).FontSize(11);
                                    table.Cell().Text(job.Rate.ToString()).FontSize(11);
                                    table.Cell().Text(job.TotalSalary.ToString("F2")).FontSize(11);
                                }
                            });
                        }
                    });
                });
            }).GeneratePdf(fileName);
        }

        private void LoadSpecialityReport()
        {
            FacultyReports.Clear();
            var list = _appService.GetSpecialityReport();

            foreach (var fac in list) FacultyReports.Add(fac);

            if (list.Count == 0) _dialog.ShowMessage("Нет данных для отчета");
        }

        private void SaveSpecialityPdf()
        {
            if (FacultyReports.Count == 0)
            {
                _dialog.ShowMessage("Сначала сформируйте отчет"); return;
            }

            if (!_dialog.SaveFileDialog()) return;
            var fileName = _dialog.FilePath;

            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header().Text("Проходящие по конкурсу").SemiBold().FontSize(20);

                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        column.Spacing(15);

                        foreach (var faculty in FacultyReports)
                        {
                            column.Item().Text(text =>
                            {
                                text.Span($"{faculty.FacultyName}").Bold().FontSize(16);
                            });

                            foreach (var spec in faculty.Specialities)
                            {
                                column.Item().Text(text =>
                                {
                                    text.Span($"{spec.SpecialityName}").Bold().FontSize(14);
                                    text.Span($" (План: {spec.PlanPlaces} мест)").FontSize(14);
                                });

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
                                        header.Cell().Text("ФИО").Bold().FontSize(12);
                                        header.Cell().Text("Баллы").Bold().FontSize(12);
                                        header.Cell().Text("Приоритет").Bold().FontSize(12);
                                    });

                                    foreach (var abit in spec.Abiturients)
                                    {
                                        table.Cell().Text(abit.FullName).FontSize(11);
                                        table.Cell().Text(abit.TotalScore.ToString()).FontSize(11);
                                        table.Cell().Text(abit.Priority.ToString()).FontSize(11);
                                    }
                                });
                            }
                        }
                    });
                });
            }).GeneratePdf(fileName);
        }

        private void SearchAbiturient()
        {
            FoundAbiturients.Clear();
            var list = _userService.SearchAbiturients(SearchText);
            foreach (var item in list)
            {
                FoundAbiturients.Add(item);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged(string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}