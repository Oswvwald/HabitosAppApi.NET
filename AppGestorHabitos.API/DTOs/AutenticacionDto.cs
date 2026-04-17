using System.ComponentModel.DataAnnotations;

namespace AppGestorHabitos.API.DTOs
{
    public class LoginDto
    {
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        [Required(ErrorMessage = "El correo es obligatorio")]
        public string Correo { get; set; } = string.Empty;
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string Password { get; set; } = string.Empty;
    }

}