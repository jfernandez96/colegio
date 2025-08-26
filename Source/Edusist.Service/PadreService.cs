using Edusist.Core.Entities;
using Edusist.Core.Entities.Response;
using Edusist.Core.Interfaces;
using Edusist.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edusist.Service
{
    public class PadreService : IPadreService
    {
        private readonly IUnitOfWork _unitOfWork;
        public PadreService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<JsonResponse> Create(Padre request)
        {
            JsonResponse response = new JsonResponse { success = true };
            try
            {
                await _unitOfWork.padreRepository.AddAsync(request);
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
            Padre padre = new Padre();
            padre.id = id;
            padre.estado = 0;
            await _unitOfWork.padreRepository.DeleteLogic(padre);
            await _unitOfWork.CommitAsync();
        }

        public Task<IEnumerable<Padre>> GetAll()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Padre>> GetAsync(Padre request)
        {
            var padres = await _unitOfWork.padreRepository.GetAsync(
                                                                              filter: p => p.estado == request.estado && (string.IsNullOrWhiteSpace(request.dni) || p.dni.Contains(request.dni)),
                                                                              orderBy: q => q.OrderByDescending(p => p.id));
            return padres;
        }

        public Task<Padre> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<JsonResponse> Update(Padre request)
        {
            JsonResponse response = new JsonResponse { success = true };
            try
            {
                await _unitOfWork.padreRepository.Update(request);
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
