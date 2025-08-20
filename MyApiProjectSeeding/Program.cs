using MyApiProjectSeeding.Repositories;
using MyApiProjectSeeding.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("ConnectionString")));


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer(); // Required
builder.Services.AddSwaggerGen();           // Adds Swagger



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();           // Generate Swagger JSON
	app.UseSwaggerUI();         // Enable Swagger UI (browser)
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
