using Microsoft.EntityFrameworkCore;
using OnMyWay.Api.Middleware;
using OnMyWay.Data;
using OnMyWay.Data.Interceptors;
using OnMyWay.Service;
using OnMyWay.Service.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")).AddInterceptors(new AppSaveChangesInterceptor()));

builder.Services.AddOptions<RouteServiceOptions>()
    .Bind(builder.Configuration.GetSection("RouteService"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddHttpClient<IRouteClient, RouteClient>();

builder.Services.AddScoped<IStoreService, StoreService>();
builder.Services.AddScoped<IAddressService, AddressService>();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "YourApp");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();