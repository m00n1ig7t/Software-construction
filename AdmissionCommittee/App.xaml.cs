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
                Shutdown();
                return;
            }

            try
            {
                using var db = new ACDbContext();
                if (!db.Database.CanConnect())
                {
                    MessageBox.Show("Нет подключения к базе данных", "Ошибка");
                    Shutdown();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных: " + ex.Message, "Ошибка");
                Shutdown();
                return;
            }

            var userService = new UserService();
            var appService = new ApplicationService();
            var compService = new CompetitionService();

            var mainWindow = new MainWindow(userService, appService, compService);
            mainWindow.Show();
        }
    }
}