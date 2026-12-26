using System;
using System.Windows;
using WorkshopAttendance.Data;

namespace WorkshopAttendance
{
    public partial class LoginWindow : Window
    {
        public LoginWindow() { InitializeComponent(); PasswordBox.Password = "admin123"; }
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var user=Db.Login(LoginBox.Text.Trim(),PasswordBox.Password);
                if(user==null) { MessageText.Text="Неверный логин или пароль."; return; }
                var w=new MainWindow(user); w.Show(); Close();
            }
            catch(Exception ex) { MessageText.Text="Не удалось подключиться к базе данных. Проверьте SQL Server и строку подключения.\n"+ex.Message; }
        }
    }
}
