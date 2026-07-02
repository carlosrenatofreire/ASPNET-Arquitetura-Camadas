using Architetura.Business.Interfaces.Internals.Auxiliaries;
using Architetura.Business.Models.Internals.Entities;
using Architetura.Business.Services.Shareds;
using System;
using System.Collections.Generic;
using System.Text;

namespace Architetura.Business.Services.Internals.Auxiliaries
{
    public class ApiLogService : BaseService, IApiLogService
    {
        public async Task AddAsync(User user)
        {
            // Validacoes de negocio

            // Validacoes de integridade

            // Persistencia

            throw new NotImplementedException();
        }

        public async Task RegisterAsync(Guid? userId, string source, int? responseStatus = null, string? requestBody = null, string? responseBody = null, int? durationMs = null)
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
