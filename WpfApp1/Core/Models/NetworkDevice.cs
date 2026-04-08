using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Core.Models
{
    public class NetworkDevice
    {
        public IPAddress IpAddress { get; set; } = IPAddress.None;

        public DeviceStatus Status { get; set; } = DeviceStatus.Unknown;
        public List<int> OpenPorts { get; set; } = new();
        public List<string> SecurityWarnings { get; set; } = new();

        public override string ToString()
        {
            return $"{IpAddress} - {Status}";
        }
    }
}
