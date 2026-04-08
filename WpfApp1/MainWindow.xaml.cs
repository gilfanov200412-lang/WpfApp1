using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1.Core.Models;
using WpfApp1.Core.Services;
using WpfApp1.Services;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>

   
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            
            var scanner = new NetworkScanner();
            var devices = await scanner.ScanLocalNetworkAsync();

            if (devices.Count == 0)
            {
                MessageBox.Show("Устройства не найдены");
                return;
            }

            var sb = new StringBuilder();
            foreach (NetworkDevice device in devices)
            {
                sb.AppendLine(device.ToString());
            }

            MessageBox.Show(sb.ToString(), "Активные устройства");



        }


    }

}