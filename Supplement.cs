
using System;

namespace WpfApp1КурсоваяПопытка1
{
    public class Supplement : Product
    {
        private string composition;
        private string purpose;
        private string recomendedDose;
        private bool useWithFood;

        public string Composition
        {
            get { return composition; }
            set { composition = value; }
        }

        public string Purpose
        {
            get { return purpose; }
            set { purpose = value; }
        }

        public string RecomendedDose
        {
            get { return recomendedDose; }
            set { recomendedDose = value; }
        }

        public bool UseWithFood
        {
            get { return useWithFood; }
            set { useWithFood = value; }
        }

        public Supplement(string name, DateTime expirationDate, decimal price, string manufacturer, string country, string description, int quantity, string composition, string purpose, string recomendedDose, bool useWithFood)
            : base(name, expirationDate, price, manufacturer, country, description, quantity)
        {
            Composition = composition;
            Purpose = purpose;
            RecomendedDose = recomendedDose;
            UseWithFood = useWithFood;
        }

        public Supplement(string name, DateTime expirationDate, decimal price, int quantity)
            : this(name, expirationDate, price, "none", "none", "none", quantity, "no information", "none", "none", true)
        {
        }

        public Supplement()
            : this("none", DateTime.Today, 0, 0)
        {
        }

        public Supplement(Supplement s)
            : this(s.Name, s.ExpirationDate, s.Price, s.Manufacturer, s.Country, s.Description, s.Quantity, s.Composition, s.Purpose, s.RecomendedDose, s.UseWithFood)
        {
        }

        public override bool RequiresPrescription()
        {
            return false;
        }
    }
}