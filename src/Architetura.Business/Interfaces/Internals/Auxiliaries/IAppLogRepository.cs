using Architetura.Business.Interfaces.Shareds;
using Architetura.Business.Models.Internals.Auxiliaries;

namespace Architetura.Business.Interfaces.Internals.Auxiliaries
{
    public interface IAppLogRepository : IRepository<AppLog>
    {
        Task<List<AppLog>> GetAllWithUser();
        Task<List<AppLog>> GetAllByUserId(Guid userId);
        Task<List<AppLog>> GetByDateRange(DateTime from, DateTime to);
        Task<AppLog> GetAppLogAndUserByUserId(Guid userId);
    }
}
