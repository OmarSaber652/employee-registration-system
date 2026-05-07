using WebApplication1.Models;

namespace WebApplication1.IRepository
{
    public interface IEmployeeRepository
    {
        public List<Employee> GetAll();
        public Employee GetById(int id);
        public Employee GetByName(string name);
        public void Delete(int id);
        public void Insert(Employee employee);
        public void Update(Employee employee);
    }
}
