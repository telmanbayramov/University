using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using University;


var builder = WebApplication.CreateBuilder(args);

//builder.Configure<TokenOption>(
//             builder.Configuration.GetSection("TokenOptions")
//         );


builder.Services.AddConfigurationService(builder.Configuration);

builder.Services.AddControllers();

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
