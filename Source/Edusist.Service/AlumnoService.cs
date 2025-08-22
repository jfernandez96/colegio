using Edusist.Core.Entities;
using Edusist.Core.Interfaces;
using Edusist.Core.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edusist.Service
{
    public class AlumnoService : IAlumnoService
    {
        private readonly IUnitOfWork _unitOfWork;
        public AlumnoService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public Task<Padre> Create(Padre participante)
        {
            throw new NotImplementedException();
        }

        public Task Detele(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Padre>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Padre>> GetAsync(Padre request)
        {
            throw new NotImplementedException();
        }

        public Task<Padre> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Padre> Update(Padre participante)
        {
            throw new NotImplementedException();
        }
    }
}
