using Architetura.Business.Models.Internals.Parameters;
using Architetura.Business.Models.Shareds;
using System.Diagnostics.Contracts;

namespace Architetura.Business.Models.Internals.Entities
{
    public class Vehicle : Entity
    {
        public string Brand { get; set; } = null!;
        public string Model { get; set; } = null!;
        public string Plate { get; set; } = null!;
        public int ManufactureYear { get; set; }
        public Guid FuelTypeId { get; set; }
        public Guid StatusId { get; set; }
        public decimal DailyRate { get; set; }
        public DateTime RegisterDate { get; set; }
        public string CreatedBy { get; set; } = null!;
        public DateTime? ChangedDate { get; set; }
        public string? ChangedBy { get; set; }
        public bool Activated { get; set; } = true;
        public bool Deleted { get; set; }

        /* EF Relations */
        public FuelType FuelType { get; set; }
        public VehicleStatus Status { get; set; }
        public IEnumerable<Contract> Contracts { get; set; }
    }
}
