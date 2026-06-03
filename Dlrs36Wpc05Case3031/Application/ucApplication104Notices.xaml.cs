using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs14RptCaseLib.CaseInfo;
using Dlrs31Wpfc00;
using Dlrs31Wpfc00.UserControls;
using Microsoft.Reporting.WinForms;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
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

namespace Dlrs36Wpc05Case3031.Application
{
    /// <summary>
    /// Interaction logic for ucApplication104Notices.xaml
    /// </summary>
    public partial class ucApplication104Notices : UserControl
    {

        private bool FrmInitialized = false;
        private int EntryEditStep1 = 0;     // 0 - আপত্তি মামলা,   1 - আপিল মামলা

        private string StatusInfo1 = "Notice1"; // "Notice1" ; 

        private bool IsEntryEditBlockd = false;
        private string MouzaEntryStatus = "চলমান";
        private string usrid1 = CustomBaseInfo.SignedInUserList[0].rescode;

        private List<CustomViewClasses.AreaListViewItem> CaseAppDivisionAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> CaseAppDistrictAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> CaseAppThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();

        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();
        private List<CustomViewClasses.AreaListViewItem> SurveyThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> MouzaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.MapSheetInfoList> MapSheetInfoList1 = new List<CustomViewClasses.MapSheetInfoList>();
        private List<CustomViewClasses.UserKhatListViewItem> UserKhatList1 = new List<CustomViewClasses.UserKhatListViewItem>();
        private List<CustomViewClasses.UserCaseListViewItem> UserCaseList1 = new List<CustomViewClasses.UserCaseListViewItem>();
        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();
        private uimLisGeneral uimGen1 = new uimLisGeneral();

        private CustomViewClasses uimGen2 = new CustomViewClasses();
        public ObservableCollection<CustomReportClasses.ReportCaseApplicationfornotice> DataList { get; set; }
        private List<CustomReportClasses.ReportCaseApplicationfornotice> Application00List = new List<CustomReportClasses.ReportCaseApplicationfornotice>();

        private List<CustomReportClasses.ReportCaseApplicationfornotice> SelectedApplications = new List<CustomReportClasses.ReportCaseApplicationfornotice>();
        public List<CustomClasses.ResInfCodeBook> LocalStaffList = new List<CustomClasses.ResInfCodeBook>();
        private List<CustomClasses.UserInterfaceAuth.AppUserList> UserList1Master = new List<CustomClasses.UserInterfaceAuth.AppUserList>();
        private uimLscCase3031 uimLsc1 = new uimLscCase3031();
        private List<CustomClasses.lsc_notice> CaseNoticeList1 = new List<CustomClasses.lsc_notice>();
        private List<CustomReportClasses.ReportCaseApplication> Application01List = new List<CustomReportClasses.ReportCaseApplication>();

        public List<CustomClasses.lsc_apply01> ListApply01Applicant = new List<CustomClasses.lsc_apply01>();
        public List<CustomClasses.lsc_apply01> ListApply01Opponent = new List<CustomClasses.lsc_apply01>();
        public List<CustomClasses.lsc_apply00> aplicationlist = new List<CustomClasses.lsc_apply00>();
        private List<CustomClasses.PublicUserInfo> pubuserinfo = new List<CustomClasses.PublicUserInfo>();

        public ucApplication104Notices()
        {

            InitializeComponent();
        }

        public ucApplication104Notices(int Step1 = 0, string Status1 = "Notice1")
        {
            InitializeComponent();

            this.EntryEditStep1 = Step1;
            this.StatusInfo1 = Status1;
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
                await this.BindZonesList();
                await this.Objects_On_Init();
                await this.GetResInfList();
                this.FrmInitialized = true;
                this.cmbCaseType.SelectedIndex = this.EntryEditStep1;
                this.cmbKhatStatus.SelectedIndex = this.EntryEditStep1 + 3;
                var filterlist = this.LocalStaffList.Where(x => CustomBaseInfo.SignedInUserList.Any(u => u.rescode == x.rescode)
                                    && !string.IsNullOrWhiteSpace(x.rescode + x.resdesc1)).Take(100).ToList();
                this.autoUserSearch.ItemsSource = filterlist;
                this.autoUserSearch.SelectedValue = filterlist.FirstOrDefault()?.rescode;

            }
        }

        private async Task<bool> Objects_On_Init()
        {
            this.dtpDateFrom.Value = DateTime.Today.AddDays(-30);
            this.dtpDateTo.Value = DateTime.Today;
            this.dtpDateFrom1.Value = DateTime.Today.AddDays(-30);
            this.dtpDateTo1.Value = DateTime.Today;
            this.dtpNoticeCirDate1.Value = DateTime.Today;
            this.dtpNoticeExeDate1.Value = DateTime.Today;
            return await Task.FromResult(true);
        }
        private async Task<bool> GetResInfList()
        {
            string ZoneToFind = "%";
            string ZoneUser = "%";
            var pap1 = this.uimGen1.SetParamSysUserList(ZoneToFind, ZoneUser);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(true);

            this.UserList1Master = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.AppUserList>(JsonDs1a, "Table");
            this.LocalStaffList = CustomBaseInfo.StaffList.CopyList();
            this.LocalStaffList.ForEach(item =>
            {
                item.resdesc1 = item.resdesc1.Substring(6).Trim();
                var userItem = this.UserList1Master.FirstOrDefault(x => x.rescode == item.rescode);
                if (userItem != null)
                {
                    item.resdesc1 = item.resdesc1 + " (সাইন-ইন আইডি : " + userItem.signinnam.Trim() + ")";
                }
            });
            return await Task.FromResult(true);
        }

        private async Task<bool> BindZonesList()
        {           
            this.cmbZoneToFind.Items.Clear();
            if (CustomBaseInfo.AllZoneInfList.Count > 1)
                this.cmbZoneToFind.Items.Add(new ComboBoxItem { Content = "জোন নির্বাচন করুন", Tag = "XXXX", Uid = "XXXXXXXXXXXX" });

            foreach (var item in CustomBaseInfo.AllZoneInfList)
                this.cmbZoneToFind.Items.Add(new ComboBoxItem { Content = item.comsnam, Tag = item.comcod, Uid = item.zonedbname });

            this.cmbZoneToFind.SelectedIndex = 0;
            this.cmbZoneToFind.IsEnabled = (this.cmbZoneToFind.Items.Count > 1);

            return await Task.FromResult(true);
        }

        private void cmbCaseType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.cmbCaseType.Foreground = ((ComboBoxItem)this.cmbCaseType.SelectedItem).Foreground;
            this.cmbCaseType.Uid = ((ComboBoxItem)this.cmbCaseType.SelectedItem).Uid;

        }

        private async void cmbZoneToFind_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            this.cmbRSNum.ItemsSource = null;
            this.SurveyList1.Clear();
            await GetSurveyInformation();
            await GetCaseAppDivisionDistrictThanaList();
        }

        private async Task<bool> GetCaseAppDivisionDistrictThanaList()
        {
            //string dbName1 = await WpfProcessClass.FindDbName();
            string ZoneId = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            string ZoneDbName = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Uid.ToString();

            var pap1 = uimGen1.SetParamSysAreaInfCodeBook(ZoneId, "%", "1");

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.CaseAppDivisionAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");

            var pap2 = uimGen1.SetParamSysAreaInfCodeBook(ZoneId, "%", "2");
            string JsonDs1b = await WpfProcessClass.GetDlrsAppJsonData(pap2); 
            if (JsonDs1b == null)
                return await Task.FromResult(false);

            this.CaseAppDistrictAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1b, "Table");

            var pap3 = uimGen1.SetParamSysAreaInfCodeBook(ZoneId, "%", "3");
            string JsonDs1c = await WpfProcessClass.GetDlrsAppJsonData(pap3);
            if (JsonDs1c == null)
                return await Task.FromResult(false);

            this.CaseAppThanaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1c, "Table");

            return await Task.FromResult(true);
        }

        private async Task<bool> GetSurveyInformation()
        {
            string ZoneId = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            string ZoneDbName = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Uid.ToString();
            if (ZoneId == "XXXX")
                return await Task.FromResult(false);
            this.cmbRSNum.IsEnabled = true;
            var pap1 = this.uimLinf1.SetParamForSurveyPrimaryInfo(_CompCode: ZoneId, _rsnum1: "%");
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
            this.SurveyList1.Clear();
            int sl1 = 1;
            foreach (DataRow dr1 in ds1.Tables[0].Rows)
            {
                this.SurveyList1.Add(new CustomReportClasses.RptSurveyInfo01()
                {
                    slnum = CustomFunctions.UnicodeNumEng2Ban(sl1.ToString()) + ".",
                    rsnum = dr1["rsnum"].ToString(),
                    rsnumb = CustomFunctions.UnicodeNumEng2Ban(dr1["rsnum"].ToString()),
                    rsname = dr1["rsname"].ToString(),
                    rsdesc = dr1["rsdesc"].ToString(),
                    rsstatus = dr1["rsstatus"].ToString()
                });
                sl1++;
            }
            this.SurveyList1 = this.SurveyList1.OrderByDescending(x => x.rsnum).ToList();
            this.cmbRSNum.ItemsSource = this.SurveyList1;
            this.cmbRSNum.IsEnabled = (this.SurveyList1.Count > 1);
            this.cmbRSNum.SelectedIndex = 0;
            return await Task.FromResult(true);
        }

        private async void CmbRSNum_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {


            this.autoDistSearch.SelectedValue = null;
            this.autoThanaSearch.SelectedValue = null;
            this.autoMouzaSearch.SelectedValue = null;
            this.lblDiviName.Content = "";
            this.lblDiviName.Tag = "";
            this.SurveyThanaAreaList.Clear();
            if (this.cmbRSNum.SelectedValue == null)
                return;

            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string ZoneId = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            if (ZoneId == "XXXX")
                return;

            var pap1 = this.uimLinf1.SetParamForSurveyThanaInfoList(ZoneId, rsnum1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            this.SurveyThanaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");

        }

        private void CmbKhatStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.cmbKhatStatus.Foreground = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Foreground;
        }

        private async void AutoDistSearch_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
        {
            string tag1 = "00";// this.autoDivSearch.SelectedValue.ToString().Substring(0, 2);
            if (string.IsNullOrEmpty(args.Pattern))
                args.CancelBinding = true;
            else
                args.DataSource = await this.GetAreaNameList(args.Pattern, tag1);// this.GetDistrictName(args.Pattern, tag1);
            this.autoDistSearch.ToolTip = null;
        }

        private async Task<ObservableCollection<CustomViewClasses.AreaListViewItem>> GetAreaNameList(string Pattern, string tag1)
        {
            Pattern = CustomFunctions.UnicodeNumEng2Ban(Pattern);
            ObservableCollection<CustomViewClasses.AreaListViewItem> lst1 = new ObservableCollection<CustomViewClasses.AreaListViewItem>();
            switch (tag1.Length)
            {
                case 2:
                    //lst1 = new ObservableCollection<CustomViewClasses.AreaListViewItem>(
                    //WpfProcessClass.DistrictAreaList.Where((x, match) => (x.unitcod.Substring(0, 2) == tag1.Substring(0, 2) && x.unitdesc1.Trim().Contains(Pattern.Trim()))).Take(100).OrderBy(y=>y.unitnam));

                    lst1 = new ObservableCollection<CustomViewClasses.AreaListViewItem>(
                     WpfProcessClass.DistrictAreaList.Where((x, match) => (x.unitdesc1.Trim().Contains(Pattern.Trim()))).Take(100).OrderBy(y => y.unitnam));
                    lst1 = new ObservableCollection<CustomViewClasses.AreaListViewItem>(lst1.Where(x => this.SurveyThanaAreaList.Any(y => y.unitcod1 == x.unitcod)));
                    break;
                case 4:
                    lst1 = new ObservableCollection<CustomViewClasses.AreaListViewItem>(
                        WpfProcessClass.ThanaAreaList.Where((x, match) => (x.unitcod.Substring(0, 4) == tag1.Substring(0, 4) && x.unitdesc1.Trim().Contains(Pattern.Trim()))).Take(100).OrderBy(y => y.unitnam));
                    lst1 = new ObservableCollection<CustomViewClasses.AreaListViewItem>(lst1.Where(x => this.SurveyThanaAreaList.Any(y => y.unitcod == x.unitcod)));
                    break;
                case 6:
                    lst1 = new ObservableCollection<CustomViewClasses.AreaListViewItem>(
                        this.MouzaAreaList.Where((x, match) => (x.unitcod.Substring(0, 6) == tag1.Substring(0, 6) && x.unitdesc1.Trim().Contains(Pattern.Trim()))).Take(100).OrderBy(y => y.unitnam));
                    break;
                case 9:
                    break;

            }
            return await Task.FromResult(lst1);
        }

        private void AutoAreaSearch_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            AutoComplete auc1 = (AutoComplete)sender;
            if (auc1.ContextMenu.Items.Count > 0)
            {
                auc1.ContextMenu.PlacementTarget = auc1; //sender as UIElement;
                auc1.ContextMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Top;
                auc1.ContextMenu.IsOpen = true;
            }
        }

        private void AutoDistSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.autoDistSearch.ContextMenu.Items.Clear();
            var list1 = this.CaseAppDistrictAreaList.OrderBy(x => x.unitnam).ToList();

            foreach (CustomViewClasses.AreaListViewItem dist1 in list1)
            {
                if (this.SurveyThanaAreaList.FindAll(x => x.unitcod1 == dist1.unitcod).Count > 0)
                {
                    MenuItem mnui1 = new MenuItem() { Header = dist1.unitdesc1.Trim(), Tag = dist1.unitcod, Uid = "District" };
                    mnui1.Click += autoSearch_ContextMenu_MouseClick;// this.autoDistSearch_ContextMenu_MouseClick;
                    this.autoDistSearch.ContextMenu.Items.Add(mnui1);
                }
            }
            this.AutoAreaSearch_MouseDoubleClick(sender, null);
        }


        private void autoSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            string uid1 = ((MenuItem)sender).Uid.ToString();
            AutoComplete auc1 = (uid1 == "District" ? this.autoDistSearch : (uid1 == "Thana" ? this.autoThanaSearch : this.autoMouzaSearch));

            auc1.ItemsSource = (uid1 == "District" ? this.CaseAppDistrictAreaList : (uid1 == "Thana" ? this.CaseAppThanaAreaList : this.MouzaAreaList));
            auc1.SelectedValue = ((MenuItem)sender).Tag.ToString().Trim();
            auc1.ToolTip = ((MenuItem)sender).Header.ToString().Trim();
        }

        private async void AutoAreaSearch_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string name1 = ((AutoComplete)sender).Name.ToString();
            string tag1 = (name1 == "autoDistSearch" ? "DISTRICT" : (name1 == "autoThanaSearch" ? "THANA" : "MOUZA"));
            if (name1 == "autoDistSearch")
            {
                if (this.autoDistSearch.SelectedValue == null)
                    return;

                this.autoThanaSearch.SelectedValue = null;
                this.autoMouzaSearch.SelectedValue = null;
                string tag1v = this.autoDistSearch.SelectedValue.ToString().Substring(0, 2) + "0000000";
                var div1 = this.CaseAppDivisionAreaList.FindAll(x => x.unitcod == tag1v).ToList();
                if (div1.Count > 0)
                {
                    this.lblDiviName.Content = div1[0].unitdesc1;
                    this.lblDiviName.Tag = div1[0].unitcod;
                }
            }

            else
            {
                await this.ValidateAreaSelection(tag1);
            }
        }

        private async Task<bool> ValidateAreaSelection(string area1 = "ALL") // "DISTRICT" "THANA" "MOUZA"
        {
            string dist1 = (this.autoDistSearch.SelectedValue == null ? "BBBB" : this.autoDistSearch.SelectedValue.ToString().Substring(0, 4));
            string thana1 = (this.autoThanaSearch.SelectedValue == null ? "CCCCCC" : this.autoThanaSearch.SelectedValue.ToString().Substring(0, 6));
            string mouza1 = (this.autoMouzaSearch.SelectedValue == null ? "XXXXXXXXXX" : this.autoMouzaSearch.SelectedValue.ToString());
            bool isValid = true;

            switch (area1)
            {
                case "DISTRICT":
                    if (dist1 != thana1.Substring(0, 4))
                    {
                        this.autoThanaSearch.SelectedValue = null;
                        this.autoMouzaSearch.SelectedValue = null;
                        isValid = false;
                    }
                    break;
                case "THANA":
                    if (dist1 != thana1.Substring(0, 4))
                        this.autoThanaSearch.SelectedValue = null;

                    if (thana1 != mouza1.Substring(0, 6))
                    {
                        this.autoMouzaSearch.SelectedValue = null;
                        isValid = false;
                    }
                    break;
                case "ALL":
                    if (this.autoDistSearch.SelectedValue == null || this.autoThanaSearch.SelectedValue == null || this.autoMouzaSearch.SelectedValue == null)
                        return false;
                    break;
                default:
                    break;
            }
            //if (!isValid)
            //{
            //    this.lblThanaCode.Content = "";
            //}
            return await Task.FromResult(true);
        }

        private async void AutoThanaSearch_PatternChanged(object sender, Dlrs31Wpfc00.UserControls.AutoComplete.AutoCompleteArgs args)
        {
            if (this.autoDistSearch.SelectedValue == null)
                return;

            string tag1 = this.autoDistSearch.SelectedValue.ToString().Substring(0, 4);
            if (string.IsNullOrEmpty(args.Pattern))
                args.CancelBinding = true;
            else
                args.DataSource = await this.GetAreaNameList(args.Pattern, tag1);// this.GetThanaName(args.Pattern, tag1);
            this.autoThanaSearch.ToolTip = null;
        }

        private async void AutoMouzaSearch_PatternChanged(object sender, Dlrs31Wpfc00.UserControls.AutoComplete.AutoCompleteArgs args)
        {
            if (this.autoThanaSearch.SelectedValue == null)
                return;

            string tag1 = this.autoThanaSearch.SelectedValue.ToString().Substring(0, 6);
            if (string.IsNullOrEmpty(args.Pattern))
                args.CancelBinding = true;
            else
                args.DataSource = await this.GetAreaNameList(args.Pattern, tag1);// this.GetMouzaName(args.Pattern, tag1);
            this.autoMouzaSearch.ToolTip = null;
        }

        private async void AutoMouzaSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.MouzaAreaList.Clear();
            this.autoMouzaSearch.ContextMenu.Items.Clear();
            this.autoMouzaSearch.ContextMenu.Items.Clear();

            await this.ValidateAreaSelection("THANA");
            if (this.autoThanaSearch.SelectedValue == null)
                return;

            string tag1 = this.autoThanaSearch.SelectedValue.ToString();
            this.MouzaAreaList.Clear();
            //CustomClasses.ProcessAccessParams pap1 = uimGen1.SetParamAreaInfCodeBook(CustomBaseInfo.AppComCode, tag1.Substring(0, 6), "4");
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string ZoneId = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            string ZoneDbName = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Uid.ToString();

            var pap1 = this.uimLinf1.SetParamForRsMouzaInfoList(ZoneId, rsnum1, tag1.Substring(0, 6)); // (CustomBaseInfo.AppComCode, rsnum1, tag1.Substring(0, 6));
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;
            this.MouzaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");
            //this.MouzaAreaList = await WpfProcessClass.GetPermittedArea(this.MouzaAreaList);

            string dist1 = this.autoThanaSearch.SelectedValue.ToString().Substring(0, 6);
            var list1 = this.MouzaAreaList.FindAll(x => x.unitcod.Substring(0, 6) == dist1).OrderBy(y => y.unitnam).ToList();
            foreach (CustomViewClasses.AreaListViewItem thana1 in list1)
            {
                MenuItem mnui1 = new MenuItem() { Header = thana1.unitdesc1.Trim(), Tag = thana1.unitcod, Uid = "Mouza" };
                mnui1.Click += autoSearch_ContextMenu_MouseClick;
                this.autoMouzaSearch.ContextMenu.Items.Add(mnui1);
            }
            this.AutoAreaSearch_MouseDoubleClick(sender, null);
        }
        private async void AutoThanaSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.autoThanaSearch.ContextMenu.Items.Clear();
            await this.ValidateAreaSelection("DISTRICT");
            if (this.autoDistSearch.SelectedValue == null)
                return;

            //this.autoMouzaSearch.SelectedValue = null;
            string dist1 = this.autoDistSearch.SelectedValue.ToString().Substring(0, 4);
            var list1 = this.CaseAppThanaAreaList.FindAll(x => x.unitcod.Substring(0, 4) == dist1).OrderBy(y => y.unitnam).ToList();
            //list1 = await WpfProcessClass.GetPermittedArea(list1);// WpfProcessClass.GetPermittedArea(list1);
            foreach (CustomViewClasses.AreaListViewItem thana1 in list1)
            {
                if (this.SurveyThanaAreaList.FindAll(x => x.unitcod == thana1.unitcod).Count > 0)
                {
                    MenuItem mnui1 = new MenuItem() { Header = thana1.unitdesc1.Trim(), Tag = thana1.unitcod, Uid = "Thana" };
                    mnui1.Click += autoSearch_ContextMenu_MouseClick;// this.autoThanaSearch_ContextMenu_MouseClick;
                    this.autoThanaSearch.ContextMenu.Items.Add(mnui1);
                }
            }
            this.AutoAreaSearch_MouseDoubleClick(sender, null);
        }



        private async Task<bool> RetriveUserCasePermissionInfo()
        {
            try
            {
                foreach (var item in this.MapSheetInfoList1)
                    item.mapref = "Active";

                this.UserKhatList1.Clear();
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                if (this.autoMouzaSearch.SelectedValue == null)
                    return await Task.FromResult(false);
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
                var pap1 = this.uimLinf1.SetParamShowUserKhatianInfo01(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _userid1: this.usrid1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);
                //this.UserKhatList1 = CustomFunctions.JsonStringToList<CustomViewClasses.UserKhatListViewItem>(JsonDs1a, "Table");
                this.UserCaseList1 = CustomFunctions.JsonStringToList<CustomViewClasses.UserCaseListViewItem>(JsonDs1a, "Table");
                var originalList = new List<CustomViewClasses.UserCaseListViewItem>(UserCaseList1);
                UserCaseList1.Clear();
                foreach (var item in originalList)
                {
                    if (!string.IsNullOrEmpty(item.bid) && !string.IsNullOrEmpty(item.aid))
                    {

                        var aidParts = item.aid.Split(',');


                        foreach (var aidPart in aidParts)
                        {
                            if (!string.IsNullOrEmpty(aidPart))
                            {

                                var newItem = new CustomViewClasses.UserCaseListViewItem
                                {
                                    rsnum = item.rsnum,
                                    unitcod = item.unitcod,
                                    slnum = item.slnum,
                                    useride = item.useride,
                                    bid = item.bid,
                                    aid = aidPart,
                                    useridb = item.useridb,
                                    usernam = item.usernam,
                                    signinnam = item.signinnam,
                                    bidAidConcat = item.bid + aidPart
                                };

                                UserCaseList1.Add(newItem);
                            }
                        }
                    }
                }


                string casestusys = "";
                var pap12 = uimLsc1.SetParamLscCaseApplicationList02(CompCode: CustomBaseInfo.AppComCode, unitcod1a: unitcod1, Status1a: casestusys);
                string JsonDs2a = await WpfProcessClass.GetDlrsAppJsonData(pap12);
                this.Application01List = CustomFunctions.JsonStringToList<CustomReportClasses.ReportCaseApplication>(JsonDs2a, "Table");
                var filteredApplication01List = Application01List.Where(app => UserCaseList1.Any(uc => uc.bidAidConcat.Trim().Equals(app.lscapplid.Trim(), StringComparison.OrdinalIgnoreCase))).ToList();
                this.Application01List = filteredApplication01List;


            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-19a: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                                                MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }



        private async void BtnNewNext_Click(object sender, RoutedEventArgs e)
        {


            if (this.autoDistSearch.SelectedValue == null || this.autoThanaSearch.SelectedValue == null || this.autoMouzaSearch.SelectedValue == null)
            {

                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক মৌজা নির্বাচন করুন।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning, MessageBoxResult.OK);
                return;
            }

            this.txtAttndOffice.Text = this.autoThanaSearch.Text.Split('-').Last().Trim();
            await RetriveUserCasePermissionInfo();
            await GetFinalApplicationList();
            await GetFinalNtcList();

            if (this.btnNewNext.Content.ToString() == "পরবর্তী মৌজা নির্বাচন")
            {
                this.btnNewNext.Content = "মৌজাটি নির্বাচিত হোক";
                this.gridshownotice01.Visibility = Visibility.Collapsed;
                this.stkpSelectMouza.IsEnabled = true;
                //this.stpkshetpanel01.IsEnabled = true;
                this.stkPrintRpt01.Visibility = Visibility.Collapsed;
                this.gridshownotice02.Visibility = Visibility.Collapsed;
                await ClearScreenContentsnotice();
                return;
            }
            if (this.autoMouzaSearch.SelectedValue == null)
                return;

            this.btnNewNext.Content = "পরবর্তী মৌজা নির্বাচন";
            this.stkpSelectMouza.IsEnabled = false;
            // this.stpkshetpanel01.IsEnabled= false;
            this.stkPrintRpt01.Visibility = Visibility.Visible;
            this.gridshownotice01.Visibility = Visibility.Visible;
            System.Threading.Thread.Sleep(1000);


        }


        private async Task<bool> GetFinalApplicationList()
        {
            this.dgvApplicationList.ItemsSource = null;
            this.Application00List.Clear();
            string AppComCode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            string unitcod = this.autoMouzaSearch.SelectedValue.ToString();
            string CaseType1 = ((ComboBoxItem)this.cmbCaseType.SelectedItem).Tag.ToString();
            string ApplyStatus1 = ((ComboBoxItem)this.cmbcase.SelectedItem).Tag.ToString();
            //string shetnum = this.autoSheetSearch.SelectedValue?.ToString();

            string DateFrom1 = Convert.ToDateTime(this.dtpDateFrom.Value).ToString("dd-MMM-yyyy");// "01-Jun-2024"
            string DateTo1 = Convert.ToDateTime(this.dtpDateTo.Value).ToString("dd-MMM-yyyy");// "30-Jun-2024";
            var pap1 = this.uimLsc1.SetParamLscCaseApplicationListwithoutdag(CompCode: AppComCode1, unitcod1a: unitcod, CaseType1a: CaseType1,
                    DateFrom1a: DateFrom1, DateTo1a: DateTo1, Status1a: ApplyStatus1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                return await Task.FromResult(false);
            }

            this.Application00List = CustomFunctions.JsonStringToList<CustomReportClasses.ReportCaseApplicationfornotice>(JsonDs1a, "Table");
            foreach (var item in this.Application00List)
            {
                item.applydat1 = CustomFunctions.DateToBangla(item.applydat.ToString("dd-MMM-yyyy")).Replace("-", "/");
            }
            string ApplNum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtCasedagnum1s.Text.Trim());
            if (ApplNum1.Length > 0)
                this.Application00List = this.Application00List.FindAll(x => x.pltnum.Equals(ApplNum1, StringComparison.OrdinalIgnoreCase)).ToList();

            string ApplName1 = this.txtCaseApplicantName1.Text.Trim();
            if (ApplName1.Length > 0)
                this.Application00List = this.Application00List.FindAll(x => x.lscapplid.Contains(ApplName1)).ToList();


            string Applkhtnum1 = CustomFunctions.UnicodeNumBan2Eng(this.khtnum1.Text.Trim());
            if (Applkhtnum1.Length > 0)
                this.Application00List = this.Application00List.FindAll(x => x.khtnum.Equals(Applkhtnum1, StringComparison.OrdinalIgnoreCase)).ToList();

            string ApplSplt1 = this.txtCasenoticedag01.Text.Trim();
            if (ApplSplt1.Length > 0)
                this.Application00List = this.Application00List.FindAll(x => x.spltnum.Contains(ApplSplt1)).ToList();

            string ApplNID1 = CustomFunctions.UnicodeNumEng2Ban(this.prsphnum01.Text.Trim());
            string ApplNID2 = CustomFunctions.UnicodeNumBan2Eng(ApplNID1);

            if (ApplNID1.Length > 0)
            {
                this.Application00List = this.Application00List.FindAll(x => x.prsphone1a.Equals(ApplNID1, StringComparison.OrdinalIgnoreCase) || x.prsphone1a.Equals(ApplNID2, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var filteredList = this.Application00List.Where(x => this.Application01List.Any(y => y.lscapplid == x.lscapplid)).ToList();
            for (int i = 0; i < filteredList.Count; i++)
            {
                filteredList[i].slnum = i + 1; // Assuming slnum is a string; adjust if it's an integer
            }
            this.dgvApplicationList.ItemsSource = filteredList; //Application00List;//Application00List;

            return await Task.FromResult(true);
        }


        //print
        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            ComboBoxItem selectedItem = cmbRptName.SelectedItem as ComboBoxItem;

            if (selectedItem != null && selectedItem.Tag.ToString() == "NOTICE01")
            {
                var selectedNotices = dgvNoticeList.Items.Cast<CustomClasses.lsc_notice>().Where(item => item.IsSelected).ToList();

                if (selectedNotices.Count == 0)
                {

                    Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক নোটিশ সিলেক্ট করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning, MessageBoxResult.OK);
                    return;
                }

                await ExecuteNoticeRpt(selectedNotices);
            }
            else
            {
                MessageBox.Show("Please select the correct report type.");
                return;
            }

        }

        private async Task ExecuteNoticeRpt(List<CustomClasses.lsc_notice> selectedNotices)
        {
            // Get the number of sets from the TextBox
            int numberOfSets;
            if (string.IsNullOrWhiteSpace(NumberOfSetsTextBox.Text) ||
                !int.TryParse(NumberOfSetsTextBox.Text, out numberOfSets) || numberOfSets <= 0)
            {
                numberOfSets = 1;
            }

            string[] copyTypes = { "অফিস কপি", "বাদী পক্ষ", "বিবাদী পক্ষ" };

            List<CustomReportClasses.ReportGeneralInfo> PrintSrc = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);
            Hashtable ht1 = new Hashtable();

            foreach (var notice in selectedNotices)
            {
                List<CustomReportClasses.ReportGeneralInfo> list3 = new List<CustomReportClasses.ReportGeneralInfo>();
                CustomReportClasses.ReportGeneralInfo test = new CustomReportClasses.ReportGeneralInfo();

                string AppComCode1 = notice.lscapplid.Substring(3, 4);
                string MamlaNo = notice.LscapplidLast09Digits;
                string AppComCode2 = notice.lscapplid.Substring(3, 4);
                string unitcod1 = notice.lscapplid.Substring(7, 9);
                string CaseType1 = notice.lscapplid.Substring(0, 3);

                var pap12 = this.uimLsc1.SetParamLscIndivCaseApplicationInfo(CompCode: AppComCode1, unitcod1a: unitcod1,
                    lscapplid1a: notice.lscapplid, pubusrid1a: "");
                string JsonDs4a = await WpfProcessClass.GetDlrsAppJsonData(pap12);

                this.aplicationlist = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply00>(JsonDs4a, "Table");
                this.ListApply01Applicant = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs4a, "Table1");
                this.ListApply01Opponent = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs4a, "Table2");

                List<Object> list6 = new List<Object> { aplicationlist, ListApply01Applicant, ListApply01Opponent };
                list3.Add(test);

                string selectedText = autoMouzaSearch.SelectedText?.ToString();
                string mouza = selectedText?.Substring(selectedText.IndexOf('-') + 2);
                string dist = this.autoDistSearch.SelectedText?.ToString();
                string thana = this.autoThanaSearch.SelectedText?.ToString();
                string jlno = selectedText?.Substring(0, 3);

                list3[0].RptParVal1 = mouza.ToString().Trim();
                list3[0].RptParVal2 = thana.Split('-')[1].ToString().Trim();
                list3[0].RptParVal3 = dist.Split('-')[1].ToString().Trim();
                list3[0].RptParVal4 = jlno;
                list3[0].RptParVal5 = this.aplicationlist[0].grnum;
                list3[0].RptParVal6 = notice.lscapplid.Substring(17, 4) + "-" + notice.lscapplid.Substring(21);
                list3[0].RptParVal7 = aplicationlist.FirstOrDefault()?.shetnum;
                list3[0].RptParVal8 = aplicationlist.FirstOrDefault()?.pltnum;
                list3[0].RptParVal9 = this.ListApply01Opponent.FirstOrDefault()?.khtnum;

                LocalReport rpt2 = null;
                if (this.cmbCaseType.Uid == "আপত্তি")
                {
                    rpt2 = await CaseReportSetup.GetLocalReport("CaseInfo.RptObjection1", list6, null, list3);
                }
                else if (this.cmbCaseType.Uid == "আপিল")
                {
                    rpt2 = await CaseReportSetup.GetLocalReport("CaseInfo.RptApilForm", list6, null, list3);
                }

                int totalPrintsForRpt2 = numberOfSets;

                if (rpt2 != null)
                {
                    for (int i = 1; i <= numberOfSets; i++)
                    {
                        await PrintReportDirectly(rpt2);
                    }
                }

                var pap1 = this.uimLsc1.SetParamLscCaseIndividualNotice(CompCode: AppComCode1,
                    lscapplid1a: notice.lscapplid, lscntcid1a: notice.lscntcid);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                if (JsonDs1a == null)
                {
                    MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

                var CaseNoticeList1a = CustomFunctions.JsonStringToList<CustomClasses.lsc_notice>(JsonDs1a, "Table");
                if (CaseNoticeList1a.Count == 0)
                {
                    MessageBox.Show("No notice data found.", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var pap2 = this.uimLsc1.SetParamLscCaseIndividualNoticeList(CompCode: AppComCode1,
                    lscapplid1a: notice.lscapplid, lscntcid1a: notice.lscntcid);
                string JsonDs2a = await WpfProcessClass.GetDlrsAppJsonData(pap2);

                if (JsonDs2a == null)
                {
                    MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

                var CaseNoticeListDetails = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs2a, "Table");
                var item1a = CaseNoticeList1a[0];
                PopulateHashtable(ht1, item1a, notice, MamlaNo);
                var (aptList, bkhList, opponentKhtnum) = ProcessApplicantsAndOpponents(CaseNoticeListDetails);

                if (!string.IsNullOrEmpty(opponentKhtnum))
                {
                    ht1["ParmBDSDAG1"] = opponentKhtnum;
                }

                List<Object> list2 = new List<Object> { ht1, aptList, bkhList };
                string reportName = notice.lscapplid.StartsWith("APL") ? "CaseInfo.RptAplNotice1" : "CaseInfo.RptObjectionNotice1";
                int totalPrintsForCopyTypes = numberOfSets * copyTypes.Length;

                for (int i = 1; i <= numberOfSets; i++)
                {
                    foreach (string copyType in copyTypes)
                    {
                        ht1["CopyType"] = copyType;
                        LocalReport rpt1 = await CaseReportSetup.GetLocalReport(reportName, list2, null, PrintSrc);
                        await PrintReportDirectly(rpt1);
                    }
                }

                int totalPrintsPerSet = copyTypes.Length + 1;
                int totalPrints = totalPrintsPerSet * numberOfSets;

            }
        }


        private void PopulateHashtable(Hashtable ht1, CustomClasses.lsc_notice item1a, CustomClasses.lsc_notice notice, string MamlaNo, string copyType = "")
        {
            ht1["Mouza"] = autoMouzaSearch.SelectedText?.ToString()?.Substring((autoMouzaSearch.SelectedText?.ToString()).IndexOf('-') + 2);
            ht1["Dist"] = this.autoDistSearch.SelectedText?.ToString().Split('-').Last().Trim();
            ht1["City"] = this.autoThanaSearch.SelectedText?.ToString().Split('-').Last().Trim();
            ht1["JlNo"] = autoMouzaSearch.SelectedText?.ToString().Substring(0, 3);
            ht1["Date"] = DateTime.Now.ToString("dd/MMM/yyyy");
            ht1["Mokam"] = item1a.hearplace;
            ht1["Date"] = item1a.lscntcdat;
            ht1["Heardate"] = item1a.heardat;
            ht1["Settledate"] = item1a.heardat;
            ht1["SettleTime"] = item1a.refnote;
            ht1["office"] = item1a.noticetxt;
            ht1["ParmMokam1"] = item1a.hearplace.Trim();
            ht1["ParmMamlaNo"] = MamlaNo;
            ht1["ParmBDSDAG1"] = notice.pltnum;
            ht1["ParmOffice1"] = item1a.noticeplace;
            ht1["parmspltnum"] = notice.spltnum;
            ht1["parmskhtnum"] = item1a.skhtnum;
            ht1["ParmBDSKHA1"] = notice.khtnum;
            ht1["ParmCopyType"] = copyType;
            ht1["refntcid"] = item1a.refntcid;

            var selectedStaff = this.LocalStaffList.FirstOrDefault(staff => staff.rescode == item1a.noticebyid);
            if (selectedStaff != null)
            {
                string fullDescription = selectedStaff.resdesc1;
                int startIndex = fullDescription.IndexOf(" - ") + 3;
                int endIndex = fullDescription.LastIndexOf(" (সাইন-ইন আইডি");
                ht1["ParmSeal1"] = (startIndex > 2 && endIndex > startIndex) ? fullDescription.Substring(startIndex, endIndex - startIndex).Trim() : fullDescription;
            }
            else
            {
                ht1["ParmSeal1"] = "";
            }
        }


        private (List<CustomClasses.lsc_apply01>, List<CustomClasses.lsc_apply01>, string) ProcessApplicantsAndOpponents(List<CustomClasses.lsc_apply01> CaseNoticeListDetails)
        {
            int aptSerial = 1;
            int bkhSerial = 1;
            var aptList = new List<CustomClasses.lsc_apply01>();
            var bkhList = new List<CustomClasses.lsc_apply01>();
            string opponentKhtnum = null;

            foreach (var item in CaseNoticeListDetails)
            {
                // Clone item to avoid mutating the original list
                var newItem = new CustomClasses.lsc_apply01
                {
                    sidetype = item.sidetype,
                    prsname = item.prsname,
                    khtnum = item.khtnum,
                    prsphone = item.prsphone,
                    prsfather = item.prsfather,
                    // Copy other necessary properties
                };

                if (newItem.sidetype == "আপত্তিকারী" || newItem.sidetype == "আপিলকারী")
                {
                    newItem.prsname = ConvertToBanglaNumeral(aptSerial++) + ") " + newItem.prsname;
                    aptList.Add(newItem);
                }
                else if (newItem.sidetype == "আপত্তি প্রতিপক্ষ" || newItem.sidetype == "আপিল প্রতিপক্ষ")
                {
                    newItem.prsname = ConvertToBanglaNumeral(bkhSerial++) + ") " + newItem.prsname;
                    bkhList.Add(newItem);
                    if (opponentKhtnum == null)
                    {
                        opponentKhtnum = newItem.khtnum;
                    }
                }
            }

            return (aptList, bkhList, opponentKhtnum);
        }



        private string ConvertToBanglaNumeral(int number)
        {
            string[] banglaDigits = { "০", "১", "২", "৩", "৪", "৫", "৬", "৭", "৮", "৯" };
            string englishNumber = number.ToString();
            string banglaNumber = string.Empty;

            foreach (char digit in englishNumber)
            {
                banglaNumber += banglaDigits[int.Parse(digit.ToString())];
            }

            return banglaNumber;
        }


        private List<Stream> streams;

        List<string> generatedReportPaths = new List<string>();
        private int currentPageIndex;
        private async Task PrintReportDirectly(LocalReport report)
        {
            string deviceInfo = @"<DeviceInfo>
                        <OutputFormat>EMF</OutputFormat>
                        <PageWidth>8.5in</PageWidth>
                        <PageHeight>11in</PageHeight>
                        <MarginTop>0.25in</MarginTop>
                        <MarginLeft>0.7in</MarginLeft>
                        <MarginRight>0.25in</MarginRight>
                        <MarginBottom>0.25in</MarginBottom>
                    </DeviceInfo>";

            Warning[] warnings;
            string[] streamIds;
            string mimeType;
            string encoding;
            string fileNameExtension;

            try
            {
                streams = new List<Stream>();

                report.Render("IMAGE", deviceInfo, CreateStream, out warnings);

                if (streams.Count == 0)
                {
                    MessageBox.Show("No pages were rendered.", "Print Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                foreach (Stream stream in streams)
                    stream.Position = 0;

                using (PrintDocument printDoc = new PrintDocument())
                {
                    if (!printDoc.PrinterSettings.IsValid)
                    {
                        MessageBox.Show("Error: cannot find the default printer.", "Print Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    printDoc.PrintPage += (sender, e) => PrintPage(sender, e, streams);
                    printDoc.EndPrint += (sender, e) => CleanupStreams(streams);

                    try
                    {
                        currentPageIndex = 0;
                        printDoc.Print();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Printing failed: {ex.Message}", "Print Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error rendering report: {ex.Message}", "Render Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            await Task.CompletedTask;
        }

        private Stream CreateStream(string name, string fileNameExtension, Encoding encoding, string mimeType, bool willSeek)
        {
            Stream stream = new FileStream(System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"{name}.{fileNameExtension}"), FileMode.Create);
            streams.Add(stream);
            return stream;
        }

        private void PrintPage(object sender, PrintPageEventArgs ev, List<Stream> streams)
        {
            Metafile pageImage = new Metafile(streams[currentPageIndex]);
            System.Drawing.Rectangle adjustedRect = new System.Drawing.Rectangle(ev.PageBounds.Left - (int)ev.PageSettings.HardMarginX, ev.PageBounds.Top - (int)ev.PageSettings.HardMarginY, ev.PageBounds.Width, ev.PageBounds.Height);
            ev.Graphics.FillRectangle(System.Drawing.Brushes.White, adjustedRect);
            ev.Graphics.DrawImage(pageImage, adjustedRect);
            currentPageIndex++;
            ev.HasMorePages = (currentPageIndex < streams.Count);
        }

        private void CleanupStreams(List<Stream> streams)
        {
            foreach (Stream stream in streams)
                stream.Close();

            streams.Clear();
        }


        //print
        private void cmbRptName_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void dgvApplicationList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }

        private void dgvApplicationList_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void dgvApplicationList_PreviewKeyDown(object sender, KeyEventArgs e)
        {

        }

        private async void btnShowApplyList_Click(object sender, RoutedEventArgs e)
        {
            await RetriveUserCasePermissionInfo();
            await GetFinalApplicationList();

        }

        private void btnntc01_Click(object sender, RoutedEventArgs e)
        {
            this.dgvHearingPressentobjec1.ItemsSource = null;
            this.dgvApplicationList.ItemsSource = null;
            this.SelectedApplications.Clear();
            if (cmbCaseType.SelectedItem is ComboBoxItem selectedItem)
            {
                string selectedTag = selectedItem.Tag?.ToString();

                if (selectedTag == "APL")
                {
                    txtbNoticeTitle.Text = "প্রজাস্বত্ব বিধিমালা ১৯৫৫ এর ৩১ বিধিমতে আপিল মামলার নোটিশ";
                    txtbNoticeLine1.Text = "যেহেতু প্রজাস্বত্ব বিধিমালা ১৯৫৫ এর ৩১ বিধি মোতাবেক উপরোল্লিখিত আপিল মামলা দায়ের করা হয়েছে এবং বিচারের জন্য";
                    txtbNoticeLine5.Text = "হাজির হয়ে আপনার আপিল মামলার স্বপক্ষে দালিলিক সাক্ষ্য ও প্রমাণাদি উপস্থাপন করবেন। আপনি নির্দিষ্ট সময়ে উপস্থিত না হলে";
                }
            }

            var selectedItems = Application00List.Where(item => item.IsSelected).ToList();

            if (selectedItems.Count == 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক আবেদন নির্বাচন করুন,ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return;
            }


            foreach (var item in selectedItems)
            {
                if (!SelectedApplications.Contains(item))
                {
                    SelectedApplications.Add(item);
                }
            }
            for (int i = 0; i < SelectedApplications.Count; i++)
            {
                SelectedApplications[i].slnum = i + 1; // Set SL Number starting from 1
            }

            this.dgvApplicationList.ItemsSource = this.Application00List;
            this.dgvHearingPressentobjec1.ItemsSource = this.SelectedApplications;
            this.gridshownotice01.Visibility = Visibility.Collapsed;
            this.gridshownotice02.Visibility = Visibility.Visible;
            this.btnNoticeUpdate.IsEnabled = true;
            //this.dtpNoticeCirDate1.Text = DateTime.Now.ToString();

        }


        private async Task<bool> ClearScreenContentsnotice()
        {
            this.dgvHearingPressentobjec1.ItemsSource = null;
            this.txtAttndTime.Clear();
            this.txtAttndOffice.Clear();
            this.txtHearingPlace.Clear();
            this.autoUserSearch.Text = string.Empty;
            this.txtNoticeNum.Text = "0000";
            return await Task.FromResult(true);
        }



        private void dtpNoticeExeDate1_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            string DateValue = this.dtpNoticeExeDate1.Text;// Convert.ToDateTime(this.dtpApplyDate1.Value).ToString();
            this.txtbNoticeDate.Uid = DateValue;
            this.txtbNoticeDate.Text = CustomFunctions.DateToBangla(DateValue).Replace("-", "/");// CustomFunctions.DateToBangla();


        }

        private void dtpNoticeCirDate1_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            string DateValue = this.dtpNoticeCirDate1.Text;// Convert.ToDateTime(this.dtpApplyDate1.Value).ToString();
            this.txtbNoticeCirDate.Uid = DateValue;
            this.txtbNoticeCirDate.Text = CustomFunctions.DateToBangla(DateValue).Replace("-", "/");// CustomFunctions.DateToBangla();

        }



        private async void btnNoticeUpdate_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(this.txtAttndTime.Text.Trim()))
            {
                MessageBox.Show("অনুগ্রহপূর্বক সময় নির্ধারন করুন", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                this.txtAttndTime.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(this.txtHearingPlace.Text.Trim()))
            {
                MessageBox.Show("অনুগ্রহপূর্বক মোকাম নির্ধারন করুন", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                this.txtHearingPlace.Focus();
                return;
            }

            await this.AddEditCaseNoticeInfo(this.txtNoticeNum.Uid);
        }


        public async Task<string> GetAuthorizationTokenAsyn()
        {
            string tokenUrl = "https://idp.land.gov.bd/auth/realms/prod/protocol/openid-connect/token";

            var tokenRequestBody = new Dictionary<string, string>
    {
        { "client_id", "pritthi-land-sms" },
        { "client_secret", "UdeQo5ouC0YBMNoU5ZSlu8o6a9N8ccKR" },
        { "grant_type", "client_credentials" }
    };

            var tokenContent = new FormUrlEncodedContent(tokenRequestBody);

            try
            {
                using (var client = new HttpClient())
                {

                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpResponseMessage tokenResponse = await client.PostAsync(tokenUrl, tokenContent);
                    if (tokenResponse.IsSuccessStatusCode)
                    {
                        string tokenResponseBody = await tokenResponse.Content.ReadAsStringAsync();
                        var tokenData = JsonConvert.DeserializeObject<dynamic>(tokenResponseBody);
                        return tokenData.access_token; // Ensure it's 'access_token'
                    }
                    else
                    {
                        throw new Exception($"Token request failed with status code: {tokenResponse.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception during token request: {ex.Message}");
            }
        }


        public async Task<bool> SendSmsAsync(string message, string mobileNumber, string refarence)
        {
            string token = await GetAuthorizationTokenAsyn();
            if (string.IsNullOrEmpty(token))
            {
                Console.WriteLine("Failed to get Token.");
                return false;
            }
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var smsData = new
                {
                    op = "SMS",
                    chunk = "S",
                    smsclass = "GENERAL",
                    sms = message,
                    mobile = mobileNumber,
                    charset = "ASCII",
                    validity = "1440"
                };

                string apiUrl = "https://lsg-micro-api.land.gov.bd/api/lsg-sms-service-v2/lsg/sms/send-sms";
                string json = JsonConvert.SerializeObject(smsData);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(apiUrl, content);
                string responseBody = await response.Content.ReadAsStringAsync();
                string statuscode = response.Content.ToString();

                var pap1 = this.uimLsc1.SetParamnoticeUpdateMobileSMSLog(CompCode: SelectedApplications.First().lscapplid.Substring(3, 4), msgbyid1a: CustomBaseInfo.SignedInUserList[0].rescode.ToString()
                    , msgses1a: CustomBaseInfo.SignedInUserList[0].sessionid.ToString(), msgtrm1a: CustomBaseInfo.SignedInUserList[0].terminalid.ToString(), msgsendto1a: mobileNumber, msgref1a: refarence, msgbody1a: message, msgapires1a: responseBody, msgstatus1a: statuscode);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                return response.IsSuccessStatusCode;
            }
        }




        private async Task<bool> AddEditCaseNoticeInfo(string lscntcid1 = "0000")
        {
            var noticeList = new List<CustomClasses.lsc_notice>();
            string NoticeDate1 = "";


            foreach (var application in SelectedApplications)
            {


                NoticeDate1 = this.txtbNoticeCirDate.Uid;
                string noticebyid = "000000000000";
                string applyid = application.lscapplid;
                string HearDate1 = this.txtbNoticeDate.Uid;

                if (this.autoUserSearch.SelectedValue != null)
                    noticebyid = this.autoUserSearch.SelectedValue.ToString();


                var NoticeInfo1a = new CustomClasses.lsc_notice(
                    lscapplid_: applyid,
                    lscntcid_: lscntcid1,
                    lscntcdat_: NoticeDate1,
                    nexprydat_: NoticeDate1,
                    refntcid_: this.txtNoticeRefNo.Text.Trim(),
                    refnote_: this.txtAttndTime.Text.Trim(),
                    noticetxt_: this.txtAttndOffice.Text.Trim(),
                    heardat_: HearDate1,
                    hearplace_: this.txtHearingPlace.Text.Trim(),
                    noticebyid_: noticebyid,
                    rowid_: 0,
                    rowtime_: "01-Jan-1900"
                );
                noticeList.Add(NoticeInfo1a);
            }


            var tbl1 = CustomFunctions.ListToDataTable(noticeList);
            tbl1.TableName = "tbl1";
            DataSet ds1 = new DataSet("ds1");
            ds1.Tables.Add(tbl1);


            var pap1 = this.uimLsc1.SetParamLscUpdateCaseNoticeInfo(CompCode: SelectedApplications.First().lscapplid.Substring(3, 4), lscapplid1a: SelectedApplications.First().lscapplid, lscntcid1a: lscntcid1, lscntcdat1a: NoticeDate1, noticeds1a: ds1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return await Task.FromResult(false);
            }


            DataSet ds1o = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
            this.btnNoticeUpdate.IsEnabled = !(ds1o != null && ds1o.Tables.Count > 0 && ds1o.Tables[0].Rows.Count > 0);
            string lsnoticeid = ds1o.Tables[0].Rows[0]["lscntcid"].ToString();
            string prefix = lsnoticeid.Substring(0, 4);
            this.txtNoticeNum.Text = prefix;



            foreach (var application in SelectedApplications)
            {
                string HearDate2 = this.txtbNoticeDate.Uid;
                string msgbody1a = CustomFunctions.UnicodeNumEng2Ban(
                           "ভূমি রেকর্ড ও জরিপ অধিদপ্তর।" +
                           "\nআপত্তি নম্বর: " + application.applid1.ToString() +
                           "\nনোটিশ নম্বর: " + prefix.ToString() +
                           "\nশুনানির তারিখ: " + CustomFunctions.DateToBangla(HearDate2.ToString().Trim()) +
                           "\nস্থান: " + this.txtHearingPlace.Text.Trim() +
                           "\nসময়: " + this.txtAttndTime.Text.Trim() + " টা"
                       );

                string AppComCode1 = application.lscapplid.Substring(3, 4);

                var pap2 = this.uimLsc1.SetParamLscIndivCaseApplicationInfo(CompCode: AppComCode1, unitcod1a: this.autoMouzaSearch.SelectedValue.ToString(), lscapplid1a: application.lscapplid, pubusrid1a: "");
                string JsonDs1aa = await WpfProcessClass.GetDlrsAppJsonData(pap2);
                if (JsonDs1a == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return await Task.FromResult(false);
                }

                this.aplicationlist = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply00>(JsonDs1aa, "Table");
                if (this.aplicationlist.Count == 0)
                    return await Task.FromResult(false);

                this.ListApply01Applicant = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs1aa, "Table1");
                this.ListApply01Opponent = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs1aa, "Table2");

                foreach (var item in ListApply01Applicant)
                {
                    string mobilenumuser1 = CustomFunctions.UnicodeNumBan2Eng(item.prsphone); //"01616453989"; //item.prsphone;
                    string refarence = "ব্যক্তির নাম:" + item.prsname.ToString().Trim() + " , নোটিশ নম্বর: " + lsnoticeid.ToString();

                    if (!string.IsNullOrEmpty(mobilenumuser1))
                    {
                        await SendSmsAsync(msgbody1a, mobilenumuser1, refarence);
                    }
                }

                foreach (var item in ListApply01Opponent)
                {
                    string mobilenumuser1 = CustomFunctions.UnicodeNumBan2Eng(item.prsphone); //"01623723254";//
                    string refarence = "ব্যক্তির নাম:" + item.prsname.ToString().Trim() + " , নোটিশ নম্বর: " + lsnoticeid.ToString();
                    if (!string.IsNullOrEmpty(mobilenumuser1))
                    {
                        await SendSmsAsync(msgbody1a, mobilenumuser1, refarence);
                    }
                }
            }

            Xceed.Wpf.Toolkit.MessageBox.Show("নোটিশ সংরক্ষণ হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            return await Task.FromResult(true);
        }

        //private async void Button_Click(object sender, RoutedEventArgs e)
        //{

        //   await GetFinalNtcList();
        //}


        private async Task<bool> GetFinalNtcList()
        {
            this.dgvNoticeList.ItemsSource = null;
            string unitcod = this.autoMouzaSearch.SelectedValue.ToString();
            //string shetnum1 = this.autoSheetSearch.SelectedValue?.ToString();
            string DateFrom1 = Convert.ToDateTime(this.dtpDateFrom1.Value).ToString("dd-MMM-yyyy"); // "01-Jun-2024"
            string DateTo1 = Convert.ToDateTime(this.dtpDateTo1.Value).ToString("dd-MMM-yyyy"); // "30-Jun-2024"

            var pap1 = this.uimLsc1.SetParamLscCaseNoticeListnew01(unitcod_: unitcod, DateFrom1a: DateFrom1, DateTo1a: DateTo1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

            if (JsonDs1a == null)
            {
                return await Task.FromResult(false);
            }

            this.CaseNoticeList1 = CustomFunctions.JsonStringToList<CustomClasses.lsc_notice>(JsonDs1a, "Table");

            if (cmbCaseType.SelectedItem is ComboBoxItem selectedItem)
            {
                string selectedTag = selectedItem.Tag?.ToString();
                if (selectedTag == "OBJ")
                {
                    this.CaseNoticeList1 = this.CaseNoticeList1.Where(notice => notice.lscapplid.StartsWith("OBJ")).ToList();
                }
                else if (selectedTag == "APL")
                {
                    this.CaseNoticeList1 = this.CaseNoticeList1.Where(notice => notice.lscapplid.StartsWith("APL")).ToList();
                }
            }

            string Appntcnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtnotice01.Text.Trim());
            if (Appntcnum1.Length > 0)
                this.CaseNoticeList1 = this.CaseNoticeList1.FindAll(x => x.lscntcid.Contains(Appntcnum1)).ToList();

            string Applynum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtdag01.Text.Trim());
            if (Applynum1.Length > 0)
                this.CaseNoticeList1 = this.CaseNoticeList1.FindAll(x => x.pltnum.Contains(Applynum1)).ToList();

            string Applynum2 = CustomFunctions.UnicodeNumBan2Eng(this.khtnum1.Text.Trim());
            if (Applynum2.Length > 0)
                this.CaseNoticeList1 = this.CaseNoticeList1.FindAll(x => x.khtnum.Contains(Applynum2)).ToList();

            string Applynum3 = CustomFunctions.UnicodeNumBan2Eng(this.txtappid.Text.Trim());
            if (Applynum3.Length > 0)
                this.CaseNoticeList1 = this.CaseNoticeList1.FindAll(x => x.lscapplid.Contains(Applynum3)).ToList();

            var filteredList = this.CaseNoticeList1
                .Where(x => this.Application01List.Any(y => y.lscapplid == x.lscapplid && y.aplystat == "নোটিশকৃত"))
                .ToList();

            for (int i = 0; i < filteredList.Count; i++)
            {
                filteredList[i].slnum = i + 1;
            }

            this.dgvNoticeList.ItemsSource = filteredList;
            return await Task.FromResult(true);
        }


        public async Task<bool> ClearNoticeFormInformation()
        {
            this.dtpNoticeCirDate1.Value = DateTime.Today;
            this.dtpNoticeExeDate1.Value = DateTime.Today.AddDays(15);
            this.txtNoticeNum.Uid = "0000";
            this.txtNoticeNum.Text = string.Empty;
            this.txtAttndTime.Text = string.Empty;
            this.txtAttndOffice.Text = string.Empty;
            this.txtHearingPlace.Text = string.Empty;
            this.autoUserSearch.Text = string.Empty;
            this.txtNoticeRefNo.Text = string.Empty;
            this.dgvNoticeList.ItemsSource = null;
            this.CaseNoticeList1.Clear();

            return await Task.FromResult(true);
        }

        private async void dgvNoticeList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.dgvNoticeList.SelectedItem == null)
                return;

            var item1 = (CustomClasses.lsc_notice)this.dgvNoticeList.SelectedItem;
            var selectedNotice = (CustomClasses.lsc_notice)this.dgvNoticeList.SelectedItem;
            await ShowNoticeInformation(item1.lscapplid, item1.lscntcid);
            await ShowSelectedNoticeReport(selectedNotice);
        }




        private async Task ShowSelectedNoticeReport(CustomClasses.lsc_notice notice)
        {
            List<CustomReportClasses.ReportGeneralInfo> PrintSrc = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);
            Hashtable ht1 = new Hashtable();

            string AppComCode1 = notice.lscapplid.Substring(3, 4);
            string MamlaNo = notice.LscapplidLast09Digits;

            // Fetch notice details
            var pap1 = this.uimLsc1.SetParamLscCaseIndividualNotice(CompCode: AppComCode1, lscapplid1a: notice.lscapplid, lscntcid1a: notice.lscntcid);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            var CaseNoticeList1a = CustomFunctions.JsonStringToList<CustomClasses.lsc_notice>(JsonDs1a, "Table");
            if (CaseNoticeList1a.Count == 0)
            {
                MessageBox.Show("No notice data found.", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var pap2 = this.uimLsc1.SetParamLscCaseIndividualNoticeList(CompCode: AppComCode1, lscapplid1a: notice.lscapplid, lscntcid1a: notice.lscntcid);
            string JsonDs2a = await WpfProcessClass.GetDlrsAppJsonData(pap2);
            if (JsonDs2a == null)
            {
                MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            var CaseNoticeListDetails = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs2a, "Table");
            var (aptList, bkhList, opponentKhtnum) = ProcessApplicantsAndOpponents(CaseNoticeListDetails);
            int numberOfSets = 1;
            string[] copyTypes = { "অফিস কপি", "বাদী পক্ষ", "বিবাদী পক্ষ" };
            foreach (string copyType in copyTypes)
            {
                for (int i = 1; i <= numberOfSets; i++) // Loop through the number of sets
                {
                    List<CustomReportClasses.ReportGeneralInfo> list3 = new List<CustomReportClasses.ReportGeneralInfo>();
                    CustomReportClasses.ReportGeneralInfo test = new CustomReportClasses.ReportGeneralInfo();
                    var item1a = CaseNoticeList1a[0];
                    PopulateHashtable(ht1, item1a, notice, MamlaNo, copyType);
                    List<object> list2 = new List<object> { ht1, aptList, bkhList };

                    string reportName = notice.lscapplid.StartsWith("APL") ? "CaseInfo.RptAplNotice1" : "CaseInfo.RptObjectionNotice1";
                    LocalReport rpt1 = await CaseReportSetup.GetLocalReport(reportName, list2, null, PrintSrc);


                    string windowTitle = $"{copyType} - Notice Report (Set {i})";
                    await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: windowTitle, RptDisplayMode: "PrintLayout");


                    if (i == 1 && copyType == copyTypes.FirstOrDefault()) // Ensure only one copy of RptObjection1 is generated
                    {
                        string AppComCode2 = notice.lscapplid.Substring(3, 4);
                        string unitcod1 = notice.lscapplid.Substring(7, 9);
                        string CaseType1 = notice.lscapplid.Substring(0, 3);
                        var pap12 = this.uimLsc1.SetParamLscIndivCaseApplicationInfo(CompCode: AppComCode2, unitcod1a: unitcod1, lscapplid1a: notice.lscapplid, pubusrid1a: "");
                        string JsonDs4a = await WpfProcessClass.GetDlrsAppJsonData(pap12);

                        if (JsonDs4a != null)
                        {
                            this.aplicationlist = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply00>(JsonDs4a, "Table");
                            this.ListApply01Applicant = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs4a, "Table1");
                            this.ListApply01Opponent = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs4a, "Table2");

                            var pap13 = this.uimLsc1.SetParamLscPubid(this.aplicationlist[0].pubusrid.ToString());
                            string JsonDs5a = await WpfProcessClass.GetDlrsAppJsonData(pap13);
                            this.pubuserinfo = CustomFunctions.JsonStringToList<CustomClasses.PublicUserInfo>(JsonDs5a, "Table");

                            List<Object> list6 = new List<Object>();
                            list6.Add(aplicationlist);
                            list6.Add(ListApply01Applicant);
                            list6.Add(ListApply01Opponent);

                            list3.Add(test);
                            string selectedText = autoMouzaSearch.SelectedText?.ToString();
                            string mouza = selectedText?.Substring(selectedText.IndexOf('-') + 2);
                            string dist = this.autoDistSearch.SelectedText?.ToString();
                            string thana = this.autoThanaSearch.SelectedText?.ToString();
                            string jlno = selectedText?.Substring(0, 3);

                            list3[0].RptParVal1 = mouza.ToString().Trim();
                            list3[0].RptParVal2 = thana.Split('-')[1].ToString().Trim();
                            list3[0].RptParVal3 = dist.Split('-')[1].ToString().Trim();
                            list3[0].RptParVal4 = jlno;
                            list3[0].RptParVal5 = this.aplicationlist[0].grnum;
                            list3[0].RptParVal6 = notice.lscapplid.Substring(17, 4) + "-" + notice.lscapplid.Substring(21);
                            list3[0].RptParVal7 = aplicationlist.FirstOrDefault().shetnum;
                            list3[0].RptParVal8 = aplicationlist.FirstOrDefault().pltnum;
                            list3[0].RptParVal9 = this.ListApply01Opponent.FirstOrDefault()?.khtnum;

                            LocalReport rpt2 = await CaseReportSetup.GetLocalReport("CaseInfo.RptObjection1", list6, list3, PrintSrc);

                            if (rpt2 != null)
                            {
                                string objectionTitle = "RptObjection1 - Single Copy";
                                await WpfProcessClass.ViewReportInWindow(rpt1: rpt2, WindowTitle1: objectionTitle, RptDisplayMode: "PrintLayout");
                            }
                        }
                    }
                }
            }

        }


        private async Task<bool> ShowNoticeInformation(string lscapplid1, string lscntcid1)
        {

            string AppComCode1 = lscapplid1.Substring(3, 4);
            var pap1 = this.uimLsc1.SetParamLscCaseIndividualNotice(CompCode: AppComCode1, lscapplid1a: lscapplid1, lscntcid1a: lscntcid1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return await Task.FromResult(false);
            }
            var CaseNoticeList1a = CustomFunctions.JsonStringToList<CustomClasses.lsc_notice>(JsonDs1a, "Table");
            var item1a = CaseNoticeList1a[0];
            this.dtpNoticeCirDate1.Value = item1a.lscntcdat;
            this.dtpNoticeExeDate1.Value = item1a.heardat;
            this.txtNoticeNum.Uid = item1a.lscntcid;
            this.txtNoticeNum.Text = item1a.lscntcid;
            this.txtAttndTime.Text = item1a.refnote;
            this.txtAttndOffice.Text = item1a.noticetxt;
            this.autoUserSearch.ItemsSource = this.LocalStaffList;
            this.autoUserSearch.SelectedValue = item1a.noticebyid;
            this.txtNoticeRefNo.Text = item1a.refntcid;
            this.txtHearingPlace.Text = item1a.hearplace.Trim();
            return await Task.FromResult(true);
        }

        private void dgvNoticeList_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void dgvNoticeList_PreviewKeyDown(object sender, KeyEventArgs e)
        {

        }
        private async void CheckBox_Click(object sender, RoutedEventArgs e)
        {


        }



        private void CheckBox_Click_1(object sender, RoutedEventArgs e)
        {
            // Cast sender to CheckBox to access its state
            CheckBox checkBox = sender as CheckBox;

            if (checkBox != null && this.dgvApplicationList.SelectedItem is CustomReportClasses.ReportCaseApplicationfornotice selectedItem)
            {
                // Set IsSelected based on the checkbox's IsChecked property
                selectedItem.IsSelected = checkBox.IsChecked == true;
            }


        }


        private void HeaderCheckBox_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = (sender as CheckBox).IsChecked ?? false;

            foreach (var item in dgvApplicationList.Items)
            {
                if (item is CustomReportClasses.ReportCaseApplicationfornotice notice)
                {
                    notice.IsSelected = isChecked;
                }
            }
            dgvApplicationList.Items.Refresh();
        }

        private async void searchbtn01_Click(object sender, RoutedEventArgs e)
        {
            await GetFinalNtcList();

        }

        private void SelectAllCheckBox_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = (sender as CheckBox).IsChecked ?? false;
            foreach (CustomClasses.lsc_notice item in dgvNoticeList.Items)
            {
                item.IsSelected = isChecked;
            }
            dgvNoticeList.Items.Refresh();
        }

        private void btnOwnerNav1_Click(object sender, RoutedEventArgs e)
        {

            if (dgvHearingPressentobjec1.SelectedItem is CustomReportClasses.ReportCaseApplicationfornotice selectedItem)
            {
                SelectedApplications.Remove(selectedItem);
                dgvHearingPressentobjec1.ItemsSource = null;
                dgvHearingPressentobjec1.ItemsSource = SelectedApplications;
                MessageBox.Show("Selected item deleted successfully.");
            }
            else
            {
                MessageBox.Show("No items selected for deletion.");
            }

        }
    }
}
