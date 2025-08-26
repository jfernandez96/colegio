using Edusist.Core.Entities;
using Edusist.Core.Entities.Response;
using Edusist.Core.Interfaces;
using Edusist.Core.Interfaces.Services;

namespace Edusist.Service
{
    public class AlumnoService : IAlumnoService
    {
        private readonly IUnitOfWork _unitOfWork;
        public AlumnoService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<JsonResponse> Create(Alumno request)
        {
            JsonResponse response = new JsonResponse { success = true };
            try
            {
                await _unitOfWork.alumnoRepository.AddAsync(request);
                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
            return response;

        }

        public async Task Detele(int id)
        {
            Alumno alumno = new Alumno();
            alumno.id = id;
            alumno.estado = 0;
            await _unitOfWork.alumnoRepository.DeleteLogic(alumno);
            await _unitOfWork.CommitAsync();
        }

        public Task<IEnumerable<Alumno>> GetAll()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Alumno>> GetAsync(Alumno request)
        {
            var alumnos = await _unitOfWork.alumnoRepository.GetAsync(
                                                                        filter: p => p.estado == request.estado && (string.IsNullOrWhiteSpace(request.codigo) || p.codigo.Contains(request.codigo)),
                                                                        orderBy: q => q.OrderByDescending(p => p.id));
            return alumnos;
        }

        public Task<Alumno> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<JsonResponse> Update(Alumno request)
        {
            JsonResponse response = new JsonResponse { success = true };
            try
            {
                await _unitOfWork.alumnoRepository.Update(request);
                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = ex.Message;
            }
            return response;
        }
    }
}
