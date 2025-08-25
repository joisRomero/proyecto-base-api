namespace Application.DTOs.Usuario
{
    public class UsuarioDto
    {
        public string? Id { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? Estado { get; set; }
        public DateTime? FechaRegistro { get; set; }
    }
}
