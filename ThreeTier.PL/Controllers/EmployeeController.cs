using Microsoft.AspNetCore.Mvc;
using ThreeTier.BLL.Helper;
using ThreeTier.BLL.ModelVM.Employee;
using ThreeTier.BLL.Service.Abstraction;
using ThreeTier.BLL.Service.Impelementation;
using ThreeTier.DAL.Repo.Abstraction;
using ThreeTier.DAL.Repo.Impelementation;

namespace ThreeTier.PL.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService employeeService;
        private readonly IDepartmentService departmentService;

        public EmployeeController(IEmployeeService employeeService, IDepartmentService departmentService)
        {
            this.employeeService = employeeService;
            this.departmentService = departmentService;
            
        }
        public IActionResult GetAllEmployees()
        {
            var result = employeeService.GetActiveEmployee();
            return View(result);
        }
        public IActionResult GetAllDeletedEmployees()
        {
            var result = employeeService.GetNotActiveEmployee();
            return View(result);
        }

        public IActionResult GetEmployee(int id)
        {
            var result = employeeService.GetEmployeeById(id);
            return View(result);
        }

        public IActionResult Delete(int id)
        {
            employeeService.DeleteEmployee(id);
            return RedirectToAction("GetAllEmployees", "Employee");
        }
        [HttpGet]
        public IActionResult CreateEmployee()
        {
            //ViewBag.deptsName = departmentService.GetDepartments();
            return View();
        }
        [HttpPost]
        public IActionResult CreateEmployee(CreateEmployeeVM createEmployeeVM)
        {
            if (ModelState.IsValid)
            {
                string Image = Upload.UploadFile("Files", createEmployeeVM.Image);
                var result = employeeService.Create(createEmployeeVM, Image);
                if(!result.IsHaveErrorOrNo)
                {
                    return RedirectToAction("GetAllEmployees", "Employee");
                }
                ViewBag.Error = result.errorMessage;
            }
            //ViewBag.deptsName = departmentService.GetDepartments();
            return View(createEmployeeVM);
        }
        [HttpGet]
        public IActionResult EditEmployee(int id)
        {
            var oldEmp = employeeService.GetEmployeeById(id);
            if (oldEmp == null)
            {
                return RedirectToAction("EditEmployee", "Employee");
            }
            var mapp = new EditEmployeeVM
            {
                Id = oldEmp.result.Id,
                Name = oldEmp.result.Name,
                Age = oldEmp.result.Age,
                Salary = oldEmp.result.Salary,
                DeptId = oldEmp.result.DeptId,
                OldImage = oldEmp.result.File
            };
            //ViewBag.deptsName = departmentService.GetDepartments();
            return View(mapp);
        }
        [HttpPost]
        public IActionResult EditEmployee(EditEmployeeVM editEmployeeVM, int Id)
        {
            if (ModelState.IsValid)
            {
                string newImage = editEmployeeVM.OldImage;
                if (editEmployeeVM.Image != null)
                {
                    newImage = Upload.UploadFile("Files", editEmployeeVM.Image);
                }
                var result = employeeService.Update(editEmployeeVM, newImage);
                if (!result.IsHaveErrorOrNo)
                {
                    return RedirectToAction("GetAllEmployees", "Employee");
                }
                ViewBag.Error = result.errorMessage;
            }
            //ViewBag.deptsName = departmentService.GetDepartments();
            return View(GetAllEmployees);

        }
    }
}
