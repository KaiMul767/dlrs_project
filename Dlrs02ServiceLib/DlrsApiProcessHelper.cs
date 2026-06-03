using Dlrs00EntityLib;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Security.Cryptography;
using System.Net;
using System.Reflection.Metadata;
using static Dlrs00EntityLib.CustomClasses.UserInterfaceAuth;
using static Azure.Core.HttpHeader;
using System.Reflection.Emit;
namespace Dlrs02ServiceLib
{
    public class DlrsApiProcessHelper
    {
        private Hashtable? _errObj;
        public Hashtable? ErrorObject
        {
            get
            {
                return this._errObj;
            }
        }
        private void SetError(Exception exp)
        {
            this._errObj["Src"] = exp.Source;
            this._errObj["Msg"] = exp.Message;
            this._errObj["Location"] = exp.StackTrace;
        }

        private void SetError(Hashtable errObject)
        {
            this._errObj["Src"] = errObject["Src"];
            this._errObj["Msg"] = errObject["Msg"];
            this._errObj["Location"] = errObject["Location"];
        }

        private void ClearErrors()
        {
            this._errObj["Src"] = string.Empty;
            this._errObj["Msg"] = string.Empty;
            this._errObj["Location"] = string.Empty;
        }

        private DlrsApiCustomConfigInfo config1;      
        public DlrsApiProcessHelper()
        {

        }

        public async Task<CustomClasses.DlrsApiAccParms> SetParmPreProcess(CustomClasses.DlrsApiAccParms pap1a)
        {
            this.config1 = DlrsApiCustomFuns.GetApiCustomConfig();          

            switch (pap1a.ProcName + "-" + pap1a.ProcID)
            {
                case "dbo.SYS_SP_LIS_REPORT_CODEBOOK_01-SYS_USERSIGNVER01":
                    pap1a.parm02 = CustomFunctions.EncodePassword(pap1a.parm01 + pap1a.parm02);
                    if (pap1a.parm04.Trim().Length>3 && pap1a.parm04 == pap1a.parm05 && pap1a.parm07 == "OTP-" + this.config1.AppVersion)
                        pap1a.parm04 = CustomFunctions.EncodePassword(pap1a.parm01 + pap1a.parm04);
                        pap1a.parm05 = CustomFunctions.EncodePassword(pap1a.parm01 + pap1a.parm05);
                    break;
                case "dbo.SYS_SP_LIS_REPORT_CODEBOOK_01-SYS_USERSESIONQR01":
                    pap1a.parm02 = CustomFunctions.EncodePassword(pap1a.parm01 + pap1a.parm02);
                    pap1a.parm03 = (this.config1.AppVerifyType == "SMSCODE" ? "" : pap1a.parm03);
                    pap1a.parm06 = "QRCODE";
                    pap1a.parm07 = "QR-" + this.config1.AppVersion;
                    break;

                case "dbo.SYS_SP_LIS_ENTRY_CODEBOOK_01-SYS_UPDATE_USERINF01":
                    pap1a.parm04 = (pap1a.parm04.Trim().Length < 4 ? "" : CustomFunctions.EncodePassword(pap1a.parm03 + pap1a.parm04));
                    break;

                case "dbo.SYS_SP_LIS_REPORT_CODEBOOK_01-SYS_ALLZONELIST01":
                    pap1a.parm02 = this.config1.AppVersion;
                    break;
                    // UPDATE_USERINF01
            }

            return await Task.FromResult(pap1a);
        }


        public async Task<string> DataSetPostProcess(DataSet ds1a, CustomClasses.DlrsApiAccParms pap1a)
        {
            this.config1 = DlrsApiCustomFuns.GetApiCustomConfig();
            string JsonDs1a = "";
            try
            {
                switch (pap1a.ProcName + "-" + pap1a.ProcID)
                {
                    case "dbo.SYS_SP_LIS_REPORT_CODEBOOK_01-SYS_USERSIGNVER01":
                    case "dbo.SYS_SP_LIS_REPORT_CODEBOOK_01-SYS_USEROBJECTINF01":
                        DataSet ds1ab = await this.GetConvertedUserAauthorizationDataSet(ds1a);
                        string[] tblNam1 = { "TblSignIn", "TblForms", "TblAuths", "TblAreas" };
                        foreach (var item in tblNam1)
                        {
                            bool TblFound1 = false;
                            foreach (DataTable tbl1 in ds1ab.Tables)
                            {
                                if (tbl1.TableName == item)
                                {
                                    TblFound1 = true;
                                    break;
                                }
                            }
                            if (!TblFound1)
                            {
                                DataTable tbl1a = new DataTable(item);
                                ds1ab.Tables.Add(tbl1a);
                            }
                        }

                        var list1o = await DlrsApiCustomFuns.OutputOptionsList(this.config1.AppModuleID);
                        DataTable tbl1o = CustomFunctions.ListToDataTable(list1o);
                        tbl1o.TableName = "TblOutOpt";
                        ds1ab.Tables.Add(tbl1o);

                        if (ds1a.Tables.Count > 2)
                        {
                            DataTable tbl02 = ds1a.Tables[2].Copy();
                            tbl02.TableName = "TblZone";
                            ds1ab.Tables.Add(tbl02);

                            if (pap1a.ProcID == "SYS_USERSIGNVER01")
                            {
                                //-- Company Branch Section List
                                var pap1x = new CustomClasses.DlrsApiAccParms()
                                {
                                    ComCod = pap1a.ComCod,
                                    DbName = pap1a.DbName,
                                    ProcName = pap1a.ProcName,
                                    ProcID = "SYS_COMPBRNSECLIST01",
                                    parm01 = "0",
                                    parm02 = this.config1.AppVersion ?? "~#$^&.X~"
                                };

                                var ds1brn = await Task.Run(() => new DlrsApiDataService(pap1a: pap1x).GetDataSet());
                                DataTable tbl03 = ds1brn.Tables[0].Copy();
                                tbl03.TableName = "TblComp";
                                ds1ab.Tables.Add(tbl03);



                                DataTable tbl04 = ds1brn.Tables[1].Copy();
                                tbl04.TableName = "TblBrn";
                                ds1ab.Tables.Add(tbl04);

                                DataTable tbl05 = ds1brn.Tables[2].Copy();
                                tbl05.TableName = "TblSec";
                                ds1ab.Tables.Add(tbl05);

                                //-- Staff List
                                pap1x.ComCod = "0000";
                                pap1x.ProcID = "SYS_RESCODLIST01";
                                pap1x.parm01 = "9[56]%";
                                pap1x.parm02 = "5";
                                pap1x.parm03 = "";

                                var ds1Stff = await Task.Run(() => new DlrsApiDataService(pap1a: pap1x).GetDataSet());
                                DataTable tbl06 = await this.RemoveSysAdminPhoneUnit(ds1Stff.Tables[0]);
                                tbl06.TableName = "TblStaffs";
                                ds1ab.Tables.Add(tbl06);

                                //-- Document and Version
                                pap1x.ComCod = pap1a.ComCod;
                                pap1x.ProcID = "SYS_DOCSURLINF01";
                                pap1x.parm01 = "";
                                pap1x.parm02 = "";
                                pap1x.parm03 = "";

                                var ds1DocVer = await Task.Run(() => new DlrsApiDataService(pap1a: pap1x).GetDataSet());
                                DataTable tbl07 = ds1DocVer.Tables[0].Copy();
                                tbl07.TableName = "TblDocs";
                                ds1ab.Tables.Add(tbl07);

                                DataTable tbl08 = ds1DocVer.Tables[1].Copy();
                                tbl08.TableName = "TblVers";
                                ds1ab.Tables.Add(tbl08);


                                //-- Division List
                                pap1x.ComCod = pap1a.ComCod;
                                pap1x.ProcID = "SYS_LANDAREALIST01";
                                pap1x.parm01 = "%";
                                pap1x.parm02 = "1";

                                var ds1Div = await Task.Run(() => new DlrsApiDataService(pap1a: pap1x).GetDataSet());
                                DataTable tbl09 = ds1Div.Tables[0].Copy();
                                tbl09.TableName = "TblDivision";
                                ds1ab.Tables.Add(tbl09);

                                //-- District List
                                pap1x.parm02 = "2";
                                var ds1Dis = await Task.Run(() => new DlrsApiDataService(pap1a: pap1x).GetDataSet());
                                DataTable tbl10 = ds1Dis.Tables[0].Copy();
                                tbl10.TableName = "TblDistrict";
                                ds1ab.Tables.Add(tbl10);

                                //-- Thana List
                                pap1x.parm02 = "3";
                                var ds1Tha = await Task.Run(() => new DlrsApiDataService(pap1a: pap1x).GetDataSet());
                                DataTable tbl11 = ds1Tha.Tables[0].Copy();
                                tbl11.TableName = "TblThana";
                                ds1ab.Tables.Add(tbl11);

                                //-- Land Type
                                pap1x.ComCod = pap1a.ComCod;
                                pap1x.ProcID = "SYS_LANDTYPELIST01";
                                pap1x.parm01 = "";
                                pap1x.parm02 = "";
                                var ds1Ltyp = await Task.Run(() => new DlrsApiDataService(pap1a: pap1x).GetDataSet());
                                DataTable tbl12 = ds1Ltyp.Tables[0].Copy();
                                tbl12.TableName = "TblLandType";
                                ds1ab.Tables.Add(tbl12);

                                //-- Land Use
                                pap1x.ProcID = "SYS_LANDUSELIST01";
                                var ds1LUse = await Task.Run(() => new DlrsApiDataService(pap1a: pap1x).GetDataSet());
                                DataTable tbl13 = ds1LUse.Tables[0].Copy();
                                tbl13.TableName = "TblLandUse";
                                ds1ab.Tables.Add(tbl13);

                                DataTable tbl14 = ds1LUse.Tables[1].Copy();
                                tbl14.TableName = "TblLandMain";
                                ds1ab.Tables.Add(tbl14);
                            }
                        }
                        JsonDs1a = JsonConvert.SerializeObject(ds1ab, Newtonsoft.Json.Formatting.Indented);
                        break;

                    case "dbo.SYS_SP_LIS_REPORT_CODEBOOK_01-SYS_RESCODLIST01":
                        DataTable tbl06s = await this.RemoveSysAdminPhoneUnit(ds1a.Tables[0]);
                        tbl06s.TableName = "Table";
                        DataSet ds1s = new DataSet();
                        ds1s.Tables.Add(tbl06s);

                        JsonDs1a = JsonConvert.SerializeObject(ds1s, Newtonsoft.Json.Formatting.Indented);
                        break;
                        
                    default:
                        JsonDs1a = JsonConvert.SerializeObject(ds1a, Newtonsoft.Json.Formatting.Indented);
                        break;
                }
            }
            catch (Exception exp)
            {
                this.SetError(exp);
                ds1a.Tables.Add(CustomFunctions.GetErrorTable(this.ErrorObject["Location"].ToString(), this.ErrorObject["Src"].ToString(), this.ErrorObject["Msg"].ToString()));
                JsonDs1a = JsonConvert.SerializeObject(ds1a, Newtonsoft.Json.Formatting.Indented);
            }
            return await Task.FromResult(JsonDs1a);
        }

        private async Task<DataTable> RemoveSysAdminPhoneUnit(DataTable tbl1)
        {
            DataRow[] filteredRows1a = tbl1.Select("rescode <> '950600801001' and rescode <> '950600801002'");
            if (filteredRows1a.Length > 0)
                tbl1 = filteredRows1a.CopyToDataTable();

            if (this.config1.AppModuleID.ToUpper().Contains("GENERAL"))
            {
                foreach (DataRow item in tbl1.Rows)
                {
                    item["resunit"] = "";
                    item["resphone"] = "";
                }
            }
            return await Task.FromResult<DataTable>(tbl1);
        }

        private async Task<DataSet> GetConvertedUserAauthorizationDataSet(DataSet ds1)
        {
            DataSet dsReturn1 = new DataSet();
            try
            {
                //var SignedInUserList1 = ds1.Tables[0].DataTableToList<CustomClasses.SignInInfo>(); // Table-0
                DataTable tbl0 = ds1.Tables[0].Copy();
                tbl0.TableName = "TblSignIn";
                dsReturn1.Tables.Add(tbl0);

                var AppFormsList1 = new List<string>();

                string _comcod1 = ds1.Tables[0].Rows[0]["comcod"].ToString().Trim();
                string _hccode1 = ds1.Tables[0].Rows[0]["rescode"].ToString().Trim();
                if (ds1.Tables[1].Rows[0]["perdesc"] is DBNull)
                {
                    var SignedInUserAuthList1 = new List<CustomClasses.UserInterfaceAuth.uiObjSignInAuth>();
                    if (_hccode1 == "950600801001" || _hccode1 == "950600801002")
                    {
                        AppFormsList1 = await DlrsApiCustomFuns.ApiFormsList();//this.config1.AppModuleID);

                        var uiObjList = await DlrsApiCustomFuns.GetApiUiObjInfoList();// this.config1.AppModuleID);
                            
                        foreach (CustomClasses.UserInterfaceAuth.uiObjInfo item in uiObjList)
                            SignedInUserAuthList1.Add(new CustomClasses.UserInterfaceAuth.uiObjSignInAuth()
                            { moduleid = item.moduleid, uicode = item.uicode, objallow = true });
                    }
                    var frmlist1 = new List<CustomClasses.UserInterfaceAuth.AppFormClass>();
                    foreach (var item in AppFormsList1)
                        frmlist1.Add(new AppFormClass() { FormId = item });

                    DataTable tbl1f1 = CustomFunctions.ListToDataTable(frmlist1);
                    tbl1f1.TableName = "TblForms";
                    dsReturn1.Tables.Add(tbl1f1);

                    DataTable tbl1a = CustomFunctions.ListToDataTable(SignedInUserAuthList1);
                    tbl1a.TableName = "TblAuths";
                    dsReturn1.Tables.Add(tbl1a);                                                                                        

                    return await Task.FromResult(dsReturn1);
                }
                else if (ds1.Tables[1].Rows[0]["perdesc"] is not DBNull)
                {
                    string xmlbytostring1 = (System.Text.ASCIIEncoding.Default.GetString((byte[])(ds1.Tables[1].Rows[0]["perdesc"])));
                    char[] xmlDSArray1 = xmlbytostring1.ToCharArray().Reverse().ToArray();
                    string xmlDS1 = new string(xmlDSArray1);
                    DataSet ds1a1 = new DataSet();
                    System.IO.StringReader xmlSR1 = new System.IO.StringReader(xmlDS1);
                    ds1a1.ReadXml(xmlSR1);

                    string _comcod2 = ds1a1.Tables[1].Rows[0]["comcod"].ToString().Trim();
                    string _rescode2 = ds1a1.Tables[1].Rows[0]["rescode"].ToString().Trim();
                    if (!(_comcod1 == _comcod2 && _hccode1 == _rescode2))
                    {
                        DataTable tbl1b = ds1a1.Tables[0].Copy();
                        tbl1b.TableName = "TblAuths";
                        dsReturn1.Tables.Add(tbl1b);
                        return await Task.FromResult(dsReturn1);
                    }

                    DataView dv1a1 = ds1a1.Tables[0].DefaultView;
                    dv1a1.RowFilter = ("objallow=True");
                    DataTable tbl1a1 = dv1a1.ToTable();
                    tbl1a1.TableName = "TblAuths";
                    if (tbl1a1.Rows.Count == 0)
                    {
                        dsReturn1.Tables.Add(tbl1a1);
                        return await Task.FromResult(dsReturn1);
                    }

                    var SignedInUserAuthList2 = tbl1a1.DataTableToList<CustomClasses.UserInterfaceAuth.uiObjSignInAuth>();
                    AppFormsList1.Clear();
                    List<string> AllFormsList2 = await DlrsApiCustomFuns.ApiFormsList();// this.config1.AppModuleID); //WpfProcessClass.FormsList();
                    foreach (CustomClasses.UserInterfaceAuth.uiObjSignInAuth item in SignedInUserAuthList2)
                    {
                        string? frmId1 = AllFormsList2.Find(x => x == item.moduleid.Trim() + "." + item.uicode.Trim().Substring(4));
                        if (frmId1 != null)
                            AppFormsList1.Add(item.moduleid.Trim() + "." + item.uicode.Trim().Substring(4));
                    }

                    var frmlist1 = new List<CustomClasses.UserInterfaceAuth.AppFormClass>();
                    foreach (var item in AppFormsList1)
                        frmlist1.Add(new AppFormClass() { FormId = item });

                    DataTable tbl1f2 = CustomFunctions.ListToDataTable(frmlist1);
                    tbl1f2.TableName = "TblForms";
                    dsReturn1.Tables.Add(tbl1f2);

                    DataTable tbl1a2 = CustomFunctions.ListToDataTable(SignedInUserAuthList2);
                    tbl1a2.TableName = "TblAuths";
                    dsReturn1.Tables.Add(tbl1a2);
                    if (_comcod1 == "0000") //CustomBaseInfo.AppComCode == "0000")
                        return await Task.FromResult(dsReturn1);

                    if (ds1.Tables[1].Rows[0]["unitcodes"] is DBNull)
                        return await Task.FromResult(dsReturn1);

                    if (ds1.Tables[1].Rows.Count == 0)
                        return await Task.FromResult(dsReturn1);

                    string codes1 = CustomFunctions.StrDecompress(ds1.Tables[1].Rows[0]["unitcodes"].ToString());
                    char[] codes1Array = codes1.ToCharArray().Reverse().ToArray();
                    string codes1DS = new string(codes1Array);
                    DataSet ds1ap = new DataSet();
                    System.IO.StringReader xmlSRp = new System.IO.StringReader(codes1DS);
                    ds1ap.ReadXml(xmlSRp);
                    DataTable tbl2a = ds1ap.Tables[0].Copy();
                    tbl2a.TableName = "TblAreas";
                    dsReturn1.Tables.Add(tbl2a);
                }
                /*
                 Boolean, Byte, Char, DateTime, Decimal, Double, Int16, Int32, Int64, SByte, Single, String, TimeSpan, UInt16, UInt32, UInt64
                 */

            }
            catch (Exception exp)
            {
                this.SetError(exp);
                dsReturn1.Tables.Add(CustomFunctions.GetErrorTable(this.ErrorObject["Location"].ToString(), this.ErrorObject["Src"].ToString(), this.ErrorObject["Msg"].ToString()));
            }
            return await Task.FromResult(dsReturn1);
        }


        private async Task<DataSet> BinaryToString(DataSet ds1)
        {
            try
            {
                if (ds1.Tables[1].Rows[0]["perdesc"] is not DBNull)
                {
                    string xmlbytostring = (System.Text.ASCIIEncoding.Default.GetString((byte[])(ds1.Tables[1].Rows[0]["perdesc"])));
                    ds1.Tables[1].Columns.Remove("perdesc");
                    ds1.Tables[1].Columns.Add("perdesc", typeof(string));
                    ds1.Tables[1].Rows[0]["perdesc"] = CustomFunctions.StrCompress(xmlbytostring);
                }
                /*
                 Boolean, Byte, Char, DateTime, Decimal, Double, Int16, Int32, Int64, SByte, Single, String, TimeSpan, UInt16, UInt32, UInt64
                 */

            }
            catch (Exception exp)
            {
                this.SetError(exp);
                ds1.Tables.Add(CustomFunctions.GetErrorTable(this.ErrorObject["Location"].ToString(), this.ErrorObject["Src"].ToString(), this.ErrorObject["Msg"].ToString()));
            }
            return await Task.FromResult(ds1);
        }

    }
}
