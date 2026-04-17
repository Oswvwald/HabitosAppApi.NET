using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppGestorHabitos.Entidades;
using AppGestorHabitos.API.Data;
using AppGestorHabitos.API.DTOs;

namespace AppGestorHabitos.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RolesController> _logger; 

        public RolesController(AppDbContext context, ILogger<RolesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/Roles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RolReadDto>>> GetRoles()
        {
            try
            {
                return await _context.Roles
                    .AsNoTracking() // Mejora rendimiento para lecturas
                    .Select(r => new RolReadDto
                    {
                        IdRol = r.IdRol,
                        NombreRol = r.NombreRol,
                        DescripcionRol = r.DescripcionRol
                    }).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de roles.");
                return StatusCode(500, new { mensaje = "Ocurrió un error interno al obtener los roles." });
            }
        }

        // GET: api/Roles/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RolReadDto>> GetRol(int id)
        {
            try
            {
                var rol = await _context.Roles.FindAsync(id);

                if (rol == null)
                    return NotFound(new { mensaje = $"El rol con ID {id} no existe." });

                return new RolReadDto
                {
                    IdRol = rol.IdRol,
                    NombreRol = rol.NombreRol,
                    DescripcionRol = rol.DescripcionRol
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al obtener el rol con ID {id}.");
                return StatusCode(500, new { mensaje = "Error al procesar la solicitud del rol." });
            }
        }

        // POST: api/Roles
        [HttpPost]
        public async Task<ActionResult<RolReadDto>> PostRol(RolCreateDto rolDto)
        {
            if (rolDto == null) return BadRequest(new { mensaje = "Datos del rol inválidos." });

            try
            {
                // Validación de duplicados (Opcional pero recomendado)
                if (await _context.Roles.AnyAsync(r => r.NombreRol == rolDto.NombreRol))
                    return Conflict(new { mensaje = "Ya existe un rol con ese nombre." });

                var rol = new Rol
                {
                    NombreRol = rolDto.NombreRol,
                    DescripcionRol = rolDto.DescripcionRol
                };

                _context.Roles.Add(rol);
                await _context.SaveChangesAsync();

                var readDto = new RolReadDto
                {
                    IdRol = rol.IdRol,
                    NombreRol = rol.NombreRol,
                    DescripcionRol = rol.DescripcionRol
                };

                return CreatedAtAction(nameof(GetRol), new { id = rol.IdRol }, readDto);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error de base de datos al crear un rol.");
                return StatusCode(500, new { mensaje = "No se pudo guardar el rol en la base de datos." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado al crear un rol.");
                return StatusCode(500, new { mensaje = "Ocurrió un error inesperado." });
            }
        }

        // PUT: api/Roles/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRol(int id, RolCreateDto rolDto)
        {
            try
            {
                var rolExistente = await _context.Roles.FindAsync(id);

                if (rolExistente == null)
                    return NotFound(new { mensaje = "El rol que intenta actualizar no existe." });

                rolExistente.NombreRol = rolDto.NombreRol;
                rolExistente.DescripcionRol = rolDto.DescripcionRol;

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogWarning(ex, $"Conflicto de concurrencia para el ID {id}.");
                return Conflict(new { mensaje = "El registro fue modificado por otro usuario. Intente de nuevo." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al actualizar el rol con ID {id}.");
                return StatusCode(500, new { mensaje = "Error interno al actualizar el rol." });
            }
        }

        // DELETE: api/Roles/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRol(int id)
        {
            try
            {
                var rol = await _context.Roles.FindAsync(id);
                if (rol == null)
                    return NotFound(new { mensaje = "El rol que intenta eliminar no existe." });

                _context.Roles.Remove(rol);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                // Este error suele pasar si el rol está siendo usado por otra tabla (FK)
                _logger.LogError(ex, $"No se pudo eliminar el rol {id} por restricciones de integridad.");
                return BadRequest(new { mensaje = "No se puede eliminar el rol porque tiene registros asociados." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al eliminar el rol {id}.");
                return StatusCode(500, new { mensaje = "Error inesperado al intentar eliminar el rol." });
            }
        }
    }
}