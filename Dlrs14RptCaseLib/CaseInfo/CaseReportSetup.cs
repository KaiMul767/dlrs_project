using Dlrs00EntityLib;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Dlrs14RptCaseLib.CaseInfo
{
    public class CaseReportSetup
    {
        public static async Task<LocalReport> GetLocalReport(string RptName, Object RptDataSet, Object RptDataSet2, Object UserDataset)
        {
            var assamblyPath = Assembly.GetExecutingAssembly().Location;// Assembly.GetExecutingAssembly().CodeBase;
            Assembly assembly1 = Assembly.LoadFrom(assamblyPath);
            //            Assembly assembly1 = Assembly.LoadFrom("LandSurveyRpt.dll");
            var abc = assembly1.GetManifestResourceNames();
            //Stream stream1 = assembly1.GetManifestResourceStream("LandSurveyRpt." + RptName + ".rdlc");
            Stream? stream1 = assembly1.GetManifestResourceStream("Dlrs14RptCaseLib." + RptName + ".rdlc");
            LocalReport Rpt1a = new LocalReport();
            Rpt1a.DisplayName = RptName;
            Rpt1a.LoadReportDefinition(stream1);
            Rpt1a.DataSources.Clear();

            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            if (list3 != null)
            {
                Rpt1a.SetParameters(new ReportParameter("ParmCompNam1", list3[0].RptCompName));
                Rpt1a.SetParameters(new ReportParameter("ParmFooter1", list3[0].RptFooter1));
            }
            else
            {
                Rpt1a.SetParameters(new ReportParameter("ParmCompNam1", "Department of Land Record & Survey"));
                Rpt1a.SetParameters(new ReportParameter("ParmFooter1", "Print Source: TerminalID, UserID, Session, Print Date & Time"));
            }

            switch (Rpt1a.DisplayName.Trim())
            {
                case "CaseInfo.RptObjection1":
                case "CaseInfo.RptApilForm": Rpt1a = await SetCase_RptObjection1(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "CaseInfo.RptObjectionNotice1": Rpt1a = await SetCase_RptObjectionNotice1(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "CaseInfo.RptAplNotice1": Rpt1a = await SetCase_RptAplNotice1(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "CaseInfo.RptCourtFeeReg1": Rpt1a = await SetCase_RptCourtFeeReg1(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "CaseInfo.RptGenRegister1": Rpt1a = await SetCase_RptGenRegister1(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "CaseInfo.RptOrderLetter1":
                case "CaseInfo.RptapilOrderLetter2": Rpt1a = await SetCase_RptOrderLetter1(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "CaseInfo.RptTransactions": Rpt1a = await SetCase_RptTransactions(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "CaseInfo.RptMoujaOwariReg": Rpt1a = await SetCase_RptMoujaOwariReg(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "CaseInfo.RptTransactionsCaseApply": Rpt1a = await SetCase_RptTransactionsCaseApply(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "CaseInfo.RptObjectDraft": Rpt1a = await SetCaseDraft(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "CaseInfo.RptTransactionsNew": Rpt1a = await SetCase_RptTransactionsNew(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
            }
            Rpt1a.Refresh();
            return await Task.FromResult(Rpt1a);
            //return Rpt1a;
        }


        private static async Task<LocalReport> SetCase_RptOrderLetter1(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            List<Object> lstMain = (List<Object>)RptDataSet;
            var ls1 = (List<CustomClasses.LscHearingModel>)lstMain[0];
            var ls2 = (List<CustomClasses.LscNoticDetail>)lstMain[1];
            var ls3 = (List<CustomClasses.LscHearDetail>)lstMain[2];

            if (list3 != null && list3.Count > 1)
            {
                var printSrc = list3[0];
                var reportParams = list3[1];
                Rpt1a.SetParameters(new ReportParameter("ParmCompNam1", printSrc.RptCompName));
                Rpt1a.SetParameters(new ReportParameter("ParmFooter1", printSrc.RptFooter1));
                Rpt1a.SetParameters(new ReportParameter("ParmFromDate1", reportParams.RptParVal4 ?? string.Empty));
                Rpt1a.SetParameters(new ReportParameter("ParmToDate1", reportParams.RptParVal5 ?? string.Empty));
                Rpt1a.SetParameters(new ReportParameter("ParmFromDate2", reportParams.RptParVal6 ?? string.Empty));
                Rpt1a.SetParameters(new ReportParameter("ParmCity1", reportParams.RptParVal3 ?? string.Empty));
                Rpt1a.SetParameters(new ReportParameter("ParmYear1", reportParams.RptParVal9 ?? DateTime.Now.Year.ToString()));
                Rpt1a.SetParameters(new ReportParameter("ParmDist1", reportParams.RptParVal3 ?? string.Empty));
                Rpt1a.SetParameters(new ReportParameter("ParmOrderFormNo1", reportParams.RptParVal7 ?? string.Empty));
                Rpt1a.DataSources.Clear();
                Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", ls1));
                Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", ls2));
                Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet3", ls3));
            }

            else
            {
                MessageBox.Show("Warning: Report data is null or empty");
            }

            return await Task.FromResult(Rpt1a);
        }


        private static async Task<LocalReport> SetCase_RptMoujaOwariReg(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {

            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("RptMouza1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParmJlNo", list3[0].RptParVal2));
            Rpt1a.SetParameters(new ReportParameter("Rptjila1", list3[0].RptParVal3));
            Rpt1a.SetParameters(new ReportParameter("ParmThana1", list3[0].RptParVal4));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.ReportCaseApplication>)RptDataSet ?? new List<CustomReportClasses.ReportCaseApplication>()));
            return await Task.FromResult(Rpt1a);

        }



        private static async Task<LocalReport> SetCase_RptObjection1(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            List<CustomReportClasses.ReportGeneralInfo> list3 = (List<CustomReportClasses.ReportGeneralInfo>)RptDataSet2;
            List<Object> lstMain = (List<Object>)RptDataSet;
            var ls1 = (List<CustomClasses.lsc_apply00>)lstMain[0];
            var ls2 = (List<CustomClasses.lsc_apply01>)lstMain[1];
            var ls3 = (List<CustomClasses.lsc_apply01>)lstMain[2];

            Rpt1a.SetParameters(new ReportParameter("RptMouza1", list3[0].RptParVal1 ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("RptThana1", list3[0].RptParVal2 ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("RptJela", list3[0].RptParVal3 ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("RptDate1", CustomFunctions.DateToBangla(DateTime.Now.ToString("dd/MMM/yyyy"))));
            Rpt1a.SetParameters(new ReportParameter("RptJLNo1", list3[0].RptParVal4 ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("RptGRNo1", list3[0].RptParVal5 ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("RptApplId1", list3[0].RptParVal6 ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("RptSheetNo", list3[0].RptParVal7 ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("RptDagNo", list3[0].RptParVal8 ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("RptKhtnum", list3[0].RptParVal9 ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("Rptskhtnum", list3[0].RptParVal10 ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("Rptofficer1", list3[0].RptParVal13 ?? string.Empty));
            Rpt1a.SetParameters(new ReportParameter("parmUserName", list3[0].RptParVal14 ?? string.Empty));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", ls1));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", ls2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet3", ls3));
            return await Task.FromResult<LocalReport>(Rpt1a);
        }

        private static async Task<LocalReport> SetCase_RptCourtFeeReg1(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParmDis1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParmThana1", list3[0].RptParVal2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.ReportCaseApplication>)RptDataSet ?? new List<CustomReportClasses.ReportCaseApplication>()));
            return await Task.FromResult(Rpt1a);
        }

        private static async Task<LocalReport> SetCase_RptGenRegister1(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("RptMouza1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParmJlNo", list3[0].RptParVal2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.ReportCaseApplication>)RptDataSet ?? new List<CustomReportClasses.ReportCaseApplication>()));
            return await Task.FromResult(Rpt1a);
        }

        #region objection Notice
        private static async Task<LocalReport> SetCase_RptObjectionNotice1(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            List<Object> lstMain = (List<Object>)RptDataSet;
            var ht1 = (Hashtable)lstMain[0];
            var aptList = (List<CustomClasses.lsc_apply01>)lstMain[1];
            var bkhList = (List<CustomClasses.lsc_apply01>)lstMain[2];
            var parameters = new List<ReportParameter>
{
    new ReportParameter("ParmMouza1", ht1["Mouza"]?.ToString() ?? string.Empty),
    new ReportParameter("ParmJlNo1", ht1["JlNo"]?.ToString() ?? string.Empty),
    new ReportParameter("ParmDist1", ht1["Dist"]?.ToString() ?? string.Empty),
    new ReportParameter("ParmCity1", ht1["City"]?.ToString() ?? string.Empty),
    new ReportParameter("ParmHearDate1", CustomFunctions.DateToBangla(Convert.ToDateTime(ht1["Heardate"] ?? DateTime.MinValue).ToString("dd/MMM/yyyy"))),
    new ReportParameter("ParmSettleDate1", CustomFunctions.DateToBangla(Convert.ToDateTime(ht1["Settledate"] ?? DateTime.MinValue).ToString("dd/MMM/yyyy"))),
    new ReportParameter("ParmSettleTime1", ht1["SettleTime"]?.ToString() ?? string.Empty),
    new ReportParameter("ParmOffice1", ht1["ParmOffice1"]?.ToString() ?? string.Empty),
    new ReportParameter("ParmDate1",CustomFunctions.DateToBangla(Convert.ToDateTime(ht1["Date"] ?? DateTime.MinValue).ToString("dd/MMM/yyyy"))),
    new ReportParameter("parmspltnum", ht1["parmspltnum"]?.ToString() ?? string.Empty),
    new ReportParameter("parmskhtnum", ht1["parmskhtnum"]?.ToString() ?? string.Empty),
    new ReportParameter("ParmCopyType", ht1["ParmCopyType"]?.ToString() ?? string.Empty),
    new ReportParameter("refntcid", ht1["refntcid"]?.ToString() ?? string.Empty)
};


            if (ht1.ContainsKey("ParmBDSKHA1"))
                parameters.Add(new ReportParameter("ParmBDSKHA1", ht1["ParmBDSKHA1"].ToString()));
            if (ht1.ContainsKey("ParmBDSDAG1"))
                parameters.Add(new ReportParameter("ParmBDSDAG1", ht1["ParmBDSDAG1"].ToString()));
            if (ht1.ContainsKey("ParmMokam1"))
                parameters.Add(new ReportParameter("ParmMokam1", ht1["ParmMokam1"].ToString()));
            if (ht1.ContainsKey("ParmMamlaNo"))
                parameters.Add(new ReportParameter("ParmMamlaNo", ht1["ParmMamlaNo"].ToString()));
            if (ht1.ContainsKey("ParmSeal1"))
                parameters.Add(new ReportParameter("ParmSeal1", ht1["ParmSeal1"].ToString()));
            if (ht1.ContainsKey("parmspltnum"))
                parameters.Add(new ReportParameter("parmspltnum", ht1["parmspltnum"].ToString()));
            if (ht1.ContainsKey("parmskhtnum"))
                parameters.Add(new ReportParameter("parmskhtnum", ht1["parmskhtnum"]?.ToString() ?? string.Empty));
            if (ht1.ContainsKey("ParmCopyType"))
                parameters.Add(new ReportParameter("ParmCopyType", ht1["ParmCopyType"]?.ToString() ?? string.Empty));

            if (ht1.ContainsKey("refntcid"))
                parameters.Add(new ReportParameter("refntcid", ht1["refntcid"]?.ToString() ?? string.Empty));
            Rpt1a.SetParameters(parameters);

            if (aptList != null && aptList.Any())
                Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", aptList));
            else
                Console.WriteLine("No data in aptList");

            if (bkhList != null && bkhList.Any() || bkhList == null)
                Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", bkhList));
            else
                Console.WriteLine("No data in bkhList");

            return await Task.FromResult(Rpt1a);
        }

        private static async Task<LocalReport> SetCase_RptAplNotice1(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            List<Object> lstMain = (List<Object>)RptDataSet;
            var ht1 = (Hashtable)lstMain[0];
            var aptList = (List<CustomClasses.lsc_apply01>)lstMain[1];
            var bkhList = (List<CustomClasses.lsc_apply01>)lstMain[2];

            var parameters = new List<ReportParameter>
{
    new ReportParameter("ParmMouza1", ht1["Mouza"]?.ToString() ?? ""),
    new ReportParameter("ParmJlNo1", ht1["JlNo"]?.ToString() ?? ""),
    new ReportParameter("ParmDist1", ht1["Dist"]?.ToString() ?? ""),
    new ReportParameter("ParmCity1", ht1["City"]?.ToString() ?? ""),
    new ReportParameter("ParmHearDate1", ht1["Heardate"] != null ? CustomFunctions.DateToBangla(Convert.ToDateTime(ht1["Heardate"]).ToString("dd/MMM/yyyy")) : ""),
    new ReportParameter("ParmSettleDate1", ht1["Settledate"] != null ? CustomFunctions.DateToBangla(Convert.ToDateTime(ht1["Settledate"]).ToString("dd/MMM/yyyy")) : ""),
    new ReportParameter("ParmSettleTime1", ht1["SettleTime"]?.ToString() ?? ""),
    new ReportParameter("ParmOffice1", ht1["ParmOffice1"]?.ToString() ?? ""),
    new ReportParameter("ParmDate1", ht1["Date"] != null ? CustomFunctions.DateToBangla(Convert.ToDateTime(ht1["Date"]).ToString("dd/MMM/yyyy")) : ""),
    new ReportParameter("parmspltnum", ht1["parmspltnum"]?.ToString() ?? string.Empty),
    new ReportParameter("parmskhtnum", ht1["parmskhtnum"]?.ToString() ?? string.Empty)
};


            if (ht1.ContainsKey("ParmBDSKHA1"))
                parameters.Add(new ReportParameter("ParmBDSKHA1", ht1["ParmBDSKHA1"].ToString()));
            if (ht1.ContainsKey("ParmBDSDAG1"))
                parameters.Add(new ReportParameter("ParmBDSDAG1", ht1["ParmBDSDAG1"].ToString()));
            if (ht1.ContainsKey("ParmMokam1"))
                parameters.Add(new ReportParameter("ParmMokam1", ht1["ParmMokam1"].ToString()));
            if (ht1.ContainsKey("ParmMamlaNo"))
                parameters.Add(new ReportParameter("ParmMamlaNo", ht1["ParmMamlaNo"].ToString()));
            if (ht1.ContainsKey("ParmSeal1"))
                parameters.Add(new ReportParameter("ParmSeal1", ht1["ParmSeal1"].ToString()));

            if (ht1.ContainsKey("parmspltnum"))
                parameters.Add(new ReportParameter("parmspltnum", ht1["parmspltnum"].ToString()));
            if (ht1.ContainsKey("parmskhtnum"))
                parameters.Add(new ReportParameter("parmskhtnum", ht1["parmskhtnum"].ToString()));
            Rpt1a.SetParameters(parameters);

            if (aptList != null && aptList.Any())
                Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", aptList));
            else
                Console.WriteLine("No data in aptList");

            if (bkhList != null && bkhList.Any())
                Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", bkhList));
            else
                Console.WriteLine("No data in bkhList");

            return await Task.FromResult(Rpt1a);
        }



        #endregion

        private static async Task<LocalReport> SetCase_RptTransactions(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamQrCode", list3[0].RptParVal5));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.ReportCaseApplication>)RptDataSet ?? new List<CustomReportClasses.ReportCaseApplication>()));
            return await Task.FromResult(Rpt1a);
        }


        private static async Task<LocalReport> SetCase_RptTransactionsCaseApply(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {

            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            List<Object> list2 = (List<Object>)RptDataSet;
            var ls1 = (List<CustomClasses.lsc_apply00>)list2[0];
            var ls2 = (List<CustomClasses.lsc_apply01>)list2[1];
            var ls3 = (List<CustomClasses.lsc_apply01>)list2[2];
            var ls4 = (List<CustomClasses.Transaction>)list2[3];
            var ls5 = (List<CustomClasses.PublicUserInfo>)list2[4];
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", ls1));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", ls2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet3", ls3));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet4", ls4));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet5", ls5));
            Rpt1a.SetParameters(new ReportParameter("ParamRsname", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParamMouza", list3[0].RptParVal2));
            Rpt1a.SetParameters(new ReportParameter("ParmShetnum", list3[0].RptParVal3));
            Rpt1a.SetParameters(new ReportParameter("ParmPltNum", list3[0].RptParVal4));
            Rpt1a.SetParameters(new ReportParameter("ParmKhtNum", list3[0].RptParVal5));
            Rpt1a.SetParameters(new ReportParameter("ParmSpltNum", list3[0].RptParVal6));
            Rpt1a.SetParameters(new ReportParameter("ParmApplyDate", list3[0].RptParVal7));

            return await Task.FromResult(Rpt1a);
        }


        private static async Task<LocalReport> SetCase_RptTransactionsNew(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {

            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            List<Object> list2 = (List<Object>)RptDataSet;
            var ls1 = (List<CustomClasses.lsc_apply00>)list2[0];
            var ls2 = (List<CustomClasses.lsc_apply01>)list2[1];
            var ls3 = (List<CustomClasses.lsc_apply01>)list2[2];
            var ls4 = (List<CustomClasses.Transaction>)list2[3];
            var ls5 = (List<CustomClasses.PublicUserInfo>)list2[4];
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", ls1));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", ls2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet3", ls3));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet4", ls4));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet5", ls5));
            Rpt1a.SetParameters(new ReportParameter("ParamRsname", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParamMouza", list3[0].RptParVal2));
            Rpt1a.SetParameters(new ReportParameter("ParmShetnum", list3[0].RptParVal3));
            Rpt1a.SetParameters(new ReportParameter("ParmPltNum", list3[0].RptParVal4));
            Rpt1a.SetParameters(new ReportParameter("ParmKhtNum", list3[0].RptParVal5));
            Rpt1a.SetParameters(new ReportParameter("ParmSpltNum", list3[0].RptParVal6));
            Rpt1a.SetParameters(new ReportParameter("ParmApplyDate", list3[0].RptParVal7));
            Rpt1a.SetParameters(new ReportParameter("parmapplicant", list3[0].RptParVal8));
            Rpt1a.SetParameters(new ReportParameter("parmoponent", list3[0].RptParVal9));
            Rpt1a.SetParameters(new ReportParameter("ParamMamlaType", list3[0].RptParVal10));
            Rpt1a.SetParameters(new ReportParameter("ParamMamlaNo", list3[0].RptParVal13));


            return await Task.FromResult(Rpt1a);
        }

        private static async Task<LocalReport> SetCaseDraft(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {

            //var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            List<Object> list2 = (List<Object>)RptDataSet;

            var ls1 = (List<CustomClasses.lsc_apply01>)list2[0];
            var ls2 = (List<CustomClasses.lsc_apply01>)list2[1];
            var ls3 = (List<CustomReportClasses.CaseDraftInfoModel>)list2[2];
            var ls4 = (List<CustomClasses.PublicUserInfo>)list2[3];

            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSetApplicant", ls1));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSetOpponent", ls2));
            Rpt1a.DataSources.Add(new ReportDataSource("rptDraftApplication", ls3));
            Rpt1a.DataSources.Add(new ReportDataSource("rptPublicuserinfo", ls4));

            DateTime today = DateTime.Today;
            string todaydat = today.ToString("dd-MM-yyyy");
            Rpt1a.SetParameters(new ReportParameter("RptParamDate", todaydat));
            Rpt1a.SetParameters(new ReportParameter("ReportParamDist", ls3[0].Dist));
            Rpt1a.SetParameters(new ReportParameter("ReportParamThana", ls3[0].Thana));
            Rpt1a.SetParameters(new ReportParameter("ReportParamMouza", ls3[0].Mouza));
            Rpt1a.SetParameters(new ReportParameter("ReportParamSheet", ls3[0].Sheet));
            Rpt1a.SetParameters(new ReportParameter("ReportParamDag", ls3[0].Dag));
            Rpt1a.SetParameters(new ReportParameter("ReportParamDpkhatnum", ls3[0].DpKhatnum));
            Rpt1a.SetParameters(new ReportParameter("ReportParamSdag", ls3[0].SDag));
            Rpt1a.SetParameters(new ReportParameter("ReportParamSurvarea", ls3[0].SurveyLand));
            Rpt1a.SetParameters(new ReportParameter("ReportParamDesiredarea", ls3[0].DesiredLand));
            Rpt1a.SetParameters(new ReportParameter("ReportParamClaimarea", ls3[0].ClaimedArea));
            Rpt1a.SetParameters(new ReportParameter("ReportParamOwnerdesc", ls3[0].OwnerDesc));
            Rpt1a.SetParameters(new ReportParameter("ReportParamCasecause", ls3[0].CseCause));

            return await Task.FromResult<LocalReport>(Rpt1a);
        }
    }
}
