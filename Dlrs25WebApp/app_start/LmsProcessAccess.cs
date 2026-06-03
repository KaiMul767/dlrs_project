using Dlrs00EntityLib;
using Dlrs06AppUil;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Dlrs25WebApp.App_Start;
using Dlrs25WebApp.Controllers;

namespace Dlrs25WebApp.App_Start
{
    public  class LmsProcessAccess
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly uimLisGeneral _uimGen1 = new uimLisGeneral();
        private AspSession Session => _httpContextAccessor.HttpContext.Session.GetObject<AspSession>("__AppWebSession__");

        public LmsProcessAccess(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string FindDbName()
        {
            return Session.AppRuntimeMode == "Integrated" ? Session.AppSysDbName : Session.AppDbName;
        }


        public async Task<List<CustomViewClasses.AreaListViewItem>> GetDivisionDistrictThanaList()
        {
            var session = Session;
            var pap1 = _uimGen1.SetParamAreaInfCodeBook(session.AppComCode, "%", "1");

            if (FindDbName() == session.AppSysDbName)
                pap1 = _uimGen1.SetParamSysAreaInfCodeBook(session.AppComCode, "%", "1");

            string json = await WebProcessClass.GetDlrsAppJsonData(pap1);
            var areaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(json, "Table");
            return areaList; 
        }


        public async Task<List<CustomClasses.AllZoneInfCodeBook>> GetAllZoneList()
        {
            var session = Session;
            if (session.AllZoneInfList == null)
            {
                var pap1 = _uimGen1.SetParamSysAllZoneCodeBook(session.AppComCode, CustomBaseInfo.VersionType, CustomBaseInfo.AppVersion);
                string json = await WebProcessClass.GetDlrsAppJsonData(pap1);

                if (json == null) return null;

                var zones = CustomFunctions.JsonStringToList<CustomClasses.AllZoneInfCodeBook>(json, "Table");
                session.AllZoneInfList = zones;
                _httpContextAccessor.HttpContext.Session.SetObject("__AppWebSession__", session); // Save back updated session
            }
            return session.AllZoneInfList;
        }
    }
}
