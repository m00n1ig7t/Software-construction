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

        public string JobName { get; set; } = "";
        public string JobRateStr { get; set; } = "";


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
                MessageBox.Show("ставка может быть больше или равна 0", "Ошибка");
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
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}