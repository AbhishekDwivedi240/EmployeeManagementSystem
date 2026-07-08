using EmployeeManagementSystemApi.Model;

namespace EmployeeManagementSystemApi.Service
{
    public interface IRoleService
    {
        public Task<List<Role>> GetAll();
        public Task<Role> AddRole(Role role);   
    }
}
