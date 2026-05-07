namespace WebApplication1.Models
{
    public class EmployeeData
    {
        public List<Employee> employees;
        public EmployeeData()
        {
            employees = new List<Employee>()
            {
                new Employee(){Id=1, Name="omar", Salary=5000, DepartmentId=1},
                new Employee(){Id=2, Name="ahmed", Salary=4500, DepartmentId=2},
                new Employee(){Id=3, Name="karim", Salary=4000, DepartmentId=3},
                new Employee(){Id=4, Name="mohamed", Salary=3500, DepartmentId=4},
                new Employee(){Id=5, Name="saber", Salary=3000, DepartmentId=5}

            };
        }
    }
}
