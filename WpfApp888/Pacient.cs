using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp888
{
    public class Pacient :INotifyPropertyChanged
    {
        private int _id = 0;
        private string _name = "";
        private string _lastName = "";
        private string _middleName = "";
        private string _birthday ="";
        private string _phoneNumber = "";
        private ObservableCollection<AppointmentStory> _appointmentStories = new();

        public int Id
        {
            get => _id;
            set { if (_id != value) { _id = value; OnPropertyChanged(); } }
        }

        public string Name
        {
            get => _name;
            set { if (_name != value) { _name = value; OnPropertyChanged(); } }
        }

        public string LastName
        {
            get => _lastName;
            set { if (_lastName != value) { _lastName = value; OnPropertyChanged(); } }
        }

        public string MiddleName
        {
            get => _middleName;
            set { if (_middleName != value) { _middleName = value; OnPropertyChanged(); } }
        }

        public string Birthday
        {
            get => _birthday;
            set { if (_birthday != value) { _birthday = value; OnPropertyChanged(); } }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set { if (_phoneNumber != value) { _phoneNumber = value; OnPropertyChanged(); } }
        }

        public ObservableCollection<AppointmentStory> AppointmentStories
        {
            get => _appointmentStories;
            set { if (_appointmentStories != value) { _appointmentStories = value; OnPropertyChanged(); } }
        }
     

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? prop = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
