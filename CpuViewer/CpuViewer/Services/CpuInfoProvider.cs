using System;
using System.Management;
using CpuViewer.Models;

namespace CpuViewer.Services
{
    public static class CpuInfoProvider
    {
        public static CpuInfo GetCpuInfo()
        {
            var info = new CpuInfo();

            try
            {
                using var searcher = new ManagementObjectSearcher(
                    "SELECT Name, Manufacturer, ProcessorId, SocketDesignation, NumberOfCores, NumberOfLogicalProcessors, MaxClockSpeed, Architecture, L2CacheSize, L3CacheSize FROM Win32_Processor"
                );

                foreach (ManagementObject mo in searcher.Get())
                {
                    info.Name = mo["Name"]?.ToString() ?? "N/A";
                    info.Manufacturer = mo["Manufacturer"]?.ToString() ?? "N/A";
                    info.ProcessorId = mo["ProcessorId"]?.ToString() ?? "N/A";
                    info.Socket = mo["SocketDesignation"]?.ToString() ?? "N/A";

                    info.Cores = Convert.ToInt32(mo["NumberOfCores"] ?? 0);
                    info.LogicalProcessors = Convert.ToInt32(mo["NumberOfLogicalProcessors"] ?? 0);
                    info.MaxClockSpeedMHz = (uint)(mo["MaxClockSpeed"] ?? 0);

                    info.Architecture = MapArchitecture(mo["Architecture"]);
                    info.L2CacheKB = (uint)(mo["L2CacheSize"] ?? 0);
                    info.L3CacheKB = (uint)(mo["L3CacheSize"] ?? 0);

                    break; 
                }
            }
            catch
            {

            }

            return info;
        }

        private static string MapArchitecture(object? archObj)
        {
            if (archObj == null) return "N/A";
            var arch = Convert.ToUInt16(archObj);

            return arch switch
            {
                0 => "x86",
                5 => "ARM",
                6 => "IA64",
                9 => "x64",
                12 => "ARM64",
                _ => $"Unknown ({arch})"
            };
        }
    }
}
