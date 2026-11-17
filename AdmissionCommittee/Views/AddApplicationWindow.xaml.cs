using System.Windows;
using BLL.Services;
using AdmissionCommittee.ViewModels;
using AppDto = BLL.DTO.Application;

namespace AdmissionCommittee.Views
{
    public partial class AddApplicationWindow : Window
    {
        public AddApplicationWindow(ApplicationService appService, CompetitionService compService)
        {
            InitializeComponent();
            var vm = new AddApplicationViewModel(appService, compService);
            SetupViewModel(vm);
        }

        public AddApplicationWindow(ApplicationService appService, CompetitionService compService, AppDto appToEdit)
        {
            InitializeComponent();
            var vm = new AddApplicationViewModel(appService, compService, appToEdit);
            SetupViewModel(vm);
        }

        private void SetupViewModel(AddApplicationViewModel vm)
        {
            vm.RequestClose += result => { DialogResult = result; Close(); };
            DataContext = vm;
        }
    }
}