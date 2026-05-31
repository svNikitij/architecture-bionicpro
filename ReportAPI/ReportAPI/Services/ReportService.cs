
using ReportAPI.Interfaces;

namespace ReportAPI.Services
{
    public class ReportService : IReportService
    {
        private readonly ReportRepository _repo;

        public ReportService(ReportRepository repo)
        {
            _repo = repo;
        }
        
        public async Task<IEnumerable<ReportData>> GetReportDataAsync(long sub, int subType)
        {
            return await _repo.GetReportDataAsync(sub, subType);
        }
    }
}
