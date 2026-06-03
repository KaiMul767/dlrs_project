using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs25WebApp.App_Start;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace Dlrs25WebApp.Controllers
{
    public class MapController : Controller
    {
        public LmsProcessAccess _processAccess;
        public MapController(LmsProcessAccess processAccess)
        {
            _processAccess = processAccess;
        }

        private static uimLisGeneral uimGen1 = new uimLisGeneral();
        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();
        private uimLscCase3031 uimLsc1 = new uimLscCase3031();
        public IActionResult MapSearch()
        {
            return View();
        }

        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> GetDivisionList()
        {
            var session = AspSession.GetCurrent(HttpContext);
            session.AppComCode = "0000";
            AspSession.SaveCurrent(HttpContext, session);
            var lst1 = await _processAccess.GetDivisionDistrictThanaList();
            return Json(lst1);
        }

        [HttpPost]
        public async Task<IActionResult> GetallBoundaryJson(string unitcode)
        {
            if (string.IsNullOrEmpty(unitcode))
            {
                return Json(new { success = false, message = "Division ID is required." });
            }          

            var pap1 = uimLinf1.Setboundary("0000", unitcode);
            string json = await WebProcessClass.GetDlrsAppJsonData(pap1);
            var areaList = CustomFunctions.JsonStringToList<CustomViewClasses.boundarydata>(json, "Table");

            //if (areaList == null || string.IsNullOrWhiteSpace(areaList[0].boundary))
            //{
            //    return Json(new { success = false, message = "Boundary not found for this division." });
            //}
            
            string boundaryGeoJson = areaList[0].boundary;

            // If XML, try to parse
            if (boundaryGeoJson.Trim().StartsWith("<"))
            {
                try
                {
                    XDocument xdoc = XDocument.Parse(boundaryGeoJson);
                    string extractedJson = xdoc.Descendants("area_gsn").FirstOrDefault()?.Value;

                    if (string.IsNullOrWhiteSpace(extractedJson))
                    {
                        return Json(new { success = false, message = "Error parsing division XML boundary." });
                    }

                    boundaryGeoJson = extractedJson;
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = "Error parsing division XML: " + ex.Message });
                }
            }

            // Validate final GeoJSON structure
            //if (!boundaryGeoJson.Trim().StartsWith("{"))
            //{
            //    return Json(new { success = false, message = "Invalid division boundary data format." });
            //}

            return Json(new { success = true, geoJson = boundaryGeoJson });
        }

        [HttpPost]
        public async Task<JsonResult> AdminLogin(CustomClasses.GPublicUserInfoForMap01 model)
        {
            if (string.IsNullOrEmpty(model.usrcomcode))
            {
                return Json(new { success = false, message = "অনুমোদিত জোন নির্বাচন করুন !" });
            }
            if (string.IsNullOrEmpty(model.usrname) || string.IsNullOrEmpty(model.usrpwd) || string.IsNullOrEmpty(model.usrcomcode))
            {
                return Json(new { success = false, message = "ইউজার নাম/পাসওয়ার্ড ভুল" });
            }

            string userName = model.usrname;
            string userPassword = model.usrpwd;
            string userComcod = model.usrcomcode ?? " ";
         
            var uimGen1 = new uimLisGeneral();
            CustomClasses.DlrsApiAccParms pap1 = uimGen1.SetParamAppUserList(userComcod, userName);
      
            string JsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                return Json(new { success = false, message = "অনুগ্রহ করে পুনরায় সঠিক তথ্য দিন !" });
            }
            string SignInName = userName.ToUpper();
            string hashPass = CustomFunctions.EncodePassword(SignInName + model.usrpwd);
            var SignedInUserInfoList1 = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.AppUserList>(JsonDs1a, "Table");

            if (SignedInUserInfoList1.Count > 0 && SignedInUserInfoList1[0].userpass == hashPass)
            {
                HttpContext.Session.SetString("isLoggedIn", "true");  // Store login state in session
                return Json(new { success = true });
            }

            return Json(new { success = false, message = "ইউজার নাম/পাসওয়ার্ড ভুল" });
        }

        public ActionResult AdminLogout()
        {
            HttpContext.Session.Clear();

            // If needed, clear TempData
            TempData.Clear();

            // Optional: set TempData value (if needed for notification or other purpose)
            TempData["isOk"] = false;

            // Redirect to Map controller's mapsearch action
            return RedirectToAction("MapSearch", "Map");
        }


        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> getdistrictlistdivisionwise(string divid)
        {
            var session = AspSession.GetCurrent(HttpContext);
            session.AppComCode = "0000";
            AspSession.SaveCurrent(HttpContext, session);


            //todo: need not fetch again but get from session which set from get division list 
            CustomClasses.DlrsApiAccParms pap2 = uimGen1.SetParamAreaInfCodeBook(session.AppComCode, divid.Substring(0, 2), "2"); //manually given 02 2nd param change 
            if (_processAccess.FindDbName() == session.AppSysDbName)
                pap2 = uimGen1.SetParamSysAreaInfCodeBook(session.AppComCode, divid.Substring(0, 2), "2");
            //dataset ds2 = lmsprocessaccess.getlmsdataset(pap1: pap2, dbname: LmsProcessAccess.FindDbName());
            string ds2 = await WebProcessClass.GetDlrsAppJsonData(pap1: pap2);

            List<CustomViewClasses.AreaListViewItem> lst1 = new List<CustomViewClasses.AreaListViewItem>();

            if (ds2 != null)
                lst1 = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(ds2, "Table");
            //lst1 = lst1.FindAll(x => x.comcod != "4198").ToList();
            return Json(lst1);
        }




    }
}
