using System.ComponentModel.DataAnnotations;

namespace AppGestorHabitos.API.DTOs
{
    public class RegistroHabitoCreateDto
    {
        [Required(ErrorMessage = "El Id del hábito es obligatorio")]
        public int IdHabito { get; set; }

        [Required(ErrorMessage = "La fecha de registro es obligatoria")]
        public DateTime DiaRegistro { get; set; }

        [Required(ErrorMessage = "El estado de cumplimiento es obligatorio")]
        public bool RegistroCumplido { get; set; }
    }
}