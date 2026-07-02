using Architetura.Business.Interfaces.Shareds;
using Architetura.Business.Models.Internals.Entities;

namespace Architetura.Business.Interfaces.Internals.Entities
{
    public interface IContractRepository : IRepository<Contract>
    {
        Task<List<Contract>> GetAllWithCustomerAndVehicle();
        Task<Contract> GetContractWithDetailsById(Guid id);
        Task<IEnumerable<Contract>> GetContractsByCustomerId(Guid customerId);
        Task<IEnumerable<Contract>> GetContractsByVehicleId(Guid vehicleId);
        Task<IEnumerable<Contract>> GetActiveContracts();
    }
}
