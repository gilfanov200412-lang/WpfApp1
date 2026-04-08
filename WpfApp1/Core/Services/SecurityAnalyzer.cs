using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Core.Services
{
    public class SecurityAnalyzer
    {
        private readonly Dictionary<int, string> _dangerousPorts = new()
        {
            { 21, "FTP (передача без шифрования)" },
            { 22, "SSH (удалённый доступ)" },
            { 23, "Telnet (небезопасный доступ)" },
            { 25, "SMTP" },
            { 53, "DNS" },
            { 80, "HTTP (без HTTPS)" },
            { 110, "POP3" },
            { 139, "NetBIOS" },
            { 143, "IMAP" },
            { 443, "HTTPS" },
            { 445, "SMB (возможны уязвимости)" },
            { 3389, "RDP (удалённый доступ)" }
        };

        public List<string> AnalyzePorts(List<int> openPorts)
        {
            return openPorts
                .Where(p => _dangerousPorts.ContainsKey(p))
                .Select(p => $"{p} - {_dangerousPorts[p]}")
                .ToList();
        }
    }
}
