using Dlrs00EntityLib;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static Dlrs00EntityLib.CustomViewClasses;

namespace Dlrs06AppUil
{
    [Serializable]
    public class uimLisLandInfo
    {
        #region DLRSLSINF_0000SYSDB
        public CustomClasses.DlrsApiAccParms SetParamSysSurveySummary01(string CompCode1, string DbName1 = "DLRSLSINF_4105DHKDB", string RsNum1 = "201901",
            string RptLevel1 = "MOUZA", string RptDate1 = "01-Jan-1921", string RptDate2 = "31-Dec-2521") // 'MOUZA' // 'UPAZILA' // 'ZILA' // 'TOTAL'
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode1,
                ProcID = "KEY_SYS_SURVEYSUMM01",
                parm01 = DbName1,
                parm02 = RsNum1,
                parm03 = RptLevel1,
                parm04 = RptDate1,
                parm05 = RptDate2
            };
            return pap1;
        }

      
        public CustomClasses.DlrsApiAccParms SetParamSysSurveyUserSummary01(string CompCode1, string DbName1 = "DLRSLSINF_4105DHKDB", string RsNum1 = "201901",
           string RptLevel1 = "MOUZA", string RptDate1 = "01-Jan-1921", string RptDate2 = "31-Dec-2521") // 'MOUZA' // 'UPAZILA' // 'ZILA' // 'TOTAL'
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode1,
                ProcID = "KEY_SYS_USERWISESUMM01",
                parm01 = DbName1,
                parm02 = RsNum1,
                parm03 = RptLevel1,
                parm04 = RptDate1,
                parm05 = RptDate2
            };
            return pap1;
        }

        //dbo.SYS_SP_LIS_REPORT_SURVEYINF_01 @ProcID = 'SURVEYSUMM01', @Desc01 = 'DLRSLSINF_4105DHKDB', @Desc02 = '201901', @Desc03 = 'ZILA'
        #endregion   DLRSLSINF_0000SYSDB

        public CustomClasses.DlrsApiAccParms GenerateChlrninfo(string transid)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = "0000",
                ProcID = "KEY_SYS_KHATSELL_GenRequId_CHL02", // use your preferred ProcID
                parm01 = transid,
            };

            return pap1;
        }
        public DataSet CreateConfirmationDataSet(CustomClasses.DlrsIpnResponse result)
        {
            var ds2 = new DataSet("ds2");
            var tbl4 = new DataTable("tbl4");

            tbl4.Columns.Add("ack_code", typeof(string));
            tbl4.Columns.Add("ack_msg", typeof(string));
            tbl4.Columns.Add("ack_timestamp", typeof(string));

            var row4 = tbl4.NewRow();
            row4["ack_code"] = result.ack_code;
            row4["ack_msg"] = result.ack_msg;

            string ackTime = DateTime.UtcNow.AddHours(6).ToString("yyyy-MM-dd HH:mm:ss") + " GMT+6";
            row4["ack_timestamp"] = ackTime;

            result.ack_timestamp = ackTime;

            tbl4.Rows.Add(row4);
            ds2.Tables.Add(tbl4);

            return ds2;
        }


        public DataSet CreateIpnDataSet(CustomClasses.IpnResponseModel ipn)
        {
            DataSet ds = new DataSet("dsIpn");

            DataTable tbl1 = new DataTable("tbl1");
            tbl1.Columns.AddRange(new[]
            {
            new DataColumn("secure_token"), new DataColumn("msg_code"), new DataColumn("msg_det"),
            new DataColumn("req_timestamp"), new DataColumn("mer_reg_id"), new DataColumn("ipn_info"),
            new DataColumn("redirect_to"), new DataColumn("dgtl_sign"), new DataColumn("ord_desc"),
            new DataColumn("remarks"), new DataColumn("trnx_amt"), new DataColumn("trnx_id"),
            new DataColumn("mer_trnx_id"), new DataColumn("curr"), new DataColumn("pi_trnx_id"),
            new DataColumn("pi__charge"), new DataColumn("ekpay_charge"), new DataColumn("pi_discount"),
            new DataColumn("total_ser_chrg"), new DataColumn("discount"), new DataColumn("promo_discount"),
            new DataColumn("total_pabl_amt")
        });

            DataRow row1 = tbl1.NewRow();
            row1["secure_token"] = ipn.secure_token ?? "";
            row1["msg_code"] = ipn.msg_code ?? "";
            row1["msg_det"] = ipn.msg_det ?? "";
            row1["req_timestamp"] = ipn.req_timestamp ?? "";
            row1["mer_reg_id"] = ipn.basic_Info?.mer_reg_id ?? "";
            row1["ipn_info"] = ipn.basic_Info?.ipn_info ?? "";
            row1["redirect_to"] = ipn.basic_Info?.redirect_to ?? "";
            row1["dgtl_sign"] = ipn.basic_Info?.dgtl_sign ?? "";
            row1["ord_desc"] = ipn.basic_Info?.ord_desc ?? "";
            row1["remarks"] = ipn.basic_Info?.remarks ?? "";
            row1["trnx_amt"] = ipn.trnx_info?.trnx_amt ?? "";
            row1["trnx_id"] = ipn.trnx_info?.trnx_id ?? "";
            row1["mer_trnx_id"] = ipn.trnx_info?.mer_trnx_id ?? "";
            row1["curr"] = ipn.trnx_info?.curr ?? "";
            row1["pi_trnx_id"] = ipn.trnx_info?.pi_trnx_id ?? "";
            row1["pi__charge"] = ipn.trnx_info?.pi__charge ?? "";
            row1["ekpay_charge"] = ipn.trnx_info?.ekpay_charge ?? "";
            row1["pi_discount"] = ipn.trnx_info?.pi_discount ?? "";
            row1["total_ser_chrg"] = ipn.trnx_info?.total_ser_chrg ?? "";
            row1["discount"] = ipn.trnx_info?.discount ?? "";
            row1["promo_discount"] = ipn.trnx_info?.promo_discount ?? "";
            row1["total_pabl_amt"] = ipn.trnx_info?.total_pabl_amt ?? "";
            tbl1.Rows.Add(row1);

            DataTable tbl2 = new DataTable("tbl2");
            tbl2.Columns.AddRange(new[]
            {
            new DataColumn("cust_id"), new DataColumn("cust_name"),
            new DataColumn("cust_mobo_no"), new DataColumn("cust_email"),
            new DataColumn("cust_mail_addr")
        });

            DataRow row2 = tbl2.NewRow();
            row2["cust_id"] = ipn.cust_info?.cust_id ?? "";
            row2["cust_name"] = ipn.cust_info?.cust_name ?? "";
            row2["cust_mobo_no"] = ipn.cust_info?.cust_mobo_no ?? "";
            row2["cust_email"] = ipn.cust_info?.cust_email ?? "";
            row2["cust_mail_addr"] = ipn.cust_info?.cust_mail_addr ?? "";
            tbl2.Rows.Add(row2);

            ds.Tables.Add(tbl1);
            ds.Tables.Add(tbl2);

            return ds;
        }

        public CustomClasses.DlrsApiAccParms SaveParamChallanRes01(CustomClasses.ChallanresPonse01 challanres, string transid)
        {
            DataSet ds1 = new DataSet("ds1");
            DataTable tbl1 = new DataTable("tbl1");
            tbl1.Columns.Add("REQUEST_ID", typeof(string));
            tbl1.Columns.Add("REF_DATE", typeof(string));
            tbl1.Columns.Add("REF_NO", typeof(string));
            tbl1.Columns.Add("STATUS", typeof(string));
            tbl1.Columns.Add("SCROLL_NO", typeof(string));
            tbl1.Columns.Add("MESSAGE", typeof(string));
            tbl1.Columns.Add("APPLICANT_NAME", typeof(string));
            tbl1.Columns.Add("TRANAMOUNT", typeof(string));
            tbl1.Columns.Add("ack_timestamp", typeof(string));
            tbl1.Columns.Add("ekPayTrxId", typeof(string));

            DataRow row1 = tbl1.NewRow();
            row1["REQUEST_ID"] = challanres.REQUEST_ID ?? "";
            row1["REF_DATE"] = challanres.REF_DATE ?? "";
            row1["REF_NO"] = challanres.REF_NO ?? "";
            row1["STATUS"] = challanres.STATUS ?? "";
            row1["SCROLL_NO"] = challanres.SCROLL_NO ?? "";
            row1["MESSAGE"] = challanres.MESSAGE ?? "";
            row1["APPLICANT_NAME"] = challanres.APPLICANT_NAME ?? "";
            row1["TRANAMOUNT"] = challanres.TRANAMOUNT ?? "";
            row1["ack_timestamp"] = challanres.ack_timestamp != default(DateTime)
               ? challanres.ack_timestamp.ToString("yyyy-MM-dd HH:mm:ss")
               : "";

            row1["ekPayTrxId"] = challanres.ekPayTrxId ?? "";

            tbl1.Rows.Add(row1);
            ds1.Tables.Add(tbl1);


            var pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = "0000",
                ProcID = "KEY_SYS_KHATSELL_SAVE_ECHALANRES01", // use your preferred ProcID
                parm01 = transid,
                parmJson1 = JsonConvert.SerializeObject(ds1, Formatting.Indented),
                ds1nam = ds1.DataSetName

            };

            return pap1;
        }


        public CustomClasses.DlrsApiAccParms SetParamShowKhatianTransList(string _CompCode, string _rsnum1, string _unitcod1, string _shetnum1, string _lantype1,
            string _khtstatus1, string _nidphone1 = "WITHOUTNIDPHONE", string _nidphone2 = "XXX") // _nidphone1 = 'WITHNIDPHONE', _nidphone2 = 'NPH' 
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_KHATIANLIST01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _shetnum1,
                parm04 = _lantype1,
                parm05 = _khtstatus1,
                parm06 = _nidphone1,
                parm07 = _nidphone2
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamShowKhatianSMSTransList(string _CompCode, string _rsnum1, string _unitcod1, string _shetnum1, string _lantype1, string _khtstatus1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_KHATSMSLIST01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _shetnum1,
                parm04 = _lantype1,
                parm05 = _khtstatus1
            };

            return pap1;
        }


        public CustomClasses.DlrsApiAccParms SetParamShowEntPlotList(string _CompCode, string _rsnum1, string _unitcod1, string _shetnum1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_ENTPLOTLIST01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _shetnum1
            };

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamShowKhatianVerify(string _CompCode, string _rsnum1, string _unitcod1, string _verify1 = "")
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_KHATVERIFY01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _verify1
            };

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamShowKhatianInfo(string _CompCode, string _khtver, string _rsnum1, string _unitcod1, string _khatnum1, string _shetnum1)
        {

            string ProcID1 = (_khtver.Contains("DATA") ? "INDKHATIAN" + _khtver : _khtver.Contains("REMARKS") ? "INDKHATIANRMRK01" :
                             (_khtver.Contains("BACKUPS01") ? "INDKHATIANBKPS01" : "INDKHATIANINF01"));
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_" + ProcID1,   // "INDKHATIANINF01", INDKHATIANRMRK01, INDKHATIANDATA1, INDKHATIANDATA2, INDKHATIANDATA3, INDKHATIANDATA4, INDKHATIANDATA5
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _khatnum1,
                parm04 = _shetnum1
            };

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamShowKhatianOwnerInfo(string _CompCode, string _rsnum1, string _unitcod1, string _khatnum1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_INDKHATOWNERINF01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _khatnum1,
            };

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamPrintKhatianInfo(string _CompCode, string _rsnum1, string _unitcod1, string _khatnum1, string _printtype1 = "STANDARD")
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_" + (_printtype1 == "DRAFT" ? "DRAFTKHATIAN01" : "KHATIANPRINT01"), // DRAFTKHATIAN01
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _khatnum1,
            };

            return pap1;
        }
        public CustomClasses.DlrsApiAccParms SetParamforShowWebReport(string unitcod, string khtnum, string rsnum, string comcod, string _printtype1 = "STANDARD")
        {
            // Tobe Removed ASAP -- Hafiz 
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = comcod,
                ProcID = "KEY_" + (_printtype1 == "DRAFT" ? "DRAFTKHATIAN01" : "KHATIANPRINT01"), // DRAFTKHATIAN01
                parm01 = rsnum,
                parm02 = unitcod,
                parm03 = khtnum,
            };

            return pap1;
        }
        public CustomClasses.DlrsApiAccParms SetParamForSignature(string unitcod)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = "0000",
                ProcID = "KEY_SYS_FINDFUNALSEALSIGNATURE", 
                parm02 = unitcod,

            };

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForFinalUpdateKhatianStatus(string _CompCode, string _rsnum1, string _unitcod1, string _khtnum1, string _khtstatus1,
            string _usrid1, string _sealid1, string _sealdes1, string _usrses1, string _termid1, string _khtstatus1n)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_FINAL_UPDATE_KHAT01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _khtnum1,
                parm04 = _khtstatus1,
                parm05 = _usrid1,
                parm06 = _sealid1,
                parm07 = _sealdes1,
                parm08 = _usrses1,
                parm09 = _termid1,
                parm10 = _khtstatus1n
            };

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForUpdateKhatianLinks(string _CompCode, string _rsnum1, string _unitcod1, string _pkhtnum1,
            List<CustomReportClasses.RptKhatianList1> _khatLinkList1, string _addRemoveLink1 = "ADDLINK") //REMOVELINK
        {
            DataSet _ds1 = new DataSet("ds1");
            DataTable tbl1 = new DataTable("tbl1");
            tbl1.Columns.Add("khtnum", typeof(string));
            foreach (CustomReportClasses.RptKhatianList1 item in _khatLinkList1)
            {
                DataRow dr1 = tbl1.NewRow();
                dr1["khtnum"] = item.khtnum.Trim();
                tbl1.Rows.Add(dr1);
            }
            _ds1.Tables.Add(tbl1);
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_UPDATE_KHATLINK01",
                parmJson1 = JsonConvert.SerializeObject(_ds1, Formatting.Indented),
                ds1nam = _ds1.DataSetName,
                //parmXml01 = _ds1,
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _pkhtnum1,
                parm04 = _addRemoveLink1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForReplaceKhatianNumber(string _CompCode, string _rsnum1, string _unitcod1, string _khtnum1, string _khtnum2)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_REPLACE_KHATNUMBER01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _khtnum1,
                parm04 = _khtnum2
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SaveTransactionInfoWeb(string transactionId, string token, CustomClasses.PaymentTokenResponse responsebody)
        {
            DataSet ds1 = new DataSet("ds1");
            DataTable tbl1 = new DataTable("tbl1");
            tbl1.Columns.Add("secure_token", typeof(string));
            tbl1.Columns.Add("token_exp_time", typeof(string));
            tbl1.Columns.Add("msg_code", typeof(string));
            tbl1.Columns.Add("msg_det", typeof(string));
            tbl1.Columns.Add("ack_tstamp", typeof(string));

            DataRow row1 = tbl1.NewRow();
            row1["secure_token"] = responsebody.secure_token ?? "";
            row1["token_exp_time"] = responsebody.token_exp_time ?? "";
            row1["msg_code"] = responsebody.msg_code ?? "";
            row1["msg_det"] = responsebody.msg_det ?? "";
            row1["ack_tstamp"] = responsebody.ack_tstamp ?? "";
            tbl1.Rows.Add(row1);
            ds1.Tables.Add(tbl1);
            var pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = "0000",
                ProcID = "KEY_SYS_KHATSELL01", // use your preferred ProcID
                parm01 = transactionId,
                parmJson1 = JsonConvert.SerializeObject(ds1, Formatting.Indented),
                ds1nam = ds1.DataSetName
            };

            return pap1;

        }

        public CustomClasses.DlrsApiAccParms SetParamForUpdatePrimaryKhatianInfo(string _CompCode, string _rsnum1, string _unitcod1, string _khtnum1, string _shetnum1,
            string _ltcode1, string _kremark1, string _khtnote1, string _khtstatus1, string _usrid1, string _sealid1, string _sealdes1, string _usrses1, string _termid1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_UPDATE_KHTPRIMARY01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _khtnum1,
                parm04 = _shetnum1,
                parm05 = _ltcode1,
                parm06 = _kremark1,
                parm07 = _khtnote1,
                parm08 = _khtstatus1,
                parm09 = _usrid1,
                parm10 = _sealid1,
                parm11 = _sealdes1,
                parm12 = _usrses1,
                parm13 = _termid1
            };

            return pap1;
        }

        private DataSet GetKhatOwnerDataSetFromList(List<CustomViewClasses.KhatOwnerListViewItem> khatOwnerList1)
        {

            // select comcod, unitcod, khtnum, ownrgrp, ownrnum, ownname, fhname, phone01, email01, addr01, ownrarea, rowid, rowtime from dbo_lis.linfo02
            DataSet ds1 = new DataSet("ds1");
            DataTable tbl1 = new DataTable("tbl1");
            tbl1.Columns.Add("ownrgrp", typeof(string));
            tbl1.Columns.Add("ownrnum", typeof(string));
            tbl1.Columns.Add("ownname", typeof(string));
            tbl1.Columns.Add("gender", typeof(string));
            tbl1.Columns.Add("nidnum", typeof(string));
            tbl1.Columns.Add("bregnum", typeof(string));
            tbl1.Columns.Add("fathernam", typeof(string));
            tbl1.Columns.Add("mothernam", typeof(string));
            tbl1.Columns.Add("spousenam", typeof(string));
            tbl1.Columns.Add("phone01", typeof(string));
            tbl1.Columns.Add("email01", typeof(string));
            tbl1.Columns.Add("address01", typeof(string));
            tbl1.Columns.Add("ownrarea", typeof(string));

            foreach (CustomViewClasses.KhatOwnerListViewItem item in khatOwnerList1)
            {
                DataRow dr1 = tbl1.NewRow();
                dr1["ownrgrp"] = CustomFunctions.UnicodeNumBan2Eng(item.ownrgrp.Trim());
                dr1["ownrnum"] = CustomFunctions.UnicodeNumBan2Eng(item.ownrnum.Trim());
                dr1["ownname"] = item.ownname.Trim();
                dr1["gender"] = item.gender.Trim();
                dr1["nidnum"] = item.nidnum.Trim();
                dr1["bregnum"] = item.bregnum.Trim();
                dr1["fathernam"] = item.fathernam.Trim();
                dr1["mothernam"] = item.mothernam.Trim();
                dr1["spousenam"] = item.spousenam.Trim();
                dr1["phone01"] = item.phone01.Trim();
                dr1["email01"] = item.email01.Trim();
                dr1["address01"] = item.address01.Trim();
                dr1["ownrarea"] = CustomFunctions.UnicodeNumBan2Eng(item.ownrarea);
                tbl1.Rows.Add(dr1);
            }
            ds1.Tables.Add(tbl1);
            return ds1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForUpdateKhatianOwnerInfo(string _CompCode, string _rsnum1, string _unitcod1, string _khatnum1, List<CustomViewClasses.KhatOwnerListViewItem> _khatOwnerList1)
        {
            // select comcod, rsnum, unitcod, khtnum, ownrgrp, ownrnum, ownname, gender, nidnum, bregnum, fathernam, mothernam, spousenam, phone01, email01,
            // address01, ownrarea, rowid, rowtime from dbo_lis.linfo02
            DataSet _ds1 = this.GetKhatOwnerDataSetFromList(_khatOwnerList1);
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_UPDATE_KHTOWNAR01",
                parmJson1 = JsonConvert.SerializeObject(_ds1, Formatting.Indented),
                ds1nam = _ds1.DataSetName,
                //parmXml01 = _ds1,
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _khatnum1
            };

            return pap1;
        }

        private DataSet GetKhatPlotDataSetFromList(List<CustomViewClasses.KhatPlotListViewItem> khatPlotList1)
        {
            // select comcod, rsnum, unitcod, khtnum, pltnum, slnum, lucode, tpltarea, khtshare, kpltarea, kpltrmrk, skhtnum, spltnum, cpltnum, rowid, rowtime from dbo_lis.linfo01
            DataSet ds1 = new DataSet("ds1");
            DataTable tbl1 = new DataTable("tbl1");
            tbl1.Columns.Add("pltnum", typeof(string));
            tbl1.Columns.Add("slnum", typeof(string));
            tbl1.Columns.Add("lutype", typeof(string));
            tbl1.Columns.Add("lucode", typeof(string));
            tbl1.Columns.Add("tpltarea", typeof(string));
            tbl1.Columns.Add("khtshare", typeof(string));
            tbl1.Columns.Add("kpltarea", typeof(string));
            tbl1.Columns.Add("kpltrmrk", typeof(string));
            tbl1.Columns.Add("skhtnum", typeof(string));
            tbl1.Columns.Add("spltnum", typeof(string));
            tbl1.Columns.Add("cpltnum", typeof(string));

            foreach (CustomViewClasses.KhatPlotListViewItem item in khatPlotList1)
            {
                DataRow dr1 = tbl1.NewRow();
                dr1["pltnum"] = CustomFunctions.UnicodeNumBan2Eng(item.pltnum.Trim());
                dr1["slnum"] = CustomFunctions.UnicodeNumBan2Eng(item.slnum.Trim());
                dr1["lutype"] = item.lutype.Trim();
                dr1["lucode"] = item.lucode.Trim();
                dr1["tpltarea"] = CustomFunctions.UnicodeNumBan2Eng(item.tpltarea.Replace(",", ""));
                dr1["khtshare"] = CustomFunctions.UnicodeNumBan2Eng(item.khtshare.Trim());
                dr1["kpltarea"] = CustomFunctions.UnicodeNumBan2Eng(item.kpltarea.Replace(",", ""));
                dr1["kpltrmrk"] = item.kpltrmrk.Trim();
                dr1["skhtnum"] = item.skhtnum.Trim();
                dr1["spltnum"] = item.spltnum.Trim();
                dr1["cpltnum"] = item.cpltnum.Trim();
                tbl1.Rows.Add(dr1);
            }
            ds1.Tables.Add(tbl1);
            return ds1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForUpdateKhatianPlotInfo(string _CompCode, string _rsnum1, string _unitcod1, string _khatnum1, List<CustomViewClasses.KhatPlotListViewItem> _khatPlotList1)
        {
            // select comcod, rsnum, unitcod, khtnum, pltnum, slnum, lucode, tpltarea, khtshare, kpltarea, kpltrmrk, skhtnum, spltnum, cpltnum, rowid, rowtime from dbo_lis.linfo01
            DataSet _ds1 = this.GetKhatPlotDataSetFromList(_khatPlotList1);
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_UPDATE_KHTPLOT01",
                parmJson1 = JsonConvert.SerializeObject(_ds1, Formatting.Indented),
                ds1nam = _ds1.DataSetName,
                //parmXml01 = _ds1,
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _khatnum1
            };

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForBackupKhatianInfo(string _CompCode, string _rsnum1, string _unitcod1, string _khtnum1, string _bkpref1,
            string _usrid1, string _sealid1, string _sealdes1, string _usrses1, string _termid1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_BACKUP_KHATIAN_INFO01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _khtnum1,
                parm04 = _bkpref1,
                parm05 = _usrid1,
                parm06 = _sealid1,
                parm07 = _sealdes1,
                parm08 = _usrses1,
                parm09 = _termid1,
            };

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForDeleteKhatianInfo(string _CompCode, string _rsnum1, string _unitcod1, string _khtnum1, string _usrid1, string _sealid1, string _sealdes1, string _usrses1, string _termid1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_DELETE_KHATIAN_INFO01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _khtnum1,
                parm04 = _usrid1,
                parm05 = _sealid1,
                parm06 = _sealdes1,
                parm07 = _usrses1,
                parm08 = _termid1,
            };

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForReassignPrimaryKhatianNum(string _CompCode, string _rsnum1, string _unitcod1,
            List<CustomReportClasses.RptKhatianList1> _newKhtTransList1)
        {
            DataSet _ds1 = new DataSet("ds1");
            DataTable tbl1 = new DataTable("tbl1");
            tbl1.Columns.Add("ekhtnum", typeof(string));
            tbl1.Columns.Add("khtnum", typeof(string));
            foreach (CustomReportClasses.RptKhatianList1 item in _newKhtTransList1)
            {
                DataRow dr1 = tbl1.NewRow();
                dr1["ekhtnum"] = CustomFunctions.UnicodeNumBan2Eng(item.ekhtnum.Trim());
                dr1["khtnum"] = CustomFunctions.UnicodeNumBan2Eng(item.khtnum.Trim());
                tbl1.Rows.Add(dr1);
            }
            _ds1.Tables.Add(tbl1);
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_REASSIGN_KHATIAN_NUM01",
                parmJson1 = JsonConvert.SerializeObject(_ds1, Formatting.Indented),
                ds1nam = _ds1.DataSetName,
                //parmXml01 = _ds1,
                parm01 = _rsnum1,
                parm02 = _unitcod1,
            };

            return pap1;
        }

   

        #region Mouza Map Related Information

        public CustomClasses.DlrsApiAccParms SetParamForMapInfoList(string _CompCode, string _rsnum1, string _unitcod1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_MAPINFOLIST01",
                parm01 = _rsnum1,
                parm02 = _unitcod1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForPlotDataSheet(string _CompCode, string _rsnum1, string _unitcod1, string _shetnum1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_PLOTDATASHEET01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _shetnum1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForMapDataSheet(string _CompCode, string _rsnum1, string _unitcod1, string _shetnum1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_MAPDATASHEET01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _shetnum1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForSurveyThanaInfoList(string _CompCode, string _rsnum1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_ALLSURVEYTHANALIST01",
                parm01 = _rsnum1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForRsMouzaInfoList(string _CompCode, string _rsnum1, string _unitcod1, string _listtype1 = "GENERAL")
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_" + (_listtype1 == "GENERAL" ? "INDTHANARSLIST01" : "SURVEYMOUZALIST01"),
                parm01 = _rsnum1,
                parm02 = _unitcod1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForMapjsonInfoList(string _CompCode, string _rsnum1, string _unitcod1, string __shetnum1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_MOUJAGJSONDATA01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = __shetnum1
            };
            return pap1;
        }

        private DataSet GetmapjsonDataSetFromList2(string jsondata, string compcode, string unitcod, string rsnum, string shetnum)
        {
            string compressedJsonBase64 = CustomFunctions.StrCompress(jsondata);
            //string compressedJsonBase64 = Convert.ToBase64String(compressedJson);
            DataSet ds1 = new DataSet("dsJson");
            DataTable tbl1 = new DataTable("t");
            tbl1.Columns.Add("Ccod", typeof(string));
            tbl1.Columns.Add("Ucod", typeof(string));
            tbl1.Columns.Add("RsNum", typeof(string));
            tbl1.Columns.Add("ShtNum", typeof(string));
            tbl1.Columns.Add("fds", typeof(string));
            DataRow dr1 = tbl1.NewRow();
            dr1["Ccod"] = compcode;
            dr1["Ucod"] = unitcod;
            dr1["RsNum"] = rsnum;
            dr1["ShtNum"] = shetnum;
            dr1["fds"] = compressedJsonBase64;
            tbl1.Rows.Add(dr1);
            ds1.Tables.Add(tbl1);
            return ds1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForUpdateMapFilesInfo1(string _CompCode, string _MapDataList1, string _rsnum1, string _unitcod1, string _shetnum1)
        {
            DataSet _ds1 = this.GetmapjsonDataSetFromList2(_MapDataList1, _CompCode, _rsnum1, _unitcod1, _shetnum1);
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_UPDATE_GJSON_DATA01",
                parmJson1 = JsonConvert.SerializeObject(_ds1, Formatting.Indented),
                ds1nam = _ds1.DataSetName,
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _shetnum1

            };

            return pap1;
        }

      
        public CustomClasses.DlrsApiAccParms SetParamForUpdatePlotData(string _CompCode, List<CustomViewClasses.PlotDataListViewItem> _PlotDataList1,
            string _rsnum1, string _unitcod1, string _shetnum1, string _usrid1, string _usrses1, string _termid1, string _AddEdit1)
        {
            DataSet _ds1 = this.GetPlotDataSetFromList(_PlotDataList1);
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_UPDATE_PLOT_DATA01",
                parmJson1 = JsonConvert.SerializeObject(_ds1, Formatting.Indented),
                ds1nam = _ds1.DataSetName,
                //parmXml01 = _ds1,
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _shetnum1,
                parm04 = _usrid1,
                parm05 = _usrses1,
                parm06 = _termid1,
                parm10 = _AddEdit1
            };

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForUpdatesSinglePlotData(string _CompCode, string _rsnum1, string _unitcod1, string _shetnum1,
            string _pltnum1, string _tpltarea1, string _lucode1, string _AddEdit1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_UPDATE_PLOT_DATA02",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _shetnum1,
                parm04 = _pltnum1,
                parm05 = _tpltarea1,
                parm06 = _lucode1,
                parm10 = _AddEdit1
            };

            return pap1;
        }

        private DataSet GetPlotDataSetFromList(List<CustomViewClasses.PlotDataListViewItem> mapDataList1)
        {
            DataSet ds1 = new DataSet("dsPlot");
            DataTable tbl1 = new DataTable("t");
            tbl1.Columns.Add("n", typeof(string));
            tbl1.Columns.Add("a", typeof(string));
            tbl1.Columns.Add("u", typeof(string));
            foreach (CustomViewClasses.PlotDataListViewItem item in mapDataList1)
            {
                DataRow dr1 = tbl1.NewRow();
                dr1["n"] = item.pltnum.Trim();
                dr1["a"] = item.pltarea.Trim();
                dr1["u"] = item.lucode.Trim();
                tbl1.Rows.Add(dr1);
            }
            ds1.Tables.Add(tbl1);
            return ds1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForUpdateMapData(string _CompCode, List<CustomViewClasses.MapDataListViewItem> _MapDataList1,
            string _unitcod1, string _rsnum1, string _shetnum1, string _mapref1, string _mapurl1, string _usrid1, string _usrses1, string _termid1, string _AddEdit1)
        {
            //DataSet _ds1 = (_MapDataList1.Count == 0 ? null : this.GetMapDataSetFromList(_MapDataList1));
            DataSet _ds1 = this.GetMapDataSetFromList(_MapDataList1);
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_UPDATE_MAP_DATA01",
                parmJson1 = JsonConvert.SerializeObject(_ds1, Formatting.Indented),
                ds1nam = _ds1.DataSetName,
                //parmXml01 = _ds1,
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _shetnum1,
                parm04 = _mapref1,
                parm05 = _mapurl1,
                parm06 = _usrid1,
                parm07 = _usrses1,
                parm08 = _termid1,
                parm10 = _AddEdit1
            };

            return pap1;
        }

        private DataSet GetMapDataSetFromList(List<CustomViewClasses.MapDataListViewItem> mapDataList1)
        {
            DataSet ds1 = new DataSet("dsMap");
            DataTable tbl1 = new DataTable("t");
            tbl1.Columns.Add("i", typeof(string));
            tbl1.Columns.Add("x", typeof(string));
            tbl1.Columns.Add("y", typeof(string));
            tbl1.Columns.Add("z", typeof(string));
            tbl1.Columns.Add("e", typeof(string));
            foreach (CustomViewClasses.MapDataListViewItem item in mapDataList1)
            {
                DataRow dr1 = tbl1.NewRow();
                dr1["i"] = item.idnum;
                dr1["x"] = item.xindex;
                dr1["y"] = item.yindex;
                dr1["z"] = item.zindex;
                dr1["e"] = item.ecode;
                tbl1.Rows.Add(dr1);
            }
            ds1.Tables.Add(tbl1);
            return ds1;
        }

        private DataSet GetMapFilesInfoDataSetFromList(List<CustomViewClasses.MapFileListViewItem> mapDataList1)
        {
            DataSet ds1 = new DataSet("dsMfile");
            DataTable tbl1 = new DataTable("t");
            tbl1.Columns.Add("num", typeof(string));
            tbl1.Columns.Add("nam", typeof(string));
            tbl1.Columns.Add("typ", typeof(string));
            tbl1.Columns.Add("tcd", typeof(string));
            tbl1.Columns.Add("dsc", typeof(string));
            tbl1.Columns.Add("tim", typeof(string));
            foreach (CustomViewClasses.MapFileListViewItem item in mapDataList1)
            {
                DataRow dr1 = tbl1.NewRow();
                dr1["num"] = item.mapfilenum.Trim();
                dr1["nam"] = item.mapfilename.Trim();
                dr1["typ"] = item.mapfiletype.Trim();
                dr1["tcd"] = item.maptypecode.Trim();
                dr1["dsc"] = item.mapfiledesc.Trim();
                dr1["tim"] = item.mapfiletime.Trim();
                tbl1.Rows.Add(dr1);
            }
            ds1.Tables.Add(tbl1);

            return ds1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForUpdateMapFilesInfo(string _CompCode, List<CustomViewClasses.MapFileListViewItem> _MapDataList1,
      string _unitcod1, string _rsnum1, string _shetnum1, string _mapref1, string _mapurl1, string _usrid1, string _usrses1, string _termid1, string _AddEdit1)
        {
            DataSet _ds1 = this.GetMapFilesInfoDataSetFromList(_MapDataList1);
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_UPDATE_MAP_FILESINFO01",
                parmJson1 = JsonConvert.SerializeObject(_ds1, Formatting.Indented),
                ds1nam = _ds1.DataSetName,
                //parmXml01 = _ds1,
                parm01 = _unitcod1,
                parm02 = _rsnum1,
                parm03 = _shetnum1,
                parm04 = _mapref1,
                parm05 = _mapurl1,
                parm06 = _usrid1,
                parm07 = _usrses1,
                parm08 = _termid1,
                parm10 = _AddEdit1
            };

            return pap1;
        }


      


        #endregion  Map Related Information
        #region Survey Related Primary Information

        public CustomClasses.DlrsApiAccParms SetParamUpdateSurveyInf(string _CompCode, string _rsnum1, string _rsname1, string _rsdesc1, string _rsstatus1,
               string _usrid1, string _usrses1, string _termid1, string _addEdit1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_UPDATE_SURVEYINF01",
                parm01 = _rsnum1,
                parm02 = _rsname1,
                parm03 = _rsdesc1,
                parm04 = _rsstatus1,
                parm05 = _usrid1,
                parm06 = _usrses1,
                parm07 = _termid1,
                parm10 = _addEdit1
            };

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamUserDagWise(string _CompCode, string _01rsnum1, string _02unitcod1, string _03dagno1, string _04shetNo, string _05lscapplid1, string _06getdata) // 
        {

            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcName = "dbo_lsc.SP_LSC_REPORT_APPLICATION_01",
                ProcID = "LSC_CASE_USER_KHT_INF01",
                parm01 = _01rsnum1,
                parm02 = _02unitcod1,
                parm03 = _03dagno1,
                parm04 = _04shetNo,
                parm05 = _05lscapplid1,
                parm06 = _06getdata
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamUpdateMouzaSurveyInf(string _CompCode, string _rsnum1, string _unitcod1, string _startdat1, string _finishdat1,
             string _ursstatus1, string _remarks1, string _usrid1, string _usrses1, string _termid1, string _addEdit1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_UPDATE_SURVEYMOUZA01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _startdat1,
                parm04 = _finishdat1,
                parm05 = _ursstatus1,
                parm06 = _remarks1,
                parm07 = _usrid1,
                parm08 = _usrses1,
                parm09 = _termid1,
                parm10 = _addEdit1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForSurveyPrimaryInfo(string _CompCode, string _rsnum1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_SURVEYINFOLIST01",
                parm01 = _rsnum1
            };
            return pap1;
        }

        private DataSet GetUserKhatDataSetForUpdate(List<UserKhatListViewItem> _userKhatList1, string shetnums1, string entrylock1)
        {
            DataSet ds1 = new DataSet("dsUKht");
            DataTable tbl1 = new DataTable("t");
            tbl1.Columns.Add("khtnums", typeof(string));
            tbl1.Columns.Add("shetnums", typeof(string));
            tbl1.Columns.Add("entrylock", typeof(string));

            string khtnums1 = "";
            foreach (UserKhatListViewItem item in _userKhatList1)
                khtnums1 = khtnums1 + CustomFunctions.UnicodeNumBan2Eng(item.khtnumb.Trim()) + ",";

            if (khtnums1.Length == 0)
                return ds1;

            khtnums1 = khtnums1.Substring(0, khtnums1.Length - 1);
            DataRow dr1 = tbl1.NewRow();
            dr1["khtnums"] = khtnums1;
            dr1["shetnums"] = shetnums1;
            dr1["entrylock"] = entrylock1;
            tbl1.Rows.Add(dr1);
            ds1.Tables.Add(tbl1);
            return ds1;
        }


        public CustomClasses.DlrsApiAccParms SetParamUpdateKhatAssignInf(string _CompCode, string _rsnum1, string _unitcod1, string _khtstatus1, string _a2usrid1,
            List<CustomViewClasses.UserKhatListViewItem> _userKhatList1, string _shetnums1, string _entrylock1, string _usrid1, string _usrses1, string _termid1)
        {
            DataSet _ds1 = this.GetUserKhatDataSetForUpdate(_userKhatList1, _shetnums1, _entrylock1);
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_UPDATE_USRKHTASIGN01",
                parmJson1 = JsonConvert.SerializeObject(_ds1, Formatting.Indented),
                ds1nam = _ds1.DataSetName,
                //parmXml01 = _ds1,
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _khtstatus1,
                parm04 = _a2usrid1,
                parm05 = _usrid1,
                parm06 = _usrses1,
                parm07 = _termid1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamShowUserKhatianInfo(string _CompCode, string _rsnum1, string _unitcod1, string _khtstatus1, string _userid1 = "")
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_USERKHATIANLIST01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _khtstatus1,
                parm04 = _userid1,
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamShowcasepermissionInfo(string _CompCode, string _rsnum1, string _unitcod1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_USERAPPIANLIST03",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamShowUserKhatianInfo01(string _CompCode, string _rsnum1, string _unitcod1, string _userid1 = "")
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_USERAPPIANLIST02",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm04 = _userid1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamShowKhatianEntryProgressInfo(string _CompCode, string _rsnum1, string _unitcod1, string _khtstatus1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_MOUZAKHATENTRYLIST01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _khtstatus1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSearchKhatianInfo(string _CompCode, string _01rsnum1, string _02unitcod1 = "XXXXXX", string _03khatnum1 = "%",
            string _04khtstatus1 = "%", string _05owner1 = "%", string _06father1 = "%", string _07mother1 = "%", string _08spouse1 = "%", string _09nid1 = "%", string _10breg1 = "%",
            string _11addr1 = "%", string _12dagno1 = "%", string _13skhatnum1 = "%", string _14sdagno1 = "%", string _15csdagno1 = "%", string _16ltcode1 = "%",
            string _17phone01a = "%", string _18email01a = "%", string ReqSource1 = "DESKTOP") // "DESKTOP" or "PUBLIC"
        {
            // -- @Desc01 = Survey No, @Desc02 = Area Code, @Desc03 = Khatian No, @Desc04 = Khatina Status (বুঝারত স্তর), @Desc05 = Owner Name, @Desc06 = Father Name, @Desc07 = Mother Name
            //--@Desc08 = Spouse Name, @Desc09 = NID No, @Desc10 = Birth Reg No, @Desc11 = Address, @Desc12 = Dag No, @Desc13 = Sabek Khatian No, @Desc14 = Sabek Dag No, @Desc15 = C.S.Dag No., 
            //  @Desc16 = Land Type (LTCode), @Desc17 = Phone No
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_KHATSEARCH01" + (ReqSource1 == "PUBLIC" ? "WEB" : ""),
                parm01 = _01rsnum1,
                parm02 = _02unitcod1,
                parm03 = _03khatnum1,
                parm04 = _04khtstatus1,
                parm05 = _05owner1,
                parm06 = _06father1,
                parm07 = _07mother1,
                parm08 = _08spouse1,
                parm09 = _09nid1,
                parm10 = _10breg1,
                parm11 = _11addr1,
                parm12 = _12dagno1,
                parm13 = _13skhatnum1,
                parm14 = _14sdagno1,
                parm15 = _15csdagno1,
                parm16 = _16ltcode1,
                parm17 = _17phone01a,
                parm18 = _18email01a
            };
            return pap1;
        }

        private DataSet GetKhatDataSetForFinalUpdate(List<CustomReportClasses.RptKhatianList1> _khatList1)
        {
            DataSet ds1 = new DataSet("ds1");
            DataTable tbl1 = new DataTable("tbl1");
            tbl1.Columns.Add("kn", typeof(string));

            foreach (CustomReportClasses.RptKhatianList1 item in _khatList1)
            {
                DataRow dr1 = tbl1.NewRow();
                dr1["kn"] = item.khtnum.Trim();
                tbl1.Rows.Add(dr1);
            }
            ds1.Tables.Add(tbl1);
            return ds1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForKhatianFinalPublication(string _CompCode, string _rsnum1, string _unitcod1, List<CustomReportClasses.RptKhatianList1> _KhatList1)
        {
            DataSet _ds1 = this.GetKhatDataSetForFinalUpdate(_KhatList1);
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_FINALPUB_KHATIAN_INFO01",
                parmJson1 = JsonConvert.SerializeObject(_ds1, Formatting.Indented),
                ds1nam = _ds1.DataSetName,
                //parmXml01 = _ds1,
                parm01 = _rsnum1,
                parm02 = _unitcod1
            };
            return pap1;
        }

        #endregion  Survey Related Primary Information

        public CustomClasses.DlrsApiAccParms SetParamForUpdateSalesToken(string _CompCode, string _rsnum1, string _unitcod1, string _khtnum1, string _salqty1,
        string _salamt1, string _salrmrk1, string _usrid1, string _usrses1, string _termid1)
        {
            // -- [dbo_lis].[SP_LIS_ENTRY_KHATIAN_01] @ComCod = '4101', @ProcID = 'TOKEN_KHATIAN_SALES01', @Desc01 = '201901', @Desc02 = '010510094', @Desc03 = '2', 
            //  -- @Desc04 = '1', @Desc05 = '100.00', @Desc06 = 'Test Remarks', @Desc07 = '950100401001', @Desc08 = '760528', @Desc09 = 'ADITDEV6'

            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_TOKEN_KHATIAN_SALES01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _khtnum1,
                parm04 = _salqty1,
                parm05 = _salamt1,
                parm06 = _salrmrk1,
                parm07 = _usrid1,
                parm08 = _usrses1,
                parm09 = _termid1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForRetriveSalesTokenList(string _CompCode, string _rsnum1, string _unitcod1, string _token1,
            string _saldat1, string _saldat2, string _salstatus1 = "ACTIVE")
        {

            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_SALESTRANS01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _token1,
                parm04 = _saldat1,
                parm05 = _saldat2,
                parm06 = _salstatus1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamShowGazettedKhatianList(string _CompCode, string _rsnum1, string _unitcod1, string _shetnum1, string _submit1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_GAZKHATIANLIST01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _shetnum1,
                parm04 = _submit1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForUpdateKhatianHandover(string _CompCode, string _rsnum1, string _unitcod1, string _khtnum1,
            string _userid1, string _sealid1, string _userses1, string _termid1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_UPDATE_GAZETTED_KHATN01",
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm03 = _khtnum1,
                parm04 = _userid1,
                parm05 = _sealid1,
                parm06 = _userses1,
                parm07 = _termid1
            };
            return pap1;
        }
        public CustomClasses.DlrsApiAccParms setparaforinutatepayment(CustomClasses.PaymentRequest request, string Stoken, string khtprize = "100")
        {
            DataSet _ds1 = new DataSet("ds1");
            //DataSet _ds2 = new DataSet("ds2");
            DataTable tbl1 = new DataTable("tbl1");
            DataTable tbl2 = new DataTable("tbl2");


            // Define necessary columns based on Khatian model and customer
            tbl1.Columns.Add("unitcod", typeof(string));
            tbl1.Columns.Add("khtnum", typeof(string));
            tbl1.Columns.Add("comcod", typeof(string));
            tbl1.Columns.Add("rsnum", typeof(string));
            tbl1.Columns.Add("mouza", typeof(string));
            tbl1.Columns.Add("owner", typeof(string));
            tbl1.Columns.Add("division", typeof(string));
            tbl1.Columns.Add("district", typeof(string));
            tbl1.Columns.Add("upazila", typeof(string));
            tbl1.Columns.Add("survey", typeof(string));
            tbl2.Columns.Add("cust_name", typeof(string));
            tbl2.Columns.Add("cust_email", typeof(string));
            tbl2.Columns.Add("cust_phone", typeof(string));
            tbl2.Columns.Add("cust_nid", typeof(string));
            tbl2.Columns.Add("cust_dob", typeof(string));


            DataRow drCust = tbl2.NewRow();
            drCust["cust_name"] = request.Customer.CustName ?? "";
            drCust["cust_email"] = request.Customer.CustEmail ?? "";
            drCust["cust_phone"] = request.Customer.CustPhone ?? "";
            drCust["cust_nid"] = request.Customer.CustNid ?? "";
            drCust["cust_dob"] = request.Customer.CustDob.ToString("yyyy-MM-dd");

            int khatianCount = 0;  // Variable to track the number of Khatians
            decimal totalAmount = 0;  // Variable to calculate the total amount
            decimal parsedPrize = 0;// Variable to calculate the total amount
            bool isPrizeOkay = decimal.TryParse(khtprize, out parsedPrize);
            foreach (var item in request.KhatianList)
            {
                DataRow dr = tbl1.NewRow();
                dr["unitcod"] = item.unitcod ?? "";
                dr["khtnum"] = CustomFunctions.UnicodeNumBan2Eng(item.KhtNum ?? "");
                dr["comcod"] = item.comcod ?? "";
                dr["rsnum"] = item.rsnum ?? "";
                dr["mouza"] = item.Mouza ?? "";
                dr["owner"] = item.Owner ?? "";
                dr["division"] = item.Division ?? "";
                dr["district"] = item.District ?? "";
                dr["upazila"] = item.Upazila ?? "";
                dr["survey"] = item.Survey ?? "";
                tbl1.Rows.Add(dr);
                khatianCount++;
                totalAmount += parsedPrize; //100
            }

            tbl2.Rows.Add(drCust);
            _ds1.Tables.Add(tbl1);
            _ds1.Tables.Add(tbl2);
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = "0000",
                ProcID = "KEY_SYS_KHATSELL01",
                parm01 = "INITIATE",
                parmJson1 = JsonConvert.SerializeObject(_ds1, Formatting.Indented),
                ds1nam = _ds1.DataSetName,
                parm06 = totalAmount.ToString(),
                parm07 = Stoken,
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms setparaforfinalpaymentpayment(string transactionId, string token, CustomClasses.PaymentTokenResponse responsebody)
        {
            DataSet ds1 = new DataSet("ds1");
            DataTable tbl1 = new DataTable("tbl1");
            tbl1.Columns.Add("secure_token", typeof(string));
            tbl1.Columns.Add("token_exp_time", typeof(string));
            tbl1.Columns.Add("msg_code", typeof(string));
            tbl1.Columns.Add("msg_det", typeof(string));
            tbl1.Columns.Add("ack_tstamp", typeof(string));

            DataRow row1 = tbl1.NewRow();
            row1["secure_token"] = responsebody.secure_token ?? "";
            row1["token_exp_time"] = responsebody.token_exp_time ?? "";
            row1["msg_code"] = responsebody.msg_code ?? "";
            row1["msg_det"] = responsebody.msg_det ?? "";
            row1["ack_tstamp"] = responsebody.ack_tstamp ?? "";
            tbl1.Rows.Add(row1);
            ds1.Tables.Add(tbl1);
            var pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = "0000",
                ProcID = "KEY_SYS_KHATSELL01", // use your preferred ProcID
                parm01 = transactionId,
                parmJson1 = JsonConvert.SerializeObject(ds1, Formatting.Indented),
                ds1nam = ds1.DataSetName
            };

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms Setboundary(string _CompCode, string _unitcod1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_SYS_MAP_BOUNDARY01",
                parm01 = _unitcod1,

            };
            return pap1;
        }
        public CustomClasses.DlrsApiAccParms GetTransinfo(string transid)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = "0000",
                ProcID = "KEY_SYS_KHATSELL_INF01",
                parm01 = transid,

            };
            return pap1;
        }
        public CustomClasses.DlrsApiAccParms SetParamforgetTransInfo(string _CompCode)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_SYS_KHATSELL_ALL_INF01",
            };
            return pap1;
        }



    }
}
