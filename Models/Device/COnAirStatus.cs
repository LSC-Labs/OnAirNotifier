using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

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

        /// <summary>
        /// Clients registered on the light, key = client address (IP).
        /// The firmware sends an object keyed by IP ({"192.168.1.2":{...}}),
        /// a list of clients ([{"client":"...",...}]) is accepted as well.
        /// </summary>
        [JsonConverter(typeof(ClientsConverter))]
        public Dictionary<string, OnAirClients> Clients = new Dictionary<string, OnAirClients>();

        private class ClientsConverter : JsonConverter<Dictionary<string, OnAirClients>>
        {
            public override Dictionary<string, OnAirClients> ReadJson(JsonReader reader, Type objectType, Dictionary<string, OnAirClients>? existingValue, bool hasExistingValue, JsonSerializer serializer)
            {
                var oResult = new Dictionary<string, OnAirClients>();
                JToken oToken = JToken.Load(reader);
                if (oToken is JObject oObject)
                {
                    foreach (var oProperty in oObject.Properties())
                    {
                        var oClient = oProperty.Value.ToObject<OnAirClients>(serializer) ?? new OnAirClients();
                        if (string.IsNullOrEmpty(oClient.client)) oClient.client = oProperty.Name;
                        oResult[oProperty.Name] = oClient;
                    }
                }
                else if (oToken is JArray oArray)
                {
                    foreach (var oItem in oArray)
                    {
                        var oClient = oItem.ToObject<OnAirClients>(serializer);
                        if (oClient != null) oResult[oClient.client] = oClient;
                    }
                }
                return oResult;
            }

            public override void WriteJson(JsonWriter writer, Dictionary<string, OnAirClients>? value, JsonSerializer serializer)
            {
                serializer.Serialize(writer, value);
            }
        }
    }
}
