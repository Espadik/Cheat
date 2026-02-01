using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace CheatApp
{
    public partial class MainWindow : Window
    {
        private string binPath;

        public MainWindow()
        {
            InitializeComponent();
            InitializePaths();
        }

        private string GetAppDirectory()
        {
            string exePath = Process.GetCurrentProcess().MainModule?.FileName;
            if (string.IsNullOrEmpty(exePath))
                exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            if (string.IsNullOrEmpty(exePath))
                exePath = AppContext.BaseDirectory;

            return Path.GetDirectoryName(exePath) ?? AppContext.BaseDirectory.TrimEnd('\\', '/');
        }

        private void InitializePaths()
        {
            string appDir = GetAppDirectory();
            binPath = Path.Combine(appDir, "bin");
        }

        private async void ShowToast(string message, int durationMs = 2200)
        {
            ToastText.Text = message;
            ToastBorder.Visibility = Visibility.Visible;

            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300));
            ToastBorder.BeginAnimation(UIElement.OpacityProperty, fadeIn);

            await Task.Delay(durationMs);

            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(400));
            fadeOut.Completed += (s, e) => ToastBorder.Visibility = Visibility.Collapsed;
            ToastBorder.BeginAnimation(UIElement.OpacityProperty, fadeOut);
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        private void CloseWindowButton_Click(object sender, RoutedEventArgs e) => Close();

        private void CopyIp_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Clipboard.SetText("37.230.162.206:5555");
                ShowToast("IP скопирован");
            }
            catch
            {
                ShowToast("Не удалось скопировать IP", 3000);
            }
        }

        private void VkGroup_Click(object sender, RoutedEventArgs e) => OpenUrl("https://vk.com/deti2000_x_css34");

        private void VkChat_Click(object sender, RoutedEventArgs e) => OpenUrl("https://vk.me/join/AJQ1d868UhEyuR28xWp6/ODX");

        private void VkOwner_Click(object sender, RoutedEventArgs e) => OpenUrl("https://vk.com/oleg_keeskin76rus");

        private void ClientMod_Click(object sender, RoutedEventArgs e) => OpenUrl("https://clientmod.ru/");

        private void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch
            {
                ShowToast("Не удалось открыть ссылку", 3000);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!Directory.Exists(binPath))
            {
                ShowToast($"Папка bin не найдена\nСоздайте её:\n{binPath}", 4000);
                return;
            }

            if (sender is not Button button) return;

            string exeName = GetExeName(button.Name);
            if (string.IsNullOrEmpty(exeName))
            {
                ShowToast("Неизвестная кнопка", 3000);
                return;
            }

            string fullPath = Path.Combine(binPath, exeName);

            if (!File.Exists(fullPath))
            {
                ShowToast($"{exeName} не найден\nПоложите его в:\n{fullPath}", 4000);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = fullPath,
                    UseShellExecute = true,
                    WorkingDirectory = binPath
                });
                ShowToast($"{exeName} запущена");
            }
            catch (Exception ex)
            {
                ShowToast($"Ошибка запуска {exeName}\n{ex.Message}", 4500);
            }
        }

        private string GetExeName(string buttonName) => buttonName switch
        {
            "btnEverything" => "Everything.exe",
            "btnHxD" => "HxD.exe",
            "btnLastActivityView" => "LastActivityView.exe",
            "btnPEView" => "peview.exe",
            "btnProcessHacker" => "ProcessHacker.exe",
            "btnShellbagAnalyzer" => "shellbag_analyzer_cleaner.exe",
            "btnUSBDevice" => "USBDeview.exe",
            "btnUserAssistView" => "UserAssistView.exe",
            _ => null
        };

        private void Mark46_Click(object sender, RoutedEventArgs e)
        {
            if (!Directory.Exists(binPath))
            {
                ShowToast($"Папка bin не найдена\nСоздайте её:\n{binPath}", 4000);
                return;
            }

            string exePath = Path.Combine(binPath, "MARK_46__GameScanner.exe");

            if (!File.Exists(exePath))
            {
                ShowToast("MARK_46__GameScanner.exe не найден в папке bin", 4000);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = exePath,
                    UseShellExecute = true,
                    WorkingDirectory = binPath
                });
                ShowToast("MARK46 запущен");
            }
            catch (Exception ex)
            {
                ShowToast($"Ошибка запуска MARK46\n{ex.Message}", 4500);
            }
        }
    }
}