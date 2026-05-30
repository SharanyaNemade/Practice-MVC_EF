using Microsoft.EntityFrameworkCore;
using MVC_EF.Data;
using MVC_EF.Interface;
using MVC_EF.Models;

namespace MVC_EF.Services
{
    public class EmployeeService : IEmployeeService
    {
        ApplicationDbContext db;


        public EmployeeService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public void AddEmployee(Employee employee)
        {
            db.Employees.Add(employee);
            db.SaveChanges();
        }

        public void DeleteEmployeeById(int id)
        {
            var emp = db.Employees.Find(id);

            if(emp != null)
            {
                db.Employees.Remove(emp);
                db.SaveChanges();
            }
        }

        public List<Employee> GetAllEmployees()
        {
            return db.Employees
                .Include(e => e.Manager)
                .ToList();
        }

        public Employee GetEmployeeById(int id)
        {
            return db.Employees.Find(id);
        }

        public void UpdateEmployee(Employee employee)
        {
            db.Employees.Update(employee);
            db.SaveChanges();
        }
    }
}
