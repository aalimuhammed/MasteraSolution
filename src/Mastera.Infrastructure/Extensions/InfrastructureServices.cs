using Mastera.Application.Abstraction;
using Mastera.Infrastructure.Authentication;
using Mastera.Infrastructure.InfrastructureDb;
using Mastera.Infrastructure.Repository;
using Mastera.Infrastructure.Services;
using Mastera.Infrastructure.Setting;
using Mastera.Infrastructure.UOW;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Mastera.Infrastructure.Extensions
{
    public static class InfrastructureServices
    {
        public static IServiceCollection AddInfrastructure(
                this IServiceCollection services,
                IConfiguration configuration , 
                string contentRootPath)
        {
            var defaultConnectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<MasteraDbContext>(
                options => options.UseMySql(defaultConnectionString,
                ServerVersion.AutoDetect(defaultConnectionString))
                .UseSnakeCaseNamingConvention()
                .EnableSensitiveDataLogging()
                .LogTo(Console.WriteLine, LogLevel.Information));

            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
            services.Configure<URLS>(configuration.GetSection("URLS"));

            services.AddScoped<IBusinessPartnerRepository, BusinessPartnerRepository>();
            services.AddScoped<IUserRepository ,  UserRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IFileServices, FileServices>();

            services.AddTransient<IPasswordServices, PasswordServices>();
            services.AddScoped<IEmailServices, EmailServices>();

            services.AddSingleton<IJWTGenerator, JWTGenerator>();
            services.AddSingleton<IExcelExportService, ExcelExportService>();
            services.AddSingleton<IURLServices, URLServices>();
            //services.AddTransient<IPasswordService, PasswordServices>();

            var jwtSection = configuration.GetSection("JwtSettings");
            services.Configure<JwtSettings>(jwtSection);
            var jwtSettings = jwtSection.Get<JwtSettings>();

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings!.Secret)),
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });
            services.AddAuthorization();

            var attachmentFolder = Path.Combine(contentRootPath, "attachments");
            Directory.CreateDirectory(attachmentFolder);

            return services;
        }
    }
}
