using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppGestorHabitos.API.Data;
using AppGestorHabitos.API.DTOs;

namespace AppGestorHabitos.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoFrecuenciaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TipoFrecuenciaController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/TipoFrecuencia
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoFrecuenciaReadDto>>> GetTiposFrecuencia()
        {
            try
            {
                var tipos = await _context.TipoFrecuenciaHabitos
                    .Select(t => new TipoFrecuenciaReadDto
                    {
                        IdTipoFrecuenciaHabito = t.IdTipoFrecuenciaHabito,
                        NombreFrecuencia = t.NombreFrecuencia
                    })
                    .ToListAsync();

                return Ok(tipos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener frecuencias", detalle = ex.Message });
            }
        }
    }
}