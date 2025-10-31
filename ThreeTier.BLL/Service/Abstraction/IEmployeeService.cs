
namespace ThreeTier.BLL.Service.Abstraction
{
    public interface IEmployeeService
    {
        Response<List<GetEmployeeVM>> GetActiveEmployee();
        Response<List<GetEmployeeVM>> GetNotActiveEmployee();
        Response<GetEmployeeVM> GetEmployeeById(int id);
        Response<CreateEmployeeVM> Create(CreateEmployeeVM model, string image);
        Response<EditEmployeeVM> Update(EditEmployeeVM model, string image);
        bool DeleteEmployee(int id);


    }
}
