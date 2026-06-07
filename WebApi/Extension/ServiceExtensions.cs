using Infrastructure.Helpers.DataContext;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace WebApi.Extension
{
    public static class ServiceExtensions
    {
        public static void CorsConfiguration(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAnyOrigin",
                    builder => builder
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
            });

            //services.AddCors(option =>
            //{
            //    option.AddDefaultPolicy(builder =>
            //    {
            //        builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
            //    });
            //});
        }

        public static void ConfigAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration.GetSection("JwtSecurityToken:Issuer").Value,
                    ValidAudience = configuration.GetSection("JwtSecurityToken:Audience").Value,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetSection("JwtSecurityToken:Key").Value))
                };
            });
        }

        public static void ConfigDatabaseContext(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));//sqlserver
            services.AddDbContext<KhelaHobeDBContext>(options =>  options.UseMySql(configuration.GetConnectionString("KhelaHobeDB"), ServerVersion.AutoDetect(configuration.GetConnectionString("KhelaHobeDB"))));//mysql
            services.AddDbContext<RoktodanDBContext>(options =>  options.UseMySql(configuration.GetConnectionString("roktodandb"), ServerVersion.AutoDetect(configuration.GetConnectionString("roktodandb"))));//mysql
            services.AddDbContext<GameHubDbContext>(options =>  options.UseNpgsql(configuration.GetConnectionString("GameHubDb")));//postgres

        }
    }
}
