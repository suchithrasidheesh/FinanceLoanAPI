using FinanceLoanAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinanceLoanAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetEmployees()
        {
            var employee = new List<Employee>
            {
                new Employee {
                    Id = 1,
                    Name="Suchithra",
                    Email="suchi.kp650@gmail.com",
                    Department="IT",
                    JoiningDate=DateTime.Now
                }
                 
            };
            return Ok(employee);
        }
    }
}
