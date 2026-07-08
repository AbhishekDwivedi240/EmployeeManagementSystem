using EmployeeManagementSystemApi.Model;

namespace EmployeeManagementSystemApi.Repository
{
    public interface IRoleRepo
    {
        Task<List<Role>> Getall();
        Task<Role> AddRole(Role role);
    }
}
