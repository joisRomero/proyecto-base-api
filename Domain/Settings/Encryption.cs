using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Settings
{
    public class Encryption
    {
        public string? Key { get; set; }
        public string? IV { get; set; }
    }
}
