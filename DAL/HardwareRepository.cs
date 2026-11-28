using LibreHardwareMonitor.Hardware;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Net.NetworkInformation;
using System.Linq;

namespace DAL
{
    public class HardwareRepository
    {
        private readonly Computer _computer;

        public HardwareRepository()
        {
            _computer = new Computer
            {
                IsCpuEnabled = true,
                IsGpuEnabled = true,
                IsMemoryEnabled = true,
                IsNetworkEnabled = true
            };

            _computer.Open();
        }


        public float? GetCpuLoad()
        {
            foreach(var hardware in _computer.Hardware)
            {
                if(hardware.HardwareType == HardwareType.Cpu)
                {
                    hardware.Update();

                    foreach(var sensor in hardware.Sensors)
                    {
                        if(sensor.SensorType == SensorType.Load && sensor.Name == "CPU Total")
                        {
                            return sensor.Value;
                        }
                    }
                }
            }
            return null;
        }

        public float? GetGpuLoad()
        {
            foreach(var hardware in _computer.Hardware)
            {
                if(hardware.HardwareType == HardwareType.GpuNvidia || 
                    hardware.HardwareType == HardwareType.GpuAmd ||
                    hardware.HardwareType == HardwareType.GpuIntel)
                {
                    hardware.Update();

                    foreach(var sensor in hardware.Sensors)
                    {
                        if(sensor.SensorType == SensorType.Load && sensor.Name == "GPU Core")
                        {
                            return sensor.Value;
                        }
                    }
                }
            }
            return null;
        }

        public float? GetRamLoad()
        {
            foreach(var hardware in _computer.Hardware)
            {
                if(hardware.HardwareType == HardwareType.Memory)
                {
                    hardware.Update();

                    foreach(var sensor in hardware.Sensors)
                    {
                        if(sensor.SensorType == SensorType.Load && sensor.Name == "Memory")
                        {
                            return sensor.Value;
                        }
                    }
                }
            }
            return null;
        }

        public (float? Download, float? Upload) GetNetworkSpeed()
        {
            var activeNetworks = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up && n.GetIPProperties().GatewayAddresses.Count > 0)
                .Select(n => n.Name)
                .ToList();
            float? download = null;
            float? upload = null;

            foreach(var hardware in _computer.Hardware)
            {
                if(hardware.HardwareType == HardwareType.Network && activeNetworks.Contains(hardware.Name))
                {
                    hardware.Update();
                    
                    foreach (var sensor in hardware.Sensors)
                    {
                        //Debug.WriteLine($"{hardware.Name} | {sensor.Name}: {sensor.Value * 8 / 1_000_000:F2} Mbps");
                        if (sensor.SensorType == SensorType.Throughput)
                        {
                            if(sensor.Name == "Download Speed" && sensor.Value.HasValue)
                            {
                                download = (download ?? 0) + sensor.Value.Value;
                            }

                            if(sensor.Name == "Upload Speed" && sensor.Value.HasValue)
                            {
                                upload = (upload ?? 0) + sensor.Value.Value;
                            }
                        }
                    }
                }
            }
            return (download, upload);
        }
    }
}
