using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace NetWatcher.Core
{
    public class ModemAPIClient
    {
        private string BASE_URL => $"http://{Config.Instance.ModemIP}";
        private string LOGIN_PAGE_PATH => Config.Instance.LoginPage;
        private string LOGIN_ENDPOINT => Config.Instance.LoginEndpoint;
        private string HOSTS_ENDPOINT => Config.Instance.HostsEndpoint;
        private string WIFI_ASSOCIATION_ENDPOINT => Config.Instance.WifiAssociationEndpoint;

        private string _username => Config.Instance.Username;
        private string _password => Config.Instance.Password;


        private const string USER_AGENT = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/141.0.0.0 Safari/537.36";

        private readonly HttpClient _client;

        private readonly CookieContainer _cookieContainer = new CookieContainer();

        private static readonly string[] SessionKeys = { "SessionID", "LoginRole", "_httpdSessionId_" };

        public bool IsAuthenticated => _cookieContainer
            .GetCookies(new Uri(BASE_URL))
            .Cast<Cookie>()
            .Any(c => SessionKeys.Contains(c.Name));


        public ModemAPIClient()
        {
            var handler = new HttpClientHandler
            {
                CookieContainer = _cookieContainer,
                UseCookies = true,
                AllowAutoRedirect = true
            };

            _client = new HttpClient(handler)
            {
                BaseAddress = new Uri(BASE_URL)
            };
            _client.DefaultRequestHeaders.Add("User-Agent", USER_AGENT);
        }

        // Criptografa a credencial usando a lógica XOR 0x1F do modem.
        private string EncryptCredential(string credential)
        {
            var sb = new StringBuilder();
            foreach (char c in credential)
            {
                sb.Append((char)(c ^ 0x1f));
            }
            return sb.ToString();
        }

        // Extrai campos ocultos (CSRF) do HTML de login.
        private Dictionary<string, string> ExtractHiddenInputs(string html)
        {
            var inputs = new Dictionary<string, string>();

            var regex = new Regex("<input\\s+type=['\"]hidden['\"]\\s+name=['\"]([^'\"]+)['\"]\\s+value=['\"]([^'\"]*)['\"]\\s*\\/*>", RegexOptions.IgnoreCase);

            var matches = regex.Matches(html);
            foreach (Match match in matches)
            {
                inputs[match.Groups[1].Value] = match.Groups[2].Value;
            }
            return inputs;
        }

        private async Task<Dictionary<string, (int rssi, string banda)>> FetchWifiStatsAsync(string wifiId)
        {
            var stats = new Dictionary<string, (int rssi, string banda)>();
            var bandaNome = wifiId == "1" ? "5GHz" : "2.4GHz";

            var content = new FormUrlEncodedContent(new[] { new KeyValuePair<string, string>("dpm_cfg_wifi_id", wifiId) });
            var response = await _client.PostAsync(WIFI_ASSOCIATION_ENDPOINT, content);

            if (response.IsSuccessStatusCode)
            {
                var xDoc = XDocument.Parse(await response.Content.ReadAsStringAsync());
                foreach (var disp in xDoc.Descendants("rtm_cfg_wifi_association"))
                {
                    string mac = disp.Element("mac_addr")?.Value?.ToUpper();
                    if (int.TryParse(disp.Element("rssi")?.Value, out int rssi) && !string.IsNullOrEmpty(mac))
                    {
                        stats[mac] = (rssi, bandaNome);
                    }
                }
            }
            return stats;
        }

        private double CalcularDistancia(int rssi, string banda)
        {
            if (rssi == 0) return 0;

            // Potência de referência (P0): RSSI medido a 1 metro de distância real.
            // Valor calibrado: -41 dBm.
            double p0 = -41.0;

            // Fator de perda de percurso (n): quanto o sinal se degrada com a distância.
            // 5GHz perde mais rapidamente (n=3.8), 2.4GHz penetra melhor paredes (n=3.2).
            double n = (banda == "5GHz") ? 3.8 : 3.2;

            // Fórmula: d = 10 ^ ((P0 - RSSI) / (10 * n))
            return Math.Pow(10, (p0 - rssi) / (10 * n));
        }
        
        // Realiza o login de 3 etapas no modem e estabelece a sessão.
        public async Task<bool> PerformLoginAsync()
        {
            // Limpa cookies antigos antes de um novo login (caso o token tenha expirado)
            _cookieContainer.GetCookies(new Uri(BASE_URL)).Clear();

            // --- ETAPA 1: GET para obter cookies iniciais e campos CSRF ---
            var getResponse = await _client.GetAsync(LOGIN_PAGE_PATH);

            if (!getResponse.IsSuccessStatusCode)
                throw new HttpRequestException($"Falha no GET para {LOGIN_PAGE_PATH}: Status {(int)getResponse.StatusCode}");

            var html = await getResponse.Content.ReadAsStringAsync();
            var hiddenInputs = ExtractHiddenInputs(html);

            // --- ETAPA 2: POST de Credenciais Criptografadas ---
            var postData = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("loginUsername", EncryptCredential(_username)),
                new KeyValuePair<string, string>("loginPassword", EncryptCredential(_password))
            };
            foreach (var input in hiddenInputs)
            {
                postData.Add(input);
            }

            var postContent = new FormUrlEncodedContent(postData);
            _client.DefaultRequestHeaders.Referrer = new Uri($"{BASE_URL}{LOGIN_PAGE_PATH}");

            var postResponse = await _client.PostAsync(LOGIN_ENDPOINT, postContent);

            // Se o POST for bem-sucedido, o modem geralmente responde com um 302 (Found)
            // ou um 200 (OK) contendo JavaScript de redirecionamento.
            if (postResponse.StatusCode != HttpStatusCode.Found && postResponse.IsSuccessStatusCode == false)
            {
                // Pode ser um erro 401/403 ou qualquer outro problema
                throw new HttpRequestException($"Falha no POST de login: Status {(int)postResponse.StatusCode}");
            }

            // --- ETAPA 3: GET do Redirecionamento para capturar cookies de sessão (index.asp) ---
            var redirectPath = postResponse.Headers.Location?.OriginalString ?? "/index.asp";
            var redirectResponse = await _client.GetAsync(redirectPath);

            if (redirectResponse.IsSuccessStatusCode)
            {
                return IsAuthenticated;
            }

            return false;
        }

        // Busca a lista de dispositivos conectados (Hosts) via requisição XML.
        public async Task<List<HostInfo>> FetchDeviceListAsync()
        {
            if (!IsAuthenticated)
            {
                throw new InvalidOperationException("Não autenticado. Por favor, faça login antes de buscar a lista de dispositivos.");
            }

            var hostsTask = _client.PostAsync(HOSTS_ENDPOINT, new StringContent(""));
            var task5G = FetchWifiStatsAsync("1");
            var task24G = FetchWifiStatsAsync("0");

            await Task.WhenAll(hostsTask, task5G, task24G);

            var wifiStats = new Dictionary<string, (int rssi, string banda)>();

            foreach (var item in task5G.Result)
                wifiStats[item.Key] = item.Value;

            foreach (var item in task24G.Result)
                if (!wifiStats.ContainsKey(item.Key))
                    wifiStats[item.Key] = item.Value;

            var response = hostsTask.Result;
            if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden)
            {
                throw new Exception("Token de sessão expirado. Necessário novo login.");
            }
            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Falha ao buscar hosts: Status {(int)response.StatusCode}");
            }

            var xmlText = await response.Content.ReadAsStringAsync();
            var hosts = new List<HostInfo>();

            try
            {
                var xDoc = XDocument.Parse(xmlText);
                foreach (var element in xDoc.Descendants("rtm_cfg_host"))
                {
                    var mac = element.Element("mac_addr")?.Value?.ToUpper() ?? "N/A";
                    var host = new HostInfo
                    {
                        Hostname = element.Element("hostname")?.Value ?? element.Element("ipv4_addr")?.Value ?? "N/A",
                        Ip = element.Element("ipv4_addr")?.Value ?? "N/A",
                        Mac = mac,
                        InterfaceType = element.Element("intf_type")?.Value
                    };

                    if (wifiStats.TryGetValue(mac, out var stats))
                    {
                        host.Rssi = stats.rssi;
                        host.Banda = stats.banda;
                        host.DistanciaEstimada = CalcularDistancia(stats.rssi, stats.banda);
                    }

                    hosts.Add(host);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Falha ao processar a resposta XML: {ex.Message}");
            }

            return hosts;
        }
    }
}