using Architetura.Business.Models.Enums;
using Architetura.Business.Models.Shareds;

namespace Architetura.Business.Models.Internals.Auxiliaries
{
    public class AppLog : Entity
    {
        public Guid? UserId { get; set; }
        public LogType LogType { get; set; }
        public string UrlBase { get; set; }
        public string Endpoint { get; set; }
        public VerbType VerbType { get; set; }
        public string Ip { get; set; }
        public DateTime RegisterDate { get; set; }
        public string? Message { get; set; }

    }
}
