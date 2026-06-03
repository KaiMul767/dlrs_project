using Dlrs00EntityLib;
using Dlrs06AppUil;
//using Microsoft.Reporting.WinForms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
//using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
//using System.ServiceModel;
using System.Windows;

namespace Dlrs25WebApp.Controllers
{
    public static class WebProcessClass
    {
        public static List<CustomViewClasses.AreaListViewItem> DivisionAreaList;
        public static List<CustomViewClasses.AreaListViewItem> DistrictAreaList;
        public static List<CustomViewClasses.AreaListViewItem> ThanaAreaList;
        public static List<CustomViewClasses.AreaListViewItem> PermittedAreaList;

        public static List<CustomViewClasses.LandTypeListViewItem> LandTypeCategoryList;
        public static List<CustomReportClasses.RptLandUseList1> LandUseCategoryList;

        private static uimLisGeneral uimGen1 = new uimLisGeneral();


        public static async Task<List<CustomReportClasses.ReportGeneralInfo>> GetRptGenInfo(string ZONEID,string ipaddress)
        {

            var pap1 = uimGen1.SetcompInf(ZONEID);
            string JsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap1);
            List<CustomClasses.CompInfCodeBook> CompInf0 = CustomFunctions.JsonStringToList<CustomClasses.CompInfCodeBook>(JsonDs1a, "Table");
            string currentDateTime = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");

            List<CustomReportClasses.ReportGeneralInfo> list3 = new List<CustomReportClasses.ReportGeneralInfo>
         {
             new CustomReportClasses.ReportGeneralInfo()
             {
             RptCompName = CompInf0[0].comnam,
             RptCompAdd1 = CompInf0[0].comadd1,
             RptCompAdd2 = CompInf0[0].comadd2,
             RptCompAdd3 = CompInf0[0].comadd3,
             RptCompAdd4 = CompInf0[0].comadd4,
              RptFooter1 = $"Print Source: IP {ipaddress}, Date & Time: {currentDateTime}"

             }
         };
            //return list3;
            return await Task.FromResult(list3);

        }
   

        public static async Task<string> GetDlrsAppJsonData(CustomClasses.DlrsApiAccParms pap1)
        {
            try
            {

                if (CustomBaseInfo.ApiToken == null)
                {
                    CustomBaseInfo.ConnectApi();
                    string msg1 = await CustomBaseInfo.GetApiToken("SUSER3", "1234", "5454");
                    if (msg1.Contains("Error")) return null;
                }
                else if (CustomBaseInfo.ApiToken.expirytime <= DateTime.UtcNow.AddMinutes(-3))
                {

                    string msg1 = await CustomBaseInfo.GetApiToken(CustomBaseInfo.ApiToken.UserId, CustomBaseInfo.ApiToken.Password,
                        CustomBaseInfo.ApiToken.tokenstr);
                    if (msg1.Contains("Error")) return null;
                }

                if (CustomBaseInfo.ApiToken == null) return null;

                CustomBaseInfo.DatabaseErrorInfoList = new List<CustomClasses.DatabaseErrorInfo>();
                string JsonDs1 = "";
                string sJSONResponse = JsonConvert.SerializeObject(pap1, Newtonsoft.Json.Formatting.Indented);
                var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(sJSONResponse);
                var data1 = System.Convert.ToBase64String(plainTextBytes);
                CustomBaseInfo.DlrsApiClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", CustomBaseInfo.ApiToken.tokenstr);
                //var result = await McAppGenInfo.McApiClient.PostAsJsonAsync("dbRequest", data1);

                //if (pap1.parm16 == "ForPermissionList")
                //{
                //    int x = 5;
                //}

                var result = await CustomBaseInfo.DlrsApiClient.PostAsJsonAsync("DlrsdbRequest", data1);
                //result.EnsureSuccessStatusCode();
                if (result.IsSuccessStatusCode)
                {
                    JsonDs1 = await result.Content.ReadAsStringAsync();
                    JsonDs1 = JsonDs1.TrimStart('"').TrimEnd('"');
                    JsonDs1 = CustomFunctions.StrDecompress(JsonDs1.ToString());
                }
                if (JsonDs1.Trim().Length <= 20)
                {
                    CustomBaseInfo.DatabaseErrorInfoList = new List<CustomClasses.DatabaseErrorInfo>();
                    CustomBaseInfo.DatabaseErrorInfoList.Add(new CustomClasses.DatabaseErrorInfo
                    {
                        errornumber = 0,
                        errorseverity = 0,
                        errorstate = 0,
                        process_id = "",
                        errorline = 0,
                        errormessage = (JsonDs1.Contains("Table") ? "No Record Found" : "Unknown Error Occurred"),
                        errorprocedure = ""
                    });
                    return null;
                }

                if (JsonDs1.Contains("errornumber") && JsonDs1.Contains("errorseverity") && JsonDs1.Contains("errorprocedure") && JsonDs1.Contains("errormessage")) // .Contains("\"ErrorTable\": ["))
                {
                    CustomBaseInfo.DatabaseErrorInfoList = CustomFunctions.JsonStringToList<CustomClasses.DatabaseErrorInfo>(JsonDs1, "Table"); // (JsonDs1, "ErrorTable");
                    return null;
                }
                return JsonDs1;
            }
            catch (Exception exp)
            {

                //Application.Current.Shutdown();
                return null;
            }
        }
        


        public static async Task<bool> GetAllZonesInfoList()
        {
            //CustomBaseInfo.CompInfList = new List<AppEntityGeneral.CompInfCodeBook>(); // Temporary Addedd
            if (CustomBaseInfo.AllZoneInfList == null)
            {
                CustomClasses.DlrsApiAccParms pap1 = uimGen1.SetParamSysAllZoneCodeBook(CustomBaseInfo.AppComCode, CustomBaseInfo.VersionType, CustomBaseInfo.AppVersion);
                string JsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);

                CustomBaseInfo.AllZoneInfList = CustomFunctions.JsonStringToList<CustomClasses.AllZoneInfCodeBook>(JsonDs1a, "Table");
            }
            return await Task.FromResult(true);
        }
        public static async Task<bool> GetAppVersionInfo()
        {
            var pap1 = uimGen1.SetParamSysVersionGenInf();
            string JsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);
            CustomBaseInfo.AppVersionList = CustomFunctions.JsonStringToList<CustomClasses.AppVersionInfo>(JsonDs1a, "Table");
            return await Task.FromResult(true);
        }
        public static async Task<bool> GetAppDocsUrlInfo()
        {
            var pap1 = uimGen1.SetParamDocsUrlInf(CustomBaseInfo.AppComCode);
            string JsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            CustomBaseInfo.AppDocsUrlList = CustomFunctions.JsonStringToList<CustomClasses.AppDocsUrlInfo>(JsonDs1a, "Table");
            CustomBaseInfo.AppVersionList = CustomFunctions.JsonStringToList<CustomClasses.AppVersionInfo>(JsonDs1a, "Table1");

            return await Task.FromResult(true);
        }

        public static async Task<bool> GetCompanyStaffList()
        {
            if (CustomBaseInfo.CompInfList == null)
                return await Task.FromResult(false);

            if (CustomBaseInfo.StaffList == null)
            {
                CustomClasses.DlrsApiAccParms pap1 = uimGen1.SetParamSysResInfCodeBook("0000", "9[56]%", "5");
                string JsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);

                CustomBaseInfo.StaffList = CustomFunctions.JsonStringToList<CustomClasses.ResInfCodeBook>(JsonDs1a, "Table");
            }
            return await Task.FromResult(true);
        }


        public static async Task<bool> GetDivisionDistrictThanaList()
        {
            CustomClasses.DlrsApiAccParms pap1 = uimGen1.SetParamSysAreaInfCodeBook(CustomBaseInfo.AppComCode, "%", "1");

            string JsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            WebProcessClass.DivisionAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");

            CustomClasses.DlrsApiAccParms pap2 = uimGen1.SetParamSysAreaInfCodeBook(CustomBaseInfo.AppComCode, "%", "2");

            string JsonDs1b = await WebProcessClass.GetDlrsAppJsonData(pap2);
            if (JsonDs1b == null)
                return await Task.FromResult(false);

            WebProcessClass.DistrictAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1b, "Table");

            CustomClasses.DlrsApiAccParms pap3 = uimGen1.SetParamSysAreaInfCodeBook(CustomBaseInfo.AppComCode, "%", "3");

            string JsonDs1c = await WebProcessClass.GetDlrsAppJsonData(pap3);
            if (JsonDs1c == null)
                return await Task.FromResult(false);

            WebProcessClass.ThanaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1c, "Table");

            CustomClasses.DlrsApiAccParms pap4 = uimGen1.SetParamSysLandTypeCodeBook(CustomBaseInfo.AppComCode);

            string JsonDs1d = await WebProcessClass.GetDlrsAppJsonData(pap4);
            if (JsonDs1d == null)
                return await Task.FromResult(false);

            WebProcessClass.LandTypeCategoryList = CustomFunctions.JsonStringToList<CustomViewClasses.LandTypeListViewItem>(JsonDs1d, "Table");

            CustomClasses.DlrsApiAccParms pap5 = uimGen1.SetParamSysLandUseCodeBook(CustomBaseInfo.AppComCode);

            string JsonDs1e = await WebProcessClass.GetDlrsAppJsonData(pap5);
            if (JsonDs1e == null)
                return await Task.FromResult(false);

            WebProcessClass.LandUseCategoryList = CustomFunctions.JsonStringToList<CustomReportClasses.RptLandUseList1>(JsonDs1e, "Table");

            return await Task.FromResult(true);
        }


        public static async Task<List<CustomReportClasses.RptKhatian1a>> ResetKhatRemark(List<CustomReportClasses.RptKhatian1a> list1)
        {
            var list2 = new List<CustomReportClasses.RptKhatian1a>();
            try
            {
                string comcod1 = list1[0].comcod, unitcod1 = list1[0].unitcod, khtnum1 = list1[0].khtnum;
                foreach (var item in list1)
                {
                    string[] own2 = item.ownname.Split(new Char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    if (own2.Length > 0)
                        item.ownname = own2[0];
                    list2.Add(item);
                    if (own2.Length > 1)
                    {
                        for (int m = 1; m < own2.Length; m++)
                        {
                            var itm1 = await NewKhatItem(comcod1, unitcod1, khtnum1);
                            itm1.ownname = own2[m];
                            list2.Add(itm1);
                        }
                    }
                }

                if (list2.FindAll(x => x.kremark.Trim().Length > 0).Count == 1)
                {
                    string krmrk1 = "";
                    foreach (var item in list2)
                    {
                        krmrk1 = krmrk1 + (krmrk1.Length > 0 ? "\n" : "") + item.kremark.Trim();
                        item.kremark = "";
                    }
                    string[] res2 = krmrk1.Split(new Char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

                    string[] result1 = krmrk1.Split(new string[] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                    int len1 = Math.Max(list2.Count, result1.Length);

                    for (int k = 1; k <= len1; k++)
                    {
                        if (k >= list2.Count)
                            list2.Add(await NewKhatItem(comcod1, unitcod1, khtnum1));

                        if (k <= result1.Length)
                            list2[k].kremark = result1[k - 1];
                    }
                }

                if (list2.FindAll(x => x.pltnum.Trim().Length > 0).Count == 1)
                {
                    string spltnum1 = "";
                    foreach (var item in list2)
                    {
                        spltnum1 = spltnum1 + (spltnum1.Length > 0 && item.spltnum.Trim().Length > 0 ? "," : "") + item.spltnum.Trim();
                        item.spltnum = "";
                    }
                    if (spltnum1.Length > 0)
                    {
                        string[] str1 = spltnum1.Trim().Split(',');
                        int i = (str1.Length > 1 && str1[0].Trim().Length > 3 ? 1 : 2);
                        var splt2 = CustomFunctions.SeparateStringToList2(spltnum1.Trim(), i);
                        int len2 = splt2.Count;

                        for (int j = 0; j < len2 - 1; j++)
                            splt2[j] = splt2[j] + ",";

                        for (int b = 1; b <= len2; b++)
                        {
                            if (b >= list2.Count)
                                list2.Add(await NewKhatItem(comcod1, unitcod1, khtnum1));

                            if (b <= splt2.Count)
                                list2[b].spltnum = splt2[b - 1];
                        }
                    }
                }
            }
            catch (Exception exp)
            {

            }
            return await Task.FromResult(list2);
        }
        public static async Task<CustomReportClasses.RptKhatian1a> NewKhatItem(string comcod1 = "", string unitcod1 = "", string khtnum1 = "")
        {
            var item1 = new CustomReportClasses.RptKhatian1a()
            {
                comcod = comcod1,
                unitcod = unitcod1,
                khtnum = khtnum1,
                slnum = "",
                ownrgrp = "",
                ownrnum = "",
                ownname = "",
                gender = "",
                nidnum = "",
                bregnum = "",
                fathernam = "",
                mothernam = "",
                spousenam = "",
                phone01 = "",
                address01 = "",
                ownrarea = "",
                pltnum = "",
                kriuse = "",
                nkriuse = "",
                luname = "",
                tpltarea = 0.00m,
                tpltarea1 = "",
                tpltarea2 = "",
                khtshare = "",
                kpltarea = 0.00m,
                kpltarea1 = "",
                kpltarea2 = "",
                kremark = "",
                khtnote = "",
                skhtnum = "",
                spltnum = "",
                cpltnum = "",
                ownname_color = "DarkBlue",
                gender_color = "DarkBlue",
                nidnum_color = "DarkBlue",
                bregnum_color = "DarkBlue",
                fathernam_color = "DarkBlue",
                mothernam_color = "DarkBlue",
                spousenam_color = "DarkBlue",
                phone01_color = "DarkBlue",
                address01_color = "DarkBlue",
                ownrarea_color = "DarkBlue",
                luname_color = "DarkBlue",
                pltnum_color = "DarkBlue",
                tpltarea_color = "DarkBlue",
                khtshare_color = "DarkBlue",
                kpltarea_color = "DarkBlue",
                kremark_color = "DarkBlue",
                ownname_sthru = "DarkBlue",
                gender_sthru = "DarkBlue",
                nidnum_sthru = "Default",
                bregnum_sthru = "Default",
                fathernam_sthru = "Default",
                mothernam_sthru = "Default",
                spousenam_sthru = "Default",
                phone01_sthru = "Default",
                address01_sthru = "Default",
                ownrarea_sthru = "Default",
                luname_sthru = "Default",
                pltnum_sthru = "Default",
                tpltarea_sthru = "Default",
                khtshare_sthru = "Default",
                kpltarea_sthru = "Default",
                kremark_sthru = "Default"
            };
            return await Task.FromResult(item1);
        }

        public static string QRCodeImageToString(string qrtext)
        {
            QRCoder.QRCodeGenerator qrGenerator = new QRCoder.QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(qrtext, QRCoder.QRCodeGenerator.ECCLevel.H);
            var qrCode = new QRCoder.Base64QRCode(qrData);
            var Output1 = qrCode.GetGraphic(8);
            return Output1;

           
        }


    }

    public static class HttpClientExtensions
    {
        public static async Task<HttpResponseMessage> PostAsJsonAsync<T>(this HttpClient client, string url, T data)
        {
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                return await client.PostAsync(url, content).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }
    }






}
