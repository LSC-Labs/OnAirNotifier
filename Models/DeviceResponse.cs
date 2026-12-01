using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OnAirNotifier.Models
{
    /// <summary>
    /// OnAir Device Response Message
    /// </summary>
    public class DeviceResponse
    {
        public DeviceResponse(DeviceRequest.Command eCommand) {
            RequestCommand = eCommand;
        }


        public DeviceRequest.Command RequestCommand { get; set; } = DeviceRequest.Command.None;

        public enum ResponseCode
        {
            Unknown, Success, Failure, On, Off
        }

        public string NativeResult = "";
        public string ContentType  = "text/plain";
        public ResponseCode RC { get; set; } = ResponseCode.Unknown;

    }
}
