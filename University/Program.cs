using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using University.DAL.EFCore;
using University.DAL.Repositories.Abstract;
using University.DAL.Repositories.Concrete.EFCore;
using University.Entities.Auth;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.



builder.Services.Configure<TokenOption>(
    builder.Configuration.GetSection("TokenOptions")
);

// TokenOption-u singleton olaraq qeyd edirik ki, controller-da constructor injection işləsin
builder.Services.AddSingleton(resolver =>
    resolver.GetRequiredService<IOptions<TokenOption>>().Value
);




builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddIdentity<AppUser<Guid>, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();



builder.Services.AddScoped<IGroupRepository, EFGroupRepository>();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(opt =>
{
    var tokenOption = builder.Configuration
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
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opt =>
    {
        opt.SwaggerEndpoint("/swagger/v1/swagger.json", "University API V1");
        opt.RoutePrefix = string.Empty;

    });
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapSwagger();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
