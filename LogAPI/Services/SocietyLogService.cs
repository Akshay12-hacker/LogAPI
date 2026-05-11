using AutoMapper;
using LogAPI.DTOs;
using LogAPI.Helpers;
using LogAPI.Interfaces;
using LogAPI.Models.Entities;

namespace LogAPI.Services;

public sealed class SocietyLogService : ISocietyLogService
{
    private readonly ISocietyLogRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<SocietyLogService> _logger;

    public SocietyLogService(
        ISocietyLogRepository repository,
        IMapper mapper,
        ILogger<SocietyLogService> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<SocietyLogResponseDto> CreateAsync(SocietyLogCreateDto request, CancellationToken cancellationToken)
    {
        var societyLog = _mapper.Map<SocietyLog>(request);
        societyLog.CreatedDate = DateTime.UtcNow;
        societyLog.IsActive = true;
        societyLog.IsDeleted = false;

        var createdLog = await _repository.AddAsync(societyLog, cancellationToken);
        _logger.LogInformation("Society log {SocietyLogId} created for endpoint {EndPoint}.", createdLog.Id, createdLog.EndPoint);

        return _mapper.Map<SocietyLogResponseDto>(createdLog);
    }

    public async Task<IReadOnlyList<SocietyLogResponseDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var logs = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<SocietyLogResponseDto>>(logs);
    }

    public async Task<SocietyLogResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var societyLog = await GetExistingLogAsync(id, cancellationToken);
        return _mapper.Map<SocietyLogResponseDto>(societyLog);
    }

    public async Task<SocietyLogResponseDto> UpdateAsync(int id, SocietyLogUpdateDto request, CancellationToken cancellationToken)
    {
        var societyLog = await GetExistingLogAsync(id, cancellationToken);

        _mapper.Map(request, societyLog);
        societyLog.UpdatedDate = DateTime.UtcNow;

        await _repository.UpdateAsync(societyLog, cancellationToken);
        _logger.LogInformation("Society log {SocietyLogId} updated.", societyLog.Id);

        return _mapper.Map<SocietyLogResponseDto>(societyLog);
    }

    public async Task SoftDeleteAsync(int id, CancellationToken cancellationToken)
    {
        var societyLog = await GetExistingLogAsync(id, cancellationToken);

        await _repository.SoftDeleteAsync(societyLog, cancellationToken);
        _logger.LogInformation("Society log {SocietyLogId} soft deleted.", societyLog.Id);
    }

    private async Task<SocietyLog> GetExistingLogAsync(int id, CancellationToken cancellationToken)
    {
        var societyLog = await _repository.GetByIdAsync(id, cancellationToken);
        return societyLog ?? throw new NotFoundException($"Society log with id {id} was not found.");
    }
}
