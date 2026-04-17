using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppGestorHabitos.API.Data;
using AppGestorHabitos.Entidades;
using AppGestorHabitos.API.DTOs;

namespace AppGestorHabitos.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HabitosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HabitosController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/Habitos
        [HttpPost]
        public async Task<ActionResult> CreateHabito(HabitoCreateDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var habito = new Habito
                {
                    IdCliente = dto.IdCliente,
                    IdTipoFrecuenciaHabito = dto.IdTipoFrecuenciaHabito,
                    NombreHabito = dto.NombreHabito,
                    DescripcionHabito = dto.DescripcionHabito,
                    FechaInicioHabito = dto.FechaInicioHabito.Date,
                    FechaFinHabito = dto.FechaFinHabito?.Date,
                    EstadoHabito = true
                };

                switch (dto.IdTipoFrecuenciaHabito)
                {
                    case 1: 
                        habito.FrecuenciaSemanalObjetivo = 7;
                        break;

                    case 2:
                        if (dto.FrecuenciaSemanalObjetivo < 1 || dto.FrecuenciaSemanalObjetivo > 6)
                            return BadRequest(new { mensaje = "Para frecuencia semanal, la meta debe estar entre 1 y 6 días." });
                        habito.FrecuenciaSemanalObjetivo = dto.FrecuenciaSemanalObjetivo;
                        break;

                    case 3: 
                        if (dto.DiasSeleccionados == null || !dto.DiasSeleccionados.Any())
                            return BadRequest(new { mensaje = "Debe seleccionar los días para la frecuencia personalizada." });
                        habito.FrecuenciaSemanalObjetivo = dto.DiasSeleccionados.Distinct().Count();
                        break;

                    default:
                        return BadRequest(new { mensaje = "Tipo de frecuencia no válido." });
                }

                _context.Habitos.Add(habito);
                await _context.SaveChangesAsync(); 

                if (dto.IdTipoFrecuenciaHabito == 1) 
                {
                    for (int i = 0; i <= 6; i++)
                    {
                        _context.FrecuenciaDiasHabitos.Add(new FrecuenciaDiaHabito
                        {
                            IdHabito = habito.IdHabito,
                            DiaFrecuencia = i
                        });
                    }
                }
                else if (dto.IdTipoFrecuenciaHabito == 3) 
                {
                    foreach (var dia in dto.DiasSeleccionados!.Distinct())
                    {
                        if (dia >= 0 && dia <= 6) 
                        {
                            _context.FrecuenciaDiasHabitos.Add(new FrecuenciaDiaHabito
                            {
                                IdHabito = habito.IdHabito,
                                DiaFrecuencia = dia
                            });
                        }
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { mensaje = "Hábito creado con éxito", id = habito.IdHabito });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { mensaje = "Error al crear el hábito", detalle = ex.Message });
            }
        }

        // GET: api/Habitos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<HabitoReadDto>> GetHabitoById(int id)
        {
            try
            {
                // 1. Buscamos el hábito incluyendo sus relaciones (igual que en el listado)
                var habito = await _context.Habitos
                    .Include(h => h.TipoFrecuenciaHabito)
                    .Include(h => h.FrecuenciaDias)
                    .Include(h => h.RegistrosHabitos)
                    .FirstOrDefaultAsync(h => h.IdHabito == id && h.EstadoHabito);

                // 2. Validación: Si no existe o está eliminado (EstadoHabito = false)
                if (habito == null)
                {
                    return NotFound(new { mensaje = $"No se encontró el hábito con ID {id} o no está activo." });
                }

                // 3. Mapeo al DTO (usando tu lógica de CalcularProgreso)
                var resultado = new HabitoReadDto
                {
                    IdHabito = habito.IdHabito,
                    NombreHabito = habito.NombreHabito,
                    DescripcionHabito = habito.DescripcionHabito,
                    TipoFrecuencia = habito.TipoFrecuenciaHabito?.NombreFrecuencia ?? "N/A",
                    MetaSemanal = habito.FrecuenciaSemanalObjetivo,
                    DiasFijos = habito.FrecuenciaDias.Select(d => d.DiaFrecuencia).ToList(),
                    FechaInicio = habito.FechaInicioHabito,
                    FechaFin = habito.FechaFinHabito,
                    PorcentajeCumplimiento = CalcularProgreso(habito)
                };

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener el hábito", detalle = ex.Message });
            }
        }

        // GET: api/Habitos/usuario/1
        [HttpGet("usuario/{idCliente}")]
        public async Task<ActionResult<IEnumerable<HabitoReadDto>>> GetHabitosUsuario(int idCliente)
        {
            try
            {
                var habitos = await _context.Habitos
                    .Include(h => h.TipoFrecuenciaHabito)
                    .Include(h => h.FrecuenciaDias)
                    .Include(h => h.RegistrosHabitos)
                    .Where(h => h.IdCliente == idCliente && h.EstadoHabito)
                    .AsNoTracking() 
                    .ToListAsync();

                var resultado = habitos.Select(h => new HabitoReadDto
                {
                    IdHabito = h.IdHabito,
                    NombreHabito = h.NombreHabito,
                    DescripcionHabito = h.DescripcionHabito,
                    TipoFrecuencia = h.TipoFrecuenciaHabito?.NombreFrecuencia ?? "N/A",
                    MetaSemanal = h.FrecuenciaSemanalObjetivo,
                    DiasFijos = h.FrecuenciaDias.Select(d => d.DiaFrecuencia).ToList(),
                    FechaInicio = h.FechaInicioHabito,
                    FechaFin = h.FechaFinHabito,
                    PorcentajeCumplimiento = CalcularProgreso(h)
                });

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener hábitos", detalle = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutHabito(int id, HabitoCreateDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var habitoExistente = await _context.Habitos
                    .Include(h => h.FrecuenciaDias)
                    .FirstOrDefaultAsync(h => h.IdHabito == id);

                if (habitoExistente == null) return NotFound(new { mensaje = "Hábito no encontrado" });

                habitoExistente.NombreHabito = dto.NombreHabito;
                habitoExistente.DescripcionHabito = dto.DescripcionHabito;
                habitoExistente.IdTipoFrecuenciaHabito = dto.IdTipoFrecuenciaHabito;
                habitoExistente.FechaFinHabito = dto.FechaFinHabito;

                if (dto.IdTipoFrecuenciaHabito == 1) habitoExistente.FrecuenciaSemanalObjetivo = 7;
                else habitoExistente.FrecuenciaSemanalObjetivo = dto.IdTipoFrecuenciaHabito == 3
                    ? dto.DiasSeleccionados?.Distinct().Count()
                    : dto.FrecuenciaSemanalObjetivo;

                var diasViejos = _context.FrecuenciaDiasHabitos.Where(d => d.IdHabito == id);
                _context.FrecuenciaDiasHabitos.RemoveRange(diasViejos);

                await ProcesarDiasFrecuencia(id, dto);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { mensaje = "Error al actualizar", detalle = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHabito(int id)
        {
            try
            {
                var habito = await _context.Habitos.FindAsync(id);
                if (habito == null) return NotFound();

                habito.EstadoHabito = false;

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al eliminar", detalle = ex.Message });
            }
        }


        private async Task ProcesarDiasFrecuencia(int idHabito, HabitoCreateDto dto)
        {
            if (dto.IdTipoFrecuenciaHabito == 1) // Diario
            {
                for (int i = 0; i <= 6; i++)
                    _context.FrecuenciaDiasHabitos.Add(new FrecuenciaDiaHabito { IdHabito = idHabito, DiaFrecuencia = i });
            }
            else if (dto.IdTipoFrecuenciaHabito == 3 && dto.DiasSeleccionados != null) // Personalizado
            {
                foreach (var dia in dto.DiasSeleccionados.Distinct())
                {
                    if (dia >= 0 && dia <= 6)
                        _context.FrecuenciaDiasHabitos.Add(new FrecuenciaDiaHabito { IdHabito = idHabito, DiaFrecuencia = dia });
                }
            }
            await _context.SaveChangesAsync();
        }
        private static double CalcularProgreso(Habito h)
        {
            DateTime hoy = DateTime.Now.Date;
            DateTime fechaInicio = h.FechaInicioHabito.Date;
            DateTime fechaReferenciaFin;

            if (h.FechaFinHabito.HasValue)
            {
                fechaReferenciaFin = h.FechaFinHabito.Value.Date;
            }
            else
            {
                fechaReferenciaFin = hoy;
            }

            var diasTotalesObjetivo = (fechaReferenciaFin - fechaInicio).Days + 1;

            if (diasTotalesObjetivo <= 0) return 0;

            int completados = h.RegistrosHabitos?.Count(r => r.RegistroCumplido) ?? 0;

            double porcentaje = (double)completados / diasTotalesObjetivo * 100;

            return Math.Round(Math.Max(0, Math.Min(porcentaje, 100)), 2);
        }
    }
}