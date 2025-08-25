using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Account
{
    public class ObtenerMenuResponseDto
    {
        public IEnumerable<MenuDto>? Menus { get; set; }
        public IEnumerable<string>? ListUrl { get; set; }
    }
}
