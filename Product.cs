using Newtonsoft.Json;
using System;

namespace WpfApp1КурсоваяПопытка1
{
    public abstract class Product : IComparable<Product>
    {
        public static int increment = 0;

        private int productId;
        private string name;
        private DateTime expirationDate;
        private decimal price;
        private string manufacturer;
        private string country;
        private string description;
        private int quantity;

        public int ProductId
        {
            get { return productId; }
            set { productId = value; }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название товара не может быть пустым");
                name = value.Trim();
            }
        }

        public DateTime ExpirationDate
        {
            get { return expirationDate; }
            set { expirationDate = value; }
        }

        public decimal Price
        {
            get { return price; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Цена не может быть отрицательной");
                price = value;
            }
        }

        public string Manufacturer
        {
            get
            {
                return manufacturer;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    manufacturer = "none";
                }
                else 
                {
                    value.Trim();
                }
            }
        }

        public string Country
        {
            get
            {
                return country;
            }
            set {
                if (string.IsNullOrWhiteSpace(value))
                {
                    country = "none";
                }
                else {
                    value.Trim();
                }
            }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Количество не может быть отрицательным");
                quantity = value;
            }
        }

        [JsonIgnore]
        public bool IsExpired
        {
            get { return ExpirationDate.Date < DateTime.Today; }
        }

        [JsonIgnore]
        public int DaysUntilExpiration
        {
            get { return (ExpirationDate.Date - DateTime.Today).Days; }
        }

        [JsonIgnore]
        public string TypeName
        {
            get { return GetType().Name; }
        }

        [JsonIgnore]
        public string PrescriptionText
        {
            get {
                if (RequiresPrescription())
                {
                    return "Да";
                }
                else
                {
                    return "Нет";
                }
            }
        }

        public Product(string name, DateTime expirationDate, decimal price, string manufacturer, string country, string description, int quantity)
        {
            productId = ++increment;
            Name = name;
            ExpirationDate = expirationDate;
            Price = price;
            Manufacturer = manufacturer;
            Country = country;
            Description = description;
            Quantity = quantity;
        }

        public Product(string name, DateTime expirationDate, decimal price)
            : this(name, expirationDate, price, "none", "none", "none", 0)
        {
        }

        public Product()
            : this("none", DateTime.Today, 0)
        {
        }

        public abstract bool RequiresPrescription();

        public bool IsExpiringSoon(int days = 30)
        {
            return !IsExpired && DaysUntilExpiration <= days;
        }

        public virtual bool CanBeSold(int count, out string reason)
        {
            if (count <= 0)
            {
                reason = "Количество должно быть больше нуля";
                return false;
            }
            if (IsExpired)
            {
                reason = "Срок годности истёк";
                return false;
            }
            if (count > Quantity)
            {
                reason = "На складе только " + Quantity + " шт.";
                return false;
            }
            reason = string.Empty;
            return true;
        }

        public int CompareTo(Product other)
        {
            if (other == null)
                return 1;
            return string.Compare(Name, other.Name, StringComparison.CurrentCultureIgnoreCase);
        }

        public override string ToString()
        {
            return $"[{ProductId}] {Name}; {Price:F2}; {Manufacturer}, {Country}; годен до {ExpirationDate}";
        }
    }
}
