
using Microsoft.EntityFrameworkCore;

namespace ThreeTier.DAL.Repo.Impelementation
{
    public class EmployeeRepo : IEmployeeRepo
    {
        private readonly ThreeTierDbContext Db;
        public EmployeeRepo(ThreeTierDbContext Db)
        {
            this.Db = Db;
        }
        public bool Add(Employee employee)
        {
            try
            {
                var result = Db.Employees.Add(employee);
                Db.SaveChanges();
                if (result.Entity.Id > 0)
                    return true;
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool Edit(Employee newEmp)
        {
            try
            {
                var OldEmp = Db.Employees.FirstOrDefault(e => e.Id == newEmp.Id);
                if (OldEmp != null)
                {
                    OldEmp.Update(newEmp.Name, newEmp.Salary, newEmp.UpdatedBy, newEmp.Age, newEmp.DeptId, newEmp.File);
                    Db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Employee> GetAll(Expression<Func<Employee, bool>>? Filter = null)
        {
            try
            {
                if (Filter != null)
                {
                    var result = Db.Employees.Include(d => d.Department).Where(Filter).ToList();
                    return result;
                } else
                {
                    var result = Db.Employees.ToList();
                    return result;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Employee GetById(int id)
        {
            try
            {
                var result = Db.Employees.Include(d => d.Department).FirstOrDefault(e =>  id == e.Id);
                return result;

            }catch
            {
                throw;
            }
        }

        public bool ToggleEmployee(int id)
        {
            try
            {
                var OldEmp = Db.Employees.FirstOrDefault(e => e.Id == id);
                if (OldEmp != null)
                {
                    var result = OldEmp.ToggleStatus("Essam");
                    if (result)
                    {
                        Db.SaveChanges();
                        return true;
                    }
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
