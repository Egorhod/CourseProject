using Newtonsoft.Json;
using System;

namespace WpfApp1КурсоваяПопытка1
{
    public class Employee : Person
    {
        private decimal salary;
        private DateTime hireDate;
        private int salesCount;

        public override UserRole Role
        {
            get { return UserRole.Employee; }
        }

        public decimal Salary
        {
            get { return salary; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Зарплата не может быть отрицательной");
                salary = value;
            }
        }

        public DateTime HireDate
        {
            get { return hireDate; }
            set
            {
                if (value.Date > DateTime.Today)
                    throw new ArgumentException("Дата приёма на работу не может быть в будущем");
                hireDate = value.Date;
            }
        }

        public int SalesCount
        {
            get { return salesCount; }
            set { salesCount = value; }
        }

        [JsonIgnore]
        public int ExperienceYears
        {
            get
            {
                int years = DateTime.Today.Year - HireDate.Year;
                if (HireDate > DateTime.Today.AddYears(-years))
                    years--;
                return years;
            }
        }

        public Employee(int id, string lastName, string firstName, string patronymic, DateTime birthDate, string phone, string email, string login, decimal salary, DateTime hireDate)
            : base(id, lastName, firstName, patronymic, birthDate, phone, email, login)
        {
            Salary = salary;
            HireDate = hireDate;
        }

        public Employee(int id, string lastName, string firstName, DateTime birthDate)
            : this(id, lastName, firstName, "", birthDate, "", "", "", 0, DateTime.Today)
        {
        }

        public Employee()
            : this(0, "none", "none", DateTime.Today.AddYears(-18))
        {
        }

        public override bool CanSell()
        {
            return true;
        }

        public void RegisterSale()
        {
            SalesCount++;
        }
    }
}