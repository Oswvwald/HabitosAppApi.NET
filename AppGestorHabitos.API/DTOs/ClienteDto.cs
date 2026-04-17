using System.ComponentModel.DataAnnotations;

namespace AppGestorHabitos.API.DTOs
{
    public class ClienteCreateDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string NombresCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string ApellidosCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido")]
        public string CorreoCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        public string ContraseniaCliente { get; set; } = string.Empty;
    }

    public class ClientePerfilUpdateDto
    {
        [Required(ErrorMessage = "El nombre no puede estar vacío")]
        [StringLength(50, ErrorMessage = "El nombre es demasiado largo")]
        public string NombresCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido no puede estar vacío")]
        public string ApellidosCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string CorreoCliente { get; set; } = string.Empty;

        [MinLength(6, ErrorMessage = "La nueva contraseña debe tener al menos 6 caracteres")]
        public string? ContraseniaCliente { get; set; }
    }

    public class ClienteAdminUpdateDto : ClientePerfilUpdateDto
    {
        [Required(ErrorMessage = "El ID del Rol es obligatorio")]
        public int IdRol { get; set; }
    }

    public class ClienteSimpleResponseDto
    {
        public int IdCliente { get; set; }
        public string NombresCliente { get; set; } = string.Empty;
        public string CorreoCliente { get; set; } = string.Empty;
    }

    public class ClienteEditDto
    {
        [Required(ErrorMessage = "El ID del Rol es obligatorio")]
        public int IdRol { get; set; }

        [Required(ErrorMessage = "El nombre no puede estar vacío")]
        [StringLength(50, ErrorMessage = "El nombre es demasiado largo")]
        public string NombresCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido no puede estar vacío")]
        public string ApellidosCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string CorreoCliente { get; set; } = string.Empty;

        [MinLength(6, ErrorMessage = "La nueva contraseña debe tener al menos 6 caracteres")]
        public string? ContraseniaCliente { get; set; }
    }

    public class ClienteReadDto
    {
        public int IdCliente { get; set; }
        public string NombresCliente { get; set; } = string.Empty;
        public string ApellidosCliente { get; set; } = string.Empty;
        public string CorreoCliente { get; set; } = string.Empty;
        public string NombreRol { get; set; } = string.Empty;
        public DateTime FechaIngresoCliente { get; set; }
    }
}