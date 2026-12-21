using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1КурсоваяПопытка1
{
    public partial class ProductWindow : Window
    {
        private Product editing = null;

        public ProductWindow()
        {
            InitializeComponent();

            DosageUnitBox.ItemsSource = Enum.GetValues(typeof(Medicine.DosageUnitEnum));
            DosageFormBox.ItemsSource = Enum.GetValues(typeof(Medicine.DosageFormEnum));
            CategoryBox.ItemsSource = Enum.GetValues(typeof(CosmeticsCategoryEnum));
            SkinTypeBox.ItemsSource = Enum.GetValues(typeof(SkinTypeEnum));
            DeviceBox.ItemsSource = Enum.GetValues(typeof(MedicalDevice.DeviceType));

            DosageUnitBox.SelectedIndex = 0;
            DosageFormBox.SelectedIndex = 0;
            CategoryBox.SelectedIndex = 0;
            SkinTypeBox.SelectedIndex = 0;
            DeviceBox.SelectedIndex = 0;

            ExpirationPicker.SelectedDate = DateTime.Today.AddYears(1);
            TypeBox.SelectedIndex = 0;
        }

        public ProductWindow(Product product)
            : this()
        {
            editing = product;
            Title = "Изменение товара";
            TypeBox.IsEnabled = false;
            LoadFrom(product);
        }

        private Product CreateEmpty(int typeIndex)
        {
            switch (typeIndex)
            {
                case 0: return new Medicine();
                case 1: return new PrescriptionMedicine();
                case 2: return new Cosmetics();
                case 3: return new MedicalDevice();
                case 4: return new Supplement();
                default: return null;
            }
        }

        private int ReadInt(TextBox box, string field)
        {
            int value;
            if (!int.TryParse(box.Text.Trim(), out value))
                throw new ArgumentException(field + ": введите целое число");
            return value;
        }

        private double ReadDouble(TextBox box, string field)
        {
            double value;
            if (!double.TryParse(box.Text.Trim(), out value))
                throw new ArgumentException(field + ": введите число");
            return value;
        }

        private decimal ReadDecimal(TextBox box, string field)
        {
            decimal value;
            if (!decimal.TryParse(box.Text.Trim(), out value))
                throw new ArgumentException(field + ": введите число");
            return value;
        }

        private void ApplyTo(Product target)
        {
            target.Name = NameBox.Text;
            if (ExpirationPicker.SelectedDate == null)
                throw new ArgumentException("Укажите срок годности");
            target.ExpirationDate = ExpirationPicker.SelectedDate.Value;
            target.Price = ReadDecimal(PriceBox, "Цена");
            target.Quantity = ReadInt(QuantityBox, "Количество");
            target.Manufacturer = ManufacturerBox.Text;
            target.Country = CountryBox.Text;
            target.Description = DescriptionBox.Text;

            Medicine medicine = target as Medicine;
            if (medicine != null)
            {
                medicine.Dosage = ReadDouble(DosageBox, "Дозировка");
                medicine.DosageUnit = (Medicine.DosageUnitEnum)DosageUnitBox.SelectedItem;
                medicine.DosageForm = (Medicine.DosageFormEnum)DosageFormBox.SelectedItem;
                medicine.PackageSize = ReadInt(PackageSizeBox, "Единиц в упаковке");
                medicine.IsVital = IsVitalCheck.IsChecked == true;
            }

            PrescriptionMedicine rx = target as PrescriptionMedicine;
            if (rx != null)
                rx.KeepsPrescription = KeepsPrescriptionCheck.IsChecked == true;

            Cosmetics cosmetics = target as Cosmetics;
            if (cosmetics != null)
            {
                cosmetics.Category = (CosmeticsCategoryEnum)CategoryBox.SelectedItem;
                cosmetics.SkinType = (SkinTypeEnum)SkinTypeBox.SelectedItem;
                cosmetics.VolumeMl = ReadInt(VolumeBox, "Объём");
                cosmetics.Ingredients = IngredientsBox.Text;
                cosmetics.IsHypoallergenic = HypoallergenicCheck.IsChecked == true;
            }

            MedicalDevice device = target as MedicalDevice;
            if (device != null)
            {
                device.Model = ModelBox.Text;
                device.Device = (MedicalDevice.DeviceType)DeviceBox.SelectedItem;
                device.WarantyMonth = ReadInt(WarantyBox, "Гарантия");
                device.RegistrationNumber = RegistrationBox.Text;
            }

            Supplement supplement = target as Supplement;
            if (supplement != null)
            {
                supplement.Composition = CompositionBox.Text;
                supplement.Purpose = PurposeBox.Text;
                supplement.RecomendedDose = RecomendedDoseBox.Text;
                supplement.UseWithFood = UseWithFoodCheck.IsChecked == true;
            }
        }

        private void LoadFrom(Product p)
        {
            if (p is PrescriptionMedicine) TypeBox.SelectedIndex = 1;
            else if (p is Medicine) TypeBox.SelectedIndex = 0;
            else if (p is Cosmetics) TypeBox.SelectedIndex = 2;
            else if (p is MedicalDevice) TypeBox.SelectedIndex = 3;
            else if (p is Supplement) TypeBox.SelectedIndex = 4;

            NameBox.Text = p.Name;
            ExpirationPicker.SelectedDate = p.ExpirationDate;
            PriceBox.Text = p.Price.ToString();
            QuantityBox.Text = p.Quantity.ToString();
            ManufacturerBox.Text = p.Manufacturer;
            CountryBox.Text = p.Country;
            DescriptionBox.Text = p.Description;

            Medicine medicine = p as Medicine;
            if (medicine != null)
            {
                DosageBox.Text = medicine.Dosage.ToString();
                DosageUnitBox.SelectedItem = medicine.DosageUnit;
                DosageFormBox.SelectedItem = medicine.DosageForm;
                PackageSizeBox.Text = medicine.PackageSize.ToString();
                IsVitalCheck.IsChecked = medicine.IsVital;
            }

            PrescriptionMedicine rx = p as PrescriptionMedicine;
            if (rx != null)
                KeepsPrescriptionCheck.IsChecked = rx.KeepsPrescription;

            Cosmetics cosmetics = p as Cosmetics;
            if (cosmetics != null)
            {
                CategoryBox.SelectedItem = cosmetics.Category;
                SkinTypeBox.SelectedItem = cosmetics.SkinType;
                VolumeBox.Text = cosmetics.VolumeMl.ToString();
                IngredientsBox.Text = cosmetics.Ingredients;
                HypoallergenicCheck.IsChecked = cosmetics.IsHypoallergenic;
            }

            MedicalDevice device = p as MedicalDevice;
            if (device != null)
            {
                ModelBox.Text = device.Model;
                DeviceBox.SelectedItem = device.Device;
                WarantyBox.Text = device.WarantyMonth.ToString();
                RegistrationBox.Text = device.RegistrationNumber;
            }

            Supplement supplement = p as Supplement;
            if (supplement != null)
            {
                CompositionBox.Text = supplement.Composition;
                PurposeBox.Text = supplement.Purpose;
                RecomendedDoseBox.Text = supplement.RecomendedDose;
                UseWithFoodCheck.IsChecked = supplement.UseWithFood;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (editing == null)
                {
                    Product created = CreateEmpty(TypeBox.SelectedIndex);
                    ApplyTo(created);
                    App.Pharmacy.Add(created);
                }
                else
                {
                    ApplyTo(CreateEmpty(TypeBox.SelectedIndex));
                    ApplyTo(editing);
                }

                App.SaveAll();
                DialogResult = true;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}