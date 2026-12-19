using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using BLL.Services;

namespace AdmissionCommittee.ViewModels
{
    public class AddWorkerViewModel : INotifyPropertyChanged
    {
        private UserService _userService;

        private string firstName = "";
        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; OnPropertyChanged("FirstName"); }
        }

        private string lastName = "";
        public string LastName
        {
            get { return lastName; }
            set { lastName = value; OnPropertyChanged("LastName"); }
        }

        private string middleName = "";
        public string MiddleName
        {
            get { return middleName; }
            set { middleName = value; OnPropertyChanged("MiddleName"); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public event Action<bool>? RequestClose;

        public AddWorkerViewModel(UserService userService)
        {
            _userService = userService;
            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => RequestClose?.Invoke(false));
        }

        private void Save()
        {
            try
            {
                var middle = string.IsNullOrWhiteSpace(MiddleName) ? null : MiddleName.Trim();
                _userService.RegisterWorker(FirstName, LastName, middle);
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