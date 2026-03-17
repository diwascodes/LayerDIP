using LayeredDIP.Business.Interfaces;
using LayeredDIP.Business.Services;
using LayeredDIP.DataAccess.Context;
using LayeredDIP.DataAccess.Repositories;
using LayeredDIP.Web.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── Database ──────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Dependency wiring ─────────────────────────────────────────
//
// IProductRepository is defined in Business layer
// ProductRepository is implemented in DataAccess layer
//
// This is the proof of DIP applied to Layered Architecture:
//   Business defines the contract (IProductRepository)
//   DataAccess fulfils the contract (ProductRepository)
//
// To swap SQL Server → PostgreSQL:
//   1. Change package in LayeredDIP.DataAccess.csproj
//   2. Change UseSqlServer → UseNpgsql below
//   3. Business layer — zero changes
//
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ProductService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "Layered Architecture + DIP Reference API",
        Version     = "v1",
        Description = "Layered Architecture with IProductRepository in Business layer (DIP applied)"
    });
});

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
