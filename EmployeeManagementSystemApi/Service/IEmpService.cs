using EmployeeManagementSystemApi.Model;

namespace EmployeeManagementSystemApi.Service
{
    public interface IEmpService
    {
        Task<List<Employee>> GetAll();
        Task<Employee> AddEmp(Employee employee);
        Task<Employee> UpdateEmp(string EmpId,Employee employee);
        Task<Employee> DeleteEmp(string EmpId);
    }
}
