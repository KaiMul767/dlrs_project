using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs14RptCaseLib;
using Dlrs14RptCaseLib.CaseInfo;
using Dlrs25WebApp.app_start;
using Dlrs25WebApp.App_Start;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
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
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
 
using System.Web;
 
using System.Web.Services;
using System.Windows.Documents;
using System.Xml;
 
using System.Xml.Linq;
using static Dlrs00EntityLib.CustomClasses;
 
using static Dlrs00EntityLib.CustomReportClasses;
using DataSet = System.Data.DataSet;
using JsonResult = Microsoft.AspNetCore.Mvc.JsonResult;


namespace Dlrs25WebApp.Controllers
{
    public class CaseController : Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly LmsProcessAccess _processAccess;

        public CaseController(LmsProcessAccess processAccess)
        {
            _processAccess = processAccess;
        }
        //as like katian controller from prevoius project
        private static uimLisGeneral uimGen1 = new uimLisGeneral();
        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();
         
        private string rsnum1;
        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();
        private List<CustomViewClasses.AreaListViewItem> SurveyThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomClasses.AllZoneInfCodeBook> AllZoneInfList = new List<CustomClasses.AllZoneInfCodeBook>();


        private List<CustomClasses.ThanaMouzaStatusInfo> ThanaMouzaStatusList = new List<CustomClasses.ThanaMouzaStatusInfo>();

        private List<CustomClasses.ThanaMouzaStatusInfoMap01> ThanaMouzaStatusListMap = new List<CustomClasses.ThanaMouzaStatusInfoMap01>();
        //
        private const string ApiBaseUrl = "https://sandbox.ekpay.gov.bd";
        private const string Authorization = "Basic ZHVVc2VyMjAxNDE6ZHVVc2VyUGF5bWVudDIwMTQ=";

        bool ChkedMamlaVld = true;

        public string getOtp;

        List<CustomClasses.PublicUserInfo> matchingUsers = new List<CustomClasses.PublicUserInfo>();
        List<CustomClasses.PublicUserInfo> Reguserinf = new List<CustomClasses.PublicUserInfo>();

        private uimLscCase3031 uimLsc1 = new uimLscCase3031();
        public List<CustomClasses.ResInfCodeBook> LocalStaffList = new List<CustomClasses.ResInfCodeBook>();
        private List<CustomClasses.PublicUserInfo> UserInfo01 = new List<CustomClasses.PublicUserInfo>();
        private List<CustomClasses.lsc_apply01> applistoponent = new List<CustomClasses.lsc_apply01>();
        private List<CustomClasses.lsc_apply00> applist00 = new List<CustomClasses.lsc_apply00>();



        public List<CustomClasses.lsc_apply01> ListApply01Applicant = new List<CustomClasses.lsc_apply01>();
        public List<CustomClasses.lsc_apply01> ListApply01Opponent = new List<CustomClasses.lsc_apply01>();
        public List<CustomClasses.lsc_apply00> aplicationlist = new List<CustomClasses.lsc_apply00>();



        string loginmobnu;
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult UserLogin()
        {
            // Initialize session if needed
            InitializeSessionValues(HttpContext);

            var isAuthenticatedApotti = HttpContext.Session.GetString("IsAuthenticatedApotti") ?? "false";
    var isAuthenticatedApil = HttpContext.Session.GetString("IsAuthenticatedApil") ?? "false";

    // Pass to ViewBag or ViewData
    ViewBag.IsAuthenticatedApotti = isAuthenticatedApotti.ToLower();
    ViewBag.IsAuthenticatedApil = isAuthenticatedApil.ToLower();
            // Get MamlaTypeId from session
            string mamlaTypeId = HttpContext.Session.GetString("MamlaTypeId") ?? "Apotti";
            string mamlaType;
            switch (mamlaTypeId)
            {
                case "Apotti":
                    mamlaType = "আপত্তি মামলা ব্যবস্থাপনা";
                    HttpContext.Session.SetString("MamlaHeadVal", "আপত্তি");
                    break;
                case "Apil":
                    mamlaType = "আপিল মামলা ব্যবস্থাপনা";
                    HttpContext.Session.SetString("MamlaHeadVal", "আপিল");
                    break;
                default:
                    mamlaType = "মামলা ব্যবস্থাপনা";
                    HttpContext.Session.SetString("MamlaHeadVal", "আপত্তি");
                    break;
            }
            ViewBag.MamlaHead = mamlaType;

            return View();
        }

        [Microsoft.AspNetCore.Mvc.Route("Case/CasePayment")]
        public IActionResult CasePayment()
        {
            var apply00Json = HttpContext.Session.GetString("lsc_apply00");
            var apply01Json = HttpContext.Session.GetString("lsc_apply01");

            var apply00 = string.IsNullOrEmpty(apply00Json) ? null : JsonConvert.DeserializeObject<CustomClasses.lsc_apply00>(apply00Json);
            var apply01 = string.IsNullOrEmpty(apply01Json) ? null : JsonConvert.DeserializeObject<List<CustomClasses.lsc_apply01>>(apply01Json);

            ViewBag.Apply00 = apply00;
            ViewBag.Apply01 = apply01;
            ViewBag.VerifiedCount = apply01?.Count ?? 0;
            return View();
        }

        public IActionResult SignUp()
        {
            return View();
        }


        public IActionResult OtpVerify()
        {
            return View();
        }

        public IActionResult SetMamlaType(string type, string mamlaTypeId)
        {
            if (!string.IsNullOrEmpty(mamlaTypeId))
            {
                HttpContext.Session.SetString("MamlaTypeId", mamlaTypeId);

                // Optional: also set MamlaHeadVal and MamlaType to keep session consistent
                if (mamlaTypeId == "Apotti")
                {
                    HttpContext.Session.SetString("MamlaHeadVal", "আপত্তি");
                    HttpContext.Session.SetString("MamlaType", "আপত্তি মামলা ব্যবস্থাপনা");
                }
                else if (mamlaTypeId == "Apil")
                {
                    HttpContext.Session.SetString("MamlaHeadVal", "আপিল");
                    HttpContext.Session.SetString("MamlaType", "আপিল মামলা ব্যবস্থাপনা");
                }
                else
                {
                    HttpContext.Session.SetString("MamlaHeadVal", "আপত্তি");
                    HttpContext.Session.SetString("MamlaType", "মামলা ব্যবস্থাপনা");
                }
            }

            // Redirect to login page or wherever
            return RedirectToAction("UserLogin");
        }


        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> OtpIsValid(CustomClasses.PublicUserInfo model, string submitotp)
        {
            CustomClasses.Messages msg = new CustomClasses.Messages();
            InitializeSessionValues(); // Optional: if you set any session-specific settings

            string hasSubmitotp = CustomFunctions.EncodePassword(submitotp);

            var storedOtp = HttpContext.Session.GetString("Otp");
            var storedNid = HttpContext.Session.GetString("OTPUserNid");
            var storedMobile = HttpContext.Session.GetString("OTPUserMobile");
            var storedUserId = HttpContext.Session.GetString("UsrpubId");

            DateTime? otpGeneratedTime = null;
            string storedTime = HttpContext.Session.GetString("otpGeneratedTime");
            if (!string.IsNullOrEmpty(storedTime))
            {
                if (DateTime.TryParse(storedTime, out DateTime parsedTime))
                {
                    otpGeneratedTime = parsedTime;
                }
            }

            if (submitotp == storedOtp)
            {
                if (otpGeneratedTime.HasValue)
                {
                    if (DateTime.Now <= otpGeneratedTime.Value.AddMinutes(10))
                    {
                        return RedirectToAction("SetNewPassword", "Case");
                    }
                    else
                    {
                        msg.message = "এই ওটিপির মেয়াদোত্তীর্ণ হয়ে গেছে !";
                        TempData["Message"] = msg.message;
                        return RedirectToAction("OtpVerify");
                    }
                }
                else
                {
                    TempData["Error"] = "OTP generation time not found!";
                }
            }
            else
            {
                msg.message = "ভূল ও টি পি প্রদান করেছেন !";
                TempData["Message"] = msg.message;
                return RedirectToAction("OtpVerify");
            }

            return RedirectToAction("OtpVerify", "Case");
        }



        [Microsoft.AspNetCore.Mvc.HttpPost]     
        public async Task<IActionResult> SignUp(CustomClasses.PublicUserInfo model)
        {
            var uimLsc = new uimLscCase3031();
            var pap1 = uimLsc.SetParamUserRegAttemptInfo(CompCode: "0000", usrnid: model.usrnid);
            string JsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap1);

            if (JsonDs1a != null)
            {
                TempData["ErrorMessage"] = "এই এনআইডি দিয়ে ইতিমধ্যে ব্যবহারকারী রয়েছে";
                return View(model);
            }

            string hashPass = CustomFunctions.EncodePassword(model.usrpwd);

            var usr1a = new CustomClasses.PublicUserInfo()
            {
                pubusrid = "NEWID",
                usrname = model.usrname,
                usrnid = CustomFunctions.UnicodeNumBan2Eng(model.usrnid),
                usrphone = CustomFunctions.UnicodeNumBan2Eng(model.usrphone),
                usrpwd = hashPass,
                usrcaptcha = "",
                usrmsgotp = "",
                usrrmrk = "নতুন ব্যবহারকারী নিবন্ধন",
                rowid = 0,
                rowtime = DateTime.Now
            };

            var lst1 = new List<CustomClasses.PublicUserInfo> { usr1a };
            var tbl1 = CustomFunctions.ListToDataTable(lst1);
            tbl1.TableName = "tbl1";
            DataSet ds1 = new DataSet("ds1");
            ds1.Tables.Add(tbl1);

            var pap2 = uimLsc.SetParamLscUpdatePublicUser(CompCode: "0000", pubusrid1a: usr1a.pubusrid, pubusrds1a: ds1);
            string JsonDs2a = await WebProcessClass.GetDlrsAppJsonData(pap2);

            if (JsonDs2a != null)
            {
                TempData["SuccessMessage"] = "নিবন্ধন সফল হয়েছে";
            }
            else
            {
                TempData["ErrorMessage"] = "ব্যবহারকারী নিবন্ধন ব্যর্থ হয়েছে";
            }

            return View(model);
        }



        public IActionResult CasePasswordRecovery()
        {
            return View();
        }

        private void InitializeSessionValues(HttpContext context)
        {
            if (string.IsNullOrEmpty(context.Session.GetString("MamlaTypeId")))
            {
                context.Session.SetString("MamlaTypeId", "Apotti");
            }
            if (string.IsNullOrEmpty(context.Session.GetString("MamlaHeadVal")))
            {
                context.Session.SetString("MamlaHeadVal", "আপত্তি");
            }
            if (string.IsNullOrEmpty(context.Session.GetString("MamlaType")))
            {
                context.Session.SetString("MamlaType", "আপত্তি মামলা ব্যবস্থাপনা");
            }

            // Initialize authentication flags if missing (example)
            if (string.IsNullOrEmpty(context.Session.GetString("IsAuthenticatedApotti")))
            {
                context.Session.SetString("IsAuthenticatedApotti", "false");
            }
            if (string.IsNullOrEmpty(context.Session.GetString("IsAuthenticatedApil")))
            {
                context.Session.SetString("IsAuthenticatedApil", "false");
            }
        }

        [Microsoft.AspNetCore.Mvc.HttpPost]
        [Microsoft.AspNetCore.Mvc.ValidateAntiForgeryToken]

        public async Task<IActionResult> Login(PublicUsersignInfo model)
        {
            InitializeSessionValues(HttpContext);

            // Validate model state
            if (!ModelState.IsValid)
            {
                return View(model);  // Return back to the login view with validation errors
            }

            try
            {
                // Fetch user authentication data
                var parameters = uimLsc1.FetchUserAuth("0000",model.usrnid, model.usrpwd);
                var result = await WebProcessClass.GetDlrsAppJsonData(parameters);

                // If result is not null or empty
                if (!string.IsNullOrEmpty(result))
                {
                    var userInfo = CustomFunctions.JsonStringToList<PublicUserInfo>(result, "Table");

                    if (userInfo != null && userInfo.Count > 0)
                    {
                        var user = userInfo[0];

                        // Check password against hashed password
                        string modelHashPass = CustomFunctions.EncodePassword(model.usrpwd);

                        if (user.usrnid == model.usrnid && user.usrpwd == modelHashPass)
                        {
                            // Set user info in session
                            HttpContext.Session.SetString("UserId", user.pubusrid);
                            HttpContext.Session.SetString("UserName", user.usrname);
                            HttpContext.Session.SetString("UserMobile", user.usrphone);
                            HttpContext.Session.SetString("UserNid", user.usrnid);

                            // Serialize user info to store in TempData
                            TempData["UserData"] = JsonConvert.SerializeObject(user);

                            // Create claims
                            var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.pubusrid),
                        new Claim("UserId", user.pubusrid),
                        new Claim("UserName", user.usrname)
                    };

                            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                            var authProperties = new AuthenticationProperties
                            {
                                IsPersistent = false,
                                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(2880)
                            };

                            // Sign in the user
                            await HttpContext.SignInAsync(
                                CookieAuthenticationDefaults.AuthenticationScheme,
                                new ClaimsPrincipal(claimsIdentity),
                                authProperties
                            );

                            // Set session for IsAuthenticated
                            string mamlaTypeId = HttpContext.Session.GetString("MamlaTypeId") ?? "";
                            string sessionKey = "IsAuthenticated" + mamlaTypeId;
                            HttpContext.Session.SetString(sessionKey, "true");

                            // Redirect to CaseApplication
                            return RedirectToAction("CaseApplication", "Case");
                        }
                    }
                }

                // If no user found or credentials are incorrect
                TempData["Error"] = "এনআইডি নম্বর ও পাসওয়ার্ড ভুল";
                return RedirectToAction("UserLogin", "Case");
            }
            catch (Exception ex)
            {
                // Log error
                Console.WriteLine("Login error: " + ex.Message);
                TempData["Error"] = "সিস্টেমে একটি ত্রুটি ঘটেছে।";
                return RedirectToAction("UserLogin", "Case");
            }
        }


        [HttpGet]
        [Route("Case/payment01")]
        public async Task<IActionResult> payment01(string transId)
        {
            if (string.IsNullOrEmpty(transId))
            {
                ViewBag.ErrorMessage = "Invalid transaction ID on payment process.";
                return View("Error");
            }

            ViewBag.TransId = transId;
            return View("PaymentWaitcase");
        }

        public async Task<IActionResult> paymentStatus(string transId)
        {
            try
            {
                if (string.IsNullOrEmpty(transId))
                {
                    ViewBag.ErrorMessage = "Invalid transaction ID for payment status.";
                    return View("Error");
                }

                string jsonData = null;
                var uimcase = new uimLscCase3031();
                var pap1 = uimcase.GetcaseTransinfo(transId);

                int[] delays = { 500, 1000, 2000, 3000, 5000 };
                for (int i = 0; i < delays.Length; i++)
                {
                    jsonData = await WebProcessClass.GetDlrsAppJsonData(pap1);
                    if (!string.IsNullOrEmpty(jsonData))
                        break;
                    await Task.Delay(delays[i]);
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
                string amount = dr["ammount"]?.ToString();
                string transtat = dr["trnstat"]?.ToString();

                if (transtat == "PAID")
                {
                   
                    PaymentRequestModel savedRequest = null;
                    var sessionKey = $"PaymentRequest_{transId}";
                    var sessionData = HttpContext.Session.GetString(sessionKey);

                    if (!string.IsNullOrEmpty(sessionData))
                    {
                        savedRequest = JsonConvert.DeserializeObject<PaymentRequestModel>(sessionData);
                        // Clear session after reading
                        HttpContext.Session.Remove(sessionKey);
                    }
                    else
                    {
                        // ✅ Fallback: Try to get from database if you store it there
                        ViewBag.ErrorMessage = "Payment request data not found. Please contact support with transaction ID: " + transId;
                        return View("Error");
                    }

                    string newLscApplId = string.Empty;

                    if (savedRequest != null)
                    {
                        // Set default values
                        savedRequest.Apply00.aplystat = "অনুমোদিত আবেদন";
                        savedRequest.Apply00.grnum = savedRequest.Apply00.grnum ?? "";
                        savedRequest.Apply00.crnum = savedRequest.Apply00.crnum ?? "";
                        savedRequest.Apply00.aprvbyid = savedRequest.Apply00.aprvbyid ?? "000000000000";
                        savedRequest.Apply00.pubusrid = savedRequest.userpubid ?? "";
                        savedRequest.Apply00.courtfee = savedRequest.Apply00.courtfee == 0 ? 200.0m : savedRequest.Apply00.courtfee;
                        savedRequest.Apply00.rowid = 0;
                        savedRequest.Apply00.comcod = savedRequest.Apply00.comcod ?? "000";
                        savedRequest.Apply00.unitcod = savedRequest.Apply00.unitcod ?? "000";
                        savedRequest.Apply00.rsnum = savedRequest.Apply00.rsnum ?? "";
                        savedRequest.Apply00.rsname = savedRequest.Apply00.rsname ?? "";
                        savedRequest.Apply00.desirarea = savedRequest.Apply00.desirarea ?? "";
                        savedRequest.Apply00.claimarea = savedRequest.Apply00.claimarea ?? "";
                        savedRequest.Apply00.causeref = savedRequest.Apply00.causeref ?? "";

                        // Generate application ID
                        string prefix = (savedRequest.mamlaTypeId ?? "").Trim() == "Apotti" ? "OBJ" : "APL";
                        string AppComCode1 = savedRequest.Apply00.comcod;
                        string UnitCode1 = savedRequest.Apply00.unitcod;

                        DateTime applyDate = savedRequest.Apply00.applydat == default(DateTime)
                            ? DateTime.Now
                            : savedRequest.Apply00.applydat;

                        string lscapplid1 = $"{prefix}{AppComCode1}{UnitCode1}0{applyDate:yyMM}00000";

                        // Build DataSet
                        var list00 = new List<lsc_apply00> { savedRequest.Apply00 };
                        var tbl0 = CustomFunctions.ListToDataTable(list00);
                        tbl0.TableName = "tbl0";

                        var list01 = savedRequest.Apply01 ?? new List<lsc_apply01>();
                        var tbl1 = CustomFunctions.ListToDataTable(list01);
                        tbl1.TableName = "tbl1";

                        var applyDs = new DataSet("ds1");
                        applyDs.Tables.Add(tbl0);
                        applyDs.Tables.Add(tbl1);

                        // Save application
                        var papUpdate = uimcase.SetParamLscUpdateCaseApplication(
                            CompCode: AppComCode1,
                            lscapplid1a: lscapplid1,
                            applydat1a: applyDate.ToString("yyyy-MM-dd"),
                            applyds1a: applyDs
                        );

                        string updateJson = await WebProcessClass.GetDlrsAppJsonData(papUpdate);

                        // Extract new application ID
                        if (!string.IsNullOrEmpty(updateJson))
                        {
                            var ds = JsonConvert.DeserializeObject<DataSet>(updateJson);
                            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                            {
                                newLscApplId = ds.Tables[0].Rows[0]["lscapplid"]?.ToString() ?? "";
                            }
                        }
                    }

                    // Parse customer info XML
                    if (string.IsNullOrWhiteSpace(custinfXml))
                    {
                        ViewBag.ErrorMessage = "Customer information is missing in payment data.";
                        return View("Error");
                    }

                    var xdoc1 = XDocument.Parse(custinfXml);
                    var tbl1Node = xdoc1.Descendants("tbl1").FirstOrDefault();

                    if (tbl1Node == null)
                    {
                        ViewBag.ErrorMessage = "Invalid customer XML structure.";
                        return View("Error");
                    }

                    // Build result model
                    var modelList = new List<CustomClasses.CasePaymentResultModel>
            {
                new CustomClasses.CasePaymentResultModel
                {
                    CustomerName = tbl1Node.Element("cust_name")?.Value?.Trim() ?? "",
                    CustomerEmail = tbl1Node.Element("cust_email")?.Value?.Trim() ?? "",
                    CustomerPhone = tbl1Node.Element("cust_phone")?.Value?.Trim() ?? "",
                    CustomerNid = tbl1Node.Element("cust_nid")?.Value?.Trim() ?? "",
                    Amount = amount?.Trim() ?? "0",
                    TransactionId = dr["trnid"]?.ToString()?.Trim() ?? "",
                    LscApplId = newLscApplId
                }
            };

                    return View("PaymentResultcase", modelList);
                }
                else if (transtat == "PENDING" || transtat == "PROCESSING")
                {
                    // ✅ Payment still processing
                    ViewBag.ErrorMessage = "Payment is still being processed. Please wait...";
                    ViewBag.IsProcessing = true;
                    return View("Error");
                }
                else
                {
                    // ✅ Payment failed or cancelled
                    ViewBag.ErrorMessage = $"Payment was not successful. Status: {transtat}";
                    return View("Error");
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error: " + ex.Message;
                return View("Error");
            }
        }



        [HttpGet]
        [Route("Case/PrintKhatianForAllKhatianMerge")]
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



                List<CustomReportClasses.ReportGeneralInfo> list3 = new List<CustomReportClasses.ReportGeneralInfo>();
                CustomReportClasses.ReportGeneralInfo test = new CustomReportClasses.ReportGeneralInfo();
                var pap1 = this.uimLsc1.SetParamLscIndivCaseApplicationInfo("4105", unitcod1a: "010510043", lscapplid1a: "OBJ41050105100430250300006", pubusrid1a: "");
                string JsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap1);
                this.aplicationlist = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply00>(JsonDs1a, "Table");
                this.ListApply01Applicant = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs1a, "Table1");
                this.ListApply01Opponent = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs1a, "Table2");

                List<Object> list2 = new List<Object>();
                list2.Add(aplicationlist);
                list2.Add(ListApply01Applicant);
                list2.Add(ListApply01Opponent);
                list3.Add(test);

                var uimLsc = new uimLscCase3031();
                var pap2 = uimLsc.CaseMouzaParmDate(CompCode: "4105", unitcod1a: "010510043", casetype: "আপত্তি মামলা");
                string JsonDs12a = await WebProcessClass.GetDlrsAppJsonData(pap2);
                var casemoujaperm = CustomFunctions.JsonStringToList<CustomClasses.Mouzacaseparm>(JsonDs12a, "Table").Where(x => x.unitcod == "010510043").ToList();

                //string selectedText = ""; 
                //string mouza = selectedText?.Substring(selectedText.IndexOf('-') + 2);
                //string dist = this.autoDistSearch.SelectedText?.ToString();
                //string thana = this.autoThanaSearch.SelectedText?.ToString();
                //string jlno = selectedText?.Substring(0, 3);
                string skhtnum = aplicationlist[0].skhtnum;
                list3[0].RptParVal1 = "ঢাকা";
                list3[0].RptParVal2 = "ঢাকা";
                list3[0].RptParVal3 = "ঢাকা";
                list3[0].RptParVal4 = "043";
                list3[0].RptParVal5 = this.aplicationlist[0].grnum;
                list3[0].RptParVal6 = "2025-0001";
                list3[0].RptParVal7 = aplicationlist.FirstOrDefault()?.shetnum;
                list3[0].RptParVal8 = aplicationlist.FirstOrDefault()?.pltnum;
                list3[0].RptParVal9 = this.ListApply01Opponent.FirstOrDefault()?.khtnum;
                list3[0].RptParVal10 = skhtnum; list3[0].RptParVal13 = casemoujaperm[0].SEALDESC;

                LocalReport rpt1 = await GetLocalReport("CaseInfoWeb.RptObjection1W", list2, null, list3);
                // Render PDF from LocalReport
                byte[] pdfBytes = rpt1.Render("PDF"); // <-- This generates valid PDF bytes

                if (pdfBytes == null || pdfBytes.Length == 0)
                    return File(Encoding.UTF8.GetBytes("No khatian data found"), "text/plain");

                // Since you have only one hardcoded PDF, you can return it directly
                return File(pdfBytes, "application/pdf", "Khatian.pdf");
            }
            catch (Exception ex)
            {
                return File(Encoding.UTF8.GetBytes("Error: " + ex.Message), "text/plain");
            }
        }



        //[HttpGet]
        //[Route("Case/PrintKhatianForAllKhatianMerge")]
        //public async Task<IActionResult> PrintKhatianForAllKhatianMerge(string id)
        //{
        //    if (string.IsNullOrEmpty(id))
        //        return File(Encoding.UTF8.GetBytes("Invalid request: missing id"), "text/plain");

        //    try
        //    {
        //        // Decode and decrypt ID (optional, keep as-is)
        //        string decodedBase64 = Uri.UnescapeDataString(id);
        //        string decrypted = EncryptionHelper.Decode(decodedBase64);

        //        // Split by semicolon if multiple khatians (not needed for single hardcoded OBJ)
        //        var khatianTokens = decrypted.Split(';', StringSplitOptions.RemoveEmptyEntries);

        //        var individualPdfs = new List<byte[]>();

        //        // Hardcoded report data
        //        var list3 = new List<CustomReportClasses.ReportGeneralInfo>();
        //        var reportInfo = new CustomReportClasses.ReportGeneralInfo();
        //        list3.Add(reportInfo);

        //        // Hardcoded application data
        //        var aplicationlist = new List<CustomClasses.lsc_apply00>
        //{
        //    new CustomClasses.lsc_apply00
        //    {
        //        skhtnum = "SKHT1234",
        //        grnum = "GR12345",
        //        shetnum = "868",
        //        pltnum = "201"
        //    }
        //};

        //        var ListApply01Applicant = new List<CustomClasses.lsc_apply01>
        //{
        //    new CustomClasses.lsc_apply01 { }
        //};

        //        var ListApply01Opponent = new List<CustomClasses.lsc_apply01>
        //{
        //    new CustomClasses.lsc_apply01 { khtnum = "OBJ41050105100430250300009" }
        //};

        //        var casemoujaperm = new List<CustomClasses.Mouzacaseparm>
        //{
        //    new CustomClasses.Mouzacaseparm { SEALDESC = "সীল" }
        //};

        //        var list2 = new List<object> { aplicationlist, ListApply01Applicant, ListApply01Opponent };

        //        // Hardcoded RptParVal values
        //        reportInfo.RptParVal1 = "ঢাকা";                                        // mouza
        //        reportInfo.RptParVal2 = "ঢাকা";                                        // thana
        //        reportInfo.RptParVal3 = "ঢাকা";                                        // district
        //        reportInfo.RptParVal4 = "043";                                         // jlno
        //        reportInfo.RptParVal5 = aplicationlist[0].grnum;                       // grnum
        //        reportInfo.RptParVal6 = "2025-0001";                                   // application ID
        //        reportInfo.RptParVal7 = aplicationlist[0].shetnum;                     // shetnum
        //        reportInfo.RptParVal8 = aplicationlist[0].pltnum;                      // pltnum
        //        reportInfo.RptParVal9 = ListApply01Opponent[0].khtnum;                 // opponent khtnum (OBJ)
        //        reportInfo.RptParVal10 = aplicationlist[0].skhtnum;                    // skhtnum
        //        reportInfo.RptParVal13 = casemoujaperm[0].SEALDESC;                    // SEALDESC

        //        // Generate the report (replace with actual report template)
        //        LocalReport rpt1 = await GetLocalReport("CaseInfoWeb.RptObjection1W", list2, null, list3);

        //        // Render PDF from LocalReport
        //        byte[] pdfBytes = rpt.Render("PDF"); // <-- This generates valid PDF bytes

        //        if (pdfBytes == null || pdfBytes.Length == 0)
        //            return File(Encoding.UTF8.GetBytes("No khatian data found"), "text/plain");

        //        // Since you have only one hardcoded PDF, you can return it directly
        //        return File(pdfBytes, "application/pdf", "Khatian.pdf");
        //    }
        //    catch (Exception ex)
        //    {
        //        return File(Encoding.UTF8.GetBytes("Error: " + ex.Message), "text/plain");
        //    }
        //}

        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> GetPaymentInfoPraent([FromBody] CustomClasses.PaymentRequestModel request)
        {
            var result = await this.InitiatePayment1(request);
            return Json(result);
        }


        public async Task<CustomClasses.PaymentResponse> InitiatePayment1([FromBody] CustomClasses.PaymentRequestModel request)
        {
            var responseObj = new CustomClasses.PaymentResponse();
            try
            {
                var pap1 = uimLsc1.SetParamLscPubid(request.userpubid);
                string Jsonds1 = await WebProcessClass.GetDlrsAppJsonData(pap1);
                var userInfo = CustomFunctions.JsonStringToList<PublicUserInfo>(Jsonds1, "Table");

                string Stokeninfocase = Guid.NewGuid().ToString("N");
                var pap2 = uimLsc1.setParamInitiatateCasePayment(userInfo[0], request, Stokeninfocase);
                var jsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap2);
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
                string ttoken = dr1["ttoken"]?.ToString()?.Trim() ?? "";

                if (string.IsNullOrEmpty(custinfXml))
                {
                    responseObj.Status = "Failed";
                    responseObj.Message = "Customer info not found";
                    return responseObj;
                }

                var xdoc = XDocument.Parse(custinfXml);
                var tbl1 = xdoc.Descendants("tbl1").FirstOrDefault();

                var customer = new CustomClasses.PublicUserInfo
                {
                    usrname = tbl1?.Element("cust_name")?.Value?.Trim() ?? "",
                    usrphone = tbl1?.Element("cust_phone")?.Value?.Trim() ?? "",
                    usrnid = tbl1?.Element("cust_nid")?.Value?.Trim() ?? ""
                };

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
                        c_uri = "http://103.159.73.219:8035/Case/paymentCancel",
                        f_uri = "http://103.159.73.219:8035/Case/paymentFailed",
                        s_uri = $"http://103.159.73.219:8035/Case/payment01?transId={tranid}&token={ttoken}"
                    },
                    cust_info = new
                    {
                        cust_email = "ahamedshakkhor@gmail.com",
                        cust_id = customer?.pubusrid ?? "CUST_" + DateTime.Now.Ticks,
                        cust_mail_addr = "ahamedshakkhor@gmail.com",
                        cust_mobo_no = customer?.usrphone,
                        cust_name = customer?.usrname
                    },
                    trns_info = new
                    {
                        ord_det = DateTime.UtcNow.AddHours(6).ToString("yyyy-MM-dd"),
                        ord_id = tranid,
                        trnx_amt = "5",//amount, // ✅ FIXED: Using actual amount
                        trnx_currency = "BDT",
                        trnx_id = tranid
                    },
                    ipn_info = new
                    {
                        ipn_channel = "3",
                        ipn_email = "your-email@example.com",
                        ipn_uri = "http://103.159.73.219:8033/DlrsAPI2025WEB/api/CaseIpnConfirmation"
                    },
                    mac_addr = "103.159.73.219"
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
                    // ✅ FIXED: Store in Session with transaction ID as key for reliability
                    var sessionKey = $"PaymentRequest_{tranid}";
                    HttpContext.Session.SetString(sessionKey, JsonConvert.SerializeObject(request));

                    var pap3 = uimLsc1.SaveTransactionInfoWebCase(tranid, tokenResponse.secure_token, tokenResponse);
                    var jsonDs2a = await WebProcessClass.GetDlrsAppJsonData(pap3);

                    responseObj.Status = "Success";
                    responseObj.Token = tokenResponse.secure_token;
                    responseObj.TransactionId = tranid;
                    responseObj.TokenExpireTime = tokenResponse.token_exp_time ?? "N/A";
                    responseObj.Message = tokenResponse.msg_det;
                    responseObj.RedirectUrl = $"https://pg.ekpay.gov.bd/ekpaypg/v1?sToken={tokenResponse.secure_token}&trnsID={tranid}";
                    responseObj.ResultPageUrl = $"http://103.159.73.219:8035/Case/payment01?transId={tranid}&token={ttoken}";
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


        public IActionResult CaseApplication()
        {
            InitializeSessionValues(HttpContext);

            ViewBag.IsAuthenticated = User.Identity.IsAuthenticated;
            ViewBag.AuthenticationType = User.Identity.AuthenticationType;
            ViewBag.Name = User.Identity.Name;

            string userId = HttpContext.Session.GetString("UserId");

            ViewBag.SessionUserId = userId;

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("UserLogin");
            }
            
            return View();
        }  

        public IActionResult DuplicateApplication()
        {
            return View();
        }

        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<Microsoft.AspNetCore.Mvc.JsonResult> GetDivisionList()
        {
            var session = AspSession.GetCurrent(HttpContext);
            session.AppComCode = "0000";
            AspSession.SaveCurrent(HttpContext, session); // Save the updated session state

            var area=await _processAccess.GetDivisionDistrictThanaList();

            //var divisionList = session.DivisionAreaList?.ToList() ?? new List<uimLisGeneral.AreaListViewItem>();
            return Json(area);
        }

        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> GetDistrictListDivisionWise(string divid)
        {
            var session = AspSession.GetCurrent(HttpContext);
            session.AppComCode = "0000";
            AspSession.SaveCurrent(HttpContext, session);

            uimLisGeneral uimgen1 = new uimLisGeneral();

            var pap2 = uimgen1.SetParamAreaInfCodeBook(session.AppComCode, divid.Substring(0, 2), "2");

            if (_processAccess.FindDbName() == session.AppSysDbName)
            {
                pap2 = uimgen1.SetParamSysAreaInfCodeBook(session.AppComCode, divid.Substring(0, 2), "2");
            }

            string ds2 = await WebProcessClass.GetDlrsAppJsonData(pap2);

            var lst1 = string.IsNullOrEmpty(ds2)
                ? new List<CustomViewClasses.AreaListViewItem>()
                : CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(ds2, "Table");

            lst1 = lst1.FindAll(x => x.comcod != "4198").ToList();

            return new JsonResult(lst1);
        }


        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> GetSurveyListDistrictWise(string districtid, string comcod)
        {
            var uimGen1 = new uimLisGeneral();
            var surveyLst = new List<CustomReportClasses.RptSurveyInfo01>();
            var surveyLstMain = new List<CustomReportClasses.RptSurveyInfo01>();

            string comcod2 = "";
            string zonedbname = "";
            int found = 0;

            // Get zone info list (you can also cache this in session for performance)
            var zoneList = await _processAccess.GetAllZoneList();

            foreach (var item in zoneList)
            {
                if (item.comcod == comcod)
                {
                    comcod2 = item.comcod;
                    zonedbname = item.zonedbname;
                    found = 1;

                    // Update session
                    var session = AspSession.GetCurrent(HttpContext);
                    session.AppComCode = item.comcod;
                    session.AppDbName = item.zonedbname;
                    AspSession.SaveCurrent(HttpContext, session);
                    break;
                }
            }

            if (found==1)
            {
                surveyLst = await GetSurveyInformationPerDistrict(comcod2, zonedbname);
            }

            if (surveyLst != null)
            {
                foreach (var item in surveyLst)
                {
                    var pap2 = uimLinf1.SetParamForSurveyThanaInfoList(comcod2, item.rsnum);

                    string ds2 = await WebProcessClass.GetDlrsAppJsonData(pap1: pap2);

                    if (!string.IsNullOrEmpty(ds2))
                    {
                        var lst1 = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(ds2, "Table");
                        var obj = lst1.Find(x => x.unitcod1 == districtid);

                        if (obj != null)
                        {
                            surveyLstMain.Add(item);
                        }
                    }
                }
            }

            return new JsonResult(surveyLstMain);
        }


        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> GetThanaListBySurvey(string districtid, string rsno1)
        {
            // Ensure districtid is valid
            if (string.IsNullOrEmpty(districtid) || districtid.Length < 4)
                return BadRequest("Invalid district ID");

            // Load the data
            await GetThanaMouzaStatusList(rsno1, districtid.Substring(0, 4));

            // Group and select the first entry per unique upzcod
            var thListMain = this.ThanaMouzaStatusList?
                .GroupBy(obj => obj.upzcod)
                .Select(group => group.First())
                .ToList();

            // Return as JSON
            return Json(thListMain);
        }


        [Microsoft.AspNetCore.Mvc.HttpPost]                                                                      
        public async Task<JsonResult> GetMouzaListBySurvey(string rsno1, string thanaid, string comcod)
        {
            // new mridul 18-01-24
            await GetThanaMouzaStatusList(rsno1, thanaid.Substring(0, 4));

            var lst1 = this.ThanaMouzaStatusList
                .Where(x => x.unitcod != null && x.unitcod.Length >= 6 &&
                            thanaid != null && thanaid.Length >= 6 &&
                            x.unitcod.Substring(0, 6) == thanaid.Substring(0, 6))
                .ToList();

            return new JsonResult(lst1);
        }

        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> GetSheetListBySurvey(string rsnum, string comcod, string unitcod)
        {
            CustomClasses.DlrsApiAccParms pap1 = uimLinf1.SetParamForMapInfoList(comcod, rsnum, unitcod); // 010510091
            var session = AspSession.GetCurrent(HttpContext);
            string ds1 = await WebProcessClass.GetDlrsAppJsonData(
                    pap1: pap1);

            return new JsonResult(ds1);
        }

        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<JsonResult> GetplotListBySurve01(string rsnum, string comcod, string unitcod, string shetnum)
        {
            CustomClasses.DlrsApiAccParms pap1 = uimLinf1.SetParamForPlotDataSheet(comcod, rsnum, unitcod, shetnum);
            var session = AspSession.GetCurrent(HttpContext);
            string ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1: pap1);

            return new JsonResult(ds1); // No MaxJsonLength needed
        }




        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> GetKhatianDataListcase(
            string rsnum,
            string comcod,
            string unitcod,
            string CurDag,
            string khtnum,
            string ownernam)
        {
            try
            {
                var session = AspSession.GetCurrent(HttpContext);
                uimLisLandInfo uimLinf = new uimLisLandInfo();

                string _01rsnum1a = rsnum;
                string _02unitcod1a = unitcod; // correct assignment
                string _03khatnum1a = CustomFunctions.UnicodeNumBan2Eng(khtnum?.Trim() ?? "");
                _03khatnum1a = string.IsNullOrEmpty(_03khatnum1a) ? "%" : _03khatnum1a;
                string _05owner11 = ownernam;
                string _12dagno1a = CustomFunctions.UnicodeNumBan2Eng(CurDag?.Trim() ?? "");


                var pap1 = uimLinf.SetParamSearchKhatianInfo(
                  _CompCode: session.AppComCode,
                  _01rsnum1: _01rsnum1a,
                  _02unitcod1: _02unitcod1a,
                  _03khatnum1: _03khatnum1a,
                  _04khtstatus1: "",
                  _05owner1: "",
                  _06father1: "",
                  _07mother1: "",
                  _08spouse1: "",
                  _09nid1: "",
                  _10breg1: "",
                  _11addr1: "",
                  _12dagno1: _12dagno1a,
                  _13skhatnum1: "",
                  _14sdagno1: "",
                  _15csdagno1: "",
                  _16ltcode1: "",
                  _17phone01a: "",
                  _18email01a: "",
                  ReqSource1: "PUBLIC"
              );



                string ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1);
                if (ds1 == null)
                    return Json("Error");

                var KhatSearchList1a = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01a>(ds1, "Table");
                var KhatSearchList1b = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01b>(ds1, "Table1");
                var KhatSearchList1c = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01c>(ds1, "Table2");

                KhatSearchList1a = KhatSearchList1a
                    .Where(x => !new[] {
                        "বুঝারত স্তর", "তসদিক স্তর", "খসড়া প্রকাশনা স্তর",
                        //"চূড়ান্ত প্রকাশনা সম্পাদিত", "চূড়ান্ত যাঁচ স্তর"
                    }.Contains(x.khtstatus))
                    .ToList();

                KhatSearchList1b = KhatSearchList1b
                    .Where(b => KhatSearchList1a.Any(a => a.khtnum == b.khtnum))
                    .ToList();

                KhatSearchList1c = KhatSearchList1c
                    .Where(c => KhatSearchList1a.Any(a => a.khtnum == c.khtnum))
                    .ToList();

                var datalist1 = new GetheringClass(KhatSearchList1a, KhatSearchList1b, KhatSearchList1c);

                // You can return it directly; ASP.NET Core handles JSON serialization
                return new JsonResult(datalist1)
                {
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }



        [Microsoft.AspNetCore.Mvc.HttpPost]

        public async Task<JsonResult> GetAllCaseDagWise(string rsnum, string comcod, string unitcod, string shetNo, string CurDag, string lscapplid1, string mouzaName, string getdata01)
        {
            var session = AspSession.GetCurrent(HttpContext);
            try
            {
                uimLisLandInfo uimLinf = new uimLisLandInfo();

                string _01rsnum1a = rsnum;
                string _02unitcod1a = unitcod;
                string _03dagno1a = CustomFunctions.UnicodeNumBan2Eng(CurDag.Trim());
                string _05lscapplid1a = lscapplid1;

                CustomClasses.DlrsApiAccParms pap1 = uimLinf.SetParamUserDagWise(
                    _CompCode: session.AppComCode,
                    _01rsnum1: _01rsnum1a,
                    _02unitcod1: _02unitcod1a,
                    _03dagno1: _03dagno1a,
                    _04shetNo: shetNo,
                    _05lscapplid1: lscapplid1,
                    _06getdata: getdata01
                );

                var ds1 = await WebProcessClass.GetDlrsAppJsonData(pap1: pap1);
                if (ds1 == null)
                    return Json("Error");

                List<CustomClasses.ApilUserCaseData> KhatSearchList1a =
                    CustomFunctions.JsonStringToList<CustomClasses.ApilUserCaseData>(ds1, "Table");

                var filteredList = KhatSearchList1a.Where(item => item.lscapplid.StartsWith("OBJ") && item.aplystat == "শুনানী চলমান").ToList();

                return Json(filteredList);
            }
            catch (Exception ex)
            {
                return Json(ex.Message.ToString());
            }
        }


        public class AdditionalRptData
        {
            public string mouza { get; set; }
            public string dist { get; set; }
            public string thana { get; set; }
            public string sheetno { get; set; }
            public string dagno { get; set; }
        }

        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> SaveCaseData(CustomClasses.lsc_apply00 apply00, List<CustomClasses.lsc_apply01> apply01, AdditionalRptData additionalData)
        {
            string skhtnum = apply00.skhtnum;
            string spltnum = apply00.spltnum;

            TempData["skhtnum"] = skhtnum;
            TempData["spltnum"] = spltnum;

            TempData["SelectedMouza"] = additionalData.mouza;
            TempData["SelectedDist"] = additionalData.dist;
            TempData["SelectedThana"] = additionalData.thana;
            TempData["SelectedSheetno"] = additionalData.sheetno;
            TempData["SelectedDagno"] = additionalData.dagno;

            HttpContext.Session.SetString("skhtnum", skhtnum);
            HttpContext.Session.SetString("spltnum", spltnum);

            HttpContext.Session.SetString("SelectedMouza", additionalData.mouza ?? "");
            HttpContext.Session.SetString("SelectedDist", additionalData.dist ?? "");
            HttpContext.Session.SetString("SelectedThana", additionalData.thana ?? "");
            HttpContext.Session.SetString("SelectedSheetno", additionalData.sheetno ?? "");
            HttpContext.Session.SetString("SelectedDagno", additionalData.dagno ?? "");

            HttpContext.Session.SetString("lsc_apply00", JsonConvert.SerializeObject(apply00));
            HttpContext.Session.SetString("lsc_apply01", JsonConvert.SerializeObject(apply01));
            HttpContext.Session.SetString("AdditionalData", JsonConvert.SerializeObject(additionalData));

            return Json(new { success = true });
        }


        [Microsoft.AspNetCore.Mvc.HttpPost]
        public IActionResult VerifyAndStoreCount([FromForm] int count)
        {
            var apply01Json = HttpContext.Session.GetString("lsc_apply01");

            if (string.IsNullOrEmpty(apply01Json))
            {
                return Ok(new { success = false });
            }

            var apply01 = JsonConvert.DeserializeObject<List<CustomClasses.lsc_apply01>>(apply01Json);
            int actualCount = apply01?.Count ?? 0;

            if (count != actualCount)
            {
                return Ok(new { success = false });
            }

            HttpContext.Session.SetString("VerifiedCount", count.ToString());

            return Ok(new { success = true });
        }




        public IActionResult CasePreview()
        {
            var apply00Json = HttpContext.Session.GetString("lsc_apply00");
            var apply01Json = HttpContext.Session.GetString("lsc_apply01");
            var additionalDataJson = HttpContext.Session.GetString("AdditionalData");

            if (string.IsNullOrEmpty(apply00Json) || string.IsNullOrEmpty(apply01Json))
            {
                return RedirectToAction("CaseApplication");
            }

            var apply00 = JsonConvert.DeserializeObject<CustomClasses.lsc_apply00>(apply00Json);
            var apply01 = JsonConvert.DeserializeObject<List<CustomClasses.lsc_apply01>>(apply01Json);

            // Save deserialized objects if needed (not necessary in ASP.NET Core unless for reuse)
            HttpContext.Session.SetString("Skhtnum", apply00.skhtnum ?? "");
            HttpContext.Session.SetString("Spltnum", apply00.spltnum ?? "");

            ViewBag.Skhtnum = apply00.skhtnum;
            ViewBag.Spltnum = apply00.spltnum;

            if (!string.IsNullOrEmpty(additionalDataJson))
            {
                var additionalData = JsonConvert.DeserializeObject<AdditionalRptData>(additionalDataJson);

                ViewBag.SelectedMouza = additionalData?.mouza;
                ViewBag.SelectedDist = additionalData?.dist;
                ViewBag.SelectedThana = additionalData?.thana;
                ViewBag.SelectedSheetno = additionalData?.sheetno;
                ViewBag.SelectedDagno = additionalData?.dagno;
            }

            return View(Tuple.Create(apply00, apply01));
        }



        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> VerifyDate(string unitcode, string casetype, string todayDateTime)
        {
            //var session = AspSession.GetCurrent(HttpContext);
            try
            {

                CustomClasses.DlrsApiAccParms pap1 = uimLsc1.setverifydate(
                    "0000", unitcode, casetype, todayDateTime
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


            return Json(new { permissionDate = "56761676" }); // for another occured
        }
        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> GetMouzaBasedUpazila(string comcod, string unitcod, string casetype)
        {
            try
            {

                var pap2 = uimLsc1.CaseMouzaParmDate(
                   CompCode: comcod,
                   unitcod1a: unitcod,
                   casetype: casetype
                   );

                string JsonDs12a = await WebProcessClass.GetDlrsAppJsonData(pap2);
                var casemoujaperm = CustomFunctions.JsonStringToList<CustomClasses.Mouzacaseparm>(JsonDs12a, "Table").ToList();
                return Json(casemoujaperm);

            }
            catch (Exception ex)
            {
                return File(System.Text.Encoding.UTF8.GetBytes("Error: " + ex.Message), "text/plain");
            }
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

        private async Task GetThanaMouzaStatusList(string surveyId, string zilaId)
        {
            var session = AspSession.GetCurrent(HttpContext); // Get current session
            var pap1 = SetParamSysMouzaStatusList01(  session.AppComCode,surveyId, zilaId);

            string ds1 = await WebProcessClass.GetDlrsAppJsonData(
                    pap1: pap1);

            if (string.IsNullOrEmpty(ds1))
                return;

            List<CustomClasses.ThanaMouzaStatusInfo> areaList =
                CustomFunctions.JsonStringToList<CustomClasses.ThanaMouzaStatusInfo>(ds1, "Table");

            this.ThanaMouzaStatusList = areaList;
        }



        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> GetAllCaseInfo()
        {
            try
            {
                string json;
                using (var reader = new StreamReader(Request.Body))
                {
                    json = await reader.ReadToEndAsync();
                }

                var caseData = JsonConvert.DeserializeObject<CaseDataModel>(json);
                if (caseData == null)
                {
                    return new JsonResult(new { success = false, message = "Invalid data received." });
                }

                var mainTableList = caseData.MainTableData
                    .Select(item => (CustomReportClasses.MainTableModel)item).ToList();

                var plaintifList = caseData.PlaintiffsData
                    .Select(item => (CustomReportClasses.PlaintiffModel)item).ToList();
                plaintifList.ForEach(item => item.caseside = "আপত্তিকারী পক্ষের বিবরণ");

                var defendantsList = caseData.DefendantsData
                    .Select(item => (CustomReportClasses.DefendantModel)item).ToList();
                defendantsList.ForEach(item => item.caseside = "আপত্তি প্রতিপক্ষের বিবরণ");

                var extradataList = caseData.ExtraData
                    .Select(item => (CustomReportClasses.ExtraData)item).ToList();

                string additionalDataJson = HttpContext.Session.GetString("AdditionalData");

                CustomReportClasses.AreaDataModel additionalData = null;
                if (!string.IsNullOrEmpty(additionalDataJson))
                {
                    additionalData = JsonConvert.DeserializeObject<CustomReportClasses.AreaDataModel>(additionalDataJson);
                }
                var additionalDataList = new List<CustomReportClasses.AreaDataModel> { additionalData };

                mainTableList[0].username = HttpContext.Session.GetString("UserName");
                mainTableList[0].usernid = HttpContext.Session.GetString("UserNid");

                var reportDataSet = new List<object> { mainTableList, plaintifList, defendantsList, extradataList, additionalDataList };

                LocalReport rpt1 = await GetLocalReport("CaseInfoWeb.Report1W", reportDataSet, null, null);

                string reportType = "PDF";
                string deviceInfo =
                    "<DeviceInfo>" +
                    "  <OutputFormat>PDF</OutputFormat>" +
                    "  <PageWidth>8.5in</PageWidth>" +
                    "  <PageHeight>11in</PageHeight>" +
                    "  <MarginTop>0.5in</MarginTop>" +
                    "  <MarginLeft>1in</MarginLeft>" +
                    "  <MarginRight>1in</MarginRight>" +
                    "  <MarginBottom>0.5in</MarginBottom>" +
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

        public static async Task<LocalReport> GetLocalReport(string rptName, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            string assemblyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Dlrs14RptCaseLib.dll");
            Assembly assembly = Assembly.LoadFrom(assemblyPath);
            string[] resourceNames = assembly.GetManifestResourceNames();
            string resourceNameToLoad = "Dlrs14RptCaseLib." + rptName + ".rdlc";
            Stream resourceStream = assembly.GetManifestResourceStream(resourceNameToLoad)
                                    ?? throw new Exception("Resource" + resourceNameToLoad + "not found in assembly");
            LocalReport Rpt1a = new LocalReport
            {
                DisplayName = rptName
            };
            Rpt1a.LoadReportDefinition(resourceStream);
            Rpt1a.DataSources.Clear();
            Rpt1a.SetParameters(new ReportParameter("ParmCompNam1", "Department of Land Record & Survey"));
            //Rpt1a.SetParameters(new ReportParameter("ParmFooter1", "Print Source: TerminalID, UserID, Session, Print Date & Time"));
            Rpt1a.SetParameters(new ReportParameter("ParmFooter1", "Print Source: " + System.Environment.MachineName + "," + (DateTime.Now.Year > 1900 ? DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt") : DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt"))));


            if (UserDataset != null)
            {
                List<CustomReportClasses.ReportGeneralInfo> list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
                Rpt1a.SetParameters(new ReportParameter("ParmCompNam1", list3[0].RptCompName));
                Rpt1a.SetParameters(new ReportParameter("ParmFooter1", "Print Source: " + System.Environment.MachineName + "," + (DateTime.Now.Year > 1900 ? DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt") : DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt"))));
            }

            switch (Rpt1a.DisplayName.Trim())
            {
                case "CaseInfoWeb.RptObjection1W":
                case "CaseInfoWeb.RptApilW": Rpt1a = await SetCase_RptObjection1(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "CaseInfoWeb.RptOrderLetter1W": Rpt1a = await SetCase_RptOrderLetter1(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "CaseInfoWeb.RptTransactionsW": Rpt1a = await SetCase_RptTransactions(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "CaseInfoWeb.RptTransactionsDupW": Rpt1a = await SetCase_RptTransactionsDup(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "CaseInfoWeb.RptObjectionDraftW": Rpt1a = await SetCase_RptObjectionDraft(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "CaseInfoWeb.Report1W": Rpt1a = await SetCase_Report1(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;

            }
            Rpt1a.Refresh();
            return await Task.FromResult(Rpt1a);
        }

        private static async Task<Microsoft.Reporting.NETCore.LocalReport> SetCase_Report1(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            List<Object> lstMain = (List<Object>)RptDataSet;
            var ls1 = (List<CustomReportClasses.MainTableModel>)lstMain[0];
            var ls2 = (List<CustomReportClasses.PlaintiffModel>)lstMain[1];
            var ls3 = (List<CustomReportClasses.DefendantModel>)lstMain[2];
            var ls4 = (List<CustomReportClasses.ExtraData>)lstMain[3];
            var ls5 = (List<CustomReportClasses.AreaDataModel>)lstMain[4];


            // Retrieve parameters from the main table data
            string spltnum = ls1.Count > 0 ? ls1[0].spltnum : string.Empty;
            string pltnum = ls1.Count > 0 ? ls1[0].pltnum : string.Empty;
            DateTime today = DateTime.Today;
            string todaydat = today.ToString("dd-MM-yyyy");

            string mouza = ls5.Count > 0 ? ls5[0].mouza : string.Empty;
            string thana = ls5.Count > 0 ? ls5[0].thana : string.Empty;

            string dist = ls5.Count > 0 ? ls5[0].dist : string.Empty;


            Rpt1a.SetParameters(new ReportParameter("ParamSpltnum", spltnum));
            Rpt1a.SetParameters(new ReportParameter("ParamPltnum", pltnum));
            Rpt1a.SetParameters(new ReportParameter("RptParamDate", todaydat));
            Rpt1a.SetParameters(new ReportParameter("ReportParamMouza", mouza));
            Rpt1a.SetParameters(new ReportParameter("ReportParamThana", thana));
            Rpt1a.SetParameters(new ReportParameter("ReportParamDist", dist));
            Rpt1a.DataSources.Add(new ReportDataSource("MainDataSet1", ls1));
            Rpt1a.DataSources.Add(new ReportDataSource("PlaintiffDataSet1", ls2));
            Rpt1a.DataSources.Add(new ReportDataSource("DefendantDataSet1", ls3));
            Rpt1a.DataSources.Add(new ReportDataSource("ExtraDataSet1", ls4));
            Rpt1a.DataSources.Add(new ReportDataSource("AreaDataset1", ls5));


            return await Task.FromResult(Rpt1a);
        }

        private static async Task<LocalReport> SetCase_RptTransactions(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            List<CustomReportClasses.ReportGeneralInfo> list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            List<Object> lstMain = (List<Object>)RptDataSet;
            List<Object> lstTrId = (List<Object>)RptDataSet2;

            var trID = lstTrId[0].ToString();
            var pubName = lstTrId[1].ToString();
            var pubNid = lstTrId[2].ToString();


            var ls1 = (List<CustomReportClasses.ReportCaseApplication>)lstMain[0];
            var ls2 = (List<CustomClasses.lsc_apply01>)lstMain[1];
            var ls3 = (List<CustomClasses.lsc_apply01>)lstMain[2];

            var uimLsc = new uimLscCase3031(); //for non static feild use locally
            var pap1 = uimLsc.SetParamTransactionInfo(trID);
            string json2 = await WebProcessClass.GetDlrsAppJsonData(pap1);

            List<CustomClasses.Transaction> transList = new List<CustomClasses.Transaction>();
            transList = CustomFunctions.JsonStringToList<CustomClasses.Transaction>(json2, "Table");

            System.Diagnostics.Debug.WriteLine("Data being passed to RptDataSet1: " + JsonConvert.SerializeObject(list3));

            Rpt1a.SetParameters(new ReportParameter("publisherName", pubName));
            Rpt1a.SetParameters(new ReportParameter("publisherNid", pubNid));

            Rpt1a.DataSources.Add(new Microsoft.Reporting.NETCore.ReportDataSource("RptDataSet1", ls1));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", ls2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet3", ls3));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet4", transList));
            return await Task.FromResult<LocalReport>(Rpt1a);


        }

        private static async Task<LocalReport> SetCase_RptTransactionsDup(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportCaseDuplicatePayment>)RptDataSet;

            System.Diagnostics.Debug.WriteLine("Data being passed to RptDataSet1: " + JsonConvert.SerializeObject(list3));

            DateTime today = DateTime.Today;
            string todaydat = today.ToString("dd-MM-yyyy");

            string rsname = list3.Count > 0 ? list3[0].joripid : string.Empty;
            string mamlano = list3.Count > 0 ? list3[0].lscapplid : string.Empty;
            string trsnsId = list3.Count > 0 ? list3[0].transactionId : string.Empty;
            string totalfee = list3.Count > 0 ? list3[0].totalBalance : string.Empty;
            string mouza = list3.Count > 0 ? list3[0].mouza : string.Empty;
            string unitcod = list3.Count > 0 ? list3[0].unitcod : string.Empty;
            string name = list3.Count > 0 ? list3[0].name : string.Empty;
            string mobile = list3.Count > 0 ? list3[0].mobile : string.Empty;
            string nid = list3.Count > 0 ? list3[0].nid : string.Empty;

            var uimLsc = new uimLscCase3031();
            var pap1 = uimLsc.SetParamLscIndivCaseApplicationInfo("0000", unitcod, mamlano, "");
            string json = await WebProcessClass.GetDlrsAppJsonData(pap1);


            var pap2 = uimLsc.SetParamTransactionInfo(trsnsId);
            string json2 = await WebProcessClass.GetDlrsAppJsonData(pap2);


            List<CustomClasses.lsc_apply00> applist00 = new List<CustomClasses.lsc_apply00>();
            applist00 = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply00>(json, "Table");

            List<CustomClasses.Transaction> transList = new List<CustomClasses.Transaction>();
            transList = CustomFunctions.JsonStringToList<CustomClasses.Transaction>(json2, "Table");

            string pltnum = applist00[0].pltnum.ToString() ?? "";
            string spltnum = applist00[0].pltnum.ToString() ?? "";
            string sheetnum = applist00[0].shetnum.ToString() ?? "";
            string khatnum = applist00[0].khtnum.ToString() ?? "";


            Rpt1a.SetParameters(new ReportParameter("ParamName", name));
            Rpt1a.SetParameters(new ReportParameter("ParamMobile", mobile));
            Rpt1a.SetParameters(new ReportParameter("ParamNid", nid));
            Rpt1a.SetParameters(new ReportParameter("ParamShetnum", sheetnum));
            Rpt1a.SetParameters(new ReportParameter("Paramkhatnum", khatnum));
            Rpt1a.SetParameters(new ReportParameter("ParamRsname", rsname));
            Rpt1a.SetParameters(new ReportParameter("ParamPltnum", pltnum));
            Rpt1a.SetParameters(new ReportParameter("ParamSpltnum", spltnum));
            Rpt1a.SetParameters(new ReportParameter("ParamMamlaNo", mamlano));
            Rpt1a.SetParameters(new ReportParameter("ParamTransNum", trsnsId));
            Rpt1a.SetParameters(new ReportParameter("ParamTransTime", todaydat));
            Rpt1a.SetParameters(new ReportParameter("ParamTotalFee", todaydat));
            Rpt1a.SetParameters(new ReportParameter("ParamMouza", mouza));


            //Rpt1a.SetParameters(new ReportParameter("ParamShetnum", list3[0].RptParVal1));
            //Rpt1a.SetParameters(new ReportParameter("ParamShetnum", list3[0].RptParVal2));
            //Rpt1a.SetParameters(new ReportParameter("ParamShetnum", list3[0].RptParVal3));
            //Rpt1a.SetParameters(new ReportParameter("ParamShetnum", list3[0].RptParVal4));
            //Rpt1a.SetParameters(new ReportParameter("ParamShetnum", list3[0].RptParVal1));

            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", list3));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", transList));

            return await Task.FromResult(Rpt1a);
        }

        private static async Task<LocalReport> SetCase_RptObjectionDraft(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            List<CustomReportClasses.ReportGeneralInfo> list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            List<Object> lstMain = (List<Object>)RptDataSet;
            var ls1 = (List<CustomReportClasses.ReportCaseApplication>)lstMain[0];
            var ls2 = (List<CustomClasses.lsc_apply01>)lstMain[1];
            var ls3 = (List<CustomClasses.lsc_apply01>)lstMain[2];

            Rpt1a.SetParameters(new ReportParameter("RptMouza1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("RptThana1", list3[0].RptParVal2));
            Rpt1a.SetParameters(new ReportParameter("RptJela", list3[0].RptParVal3));
            Rpt1a.SetParameters(new ReportParameter("RptDate1", CustomFunctions.DateToBangla(DateTime.Now.ToString("dd/MM/yyyy"))));
            Rpt1a.SetParameters(new ReportParameter("RptJLNo1", list3[0].RptParVal4));
            Rpt1a.SetParameters(new ReportParameter("RptGRNo1", list3[0].RptParVal5));
            Rpt1a.SetParameters(new ReportParameter("RptApplId1", list3[0].RptParVal6));
            Rpt1a.SetParameters(new ReportParameter("RptSheetNo", list3[0].RptParVal7));
            Rpt1a.SetParameters(new ReportParameter("RptDagNo", list3[0].RptParVal8));
            Rpt1a.SetParameters(new ReportParameter("RptKhtnum", list3[0].RptParVal9));
            Rpt1a.SetParameters(new ReportParameter("Rptofficer1", list3[0].RptParVal13));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", ls1));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", ls2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet3", ls3));

            return await Task.FromResult<LocalReport>(Rpt1a);
        }


        private static async Task<LocalReport> SetCase_RptOrderLetter1(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            try
            {
                var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
                List<Object> lstMain = (List<Object>)RptDataSet;

                if (lstMain == null || lstMain.Count < 3)
                {
                    throw new ArgumentException("Invalid report data structure");
                }

                var ls1 = (List<CustomClasses.LscHearingModel>)lstMain[0];
                var ls2 = (List<CustomClasses.LscNoticDetail>)lstMain[1];
                var ls3 = (List<CustomClasses.LscHearDetail>)lstMain[2];

                // Ensure lists are not null
                ls1 = ls1 ?? new List<CustomClasses.LscHearingModel>();
                ls2 = ls2 ?? new List<CustomClasses.LscNoticDetail>();
                ls3 = ls3 ?? new List<CustomClasses.LscHearDetail>();

                // Set parameters first
                SetReportParameters(Rpt1a, list3);

                // Clear and add data sources
                Rpt1a.DataSources.Clear();

                // Add data sources with validation
                if (ls1.Any())
                    Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", ls1));

                if (ls2.Any())
                    Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", ls2));

                if (ls3.Any())
                    Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet3", ls3));

                return Rpt1a;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in SetCase_RptOrderLetter1W: {ex.Message}");
                throw; // Rethrow to handle in calling method
            }
        }


        [Microsoft.AspNetCore.Mvc.HttpPost]
        public async Task<IActionResult> SendOtp(CustomClasses.PublicUserInfo model, string UsrNid, string UsrMobile)
        {
            CustomClasses.Messages msg = new CustomClasses.Messages();

            if (string.IsNullOrWhiteSpace(UsrNid) || string.IsNullOrWhiteSpace(UsrMobile))
            {
                TempData["Message"] = "অনুগ্রহ করে এনআইডি এবং মোবাইল নম্বর দিন।";
                return RedirectToAction("CasePasswordRecovery");
            }

            var parameters = uimLsc1.FetchUserAuth(UsrNid, UsrMobile);
            var result = await WebProcessClass.GetDlrsAppJsonData(parameters);

            if (!string.IsNullOrEmpty(result))
            {
                var userInfo = CustomFunctions.JsonStringToList<CustomClasses.PublicUserInfo>(result, "Table");
                if (userInfo != null && userInfo.Count > 0)
                {
                    var user = userInfo[0];

                    if (UsrNid == user.usrnid && UsrMobile == user.usrphone)
                    {
                        var otpCode = new Random().Next(100000, 999999).ToString();

                        HttpContext.Session.SetString("OTPCode", otpCode);
                        HttpContext.Session.SetString("OTPUserNid", UsrNid);
                        HttpContext.Session.SetString("OTPUserMobile", UsrMobile);
                        HttpContext.Session.SetString("UsrpubId", user.pubusrid ?? "");
                        HttpContext.Session.SetString("pubName", user.usrname ?? "");

                        var otpPush = uimLsc1.OtpValidation(user.pubusrid, otpCode);
                        var result2 = await WebProcessClass.GetDlrsAppJsonData(otpPush);

                        var latestUserInfo = CustomFunctions.JsonStringToList<CustomClasses.PublicUserInfo>(result2, "Table").FirstOrDefault();

                        if (latestUserInfo != null)
                        {
                            string getOtp = latestUserInfo.usrmsgotp;
                            string mobileNumber = latestUserInfo.usrphone?.Trim();
                            string otpTime = latestUserInfo.usrotptime.ToString("yyyy-MM-dd HH:mm:ss");
                            HttpContext.Session.SetString("otpGeneratedTime", otpTime);
                            HttpContext.Session.SetString("Otp", getOtp ?? "");

                            string smsBody = $"ও.টি.পি {getOtp} ভূমি রেকর্ড ও জরিপ অধিদপ্তর";
                            await SendSmsAsync(user.pubusrid, user.usrname, smsBody, mobileNumber);

                            TempData["pubid"] = user.pubusrid;
                            TempData["pubnam"] = user.usrname;

                            return RedirectToAction("OtpVerify", "Case");
                        }
                        else
                        {
                            TempData["Error"] = "OTP তৈরি ব্যর্থ হয়েছে।";
                        }
                    }
                    else
                    {
                        TempData["Message"] = "অনুগ্রহ করে সঠিক এনআইডি এবং মোবাইল নম্বর প্রদান করুন!";
                    }
                }
                else
                {
                    TempData["Error"] = "ব্যবহারকারী খুঁজে পাওয়া যায়নি!";
                }
            }
            else
            {
                TempData["Message"] = "অনুগ্রহ করে সঠিক এনআইডি এবং মোবাইল নম্বর প্রদান করুন!";
            }

            return RedirectToAction("CasePasswordRecovery", "Case");
        }

        //for send message 
        public async Task<bool> SendSmsAsync(string pubID, string pubName, string smsbody, string mobileNumber)
        {
            //SaveMessage(string pubID,string mobilenum, string pubName,string fullmsg,string apiresponse, string apistatus)
            string token = await GetAuthorizationTokenAsyn();
            if (string.IsNullOrEmpty(token))
            {
                Console.WriteLine("Failed to get Token.");
                return false;
            }
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var smsData = new
                {
                    op = "SMS",
                    chunk = "S",
                    smsclass = "GENERAL",
                    sms = smsbody,
                    mobile = mobileNumber,
                    charset = "ASCII",
                    validity = "1440"
                };

                string apiUrl = "https://lsg-micro-api.land.gov.bd/api/lsg-sms-service-v2/lsg/sms/send-sms";
                string json = JsonConvert.SerializeObject(smsData);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(apiUrl, content);
                string responseBody = await response.Content.ReadAsStringAsync();
                JObject jsonreponse = JObject.Parse(responseBody);
                string resStatus = jsonreponse["status"]?.ToString();

                var param = uimLsc1.SaveMessage(pubID, mobileNumber, pubName, smsbody, responseBody, resStatus);
                var result = await WebProcessClass.GetDlrsAppJsonData(param);
                //SaveMessage(pubID, mobileNumber, pubName, smsbody, responseBody, resStatus);
                //Console.WriteLine($"SMS API Response: {responseBody}");
                return response.IsSuccessStatusCode;
            }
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


        private void InitializeSessionValues()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("MamlaTypeId")))
            {
                HttpContext.Session.SetString("MamlaTypeId", "Apotti");
            }

            if (string.IsNullOrEmpty(HttpContext.Session.GetString("MamlaHeadVal")))
            {
                HttpContext.Session.SetString("MamlaHeadVal", "আপত্তি");
            }

            if (string.IsNullOrEmpty(HttpContext.Session.GetString("MamlaType")))
            {
                HttpContext.Session.SetString("MamlaType", "আপত্তি মামলা ব্যবস্থাপনা");
            }
        }


        private static void SetReportParameters(LocalReport Rpt1a, List<CustomReportClasses.ReportGeneralInfo> list3)
        {
            if (list3 == null || list3.Count < 2)
            {
                return;  // Return early if list3 doesn't have enough elements
            }

            var printSrc = list3[0];
            var reportParams = list3[1];

            // Set company name and footer
            Rpt1a.SetParameters(new ReportParameter("ParmCompNam1", printSrc.RptCompName ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("ParmFooter1", printSrc.RptFooter1 ?? string.Empty));

            // Set date parameters
            Rpt1a.SetParameters(new ReportParameter("ParmFromDate1", reportParams.RptParVal4 ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("ParmToDate1", reportParams.RptParVal5 ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("ParmFromDate2", reportParams.RptParVal6 ?? string.Empty));

            // Set location and other parameters
            Rpt1a.SetParameters(new ReportParameter("ParmCity1", reportParams.RptParVal3 ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("ParmYear1", reportParams.RptParVal9 ?? DateTime.Now.Year.ToString()));
            Rpt1a.SetParameters(new ReportParameter("ParmDist1", reportParams.RptParVal3 ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("ParmOrderFormNo1", reportParams.RptParVal7 ?? string.Empty));
        }

        private static async Task<LocalReport> SetCase_RptObjection1(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {

            List<CustomReportClasses.ReportGeneralInfo> list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            List<Object> lstMain = (List<Object>)RptDataSet;
            var ls1 = (List< CustomClasses.lsc_apply00>)lstMain[0];
            var ls2 = (List<CustomClasses.lsc_apply01>)lstMain[1];
            var ls3 = (List<CustomClasses.lsc_apply01>)lstMain[2];


            Rpt1a.SetParameters(new ReportParameter("RptMouza1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("RptThana1", list3[0].RptParVal2));
            Rpt1a.SetParameters(new ReportParameter("RptJela", list3[0].RptParVal3));
            Rpt1a.SetParameters(new ReportParameter("RptDate1", CustomFunctions.DateToBangla(DateTime.Now.ToString("dd/MMM/yyyy"))));
            Rpt1a.SetParameters(new ReportParameter("RptJLNo1", list3[0].RptParVal4));
            Rpt1a.SetParameters(new ReportParameter("RptGRNo1", list3[0].RptParVal5));
            Rpt1a.SetParameters(new ReportParameter("RptApplId1", list3[0].RptParVal6));
            Rpt1a.SetParameters(new ReportParameter("RptSheetNo", list3[0].RptParVal7));
            Rpt1a.SetParameters(new ReportParameter("RptDagNo", list3[0].RptParVal8));
            Rpt1a.SetParameters(new ReportParameter("RptKhtnum", list3[0].RptParVal9));
            Rpt1a.SetParameters(new ReportParameter("Rptofficer1", list3[0].RptParVal13));
            Rpt1a.SetParameters(new ReportParameter("parmUsername", list3[0].RptParVal14));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", ls1));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", ls2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet3", ls3));
            return await Task.FromResult<LocalReport>(Rpt1a);
        }



        public CustomClasses.DlrsApiAccParms SetParamSysMouzaStatusList01(string CompCode1, string RsNum1 = "%", string UnitCod1 = "%")
        {
            return new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode1,
                ProcID = "KEY_SYS_PUBVIEWMOUZALIST01",
                parm02 = RsNum1,
                parm03 = UnitCod1
            };
        }

    }

    public class GetheringClass
    {
        public List<CustomReportClasses.RptKhtSearch01a> RptKhtSearch01a { get; set; }
        public List<CustomReportClasses.RptKhtSearch01b> RptKhtSearch01b { get; set; }
        public List<CustomReportClasses.RptKhtSearch01c> RptKhtSearch01c { get; set; }


        public GetheringClass() { }
        public GetheringClass(List<CustomReportClasses.RptKhtSearch01a> RptKhtSearch01a,
            List<CustomReportClasses.RptKhtSearch01b> RptKhtSearch01b,
            List<CustomReportClasses.RptKhtSearch01c> RptKhtSearch01c)
        {
            this.RptKhtSearch01a = RptKhtSearch01a;
            this.RptKhtSearch01b = RptKhtSearch01b;
            this.RptKhtSearch01c = RptKhtSearch01c;

        }
    }
}
