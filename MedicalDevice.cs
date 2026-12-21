using System;

namespace WpfApp1КурсоваяПопытка1
{
    public class MedicalDevice : Product
    {
        public enum DeviceType
        {
            Tonometer,
            Thermometer,
            Glucometer,
            Inhaler,
            Syringe,
            Bandage,
            Other
        }

        private string model;
        private DeviceType device;
        private int warantyMonth;
        private string registrationNumber;

        public string Model
        {
            get { return model; }
            set { model = value; }
        }

        public DeviceType Device
        {
            get { return device; }
            set { device = value; }
        }

        public int WarantyMonth
        {
            get { return warantyMonth; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Гарантия не может быть отрицательной");
                warantyMonth = value;
            }
        }

        public string RegistrationNumber
        {
            get { return registrationNumber; }
            set { registrationNumber = value; }
        }

        public MedicalDevice(string name, DateTime expirationDate, decimal price, string manufacturer, string country, string description, int quantity, string model, DeviceType device, int warantyMonth, string registrationNumber)
            : base(name, expirationDate, price, manufacturer, country, description, quantity)
        {
            Model = model;
            Device = device;
            WarantyMonth = warantyMonth;
            RegistrationNumber = registrationNumber;
        }

        public MedicalDevice(string name, DateTime expirationDate, decimal price, int quantity)
            : this(name, expirationDate, price, "none", "none", "none", quantity, "none", DeviceType.Other, 12, "none")
        {
        }

        public MedicalDevice()
            : this("none", DateTime.Today, 0, 0)
        {
        }

        public MedicalDevice(MedicalDevice m)
            : this(m.Name, m.ExpirationDate, m.Price, m.Manufacturer, m.Country, m.Description, m.Quantity, m.Model, m.Device, m.WarantyMonth, m.RegistrationNumber)
        {
        }

        public override bool RequiresPrescription()
        {
            return false;
        }

        public override string ToString()
        {
            return $"{base.ToString()}; Model: {Model}; Device {Device}; WarantryMonth {WarantyMonth}; RegistrationNumber {RegistrationNumber}";
        }
    }
}