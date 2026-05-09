using System.ComponentModel.DataAnnotations;
using WebApplication1.Models;

namespace WebApplication1.Validation
{
    public class UniqueAttribute : ValidationAttribute
    {
        EmployeeDepartmentDC employeeDepartmentDC;
        //public UniqueAttribute()
        //{
        //    employeeDepartmentDC = new EmployeeDepartmentDC();
        //}
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            string val = value.ToString();
            Employee employee = employeeDepartmentDC.Employees.FirstOrDefault(s => s.Name == val);
            if (employee == null)
            {
                return ValidationResult.Success;
            }
            else
            {
                return new ValidationResult("Name is Exist");
            }
        }
    }
}
