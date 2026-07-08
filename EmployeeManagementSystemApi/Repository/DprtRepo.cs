using EmployeeManagementSystemApi.Data;

using EmployeeManagementSystemApi.Model;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystemApi.Repository
{
    public class DprtRepo:IDPrtRepo
    {
        private AppDb _Db;

        public DprtRepo(AppDb appDb)
        {
            _Db = appDb;
        }

        public async Task<List<Department>> GetAll()
        {
            if (_Db == null)
                throw new Exception("db is not exit");
            return await _Db.Departments.ToListAsync();
            
        }

        public async Task<Department> AddDepartment(Department department)
        {
            var dp = await _Db.AddAsync(department);
            await _Db.SaveChangesAsync();
            return department;
        }
    }
}
