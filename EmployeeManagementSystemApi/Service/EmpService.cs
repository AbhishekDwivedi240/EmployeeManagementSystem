using EmployeeManagementSystemApi.Model;
using EmployeeManagementSystemApi.Repository;

namespace EmployeeManagementSystemApi.Service
{
    public class EmpService:IEmpService
    {
        private IEmpRepo _Repo;

        public EmpService(IEmpRepo repo)
        {
          _Repo = repo;
        }

        public async Task<List<Employee>> GetAll()
        {
          var st =  await _Repo.GetAll();
            return st;
        }

        public async Task <Employee> AddEmp(Employee emp)
        {
           var st = await _Repo.AddEmp(emp);
            return st;
        }

        public async Task<Employee> UpdateEmp(string EmpId,Employee employee)
        {
            var emp = await _Repo.UpdateEmp(EmpId,employee);
            return emp;
        }

        public async Task<Employee>DeleteEmp(string EmpId)
        {
           var emp = await _Repo.DeleteEmp(EmpId);
            return emp;
        }
    }
}
