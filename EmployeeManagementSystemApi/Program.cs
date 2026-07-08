

using EmployeeManagementSystemApi.Data;
using EmployeeManagementSystemApi.Repository;
using EmployeeManagementSystemApi.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDb>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DbCon")));
builder.Services.AddScoped<IEmpRepo , EmpRepo>();
builder.Services.AddScoped<IEmpService, EmpService>();
builder.Services.AddScoped<IDPrtRepo, DprtRepo>();
builder.Services.AddScoped<IDprtService, DprtService>();
builder.Services.AddScoped<IRoleRepo, RoleRepo>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserRepo, UserRepo>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();

app.UseHttpsRedirection();



app.Run();


