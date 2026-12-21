using System;
using System.Windows;

namespace WpfApp1КурсоваяПопытка1
{
    public partial class EmployeeWindow : Window
    {
        public EmployeeWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUser == null || !App.CurrentUser.CanManageUsers())
            {
                MessageBox.Show("Нет прав управлять пользователями");
                Close();
                return;
            }

            BirthPicker.SelectedDate = DateTime.Today.AddYears(-25);
            HirePicker.SelectedDate = DateTime.Today;
            ShowEmployees();
        }

        private void ShowEmployees()
        {
            EmployeeList.ItemsSource = App.Users.GetEmployees();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            Employee employee = EmployeeList.SelectedItem as Employee;
            if (employee == null)
            {
                MessageBox.Show("Выберите сотрудника в списке");
                return;
            }
            if (employee.Role == UserRole.Admin)
            {
                MessageBox.Show("Администратора удалить нельзя");
                return;
            }

            MessageBoxResult answer = MessageBox.Show("Удалить сотрудника \"" + employee.FullName + "\"?", "Подтверждение", MessageBoxButton.YesNo);
            if (answer != MessageBoxResult.Yes)
                return;

            App.Users.Remove(employee.Login);
            ShowEmployees();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (BirthPicker.SelectedDate == null)
                    throw new ArgumentException("Укажите дату рождения");
                if (HirePicker.SelectedDate == null)
                    throw new ArgumentException("Укажите дату приёма на работу");

                decimal salary;
                if (!decimal.TryParse(SalaryBox.Text.Trim(), out salary))
                    throw new ArgumentException("Зарплата: введите число");

                Employee employee = new Employee(0, LastNameBox.Text, FirstNameBox.Text, PatronymicBox.Text,
                    BirthPicker.SelectedDate.Value, PhoneBox.Text, "", LoginBox.Text, salary, HirePicker.SelectedDate.Value);

                App.Users.Register(employee, PasswordBox.Password);

                LastNameBox.Text = "";
                FirstNameBox.Text = "";
                PatronymicBox.Text = "";
                PhoneBox.Text = "";
                LoginBox.Text = "";
                PasswordBox.Password = "";
                SalaryBox.Text = "0";
                ShowEmployees();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}