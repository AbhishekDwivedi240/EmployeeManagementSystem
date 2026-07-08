using EmployeeManagementSystemApi.Model;
using EmployeeManagementSystemApi.Repository;

namespace EmployeeManagementSystemApi.Service
{
    public class UserService:IUserService
    {
        private readonly IUserRepo Repository;

        public UserService(IUserRepo userRepo)
        {
            Repository = userRepo;
        }

        public async Task<List<User>> GetAll()
        {
        return  await Repository.GetAll();

        }


        public async Task<User> AddUser(User user)
        {
            return await Repository.AddUser(user);

        }
    }
}
