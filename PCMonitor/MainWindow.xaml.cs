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
using PCMonitor.ViewModels;
using PCMonitor.Views;
using PCMonitor.ViewModels;
using System.Windows.Controls;

namespace PCMonitor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainViewModel();

            NavigateTo(new OverViewPage());
        }
    
        private void NavigateTo(Page page)
        {
            page.DataContext = DataContext;
            MainFrame.Navigate(page);
        }

        private void Overview_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(new OverViewPage());
        }

        private void Cpu_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(new CpuPage());
        }

        private void Gpu_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(new GpuPage());
        }

        private void Ram_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(new RamPage());
        }

        private void Network_Click(object sender, RoutedEventArgs e)
        {
            NavigateTo(new NetworkPage());
        }
    }
}