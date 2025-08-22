using Edusist.Core.Entities;
using Edusist.Core.Entities.Request;
using Edusist.Core.Entities.Response;
using Edusist.Core.Interfaces;
using Edusist.Core.Interfaces.Services;

namespace Edusist.Service
{
    public class AsistenciaService : IAsistenciaService
    {
        private readonly IUnitOfWork _unitOfWork;
        public AsistenciaService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AsistenciaResponse> Create(AsistenciaRequest request)
        {
            AsistenciaValidarResponse validarResponse = new();
            AsistenciaResponse response = new AsistenciaResponse();
            Asistencia asistencia = new();
            response.data = new data();
            try
            {
                var alumno = await _unitOfWork.alumnoRepository.GetAsync(
                                                        filter: p => p.codigo == request.code,
                                                        orderBy: q => q.OrderByDescending(p => p.id));
                if (alumno == null || alumno.Count() == 0)
                {
                    response.message = "Asistencia fallida";
                    response.success = false;
                    response.message = "Este alumno no está en nuestros registros, ¿quieres intentar de nuevo?";
                    return response;
                }

                validarResponse = await _unitOfWork.asistenciaRepository.ValidarTurno(1, request.Datehour);
                if (string.IsNullOrWhiteSpace(validarResponse.mensaje) && !string.IsNullOrWhiteSpace(validarResponse.turno))
                {
                    asistencia.alumno_id = 1;
                    asistencia.fecha = request.Datehour;
                    asistencia.hora_ingreso = validarResponse.turno.ToUpper() == "INGRESO" ? request.Datehour : (DateTime?)null;
                    asistencia.hora_salida = validarResponse.turno.ToUpper() == "SALIDA" ? request.Datehour : (DateTime?)null;
                    asistencia.tipo_evento = validarResponse.turno;
                    asistencia.registrado_por = request.user;
                    asistencia.created_at = DateTime.Now;
                    asistencia.estado = 1;
                    await _unitOfWork.asistenciaRepository.AddAsync(asistencia);
                    await _unitOfWork.CommitAsync();
                    response.success = true;
                    response.message = "Asistencia registrada";
                    response.data.qr = request.code;
                    response.data.dateHour = request.Datehour;
                    response.data.action = validarResponse.turno;
                }
                else
                {
                    response.success = false;
                    response.message = validarResponse.mensaje;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;

            }
            return response;
        }

        public Task Detele(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Asistencia>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Asistencia>> GetAsync(Asistencia request)
        {
            throw new NotImplementedException();
        }

        public Task<Padre> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Asistencia> Update(Asistencia request)
        {
            throw new NotImplementedException();
        }
    }
}
