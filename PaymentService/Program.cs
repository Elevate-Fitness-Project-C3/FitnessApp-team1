//using FitnessApp.Auth;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.IRepositories;
using PaymentService.Features.SubscriptionPlansFeature.EndPoints;
using PaymentService.Features.SubscriptionsFeature.EndPoints;
using PaymentService.Infrastructure.Persistence.Configurations;
using PaymentService.Infrastructure.Persistence.DataAccess;
using PaymentService.Infrastructure.Persistence.Seeding;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add services to the container:
builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddMediatR(typeof(Program).Assembly);
//builder.Services.AddFitnessAuth(builder.Configuration);
builder.Services.AddScoped<SubscriptionPlanSeeder>();
builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    if (app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
        await scope.ServiceProvider.GetRequiredService<PaymentDbContext>().Database.MigrateAsync();

    await scope.ServiceProvider.GetRequiredService<SubscriptionPlanSeeder>().SeedAsync();
}
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapGetActivePlans();
app.MapSubscribe();
app.MapGetMySubscriptions();

app.Run();

