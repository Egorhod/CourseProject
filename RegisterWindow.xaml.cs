using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfApp1КурсоваяПопытка1
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void SignIn_MouseEnter(object sender, MouseEventArgs e)
        {
            SignIn.Foreground = Brushes.Blue;
        }

        private void SignIn_MouseLeave(object sender, MouseEventArgs e)
        {
            SignIn.Foreground = Brushes.Black;
        }

        private void SignIn_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }

        private void SignUp_Click(object sender, RoutedEventArgs e)
        {
            if (BirthPicker.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату рождения");
                return;
            }
            if (PasswordBox.Password != Password2Box.Password)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }

            try
            {
                Customer customer = new Customer(0, LastNameBox.Text, FirstNameBox.Text,
                    PatronymicBox.Text, BirthPicker.SelectedDate.Value, PhoneBox.Text, "", LoginBox.Text);

                App.Users.Register(customer, PasswordBox.Password);

                MessageBox.Show("Регистрация прошла успешно. Теперь войдите под своим логином.");
                new MainWindow().Show();
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
