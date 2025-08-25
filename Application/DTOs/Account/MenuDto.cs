namespace Application.DTOs.Account
{
    public class MenuDto
    {
        public string? Nombre { get; set; }
        public string? Icono { get; set; }
        public string? URL { get; set; }
        public string? Color { get; set; }
        public IEnumerable<MenuDto> SubMenus { get; set; } = [];

    }
}
