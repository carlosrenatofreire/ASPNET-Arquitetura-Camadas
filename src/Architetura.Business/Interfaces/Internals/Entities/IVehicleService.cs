using Architetura.Business.Models.Internals.Entities;

namespace Architetura.Business.Interfaces.Internals.Entities
{
    public interface IVehicleService : IDisposable
    {
        Task AddAsync(Vehicle vehicle);
        Task UpdateAsync(Vehicle vehicle);
        Task RemoveAsync(Guid id);
        Task ActivatedAsync(Guid id);
    }
}
