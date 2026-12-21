using Newtonsoft.Json;
using System;

namespace WpfApp1КурсоваяПопытка1
{
    public class Prescription
    {
        private int id;
        private int patientId;
        private int medicineId;
        private string doctorName;
        private DateTime issueDate;
        private int validDays;
        private int packages;
        private bool isUsed;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public int PatientId
        {
            get { return patientId; }
            set { patientId = value; }
        }

        public int MedicineId
        {
            get { return medicineId; }
            set { medicineId = value; }
        }

        public string DoctorName
        {
            get { return doctorName; }
            set { doctorName = value; }
        }

        public DateTime IssueDate
        {
            get { return issueDate; }
            set { issueDate = value; }
        }

        public int ValidDays
        {
            get { return validDays; }
            set { validDays = value; }
        }

        public int Packages
        {
            get { return packages; }
            set { packages = value; }
        }

        public bool IsUsed
        {
            get { return isUsed; }
            set { isUsed = value; }
        }

        [JsonIgnore]
        public DateTime ExpirationDate
        {
            get { return IssueDate.AddDays(ValidDays); }
        }

        [JsonIgnore]
        public bool IsExpired
        {
            get { return ExpirationDate.Date < DateTime.Today; }
        }

        [JsonIgnore]
        public bool IsValid
        {
            get { return !IsUsed && !IsExpired; }
        }

        public Prescription(int id, int patientId, int medicineId, string doctorName, DateTime issueDate, int validDays, int packages)
        {
            Id = id;
            PatientId = patientId;
            MedicineId = medicineId;
            DoctorName = doctorName;
            IssueDate = issueDate;
            ValidDays = validDays;
            Packages = packages;
            IsUsed = false;
        }

        public Prescription(int id, int patientId, int medicineId, string doctorName)
            : this(id, patientId, medicineId, doctorName, DateTime.Today, 60, 1)
        {
        }

        public Prescription()
            : this(0, 0, 0, "none")
        {
        }

        public void MarkUsed()
        {
            IsUsed = true;
        }

        public override string ToString()
        {
            return "Рецепт #" + Id + " на препарат " + MedicineId + ", врач: " + DoctorName + ", действует до " + ExpirationDate.ToString("dd.MM.yyyy");
        }
    }
}