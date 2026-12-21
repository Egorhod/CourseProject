using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace WpfApp1КурсоваяПопытка1
{
    public class Customer : Person
    {
        [JsonProperty]
        private List<Prescription> prescriptions = new List<Prescription>();
        private decimal totalSpent;
        private int purchasesCount;

        public override UserRole Role
        {
            get { return UserRole.Customer; }
        }

        public decimal TotalSpent
        {
            get { return totalSpent; }
            set { totalSpent = value; }
        }

        public int PurchasesCount
        {
            get { return purchasesCount; }
            set { purchasesCount = value; }
        }

        [JsonIgnore]
        public IReadOnlyList<Prescription> Prescriptions
        {
            get { return prescriptions; }
        }

        public Customer(int id, string lastName, string firstName, string patronymic, DateTime birthDate, string phone, string email, string login)
            : base(id, lastName, firstName, patronymic, birthDate, phone, email, login)
        {
        }

        public Customer(int id, string lastName, string firstName, DateTime birthDate)
            : this(id, lastName, firstName, "", birthDate, "", "", "")
        {
        }

        public Customer()
            : this(0, "none", "none", DateTime.Today.AddYears(-18))
        {
        }

        public void AddPurchase(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма покупки должна быть больше нуля");
            TotalSpent += amount;
            PurchasesCount++;
        }

        public void AddPrescription(Prescription prescription)
        {
            if (prescription == null)
                throw new ArgumentNullException(nameof(prescription));
            if (prescription.PatientId != Id)
                throw new ArgumentException("Этот рецепт выписан на другого покупателя");
            prescriptions.Add(prescription);
        }

        public Prescription FindPrescription(int medicineId)
        {
            foreach (Prescription p in prescriptions)
            {
                if (p.MedicineId == medicineId && p.IsValid)
                    return p;
            }
            return null;
        }
    }
}