using Edusist.Core.Entities;
using Edusist.Core.Entities.Request;
using Edusist.Core.Entities.Response;
using Edusist.Core.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Edusist.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlumnoController : ControllerBase
    {
        private readonly IAlumnoService _alumnoService;
        public AlumnoController(IAlumnoService alumnoService)
        {
            _alumnoService = alumnoService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] Alumno request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _alumnoService.Create(request);

            if (!resultado.success)
                return StatusCode(500, resultado);

            return Ok(resultado);
        }

        [HttpPost("Actualizar")]
        public async Task<IActionResult> Actualizar([FromBody] Alumno request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _alumnoService.Update(request);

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

            await _alumnoService.Detele(id);

            return Ok(jsonresponde);
        }


        [HttpPost("Listar")]
        public async Task<IActionResult> Listar([FromBody] Alumno request)
        {
            var jsonresponde = new JsonResponse { success = true };
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            jsonresponde.data = await _alumnoService.GetAsync(request);

            return Ok(jsonresponde);
        }
    }
}
