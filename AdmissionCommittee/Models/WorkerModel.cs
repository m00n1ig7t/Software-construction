using System.Collections.ObjectModel;
using System.ComponentModel;

namespace AdmissionCommittee.Models
{
    public class WorkerModel : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string MiddleName { get; set; } = "";

        public ObservableCollection<SalaryDetailModel> SalaryDetails { get; set; } = new();

        public ObservableCollection<WorktimeModel> Worktimes { get; set; } = new();



        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
    }

    public class SalaryDetailModel
    {
        public string JobTitle { get; set; } = "";
        public int Hours { get; set; }
        public decimal Salary { get; set; }
    }


    public class WorktimeModel
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan TimeIn { get; set; }
        public TimeSpan? TimeOut { get; set; }

        public int JobTitleId { get; set; }
        public string JobTitleName { get; set; } = "";
    }
}