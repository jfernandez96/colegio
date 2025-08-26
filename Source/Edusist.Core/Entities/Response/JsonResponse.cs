namespace Edusist.Core.Entities.Response
{
    public class JsonResponse
    {
        public bool success { get; set; }
        public string message { get; set; } = "";
        public object data { get; set; }
    }
}
