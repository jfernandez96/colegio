using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edusist.Core.Entities.Request
{
    public class AsistenciaRequest
    {
        public string code { get; set; } = string.Empty;
        public DateTime Datehour { get; set; }
        public string user { get; set; } = string.Empty;
    }
}
