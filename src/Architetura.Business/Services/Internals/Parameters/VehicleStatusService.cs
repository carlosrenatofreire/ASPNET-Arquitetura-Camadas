using Architetura.Business.Interfaces.Internals.Parameters;
using Architetura.Business.Models.Internals.Parameters;
using Architetura.Business.Services.Shareds;

namespace Architetura.Business.Services.Internals.Parameters
{
    public class VehicleStatusService : BaseService, IVehicleStatusService
    {
        public Task ActivatedAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task AddAsync(VehicleStatus vehicleStatus)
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

        public Task UpdateAsync(VehicleStatus vehicleStatus)
        {
            throw new NotImplementedException();
        }
    }
}
