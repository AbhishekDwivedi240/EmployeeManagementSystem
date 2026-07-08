using EmployeeManagementSystemApi.Data;
using EmployeeManagementSystemApi.Model;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystemApi.Repository
{
    public class EmpRepo:IEmpRepo
    {
        private AppDb _Db;

        public EmpRepo(AppDb DbCon) { 
        _Db = DbCon;
        
        }

        public async Task <List<Employee>> GetAll()
        {
         return await _Db.Employees.ToListAsync();
        }
        public async Task<Employee> AddEmp(Employee employee)
        {
           var st = await _Db.Employees.AddAsync(employee);
            employee.CreateDate = DateTime.Now;
            await _Db.SaveChangesAsync();
            return employee;
        }

       
        public async Task<Employee> UpdateEmp(string EmpId , Employee employee)
        {
            var emp = await _Db.Employees.FindAsync(EmpId);
            if (emp == null)
            {
                 throw new Exception("EmpId is not Found");
            }
            
                emp.FirstName = employee.FirstName;
                emp.LastName = employee.LastName;
                emp.Email = employee.Email;
                emp.Phone = employee.Phone;
                emp.DOB = employee.DOB;
                emp.Salary = employee.Salary;
                emp.JoinDate = employee.JoinDate;
                emp.Address = employee.Address;
                emp.IsActive = employee.IsActive;
                emp.UpdateDate = DateTime.Now;
            await _Db.SaveChangesAsync();
            return employee;
            
        }
        
        public async Task<Employee>DeleteEmp(string EmpId)
        {
            
            var emp = await _Db.Employees.FindAsync(EmpId);
            if (emp == null)
                throw new Exception("Employee is not Exit");
             _Db.Employees.Remove(emp);
            await _Db.SaveChangesAsync();
            return emp;
            
        }

    }
}
