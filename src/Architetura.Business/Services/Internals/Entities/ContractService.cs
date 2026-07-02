using Architetura.Business.Interfaces.Internals.Entities;
using Architetura.Business.Models.Internals.Entities;
using Architetura.Business.Services.Shareds;

namespace Architetura.Business.Services.Internals.Entities
{
    public class ContractService : BaseService, IContractService
    {
        public Task AddAsync(Contract contract)
        {
            throw new NotImplementedException();
        }
        public Task UpdateAsync(Contract contract)
        {
            throw new NotImplementedException();
        }

        public Task RemoveAsync(Guid id)
        {
            throw new NotImplementedException();
        }
        public Task ActivatedAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
