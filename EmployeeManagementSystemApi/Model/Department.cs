using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystemApi.Model
{
    public class Department
    {
        [Key]
        public string DprdId {  get; set; }
        public string DepartmentName { get; set; }
        public string Description { get; set; }

    }
}
