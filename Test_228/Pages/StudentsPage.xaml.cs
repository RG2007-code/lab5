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
    
    public partial class StudentsPage : Page
    {
        public StudentsPage()
        {
            InitializeComponent();
            LvStud.ItemsSource = ConnectionClass.connect.Students.ToList();
            Refresh();
        }
        public void Refresh()
        {
            LvStud.ItemsSource = null;
            LvStud.ItemsSource = ConnectionClass.connect.Students.ToList();
            LvStud.Items.Refresh();
        }
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
           
            if (MessageBox.Show("Удалить?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                return;
            }

            var student = (sender as Button).DataContext as DBModel.Students; 
            if (student != null) 
            {
               
                if (student.ID_Log_Pass_Stud != null)
                {
                    var loginRecord = ConnectionClass.connect.Login_Password_Stud
                        .FirstOrDefault(l => l.ID_Log_Pass_Stud == student.ID_Log_Pass_Stud);

                    if (loginRecord != null)
                    {
                        ConnectionClass.connect.Login_Password_Stud.Remove(loginRecord);
                    }
                }

                ConnectionClass.connect.Students.Remove(student); 
                ConnectionClass.connect.SaveChanges(); 

                Refresh(); 

                MessageBox.Show($"Студент {student.Surname} {student.Name} {student.Patronomic} отчислен","Отчисление",MessageBoxButton.OK,MessageBoxImage.Information);
            }
        }
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var a = (sender as Button).DataContext as DBModel.Students; 
            NavigationService.Navigate(new EditPage(a)); 
                                                         
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddPage());
        }
        public void OnNavigatedTo()
        {
            Refresh(); 
        }
    }
}
