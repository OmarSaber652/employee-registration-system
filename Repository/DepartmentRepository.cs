using WebApplication1.IRepository;
using WebApplication1.Models;

namespace WebApplication1.Repository
{
    public class DepartmentRepository : IDepartmentRepository
    {
        //EmployeeDepartmentDC employeeDepartmentDC = new EmployeeDepartmentDC();
        EmployeeDepartmentDC employeeDepartmentDC;
        public DepartmentRepository(EmployeeDepartmentDC _employeeDepartmentDC)
        {
            employeeDepartmentDC = _employeeDepartmentDC;
        }
        public void Delete(int id)
        {
            Department department = GetById(id);
            employeeDepartmentDC.Remove(department);
            employeeDepartmentDC.SaveChanges();
        }

        public List<Department> GetAll()
        {
            List<Department> departments = employeeDepartmentDC.Departments.ToList();
            return departments;
        }

        public Department GetById(int id)
        {
            Department department = employeeDepartmentDC.Departments.FirstOrDefault(s => s.Id == id);
            return department;
        }

        public Department GetByName(string name)
        {
            Department department = employeeDepartmentDC.Departments.FirstOrDefault(s => s.Name == name);
            return department;
        }

        public void Insert(Department department)
        {
            employeeDepartmentDC.Add(department);
            employeeDepartmentDC.SaveChanges();
        }

        public void Update(Department department)
        {
            Department department1 = GetById(department.Id);
            department1.Name = department.Name;
            employeeDepartmentDC.SaveChanges();
        }
    }
}
