using System.Windows;
using AdmissionCommittee.ViewModels;
using BLL.Services;
using BLL.DTO;

namespace AdmissionCommittee.Views 
{
    public partial class LoginWindow : Window
    {
        public LoginWindow(LoginViewModel viewModel) 
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}