using System.Text.Json;

namespace NetWatcher
{
    internal class Config
    {
        private static Config? _instance;
        private static readonly string _path = "config.json";
        public static Config Instance => _instance ??= Load();


        public string ModemIP { get; set; } = "192.168.15.1";
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int DataInterval { get; set; } = 5;
        public string LoginPage { get; set; } = "/login.asp";
        public string LoginEndpoint { get; set; } = "/cgi-bin/te_acceso_router.cgi";
        public string HostsEndpoint { get; set; } = "/cgi-bin/cbGetLanHostList.xml";
        public string WifiAssociationEndpoint { get; set; } = "/cgi-bin/cbListWifiAccPtAssociation.xml";


        private static Config Load()
        {
            if (!File.Exists(_path))
            {
                var defaults = new Config();
                defaults.Save();
                return defaults;
            }

            try
            {
                string json = File.ReadAllText(_path);
                return JsonSerializer.Deserialize<Config>(json) ?? new Config();
            }
            catch (JsonException)
            {
                var defaults = new Config();
                defaults.Save();
                return defaults;
            }
        }

        public void Save()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_path, JsonSerializer.Serialize(this, options));
        }

        public static void ResetUrls()
        {
            var defaults = new Config();
            Instance.LoginPage = defaults.LoginPage;
            Instance.LoginEndpoint = defaults.LoginEndpoint;
            Instance.HostsEndpoint = defaults.HostsEndpoint;
            Instance.WifiAssociationEndpoint = defaults.WifiAssociationEndpoint;
            Instance.Save();
        }
    }
}