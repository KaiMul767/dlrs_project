using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Dlrs02ServiceLib
{
    public class smsclass
    {


        public async Task<string> GetAuthorizationTokenAsyn()
        {
            string tokenUrl = "https://idp.land.gov.bd/auth/realms/prod/protocol/openid-connect/token";

            var tokenRequestBody = new Dictionary<string, string>
        {
            { "client_id", "pritthi-land-sms" },
            { "client_secret", "UdeQo5ouC0YBMNoU5ZSlu8o6a9N8ccKR" },
            { "grant_type", "client_credentials" }
        };

            var tokenContent = new FormUrlEncodedContent(tokenRequestBody);

            try
            {
                using (var client = new HttpClient())
                {

                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpResponseMessage tokenResponse = await client.PostAsync(tokenUrl, tokenContent);
                    if (tokenResponse.IsSuccessStatusCode)
                    {
                        string tokenResponseBody = await tokenResponse.Content.ReadAsStringAsync();
                        var tokenData = JsonConvert.DeserializeObject<dynamic>(tokenResponseBody);
                        return tokenData.access_token;
                    }
                    else
                    {
                        throw new Exception($"Token request failed with status code: {tokenResponse.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception during token request: {ex.Message}");
            }
        }


        public async Task<string> sendsms(string link)
        {
            try
            {
                string token = await GetAuthorizationTokenAsyn();

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var smsData = new
                    {
                        op = "SMS",
                        chunk = "S",
                        smsclass = "GENERAL",
                        sms = $"আপনার খতিয়ান পেতে লিংক এ ক্লিক করুন {link}",  // ✅ Correct interpolation
                        mobile = "01923710977",
                        charset = "ASCII",
                        validity = "1440"
                    };

                    string apiUrl = "https://lsg-micro-api.land.gov.bd/api/lsg-sms-service-v2/lsg/sms/send-sms";
                    string json = JsonConvert.SerializeObject(smsData);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(apiUrl, content);
                    string responseBody = await response.Content.ReadAsStringAsync();
                    JObject jsonResponse = JObject.Parse(responseBody);
                    string resStatus = jsonResponse["status"]?.ToString();

                    return resStatus;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception during SMS sending: {ex.Message}");
            }
        }

    }
}
