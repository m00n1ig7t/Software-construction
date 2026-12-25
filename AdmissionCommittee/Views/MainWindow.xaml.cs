using AdmissionCommittee.Services;
using AdmissionCommittee.ViewModels;
using BLL.DTO;
using BLL.Services;
using System.Windows;
using AdmissionCommittee.Util;

namespace AdmissionCommittee.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(UserService userService, ApplicationService abitService, CompetitionService compService)
        {
            InitializeComponent();
            var dialogService = new DialogService(userService, abitService, compService);
            var pdfService = new PdfService(dialogService);
            DataContext = new MainViewModel(userService, abitService, compService, dialogService, pdfService);
        }
    }
}