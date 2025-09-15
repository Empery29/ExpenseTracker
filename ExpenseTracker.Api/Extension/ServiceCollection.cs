using ExpenseTracker.Api.Authentication;
using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Model;
using ExpenseTracker.Api.Repository;
using ExpenseTracker.Api.Services;
using ExpenseTracker.Api.Token;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace ExpenseTracker.Api.Extension
{
    public static class ServiceCollection
    {
        public static void AddService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ExpenseTrackerDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("Yussuff")));
            services.AddScoped<IExpenseRepository, ExpenseRepository>();
            services.AddScoped<IExpenseService, ExpenseService>();
            services.AddScoped<IAuthManger, AuthManager>();
            //services.AddAutoMapper(typeof(Program));

            services.AddScoped<ITokenService, TokenService>();
            services.AddIdentity<UserApp, IdentityRole>(options =>
            
            {
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;

            }).AddEntityFrameworkStores<ExpenseTrackerDbContext>();


            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                options.DefaultChallengeScheme =
                options.DefaultForbidScheme =
                options.DefaultScheme =
                options.DefaultSignInScheme =
                options.DefaultSignOutScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = configuration["JWT:Issuer"],
                    ValidAudience = configuration["JWT:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:SigningKey"]))

                };
            });
        }

        
    }
}
