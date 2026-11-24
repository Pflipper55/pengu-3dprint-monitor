namespace Pengu3DPrintApi.Data.DTO.Printer;

public sealed record PrintProgressUpdate(
    Guid Id,
    string PrinterName,
    string CurrentFileName,
    int Progress,
    int CurrentLayer,
    int TotalLayers,
    int RemainingMinutes,
    long Version);
