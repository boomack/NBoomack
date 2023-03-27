namespace Boomack.Client.Model
{
    public class ExportRequest
    {
        public static readonly ExportRequest Default = new ExportRequest();

        public string Theme { get; set; }

        public string Path { get; set; }

        public string Name { get; set; }
    }
}
