using System;
using System.Collections.Generic;
using System.Text;
using DAL;

namespace BL
{
    public class HardwareService
    {
        private readonly HardwareRepository _hardwareRepository;

        public HardwareService()
        {
            _hardwareRepository = new HardwareRepository();
        }

        public float? GetCpuLoad()
        {
            return _hardwareRepository.GetCpuLoad();
        }

        public float? GetGpuLoad()
        {
            return _hardwareRepository.GetGpuLoad();//Er
        }

        public float? GetRamLoad()
        {
            return _hardwareRepository.GetRamLoad();
        }

        public (float? Download, float? Upload) GetNetworkSpeed()
        {
            var speed = _hardwareRepository.GetNetworkSpeed();

            return (speed.Download * 8 / 1_000_000, speed.Upload * 8 / 1_000_000);
        }
    }
}
