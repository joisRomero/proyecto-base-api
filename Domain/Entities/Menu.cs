using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class Menu : AuditableBaseEntity, IEntidadComun
    {
        [MaxLength(50)]
        [Required]
        public string? Nombre { get; set; }

        [MaxLength(50)]
        [Required]
        public string? Icono { get; set; }

        [MaxLength(50)]
        public string? URL { get; set; }

        [ForeignKey(nameof(MenuPadre))]
        public int? IdMenuPadre { get; set; }

        public Menu? MenuPadre { get; set; }

        public ICollection<Menu> SubMenus { get; set; } = [];

        public ICollection<RolMenu> RolesMenus { get; set; } = [];
    }
}
