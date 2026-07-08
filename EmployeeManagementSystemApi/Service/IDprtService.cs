using EmployeeManagementSystemApi.Model;

namespace EmployeeManagementSystemApi.Service
{
    public interface IDprtService
    {
        Task<List<Department>> GetAll();
        Task<Department> AddDprt(Department department);
    }
}
