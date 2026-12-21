using Newtonsoft.Json;
using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace WpfApp1КурсоваяПопытка1
{
    public enum UserRole
    {
        Customer,
        Employee,
        Admin
    }

    public abstract class Person : IComparable<Person>
    {
        private int id;
        private string lastName;
        private string firstName;
        private string patronymic;
        private DateTime birthDate;
        private string phone;
        private string email;
        private string login;
        private string passwordHash;
        private string salt;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = CheckName(value, "Фамилия", true); }
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = CheckName(value, "Имя", true); }
        }

        public string Patronymic
        {
            get { return patronymic; }
            set { patronymic = CheckName(value, "Отчество", false); }
        }

        public DateTime BirthDate
        {
            get { return birthDate; }
            set
            {
                if (value.Date > DateTime.Today)
                    throw new ArgumentException("Дата рождения не может быть в будущем");
                if (value.Date < DateTime.Today.AddYears(-120))
                    throw new ArgumentException("Некорректная дата рождения");
                birthDate = value.Date;
            }
        }

        public string Phone
        {
            get { return phone; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    phone = string.Empty;
                    return;
                }
                if (!Regex.IsMatch(value.Trim(), @"^\+?[0-9\s\-\(\)]{7,18}$"))
                    throw new ArgumentException("Некорректный номер телефона");
                phone = value.Trim();
            }
        }

        public string Email
        {
            get { return email; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    email = string.Empty;
                    return;
                }
                if (!Regex.IsMatch(value.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    throw new ArgumentException("Некорректный email");
                email = value.Trim();
            }
        }

        public string Login
        {
            get { return login; }
            set
            {
                if (value == null || !Regex.IsMatch(value, @"^[A-Za-z0-9_]{3,20}$"))
                    throw new ArgumentException("Логин: 3–20 символов, латинские буквы, цифры и _");
                login = value;
            }
        }

        public string PasswordHash
        {
            get { return passwordHash; }
            set { passwordHash = value; }
        }

        public string Salt
        {
            get { return salt; }
            set { salt = value; }
        }

        [JsonIgnore]
        public int Age
        {
            get
            {
                int age = DateTime.Today.Year - BirthDate.Year;
                if (BirthDate.Date > DateTime.Today.AddYears(-age))
                    age--;
                return age;
            }
        }

        [JsonIgnore]
        public string FullName
        {
            get { return (LastName + " " + FirstName + " " + Patronymic).Trim(); }
        }

        public abstract UserRole Role { get; }

        protected Person(int id, string lastName, string firstName, string patronymic, DateTime birthDate, string phone, string email, string login)
        {
            Id = id;
            LastName = lastName;
            FirstName = firstName;
            Patronymic = patronymic;
            BirthDate = birthDate;
            Phone = phone;
            Email = email;
            Login = string.IsNullOrWhiteSpace(login) ? "user" + Id : login;
        }

        protected Person(int id, string lastName, string firstName, DateTime birthDate)
            : this(id, lastName, firstName, "", birthDate, "", "", "")
        {
        }

        protected Person()
            : this(0, "none", "none", DateTime.Today.AddYears(-18))
        {
        }

        public virtual bool CanSell()
        {
            return false;
        }

        public virtual bool CanEditCatalog()
        {
            return false;
        }

        public virtual bool CanManageUsers()
        {
            return false;
        }

        public void SetPassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 4)
                throw new ArgumentException("Пароль должен быть не короче 4 символов");

            byte[] saltBytes = new byte[16];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(saltBytes);
            }
            Salt = Convert.ToBase64String(saltBytes);
            PasswordHash = Hash(password, saltBytes);
        }

        public bool CheckPassword(string password)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(PasswordHash) || string.IsNullOrEmpty(Salt))
                return false;
            byte[] saltBytes = Convert.FromBase64String(Salt);
            return Hash(password, saltBytes) == PasswordHash;
        }

        public int CompareTo(Person other)
        {
            if (other == null)
                return 1;
            int result = string.Compare(LastName, other.LastName, StringComparison.CurrentCultureIgnoreCase);
            if (result == 0)
                result = string.Compare(FirstName, other.FirstName, StringComparison.CurrentCultureIgnoreCase);
            return result;
        }

        public override string ToString()
        {
            return $"{FullName} ({Role}, {Login})";
        }

        private static string CheckName(string value, string field, bool required)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                if (required)
                    throw new ArgumentException(field + " не может быть пустой");
                return string.Empty;
            }
            value = value.Trim();
            if (!Regex.IsMatch(value, @"^[\p{L}\- ]+$"))
                throw new ArgumentException(field + " может содержать только буквы, пробел и дефис");
            return value;
        }

        private static string Hash(string password, byte[] saltBytes)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 10000))
            {
                return Convert.ToBase64String(pbkdf2.GetBytes(32));
            }
        }
    }
}