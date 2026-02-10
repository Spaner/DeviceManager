using DeviceManager.API.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeviceManager.Services.Requests
{
    public class FullUpdateDeviceRequest
    {
        public required string Name { get; set; }

        public required string Brand { get; set; }

        public required DeviceState State { get; set; }
    }
}
