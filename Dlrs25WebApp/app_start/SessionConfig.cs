using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Dlrs06AppUil;
using Dlrs00EntityLib;
using System.Collections.Generic;

namespace Dlrs25WebApp.App_Start
{
    public class AspSession
    {
        private const string SessionKey = "__AppWebSession__";

        public static AspSession GetCurrent(HttpContext httpContext)
        {
            var sessionData = httpContext.Session.GetString(SessionKey);

            if (string.IsNullOrEmpty(sessionData))
            {
                var newSession = new AspSession();
                httpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(newSession));
                return newSession;
            }

            return JsonSerializer.Deserialize<AspSession>(sessionData) ?? new AspSession();
        }

        public static void SaveCurrent(HttpContext httpContext, AspSession session)
        {
            httpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(session));
        }

        // -- Your fields --
        public string AppComCode { get; set; } = CustomBaseInfo.AppComCode;
        public string AppTerminalSlNo { get; set; } = "";
        public string AppTerminalName { get; set; } = "";
        public string AppTerminalsDes { get; set; } = "";
        public string AppSysDbName { get; set; } = "DLRSLSINF_0000SYSDB";
        public string AppDbName { get; set; } = "DLRSLSINF_0000SYSDB";
        public string AppRuntimeMode { get; set; } = "Integrated";
        public int AppUserLogLevel { get; set; } = 9;

        public List<CustomClasses.AllZoneInfCodeBook> AllZoneInfList { get; set; }
        public List<CustomClasses.CompInfCodeBook> CompInfList { get; set; }
        public List<CustomClasses.DatabaseErrorInfo> DatabaseErrorInfoList { get; set; }
        public List<CustomClasses.SignInInfo> SignedInUserList { get; set; }
        public List<CustomClasses.UserInterfaceAuth.uiObjSignInAuth> SignedInUserAuthList { get; set; }
        public List<CustomReportClasses.RptSurveyInfo01> SurveyInfList { get; set; }
        public List<string> AppFormsList { get; set; }
        public List<CustomClasses.ResInfCodeBook> StaffList { get; set; }
        public List<CustomViewClasses.AreaListViewItem> DivisionAreaList { get; set; }
        public List<CustomViewClasses.AreaListViewItem> DistrictAreaList { get; set; }
        public List<CustomViewClasses.AreaListViewItem> ThanaAreaList { get; set; }
        public List<CustomViewClasses.LandTypeListViewItem> LandTypeCategoryList { get; set; }
        public List<CustomReportClasses.RptLandUseList1> LandUseCategoryList { get; set; }
    }
}
