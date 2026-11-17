using System.Windows;
using BLL.Services;
using BLL.DTO;
using AdmissionCommittee.ViewModels;

namespace AdmissionCommittee.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(bool isSecretary, UserService userService, ApplicationService abitService, CompetitionService compService)
        {
            InitializeComponent();
            DataContext = new MainViewModel(userService, abitService, compService);

            if (isSecretary)
            {
                Title = "Приемная комиссия | Работодатель";
                SecretaryPanel.Visibility = Visibility.Visible;
                AssistantPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                Title = "Приемная комиссия | Работник";
                SecretaryPanel.Visibility = Visibility.Collapsed;
                AssistantPanel.Visibility = Visibility.Visible;
            }
        }
    }
}