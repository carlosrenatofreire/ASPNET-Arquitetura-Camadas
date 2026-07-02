using Architetura.Business.Models.Internals.Entities;

namespace Architetura.Business.Interfaces.Internals.Auxiliaries
{
    public interface IApiLogService : IDisposable
    {
        Task AddAsync(User user);

        Task RegisterAsync(
                Guid? userId,
                string source,
                int? responseStatus = null,
                string? requestBody = null,
                string? responseBody = null,
                int? durationMs = null);

    }
}
