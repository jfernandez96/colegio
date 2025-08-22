namespace Edusist.Core.Entities
{
    public class Notificacion
    {
        public int id { get; set; }
        public int asistencia_id { get; set; }
        public int padre_id { get; set; }
        public string mensaje { get; set; } = string.Empty;
        public string estado { get; set; } = string.Empty;
        public DateTime fecha_envio { get; set; }
        public string usuario { get; set; } = "default";
    }
}
