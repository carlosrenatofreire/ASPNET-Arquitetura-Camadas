using Architetura.Business.Models.Shareds;

namespace Architetura.Business.Models.Internals.Entities
{
    public class Contract : Entity
    {
        public Guid CustomerId { get; set; }
        public Guid VehicleId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int StartMileage { get; set; }
        public int? EndMileage { get; set; }
        public decimal? TotalAmount { get; set; }
        public string Status { get; set; } = null!;
        public DateTime RegisterDate { get; set; }
        public string CreatedBy { get; set; } = null!;
        public DateTime? ChangedDate { get; set; }
        public string? ChangedBy { get; set; }
        public bool Activated { get; set; } = true;
        public bool Deleted { get; set; }

        /* EF Relations */
        public Customer Customer { get; set; }
        public Vehicle Vehicle { get; set; }
    }
}
