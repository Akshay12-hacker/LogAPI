using LogAPI.Data;
using LogAPI.Interfaces;
using LogAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LogAPI.Repository;

public sealed class SocietyLogRepository : ISocietyLogRepository
{
    private readonly ApplicationDbContext _dbContext;

    public SocietyLogRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<SocietyLog> AddAsync(SocietyLog societyLog, CancellationToken cancellationToken)
    {
        await _dbContext.SocietyLogs.AddAsync(societyLog, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return societyLog;
    }

    public async Task<IReadOnlyList<SocietyLog>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.SocietyLogs
            .AsNoTracking()
            .OrderByDescending(log => log.CreatedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<SocietyLog?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _dbContext.SocietyLogs
            .FirstOrDefaultAsync(log => log.Id == id, cancellationToken);
    }

    public async Task UpdateAsync(SocietyLog societyLog, CancellationToken cancellationToken)
    {
        _dbContext.SocietyLogs.Update(societyLog);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task SoftDeleteAsync(SocietyLog societyLog, CancellationToken cancellationToken)
    {
        societyLog.IsDeleted = true;
        societyLog.IsActive = false;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
