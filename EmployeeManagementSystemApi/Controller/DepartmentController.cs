using EmployeeManagementSystemApi.Model;
using EmployeeManagementSystemApi.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystemApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private IDprtService Service;

        public DepartmentController(IDprtService dprtService) { 
            Service = dprtService;
        
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
       var Dp =   await Service.GetAll();
            return Ok(Dp);
        }

        [HttpPost]
        public async Task<IActionResult>Add(Department department)
        {
            var dp = await Service.AddDprt(department);
            return Ok(dp);
        }
    }
}
