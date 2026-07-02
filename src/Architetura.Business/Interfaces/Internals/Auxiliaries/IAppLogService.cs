using Architetura.Business.Models.Enums;
using Architetura.Business.Models.Internals.Entities;

namespace Architetura.Business.Interfaces.Internals.Auxiliaries
{
    public interface IAppLogService : IDisposable
    {
        Task AddAsync(User user);

        Task RegisterAsync(Guid? userId, LogType logType, string message);
    }
}
