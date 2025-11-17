using Microsoft.AspNetCore.Mvc;
using SimpleWebApi.Models;

namespace SimpleWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private static List<Employee> employees = new List<Employee>()
        {
            new Employee{Id=1, Name="Shemeel", Age=22,Department="IT"},
            new Employee{Id=2, Name="Nikhil",Age=25,Department="CS"},
            new Employee{Id=3, Name="Nivedh",Age=23,Department="IT"},
            new Employee{Id=4, Name="Mehaq",Age=24,Department="CS"},
        };

        [HttpGet]
        public ActionResult<IEnumerable<Employee>> GetEmployees()
        {
            return Ok(employees);
        }

        [HttpPost]
        public ActionResult AddEmployee(Employee newemployee)
        {
            newemployee.Id = employees.Count > 0 ? employees.Max(e => e.Id) + 1 : 1;
            employees.Add(newemployee);

            return Ok("Employees Added Successfully");
        }

        [HttpPut("{id}")]
        public ActionResult UpdateEmployee(int id,Employee employee)
        {
            var currentemployee = employees.FirstOrDefault(e => e.Id == id);
            if (currentemployee == null)
                return NotFound();

            currentemployee.Name = employee.Name;
            currentemployee.Age = employee.Age;
            currentemployee.Department = employee.Department;


            return Ok("Employee updated Successfully");
        }

        [HttpDelete]
        public ActionResult DeleteEmployee(int id)
        {
            var del=employees.FirstOrDefault(e => e.Id == id);
            if(del==null)
                return NotFound();

            employees.Remove(del);

            return Ok("Employee Deleted Successfully");
        }

    }
}
