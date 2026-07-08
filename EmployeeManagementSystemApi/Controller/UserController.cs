using EmployeeManagementSystemApi.Model;
using EmployeeManagementSystemApi.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystemApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService Service;

        public UserController(IUserService userService) {
        Service = userService;
        
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
          var user =  await Service.GetAll();
            return Ok(User);
        }
        [HttpPost]
        public async Task<IActionResult>AddUser(User user)
        {
           var users = await Service.AddUser(user);
            return Ok(users);
        }

    }
}
