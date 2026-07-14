using Gma.System.MouseKeyHook;
using InputSimulatorEx;
using InputSimulatorEx.Native;
using System.Text;
using System.Windows;
using System.Timers;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace HELPER_by_JAYSH
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Swaper _swaper;
        private AutoSemi _autoSemi;
        private AntiUI _antiUI;
        private Manager _manager;

        public MainWindow()
        {
            InitializeComponent();
            InitComponent();
        }

        private void InitComponent()
        {
            _swaper = new Swaper();
            _autoSemi = new AutoSemi();
            _antiUI = new AntiUI();
            _manager = new Manager();
        }

        private void SwaperSwitch_Click(object sender, RoutedEventArgs e)
        {
            if (SwaperSwitch.IsChecked == true)
            {
                SwaperSwitch.Content = "Вкл";
                SwaperIndicator.Fill = new SolidColorBrush(Color.FromRgb(0, 200, 0));
                _swaper.Active = true;
            }
            else
            {
                SwaperSwitch.Content = "Выкл";
                SwaperIndicator.Fill = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                _swaper.Active = false;
            }
        }


        private void Window_Closed(object sender, EventArgs e)
        {
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            _swaper.SWOff();
        }

        private void AutoSemiSwitch_Click(object sender, RoutedEventArgs e)
        {
            if (AutoSemiSwitch.IsChecked == true)
            {
                AutoSemiSwitch.Content = "Вкл";
                AutoSemiIndicator.Fill = new SolidColorBrush(Color.FromRgb(0, 200, 0));
                _autoSemi.Active = true;
            }
            else
            {
                AutoSemiSwitch.Content = "Выкл";
                AutoSemiIndicator.Fill = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                _autoSemi.Active = false;
            }
        }

        private void AntiUISwitch_Click(object sender, RoutedEventArgs e)
        {
            if (AntiUISwitch.IsChecked == true)
            {
                AntiUISwitch.Content = "Вкл";
                AntiUIIndicator.Fill = new SolidColorBrush(Color.FromRgb(0, 200, 0));
                _antiUI.Active = true;
            }
            else
            {
                AntiUISwitch.Content = "Выкл";
                AntiUIIndicator.Fill = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                _antiUI.Active = false;
            }
        }

        private void ManagerSwitch_Click(object sender, RoutedEventArgs e)
        {
            if (ManagerSwitch.IsChecked == true)
            {
                ManagerSwitch.Content = "Вкл";
                ManagerIndicator.Fill = new SolidColorBrush(Color.FromRgb(0, 200, 0));
                _manager.Active = true;
            }
            else
            {
                ManagerSwitch.Content = "Выкл";
                ManagerIndicator.Fill = new SolidColorBrush(Color.FromRgb(120, 120, 120));
                _manager.Active = false;
            }
        }
    }
}