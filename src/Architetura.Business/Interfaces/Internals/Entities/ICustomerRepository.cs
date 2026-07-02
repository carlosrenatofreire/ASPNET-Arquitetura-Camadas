using Architetura.Business.Interfaces.Shareds;
using Architetura.Business.Models.Internals.Entities;

namespace Architetura.Business.Interfaces.Internals.Entities
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<List<Customer>> GetAllWithUser();
        Task<Customer> GetByIdWithUser(Guid id);
        Task<Customer> GetCustomerWithDetailsById(Guid id);
        Task<Customer> GetCustomerByEmail(string email);
        Task<Customer> GetCustomerByLicenseNumber(string licenseNumber);
    }
}
