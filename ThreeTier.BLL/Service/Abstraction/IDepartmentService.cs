
using ThreeTier.BLL.ModelVM.Dept;

namespace ThreeTier.BLL.Service.Abstraction
{
    public interface IDepartmentService
    {
        Response<List<GetDepartmentVM>> GetDepartments();
    }
}
