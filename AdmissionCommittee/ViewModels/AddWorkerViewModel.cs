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

        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string MiddleName { get; set; } = "";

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
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}