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
        IEmployeeRepository employeeRepository;
        IDepartmentRepository departmentRepository;
        public EmployeesController(IEmployeeRepository _employeeRepository, IDepartmentRepository _departmentRepository)
        {
            employeeRepository = _employeeRepository;
            departmentRepository = _departmentRepository;
        }

        [Authorize]
        public ViewResult GetView()
        {

            EmployeeViewModel employeeVeiwModel = new EmployeeViewModel();
            employeeVeiwModel.Employees = employeeRepository.GetAll();
            employeeVeiwModel.Departments = departmentRepository.GetAll();

            return View("Home", employeeVeiwModel);
        }


        public IActionResult AddForm()
        {
            ViewBag.departments = departmentRepository.GetAll().ToList();
            return View("AddForm");
        }

        public IActionResult InsertActualy(Employee employee)
        {

            try
            {
                if (ModelState.IsValid == true)
                {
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
            employeeRepository.Delete(id);

            return RedirectToAction("GetView");
        }

        public IActionResult Show(int id)
        {
            Employee employee = employeeRepository.GetById(id);
            return View("Show", employee);
        }

        public IActionResult Update(int id)
        {
            Employee employee = employeeRepository.GetById(id);

            return View("Update", employee);
        }

        public IActionResult UpdateActually(Employee employee)
        {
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
