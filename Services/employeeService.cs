using webAPIpract.Model;

namespace webAPIpract.Services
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

    public class employeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        // DbContext instance creation
        public employeeService(AppDbContext context)
        {
            _context = context;
        }

        // for POST
        public string AddEmployee(employeeModel emp)
        {
            _context.Employees.Add(emp);
            _context.SaveChanges();
            return $"Employee {emp.FullName} added successfully!";
        }

        // for GET
        public List<employeeModel> GetAllEmployees()
        {
            return _context.Employees.ToList();
        }

        // for GET - by id
        public employeeModel GetEmployeeById(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null)
            {
                throw new KeyNotFoundException($"Employee not found.");
            }
            return employee;
        }

        // for PUT
        public employeeModel UpdateEmployee(int id, employeeModel emp)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null)
            {
                throw new KeyNotFoundException("Employee not found.");
            }
            employee.FullName = emp.FullName;
            employee.Email = emp.Email;
            employee.Department = emp.Department;
            _context.SaveChanges();
            return emp;
        }

        // for PATCH
        public string ModifyEmployee(int id, string dept)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null)
            {
                throw new KeyNotFoundException("Employee not found.");
            }

            employee.Department = dept;
            _context.Entry(employee).Property(x => x.Department).IsModified = true;
            _context.SaveChanges();

            return $"Employee record has been modified successfully!";
        }

        // for DELETE
        public string DeleteEmployee(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null)
            {
                throw new KeyNotFoundException("Employee not found.");
            }
            _context.Employees.Remove(employee);
            _context.SaveChanges();
            return $"Employee has been deleted successfully!";
        }

    }
}