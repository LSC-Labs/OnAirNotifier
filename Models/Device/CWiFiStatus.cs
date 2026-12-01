using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnAirNotifier.Models.Device
{
    public class CWiFiStatus
    {
        public string hostname = String.Empty;
        public string startTime = string.Empty;
        public string onlineTime = string.Empty;
        public string ip = string.Empty;
        public string mac = string.Empty;
        public int rssi = 0;
    }
}
