using EmployeeManagementSystemApi.Model;
using EmployeeManagementSystemApi.Repository;

namespace EmployeeManagementSystemApi.Service
{
    public class DprtService:IDprtService
    {
        private IDPrtRepo _Repo;

        public DprtService(IDPrtRepo dPrtRepo) {
        _Repo = dPrtRepo;
        }

        public async Task<List<Department>> GetAll()
        {
         return await  _Repo.GetAll();
        }

        public async Task<Department> AddDprt(Department department)
        {
          return await _Repo.AddDepartment(department);
        }

    }
}
