using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using Dlrs00EntityLib;
using System.Data;
using System.Reflection;
using System.IO;
using Microsoft.Reporting.WinForms;



namespace Dlrs12RptKhatianLib.LandInfo
{
    public static class LandInfoReportSetup
    {
        public async static Task<LocalReport> GetLocalReport(string RptName, Object RptDataSet, Object RptDataSet2, Object UserDataset)
        {
            var assamblyPath = Assembly.GetExecutingAssembly().Location;// Assembly.GetExecutingAssembly().CodeBase;
            Assembly assembly1 = Assembly.LoadFrom(assamblyPath);
            // Assembly assembly1 = Assembly.LoadFrom("LandSurveyRpt.dll");
            Stream? stream1 = assembly1.GetManifestResourceStream("Dlrs12RptKhatianLib." + RptName + ".rdlc");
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
                case "LandInfo.RptSurveyInf01": Rpt1a = await SetLandInfo_RptSurveyInf01(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "LandInfo.RptSurveyInf02": Rpt1a = await SetLandInfo_RptSurveyInf02(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "LandInfo.RptKhatList01": Rpt1a = await SetLandInfo_RptKhatList01(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "LandInfo.RptEntPlotList01":
                case "LandInfo.RptEntPlotList01a":
                case "LandInfo.RptEntPlotList01b":
                case "LandInfo.RptEntPlotList01c": Rpt1a = await SetLandInfo_RptEntPlotList01(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "LandInfo.RptKhatVerify01": Rpt1a = await SetLandInfo_RptKhatVerify01(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "LandInfo.RptKhatian01":
                case "LandInfo.RptKhatian01dw":
                case "LandInfo.RptKhatian01dwc":
                case "LandInfo.RptKhatian01f":
                case "LandInfo.RptKhatian01fq - Copy":

                case "LandInfo.RptKhatian01fq3": Rpt1a = await SetLandInfo_RptKhatian01(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "LandInfo.RptKhatDraft01": Rpt1a = await SetLandInfo_RptKhatDraft01(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "LandInfo.RptUserLogInf01": Rpt1a = await SetLandInfo_RptUserLogInf01(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "LandInfo.RptSalesToken1": Rpt1a = await SetLandInfo_RptSalesToken1(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "LandInfo.RptSurveySumm01": Rpt1a = await SetLandInfo_RptSurveySumm01(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "LandInfo.RptSurveyUserSumm01": Rpt1a = await SetLandInfo_RptSurveyUserSumm01(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "LandInfo.RptKhatian01dwLink": Rpt1a = await SetLandInfo_RptKhatian01dwLink(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "LandInfo.RptSalesSum01": Rpt1a = await SetLandInfo_RptKhatiansalessum(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
            }
            Rpt1a.Refresh();
            return await Task.FromResult(Rpt1a);
        }
        private async static Task<LocalReport> SetLandInfo_RptKhatian01dwLink(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParmStatus1", list3[0].RptParVal2));
            //Rpt1a.SetParameters(new ReportParameter("ParmPrepBy1", list3[0].RptParVal3));
            //Rpt1a.SetParameters(new ReportParameter("ParmChkdBy1", list3[0].RptParVal4));
            //Rpt1a.SetParameters(new ReportParameter("ParamTitle2", list3[0].RptParVal5));
            //Rpt1a.SetParameters(new ReportParameter("ParmChkdBy2", list3[0].RptParVal6));
            //Rpt1a.SetParameters(new ReportParameter("ParmChkdBy3", list3[0].RptParVal7));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.LinkRptkhatian1a>)RptDataSet));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", (List<CustomReportClasses.LinkRptkhatian1b>)RptDataSet2));
            return await Task.FromResult(Rpt1a);
        }

        private async static Task<LocalReport> SetLandInfo_RptKhatiansalessum(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParamDate", list3[0].RptParVal2));

            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.RptsalesSum01>)RptDataSet));
           
            return await Task.FromResult(Rpt1a);
        }

        private async static Task<LocalReport> SetLandInfo_RptSurveyUserSumm01(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParmFooter1", list3[0].RptParVal3));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.SurveyUserSumm01>)RptDataSet));
            return await Task.FromResult(Rpt1a);
        }

        private async static Task<LocalReport> SetLandInfo_RptSurveySumm01(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParmFooter1", list3[0].RptParVal3));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.SurveySumm01>)RptDataSet));
            return await Task.FromResult(Rpt1a);
        }

        private async static Task<LocalReport> SetLandInfo_RptSalesToken1(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParamTitle2", list3[0].RptParVal2));
            Rpt1a.SetParameters(new ReportParameter("ParmFooter1", list3[0].RptParVal3));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.RptSalesToken1>)RptDataSet));
            return await Task.FromResult(Rpt1a);
        }
        private async static Task<LocalReport> SetLandInfo_RptUserLogInf01(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParamTitle2", list3[0].RptParVal2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.UserLogInfo>)RptDataSet));
            return await Task.FromResult(Rpt1a);
        }

        private async static Task<LocalReport> SetLandInfo_RptKhatVerify01(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list1b = (List<CustomReportClasses.RptKhtVarify01b>)RptDataSet2;
            var list1b1 = list1b.FindAll(x => x.group1.Contains("A-TPLT-MISMATCH")).ToList();
            var list1b2 = list1b.FindAll(x => x.group1.Contains("B-KPLT-MISMATCH")).ToList();
            var list1b3 = list1b.FindAll(x => x.group1.Contains("C-KHAT-MISMATCH")).ToList();

            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParmMissKhat1", list3[0].RptParVal3));
            Rpt1a.SetParameters(new ReportParameter("ParmMissPlot1", list3[0].RptParVal4));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.RptKhtVarify01a>)RptDataSet));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", list1b1));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet3", list1b2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet4", list1b3));
            return await Task.FromResult(Rpt1a);
        }
        private async static Task<LocalReport> SetLandInfo_RptSurveyInf01(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParamTitle2", list3[0].RptParVal2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.RptSurveyInfo01>)RptDataSet));
            return await Task.FromResult(Rpt1a);
        }
        private async static Task<LocalReport> SetLandInfo_RptSurveyInf02(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParamTitle2", list3[0].RptParVal2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.RptSurveyAreaList01>)RptDataSet));
            return await Task.FromResult(Rpt1a);
        }
        private async static Task<LocalReport> SetLandInfo_RptEntPlotList01(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParamTotLand1", list3[0].RptParVal2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.RptEntPlotList1>)RptDataSet));
            return await Task.FromResult(Rpt1a);
        }
        private async static Task<LocalReport> SetLandInfo_RptKhatList01(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParamTotLand1", list3[0].RptParVal2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.RptKhatianList1>)RptDataSet));
            return await Task.FromResult(Rpt1a);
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
        private async static Task<LocalReport> SetLandInfo_RptKhatDraft01(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParmStatus1", list3[0].RptParVal2));
            //Rpt1a.SetParameters(new ReportParameter("ParmPrepBy1", list3[0].RptParVal3));
            //Rpt1a.SetParameters(new ReportParameter("ParmChkdBy1", list3[0].RptParVal4));
            var listAll = (List<Object>)RptDataSet;
            var olist1 = (List<CustomReportClasses.RptKhatDraftOwner1>)listAll[0];
            var olist2 = (List<CustomReportClasses.RptKhatDraftPlot1>)listAll[1];
            var olist3 = (List<CustomReportClasses.RptKhatDraftMain1b>)listAll[2];

            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", olist3));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", olist1));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet3", olist2));

            return await Task.FromResult(Rpt1a);
        }
    }
}
