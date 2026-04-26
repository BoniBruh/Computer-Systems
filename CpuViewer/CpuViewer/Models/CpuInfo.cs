namespace CpuViewer.Models
{
    public class CpuInfo
    {
        public string Name { get; set; } = "N/A";
        public string Manufacturer { get; set; } = "N/A";
        public string ProcessorId { get; set; } = "N/A";
        public string Socket { get; set; } = "N/A";

        public int Cores { get; set; }
        public int LogicalProcessors { get; set; }
        public uint MaxClockSpeedMHz { get; set; }

        public string Architecture { get; set; } = "N/A";
        public uint L2CacheKB { get; set; }
        public uint L3CacheKB { get; set; }

        public float CpuUsagePercent { get; set; }

    }
}
