using System;

namespace WpfApp1КурсоваяПопытка1
{
    public class Admin : Employee
    {
        public override UserRole Role
        {
            get { return UserRole.Admin; }
        }

        public Admin(int id, string lastName, string firstName, string patronymic, DateTime birthDate, string phone, string email, string login, decimal salary, DateTime hireDate)
            : base(id, lastName, firstName, patronymic, birthDate, phone, email, login, salary, hireDate)
        {
        }

        public Admin(int id, string lastName, string firstName, DateTime birthDate)
            : this(id, lastName, firstName, "", birthDate, "", "", "", 0, DateTime.Today)
        {
        }

        public Admin()
            : this(0, "none", "none", DateTime.Today.AddYears(-18))
        {
        }

        public override bool CanEditCatalog()
        {
            return true;
        }

        public override bool CanManageUsers()
        {
            return true;
        }

        public void ResetPassword(Person user, string newPassword)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));
            user.SetPassword(newPassword);
        }
    }
}