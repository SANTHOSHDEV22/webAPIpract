using webAPIpract.Model;

namespace webAPIpract.Interfaces
{
    public interface IEmployeeService
    {
        string AddEmployee(employeeModel emp);
        List<employeeModel> GetAllEmployees();
        employeeModel GetEmployeeById(int id);
        employeeModel UpdateEmployee(int id, employeeModel emp);
        string ModifyEmployee(int id, string dept);
        string DeleteEmployee(int id);
    }
}
