using EmployeeManagementSystemApi.Model;
using EmployeeManagementSystemApi.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystemApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private IRoleService Service;

        public RoleController(IRoleService roleService) {
        Service = roleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
          var rl = await Service.GetAll();
            return Ok(rl);
        }
        [HttpPost]
        public async Task<IActionResult>AddRole(Role role)
        {
            var rl = await Service.AddRole(role); 
            return Ok(rl);
        }

    }
}
