using OnAirNotifier.Models.Device;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnAirNotifier.Models
{
    public class DeviceStatus
    {
        public string prog_name = string.Empty;
        public string prog_version = string.Empty;
        public string uptime = string.Empty;
        public long starttime;
        public long now;

        public CAppStatus app = new CAppStatus();
        public COnAirStatus onair = new COnAirStatus();
        public CWiFiStatus wifi = new CWiFiStatus();
        public CBatteryStatus bat = new CBatteryStatus();
    }
}
