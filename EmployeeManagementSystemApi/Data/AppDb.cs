using EmployeeManagementSystemApi.Model;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystemApi.Data
{
    public class AppDb:DbContext
    {
        public AppDb(DbContextOptions<AppDb>options):base(options) { }

        public DbSet<Employee>Employees { get; set; }
        public DbSet<Department>Departments { get; set; }
        public DbSet<Role> Roles {  get; set; }
        public DbSet<User> Users {  get; set; }
    }
}
