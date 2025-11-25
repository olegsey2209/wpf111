using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.IO;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace WpfApp888.Pages
{
    /// <summary>
    /// Логика взаимодействия для Vhod.xaml
    /// </summary>
    public partial class Vhod :Page
    {
        public Doctor dd = new Doctor();
        public Vhod ()
        {
            InitializeComponent( );
            DataContext = dd;
            
        }
        private void LoginDoctor_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(DoctorIdInput.Text, out int id))
            {
                MessageBox.Show("Введите ID цифрами!");
                return;
            }
  
            string filePath = Path.Combine("Doctors", $"D_{id}.json");

            if (!File.Exists(filePath))
            {
                MessageBox.Show($"Доктор не найден! Ищем файл: {Path.GetFullPath(filePath)}");
                return;
            }

            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            var doctor = JsonSerializer.Deserialize<Doctor>(File.ReadAllText(filePath), jsonOptions);

            if (doctor != null && doctor.Password == DoctorPasswordInput.Text)
            {
                var mainWindow = (MainWindow)Application.Current.MainWindow;
                mainWindow.CurrentDoctor = doctor;

                MessageBox.Show($"Добро пожаловать, {doctor.LastName} {doctor.Name}!");
                NavigationService.Navigate(new DoctorsPage());
            }
            else
            {
                MessageBox.Show("Неверный пароль!");
            }
        }

        private void RegisterDoctorVhod_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Registr());
        }
    }

    }

