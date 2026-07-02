using Architetura.Business.Interfaces.Shareds;
using Architetura.Business.Models.Internals.Entities;

namespace Architetura.Business.Interfaces.Internals.Entities
{
    public interface IVehicleRepository : IRepository<Vehicle>
    {
        Task<List<Vehicle>> GetAllWithFuelTypeAndStatus();
        Task<Vehicle> GetVehicleWithDetailsById(Guid id);
        Task<Vehicle> GetVehicleByPlate(string plate);
        Task<IEnumerable<Vehicle>> GetVehiclesByStatusId(Guid statusId);
    }
}
