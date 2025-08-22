namespace Edusist.Core.Entities
{
    public class Asistencia
    {
        public int id { get; set; }
        public int alumno_id { get; set; }
        public DateTime fecha { get; set; }
        public DateTime? hora_ingreso { get; set; }
        public DateTime? hora_salida { get; set; }
        public string tipo_evento { get; set; } = string.Empty;
        public string registrado_por { get; set; } = "default";
        public DateTime created_at { get; set; }
        public int estado { get; set; }

    }
}
