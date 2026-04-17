namespace AppGestorHabitos.API.DTOs
{
    public class RolCreateDto
    {
        public string NombreRol { get; set; } = string.Empty;
        public string? DescripcionRol { get; set; }
    }

    public class RolReadDto
    {
        public int IdRol { get; set; }
        public string NombreRol { get; set; } = string.Empty;
        public string? DescripcionRol { get; set; }
    }
}