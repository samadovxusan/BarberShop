using System.Text.Json;
using System.Text.Json.Serialization;
using Barber.Api.Configurations;
using Barber.Infrastructure.Helpers;

var builder = WebApplication.CreateBuilder(args);
await builder.ConfigureAsync();

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

builder.Services.AddHttpContextAccessor();
var app = builder.Build();

if (app.Services.GetService<IHttpContextAccessor>() != null)
    HttpContextHelper.Accessor = app.Services.GetRequiredService<IHttpContextAccessor>();

await app.ConfigureAsync();
await app.RunAsync();