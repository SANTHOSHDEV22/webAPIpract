using Microsoft.AspNetCore.JsonPatch;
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

        // GET: /employee/getUser/1
        [HttpGet("getUser/{id}")]
        public IActionResult GetEmployeeById([FromRoute] int id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            return Ok(employee);
        }

        // PUT: /employee/updateUser/1
        [HttpPut("updateUser/{id}")]
        public IActionResult UpdateEmployee([FromRoute] int id, [FromBody] employeeModel emp)
        {
            var updatedEmployee = _employeeService.UpdateEmployee(id, emp);
            return Ok(updatedEmployee);
        }


        [HttpPatch("modifyUser/{id}")]
        public IActionResult ModifyEmployee([FromRoute] int id, [FromBody] JsonPatchDocument<employeeModel> patchDoc)
        {
            var employee = _employeeService.GetEmployeeById(id);
            patchDoc.ApplyTo(employee, ModelState);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var updatedEmp = _employeeService.UpdateEmployee(id, employee);
            return Ok(updatedEmp);
        }


        // DELETE: /employee/deleteUser/1
        [HttpDelete("deleteUser/{id}")]
        public IActionResult DeleteUser([FromRoute] int id)
        {
            var delemp = _employeeService.DeleteEmployee(id);
            return Ok(new { message = $"Employee with ID {id} deleted successfully." });
        }
    }
}
