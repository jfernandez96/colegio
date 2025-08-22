using Edusist.Core.Entities;
using Edusist.Core.Entities.Response;
using Edusist.Core.Interfaces.Repositories;
using Edusist.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Edusist.Infrastructure.Repositories
{
    public class AsistenciaRepository : BaseRepository<Asistencia>, IAsistenciaRepository
    {
        internal AppDbContext _Context;
        public AsistenciaRepository(AppDbContext context) : base(context)
        {
            _Context = context;
        }


        public async Task<AsistenciaValidarResponse> ValidarTurno(int idalumno, DateTime fechahora)
        {
            AsistenciaValidarResponse response = new();
            var paramTurno = new SqlParameter("@turno", SqlDbType.VarChar, 50)
            {
                Direction = ParameterDirection.Output
            };

            var paramMensaje = new SqlParameter("@mensaje", SqlDbType.VarChar, 500)
            {
                Direction = ParameterDirection.Output
            };

            var paramAlumno = new SqlParameter("@idalumno", idalumno);
            var paramFecha = new SqlParameter("@fechaHora", fechahora);

            await Context.Database.ExecuteSqlRawAsync(
                "EXEC ObtenerTipoTurno @idalumno, @fechaHora, @turno OUTPUT, @mensaje OUTPUT",
                paramAlumno, paramFecha, paramTurno, paramMensaje);

            response.turno = paramTurno.Value?.ToString();
            response.mensaje = paramMensaje.Value?.ToString();
            return response;
        }

    }
}
