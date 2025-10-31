


namespace ThreeTier.BLL.Service.Impelementation
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepo departmentRepo;
        private readonly IMapper mapper;

        public DepartmentService(IDepartmentRepo departmentRepo, IMapper mapper)
        {
            this.departmentRepo = departmentRepo;
            this.mapper = mapper;
        }

        public Response<List<GetDepartmentVM>> GetDepartments()
        {
            try
            {
                var result = departmentRepo.GetAll(d => d.IsDeleted == false).ToList();
                var mapp = mapper.Map<List<GetDepartmentVM>>(result);
                return new Response<List<GetDepartmentVM>>(mapp, null, false);
            }
            catch (Exception ex)
            {
                return new Response<List<GetDepartmentVM>>(null, ex.Message, true);
            }
        }

    }
}
