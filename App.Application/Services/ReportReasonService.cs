using App.Application.Interfaces;
using App.Domain;
using App.Domain.Entities;

namespace App.Application.Services;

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
        return reasons.OrderBy(r => r.Name.ToString());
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

    public async Task AddAsync(ReportReason reason)
    {
        await _uow.ReportReasons.AddAsync(reason);
        await _uow.SaveChangesAsync();
    }

    public async Task UpdateAsync(ReportReason reason)
    {
        _uow.ReportReasons.Update(reason);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var reason = await _uow.ReportReasons.GetByIdAsync(id);
        if (reason != null)
        {
            _uow.ReportReasons.Remove(reason);
            await _uow.SaveChangesAsync();
        }
    }
}