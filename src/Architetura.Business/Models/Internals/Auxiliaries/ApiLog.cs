using Architetura.Business.Models.Enums;
using Architetura.Business.Models.Internals.Entities;
using Architetura.Business.Models.Shareds;

namespace Architetura.Business.Models.Internals.Auxiliaries
{
    public class ApiLog : Entity
    {
        public Guid? UserId { get; set; }
        public string? Source { get; set; }
        public string UrlBase { get; set; }
        public string Endpoint { get; set; } = null!;
        public VerbType VerbType { get; set; }
        public string? RequestBody { get; set; }
        public int? ResponseStatus { get; set; }
        public string? ResponseBody { get; set; }
        public int? DurationMs { get; set; }
        public DateTime RegisterDate { get; set; } = DateTime.Now;

        /* EF Relations */
        public User? User { get; set; }
    }
}
