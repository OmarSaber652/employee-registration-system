using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.IRepository;
using WebApplication1.Models;
using WebApplication1.Repository;
using WebApplication1.ViewModel;

namespace WebApplication1.Controllers
{
    public class EmployeesController : Controller
    {
        //EmployeeDepartmentDC employeeData = new EmployeeDepartmentDC();
        IEmployeeRepository employeeRepository;
        IDepartmentRepository departmentRepository;
        public EmployeesController(IEmployeeRepository _employeeRepository, IDepartmentRepository _departmentRepository)
        {
            employeeRepository = _employeeRepository;
            departmentRepository = _departmentRepository;
        }

        //[Authorize]
        //[ResponseCache(Duration = , Location =)]
        public ViewResult GetView()
        {
            ////ViewResult result = new ViewResult();
            ////result.ViewName = "Home";
            ////return result;
            //List<Employee> employees = employeeData.Employees.ToList();
            //List<Department> departments = employeeData.Departments.ToList();
            //model.employees = employees;
            //model.departments = departments;
            //ViewData["Departments"] = departments;
            ////ViewBag.Departments = departments;
            ///
            EmployeeViewModel employeeVeiwModel = new EmployeeViewModel();
            employeeVeiwModel.Employees = employeeRepository.GetAll();
            employeeVeiwModel.Departments = departmentRepository.GetAll();

            return View("Home", employeeVeiwModel);
        }


        public IActionResult AddForm()
        {
            //List<Department> departments = employeeData.Departments.ToList();
            //ViewBag.departments = employeeData.Departments.ToList();
            ViewBag.departments = departmentRepository.GetAll().ToList();
            return View("AddForm");
        }

        public IActionResult InsertActualy(Employee employee)
        {

            try
            {
                if (ModelState.IsValid == true)
                {
                    //Employee employee1 = new Employee()
                    //{
                    //    Id = employee.Id,
                    //    Name = employee.Name,
                    //    Age = employee.Age,
                    //    Salary = employee.Salary,
                    //    DepartmentId = employee.DepartmentId
                    //};
                    //employeeData.Employees.Add(employee1);
                    //employeeData.SaveChanges();
                    employeeRepository.Insert(employee);
                    return RedirectToAction("GetView");
                }

                return RedirectToAction("AddForm");
            }
            catch(Exception ex)
            {
                ModelState.AddModelError("", ex.Message.ToString());
                return View("AddForm", employee);
            }



        }

        public IActionResult Delete(int id)
        {
            //Employee employee = employeeData.Employees.FirstOrDefault(s => s.Id == id);
            //employeeData.Employees.Remove(employee);
            //employeeData.SaveChanges();
            employeeRepository.Delete(id);

            return RedirectToAction("GetView");
        }

        public IActionResult Show(int id)
        {
            //Employee employee = employeeData.Employees.FirstOrDefault(s => s.Id == id);
            Employee employee = employeeRepository.GetById(id);
            return View("Show", employee);
        }

        public IActionResult Update(int id)
        {
            //Employee employee = employeeData.Employees.FirstOrDefault(s => s.Id == id);
            Employee employee = employeeRepository.GetById(id);

            return View("Update", employee);
        }

        public IActionResult UpdateActually(Employee employee)
        {
            //Employee employee1 = employeeData.Employees.FirstOrDefault(s => s.Id == employee.Id);
            //employee1.Name = employee.Name;
            //employee1.Salary = employee.Salary;
            //employee1.Age = employee.Age;
            //employee1.DepartmentId = employee.DepartmentId;
            //employeeData.SaveChanges();


            try
            {
                if (ModelState.IsValid == true)
                {

                    employeeRepository.Update(employee);
                    return RedirectToAction("GetView");
                }
                else
                {
                    return View("Update", employee);
                }

            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message.ToString());
                return View("Update", employee);
            }
        }
    }
}
