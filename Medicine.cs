using Newtonsoft.Json;
using System;

namespace WpfApp1КурсоваяПопытка1
{
    public class Medicine : Product
    {
        public enum DosageFormEnum
        {
            Tablet,
            Capsule,
            Solution,
            Syrup,
            Ointment,
            Drops,
            Injection,
            Suppository
        }

        public enum DosageUnitEnum
        {
            Mg,
            G,
            Mcg,
            Ml,
            Percent
        }

        private double dosage;
        private DosageFormEnum dosageForm;
        private DosageUnitEnum dosageUnit;
        private int packageSize;
        private bool isVital;

        public double Dosage
        {
            get { return dosage; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Дозировка должна быть больше нуля");
                dosage = value;
            }
        }

        public DosageFormEnum DosageForm
        {
            get { return dosageForm; }
            set { dosageForm = value; }
        }

        public DosageUnitEnum DosageUnit
        {
            get { return dosageUnit; }
            set { dosageUnit = value; }
        }

        public int PackageSize
        {
            get { return packageSize; }
            set
            {
                if (value < 1)
                    throw new ArgumentException("В упаковке должна быть хотя бы одна единица");
                packageSize = value;
            }
        }

        public bool IsVital
        {
            get { return isVital; }
            set { isVital = value; }
        }

        [JsonIgnore]
        public string DosageText
        {
            get { return Dosage + " " + UnitText(DosageUnit); }
        }

        [JsonIgnore]
        public bool IsLiquid
        {
            get
            {
                return DosageForm == DosageFormEnum.Solution
                    || DosageForm == DosageFormEnum.Syrup
                    || DosageForm == DosageFormEnum.Drops
                    || DosageForm == DosageFormEnum.Injection;
            }
        }

        [JsonIgnore]
        public decimal PricePerUnit
        {
            get { return Math.Round(Price / PackageSize, 2); }
        }

        public Medicine(string name, DateTime expirationDate, decimal price, string manufacturer, string country, string description, int quantity, double dosage, DosageFormEnum dosageForm, DosageUnitEnum dosageUnit, int packageSize, bool isVital)
            : base(name, expirationDate, price, manufacturer, country, description, quantity)
        {
            Dosage = dosage;
            DosageForm = dosageForm;
            DosageUnit = dosageUnit;
            PackageSize = packageSize;
            IsVital = isVital;
        }

        public Medicine(string name, DateTime expirationDate, decimal price, int quantity)
            : this(name, expirationDate, price, "none", "none", "none", quantity, 1, DosageFormEnum.Tablet, DosageUnitEnum.Mg, 1, false)
        {
        }

        public Medicine()
            : this("none", DateTime.Today, 0, 0)
        {
        }

        public Medicine(Medicine m)
            : this(m.Name, m.ExpirationDate, m.Price, m.Manufacturer, m.Country, m.Description, m.Quantity, m.Dosage, m.DosageForm, m.DosageUnit, m.PackageSize, m.IsVital)
        {
        }

        public override bool RequiresPrescription()
        {
            return false;
        }

        public virtual bool CanBeSoldTo(Customer customer, int packages, out string reason)
        {
            if (customer == null)
            {
                reason = "Покупатель не указан";
                return false;
            }
            return CanBeSold(packages, out reason);
        }

        public static string UnitText(DosageUnitEnum unit)
        {
            switch (unit)
            {
                case DosageUnitEnum.Mg: return "мг";
                case DosageUnitEnum.G: return "г";
                case DosageUnitEnum.Mcg: return "мкг";
                case DosageUnitEnum.Ml: return "мл";
                case DosageUnitEnum.Percent: return "%";
                default: return "";
            }
        }

        public override string ToString()
        {
            return $"{base.ToString()}; Dosage: {DosageText}; DosageForm: {DosageForm}; PackageSize {PackageSize}; IsVital {IsVital}.";
        }
    }
}
