
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace WpfApp1КурсоваяПопытка1
{
    public class UserStorage
    {
        private List<Person> users = new List<Person>();
        private string path;

        public UserStorage(string path)
        {
            this.path = path;
        }

        public int Count
        {
            get { return users.Count; }
        }

        public List<Person> GetAll()
        {
            return new List<Person>(users);
        }

        public List<Customer> GetCustomers()
        {
            List<Customer> result = new List<Customer>();
            foreach (Person p in users)
            {
                Customer customer = p as Customer;
                if (customer != null)
                    result.Add(customer);
            }
            return result;
        }

        public List<Employee> GetEmployees()
        {
            List<Employee> result = new List<Employee>();
            foreach (Person p in users)
            {
                Employee employee = p as Employee;
                if (employee != null)
                    result.Add(employee);
            }
            return result;
        }

        public int NextPrescriptionId()
        {
            int max = 0;
            foreach (Customer customer in GetCustomers())
            {
                foreach (Prescription prescription in customer.Prescriptions)
                {
                    if (prescription.Id > max)
                        max = prescription.Id;
                }
            }
            return max + 1;
        }

        public Person FindByLogin(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
                return null;
            foreach (Person p in users)
            {
                if (string.Equals(p.Login, login.Trim(), StringComparison.CurrentCultureIgnoreCase))
                    return p;
            }
            return null;
        }

        public Person Login(string login, string password)
        {
            Person user = FindByLogin(login);
            if (user == null || !user.CheckPassword(password))
                return null;
            return user;
        }

        public void Register(Person user, string password)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));
            if (FindByLogin(user.Login) != null)
                throw new ArgumentException("Пользователь с таким логином уже есть");

            user.SetPassword(password);
            user.Id = NextId();
            users.Add(user);
            Save();
        }

        public bool Remove(string login)
        {
            Person user = FindByLogin(login);
            if (user == null)
                return false;
            users.Remove(user);
            Save();
            return true;
        }

        public void Save()
        {
            string json = JsonConvert.SerializeObject(users, CreateSettings());
            File.WriteAllText(path, json, Encoding.UTF8);
        }

        public void Load()
        {
            users.Clear();
            if (!File.Exists(path))
                return;

            string json = File.ReadAllText(path, Encoding.UTF8);
            List<Person> loaded = JsonConvert.DeserializeObject<List<Person>>(json, CreateSettings());
            if (loaded != null)
                users.AddRange(loaded);
        }

        private int NextId()
        {
            int max = 0;
            foreach (Person p in users)
            {
                if (p.Id > max)
                    max = p.Id;
            }
            return max + 1;
        }

        private static JsonSerializerSettings CreateSettings()
        {
            JsonSerializerSettings settings = new JsonSerializerSettings();
            settings.TypeNameHandling = TypeNameHandling.Auto;
            settings.Formatting = Formatting.Indented;
            settings.Converters.Add(new StringEnumConverter());
            return settings;
        }
    }
}