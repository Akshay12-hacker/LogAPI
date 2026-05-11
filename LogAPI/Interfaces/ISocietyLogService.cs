using LogAPI.DTOs;

namespace LogAPI.Interfaces;

public interface ISocietyLogService
{
    Task<SocietyLogResponseDto> CreateAsync(SocietyLogCreateDto request, CancellationToken cancellationToken);

    Task<IReadOnlyList<SocietyLogResponseDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<SocietyLogResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<SocietyLogResponseDto> UpdateAsync(int id, SocietyLogUpdateDto request, CancellationToken cancellationToken);

    Task SoftDeleteAsync(int id, CancellationToken cancellationToken);
}
