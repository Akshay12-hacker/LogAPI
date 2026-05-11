using LogAPI.Models.Entities;

namespace LogAPI.Interfaces;

public interface ISocietyLogRepository
{
    Task<SocietyLog> AddAsync(SocietyLog societyLog, CancellationToken cancellationToken);

    Task<IReadOnlyList<SocietyLog>> GetAllAsync(CancellationToken cancellationToken);

    Task<SocietyLog?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task UpdateAsync(SocietyLog societyLog, CancellationToken cancellationToken);

    Task SoftDeleteAsync(SocietyLog societyLog, CancellationToken cancellationToken);
}
