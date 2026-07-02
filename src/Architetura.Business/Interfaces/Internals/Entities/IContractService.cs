using Architetura.Business.Models.Internals.Entities;

namespace Architetura.Business.Interfaces.Internals.Entities
{
    public interface IContractService : IDisposable
    {
        Task AddAsync(Contract contract);
        Task UpdateAsync(Contract contract);
        Task RemoveAsync(Guid id);
        Task ActivatedAsync(Guid id);
    }
}
