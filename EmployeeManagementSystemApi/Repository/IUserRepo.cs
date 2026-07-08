using EmployeeManagementSystemApi.Model;

namespace EmployeeManagementSystemApi.Repository
{
    public interface IUserRepo
    {
        public Task<List<User>> GetAll();
        public Task<User> AddUser(User user);
    }
}
