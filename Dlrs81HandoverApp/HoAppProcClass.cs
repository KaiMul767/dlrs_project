using Dlrs00EntityLib;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Dlrs81HandoverApp
{
    public static class HoAppProcClass
    {
        public static async Task<string> GetDlrsAppJsonData(DlrsApiAccParms pap1)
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
    }
    public class uimHandOver
    {
        public DlrsApiAccParms SetParamSysKhatCountTobeTransfer()
        {
            DlrsApiAccParms pap1 = new DlrsApiAccParms
            {
                ComCod = "0000",
                ProcID = "KEY_SYS_TOBESUBMITSUM"
            };
            return pap1;
        }

        public DlrsApiAccParms SetParamSysKhatListTobeTransfer(string comcod1, string rsnum1, string unitcod1)
        {
            DlrsApiAccParms pap1 = new DlrsApiAccParms
            {
                ComCod = comcod1,
                ProcID = "KEY_SYS_TOBESUBMITLIST",
                parm01 = rsnum1,
                parm02 = unitcod1
            };
            return pap1;
        }

        public DlrsApiAccParms SetParamSysIndividualKhatInfo(string comcod1, string rsnum1, string unitcod1, string khatnum1)
        {
            DlrsApiAccParms pap1 = new DlrsApiAccParms
            {
                ComCod = comcod1,
                ProcID = "KEY_SYS_SELECTKHTSUBMIT",
                parm01 = rsnum1,
                parm02 = unitcod1,
                parm03 = khatnum1
            };
            return pap1;
        }
        private DataSet GetAPIDataSetFromList2(string SuccessCod, string unqcod, string status, string Geocode, string pubrsnum1, string pubrsnam1)
        {
            DataSet ds1 = new DataSet("ds1");
            DataTable tbl1 = new DataTable("tbl1");

            tbl1.Columns.Add("scod", typeof(string));
            tbl1.Columns.Add("key", typeof(string));
            tbl1.Columns.Add("msg", typeof(string));

            DataTable tbl2 = new DataTable("tbl2");
            tbl2.Columns.Add("geo", typeof(string));
            tbl2.Columns.Add("sui", typeof(string));
            tbl2.Columns.Add("sun", typeof(string));

            DataRow dr1 = tbl1.NewRow();
            dr1["scod"] = SuccessCod;
            dr1["key"] = unqcod;
            dr1["msg"] = status;
            tbl1.Rows.Add(dr1);

            DataRow dr2 = tbl2.NewRow();
            dr2["geo"] = Geocode;
            dr2["sui"] = pubrsnum1;
            dr2["sun"] = pubrsnam1;
            tbl2.Rows.Add(dr2);

            ds1.Tables.Add(tbl1);
            ds1.Tables.Add(tbl2);
            return ds1;
        }
        public DlrsApiAccParms SetParamSysUpdateKhatStatusInfo(string comcod1, string rsnum1, string unitcod1, string khatnum1, string unqkey,
                string _successcod, string _status, string _Geocode, string _pubrsnum1, string _pubrsnam1)
        {

            DataSet _ds1 = this.GetAPIDataSetFromList2(_successcod, unqkey, _status, _Geocode, _pubrsnum1, _pubrsnam1);
            DlrsApiAccParms pap1 = new DlrsApiAccParms
            {
                ComCod = comcod1,
                ProcID = "KEY_SYS_UPDATKHTSUBMIT",
                parmJson1 = JsonConvert.SerializeObject(_ds1, Formatting.Indented),
                ds1nam = (_ds1 == null ? "ds1a" : _ds1.DataSetName),
                parm01 = rsnum1,
                parm02 = unitcod1,
                parm03 = khatnum1,
                parm04 = unqkey,
                parm05 = _successcod
            };
            return pap1;
        }
    }

    public class JwtTokenUser
    {
        public string UserId { get; set; } = "NOUSER";
        public string Password { get; set; } = "#$^&%##%&**^%$*&";
        public int Expirhour { get; set; } = 2;
    }

    public class JwtTokenInfo
    {
        public bool istokenstr { get; set; } = false;
        public string tokenstr { get; set; } = "Nothing";
        public DateTime createtime { get; set; } = DateTime.UtcNow;
        public DateTime expirytime { get; set; } = DateTime.UtcNow;
        public string tokenmsg { get; set; } = "Failed to create token";

    }

    public class DlrsApiAccParms
    {
        public string ComCod { get; set; } = "";
        public string ProcName { get; set; } = "";
        public string ProcID { get; set; } = "";
        public string DbName { get; set; } = "";
        public string UserID { get; set; } = "";
        public string UserPwd { get; set; } = "";
        public string parmJson1 { get; set; } = "";
        public string parmJson2 { get; set; } = "";
        public byte[] parmBin01 { get; set; } = null;
        public string parm01 { get; set; } = "";
        public string parm02 { get; set; } = "";
        public string parm03 { get; set; } = "";
        public string parm04 { get; set; } = "";
        public string parm05 { get; set; } = "";
        public string parm06 { get; set; } = "";
        public string parm07 { get; set; } = "";
        public string parm08 { get; set; } = "";
        public string parm09 { get; set; } = "";
        public string parm10 { get; set; } = "";
        public string parm11 { get; set; } = "";
        public string parm12 { get; set; } = "";
        public string parm13 { get; set; } = "";
        public string parm14 { get; set; } = "";
        public string parm15 { get; set; } = "";
        public string parm16 { get; set; } = "";
        public string parm17 { get; set; } = "";
        public string parm18 { get; set; } = "";
        public string parm19 { get; set; } = "";
        public string parm20 { get; set; } = "";
        public string ds1nam { get; set; } = "";
        public string ds2nam { get; set; } = "";
        public DlrsApiAccParms()
        {

        }
        public DlrsApiAccParms(string _ComCod = "XXXX", string _ProcName = "XXXXXX", string _ProcID = "XXXXXX",
                string _DbName = "", string _UserID = "", string _UserPwd = "", string _parmJson1 = "", string _parmJson2 = "",
                byte[] _parmBin01 = null, string _parm01 = "", string _parm02 = "", string _parm03 = "", string _parm04 = "", string _parm05 = "",
                string _parm06 = "", string _parm07 = "", string _parm08 = "", string _parm09 = "", string _parm10 = "", string _parm11 = "",
                string _parm12 = "", string _parm13 = "", string _parm14 = "", string _parm15 = "", string _parm16 = "", string _parm17 = "",
                string _parm18 = "", string _parm19 = "", string _parm20 = "", string _ds1nam = "", string _ds2nam = "")
        {
            this.ComCod = _ComCod;
            this.ProcName = _ProcName;
            this.ProcID = _ProcID;
            this.DbName = _DbName;
            this.UserID = _UserID;
            this.UserPwd = _UserPwd;
            this.parmJson1 = _parmJson1;
            this.parmJson2 = _parmJson2;
            this.parmBin01 = _parmBin01;
            this.parm01 = _parm01;
            this.parm02 = _parm02;
            this.parm03 = _parm03;
            this.parm04 = _parm04;
            this.parm05 = _parm05;
            this.parm06 = _parm06;
            this.parm07 = _parm07;
            this.parm08 = _parm08;
            this.parm09 = _parm09;
            this.parm10 = _parm10;
            this.parm11 = _parm11;
            this.parm12 = _parm12;
            this.parm13 = _parm13;
            this.parm14 = _parm14;
            this.parm15 = _parm15;
            this.parm16 = _parm16;
            this.parm17 = _parm17;
            this.parm18 = _parm18;
            this.parm19 = _parm19;
            this.parm20 = _parm20;
            this.ds1nam = _ds1nam;
            this.ds2nam = _ds2nam;
        }
    }
    public class DatabaseErrorInfo
    {
        public Int32 errornumber { get; set; }
        public Int32 errorseverity { get; set; }
        public Int32 errorstate { get; set; }
        public string errorprocedure { get; set; }
        public string process_id { get; set; }
        public Int32 errorline { get; set; }
        public string errormessage { get; set; }

        // select error_number() as errornumber, error_severity() as errorseverity, error_state() as errorstate,
        // error_procedure() as errorprocedure, @Desc01 as process_id, error_line() as errorline, error_message() as errormessage;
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
            public string pkhtnum { get; set; }
            public double pkhtnum1 { get; set; }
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
}
