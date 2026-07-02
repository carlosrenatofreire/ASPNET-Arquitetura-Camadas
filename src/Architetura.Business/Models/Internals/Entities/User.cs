using Architetura.Business.Models.Shareds;

namespace Architetura.Business.Models.Internals.Entities
{
    public class User : Entity
    {
        public string Name { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ChangedDate { get; set; }
        public bool PasswordChanged { get; set; }
        public bool Deleted { get; set; }
        public bool Activated { get; set; }
    }
}
