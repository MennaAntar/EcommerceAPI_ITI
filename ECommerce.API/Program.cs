using ECommerce.API.Extensions;
using ECommerce.API.Middleware;
using ECommerce.BLL;
using ECommerce.DAL;
using ECommerce.DAL.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;

namespace ECommerce.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddBLLServices();
            builder.Services.AddDALServices(builder.Configuration);
            builder.Services.AddApplicationServices(builder.Configuration);
            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                // 1. »‰⁄—› «·‹ Scheme »«”„ Bearer
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\""
                });

                // 2. «·‹ «·”ÿ— «·”Õ—Ì «··Ì ﬂ«‰ ‰«ﬁ’: 
                // »‰ﬁÊ· ··‹ Swagger ÿ»ﬁ ‰Ÿ«„ «·‹ Bearer œÂ ≈Ã»«—Ì ⁄·Ï ﬂ· «·‹ Endpoints «··Ì ⁄‰œﬂ!
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer" // ·«“„ Ìÿ«»ﬁ «·«”„ «··Ì ›Êﬁ »«·Ÿ»ÿ
                }
            },
            Array.Empty<string>()
        }
    });
            });

            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                await db.Database.MigrateAsync();
            }

            await app.SeedRolesAndAdminAsync();
            app.UseMiddleware<ExceptionMiddleware>();

                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger(options =>
                    {
                        // œÂ »ÌŒ·Ì «·‹ Swagger ÌŒ—¯Ã «·‹ document »’Ì€… OpenAPI v3 «·ﬁÌ«”Ì… «··Ì »Ì›Â„Â« Scalar
                        options.RouteTemplate = "openapi/{documentName}.json";
                    });

                    //  ‘€Ì· Ê«ÃÂ… Scalar «·‘Ìﬂ Ãœ«
                    app.MapScalarApiReference(options =>
                    {
                        options.WithTitle("E-Commerce API")
                               .WithTheme(ScalarTheme.DeepSpace) //  ﬁœ—Ì  Œ «—Ì «·ÀÌ„ «··Ì  Õ»ÌÂ (DeepSpace, Satellites, etc.)
                               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
                    });

                    // «Œ Ì«—Ì:  ﬁœ—Ì  ”Ì»ÌÂ √Ê  ‘Ì·ÌÂ »—«Õ ﬂ
                    // app.UseSwaggerUI(); 
                }
            

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCors("AllowAll");
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}