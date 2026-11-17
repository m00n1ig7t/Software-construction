using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using BLL.Services;
using AdmissionCommittee.Views;

namespace AdmissionCommittee.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private UserService _userService;
        private ApplicationService _appService;
        private CompetitionService _compService;

        public ICommand LoginAsSecretaryCommand { get; }
        public ICommand LoginAsAssistantCommand { get; }

        public LoginViewModel(UserService userService, ApplicationService appService, CompetitionService compService)
        {
            _userService = userService;
            _appService = appService;
            _compService = compService;

            LoginAsSecretaryCommand = new RelayCommand(_ => OpenMainWindow(true));
            LoginAsAssistantCommand = new RelayCommand(_ => OpenMainWindow(false));
        }

        private void OpenMainWindow(bool isSecretary)
        {
            var mainWindow = new MainWindow(isSecretary, _userService, _appService, _compService);
            mainWindow.Show();
            Application.Current.MainWindow?.Close();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}