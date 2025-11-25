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
    /// Логика взаимодействия для IzmPac.xaml
    /// </summary>
    public partial class IzmPac : Page
    {
        public Pacient _editingPacient = new Pacient();

        public IzmPac()
        {
            InitializeComponent();
            DataContext = _editingPacient;
        }
        private void SearchPatient_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;

            if (!int.TryParse(SearchPatientId.Text, out int patientId))
            {
                MessageBox.Show("Введите корректный ID пациента!");
                return;
            }

            var pacient = mainWindow.Pacients.FirstOrDefault(p => p.Id == patientId);
            if (pacient == null)
            {
                MessageBox.Show("Пациент не найден!");
                return;
            }

        
            _editingPacient.Id = pacient.Id;
            _editingPacient.LastName = pacient.LastName;
            _editingPacient.Name = pacient.Name;
            _editingPacient.MiddleName = pacient.MiddleName;
            _editingPacient.Birthday = pacient.Birthday;
            _editingPacient.PhoneNumber = pacient.PhoneNumber;
            _editingPacient.AppointmentStories = pacient.AppointmentStories;

          
            mainWindow.SelectedPacient = pacient;

            MessageBox.Show($"Пациент {pacient.LastName} {pacient.Name} найден!");
        }

        private void SaveIzm_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;

            if (mainWindow.SelectedPacient == null)
            {
                MessageBox.Show("Сначала найдите пациента!");
                return;
            }

         
            mainWindow.SelectedPacient.LastName = _editingPacient.LastName;
            mainWindow.SelectedPacient.Name = _editingPacient.Name;
            mainWindow.SelectedPacient.MiddleName = _editingPacient.MiddleName;
            mainWindow.SelectedPacient.Birthday = _editingPacient.Birthday;
            mainWindow.SelectedPacient.PhoneNumber = _editingPacient.PhoneNumber;

            try
            {
                mainWindow.SavePacient(mainWindow.SelectedPacient);
                MessageBox.Show("Изменения сохранены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void DeletePatient_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;

            if (mainWindow.SelectedPacient == null)
            {
                MessageBox.Show("Сначала найдите пациента!");
                return;
            }

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить пациента {mainWindow.SelectedPacient.LastName} {mainWindow.SelectedPacient.Name}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    mainWindow.DeletePacient(mainWindow.SelectedPacient);
                    mainWindow.SelectedPacient = null;

                    _editingPacient = new Pacient();
                    DataContext = _editingPacient;
                    SearchPatientId.Text = "";

                    MessageBox.Show("Пациент удален!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}");
                }
            }
        }
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void SearchPatientId_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

    }
}
