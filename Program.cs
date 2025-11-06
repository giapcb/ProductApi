using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using ProductApi.Data;
using ProductApi.DTOs;
using ProductApi.Mapping;
using ProductApi.Repositories;
using ProductApi.Repositories.Interfaces;
using ProductApi.Services;
using ProductApi.Services.Interfaces;
using ProductApi.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers()
    .AddFluentValidation(cfg => cfg.RegisterValidatorsFromAssemblyContaining<ProductCreateDto>());

// DbContext
var conn = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(conn));

// AutoMapper
builder.Services.AddAutoMapper(typeof(ProductProfile));

// Repositories & Services (Dependency Injection)
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

// Register FluentValidation explicitly (if desired)
builder.Services.AddTransient<IValidator<ProductCreateDto>, ProductCreateDtoValidator>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // 👇 Thêm đoạn này để tự động chuyển "/" về "/swagger"
    app.MapGet("/", () => Results.Redirect("/swagger"));
}


app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
