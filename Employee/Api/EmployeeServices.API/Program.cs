using Microsoft.EntityFrameworkCore;
using Employee.Persistence.PostgreSql;
using EmployeeServices.Application;
using EmployeeServices.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Register DbContext with PostgreSQL using connection string from configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (!string.IsNullOrEmpty(connectionString))
{
    builder.Services.AddDbContext<EmployeeWriterDbContext>(options =>
        options.UseNpgsql(connectionString));
    builder.Services.AddDbContext<EmployeeReaderDBContext>(options =>
        options.UseNpgsql(connectionString));
}

builder.Services.AddApplicationServices();
// Register persistence implementations dynamically
builder.Services.AddPersistanceServer();
//builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<Program>());

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
