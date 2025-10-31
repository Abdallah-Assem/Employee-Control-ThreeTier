

namespace ThreeTier.BLL.ModelVM.Employee
{
    public class EditEmployeeVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        public int DeptId { get; set; }
        public IFormFile? Image { get; set; }
        public string? OldImage { get; set; }
    }
}
