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

                Title = "Приемная комиссия";
                SecretaryPanel.Visibility = Visibility.Visible;
                AssistantPanel.Visibility = Visibility.Collapsed;
        }
    }
}