using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs12RptKhatianLib.LandInfo;
using Dlrs31Wpfc00;
using Dlrs31Wpfc00.UserControls;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Dlrs32Wpfc01Admin.AdminLInfo
{
    /// <summary>
    /// Interaction logic for ucRptAdmin101.xaml
    /// </summary>
    public partial class ucRptAdmin101 : UserControl
    {
        private bool FrmInitialized = false;
        private int TotalZilaCount1, TotalUpaZilaCount1, TotalMouzaCount1;
        private int TotalKhat1, TotStatus01, TotStatus02, TotStatus03, TotStatus04, TotStatus05, TotStatus06, TotStatus07, TotStatus08, TotStatus10, TotStatus11;
        private List<CustomClasses.ResInfCodeBook> LocalStaffList = new List<CustomClasses.ResInfCodeBook>();
        private List<CustomClasses.UserInterfaceAuth.AppUserList> UserList1Master = new List<CustomClasses.UserInterfaceAuth.AppUserList>();
        private List<CustomReportClasses.SurveySumm01> SurveyList1 = new List<CustomReportClasses.SurveySumm01>();
        private List<CustomReportClasses.SurveyUserSumm01> SurveyUserList1 = new List<CustomReportClasses.SurveyUserSumm01>();

        private uimLisLandInfo uimLis1 = new uimLisLandInfo();
        private uimLisGeneral uimGen1 = new uimLisGeneral();

        public ucRptAdmin101()
        {
            InitializeComponent();
        }

        private void UserControl_Initialized(object sender, EventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;
        }

        private async void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;

            if (!this.FrmInitialized)
            {
                this.FrmInitialized = true;
                await this.ActivateAuthObjects();
                await this.Objects_On_Init();
            }
        }
        private async Task<bool> Objects_On_Init()
        {
            this.xctk_dtpFrom.Text = "01-Jul-2019";
            this.xctk_dtpTo.Text = DateTime.Today.ToString("dd-MMM-yyyy");
            this.stkpLevelWiseReport.Visibility = Visibility.Collapsed;
            this.stkpUserWiseReport.Visibility = Visibility.Collapsed;
            this.cmbRptName_SelectionChanged(null, null);



            //this.dgvZoneList.ItemsSource = WpfLsAdminClass.AllZoneInfList;
            if(CustomBaseInfo.AllZoneInfList.Count > 1)
                this.cmbZone.Items.Add(new ComboBoxItem() { Content = "সকল জোন", Tag = "ALLZONES", Uid = "" });
            foreach (var item in CustomBaseInfo.AllZoneInfList)
            {
                this.cmbZone.Items.Add(new ComboBoxItem() { Content = item.comsnam, Tag = item.comcod, Uid = item.zonedbname });
            }

            await this.GetUserList();
            return await Task.FromResult(true);
        }

        private async void autoUserSearch_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
        {

            if (string.IsNullOrEmpty(args.Pattern))
                args.CancelBinding = true;
            else
                args.DataSource = await this.GetUserListSirdesc(args.Pattern);
        }
        private async Task<ObservableCollection<CustomClasses.ResInfCodeBook>> GetUserListSirdesc(string Pattern)
        {
            // match on contain (could do starts with)
            var list1 = new ObservableCollection<CustomClasses.ResInfCodeBook>(
             //WpfProcessClass.StaffList.Where((x, match) => (x.rescode + x.resdesc).ToLower().Trim().Contains(Pattern.ToLower().Trim())
             this.LocalStaffList.Where((x, match) => (x.rescode + x.resdesc1).ToLower().Trim().Contains(Pattern.ToLower().Trim())).Take(100));
            return await Task.FromResult(list1);
        }

        private void autoUserSearch_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            this.autoUserSearch.ContextMenu.IsOpen = true;
        }
        private void autoUserSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            try
            {
                this.autoUserSearch.ItemsSource = this.LocalStaffList; // WpfProcessClass.StaffList;
                this.autoUserSearch.SelectedValue = ((MenuItem)sender).Tag.ToString().Trim();
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Dash-01: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                    MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private void cmbRptName_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.stkpUserList == null)
                return;

            this.stkpUserList.Visibility = (this.cmbRptName.SelectedIndex == 1 ? Visibility.Visible : Visibility.Collapsed);
            this.btnFindUser.Visibility = Visibility.Hidden;
        }

        private void btnFindUser_Click(object sender, RoutedEventArgs e)
        {
            if (this.autoUserSearch.SelectedValue == null)
                return;

            string usrid1 = this.autoUserSearch.SelectedValue.ToString();

            int index1 = 0;
            foreach (var item in this.SurveyUserList1)
            {
                if (item.usrid == usrid1)
                    break;

                index1++;
            }
            if (index1 == 0 || index1 >= this.SurveyUserList1.Count)
                return;

            this.dgvSurveyUserSum1.SelectedIndex = index1;

            CustomReportClasses.SurveyUserSumm01 item21 = (CustomReportClasses.SurveyUserSumm01)this.dgvSurveyUserSum1.Items[index1];
            this.dgvSurveyUserSum1.ScrollIntoView(item21);
        }

        private async Task<bool> GetUserList()
        {
            string ZoneToFind = "%";
            string ZoneUser = "%";
            var pap1 = this.uimGen1.SetParamSysUserList(ZoneToFind, ZoneUser);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.UserList1Master = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.AppUserList>(JsonDs1a, "Table");
            this.LocalStaffList = CustomBaseInfo.StaffList.CopyList();

            this.autoUserSearch.ContextMenu.Items.Clear();
            foreach (CustomClasses.ResInfCodeBook item in this.LocalStaffList) // WpfProcessClass.StaffList)
            {
                item.resdesc1 = item.resdesc1.Substring(6).Trim();

                var lst1 = this.UserList1Master.FindAll(x => x.rescode == item.rescode).ToList();
                if (lst1.Count > 0)
                    item.resdesc1 = item.resdesc1.Trim() + " (সাইন-ইন আইডি : " + lst1[0].signinnam.Trim() + ")";
                MenuItem mnu1 = new MenuItem { Header = item.resdesc1.Trim(), Tag = item.rescode, ToolTip = item.resdesc1 };
                mnu1.Click += this.autoUserSearch_ContextMenu_MouseClick;
                this.autoUserSearch.ContextMenu.Items.Add(mnu1);
            }
            return await Task.FromResult(true);
        }

        private async Task<bool> ActivateAuthObjects()
        {
            //if (CustomBaseInfo.SignedInUserAuthList.Find(x => x.uicode == "WPF_frmEntryKhatian101_btnKhatListDelete") == null)
            //    this.btnKhatListDelete.Visibility = Visibility.Collapsed;
            return await Task.FromResult(true);
        }

        public class ZoneReportOptions
        {
            public string ZoneCode1a { get; set; }
            public string ZoneName1a { get; set; }
            public string DbName1a { get; set; }
        }

        private async void btnGenerateRpt_Click(object sender, RoutedEventArgs e)
        {
            string rptName1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Uid;
            string prnView1 = ((ComboBoxItem)this.cmbOutputOption.SelectedItem).Tag.ToString();

            if (rptName1 == "LEVELWISE")
            {
                await this.GridViewLevelWiseKhatianEntryStatus();
                if (prnView1 != "SS")
                    await this.PrintViewLevelWiseKhatianEntryStatus();
            }

            if (rptName1 == "USERWISE")
            {
                await this.GridViewUserWiseKhatianEntryStatus();
                if (prnView1 != "SS")
                    await this.PrintViewUserWiseKhatianEntryStatus();
            }
        }

        private async Task<bool> GridViewLevelWiseKhatianEntryStatus()
        {
            this.stkpUserWiseReport.Visibility = Visibility.Collapsed;
            this.stkpLevelWiseReport.Visibility = Visibility.Visible;
            this.TotalZilaCount1 = 0;
            this.TotalUpaZilaCount1 = 0;
            this.TotalMouzaCount1 = 0;
            this.TotalKhat1 = 0;
            this.TotStatus01 = 0;
            this.TotStatus02 = 0;
            this.TotStatus03 = 0;
            this.TotStatus04 = 0;
            this.TotStatus05 = 0;
            this.TotStatus06 = 0;
            this.TotStatus07 = 0;
            this.TotStatus08 = 0;
            this.TotStatus10 = 0;
            this.TotStatus11 = 0;

            var lis1opt1 = new List<ZoneReportOptions>();
            this.dgvSurveySum1.ItemsSource = null;
            this.SurveyList1.Clear();
            string ZoneCode1a = ((ComboBoxItem)this.cmbZone.SelectedItem).Tag.ToString();
            if (ZoneCode1a != "ALLZONES")
            {
                lis1opt1.Add(new ZoneReportOptions()
                {
                    ZoneCode1a = ((ComboBoxItem)this.cmbZone.SelectedItem).Tag.ToString(),
                    ZoneName1a = ((ComboBoxItem)this.cmbZone.SelectedItem).Content.ToString(),
                    DbName1a = ((ComboBoxItem)this.cmbZone.SelectedItem).Uid
                });
            }
            else
            {
                foreach (var item in CustomBaseInfo.AllZoneInfList)
                {
                    lis1opt1.Add(new ZoneReportOptions()
                    {
                        ZoneCode1a = item.comcod,
                        ZoneName1a = item.comsnam,
                        DbName1a = item.zonedbname
                    });
                }
            }

            string RptLevel1a = ((ComboBoxItem)this.cmbRptLevel.SelectedItem).Uid;
            string RptDate1a = this.xctk_dtpFrom.Text;
            string RptDate2a = this.xctk_dtpTo.Text;

            foreach (var item in lis1opt1)
            {
                var lst1a = await this.SummaryOfSurveyList1(item.ZoneCode1a, item.DbName1a, RptLevel1a, item.ZoneName1a, RptDate1a, RptDate2a);
                if (lst1a.Count > 0)
                    this.SurveyList1 = this.SurveyList1.Union(lst1a).ToList();
            }

            // 'MOUZA' // 'UPAZILA' // 'ZILA' // 'TOTAL'
            // 	-- status01	  // status02	// status03			// status04				// status05	 // status06    // status07			// status08
            //  --বুঝারত স্তর // তসদিক স্তর	// খসড়া প্রকাশনা স্তর // খসড়া প্রকাশনা সম্পাদিত	// আপত্তি স্তর // আপিল স্তর  // চূড়ান্ত প্রকাশনা স্তর	// চূড়ান্ত প্রকাশনা সম্পাদিত

            //this.SurveyList1 = this.SummaryOfSurveyList1(ZoneCode1a, DbName1a, RptLevel1a, ZoneName1a);
            //if (this.SurveyList1.Count > 0)
            //  this.SurveyList1[0].unitcod = ((ComboBoxItem)this.cmbZone.SelectedItem).Content.ToString();

            this.txtbTotZila.Text = this.TotalZilaCount1.ToString("00") + "টি জেলা";
            this.txtbTotUpZila.Text = this.TotalUpaZilaCount1.ToString("00") + "টি উপজেলা/থানা";
            this.txtbTotMouza.Text = this.TotalMouzaCount1.ToString("#,##0") + "টি মৌজা";
            this.txtbTotKhat.Text = this.TotalKhat1.ToString("#,##0");
            this.txtbTotStatus01.Text = this.TotStatus01.ToString("#,##0");
            this.txtbTotStatus02.Text = this.TotStatus02.ToString("#,##0");
            this.txtbTotStatus03.Text = this.TotStatus03.ToString("#,##0");
            this.txtbTotStatus04.Text = this.TotStatus04.ToString("#,##0");
            this.txtbTotStatus05.Text = this.TotStatus05.ToString("#,##0");
            this.txtbTotStatus06.Text = this.TotStatus06.ToString("#,##0");
            this.txtbTotStatus07.Text = this.TotStatus07.ToString("#,##0");
            this.txtbTotStatus08.Text = this.TotStatus08.ToString("#,##0");

            this.txtbTotStatus10.Text = this.TotStatus10.ToString("#,##0");
            this.txtbTotStatus11.Text = this.TotStatus11.ToString("#,##0");
            this.dgvSurveySum1.ItemsSource = this.SurveyList1;
            this.dgvSurveySum1.SelectedIndex = 0;
            return await Task.FromResult(true);
        }
        private async Task<List<CustomReportClasses.SurveySumm01>> SummaryOfSurveyList1(string ZoneCode1a, string DbName1a, string RptLevel1a, string ZoneName1a, string RptDate1a, string RptDate2a)
        {
            var lst1 = new List<CustomReportClasses.SurveySumm01>();
            var pap1 = this.uimLis1.SetParamSysSurveySummary01(CompCode1: ZoneCode1a, DbName1: DbName1a, RsNum1: "",
                RptLevel1: RptLevel1a, RptDate1: RptDate1a, RptDate2: RptDate2a);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(lst1);

            lst1 = CustomFunctions.JsonStringToList<CustomReportClasses.SurveySumm01>(JsonDs1a, "Table");

            if (lst1.Count > 0)
            {
                foreach (var item in lst1)
                {
                    item.comcod = ZoneName1a;
                    item.zilacod = "Normal";
                    if (RptLevel1a != "TOTAL" && item.unitcod == "000000000")
                        item.zilacod = "Bold";
                    else if (RptLevel1a == "UPAZILA" && item.unitcod.Substring(4, 5) == "00000")
                        item.zilacod = "Bold";
                    else if (RptLevel1a == "MOUZA" && item.unitcod.Substring(6, 3) == "000")
                        item.zilacod = "Bold";

                    item.upzilacod = "Black";
                    if (RptLevel1a != "TOTAL" && item.unitcod == "000000000")
                        item.upzilacod = "Blue";
                    else if ((RptLevel1a == "UPAZILA" || RptLevel1a == "MOUZA") && item.unitcod.Substring(4, 5) == "00000")
                        item.upzilacod = "Maroon";
                }
                this.TotalZilaCount1 += lst1[0].zilacnt;
                this.TotalUpaZilaCount1 += lst1[0].upzcnt;
                this.TotalMouzaCount1 += lst1[0].moucnt;
                this.TotalKhat1 += lst1[0].nokht;
                this.TotStatus01 += lst1[0].status01;
                this.TotStatus02 += lst1[0].status02;
                this.TotStatus03 += lst1[0].status03;
                this.TotStatus04 += lst1[0].status04;
                this.TotStatus05 += lst1[0].status05;
                this.TotStatus06 += lst1[0].status06;
                this.TotStatus07 += lst1[0].status07;
                this.TotStatus08 += lst1[0].status08;
                this.TotStatus10 += lst1[0].rdhorcnt;
                this.TotStatus11 += lst1[0].hordcnt;

            }
            return await Task.FromResult(lst1);
        }

        private async Task<bool> PrintViewLevelWiseKhatianEntryStatus()
        {
            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);
            var list1 = this.SurveyList1.CopyList();
            list1.Add(new CustomReportClasses.SurveySumm01()
            {
                comcod = "",
                zilacod = "",
                zilanam = "",
                upzilacod = "",
                upzilanam = "",
                unitcod = "",
                mouzanam = "",
                nokht = 0,
                status01 = 0,
                status02 = 0,
                status03 = 0,
                status04 = 0,
                status05 = 0,
                status06 = 0,
                status07 = 0,
                status08 = 0,
                rdhorcnt = 0,
                hordcnt = 0
            });

            list1.Add(new CustomReportClasses.SurveySumm01()
            {
                comcod = "সর্বমোট",
                zilacod = "Bold",
                zilanam = this.TotalZilaCount1.ToString("00") + "টি জেলা",
                upzilacod = "Maroon",
                upzilanam = this.TotalUpaZilaCount1.ToString("00") + "টি উপজেলা/থানা",
                unitcod = "000000000",
                mouzanam = this.TotalMouzaCount1.ToString("#,##0") + "টি মৌজা",
                nokht = this.TotalKhat1,
                status01 = this.TotStatus01,
                status02 = this.TotStatus02,
                status03 = this.TotStatus03,
                status04 = this.TotStatus04,
                status05 = this.TotStatus05,
                status06 = this.TotStatus06,
                status07 = this.TotStatus07,
                status08 = this.TotStatus08,
                rdhorcnt = this.TotStatus10,
                hordcnt = this.TotStatus11,

            });

            string ZoneZilaThana = "";// Thana1 + zila1a[0].unitnam + " জেলা, " + zone1a[0].comsnam;
            list3[0].RptCompName = "ভূমি রেকর্ড ও জরিপ অধিদপ্তর, বাংলাদেশ";
            list3[0].RptParVal1 = this.cmbRptLevel.Text.Trim().Replace("ভিত্তিক", "").Trim() + " ও স্তর ভিত্তিক অগ্রগতির প্রতিবেদন";// "মৌজার তালিকা - " + ZoneZilaThana;// (স্তর - " + strLevels + ")";
            LocalReport rpt1 = await LandInfoReportSetup.GetLocalReport("LandInfo.RptSurveySumm01", list1, null, list3);
            string WindowTitle1 = list3[0].RptParVal1;
            string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
            string RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));
            await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode);
            return await Task.FromResult(true);
        }

        private async Task<List<CustomReportClasses.SurveyUserSumm01>> SummaryOfSurveyUserList1(string ZoneCode1a, string DbName1a, string RptLevel1a,
            string ZoneName1a, string RptDate1a, string RptDate2a)
        {
            var lst1 = new List<CustomReportClasses.SurveyUserSumm01>();
            var pap1 = this.uimLis1.SetParamSysSurveyUserSummary01(CompCode1: ZoneCode1a, DbName1: DbName1a, RsNum1: "201901",
                RptLevel1: RptLevel1a, RptDate1: RptDate1a, RptDate2: RptDate2a);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(lst1);

            lst1 = CustomFunctions.JsonStringToList<CustomReportClasses.SurveyUserSumm01>(JsonDs1a, "Table");
            if (lst1.Count > 0)
            {
                foreach (var item in lst1)
                {
                    item.comcod = ZoneName1a;
                    item.zilacod = "Normal";
                    if (RptLevel1a != "TOTAL" && item.unitcod == "000000000")
                        item.zilacod = "Bold";
                    else if (RptLevel1a == "UPAZILA" && item.unitcod.Substring(4, 5) == "00000")
                        item.zilacod = "Bold";
                    else if (RptLevel1a == "MOUZA" && item.unitcod.Substring(6, 3) == "000")
                        item.zilacod = "Bold";

                    item.upzilacod = "Black";
                    if (RptLevel1a != "TOTAL" && item.unitcod == "000000000")
                        item.upzilacod = "Blue";
                    else if ((RptLevel1a == "UPAZILA" || RptLevel1a == "MOUZA") && item.unitcod.Substring(4, 5) == "00000")
                        item.upzilacod = "Maroon";
                }
            }
            return await Task.FromResult(lst1);
        }

        private async Task<bool> GridViewUserWiseKhatianEntryStatus()
        {
            this.stkpLevelWiseReport.Visibility = Visibility.Collapsed;
            this.stkpUserWiseReport.Visibility = Visibility.Visible;

            var lis1opt1 = new List<ZoneReportOptions>();
            this.dgvSurveyUserSum1.ItemsSource = null;
            this.SurveyUserList1.Clear();
            string ZoneCode1a = ((ComboBoxItem)this.cmbZone.SelectedItem).Tag.ToString();
            if (ZoneCode1a != "ALLZONES")
            {
                lis1opt1.Add(new ZoneReportOptions()
                {
                    ZoneCode1a = ((ComboBoxItem)this.cmbZone.SelectedItem).Tag.ToString(),
                    ZoneName1a = ((ComboBoxItem)this.cmbZone.SelectedItem).Content.ToString(),
                    DbName1a = ((ComboBoxItem)this.cmbZone.SelectedItem).Uid
                });
            }
            else
            {
                foreach (var item in CustomBaseInfo.AllZoneInfList)
                {
                    lis1opt1.Add(new ZoneReportOptions()
                    {
                        ZoneCode1a = item.comcod,
                        ZoneName1a = item.comsnam,
                        DbName1a = item.zonedbname
                    });
                }
            }

            string RptLevel1a = ((ComboBoxItem)this.cmbRptLevel.SelectedItem).Uid;
            string RptDate1a = this.xctk_dtpFrom.Text;
            string RptDate2a = this.xctk_dtpTo.Text;

            foreach (var item in lis1opt1)
            {
                var lst1a = await this.SummaryOfSurveyUserList1(item.ZoneCode1a, item.DbName1a, RptLevel1a, item.ZoneName1a, RptDate1a, RptDate2a);
                if (lst1a.Count > 0)
                    this.SurveyUserList1 = this.SurveyUserList1.Union(lst1a).ToList();
            }
            string usrid1 = "";
            if (this.autoUserSearch.SelectedValue != null)
            {
                usrid1 = this.autoUserSearch.SelectedValue.ToString();
                this.SurveyUserList1 = this.SurveyUserList1.FindAll(x => x.usrid == usrid1).ToList();
            }
            this.btnFindUser.Visibility = (usrid1.Length > 0 ? Visibility.Hidden : Visibility.Visible);

            this.dgvSurveyUserSum1.ItemsSource = this.SurveyUserList1;
            this.dgvSurveyUserSum1.SelectedIndex = 0;
            return await Task.FromResult(true);
        }

        private async Task<bool> PrintViewUserWiseKhatianEntryStatus()
        {
            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);
            var list1 = this.SurveyUserList1.CopyList();

            string ZoneZilaThana = "";// Thana1 + zila1a[0].unitnam + " জেলা, " + zone1a[0].comsnam;
            list3[0].RptCompName = "ভূমি রেকর্ড ও জরিপ অধিদপ্তর, বাংলাদেশ";
            list3[0].RptParVal1 = "ইউজার ভিত্তিক অগ্রগতির প্রতিবেদন";// "মৌজার তালিকা - " + ZoneZilaThana;// (স্তর - " + strLevels + ")";
            LocalReport rpt1 = await LandInfoReportSetup.GetLocalReport("LandInfo.RptSurveyUserSumm01", list1, null, list3);
            string WindowTitle1 = list3[0].RptParVal1;
            string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
            string RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));
            await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode);
            return await Task.FromResult(true);
        }
    }


    /*
    select zilacod=left(a.unitcod,4)+'00000', upzilacod=left(a.unitcod,6)+'000', a.unitcod, zilanam=b.UNITNAM, upzilanam=c.UNITNAM, mouzanam=D.UNITNAM,  count(*) as nokht 
       from ((dbo_lis.LINFO00 a left join dbo.AREAINF b on left(a.unitcod,4)+'00000' = b.UNITCOD)
       left join dbo.AREAINF c on left(a.unitcod,6)+'000' = c.UNITCOD) left join dbo.AREAINF d on a.unitcod = d.UNITCOD
       where a.RSNUM='201901' group by a.unitcod, b.UNITNAM, c.UNITNAM, d.UNITNAM ORDER BY A.UNITCOD

   select zilacod=left(a.unitcod,4)+'00000', upzilacod=left(a.unitcod,6)+'000', a.unitcod, zilanam=b.UNITNAM, upzilanam=c.UNITNAM, mouzanam=D.UNITNAM,  count(*) as nokht 
       into #tbl1 from ((dbo_lis.LINFO00 a left join dbo.AREAINF b on left(a.unitcod,4)+'00000' = b.UNITCOD)
       left join dbo.AREAINF c on left(a.unitcod,6)+'000' = c.UNITCOD)
       left join dbo.AREAINF d on a.unitcod = d.UNITCOD
       where a.RSNUM='201901' group by a.unitcod, b.UNITNAM, c.UNITNAM, d.UNITNAM
       ORDER BY A.UNITCOD

   select zilacod, upzilacod, zilanam, upzilanam,  sum(nokht) as nokht from #tbl1 group by zilacod, upzilacod, zilanam, upzilanam order by upzilacod

   drop table #tbl1
    */
}
