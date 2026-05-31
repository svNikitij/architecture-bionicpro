
namespace ReportAPI.Interfaces;

internal interface IReportService
{
    Task<IEnumerable<ReportData>> GetReportDataAsync(long sub, int subType);
}