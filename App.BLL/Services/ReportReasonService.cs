using App.Domain;
using Contracts.DAL;

namespace App.BLL.Services;

public class ReportReasonService
{
    private readonly IUnitOfWork _uow;

    public ReportReasonService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<ReportReason>> GetReportReasonsAsync()
    {
        var reasons = await _uow.ReportReasons.GetAllAsync();
        return reasons.OrderBy(r => r.Name.ToString()); // или нормальный LangStr helper
    }

    public async Task<IEnumerable<ReportReason>> GetActiveReportReasonsAsync()
    {
        var reasons = await _uow.ReportReasons.FindAsync(r => r.IsActive);
        return reasons.OrderBy(r => r.Name.ToString());
    }

    public async Task<ReportReason?> GetByIdAsync(Guid id)
    {
        return await _uow.ReportReasons.GetByIdAsync(id);
    }
}