using Microsoft.AspNetCore.SignalR;
using Pengu3DPrintApi.Data.DTO.Printer;
using Pengu3DPrintApi.Services;

namespace Pengu3DPrintApi.Hubs;

public sealed class PrintProgressHub(PrinterConnectionManager connectionManager) : Hub
{
    public IReadOnlyCollection<PrintProgressUpdate> GetActivePrints()
    {
        return connectionManager.GetActivePrints();
    }
}
