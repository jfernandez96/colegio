using Edusist.Core.Entities;
using Edusist.Core.Entities.Response;
using Edusist.Core.Interfaces.Services;
using Edusist.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Edusist.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PadreController : ControllerBase
    {
        private readonly IPadreService _padreService;
        public PadreController(IPadreService padreService)
        {
            _padreService = padreService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] Padre request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _padreService.Create(request);

            if (!resultado.success)
                return StatusCode(500, resultado);

            return Ok(resultado);
        }

        [HttpPost("Actualizar")]
        public async Task<IActionResult> Actualizar([FromBody] Padre request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _padreService.Update(request);

            if (!resultado.success)
                return StatusCode(500, resultado);

            return Ok(resultado);
        }

        [HttpGet("Eliminar")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var jsonresponde = new JsonResponse { success = true };
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _padreService.Detele(id);

            return Ok(jsonresponde);
        }

        [HttpPost("Listar")]
        public async Task<IActionResult> Listar([FromBody] Padre request)
        {
            var jsonresponde = new JsonResponse { success = true };
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            jsonresponde.data = await _padreService.GetAsync(request);

            return Ok(jsonresponde);
        }
    }
}
