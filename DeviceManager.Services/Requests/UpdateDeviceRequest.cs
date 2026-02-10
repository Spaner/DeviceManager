using DeviceManager.API.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeviceManager.Services.Requests
{
    public class UpdateDeviceRequest
    {
        public string? Name { get; set; }

        public string? Brand { get; set; }

        public DeviceState? State { get; set; }
    }
}
