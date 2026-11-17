using System.Configuration;
using System.Windows;
using BLL.Services;
using AdmissionCommittee.ViewModels;
using AdmissionCommittee.Views;

namespace AdmissionCommittee
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var connStr = ConfigurationManager.ConnectionStrings["AСDb"]?.ConnectionString;
            if (string.IsNullOrEmpty(connStr))
            {
                MessageBox.Show("Ошибка: Не удалось найти строку подключения", "Ошибка");
                Application.Current.Shutdown();
                return;
            }

            var userService = new UserService();
            var appService = new ApplicationService();
            var compService = new CompetitionService();

            var loginViewModel = new LoginViewModel(userService, appService, compService);
            var loginWindow = new LoginWindow(loginViewModel);
            loginWindow.Show();
        }
    }
}