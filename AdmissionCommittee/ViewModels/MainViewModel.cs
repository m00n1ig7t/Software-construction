using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using BLL.Services;     
using BLL.DTO;          
using AdmissionCommittee.Models;
using AdmissionCommittee.Views;
using AppDto = BLL.DTO.Application;


namespace AdmissionCommittee.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private UserService _userService;
        private readonly ApplicationService _appService;
        private readonly CompetitionService _compService;


        // переключение вкладок
        private string _activeTab = "Workers";
        public string ActiveTab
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
        public ObservableCollection<WorkerModel> Workers { get; set; } = new(); // список работников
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


        private DateTime? _startDate = DateTime.Now.AddDays(-30);
        public DateTime? StartDate { get => _startDate; set { _startDate = value; OnPropertyChanged(nameof(StartDate)); } }


        private DateTime? _endDate = DateTime.Now;
        public DateTime? EndDate { get => _endDate; set { _endDate = value; OnPropertyChanged(nameof(EndDate)); } }


        private decimal _totalSalary;
        public decimal TotalSalary { get => _totalSalary; set { _totalSalary = value; OnPropertyChanged(nameof(TotalSalary)); } }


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





        // вкладка должностм
        public ObservableCollection<JobTitleModel> JobTitles { get; set; } = new();
        private JobTitleModel _selectedJobTitle;
        public JobTitleModel SelectedJobTitle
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

        public ObservableCollection<JobTitleModel> AllJobTitles { get; set; } = new();







        // вкладка абитуриенты
        public ObservableCollection<ApplicationModel> Applications { get; set; } = new();
        private ApplicationModel _selectedApplication;
        public ApplicationModel SelectedApplication
        {
            get => _selectedApplication;
            set { _selectedApplication = value; OnPropertyChanged(nameof(SelectedApplication)); }
        }


        // вкладка конкурс
        public ObservableCollection<SpecialityModel> Specialities { get; set; } = new();
        public ObservableCollection<CompetitionItemModel> CompetitionList { get; set; } = new();
        private SpecialityModel _selectedSpeciality;
        public SpecialityModel SelectedSpeciality
        {
            get => _selectedSpeciality;
            set { _selectedSpeciality = value; OnPropertyChanged(nameof(SelectedSpeciality)); }
        }
        public ICommand LoadCompetitionCommand { get; }



        public MainViewModel(UserService userService, ApplicationService abitService, CompetitionService compService)
        {
            _userService = userService;
            _appService = abitService;
            _compService = compService;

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

            LoadWorkers();
        }

        public MainViewModel()
        {
        }

        private void LoadApplications()
        {
            Applications.Clear();
            var apps = _appService.GetAllApplications();

            foreach (var a in apps)
            {
                Applications.Add(new ApplicationModel
                {
                    AppId = a.AppId,
                    AbiturientId = a.AbiturientId,
                    SpecialityId = a.SpecialityId,
                    FullName = a.FullName,
                    Speciality = a.Speciality,
                    Score = a.Score,
                    Achievement = a.Achievement,
                    Priority = a.Priority
                });
            }
        }

        private void LoadSpecialities()
        {
            if (Specialities.Count > 0) return;
            var specs = _compService.GetAllSpecialities();
            foreach (var s in specs)
            {
                Specialities.Add(new SpecialityModel { Id = s.Id, Name = s.Name });
            }
            SelectedSpeciality = Specialities.FirstOrDefault();
        }

        private void LoadCompetition()
        {
            if (SelectedSpeciality == null) return;
            CompetitionList.Clear();
            var list = _compService.GetCompetition(SelectedSpeciality.Id);
            foreach (var item in list)
            {
                CompetitionList.Add(new CompetitionItemModel
                {
                    Place = item.Place,
                    FullName = item.FullName,
                    TotalScore = item.TotalScore,
                    Priority = item.Priority,  
                    Status = item.Status       
                });
            }
        }

        private void AddWorker()
        {
            var window = new AddWorkerWindow(_userService);
            window.Owner = System.Windows.Application.Current.MainWindow;
            if (window.ShowDialog() == true) LoadWorkers();
        }

        private void DeleteWorker()
        {
            if (SelectedWorker == null) return;
            var result = MessageBox.Show($"Удалить {SelectedWorker.FullName}?", "Подтверждение", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                _userService.DeleteWorker(SelectedWorker.Id);
                LoadWorkers();
                SelectedWorker = null;
            }
        }

        private void LoadWorkers()
        {
            int? currentId = SelectedWorker?.Id;

            Workers.Clear();
            var workersFromDb = _userService.GetAllWorkers();
            foreach (var w in workersFromDb)
            {
                string fullName = $"{w.last_name} {w.first_name}";
                if (!string.IsNullOrWhiteSpace(w.middle_name)) fullName += $" {w.middle_name}";
                Workers.Add(new WorkerModel { Id = w.id, FullName = fullName });
            }

            if (currentId.HasValue)
            {
                SelectedWorker = Workers.FirstOrDefault(w => w.Id == currentId.Value);
            }
        }

        private void SaveChanges()
        {
            if (SelectedWorker == null) return;
            try
            {
                var parts = EditFullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string lastName = parts.Length > 0 ? parts[0] : "";
                string firstName = parts.Length > 1 ? parts[1] : "";
                string middleName = parts.Length > 2 ? parts[2] : "";

                var wts = SelectedWorker.Worktimes.Select(w => new BLL.DTO.Worktime
                {
                    Id = w.Id,
                    Date = w.Date,
                    TimeIn = w.TimeIn,
                    TimeOut = w.TimeOut,
                    JobTitleId = w.JobTitleId,
                    JobTitleName = w.JobTitleName
                }).ToList();
                _userService.SaveWorkerData(SelectedWorker.Id, firstName, lastName, middleName, wts);

                LoadWorkers();
                LoadJobTitles();
                // перезагрузить смены
                LoadWorktimes();

                MessageBox.Show("Данные и смены сохранены", "Успех");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
            }
        }

        private void Calculate()
        {
            if (SelectedWorker == null) return;
            try
            {
                var start = StartDate ?? DateTime.Now.AddDays(-30);
                var end = EndDate ?? DateTime.Now;
                var startDefault = DateTime.SpecifyKind(start, DateTimeKind.Utc);
                var endDefault = DateTime.SpecifyKind(end, DateTimeKind.Utc);
                var results = _userService.CalculateSalary(SelectedWorker.Id, startDefault, endDefault);

                SelectedWorker.SalaryDetails.Clear();
                decimal sum = 0;
                foreach (var item in results)
                {
                    SelectedWorker.SalaryDetails.Add(new SalaryDetailModel
                    {
                        JobTitle = item.JobTitle,
                        Hours = item.Hours,
                        Salary = item.SalarySum
                    });
                    sum += item.SalarySum;
                }
                TotalSalary = sum;
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void AddApplication()
        {
            var window = new AddApplicationWindow(_appService, _compService);
            window.Owner = System.Windows.Application.Current.MainWindow;
            if (window.ShowDialog() == true) LoadApplications();
        }

        private void DeleteApplication()
        {
            if (SelectedApplication == null)
            {
                MessageBox.Show("Выберите заявление в таблице для удаления", "Внимание");
                return;
            }

            var result = MessageBox.Show($"Удалить заявление №{SelectedApplication.AppId}?", "Подтверждение", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _appService.DeleteApplication(SelectedApplication.AppId);
                    LoadApplications();
                    SelectedApplication = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка");
                }
            }
        }

        private void EditApplication()
        {
            if (SelectedApplication == null)
            {
                MessageBox.Show("Выберите заявление в таблице, которое хотите отредактировать", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dto = new AppDto
            {
                AppId = SelectedApplication.AppId,
                AbiturientId = SelectedApplication.AbiturientId,
                SpecialityId = SelectedApplication.SpecialityId,
                Speciality = SelectedApplication.Speciality,
                Priority = SelectedApplication.Priority,
                FullName = SelectedApplication.FullName,
                Score = SelectedApplication.Score,
                Achievement = SelectedApplication.Achievement
            };

            // открываем окно 
            var window = new AddApplicationWindow(_appService, _compService, dto);
            window.Owner = System.Windows.Application.Current.MainWindow;

            if (window.ShowDialog() == true)
            {
                LoadApplications();
            }
        }


        private void LoadJobTitles()
        {
            JobTitles.Clear();
            AllJobTitles.Clear(); 

            var jobs = _userService.GetAllJobTitles();
            foreach (var j in jobs)
            {
                var model = new JobTitleModel { 
                    Id = j.Id, 
                    Name = j.Name, 
                    Rate = j.Rate 
                };

                JobTitles.Add(model);     
                AllJobTitles.Add(model);   
            }
        }

        private void AddJob()
        {
            var window = new AddJobWindow(_userService);
            window.Owner = System.Windows.Application.Current.MainWindow;

            if (window.ShowDialog() == true)
            {
                LoadJobTitles();
            }
        }

        private void DeleteJob()
        {
            if (SelectedJobTitle == null) return;
            var result = MessageBox.Show($"Удалить должность {SelectedJobTitle.Name}?", "Подтверждение", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _userService.DeleteJobTitle(SelectedJobTitle.Id);
                    LoadJobTitles();
                    SelectedJobTitle = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Невозможно удалить", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void SaveJob()
        {
            if (SelectedJobTitle == null) return;
            try
            {
                _userService.UpdateJobTitle(SelectedJobTitle.Id, EditJobName, EditJobRate);
                MessageBox.Show("Должность сохранена", "Успех");
                LoadJobTitles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
            }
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
                    JobTitleId = wt.JobTitleId,
                    JobTitleName = wt.JobTitleName
                });
            }
        }

        private void AddWorktime()
        {
            if (SelectedWorker == null) return;

            if (AllJobTitles.Count == 0) LoadJobTitles();

            SelectedWorker.Worktimes.Add(new WorktimeModel
            {
                Id = 0,
                Date = DateTime.Now.Date,
                TimeIn = new TimeSpan(9, 0, 0),
                TimeOut = null,
                JobTitleId = AllJobTitles.FirstOrDefault()?.Id ?? 1,
                JobTitleName = AllJobTitles.FirstOrDefault()?.Name ?? ""
            });
        }

        private void DeleteWorktime()
        {
            if (SelectedWorker == null) return;

            if (SelectedWorktime == null)
            {
                MessageBox.Show("Выберите смену в таблице для удаления", "Внимание");
                return;
            }

            SelectedWorker.Worktimes.Remove(SelectedWorktime);
            SelectedWorktime = null; 
            
            SaveChanges(); 
        }



        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}