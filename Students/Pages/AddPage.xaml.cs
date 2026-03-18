using Microsoft.Win32;
using Students.Classes;
using Students.DBModel;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для AddPage.xaml
    /// </summary>
    public partial class AddPage : Page
    {
        private Student st;
        private Login_Password_Stud lp;
        public AddPage()
        {
            InitializeComponent();
            st = new Student();
            lp = new Login_Password_Stud();
            LoadGroups();
            GenerationLogin(6);
            GenerationPassword(8);
        }

        private void btnAddImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "JPEG Files (*.jpg)|*.jpg|PNG Files (*.png)|*.png|JPG Files (*.jpg)|*.jpg|GIF Files (*.gif)|*.gif";
            if (openFileDialog.ShowDialog().GetValueOrDefault())
            {
                st.Photo = File.ReadAllBytes(openFileDialog.FileName);
                MemoryStream byteStream = new MemoryStream(st.Photo);
                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.StreamSource = byteStream;
                image.EndInit();
                imgPicture.Source = image;
            }
        }
        private void LoadGroups()
        {
            try
            {
                if (Connected.connect == null)
                {
                    MessageBox.Show("Ошибка подключения к базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                var groups = Connected.connect.Group.ToList();

                if (groups.Count == 0)
                {
                    MessageBox.Show("В базе данных нет групп! Сначала добавьте группы.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                cmbGroup.ItemsSource = groups;
                cmbGroup.DisplayMemberPath = "Number";
                cmbGroup.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке групп: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void cmbGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var group = cmbGroup.SelectedItem as Group;
            if (group != null)
            {
                var specialty = Connected.connect.Speciality
                    .Where(x => x.ID_Speciality == group.ID_Speciality)
                    .FirstOrDefault();

                if (specialty != null)
                {
                    tbSpec.Text = specialty.Name_Speciality;
                }
                else
                {
                    tbSpec.Text = "Не указана";
                }
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (st == null)
                {
                    MessageBox.Show("Ошибка: объект студента не инициализирован", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    st = new Student();
                }
                if (lp == null)
                {
                    MessageBox.Show("Ошибка: объект логина/пароля не инициализирован", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    lp = new Login_Password_Stud();
                }
                st.Surname = tbSurname.Text.Trim();
                st.Name = tbName.Text.Trim();
                st.Patronumic = tbPatronumic.Text.Trim();
                if (DateTime.TryParse(dpBirthday.Text, out DateTime birthDate))
                {
                    st.Date_Birthday = birthDate;
                }
                else
                {
                    MessageBox.Show("Неверный формат даты! Используйте формат ДД.ММ.ГГГГ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                var selectedGroup = cmbGroup.SelectedItem as Group;
                if (selectedGroup == null)
                {
                    MessageBox.Show("Выберите группу!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                st.ID_Group = selectedGroup.ID_Group;
                lp.Login = tbLogin.Text.Trim();
                lp.Password = tbPassword.Text.Trim();
                if (Connected.connect == null)
                {
                    MessageBox.Show("Ошибка подключения к базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                Connected.connect.Login_Password_Stud.Add(lp);
                Connected.connect.SaveChanges();
                st.ID_Log_Pass_Stud = lp.ID_Log_Pass_Stud;
                Connected.connect.Student.Add(st);
                Connected.connect.SaveChanges();
                MessageBox.Show($"Студент {tbSurname.Text} {tbName.Text} {tbPatronumic.Text} успешно добавлен!", "Добавление записи", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new StudentsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}\n\nДетали: {ex.InnerException?.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private string GenerationLogin(int lenght)
        {
            Random random = new Random();
            for (int i = 0; i < 3; i++)
            {
                tbLogin.Text = random.Next(100, 1000).ToString();
            }
            return tbLogin.Text;
        }
        private string GenerationPassword(int lenght)
        {
            Random random = new Random();
            for (int i = 0; i < 3; i++)
            {
                tbPassword.Text = random.Next(0, 1000).ToString();
            }
            return tbPassword.Text;
        }
    }
}
