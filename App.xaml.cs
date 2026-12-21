using System;
using System.IO;
using System.Windows;
 
namespace WpfApp1КурсоваяПопытка1
{
    public partial class App : Application
    {
        public static Pharmacy Pharmacy = new Pharmacy();
        public static UserStorage Users;
        public static Person CurrentUser;

        private static readonly string ProductsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "products.json");
        private static readonly string UsersPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.json");

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            Users = new UserStorage(UsersPath);
            Users.Load();

            if (Users.FindByLogin("admin") == null)
            {
                Admin admin = new Admin(0, "Администратор", "Главный", "", DateTime.Today.AddYears(-30), "", "", "admin", 0, DateTime.Today);
                Users.Register(admin, "admin1234");
            }

            Pharmacy.Load(ProductsPath);

            if (Pharmacy.Count == 0)
                AddDemoProducts();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            SaveAll();
            base.OnExit(e);
        }

        public static void SaveAll()
        {
            Users.Save();
            Pharmacy.Save(ProductsPath);
        }

        private static void AddDemoProducts()
        {
            Pharmacy.Add(new Medicine("Парацетамол", DateTime.Today.AddYears(2), 4.50m, 50));
            Pharmacy.Add(new PrescriptionMedicine("Амоксициллин", DateTime.Today.AddMonths(8), 12.30m, 20));
            Pharmacy.Add(new Cosmetics("Крем для рук", DateTime.Today.AddYears(2), 7.20m, 15));
            Pharmacy.Add(new MedicalDevice("Тонометр", DateTime.Today.AddYears(5), 85m, 5));
            Pharmacy.Add(new Supplement("Витамин C", DateTime.Today.AddDays(20), 11m, 40));
            Pharmacy.Add(new Medicine("Аспирин (просрочен)", DateTime.Today.AddDays(-10), 3m, 8));
            Pharmacy.Save(ProductsPath);
        }
    }
}