using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using BLL.Services;

namespace AdmissionCommittee.ViewModels
{
    public class AddJobViewModel : INotifyPropertyChanged
    {
        private readonly UserService _userService;

        private string jobName = "";
        public string JobName
        {
            get { return jobName; }
            set { jobName = value; OnPropertyChanged("JobName"); }
        }

        private string jobRateStr = "";
        public string JobRateStr
        {
            get { return jobRateStr; }
            set { jobRateStr = value; OnPropertyChanged("JobRateStr"); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public event Action<bool>? RequestClose;

        public AddJobViewModel(UserService userService)
        {
            _userService = userService;
            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => RequestClose?.Invoke(false));
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(JobName))
            {
                MessageBox.Show("Введите название должности", "Внимание");
                return;
            }

            if (!int.TryParse(JobRateStr, out int rate) || rate < 0)
            {
                MessageBox.Show("Cтавка может быть больше или равна 0", "Ошибка");
                return;
            }

            try
            {
                _userService.AddJobTitle(JobName, rate);
                RequestClose?.Invoke(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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