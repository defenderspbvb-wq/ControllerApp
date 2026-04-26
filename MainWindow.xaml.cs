using System.Diagnostics;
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

namespace ControllerApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Переменная для хранения ссылки на процесс
        private Process _targetProcess;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void StartBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Для понимания где программа ищет файл
                // MessageBox.Show(System.IO.Directory.GetCurrentDirectory());
                _targetProcess = Process.Start("TargetApp.exe");
                MessageBox.Show("Процесс запущен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void StopBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_targetProcess != null && !_targetProcess.HasExited)
            {
                _targetProcess.Kill();
                MessageBox.Show("Процесс убит!");
            }
            else
            {
                MessageBox.Show("Процесс не запущен или уже закрыт.");
            }
        }
    }
}