using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdmissionCommittee.Models
{
    public class JobTitleModel : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _Name = "";
        public string Name
        {
            get => _Name;
            set { _Name = value; OnPropertyChanged(nameof(Name)); }
        }

        private int _Rate;
        public int Rate
        {
            get => _Rate;
            set { _Rate = value; OnPropertyChanged(nameof(Rate)); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}