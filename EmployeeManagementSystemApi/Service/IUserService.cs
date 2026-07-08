using EmployeeManagementSystemApi.Model;

namespace EmployeeManagementSystemApi.Service
{
    public interface IUserService
    {
        public Task<List<User>> GetAll();
        public Task<User> AddUser(User user);
    }
}
