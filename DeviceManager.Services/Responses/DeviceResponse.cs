using System;
using System.Collections.Generic;
using System.Text;

namespace DeviceManager.Services.Responses
{
    public class DeviceResponse<T> where T : class
    {
        public T Data { get; set;  }
    }
}
