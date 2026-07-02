using Architetura.Business.Interfaces.Internals.Entities;
using Architetura.Business.Models.Internals.Entities;
using Architetura.Business.Services.Shareds;

namespace Architetura.Business.Services.Internals.Entities
{
    public class CustomerService : BaseService, ICustomerService
    {
        public Task ActivatedAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task AddAsync(Customer customer)
        {
            throw new NotImplementedException();
        }



        public Task RemoveAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(Customer customer)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
