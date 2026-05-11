using LogAPI.DTOs;
using LogAPI.Helpers;
using LogAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LogAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SocietyLogsController : ControllerBase
{
    private readonly ISocietyLogService _societyLogService;
    private readonly ILogger<SocietyLogsController> _logger;

    public SocietyLogsController(
        ISocietyLogService societyLogService,
        ILogger<SocietyLogsController> logger)
    {
        _societyLogService = societyLogService;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<SocietyLogResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<SocietyLogResponseDto>>> CreateLog(
        [FromBody] SocietyLogCreateDto request,
        CancellationToken cancellationToken)
    {
        var createdLog = await _societyLogService.CreateAsync(request, cancellationToken);
        var response = ApiResponse<SocietyLogResponseDto>.Ok(createdLog, "Society log created successfully.");

        return CreatedAtAction(nameof(GetLogById), new { id = createdLog.Id }, response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<SocietyLogResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<SocietyLogResponseDto>>>> GetAllLogs(CancellationToken cancellationToken)
    {
        var logs = await _societyLogService.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<SocietyLogResponseDto>>.Ok(logs));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SocietyLogResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<SocietyLogResponseDto>>> GetLogById(int id, CancellationToken cancellationToken)
    {
        var log = await _societyLogService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<SocietyLogResponseDto>.Ok(log));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<SocietyLogResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<SocietyLogResponseDto>>> UpdateLog(
        int id,
        [FromBody] SocietyLogUpdateDto request,
        CancellationToken cancellationToken)
    {
        var updatedLog = await _societyLogService.UpdateAsync(id, request, cancellationToken);
        return Ok(ApiResponse<SocietyLogResponseDto>.Ok(updatedLog, "Society log updated successfully."));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SoftDeleteLog(int id, CancellationToken cancellationToken)
    {
        await _societyLogService.SoftDeleteAsync(id, cancellationToken);
        _logger.LogInformation("Soft delete request completed for society log {SocietyLogId}.", id);

        return NoContent();
    }
}
