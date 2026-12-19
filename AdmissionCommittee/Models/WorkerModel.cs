using BLL.DTO;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace AdmissionCommittee.Models
{
    public class WorkerModel : INotifyPropertyChanged
    {
        private int id;
        private string fullName = "";

        public int Id
        {
            get { return id; }
            set { id = value; OnPropertyChanged("Id"); }
        }
        public string FullName
        {
            get { return fullName; }
            set { fullName = value; OnPropertyChanged("FullName"); }
        }

        public ObservableCollection<Salary> SalaryDetails { get; set; } = new();
        public ObservableCollection<WorktimeModel> Worktimes { get; set; } = new();

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged(string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }

    public class WorktimeModel : INotifyPropertyChanged
    {
        private int id;
        private DateTime date;
        private TimeSpan timeIn;
        private TimeSpan? timeOut;
        private int jobTitleId;
        private string jobTitleName = "";

        public int Id
        {
            get { return id; }
            set { id = value; OnPropertyChanged("Id"); }
        }
        public DateTime Date
        {
            get { return date; }
            set { date = value; OnPropertyChanged("Date"); }
        }
        public TimeSpan TimeIn
        {
            get { return timeIn; }
            set { timeIn = value; OnPropertyChanged("TimeIn"); }
        }
        public TimeSpan? TimeOut
        {
            get { return timeOut; }
            set { timeOut = value; OnPropertyChanged("TimeOut"); }
        }
        public int JobTitleId
        {
            get { return jobTitleId; }
            set { jobTitleId = value; OnPropertyChanged("JobTitleId"); }
        }
        public string JobTitleName
        {
            get { return jobTitleName; }
            set { jobTitleName = value; OnPropertyChanged("JobTitleName"); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged(string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}