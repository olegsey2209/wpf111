using System.Collections.ObjectModel;
using System.IO;
using System.Numerics;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace WpfApp888
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow :Window
    {
        public ObservableCollection<Doctor> Doctors { get; set; } = new();
        public ObservableCollection<Pacient> Pacients { get; set; } = new();
        public Doctor CurrentDoctor { get; set; } = new();
        public Pacient? SelectedPacient { get; set; }
        public AppointmentStory? SelectedAppointment { get; set; } 

        private readonly string doctorsPath = "Doctors";
        private readonly string patientsPath = "Patients";

        private readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };


        public MainWindow ()
        {
            InitializeComponent( );

            Directory.CreateDirectory(doctorsPath);
            Directory.CreateDirectory(patientsPath);

            LoadDoctors();
            LoadPacients();

            DataContext = this;
            MainFrame.Navigate(new Pages.Vhod());
        }
        private void LoadDoctors()
        {
            Doctors.Clear();
            foreach (var file in Directory.GetFiles(doctorsPath, "D_*.json"))
            {
                try
                {
                    var json = File.ReadAllText(file);
                    var doctor = JsonSerializer.Deserialize<Doctor>(json, jsonOptions);
                    if (doctor != null)
                        Doctors.Add(doctor);
                }
                catch (Exception ex)
                {
                   
                }
            }
        }
        private void LoadPacients()
        {
            Pacients.Clear();
            foreach (var file in Directory.GetFiles(patientsPath, "P_*.json"))
            {
                var pacient = JsonSerializer.Deserialize<Pacient>(File.ReadAllText(file), jsonOptions);
                if (pacient != null)
                    Pacients.Add(pacient);
            }
        }

        public int GenerateId(int digits)
        {
            Random rand = new Random();
            int min = (int)Math.Pow(10, digits - 1);
            int max = (int)Math.Pow(10, digits) - 1;
            return rand.Next(min, max);
        }

        public void SaveDoctor(Doctor doctor)
        {
            string filePath = Path.Combine(doctorsPath, $"D_{doctor.Id}.json");

      
            string json = JsonSerializer.Serialize(doctor, jsonOptions);
            File.WriteAllText(filePath, json);

            LoadDoctors();
        }

        public void SavePacient(Pacient pacient)
        {
            string filePath = Path.Combine(patientsPath, $"P_{pacient.Id}.json");
            File.WriteAllText(filePath, JsonSerializer.Serialize(pacient, jsonOptions));
            LoadPacients();
        }

        public void DeletePacient(Pacient pacient)
        {
            string filePath = Path.Combine(patientsPath, $"P_{pacient.Id}.json");
            if (File.Exists(filePath))
                File.Delete(filePath);
            LoadPacients();
        }
        private void ChangeTheme_Click (object sender, RoutedEventArgs e)
        {
            ThemeHelper.Toggle( );
        }


    }
}