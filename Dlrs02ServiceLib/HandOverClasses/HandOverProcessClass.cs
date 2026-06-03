using Dlrs00EntityLib;
using Newtonsoft.Json;


namespace Dlrs02ServiceLib.HandOverClasses
{
    public class HandOverProcessClass
    {

        private string? _accessToken { get; set; }

        public async Task<string> GetAuthorizationTokenAsync()
        {
            if (!string.IsNullOrEmpty(this._accessToken))
            {
                return this._accessToken;
            }

            string tokenUrl = "https://office-idp.land.gov.bd/auth/realms/lsg/protocol/openid-connect/token";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var tokenRequestBody = new Dictionary<string, string>
            {
                { "grant_type", "client_credentials" },
                { "client_id", "37d56c1b-a9c4-4a9f-9110-c022ee6abfc5" },
                { "client_secret", "JQ8EKxi8NQRZQ5nwjcsvZzucoxOdRLOu" }
            };

                    var tokenContent = new FormUrlEncodedContent(tokenRequestBody);

                    HttpResponseMessage tokenResponse = await client.PostAsync(tokenUrl, tokenContent);

                    if (tokenResponse.IsSuccessStatusCode)
                    {
                        string tokenResponseBody = await tokenResponse.Content.ReadAsStringAsync();
                        dynamic tokenData = JsonConvert.DeserializeObject(tokenResponseBody);

                        _accessToken = tokenData.access_token; // Only access token is needed
                        return _accessToken;
                    }
                    else
                    {
                        throw new Exception($"Token request failed with status code: {tokenResponse.StatusCode}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Exception during token request: {ex.Message}");
                }
            }
        }





        //public async Task<string> GetDlrsAppJsonData(CustomClasses.DlrsApiAccParms pap1, string dbName1)
        //{
        //    try
        //    {

        //        if (CustomBaseInfo.ApiToken == null)
        //        {
        //            CustomBaseInfo.ConnectApi();
        //            string msg1 = await CustomBaseInfo.GetApiToken();
        //            if (msg1.Contains("Error"))
        //                return null;
        //        }
        //        else if (CustomBaseInfo.ApiToken.expirytime <= DateTime.UtcNow)
        //        {
        //            string msg1 = await CustomBaseInfo.GetApiToken();
        //            if (msg1.Contains("Error"))
        //                return null;
        //        }



        //        //-------------------
        //        pap1.DbName = dbName1;
        //        pap1.UserID = CustomBaseInfo.usrid1a;
        //        pap1.UserPwd = CustomBaseInfo.usrpass1a;
        //        CustomBaseInfo.DatabaseErrorInfoList = new List<CustomClasses.DatabaseErrorInfo>();
        //        string JsonDs1 = "";
        //        string sJSONResponse = JsonConvert.SerializeObject(pap1, Newtonsoft.Json.Formatting.Indented);
        //        var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(sJSONResponse);
        //        var data1 = System.Convert.ToBase64String(plainTextBytes);
        //        CustomBaseInfo.DlrsApiClient.DefaultRequestHeaders.Authorization =
        //            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", CustomBaseInfo.ApiToken.tokenstr);

        //        var result = await CustomBaseInfo.DlrsApiClient.PostAsJsonAsync("dbAsyncRequest", data1);

        //        if (result.IsSuccessStatusCode)
        //        {
        //            JsonDs1 = await result.Content.ReadAsStringAsync();
        //            JsonDs1 = JsonDs1.TrimStart('"').TrimEnd('"');
        //            JsonDs1 = CustomFunctions.StrDecompress(JsonDs1.ToString());
        //        }
        //        if (JsonDs1.Trim().Length <= 20)
        //        {
        //            CustomBaseInfo.DatabaseErrorInfoList = new List<CustomClasses.DatabaseErrorInfo>();
        //            CustomBaseInfo.DatabaseErrorInfoList.Add(new CustomClasses.DatabaseErrorInfo
        //            {
        //                errornumber = 0,
        //                errorseverity = 0,
        //                errorstate = 0,
        //                process_id = "",
        //                errorline = 0,
        //                errormessage = (JsonDs1.Contains("Table") ? "No Record Found" : "Unknown Error Occurred"),
        //                errorprocedure = ""
        //            });
        //            return null;
        //        }

        //        if (JsonDs1.Contains("errornumber") && JsonDs1.Contains("errorseverity") && JsonDs1.Contains("errorprocedure") && JsonDs1.Contains("errormessage")) // .Contains("\"ErrorTable\": ["))
        //        {
        //            CustomBaseInfo.DatabaseErrorInfoList = CustomFunctions.JsonStringToList<CustomClasses.DatabaseErrorInfo>(JsonDs1, "Table"); // (JsonDs1, "ErrorTable");
        //            return null;
        //        }
        //        return JsonDs1;
        //    }
        //    catch (Exception exp)
        //    {

        //        return null;
        //    }
        //}

        //public async Task<string> GetVerifyKhanInfo(KhatDataModel _model)
        //{

        //    var list1 = await srvmap.GetRsNumlist(_model.ZoneId, _model.SurveyId);
        //    if (list1.Count == 0)
        //        return await Task.FromResult("");

        //    var RsNum1 = list1[0].rsnum;

        //    CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
        //    {
        //        ComCod = _model.ZoneId,
        //        ProcName = "dbo.SYS_SP_LIS_SUBMIT_API_HKATIAN_01",
        //        ProcID = "SYS_VERIFYKHTSUBMIT",
        //        //ProcID = "SYS_SELECTKHTSUBMIT",
        //        parm01 = RsNum1,
        //        parm02 = _model.UnitCode,
        //        parm03 = _model.KhatianNo,
        //        parm04 = _model.ReferanceId
        //    };


        //    string JsonDs1a = await GetDlrsAppJsonData(pap1, CustomBaseInfo.AppSysDbName);

        //    var pap21 = new CustomClasses.DlrsApiAccParms
        //    {
        //        ComCod = _model.ZoneId,
        //        ProcName = "dbo.SYS_SP_LIS_REPORT_CODEBOOK_01",
        //        ProcID = "SYS_LANDAREALIST01",
        //        parm01 = _model.UnitCode.Substring(0, 6),
        //        parm02 = "123"
        //    };

        //    string JsonDs1af = await GetDlrsAppJsonData(pap21, CustomBaseInfo.AppSysDbName);
        //    var areaList = CustomFunctions.JsonStringToList<AreaListViewItem>(JsonDs1af, "Table");
        //    var Geocode1 = areaList.FirstOrDefault(x => x.unitcod.Substring(0, 6) == _model.UnitCode.Substring(0, 6))?.geocode;
        //    var Geocode = CustomFunctions.UnicodeNumBan2Eng(Geocode1);
        //    var divcode = Geocode?.Substring(0, 2);
        //    var discode = Geocode?.Substring(2, 2);
        //    var upzilacode = Geocode?.Substring(4, 2);
        //    var khatianUpdateResponse = await UpdateKhatianInfo(JsonDs1a, Geocode, divcode, discode, upzilacode);
        //    string responseString = khatianUpdateResponse.ToString();

        //    return responseString;
        //}





        public static async Task<string> UpdateKhatianInfo(string JsonDs1a, string geocode, string divcode, string discode, string upzilacode)
        {
            var lstHoKhtInf00 = CustomFunctions.JsonStringToList<RptClasses.HoKhatInfo00>(JsonDs1a, "Table");
            var lstHoKhtInf01 = CustomFunctions.JsonStringToList<RptClasses.HoKhatInfo01>(JsonDs1a, "Table1");
            var lstHoKhtInf02 = CustomFunctions.JsonStringToList<RptClasses.HoKhatInfo02>(JsonDs1a, "Table2");

            var lista = await srvmap.GetNewSurveylist(ZoneId: lstHoKhtInf00[0].comcod, SurveyId: lstHoKhtInf00[0].rsnum);

            string pubrsnum1 = lista[0].pubrsnum;
            string pubrsnam1 = lista[0].pubrsnam;

            List<Khatinf01Data> lst01 = new List<Khatinf01Data>();
            List<Khatinf02Data> lst02 = new List<Khatinf02Data>();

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

            foreach (var item in lstHoKhtInf01)
            {
                var NEWOBJ1 = new Khatinf01Data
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
                    SPLTNUM = item.spltnum
                };


                lst01.Add(NEWOBJ1);
            }

            foreach (var item in lstHoKhtInf02)
            {
                var NEWOBJ2 = new Khatinf02Data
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
                };


                lst02.Add(NEWOBJ2);
            }

            var JSON2 = new KhatianJsonData
            {
                khatinf00 = stonj,
                khatinf01 = lst01,
                khatinf02 = lst02,
            };

            string jsonString = JsonConvert.SerializeObject(new { data = JSON2 });

            return jsonString;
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

            public static async Task<List<srvmap>> GetNewSurveylist(string ZoneId, string SurveyId)
            {
                var list1 = await GetNewSurveylistMaster();
                var list2 = list1.FindAll(x => x.comcod == ZoneId && x.rsnum == SurveyId).ToList();
                return await Task.FromResult(list2);
            }
            public static async Task<List<srvmap>> GetRsNumlist(string ZoneId, string SurveyId)
            {
                var list1 = await GetNewSurveylistMaster();
                var list2 = list1.FindAll(x => x.comcod == ZoneId && x.pubrsnum == SurveyId).ToList();
                return await Task.FromResult(list2);
            }

            public static async Task<List<srvmap>> GetNewSurveylistMaster()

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


                return await Task.FromResult(list1);
            }


        }

        public class RptClasses
        {
            public class ToBeHandOver
            {
                // slnum, comcod, divnam, zonename, rsnum, unitcod, rsname, rsdesc, zilanam, upzilanam, mouzanam, khtcunt
                public int slnum { get; set; }
                public string comcod { get; set; }
                public string divnam { get; set; }
                public string zonename { get; set; }
                public string rsnum { get; set; }
                public string unitcod { get; set; }
                public string rsname { get; set; }
                public string rsdesc { get; set; }
                public string zilanam { get; set; }
                public string upzilanam { get; set; }
                public string mouzanam { get; set; }
                public int khtcunt { get; set; }
            }

            public class ToBeKhatHandOver
            {
                public int slnum { get; set; }
                public string comcod { get; set; }
                public string rsnum { get; set; }
                public string unitcod { get; set; }
                public string khtnum { get; set; }
                public double khtnum1 { get; set; }
                public string ownname { get; set; }
                public string fathernam { get; set; }
                public int apicunt { get; set; }
                public string status1 { get; set; }
                public string status2 { get; set; }
                public string status3 { get; set; }
                public bool IsUpdated { get; set; }

                public string geocode { get; set; }


            }

            public class HoKhatInfo00
            {
                public int slnum1 { get; set; }
                public string comcod { get; set; }
                public string rsnum { get; set; }
                public string unitcod { get; set; }
                public string khtnum { get; set; }
                public double khtnum1 { get; set; }
                public string pkhtnum { get; set; }
                public double pkhtnum1 { get; set; }
                public int apicunt { get; set; }
                public string rsname { get; set; }
                public string rsdesc { get; set; }
                public string divname { get; set; }
                public string distname { get; set; }
                public string upazilan { get; set; }
                public string mouzanam { get; set; }
                public string shetnum { get; set; }
                public string ltcode { get; set; }
                public string ltname { get; set; }
                public string ptitle { get; set; }
            }

            public class HoKhatInfo01
            {
                public int slnum1 { get; set; }
                public string comcod { get; set; }
                public string rsnum { get; set; }
                public string unitcod { get; set; }
                public string khtnum { get; set; }
                public double khtnum1 { get; set; }
                public int apicunt { get; set; }
                public string pltnum { get; set; }
                public int slnum { get; set; }
                public string lucode { get; set; }
                public string kriuse { get; set; }
                public string nkriuse { get; set; }
                public string luname { get; set; }
                public double tpltarea { get; set; }
                public double khtshare { get; set; }
                public double kpltarea { get; set; }
                public string kpltrmrk { get; set; }
                public string spltnum { get; set; }
            }

            public class HoKhatInfo02
            {
                public int slnum1 { get; set; }
                public string comcod { get; set; }
                public string rsnum { get; set; }
                public string unitcod { get; set; }
                public string khtnum { get; set; }
                public double khtnum1 { get; set; }
                public int apicunt { get; set; }
                public int ownrgrp { get; set; }
                public int ownrnum { get; set; }
                public string ownname { get; set; }
                public string gender { get; set; }
                public string nidnum { get; set; }
                public string bregnum { get; set; }
                public string fathernam { get; set; }
                public string mothernam { get; set; }
                public string spousenam { get; set; }
                public string phone01 { get; set; }
                public string email01 { get; set; }
                public string address01 { get; set; }
                public double ownrarea { get; set; }
            }



            public class HoKhatInfoupdateunq00
            {
                public int slnum1 { get; set; }
                public string comcod { get; set; }
                public string rsnum { get; set; }
                public string unitcod { get; set; }
                public string khtnum { get; set; }
                public double khtnum1 { get; set; }
                public int apicunt { get; set; }
                public string rsname { get; set; }
                public string rsdesc { get; set; }
                public string divname { get; set; }
                public string distname { get; set; }
                public string upazilan { get; set; }
                public string mouzanam { get; set; }
                public string shetnum { get; set; }
                public string ltcode { get; set; }
                public string ltname { get; set; }
                public string ptitle { get; set; }
            }



            public class HoKhatInfoupdateunq01
            {
                public int slnum1 { get; set; }
                public string comcod { get; set; }
                public string rsnum { get; set; }
                public string unitcod { get; set; }
                public string khtnum { get; set; }
                public double khtnum1 { get; set; }
                public int apicunt { get; set; }
                public string pltnum { get; set; }
                public int slnum { get; set; }
                public string lucode { get; set; }
                public string kriuse { get; set; }
                public string nkriuse { get; set; }
                public string luname { get; set; }
                public double tpltarea { get; set; }
                public double khtshare { get; set; }
                public double kpltarea { get; set; }
                public string kpltrmrk { get; set; }
                public string spltnum { get; set; }
            }

            public class HoKhatInfoupdateunq02
            {
                public int slnum1 { get; set; }
                public string comcod { get; set; }
                public string rsnum { get; set; }
                public string unitcod { get; set; }
                public string khtnum { get; set; }
                public double khtnum1 { get; set; }
                public int apicunt { get; set; }
                public int ownrgrp { get; set; }
                public int ownrnum { get; set; }
                public string ownname { get; set; }
                public string gender { get; set; }
                public string nidnum { get; set; }
                public string bregnum { get; set; }
                public string fathernam { get; set; }
                public string mothernam { get; set; }
                public string spousenam { get; set; }
                public string phone01 { get; set; }
                public string email01 { get; set; }
                public string address01 { get; set; }
                public double ownrarea { get; set; }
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

        public class KhatianJsonData0001
        {
            public string data { get; set; }
        }

        public class AreaListViewItem
        {
            // slnum, comcod, unitcod, unitnam, unitrefs, ursstatus, resanum, rowid, unitcod1, unitdesc1, unitdesc2,
            // fbold, fcolor, unittype, geocode, areatype, areatypedes,            
            public string slnum { get; set; }
            public string comcod { get; set; }
            public string unitcod { get; set; }
            public string unitnam { get; set; }
            public string unittype { get; set; }
            public string unitrefs { get; set; }
            public string ursstatus { get; set; }
            public string resanum { get; set; }
            public string geocode { get; set; }
            public string areatype { get; set; }
            public string areatypedes { get; set; }
            public long rowid { get; set; }
            public string unitcod1 { get; set; }
            public string unitdesc1 { get; set; }
            public string unitdesc2 { get; set; }
            public string fbold { get; set; }
            public string fcolor { get; set; }
        }

    }
}
