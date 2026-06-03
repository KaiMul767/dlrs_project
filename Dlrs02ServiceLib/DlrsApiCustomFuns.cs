using Dlrs00EntityLib;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Dlrs02ServiceLib
{
    public static class DlrsApiCustomFuns
    {

        public static async Task<string> GetResultFromApiFunction(CustomClasses.DlrsApiAccParms pap1a, DlrsApiCustomConfigInfo config1)
        {
            string JsonDs1a = "";
            DataSet dsReturn1a = new DataSet();
            switch (pap1a.ProcID)
            {
                case "API_FUN_APP_SEND_MESSAGE01":
                    //var lstMsgResponse1 = await DlrsApiCustomFuns.SendSMS2OtherUser(phn: pap1a.parm01, msgbody1a: pap1a.parm02);
                    //var lstMsgResponse1 = await DlrsApiCustomFuns.SendSMS2Receiver(phn: pap1a.parm01, msgbody1a: pap1a.parm02);
                    var lstMsgResponse1 = await DlrsApiCustomFuns.SendSMS2LdTaxUser(phn: pap1a.parm01, msgbody1a: pap1a.parm02);
                    DataTable tbl1sms = CustomFunctions.ListToDataTable(lstMsgResponse1);
                    tbl1sms.TableName = "TblMsg1";
                    dsReturn1a.Tables.Add(tbl1sms);
                    JsonDs1a = JsonConvert.SerializeObject(dsReturn1a, Newtonsoft.Json.Formatting.Indented);
                    break;

                case "API_FUN_APP_AUTHMODULELIST01":
                    dsReturn1a = await ApiShowHideConfigurationOptions(pap1a, config1);
                    JsonDs1a = JsonConvert.SerializeObject(dsReturn1a, Newtonsoft.Json.Formatting.Indented);
                    break;

                case "API_FUN_APP_MENUELIST01":

                    var menuList1 = await GetApiCommonMenuItemList(config1.AppModuleID);
                    string mnujsonStr = JsonConvert.SerializeObject(menuList1, Newtonsoft.Json.Formatting.Indented);
                    var list1 = menuList1.Take(1).ToList().CopyList();
                    list1[0].Uid = CustomFunctions.StrCompress(mnujsonStr);
                    DataTable tbl1c = CustomFunctions.ListToDataTable(list1);
                    tbl1c.TableName = "TblMenus1";
                    dsReturn1a.Tables.Add(tbl1c);
                    JsonDs1a = JsonConvert.SerializeObject(dsReturn1a, Newtonsoft.Json.Formatting.Indented);
                    break;

                default:
                    break;
            }
            return await Task.FromResult(JsonDs1a);
        }
        public static async Task<string> GetAuthorizationTokenAsyn()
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
        public static async Task<List<CustomClasses.MessageResponse>> SendSMS2Receiver(string phn, string msgbody1a) // LSG SMS Service
        {
            List<CustomClasses.MessageResponse> lstMsgResponse1 = new List<CustomClasses.MessageResponse>();
            try
            {                
                string smstoken = await GetAuthorizationTokenAsyn();
                if (string.IsNullOrEmpty(smstoken))
                {
                    var msginfo2t = new CustomClasses.MessageResponse() { RespString = "Failed to create SMS token.", MsgStatus = "FAILED" };
                    lstMsgResponse1.Add(msginfo2t);
                    return await Task.FromResult(lstMsgResponse1);
                }                    
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", smstoken);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var smsData = new
                    {
                        op = "SMS",
                        chunk = "S",
                        smsclass = "GENERAL",
                        sms = msgbody1a,
                        mobile = phn,
                        charset = "ASCII",
                        validity = "1440"
                    };

                    string apiUrl = "https://lsg-micro-api.land.gov.bd/api/lsg-sms-service-v2/lsg/sms/send-sms";
                    string json = JsonConvert.SerializeObject(smsData);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response1 = await client.PostAsync(apiUrl, content);
                    string responseString = await response1.Content.ReadAsStringAsync();
                    var data = (JObject)JsonConvert.DeserializeObject(responseString);
                    string msgstatus1 = "";
                    msgstatus1 = (data["status"].Value<string>().Trim() == "SUCCESS" ? "SUCCESS" : "FAILED");
                    var msginfo1 = new CustomClasses.MessageResponse() { RespString = responseString, MsgStatus = msgstatus1 };
                    lstMsgResponse1.Add(msginfo1);
                }
            }
            catch (Exception ex)
            {
                var msginfo2 = new CustomClasses.MessageResponse() { RespString = $"Error sending SMS: {ex.Message}", MsgStatus = "FAILED" };
                lstMsgResponse1.Add(msginfo2);
            }
            return await Task.FromResult(lstMsgResponse1);
        }

        private static async Task<string> GetTokenAsyncLdTax()
        {
            using (HttpClient client = new HttpClient())
            {
                var tokenUrl = "https://lsg-micro-api.land.gov.bd/lsgsms/api/v1/token";
                var json = JsonConvert.SerializeObject(new
                {
                    email = "doss@lsg",
                    password = "93)ttF]&+j"
                });

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(tokenUrl, content);

                var tokenResult = await response.Content.ReadAsStringAsync();

                dynamic tokenData = JsonConvert.DeserializeObject(tokenResult);
                return tokenData?.token;

            }
        }


        private static async Task<List<CustomClasses.MessageResponse>> SendSMS2LdTaxUser(string phn, string msgbody1a)
        {
            string token = await GetTokenAsyncLdTax();
            List<CustomClasses.MessageResponse> lstMsgResponse1 = new List<CustomClasses.MessageResponse>();

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var SmsEndPoint = "https://lsg-micro-api.land.gov.bd/lsgsms/api/v1/lsgsms";

                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var currentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    var body = new
                    {
                        service_name = "ldtax",
                        sms_type = "1",
                        sms = msgbody1a,
                        receiver_no = phn,
                        delivery_time = currentTime
                    };

                    var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(SmsEndPoint, content);
                    var responseString = await response.Content.ReadAsStringAsync();

                    var data = JsonConvert.DeserializeObject<JObject>(responseString);
                    bool success = data["status"]?.Value<bool>() ?? false;
                    string msgstatus1 = success ? "SUCCESS" : "FAILED";

                    var msginfo1 = new CustomClasses.MessageResponse()
                    {
                        RespString = responseString,
                        MsgStatus = msgstatus1
                    };

                    lstMsgResponse1.Add(msginfo1);
                }
            }
            catch (Exception ex)
            {
                lstMsgResponse1.Add(new CustomClasses.MessageResponse()
                {
                    RespString = $"Error sending SMS: {ex.Message}",
                    MsgStatus = "FAILED"
                });
            }

            return lstMsgResponse1;
        }


        public static async Task<HttpResponseMessage> SendChallanRequestAsync(string baseUrl, string token, object payload)
        {
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl) };
            client.DefaultRequestHeaders.Remove("Authorization");
            client.DefaultRequestHeaders.Add("Authorization", token);
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

            return await client.PostAsync("echallan/api/challan/create", content);
        }

        public static async Task<string> GetTokenAsyncforchallan()
        {
            string baseUrl = "https://ekpay.gov.bd/";
            string username = "dlrs_challan";
            string key = "xN2!qzO#";

            using var client = new HttpClient { BaseAddress = new Uri(baseUrl) };
            var tokenRequest = new { username, key };
            var content = new StringContent(JsonConvert.SerializeObject(tokenRequest), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync("echallan/api/authenticate", content);
            if (!response.IsSuccessStatusCode)
                return null;

            var responseContent = await response.Content.ReadAsStringAsync();
            dynamic tokenResult = JsonConvert.DeserializeObject(responseContent);

            if ((string)tokenResult.msg_code != "2000")
                return null;

            return (string)tokenResult.jwt_token;
        }


        public static async Task<List<CustomClasses.MessageResponse>> SendSMS2OtherUser(string phn, string msgbody1a) //ADN and REV System SMS Service
        {
            List<CustomClasses.MessageResponse> lstMsgResponse1 = new List<CustomClasses.MessageResponse>();
            try
            {
                string encodedMsg = System.Net.WebUtility.UrlEncode(msgbody1a);

                //Messager String for REV System
                string apiUrl = "http://103.177.125.106:7788/sendtext?apikey=9a892d6365eb4ad9&secretkey=f62532d8&callerID=Diara%20Dhaka&toUser=[MOBNUM]&messageContent=";

                /*
                 * Messager String for ADN
                string apiUrl = "https://portal.adnsms.com/api/v1/send-sms/?api_key=KEY-uuiaasy10np3bznmyvbok6tpfdhoxt0m&api_secret=6k!8QYEYYP27GpSj&message_type=TEXT&isPromotional=0&request_type=SiNGLE_SMS&mobile=[MOBNUM]&message_body=";
                */

                string finalUrl = apiUrl.Replace("[MOBNUM]", phn) + encodedMsg;

                var client1 = new HttpClient();
                var response1 = await client1.GetAsync(finalUrl);
                response1.EnsureSuccessStatusCode();
                string responseString = await response1.Content.ReadAsStringAsync();

                var data = (JObject)JsonConvert.DeserializeObject(responseString);
                string msgstatus1 = "";
                if (apiUrl.Contains("103.177.125.106:7788")) // if(ApiUrl.Contains("188.138.41.146:7788"))
                    msgstatus1 = (data["Text"].Value<string>().Trim() == "ACCEPTD" ? "SUCCESS" : "FAILED");
                else
                    msgstatus1 = data["api_response_message"].Value<string>();

                var msginfo1 = new CustomClasses.MessageResponse() { RespString = responseString, MsgStatus = msgstatus1 };
                lstMsgResponse1.Add(msginfo1);


            }
            catch (Exception ex)
            {
                var msginfo2 = new CustomClasses.MessageResponse() { RespString = $"Error sending SMS: {ex.Message}", MsgStatus = "FAILED" };
                lstMsgResponse1.Add(msginfo2);
            }
            return await Task.FromResult(lstMsgResponse1);
        }
        public static async Task<string> SendOTP2User(string phn, string otp, string zone, string usrid)
        {
            try
            {
                //string msgbody1a = "ও.টি.পি. " + CustomFunctions.UnicodeNumEng2Ban(otp) +
                //    ",\n" + zone + " অনলাইন ভূমি রেকর্ড ও জরিপ ব্যবস্থাপনা এপ্লিকেশনে আপনাকে স্বাগতম। '" +
                //    usrid + "' ইউজার হিসেবে সাইন-ইন করতে ও.টি.পি. লিখুন। ধন্যবাদ।";


                string msgbody1a = "OTP " + CustomFunctions.UnicodeNumBan2Eng(otp) +
                   ". " + "Welcome, Your user id: " + CustomFunctions.UnicodeNumBan2Eng(usrid) + ". Write your OTP to Sign-In.";


                //var lstMsgResponse1 = await DlrsApiCustomFuns.SendSMS2OtherUser(phn, msgbody1a);
                //var lstMsgResponse1 = await DlrsApiCustomFuns.SendSMS2Receiver(phn, msgbody1a);
                var lstMsgResponse1 = await DlrsApiCustomFuns.SendSMS2LdTaxUser(phn, msgbody1a);
                return await Task.FromResult(lstMsgResponse1[0].RespString);

            }
            catch (Exception ex)
            {
                // Return or log the exception message
                return await Task.FromResult($"Error sending OTP SMS: {ex.Message}");
            }
        }
        public static DlrsApiCustomConfigInfo GetApiCustomConfig()
        {
            var ConInf1 = new DlrsApiCustomConfigInfo();
            string projectPath = AppDomain.CurrentDomain.BaseDirectory;
            IConfigurationRoot configuration = new ConfigurationBuilder().SetBasePath(projectPath).AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).Build();
            ConInf1.ApiSecretKey = configuration.GetValue<string>("CustomConfigInfo:ApiSecretKey") ?? "XXXXXXX";
            ConInf1.AppVerifyType = configuration.GetValue<string>("CustomConfigInfo:AppVerifyType") ?? "SMSCODE"; // QRCODE
            ConInf1.AppVersion = configuration.GetValue<string>("CustomConfigInfo:AppVersion") ?? "XXXXXXX";
            ConInf1.AppModuleID = configuration.GetValue<string>("CustomConfigInfo:AppModuleID") ?? "XXXXXXX";
            ConInf1.AppTokenExpiryMin = configuration.GetValue<double>("CustomConfigInfo:AppTokenExpiryMin");
            return ConInf1;
        }


        public static string EncryptPassword(CustomClasses.JwtTokenUser model)
        {
            string password = "Dlrs" + model.UserId + model.Password;// "SecurePassword123";
            byte[] key = Encoding.UTF8.GetBytes("Dlrs" + model.UserId + "~!@#" + model.UserId);// "ThisIsASecretKey1234567890123456"); // 32-byte key
            byte[] iv = Encoding.UTF8.GetBytes(model.UserId + "Dlrs"); // "ThisIsAnIV123456"); // 16-byte IV

            string encryptedPassword = EncryptPassword(password, key, iv);
            //Console.WriteLine($"Encrypted: {encryptedPassword}");

            //string decryptedPassword = DecryptPassword(encryptedPassword, key, iv);
            //Console.WriteLine($"Decrypted: {decryptedPassword}");
            return encryptedPassword;
        }

        private static string EncryptPassword(string plainText, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                {
                    byte[] encryptedBytes = encryptor.TransformFinalBlock(Encoding.UTF8.GetBytes(plainText), 0, plainText.Length);
                    return Convert.ToBase64String(encryptedBytes);
                }
            }
        }

        private static string DecryptPassword(string cipherText, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                {
                    byte[] encryptedBytes = Convert.FromBase64String(cipherText);
                    byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
                    return Encoding.UTF8.GetString(decryptedBytes);
                }
            }
        }

        public static async Task<List<CustomClasses.OutputOptions>> OutputOptionsList(string AppModuleID)
        {
            var Optionlist = new List<CustomClasses.OutputOptions>();
            Optionlist.Add(new CustomClasses.OutputOptions { content = "মুদ্রণের জন্য পর্দায় দৃশ্যমান", foreground = "Black", tag = "PP", tooltip = "Print preview" });
            Optionlist.Add(new CustomClasses.OutputOptions { content = "সরাসরি মুদ্রণ করা হোক", foreground = "Maroon", tag = "DP", tooltip = "Print directly to printer" });
            Optionlist.Add(new CustomClasses.OutputOptions { content = "টেবিল আকারে পর্দায় দৃশ্যমান", foreground = "DarkGreen", tag = "SS", tooltip = "Show in screen" });
            Optionlist.Add(new CustomClasses.OutputOptions { content = "মুদ্রিত আকারে পর্দায় দৃশ্যমান", foreground = "Blue", tag = "NP", tooltip = "View as normal mode" });
            if (AppModuleID.ToUpper().Contains("ADMIN"))
            {
                Optionlist.Add(new CustomClasses.OutputOptions { content = "PDF ফাইলে পর্দায় দৃশ্যমান", foreground = "Black", tag = "PDF2", tooltip = "View as PDF file" });
                Optionlist.Add(new CustomClasses.OutputOptions { content = "PDF ফাইলে ব্রাউজারে দৃশ্যমান", foreground = "DarkCyan", tag = "PDF", tooltip = "View as PDF file in browser" });
                Optionlist.Add(new CustomClasses.OutputOptions { content = "MS-Word ফাইলে সংরক্ষণ", foreground = "Navy", tag = "WORD", tooltip = "Save as Word file" });
                Optionlist.Add(new CustomClasses.OutputOptions { content = "MS-Excel ফাইলে সংরক্ষণ", foreground = "DarkViolet", tag = "EXCEL", tooltip = "Save as Excel file" });
                Optionlist.Add(new CustomClasses.OutputOptions { content = "MS-Excel ফাইলে ডাটা সংরক্ষণ", foreground = "Blue", tag = "EXCELDATA", tooltip = "Export Data to Excel file" });
            }
            return await Task.FromResult(Optionlist);
        }


        public async static Task<List<string>> ApiFormsList()//string AppModuleID) // AppType = "LandSurveyGeneral" / "LandSurveyAdmin"
        {
            List<string> frmlst1 = new List<string>();
            frmlst1 = new List<string>
            {
                "Khatian.frmEntryKhatian101_0",
                "Khatian.frmEntryKhatian101_1",
                "Khatian.frmEntryKhatian101_2",
                "Khatian.frmEntryKhatian101_3",
                "Khatian.frmEntryKhatian101_4",
                "Khatian.frmEntryKhatian101_5",
                "Khatian.frmEntryKhatian101_6",
                "Khatian.frmEntryKhatian201",
                "Khatian.frmReportKhatian101",
                "Khatian.frmReportKhatian102",
                "Khatian.frmReportKhatian103",
                "Khatian.frmEntryKhSales101",
                "Survey.frmEntrySurvey101",
                "Survey.frmEntryMouMap101",
                "Survey.frmDashBoard101",

                "Case3031.frmApplication101_0",
                "Case3031.frmCaseNotice0_4",
                "Case3031.frmCaseNotice0_5",
                "Case3031.frmHearingInf101_0",
                "Case3031.frmInvestigation101_0",
                "Case3031.frmApplication101_1",
                "Case3031.frmHearingInf101_1",
                "Case3031.frmInvestigation101_1",
                "Case3031.frmAppGeneral101",
                "Case3031.frmAppSumReport101",
                "Case3031.frmProgressInfo_01",
                "Case3031.frmRegisterInfo_01",
                "Case3031.frmCase101",
                "Case3031.frmmamlaperiod01",

                "General.frmAreaCodeBook1",
                "General.frmResCodeBook1",
                "General.frmSectCodeBook1",
                "General.frmLUseCodeBook1",
                "General.frmUserLogReport1",
                "General.frmUserConfig1",
                "General.frmTerminalConfig1",
                "General.frmFileManager1",
                "General.frmUtilitySMS101",
                "General.frmUnderConstOpt1"            
              };

            /*
if (AppModuleID.ToUpper().Contains("GENERAL"))
{
    frmlst1.Add("Khatian.frmEntryKhatian101_0");
    frmlst1.Add("Khatian.frmEntryKhatian101_1");
    frmlst1.Add("Khatian.frmEntryKhatian101_2");
    frmlst1.Add("Khatian.frmEntryKhatian101_3");
    frmlst1.Add("Khatian.frmEntryKhatian101_4");
    frmlst1.Add("Khatian.frmEntryKhatian101_5");
    frmlst1.Add("Khatian.frmEntryKhatian101_6");
    frmlst1.Add("Khatian.frmEntryKhatian201");
    frmlst1.Add("Khatian.frmReportKhatian101");
    frmlst1.Add("Khatian.frmReportKhatian102");
    frmlst1.Add("Khatian.frmReportKhatian103");
    frmlst1.Add("Khatian.frmEntryKhSales101");
    frmlst1.Add("Survey.frmEntrySurvey101");
    frmlst1.Add("Survey.frmEntryMouMap101");


    frmlst1 = new List<string>
        {
            "Khatian.frmEntryKhatian101_0",
            "Khatian.frmEntryKhatian101_1",
            "Khatian.frmEntryKhatian101_2",
            "Khatian.frmEntryKhatian101_3",
            "Khatian.frmEntryKhatian101_4",
            "Khatian.frmEntryKhatian101_5",
            "Khatian.frmEntryKhatian101_6",
            "Khatian.frmEntryKhatian201",
            "Khatian.frmReportKhatian101",
            "Khatian.frmReportKhatian102",
            "Khatian.frmReportKhatian103",
            "Khatian.frmEntryKhSales101",
            "Survey.frmEntrySurvey101",
            "Survey.frmEntryMouMap101",
            "Survey.frmDashBoard101",

            "Case3031.frmApplication101_0",
            "Case3031.frmCaseNotice0_4",
            "Case3031.frmCaseNotice0_5",
            "Case3031.frmHearingInf101_0",
            "Case3031.frmInvestigation101_0",
            "Case3031.frmApplication101_1",
            "Case3031.frmHearingInf101_1",
            "Case3031.frmInvestigation101_1",
            "Case3031.frmAppGeneral101",
            "Case3031.frmAppSumReport101",
            "Case3031.frmProgressInfo_01",
            "Case3031.frmRegisterInfo_01",
            "Case3031.frmCase101",
            "Case3031.frmmamlaperiod01"

            "General.frmAreaCodeBook1",
            "General.frmResCodeBook1",
            "General.frmSectCodeBook1",
            "General.frmLUseCodeBook1",
            "General.frmUserLogReport1",
            "General.frmUserConfig1",
            "General.frmTerminalConfig1",
            "General.frmFileManager1",
            "General.frmUtilitySMS101",
            "General.frmUnderConstOpt1"
        };

}

else if (AppModuleID.ToUpper().Contains("ADMIN"))
{
    frmlst1 = new List<string>
        {
            //"Survey.LsAfrmDashBoard101",

            //"Case3031.LsAfrmApplication101_0",
            //"Case3031.LsAfrmCaseNotice0_4",
            //"Case3031.LsAfrmCaseNotice0_5",
            //"Case3031.LsAfrmHearingInf101_0",
            //"Case3031.LsAfrmInvestigation101_0",
            //"Case3031.LsAfrmApplication101_1",
            //"Case3031.LsAfrmHearingInf101_1",
            //"Case3031.LsAfrmInvestigation101_1",
            //"Case3031.LsAfrmAppGeneral101",
            //"Case3031.LsAfrmAppSumReport101",
            //"Case3031.LsAfrmProgressInfo_01",//রায়হান 12-10-2024
            //"Case3031.LsAfrmmamlaperiod01"

            //"General.LsAfrmAreaCodeBook1",
            //"General.LsAfrmResCodeBook1",
            //"General.LsAfrmSectCodeBook1",
            //"General.LsAfrmLUseCodeBook1",
            //"General.LsAfrmUserLogReport1",

            //"General.LsAfrmUserConfig1",
            //"General.LsAfrmTerminalConfig1",
            //"General.LsAfrmFileManager1",
            //"General.LsAfrmUnderConstOpt1"

        };
}
*/
            return await Task.FromResult(frmlst1);
        }


        private static async Task<List<CustomClasses.AppMenuItem>> GetApiCommonMenuItemList(string AppModuleID)
        {
            List<CustomClasses.AppMenuItem> MenuItemList1a = new List<CustomClasses.AppMenuItem>();
            if (AppModuleID == "NOTHING" || AppModuleID.Trim().Length == 0)
                return await Task.FromResult(MenuItemList1a);

            if (AppModuleID.ToUpper().Contains("GENERAL"))// == "LandSurveyGeneral")
            {
                MenuItemList1a = await DlrsApiCustomFuns.ApiLandSurveyGeneral(MenuItemList1a);
            }
            else if (AppModuleID.ToUpper().Contains("ADMIN"))// == "LandSurveyAdmin")
            {
                MenuItemList1a = await DlrsApiCustomFuns.ApiLandSurveyAdmin(MenuItemList1a);
            }
            return await Task.FromResult(MenuItemList1a);
        }

        private static async Task<List<CustomClasses.AppMenuItem>> ApiLandSurveyGeneral(List<CustomClasses.AppMenuItem> MenuItemList1a)
        {
            CustomClasses.AppMenuItem mnug01 = new CustomClasses.AppMenuItem() { Header = "ভূমি জরিপের স্তর", Uid = "MenuItemGroup" };
            mnug01.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ খানাপুরী-বুঝারত", Uid = "frmEntryKhatian101_0,ম্যাপের আলোকে প্রাথমিক (বুঝারত স্তর) খতিয়ান তথ্য গ্রহণ", Tag = "খানাপুরী-বুঝারত", ToolTip = "খানাপুরী-বুঝারত স্তরের খতিয়ান", forcolor = "DarkBlue" });
            mnug01.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ তসদিক স্তর", Uid = "frmEntryKhatian101_1,প্রথম ধাপ (তসদিক স্তর) খতিয়ান তথ্য সংশোধন", Tag = "তসদিক স্তর", ToolTip = "তসদিক স্তর খতিয়ান", forcolor = "Red" });
            mnug01.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ খসড়া প্রকাশনা", Uid = "frmEntryKhatian101_2,খসড়া প্রকাশনা স্তর সম্পাদন", Tag = "খসড়া প্রকাশনা", ToolTip = "খতিয়ানের খসড়া প্রকাশনা", forcolor = "Maroon" });
            mnug01.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপত্তি স্তর", Uid = "frmEntryKhatian101_3,দ্বিতীয় ধাপ (আপত্তি স্তর) খতিয়ান তথ্য সংশোধন", Tag = "আপত্তি স্তর", ToolTip = "আপত্তি স্তর খতিয়ান", forcolor = "DarkViolet" });
            mnug01.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপিল স্তর", Uid = "frmEntryKhatian101_4,তৃতীয় ধাপ (আপিল স্তর) খতিয়ান তথ্য সংশোধন", Tag = "আপিল স্তর", ToolTip = "আপিল স্তর খতিয়ান" });
            mnug01.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ চূড়ান্ত যাঁচ", Uid = "frmEntryKhatian101_5,শেষ ধাপ (চূড়ান্ত যাঁচ স্তর) খতিয়ান তথ্য সংশোধন", Tag = "চূড়ান্ত যাঁচ", ToolTip = "চূড়ান্ত যাঁচ" });
            mnug01.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ চূড়ান্ত প্রকাশনা", Uid = "frmEntryKhatian101_6,চূড়ান্ত প্রকাশনা স্তর সম্পাদন", Tag = "চূড়ান্ত প্রকাশনা", ToolTip = "খতিয়ানের চূড়ান্ত প্রকাশনা" });
            mnug01.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ খতিয়ান বিষয়ক", Uid = "frmReportKhatian101,খতিয়ান বিষয়ক প্রতিবেদন", Tag = "খতিয়ান বিষয়ক", ToolTip = "খতিয়ান বিষয়ক প্রতিবেদন" });
            mnug01.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ খতিয়ান বিক্রয়", Uid = "frmEntryKhSales101,খতিয়ান প্রতিবেদন বিক্রয়", Tag = "খতিয়ান বিক্রয়", ToolTip = "খতিয়ান প্রতিবেদন বিক্রয়" });
            MenuItemList1a.Add(mnug01);

            CustomClasses.AppMenuItem mnug02 = new CustomClasses.AppMenuItem() { Header = "ম্যাপ ও মামলা সংক্রান্ত", Uid = "MenuItemGroup" };
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ ম্যাপ ও দাগের তথ্য", Uid = "frmEntryMouMap101,মৌজা ম্যাপ ও দাগের তথ্য গ্রহণ ও উপস্থাপন", Tag = "ম্যাপ ও দাগের তথ্য", ToolTip = "ম্যাপ ও দাগের তথ্য" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপত্তি মামলার আবেদন", Uid = "frmApplication101_0,আপত্তি মামলার আবেদন গ্রহণ ও অনুমোদন", Tag = "আপত্তি মামলার আবেদন", ToolTip = "আপত্তি মামলার আবেদন ও নোটিশ", forcolor = "DarkViolet" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপত্তি মামলার নোটিশ", Uid = "frmCaseNotice0_4,আপত্তি মামলার নোটিশ", Tag = "আপত্তি মামলার নোটিশ", ToolTip = "আপত্তি মামলার নোটিশ", forcolor = "DarkViolet" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপত্তি মামলার শুনানি", Uid = "frmHearingInf101_0,আপত্তি মামলার মামলার শুনানি গ্রহণ ও নিষ্পত্তি আদেশ প্রদান", Tag = "আপত্তি মামলার শুনানি", ToolTip = "আপত্তি মামলার শুনানি ও নিষ্পত্তি", forcolor = "DarkViolet" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপত্তি মামলার তদন্ত", Uid = "frmInvestigation101_0,আপত্তি মামলার তদন্তের ব্যবস্থা গ্রহণ ও প্রতিবেদন উপস্থাপন", Tag = "আপত্তি মামলার তদন্ত", ToolTip = "আপত্তি মামলার তদন্ত প্রতিবেদন", forcolor = "DarkViolet" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপিল মামলার আবেদন", Uid = "frmApplication101_1,আপিল মামলার আবেদন গ্রহণ ও অনুমোদন", Tag = "আপিল মামলার আবেদন", ToolTip = "আপিল মামলার আবেদন ও নোটিশ" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপিল মামলার নোটিশ", Uid = "frmCaseNotice0_5,আপিল মামলার নোটিশ", Tag = "আপিল মামলার নোটিশ", ToolTip = "আপিল মামলার নোটিশ" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপিল মামলার শুনানি", Uid = "frmHearingInf101_1,আপিল মামলার মামলার শুনানি গ্রহণ ও নিষ্পত্তি আদেশ প্রদান", Tag = "আপিল মামলার শুনানি", ToolTip = "আপিল মামলার শুনানি ও নিষ্পত্তি" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপিল মামলার তদন্ত", Uid = "frmInvestigation101_1,আপিল মামলার তদন্তের ব্যবস্থা গ্রহণ ও প্রতিবেদন উপস্থাপন", Tag = "আপিল মামলার তদন্ত", ToolTip = "আপিল মামলার তদন্ত প্রতিবেদন" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ মামলার সার্বিক প্রতিবেদন", Uid = "frmAppSumReport101,মামলা সমূহের সার্বিক অবস্থার প্রতিবেদন উপস্থাপন", Tag = "মামলার সার্বিক প্রতিবেদন", ToolTip = "মামলার সার্বিক প্রতিবেদন", forcolor = "Maroon" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ মামলার অগ্রগতি তথ্য", Uid = "frmProgressInfo_01,", Tag = "মামলার অগ্রগতি তথ্য", ToolTip = "মামলার অগ্রগতি তথ্য" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ রেজিস্টার সমূহ", Uid = "frmRegisterInfo_01,", Tag = "রেজিস্টার সমূহ", ToolTip = "রেজিস্টার সমূহ" });
            MenuItemList1a.Add(mnug02);

            CustomClasses.AppMenuItem mnug03 = new CustomClasses.AppMenuItem() { Header = "খতিয়ান অনুসন্ধান ও বিবিধ", Uid = "MenuItemGroup" };
            mnug03.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ খতিয়ানের তথ্য অনুসন্ধান", Uid = "frmReportKhatian102,খতিয়ানের তথ্য অনুসন্ধান", Tag = "খতিয়ান তথ্য অনুসন্ধান", ToolTip = "খতিয়ান তথ্য অনুসন্ধান" });
            mnug03.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ অ্যাপ্লিকেশন লগ প্রতিবেদন", Uid = "frmUserLogReport1,অ্যাপ্লিকেশন লগ প্রতিবেদন দেখা ও মুদ্রণ", Tag = "লগ প্রতিবেদন", ToolTip = "অ্যাপ্লিকেশন লগ প্রতিবেদন দেখা" });
            mnug03.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ নেটওয়ার্ক ফাইল ম্যানেজার", Uid = "frmFileManager1,অফিস কর্মকর্তাদের নেটওয়ার্ক ফাইল ম্যানেজমেন্ট ফর্ম", Tag = "ফাইল ম্যানেজার", ToolTip = "নেটওয়ার্ক ফাইল ম্যানেজমেন্ট" });
            mnug03.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ এসএমএস ম্যানেজার", Uid = "frmUtilitySMS101,এসএমএস ইউটিলিটি ম্যানেজমেন্ট", Tag = "এসএমএস ম্যানেজার", ToolTip = "এসএমএস ম্যানেজমেন্ট" });
            mnug03.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ ভূমির শ্রেণিবিন্যাস", Uid = "frmLUseCodeBook1,ভূমির শ্রেণিবিন্যাস প্রস্তুতকরন ফরম", Tag = "ভূমির শ্রেণিবিন্যাস", ToolTip = "ভূমির শ্রেণিবিন্যাস" });
            mnug03.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ প্রতিষ্ঠানের দপ্তরসমূহ", Uid = "frmSectCodeBook1,প্রতিষ্ঠানের দপ্তরসমূহের বিন্যাস প্রস্তুতকরন ফরম", Tag = "দপ্তরসমূহের বিন্যাস", ToolTip = "প্রতিষ্ঠানের দপ্তরসমূহের বিন্যাস" });
            MenuItemList1a.Add(mnug03);

            CustomClasses.AppMenuItem mnug04 = new CustomClasses.AppMenuItem() { Header = "অ্যাডমিন প্যানেল", Uid = "MenuItemGroup" };
            mnug04.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ শীট ও খতিয়ান বরাদ্দ", Uid = "frmEntryKhatian201,খতিয়ান সমূহের অনুমতি ব্যবহারকারীদের নিকট বরাদ্দ", Tag = "শীট ও খতিয়ান বরাদ্দ", ToolTip = "খতিয়ান সমূহ ব্যবহারকারীদের নিকট বন্টন" });
            mnug04.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ মামলা বরাদ্দ", Uid = "frmCase101,মামলা সমূহের অনুমতি ব্যবহারকারীদের নিকট বরাদ্দ", Tag = "মামলা বরাদ্দ", ToolTip = "মামলা সমূহ ব্যবহারকারীদের নিকট বন্টন" });
            mnug04.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ ব্যবহারকারীদের অনুমতি প্রদান", Uid = "frmUserConfig1,অ্যাপ্লিকেশন ব্যবহারকারীদের অনুমতি প্রদান", Tag = "ব্যবহারকারীদের অনুমতি", ToolTip = "ব্যবহারকারীদের অনুমতি প্রদান" });
            mnug04.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ মৌজা অন্তর্ভুক্তিকরণ", Uid = "frmAreaCodeBook1,ভূমি রেকর্ড ও জরিপের মৌজাসমূহ অন্তর্ভুক্তিকরণ ফরম", Tag = "মৌজা অন্তর্ভুক্তিকরণ", ToolTip = "জরিপের মৌজাসমূহ অন্তর্ভুক্তিকরণ" });
            mnug04.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ মানব সম্পদ বিন্যাস", Uid = "frmResCodeBook1,দাপ্তরিক কাজে ব্যবহৃত মানব সম্পদ বিন্যাস ফরম", Tag = "মানব সম্পদ বিন্যাস", ToolTip = "মানব সম্পদ বিন্যাস" });
            mnug04.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ কম্পিউটার টার্মিনাল নিবন্ধন", Uid = "frmTerminalConfig1,অ্যাপ্লিকেশন ব্যবহাররের জন্য টার্মিনাল নিবন্ধন", Tag = "টার্মিনাল নিবন্ধন", ToolTip = "টার্মিনাল নিবন্ধন" });
            mnug04.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ জরিপের অগ্রগতির প্রতিবেদন", Uid = "frmDashBoard101,জরিপের অগ্রগতির তথ্য সম্বলিত প্রতিবেদন", Tag = "জরিপের অগ্রগতির প্রতিবেদন", ToolTip = "জরিপের অগ্রগতির তথ্য সম্বলিত প্রতিবেদন" });

            mnug04.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ জরিপের প্রাথমিক তথ্য গ্রহণ", Uid = "frmEntrySurvey101,জরিপের প্রাথমিক তথ্য গ্রহণ ও উপস্থাপন", Tag = "জরিপের প্রাথমিক তথ্য", ToolTip = "প্রাথমিক তথ্য গ্রহণ ও উপস্থাপন" });
            mnug04.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ মামলার প্রাথমিক বিষয়াদি", Uid = "frmAppGeneral101,আপত্তি ও আপিল মামলা সংক্রান্ত প্রাথমিক বিষয়াদি", Tag = "মামলার প্রাথমিক বিষয়াদি", ToolTip = "আপত্তি ও আপিল মামলা সংক্রান্ত প্রাথমিক বিষয়াদি" });
            mnug04.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ চূড়ান্ত খতিয়ান হস্তান্তর", Uid = "frmReportKhatian103,চূড়ান্ত প্রকাশনা সম্পাদিত খতিয়ানসমূহ হস্তান্তর", Tag = "চূড়ান্ত খতিয়ান হস্তান্তর", ToolTip = "চূড়ান্ত প্রকাশনা সম্পাদিত খতিয়ানসমূহ হস্তান্তর" });
            mnug04.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ মামলার সময়কাল নির্ধারণ", Uid = "frmmamlaperiod01,মামলার সময়কাল নির্ধারণ", Tag = "মামলার সময়কাল নির্ধারণ", ToolTip = "মামলার সময়কাল নির্ধারণ" });
            MenuItemList1a.Add(mnug04);

            return await Task.FromResult(MenuItemList1a);
        }

        private static async Task<List<CustomClasses.AppMenuItem>> ApiLandSurveyAdmin(List<CustomClasses.AppMenuItem> MenuItemList1a)
        {
            CustomClasses.AppMenuItem mnug01 = new CustomClasses.AppMenuItem() { Header = "প্রাথমিক তথ্য অন্তর্ভুক্তি", Uid = "MenuItemGroup" };
            mnug01.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ মৌজা অন্তর্ভুক্তিকরণ", Uid = "frmAreaCodeBook1,ভূমি রেকর্ড ও জরিপের মৌজাসমূহ অন্তর্ভুক্তিকরণ ফরম", Tag = "মৌজা অন্তর্ভুক্তিকরণ", ToolTip = "জরিপের মৌজাসমূহ অন্তর্ভুক্তিকরণ" });
            mnug01.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ মানব সম্পদ বিন্যাস", Uid = "frmResCodeBook1,দাপ্তরিক কাজে ব্যবহৃত মানব সম্পদ বিন্যাস ফরম", Tag = "মানব সম্পদ বিন্যাস", ToolTip = "মানব সম্পদ বিন্যাস" });
            mnug01.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ ভূমির শ্রেণিবিন্যাস", Uid = "frmLUseCodeBook1,ভূমির শ্রেণিবিন্যাস প্রস্তুতকরন ফরম", Tag = "ভূমির শ্রেণিবিন্যাস", ToolTip = "ভূমির শ্রেণিবিন্যাস" });
            mnug01.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ প্রতিষ্ঠানের দপ্তরসমূহ", Uid = "frmSectCodeBook1,প্রতিষ্ঠানের দপ্তরসমূহের বিন্যাস প্রস্তুতকরন ফরম", Tag = "দপ্তরসমূহের বিন্যাস", ToolTip = "প্রতিষ্ঠানের দপ্তরসমূহের বিন্যাস" });
            MenuItemList1a.Add(mnug01);

            CustomClasses.AppMenuItem mnug02 = new CustomClasses.AppMenuItem() { Header = "মামলা সংক্রান্ত", Uid = "MenuItemGroup" };
            //mnug02.Items.Add(new AppMenuItem() { Header = "ᶱ মামলার আবেদন ও নোটিশ", Uid = "frmApplication101,আপত্তি ও আপিল মামলার আবেদন গ্রহণ ও অনুমোদন", Tag = "মামলার আবেদন", ToolTip = "মামলার আবেদন ও নোটিশ" });
            //mnug02.Items.Add(new AppMenuItem() { Header = "ᶱ মামলার শুনানি ও নিষ্পত্তি", Uid = "frmHearingInf101,আপত্তি ও আপিল মামলার মামলার শুনানি গ্রহণ ও নিষ্পত্তি আদেশ প্রদান", Tag = "মামলার শুনানি", ToolTip = "মামলার শুনানি ও নিষ্পত্তি" });
            //mnug02.Items.Add(new AppMenuItem() { Header = "ᶱ মামলার তদন্ত প্রতিবেদন", Uid = "frmInvestigation101,আপত্তি ও আপিল মামলার তদন্তের ব্যবস্থা গ্রহণ ও প্রতিবেদন উপস্থাপন", Tag = "মামলার তদন্ত", ToolTip = "মামলার তদন্ত প্রতিবেদন" });

            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপত্তি মামলার আবেদন", Uid = "frmApplication101_0,আপত্তি মামলার আবেদন গ্রহণ", Tag = "আপত্তি মামলার আবেদন", ToolTip = "আপত্তি মামলার আবেদন ও নোটিশ", forcolor = "DarkViolet" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপত্তি মামলার নোটিশ", Uid = "frmCaseNotice0_4,আপত্তি মামলার নোটিশ", Tag = "আপত্তি মামলার নোটিশ", ToolTip = "আপত্তি মামলার নোটিশ", forcolor = "DarkViolet" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপত্তি মামলার শুনানি", Uid = "frmHearingInf101_0,আপত্তি মামলার মামলার শুনানি গ্রহণ ও নিষ্পত্তি আদেশ প্রদান", Tag = "আপত্তি মামলার শুনানি", ToolTip = "আপত্তি মামলার শুনানি ও নিষ্পত্তি", forcolor = "DarkViolet" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপত্তি মামলার তদন্ত", Uid = "frmInvestigation101_0,আপত্তি মামলার তদন্তের ব্যবস্থা গ্রহণ ও প্রতিবেদন উপস্থাপন", Tag = "আপত্তি মামলার তদন্ত", ToolTip = "আপত্তি মামলার তদন্ত প্রতিবেদন", forcolor = "DarkViolet" });

            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপিল মামলার আবেদন", Uid = "frmApplication101_1,আপিল মামলার আবেদন গ্রহণ", Tag = "আপিল মামলার আবেদন", ToolTip = "আপিল মামলার আবেদন ও নোটিশ" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপিল মামলার নোটিশ", Uid = "frmCaseNotice0_5,আপিল মামলার নোটিশ", Tag = "আপিল মামলার নোটিশ", ToolTip = "আপিল মামলার নোটিশ", forcolor = "DarkViolet" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপিল মামলার শুনানি", Uid = "frmHearingInf101_1,আপিল মামলার মামলার শুনানি গ্রহণ ও নিষ্পত্তি আদেশ প্রদান", Tag = "আপিল মামলার শুনানি", ToolTip = "আপিল মামলার শুনানি ও নিষ্পত্তি" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ আপিল মামলার তদন্ত", Uid = "frmInvestigation101_1,আপিল মামলার তদন্তের ব্যবস্থা গ্রহণ ও প্রতিবেদন উপস্থাপন", Tag = "আপিল মামলার তদন্ত", ToolTip = "আপিল মামলার তদন্ত প্রতিবেদন" });
            mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ মামলার সার্বিক প্রতিবেদন", Uid = "frmAppSumReport101,মামলা সমূহের সার্বিক অবস্থার প্রতিবেদন উপস্থাপন", Tag = "মামলার সার্বিক প্রতিবেদন", ToolTip = "মামলার সার্বিক প্রতিবেদন", forcolor = "Maroon" });
            // mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ দায়েরকৃত মামলার প্রতিবেদন", Uid = "frmTotalCase101_1,দায়েরকৃত মামলার প্রতিবেদন", Tag = "দায়েরকৃত মামলার প্রতিবেদন", ToolTip = "দায়েরকৃত মামলার প্রতিবেদন" });
            // mnug02.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ মামলার সময়কাল নির্ধারণ", Uid = "frmmamlaperiod_01,মামলার সময়কাল নির্ধারণ", Tag = "মামলার সময়কাল নির্ধারণ", ToolTip = "মামলার সময়কাল নির্ধারণ" });
            MenuItemList1a.Add(mnug02);

            CustomClasses.AppMenuItem mnug03 = new CustomClasses.AppMenuItem() { Header = "অ্যাডমিন প্যানেল", Uid = "MenuItemGroup" };
            mnug03.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ ব্যবহারকারীদের অনুমতি প্রদান", Uid = "frmUserConfig1,অ্যাপ্লিকেশন ব্যবহারকারীদের অনুমতি প্রদান", Tag = "ব্যবহারকারীদের অনুমতি", ToolTip = "ব্যবহারকারীদের অনুমতি প্রদান" });
            mnug03.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ কম্পিউটার টার্মিনাল নিবন্ধন", Uid = "frmTerminalConfig1,অ্যাপ্লিকেশন ব্যবহাররের জন্য টার্মিনাল নিবন্ধন", Tag = "টার্মিনাল নিবন্ধন", ToolTip = "টার্মিনাল নিবন্ধন" });
            mnug03.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ জরিপের অগ্রগতির প্রতিবেদন", Uid = "frmDashBoard101,জরিপের অগ্রগতির তথ্য সম্বলিত প্রতিবেদন", Tag = "জরিপের অগ্রগতির প্রতিবেদন", ToolTip = "জরিপের অগ্রগতির তথ্য সম্বলিত প্রতিবেদন" });
            mnug03.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ মামলার প্রাথমিক বিষয়াদি", Uid = "frmAppGeneral101,আপত্তি ও আপিল মামলা সংক্রান্ত প্রাথমিক বিষয়াদি", Tag = "মামলার প্রাথমিক বিষয়াদি", ToolTip = "আপত্তি ও আপিল মামলা সংক্রান্ত প্রাথমিক বিষয়াদি" });

            MenuItemList1a.Add(mnug03);

            CustomClasses.AppMenuItem mnug04 = new CustomClasses.AppMenuItem() { Header = "অ্যাপ্লিকেশন লগ ও বিবিধ", Uid = "MenuItemGroup" };
            mnug04.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ অ্যাপ্লিকেশন লগ পতিবেদন", Uid = "frmUserLogReport1,অ্যাপ্লিকেশন লগ প্রতিবেদন দেখা ও মুদ্রণ", Tag = "লগ পতিবেদন", ToolTip = "অ্যাপ্লিকেশন লগ প্রতিবেদন দেখা" });
            mnug04.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ নেটওয়ার্ক ফাইল ম্যানেজার", Uid = "frmFileManager1,অফিস কর্মকর্তাদের নেটওয়ার্ক ফাইল ম্যানেজমেন্ট ফর্ম", Tag = "ফাইল ম্যানেজার", ToolTip = "নেটওয়ার্ক ফাইল ম্যানেজমেন্ট" });
            mnug04.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ এসএমএস ম্যানেজার", Uid = "ucUtilitySMS101,এসএমএস ইউটিলিটি ম্যানেজমেন্ট", Tag = "এসএমএস ম্যানেজার", ToolTip = "এসএমএস ম্যানেজমেন্ট" });
            mnug04.Items.Add(new CustomClasses.AppMenuItem() { Header = "ᶱ মামলার সময়কাল নির্ধারণ", Uid = "frmmamlaperiod01,মামলার সময়কাল নির্ধারণ", Tag = "মামলার সময়কাল নির্ধারণ", ToolTip = "মামলার সময়কাল নির্ধারণ" });
            MenuItemList1a.Add(mnug04);
            return await Task.FromResult(MenuItemList1a);
        }

        public static async Task<List<CustomClasses.UserInterfaceAuth.uiObjInfo>> GetApiUiObjInfoList()//string AppModuleID) // AppType = "LandSurveyGeneral" / "LandSurveyAdmin"
        {
            var uiObjInfoList = new List<CustomClasses.UserInterfaceAuth.uiObjInfo>();

            #region WPF_Khatian Module
            //if (AppModuleID.ToUpper().Contains("GENERAL"))
            {
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmEntryKhatian101_0", _uitype: "Form", _uidesc: "খানাপুরী-বুঝারত"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmEntryKhatian101_1", _uitype: "Form", _uidesc: "তসদিক স্তর"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmEntryKhatian101_2", _uitype: "Form", _uidesc: "খসড়া প্রকাশনা"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmEntryKhatian101_3", _uitype: "Form", _uidesc: "আপত্তি স্তর"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmEntryKhatian101_4", _uitype: "Form", _uidesc: "আপিল স্তর"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmEntryKhatian101_5", _uitype: "Form", _uidesc: "চূড়ান্ত যাঁচ"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmEntryKhatian101_6", _uitype: "Form", _uidesc: "চূড়ান্ত প্রকাশনা"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmEntryKhatian101_chkStepOver", _uitype: "CheckBox", _uidesc: "-> স্তর পরিবর্তনের বিশেষ ব্যবস্থাপনা"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmEntryKhatian101_chkSpecialEdit", _uitype: "CheckBox", _uidesc: "-> বিশেষ সংশোধন ও ব্যবস্থাপনা"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmEntryKhatian101_chkPermittedKhatList", _uitype: "CheckBox", _uidesc: "-> অনুমতিপ্রাপ্ত খতিয়ান তালিকা নির্বাচন"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmEntryKhatian101_btnKhatListDelete", _uitype: "Button", _uidesc: "-> পুর্নঙ্গ খতিয়ান ডিলিট"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmEntryKhatian201", _uitype: "Form", _uidesc: "শীট ও খতিয়ান বরাদ্দ"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmReportKhatian101", _uitype: "Form", _uidesc: "খতিয়ান বিষয়ক প্রতিবেদন"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmReportKhatian101_cmbOutputOption", _uitype: "ComboBox", _uidesc: "-> মুদ্রণের ধরণ নির্বাচন"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmReportKhatian102", _uitype: "Form", _uidesc: "খতিয়ানের তথ্য অনুসন্ধান"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmReportKhatian102_btnGenerate", _uitype: "Button", _uidesc: "-> খতিয়ান প্রতিবেদন মুদ্রণ "));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmReportKhatian103", _uitype: "Form", _uidesc: "চূড়ান্ত প্রকাশনা খতিয়ান হস্তান্তর"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Khatian", _uicode: "WPF_frmEntryKhSales101", _uitype: "Form", _uidesc: "খতিয়ান প্রতিবেদন বিক্রয়"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Survey", _uicode: "WPF_frmEntryMouMap101", _uitype: "Form", _uidesc: "ম্যাপ ও দাগের তথ্য"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Survey", _uicode: "WPF_frmEntrySurvey101", _uitype: "Form", _uidesc: "জরিপের প্রাথমিক তথ্য গ্রহণ"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Survey", _uicode: "WPF_frmDashBoard101", _uitype: "Form", _uidesc: "জরিপের অগ্রগতির প্রতিবেদন"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmAppGeneral101", _uitype: "Form", _uidesc: "মামলা সংক্রান্ত প্রাথমিক বিষয়াদি"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmApplication101_0", _uitype: "Form", _uidesc: "আপত্তি মামলার আবেদন ও নোটিশ"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmCaseNotice0_4", _uitype: "Form", _uidesc: "আপত্তি মামলার নোটিশ"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmHearingInf101_0", _uitype: "Form", _uidesc: "আপত্তি মামলার শুনানি ও নিষ্পত্তি"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmInvestigation101_0", _uitype: "Form", _uidesc: "আপত্তি মামলার তদন্ত প্রতিবেদন"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmApplication101_1", _uitype: "Form", _uidesc: "আপিল মামলার আবেদন ও নোটিশ"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmCaseNotice0_5", _uitype: "Form", _uidesc: "আপিল মামলার নোটিশ"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmHearingInf101_1", _uitype: "Form", _uidesc: "আপিল মামলার শুনানি ও নিষ্পত্তি"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmInvestigation101_1", _uitype: "Form", _uidesc: "আপিল মামলার তদন্ত প্রতিবেদন"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmAppSumReport101", _uitype: "Form", _uidesc: "মামলা সমূহের সার্বিক প্রতিবেদন"));
                // uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmTotalCase101_1", _uitype: "Form", _uidesc: "দায়েরকৃত মামলার  প্রতিবেদন"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmProgressInfo_01", _uitype: "Form", _uidesc: "মামলার অগ্রগতি তথ্য"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmRegisterInfo_01", _uitype: "Form", _uidesc: "রেজিস্টার সমূহ"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmCase101", _uitype: "Form", _uidesc: "মামলা বরাদ্দ"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmmamlaperiod01", _uitype: "Form", _uidesc: "মামলার সময়কাল নির্ধারণ"));
            }
            #endregion

            #region WPF_General Module
            //if (AppModuleID.ToUpper().Contains("GENERAL"))
            {
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmAreaCodeBook1", _uitype: "Form", _uidesc: "মৌজা অন্তর্ভুক্তিকরণ"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmAreaCodeBook1_chkAdEd", _uitype: "CheckBox", _uidesc: "-> সংযোজন/সংশোধন সুবিধা"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmResCodeBook1", _uitype: "Form", _uidesc: "মানব সম্পদ বিন্যাস"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmResCodeBook1_chkAdEd", _uitype: "CheckBox", _uidesc: "-> সংযোজন/সংশোধন সুবিধা"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmSectCodeBook1", _uitype: "Form", _uidesc: "প্রতিষ্ঠানের দপ্তরসমূহের বিন্যাস"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmSectCodeBook1_chkAdEd", _uitype: "CheckBox", _uidesc: "-> সংযোজন/সংশোধন সুবিধা"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmLUseCodeBook1", _uitype: "Form", _uidesc: "ভূমির জরিপের শ্রেণিবিন্যাস"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmLUseCodeBook1_chkAdEd", _uitype: "CheckBox", _uidesc: "-> সংযোজন/সংশোধন সুবিধা"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmUserConfig1", _uitype: "Form", _uidesc: "ব্যবহারকারীদের অনুমতি প্রদান"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmUserLogReport1", _uitype: "Form", _uidesc: "অ্যাপ্লিকেশন লগ পতিবেদন"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmFileManager1", _uitype: "Form", _uidesc: "নেটওয়ার্ক ফাইল ম্যানেজার"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmUtilitySMS101", _uitype: "Form", _uidesc: "এসএমএস ম্যানেজার"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmTerminalConfig1", _uitype: "Form", _uidesc: "কম্পিউটার টার্মিনাল নিবন্ধন"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmmamlaperiod01", _uitype: "Form", _uidesc: "মামলার সময়কাল নির্ধারণ"));
            }
            #endregion

           
            /*
            #region WPF_General Admin Module
            if (AppModuleID.ToUpper().Contains("ADMIN"))
            {
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmAreaCodeBook1", _uitype: "Form", _uidesc: "মৌজা অন্তর্ভুক্তিকরণ"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmAreaCodeBook1_chkAdEd", _uitype: "CheckBox", _uidesc: "-> সংযোজন/সংশোধন সুবিধা"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmResCodeBook1", _uitype: "Form", _uidesc: "মানব সম্পদ বিন্যাস"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmResCodeBook1_chkAdEd", _uitype: "CheckBox", _uidesc: "-> সংযোজন/সংশোধন সুবিধা"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmSectCodeBook1", _uitype: "Form", _uidesc: "প্রতিষ্ঠানের দপ্তরসমূহের বিন্যাস"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmSectCodeBook1_chkAdEd", _uitype: "CheckBox", _uidesc: "-> সংযোজন/সংশোধন সুবিধা"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmLUseCodeBook1", _uitype: "Form", _uidesc: "ভূমির জরিপের শ্রেণিবিন্যাস"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmLUseCodeBook1_chkAdEd", _uitype: "CheckBox", _uidesc: "-> সংযোজন/সংশোধন সুবিধা"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmUserConfig1", _uitype: "Form", _uidesc: "ব্যবহারকারীদের অনুমতি প্রদান"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmUserLogReport1", _uitype: "Form", _uidesc: "অ্যাপ্লিকেশন লগ পতিবেদন"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmFileManager1", _uitype: "Form", _uidesc: "নেটওয়ার্ক ফাইল ম্যানেজার"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmUtilitySMS101", _uitype: "Form", _uidesc: "এসএমএস ম্যানেজার"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "General", _uicode: "WPF_frmTerminalConfig1", _uitype: "Form", _uidesc: "কম্পিউটার টার্মিনাল নিবন্ধন"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Survey", _uicode: "WPF_frmDashBoard101", _uitype: "Form", _uidesc: "জরিপের অগ্রগতির প্রতিবেদন"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmAppGeneral101", _uitype: "Form", _uidesc: "মামলা সংক্রান্ত প্রাথমিক বিষয়াদি"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmApplication101_0", _uitype: "Form", _uidesc: "আপত্তি মামলার আবেদন ও নোটিশ"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmHearingInf101_0", _uitype: "Form", _uidesc: "আপত্তি মামলার শুনানি ও নিষ্পত্তি"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmInvestigation101_0", _uitype: "Form", _uidesc: "আপত্তি মামলার তদন্ত প্রতিবেদন"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmApplication101_1", _uitype: "Form", _uidesc: "আপিল মামলার আবেদন ও নোটিশ"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmHearingInf101_1", _uitype: "Form", _uidesc: "আপিল মামলার শুনানি ও নিষ্পত্তি"));
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmInvestigation101_1", _uitype: "Form", _uidesc: "আপিল মামলার তদন্ত প্রতিবেদন"));

                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmAppSumReport101", _uitype: "Form", _uidesc: "মামলা সমূহের সার্বিক প্রতিবেদন"));
                // uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmTotalCase101_1", _uitype: "Form", _uidesc: "দায়েরকৃত মামলার প্রতিবেদন"));//রায়হান ২৮০৭২৪
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmProgressInfo_01", _uitype: "Form", _uidesc: "মামলার অগ্রগতি তথ্য "));//রায়হান ১২১০২৪
                uiObjInfoList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: "Case3031", _uicode: "WPF_frmmamlaperiod01", _uitype: "Form", _uidesc: "মামলার সময়কাল নির্ধারণ"));
            }
           
            #endregion
            */

            int i = 0;
            int j = 0;
            //string[] k = { "0", "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z" };
            string[] k = { "  ", "ক", "খ", "গ", "ঘ", "ঙ", "চ", "ছ", "জ", "ঝ", "ঞ", "ট", "ঠ", "ড", "ঢ", "ণ", "ত", "থ", "দ", "ধ", "ন", "প", "ফ", "ব", "ভ", "ম", "য" };
            foreach (CustomClasses.UserInterfaceAuth.uiObjInfo item in uiObjInfoList)
            {
                if (item.uidesc.Substring(0, 1) != "-")
                {
                    ++i;
                    j = 0;
                }
                else
                {
                    j++;
                }
                item.slnum = i.ToString("00") + "." + k[j];
                item.fontbold = item.uidesc.Substring(0, 1) == "-" ? "Normal" : item.fontbold;
            }
            return await Task.FromResult(uiObjInfoList);
        }

        private static async Task<DataSet> ApiShowHideConfigurationOptions(CustomClasses.DlrsApiAccParms pap1a, DlrsApiCustomConfigInfo config1)
        {
            var uiModuleList = new List<CustomClasses.UserInterfaceAuth.uiObjInfo>();
            var uiObjList = new List<CustomClasses.UserInterfaceAuth.uiObjInfo>();
            DataSet dsReturn1b = new DataSet();
            try
            {
                string zonecode1 = pap1a.ComCod;
                string _hccode1 = pap1a.parm01;
                string _signinnam = pap1a.parm02;


                var uiObjList1 = await DlrsApiCustomFuns.GetApiUiObjInfoList();// config1.AppModuleID);
                var AppFormsListCfg = await DlrsApiCustomFuns.ApiFormsList();// config1.AppModuleID);
                var AppMenuItemListCfg = await GetApiCommonMenuItemList("LandSurveyGeneral");//config1.AppModuleID);

                List<string> MenuUidList1 = new List<string>();
                foreach (CustomClasses.AppMenuItem mnu1 in AppMenuItemListCfg)
                    foreach (CustomClasses.AppMenuItem mnu2 in mnu1.Items)
                        MenuUidList1.Add(mnu2.Uid.Split(',')[0]);

                uiObjList.Clear();
                var SignedInUserAuthListCfg = new List<CustomClasses.UserInterfaceAuth.uiObjSignInAuth>();

                if (_hccode1 == "950600801001" || _hccode1 == "950600801002")
                {
                    foreach (CustomClasses.UserInterfaceAuth.uiObjInfo item in uiObjList1)
                    {
                        SignedInUserAuthListCfg.Add(new CustomClasses.UserInterfaceAuth.uiObjSignInAuth() { moduleid = item.moduleid, uicode = item.uicode, objallow = true });
                    }
                }
                else
                {
                    if (zonecode1 == "0000" && config1.AppModuleID.ToUpper().Contains("ADMIN"))
                    {
                        SignedInUserAuthListCfg = CustomBaseInfo.SignedInUserAuthList.CopyList();
                    }
                    else
                    {
                        var SignedInUserAuthList1 = await GetSignedInUserAuthList(zonecode1, _signinnam);

                        if (SignedInUserAuthList1.Count == 0)
                        {
                            foreach (CustomClasses.UserInterfaceAuth.uiObjInfo item in uiObjList1)
                                SignedInUserAuthListCfg.Add(new CustomClasses.UserInterfaceAuth.uiObjSignInAuth() { moduleid = item.moduleid, uicode = item.uicode, objallow = true });
                        }
                        else
                            SignedInUserAuthListCfg = SignedInUserAuthList1.CopyList();
                    }
                }


                foreach (CustomClasses.UserInterfaceAuth.uiObjInfo item in uiObjList1)
                {
                    var LoggedUserAuthList1 = SignedInUserAuthListCfg.FindAll(x => x.uicode == item.uicode);
                    string[] cod1 = item.uicode.Substring(4).Split('_');
                    string cod2 = cod1[0].Substring(cod1[0].IndexOf('.') + 1);
                    bool IsMenueExist1 = (MenuUidList1.FindAll(x => x.Contains(cod2)).Count > 0);
                    if (LoggedUserAuthList1.Count > 0 && IsMenueExist1)
                    {
                        uiObjList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_slnum: item.slnum, _moduleid: item.moduleid, _uicode: item.uicode,
                                          _uitype: item.uitype, _uidesc: item.uidesc, _objallow: item.objallow, _fontbold: item.fontbold));
                    }
                }

                if (!(_hccode1 == "950600801001" || _hccode1 == "950600801002"))
                    uiObjList = uiObjList.FindAll(x => !x.uicode.Contains("frmUserConfig1")).ToList();

                uiModuleList.Clear();
                string module1 = "XXXXXXXXXX";
                int slnum1 = 0;
                foreach (CustomClasses.UserInterfaceAuth.uiObjInfo item in uiObjList)
                {
                    if (module1 != item.moduleid)
                    {
                        module1 = item.moduleid;
                        List<string> frmMod1 = AppFormsListCfg.FindAll(x => x.Contains(module1)); // CustomBaseInfo.AppFormsList.FindAll(x => x.Contains(module1));
                        if (frmMod1.Count > 0)
                        {
                            slnum1++;
                            uiModuleList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_slnum: slnum1.ToString("#") + ".", _moduleid: module1, _objallow: true));
                        }
                    }
                }

            }
            catch (Exception exp)
            {
                uiModuleList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo() { slnum = "01", moduleid = "Test-Message", uidesc = exp.Message });
                uiObjList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo() { slnum = "01", moduleid = "Test-Message", uidesc = exp.Message });
            }

            DataTable tblModuleList1 = CustomFunctions.ListToDataTable(uiModuleList);
            tblModuleList1.TableName = "ModuleList1";
            dsReturn1b.Tables.Add(tblModuleList1);

            DataTable tbluiObjList1 = CustomFunctions.ListToDataTable(uiObjList);
            tbluiObjList1.TableName = "uiObjList1";
            dsReturn1b.Tables.Add(tbluiObjList1);
            return await Task.FromResult(dsReturn1b);
        }


        private static async Task<List<CustomClasses.UserInterfaceAuth.uiObjSignInAuth>> GetSignedInUserAuthList(string zonecode1, string _signinnam)
        {
            var lsit1 = new List<CustomClasses.UserInterfaceAuth.uiObjSignInAuth>();
            try
            {
                var pap1x = new CustomClasses.DlrsApiAccParms()
                {
                    ComCod = zonecode1,
                    DbName = "DLRSLSINF_0000SYSDB",
                    ProcName = "dbo.SYS_SP_LIS_REPORT_CODEBOOK_01",
                    ProcID = "SYS_USEROBJECTINF01",
                    parm01 = _signinnam
                };

                DataSet ds1 = await Task.Run(() => new DlrsApiDataService(pap1a: pap1x).GetDataSet());
                if (ds1.Tables[0].Rows.Count == 0)
                    return await Task.FromResult(lsit1);

                string _comcod1 = ds1.Tables[0].Rows[0]["comcod"].ToString().Trim();
                string _hccode1 = ds1.Tables[0].Rows[0]["rescode"].ToString().Trim();

                string xmlbytostring1 = (System.Text.ASCIIEncoding.Default.GetString((byte[])(ds1.Tables[1].Rows[0]["perdesc"])));
                char[] xmlDSArray1 = xmlbytostring1.ToCharArray().Reverse().ToArray();
                string xmlDS = new string(xmlDSArray1);
                DataSet ds1a = new DataSet();
                System.IO.StringReader xmlSR = new System.IO.StringReader(xmlDS);
                ds1a.ReadXml(xmlSR);
                string _comcod2 = ds1a.Tables[1].Rows[0]["comcod"].ToString().Trim();
                string _rescode2 = ds1a.Tables[1].Rows[0]["rescode"].ToString().Trim();
                if (!(_comcod1 == _comcod2 && _hccode1 == _rescode2))
                    return await Task.FromResult(lsit1);

                DataView dv1 = ds1a.Tables[0].DefaultView;
                dv1.RowFilter = ("objallow=True");
                DataTable tbl1 = dv1.ToTable();
                if (tbl1.Rows.Count == 0)
                    return await Task.FromResult(lsit1);

                lsit1 = tbl1.DataTableToList<CustomClasses.UserInterfaceAuth.uiObjSignInAuth>();

            }
            catch (Exception exp)
            {
                lsit1.Add(new CustomClasses.UserInterfaceAuth.uiObjSignInAuth() { moduleid = exp.Message + " - AAA", objallow = false, uicode = "BBBB" });
            }
            return await Task.FromResult(lsit1);
        }

        public static async Task<bool> UpdateMobileSMSInfo(string msgbyid1 = "000000000000", string msgses1 = "", string msgtrm1 = "", string msgsendto1 = "",
     string msgref1 = "", string msgbody1 = "", string smstag1 = "")
        {
            try
            {
                string pnNo1 = msgsendto1;  // this.txtPhone1.Text.Trim();// "01817008825";
                string msgbody1a = msgbody1;// this.txtSMS1.Text.Trim();// "Hello Test";
                string smstag = smstag1;
                string ApiUrl = "";
                //      string[] zids = { "4103", "4105", "4111", "4116", "4121", "4126", "4131", "4136", "4141", "4146", "4151", "4156", "4166", "4171",
                //      "4176", "4181", "4186", "4191", "4198" };
                switch (CustomBaseInfo.AppComCode)
                {
                    case "4103": // ZSO DLRS PRESS with MUSK
                    case "4105": // ZSO DHAKA with MUSK
                                 //ApiUrl = "https://portal.adnsms.com/api/v1/send-sms/?api_key=KEY-bqul0cn04gsbwg7goa1ppp1gyw7582o4&api_secret=iYbx1pSl5UTl!u1b&message_type=TEXT&isPromotional=0&request_type=SiNGLE_SMS&mobile=[MOBNUM]&message_body=";
                                 //break;
                    case "4111": // ZSO CHATTAGRAM with MUSK DGDLRS
                    case "4116": // ZSO CUMILLA with MUSK DGDLRS
                    case "4121": // ZSO NOAKHALI with MUSK DGDLRS
                    case "4126": // ZSO RAJSHAHI with MUSK DGDLRS
                    case "4131": // ZSO BOGURA with MUSK DGDLRS
                    case "4136": // ZSO BARISAL with MUSK DGDLRS
                    case "4141": // ZSO KHULNA with MUSK DGDLRS           
                    case "4146": // ZSO SYLHET with MUSK DGDLRS
                    case "4151": // ZSO DINAJPUR with MUSK DGDLRS
                    case "4156": // ZSO PABNA with MUSK DGDLRS
                    case "4161": // ZSO PATUAKHALI with MUSK DGDLRS
                    case "4166": // ZSO JESSORE with MUSK DGDLRS
                    case "4171": // ZSO MYMENSHIGH with MUSK DGDLRS
                    case "4176": // ZSO JAMALPUR with MUSK DGDLRS
                    case "4181": // ZSO TANGAIL with MUSK DGDLRS
                    case "4186": // ZSO RANGPUR with MUSK DGDLRS
                    case "4191": // ZSO FARIDPUR with MUSK DGDLRS
                    case "4198": // ZSO DEARA with MUSK DGDLRS
                        ApiUrl = "http://103.177.125.106:7788/sendtext?apikey=9a892d6365eb4ad9&secretkey=f62532d8&callerID=Diara%20Dhaka&toUser=[MOBNUM]&messageContent=";
                        //ApiUrl = "https://portal.adnsms.com/api/v1/send-sms?api_key=KEY-kva1thbgms2nwmujj807ju97low7tk5v&api_secret=TLpYCWXXqY$$lPyx&message_type=TEXT&isPromotional=0&request_type=SiNGLE_SMS&mobile=[MOBNUM]&message_body=";

                        //ApiUrl = "https://portal.adnsms.com/api/v1/send-sms/?api_key=KEY-bqul0cn04gsbwg7goa1ppp1gyw7582o4&api_secret=iYbx1pSl5UTl!u1b&message_type=TEXT&isPromotional=0&request_type=SiNGLE_SMS&mobile=[MOBNUM]&message_body=";                        
                        break;

                    default: // Non Musking of ZSO DHAKA 
                        ApiUrl = "https://portal.adnsms.com/api/v1/send-sms/?api_key=KEY-uuiaasy10np3bznmyvbok6tpfdhoxt0m&api_secret=6k!8QYEYYP27GpSj&message_type=TEXT&isPromotional=0&request_type=SiNGLE_SMS&mobile=[MOBNUM]&message_body=";
                        break;
                }
                //      string[] zids = { "4105", "4111", "4116", "4121", "4126", "4131", "4136", "4141", "4146", "4151", "4156", "4166", "4171", "4176", "4181", "4186", "4191", "4198" };
                string ApiUrl2 = ApiUrl.Replace("[MOBNUM]", pnNo1) + msgbody1a + (smstag.Trim().Length > 0 ? "\n\n" : "") + smstag.Trim();
                HttpWebRequest myReq = (HttpWebRequest)WebRequest.Create(ApiUrl2);
                HttpWebResponse myResp = (HttpWebResponse)myReq.GetResponse();
                System.IO.StreamReader respStreamReader = new System.IO.StreamReader(myResp.GetResponseStream());
                string responseString = respStreamReader.ReadToEnd();
                //string responseString = respStreamReader.ReadLine();
                respStreamReader.Close();
                myResp.Close();

                var data = (JObject)JsonConvert.DeserializeObject(responseString);
                string msgstatus1 = "";
                if (ApiUrl.Contains("103.177.125.106:7788")) // if(ApiUrl.Contains("188.138.41.146:7788"))
                    msgstatus1 = (data["Text"].Value<string>().Trim() == "ACCEPTD" ? "SUCCESS" : "FAILED");
                else
                    msgstatus1 = data["api_response_message"].Value<string>();

                if (CustomBaseInfo.SignedInUserList != null)
                {
                    msgbyid1 = (msgbyid1 == "000000000000" ? CustomBaseInfo.SignedInUserList[0].rescode : msgbyid1);
                    msgses1 = (msgses1.Length == 0 ? CustomBaseInfo.SignedInUserList[0].sessionid : msgses1);
                    msgtrm1 = (msgtrm1.Length == 0 ? CustomBaseInfo.SignedInUserList[0].terminalid : msgtrm1);
                }
                msgtrm1 = (msgtrm1.Trim().Length == 0 ? Environment.MachineName.ToString().Trim().ToUpper() : msgtrm1);
                msgses1 = (msgses1.Trim().Length == 0 ? "[NONE]" : msgses1);
            }
            catch (Exception exp)
            {
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }
    }
}
