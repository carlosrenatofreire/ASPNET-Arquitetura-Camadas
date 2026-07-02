using Architetura.Business.Models.Internals.Parameters;

namespace Architetura.Business.Interfaces.Internals.Parameters
{
    public interface IFuelTypeService : IDisposable
    {
        Task AddAsync(FuelType fuelType);
        Task UpdateAsync(FuelType fuelType);
        Task RemoveAsync(Guid id);
        Task ActivatedAsync(Guid id);
    }
}
