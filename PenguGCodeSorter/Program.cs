using PenguGCodeSorter.Options;
using PenguGCodeSorter.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace PenguGCodeSorter;

public class Program
{
    public static void Main(string[] args)
    {
        var configBuilder = new ConfigurationBuilder();
        configBuilder.SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", false, true)
            .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development"}.json", true, true)
            .AddEnvironmentVariables();

        var config = configBuilder.Build();

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(config)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .CreateLogger();

        var host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                services.Configure<ApplicationSettings>(
                    config.GetSection(
                        key: nameof(ApplicationSettings)));
                services.AddHostedService<PenguGCodeSorterService>();
            })
            .UseSerilog()
            .Build();

        host.Run();
    }
}
