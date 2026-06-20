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
using Test_228.Classes;
using Test_228.DBModel;
using Microsoft.Win32;
using System.IO;

namespace Test_228.Pages
{
    public partial class EditPage : Page
    {
        DBModel.Students stud;

        public EditPage(DBModel.Students _stud)
        {
            InitializeComponent();
            stud = _stud;
            this.DataContext = stud;
            CmbxGroup.ItemsSource = ConnectionClass.connect.Group.ToList();
            LoadStudentPhoto();
        }

        private void LoadStudentPhoto()
        {
            try
            {
                if (stud.Photo != null && stud.Photo.Length > 0)
                {
                    MemoryStream byteStream = new MemoryStream(stud.Photo);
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

        private void BtnAddImage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";

                if (openFileDialog.ShowDialog() == true)
                {
                    byte[] photoBytes = File.ReadAllBytes(openFileDialog.FileName);

                    var currentStudent = ConnectionClass.connect.Students
                        .FirstOrDefault(z => z.ID_Stud == stud.ID_Stud);

                    if (currentStudent != null)
                    {
                        currentStudent.Photo = photoBytes;
                        ConnectionClass.connect.SaveChanges();

                        
                        MemoryStream byteStream = new MemoryStream(photoBytes);
                        BitmapImage image = new BitmapImage();
                        image.BeginInit();
                        image.StreamSource = byteStream;
                        image.EndInit();
                        IPicture.Source = image;

                        MessageBox.Show("Фото добавлено", "Успешно",
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                
                var existingStudent = ConnectionClass.connect.Students
                    .FirstOrDefault(s => s.Surname == TxtSurname.Text &&
                                        s.Name == TxtName.Text &&
                                        s.ID_Stud != stud.ID_Stud); // исключаем текущего студента

                if (existingStudent != null)
                {
                    var result = MessageBox.Show($"Студент с фамилией {TxtSurname.Text} и именем {TxtName.Text} уже существует!\n" +
                                                "Всё равно сохранить изменения?",
                                                "Предупреждение о дубликате",
                                                MessageBoxButton.YesNo,
                                                MessageBoxImage.Warning);

                    if (result == MessageBoxResult.No)
                    {
                        return; 
                    }
                }

                var a = ConnectionClass.connect.Students
                    .Where(z => z.ID_Stud == stud.ID_Stud).FirstOrDefault();

                a.Surname = TxtSurname.Text;
                a.Name = TxtName.Text;
                a.Patronomic = TxtPatronumic.Text;

                if (CmbxGroup.SelectedItem != null)
                {
                    a.ID_Group = ((Group)CmbxGroup.SelectedItem).ID_Group;
                }

                ConnectionClass.connect.SaveChanges();
                MessageBox.Show("Изменения сохранены", "Успешно",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            var studentsPage = new StudentsPage();
            studentsPage.OnNavigatedTo(); 
            NavigationService.GoBack();
        }

        private void CmbxGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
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
    }
}