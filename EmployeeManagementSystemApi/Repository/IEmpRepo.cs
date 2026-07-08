using EmployeeManagementSystemApi.Model;

namespace EmployeeManagementSystemApi.Repository
{
    public interface IEmpRepo
    {
        Task<List<Employee>> GetAll();
        Task <Employee> AddEmp(Employee employee);
        Task <Employee> UpdateEmp(string  employeeId, Employee employee);
        Task <Employee> DeleteEmp(string employeeId);
    }
}
