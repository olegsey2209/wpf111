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
    /// Логика взаимодействия для CreatePac.xaml
    /// </summary>
    public partial class CreatePac : Page
    {
        private Pacient _newPacient = new();

        public CreatePac()
        {
            InitializeComponent();
            DataContext = _newPacient;

        }

        private void AddPatient_Click2(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;

          
            _newPacient.Id = mainWindow.GenerateId(7);
            mainWindow.SavePacient(_newPacient);

            MessageBox.Show($"Пациент создан! ID: {_newPacient.Id}");
            NavigationService.GoBack();
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

    }
}
