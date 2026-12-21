namespace Infrastructure.Settings
{
    public class EmailSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string SenderMail {  get; set; } = string.Empty;
        public bool UseSsl {  get; set; }
    }
}
