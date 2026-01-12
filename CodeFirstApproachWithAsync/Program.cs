using CodeFirstApproachWithAsnyc.Repository;
using CodeFirstApproachWithAsync.Models;
using CodeFirstApproachWithAsync.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsePolicy",
    builder =>
    {
        builder.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
    });
});




// Add services to the container.


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
string cn=builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<HRSecondContext>(options=>options.UseSqlServer(cn));

builder.Services.AddTransient<IDeptRepositiory, DeptRepository>();//Use this in api controller
builder.Services.AddTransient<IEmpRepository, EmpRepository>();//Use this in api controller
builder.Services.AddTransient<IEmployeeRepo, EmpRepo>();//Use this in api controller



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("CorsePolicy");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
