using AdmissionCommittee.ViewModels;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AdmissionCommittee.Views
{
    public partial class AddJobWindow : Window
    {
        public AddJobWindow(UserService userService)
        {
            InitializeComponent();

            var vm = new AddJobViewModel(userService);
            vm.RequestClose += result =>
            {
                DialogResult = result;
                Close();
            };
            DataContext = vm;
        }
    }
}
