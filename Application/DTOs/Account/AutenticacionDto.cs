namespace Application.DTOs.Account
{
    public class AutenticacionDto
    {
        public string? UserName { get; set; }
        public string? Nombre { get; set; }
        public string? Email { get; set; }
        public string? Rol { get; set; }
        public bool IsVerified { get; set; }
        public IEnumerable<MenuDto>? Menus { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
    }
}
