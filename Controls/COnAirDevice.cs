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

        /// <summary>
        /// Requests are sent one after the other, so switch commands
        /// cannot overtake each other and leave the light in a wrong state.
        /// </summary>
        private readonly SemaphoreSlim m_oRequestLock = new SemaphoreSlim(1, 1);
        private volatile bool m_bDisposed;

        public COnAirDevice(string strAddress) {
            Address = normalizeAddress(strAddress);
        }

        /// <summary>
        /// Name or Address of the OnAir Light
        /// </summary>
        public string Address { get; private set; }

        public void setAddress(string strAddress)
        {
            Address = normalizeAddress(strAddress);
        }

        /// <summary>
        /// Adds a missing "http://" and removes trailing slashes,
        /// as the REST commands are appended with a leading "/".
        /// </summary>
        private static string normalizeAddress(string strAddress)
        {
            string strResult = (strAddress ?? "").Trim();
            if (strResult.Length > 0 && !strResult.Contains("://"))
            {
                strResult = "http://" + strResult;
            }
            return strResult.TrimEnd('/');
        }

        public void Dispose()
        {
            m_bDisposed = true;
            oWebClient.Dispose();
        }

        /// <summary>
        /// Deregister this client from the OnAir light (on exit):
        /// "/media/off" switches camera and microphone off for this client only (identified by its IP),
        /// other clients are not affected. The firmware has no explicit "remove client" call.
        /// Sent synchronously with a short timeout, as the application is about to terminate.
        /// No further requests are sent afterwards.
        /// </summary>
        public void deregister()
        {
            if (m_bDisposed) return;
            m_bDisposed = true;

            string strUrl = Address + new DeviceRequest().getRestCommandURL(DeviceRequest.Command.ForceMediaOff);
            try
            {
                Appl.Log.logInfo("Deregister from OnAir light : {0}", strUrl);
                using var oTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(3));
                using var oRequest = new HttpRequestMessage(HttpMethod.Get, strUrl);
                using var oResponse = oWebClient.Send(oRequest, oTimeout.Token);
                Appl.Log.logInfo(" - deregister result : {0}", oResponse.StatusCode);
            }
            catch (Exception ex)
            {
                Appl.Log.logException(ex, "Deregister from OnAir light : {0}", strUrl);
            }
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
            if (m_bDisposed) return;

            DeviceRequest  oRequest = new DeviceRequest();
            DeviceResponse oResponse = new DeviceResponse(eDeviceCommand);

            string strUrl = Address + oRequest.getRestCommandURL(eDeviceCommand);

            // Status requests are only informational: skip them while another request is running,
            // so they cannot pile up when the light is unreachable. Switch commands are queued.
            if (eDeviceCommand == DeviceRequest.Command.GetStatus)
            {
                if (!m_oRequestLock.Wait(0)) return;
            }
            else
            {
                await m_oRequestLock.WaitAsync();
            }

            try
            {
                if (m_bDisposed) return;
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
                if (!m_bDisposed) Appl.Log.logException(ex, "Calling Service : {0}", strUrl);
            }
            finally
            {
                m_oRequestLock.Release();
            }
            // this.funcStatusCallBack(this, oStatusMessage);
        }
        #endregion

    }
}
