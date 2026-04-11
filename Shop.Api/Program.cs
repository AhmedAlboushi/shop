using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Shop.Api.Middlewares;
using Shop.Core.Interfaces.IRepositories;
using Shop.Core.Interfaces.IServices;
using Shop.Core.Services;
using Shop.Infrastructure.Data;
using Shop.Infrastructure.Repositories;





var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<IUserRepository,UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();



builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<StoreContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("StoreApiDb")));




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

}

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionMiddleware>();


app.UseAuthorization();

app.MapControllers();

app.Run();
