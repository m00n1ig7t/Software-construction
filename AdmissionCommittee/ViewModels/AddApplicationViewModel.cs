using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using BLL.Services;
using BLL.DTO;
using AppDto = BLL.DTO.Application;

namespace AdmissionCommittee.ViewModels
{
    public class AddApplicationViewModel : INotifyPropertyChanged
    {
        private ApplicationService _appService;
        private CompetitionService _compService;
        private UserService _userService;
        private int? _editAppId; // флаг если null то добавление, иначе редактирование


        // для выпадающих списков
        public List<AppDto> Abiturients { get; set; } = new();
        public List<Speciality> Specialities { get; set; } = new();
        public List<User> Secretaries { get; set; } = new();

        private List<int> _priorities = new();
        public List<int> Priorities { get => _priorities; set { _priorities = value; OnPropertyChanged(nameof(Priorities)); } }

        // выбранные значения
        private AppDto selectedAbiturient;
        public AppDto SelectedAbiturient
        {
            get { return selectedAbiturient; }
            set { selectedAbiturient = value; OnPropertyChanged("SelectedAbiturient"); }
        }

        private int selectedPriority = 1;
        public int SelectedPriority
        {
            get { return selectedPriority; }
            set { selectedPriority = value; OnPropertyChanged("SelectedPriority"); }
        }

        private Speciality selectedSpeciality;
        public Speciality SelectedSpeciality
        {
            get { return selectedSpeciality; }
            set { selectedSpeciality = value; OnPropertyChanged("SelectedSpeciality"); }
        }

        private User selectedUser;
        public User SelectedUser
        {
            get { return selectedUser; }
            set { selectedUser = value; OnPropertyChanged("SelectedUser"); }
        }

        public string WindowTitle => _editAppId == null ? "Новое заявление" : "Редактирование заявления";

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public event Action<bool>? RequestClose;

        // добавить заявление
        public AddApplicationViewModel(ApplicationService appService, CompetitionService compService, UserService userService)
        {
            _appService = appService;
            _compService = compService;
            _userService = userService;

            Abiturients = _appService.GetAllAbiturients();
            Specialities = _compService.GetAllSpecialities();
            Secretaries = _userService.GetSecr();

            Priorities = new List<int> { 1, 2 };

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => RequestClose?.Invoke(false));
        }

        // изменить заявление
        public AddApplicationViewModel(ApplicationService appService, CompetitionService compService, UserService userService, AppDto app) : this(appService, compService, userService)
        {
            _editAppId = app.AppId;
            SelectedAbiturient = Abiturients.Find(a => a.AppId == app.AbiturientId);
            SelectedSpeciality = Specialities.Find(s => s.Id == app.SpecialityId);
            SelectedPriority = app.Priority;

            if (app.UserId.HasValue) SelectedUser = Secretaries.FirstOrDefault(s => s.id == app.UserId.Value);
        }

        private void Save()
        {
            if (_editAppId == null) _appService.AddApplication(SelectedAbiturient.AppId, SelectedSpeciality.Id, SelectedPriority, SelectedUser.id);
            else _appService.UpdateApplication(_editAppId.Value, SelectedAbiturient.AppId, SelectedSpeciality.Id, SelectedPriority, SelectedUser.id);
            RequestClose?.Invoke(true);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged(string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}