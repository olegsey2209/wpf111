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
    /// Логика взаимодействия для DoctorsPage.xaml
    /// </summary>
    public partial class DoctorsPage :Page
    {
       
        public DoctorsPage ()
        {
            InitializeComponent( );
            DataContext = Application.Current.MainWindow;

        }
        private void CreatePatient_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreatePac());
        }

        private void StartAppointment_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Priem());
        }

        private void EditPatient_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new IzmPac());
        }

    }
}
