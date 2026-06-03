using Dlrs00EntityLib;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Dlrs11RptGenLib.General
{
    public static class GeneralReportSetup
    {
        public static async Task<LocalReport> GetLocalReport(string RptName, Object RptDataSet, Object RptDataSet2, Object UserDataset)
        {
            var assamblyPath = Assembly.GetExecutingAssembly().Location;// Assembly.GetExecutingAssembly().CodeBase;
            Assembly assembly1 = Assembly.LoadFrom(assamblyPath);
            //            Assembly assembly1 = Assembly.LoadFrom("LandSurveyRpt.dll");
            var abc = assembly1.GetManifestResourceNames();
            //Stream stream1 = assembly1.GetManifestResourceStream("LandSurveyRpt." + RptName + ".rdlc");
            Stream? stream1 = assembly1.GetManifestResourceStream("Dlrs11RptGenLib." + RptName + ".rdlc");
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
                case "General.RptOfficerKhtEntryCount": Rpt1a = await SetGeneral_RptOfficerKhtEntryCount(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "General.RptLUseCodeBook1": Rpt1a = await SetGeneral_RptLUseCodeBook1(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "General.RptAreaCodeBook1": Rpt1a = await SetGeneral_RptAreaCodeBook1(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "General.RptResCodeBook1": Rpt1a = await SetGeneral_RptResCodeBook1(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "General.RptSectCodeBook1": Rpt1a = await SetGeneral_RptSectCodeBook1(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                // Tobe Added ASAP -- Hafiz 20-May-2025
                case "General.RptAppUserList01": Rpt1a = await SetGeneral_RptAppUserList01(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "General.RptAppUserAuth01": Rpt1a = await SetGeneral_RptAppUserAuth01(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
                case "General.UserResPerm": Rpt1a = await SetGeneral_RptResUserPerm(Rpt1a, RptDataSet, RptDataSet2, UserDataset); break;
            }
            Rpt1a.Refresh();
            return await Task.FromResult(Rpt1a);
            //return Rpt1a;
        }

        private static async Task<LocalReport> SetGeneral_RptLUseCodeBook1(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParamTitle2", list3[0].RptParVal2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.RptLandUseList1>)RptDataSet));
            return await Task.FromResult(Rpt1a);
        }

        private static async Task<LocalReport> SetGeneral_RptOfficerKhtEntryCount(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;

            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParamTitle2", list3[0].RptParVal2));
            Rpt1a.SetParameters(new ReportParameter("ParmDis1", list3[0].RptParVal4));
            Rpt1a.SetParameters(new ReportParameter("ParmThana1", list3[0].RptParVal5));
            Rpt1a.SetParameters(new ReportParameter("RptMouza1", list3[0].RptParVal6));
            Rpt1a.SetParameters(new ReportParameter("ParmJlNo", list3[0].RptParVal7));
            Rpt1a.SetParameters(new ReportParameter("paramstatus", list3[0].RptParVal8));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.UserKhatListViewSum01>)RptDataSet));
            return await Task.FromResult(Rpt1a);
        }

        private static async Task<LocalReport> SetGeneral_RptAreaCodeBook1(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParamTitle2", list3[0].RptParVal2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomReportClasses.RptAreaCodeBook1>)RptDataSet));
            return await Task.FromResult(Rpt1a);
        }
        private static async Task<LocalReport> SetGeneral_RptResCodeBook1(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParamTitle2", list3[0].RptParVal2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomClasses.ResInfCodeBook>)RptDataSet));
            return await Task.FromResult(Rpt1a);
        }
        private static async Task<LocalReport> SetGeneral_RptAppUserAuth01(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParamTitle2", list3[0].RptParVal2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomClasses.UserInterfaceAuth.uiObjInfo>)RptDataSet));
            return await Task.FromResult(Rpt1a);
        }
        private static async Task<LocalReport> SetGeneral_RptAppUserList01(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            Rpt1a.SetParameters(new ReportParameter("ParamTitle2", list3[0].RptParVal2));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomClasses.UserInterfaceAuth.AppUserList>)RptDataSet));
            return await Task.FromResult(Rpt1a);
        }
        private static async Task<LocalReport> SetGeneral_RptResUserPerm(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
      
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", (List<CustomClasses.UserInterfaceAuth.uiObjInfo>)RptDataSet));
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet2", (List<CustomViewClasses.AreaListViewItem>)RptDataSet2));
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            Rpt1a.SetParameters(new ReportParameter("ParmUserDsg", list3[0].RptParVal2));
            Rpt1a.SetParameters(new ReportParameter("ParmZonenam", list3[0].RptParVal3));

            return await Task.FromResult(Rpt1a);
        }


        
        private static async Task<LocalReport> SetGeneral_RptSectCodeBook1(LocalReport Rpt1a, object RptDataSet, object RptDataSet2, object UserDataset)
        {
            var list3 = (List<CustomReportClasses.ReportGeneralInfo>)UserDataset;
            string level1 = list3[0].RptCompAdd3.Trim();

            var list1 = (List<CustomClasses.CompInfCodeBook>)RptDataSet;
            var branchlst = list1[0].BranchList;
            var Sectlst = list1[0].SectionList;
            var RptList = new List<CustomReportClasses.RptSectCodeBook1>();
            string bcod1 = Sectlst[0].sectcod.Substring(0, 4);
            string bnam1 = Sectlst[0].sectcod.Substring(0, 4) + " - " + "ভূমি রেকর্ড ও জরিপ অধিদপ্তর";

            int i = 1;
            foreach (var item in Sectlst)
            {
                string scod1 = item.sectcod.Substring(0, 4) + "-" + item.sectcod.Substring(4, 3) + "-" + item.sectcod.Substring(7, 2) + "-" + item.sectcod.Substring(9, 3);
                scod1 = CustomFunctions.UnicodeNumEng2Ban(scod1);
                //string bcod1 = branchlst.Find(x => x.brncod == item.sectcod.Substring(0, 4)).brncod;
                //string bnam1 = branchlst.Find(x => x.brncod == item.sectcod.Substring(0, 4)).brnnam;
                string sl1 = CustomFunctions.UnicodeNumEng2Ban(i.ToString()) + ".";
                if (item.sectcod.Substring(7, 5) == "00000")
                    RptList.Add(new CustomReportClasses.RptSectCodeBook1()
                    {
                        slnum = sl1,
                        comcod = Sectlst[0].comcod,
                        sectcod = item.sectcod,
                        sectcod1 = scod1,
                        sectname = item.sectname,
                        sectdesc = item.sectdesc,
                        brncod = bcod1,
                        brnsnam = bnam1
                    });
                else if (level1.Contains("3") && item.sectcod.Substring(9, 3) == "000")
                    RptList.Add(new CustomReportClasses.RptSectCodeBook1()
                    {
                        slnum = sl1,
                        comcod = Sectlst[0].comcod,
                        sectcod = item.sectcod,
                        sectcod1 = scod1,
                        sectname = item.sectname,
                        sectdesc = item.sectdesc,
                        brncod = bcod1,
                        brnsnam = bnam1
                    });
                else if (level1.Contains("4") && item.sectcod.Substring(9, 3) != "000")
                    RptList.Add(new CustomReportClasses.RptSectCodeBook1()
                    {
                        slnum = sl1,
                        comcod = Sectlst[0].comcod,
                        sectcod = item.sectcod,
                        sectcod1 = scod1,
                        sectname = item.sectname,
                        sectdesc = item.sectdesc,
                        brncod = bcod1,
                        brnsnam = bnam1
                    });
                i++;
            }
            Rpt1a.SetParameters(new ReportParameter("ParamTitle1", list3[0].RptParVal1));
            RptList = RptList.OrderBy(y => y.sectcod).ToList();
            Rpt1a.DataSources.Add(new ReportDataSource("RptDataSet1", RptList));

            return await Task.FromResult(Rpt1a);
        }
    }
}
