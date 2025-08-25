using Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class TablaMaestra: IEntidadComun
    {
        [Required]
        [Key]
        public int Id { get; set; }
        public int CodigoTabla { get; set; }
        public int CodigoFila { get; set; }
        [MaxLength(50)]
        public string? DecripcionCorta { get; set; }
        [MaxLength(250)]
        public string? DescripcionLarga { get; set; }
        public string? ValorTexto1 { get; set; }
        [MaxLength(2)]
        public string? Estado { get; set; }
        [MaxLength(50)]
        public string? CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        [MaxLength(50)]
        public string? EditadoPor { get; set; }
        public DateTime? FechaEdicion { get; set; }
    }
}
