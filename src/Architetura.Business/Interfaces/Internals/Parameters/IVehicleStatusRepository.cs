using Architetura.Business.Interfaces.Shareds;
using Architetura.Business.Models.Internals.Parameters;

namespace Architetura.Business.Interfaces.Internals.Parameters
{
    public interface IVehicleStatusRepository : IRepository<VehicleStatus>
    {
        Task<List<VehicleStatus>> GetAllActive();
    }
}
