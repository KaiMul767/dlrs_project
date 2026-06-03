using Dlrs00EntityLib;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dlrs06AppUil
{
    [Serializable]
    public class uimLscCase3031
    {

        public CustomClasses.DlrsApiAccParms SaveTransactionInfoWebCase(string transactionId, string token, CustomClasses.PaymentTokenResponse responsebody)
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
                ProcID = "KEY_SYS_CASEPAY_INITIATE", // use your preferred ProcID
                parm01 = transactionId,
                parmJson1 = JsonConvert.SerializeObject(ds1, Formatting.Indented),
                ds1nam = ds1.DataSetName
            };

            return pap1;

        }


        public CustomClasses.DlrsApiAccParms SetParamLscUpdatePublicUser(string CompCode, string pubusrid1a, DataSet pubusrds1a)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_NEW_USER_REG_01";
            pap1.parmJson1 = JsonConvert.SerializeObject(pubusrds1a, Formatting.Indented);
            pap1.ds1nam = pubusrds1a.DataSetName;
            //pap1.parmXml01 = logdata1a;
            pap1.parm01 = pubusrid1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscPubid(string pubid)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_LSC_GET_PUBUINF";
            pap1.parm01 = pubid;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamTransactionInfo(string transactionId)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_LSC_PAYMENT_ALL_INFO";
            pap1.parm01 = transactionId;
            return pap1;
        }

        //new add for web (Rayhanss)
        public CustomClasses.DlrsApiAccParms SetParamLscApplicationList(string ComCode, string unitcod1a = "", string CaseType1a = "",
              string DateFrom1a = "01-Jun-2024", string DateTo1a = "30-Jun-2030", string Status1a = "অনুমোদিত আবেদন", string shetnum01 = "")
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = ComCode;
            pap1.ProcID = "KEY_LSC_APPLICATION_LIST01";
            pap1.parm01 = unitcod1a;
            pap1.parm02 = CaseType1a;
            pap1.parm03 = DateFrom1a;
            pap1.parm04 = DateTo1a;
            pap1.parm05 = Status1a;
            pap1.parm06 = shetnum01;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms setverifydate(string CompCode, string unitcode, string casetype, string date)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_APPLICATION_DEADLINE";
            pap1.parm01 = unitcode;
            pap1.parm02 = casetype;
            pap1.parm03 = date;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamInfoForPubDelete(string CompCode, string usrnid)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_DELETE_PUB";
            pap1.parm01 = usrnid;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamUserRegAttemptInfo(string CompCode, string usrnid)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_USER_REG_CHECK";
            pap1.parm01 = $"usrnid = N'{usrnid}'";
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForPlotDataSheet1(string _txtid)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ProcID = "KEY_READSPKTOTXT01",
                parm12 = _txtid
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscUpdateCaseApplication(string CompCode, string lscapplid1a, string applydat1a, DataSet applyds1a)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_UPDATE_APPLYINFO01";
            pap1.parmJson1 = JsonConvert.SerializeObject(applyds1a, Formatting.Indented);
            pap1.ds1nam = applyds1a.DataSetName;
            //pap1.parmXml01 = logdata1a;
            pap1.parm01 = lscapplid1a;
            pap1.parm02 = applydat1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamEntryPaymentRecord(string trid, DataSet dataSet)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_LSC_PAYMENTGATEWAY_RESPONCE";
            pap1.parm01 = trid; // Transaction ID
            pap1.parmJson1 = JsonConvert.SerializeObject(dataSet, Formatting.Indented); // Serialize DataSet to JSON
            pap1.ds1nam = dataSet.DataSetName; // Set the DataSet name
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscUpdateCaseApplicationHearState(string CompCode, string lscapplid1a, string applydat1a, DataSet applyds1a)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_UPDATE_APPLYINFO02";
            pap1.parmJson1 = JsonConvert.SerializeObject(applyds1a, Formatting.Indented);
            pap1.ds1nam = applyds1a.DataSetName;
            //pap1.parmXml01 = logdata1a;
            pap1.parm01 = lscapplid1a;
            pap1.parm02 = applydat1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscCaseIndividualNoticeList(string CompCode, string lscapplid1a = "XXXXXXXX", string lscntcid1a = "")
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_INDV_APPLICATION_LIST01";
            pap1.parm01 = lscapplid1a;
            pap1.parm02 = lscntcid1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscCaseApplicationList(string CompCode, string unitcod1a = "", string CaseType1a = "",
               string DateFrom1a = "01-Jun-2024", string DateTo1a = "30-Jun-2024", string Status1a = "আবেদন সম্পন্ন", string shetnum01 = "", string _dag = "")
        {
            //dbo_lsc.SP_LSC_REPORT_APPLICATION_01 @ComCod='4105', @ProcID = 'LSC_APPLICATION_LIST01', @Desc01 = '010510109', @Desc02 = 'OBJ', @Desc03 = '01-Jun-2024', @Desc04 = '25-Jun-2024'
            //dbo_lsc.SP_LSC_REPORT_APPLICATION_01 @ComCod = '4105', @ProcID = 'LSC_APPLICATION_LIST01', @Desc01 = '', @Desc02 = '', @Desc03 = '01-Jun-2024', @Desc04 = '25-Jun-2024'
            //
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_APPLICATION_LIST01";
            pap1.parm01 = unitcod1a;
            pap1.parm02 = CaseType1a;
            pap1.parm03 = DateFrom1a;
            pap1.parm04 = DateTo1a;
            pap1.parm05 = Status1a;
            pap1.parm06 = shetnum01;
            pap1.parm07 = _dag;

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetAllRegister01(string CompCode, string unitcod1a = "")
        {
            //dbo_lsc.SP_LSC_REPORT_APPLICATION_01 @ComCod='4105', @ProcID = 'LSC_APPLICATION_LIST01', @Desc01 = '010510109', @Desc02 = 'OBJ', @Desc03 = '01-Jun-2024', @Desc04 = '25-Jun-2024'
            //dbo_lsc.SP_LSC_REPORT_APPLICATION_01 @ComCod = '4105', @ProcID = 'LSC_APPLICATION_LIST01', @Desc01 = '', @Desc02 = '', @Desc03 = '01-Jun-2024', @Desc04 = '25-Jun-2024'
            //
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_APPLICATION_REGISTER_RPORT01";
            pap1.parm01 = unitcod1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms CaseMouzaParmDate(string CompCode, string unitcod1a = "", string casetype = "")
        {
            //dbo_lsc.SP_LSC_REPORT_APPLICATION_01 @ComCod='4105', @ProcID = 'LSC_APPLICATION_LIST01', @Desc01 = '010510109', @Desc02 = 'OBJ', @Desc03 = '01-Jun-2024', @Desc04 = '25-Jun-2024'
            //dbo_lsc.SP_LSC_REPORT_APPLICATION_01 @ComCod = '4105', @ProcID = 'LSC_APPLICATION_LIST01', @Desc01 = '', @Desc02 = '', @Desc03 = '01-Jun-2024', @Desc04 = '25-Jun-2024'
            //
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_RETRIEVE_ALL_MOUZA";
            pap1.parm01 = unitcod1a;
            pap1.parm02 = casetype;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms CaseMouzaParmDateinsert(string CompCode, string unitcod1a = "", string casetype_ = "", string startdt_ = "", string endt_ = "", string extdt_ = "", string allocatedby_ = "", string extendby_ = "", string alocateto = "")
        {
            //dbo_lsc.SP_LSC_REPORT_APPLICATION_01 @ComCod='4105', @ProcID = 'LSC_APPLICATION_LIST01', @Desc01 = '010510109', @Desc02 = 'OBJ', @Desc03 = '01-Jun-2024', @Desc04 = '25-Jun-2024'
            //dbo_lsc.SP_LSC_REPORT_APPLICATION_01 @ComCod = '4105', @ProcID = 'LSC_APPLICATION_LIST01', @Desc01 = '', @Desc02 = '', @Desc03 = '01-Jun-2024', @Desc04 = '25-Jun-2024'
            //
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_ALLOCATE_CASEDATE";
            pap1.parm01 = unitcod1a;
            pap1.parm02 = casetype_;
            pap1.parm03 = startdt_;
            pap1.parm04 = endt_;
            pap1.parm05 = extdt_;
            pap1.parm06 = allocatedby_;
            pap1.parm07 = extendby_;
            pap1.parm08 = alocateto;

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscCaseApplicationListforhear(string CompCode, string lsappid_ = "")
        {
            //dbo_lsc.SP_LSC_REPORT_APPLICATION_01 @ComCod='4105', @ProcID = 'LSC_APPLICATION_LIST01', @Desc01 = '010510109', @Desc02 = 'OBJ', @Desc03 = '01-Jun-2024', @Desc04 = '25-Jun-2024'
            //dbo_lsc.SP_LSC_REPORT_APPLICATION_01 @ComCod = '4105', @ProcID = 'LSC_APPLICATION_LIST01', @Desc01 = '', @Desc02 = '', @Desc03 = '01-Jun-2024', @Desc04 = '25-Jun-2024'
            //
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_INDV_APPLICATION_LIST02";
            pap1.parm01 = lsappid_;

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscCaseApplicationListwithoutdag(string CompCode, string unitcod1a = "", string CaseType1a = "",
            string DateFrom1a = "01-Jun-2024", string DateTo1a = "30-Jun-2024", string Status1a = "")
        {
            //dbo_lsc.SP_LSC_REPORT_APPLICATION_01 @ComCod='4105', @ProcID = 'LSC_APPLICATION_LIST01', @Desc01 = '010510109', @Desc02 = 'OBJ', @Desc03 = '01-Jun-2024', @Desc04 = '25-Jun-2024'
            //dbo_lsc.SP_LSC_REPORT_APPLICATION_01 @ComCod = '4105', @ProcID = 'LSC_APPLICATION_LIST01', @Desc01 = '', @Desc02 = '', @Desc03 = '01-Jun-2024', @Desc04 = '25-Jun-2024'
            //
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_APPNOTICE_LIST01";
            pap1.parm01 = unitcod1a;
            pap1.parm02 = CaseType1a;
            pap1.parm03 = DateFrom1a;
            pap1.parm04 = DateTo1a;
            pap1.parm05 = Status1a;

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscIndivCaseApplicationInfo(string CompCode, string unitcod1a = "", string lscapplid1a = "", string pubusrid1a = "")
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_INDV_APPLICATION01";
            pap1.parm01 = unitcod1a;
            pap1.parm02 = lscapplid1a;
            //pap1.parm03 = pubusrid1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamForPayment(string CompCode, string trmid = "")
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_PAYMENT_ALL_INFO";
            pap1.parm01 = trmid;

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscUpdateCaseNoticeInfo(string CompCode, string lscapplid1a, string lscntcid1a = "",
            string lscntcdat1a = "01-Jan-1900", DataSet noticeds1a = null)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_UPDATE_NOTICEINFO01";
            pap1.parmJson1 = JsonConvert.SerializeObject(noticeds1a, Formatting.Indented);
            pap1.ds1nam = noticeds1a.DataSetName;
            //pap1.parmXml01 = logdata1a;
            pap1.parm01 = lscapplid1a;
            pap1.parm02 = lscntcid1a;
            pap1.parm03 = lscntcdat1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamnoticeUpdateMobileSMSLog(string CompCode, string msgbyid1a, string msgses1a, string msgtrm1a,
                  string msgsendto1a, string msgref1a, string msgbody1a, string msgapires1a, string msgstatus1a)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_UPDATE_SENDSMSLOGS01";
            pap1.parm01 = msgbyid1a;
            pap1.parm02 = msgses1a;
            pap1.parm03 = msgtrm1a;
            pap1.parm04 = msgsendto1a;
            pap1.parm05 = msgref1a;
            pap1.parm06 = msgbody1a;
            pap1.parm07 = msgapires1a;
            pap1.parm08 = msgstatus1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscCaseNoticeList(string CompCode, string lscapplid1a = "XXXXXXXX", string lscntcid1a = "",
            string DateFrom1a = "01-Jun-2024", string DateTo1a = "30-Jun-2024")
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_NOTICE_LIST01";
            pap1.parm01 = lscapplid1a;
            pap1.parm02 = lscntcid1a;
            pap1.parm03 = DateFrom1a;
            pap1.parm04 = DateTo1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscCaseNoticeListnew01(string unitcod_ = "", string DateFrom1a = "01-Jun-2024", string DateTo1a = "30-Jun-2024")
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_LSC_NOTICE_LIST01";
            pap1.parm01 = unitcod_;
            pap1.parm03 = DateFrom1a;
            pap1.parm04 = DateTo1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscCaseReadyHearingListnew01(string unitcod_ = "", string shetnum_ = "%", string DateFrom1a = "01-Jun-2024", string DateTo1a = "30-Jun-2024")
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_LSC_NOTICE_LIST02";
            pap1.parm01 = unitcod_;
            pap1.parm02 = shetnum_;
            pap1.parm03 = DateFrom1a;
            pap1.parm04 = DateTo1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamUpdatePaymentStatus(string transactionId)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_LSC_UPDATE_PAYMENT_STATUS";
            pap1.parm01 = transactionId;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscCaseIndividualNotice(string CompCode, string lscapplid1a = "XXXXXXXX", string lscntcid1a = "")
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_INDV_NOTICE_INF01";
            pap1.parm01 = lscapplid1a;
            pap1.parm02 = lscntcid1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscUpdateCaseHearingInfo(string CompCode, string lscapplid1a, string lschearid1a = "",
           string heardat1a = "01-Jan-1900", DataSet hearingds1a = null)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_UPDATE_HEARINGINFO01";
            pap1.parmJson1 = JsonConvert.SerializeObject(hearingds1a, Formatting.Indented);
            pap1.ds1nam = hearingds1a.DataSetName;
            //pap1.parmXml01 = logdata1a;
            pap1.parm01 = lscapplid1a;
            pap1.parm02 = lschearid1a;
            pap1.parm03 = heardat1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscUpdateCaseHearingInfo01(string CompCode, string lscapplid1a, string lschearid1a = "",
          string heardat1a = "01-Jan-1900", DataSet hearingds1a = null)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_UPDATE_HEARINGINFO02";
            pap1.parmJson1 = JsonConvert.SerializeObject(hearingds1a, Formatting.Indented);
            pap1.ds1nam = hearingds1a.DataSetName;
            //pap1.parmXml01 = logdata1a;
            pap1.parm01 = lscapplid1a;
            pap1.parm02 = lschearid1a;
            pap1.parm03 = heardat1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscCaseRetriveHearinf(string unitcod_ = "XXXXXXXX", string shetnum_ = "", string datefrom01 = "", string dateto01 = "")
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_LSC_HEARING_LIST01";
            pap1.parm01 = unitcod_;
            pap1.parm02 = shetnum_;
            pap1.parm03 = datefrom01;
            pap1.parm04 = dateto01;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscCaseRetriveHearinf01(string lscapplid_)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_LSC_HEARING_REPORT";
            pap1.parm01 = lscapplid_;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscGetAllhearinfo(string CompCode, string lsappid_ = "")
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_LAST_HEARING_INFO";
            pap1.parm01 = lsappid_;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscCaseRetriveHearinfFromHearingstat(string comcode, string unitcod_ = "XXXXXXXX")
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = comcode;
            pap1.ProcID = "KEY_LSC_APPLICATION_LIST04";
            pap1.parm01 = unitcod_;

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscCaseIndivisualRetriveHearinf(string CompCode, string lsapplyid1a = "XXXXXXXX", string lschearid = "")
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_INDV_HEARING_INF01";
            pap1.parm01 = lsapplyid1a;
            pap1.parm02 = lschearid;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamProgressInfo01(string comcode, string startdate, string enddate, string filterlevel)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_LSC_CASE_PROGRESS_INF01";
            pap1.ComCod = comcode;
            pap1.parm01 = startdate;
            pap1.parm02 = enddate;
            pap1.parm03 = filterlevel;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamTotalCaseInfo(string comcode, string unitcode, string casetype)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_LSC_TOTAL_CASE_LIST01";
            pap1.parm01 = comcode;
            pap1.parm02 = unitcode;
            pap1.parm03 = casetype;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamTotalOwnerInfo(string unitcode, string casetype)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_LSC_CASE_ALL_OWNER_LIST01";
            pap1.parm01 = unitcode;
            pap1.parm02 = casetype;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms setinsertspktext(string _spctxt)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_UPDATESPKTOTXT";
            pap1.parm11 = _spctxt;
            return pap1;
        }

        private DataSet GetUserpermitDataSetForUpdate(List<CustomReportClasses.ReportCaseApplication> _userKhatList1)
        {
            DataSet ds1 = new DataSet("dsApp");
            DataTable tbl1 = new DataTable("t");
            tbl1.Columns.Add("aid", typeof(string));
            tbl1.Columns.Add("bid", typeof(string));
            StringBuilder lsapplid = new StringBuilder();

            string fixedBaseId = "";
            foreach (CustomReportClasses.ReportCaseApplication item in _userKhatList1)
            {
                string lscapplid = item.lscapplid.Trim();
                if (lscapplid.Length >= 10)
                {
                    lsapplid.Append(lscapplid.Substring(lscapplid.Length - 10) + ",");
                    if (string.IsNullOrEmpty(fixedBaseId))
                    {
                        fixedBaseId = lscapplid.Substring(0, lscapplid.Length - 10);
                    }
                }
                else
                {
                    lsapplid.Append(lscapplid + ",");
                }
            }
            if (lsapplid.Length > 0)
                lsapplid.Length--;

            if (fixedBaseId.Length > 0)
            {
                fixedBaseId = fixedBaseId;
            }

            DataRow dr1 = tbl1.NewRow();
            dr1["aid"] = lsapplid.ToString();
            dr1["bid"] = fixedBaseId;
            tbl1.Rows.Add(dr1);
            ds1.Tables.Add(tbl1);
            return ds1;
        }

        public CustomClasses.DlrsApiAccParms SetParamUpdateAPPLICATIONAssignInf(string _CompCode, string _rsnum1, string _unitcod1, string _a2usrid1, string _permstage, List<CustomReportClasses.ReportCaseApplication> _userKhatList1,
           string _usrid1, string _usrses1, string _termid1, string _plotRange, int _activestutus)
        {
            DataSet _ds1 = this.GetUserpermitDataSetForUpdate(_userKhatList1);
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_UPDATEUSERPERMISSION02",
                parmJson1 = JsonConvert.SerializeObject(_ds1, Formatting.Indented),
                ds1nam = _ds1.DataSetName,
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm04 = _a2usrid1,
                parm05 = _usrid1,
                parm06 = _usrses1,
                parm07 = _termid1,
                parm08 = _permstage,
                parm09 = _plotRange,
                parm10 = _activestutus.ToString(),
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamDeleteRemainingData(string _CompCode, string _rsnum1, string _unitcod1, string _usrid1, string _usrses1, string _termid1, string _permstg, List<string> _savedA2usrid)
        {
            DataSet _ds1 = new DataSet("dsApp");
            DataTable tbl1 = new DataTable("t");
            tbl1.Columns.Add("a2usrid", typeof(string));
            foreach (var a2usrid in _savedA2usrid)
            {
                DataRow dr1 = tbl1.NewRow();
                dr1["a2usrid"] = a2usrid;
                tbl1.Rows.Add(dr1);
            }
            _ds1.Tables.Add(tbl1);

            CustomClasses.DlrsApiAccParms papDelete = new CustomClasses.DlrsApiAccParms
            {
                ComCod = _CompCode,
                ProcID = "KEY_DELETE_REMAINING_DATA",
                parmJson1 = JsonConvert.SerializeObject(_ds1, Formatting.Indented),
                ds1nam = _ds1.DataSetName,
                parm01 = _rsnum1,
                parm02 = _unitcod1,
                parm05 = _usrid1,
                parm06 = _usrses1,
                parm07 = _termid1,
                parm08 = _permstg
            };
            return papDelete;
        }

        public CustomClasses.DlrsApiAccParms SetParamLscCaseApplicationList02(string CompCode, string unitcod1a = "", string Status1a = "")
        {
            //dbo_lsc.SP_LSC_REPORT_APPLICATION_01 @ComCod='4105', @ProcID = 'LSC_APPLICATION_LIST01', @Desc01 = '010510109', @Desc02 = 'OBJ', @Desc03 = '01-Jun-2024', @Desc04 = '25-Jun-2024'
            //dbo_lsc.SP_LSC_REPORT_APPLICATION_01 @ComCod = '4105', @ProcID = 'LSC_APPLICATION_LIST01', @Desc01 = '', @Desc02 = '', @Desc03 = '01-Jun-2024', @Desc04 = '25-Jun-2024'
            //
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_LSC_APPLICATION_LIST02";
            pap1.parm01 = unitcod1a;
            pap1.parm05 = Status1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms FetchUserAuth(string compcode, string nid, string Password)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_USERLOGINACT01";
            pap1.ComCod = compcode;
            pap1.parm01 = nid;
            //pap1.parm03 = Password;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms FetchUserAuth(string nid, string Password)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_USERLOGINACT01";
            pap1.parm01 = nid;
            //pap1.parm03 = Password;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms OtpValidation(string pubID, string otp)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_LSC_SAVE_OTP";
            pap1.parm01 = pubID;
            pap1.parm02 = otp;

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms UpdateUserPass(string pubID, string pass)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_LSC_UPDATE_PASS";
            pap1.parm01 = pubID;
            pap1.parm02 = pass;

            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SaveMessage(string pubID, string mobilenum, string pubName, string fullmsg, string apiresponse, string apistatus)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_LSC_SAVE_PUB_SMS";
            pap1.parm01 = pubID;
            pap1.parm04 = mobilenum;
            pap1.parm05 = pubName;
            pap1.parm06 = fullmsg;
            pap1.parm07 = apiresponse;
            pap1.parm08 = apistatus;
            return pap1;
        }






        public CustomClasses.DlrsApiAccParms setParamInitiatateCasePayment(CustomClasses.PublicUserInfo user, CustomClasses.PaymentRequestModel request, string token)
        {
            DataSet _ds1 = new DataSet("ds1");
            //DataSet _ds2 = new DataSet("ds2");
            DataTable tbl1 = new DataTable("tbl1");
            // DataTable tbl2 = new DataTable("tbl2");



            tbl1.Columns.Add("cust_name", typeof(string));
            tbl1.Columns.Add("cust_email", typeof(string));
            tbl1.Columns.Add("cust_phone", typeof(string));
            tbl1.Columns.Add("cust_nid", typeof(string));
            tbl1.Columns.Add("cust_id", typeof(string));


            DataRow drCust = tbl1.NewRow();
            drCust["cust_id"] = user.usrnid ?? "";
            drCust["cust_name"] = user.usrname ?? "";
            drCust["cust_email"] = user.useremail ?? "";
            drCust["cust_phone"] = user.usrphone ?? "";
            drCust["cust_nid"] = user.usrnid ?? "";


            tbl1.Rows.Add(drCust);
            _ds1.Tables.Add(tbl1);

            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = "0000",
                ProcID = "KEY_SYS_CASEPAY_INITIATE",
                parm01 = "INITIATE",
                parmJson1 = JsonConvert.SerializeObject(_ds1, Formatting.Indented),
                ds1nam = _ds1.DataSetName,
                parm06 = request.Amount.ToString(),
                parm07 = token,
            };
            return pap1;
        }



        public CustomClasses.DlrsApiAccParms GetcaseTransinfo(string transid)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ProcID = "KEY_SYS_CASEPAY_INFO",
                parm01 = transid,

            };
            return pap1;
        }





    }
}
