using Microsoft.Win32;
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
using Test_228.Classes;
using Test_228.DBModel;
using Test_228.Pages;

namespace Test_228.Pages
{
    
    public partial class AddPage : Page
    {
        private Students st;
        private Login_Password_Stud lp;
        private byte[] selectedPhoto;

        public AddPage()
        {
            InitializeComponent();
            LoadGroups();
        }

        private void LoadGroups()
        {
            try
            {
                CmbxGroup.ItemsSource = ConnectionClass.connect.Group.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки групп: {ex.Message}");
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                
                if (string.IsNullOrEmpty(TxtSurname.Text) ||
                    string.IsNullOrEmpty(TxtName.Text) ||
                    string.IsNullOrEmpty(TxtLogin.Text) ||
                    string.IsNullOrEmpty(TxtPassword.Text) ||
                    CmbxGroup.SelectedItem == null)
                {
                    MessageBox.Show("Заполните все обязательные поля!", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                
                var existingLogin = ConnectionClass.connect.Login_Password_Stud
                    .FirstOrDefault(l => l.Login == TxtLogin.Text);

                if (existingLogin != null)
                {
                    MessageBox.Show($"Логин '{TxtLogin.Text}' уже существует!\n" + "Придумайте другой логин.","Ошибка",MessageBoxButton.OK,MessageBoxImage.Warning);
                    return;
                }

               
                var existingStudent = ConnectionClass.connect.Students
                    .FirstOrDefault(s => s.Surname == TxtSurname.Text && s.Name == TxtName.Text);

                if (existingStudent != null)
                {
                    var result = MessageBox.Show($"Студент {TxtSurname.Text} {TxtName.Text} уже существует!\n" + "Всё равно добавить?","Предупреждение",MessageBoxButton.YesNo,MessageBoxImage.Warning);

                    if (result == MessageBoxResult.No)
                    {
                        return;
                    }
                }

               
                Students st = new Students();
                Login_Password_Stud lp = new Login_Password_Stud();

                st.Surname = TxtSurname.Text;
                st.Name = TxtName.Text;
                st.Patronomic = TxtPatronymic.Text;
                st.Date_Birthday = DpBirthday.SelectedDate ?? DateTime.Now;
                st.ID_Group = ((Group)CmbxGroup.SelectedItem).ID_Group;

                lp.Login = TxtLogin.Text;
                lp.Password = TxtPassword.Text;

                if (selectedPhoto != null)
                {
                    st.Photo = selectedPhoto;
                }

                ConnectionClass.connect.Login_Password_Stud.Add(lp);
                ConnectionClass.connect.SaveChanges();

                st.ID_Log_Pass_Stud = lp.ID_Log_Pass_Stud;
                ConnectionClass.connect.Students.Add(st);
                ConnectionClass.connect.SaveChanges();

                MessageBox.Show($"Студент {TxtSurname.Text} {TxtName.Text} добавлен","Успешно",MessageBoxButton.OK,MessageBoxImage.Information);

                NavigationService.Navigate(new StudentsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CmbxGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                var g = CmbxGroup.SelectedItem as Group;
                if (g != null)
                {
                    var spec = ConnectionClass.connect.Speciality
                        .FirstOrDefault(z => z.ID_Speciality == g.ID_Speciality);
                    if (spec != null)
                    {
                        TxtSpec.Text = spec.Name_Speciality;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void BtnAddImage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";

                if (openFileDialog.ShowDialog() == true)
                {
                    selectedPhoto = File.ReadAllBytes(openFileDialog.FileName);

                    MemoryStream byteStream = new MemoryStream(selectedPhoto);
                    BitmapImage image = new BitmapImage();
                    image.BeginInit();
                    image.StreamSource = byteStream;
                    image.EndInit();
                    IPicture.Source = image;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фото: {ex.Message}");
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}