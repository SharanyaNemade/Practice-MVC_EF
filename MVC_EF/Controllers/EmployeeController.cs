using Microsoft.AspNetCore.Mvc;
using MVC_EF.Interface;
using MVC_EF.Models;
using MVC_EF.Services;

namespace MVC_EF.Controllers
{
    public class EmployeeController : Controller
    {

        IEmployeeService service;

        public EmployeeController(IEmployeeService service)
        {
            this.service = service;
        }

        //  View All Employees
        // GET : Employee/Index
        public IActionResult Index()
        {
            var employees = service.GetAllEmployees();
            return View(employees);
        }


        //  View Single Employee
        // GET : Employee/Details/5
        public IActionResult Details(int id)
        {
            var employee = service.GetEmployeeById(id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }



        //  Open Create Form
        // GET : Employee/Create
        public IActionResult Create()
        {
            return View();
        }


        //  Save Employee
        // POST : Employee/Create
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                service.AddEmployee(employee);
                return RedirectToAction("Index");
            }

            return View(employee);
        }


        //  Load Employee Data
        // GET : Employee/Edit/5
        public IActionResult Edit(int id)
        {
            var employee = service.GetEmployeeById(id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }


        //  Update Employee
        // POST : Employee/Edit
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                service.UpdateEmployee(employee);
                return RedirectToAction("Index");
            }

            return View(employee);
        }


        //  Show Confirmation
        // GET : Employee/Delete/5
        public IActionResult Delete(int id)
        {
            var employee = service.GetEmployeeById(id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }


        //  Delete Employee
        // POST : Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            service.DeleteEmployeeById(id);

            return RedirectToAction("Index");
        }
    }
}
