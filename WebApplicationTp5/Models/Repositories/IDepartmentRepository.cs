using MesClasses;

namespace WebApplicationTp5.Models.Repositories
{
    public interface IDepartmentRepository
    {
        IEnumerable<Department> GetDepartments();
        Department GetDepartment(int departmentId);
        void AddDepartment(Department department);

    }
}
