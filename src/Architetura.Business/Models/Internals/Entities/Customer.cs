using Architetura.Business.Models.Shareds;

namespace Architetura.Business.Models.Internals.Entities
{
    public class Customer : Entity
    {
        public Guid? UserId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string LicenseNumber { get; set; } = null!;
        public DateTime RegisterDate { get; set; }
        public string CreatedBy { get; set; } = null!;
        public DateTime? ChangedDate { get; set; }
        public string? ChangedBy { get; set; }
        public bool Activated { get; set; } = true;
        public bool Deleted { get; set; }

        /* EF Relations */
        public User? User { get; set; }
        public IEnumerable<Contract> Contracts { get; set; }
    }
}
