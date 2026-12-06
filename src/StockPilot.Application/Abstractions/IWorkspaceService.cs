using StockPilot.Application.DTOs;
namespace StockPilot.Application.Abstractions;

public interface IWorkspaceService
{
    Task<IReadOnlyList<WorkspaceRowDto>> GetRowsAsync(string section, CancellationToken cancellationToken = default);
}
