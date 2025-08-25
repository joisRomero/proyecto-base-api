using System.ComponentModel.DataAnnotations;
using Domain.Common;

namespace Domain.Entities
{
    public class Cliente : AuditableBaseEntity, IEntidadTenant
    {
        [Required]
        [MaxLength(70)]
        public string? Nombres { get; set; }

        [Required]
        [MaxLength(15)]
        public string? Telefono { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }
        public string TenantId { get; set; }
    }
}
