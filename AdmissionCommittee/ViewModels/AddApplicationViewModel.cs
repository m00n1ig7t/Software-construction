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
        private int? _editAppId; // флаг если null то добавление, иначе редактирование


        // для выпадающих списков
        public List<AppDto> Abiturients { get; set; } = new();
        public List<Speciality> Specialities { get; set; } = new();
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

        public string WindowTitle => _editAppId == null ? "Новое заявление" : "Редактирование заявления";

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public event Action<bool>? RequestClose;

        // добавить заявление
        public AddApplicationViewModel(ApplicationService appService, CompetitionService compService)
        {
            _appService = appService;
            _compService = compService;
            Abiturients = _appService.GetAllAbiturients();
            Specialities = _compService.GetAllSpecialities();

            Priorities = new List<int> { 1, 2 };

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => RequestClose?.Invoke(false));
        }

        // изменить заявление
        public AddApplicationViewModel(ApplicationService appService, CompetitionService compService, AppDto appToEdit) : this(appService, compService)
        {
            _editAppId = appToEdit.AppId;
            SelectedAbiturient = Abiturients.Find(a => a.AppId == appToEdit.AbiturientId);
            SelectedSpeciality = Specialities.Find(s => s.Id == appToEdit.SpecialityId);
            SelectedPriority = appToEdit.Priority;
        }

        private void Save()
        {
            if (SelectedAbiturient == null || SelectedSpeciality == null)
            {
                MessageBox.Show("Выберите абитуриента и специальность", "Внимание");
                return;
            }
            try
            {
                if (_editAppId == null) _appService.AddApplication(SelectedAbiturient.AppId, SelectedSpeciality.Id, SelectedPriority);
                else _appService.UpdateApplication(_editAppId.Value, SelectedAbiturient.AppId, SelectedSpeciality.Id, SelectedPriority);
                RequestClose?.Invoke(true);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged(string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}