namespace Barber.Api.Configurations;

public static partial class HostConfiguration
{
    public static ValueTask<WebApplicationBuilder> ConfigureAsync(this WebApplicationBuilder builder)
    {
        builder
            .AddPersistence()
            .AddMappers()
            .AddIdentityInfrastructure()
            // .AddAwsService()
            .AddMediator()
            .AddCaching()
            .AddExposers()
            .AddValidators()
            .AddDevTools();

        return new(builder);
    }


    public static ValueTask<WebApplication> ConfigureAsync(this WebApplication app)
    {
        app.UseCors();
        app
            .UseDevTools()
            .UseExposers();

        return ValueTask.FromResult(app);
    }
}