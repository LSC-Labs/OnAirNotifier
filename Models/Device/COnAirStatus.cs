using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnAirNotifier.Models.Device
{
    public class COnAirStatus
    {
        public class OnAirClients
        {
            public string client = string.Empty;
            public bool isCamOn = false;
            public bool isMicOn = false;
            public long lastUpd = 0;
        }
        public bool isMicOn = false;
        public bool isCamOn = false;
        public List<OnAirClients> Clients = new List<OnAirClients>();
    }
}
