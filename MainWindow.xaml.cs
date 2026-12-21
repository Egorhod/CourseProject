using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfApp1КурсоваяПопытка1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OpenWindow_Click(object sender, RoutedEventArgs e)
        {
            Person user = App.Users.Login(LoginTextBox.Text, PasswordTextBox.Password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }
            App.CurrentUser = user;
            new SecondWindow().Show();
            Close();
        }

        private void Registration_MouseEnter(object sender, MouseEventArgs e)
        {
            Registration.Foreground = Brushes.Blue;
        }

        private void Registration_MouseLeave(object sender, MouseEventArgs e)
        {
            Registration.Foreground = Brushes.Black;
        }

        private void Registration_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            new RegisterWindow().Show();
            Close();
        }
    }
}