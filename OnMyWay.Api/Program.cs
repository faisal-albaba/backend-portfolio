using Microsoft.EntityFrameworkCore;
using Serilog;
using OnMyWay.Api.Middleware;
using OnMyWay.Data;
using OnMyWay.Data.Interceptors;
using OnMyWay.Service;
using OnMyWay.Service.CartRules;
using OnMyWay.Service.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog((services, configuration) => configuration.ReadFrom.Configuration(builder.Configuration).ReadFrom.Services(services));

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
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddSingleton<ICartLineRule, SoldOutRule>();
builder.Services.AddSingleton<ICartLineRule, StockRule>();
builder.Services.AddSingleton<ICartLineRule, OptionsOfProductRule>();
builder.Services.AddSingleton<ICartLineRule, GroupLimitsRule>();
builder.Services.AddSingleton<ICartLineRule, OneStoreRule>();
builder.Services.AddSingleton<ICartLineRule, PausedStoreRule>();

var app = builder.Build();

app.UseSerilogRequestLogging();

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