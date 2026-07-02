using Architetura.Business.Interfaces.Shareds;
using Architetura.Business.Models.Internals.Entities;

namespace Architetura.Business.Interfaces.Internals.Entities
{
    public interface IUserRepository : IRepository<User>
    {
        Task<List<User>> GetAllWithRole();
        Task<User> GetUserAndRoleByUserId(Guid id);
        Task<User> GetUserAndDetailsByUsername(string username);
        Task<IEnumerable<User>> GetAllWithRoleAndSupervisor();
    }
}
