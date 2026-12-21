using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1КурсоваяПопытка1
{
    public partial class SecondWindow : Window
    {
        private bool isReady = false;

        public SecondWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUser == null)
            {
                MessageBox.Show("Сначала нужно войти в систему");
                new MainWindow().Show();
                Close();
                return;
            }

            UserText.Text = App.CurrentUser.FullName + " (" + RoleText(App.CurrentUser.Role) + ")";
            ApplyRights();
            App.Pharmacy.SortByName();
            isReady = true;
            RefreshGrid();
            UpdateStats();
        }

        private static string RoleText(UserRole role)
        {
            switch (role)
            {
                case UserRole.Customer: return "покупатель";
                case UserRole.Employee: return "сотрудник";
                case UserRole.Admin: return "администратор";
                default: return "";
            }
        }

        private static Visibility Show(bool visible)
        {
            return visible ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ApplyRights()
        {
            Person user = App.CurrentUser;
            bool isCustomer = user.Role == UserRole.Customer;

            BuyPanel.Visibility = Show(isCustomer);
            StatsText.Visibility = Show(isCustomer);
            ReportButton.Visibility = Show(user.CanSell());
            PrescriptionsButton.Visibility = Show(user.CanSell());
            AddButton.Visibility = Show(user.CanEditCatalog());
            EditButton.Visibility = Show(user.CanEditCatalog());
            DeleteButton.Visibility = Show(user.CanEditCatalog());
            EmployeesButton.Visibility = Show(user.CanManageUsers());
        }

        private bool PassesFilter(Product p)
        {
            switch (FilterBox.SelectedIndex)
            {
                case 1: return p.IsExpired;
                case 2: return p.IsExpiringSoon(30);
                case 3: return p.RequiresPrescription();
                case 4: return p.Quantity < 10;
                default: return true;
            }
        }

        private void RefreshGrid()
        {
            List<Product> shown = new List<Product>();
            foreach (Product p in App.Pharmacy.Search(SearchBox.Text))
            {
                if (PassesFilter(p))
                    shown.Add(p);
            }
            ProductsGrid.ItemsSource = shown;
            CountText.Text = "Показано: " + shown.Count + " из " + App.Pharmacy.Count;
            DetailsText.Text = "";
        }

        private void UpdateStats()
        {
            Customer customer = App.CurrentUser as Customer;
            if (customer == null)
                return;
            StatsText.Text = "Покупок: " + customer.PurchasesCount
                + " на сумму " + customer.TotalSpent.ToString("F2") + " руб. | Рецептов: " + customer.Prescriptions.Count;
        }

        private void ApplySort()
        {
            switch (SortBox.SelectedIndex)
            {
                case 0: App.Pharmacy.SortByName(); break;
                case 1: App.Pharmacy.SortByPrice(); break;
                case 2: App.Pharmacy.SortByExpiration(); break;
                case 3: App.Pharmacy.SortByQuantity(); break;
                case 4: App.Pharmacy.SortByPriceDescending(); break;
                case 5: App.Pharmacy.SortByQuantityDescending(); break;
                case 6: App.Pharmacy.SortByManufacturer(); break;
                case 7: App.Pharmacy.SortByCountry(); break;
                case 8: App.Pharmacy.SortByType(); break;
                case 9: App.Pharmacy.SortByTotalValue(); break;
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!isReady) return;
            RefreshGrid();
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!isReady) return;
            ApplySort();
            RefreshGrid();
        }

        private void FilterBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!isReady) return;
            RefreshGrid();
        }

        private void ProductsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Product product = ProductsGrid.SelectedItem as Product;
            DetailsText.Text = product == null ? "" : product.ToString();
        }

        private void Buy_Click(object sender, RoutedEventArgs e)
        {
            Customer customer = App.CurrentUser as Customer;
            if (customer == null)
                return;

            Product product = ProductsGrid.SelectedItem as Product;
            if (product == null)
            {
                MessageBox.Show("Выберите товар в таблице");
                return;
            }

            int packages;
            if (!int.TryParse(QuantityBox.Text, out packages))
            {
                MessageBox.Show("Количество должно быть целым числом");
                return;
            }

            string message;
            bool sold = App.Pharmacy.Sell(customer, product.ProductId, packages, out message);
            MessageBox.Show(message);
            if (sold)
            {
                App.SaveAll();
                RefreshGrid();
                UpdateStats();
            }
        }

        private void Report_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(App.Pharmacy.GetReport(), "Отчёт по складу");
        }

        private void Prescriptions_Click(object sender, RoutedEventArgs e)
        {
            PrescriptionWindow window = new PrescriptionWindow();
            window.Owner = this;
            window.ShowDialog();
        }

        private void Employees_Click(object sender, RoutedEventArgs e)
        {
            EmployeeWindow window = new EmployeeWindow();
            window.Owner = this;
            window.ShowDialog();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            ProductWindow window = new ProductWindow();
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                ApplySort();
                RefreshGrid();
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            Product product = ProductsGrid.SelectedItem as Product;
            if (product == null)
            {
                MessageBox.Show("Выберите товар в таблице");
                return;
            }

            ProductWindow window = new ProductWindow(product);
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                ApplySort();
                RefreshGrid();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            Product product = ProductsGrid.SelectedItem as Product;
            if (product == null)
            {
                MessageBox.Show("Выберите товар в таблице");
                return;
            }

            MessageBoxResult answer = MessageBox.Show("Удалить товар \"" + product.Name + "\"?", "Подтверждение", MessageBoxButton.YesNo);
            if (answer != MessageBoxResult.Yes)
                return;

            App.Pharmacy.Remove(product.ProductId);
            App.SaveAll();
            RefreshGrid();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            new MainWindow().Show();
            Close();
        }

        private void EmployeesButton_Click(object sender, RoutedEventArgs e)
        {
            var newWindow = new EmployeeWindow();
            newWindow.ShowDialog();
        }
    }
}