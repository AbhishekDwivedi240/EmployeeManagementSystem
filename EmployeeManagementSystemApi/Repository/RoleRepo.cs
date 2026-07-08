using EmployeeManagementSystemApi.Data;
using EmployeeManagementSystemApi.Model;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystemApi.Repository
{
    public class RoleRepo:IRoleRepo
    {
        private AppDb _db;

        public RoleRepo(AppDb appDb) { 
            _db = appDb;
        }

        public async Task<List<Role>> Getall()
        {
            return await _db.Roles.ToListAsync();
        }

        public async Task<Role>AddRole(Role role)
        {
            await _db.Roles.AddAsync(role);
            return role;
        }
    }
}
