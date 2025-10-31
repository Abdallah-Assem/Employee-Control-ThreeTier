

namespace ThreeTier.BLL.Service.Impelementation
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo employeerepo;
        private readonly IMapper mapper;

        public EmployeeService(IEmployeeRepo employeeRepo, IMapper mapper)
        {
            this.employeerepo = employeeRepo;
            this.mapper = mapper;
        }
        public Response<List<GetEmployeeVM>> GetActiveEmployee()
        {
            try
            {
                var result = employeerepo.GetAll(emp => emp.IsDeleted == false);
                //List<GetEmployeeVM> mapp = new List<GetEmployeeVM>();
                //foreach (var item in result)
                //{
                //    mapp.Add(new GetEmployeeVM() { Id = item.Id, Name = item.Name });
                //}
                var mapp = mapper.Map<List<GetEmployeeVM>>(result);
                return new Response<List<GetEmployeeVM>>(mapp, null, false);
            }
            catch (Exception ex)
            {
                return new Response<List<GetEmployeeVM>>(null, ex.Message, true);
            } 
        }
        public Response<List<GetEmployeeVM>> GetNotActiveEmployee()
        {
            try
            {
                var employees = employeerepo.GetAll(emp => emp.IsDeleted == true);
                //List<GetEmployeeVM> mapp = new List<GetEmployeeVM>();
                //foreach(var item in employees)
                //{
                //    mapp.Add(new GetEmployeeVM() { Id = item.Id, Name = item.Name });
                //}
                var mapp = mapper.Map<List<GetEmployeeVM>>(employees);
                return new Response<List<GetEmployeeVM>>(mapp, null, false);
            }
            catch (Exception ex) 
            {

                return new Response<List<GetEmployeeVM>>(null, ex.Message, true);
            }
        }

        public Response<GetEmployeeVM> GetEmployeeById(int id)
        {
            try
            {
                var emp = employeerepo.GetById(id);
                var mapp = mapper.Map<GetEmployeeVM>(emp);
                return new Response<GetEmployeeVM>(mapp, null, false);
            }
            catch (Exception ex)
            {
                return new Response<GetEmployeeVM>(null, ex.Message, true);
            }
        }
        public bool DeleteEmployee(int id)
        {
            try
            {
                var Emp = employeerepo.ToggleEmployee(id);
                return true;
            }
            catch (Exception)
            {
                return false;  
            }
        }

        public Response<CreateEmployeeVM> Create(CreateEmployeeVM model, string image)
        {
            try
            {
                var emp = new Employee(model.Name, model.Salary, "Essam", model.Age, model.DeptId, image);
                var result = employeerepo.Add(emp);
                if (result)
                {
                    return new Response<CreateEmployeeVM>(model, null, false);
                }
                return new Response<CreateEmployeeVM>(model, "There are problem to save data", true);
            }
            catch (Exception ex)
            {
                return new Response<CreateEmployeeVM>(model, ex.Message, true);
            }
        }

        public Response<EditEmployeeVM> Update(EditEmployeeVM model, string image)
        {
            try
            {
                var oldEmp = employeerepo.GetById(model.Id);
                if (oldEmp != null)
                {
                    oldEmp.Update(model.Name, model.Salary, "Essam", model.Age, model.DeptId, image);
                    var result = employeerepo.Edit(oldEmp);
                    if (result) {
                        return new Response<EditEmployeeVM>(model, null, false);
                    }
                    return new Response<EditEmployeeVM>(model, "Problem Updating data", true);
                };
                return new Response<EditEmployeeVM>(model, "Employee Not Found", true);


            }
            catch (Exception ex)
            {
                return new Response<EditEmployeeVM>(model, ex.Message, true);
            }
        }
    }   
        
}
