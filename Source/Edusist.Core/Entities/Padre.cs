namespace Edusist.Core.Entities
{
    public class Padre
    {
        public int id { get; set; }
        public string nombre { get; set; } = string.Empty;
        public string apellido { get; set; } = string.Empty;
        public string dni { get; set; } = string.Empty;
        public string telefono { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public int estado { get; set; }
        public string usuario { get; set; } = string.Empty;
        public DateTime created_at { get; set; }
    }
}
