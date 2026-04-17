using System.ComponentModel.DataAnnotations;

namespace AppGestorHabitos.API.DTOs
{
    public class HabitoCreateDto
    {
        [Required(ErrorMessage = "El cliente es necesario")]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El tipo de frecuencia es necesario")]
        public int IdTipoFrecuenciaHabito { get; set; } 

        [Required(ErrorMessage = "El nombre del hábito es necesario")]
        [StringLength(100)]
        public string NombreHabito { get; set; } = string.Empty;

        [StringLength(500)]
        public string? DescripcionHabito { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es necesaria")]
        public DateTime FechaInicioHabito { get; set; }

        public DateTime? FechaFinHabito { get; set; }

        public int? FrecuenciaSemanalObjetivo { get; set; }

        public List<int>? DiasSeleccionados { get; set; }
    }

    public class HabitoReadDto
    {
        public int IdHabito { get; set; }
        public string NombreHabito { get; set; } = string.Empty;
        public string? DescripcionHabito { get; set; }
        public string TipoFrecuencia { get; set; } = string.Empty;
        public int? MetaSemanal { get; set; }
        public List<int>? DiasFijos { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public double PorcentajeCumplimiento { get; set; }
    }
}