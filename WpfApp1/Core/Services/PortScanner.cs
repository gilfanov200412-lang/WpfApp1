using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace WpfApp1.Core.Services
{
    public class PortScanner
    {
        private const int TIMEOUT = 200;
        private const int MAX_THREADS = 100;

        public async Task<List<int>> ScanOpenPortsAsync(string ip, int startPort = 1, int endPort = 1024)
        {
            var openPorts = new List<int>();
            var tasks = new List<Task>();
            var semaphore = new SemaphoreSlim(MAX_THREADS);

            for (int port = startPort; port <= endPort; port++)
            {
                await semaphore.WaitAsync();

                int currentPort = port;

                tasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        if (await IsPortOpen(ip, currentPort))
                        {
                            lock (openPorts)
                            {
                                openPorts.Add(currentPort);
                            }
                        }
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                }));
            }

            await Task.WhenAll(tasks);
            return openPorts;
        }

        private async Task<bool> IsPortOpen(string ip, int port)
        {
            try
            {
                using var client = new TcpClient();
                var task = client.ConnectAsync(ip, port);

                var result = await Task.WhenAny(task, Task.Delay(TIMEOUT));

                return result == task && client.Connected;
            }
            catch
            {
                return false;
            }
        }
    }
}
