using EmployeeManagementSystemApi.Data;
using EmployeeManagementSystemApi.Model;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystemApi.Repository
{
    public class UserRepo:IUserRepo
    {
        private readonly AppDb db;

        public UserRepo(AppDb appDb) { 
            db = appDb;
        
        }

        public async Task<List<User>> GetAll()
        {
            return await db.Users.ToListAsync();
        }

        public async Task<User> AddUser(User user)
        {
             await db.Users.AddAsync(user);
                    await db.SaveChangesAsync(); 
            return user;
        }
    }
}
