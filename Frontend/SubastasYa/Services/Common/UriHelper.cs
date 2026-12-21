namespace SubastasYa.Services.Common
{
    public class UriHelper
    {
        private readonly string _uri;  
        public UriHelper(IConfiguration _config)
        {
            _uri= _config["ApiUrlPublic"]!;
        }
        public string UriService(string urlRelative) => $"{_uri}{urlRelative}";

    }
}
