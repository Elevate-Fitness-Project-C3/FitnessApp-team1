using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NutritionService.API.Endpoints;
using NutritionService.Application.Common.Interfaces;
using NutritionService.Infrastructure.Persistence;
using NutritionService.Infrastructure.Persistence.Repositories;
using NutritionService.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});


var connectionString = builder.Configuration.GetConnectionString("Elevate_NutritionDb")
    ?? throw new InvalidOperationException("Connection string 'Elevate_NutritionDb' was not found.");

builder.Services.AddDbContext<NutritionDbContext>(options =>
    options.UseSqlServer(connectionString));


builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();


builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();


builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));


builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);


builder.Services.AddAuthentication()
    .AddJwtBearer();
builder.Services.AddAuthorization();


builder.Services.AddOpenApi();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();


app.MapNutritionEndpoints();

app.Run();
