using Students.Classes;
using Students.DBModel;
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

namespace Students.Pages
{
    /// <summary>
    /// Логика взаимодействия для StudentsPage.xaml
    /// </summary>
    public partial class StudentsPage : Page
    {
        public StudentsPage()
        {
            InitializeComponent();
            lvStudents.ItemsSource = Connected.connect.Student.ToList();
            Refresh();
        }

        private void btnDelete_Click_1(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                return;
            }
            else
            {
                var studs = (sender as Button).DataContext as Student;
                if (studs != null)
                {
                    Connected.connect.Student.Remove(studs);
                    Connected.connect.SaveChanges();
                    Refresh();
                    MessageBox.Show($"Студент {studs.Surname} {studs.Name} {studs.Patronumic} отчислен", "Отчисление", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var edit = (sender as Button).DataContext as Student;
            NavigationService.Navigate(new EditPage(edit));
        }
        public void Refresh()
        {
            lvStudents.ItemsSource = null;
            lvStudents.ItemsSource = Connected.connect.Student.ToList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddPage());
        }
    }
}
