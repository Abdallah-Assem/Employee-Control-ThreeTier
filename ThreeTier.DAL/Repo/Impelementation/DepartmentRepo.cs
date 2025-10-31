

namespace ThreeTier.DAL.Repo.Impelementation
{
    public class DepartmentRepo : IDepartmentRepo
    {
        private readonly ThreeTierDbContext Db;
        public DepartmentRepo(ThreeTierDbContext Db)
        {
            this.Db = Db;
        }
        public bool Add(Department dept)
        {
            try
            {
                var result = Db.Departments.Add(dept);
                Db.SaveChanges();
                if (result.Entity.DeptId > 0)
                    return true;
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }


        public List<Department> GetAll(Expression<Func<Department, bool>>? Filter = null)
        {
            try
            {
                if (Filter != null)
                {
                    var result = Db.Departments.Where(Filter).ToList();
                    return result;
                }
                else
                {
                    var result = Db.Departments.ToList();
                    return result;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Department GetById(int id)
        {
            try
            {
                var result = Db.Departments.FirstOrDefault(e => id == e.DeptId);
                return result;

            }
            catch
            {
                throw;
            }
        }

    }
}
