namespace BuildingBlocks.Reporting;

using System.Data;

public interface IReportGenerator
{
    Task<byte[]> GenerateAsync(ReportRequest request, CancellationToken ct = default);
}

public record ReportRequest(
    string ReportName,
    Dictionary<string, object> Parameters,
    ReportFormat Format = ReportFormat.Pdf
);

public enum ReportFormat
{
    Pdf,
    Excel,
    Word,
    Csv
}

public interface ILegacyReportCompatibility
{
    // Bridge for Crystal Reports logic
    Task<DataTable> ExecuteLegacyQueryAsync(string spName, Dictionary<string, object> parameters);
}
