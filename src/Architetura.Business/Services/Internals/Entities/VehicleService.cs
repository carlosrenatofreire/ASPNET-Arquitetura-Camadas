using Architetura.Business.Interfaces.Internals.Entities;
using Architetura.Business.Models.Internals.Entities;
using Architetura.Business.Services.Shareds;

namespace Architetura.Business.Services.Internals.Entities
{
    public class VehicleService : BaseService, IVehicleService
    {
        public Task ActivatedAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task AddAsync(Vehicle vehicle)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public Task RemoveAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Vehicle vehicle)
        {
            throw new NotImplementedException();
        }
    }
}
