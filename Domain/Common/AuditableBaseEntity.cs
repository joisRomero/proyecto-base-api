using System.ComponentModel.DataAnnotations;

namespace Domain.Common
{
    public class AuditableBaseEntity
    {
        public virtual int Id { get; set; }
        [MaxLength(50)]
        public string? CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        [MaxLength(50)]
        public string? EditadoPor { get; set; }
        public DateTime? FechaEdicion { get; set; }
        [MaxLength(2)]
        public string? Estado { get; set; }
    }
}