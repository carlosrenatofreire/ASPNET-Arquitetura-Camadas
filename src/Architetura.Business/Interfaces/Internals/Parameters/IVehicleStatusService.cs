using Architetura.Business.Models.Internals.Parameters;

namespace Architetura.Business.Interfaces.Internals.Parameters
{
    public interface IVehicleStatusService : IDisposable
    {
        Task AddAsync(VehicleStatus vehicleStatus);
        Task UpdateAsync(VehicleStatus vehicleStatus);
        Task RemoveAsync(Guid id);
        Task ActivatedAsync(Guid id);
    }
}
