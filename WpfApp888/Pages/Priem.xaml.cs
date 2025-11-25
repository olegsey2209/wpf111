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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp888.Pages
{
    /// <summary>
    /// Логика взаимодействия для Priem.xaml
    /// </summary>
    public partial class Priem : Page
    {
        public AppointmentStory _newAppointment = new AppointmentStory();

        public Priem()
        {
            InitializeComponent();
            DataContext = Application.Current.MainWindow;

        }
        private void AddPriem_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;

            if (mainWindow.SelectedPacient == null)
            {
                MessageBox.Show("Выберите пациента!");
                return;
            }

            
            string date = ((TextBox)FindName("AppointmentDate"))?.Text ?? "";

            if (string.IsNullOrWhiteSpace(date))
            {
                MessageBox.Show("Введите дату визита!");
                return;
            }

            var newAppointment = new AppointmentStory
            {
                Date = date,
                DoctorId = mainWindow.CurrentDoctor.Id,
                Diagnosis = ((TextBox)FindName("AppointmentDiagnosis"))?.Text ?? "",
                Recomendations = ((TextBox)FindName("AppointmentRecomendations"))?.Text ?? ""
            };

            mainWindow.SelectedPacient.AppointmentStories.Add(newAppointment);
            mainWindow.SavePacient(mainWindow.SelectedPacient);

            
            ((TextBox)FindName("AppointmentDate")).Text = "";
            ((TextBox)FindName("AppointmentDiagnosis")).Text = "";
            ((TextBox)FindName("AppointmentRecomendations")).Text = "";

            MessageBox.Show("Прием добавлен!");

        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
