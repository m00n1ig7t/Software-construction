using System.Windows;
using BLL.Services;
using BLL.DTO;
using AdmissionCommittee.ViewModels;

namespace AdmissionCommittee.Views
{
    public partial class AddWorkerWindow : Window
    {
        public AddWorkerWindow(UserService userService)
        {
            InitializeComponent();

            var vm = new AddWorkerViewModel(userService);
            vm.RequestClose += result =>
            {
                DialogResult = result;
                Close();
            };
            DataContext = vm;
        }
    }
}