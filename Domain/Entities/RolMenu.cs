using Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class RolMenu : AuditableBaseEntity, IEntidadComun
    {
        [ForeignKey(nameof(ApplicationRole))]
        [Required]
        [MaxLength(450)]
        public string IdRol { get; set; } = string.Empty;

        public ApplicationRole ApplicationRole { get; set; }

        [ForeignKey(nameof(Menu))]
        [Required]
        public int IdMenu { get; set; } 

        public Menu Menu { get; set; }
    }
}
