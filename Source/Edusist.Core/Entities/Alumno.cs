using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Edusist.Core.Entities
{
    public class Alumno
    {
        public int id { get; set; }
        public string codigo { get; set; } = string.Empty;
        public string nombre { get; set; } = string.Empty;
        public string apellido { get; set; } = string.Empty;
        public string dni { get; set; } = string.Empty;
        public int idgrado { get; set; } 
        public int idseccion { get; set; } 
        public string qr_code { get; set; } = string.Empty;
        public int estado { get; set; }
        public string usuario { get; set; } = string.Empty;
        public DateTime created_at { get; set; }

    }
}
