using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnAirNotifier.Models
{
    /// <summary>
    /// Device Request Message
    /// </summary>
    public class DeviceRequest
    {
        public enum Command
        {
            None,
            GetStatus,
            SetMicrophoneOn,
            SetMicrophoneOff,
            SetCameraOn,
            SetCameraOff,
            ForceMediaOff
        }

        public enum MessageDeviceOper
        {
            None = 0,
            ON = 1,
            OFF = 2
        }

        public enum MessageDeviceType
        {
            AUDIO_ON,       // Audio (Mic) is on
            AUDIO_OFF,      // Audio (Mic) is off
            VIDEO_ON,       // Video (Cam) is on
            VIDEO_OFF,      // Video (cam) is off
            STATUS,         // Get the status of the light
            FORCE_ON,       // Force the light off
            FORCE_OFF       // Force the light on
        }

        public Command Oper { get; set; }  = Command.None;


        public string getRestCommandURL(Command eCommand)
        {
            Oper = eCommand;
            string strCommand = "";
            switch(eCommand)
            {
                case Command.GetStatus:         strCommand = "/status";     break;
                case Command.SetMicrophoneOn:   strCommand = "/audio/on";   break;
                case Command.SetMicrophoneOff:  strCommand = "/audio/off";  break;
                case Command.SetCameraOn:       strCommand = "/video/on";   break;
                case Command.SetCameraOff:      strCommand = "/video/off";  break;
                case Command.ForceMediaOff:     strCommand = "/media/off";  break;  // camera + microphone off (this client only)
            }
            return strCommand;
        }



        public MessageDeviceType Type { get; set; } = MessageDeviceType.STATUS;

        public string ClientName { get; set; } = Environment.MachineName;
    }
}
