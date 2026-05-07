using WebApplication1.Models;

namespace WebApplication1.IRepository
{
    public interface IDepartmentRepository
    {
        public List<Department> GetAll();
        public Department GetById(int id);
        public Department GetByName(string name);
        public void Delete(int id);
        public void Insert(Department department);
        public void Update(Department department);
    }
}
