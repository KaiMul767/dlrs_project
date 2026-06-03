using Dlrs00EntityLib;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Dlrs81HandoverApp
{
    public class HoKhatianUpdate
    {

        public HoKhatianUpdate()
        {

        }

        //private static readonly HttpClient client = new HttpClient();
   
        public async Task<string> GetAuthorizationTokenAsync()
        {
             //string tokenUrl = "http://103.159.73.219:8033/DlrsAPI2025WEB/api/HandOverlogin"; //taskdesk11
                string tokenUrl = "https://settlement.gov.bd/DlrsAPI2025WEB/api/HandOverlogin"; //live settlement
            //string tokenUrl = "http://localhost:5092/api/HandOverlogin"; //local api test
            var tokenRequestBody = new
            {
                username = "softbd01",
                password = "12345678",
                grantType = "app_token",
                clientId = "100",
                clientSecret = "hxgfuhgsjhsdgjsdgujyhsgjufsdfs",
                id = "softbd01",
                key = "Soft#@!soft",
                service = "softbd01"
            };

            string tokenRequestJson = JsonConvert.SerializeObject(tokenRequestBody);
            HttpContent tokenContent = new StringContent(tokenRequestJson, Encoding.UTF8, "application/json");

            try
            {
                using (var client = new HttpClient())
                {
                    HttpResponseMessage tokenResponse = await client.PostAsync(tokenUrl, tokenContent);
                    if (tokenResponse.IsSuccessStatusCode)
                    {
                        string tokenResponseBody = await tokenResponse.Content.ReadAsStringAsync();
                        var tokenData = JsonConvert.DeserializeObject<dynamic>(tokenResponseBody);
                        return tokenData.token; // Adjusted to match the property name in the response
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

        public async Task<KhatianUpdateResponse> UpdateKhatianInfo(string JsonDs1a, string geocode, string divcode, string discode, string upzilacode)
        {
            var lstHoKhtInf00 = CustomFunctions.JsonStringToList<RptClasses.HoKhatInfo00>(JsonDs1a, "Table");
            var lstHoKhtInf01 = CustomFunctions.JsonStringToList<RptClasses.HoKhatInfo01>(JsonDs1a, "Table1");
            var lstHoKhtInf02 = CustomFunctions.JsonStringToList<RptClasses.HoKhatInfo02>(JsonDs1a, "Table2");

            var lista = await srvmap.GetNewSurveylist(comcod1: lstHoKhtInf00[0].comcod, rsnum1: lstHoKhtInf00[0].rsnum);
            if (lista.Count == 0)
            {
                return new KhatianUpdateResponse { ResponseBody = "Not found" };
            }

            string pubrsnum1 = lista[0].pubrsnum;
            string pubrsnam1 = lista[0].pubrsnam;

            var stonj = new Khatinf00Data();
            foreach (var item in lstHoKhtInf00)
            {
                stonj.ZONEID = item.comcod;
                stonj.SURVYID = pubrsnum1;
                stonj.UNITCOD = item.unitcod;
                stonj.GEOCODE = geocode;
                stonj.DIVCODE = divcode;
                stonj.DISTCODE = discode;
                stonj.UPZILACODE = upzilacode;
                stonj.KHTNUM = item.khtnum;
                stonj.PKHTNUM = item.pkhtnum;
                stonj.SURVYNAM = pubrsnam1;
                stonj.DIVNAM = item.divname;
                stonj.DISTNAM = item.distname;
                stonj.UPZILANAM = item.upazilan;
                stonj.MOUZANAM = item.mouzanam;
                stonj.SHETNUM = item.shetnum;
                stonj.LTCODE = item.ltcode;
                stonj.LTNAME = item.ltname;
                stonj.OWNTYPE = item.ptitle;
                stonj.APIUNIQKEY = "";
                stonj.ROWTIME = "";
            }

            var lst01 = lstHoKhtInf01.Select(item => new Khatinf01Data
            {
                ZONEID = item.comcod,
                SURVYID = pubrsnum1,
                UNITCOD = item.unitcod,
                KHTNUM = item.khtnum,
                PLTNUM = item.pltnum,
                SLNUM = item.slnum.ToString(),
                LUCODE = item.lucode,
                KRIUSE = item.kriuse,
                NKRIUSE = item.nkriuse,
                LUNAME = item.luname,
                TPLTAREA = item.tpltarea.ToString(),
                KHTSHARE = item.khtshare.ToString(),
                KPLTAREA = item.kpltarea.ToString(),
                KPLTRMRK = item.kpltrmrk,
                SPLTNUM = item.spltnum.ToString()
            }).ToList();

            var lst02 = lstHoKhtInf02.Select(item => new Khatinf02Data
            {
                ZONEID = item.comcod,
                SURVYID = pubrsnum1,
                UNITCOD = item.unitcod,
                KHTNUM = item.khtnum,
                OWNRGRP = item.ownrgrp.ToString(),
                OWNRNUM = item.ownrnum.ToString(),
                OWNNAME = item.ownname,
                GENDER = item.gender,
                NIDNUM = item.nidnum,
                BREGNUM = item.bregnum,
                FATHERNAM = item.fathernam,
                MOTHERNAM = item.mothernam,
                SPOUSENAM = item.spousenam,
                PHONE01 = item.phone01,
                EMAIL01 = item.email01,
                ADDRESS01 = item.address01,
                OWNRAREA = item.ownrarea.ToString()
            }).ToList();

            var JSON2 = new KhatianJsonData
            {
                khatinf00 = stonj,
                khatinf01 = lst01,
                khatinf02 = lst02,
            };

            string jsonString = JsonConvert.SerializeObject(new { data = JSON2 });
            string base64CompressedData = CustomFunctions.StrCompress(jsonString);
            var jsonObject = new { compressedData = base64CompressedData };
            string jsonPayload = JsonConvert.SerializeObject(jsonObject);

            using (var client = new HttpClient())
            {
                string token = await GetAuthorizationTokenAsync();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                try
                {
                     // string apiUrl = "http://103.159.73.219:8033/DlrsAPI2025WEB/api/khatian/SubmitHanoverKhatInfo"; //tasdesk11
                    // string apiUrl = "http://localhost:5092/api/khatian/SubmitHanoverKhatInfo"; //local testing
                      string apiUrl = "https://settlement.gov.bd/DlrsAPI2025WEB/api/khatian/SubmitHanoverKhatInfo"; //live settlement
                    HttpContent content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(apiUrl, content);
                    string responseBody = "";
                    if (response.IsSuccessStatusCode)
                    {
                        responseBody = await response.Content.ReadAsStringAsync();
                        return new KhatianUpdateResponse
                        {
                            ResponseBody = responseBody,
                            Pubrsnum1 = pubrsnum1,
                            Pubrsnam1 = pubrsnam1
                        };
                    }
                    else
                    {
                        return new KhatianUpdateResponse
                        {
                            ResponseBody = $"Error: {response.StatusCode} - {responseBody}",
                            Pubrsnum1 = pubrsnum1,
                            Pubrsnam1 = pubrsnam1
                        };
                    }
                }
                catch (HttpRequestException httpEx)
                {
                    // Handle specific HttpRequestException errors
                    return new KhatianUpdateResponse
                    {
                        ResponseBody = $"HTTP Request Error: {httpEx.Message}",
                        Pubrsnum1 = pubrsnum1,
                        Pubrsnam1 = pubrsnam1
                    };
                }
                catch (JsonException jsonEx)
                {
                    // Handle JSON deserialization errors
                    return new KhatianUpdateResponse
                    {
                        ResponseBody = $"JSON Error: {jsonEx.Message}",
                        Pubrsnum1 = pubrsnum1,
                        Pubrsnam1 = pubrsnam1
                    };
                }
                catch (Exception ex)
                {
                    return new KhatianUpdateResponse
                    {
                        ResponseBody = $"Exception: {ex.Message}",
                        Pubrsnum1 = pubrsnum1,
                        Pubrsnam1 = pubrsnam1
                    };
                }
            }
        }
    }

    public class Khatinf00Data
    {
        public string ZONEID { get; set; }
        public string SURVYID { get; set; }
        public string UNITCOD { get; set; }
        public string KHTNUM { get; set; }
        public string PKHTNUM { get; set; }
        public string SURVYNAM { get; set; }
        public string DIVNAM { get; set; }
        public string DISTNAM { get; set; }
        public string UPZILANAM { get; set; }
        public string GEOCODE { get; set; }
        public string DIVCODE { get; set; }
        public string DISTCODE { get; set; }
        public string UPZILACODE { get; set; }
        public string MOUZANAM { get; set; }
        public string SHETNUM { get; set; }
        public string LTCODE { get; set; }
        public string LTNAME { get; set; }
        public string OWNTYPE { get; set; }
        public string APIUNIQKEY { get; set; }
        public string ROWTIME { get; set; }

    }
    public class Khatinf01Data
    {
        public string ZONEID { get; set; }
        public string SURVYID { get; set; }
        public string UNITCOD { get; set; }
        public string KHTNUM { get; set; }
        public string PLTNUM { get; set; }
        public string SLNUM { get; set; }
        public string LUCODE { get; set; }
        public string KRIUSE { get; set; }
        public string NKRIUSE { get; set; }
        public string LUNAME { get; set; }
        public string TPLTAREA { get; set; }
        public string KHTSHARE { get; set; }
        public string KPLTAREA { get; set; }
        public string KPLTRMRK { get; set; }
        public string SPLTNUM { get; set; }
    }
    public class Khatinf02Data
    {
        public string ZONEID { get; set; }
        public string SURVYID { get; set; }
        public string UNITCOD { get; set; }
        public string KHTNUM { get; set; }
        public string OWNRGRP { get; set; }
        public string OWNRNUM { get; set; }
        public string OWNNAME { get; set; }
        public string GENDER { get; set; }
        public string NIDNUM { get; set; }
        public string BREGNUM { get; set; }
        public string FATHERNAM { get; set; }
        public string MOTHERNAM { get; set; }
        public string SPOUSENAM { get; set; }
        public string PHONE01 { get; set; }
        public string EMAIL01 { get; set; }
        public string ADDRESS01 { get; set; }
        public string OWNRAREA { get; set; }
    }

    public class KhatianJsonData
    {
        public Khatinf00Data khatinf00 { get; set; }
        public List<Khatinf01Data> khatinf01 { get; set; }
        public List<Khatinf02Data> khatinf02 { get; set; }
    }

    public class KhatianUpdateResponse
    {
        public string ResponseBody { get; set; }
        public string Pubrsnum1 { get; set; }
        public string Pubrsnam1 { get; set; }
    }

    public class srvmap
    {
        public string comcod { get; set; }
        public string comnam { get; set; }
        public string rsnum { get; set; }
        public string rsnam { get; set; }
        public string pubrsnum { get; set; }
        public string pubrsnam { get; set; }

        public static async Task<List<srvmap>> GetNewSurveylist(string comcod1, string rsnum1)
        {
            var list1 = new List<srvmap>();
            list1.Add(new srvmap { comcod = "4105", comnam = "dhaka", rsnum = "201901", rsnam = "বিডিএস", pubrsnum = "201301", pubrsnam = "বিডিএস" });
            list1.Add(new srvmap { comcod = "4111", comnam = "ctg", rsnum = "201901", rsnam = "বিডিএস(Bangladesh Digital Survey)", pubrsnum = "201301", pubrsnam = "বিডিএস" });
            list1.Add(new srvmap { comcod = "4116", comnam = "Cumilla", rsnum = "235255", rsnam = "বি.ডি.এস", pubrsnum = "201301", pubrsnam = "বিডিএস" });
            list1.Add(new srvmap { comcod = "4121", comnam = "Noakhali", rsnum = "201901", rsnam = "বিডিএস-১", pubrsnum = "201301", pubrsnam = "বিডিএস" });
            list1.Add(new srvmap { comcod = "4126", comnam = "rajshahi", rsnum = "201901", rsnam = "বিডিএস", pubrsnum = "201301", pubrsnam = "বিডিএস" });
            list1.Add(new srvmap { comcod = "4131", comnam = "bogura", rsnum = "201901", rsnam = "আর.এস ", pubrsnum = "198501", pubrsnam = "বিআরএস" });
            list1.Add(new srvmap { comcod = "4136", comnam = "barisal", rsnum = "201901", rsnam = "বি.আর.এস", pubrsnum = "198501", pubrsnam = "বিআরএস" });
            list1.Add(new srvmap { comcod = "4136", comnam = "barisal", rsnum = "201902", rsnam = "বি.ডি.এস", pubrsnum = "201301", pubrsnam = "বিডিএস" });
            list1.Add(new srvmap { comcod = "4141", comnam = "khulna", rsnum = "201801", rsnam = "বিআরএস", pubrsnum = "198501", pubrsnam = "বিআরএস" });
            list1.Add(new srvmap { comcod = "4141", comnam = "khulna", rsnum = "201901", rsnam = "বিডিএস(Bangladesh Digital Survey)", pubrsnum = "201301", pubrsnam = "বিডিএস" });
            list1.Add(new srvmap { comcod = "4146", comnam = "sylhet", rsnum = "201901", rsnam = "আর.এস. ", pubrsnum = "198501", pubrsnam = "বিআরএস" });
            list1.Add(new srvmap { comcod = "4151", comnam = "dinajpur", rsnum = "201901", rsnam = "আর এস", pubrsnum = "198501", pubrsnam = "বিআরএস" });
            list1.Add(new srvmap { comcod = "4156", comnam = "pabna", rsnum = "201901", rsnam = "বিডিএস", pubrsnum = "201301", pubrsnam = "বিডিএস" });
            list1.Add(new srvmap { comcod = "4161", comnam = "potuakhali", rsnum = "201901", rsnam = "আর.এস.-২", pubrsnum = "198501", pubrsnam = "বিআরএস" });
            list1.Add(new srvmap { comcod = "4166", comnam = "jassore", rsnum = "201901", rsnam = "আর.এস.", pubrsnum = "198501", pubrsnam = "বিআরএস" });
            list1.Add(new srvmap { comcod = "4171", comnam = "mymensing", rsnum = "201901", rsnam = "আর.এস.-২", pubrsnum = "198501", pubrsnam = "বিআরএস" });
            list1.Add(new srvmap { comcod = "4176", comnam = "jamalpur", rsnum = "201901", rsnam = "বিডিএস", pubrsnum = "201301", pubrsnam = "বিডিএস" });
            list1.Add(new srvmap { comcod = "4181", comnam = "tangail", rsnum = "201901", rsnam = "আর.এস.", pubrsnum = "198501", pubrsnam = "বিআরএস" });
            list1.Add(new srvmap { comcod = "4186", comnam = "rangpur", rsnum = "201901", rsnam = "আরএস ", pubrsnum = "198501", pubrsnam = "বিআরএস" });
            list1.Add(new srvmap { comcod = "4191", comnam = "faridpur", rsnum = "201901", rsnam = "বিডিএস-১", pubrsnum = "201301", pubrsnam = "বিডিএস" });
            list1.Add(new srvmap { comcod = "4198", comnam = "diara", rsnum = "201901", rsnam = "বিডিএস", pubrsnum = "201301", pubrsnam = "বিডিএস" });

            var list2 = list1.FindAll(x => x.comcod == comcod1 && x.rsnum == rsnum1).ToList();
            return await Task.FromResult(list2);
        }
    }
}
