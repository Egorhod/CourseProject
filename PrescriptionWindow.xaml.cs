using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1КурсоваяПопытка1
{
    public partial class PrescriptionWindow : Window
    {
        public PrescriptionWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            List<Customer> customers = App.Users.GetCustomers();
            if (customers.Count == 0)
            {
                MessageBox.Show("Нет ни одного зарегистрированного покупателя");
                Close();
                return;
            }

            MedicineBox.ItemsSource = App.Pharmacy.GetPrescriptionProducts();
            IssuePicker.SelectedDate = DateTime.Today;
            CustomerBox.ItemsSource = customers;
            CustomerBox.SelectedIndex = 0;
        }

        private void CustomerBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowPrescriptions();
        }

        private string Describe(Prescription prescription)
        {
            Product medicine = App.Pharmacy.FindById(prescription.MedicineId);
            string name = medicine == null ? "(товар удалён, Id " + prescription.MedicineId + ")" : medicine.Name;

            string status;
            if (prescription.IsUsed)
                status = "погашен";
            else if (prescription.IsExpired)
                status = "просрочен";
            else
                status = "действует";

            return "#" + prescription.Id + " " + name + "; врач: " + prescription.DoctorName
                + "; упаковок: " + prescription.Packages
                + "; до " + prescription.ExpirationDate.ToString("dd.MM.yyyy") + "; " + status;
        }

        private void ShowPrescriptions()
        {
            List<string> lines = new List<string>();
            Customer customer = CustomerBox.SelectedItem as Customer;
            if (customer != null)
            {
                foreach (Prescription prescription in customer.Prescriptions)
                {
                    lines.Add(Describe(prescription));
                }
            }
            PrescriptionList.ItemsSource = lines;
        }

        private int ReadInt(TextBox box, string field)
        {
            int value;
            if (!int.TryParse(box.Text.Trim(), out value))
                throw new ArgumentException(field + ": введите целое число");
            return value;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Customer customer = CustomerBox.SelectedItem as Customer;
                Product medicine = MedicineBox.SelectedItem as Product;

                if (customer == null)
                    throw new ArgumentException("Выберите покупателя");
                if (medicine == null)
                    throw new ArgumentException("Выберите лекарство");
                if (string.IsNullOrWhiteSpace(DoctorBox.Text))
                    throw new ArgumentException("Укажите врача");
                if (IssuePicker.SelectedDate == null)
                    throw new ArgumentException("Укажите дату выписки");
                if (IssuePicker.SelectedDate.Value.Date > DateTime.Today)
                    throw new ArgumentException("Дата выписки не может быть в будущем");

                int days = ReadInt(DaysBox, "Срок действия");
                int packages = ReadInt(PackagesBox, "Упаковок");
                if (days < 1)
                    throw new ArgumentException("Срок действия должен быть не меньше 1 дня");
                if (packages < 1)
                    throw new ArgumentException("По рецепту должна быть хотя бы одна упаковка");

                Prescription prescription = new Prescription(App.Users.NextPrescriptionId(), customer.Id,
                    medicine.ProductId, DoctorBox.Text.Trim(), IssuePicker.SelectedDate.Value, days, packages);

                customer.AddPrescription(prescription);

                App.SaveAll();
                ShowPrescriptions();
                DoctorBox.Text = "";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
