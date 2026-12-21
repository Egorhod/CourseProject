using System;

namespace WpfApp1КурсоваяПопытка1
{
    public class PrescriptionMedicine : Medicine
    {
        private bool keepsPrescription;

        public bool KeepsPrescription
        {
            get { return keepsPrescription; }
            set { keepsPrescription = value; }
        }

        public PrescriptionMedicine(string name, DateTime expirationDate, decimal price, string manufacturer, string country, string description, int quantity, double dosage, DosageFormEnum dosageForm, DosageUnitEnum dosageUnit, int packageSize, bool isVital, bool keepsPrescription)
            : base(name, expirationDate, price, manufacturer, country, description, quantity, dosage, dosageForm, dosageUnit, packageSize, isVital)
        {
            KeepsPrescription = keepsPrescription;
        }

        public PrescriptionMedicine(string name, DateTime expirationDate, decimal price, int quantity)
            : this(name, expirationDate, price, "none", "none", "none", quantity, 1, DosageFormEnum.Tablet, DosageUnitEnum.Mg, 1, false, true)
        {
        }

        public PrescriptionMedicine()
            : this("none", DateTime.Today, 0, 0)
        {
        }

        public PrescriptionMedicine(PrescriptionMedicine m)
            : this(m.Name, m.ExpirationDate, m.Price, m.Manufacturer, m.Country, m.Description, m.Quantity, m.Dosage, m.DosageForm, m.DosageUnit, m.PackageSize, m.IsVital, m.KeepsPrescription)
        {
        }

        public override bool RequiresPrescription()
        {
            return true;
        }

        public override bool CanBeSoldTo(Customer customer, int packages, out string reason)
        {
            if (!base.CanBeSoldTo(customer, packages, out reason))
                return false;

            Prescription prescription = customer.FindPrescription(ProductId);
            if (prescription == null)
            {
                reason = "Нет действующего рецепта на этот препарат";
                return false;
            }
            if (packages > prescription.Packages)
            {
                reason = "По рецепту можно отпустить не больше " + prescription.Packages + " упаковок";
                return false;
            }
            return true;
        }
    }
}