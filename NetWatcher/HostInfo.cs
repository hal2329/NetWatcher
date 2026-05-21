namespace NetWatcher.Core
{
    public class HostInfo
    {
        public string Hostname { get; set; } = string.Empty;
        public string Ip { get; set; } = string.Empty;
        public string Mac { get; set; } = string.Empty;
        public string InterfaceType { get; set; } = string.Empty;
        public int Rssi { get; set; }
        public string Banda { get; set; } = string.Empty;
        public double DistanciaEstimada { get; set; }

    }
}