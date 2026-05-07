using WebApplication1.IRepository;
using WebApplication1.Models;

namespace WebApplication1.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        //EmployeeDepartmentDC employeeDepartmentDC = new EmployeeDepartmentDC();
        EmployeeDepartmentDC employeeDepartmentDC;
        public EmployeeRepository(EmployeeDepartmentDC _employeeDepartmentDC)
        {
            employeeDepartmentDC = _employeeDepartmentDC;
        }
        public void Delete(int id)
        {
            //Employee employee = employeeDepartmentDC.Employees.FirstOrDefault(s => s.Id == id);
            Employee employee = GetById(id);
            employeeDepartmentDC.Employees.Remove(employee);
            employeeDepartmentDC.SaveChanges();
        }

        public List<Employee> GetAll()
        {
            List<Employee> employees = employeeDepartmentDC.Employees.ToList();
            return employees;
        }

        public Employee GetById(int id)
        {
            //Employee employee = employeeDepartmentDC.Employees.FirstOrDefault(s => s.Id == id);
            Employee employee = GetById(id);
            return employee;
        }

        public Employee GetByName(string name)
        {
            Employee employee = employeeDepartmentDC.Employees.FirstOrDefault(s => s.Name == name);
            return employee;
        }

        public void Insert(Employee employee)
        {
            employeeDepartmentDC.Employees.Add(employee);
            employeeDepartmentDC.SaveChanges();
        }

        public void Update(Employee employee)
        {
            //Employee employee1 = employeeDepartmentDC.Employees.FirstOrDefault(s => s.Id == employee.Id);
            Employee employee1 = GetById(employee.Id);
            employee.Name = employee1.Name;
            employee.Salary = employee1.Salary;
            employee.Age = employee1.Age;
            employee.DepartmentId = employee1.DepartmentId;
            employeeDepartmentDC.SaveChanges();
        }
    }

}
