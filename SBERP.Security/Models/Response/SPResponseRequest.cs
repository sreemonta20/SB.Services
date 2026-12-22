namespace SBERP.Security.Models.Response
{
    public class SPResponseRequest
    {
        public string message { get; set; }
        /// <summary>MessageCode of the message (resx key); the C# side localizes from it.</summary>
        public string? messageCode { get; set; }
        public int rowcount { get; set; }
        public bool success { get; set; }
    }
}
