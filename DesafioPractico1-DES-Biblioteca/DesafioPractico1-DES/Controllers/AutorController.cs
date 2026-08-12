using Microsoft.AspNetCore.Mvc;
using Biblioteca.BL.Interfaces;
using Biblioteca.Entites.Dtos;

namespace Biblioteca.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutorController(IAutorService service) : ControllerBase
    {
        // GET: api/<AutorController>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<AutorDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Get()
        {
            IEnumerable<AutorDto> result = await service.GetAllAutoresAsync();
            return result.Any() ? Ok(result) : NoContent();
        }

        // GET api/<AutorController>/5
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(AutorDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Get(int id)
        {
            var result = await service.GetAutorByIdAsync(id);
            return result != null ? Ok(result) : NoContent();
        }

        // POST api/<AutorController>
        [HttpPost]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Post([FromBody] AutorDto? dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mensaje = "El cuerpo de la solicitud (JSON) es nulo o inválido." });
            }

            try
            {
                var result = await service.InsertAutorAsync(dto);

                if (result > 0)
                {
                    return CreatedAtAction(nameof(Get), new { id = result }, result);
                }

                return BadRequest(new
                {
                    mensaje = "La operación no insertó ningún registro en la base de datos.",
                    valorRetornado = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    mensaje = "Ocurrió una excepción al procesar la solicitud.",
                    error = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        // PUT api/<AutorController>/5
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(AutorDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Put(int id, [FromBody] AutorDto? dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mensaje = "El cuerpo de la solicitud (JSON) es nulo o inválido." });
            }

            try
            {
                var result = await service.UpdateAutorAsync(dto);
                return result != null ? Ok(result) : BadRequest(new { mensaje = "No se pudo actualizar el autor especificado." });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    mensaje = "Error al actualizar el autor.",
                    error = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        // DELETE api/<AutorController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await service.DeleteAutorAsync(id);
                return result ? Ok(result) : BadRequest(new { mensaje = $"No se pudo eliminar el autor con ID {id}." });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    mensaje = "Error al eliminar el autor.",
                    error = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }
    }
}