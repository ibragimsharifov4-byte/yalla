using Application.interfaces;
using Application.Services;
using Domain.interfaces;
using Infrastructure.Repositories;
using WebApi.MiddleWares;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Users;
using Microsoft.AspNetCore.Identity;
using Infrastructure.Services;
using Infrastructure.BackgroundTasks;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddMemoryCache();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<AppUser , IdentityRole>()
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

builder.Services.AddScoped<TokenService>();
builder.Services.AddSingleton<IEmailSender, EmailSender>();
builder.Services.AddHostedService<DailyEmailBackgroundService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });



builder.Services.AddScoped<ICompanyRepository , CompanyRepository>();
builder.Services.AddScoped<ICompanyService , CompanyService>();

builder.Services.AddScoped<IMenuRepository , MenuRepository>();
builder.Services.AddScoped<IMenuService , MenuService>();

builder.Services.AddScoped<IMenuItemRepository , MenuItemRepository>();
builder.Services.AddScoped<IMenuItemService , MenuItemService>();

builder.Services.AddScoped<ISubscriptionRepository , SubscriptionRepository>();
builder.Services.AddScoped<ISubscriptionService , SubscriptionService>();

builder.Services.AddScoped<IOrderRepository , OrderRepository>();
builder.Services.AddScoped<IOrderService , OrderService>();

builder.Services.AddScoped<IOrderItemRepository , OrderItemRepository>();
builder.Services.AddScoped<IOrderItemService , OrderItemService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseAuthentication();
app.UseAuthentication();
app.UseMiddleware<RequestLoggingMiddleWare>();
app.MapControllers();
app.Run();
