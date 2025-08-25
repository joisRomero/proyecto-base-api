using Domain.Common;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class ApplicationRole : IdentityRole
    {
        [MaxLength(50)]
        public string? UserCreate { get; set; }
        public DateTime? DateCreate { get; set; }
        [MaxLength(50)]
        public string? UserUpdate { get; set; }
        public DateTime? DateUpdate { get; set; }
        [MaxLength(50)]
        public string? UserDelete { get; set; }
        public DateTime? DateDelete { get; set; }
        [MaxLength(2)]
        public string? State { get; set; }

    }
}
