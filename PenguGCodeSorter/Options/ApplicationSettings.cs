using System.ComponentModel.DataAnnotations;
using PenguGCodeSorter.Models;

namespace PenguGCodeSorter.Options;

public class ApplicationSettings
{
    public const string SectionName = "ApplicationSettings";

    [Required]
    public string ApplicationName { get; set; } = string.Empty;

    public int Delay { get; set; } = 60;

    public IEnumerable<PrinterConnection> Connections { get; set; } = new List<PrinterConnection>();

    public string OutputDirectory { get; set; } = string.Empty;

    public int DownloadAmount { get; set; } = 30;
}
