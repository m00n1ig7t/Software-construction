using System.Windows;
using BLL.Services;
using AdmissionCommittee.ViewModels;
using AppDto = BLL.DTO.Application;

namespace AdmissionCommittee.Views
{
    public partial class AddApplicationWindow : Window
    {
        public AddApplicationWindow(ApplicationService appService, CompetitionService compService, UserService userService)
        {
            InitializeComponent();
            var vm = new AddApplicationViewModel(appService, compService, userService);
            SetupViewModel(vm);
        }

        public AddApplicationWindow(ApplicationService appService, CompetitionService compService, UserService userService, AppDto app)
        {
            InitializeComponent();
            var vm = new AddApplicationViewModel(appService, compService, userService, app);
            SetupViewModel(vm);
        }

        private void SetupViewModel(AddApplicationViewModel vm)
        {
            vm.RequestClose += result => { DialogResult = result; Close(); };
            DataContext = vm;
        }
    }
}