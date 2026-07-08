
using EmployeeManagementSystemApi.Model;

namespace EmployeeManagementSystemApi.Repository
{
    public interface IDPrtRepo
    {
        Task<List<Department>> GetAll();
        Task<Department> AddDepartment(Department department);
    }
}
