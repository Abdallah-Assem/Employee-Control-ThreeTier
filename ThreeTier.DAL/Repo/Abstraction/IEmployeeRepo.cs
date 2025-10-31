



namespace ThreeTier.DAL.Repo.Abstraction
{
    public interface IEmployeeRepo
    {
        //Command
        bool Add(Employee employee);
        bool Edit(Employee employee);
        bool ToggleEmployee(int id);

        //Query
        Employee GetById(int id);
        List<Employee> GetAll(Expression<Func<Employee, bool>>? Filter = null);
    }
}
