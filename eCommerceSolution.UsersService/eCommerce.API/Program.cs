using System.Reflection;
using System.Text.Json.Serialization;
using eCommerce.API.Middlewares;
using eCommerce.Core;
using eCommerce.Core.Mappers;
using eCommerce.Infrastructure;
using FluentValidation.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

// Add Infrastructure Services
builder.Services.AddInfrastructure();
// Add Core Services
builder.Services.AddCore();

//Add Controllers
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddAutoMapper(cfg => { }, typeof(ApplicationUserMappingProfile));

builder.Services.AddFluentValidationAutoValidation();

//Build the web application
var app = builder.Build();

//Routing
app.UseExceptionHandlingMiddleware();
app.UseRouting();
//Auth
app.UseAuthentication();
app.UseAuthorization();
//Controller routes
app.MapControllers();


app.Run();