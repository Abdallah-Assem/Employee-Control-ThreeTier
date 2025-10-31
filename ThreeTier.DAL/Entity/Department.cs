


namespace ThreeTier.DAL.Entity
{
    public class Department
    {
        protected Department() { }
        public Department(string name, string area, string creatotUser)
        {
            Name = name;
            Area = area;
            CreatedBy = creatotUser;
            CreatedOn = DateTime.Now;
        }
        [Key]
        public int DeptId { get; private set; }
        public string Name { get; private set; }
        public string Area { get; private set; }
        public ICollection<Employee> Employees { get; private set; }
        public DateTime CreatedOn { get; private set; }
        public DateTime? UpdatedOn { get; private set; }
        public DateTime? DeletedOn { get; private set; }
        public string? CreatedBy { get; private set; }
        public string? UpdatedBy { get; private set; }
        public string? DeletedBy { get; private set; }
        public bool IsDeleted { get; private set; }
    }
}
