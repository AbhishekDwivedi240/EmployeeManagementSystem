using EmployeeManagementSystemApi.Model;
using EmployeeManagementSystemApi.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystemApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpController : ControllerBase
    {
        private IEmpService Service;

        public EmpController(IEmpService empService)
        {
            Service = empService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var Emp = await Service.GetAll();
            return Ok(Emp);
        }

        [HttpPost]
        public async Task<IActionResult> AddEmp(Employee Employee)
        {
            await Service.AddEmp(Employee);
            return Ok(Employee);
        }
        [HttpPut("{EmpId}")]
        public async Task<IActionResult> UpdateEmp(string EmpId, Employee employee)
        {
            var emp = await Service.UpdateEmp(EmpId, employee);
            return Ok("Employee Updated Seccessfully");
        }
        [HttpDelete("{EmpId}")]
        public async Task<IActionResult> deleteEmp(string EmpId)
        {
            var emp = await Service.DeleteEmp(EmpId);
            return Ok("Employee deleted Seccessfully");
        }


    }
}
