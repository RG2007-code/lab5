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
using Test_228.Pages;

namespace Test_228.Pages
{
    
    public partial class AuthorizationPage : Page
    {
        public AuthorizationPage()
        {
            InitializeComponent();
        }

        private void BtnAuth_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                
                if (string.IsNullOrEmpty(TxtLogin.Text) || string.IsNullOrEmpty(PsPassword.Password))
                {
                    MessageBox.Show("Пожалуйста заполните логин и пароль!!!","Ошибка",MessageBoxButton.OK,MessageBoxImage.Warning);
                }
                else
                {
                    
                    var loginRecord = ConnectionClass.connect.Login_Password_Stud
                    .AsEnumerable() 
                    .FirstOrDefault(d => d.Login == TxtLogin.Text && d.Password == PsPassword.Password);

                    if (loginRecord != null)
                    {
                        
                        var student = ConnectionClass.connect.Students
                            .FirstOrDefault(s => s.ID_Log_Pass_Stud == loginRecord.ID_Log_Pass_Stud);

                        if (student != null)
                        {
                            MessageBox.Show($"Добро пожаловать {student.Surname} {student.Name} {student.Patronomic}","Авторизация прошла успешно",MessageBoxButton.OK,MessageBoxImage.Information);

                            var mainWindow = (MainWindow)Application.Current.MainWindow;
                            mainWindow.MainFrame.Navigate(new StudentsPage());
                        }
                        else
                        {
                            MessageBox.Show($"Логин верный, но студент не найден!\n" + $"ID логина: {loginRecord.ID_Log_Pass_Stud}","Ошибка",MessageBoxButton.OK,MessageBoxImage.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Логин или пароль неверный!!!","Ошибка",MessageBoxButton.OK,MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            SaveGeneratedCredentialsToDB();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            App.Current.MainWindow.Close();
        }

        private string GenerationLoginPassword(int lenght)
        {
            Random rnd = new Random();
            TxtLogin.Text = rnd.Next(100, 1000).ToString();
            return TxtLogin.Text;
        }

        private string GenerationLPassword(int lenght)
        {
            Random r = new Random();
            PsPassword.Password = r.Next(100, 1000).ToString();
            return PsPassword.Password;
        }

        private void SaveGeneratedCredentialsToDB()
        {
            try
            {
                string login = GenerationLoginPassword(3);
                string password = GenerationLPassword(3);

                
                var existingLogin = ConnectionClass.connect.Login_Password_Stud
                    .FirstOrDefault(l => l.Login == login && l.Password == password);

                if (existingLogin != null)
                {
                    MessageBox.Show($"Такая пара логин/пароль уже существует!\n" +$"Логин: {login}, Пароль: {password}\n" +$"ID: {existingLogin.ID_Log_Pass_Stud}","Предупреждение",MessageBoxButton.OK,MessageBoxImage.Warning);
                    return;
                }

                Login_Password_Stud newCredentials = new Login_Password_Stud();
                newCredentials.Login = login;
                newCredentials.Password = password;

                ConnectionClass.connect.Login_Password_Stud.Add(newCredentials);
                ConnectionClass.connect.SaveChanges();

                var firstGroup = ConnectionClass.connect.Group.FirstOrDefault();

                if (firstGroup == null)
                {
                    MessageBox.Show("В БД нет ни одной группы! Сначала добавьте группы.","Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);
                    return;
                }

                Students newStudent = new Students();
                newStudent.Surname = "Новый";
                newStudent.Name = "Студент";
                newStudent.Patronomic = "";
                newStudent.Date_Birthday = DateTime.Now;
                newStudent.ID_Group = firstGroup.ID_Group;
                newStudent.ID_Log_Pass_Stud = newCredentials.ID_Log_Pass_Stud;

                ConnectionClass.connect.Students.Add(newStudent);
                ConnectionClass.connect.SaveChanges();

                MessageBox.Show($"Сгенерированы новые данные:\nЛогин: {login}\nПароль: {password}\nСтудент создан в группе {firstGroup.Number}!","Генерация",MessageBoxButton.OK,MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении в БД: {ex.Message}","Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);
            }
        }
    }
}