using ECommerce.Common.Validators;
using ECommerce.DAL.Data;
using ECommerce.DAL.Data.Models;
using ECommerce.DAL.Identity;
using ECommerce.DAL.UnitOfWork;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Security.Claims;
using System.Text;

namespace ECommerce.API.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
    {
        // 1. Identity
        services.AddIdentity<ApplicationUser, ApplicationRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

        // 2. JWT Settings Setup (»‰”Ã·Â« ··‹ Options ⁄«œÌ)
        services.Configure<JwtSettings>(config.GetSection("JwtSettings"));

        string issuer = config["JwtSettings:Issuer"]!;
        string audience = config["JwtSettings:Audience"]!;
        string key = config["JwtSettings:Key"]!;

        // 3. Authentication Configuration
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.MapInboundClaims = false; // »‰ﬁ›· «·‹ mapping «·«› —«÷Ì
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = issuer,       // «·ﬁÌ„… «·„ﬁ—Ê¡… ’Õ
                ValidAudience = audience,   // «·ﬁÌ„… «·„ﬁ—Ê¡… ’Õ
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), // «·‹ Key «·„ﬁ—Ê¡ ’Õ
                RoleClaimType = "role"     // ⁄‘«‰ Ìÿ«»ﬁ «· Êﬂ‰
            };
        });

        // 4. Authorization
        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
            options.AddPolicy("UserOrAdmin", policy => policy.RequireRole("User", "Admin"));
        });

        // 5. CORS
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
                policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
        });

        // 6. FluentValidation
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssemblyContaining<RegisterDtoValidator>();

        return services;
    }
}
