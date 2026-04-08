using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Core.Models;
using WpfApp1.Core.Services;
using WpfApp1.Services;

namespace WpfApp1.UI.ViewModels
{
    public class MainViewModel :BaseViewModel
    {
        private readonly NetworkScanner _scanner;
        private readonly PortScanner _portScanner;   
        private readonly SecurityAnalyzer _securityAnalyzer;
        

        public RelayCommand TestPortsCommand { get; }

        public ObservableCollection<NetworkDevice> Devices { get; }
        public RelayCommand ScanCommand { get; }

        private bool _isScanning;
        public bool IsScanning
        {
            get => _isScanning;
            set
            {
                _isScanning = value;
                OnPropertyChanged();
                ScanCommand.RaiseCanExecuteChanged();
            }
        }
        private async Task ScanAsync()
        {
            IsScanning = true;
            Devices.Clear();

            var devices = await _scanner.ScanLocalNetworkAsync();

            foreach (var device in devices)
            {
                
                device.OpenPorts = await _portScanner.ScanOpenPortsAsync(device.IpAddress.ToString(), 1, 200);

                device.SecurityWarnings = _securityAnalyzer.AnalyzePorts(device.OpenPorts);

                Devices.Add(device);
            }

            IsScanning = false;
        }
        private async Task TestPorts()
        {
            var ports = await _portScanner.ScanOpenPortsAsync("192.168.100.48", 1, 3000);

            var warnings = _securityAnalyzer.AnalyzePorts(ports);
            if (ports.Count == 0)
            {
                System.Windows.MessageBox.Show("Открытые порты не найдены");
                return;
            }
            else
            {
                string result = "Открытые порты:\n" + string.Join(", ", ports);

                result += "\n\nОпасные:\n" + string.Join("\n", warnings);
                System.Windows.MessageBox.Show(result);
            }

            
        }
        public MainViewModel()
        {
            _scanner = new NetworkScanner();
            _portScanner = new PortScanner();
            _securityAnalyzer = new SecurityAnalyzer();
            TestPortsCommand = new RelayCommand(async () => await TestPorts(), () => !IsScanning);
            Devices = new ObservableCollection<NetworkDevice>();

            ScanCommand = new RelayCommand(async () => await ScanAsync());
        }

        

    }
     

}
