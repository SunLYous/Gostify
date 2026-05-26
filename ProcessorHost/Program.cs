#pragma warning disable ASP0014

using Gostify.Domain.Extensions;
using Gostify.Infrastructure.PostgreSql;
using Gostify.Infrastructure.PostgreSql.Extensions;
using Microsoft.EntityFrameworkCore;
using ProcessorHost.Examples;
using ProcessorHost.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Host
    .UseDefaultServiceProvider((_, options) => options.ValidateOnBuild = true)
    .ConfigureAppConfiguration(ConfigureAppConfiguration)
    .ConfigureServices(ConfigureServices);

var app = builder.Build();

using var scope = app.Services.GetRequiredService<IServiceScopeFactory>().CreateScope();
var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

context.Database.SetCommandTimeout(TimeSpan.FromSeconds(100));
if (context.Database.GetPendingMigrations().Any())
{
    context.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();

app.UseRouting();
app.MapControllers();
app.MapRazorPages();
app.Run();


static void ConfigureAppConfiguration(HostBuilderContext context, IConfigurationBuilder builder)
{
    var env = context.HostingEnvironment;

    builder
        .AddJsonFile("appsettings.json", optional: false)
        .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true);
}

static void ConfigureServices(HostBuilderContext context, IServiceCollection services)
{
    services
        .AddSwaggerGen(conf =>
        {
            conf.OperationFilter<MultipleExamplesOperationFilter>();
        })
        .AddOpenApi()
        .AddPostgreSql(context)
        .AddDumbDomainServices()
        .AddApiMapper()
        .AddInfrastructureMapper()
        .AddControllers();
    
    services.AddRazorPages();
    services.AddHttpClient();
}