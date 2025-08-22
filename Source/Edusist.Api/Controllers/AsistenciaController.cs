using Edusist.Core.Entities.Request;
using Edusist.Core.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Edusist.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AsistenciaController : ControllerBase
    {
        private readonly IAsistenciaService _asistenciaService;
        public AsistenciaController(IAsistenciaService asistenciaService)
        {
            _asistenciaService = asistenciaService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] AsistenciaRequest dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _asistenciaService.Create(dto);

            if (!resultado.success)
                return StatusCode(500, resultado);

            return Ok(resultado);
        }
    }
}
