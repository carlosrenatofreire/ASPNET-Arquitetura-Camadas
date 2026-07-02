using Architetura.Business.Models.Internals.Entities;
using Architetura.Business.Models.Shareds;

namespace Architetura.Business.Models.Internals.Parameters
{
    public class VehicleStatus : Entity
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool Activated { get; set; } = true;
        public bool Deleted { get; set; }

        /* EF Relations */
        public IEnumerable<Vehicle> Vehicles { get; set; }
    }
}
