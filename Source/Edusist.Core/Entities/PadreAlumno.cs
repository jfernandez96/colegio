namespace Edusist.Core.Entities
{
    public class PadreAlumno
    {
        public int id { get; set; }
        public int padre_id { get; set; }
        public int alumno_id { get; set; }
        public string usuario { get; set; } = string.Empty;
    }
}
