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
    /// Логика взаимодействия для EditPage.xaml
    /// </summary>
    public partial class EditPage : Page
    {
        Student stud;
        public EditPage(Student _stud)
        {
            InitializeComponent();
            stud = _stud;
            this.DataContext = stud;
            cmbGroup.ItemsSource = Connected.connect.Group.ToList();
        }

        private void cmbGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var group = cmbGroup.SelectedItem as Group;
            if (group != null)
            {
                tbNumber.Text = group.Number;
                tbSpec.Text = Connected.connect.Speciality.Where(x => x.ID_Speciality == group.ID_Speciality).FirstOrDefault().Name_Speciality;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var student = Connected.connect.Student.Where(x => x.ID_Stud == stud.ID_Stud).FirstOrDefault();
            student.Surname = tbSurname.Text;
            student.Name = tbName.Text;
            student.Patronumic = tbPatronumic.Text;
            student.ID_Group = ((Group)cmbGroup.SelectedItem).ID_Group;
            Connected.connect.SaveChanges();
            MessageBox.Show("Изменения сохранены", "Изменение данных", MessageBoxButton.OK, MessageBoxImage.Information);
            NavigationService.Navigate(new StudentsPage());
        }

        private void btnBack_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}

