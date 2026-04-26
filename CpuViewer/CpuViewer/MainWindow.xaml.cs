using CpuViewer.Models;
using CpuViewer.Services;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Threading;

namespace CpuViewer
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer();
        private PerformanceCounter? _cpuCounter;

        private const int MaxPoints = 60; 
        private readonly List<float> _usageHistory = new List<float>(MaxPoints);

        public MainWindow()
        {
            InitializeComponent();

            LoadCpuInfo();
            SetupCpuCounter();
            SetupTimer();
        }

        private void LoadCpuInfo()
        {
            DataContext = CpuInfoProvider.GetCpuInfo();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadCpuInfo();
        }


        private void SetupCpuCounter()
        {
            try
            {
                _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                _ = _cpuCounter.NextValue(); 
            }
            catch
            {
                _cpuCounter = null;
                UsageText.Text = "N/A";
            }
        }

        private void SetupTimer()
        {
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (_, __) => TickCpuUsage();
            _timer.Start();
        }

        private void TickCpuUsage()
        {
            float value = 0f;

            if (_cpuCounter != null)
            {
                try
                {
                    value = _cpuCounter.NextValue();
                    if (value < 0) value = 0;
                    if (value > 100) value = 100;
                }
                catch
                {
                    value = 0;
                    UsageText.Text = "N/A";
                }
            }
            else
            {

                return;
            }

            UsageText.Text = $"{value:0}%";

            if (_usageHistory.Count >= MaxPoints)
                _usageHistory.RemoveAt(0);

            _usageHistory.Add(value);


            if (DataContext is CpuInfo info)
                info.CpuUsagePercent = value;

            RedrawGraph();
        }

        private void GraphCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            RedrawGraph();
        }

        private void RedrawGraph()
        {
            if (GraphCanvas.ActualWidth <= 10 || GraphCanvas.ActualHeight <= 10) return;
            if (_usageHistory.Count == 0) return;

            double w = GraphCanvas.ActualWidth;
            double h = GraphCanvas.ActualHeight;


            var points = new System.Windows.Media.PointCollection();
            int n = _usageHistory.Count;

            for (int i = 0; i < n; i++)
            {
                double x = (n == 1) ? 0 : (i * (w / (MaxPoints - 1)));
                double y = h - (_usageHistory[i] / 100.0) * h; 
                points.Add(new System.Windows.Point(x, y));
            }

            UsageLine.Points = points;
        }


        private void ExportTxt_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not CpuInfo info)
            {
                MessageBox.Show("No CPU info loaded.", "Export", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var sfd = new SaveFileDialog
            {
                Title = "Export CPU info (TXT)",
                Filter = "Text file (*.txt)|*.txt",
                FileName = "cpu-info.txt"
            };

            if (sfd.ShowDialog() != true) return;

            File.WriteAllText(sfd.FileName, BuildTxt(info), Encoding.UTF8);
            MessageBox.Show("Exported successfully.", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExportJson_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not CpuInfo info)
            {
                MessageBox.Show("No CPU info loaded.", "Export", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var sfd = new SaveFileDialog
            {
                Title = "Export CPU info (JSON)",
                Filter = "JSON file (*.json)|*.json",
                FileName = "cpu-info.json"
            };

            if (sfd.ShowDialog() != true) return;

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(info, options);

            File.WriteAllText(sfd.FileName, json, Encoding.UTF8);
            MessageBox.Show("Exported successfully.", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private static string BuildTxt(CpuInfo info)
        {
            var sb = new StringBuilder();
            sb.AppendLine("CPU SYSTEM INFORMATION");
            sb.AppendLine(new string('-', 30));
            sb.AppendLine($"Name: {info.Name}");
            sb.AppendLine($"Manufacturer: {info.Manufacturer}");
            sb.AppendLine($"Architecture: {info.Architecture}");
            sb.AppendLine($"Socket: {info.Socket}");
            sb.AppendLine($"Processor ID: {info.ProcessorId}");
            sb.AppendLine($"Cores: {info.Cores}");
            sb.AppendLine($"Logical Processors: {info.LogicalProcessors}");
            sb.AppendLine($"Max Clock Speed (MHz): {info.MaxClockSpeedMHz}");
            sb.AppendLine($"L2 Cache (KB): {info.L2CacheKB}");
            sb.AppendLine($"L3 Cache (KB): {info.L3CacheKB}");
            sb.AppendLine($"CPU Usage (%): {info.CpuUsagePercent:0}");
            sb.AppendLine();
            sb.AppendLine($"Exported: {DateTime.Now}");
            return sb.ToString();
        }
    }
}
