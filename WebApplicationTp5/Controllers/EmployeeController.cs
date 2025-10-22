using MesClasses;
using Microsoft.AspNetCore.Mvc;
using WebApplicationTp5.Models.Repositories;

namespace WebApplicationTp5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository employeeRepository;

        public EmployeesController(IEmployeeRepository employeeRepository)
        {
            this.employeeRepository = employeeRepository;
        }

        // 🔍 GET: api/employees
        [HttpGet]
        public async Task<ActionResult> GetEmployees()
        {
            try
            {
                var employees = await employeeRepository.GetEmployees();
                return Ok(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data from the database: {ex.Message}");
            }
        }

        // 🔍 GET: api/employees/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            try
            {
                var result = await employeeRepository.GetEmployee(id);
                if (result == null)
                    return NotFound($"Employee with ID {id} not found");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data from the database: {ex.Message}");
            }
        }

        // ➕ POST: api/employees
        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee([FromBody] Employee employee)
        {
            try
            {
                if (employee == null)
                    return BadRequest("Employee data is required");

                // Validation basique
                if (string.IsNullOrEmpty(employee.FirstName) || string.IsNullOrEmpty(employee.LastName))
                    return BadRequest("First name and last name are required");

                if (string.IsNullOrEmpty(employee.Email))
                    return BadRequest("Email is required");

                // Vérifier si l'email existe déjà
                var existing = await employeeRepository.GetEmployeeByEmail(employee.Email);
                if (existing != null)
                {
                    ModelState.AddModelError("email", "Employee email already in use");
                    return BadRequest(ModelState);
                }

                var createdEmployee = await employeeRepository.AddEmployee(employee);

                return CreatedAtAction(nameof(GetEmployee),
                    new { id = createdEmployee.EmployeeId }, createdEmployee);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error creating new employee record: {ex.Message}");
            }
        }

        // ✏️ PUT: api/employees/{id}
        [HttpPut("{id:int}")]
        public async Task<ActionResult<Employee>> UpdateEmployee(int id, [FromBody] Employee employee)
        {
            try
            {
                if (id != employee.EmployeeId)
                    return BadRequest("Employee ID mismatch");

                var existingEmployee = await employeeRepository.GetEmployee(id);
                if (existingEmployee == null)
                    return NotFound($"Employee with Id = {id} not found");

                var updatedEmployee = await employeeRepository.UpdateEmployee(employee);

                if (updatedEmployee == null)
                    return StatusCode(StatusCodes.Status500InternalServerError, "Error updating employee");

                return Ok(updatedEmployee);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error updating employee data: {ex.Message}");
            }
        }

        // ❌ DELETE: api/employees/{id}
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Employee>> DeleteEmployee(int id)
        {
            try
            {
                var employeeToDelete = await employeeRepository.GetEmployee(id);
                if (employeeToDelete == null)
                    return NotFound($"Employee with Id = {id} not found");

                var deletedEmployee = await employeeRepository.DeleteEmployee(id);

                if (deletedEmployee == null)
                    return StatusCode(StatusCodes.Status500InternalServerError, "Error deleting employee");

                return Ok(deletedEmployee);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error deleting employee: {ex.Message}");
            }
        }

        // 🔍 GET: api/employees/search?name={name}&gender={gender}
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Employee>>> Search(string name, Gender? gender)
        {
            try
            {
                var result = await employeeRepository.Search(name, gender);

                if (result == null || !result.Any())
                    return NotFound("No employees found matching the search criteria");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error searching employees: {ex.Message}");
            }
        }
    }
}