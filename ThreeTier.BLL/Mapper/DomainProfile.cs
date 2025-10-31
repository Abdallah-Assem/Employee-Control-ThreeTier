
using ThreeTier.BLL.ModelVM.Dept;

namespace ThreeTier.BLL.Mapper
{
    public class DomainProfile : Profile
    {
        public DomainProfile() 
        {
            CreateMap<Employee, GetEmployeeVM>().ReverseMap();
            CreateMap<Employee, CreateEmployeeVM>().ReverseMap();
            CreateMap<Department, GetDepartmentVM>().ReverseMap();

        }
    }
}
