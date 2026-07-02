using Architetura.Business.Models.Internals.Entities;

namespace Architetura.Business.Interfaces.Internals.Entities
{
    public interface ICustomerService : IDisposable
    {
        Task AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
        Task RemoveAsync(Guid id);
        Task ActivatedAsync(Guid id);
    }
}
