


using ThreeTier.DAL.Repo.Impelementation;

namespace ThreeTier.DAL.Entity
{
    public class Employee
    {
        protected Employee() { }
        public Employee(string name, decimal salary, string creatotUser, int age, int? deptId, string? file)
        {
            Name = name;
            Salary = salary;
            CreatedBy = creatotUser;
            CreatedOn = DateTime.Now;
            Age = age;
            DeptId = deptId;
            File = file;
        }

        public int Id { get; private set; }
        public string Name { get; private set; }
        public int Age { get; private set; }
        public decimal Salary { get; private set; }
        public string? File { get; private set; }
        public int? DeptId { get; private set; }
        public Department Department { get; private set; }
        public DateTime CreatedOn { get; private set; }
        public DateTime? UpdatedOn { get; private set; }
        public DateTime? DeletedOn { get; private set; }
        public string? CreatedBy { get; private set; }
        public string? UpdatedBy { get; private set; }
        public string? DeletedBy { get; private set; }
        public bool IsDeleted { get; private set; }

        public void Update(string name, decimal salary, string updatedUser, int age, int? deptId, string? file)
        {
            Name = name;
            Salary = salary;
            UpdatedBy = updatedUser;
            UpdatedOn = DateTime.Now;
            Age = age;
            DeptId = deptId;
            File = file;
        }
        public bool ToggleStatus(string DeletedUser)
        {
            //if (DeletedUser.IsNullOrEmpty())
            //{
                IsDeleted = !IsDeleted;
                DeletedBy = DeletedUser;
                DeletedOn = DateTime.Now;
                return true;
            //}
            //return false;
        }
    }
}
