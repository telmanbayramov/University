using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using University.DAL.EFCore;
using University.DAL.UnitOfWork.Abstract;
using University.DAL.UnitOfWork.Concrete;
using University.Entities.Auth;

namespace University
{
    public static class ConfigurationService
    {
        public static IServiceCollection AddConfigurationService(this IServiceCollection services,IConfiguration configuration)
        {
            // Add services to the container.



         

            // TokenOption-u singleton olaraq qeyd edirik ki, controller-da constructor injection işləsin
            services.AddSingleton(resolver =>
                resolver.GetRequiredService<IOptions<TokenOption>>().Value
            );
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            services.AddOpenApi();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddAutoMapper(typeof(Program));
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            services.AddFluentValidationAutoValidation();
            services.AddIdentity<AppUser<Guid>, IdentityRole>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();



            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddValidatorsFromAssemblyContaining<Program>();

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opt =>
            {
                var tokenOption = configuration
                    .GetSection("TokenOptions")
                    .Get<TokenOption>();

                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,

                    ValidIssuer = tokenOption.Issuer,
                    ValidAudience = tokenOption.Audience,

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(tokenOption.SecurityKey)
                    ),

                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.Zero
                };
            });



            return services;
        }
    }
}
