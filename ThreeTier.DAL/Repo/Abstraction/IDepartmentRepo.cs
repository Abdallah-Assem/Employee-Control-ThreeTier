

namespace ThreeTier.DAL.Repo.Abstraction
{
    public interface IDepartmentRepo
    {
        //Command
        bool Add(Department dept);


        //Query
        Department GetById(int id);
        List<Department> GetAll(Expression<Func<Department, bool>>? Filter = null);
    }
}
