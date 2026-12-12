using ETicaret.Business.Dtos;

namespace ETicaret.Business.Services;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetStatsAsync();
}