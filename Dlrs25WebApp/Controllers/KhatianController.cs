using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs12RptKhatianLib;
using Dlrs12RptKhatianLib.LandInfo;
using Dlrs14RptCaseLib;
using Dlrs25WebApp.app_start;
using Dlrs25WebApp.App_Start;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Reporting.NETCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using System.Web.Services;
using System.Xml;
using System.Xml.Linq;
using Windows.ApplicationModel.Payments;
using static Dlrs00EntityLib.CustomBaseInfo;
using static Dlrs00EntityLib.CustomClasses;
using static Dlrs00EntityLib.CustomReportClasses;
using static Dlrs00EntityLib.CustomViewClasses;
using DataSet = System.Data.DataSet;
using JsonResult = Microsoft.AspNetCore.Mvc.JsonResult;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;  // For reading existing PDFs
using PdfSharp.Drawing; // For drawing graphics on PDFs (optional)



namespace Dlrs25WebApp.Controllers
{
    public class KhatianController : Microsoft.AspNetCore.Mvc.Controller
    {
        public LmsProcessAccess _processAccess;
        private readonly IWebHostEnvironment _env;
        private readonly EmailService _emailService;
        private readonly IConfiguration _config;

        public KhatianController(LmsProcessAccess processAccess, IWebHostEnvironment env, EmailService emailService, IConfiguration config)
        {
            _processAccess = processAccess;
            _env = env;
            _emailService = emailService;
            _config = config;
        }
        private static uimLisGeneral uimGen1 = new uimLisGeneral();
        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();
        private uimLscCase3031 uimLsc1 = new uimLscCase3031();
        private string rsnum1;
        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();
        private List<CustomViewClasses.AreaListViewItem> SurveyThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomClasses.AllZoneInfCodeBook> AllZoneInfList = new List<CustomClasses.AllZoneInfCodeBook>();
        private List<CustomClasses.ThanaMouzaStatusInfo> ThanaMouzaStatusList = new List<CustomClasses.ThanaMouzaStatusInfo>();
        private List<CustomClasses.ThanaMouzaStatusInfoMap01> ThanaMouzaStatusListMap = new List<CustomClasses.ThanaMouzaStatusInfoMap01>();
        private List<CustomClasses.Shetinfolist> shetinfolistMap = new List<CustomClasses.Shetinfolist>();


        public IActionResult Index()
        {
            return View("Search");
        }

        public IActionResult Search()
        {
            return View();
        }

        public IActionResult Sales()
        {
            return View("Search");
        }

        //public IActionResult payment01()
        //{
        //    return View();
        //}
        public IActionResult paymentCancel()
        {
            return View();
        }
        public IActionResult paymentFailed()
        {
            return View();
        }
        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> GetAllZonesInfoList()
        {
            //AppBasicInfo.CompInfList = new List<AppEntityGeneral.CompInfCodeBook>(); // Temporary Addedd

           CustomClasses.DlrsApiAccParms pap1 = uimGen1.SetParamSysAllZoneCodeBook(CustomBaseInfo.AppComCode,CustomBaseInfo.VersionType,CustomBaseInfo.AppVersion);
            string JsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return null;

            this.AllZoneInfList = CustomFunctions.JsonStringToList<CustomClasses.AllZoneInfCodeBook>(JsonDs1a, "Table");
            return Json(AllZoneInfList);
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


        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> GetDistricList1(string zoneid1) //public JsonResult GetDivisionList()
        {
            CustomClasses.DlrsApiAccParms pap2 = uimGen1.SetParamSysAreaInfCodeBook(zoneid1, "%", "2");

            string JsonDs1b = await WebProcessClass.GetDlrsAppJsonData(pap2);
            if (JsonDs1b == null)
                return null;

            var DistrictAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1b, "Table");
            return Json(DistrictAreaList);

        }

        //mridul 6/12/23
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

        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> VerifyDate(string unitcode, string casetype, string todayDateTime)
        {
            try
            {

                var session = AspSession.GetCurrent(HttpContext);
                session.AppComCode = "0000";
                AspSession.SaveCurrent(HttpContext, session);
                CustomClasses.DlrsApiAccParms pap1 = uimLsc1.setverifydate(
                    session.AppComCode, unitcode, casetype, todayDateTime
                );


                string ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1: pap1);

                if (string.IsNullOrEmpty(ds1))
                {
                    return Json(new { permissionDate = "56761676" });//for data not fuond
                }


                var response = JsonConvert.DeserializeObject<dynamic>(ds1);

                if (response != null && response.Table != null)
                {

                    if (DateTime.TryParse(todayDateTime, out DateTime today))
                    {
                        foreach (var row in response.Table)
                        {
                            DateTime startDate = DateTime.Parse(row.startdate.ToString());
                            DateTime endDate = DateTime.Parse(row.enddate.ToString());


                            DateTime? extendDate = null;
                            if (row.extenddate != null && row.extenddate.ToString() != "N/A")
                            {
                                if (DateTime.TryParse(row.extenddate.ToString(), out DateTime parsedExtendDate))
                                {
                                    extendDate = parsedExtendDate;
                                }
                            }
                           
                            if ((today >= startDate && today <= endDate) ||
                                (extendDate.HasValue && today >= startDate && today <= extendDate.Value))
                            {
                                return Json(new { permissionDate = "3170214" });//for ok
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error in VerifyDate: {ex.Message}");
            }


            return Json(new { permissionDate = "56761676" });
        }

        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> GetThanaListBySurvey(string compcode,string districtid, string rsno1)
        {

            await GetThanaMouzaStatusList(compcode, rsno1, districtid.Substring(0, 4)); //newshakkhor 18-01-24
            var thListMain = this.ThanaMouzaStatusList
            .GroupBy(obj => obj.upzcod)
            .Select(group => group.First())
            .ToList();
            return Json(thListMain);
        }
        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> GetThanaforMouzaList(string districtid, string rsno1, string comcod)
        {

            await GetThanaList(rsno1, districtid.Substring(0, 4), comcod);
            var thListMain = this.ThanaMouzaStatusList
            .GroupBy(obj => obj.upzcod)
            .Select(group => group.First())
            .ToList();
            return Json(thListMain);
        }
        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> GetThanaListBySurveyMap(string comcod, string rsno1, string districtid)
        {
            await GetThanaMouzaStatusListMap(comcod, rsno1, districtid.Substring(0, 4)); //new mridul 18-01-24
            var thListMain = this.ThanaMouzaStatusListMap
            .GroupBy(obj => obj.upzcod)
            .Select(group => group.First())
            .ToList();
            return Json(thListMain);
        }


        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> UpdateShetInfo(string unitcod, string comcod, string shetnum, string rsnum, string geojson)
        {
            CustomClasses.DlrsApiAccParms pap1 = uimLinf1.SetParamForUpdateMapFilesInfo1(
                _CompCode: comcod,
                _MapDataList1: geojson,
                _rsnum1: rsnum,
                _unitcod1: unitcod,
                _shetnum1: shetnum);

            string ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1: pap1);

            if (ds1 == null)
                return Json(new { status = "error", message = "No data returned from API." });
                return Json(new { status = "success", data = ds1 });
        }


        public async Task<JsonResult> GetSurveyListDistrictWise(string districtid, string comcod)
        {

            var session = AspSession.GetCurrent(HttpContext);
            session.AppComCode = "0000";
            AspSession.SaveCurrent(HttpContext, session);
            List<CustomReportClasses.RptSurveyInfo01> surveyLst = new List<CustomReportClasses.RptSurveyInfo01>();
            List<CustomReportClasses.RptSurveyInfo01> surveyLstMain = new List<CustomReportClasses.RptSurveyInfo01>();
            string comcod2 = ""; string zonedbname = ""; int found = 0;
            this.AllZoneInfList = await _processAccess.GetAllZoneList();
            foreach (var item2 in this.AllZoneInfList)
            {
                if (item2.comcod == comcod)
                {
                    comcod2 = item2.comcod;
                    zonedbname = item2.zonedbname; found = 1;

                
                    session.AppComCode = item2.comcod;
              //     session.AppDbName = item2.zonedbname;
                    break;
                }
            }

            if (found == 1)
            {
                surveyLst = await GetSurveyInformationPerDistrict(comcod2, zonedbname);
            }
            /////////////////// for each survery find thana list then match thana with selected district to filter survey list under district
            if (surveyLst != null)
            {
                foreach (var item in surveyLst)
                {
                    //SetParamForSurveyThanaInfoList(string _CompCode, string _rsnum1)
                    CustomClasses.DlrsApiAccParms pap2 = uimLinf1.SetParamForSurveyThanaInfoList(comcod2, item.rsnum);
                    //DataSet ds2 = LmsProcessAccess.GetLmsDataSet(pap1: pap2, DbName: zonedbname);
                    string ds2 = await WebProcessClass.GetDlrsAppJsonData(pap1: pap2);

                    if (ds2 != null)
                    {
                        //List<uimLisGeneral.AreaListViewItem> lst1 = ds2.Tables[0].DataTableToList<uimLisGeneral.AreaListViewItem>();
                        List<CustomViewClasses.AreaListViewItem> lst1 = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(ds2, "Table");
                        CustomViewClasses.AreaListViewItem obj = lst1.Find(x => x.unitcod1 == districtid);
                        if (obj != null)
                        {
                            surveyLstMain.Add(item);
                        }
                    }

                }
            }

            return Json(surveyLstMain);
        }

        private async Task<List<CustomReportClasses.RptSurveyInfo01>> GetSurveyInformationPerDistrict(string comcod, string dbname)
        {
            CustomClasses.DlrsApiAccParms pap1 = uimLinf1.SetParamForSurveyPrimaryInfo(_CompCode: comcod, _rsnum1: "%");
            //DataSet ds1 = LmsProcessAccess.GetLmsDataSet(pap1: pap1, DbName: dbname);
            string ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1: pap1);

            if (ds1 == null)
                return null;

            List<CustomReportClasses.RptSurveyInfo01> surveys = new List<CustomReportClasses.RptSurveyInfo01>();
            surveys = CustomFunctions.JsonStringToList<CustomReportClasses.RptSurveyInfo01>(ds1, "Table");

            List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();
            int sl1 = 1;
            foreach (CustomReportClasses.RptSurveyInfo01 dr1 in surveys)
            {
                SurveyList1.Add(new CustomReportClasses.RptSurveyInfo01()
                {
                    slnum = CustomFunctions.UnicodeNumEng2Ban(sl1.ToString()) + ".",
                    rsnum = dr1.rsnum, //dr1["rsnum"].ToString(),
                    rsnumb = CustomFunctions.UnicodeNumEng2Ban(dr1.rsnum),
                    rsname = dr1.rsname, //dr1["rsname"].ToString(),
                    rsdesc = dr1.rsdesc, //dr1["rsdesc"].ToString(),
                    rsstatus = dr1.rsstatus //dr1["rsstatus"].ToString()
                });
                sl1++;
            }
            SurveyList1 = SurveyList1.OrderByDescending(x => x.rsnum).ToList();
            return SurveyList1;
        }


        private async Task GetThanaMouzaStatusList(string compcode,string surveyId, string ZilaId, string KhatSales1 = "")
        {
            CustomClasses.DlrsApiAccParms pap1 = uimGen1.SetParamSysMouzaStatusList01(compcode, surveyId, ZilaId, KhatSales1);
            string ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1: pap1);
            if (ds1 == null)
                return;

            List<CustomClasses.ThanaMouzaStatusInfo> areaList = CustomFunctions.JsonStringToList<CustomClasses.ThanaMouzaStatusInfo>(ds1, "Table");
            this.ThanaMouzaStatusList = areaList;
        }


        private async Task GetThanaList(string surveyId, string ZilaId, string comcod)
        {
            var session = AspSession.GetCurrent(HttpContext);
            session.AppComCode = "0000";
            AspSession.SaveCurrent(HttpContext, session);
            CustomClasses.DlrsApiAccParms pap1 = uimGen1.SetParamSysMouzaStatusList01(comcod,
            surveyId, ZilaId);
            string ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1: pap1);
            if (ds1 == null)
                return;

            List<CustomClasses.ThanaMouzaStatusInfo> areaList = CustomFunctions.JsonStringToList<CustomClasses.ThanaMouzaStatusInfo>(ds1, "Table");
            this.ThanaMouzaStatusList = areaList;
        }

        private async Task GetThanaMouzaStatusListMap(string compcode,string surveyId, string ZilaId)
        {
            var session = AspSession.GetCurrent(HttpContext);
            session.AppComCode = "0000";
            AspSession.SaveCurrent(HttpContext, session);
            CustomClasses.DlrsApiAccParms pap1 = uimGen1.SetParamSysMouzaStatusListMap01(compcode, surveyId, ZilaId);
            string ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1: pap1);
            if (ds1 == null)
                return;

            List<CustomClasses.ThanaMouzaStatusInfoMap01> areaList = CustomFunctions.JsonStringToList<CustomClasses.ThanaMouzaStatusInfoMap01>(ds1, "Table");
            this.ThanaMouzaStatusListMap = areaList;
        }
        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> GetMouzaListBySurvey(string compcode,string rsno1, string thanaid)
        {    
            await GetThanaMouzaStatusList(compcode, rsno1, thanaid.Substring(0, 4), "KHATSALES");
            var lst1 = this.ThanaMouzaStatusList.Where(x => x.unitcod.Substring(0, 6) == thanaid.Substring(0, 6)).ToList();
            return Json(lst1);
        }

        public async Task<JsonResult> GetMouzaListBySurveyMap(string comcod, string rsnum, string unitcod)
        {
            await GetThanaMouzaStatusListMap(comcod, rsnum, unitcod.Substring(0, 4));

            if (this.ThanaMouzaStatusListMap == null)
            {
                return Json(new List<object>());
            }
            var lst1 = this.ThanaMouzaStatusListMap;
            return Json(lst1);
        }


        public async Task<JsonResult> GetMouzaListBySurveyMapForshet(string comcod, string rsnum, string unitcod)
        {
            await GetThanaMouzaStatusListMap(comcod, rsnum, unitcod.Substring(0, 4));

            if (this.ThanaMouzaStatusListMap == null)
            {
                return Json(new List<object>());
            }

            var lst1 = this.ThanaMouzaStatusListMap
                .Where(x => x.unitcod == unitcod) // Filter by full unitcod
                .ToList();

            return Json(lst1);
        }

      

        public async Task<JsonResult> GetMouzaListBySurveyMap01(string compcode, string rsnum, string mouzaId)
        {
 
            await GetThanaMouzaStatusListMap(compcode, rsnum, mouzaId);
            var lst1 = this.ThanaMouzaStatusListMap;
            return Json(lst1);
        }

        public async Task<JsonResult> GetSheetListBySurvey(string comcod, string rsnum, string unitcod)
        {


            CustomClasses.DlrsApiAccParms pap1 = uimLinf1.SetParamForMapInfoList(comcod, rsnum, unitcod); //010510091
            string ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1: pap1);
            return Json(ds1);
        }

        public async Task<JsonResult> GetSheetListBySurveyMap(string comcod, string rsnum, string unitcod)
        {

            CustomClasses.DlrsApiAccParms pap1 = uimLinf1.SetParamForMapInfoList(comcod, rsnum, unitcod); //010510091
            string ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1: pap1);
            var list1= CustomFunctions.JsonStringToList<CustomClasses.Shetinfolist>(ds1, "Table1");
            return Json(list1);
        }
        public async Task<IActionResult> GetSheetJsonBySurvey(string rsnum, string comcod, string unitcod, string sheetno)
        {
            CustomClasses.DlrsApiAccParms pap1 = uimLinf1.SetParamForMapjsonInfoList(comcod, rsnum, unitcod, sheetno);
            var JsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap1: pap1);
            List<CustomViewClasses.MapjsonListViewItem> MapjsonList = new List<CustomViewClasses.MapjsonListViewItem>();
            DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
            string decompressedFds = "";
            if (ds1.Tables[0].Rows.Count == 0)
            {

                return Json(null);
            }
            int i = 1;
            foreach (DataRow dr1 in ds1.Tables[1].Rows)
            {
                MapjsonList.Add(new CustomViewClasses.MapjsonListViewItem()
                {
                    slnum = i.ToString() + ".",
                    Ccod = dr1["Ccod"].ToString().Trim(),
                    Ucod = dr1["Ucod"].ToString().Trim(),
                    RsNum = dr1["RsNum"].ToString().Trim(),
                    ShtNum = dr1["ShtNum"].ToString().Trim(),
                    fds = dr1["fds"].ToString().Trim()
                });

                string compressedFds = dr1["fds"].ToString().Trim();
                decompressedFds = CustomFunctions.StrDecompress(compressedFds);
            }

            return Content(decompressedFds, "application/json");

        }
        public async Task<JsonResult> GetplotListBySurvey(string rsnum, string comcod, string unitcod, string shetnum)
        {
            CustomClasses.DlrsApiAccParms pap1 = uimLinf1.SetParamForPlotDataSheet(comcod, rsnum, unitcod, shetnum);
            string ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1: pap1);
            return Json(ds1);
        }

        [Microsoft.AspNetCore.Mvc.HttpGet]
        public async Task<IActionResult> GetplotListBySurve01(string rsnum, string comcod, string unitcod, string shetnum)
        {
            CustomClasses.DlrsApiAccParms pap1 = uimLinf1.SetParamForPlotDataSheet(comcod, rsnum, unitcod, shetnum);
            string ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1: pap1);
            return Content(ds1, "application/json");
        }

        //public IActionResult payment01(string transId)
        //{

        //    if (string.IsNullOrEmpty(transId))
        //    {
        //        ViewBag.ErrorMessage = "Invalid transaction ID.";
        //        return View("Error");
        //    }

        //    ViewBag.TransId = transId; // Pass it to the view
        //    return View("PaymentWait"); // Show waiting screen first
        //}

        [HttpGet]
        [Route("Khatian/payment01")]
        public async Task<IActionResult> payment01(string transId)
        {

            transId = "TRN2007202500007047";
            string Message1 = "Msg.payment01";
            if (string.IsNullOrEmpty(transId))
            {
                ViewBag.ErrorMessage = "Invalid transaction ID on payment process.";
                return View("Error", (object)Message1);
            }

//            var uimLinf = new uimLisLandInfo();
//            var pap1 = uimLinf.GetTransinfo(transId);
//            string jsonData = await WebProcessClass.GetDlrsAppJsonData(pap1);

//            if (string.IsNullOrEmpty(jsonData))
//            {
//                ViewBag.ErrorMessage = "Payment data not available.";
//                return View("Error", (object)Message1);
//            }

//            var ds1 = JsonConvert.DeserializeObject<DataSet>(jsonData);
//            var dr = ds1.Tables[0].Rows[0];
//            string custinfXml = dr["custinf"]?.ToString();
//            var xdoc1 = XDocument.Parse(custinfXml);

//            // Get all <tbl1> elements (all khatian entries)
//            var tbl1List = xdoc1.Descendants("tbl1").ToList();

//            // Get <tbl2> once (assuming only one customer info node)
//            var tbl2 = xdoc1.Descendants("tbl2").FirstOrDefault();
//            //string customerEmail = tbl2?.Element("cust_email")?.Value;
//            string customerEmail = "ahamedshakkhor@gmail.com";
//            if (string.IsNullOrEmpty(customerEmail))
//            {
//                ViewBag.ErrorMessage = "Customer email not found.";
//                return View("Error", (object)Message1);
//            }

//            string baseUrl = _config["AppSettings:BaseUrl"];

//            // Prepare list of khatian download links and brief details for email body
//            var khatianInfoList = new List<string>();

//            foreach (var tbl1 in tbl1List)
//            {
//                string unitcod = tbl1.Element("unitcod")?.Value ?? "";
//                string khtnum = tbl1.Element("khtnum")?.Value ?? "";
//                string rsnum = tbl1.Element("rsnum")?.Value ?? "";
//                string comcod = tbl1.Element("comcod")?.Value ?? "";

//                string mouza = tbl1.Element("mouza")?.Value ?? "";
//                string owner = tbl1.Element("owner")?.Value ?? "";
//                string district = tbl1.Element("district")?.Value ?? "";
//                string upazila = tbl1.Element("upazila")?.Value ?? "";

//                string paramString = $"{unitcod}|{khtnum}|{rsnum}|{comcod}";
//                string encrypted = EncryptionHelper.Encode(paramString);
//                string safeEncrypted = Uri.EscapeDataString(encrypted);

//                string downloadUrl = $"{baseUrl}/Khatian/PrintKhatian?id={safeEncrypted}&transId={transId}";

//                // Add formatted khatian info with link
//                khatianInfoList.Add($@"
//<strong>খতিয়ান নম্বর:</strong> {khtnum}<br/>
//<strong>জেলা:</strong> {district}<br/>
//<strong>উপজেলা:</strong> {upazila}<br/>
//<strong>মৌজা:</strong> {mouza}<br/>
//<strong>জমির মালিক:</strong> {owner}<br/>
//<a href='{downloadUrl}'>📄 খতিয়ান ডাউনলোড করুন</a><br/><br/>");
//            }

//            // Compose full email body
//            string emailBody = $@"
//প্রিয় গ্রাহক,<br/><br/>
//Settlement.gov.bd হতে আপনার ক্রয়কৃত খতিয়ানসমূহ প্রস্তুত।<br/>
//অনুগ্রহ করে নিচের লিংক থেকে <strong>আগামী ২৪ ঘন্টার মধ্যে</strong> আপনার সকল খতিয়ান ডাউনলোড করুন:<br/><br/>
//{string.Join(Environment.NewLine, khatianInfoList)}
//এই খতিয়ানগুলো খসড়া খতিয়ান অর্থাৎ চূড়ান্ত খতিয়ান নয়। জরিপের যেকোন স্তরেই এই খতিয়ানের যে কোন তথ্য পরিবর্তন হতে পারে।<br/>
//এখানে শুধু চলমান ভূমি জরিপের স্তর ভিত্তিক (খসড়া প্রকাশনা স্তর থেকে চূড়ান্ত প্রকাশনা স্তর পর্যন্ত) তথ্য প্রদর্শন করা হয়েছে।<br/><br/>
//আপনার পেমেন্ট সফল হয়েছে।<br/><br/>
//ধন্যবাদান্তে,<br/>
//<strong>Settlement.gov.bd</strong><br/>
//ওয়েবসাইট: <a href='https://settlement.gov.bd'>https://settlement.gov.bd</a><br/>";

//            await _emailService.SendEmailAsync(customerEmail, "আপনার খতিয়ান কপি ডাউনলোড লিংক", emailBody);

            ViewBag.TransId = transId;
            return View("PaymentWait");
        }

        public async Task<IActionResult> paymentStatus(string transId)
        {
            try
            {
                if (string.IsNullOrEmpty(transId))
                {
                    ViewBag.ErrorMessage = "Invalid transaction ID.for payment status";
                    return View("Error");
                }

                string jsonData = null;
                var uimLinf = new uimLisLandInfo();
                var pap1 = uimLinf.GetTransinfo(transId);

                for (int i = 0; i < 5; i++)
                {
                    jsonData = await WebProcessClass.GetDlrsAppJsonData(pap1);
                    if (!string.IsNullOrEmpty(jsonData))
                        break;

                    await Task.Delay(500); // 0.5 seconds delay
                }

                if (string.IsNullOrEmpty(jsonData))
                {
                    ViewBag.ErrorMessage = "Payment data not ready yet. Please try again shortly.";
                    return View("Error");
                }

                var ds1 = JsonConvert.DeserializeObject<DataSet>(jsonData);
                if (ds1 == null || ds1.Tables.Count == 0 || ds1.Tables[0].Rows.Count == 0)
                {
                    ViewBag.ErrorMessage = "Transaction data is empty.";
                    return View("Error");
                }

                var dr = ds1.Tables[0].Rows[0];
                string custinfXml = dr["custinf"]?.ToString();
                // string ipnXml = dr["ekpayipnreq"]?.ToString();
                string amount = dr["ammount"]?.ToString();

                var xdoc1 = XDocument.Parse(custinfXml);
                //var xdoc2 = XDocument.Parse(ipnXml);

                var khatianList = xdoc1.Descendants("tbl1").ToList();
                var tbl2 = xdoc1.Descendants("tbl2").FirstOrDefault();
                //var tblIpn1 = xdoc2.Descendants("tbl1").FirstOrDefault();

                var modelList = new List<CustomClasses.PaymentResultModel>();
                
                foreach (var khatian in khatianList)
                {
                    var model = new CustomClasses.PaymentResultModel
                    {
                        TransactionId = dr["trnid"]?.ToString(),
                        CustomerName = tbl2?.Element("cust_name")?.Value,
                        CustomerEmail = tbl2?.Element("cust_email")?.Value,
                        CustomerPhone = tbl2?.Element("cust_phone")?.Value,
                        CustomerNid = tbl2?.Element("cust_nid")?.Value,
                        CustomerDob = tbl2?.Element("cust_dob")?.Value,
                        comcod = khatian.Element("comcod")?.Value,
                        rsnum = khatian.Element("rsnum")?.Value,
                        khtnum = khatian.Element("khtnum")?.Value,
                        unitcod = khatian.Element("unitcod")?.Value,
                        Amount = amount
                    };

                    modelList.Add(model);
                }

                return View("PaymentResult", modelList);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error: " + ex.Message;
                return View("Error");
            }
        }



        public async Task<IActionResult> PrintKhatian(string id, string transId)
        {

            if (string.IsNullOrEmpty(id))
                return File(Encoding.UTF8.GetBytes("Invalid request: missing id"), "text/plain");

            string unitcod, khtnum, rsnum, comcod;

            var uimLinf1 = new uimLisLandInfo();
            var pap10 = uimLinf1.GetTransinfo(transId);
            string jsonData = await WebProcessClass.GetDlrsAppJsonData(pap10);

            if (string.IsNullOrEmpty(jsonData))
            {
                ViewBag.ErrorMessage = "Payment data not available.";
                return View("Error");
            }

            var ds2 = JsonConvert.DeserializeObject<DataSet>(jsonData);
            var dr = ds2.Tables[0].Rows[0];
            int stathour1 = 40; // Default to 40 hours
            bool isConvert1 = (int.TryParse(dr["stathour"]?.ToString(), out stathour1));

            if (stathour1 > 36)
            {
                return View("KhatsaleEror");
            }
            try
            {
                // URL-decode the Base64 first
                string decodedBase64 = Uri.UnescapeDataString(id);
                string decoded = EncryptionHelper.Decode(decodedBase64);

                string[] parts = decoded.Split('|');
                if (parts.Length != 4)
                    throw new Exception("Corrupted token");

                unitcod = parts[0];
                khtnum = parts[1];
                rsnum = parts[2];
                comcod = parts[3];

            }
            catch (Exception ex)
            {
                return File(Encoding.UTF8.GetBytes("Invalid token: " + ex.Message), "text/plain");
            }


            try
            {

                uimLisLandInfo uimLinf = new uimLisLandInfo();
                string printtype = "STANDARD";
                var pap1 = uimLinf.SetParamforShowWebReport(unitcod, khtnum, rsnum, comcod, printtype);
                string JsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap1);
                DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
                List<CustomReportClasses.RptKhatian1a> list1 = ds1.Tables[0].DataTableToList<CustomReportClasses.RptKhatian1a>().ToList();
                List<CustomReportClasses.RptKhatian1b> list2 = ds1.Tables[1].DataTableToList<CustomReportClasses.RptKhatian1b>().ToList();
                list1 = await WebProcessClass.ResetKhatRemark(list1);

                string clientIp = GetLocalIPv4();
                List<CustomReportClasses.ReportGeneralInfo> list3 = await WebProcessClass.GetRptGenInfo(comcod, clientIp);
                string ltBrac1 = (list2[0].pkhtnum.Trim().Length > 0 ? " (" : "");
                string rtBrac1 = (list2[0].pkhtnum.Trim().Length > 0 ? ")" : "");

                list3[0].RptParVal1 = "খতিয়ান নং - " + list2[0].pkhtnum.Trim() + ltBrac1 + CustomFunctions.UnicodeNumEng2Ban(khtnum) + rtBrac1;

                if (list2[0].khtstatus.Contains("বুঝারত স্তর") || list2[0].khtstatus.Contains("তসদিক স্তর"))
                    list3[0].RptParVal2 = list2[0].khtstatus + " -এর " + (list2[0].khtstatus.Contains("বুঝারত স্তর") ? "এন্ট্রি" : "যাচাই") + " চলমান";
                else if (list2[0].khtstatus.Contains("খসড়া প্রকাশনা স্তর"))
                    list3[0].RptParVal2 = "খসড়া প্রকাশনা স্তর -এর কার্যক্রম চলমান";
                // বুঝারত স্তর -এর এন্ট্রি চলমান
                else if (list2[0].khtstatus.Contains("খসড়া প্রকাশনা সম্পাদিত"))
                    list3[0].RptParVal2 = "খসড়া প্রকাশনা সম্পাদিত";
                else if (list2[0].khtstatus.Contains("আপত্তি স্তর"))
                    list3[0].RptParVal2 = "আপত্তি স্তর -এর কার্যক্রম চলমান";
                else if (list2[0].khtstatus.Contains("আপিল স্তর"))
                    list3[0].RptParVal2 = "আপিল স্তর -এর কার্যক্রম চলমান";
                else if (list2[0].khtstatus.Contains("চূড়ান্ত যাঁচ স্তর"))
                    list3[0].RptParVal2 = "চূড়ান্ত যাঁচ স্তর -এর কার্যক্রম চলমান";
                else if (list2[0].khtstatus.Contains("চূড়ান্ত প্রকাশনা স্তর"))
                    list3[0].RptParVal2 = "চূড়ান্ত প্রকাশনা স্তর -এর কার্যক্রম চলমান";
                else if (list2[0].khtstatus.Contains("চূড়ান্ত প্রকাশনা সম্পাদিত"))
                    list3[0].RptParVal2 = "চূড়ান্ত প্রকাশনা সম্পাদিত";

                string QrCodeStr1 = list2[0].rsname + ", " + list3[0].RptParVal1 + ", জে. এল: " + list2[0].jlnum.Trim() + ", " + list2[0].mouzades.Trim() + " মৌজা, "
                                  + list2[0].thanades.Trim() + ", " + list2[0].distdes.Trim()
                                  + ", মোট জমি: " + list2[0].tkpltarea1.Trim() + (list2[0].tkpltarea1.Trim().Length > 0 ? " একর " : "")
                                  + list2[0].tkpltarea2.Trim() + " অযুতাংশ";


      

                if (ds1.Tables[2].Rows.Count > 0)
                {
                    //list3[0].RptParVal3 = ds1.Tables[2].Rows[0]["usrname"].ToString().Trim();
                    list3[0].RptParVal3 = ds1.Tables[2].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");

                    list3[0].RptParVal3 = list3[0].RptParVal3 + (list3[0].RptParVal3.Length < 40 ? "\n" : ", ") +
                        "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[2].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                }
                
             



                if (ds1.Tables[3].Rows.Count > 0)
                {
                    //list3[0].RptParVal4 = ds1.Tables[3].Rows[0]["usrname"].ToString().Trim();
                    list3[0].RptParVal4 = ds1.Tables[3].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                    list3[0].RptParVal4 = list3[0].RptParVal4 + (list3[0].RptParVal4.Length < 40 ? "\n" : ", ") +
                        "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[3].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));

                }
                if (ds1.Tables[4].Rows.Count > 0 && ds1.Tables[2].Rows.Count == 0 && ds1.Tables[3].Rows.Count == 0 && list2[0].khtstatus.Contains("তসদিক স্তর"))
                {
                    //list3[0].RptParVal4 = ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                    list3[0].RptParVal4 = ds1.Tables[4].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                    list3[0].RptParVal4 = list3[0].RptParVal4 + (list3[0].RptParVal4.Length < 40 ? "\n" : ", ") +
                            "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[4].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                }

                if (list2[0].khtnum.Trim() != list2[0].ekhtnum.Trim())
                {
                    list3[0].RptParVal5 = "(বুঝারত খতিয়ান নং - " + list2[0].ekhtnum.Trim() + ")";
                }

                if (ds1.Tables[5].Rows.Count > 0)
                {
                    //list3[0].RptParVal6 = ds1.Tables[5].Rows[0]["usrname"].ToString().Trim();
                    list3[0].RptParVal6 = ds1.Tables[5].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                    list3[0].RptParVal6 = list3[0].RptParVal6 + (list3[0].RptParVal6.Length < 40 ? "\n" : ", ") +
                        "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[5].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                }

                if (ds1.Tables[4].Rows.Count > 0 && ds1.Tables[2].Rows.Count == 0 && ds1.Tables[3].Rows.Count == 0 && ds1.Tables[5].Rows.Count == 0 && list2[0].khtstatus.Contains("আপত্তি স্তর"))
                {
                    //list3[0].RptParVal6 = ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                    list3[0].RptParVal6 = ds1.Tables[4].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                    list3[0].RptParVal6 = list3[0].RptParVal6 + (list3[0].RptParVal6.Length < 40 ? "\n" : ", ") +
                            "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[4].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                }

                if (ds1.Tables[6].Rows.Count > 0)
                {
                    //list3[0].RptParVal7 = ds1.Tables[6].Rows[0]["usrname"].ToString().Trim();
                    list3[0].RptParVal7 = ds1.Tables[6].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                    list3[0].RptParVal7 = list3[0].RptParVal7 + (list3[0].RptParVal7.Length < 40 ? "\n" : ", ") +
                        "তাং-" + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[6].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                }
                if (ds1.Tables[7].Rows.Count > 0)
                {
                    //list3[0].RptParVal8 = ds1.Tables[7].Rows[0]["usrname"].ToString().Trim();
                    list3[0].RptParVal8 = ds1.Tables[7].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                    list3[0].RptParVal8 = list3[0].RptParVal8 + (list3[0].RptParVal8.Length < 40 ? "\n" : ", ") +
                        "তাং-" + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[7].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                }

                if (ds1.Tables[4].Rows.Count > 0 && ds1.Tables[2].Rows.Count == 0 && ds1.Tables[3].Rows.Count == 0 && ds1.Tables[5].Rows.Count == 0 &&
                    ds1.Tables[6].Rows.Count == 0 && list2[0].khtstatus.Contains("আপিল স্তর"))
                {
                    //list3[0].RptParVal7 = ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                    list3[0].RptParVal7 = ds1.Tables[4].Rows[0]["sealdesc"].ToString().Trim();
                    list3[0].RptParVal7 = list3[0].RptParVal7 + (list3[0].RptParVal7.Length < 40 ? "\n" : ", ") +
                            "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[4].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                }

                if (list3[0].RptParVal2 == "চূড়ান্ত প্রকাশনা সম্পাদিত")
                {
                    list3[0].RptCompName = "বি:দ্র: চূড়ান্ত নং - " + list2[0].pkhtnum.Trim() + ltBrac1 + CustomFunctions.UnicodeNumEng2Ban(khtnum) + rtBrac1;
                    list3[0].RptCompName = list3[0].RptCompName + ", প্রাথমিক নং - " + list2[0].ekhtnum;
                    if (list3[0].RptParVal1.Contains("("))
                        list3[0].RptParVal1 = list3[0].RptParVal1.Substring(0, list3[0].RptParVal1.IndexOf("("));

                    QrCodeStr1 = list2[0].rsname + ", " + list3[0].RptParVal1 + ", জে. এল: " + list2[0].jlnum.Trim() + ", " + list2[0].mouzades.Trim() + " মৌজা, "
                               + list2[0].thanades.Trim() + ", " + list2[0].distdes.Trim()
                               + ", মোট জমি: " + list2[0].tkpltarea1.Trim() + (list2[0].tkpltarea1.Trim().Length > 0 ? " একর " : "")
                               + list2[0].tkpltarea2.Trim() + " অযুতাংশ";

                    //--------------- 20-Aug-2025 ----------
                    var pap0 = uimLinf1.SetParamForSignature(unitcod);
                    string JsonDs12a = await WebProcessClass.GetDlrsAppJsonData(pap0);
                    string sealdesc1 = string.Empty;
                    string sgBase64 = string.Empty;   // declare here at method level

                    if (!string.IsNullOrEmpty(JsonDs12a))
                    {
                        using var doc = JsonDocument.Parse(JsonDs12a);
                        var root = doc.RootElement;

                        if (root.TryGetProperty("Table", out JsonElement tableArray) && tableArray.GetArrayLength() > 0)
                        {
                            var table = tableArray[0];

                            string resginfXml = table.GetProperty("resginf").GetString() ?? "";
                            sealdesc1 = table.GetProperty("sealdesc").GetString() ?? "";

                            if (!string.IsNullOrEmpty(resginfXml))
                            {
                                var xml = XDocument.Parse(resginfXml);
                                string sgValue = xml.Root?.Element("tbl1")?.Element("SG")?.Value;

                                if (!string.IsNullOrEmpty(sgValue))
                                    sgBase64 = sgValue;   // assign, not declare
                            }
                        }
                    }
                    list3[0].RptParVal6 = sgBase64;
                    list3[0].RptParVal7 = sealdesc1;

                }
                list2[0].resanum = WebProcessClass.QRCodeImageToString(QrCodeStr1);
                // চূড়ান্ত প্রকাশনা সম্পাদিত
                string rptname1 = "LandInfo.RptKhatian01" + (list3[0].RptParVal2 == "চূড়ান্ত প্রকাশনা সম্পাদিত" ? "fq" : "dw");
                LocalReport rpt1 = await GetLocalReport(rptname1, list1, list2, list3);


                string reportType = "PDF";
                string deviceInfo =
     "<DeviceInfo>" +
     "  <OutputFormat>PDF</OutputFormat>" +
     "  <PageWidth>11.69in</PageWidth>" +     // Wider width
     "  <PageHeight>8.27in</PageHeight>" +  // Shorter height
     "  <MarginTop>0.25in</MarginTop>" +
     "  <MarginLeft>0.5in</MarginLeft>" +
     "  <MarginRight>0in</MarginRight>" +
     "  <MarginBottom>0.25in</MarginBottom>" +
     "  <EmbedFonts>True</EmbedFonts>" +
     "</DeviceInfo>";


                string mimeType, encoding, fileNameExtension;
                Warning[] warnings;
                string[] streams;
                byte[] renderedBytes;

                renderedBytes = rpt1.Render(
                    reportType,
                    deviceInfo,
                    out mimeType,
                    out encoding,
                    out fileNameExtension,
                    out streams,
                    out warnings);

                encoding = "UTF-8";
                return File(renderedBytes, mimeType);
            }
            catch (Exception ex)
            {
                return File(Encoding.UTF8.GetBytes("Error: " + ex.Message), "text/plain");
            }
        }

        public static string GetLocalIPv4()
        {
            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus == OperationalStatus.Up &&
                    ni.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                {
                    foreach (var ip in ni.GetIPProperties().UnicastAddresses)
                    {
                        if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            return ip.Address.ToString();
                        }
                    }
                }
            }
            return "IP Not Found";
        }


        public static async Task<LocalReport> GetLocalReport(string rptName, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            // Step 1: Load external assembly
            string assemblyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Dlrs12RptKhatianLib.dll");
            Assembly assembly = Assembly.LoadFrom(assemblyPath);

            // Step 2: Get all embedded resources
            string[] resourceNames = assembly.GetManifestResourceNames();

            // Step 3: Try to find the correct embedded report name
            string resourceNameToLoad = resourceNames.FirstOrDefault(name => name.EndsWith(rptName + ".rdlc", StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrEmpty(resourceNameToLoad))
                throw new Exception("Embedded report '" + rptName + ".rdlc' not found in assembly '" + assemblyPath + "'.");

            // Step 4: Load report stream
            Stream resourceStream = assembly.GetManifestResourceStream(resourceNameToLoad)
                ?? throw new Exception("Resource stream for '" + resourceNameToLoad + "' not found.");

            // Step 5: Create report and set base parameters
            LocalReport Rpt1a = new LocalReport
            {
                DisplayName = rptName
            };
            Rpt1a.LoadReportDefinition(resourceStream);
            Rpt1a.DataSources.Clear();

           

            // Step 6: Use parameters from UserDataset if provided
            if (UserDataset is List<CustomReportClasses.ReportGeneralInfo> list3 && list3.Count > 0)
            {
                Rpt1a.SetParameters(new ReportParameter("ParmCompNam1", list3[0].RptCompName));
                Rpt1a.SetParameters(new ReportParameter("ParmFooter1", list3[0].RptFooter1 ));
            }
         

            // Step 7: Handle specific report logic
            switch (Rpt1a.DisplayName.Trim())
            {
                case "LandInfo.RptKhatian01":
                case "LandInfo.RptKhatian01dw":
                case "LandInfo.RptKhatian01dwc":
                case "LandInfo.RptKhatian01f":
                case "LandInfo.RptKhatian01fq":
                case "LandInfo.RptKhatian01fq3": Rpt1a = await SetLandInfo_RptKhatian01(Rpt1a, RptDataSet, RptDataSet2, UserDataset);
                    break;

                    // You can add more cases for other reports here
            }

            Rpt1a.Refresh();
            return await Task.FromResult(Rpt1a);
        }

        [HttpGet]
        [Route("Khatian/PrintKhatianForAllKhatianMerge")]
        public async Task<IActionResult> PrintKhatianForAllKhatianMerge(string id)
        {
            if (string.IsNullOrEmpty(id))
                return File(Encoding.UTF8.GetBytes("Invalid request: missing id"), "text/plain");

            try
            {
                string decodedBase64 = Uri.UnescapeDataString(id);
                string decrypted = EncryptionHelper.Decode(decodedBase64);

                // Split by semicolon if multiple khatians sent
                var khatianTokens = decrypted.Split(';', StringSplitOptions.RemoveEmptyEntries);

                var individualPdfs = new List<byte[]>();

                foreach (var token in khatianTokens)
                {
                    var parts = token.Split('|');
                    if (parts.Length != 4)
                        return File(Encoding.UTF8.GetBytes("Invalid token format"), "text/plain");

                    //string unitcod = parts[0];
                    //string khtnum = parts[1];
                    //string rsnum = parts[2];
                    //string comcod = parts[3];


                    string unitcod = "010510152";
                    string khtnum = "2564/1";
                    string rsnum = "201901";
                    string comcod = "4105";
                    // Your existing logic for one khatian starts here:
                    uimLisLandInfo uimLinf = new uimLisLandInfo();
                    string printtype = "STANDARD";
                    var pap1 = uimLinf.SetParamforShowWebReport(unitcod, khtnum, rsnum, comcod, printtype);
                    string JsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap1);
                    DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
                    List<CustomReportClasses.RptKhatian1a> list1 = ds1.Tables[0].DataTableToList<CustomReportClasses.RptKhatian1a>().ToList();
                    List<CustomReportClasses.RptKhatian1b> list2 = ds1.Tables[1].DataTableToList<CustomReportClasses.RptKhatian1b>().ToList();
                    list1 = await WebProcessClass.ResetKhatRemark(list1);

                    List<CustomReportClasses.ReportGeneralInfo> list3 = await WebProcessClass.GetRptGenInfo(comcod, GetLocalIPv4());


                    string ltBrac1 = (list2[0].pkhtnum.Trim().Length > 0 ? " (" : "");
                    string rtBrac1 = (list2[0].pkhtnum.Trim().Length > 0 ? ")" : "");

                    list3[0].RptParVal1 = "খতিয়ান নং - " + list2[0].pkhtnum.Trim() + ltBrac1 + CustomFunctions.UnicodeNumEng2Ban(khtnum) + rtBrac1;

                    if (list2[0].khtstatus.Contains("বুঝারত স্তর") || list2[0].khtstatus.Contains("তসদিক স্তর"))
                        list3[0].RptParVal2 = list2[0].khtstatus + " -এর " + (list2[0].khtstatus.Contains("বুঝারত স্তর") ? "এন্ট্রি" : "যাচাই") + " চলমান";
                    else if (list2[0].khtstatus.Contains("খসড়া প্রকাশনা স্তর"))
                        list3[0].RptParVal2 = "খসড়া প্রকাশনা স্তর -এর কার্যক্রম চলমান";
                    // বুঝারত স্তর -এর এন্ট্রি চলমান
                    else if (list2[0].khtstatus.Contains("খসড়া প্রকাশনা সম্পাদিত"))
                        list3[0].RptParVal2 = "খসড়া প্রকাশনা সম্পাদিত";
                    else if (list2[0].khtstatus.Contains("আপত্তি স্তর"))
                        list3[0].RptParVal2 = "আপত্তি স্তর -এর কার্যক্রম চলমান";
                    else if (list2[0].khtstatus.Contains("আপিল স্তর"))
                        list3[0].RptParVal2 = "আপিল স্তর -এর কার্যক্রম চলমান";
                    else if (list2[0].khtstatus.Contains("চূড়ান্ত যাঁচ স্তর"))
                        list3[0].RptParVal2 = "চূড়ান্ত যাঁচ স্তর -এর কার্যক্রম চলমান";
                    else if (list2[0].khtstatus.Contains("চূড়ান্ত প্রকাশনা স্তর"))
                        list3[0].RptParVal2 = "চূড়ান্ত প্রকাশনা স্তর -এর কার্যক্রম চলমান";
                    else if (list2[0].khtstatus.Contains("চূড়ান্ত প্রকাশনা সম্পাদিত"))
                        list3[0].RptParVal2 = "চূড়ান্ত প্রকাশনা সম্পাদিত";

                    string QrCodeStr1 = list2[0].rsname + ", " + list3[0].RptParVal1 + ", জে. এল: " + list2[0].jlnum.Trim() + ", " + list2[0].mouzades.Trim() + " মৌজা, "
                                      + list2[0].thanades.Trim() + ", " + list2[0].distdes.Trim()
                                      + ", মোট জমি: " + list2[0].tkpltarea1.Trim() + (list2[0].tkpltarea1.Trim().Length > 0 ? " একর " : "")
                                      + list2[0].tkpltarea2.Trim() + " অযুতাংশ";


                    if (ds1.Tables[2].Rows.Count > 0)
                    {
                        //list3[0].RptParVal3 = ds1.Tables[2].Rows[0]["usrname"].ToString().Trim();
                        list3[0].RptParVal3 = ds1.Tables[2].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");

                        list3[0].RptParVal3 = list3[0].RptParVal3 + (list3[0].RptParVal3.Length < 40 ? "\n" : ", ") +
                            "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[2].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                    }

                    if (ds1.Tables[3].Rows.Count > 0)
                    {
                        //list3[0].RptParVal4 = ds1.Tables[3].Rows[0]["usrname"].ToString().Trim();
                        list3[0].RptParVal4 = ds1.Tables[3].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                        list3[0].RptParVal4 = list3[0].RptParVal4 + (list3[0].RptParVal4.Length < 40 ? "\n" : ", ") +
                            "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[3].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));

                    }
                    if (ds1.Tables[4].Rows.Count > 0 && ds1.Tables[2].Rows.Count == 0 && ds1.Tables[3].Rows.Count == 0 && list2[0].khtstatus.Contains("তসদিক স্তর"))
                    {
                        //list3[0].RptParVal4 = ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                        list3[0].RptParVal4 = ds1.Tables[4].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                        list3[0].RptParVal4 = list3[0].RptParVal4 + (list3[0].RptParVal4.Length < 40 ? "\n" : ", ") +
                                "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[4].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                    }

                    if (list2[0].khtnum.Trim() != list2[0].ekhtnum.Trim())
                    {
                        list3[0].RptParVal5 = "(বুঝারত খতিয়ান নং - " + list2[0].ekhtnum.Trim() + ")";
                    }

                    if (ds1.Tables[5].Rows.Count > 0)
                    {
                        //list3[0].RptParVal6 = ds1.Tables[5].Rows[0]["usrname"].ToString().Trim();
                        list3[0].RptParVal6 = ds1.Tables[5].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                        list3[0].RptParVal6 = list3[0].RptParVal6 + (list3[0].RptParVal6.Length < 40 ? "\n" : ", ") +
                            "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[5].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                    }

                    if (ds1.Tables[4].Rows.Count > 0 && ds1.Tables[2].Rows.Count == 0 && ds1.Tables[3].Rows.Count == 0 && ds1.Tables[5].Rows.Count == 0 && list2[0].khtstatus.Contains("আপত্তি স্তর"))
                    {
                        //list3[0].RptParVal6 = ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                        list3[0].RptParVal6 = ds1.Tables[4].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                        list3[0].RptParVal6 = list3[0].RptParVal6 + (list3[0].RptParVal6.Length < 40 ? "\n" : ", ") +
                                "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[4].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                    }

                    if (ds1.Tables[6].Rows.Count > 0)
                    {
                        //list3[0].RptParVal7 = ds1.Tables[6].Rows[0]["usrname"].ToString().Trim();
                        list3[0].RptParVal7 = ds1.Tables[6].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                        list3[0].RptParVal7 = list3[0].RptParVal7 + (list3[0].RptParVal7.Length < 40 ? "\n" : ", ") +
                            "তাং-" + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[6].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                    }
                    if (ds1.Tables[7].Rows.Count > 0)
                    {
                        //list3[0].RptParVal8 = ds1.Tables[7].Rows[0]["usrname"].ToString().Trim();
                        list3[0].RptParVal8 = ds1.Tables[7].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                        list3[0].RptParVal8 = list3[0].RptParVal8 + (list3[0].RptParVal8.Length < 40 ? "\n" : ", ") +
                            "তাং-" + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[7].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                    }

                    if (ds1.Tables[4].Rows.Count > 0 && ds1.Tables[2].Rows.Count == 0 && ds1.Tables[3].Rows.Count == 0 && ds1.Tables[5].Rows.Count == 0 &&
                        ds1.Tables[6].Rows.Count == 0 && list2[0].khtstatus.Contains("আপিল স্তর"))
                    {
                        //list3[0].RptParVal7 = ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                        list3[0].RptParVal7 = ds1.Tables[4].Rows[0]["sealdesc"].ToString().Trim();
                        list3[0].RptParVal7 = list3[0].RptParVal7 + (list3[0].RptParVal7.Length < 40 ? "\n" : ", ") +
                                "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[4].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                    }


                    if (list3[0].RptParVal2 == "চূড়ান্ত প্রকাশনা সম্পাদিত")
                    {
                        list3[0].RptCompName = "বি:দ্র: চূড়ান্ত নং - " + list2[0].pkhtnum.Trim() + ltBrac1 + CustomFunctions.UnicodeNumEng2Ban(khtnum) + rtBrac1;
                        list3[0].RptCompName = list3[0].RptCompName + ", প্রাথমিক নং - " + list2[0].ekhtnum;
                        if (list3[0].RptParVal1.Contains("("))
                            list3[0].RptParVal1 = list3[0].RptParVal1.Substring(0, list3[0].RptParVal1.IndexOf("("));

                        QrCodeStr1 = list2[0].rsname + ", " + list3[0].RptParVal1 + ", জে. এল: " + list2[0].jlnum.Trim() + ", " + list2[0].mouzades.Trim() + " মৌজা, "
                                   + list2[0].thanades.Trim() + ", " + list2[0].distdes.Trim()
                                   + ", মোট জমি: " + list2[0].tkpltarea1.Trim() + (list2[0].tkpltarea1.Trim().Length > 0 ? " একর " : "")
                                   + list2[0].tkpltarea2.Trim() + " অযুতাংশ";

                        //--------------- 20-Aug-2025 ----------
                        var pap0 = uimLinf1.SetParamForSignature(unitcod);
                        string JsonDs12a = await WebProcessClass.GetDlrsAppJsonData(pap0);
                        string sealdesc1 = string.Empty;
                        string sgBase64 = string.Empty;   // declare here at method level

                        if (!string.IsNullOrEmpty(JsonDs12a))
                        {
                            using var doc = JsonDocument.Parse(JsonDs12a);
                            var root = doc.RootElement;

                            if (root.TryGetProperty("Table", out JsonElement tableArray) && tableArray.GetArrayLength() > 0)
                            {
                                var table = tableArray[0];

                                string resginfXml = table.GetProperty("resginf").GetString() ?? "";
                                sealdesc1 = table.GetProperty("sealdesc").GetString() ?? "";

                                if (!string.IsNullOrEmpty(resginfXml))
                                {
                                    var xml = XDocument.Parse(resginfXml);
                                    string sgValue = xml.Root?.Element("tbl1")?.Element("SG")?.Value;

                                    if (!string.IsNullOrEmpty(sgValue))
                                        sgBase64 = sgValue;   // assign, not declare
                                }
                            }
                        }
                        list3[0].RptParVal6 = sgBase64;
                        list3[0].RptParVal7 = sealdesc1;
                    }
                    list2[0].resanum = WebProcessClass.QRCodeImageToString(QrCodeStr1);

                    string rptname1 = "LandInfo.RptKhatian01" + (list3[0].RptParVal2 == "চূড়ান্ত প্রকাশনা সম্পাদিত" ? "fq" : "dw");
                    LocalReport rpt1 = await GetLocalReport(rptname1, list1, list2, list3);

                    string reportType = "PDF";
                    string deviceInfo =
                    "<DeviceInfo>" +
                    "  <OutputFormat>PDF</OutputFormat>" +
                    "  <PageWidth>11.69in</PageWidth>" +
                    "  <PageHeight>8.27in</PageHeight>" +
                    "  <MarginTop>0.25in</MarginTop>" +
                    "  <MarginLeft>0.5in</MarginLeft>" +
                    "  <MarginRight>0in</MarginRight>" +
                    "  <MarginBottom>0.25in</MarginBottom>" +
                    "  <EmbedFonts>True</EmbedFonts>" +
                    "</DeviceInfo>";

                    string mimeType, encoding, fileNameExtension;
                    Warning[] warnings;
                    string[] streams;

                    byte[] renderedBytes = rpt1.Render(
                        reportType,
                        deviceInfo,
                        out mimeType,
                        out encoding,
                        out fileNameExtension,
                        out streams,
                        out warnings);

                    individualPdfs.Add(renderedBytes);

                }

                if (individualPdfs.Count == 0)
                    return File(Encoding.UTF8.GetBytes("No khatian data found"), "text/plain");

                // Merge PDFs using PdfSharp (or any PDF library you use)
                using (var outputDoc = new PdfSharp.Pdf.PdfDocument())
                {
                    foreach (var pdfBytes in individualPdfs)
                    {
                        using (var ms = new MemoryStream(pdfBytes))
                        {
                            var inputDoc = PdfSharp.Pdf.IO.PdfReader.Open(ms, PdfSharp.Pdf.IO.PdfDocumentOpenMode.Import);
                            for (int i = 0; i < inputDoc.PageCount; i++)
                                outputDoc.AddPage(inputDoc.Pages[i]);
                        }
                    }

                    using (var outStream = new MemoryStream())
                    {
                        outputDoc.Save(outStream, false);
                        var mergedPdfBytes = outStream.ToArray();
                        return File(mergedPdfBytes, "application/pdf", "Merged_Khatian.pdf");
                    }
                }
            }
            catch (Exception ex)
            {
                return File(Encoding.UTF8.GetBytes("Error: " + ex.Message), "text/plain");
            }
        }


        private async static Task<LocalReport> SetLandInfo_RptKhatian01(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParmStatus1", list3[0].RptParVal2));
            Rpt1a.SetParameters(new ReportParameter("ParmPrepBy1", list3[0].RptParVal3));
            Rpt1a.SetParameters(new ReportParameter("ParmChkdBy1", list3[0].RptParVal4));
            Rpt1a.SetParameters(new ReportParameter("ParamTitle2", list3[0].RptParVal5));
            Rpt1a.SetParameters(new ReportParameter("ParmChkdBy2", list3[0].RptParVal6));
            Rpt1a.SetParameters(new ReportParameter("ParmChkdBy3", list3[0].RptParVal7));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.RptKhatian1a>)RptDataSet));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", (List<CustomReportClasses.RptKhatian1b>)RptDataSet2));
            if (Rpt1a.DisplayName.Trim().Contains("RptKhatian01fq3"))
            {
                Rpt1a.SetParameters(new ReportParameter("StartPageNo1", list3[0].RptParVal8));
                Rpt1a.SetParameters(new ReportParameter("TotalPageNo1", list3[0].RptParVal9));
            }
            return await Task.FromResult(Rpt1a);
        }




        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> GetPaymentInfoPraent([FromBody] CustomClasses.PaymentRequest request)
        {
            var result = await this.GetPaymentInfo(request);

            
            //if (result.Status == "Success")
            //{
            //    await GenerateChallanAsync(request, result.TransactionId, result.amount);
            //}

            return Json(result); // return it as Json to frontend
        }

        public async Task<CustomClasses.PaymentResponse> GetPaymentInfo([FromBody] CustomClasses.PaymentRequest request)
        {
            var responseObj = new CustomClasses.PaymentResponse();

            try
            {               
                string Stokeninfo = Guid.NewGuid().ToString("N");
                string khtprize = _config["KhatSales:Khatprize"];
                var pap1 = uimLinf1.setparaforinutatepayment(request, Stokeninfo, khtprize);


                var jsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap1);
                var ds1 = JsonConvert.DeserializeObject<DataSet>(jsonDs1a);

                if (ds1?.Tables.Count == 0 || ds1.Tables[0].Rows.Count == 0)
                {
                    responseObj.Status = "Failed";
                    responseObj.Message = "No data found";
                    return responseObj;
                }

                var dr1 = ds1.Tables[0].Rows[0];
                string custinfXml = dr1["custinf"]?.ToString();
                string tranid = dr1["trnid"]?.ToString()?.Trim() ?? "";
                string amount = dr1["ammount"]?.ToString()?.Trim() ?? "";
                string Stoken = dr1["stoken"]?.ToString()?.Trim() ?? "";

                if (string.IsNullOrEmpty(custinfXml))
                {
                    responseObj.Status = "Failed";
                    responseObj.Message = "Customer info not found";
                    return responseObj;
                }

                var xdoc = XDocument.Parse(custinfXml);
                var tbl2 = xdoc.Descendants("tbl2").FirstOrDefault();

                var customer = new CustomClasses.Customer
                {
                    CustName = tbl2?.Element("cust_name")?.Value?.Trim() ?? "",
                    CustEmail = tbl2?.Element("cust_email")?.Value?.Trim() ?? "",
                    CustPhone = tbl2?.Element("cust_phone")?.Value?.Trim() ?? "",
                    CustNid = tbl2?.Element("cust_nid")?.Value?.Trim() ?? "",
                    CustDob = DateTime.TryParse(tbl2?.Element("cust_dob")?.Value, out DateTime dob) ? dob : DateTime.MinValue
                };

                // Build Ekpay paymentInfo object
                var paymentInfo = new
                {
                    mer_info = new
                    {
                        mer_reg_id = "mer_dlrs_gov_bd",
                        mer_pas_key = "pR3#UM4T"
                    },
                    req_timestamp = DateTime.UtcNow.AddHours(6).ToString("yyyy-MM-dd HH:mm:ss") + " GMT+6",
                    feed_uri = new
                    {
                        c_uri = "https://settlement.gov.bd/Khatian/paymentCancel",
                        f_uri = "https://settlement.gov.bd/Khatian/paymentFailed",
                        s_uri = $"https://settlement.gov.bd/Khatian/payment01?transId={tranid}&token={Stoken}"
                    },
                    cust_info = new
                    {
                        cust_email = customer.CustEmail,
                        cust_id = "CUST_" + DateTime.Now.Ticks,
                        cust_mail_addr = customer.CustEmail,
                        cust_mobo_no = customer.CustPhone,
                        cust_name = customer.CustName
                    },
                    trns_info = new
                    {
                        ord_det = DateTime.UtcNow.AddHours(6).ToString("yyyy-MM-dd"),
                        ord_id = tranid,
                        trnx_amt = amount,
                        trnx_currency = "BDT",
                        trnx_id = tranid
                    },
                    ipn_info = new
                    {
                        ipn_channel = "3",
                        ipn_email = "your-email@example.com",
                        ipn_uri = "https://settlement.gov.bd/DlrsAPI2025WEB/api/IpnConfirmation"
                    },
                    // mac_addr = "103.159.73.219"
                    mac_addr = "103.48.19.220"
                };

                using var client = new HttpClient
                {
                    BaseAddress = new Uri("https://pg.ekpay.gov.bd/"),
                    Timeout = TimeSpan.FromSeconds(60)
                };

                var jsonContent = JsonConvert.SerializeObject(paymentInfo);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("ekpaypg/v1/merchant-api", content);
                var responseContent = await response.Content.ReadAsStringAsync();
                var tokenResponse = JsonConvert.DeserializeObject<CustomClasses.PaymentTokenResponse>(responseContent);

                if (tokenResponse != null && !string.IsNullOrEmpty(tokenResponse.secure_token))
                {
                    var pap2 = uimLinf1.SaveTransactionInfoWeb(tranid, tokenResponse.secure_token, tokenResponse);
                    var jsonDs2a = await WebProcessClass.GetDlrsAppJsonData(pap2);

                    responseObj.Status = "Success";
                    responseObj.Token = tokenResponse.secure_token;
                    responseObj.TransactionId = tranid;
                    responseObj.TokenExpireTime = tokenResponse.token_exp_time ?? "N/A";
                    responseObj.Message = tokenResponse.msg_det;
                    responseObj.RedirectUrl = $"https://pg.ekpay.gov.bd/ekpaypg/v1?sToken={tokenResponse.secure_token}&trnsID={tranid}";
                    responseObj.ResultPageUrl = $"https://settlement.gov.bd/Khatian/payment01?transId={tranid}&token={Stoken}";
                    responseObj.amount = amount;
                    return responseObj;
                }

                responseObj.Status = "Failed";
                responseObj.Message = tokenResponse?.msg_det ?? "Token not received from Ekpay";
                return responseObj;
            }
            catch (Exception ex)
            {
                responseObj.Status = "Failed";
                responseObj.Message = $"Exception: {ex.Message}";
                return responseObj;
            }
        }


        private string GetPaymentStatus(string transactionId)
        {
            return "Success";
        }

        private void LogPaymentError(string context, string error)
        {

            System.Diagnostics.Debug.WriteLine($"Payment Error - {context}: {error}");
        }

        //AutoEchallan 04/08/25
        private async Task<bool> GenerateChallanAsync(CustomClasses.PaymentRequest request, string tranid, string amount)
        {
            try
            {
                //  Get initial challan info
                uimLisLandInfo uimLinf1 = new uimLisLandInfo();
                var pap1 = uimLinf1.GenerateChlrninfo(tranid);
                var json = await WebProcessClass.GetDlrsAppJsonData(pap1);
                var ds1 = JsonConvert.DeserializeObject<DataSet>(json);

                if (ds1?.Tables.Count == 0 || ds1.Tables[0].Rows.Count == 0)
                    return false;

                var dr1 = ds1.Tables[0].Rows[0];
                string chlReqId = dr1["CHLREQID"]?.ToString()?.Trim() ?? "";
                string ipnXml = dr1["ekpayipnreq"]?.ToString() ?? "";
                string Trstatus = dr1["TRNSTAT"]?.ToString()?.Trim() ?? "";
                string ektrid = "";

                //  Parse IPN XML only if it exists
                if (!string.IsNullOrEmpty(ipnXml))
                {
                    try
                    {
                        var xdoc1 = XDocument.Parse(ipnXml);
                        ektrid = xdoc1.Descendants("tbl1").FirstOrDefault()?.Element("trnx_id")?.Value ?? "";
                    }
                    catch (Exception ex)
                    {

                    }
                }
                // If IPN XML missing but not paid, check EkPay transaction
                else if (Trstatus != "PAID")
                {
                    string merchantId = "mer_dlrs_gov_bd";
                    DateTime transactionDate = DateTime.UtcNow;

                    var searchResult = await this.SearchTransactionAsync(merchantId, tranid, transactionDate);
                    if (searchResult.ack_code == "ack001")
                    {
                        var pap2 = uimLinf1.GenerateChlrninfo(tranid);
                        var jsonds3 = await WebProcessClass.GetDlrsAppJsonData(pap2);
                        var ds3 = JsonConvert.DeserializeObject<DataSet>(jsonds3);

                        if (ds3?.Tables.Count > 0 && ds3.Tables[0].Rows.Count > 0)
                        {
                            string ipnXml01 = ds3.Tables[0].Rows[0]["ekpayipnreq"]?.ToString();
                            if (!string.IsNullOrEmpty(ipnXml01))
                            {
                                try
                                {
                                    var xdoc002 = XDocument.Parse(ipnXml01);
                                    ektrid = xdoc002.Descendants("tbl1").FirstOrDefault()?.Element("trnx_id")?.Value ?? "";
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }
                    }
                }

                //  Validate challan request ID
                if (string.IsNullOrEmpty(chlReqId))
                    return false;

                //  Get token
                string baseUrl = "https://ekpay.gov.bd/";
                string token = await this.GetTokenAsync();
                if (string.IsNullOrEmpty(token))
                    return false;

                //  Prepare challan payload
                string creditAccount = "1-4637-0001-1221";
                var challanPayload = new
                {
                    REQUEST_ID = chlReqId,
                    REF_NO = tranid,
                    TRAN_DATE = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                    APPLICANT_NAME = request.Customer.CustName ?? "N/A",
                    REFERENCE_NAME = "KHATSALES",
                    MOBILE_NO = request.Customer.CustPhone ?? "N/A",
                    ADDRESS = request.Customer.CustEmail ?? "N/A",
                    PURPOSE = "GENERAL",
                    TRANAMOUNT = amount,
                    PAY_TRXID = ektrid,
                    CREDIT_INFO = new[]
                    {
                new { SLNO = 1, CREDIT_ACCOUNT = creditAccount, AMOUNT = amount }
            }
                };

                //  Send challan request
                HttpResponseMessage response = await this.SendChallanRequestAsync(baseUrl, token, challanPayload);

                // Retry on Unauthorized
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    token = await GetTokenAsync();
                    if (string.IsNullOrEmpty(token))
                        return false;

                    response = await this.SendChallanRequestAsync(baseUrl, token, challanPayload);
                }

                if (!response.IsSuccessStatusCode)
                    return false;

                //  Process response and save to database
                string result = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(result))
                    return false;

                var chalanres = JsonConvert.DeserializeObject<ChallanresPonse01>(result);
                var pap3 = uimLinf1.SaveParamChallanRes01(chalanres, tranid);
                string jsonds1a = await WebProcessClass.GetDlrsAppJsonData(pap3);

                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        }

        private async Task<HttpResponseMessage> SendChallanRequestAsync(string baseUrl, string token, object payload)
        {
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl) };
            client.DefaultRequestHeaders.Remove("Authorization");
            client.DefaultRequestHeaders.Add("Authorization", token);
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

            return await client.PostAsync("echallan/api/challan/create", content);
        }
        public async Task<CustomClasses.DlrsIpnResponse> SearchTransactionAsync(string merchantId, string transactionId, DateTime transactionDate)
        {
            var acknowldge = new CustomClasses.DlrsIpnResponse();

            using (var client = new HttpClient())
            {
                string baseUrl = "https://pg.ekpay.gov.bd/ekpaypg/v1/search-transaction";

                var payload = new
                {
                    username = merchantId,
                    trnx_id = transactionId,
                    trans_date = transactionDate.ToString("yyyy-MM-dd")
                };

                var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

                try
                {
                    HttpResponseMessage response = await client.PostAsync(baseUrl, content);
                    string result = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                    {
                        var searchResponse = JsonConvert.DeserializeObject<CustomClasses.IpnResponseModel>(result);
                        DataSet ds = uimLinf1.CreateIpnDataSet(searchResponse);
                        var pap1 = new CustomClasses.DlrsApiAccParms
                        {
                            ComCod = "0000",
                            ProcID = "KEY_SYS_KHATSELL_IPN01",
                            parm01 = searchResponse.trnx_info.mer_trnx_id,
                            parmJson2 = JsonConvert.SerializeObject(ds, Newtonsoft.Json.Formatting.Indented),
                            ds2nam = ds.DataSetName
                        };
                        string jsonds1a = await WebProcessClass.GetDlrsAppJsonData(pap1);
                        var ds1 = JsonConvert.DeserializeObject<DataSet>(jsonds1a);

                        if (ds1 != null && ds1.Tables.Count > 0 && ds1.Tables[0].Rows.Count > 0)
                        {
                            var json = JsonConvert.SerializeObject(ds1.Tables[0]);
                            var ipntranstatus = JsonConvert.DeserializeObject<List<CustomClasses.dbipnres>>(json);

                            if (ipntranstatus != null && ipntranstatus.Count > 0 &&
                                ipntranstatus[0].trnid == searchResponse.trnx_info.mer_trnx_id &&
                                ipntranstatus[0].trnstat == "IPN_REQUESTED")
                            {
                                acknowldge.ack_code = "ack001";
                                acknowldge.ack_msg = "Acknowledged Successfully.";
                            }
                            else
                            {
                                acknowldge.ack_code = "ack003";
                                acknowldge.ack_msg = "Transaction not valid or already processed.";
                            }
                        }
                        else
                        {
                            acknowldge.ack_code = "ack004";
                            acknowldge.ack_msg = "No transaction record found.";
                        }

                        DataSet ds2 = uimLinf1.CreateConfirmationDataSet(acknowldge);

                        var pap2 = new CustomClasses.DlrsApiAccParms
                        {
                            ComCod = "0000",
                            ProcID = "KEY_SYS_KHATSELL_CONFIRM01",
                            parm01 = searchResponse.trnx_info.mer_trnx_id,
                            parmJson2 = JsonConvert.SerializeObject(ds2, Newtonsoft.Json.Formatting.Indented),
                            ds2nam = ds2.DataSetName
                        };
                        string jsonds2a = await WebProcessClass.GetDlrsAppJsonData(pap2);

                    }

                    if (!response.IsSuccessStatusCode)
                    {

                        throw new Exception($"API returned {response.StatusCode}: {acknowldge}");
                    }

                    return acknowldge;
                }
                catch (Exception ex)
                {

                    return null;
                }
            }
        }


        private async Task<string> GetTokenAsync()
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

        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> GetKhatianDataList(CustomClasses.KhatianSearchModel search)
        {
            try
            {
                // Input validation
                if (search == null || string.IsNullOrEmpty(search.compcode))
                {
                    return new JsonResult(new { error = true, message = "Required parameters missing" });
                }

                uimLisLandInfo uimLinf = new uimLisLandInfo();
                string _01rsnum1a = search.rsnum ?? "";
                string _02unitcod1a = search.unitcod ?? "";
                string _03khatnum1a = CustomFunctions.UnicodeNumBan2Eng((search.khatnum1 ?? "").Trim());
                if (string.IsNullOrEmpty(_03khatnum1a)) _03khatnum1a = "%";
                string _04khtstatus1a = "%";
                string _05owner1a = (search.ownname ?? "").Trim();
                string _06father1a = (search.Father ?? "").Trim();
                string _07mother1a = (search.Mother ?? "").Trim();
                string _08spouse1a = (search.spousenam ?? "").Trim();
                string _09nid1a = CustomFunctions.UnicodeNumBan2Eng((search.nid ?? "").Trim());
                string _10breg1a = CustomFunctions.UnicodeNumBan2Eng((search.BirthId ?? "").Trim());
                string _11addr1a = (search.OwnAdd ?? "").Trim();
                string _12dagno1a = CustomFunctions.UnicodeNumBan2Eng((search.CurDag ?? "").Trim());
                if (string.IsNullOrEmpty(_12dagno1a)) _12dagno1a = "%";
                string _13skhatnum1a = (search.FormerLedger ?? "").Trim();
                string _14sdagno1a = (search.FormerDag ?? "").Trim();
                string _15csdagno1a = (search.CSDag ?? "").Trim();
                string _16ltcode1a = "%";
                string _17phone01a = (search.PhnNo ?? "").Trim();
                string _18email01a = "%";

                var pap1 = uimLinf.SetParamSearchKhatianInfo(
                    _CompCode: search.compcode,
                    _01rsnum1: _01rsnum1a,
                    _02unitcod1: _02unitcod1a,
                    _03khatnum1: _03khatnum1a,
                    _04khtstatus1: _04khtstatus1a,
                    _05owner1: _05owner1a,
                    _06father1: _06father1a,
                    _07mother1: _07mother1a,
                    _08spouse1: _08spouse1a,
                    _09nid1: _09nid1a,
                    _10breg1: _10breg1a,
                    _11addr1: _11addr1a,
                    _12dagno1: _12dagno1a,
                    _13skhatnum1: _13skhatnum1a,
                    _14sdagno1: _14sdagno1a,
                    _15csdagno1: _15csdagno1a,
                    _16ltcode1: _16ltcode1a,
                    _17phone01a: _17phone01a,
                    _18email01a: _18email01a,
                    ReqSource1: "PUBLIC"
                );

                var ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1);
                if (ds1 == null)
                {
                    return new JsonResult(new { error = true, message = "No data found" });
                }

                var KhatSearchList1a = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01a>(ds1, "Table");
                var KhatSearchList1b = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01b>(ds1, "Table1");
                var KhatSearchList1c = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01c>(ds1, "Table2");

                // Filter out unwanted statuses
                KhatSearchList1a = KhatSearchList1a
                    .Where(x => !(x.khtstatus == "বুঝারত স্তর" ||
                                  x.khtstatus == "তসদিক স্তর" ||
                                  x.khtstatus == "খসড়া প্রকাশনা স্তর" ))
                    .ToList();

                KhatSearchList1b = KhatSearchList1b
                    .Where(m => KhatSearchList1a.Any(r => r.khtnum == m.khtnum))
                    .ToList();

                KhatSearchList1c = KhatSearchList1c
                    .Where(m => KhatSearchList1a.Any(r => r.khtnum == m.khtnum))
                    .ToList();

                // Return data in the EXACT format your AJAX expects
                var result = new
                {
                    RptKhtSearch01a = KhatSearchList1a,
                    RptKhtSearch01b = KhatSearchList1b,
                    RptKhtSearch01c = KhatSearchList1c
                };

                return new JsonResult(result);
            }
            catch (Exception ex)
            {
                return new JsonResult(new { error = true, message = ex.Message });
            }
        }

        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> GetKhatianDataList_MapSearch(string compcode, string rsnum, string unitcod, string CurDag)
        {
            try
            {
                // Convert Unicode Bengali dag number to English
                string dagNoEng = CustomFunctions.UnicodeNumBan2Eng(CurDag?.Trim() ?? "");
                dagNoEng = string.IsNullOrEmpty(dagNoEng) ? "%" : dagNoEng;

                // Placeholder for land type code (not used in param)
                string ltcode = "%";

                // Prepare parameter object
                var landInfo = new uimLisLandInfo();
                var pap1 = landInfo.SetParamSearchKhatianInfo(
                    _CompCode: compcode,
                    _01rsnum1: rsnum,
                    _02unitcod1: unitcod,
                    _12dagno1: dagNoEng
                );

                // Call DLRS API for JSON data
                var ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1);
                if (ds1 == null)
                    return Json(new { message = "সার্ভার থেকে তথ্য পাওয়া যায়নি।" });

                // Convert JSON tables to strongly typed lists
                var listA = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01a>(ds1, "Table");
                var listB = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01b>(ds1, "Table1");
                var listC = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01c>(ds1, "Table2");
                 
                // Filter restricted khatian statuses
                var restrictedStatuses = new[] { "বুঝারত স্তর", "তসদিক স্তর", "খসড়া প্রকাশনা স্তর"};
                var allowedListA = listA.Where(x => !restrictedStatuses.Contains(x.khtstatus)).ToList();

                if (allowedListA.Count == 0)
                {
                    var status = listA.FirstOrDefault()?.khtstatus ?? "ম্যাপ এ প্রদর্শন বন্ধ করা";
                    var iconHtml = "⚠️";
                    var fullMessage = $"{iconHtml} এই দাগের খতিয়ান সমূহ {status} হওয়ায় সম্পূর্ণ তথ্য প্রদর্শন সম্ভব নয়। খতিয়ান পেতে  খতিয়ানের তথ্য অনুসন্ধানে ক্লিক করুন। ";
                    return Json(new { message = fullMessage });
                }

                // Filter B and C based on valid khatian numbers from A
                var validKhtNums = allowedListA.Select(x => x.khtnum).ToHashSet();
                var filteredB = listB.Where(x => validKhtNums.Contains(x.khtnum)).ToList();
                var filteredC = listC.Where(x => validKhtNums.Contains(x.khtnum)).ToList();

                // Return result to frontend
                return Json(new
                {
                    rptKhtSearch01a = allowedListA,
                    rptKhtSearch01b = filteredB,
                    rptKhtSearch01c = filteredC
                });
            }
            catch (Exception ex)
            {
                return Json(new { message = "ভুল হয়েছে: " + ex.Message });
            }
        }


        public async Task<IActionResult> KhatianView(string rsnum, string unitcod, string khatnum1)
        {
           
            
            var session = AspSession.GetCurrent(HttpContext);
            session.AppComCode = "0000";
            AspSession.SaveCurrent(HttpContext, session);

            uimLisLandInfo uimLinf1 = new uimLisLandInfo();
            var pap1 = uimLinf1.SetParamPrintKhatianInfo(
                _CompCode: session.AppComCode,
                _rsnum1: rsnum,
                _unitcod1: unitcod,
                _khatnum1: khatnum1,
                _printtype1: "DRAFT"
            );

            var ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1);

            List<RptKhatDraftOwner1> dlist1 = CustomFunctions.JsonStringToList<RptKhatDraftOwner1>(ds1, "Table");
            List<RptKhatDraftPlot1> dlist2 = CustomFunctions.JsonStringToList<RptKhatDraftPlot1>(ds1, "Table1");
            List<RptKhatDraftMain1b> dlist3 = CustomFunctions.JsonStringToList<RptKhatDraftMain1b>(ds1, "Table2");

            var datalist = new MyallDataTogether(dlist1, dlist2, dlist3);

            // 🔄 Replacing JavaScriptSerializer with System.Text.Json
            string json = System.Text.Json.JsonSerializer.Serialize(datalist, new JsonSerializerOptions
            {
                WriteIndented = false,
                PropertyNamingPolicy = null // keeps PascalCase if needed
            });

            ViewData["da"] = datalist;
            ViewData["dlist1"] = dlist1;
            ViewData["dlist2"] = dlist2;
            ViewData["dlist3"] = dlist3;
            ViewBag.JsonData = json;

            return View();
        }



    }
}
