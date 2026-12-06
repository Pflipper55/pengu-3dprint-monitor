using PenguGCodeSorter.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Hosting;
using PenguGCodeSorter.Models;
using BambuSharp;
using FluentFTP;
using System.Net;
using MQTTnet.Exceptions;

namespace PenguGCodeSorter.Services;

public class PenguGCodeSorterService: BackgroundService
{
    private readonly ILogger<PenguGCodeSorterService> _logger;
    private readonly ApplicationSettings _settings;

    public PenguGCodeSorterService(ILogger<PenguGCodeSorterService> logger, IOptions<ApplicationSettings> settings)
    {
        this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
        this._settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
        if (!Directory.Exists(_settings.OutputDirectory))
        {
            Directory.CreateDirectory(_settings.OutputDirectory);
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using PeriodicTimer timer = new(TimeSpan.FromMilliseconds(this._settings.Delay * 1000));
        while (await timer.WaitForNextTickAsync())
        {
            this._logger.LogInformation("'{name}' has started", _settings.ApplicationName);
            var alreadyDownloadedFiles = Directory.GetFiles(_settings.OutputDirectory, "*.gcode");
            foreach (var connection in _settings.Connections)
            {
                var files = await this.GetPrinterGCodeFiles(connection, alreadyDownloadedFiles);
            }
            this._logger.LogInformation("'{name}' has completed. Waiting a delay of {delay}s", _settings.ApplicationName, this._settings.Delay);
        }
    }

    private async Task<List<FtpResult>> GetPrinterGCodeFiles(PrinterConnection connection, IEnumerable<string> fileNames)
    {
        List<FtpResult> results = new List<FtpResult>();
        LocalPrinter printer = new LocalPrinter(connection.ipAddress, connection.accessCode, connection.serialNumber);
        try
        {
            await printer.Connect();
        }
        catch(MqttCommunicationTimedOutException)
        {
            this._logger.LogWarning("Printer with ip {0} is offline", connection.ipAddress);
            return new List<FtpResult>();
        }

        using var ftpClient = new FtpClient(printer.IpAddress, new NetworkCredential("bblp", connection.accessCode) , 990);
        ftpClient.Config.EncryptionMode = FtpEncryptionMode.Implicit;
        ftpClient.Config.DataConnectionType = FtpDataConnectionType.PASV;
        ftpClient.Config.DataConnectionEncryption = true;
        ftpClient.Config.ValidateAnyCertificate = true;

        ftpClient.Connect(true);

        var cacheFolder = ftpClient.GetListing()
            .SingleOrDefault(x => x.Name == "cache")?.FullName ?? string.Empty;

        ftpClient.SetWorkingDirectory(cacheFolder);
        var gCodeFiles = ftpClient
            .GetListing()
            .Where(x => x.FullName.Contains(".gcode") 
                && !fileNames.Any(file => x.FullName.Split('/')[^1].Contains(file.Split('/')[^1])))
            .OrderBy(x => x.Created)
            .Take(_settings.DownloadAmount)
            .Select(x => x.FullName);

        results = ftpClient.DownloadFiles(
                _settings.OutputDirectory,
                gCodeFiles,
                progress: (progress) =>  {
                    this._logger.LogInformation("Current downloading {0} / {1} with transfer speed {2}, ETA: {3}",
                            progress.FileIndex+1,
                            progress.FileCount,
                            progress.TransferSpeed,
                            progress.ETA);    
                }
            );
        

        ftpClient.Disconnect();
        ftpClient.Dispose();

        await printer.Disconnect();
        printer.Dispose();
        return results;
    }
}
