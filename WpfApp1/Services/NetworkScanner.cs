using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Core.Models;

namespace WpfApp1.Services
{
    public class NetworkScanner
    {

        public async Task<List<NetworkDevice>> ScanLocalNetworkAsync()
        {
            var devices = new List<NetworkDevice>();

            var localIp = GetLocalIPv4();
            if (localIp == null)
                return devices;

            var subnet = GetSubnet(localIp);
            var tasks = new List<Task>();
            var semaphore = new SemaphoreSlim(50);

            for (int i = 1; i < 255; i++)
            {
                await semaphore.WaitAsync();
                var ip = IPAddress.Parse($"{subnet}.{i}");

                tasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        using var ping = new Ping();
                        var reply = await ping.SendPingAsync(ip, 500);

                        if (reply.Status == IPStatus.Success)
                        {
                            lock (devices)
                            {
                                devices.Add(new NetworkDevice
                                {
                                    IpAddress = ip,
                                    Status = DeviceStatus.Online
                                });
                            }
                        }
                    }
                    catch { }
                    finally
                    {
                        semaphore.Release();
                    }
                }));
            }

            await Task.WhenAll(tasks);
            return devices;
        }

        private IPAddress? GetLocalIPv4()
        {
            return Dns.GetHostAddresses(Dns.GetHostName())
                .FirstOrDefault(ip =>
                    ip.AddressFamily == AddressFamily.InterNetwork &&
                    !IPAddress.IsLoopback(ip));
        }

        private string GetSubnet(IPAddress ip)
        {
            var parts = ip.ToString().Split('.');
            return $"{parts[0]}.{parts[1]}.{parts[2]}";
        }
    }
}
