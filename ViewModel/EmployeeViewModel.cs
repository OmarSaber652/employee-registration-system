using WebApplication1.Models;

namespace WebApplication1.ViewModel
{
    public class EmployeeViewModel
    {
        public List<Employee> Employees { get; set; } = new List<Employee>();
        public List<Department> Departments { get; set; } = new List<Department>();

    }
}
