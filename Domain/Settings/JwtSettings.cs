using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Settings
{
    public class JwtSettings
    {
        public string? Key { get; set; }
        public string? Issuer { get; set; }
        public int DurationInMinutes { get; set; }
        public bool EnableAudiences { get; set; }
        public string? TokenType { get; set; }
        public bool ValidateAudience { get; set; }
        public bool Enabled { get; set; }
        public string? Audience { get; set; }
    }
}
