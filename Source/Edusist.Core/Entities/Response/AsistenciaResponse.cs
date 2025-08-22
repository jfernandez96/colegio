namespace Edusist.Core.Entities.Response
{
    public class AsistenciaResponse
    {
        public Boolean success { get; set; }
        public string message { get; set; } = "";
        public data data { get; set; } = new();

    }

    public class data
    {
        public string qr { get; set; } = "";
        public DateTime dateHour { get; set; }
        public string action { get; set; } = "";

    }
}
