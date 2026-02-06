using AtlasOfMoments.Api.ApplicationExtensions;

await HostRunner.RunAsync(async () =>
{
    var builder = WebApplication.CreateSlimBuilder(args);

    builder.WebHost.UseKestrelHttpsConfiguration();
    builder.Host.ConfigureApiHost();
    builder.Services.AddApiServices(builder.Configuration);

    var app = builder.Build();

    app.UseApiWebApplication();
    await app.RunAsync();
});