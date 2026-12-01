using Newtonsoft.Json.Linq;
using OnAirNotifier.Data;
using OnAirNotifier.Models;
using PLibNet.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace OnAirNotifier.Controls
{
    /// <summary>
    /// Represents one "On Air" Device
    /// As there could be more than one, the Devices are own objects
    /// </summary>
    internal class COnAirDevice : IDisposable
    {
        public enum Device
        {
            None,
            Microphone,
            Camera,
            All
        }

        DeviceStatus Status { get; set; } = new DeviceStatus();

        private readonly HttpClient oWebClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        public COnAirDevice(string strAddress) {
            Address = strAddress;
        }

        /// <summary>
        /// Name or Address of the OnAir Light
        /// </summary>
        public string Address { get; private set; }

        public void setAddress(string strAddress)
        {
            Address = strAddress;
        }

        public void Dispose()
        {
            oWebClient.Dispose();
        }

        #region Operation on the remote OnAir Light
        public void switchOnOff(Device eDevice, bool bOn)
        {
            Appl.Log.logInfo("##> switchOnOff({0},{1})", eDevice, bOn);
            switch (eDevice)
            {
                case Device.All: if (!bOn) callService(DeviceRequest.Command.ForceMediaOff); break;

                case Device.Microphone:
                    if (bOn) callService(DeviceRequest.Command.SetMicrophoneOn);
                    else callService(DeviceRequest.Command.SetMicrophoneOff);
                    break;

                case Device.Camera:
                    if (bOn) callService(DeviceRequest.Command.SetCameraOn);
                    else callService(DeviceRequest.Command.SetCameraOff);
                    break;
            }
        }


        public void requestStatus()
        {
            callService(DeviceRequest.Command.GetStatus);
        }
        #endregion

        #region Call the OnAir Device via REST and publish the result
        private void serviceCallBack(DeviceResponse oResponse)
        {
            if (oResponse != null)
            {
                if (oResponse.RC == DeviceResponse.ResponseCode.Success)
                {
                    switch (oResponse.RequestCommand)
                    {
                        case DeviceRequest.Command.GetStatus: // Status Request was called...
                            if(oResponse.ContentType == "application/json" && oResponse.NativeResult.Length > 0)
                            {
                                try
                                {
                                    JObject oJsonStatus = JObject.Parse(oResponse.NativeResult);
                                    DeviceStatus? oStatus = oJsonStatus.Root.ToObject<DeviceStatus>();

                                    // DeviceStatus? oStatus = JsonSerializer.Deserialize<DeviceStatus>(oResponse.NativeResult);
                                    if (oStatus != null)
                                    {
                                        // Remember the new status...
                                        Status = oStatus;
                                        Appl.Log.logInfo(" - new status from device received... Cam({0}) - Mic({1})",Status.onair.isCamOn,Status.onair.isMicOn);
                                        Appl.MsgBus.fireEvent(this, AppMessages.STATUS_UPDATE, oStatus, 0);
                                    }
                                } catch(Exception ex)
                                {
                                    Appl.Log.logException(ex, "Parsing Status JSON Data : {0}", oResponse.NativeResult);
                                }
                            }
                            break;
                    }
                }
            }
        }
        private async void callService(DeviceRequest.Command eDeviceCommand)
        {
            DeviceRequest  oRequest = new DeviceRequest();
            DeviceResponse oResponse = new DeviceResponse(eDeviceCommand);

            string strUrl = Address + oRequest.getRestCommandURL(eDeviceCommand);
            try
            {
                Appl.Log.logInfo("Calling service : {0}", strUrl);
                using var response = await oWebClient.GetAsync(strUrl);
                oResponse.RC = response.StatusCode == System.Net.HttpStatusCode.OK ? DeviceResponse.ResponseCode.Success : DeviceResponse.ResponseCode.Failure;
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    oResponse.NativeResult = await response.Content.ReadAsStringAsync();
                    if (response.Content.Headers.ContentType != null &&
                        response.Content.Headers.ContentType.MediaType != null
                        )
                    {
                        oResponse.ContentType = response.Content.Headers.ContentType.MediaType;
                    }
                }
                serviceCallBack(oResponse);
            } catch(Exception ex)
            {
                Appl.Log.logException(ex, "Calling Service : {0}", strUrl);
            }
            // this.funcStatusCallBack(this, oStatusMessage);
        }
        #endregion

    }
}
