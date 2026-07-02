using Architetura.Business.Interfaces.Internals.Entities;
using Architetura.Business.Models.Internals.Entities;
using Architetura.Business.Services.Shareds;

namespace Architetura.Business.Services.Internals.Entities
{
    public class UserService : BaseService, IUserService
    {
        public Task ActivatedAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task AddAsync(User user)
        {
            throw new NotImplementedException();
        }

        public Task ChangePasswordAsync(Guid id, string newPassword)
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

        public Task UpdateAsync(User user)
        {
            throw new NotImplementedException();
        }
    }
}
