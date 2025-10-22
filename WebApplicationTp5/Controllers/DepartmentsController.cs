using MesClasses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplicationTp5.Models.Repositories;

namespace WebApplicationTp5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentRepository departmentRepository;

        public DepartmentsController(IDepartmentRepository departmentRepository)
        {
            this.departmentRepository = departmentRepository;
        }

        // ➕ POST: api/departments
        [HttpPost]
        public ActionResult<Department> CreateDepartment([FromBody] Department department)
        {
            try
            {
                if (department == null)
                    return BadRequest();

                // Ajout direct via DbContext (si pas de méthode AddDepartment dans le repo)
                departmentRepository.AddDepartment(department);
                return CreatedAtAction(nameof(GetDepartment),
                    new { departmentId = department.DepartmentId }, department);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error creating department");
            }
        }

        // 🔍 GET: api/departments/{id}
        [HttpGet("{departmentId:int}")]
        public ActionResult<Department> GetDepartment(int departmentId)
        {
            var dept = departmentRepository.GetDepartment(departmentId);
            if (dept == null) return NotFound();
            return dept;
        }
        // 🔍 GET: api/departments
        [HttpGet]
        public ActionResult<IEnumerable<Department>> GetDepartments()
        {
            try
            {
                var departments = departmentRepository.GetDepartments();
                return Ok(departments);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Error retrieving departments from the database");
            }
        }

    }
}
