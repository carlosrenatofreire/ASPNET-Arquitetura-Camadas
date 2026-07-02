using Architetura.Business.Interfaces.Shareds;
using Architetura.Business.Models.Internals.Auxiliaries;

namespace Architetura.Business.Interfaces.Internals.Auxiliaries
{
    public interface IApiLogRepository : IRepository<ApiLog>
    {
        Task<List<ApiLog>> GetAllWithUsers();
        Task<List<ApiLog>> GetAllByUserId(Guid userId);
        Task<List<ApiLog>> GetByDateRange(DateTime from, DateTime to);
        Task<List<ApiLog>> GetBySource(string source);
        Task<ApiLog> GetApiLogAndUserAndRoleByUserId(Guid userId);
    }
}
