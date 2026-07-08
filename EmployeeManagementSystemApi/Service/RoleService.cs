using EmployeeManagementSystemApi.Model;
using EmployeeManagementSystemApi.Repository;

namespace EmployeeManagementSystemApi.Service
{
    public class RoleService:IRoleService
    {
        private IRoleRepo Repo;

        public RoleService(IRoleRepo roleRepo) { 
        Repo = roleRepo;
        }

        public Task<List<Role>> GetAll()
        {
            return Repo.Getall();
        }

        public Task<Role> AddRole(Role role)
        {
            return Repo.AddRole(role);
        }
    }
}
