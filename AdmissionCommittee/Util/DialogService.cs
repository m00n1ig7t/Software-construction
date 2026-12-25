using Microsoft.Win32;
using System.Windows;
using BLL.Services;
using AdmissionCommittee.Views;
using dto = BLL.DTO.Application;

namespace AdmissionCommittee.Services
{
    public class DialogService
    {
        private readonly UserService _userService;
        private readonly ApplicationService _appService;
        private readonly CompetitionService _compService;

        public string FilePath { get; set; }

        public DialogService(UserService userService, ApplicationService appService, CompetitionService compService)
        {
            _userService = userService;
            _appService = appService;
            _compService = compService;
        }

        public bool OpenFileDialog()
        {
            var dlg = new OpenFileDialog();
            if (dlg.ShowDialog() == true)
            {
                FilePath = dlg.FileName;
                return true;
            }
            return false;
        }

        public bool SaveFileDialog(string fileName)
        {
            var dlg = new SaveFileDialog
            {
                FileName = fileName,
                Filter = "PDF Files|*.pdf",
                DefaultExt = ".pdf"
            };
            if (dlg.ShowDialog() == true)
            {
                FilePath = dlg.FileName;
                return true;
            }
            return false;
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        private static Window? Owner => Application.Current.MainWindow;

        public bool ShowAddWorkerDialog()
        {
            var w = new AddWorkerWindow(_userService) { Owner = Owner };
            return w.ShowDialog() == true;
        }

        public bool ShowAddApplicationDialog(dto app = null)
        {
            Window w;
            if (app == null) w = new AddApplicationWindow(_appService, _compService, _userService);
            else w = new AddApplicationWindow(_appService, _compService, _userService, app);

            w.Owner = Owner;
            return w.ShowDialog() == true;
        }
        public bool ShowAddJobDialog()
        {
            var w = new AddJobWindow(_userService) { Owner = Owner };
            return w.ShowDialog() == true;
        }

        public bool Confirm(string message)
        {
            return MessageBox.Show(message, "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes;
        }
    }
}