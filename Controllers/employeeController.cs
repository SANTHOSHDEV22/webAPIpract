using Microsoft.AspNetCore.Mvc;
using webAPIpract.Model;
using webAPIpract.Services;

namespace webAPIpract.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class employeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        // Constructor injection of the employee service
        public employeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // POST: /employee/addUser
        [HttpPost("addUser")]
        public IActionResult AddEmployee([FromBody] employeeModel emp)
        {
            string result = _employeeService.AddEmployee(emp);
            return Ok(result);
        }

        // GET: /employee/listUser
        [HttpGet("listUser")]
        public IActionResult GetAllEmployees()
        {
            List<employeeModel> employees = _employeeService.GetAllEmployees();
            return Ok(employees);
        }

        // GET: /employee/getUser?id=1
        [HttpGet("getUser/{id}")]
        public IActionResult GetEmployeeById([FromQuery] int id)
        {
            try
            {
                var employee = _employeeService.GetEmployeeById(id);
                return Ok(employee);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        // PUT: /employee/updateUser/{id}
        [HttpPut("updateUser/{id}")]
        public IActionResult UpdateEmployee(int id, [FromBody] employeeModel emp)
        {
            var updatedEmployee = _employeeService.UpdateEmployee(id, emp);
            return Ok(updatedEmployee);
        }

        // PATCH : /employee/modifyUser/{id}
        [HttpPatch("modifyUser/{id}")]
        public IActionResult ModifyEmployee(int id, string dept)
        {
            var modifyEmp = _employeeService.ModifyEmployee(id, dept);
            return Ok(modifyEmp);
        }

        // DELETE : /employee/deleteUser/{id}
        [HttpDelete(("deleteUser/{id}"))]
        public IActionResult DeleteUser(int id)
        {
            var delemp = _employeeService.DeleteEmployee(id);
            return Ok(delemp);
        }
    }
}
