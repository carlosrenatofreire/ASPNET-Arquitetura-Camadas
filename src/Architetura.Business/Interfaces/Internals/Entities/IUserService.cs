using Architetura.Business.Models.Internals.Entities;

namespace Architetura.Business.Interfaces.Internals.Entities
{
    public interface IUserService : IDisposable
    {
        Task AddAsync(User user);
        Task UpdateAsync(User user);
        Task RemoveAsync(Guid id);
        Task ActivatedAsync(Guid id);
        Task ChangePasswordAsync(Guid id, string newPassword);
    }
}
