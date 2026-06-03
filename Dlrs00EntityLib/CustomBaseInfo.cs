using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Dlrs00EntityLib
{
    public static class CustomBaseInfo
    {
        public static string AppTitle = "অনলাইন ভূমি রেকর্ড ও জরিপ ব্যবস্থাপনা পদ্ধতি";
        public static string AppVersion = "";
        public static string AppModuleID = "";
        public static string AppVerifyType = "";
        public static string AppComCode = "0000";
        public static string AppZoneName = "";
        public static string VersionType = "0"; // Development & Testing Version (1 for Development & Testing) (0 from Published Version)               

        public static string AppLocalDocsPath = @"C:\Temps\";  // @"C:\Temps\DlrsFiles\DlrsMaps\Map_";
        public static string AppCloudDocsPath = "";

        public static string AppTerminalSlNo = "";
        public static string AppTerminalName = "";
        public static string AppTerminalsDes = "";

        public static string AppPublicIP = "";
        public static string AppGeoLocation = "";
        public static string AppGeoNearAddress = "";
        public static string AppGeoAdvLocation = "";

        public static string AppSysDbName = "";
        public static string AppDbName = "";
        public static string AppCaseSysDbName = "";


        public static string AppRuntimeMode = "Integrated"; //"Individual"

        public static readonly int AppUserLogLevel = 9; // 0 - No Log, 1, 2, 3, 4, 5, 6, 7 8, 9 - Full Log

        public static List<CustomClasses.AllZoneInfCodeBook> AllZoneInfList;             // All Zone List
        public static List<CustomClasses.CompInfCodeBook> CompInfList;                   // User Company, Branches and Department List 
        public static List<CustomClasses.AppVersionInfo> AppVersionList;                 // Application Version Control Information List
        public static List<CustomClasses.AppDocsUrlInfo> AppDocsUrlList;                 // Application Documents URL Information List
        public static List<CustomClasses.DatabaseErrorInfo> DatabaseErrorInfoList;       // Back-End Database and Communication Relates Error List
        public static List<CustomClasses.SignInInfo> SignedInUserList;                  // Application User List from User Information Code Book (Sub-Set of Resource Code Book)
        public static List<CustomClasses.UserInterfaceAuth.uiObjSignInAuth> SignedInUserAuthList;  // Application User List from User Information Code Book (Sub-Set of Resource Code Book)
        public static List<CustomClasses.OutputOptions> OutputOptionsList;
        public static List<string> AppFormsList;
        public static List<CustomClasses.AppMenuItem> AppMenuItemList;
        public static List<CustomClasses.ResInfCodeBook> StaffList;
        public static List<CustomClasses.MenuItemClass> TreeMenuItemList1 = new List<CustomClasses.MenuItemClass>();

        public static List<CustomClasses.TerminalComponent> TerminalComponentList1 = new List<CustomClasses.TerminalComponent>();

        public static bool ClientSMSActive = false;
        public static string SupportCellNo1 = "01819610755"; // Rubel
        public static string SupportCellNo2 = "01750770014"; //"01927825079"; // Shuvo

        public static HttpClient DlrsApiClient = new HttpClient() { Timeout = TimeSpan.FromMinutes(10) };
        public static CustomClasses.JwtTokenInfo? ApiToken;
        public static string IpnEndpoint = "https://settlement.gov.bd/DlrsMiniAPI24/api/IpnConfirmation";

        public static void ConnectApi()
        {
            // CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("http://localhost:5092/api/"); // For Local Testing

            //CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("http://192.168.0.16:9021/api/"); //TASDESK7 For SMS
            //CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("http://192.168.0.16:9022/api/"); //TASDESK7   For QRCode
            //CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("http://192.168.0.16:9023/api/"); //TASDESK7   For Website
            //CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("http://192.168.0.152:8024/api/"); //TASDESK7
            //CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("http://103.159.73.219:8024/api/"); // TASDESK11
            //CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("http://103.48.19.220:8034/api/");

            //CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("https://settlement.gov.bd/DlrsAPI25Gen/api/");

           //CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("http://103.159.73.219:8033/DlrsAPI2025WEB/api/");

            CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("http://103.159.73.219:8033/DlrsAPI2025SMS/api/");

            //CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("http://103.159.73.219:8033/DlrsAPI2025QRC/api/");

            //CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("http://202.125.69.22:8033/DlrsAPI2025WEB/api/");

            //CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("http://localhost:5092/api/");

            //CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("https://settlement.gov.bd/DlrsAPI2025SMS/api/");  // For SMS
            //CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("https://settlement.gov.bd/DlrsAPI2025QRC/api/");  // For QRCode
            // CustomBaseInfo.DlrsApiClient.BaseAddress = new Uri("https://settlement.gov.bd/DlrsAPI2025WEB/api/");    // For Website

            CustomBaseInfo.DlrsApiClient.DefaultRequestHeaders.Accept.Clear();
            CustomBaseInfo.DlrsApiClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }
        public static async Task<List<string>> GetDlrsApiZoneList(string ZoneKey1)
        {
            if (CustomBaseInfo.DlrsApiClient.BaseAddress == null)
                CustomBaseInfo.ConnectApi();

            var Zonelist1 = new List<string>();
            try
            {
                var zonekey1 = new CustomClasses.ZoneKeyInfo();
                zonekey1.ZoneKey = ZoneKey1;
                var result = await CustomBaseInfo.DlrsApiClient.PostAsJsonAsync("DlrsZoneList", zonekey1);
                result.EnsureSuccessStatusCode();
                if (result.IsSuccessStatusCode)
                {
                    try
                    {
                        string Zones1 = await result.Content.ReadAsStringAsync();
                        Zonelist1 = JsonConvert.DeserializeObject<List<string>>(Zones1);
                    }
                    catch (Exception exp)
                    {

                    }
                }
            }
            catch (Exception exp)
            {
            }
            return await Task.FromResult(Zonelist1);
        }
        public static async Task<string> GetApiToken(string _userId1 = "", string _password1 = "", string _zoneKey1 = "")
        {
            string msg1 = "Successful";
            try
            {
                var jwtoken1 = new CustomClasses.JwtTokenUser()
                {
                    UserId = _userId1 + "," + _zoneKey1 + "," + CustomBaseInfo.AppComCode + "," + CustomBaseInfo.AppTerminalSlNo,
                    Password = _password1
                };
                //---------- To Test Token Expiry
                if (CustomBaseInfo.SignedInUserList != null && CustomBaseInfo.ApiToken.expirytime <= DateTime.UtcNow)
                {
                    if (_password1 == CustomBaseInfo.ApiToken.Password && _zoneKey1 == CustomBaseInfo.SignedInUserList[0].sessionid)
                    {
                        int x = 5;
                        return await Task.FromResult("Error Occured Due to Token Expiry -- Hafiz");
                    }
                }
                var result = await CustomBaseInfo.DlrsApiClient.PostAsJsonAsync("DlrsJwt", jwtoken1);
                result.EnsureSuccessStatusCode();
                if (result.IsSuccessStatusCode)
                {
                    try
                    {
                        string tokenjson1 = await result.Content.ReadAsStringAsync();
                        CustomBaseInfo.ApiToken = JsonConvert.DeserializeObject<CustomClasses.JwtTokenInfo>(tokenjson1);
                        msg1 = CustomBaseInfo.ApiToken.tokenmsg;
                    }
                    catch (Exception exp)
                    {
                        msg1 = "ApiToken Creation Error Occurred " + exp.Message;
                        //WpfProcessClass.ShowCatchErrorMessage("ApiToken: 001", exp);
                    }
                }
            }
            catch (Exception exp)
            {
                msg1 = "Connection Error while creation ApiToken";
            }
            return await Task.FromResult(msg1);
        }
    }
}
