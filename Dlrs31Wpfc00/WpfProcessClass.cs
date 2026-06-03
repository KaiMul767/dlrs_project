using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs11RptGenLib;
using iText.Pdfa;
using Microsoft.Reporting.WinForms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
namespace Dlrs31Wpfc00
{
    public static class WpfProcessClass
    {
        public static List<CustomViewClasses.AreaListViewItem> DivisionAreaList;
        public static List<CustomViewClasses.AreaListViewItem> DistrictAreaList;
        public static List<CustomViewClasses.AreaListViewItem> ThanaAreaList;
        public static List<CustomViewClasses.AreaListViewItem> PermittedAreaList;

        public static List<CustomViewClasses.LandTypeListViewItem> LandTypeCategoryList;
        public static List<CustomReportClasses.RptLandUseList1> LandUseCategoryList;
        public static List<CustomReportClasses.RptLandUseMainGroupList1> LandUseMainCategoryList;


        private static uimLisGeneral uimGen1 = new uimLisGeneral();
        public static async Task<string> GetDlrsAppJsonData(CustomClasses.DlrsApiAccParms pap1)
        {
            try
            {
                if (CustomBaseInfo.ApiToken != null)
                {
                    if (CustomBaseInfo.ApiToken.expirytime <= DateTime.UtcNow.AddMinutes(-3))
                    {
                        string msg1 = await CustomBaseInfo.GetApiToken(_userId1: CustomBaseInfo.ApiToken.UserId,
                            _password1: CustomBaseInfo.ApiToken.Password, _zoneKey1: CustomBaseInfo.ApiToken.tokenstr);
                        if (msg1.Contains("Error"))
                        {
                            Xceed.Wpf.Toolkit.MessageBox.Show("WpfProToken-01: " + msg1, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                            System.Windows.Application.Current.Shutdown();
                        }
                    }
                }
                else
                {
                    return null;
                }

                if (!CustomBaseInfo.ApiToken.istokenstr)
                {
                    string msg1 = "WpfProToken-02: " + CustomBaseInfo.ApiToken.tokenmsg;
                    Xceed.Wpf.Toolkit.MessageBox.Show(msg1, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                    System.Windows.Application.Current.Shutdown();
                }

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
                Xceed.Wpf.Toolkit.MessageBox.Show("WpfProAcc-01: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                //Application.Current.Shutdown();
                return null;
            }
        }
        public static async Task<SftpClient> CreateSftpClient()
        {
            var SftpClientObj1 = new SftpClient(CustomBaseInfo.AppDocsUrlList[0].realip, int.Parse(CustomBaseInfo.AppDocsUrlList[0].ftp_prot), CustomBaseInfo.AppDocsUrlList[0].usernam,
                CustomBaseInfo.AppDocsUrlList[0].passwrd);
            return await Task.FromResult(SftpClientObj1);
        }


        public static async Task<DataSet> GetAdminCompanyInfoList()
        {
            DataSet ds1 = new DataSet();
            var pap1 = uimGen1.SetParamSysCompBrnSecCodeBook("0000", "0", CustomBaseInfo.AppVersion);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(ds1);

            ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
            return await Task.FromResult(ds1);
        }
        public static async Task<bool> GetAppVersionInfo()
        {
            var pap1 = uimGen1.SetParamSysVersionGenInf();

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);
            CustomBaseInfo.AppVersionList = CustomFunctions.JsonStringToList<CustomClasses.AppVersionInfo>(JsonDs1a, "Table");

            //// Training Version Time Control without SMS -- Hafiz 09-Oct-2023
            //CustomBaseInfo.AppTitle = CustomBaseInfo.AppTitle + " (Training Version)";
            //if (CustomBaseInfo.AppVersionList[0].server_time > Convert.ToDateTime("15-Oct-2023"))
            //{
            //    Environment.Exit(0);
            //    //Application.Current.Shutdown();
            //}
            return await Task.FromResult(true);
        }

        public static async Task<bool> GetDivisionDistrictThanaList()
        {
            var pap1 = uimGen1.SetParamSysAreaInfCodeBook(CustomBaseInfo.AppComCode, "%", "1");

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            WpfProcessClass.DivisionAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");
            var pap2 = uimGen1.SetParamSysAreaInfCodeBook(CustomBaseInfo.AppComCode, "%", "2");

            string JsonDs1b = await WpfProcessClass.GetDlrsAppJsonData(pap2);
            if (JsonDs1b == null)
                return await Task.FromResult(false);

            WpfProcessClass.DistrictAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1b, "Table");

            var pap3 = uimGen1.SetParamSysAreaInfCodeBook(CustomBaseInfo.AppComCode, "%", "3");
            string JsonDs1c = await WpfProcessClass.GetDlrsAppJsonData(pap3);
            if (JsonDs1c == null)
                return await Task.FromResult(false);

            WpfProcessClass.ThanaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1c, "Table");

            var pap4 = uimGen1.SetParamSysLandTypeCodeBook(CustomBaseInfo.AppComCode);
            string JsonDs1d = await WpfProcessClass.GetDlrsAppJsonData(pap4);
            if (JsonDs1d == null)
                return await Task.FromResult(false);

            WpfProcessClass.LandTypeCategoryList = CustomFunctions.JsonStringToList<CustomViewClasses.LandTypeListViewItem>(JsonDs1d, "Table");


            var pap5 = uimGen1.SetParamSysLandUseCodeBook(CustomBaseInfo.AppComCode);
            string JsonDs1e = await WpfProcessClass.GetDlrsAppJsonData(pap5);
            if (JsonDs1e == null)
                return await Task.FromResult(false);

            WpfProcessClass.LandUseCategoryList = CustomFunctions.JsonStringToList<CustomReportClasses.RptLandUseList1>(JsonDs1e, "Table");

            return await Task.FromResult(true);
        }
        public static async Task<bool> GetAppDocsUrlInfo()
        {
            var pap1 = uimGen1.SetParamDocsUrlInf(CustomBaseInfo.AppComCode);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            CustomBaseInfo.AppDocsUrlList = CustomFunctions.JsonStringToList<CustomClasses.AppDocsUrlInfo>(JsonDs1a, "Table");
            CustomBaseInfo.AppVersionList = CustomFunctions.JsonStringToList<CustomClasses.AppVersionInfo>(JsonDs1a, "Table1");

            return await Task.FromResult(true);
        }

        public static async Task<List<CustomViewClasses.AreaListViewItem>> GetPermittedArea(List<CustomViewClasses.AreaListViewItem> lst1a)
        {
            if (lst1a.Count == 0)
                return await Task.FromResult(lst1a);

            var lst1 = WpfProcessClass.PermittedAreaList.FindAll(x => x.unitcod == "000000000").ToList();
            if (lst1.Count > 0)
                return await Task.FromResult(lst1a);

            string unit1 = lst1a[0].unitcod;
            var lst2a = new List<CustomViewClasses.AreaListViewItem>();
            var lst2b = new List<CustomViewClasses.AreaListViewItem>();
            if (unit1.Substring(2, 7) == "0000000")
            {
                //lst2a = lst1a.FindAll(x => x.unitcod.Substring(0, 2) == unit1.Substring(0, 2)).ToList().CopyList();
                foreach (var item in lst1a)
                {
                    var lst3a = WpfProcessClass.PermittedAreaList.FindAll(x => x.unitcod.Substring(0, 2) == item.unitcod.Substring(0, 2)).ToList();
                    if (lst3a.Count == 0)
                        item.rowid = -1;
                }
            }
            else if (unit1.Substring(4, 5) == "00000")
            {
                //lst2a = lst1a.FindAll(x => x.unitcod.Substring(0, 4) == unit1.Substring(0, 4)).ToList().CopyList();                
                foreach (var item in lst1a)
                {
                    var lst3a = WpfProcessClass.PermittedAreaList.FindAll(x => x.unitcod.Substring(0, 4) == item.unitcod.Substring(0, 4)).ToList();
                    if (lst3a.Count == 0)
                        item.rowid = -1;
                }
            }
            else if (unit1.Substring(6, 3) == "000")
            {
                //lst2a = lst1a.FindAll(x => x.unitcod.Substring(0, 6) == unit1.Substring(0, 6)).ToList().CopyList();
                foreach (var item in lst1a)
                {
                    var lst3a = WpfProcessClass.PermittedAreaList.FindAll(x => x.unitcod.Substring(0, 6) == item.unitcod.Substring(0, 6)).ToList();
                    if (lst3a.Count == 0)
                        item.rowid = -1;
                }
            }
            else
            {
                foreach (var item in lst1a)
                {
                    var lst3a = WpfProcessClass.PermittedAreaList.FindAll(x => x.unitcod == item.unitcod).ToList();
                    if (lst3a.Count == 0)
                        item.rowid = -1;
                }

            }
            lst1a = lst1a.FindAll(x => x.rowid > 0).ToList();

            /*
                public static List<CustomViewClasses.AreaListViewItem> DivisionAreaList;
                public static List<CustomViewClasses.AreaListViewItem> DistrictAreaList;
                public static List<CustomViewClasses.AreaListViewItem> ThanaAreaList;
            */

            return await Task.FromResult(lst1a);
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

        public static async Task<CustomReportClasses.LinkRptkhatian1a> NewKhatItem02(string comcod1 = "", string unitcod1 = "", string khtnum1 = "")
        {
            var item1 = new CustomReportClasses.LinkRptkhatian1a()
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

            };
            return await Task.FromResult(item1);
        }

        public static async Task<bool> UpdateTerminalConfiguration()
        {
            await CustomFunctions.GetTerminalConfiguration(); // WpfProcessClass.GetTerminalConfiguration();

            foreach (var item in CustomBaseInfo.TerminalComponentList1)
                item.tsl = CustomBaseInfo.AppTerminalSlNo;

            DataTable tbl1v = CustomFunctions.ListToDataTable(CustomBaseInfo.TerminalComponentList1);
            tbl1v.TableName = "tblConf";
            DataSet ds = new DataSet("DsConf");
            ds.Tables.Add(tbl1v);
            char[] xmlDSArray = ds.GetXml().ToCharArray().Reverse().ToArray();
            string xmlDS = new string(xmlDSArray);

            byte[] TerminalByte1 = System.Text.ASCIIEncoding.Default.GetBytes(xmlDS);

            DataTable tbl2 = new DataTable("tbl");
            tbl2.Columns.Add("td", typeof(string));
            DataRow dr2 = tbl2.NewRow();
            dr2["td"] = Convert.ToBase64String(TerminalByte1);
            tbl2.Rows.Add(dr2);

            DataSet ds2 = new DataSet("ds");
            ds2.Tables.Add(tbl2);
            var pap1 = uimGen1.SetParamSysUpdateTerminalConfig(CompCode: "0000", TerminalSlNo1: CustomBaseInfo.AppTerminalSlNo,
                    TerminalName1: CustomBaseInfo.AppTerminalName, Terminalsdes1: CustomBaseInfo.AppTerminalsDes, TerminalData1: ds2);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Could not update recommended-1 change", CustomBaseInfo.AppTitle,
                    MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK);
            }

            return await Task.FromResult(true);
        }

        public static async Task<bool> VerifyTerminalInfo(string userid1 = "%")
        {
            //string TerminalSlNo1 = CustomBaseInfo.AppTerminalSlNo;
            await CustomFunctions.GetTerminalConfiguration(); //WpfProcessClass.GetTerminalConfiguration();
            string TerminalSlNo1 = CustomBaseInfo.AppTerminalSlNo;
            var TerminalComponentList2 = await WpfProcessClass.RetriveTerminalConfiguration(_TerminalSlNo1: TerminalSlNo1, _TerminalName1: CustomBaseInfo.AppTerminalName);
            if (TerminalComponentList2.Count == 0)
                await WpfProcessClass.UpdateTerminalConfiguration();

            var TerminalUserList = new List<CustomClasses.UserInterfaceAuth.AppUserList>();
            var pap1 = uimGen1.SetParamSysRetriveTerminalUser(CompCode: "0000", TerminalSlNo1: TerminalSlNo1, UserID1: userid1);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a != null)
                TerminalUserList = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.AppUserList>(JsonDs1a, "Table");

            if (TerminalUserList.Count == 0)
            {
                var TerminalUserList2 = new List<CustomClasses.UserInterfaceAuth.AppUserList>();
                var pap1a = uimGen1.SetParamSysRetriveTerminalUser(CompCode: "0000", TerminalSlNo1: TerminalSlNo1, UserID1: "%");

                string JsonDs1b = await WpfProcessClass.GetDlrsAppJsonData(pap1a);
                if (JsonDs1b != null)
                    TerminalUserList2 = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.AppUserList>(JsonDs1b, "Table");

                var obj1 = new CustomClasses.UserInterfaceAuth.AppUserList()
                {
                    slnum = "", // list1[0].slnum,
                    comcod = "", //list1[0].comcod,
                    rescode = userid1, // list1[0].rescode,
                    signinnam = "", // list1[0].signinnam,
                    namedsg = "", //list1[0].namedsg,
                    userrmrk = "", //list1[0].userrmrk,
                    userpass = "", //list1[0].userpass,
                    comsnam = "", //list1[0].comsnam
                };
                TerminalUserList2.Add(obj1);
                DataTable tblu1 = new DataTable("tblU");
                tblu1.Columns.Add(new DataColumn("cod", typeof(string)));
                foreach (var item in TerminalUserList2)
                {
                    DataRow dr1 = tblu1.NewRow();
                    dr1["cod"] = item.rescode;
                    tblu1.Rows.Add(dr1);
                }
                DataSet ds1a = new DataSet("dsU");
                ds1a.Tables.Add(tblu1);


                var pap1c = uimGen1.SetParamSysUpdateTerminalUser(CompCode: "0000", TerminalSlNo1: TerminalSlNo1, TerminalUserData1: ds1a);

                string JsonDs1c = await WpfProcessClass.GetDlrsAppJsonData(pap1c);
                if (JsonDs1c == null)
                    return await Task.FromResult(false);
            }


            // Verification code goes here in next version -- Hafiz 24-Jan-2021
            //else if (CustomBaseInfo.AppTerminalSlNo != TerminalComponentList2[0].tsl)
            //    return false;

            return await Task.FromResult(true);
        }

        public static async Task<List<CustomClasses.TerminalComponent>> RetriveTerminalConfiguration(string _TerminalSlNo1 = "", string _TerminalName1 = "")
        {
            var TerminalComponentList2 = new List<CustomClasses.TerminalComponent>();

            var pap1 = uimGen1.SetParamSysRetriveTerminalConfig(CompCode: "0000", TerminalSlNo1: _TerminalSlNo1, TerminalName1: _TerminalName1);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(TerminalComponentList2);

            DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);

            if (ds1.Tables.Count == 0)
                return TerminalComponentList2;

            if (ds1.Tables[0].Rows.Count == 0)
                return TerminalComponentList2;

            StringReader xmlSR = new StringReader(ds1.Tables[0].Rows[0]["termcfg"].ToString());
            DataSet ds2 = new DataSet();
            ds2.ReadXml(xmlSR);

            byte[] TerminalByte1 = Convert.FromBase64String(ds2.Tables[0].Rows[0]["td"].ToString());
            char[] xmlDSArray = System.Text.Encoding.ASCII.GetString(TerminalByte1).ToCharArray().Reverse().ToArray();
            string xmlDS = new string(xmlDSArray);
            StringReader xmlSR2 = new StringReader(xmlDS);
            DataSet ds2A = new DataSet();
            ds2A.ReadXml(xmlSR2);
            TerminalComponentList2 = ds2A.Tables[0].DataTableToList<CustomClasses.TerminalComponent>().ToList();
            //return TerminalComponentList2;
            return await Task.FromResult(TerminalComponentList2);
        }

        public static async Task<List<CustomClasses.AppMenuItem>> GetCommonMenuItemList()
        {

            var list1 = new List<CustomClasses.AppMenuItem>();
            string _hccode1 = CustomBaseInfo.SignedInUserList[0].rescode;
            var pap1 = uimGen1.SetParamToGetMenuItemList(CustomBaseInfo.AppComCode, _hccode1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(list1);

            var MenuListCfg1 = CustomFunctions.JsonStringToList<CustomClasses.AppMenuItem>(JsonDs1a, "TblMenus1");
            string MnuStr1 = CustomFunctions.StrDecompress(MenuListCfg1[0].Uid);
            list1 = JsonConvert.DeserializeObject<List<CustomClasses.AppMenuItem>>(MnuStr1);
            return await Task.FromResult(list1);
        }

        public static async Task<bool> UpdateUserLogInfo(string logbyid1 = "000000000000", string logses1 = "", string logtrm1 = "",
               string trnnum1 = "000000000000000000", string logref1 = "", DataSet logdata1 = null, string logtype1 = "SYSLOG")
        {
            if (CustomBaseInfo.SignedInUserList != null)
            {
                logbyid1 = (logbyid1 == "000000000000" ? CustomBaseInfo.SignedInUserList[0].rescode : logbyid1);
                logses1 = (logses1.Length == 0 ? CustomBaseInfo.SignedInUserList[0].sessionid : logses1);
                logtrm1 = (logtrm1.Length == 0 ? CustomBaseInfo.SignedInUserList[0].terminalid : logtrm1);
                logref1 = CustomBaseInfo.SignedInUserList[0].signinnam.Trim() + " (" + logbyid1 + ") : " + logref1.Trim()
                    + " at WST : " + DateTime.Now.ToString("dddd dd-MMM-yyyy hh:mm:ss.fff tt");
            }
            logtrm1 = (logtrm1.Trim().Length == 0 ? Environment.MachineName.ToString().Trim().ToUpper() : logtrm1);
            logses1 = (logses1.Trim().Length == 0 ? "[NONE]" : logses1);


            var pap1 = uimGen1.SetParamSysUpdateUserLog(CompCode: CustomBaseInfo.AppComCode, logbyid1a: logbyid1, logses1a: logses1, logtrm1a: logtrm1,
                                trnnum1a: trnnum1, logref1a: logref1, logdata1a: logdata1);
            
            if (CustomBaseInfo.AppComCode != "0000" && logtype1 == "ZONELOG")
                pap1 = uimGen1.SetParamUpdateUserLog(CompCode: CustomBaseInfo.AppComCode, logbyid1a: logbyid1, logses1a: logses1, logtrm1a: logtrm1,
                        trnnum1a: trnnum1, logref1a: logref1, logdata1a: logdata1);

            string JsonDs1e = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            return await Task.FromResult(true);
        }

        public static void ShowDatabaseErrorMessage(string customMsg = "")
        {
            // Error Logs to be written here further
            CustomBaseInfo.DatabaseErrorInfoList = new List<CustomClasses.DatabaseErrorInfo>();
            //string Msg1 = (customMsg.Length > 0 ? customMsg : "Database communication error occured.\nRefer to application error log for details.");
            string Msg1 = (customMsg.Length > 0 ? customMsg : "ডাটাবেইজ-এর সাথে যোগাযোগ বিচ্ছিন্ন হয়েছে।\nএপ্লিকেশন লগ ফাইলে বিস্তারি দেখুন, ধন্যবাদ।");
            Xceed.Wpf.Toolkit.MessageBox.Show(Msg1, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
        }
        public static void ShowCatchErrorMessage(string errcod1, Exception exp)
        {
            Xceed.Wpf.Toolkit.MessageBox.Show((errcod1.Length > 0 ? errcod1 + ": " : "") + exp.Message.ToString(),
                CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
        }

        public static async Task<bool> UpdateShortMessageThroughAPI(string msgbyid1 = "000000000000", string msgses1 = "", string msgtrm1 = "",
            string msgsendto1 = "", string msgref1 = "", string msgbody1 = "", string smstag1 = "")
        {
            try
            {
                string pnNo1 = msgsendto1;  // this.txtPhone1.Text.Trim();// "01817008825";
                string msgbody1a = msgbody1;// this.txtSMS1.Text.Trim();// "Hello Test";
                string smstag = smstag1;

                var pap1s = uimGen1.SetParamToSendSMSMessage(CustomBaseInfo.AppComCode, pnNo1, msgbody1a);
                string JsonDs1as = await WpfProcessClass.GetDlrsAppJsonData(pap1s);
                if (JsonDs1as == null)
                    return await Task.FromResult(false);

                var lstMsgResponse1 = CustomFunctions.JsonStringToList<CustomClasses.MessageResponse>(JsonDs1as, "TblMsg1");
                string responseString = lstMsgResponse1[0].RespString;
                string msgstatus1 = lstMsgResponse1[0].MsgStatus;

                var pap1 = uimGen1.SetParamUpdateMobileSMSLog(CompCode: CustomBaseInfo.AppComCode, msgbyid1a: msgbyid1,
                    msgses1a: msgses1, msgtrm1a: msgtrm1, msgsendto1a: msgsendto1, msgref1a: msgref1, msgbody1a: msgbody1,
                    msgapires1a: responseString, msgstatus1a: msgstatus1);


                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                if (JsonDs1a == null)
                    return await Task.FromResult(false);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("WpfProAcc-01SMS: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }




        public static string QRCodeImageToString(string qrtext)
        {
            QRCoder.QRCodeGenerator qrGenerator = new QRCoder.QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(qrtext, QRCoder.QRCodeGenerator.ECCLevel.H);
            var qrCode = new QRCoder.Base64QRCode(qrData);
            var Output1 = qrCode.GetGraphic(8);
            return Output1;

            //var qrCode = new QRCoder.QRCode(qrData);
            //var image1 = qrCode.GetGraphic(150);

            //ImageConverter _imageConverter = new ImageConverter();
            //byte[] xByte = (byte[])_imageConverter.ConvertTo(image1, typeof(byte[]));

            //string Output1 = Convert.ToBase64String(xByte);
            //return Output1;
        }

        #region RDLC Report Related Functions
        public static async Task<List<CustomReportClasses.ReportGeneralInfo>> GetRptGenInfo(DateTime ServerTime = default(DateTime), string InputSource = "")
        {
            List<CustomReportClasses.ReportGeneralInfo> list3 = new List<CustomReportClasses.ReportGeneralInfo>
            {
                new CustomReportClasses.ReportGeneralInfo()
                {
                RptCompName = CustomBaseInfo.CompInfList[0].comnam,
                RptCompAdd1 = CustomBaseInfo.CompInfList[0].comadd1,
                RptCompAdd2 = CustomBaseInfo.CompInfList[0].comadd2,
                RptCompAdd3 = CustomBaseInfo.CompInfList[0].comadd3,
                RptCompAdd4 = CustomBaseInfo.CompInfList[0].comadd4,
                RptFooter1 = (InputSource.Length > 0 ? "Input Source: " + InputSource + " / " : "") + "Print Source: " + CustomBaseInfo.SignedInUserList[0].terminalid + ", " +
                             CustomBaseInfo.SignedInUserList[0].signinnam + ", " +
                             CustomBaseInfo.SignedInUserList[0].sessionid + ", " + (ServerTime.Year > 1900 ? ServerTime.ToString("dd-MMM-yyyy hh:mm:ss tt") : DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt"))

                }
            };
            //return list3;
            return await Task.FromResult(list3);
        }
        #endregion  // RDLC Report Related Functions
        public static async Task<bool> MergePdfFiles(string files1 = "", string MergedfileName1 = "", bool isDeleteAfterMarged = false)
        {
            try
            {
                string[] fileArray = files1.Split('#');// new string[3];
                                                       //fileArray[0] = "C:\\Temps\\PFMS_Docs\\File1a.pdf";
                                                       //fileArray[1] = "C:\\Temps\\PFMS_Docs\\File1b.pdf";
                /* Tobe Corrected ASAP : 18-May-2025 Hafiz
                                iTextSharp.text.pdf.PdfReader reader = null;
                                iTextSharp.text.Document sourceDocument = null;
                                iTextSharp.text.pdf.PdfCopy pdfCopyProvider = null;
                                iTextSharp.text.pdf.PdfImportedPage importedPage;
                                string outputPdfPath = MergedfileName1;// "C:\\Temps\\PFMS_Docs\\newFile.pdf";

                                sourceDocument = new iTextSharp.text.Document();
                                pdfCopyProvider = new iTextSharp.text.pdf.PdfCopy(sourceDocument, new System.IO.FileStream(outputPdfPath, System.IO.FileMode.Create));
                                //output file Open  
                                sourceDocument.Open();

                                //files list wise Loop  
                                for (int f = 0; f < fileArray.Length; f++)
                                {
                                    string file1a = fileArray[f].Trim();
                                    if (file1a.Length == 0)
                                        continue;

                                    int pages = await TotalPageCount(file1a);

                                    reader = new iTextSharp.text.pdf.PdfReader(file1a);
                                    //Add pages in new file  
                                    for (int i = 1; i <= pages; i++)
                                    {
                                        importedPage = pdfCopyProvider.GetImportedPage(reader, i);
                                        pdfCopyProvider.AddPage(importedPage);
                                    }
                                    reader.Close();
                                }
                                //save the output file  
                                sourceDocument.Close();
                                if (isDeleteAfterMarged)
                                {
                                    for (int q = 0; q < fileArray.Length; q++)
                                    {
                                        string file1b = fileArray[q].Trim();
                                        if (file1b.Length == 0)
                                            continue;
                                        System.IO.File.Delete(file1b);
                                    }
                                }
                */
            }
            catch (Exception exp)
            {
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }


        public static async Task<bool> ViewReportInWindow(LocalReport rpt1, string WindowTitle1 = "Report Preview", string ShowAs = "Unknown_Normal_Dialog",
            string RptDisplayMode = "PrintLayout", string RenderFileName1 = "", bool OpenFile1 = true, bool IsTopMost = false, ZoomMode RptZoomMode = ZoomMode.PageWidth,
            int RptZoomPercent = 150, bool ShowPrintButton1 = true, bool ShowExportButton1 = true)
        {
            string PdfFileName1 = "XXXXXXXXXXXXXX   ";
            if (RptDisplayMode == "PDF")
            {
                await Rdlc2FilePrint.PrintPDFView(rpt1: rpt1, RenderFileName1: RenderFileName1, OpeFile1: OpenFile1);
                return await Task.FromResult(true);
            }
            if (RptDisplayMode == "PDF2")
            {
                PdfFileName1 = await Rdlc2FilePrint.PrintPdfFile(rpt1: rpt1, RenderFileName1: RenderFileName1, OpeFile1: OpenFile1);
                //ViewPdfFileInWindow(PdfFileName1: filename1, WindowTitle1: WindowTitle1, IsTopMost: IsTopMost);
                //return;
            }
            else if (RptDisplayMode == "WORD")
            {
                await Rdlc2FilePrint.PrintWordView(rpt1: rpt1, RenderFileName1: RenderFileName1, OpeFile1: OpenFile1);
                return await Task.FromResult(true);
            }
            else if (RptDisplayMode == "EXCEL")
            {
                await Rdlc2FilePrint.PrintExcelView(rpt1: rpt1, RenderFileName1: RenderFileName1, OpeFile1: OpenFile1);
                return await Task.FromResult(true);
            }


            Window window1 = new Window();
            if (RptDisplayMode == "PDF2")
                window1 = new General.AppReportWindow1(FileType: "PDF", pdfName1: PdfFileName1) { Title = WindowTitle1 };
            else
                window1 = new General.AppReportWindow1(Rpt1: rpt1, RptDisplayMode: RptDisplayMode, RptZoomMode: RptZoomMode, RptZoomPercent: RptZoomPercent,
                     ShowPrintButton1: ShowPrintButton1, ShowExportButton1: ShowExportButton1)
                { Title = WindowTitle1 };

            window1.Show();
            window1.Topmost = IsTopMost;
            return await Task.FromResult(true);
        }


        





    }
}
