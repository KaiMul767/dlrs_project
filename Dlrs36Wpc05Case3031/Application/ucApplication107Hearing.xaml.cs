using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs14RptCaseLib.CaseInfo;
using Dlrs31Wpfc00;
using Dlrs31Wpfc00.General;
using Dlrs31Wpfc00.UserControls;
using Dlrs33Wpfc02General.LandInfo;
using Microsoft.Reporting.WinForms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml;
using System.Xml.Linq;
using static Dlrs00EntityLib.CustomClasses;
using static Dlrs00EntityLib.CustomReportClasses;
using static Dlrs00EntityLib.CustomViewClasses;

namespace Dlrs36Wpc05Case3031.Application
{
    /// <summary>
    /// Interaction logic for ucApplication107Hearing.xaml
    /// </summary>
    public partial class ucApplication107Hearing : UserControl
    {
        //add 3 lines bellow by me:
        private List<CustomClasses.lsc_apply00> ApplicationList00 = new List<CustomClasses.lsc_apply00>();
        public List<CustomClasses.lsc_apply01> ListApply01Applicant = new List<CustomClasses.lsc_apply01>();
        public List<CustomClasses.lsc_apply01> ListApply01Opponent = new List<CustomClasses.lsc_apply01>();
        public List<CustomClasses.lsc_apply00> aplicationlist = new List<CustomClasses.lsc_apply00>();

        public List<CustomClasses.hearingattendance02> applicationlist01 = new List<CustomClasses.hearingattendance02>();
        public List<CustomReportClasses.ReportCaseApplication> Applicationlist = new List<CustomReportClasses.ReportCaseApplication>();

        private bool FrmInitialized = false;
        private int EntryEditStep1 = 0;

        private string StatusInfo1 = "Hearing";

        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();
        private List<CustomViewClasses.AreaListViewItem> CaseAppDivisionAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();
        private List<CustomViewClasses.AreaListViewItem> CaseAppDistrictAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> MouzaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> SurveyThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> CaseAppThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        //  private List<CustomViewClasses.MapSheetInfoList> SheetInfoList1 = new List<CustomViewClasses.MapSheetInfoList>();
        private List<CustomReportClasses.ReportCaseApplicationfornotice> Application00List = new List<CustomReportClasses.ReportCaseApplicationfornotice>();
        private List<CustomReportClasses.ReportCaseApplication> Application01List = new List<CustomReportClasses.ReportCaseApplication>();
        private List<CustomViewClasses.MapSheetInfoList> MapSheetInfoList1 = new List<CustomViewClasses.MapSheetInfoList>();
        private List<CustomViewClasses.UserKhatListViewItem> UserKhatList1 = new List<CustomViewClasses.UserKhatListViewItem>();
        private List<CustomViewClasses.UserCaseListViewItem> UserCaseList1 = new List<CustomViewClasses.UserCaseListViewItem>();
        private static CustomViewClasses uimGen1 = new CustomViewClasses();
        private uimLisGeneral uimGen = new uimLisGeneral();
        private uimLscCase3031 uimLsc1 = new uimLscCase3031();
        private List<CustomClasses.lsc_notice> CaseNoticeList1 = new List<CustomClasses.lsc_notice>();
        public List<CustomClasses.ResInfCodeBook> LocalStaffList = new List<CustomClasses.ResInfCodeBook>();
        public List<CustomClasses.hearingattendance01> applicationlist = new List<CustomClasses.hearingattendance01>();
        private List<CustomClasses.LscHearingModel> HearingInfo = new List<CustomClasses.LscHearingModel>();

        private List<CustomClasses.ResInfCodeBook> ListResInfUserCodeBook;
        private List<CustomClasses.UserInterfaceAuth.AppUserList> UserList1Master = new List<CustomClasses.UserInterfaceAuth.AppUserList>();
        private List<lsc_notice> SelectedNoticeList = new List<lsc_notice>();
        private CustomReportClasses.ReportCaseApplication selectedHearing02Item;
        private string usrid1 = CustomBaseInfo.SignedInUserList[0].rescode;
        ucApplication101 ucApplication101 = new ucApplication101();
        ucApplication102AppForm ucAppForm1 = new ucApplication102AppForm();
        ucEntryKhatian101 kthinf = new ucEntryKhatian101();


        public ucApplication107Hearing()
        {         
            InitializeComponent();
        }

        public ucApplication107Hearing(int Step1 = 0, string Status1 = "Hearing")
        {          
            InitializeComponent();
            this.EntryEditStep1 = Step1;
            this.StatusInfo1 = Status1;
        }


        private List<CustomReportClasses.ReportCaseApplication> _selectedItems;
        public List<CustomReportClasses.ReportCaseApplication> SelectedItems
        {
            get { return _selectedItems; }
            set
            {
                if (value != null)
                {
                    _selectedItems = value;
                    for (int i = 0; i < _selectedItems.Count; i++)
                    {
                        _selectedItems[i].slnum = i + 1;
                        if (_selectedItems[i].lscapplid != null && _selectedItems[i].lscapplid.Length >= 8)
                        {
                            _selectedItems[i].lscapplid_display = _selectedItems[i].lscapplid.Substring(_selectedItems[i].lscapplid.Length - 10);
                        }
                        else
                        {
                            _selectedItems[i].lscapplid_display = _selectedItems[i].lscapplid;
                        }
                    }
                    dgvHearing02.ItemsSource = _selectedItems;
                }
                else
                {
                    _selectedItems = null;
                    dgvHearing02.ItemsSource = null;
                }
            }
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

            //sunanitxt_08.Visibility = Visibility.Collapsed;
            this.nothivukto1.Visibility = Visibility.Collapsed;
            this.nothivukto0.Visibility = Visibility.Collapsed;
            //sunaniBodyPart.Visibility = Visibility.Collapsed;

            Expndr01.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr02.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr03.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr04.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr05.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr06.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr07.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr08.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr09.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr10.Foreground = new SolidColorBrush(Colors.Maroon);
            if (DesignerProperties.GetIsInDesignMode(this))
                return;
            if (!this.FrmInitialized)
            {
                this.FrmInitialized = true;
                this.cmbCaseType.SelectedIndex = this.EntryEditStep1;
                this.cmbKhatStatus.SelectedIndex = this.EntryEditStep1 + 3;
                //this.ucAppForm1.txtbCaseType.Text = this.cmbCaseType.Uid;
                await this.BindZonesList();
                await this.GetResInfList();

                await this.Objects_On_Init();
            }
        }

        private async Task<bool> Objects_On_Init()
        {
            this.dtpDateFrom.Value = DateTime.Today.AddDays(-30);
            this.dtpDateTo.Value = DateTime.Today;
            this.dtpDateFrom1.Value = DateTime.Today.AddDays(-30);
            this.dtpDateTo1.Value = DateTime.Today;
            this.dtpHearDate1.Value = DateTime.Today;

            return await Task.FromResult(true);
        }


        private async Task<bool> GetResInfList()
        {
            string ZoneToFind = "%";
            string ZoneUser = "%";
            var pap1 = this.uimGen.SetParamSysUserList(ZoneToFind, ZoneUser);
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
                    //var lst1d = await WpfProcessClass.GetPermittedArea(WpfProcessClass.DistrictAreaList);
                    var lst1d = this.CaseAppDistrictAreaList;
                    lst1 = new ObservableCollection<CustomViewClasses.AreaListViewItem>(
                       lst1d.Where((x, match) => (x.unitdesc1.Trim().Contains(Pattern.Trim()))).Take(100).OrderBy(y => y.unitnam));
                    lst1 = new ObservableCollection<CustomViewClasses.AreaListViewItem>(lst1.Where(x => this.SurveyThanaAreaList.Any(y => y.unitcod1 == x.unitcod)));
                    break;
                case 4:
                    //var lst1t = await WpfProcessClass.GetPermittedArea(WpfProcessClass.ThanaAreaList);
                    var lst1t = this.CaseAppThanaAreaList;
                    lst1 = new ObservableCollection<CustomViewClasses.AreaListViewItem>(
                        lst1t.Where((x, match) => (x.unitcod.Substring(0, 4) == tag1.Substring(0, 4) && x.unitdesc1.Trim().Contains(Pattern.Trim()))).Take(100).OrderBy(y => y.unitnam));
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




        private void AutoDistSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.autoDistSearch.ContextMenu.Items.Clear();
            var list1 = this.CaseAppDistrictAreaList.OrderBy(x => x.unitnam).ToList();
            //.FindAll(x => x.unitcod.Substring(0, 2) == div1).OrderBy(y => y.unitcod).ToList();

            //list1 = await WpfProcessClass.GetPermittedArea(list1);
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
            MenuItem menuItem = (MenuItem)sender;
            string uid1 = menuItem.Uid.ToString();
            AutoComplete auc1;

            switch (uid1)
            {
                case "District":
                    auc1 = this.autoDistSearch;
                    auc1.ItemsSource = this.CaseAppDistrictAreaList;
                    this.autoSheetSearch.Text = string.Empty;
                    this.autoSheetSearch.SelectedValue = null;
                    break;
                case "Thana":
                    auc1 = this.autoThanaSearch;
                    auc1.ItemsSource = this.CaseAppThanaAreaList;
                    this.autoSheetSearch.Text = string.Empty;
                    this.autoSheetSearch.SelectedValue = null;
                    break;
                case "Mouza":
                    auc1 = this.autoMouzaSearch;
                    auc1.ItemsSource = this.MouzaAreaList;
                    this.autoSheetSearch.Text = string.Empty;
                    this.autoSheetSearch.SelectedValue = null;
                    break;
                case "SHEET":
                    auc1 = this.autoSheetSearch;
                    auc1.ItemsSource = this.MapSheetInfoList1;
                    break;
                default:
                    return; // Exit if unknown Uid
            }

            auc1.SelectedValue = menuItem.Tag.ToString().Trim();
            auc1.ToolTip = menuItem.Header.ToString().Trim();
        }




        //District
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



        private void cmbCaseType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.cmbCaseType.Foreground = ((ComboBoxItem)this.cmbCaseType.SelectedItem).Foreground;
            this.cmbCaseType.Uid = ((ComboBoxItem)this.cmbCaseType.SelectedItem).Uid;


        }

        private async Task<bool> GetSurveyInformation()
        {
            string ZoneId = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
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

        private async void cmbZoneToFind_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.cmbRSNum.ItemsSource = null;
            this.SurveyList1.Clear();
            await GetCaseAppDivisionDistrictThanaList();
            await GetSurveyInformation();
        }

        private async Task<bool> GetCaseAppDivisionDistrictThanaList()
        {
            string ZoneId = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();

            var pap1 = uimGen.SetParamSysAreaInfCodeBook(ZoneId, "%", "1");

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.CaseAppDivisionAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");

            var pap2 = uimGen.SetParamSysAreaInfCodeBook(ZoneId, "%", "2");
            string JsonDs1b = await WpfProcessClass.GetDlrsAppJsonData(pap2);
            if (JsonDs1b == null)
                return await Task.FromResult(false);

            this.CaseAppDistrictAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1b, "Table");

            var pap3 = uimGen.SetParamSysAreaInfCodeBook(ZoneId, "%", "3");
            string JsonDs1c = await WpfProcessClass.GetDlrsAppJsonData(pap3);
            if (JsonDs1c == null)
                return await Task.FromResult(false);

            this.CaseAppThanaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1c, "Table");

            return await Task.FromResult(true);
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



        //Mouza End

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

        private async void BtnNewNext_Click(object sender, RoutedEventArgs e)
        {
            if (this.autoMouzaSearch.SelectedValue == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক মৌজা নির্বাচন করুন !", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            await RetriveUserCasePermissionInfo();
            CASEGET02();
            RetriveSunanilist();
            if (this.btnNewNext.Content.ToString() == "পরবর্তী মৌজা নির্বাচন")
            {
                this.btnNewNext.Content = "মৌজাটি নির্বাচিত হোক";
                this.gridApplicationList.Visibility = Visibility.Collapsed;
                this.stkpSelectMouza.IsEnabled = true;
                this.stkPrintRpt01.Visibility = Visibility.Collapsed;
                this.sunanigrid01.Visibility = Visibility.Collapsed;
                await ClearScreenContents();
                await ClearAllExpender();
                return;
            }
            if (this.autoMouzaSearch.SelectedValue == null)
                return;

            this.btnNewNext.Content = "পরবর্তী মৌজা নির্বাচন";
            this.stkpSelectMouza.IsEnabled = false;
            this.stkPrintRpt01.Visibility = Visibility.Visible;
            this.gridApplicationList.Visibility = Visibility.Visible;
        }

        public async Task<bool> ClearScreenContents()
        {
            this.dgvHearingPressentobjec1.ItemsSource = null;
            this.dgvHearing01.ItemsSource = null;
            this.txtbHearingNum.Text = "0000";
            this.autoUserSearch01.Text = string.Empty;
            this.autoUserSearch02.Text = string.Empty;
            this.txtPsname.Clear();
            this.idname_01.Clear();
            this.idname_02.Clear();
            this.idname_03.Clear();
            this.idname_04.Clear();
            this.idname_05.Clear();
            this.sunanitxt_01.Clear();
            this.sunanitxt_02.Clear();
            this.sunanitxt_03.Clear();
            this.sunanitxt_04.Clear();
            this.sunanitxt_05.Clear();
            this.sunanitxt_06.Clear();
            this.sunanitxt_08.Clear();
            this.sunanitxt_10.Clear();
            this.cmbSidetype.SelectedItem = null;
            this.txtNid.Clear();
            this.gridOwnerInfo.Visibility = Visibility.Collapsed;
            this.adeshchkBox.IsChecked = false;
            this.multobichkBox.IsChecked = false;
            return await Task.FromResult(true);
        }


        public async Task<bool> ClearAllExpender()
        {
            checkBox_06.IsChecked = false;
            mobileToPcPanel_06.Visibility = Visibility.Collapsed;
            idname_06.Text = string.Empty;
            rowIdTextBlock_06.Text = string.Empty;
            sunanitxt_06.Text = string.Empty;

            checkBox_01.IsChecked = false;
            mobileToPcPanel_01.Visibility = Visibility.Collapsed;
            idname_01.Text = string.Empty;
            rowIdTextBlock_01.Text = string.Empty;
            sunanitxt_01.Text = string.Empty;

            checkBox_02.IsChecked = false;
            mobileToPcPanel_02.Visibility = Visibility.Collapsed;
            idname_02.Text = string.Empty;
            rowIdTextBlock_02.Text = string.Empty;
            sunanitxt_02.Text = string.Empty;

            checkBox_03.IsChecked = false;
            mobileToPcPanel_03.Visibility = Visibility.Collapsed;
            idname_03.Text = string.Empty;
            rowIdTextBlock_03.Text = string.Empty;
            sunanitxt_03.Text = string.Empty;

            checkBox_04.IsChecked = false;
            mobileToPcPanel_04.Visibility = Visibility.Collapsed;
            idname_04.Text = string.Empty;
            rowIdTextBlock_04.Text = string.Empty;
            sunanitxt_04.Text = string.Empty;
            officerSeal01.Text = string.Empty;

            checkBox_10.IsChecked = false;
            mobileToPcPanel_10.Visibility = Visibility.Collapsed;
            idname_10.Text = string.Empty;
            rowIdTextBlock_10.Text = string.Empty;
            sunanitxt_10.Text = string.Empty;
            multobiDate.Value = DateTime.Now;
            multobiDatetxt.Text = "--তারিখ--";
            raaystatus.SelectedIndex = 0;
            officerSeal10.Text = string.Empty;

            checkBox_05.IsChecked = false;
            mobileToPcPanel_05.Visibility = Visibility.Collapsed;
            idname_05.Text = string.Empty;
            rowIdTextBlock_05.Text = string.Empty;
            sunanitxt_05.Text = string.Empty;
            casestatus.SelectedIndex = 0;
            adeshDate3.Value = DateTime.Now;
            adesh3Date.Text = "--তারিখ--";
            officerSeal02.Text = string.Empty;

            multobichkBox.IsChecked = false;
            adeshchkBox.IsChecked = false;

            adeshDate7.Value = DateTime.Now;
            adesh01Date.Text = "--তারিখ--";
            adesh1Date.Text = "--তারিখ--";
            adesh2Date.Text = "--তারিখ--";

            nothivukto1.Visibility = Visibility.Collapsed;
            nothivukto0.Visibility = Visibility.Collapsed;

            nothivukto1.IsChecked = false;
            nothivukto0.IsChecked = false;
            sunanitxt_08.Visibility = Visibility.Collapsed;
            sunanitxt_08.Text = string.Empty;

            MulotobiCheckBox.IsChecked = false;
            NispotiCheckBox.IsChecked = false;
            adesh_03_CheckBox_value.Text = string.Empty;

            Expndr09.Visibility = Visibility.Collapsed;

            SomoyerAbaydonChk.IsChecked = false;
            NadabiChk.IsChecked = false;
            BodorChk.IsChecked = false;

            TimeApplicationChk.IsChecked = false;
            NoClaimChk.IsChecked = false;
            ObjectionChk.IsChecked = false;

            Expndr06.IsExpanded = false;
            Expndr01.IsExpanded = false;
            Expndr02.IsExpanded = false;
            Expndr03.IsExpanded = false;
            Expndr04.IsExpanded = false;
            Expndr07.IsExpanded = false;
            Expndr08.IsExpanded = false;
            Expndr09.IsExpanded = false;
            return await Task.FromResult(true);
        }



        private async void CASEGET02()
        {
            string compcode = CustomBaseInfo.AppComCode;
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string shetnum1 = this.autoSheetSearch.SelectedValue?.ToString() ?? "";
            string DateFrom1 = Convert.ToDateTime(this.dtpDateFrom.Value).ToString("dd-MMM-yyyy");
            string DateTo1 = Convert.ToDateTime(this.dtpDateTo.Value).ToString("dd-MMM-yyyy");
            var pap1 = this.uimLsc1.SetParamLscCaseReadyHearingListnew01(unitcod_: unitcod1, shetnum_: shetnum1, DateFrom1a: DateFrom1, DateTo1a: DateTo1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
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
                    this.txtdynamicapottiapil.Text = "আপিল মামলার নোটিশসমূহের তালিকা";
                    this.CaseNoticeList1 = this.CaseNoticeList1.Where(notice => notice.lscapplid.StartsWith("APL")).ToList();
                }
            }


            string ApplNum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtCaseApplicationNum1s.Text.Trim());
            if (ApplNum1.Length > 0)
                this.CaseNoticeList1 = this.CaseNoticeList1.FindAll(x => x.lscapplid.Contains(ApplNum1)).ToList();

            string ApplName1 = CustomFunctions.UnicodeNumBan2Eng(this.txtnoticenum01.Text.Trim());
            if (ApplName1.Length > 0)
                this.CaseNoticeList1 = this.CaseNoticeList1.FindAll(x => x.lscntcid.Contains(ApplName1)).ToList();

            string Applkhtnum1 = CustomFunctions.UnicodeNumBan2Eng(this.khtnum01.Text.Trim());
            if (Applkhtnum1.Length > 0)
                this.CaseNoticeList1 = this.CaseNoticeList1.FindAll(x => x.khtnum.Contains(Applkhtnum1)).ToList();

            string Appldagnumm1 = CustomFunctions.UnicodeNumBan2Eng(this.dagnum01.Text.Trim());
            if (Appldagnumm1.Length > 0)
                this.CaseNoticeList1 = this.CaseNoticeList1.FindAll(x => x.pltnum.Contains(Appldagnumm1)).ToList();

            var filteredList = this.CaseNoticeList1.Where(x => this.Application01List.Any(y => y.lscapplid == x.lscapplid)).ToList();
            for (int i = 0; i < filteredList.Count; i++)
            {
                filteredList[i].slnum = i + 1;
            }
            this.dgvApplicationList.ItemsSource = filteredList;
            return;

        }

        private async void btnShowApplyList_Click(object sender, RoutedEventArgs e)
        {
            await RetriveUserCasePermissionInfo();
            CASEGET02();

        }

        private async void RetriveSunanilist()
        {
            this.dgvHearing.ItemsSource = null;
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string shetnum1 = this.autoSheetSearch.SelectedValue?.ToString() ?? "";
            string DateFrom1 = Convert.ToDateTime(this.dtpDateFrom1.Value).ToString("dd-MMM-yyyy");// "01-Jun-2024"
            string DateTo1 = Convert.ToDateTime(this.dtpDateTo1.Value).ToString("dd-MMM-yyyy");// "30-Jun-2024";

            var pap1 = this.uimLsc1.SetParamLscCaseRetriveHearinf(unitcod_: unitcod1, shetnum_: shetnum1, datefrom01: DateFrom1, dateto01: DateTo1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            this.HearingInfo = CustomFunctions.JsonStringToList<CustomClasses.LscHearingModel>(JsonDs1a, "Table");

            for (int i = 0; i < HearingInfo.Count; i++)
            {

                HearingInfo[i].slnum = i + 1;
            }

            if (cmbCaseType.SelectedItem is ComboBoxItem selectedItem)
            {
                string selectedTag = selectedItem.Tag?.ToString();

                if (selectedTag == "OBJ")
                {

                    this.HearingInfo = this.HearingInfo
                        .Where(LscHearingModel => LscHearingModel.Lscapplid.StartsWith("OBJ"))
                        .ToList();
                }
                else if (selectedTag == "APL")
                {
                    this.HearingInfo = this.HearingInfo
                         .Where(LscHearingModel => LscHearingModel.Lscapplid.StartsWith("APL"))
                         .ToList();
                }
            }

            string Appntcnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtsunani01.Text.Trim());
            if (Appntcnum1.Length > 0)
                this.HearingInfo = this.HearingInfo.FindAll(x => x.Lschearid.Contains(Appntcnum1)).ToList();

            string Applynum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtdag01.Text.Trim());
            if (Applynum1.Length > 0) this.HearingInfo = this.HearingInfo.FindAll(x => x.Pltnum.Equals(Applynum1, StringComparison.OrdinalIgnoreCase)).ToList();

            var filteredList = this.HearingInfo.Where(x => this.Application01List.Any(y => y.lscapplid == x.Lscapplid)).ToList();
            this.dgvHearing.ItemsSource = filteredList;
            return;


        }

        private void dgvApplicationList_PreviewKeyDown(object sender, KeyEventArgs e)
        {

        }
        private async void dgvApplicationList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }

        private void dgvApplicationList_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.dgvApplicationList_MouseDoubleClick(sender, null);
        }
        private void cmbRptName_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //if (this.cmbRptName.Items.Count > 0)
            //    this.cmbRptName.Foreground = ((ComboBoxItem)this.cmbRptName.SelectedItem).Foreground;
        }



        private async Task<ReportGeneralInfo> PrepareReportParameters(/*DateTime firstDate, DateTime lastDate*/)
        {
            string selectedText = autoMouzaSearch.SelectedText?.ToString() ?? "";
            string selectedDist = autoDistSearch.SelectedText?.ToString() ?? "";
            string dist = selectedDist.Contains('-') ? selectedDist.Substring(selectedDist.IndexOf('-') + 1).Trim() : "";
            string mouzano = selectedText.Contains('-') ? selectedText.Substring(0, selectedText.IndexOf('-')).Trim() : "";
            string jlno = selectedText.Length >= 3 ? selectedText.Substring(0, 3) : "";

            return new ReportGeneralInfo
            {
                RptParVal3 = dist ?? "", // ParmDist1 (District)
                //RptParVal4 = firstDate.ToString("yyyy-MM-dd"), // ParmFromDate1
                //RptParVal5 = lastDate.ToString("yyyy-MM-dd"), // ParmToDate1
                RptParVal6 = DateTime.Now.ToString("yyyy-MM-dd"), // ParmFromDate2
                RptParVal7 = mouzano, // ParmOrderFormNo1
                RptParVal9 = DateTime.Now.ToString("yy")
                //RptParVal9 = DateTime.Now.Year.ToString(), // ParmYear1
            };
        }



        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ComboBoxItem selectedReportType = cmbRptName.SelectedItem as ComboBoxItem;
                if (selectedReportType == null || selectedReportType.Tag?.ToString() != "HEARING01")
                {
                    MessageBox.Show("Please select a valid report type.");
                    return;
                }

                var selectedHearings = dgvHearing.ItemsSource.Cast<LscHearingModel>()
                    .Where(h => h.IsSelected)
                    .ToList();

                if (!selectedHearings.Any())
                {
                    MessageBox.Show("Please select at least one hearing record.");
                    return;
                }

                List<string> selectedLscapplids = selectedHearings.Select(h => h.Lscapplid).ToList();
                string lscapplidSelectedHearings = string.Join(", ", selectedLscapplids);

                var reportParams = await PrepareReportParameters();
                List<CustomReportClasses.ReportGeneralInfo> PrintSrc = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);

                var pap1 = this.uimLsc1.SetParamLscCaseRetriveHearinf01(lscapplidSelectedHearings);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                if (JsonDs1a == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

                var allHearings = CustomFunctions.JsonStringToList<CustomClasses.LscHearingModel>(JsonDs1a, "Table");
                ObservableCollection<ResInfCodeBook> userList = await GetUserListSirdesc("");

                var reportData = allHearings
                    .Where(h => selectedHearings.Any(sh =>
                        sh.Lscapplid == h.Lscapplid &&
                        sh.Lschearid.StartsWith(h.Lschearid.Substring(0, 4))))
                    .Select(h =>
                    {
                        var model = new CustomClasses.LscHearingModel
                        {
                            Lscapplid = h.Lscapplid,
                            LscapplidLast09Digits = h.Lscapplid.Substring(h.Lscapplid.Length - 9), // Extract last 9 digits
                            Lschearid = h.Lschearid,
                            LschearidFourDigits = h.Lschearid.Substring(0, 4),
                            Heardat = h.Heardat,
                            Hearstat = h.Hearstat,
                            Lscntcdat = h.Heardat,
                            Refnum = userList.FirstOrDefault(u => u.rescode == h.noticyid)?.resdesc ?? h.noticyid,
                            noticdat = h.noticdat,
                            heardat = h.heardat
                        };

                        try
                        {
                            if (!string.IsNullOrEmpty(h.lscnotic))
                            {
                                XDocument xml = XDocument.Parse(h.lscnotic);
                                model.LscNoticDetails = xml.Descendants("notice")
                                    .Select(n => new CustomClasses.LscNoticDetail
                                    {
                                        Nsl = n.Element("nsl")?.Value?.Trim() ?? "",
                                        NDate = n.Element("ndate")?.Value?.Trim() ?? "",
                                        Ntext = n.Element("ntext")?.Value?.Trim() ?? "",
                                        hearbyid = userList.FirstOrDefault(u => u.rescode == h.hearbyid)?.resdesc ?? h.hearbyid,
                                    })
                                    .ToList();
                            }

                            if (!string.IsNullOrEmpty(h.lschear))
                            {
                                XDocument xml = XDocument.Parse(h.lschear);
                                model.LscHearDetails = xml.Descendants("hearing")
                                    .Select(hd =>
                                    {
                                        var detail = new CustomClasses.LscHearDetail
                                        {
                                            HearSl = hd.Element("hearsl")?.Value?.Trim() ?? "",
                                            HearDate = hd.Element("heardate")?.Value?.Trim() ?? "",
                                            Analog = hd.Element("analog")?.Value?.Trim() ?? "",
                                            ObjSph = hd.Element("objsph")?.Value?.Trim() ?? "",
                                            OptSph = hd.Element("optsph")?.Value?.Trim() ?? "",
                                            BothSphSm = hd.Element("bothsphsm")?.Value?.Trim() ?? "",
                                            Sunaniofsph = hd.Element("sunaniofsph")?.Value?.Trim() ?? "",
                                            Multobi = hd.Element("multobi")?.Value?.Trim() ?? "",
                                            Ordrac = hd.Element("ordrac")?.Value?.Trim() ?? "",
                                            NextDate = hd.Element("nextdate")?.Value?.Trim() ?? ""
                                        };

                                        if (!string.IsNullOrEmpty(h.Hrattend))
                                        {
                                            detail.ProcessHrattendData(h.Hrattend);
                                        }

                                        return detail;
                                    })
                                    .ToList();
                            }


                            if (!string.IsNullOrEmpty(h.Hrattend))
                            {
                                model.Hrattend = h.Hrattend;
                                model.ProcessHrattendData();
                            }

                        }
                        catch (Exception ex)
                        {
                            model.lscnotic = $"Error parsing XML: {ex.Message}";
                            model.Hrefnote = string.Empty;
                        }

                        return model;
                    })
                    .OrderBy(h => h.LschearidFourDigits)
                    .ThenBy(h => h.Lschearid)
                    .ToList();

                List<Object> list2 = new List<Object>
                {
                    reportData,
                    reportData.SelectMany(m => m.LscNoticDetails).ToList(),
                    reportData.SelectMany(m => m.LscHearDetails).ToList()
                };

                var combinedUserDataset = new List<ReportGeneralInfo>();
                combinedUserDataset.AddRange(PrintSrc);
                combinedUserDataset.Add(reportParams);
                LocalReport rpt1 = null;
                if (this.cmbCaseType.Uid == "আপত্তি")
                {
                    rpt1 = await CaseReportSetup.GetLocalReport("CaseInfo.RptOrderLetter1", list2, null, combinedUserDataset);
                }
                else if (this.cmbCaseType.Uid == "আপিল")
                {
                    rpt1 = await CaseReportSetup.GetLocalReport("CaseInfo.RptapilOrderLetter2", reportData, null, combinedUserDataset);
                }

                if (rpt1 != null)
                {
                    await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: "Hearing Report", RptDisplayMode: "PrintLayout");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                MessageBox.Show("An error occurred while generating the report. Please try again or contact support.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private string FormatNameList(List<string> names)
        {
            if (names == null || !names.Any())
                return string.Empty;

            var bengaliNumerals = new[] { "১", "২", "৩", "৪", "৫", "৬", "৭", "৮", "৯", "১০" };

            return string.Join("\n", names.Select((name, index) =>
            {
                if (index < bengaliNumerals.Length)
                {
                    return $"{bengaliNumerals[index]}. {name}";
                }
                else
                {
                    return $"{index + 1}. {name}";
                }
            }));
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

        //Mouza End




        //Sheet Start

        private async void AutoSheetSearch_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
        {
            if (this.autoMouzaSearch.SelectedValue == null)
                return;

            string tag1 = this.autoMouzaSearch.SelectedValue.ToString().Trim();
            if (string.IsNullOrEmpty(args.Pattern))
                args.CancelBinding = true;
            else
                args.DataSource = await this.GetMapSheetInfoList(args.Pattern, tag1);

            ((AutoComplete)sender).ToolTip = null;
        }
        private async Task<ObservableCollection<CustomViewClasses.MapSheetInfoList>> GetMapSheetInfoList(string Pattern, string tag1)
        {
            Pattern = CustomFunctions.UnicodeNumEng2Ban(Pattern);
            var list1 = new ObservableCollection<CustomViewClasses.MapSheetInfoList>(
                     this.MapSheetInfoList1.Where((x, match) => (x.rsnum == tag1 && x.shetdesc.Trim().Contains(Pattern.Trim()))).Take(100));
            return await Task.FromResult(list1);
        }
        private async Task<bool> RetriveMapInfoList()
        {
            try
            {
                this.MapSheetInfoList1.Clear();
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                var pap1 = this.uimLinf1.SetParamForMapInfoList(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);
                this.MapSheetInfoList1 = CustomFunctions.JsonStringToList<CustomViewClasses.MapSheetInfoList>(JsonDs1a, "Table1");
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-5: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
        }
        private async void AutoSheetSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                //item.mapref = "Active";
                this.autoSheetSearch.ContextMenu.Items.Clear();
                if (this.autoMouzaSearch.SelectedValue == null)
                    return;

                if (this.MapSheetInfoList1.Count == 0)
                {
                    await this.RetriveMapInfoList();
                    await this.RetriveUserCasePermissionInfo();
                }
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();

                List<CustomViewClasses.MapSheetInfoList> list1 = this.MapSheetInfoList1.FindAll(x => x.unitcod == unitcod1 && x.rsnum == rsnum1).OrderBy(y => y.shetnum).ToList();
                foreach (CustomViewClasses.MapSheetInfoList sht1 in list1)
                {
                    bool isEnabled1 = (sht1.mapref.Trim() == "Active" ? true : false);///
                   // bool isEnabled1 = true;
                    MenuItem mnui1 = new MenuItem()
                    {
                        Header = sht1.shetdesc.Trim(),
                        Tag = sht1.shetnum,
                        Uid = "SHEET",
                        CommandParameter = rsnum1,
                        IsEnabled = isEnabled1,
                        FontWeight = (isEnabled1 ? FontWeights.Bold : FontWeights.Bold)
                    };
                    mnui1.Click += autoSearch_ContextMenu_MouseClick; ;
                    this.autoSheetSearch.ContextMenu.Items.Add(mnui1);
                }
                this.AutoAreaSearch_MouseDoubleClick(sender, null);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-19b: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                                   MessageBoxImage.Stop, MessageBoxResult.OK);
            }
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
                var originalList = new List<UserCaseListViewItem>(UserCaseList1);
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

                                var newItem = new UserCaseListViewItem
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

                                // Add the new item to the original list
                                UserCaseList1.Add(newItem);
                            }
                        }
                    }
                }



                var pap12 = uimLsc1.SetParamLscCaseApplicationList02(CompCode: CustomBaseInfo.AppComCode, unitcod1a: unitcod1, Status1a: "");
                string JsonDs2a = await WpfProcessClass.GetDlrsAppJsonData(pap12);
                this.Application01List = CustomFunctions.JsonStringToList<CustomReportClasses.ReportCaseApplication>(JsonDs2a, "Table");
                var filteredApplication01List = Application01List.Where(app => UserCaseList1.Any(uc => uc.bidAidConcat.Trim().Equals(app.lscapplid.Trim(), StringComparison.OrdinalIgnoreCase)))
                      .ToList();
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



        private void btnOwnerNav1Add2_Click(object sender, RoutedEventArgs e)
        {
            this.gridOwnerInfo.Visibility = Visibility.Visible;

        }

        private void btnShowHearings_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btndeleteRow_Click(object sender, RoutedEventArgs e)
        {
            var items = dgvHearingPressentobjec1.ItemsSource as List<hearingattendance01>;
            if (items == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("কোনো তথ্য নেই ");
                return;
            }

            var selectedItems = items.Where(item => item.IsSelected).ToList();

            if (selectedItems.Count > 0)
            {


                var result = Xceed.Wpf.Toolkit.MessageBox.Show("আপনি কি নির্বাচিত উপস্থিতি বাদ দিতে চান?",
                                             "Confirmation",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Warning);



                if (result == MessageBoxResult.Yes)
                {
                    foreach (var selectedItem in selectedItems)
                    {
                        //items.ToList().Remove(selectedItem); 
                        items.Remove(selectedItem);
                    }
                    for (int i = 0; i < items.Count; i++)
                    {
                        items[i].slnum = i + 1;
                    }
                    dgvHearingPressentobjec1.ItemsSource = null;
                    dgvHearingPressentobjec1.ItemsSource = items;
                    SelectAllPresentCheckBox.IsChecked = false;
                    Xceed.Wpf.Toolkit.MessageBox.Show("সফলভাবে ডিলিট হয়েছে!", "সফল", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("সঠিক ভাবে নির্বাচন করুন ", "সতর্কতা", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private void dgvHearingPressentobjec1_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }

        private void dtpHearDate1_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            string DateValue = this.dtpHearDate1.Text;
            this.txtbHearDate.Uid = DateValue;
            this.txtbHearDate.Text = CustomFunctions.DateToBangla(DateValue).Replace("-", "/");// CustomFunctions.DateToBangla();

        }

        private void Expndrs_Expanded(object sender, RoutedEventArgs e)
        {
            var expndr1 = (Expander)sender;

            this.Expndr01.IsExpanded = (expndr1.Name == "Expndr01" ? true : false);
            this.Expndr02.IsExpanded = (expndr1.Name == "Expndr02" ? true : false);
            this.Expndr03.IsExpanded = (expndr1.Name == "Expndr03" ? true : false);
            this.Expndr04.IsExpanded = (expndr1.Name == "Expndr04" ? true : false);
            // this.Expndr05.IsExpanded = (expndr1.Name == "Expndr05" ? true : false);
            this.Expndr06.IsExpanded = (expndr1.Name == "Expndr06" ? true : false);
            this.Expndr07.IsExpanded = (expndr1.Name == "Expndr07" ? true : false);
            this.Expndr08.IsExpanded = (expndr1.Name == "Expndr08" ? true : false);
        }

        private void spktotxt01_Click(object sender, RoutedEventArgs e)
        {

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

        private async void dgvHearing_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

            this.stkpOwnerNav2.Visibility = Visibility.Visible;
            await ShowInformation01();

        }

        private async Task<bool> ShowInformation01()
        {
            var selectedHearing = dgvHearing.SelectedItem as LscHearingModel;

            if (selectedHearing != null)
            {

                string lscapplid = selectedHearing.Lscapplid;
                string lschearid = selectedHearing.Lschearid;
                string AppComCode1 = lscapplid.Substring(3, 4);

                var pap1 = this.uimLsc1.SetParamLscCaseIndivisualRetriveHearinf(CompCode: AppComCode1, lsapplyid1a: lscapplid, lschearid: lschearid);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                if (JsonDs1a == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return await Task.FromResult(false);
                }
                var CasehearList1a = CustomFunctions.JsonStringToList<CustomClasses.lsc_hearing02>(JsonDs1a, "Table");
                var CasehearList2a = CustomFunctions.JsonStringToList<CustomClasses.hearingattendance01>(JsonDs1a, "Table1");
                var item1a = CasehearList1a[0];
                var item2a = CasehearList2a[0];

                int newSerialNumber = GenerateNewSerialNumber();
                var noticemodel = new lsc_notice
                {
                    slnum = newSerialNumber,
                    lscapplid = lscapplid,
                    LscapplidLast09Digits = selectedHearing.LscapplidLast09Digits,
                    lscntcid = selectedHearing.lscntcid
                };

                var noticeList = new List<lsc_notice> { noticemodel };
                this.dgvHearing01.ItemsSource = noticeList;
                this.dgvHearingPressentobjec1.ItemsSource = CasehearList2a;
                this.gridApplicationList.Visibility = Visibility.Collapsed;
                this.sunanitxt_01.Text = item1a.lsaplicantspc;
                this.sunanitxt_02.Text = item1a.lsopntspc;
                this.sunanitxt_03.Text = item1a.lsbothspc;
                this.sunanitxt_04.Text = item1a.hearofspc;
                this.sunanitxt_05.Text = item1a.orderaction;
                this.txtbHearingNum.Text = item1a.lschearid;
                this.txtbHearingNum.Uid = item1a.lschearid;
                this.autoUserSearch01.ItemsSource = this.LocalStaffList;
                this.autoUserSearch01.SelectedValue = item1a.hearbyid;
                this.autoUserSearch02.ItemsSource = this.LocalStaffList;
                this.autoUserSearch02.SelectedValue = item1a.hactbyid;
                this.sunanigrid01.Visibility = Visibility.Visible;
                SetCaseStatus(item1a.hearstat);



                return await Task.FromResult(true);
            }


            return await Task.FromResult(false);
        }


        private void SetCaseStatus(string hearstat)
        {
            foreach (ComboBoxItem item in casestatus.Items)
            {
                if (item.Content.ToString() == hearstat)
                {
                    casestatus.SelectedItem = item;
                    break;
                }
            }
        }


        private int GenerateNewSerialNumber()
        {

            if (dgvHearing01.Items.Count > 0)
            {
                var lastItem = dgvHearing01.Items[dgvHearing01.Items.Count - 1] as lsc_notice;
                return lastItem != null ? lastItem.slnum + 1 : 1;
            }
            return 1;
        }



        private void btnAddRow_Click(object sender, RoutedEventArgs e)
        {
            Regex elevenDigitRegex = new Regex(@"^(\d{11}|[০-৯]{11})$");
            if (string.IsNullOrWhiteSpace(txtPsname.Text) || cmbSidetype.SelectedItem == null || string.IsNullOrWhiteSpace(txtNid.Text))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহ পূর্বক সকল তথ্য দিন,ধন্যবাদ", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }
            if (!elevenDigitRegex.IsMatch(txtNid.Text))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("মোবাইল নম্বর অবশ্যই ১১ সংখ্যার হতে হবে।", "সতর্কতা", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var selectedSidetype = (cmbSidetype.SelectedItem as ComboBoxItem).Content.ToString();
            int newSLNumber = this.applicationlist.Count + 1;
            var newAttendance = new CustomClasses.hearingattendance01(newSLNumber)
            {

                prsname = this.txtPsname.Text,
                sidetype = selectedSidetype,
                prsphone = this.txtNid.Text
            };
            this.applicationlist.Add(newAttendance);
            this.dgvHearingPressentobjec1.ItemsSource = null;
            this.dgvHearingPressentobjec1.ItemsSource = this.applicationlist;
            this.txtPsname.Clear();
            this.cmbSidetype.SelectedItem = null;
            this.txtNid.Clear();

        }

        private void btnCloseOwner_Click(object sender, RoutedEventArgs e)
        {
            this.gridOwnerInfo.Visibility = Visibility.Collapsed;
        }

        private void btnOwnerNav1Top2_Click(object sender, RoutedEventArgs e)
        {

        }


        private void ClearSelectedHearing02Item()
        {
            selectedHearing02Item = null;
        }


        public class lsc_hearing03
        {
            public string lscapplid { get; set; }

            public DateTime? noticdat { get; set; }
            public DateTime? ndate { get; set; }
            public string nvktstat { get; set; } = "";
            public string ntext { get; set; }
            public string analog { get; set; }
            public string objsph { get; set; }
            public string optsph { get; set; }
            public string bothsphsm { get; set; }
            public string sunaniofsph { get; set; }
            public string multobi { get; set; }
            public string ordrac { get; set; }
            public string hearbyid { get; set; }
            public string hrattend { get; set; }
            public string ordertype { get; set; }
            public DateTime? multobidate { get; set; }
            public string hearstat { get; set; }
            public string lscnotic { get; set; }
            public string lschear { get; set; }
            public DateTime? heardat { get; set; }
            public string noticyid { get; set; }
            public string refhearid { get; set; }
            public string hrefnote { get; set; }
            public string statnote { get; set; }
            public string lschearid { get; set; }


            public lsc_hearing03() { }

            public lsc_hearing03(
                string lscapplid, DateTime noti, DateTime heardat, DateTime ndate,
                string nvktstat, string ntext, string analog, string objsph,
                string optsph, string bothsphsm, string sunaniofsph, string multobi,
                string ordrac, string hearbyid, string hrattend, string ordertype,
                DateTime multobidate, string hearstat, string lschear, string lschearid)
            {
                this.lscapplid = lscapplid;
                this.noticdat = noticdat;
                this.heardat = heardat;
                this.ndate = ndate;
                this.nvktstat = nvktstat;
                this.ntext = ntext;
                this.analog = analog;
                this.objsph = objsph;
                this.optsph = optsph;
                this.bothsphsm = bothsphsm;
                this.sunaniofsph = sunaniofsph;
                this.multobi = multobi;
                this.ordrac = ordrac;
                this.hearbyid = hearbyid;
                this.hrattend = hrattend;
                this.ordertype = ordertype;
                this.multobidate = multobidate;
                this.hearstat = hearstat;
                this.lschear = lschear;
                this.lschearid = lschearid;
            }
        }



        private async void btnsave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Skip validation if `nothivukto0` is checked
                if (nothivukto0.IsChecked == true)
                {
                    await this.AddEditCaseHearingInfo(this.txtbHearingNum.Uid);
                    return;
                }

                // Validation for `multobichkBox` and `adeshchkBox`
                if (!(multobichkBox.IsChecked ?? false) && !(adeshchkBox.IsChecked ?? false))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহ পূর্বক মুলতবি অথবা শুনানীর আদেশ প্রদান করুন, ধন্যবাদ", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

                // Validation for `multobichkBox`
                if (multobichkBox.IsChecked ?? false)
                {
                    if (string.IsNullOrWhiteSpace(multobiDate.Value?.ToString()) || string.IsNullOrWhiteSpace(sunanitxt_10.Text))
                    {
                        Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহ পূর্বক মুলতবির কারণ ও তারিখ প্রদান করুন, ধন্যবাদ", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                        return;
                    }
                }
                else
                {
                    // Validation for `adeshchkBox`
                    if (!(adeshchkBox.IsChecked ?? false))
                    {
                        Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহ পূর্বক শুনানীর আদেশ প্রদান করুন, ধন্যবাদ", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(sunanitxt_05.Text))
                    {
                        Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহ পূর্বক শুনানীর আদেশ প্রদান করুন, ধন্যবাদ", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                        return;
                    }
                }

                await this.AddEditCaseHearingInfo(this.txtbHearingNum.Uid);
            }
            catch (Exception ex)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show($"An error occurred: {ex.Message}", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task<bool> AddEditCaseHearingInfo(string lschearid1 = "0000")
        {
            string lscapplid1;
            string HearDate1 = this.txtbHearDate.Uid;
            string Originalnvktstat = "";

            if (selectedHearing02Item != null)
            {
                lscapplid1 = selectedHearing02Item.lscapplid;
            }
            else
            {
                var selectedHearingItem = dgvHearing01.SelectedItem as lsc_notice;
                if (selectedHearingItem == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহ পূর্বক মামলা নির্বাচন করুন", CustomBaseInfo.AppTitle,
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return await Task.FromResult(false);
                }
                lscapplid1 = selectedHearingItem.lscapplid;
            }

            string AppComCode1 = "";
            if (lscapplid1.StartsWith("S"))
            {
                AppComCode1 = lscapplid1.Substring(4, 4);
            }
            else
            {
                AppComCode1 = lscapplid1.Substring(3, 4);
            }

            lsc_hearing03 hearingStatus = new lsc_hearing03();
            if (raaystatus.SelectedItem is ComboBoxItem selectedItem)
            {
                var selectedOrderTag = selectedItem.Tag?.ToString();
                hearingStatus.ordertype = selectedOrderTag;
            }

            var autoUser = officerSeal01.Tag.ToString();
            string sunanitxt_08Content = sunanitxt_08lbl.Content.ToString();
            string nNextValue = sunanitxt_08Content + sunanitxt_08.Text;



            try
            {
                string lscHearXml = $@"
                <lschearing>
                    <hearing>
                        <hearsl></hearsl>
                        <heardate>{HearDate1}</heardate>
                        <analog>{sunanitxt_06.Text}</analog>
                        <objsph>{sunanitxt_01.Text}</objsph>
                        <optsph>{sunanitxt_02.Text}</optsph>
                        <bothsphsm>{sunanitxt_03.Text}</bothsphsm>
                        <sunaniofsph>{sunanitxt_04.Text}</sunaniofsph>
                        <ordrac>{sunanitxt_05.Text}</ordrac>
                        <multobi>{sunanitxt_10.Text}</multobi>
                        <nextdate>{multobiDate.Text}</nextdate>
                    </hearing>
                </lschearing>";

                string lscNoticXml = $@"
                    <lscnotice>
                        <notice>
                            <nsl></nsl>
                            <ndate>{noticeDate8.Value:yyyy-MM-dd}</ndate>
                            <ntext>{nNextValue}</ntext>
                        </notice>
                    </lscnotice>";


                var originalNotices = new List<XElement>();
                var originalHearings = new List<XElement>();

                if (OriginalHearList != null && OriginalHearList.Any())
                {
                    foreach (var item in OriginalHearList)
                    {
                        if (!string.IsNullOrEmpty(item.lscnotic))
                        {
                            var notices = XDocument.Parse(item.lscnotic).Descendants("notice");
                            originalNotices.AddRange(notices);
                        }

                        if (!string.IsNullOrEmpty(item.lschear))
                        {
                            var hearings = XDocument.Parse(item.lschear).Descendants("hearing");
                            originalHearings.AddRange(hearings);
                        }
                        if (!string.IsNullOrEmpty(item.nvktstat))
                        {
                            item.nvktstat = Originalnvktstat.Trim();
                        }
                    }
                }

                var newNotices = XDocument.Parse(lscNoticXml).Descendants("notice").ToList();
                originalNotices.AddRange(newNotices);

                var newHearings = XDocument.Parse(lscHearXml).Descendants("hearing").ToList();
                originalHearings.AddRange(newHearings);

                int nslCounter = 2;
                foreach (var notice in originalNotices)
                {
                    notice.Element("nsl").Value = nslCounter.ToString();
                    nslCounter++;
                }

                int lastNoticeNumber = originalNotices.Any()
                    ? int.Parse(originalNotices.Last().Element("nsl").Value)
                    : 1;

                int hearslCounter = lastNoticeNumber + 1;
                foreach (var hearing in originalHearings)
                {
                    hearing.Element("hearsl").Value = hearslCounter.ToString();
                    hearslCounter++;
                }

                string finalLscNoticXml = new XElement("lscnotice", originalNotices).ToString();
                string finalLscHearXml = new XElement("lschearing", originalHearings).ToString();

                StringBuilder hrattendBuilder = new StringBuilder("<attendance>");
                foreach (var item in dgvHearingPressentobjec1.Items)
                {
                    if (item is CustomClasses.hearingattendance01 attendanceItem)
                    {
                        hrattendBuilder.Append($@"
                        <person>
                            <slnum>{System.Security.SecurityElement.Escape(attendanceItem.slnum.ToString())}</slnum>
                            <name>{System.Security.SecurityElement.Escape(attendanceItem.prsname)}</name>
                            <sidetype>{System.Security.SecurityElement.Escape(attendanceItem.sidetype)}</sidetype>
                            <mobileno>{System.Security.SecurityElement.Escape(attendanceItem.prsphone)}</mobileno>
                        </person>");
                    }
                }
                hrattendBuilder.Append("</attendance>");
                string hrattendXml = hrattendBuilder.ToString();

                if (nothivukto1.IsChecked == true)
                    hearingStatus.nvktstat = "1";
                else if (nothivukto0.IsChecked == true)
                    hearingStatus.nvktstat = "0";
                else
                    hearingStatus.nvktstat = "";

                string statushear = "";

                if (multobichkBox.IsChecked == true)
                {
                    statushear = raaystatus.Text;
                }
                else if (adeshchkBox.IsChecked == true)
                {
                    statushear = casestatus.Text;
                }

                var HearingInfo1a = new lsc_hearing03
                {
                    lscapplid = lscapplid1,
                    hrattend = hrattendXml,
                    ntext = nNextValue,
                    lschear = finalLscHearXml,
                    lscnotic = finalLscNoticXml,
                    hearbyid = autoUser,
                    hearstat = statushear,
                    noticdat = adeshDate7.Value.HasValue ? adeshDate7.Value.Value : DateTime.Parse("01-Jan-1900"),
                    heardat = adeshDate07.Value.HasValue ? adeshDate07.Value.Value : DateTime.Parse("01-Jan-1900"),
                    ndate = noticeDate8.Value.HasValue ? noticeDate8.Value.Value : DateTime.Parse("01-Jan-1900"),
                    multobidate = multobiDate.Value.HasValue ? multobiDate.Value.Value : DateTime.Parse("01-Jan-1900"),
                    nvktstat = hearingStatus.nvktstat,
                    noticyid = autoUser,
                    refhearid = "000000",
                    hrefnote = "simple hrefnote",
                    statnote = "simple statnote",
                };

                var list1a = new List<lsc_hearing03> { HearingInfo1a };
                var tbl1 = CustomFunctions.ListToDataTable(list1a);
                tbl1.TableName = "tbl1";
                var tbl2 = CustomFunctions.ListToDataTable(this.applicationlist);
                tbl2.TableName = "tbl2";

                DataSet ds1 = new DataSet("ds1");
                ds1.Tables.Add(tbl1);
                ds1.Tables.Add(tbl2);

                var pap1 = this.uimLsc1.SetParamLscUpdateCaseHearingInfo01(CompCode: AppComCode1, lscapplid1a: lscapplid1, lschearid1a: lschearid1,
                    heardat1a: HearDate1, hearingds1a: ds1);

                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                if (JsonDs1a == null)
                {
                    if (CustomBaseInfo.DatabaseErrorInfoList != null && CustomBaseInfo.DatabaseErrorInfoList.Any())
                    {
                        foreach (var errorInfo in CustomBaseInfo.DatabaseErrorInfoList)
                        {
                            Xceed.Wpf.Toolkit.MessageBox.Show(errorInfo.errormessage, CustomBaseInfo.AppTitle,
                                MessageBoxButton.OK, MessageBoxImage.Stop);
                        }
                    }
                    else
                    {
                        Xceed.Wpf.Toolkit.MessageBox.Show("An unknown error occurred.", CustomBaseInfo.AppTitle,
                            MessageBoxButton.OK, MessageBoxImage.Stop);
                    }
                    return await Task.FromResult(false);
                }

                // Parse JsonDs1a to get the first table's data
                var hearingData = CustomFunctions.JsonStringToList<lsc_hearing03>(JsonDs1a, "Table");
                if (hearingData != null && hearingData.Any())
                {
                    var hearing = hearingData[0];
                    // Bind the first 4 digits of lschearid to txtbHearingNum
                    if (!string.IsNullOrEmpty(hearing.lschearid) && hearing.lschearid.Length >= 4)
                    {
                        txtbHearingNum.Text = hearing.lschearid.Substring(0, 4);
                    }
                }

                // Display success message in Bangla
                Xceed.Wpf.Toolkit.MessageBox.Show("তথ্য সংরক্ষণ করা হয়েছে", CustomBaseInfo.AppTitle,
                    MessageBoxButton.OK, MessageBoxImage.Information);

                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred: {ex.Message}");
                return false;
            }
        }



        //private async Task<bool> AddEditCaseHearingInfo(string lschearid1 = "0000")
        //{
        //    string lscapplid1;
        //    string HearDate1 = this.txtbHearDate.Uid;

        //    if (selectedHearing02Item != null)
        //    {
        //        lscapplid1 = selectedHearing02Item.lscapplid;
        //    }
        //    else
        //    {
        //        var selectedHearingItem = dgvHearing01.SelectedItem as lsc_notice;
        //        if (selectedHearingItem == null)
        //        {
        //            Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহ পূর্বক মামলা নির্বাচন করুন", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        //            return await Task.FromResult(false);
        //        }
        //        lscapplid1 = selectedHearingItem.lscapplid;
        //    }

        //    string AppComCode1 = "";

        //    if (lscapplid1.StartsWith("S"))
        //    {
        //        AppComCode1 = lscapplid1.Substring(4, 4);
        //    }
        //    else
        //    {
        //        AppComCode1 = lscapplid1.Substring(3, 4);

        //    }

        //    lsc_hearing03 hearing = new lsc_hearing03();

        //    if (selectedHearing02Item != null)
        //    {
        //        lscapplid1 = selectedHearing02Item.lscapplid;
        //    }
        //    else
        //    {
        //        var selectedHearingItem = dgvHearing01.SelectedItem as lsc_notice;
        //        if (selectedHearingItem == null)
        //        {
        //            Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহ পূর্বক মামলা নির্বাচন করুন", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        //            return await Task.FromResult(false);
        //        }
        //        lscapplid1 = selectedHearingItem.lscapplid;
        //    }


        //    if (raaystatus.SelectedItem is ComboBoxItem selectedItem)
        //    {
        //        var selectedOrderTag = selectedItem.Tag?.ToString();
        //        hearing.ordertype = selectedOrderTag;
        //    }


        //    var autoUser = officerSeal01.Tag.ToString();
        //    string sunanitxt_08Content = sunanitxt_08lbl.Content.ToString();
        //    string nNextValue = sunanitxt_08Content + sunanitxt_08.Text;


        //    try
        //    {

        //        string lscHearXml = $@"
        //            <lschearing>
        //                <hearing>
        //                    <hearsl></hearsl>
        //                    <heardate>{HearDate1}</heardate>
        //                    <analog>{sunanitxt_06.Text}</analog>
        //                    <objsph>{sunanitxt_01.Text}</objsph>
        //                    <optsph>{sunanitxt_02.Text}</optsph>
        //                    <bothsphsm>{sunanitxt_03.Text}</bothsphsm>
        //                    <sunaniofsph>{sunanitxt_04.Text}</sunaniofsph>
        //                    <ordrac>{sunanitxt_05.Text}</ordrac>
        //                    <multobi>{sunanitxt_10.Text}</multobi>
        //                    <nextdate>{multobiDate1.Text}</nextdate>
        //                </hearing>
        //            </lschearing>";

        //        string lscNoticXml = $@"
        //            <lscnotice>
        //                <notice>
        //                    <nsl></nsl>
        //                    <ndate>{noticeDate8.Value}</ndate>
        //                    <ntext>{nNextValue}</ntext>
        //                </notice>
        //            </lscnotice>";



        //        StringBuilder hrattendBuilder = new StringBuilder("<attendance>");
        //        foreach (var item in dgvHearingPressentobjec1.Items)
        //        {
        //            if (item is CustomClasses.hearingattendance01 attendanceItem)
        //            {
        //                hrattendBuilder.Append($@"
        //                <person>
        //                    <slnum>{System.Security.SecurityElement.Escape(attendanceItem.slnum.ToString())}</slnum>
        //                    <name>{System.Security.SecurityElement.Escape(attendanceItem.prsname)}</name>
        //                    <sidetype>{System.Security.SecurityElement.Escape(attendanceItem.sidetype)}</sidetype>
        //                    <mobileno>{System.Security.SecurityElement.Escape(attendanceItem.prsphone)}</mobileno>
        //                </person>");
        //            }
        //        }
        //        hrattendBuilder.Append("</attendance>");
        //        string hrattendXml = hrattendBuilder.ToString();


        //        if (nothivukto1.IsChecked == true)
        //            hearing.nvktstat = "1";
        //        else if (nothivukto0.IsChecked == true)
        //            hearing.nvktstat = "0";
        //        else
        //            hearing.nvktstat = "Unknown";


        //        var HearingInfo1a = new lsc_hearing03
        //        {
        //            lscapplid = lscapplid1,
        //            hrattend = hrattendXml,
        //            ntext = nNextValue,
        //            lschear = lscHearXml,
        //            lscnotic = lscNoticXml,
        //            //analog = sunanitxt_06.Text,
        //            //objsph = sunanitxt_01.Text,
        //            //optsph = sunanitxt_02.Text,
        //            //bothsphsm = sunanitxt_03.Text,
        //            //sunaniofsph = sunanitxt_04.Text,
        //            //multobi = sunanitxt_10.Text,
        //            //ordrac = sunanitxt_05.Text,
        //            hearbyid = autoUser,
        //            hearstat = casestatus.Text,
        //            noticdat = adeshDate7.Value.HasValue ? adeshDate7.Value.Value : DateTime.Parse("01-Jan-1900"),
        //            heardat = adeshDate07.Value.HasValue ? adeshDate07.Value.Value : DateTime.Parse("01-Jan-1900"),
        //            ndate = noticeDate8.Value.HasValue ? noticeDate8.Value.Value : DateTime.Parse("01-Jan-1900"),
        //            multobidate = multobiDate1.Value.HasValue ? multobiDate1.Value.Value : DateTime.Parse("01-Jan-1900"),
        //            nvktstat = hearing.nvktstat,
        //            noticyid = autoUser,
        //            refhearid = "000000",
        //            hrefnote = "simple hrefnote", 
        //            statnote = "simple statnote",
        //        };

        //        var list1a = new List<lsc_hearing03>();
        //        list1a.Add(HearingInfo1a);
        //        var tbl1 = CustomFunctions.ListToDataTable(list1a);
        //        tbl1.TableName = "tbl1";
        //        var tbl2 = CustomFunctions.ListToDataTable(this.applicationlist);
        //        tbl2.TableName = "tbl2";
        //        DataSet ds1 = new DataSet("ds1");
        //        ds1.Tables.Add(tbl1);
        //        ds1.Tables.Add(tbl2);

        //        var pap1 = this.uimLsc1.SetParamLscUpdateCaseHearingInfo01(CompCode: AppComCode1, lscapplid1a: lscapplid1, lschearid1a: lschearid1, heardat1a: HearDate1, hearingds1a: ds1);
        //        string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
        //        if (JsonDs1a == null)
        //        {
        //            if (CustomBaseInfo.DatabaseErrorInfoList != null && CustomBaseInfo.DatabaseErrorInfoList.Any())
        //            {
        //                foreach (var errorInfo in CustomBaseInfo.DatabaseErrorInfoList)
        //                {
        //                    Xceed.Wpf.Toolkit.MessageBox.Show(errorInfo.errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
        //                }
        //            }
        //            else
        //            {
        //                Xceed.Wpf.Toolkit.MessageBox.Show("An unknown error occurred.", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
        //            }
        //            return await Task.FromResult(false);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error occurred: {ex.Message}");
        //    }
        //    return true;
        //}





        //private async void btnsave_Click(object sender, RoutedEventArgs e)
        //{


        //    await this.AddEditCaseHearingInfo(this.txtbHearingNum.Uid);
        //}

        //private async Task<bool> AddEditCaseHearingInfo(string lschearid1 = "0000")
        //{
        //    string lscapplid1;

        //    if (selectedHearing02Item != null)
        //    {
        //        lscapplid1 = selectedHearing02Item.lscapplid;
        //    }
        //    else
        //    {
        //        var selectedHearingItem = dgvHearing01.SelectedItem as lsc_notice;
        //        if (selectedHearingItem == null)
        //        {
        //            Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহ পূর্বক মামলা নির্বাচন করুন", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        //            return await Task.FromResult(false);
        //        }
        //        lscapplid1 = selectedHearingItem.lscapplid;
        //    }

        //    string AppComCode1 = "";

        //    if(lscapplid1.StartsWith("S"))
        //        {
        //        AppComCode1 = lscapplid1.Substring(4, 4);
        //    }
        //    else
        //    {
        //        AppComCode1 = lscapplid1.Substring(3, 4);

        //    }         
        //    string HearDate1 = this.txtbHearDate.Uid;
        //    string hearbyid = "000000000000";
        //    string hactbyid = "000000000000";
        //    string Hearstat = ((ComboBoxItem)this.casestatus.SelectedItem).Tag.ToString();

        //    if (this.autoUserSearch01.SelectedValue != null)
        //        hearbyid = this.autoUserSearch01.SelectedValue.ToString();

        //    if (this.autoUserSearch01.SelectedValue != null)
        //        hactbyid = this.autoUserSearch02.SelectedValue.ToString();



        //    string lsnoticeXml = $@"
        //            <lschotice>
        //                <notice>
        //                    <objsph>{sunanitxt_01.Text}</objsph>
        //                    <optsph>{sunanitxt_02.Text}</optsph>
        //                    <bothsphsm>{sunanitxt_03.Text}</bothsphsm>
        //                    <sunaniofsph>{sunanitxt_04.Text}</sunaniofsph>
        //                    <ordrac>{sunanitxt_05.Text}</ordrac>
        //                </notice>
        //            </lschotice>";


        //    StringBuilder hrattendBuilder = new StringBuilder("<attendance>");
        //    foreach (var item in dgvHearingPressentobjec1.Items)
        //    {
        //        if (item is CustomClasses.hearingattendance01 attendanceItem)
        //        {
        //            hrattendBuilder.Append($@"
        //        <person>
        //            <slnum>{attendanceItem.slnum}</slnum>
        //            <name>{attendanceItem.prsname}</name>
        //            <sidetype>{attendanceItem.sidetype}</sidetype>
        //            <mobileno>{attendanceItem.prsphone}</mobileno>
        //        </person>");
        //        }
        //    }
        //    hrattendBuilder.Append("</attendance>");
        //    string hrattendXml = hrattendBuilder.ToString();


        //    var HearingInfo1a = new CustomClasses.lsc_hearing01(
        //        lscapplid_: lscapplid1,
        //        lschearid_: lschearid1,
        //        heardat_: HearDate1,
        //        refhearid_: "0000",
        //        hrefnote_: "Sample Note",
        //        hearbyid_: hearbyid,
        //        hactbyid_: hactbyid,
        //        hearstat_: Hearstat,
        //        statnote_: "Status Note Goes here-1",
        //        rowid_: 0,
        //        rowtime_: "01-Jan-1900",
        //        hrattend_: hrattendXml,
        //        lschotice_: lsnoticeXml,
        //        lsaplicantspc_: "Sample Applicant Specific",
        //        lsopntspc_: "Sample Opponent Specific",
        //        lsspcsumury_: "Sample Summary Specific"
        //    );


        //    var list1a = new List<CustomClasses.lsc_hearing01>();
        //    list1a.Add(HearingInfo1a);
        //    var tbl1 = CustomFunctions.ListToDataTable(list1a);
        //    tbl1.TableName = "tbl1";
        //    var tbl2 = CustomFunctions.ListToDataTable(this.applicationlist);
        //    tbl2.TableName = "tbl2";
        //    DataSet ds1 = new DataSet("ds1");
        //    ds1.Tables.Add(tbl1);
        //    ds1.Tables.Add(tbl2);

        //    var pap1 = this.uimLsc1.SetParamLscUpdateCaseHearingInfo01(CompCode: AppComCode1, lscapplid1a: lscapplid1, lschearid1a: lschearid1, heardat1a: HearDate1, hearingds1a: ds1);
        //    string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1, CustomBaseInfo.AppCaseSysDbName);
        //    if (JsonDs1a == null)
        //    {
        //        if (CustomBaseInfo.DatabaseErrorInfoList != null && CustomBaseInfo.DatabaseErrorInfoList.Any())
        //        {
        //            foreach (var errorInfo in CustomBaseInfo.DatabaseErrorInfoList)
        //            {
        //                Xceed.Wpf.Toolkit.MessageBox.Show(errorInfo.errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
        //            }
        //        }
        //        else
        //        {
        //            Xceed.Wpf.Toolkit.MessageBox.Show("An unknown error occurred.", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
        //        }
        //        return await Task.FromResult(false);
        //    }




        //    DataSet ds1o = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
        //    if (ds1o != null && ds1o.Tables.Count > 0)
        //    {
        //        if (ds1o.Tables[0].Rows.Count >= 1 || (ds1o.Tables.Count > 1 && ds1o.Tables[1].Rows.Count >= 1))
        //        {
        //            // Get data from the first table
        //            string lscapplid1o = ds1o.Tables[0].Rows[0]["lscapplid"].ToString();
        //            string lscntcid1o = ds1o.Tables[0].Rows[0]["lschearid"].ToString();
        //            string displayLscntcid = lscntcid1o.Length >= 4 ? lscntcid1o.Substring(0, 4) : lscntcid1o;
        //            this.txtbHearingNum.Text = CustomFunctions.UnicodeNumEng2Ban(displayLscntcid);
        //            this.txtbHearingNum.Uid = displayLscntcid;

        //            this.dtpHearDate1.IsEnabled = false;

        //            // Disable selected row
        //            DisableSelectedRow();
        //            this.btnsave.IsEnabled = false;
        //            if (DateTime.TryParse(ds1o.Tables[0].Rows[0]["setvertime"].ToString(), out DateTime setvertime))
        //            {
        //                this.txtbHearingUpdateMessage.Text = "Last Update Time: " + setvertime.ToString("hh:mm:ss tt");
        //            }
        //            else
        //            {
        //                this.txtbHearingUpdateMessage.Text = "Last Update Time: Unknown";
        //            }
        //        }
        //        else if (ds1o.Tables.Count > 1 && ds1o.Tables[1].Rows.Count >= 1)
        //        {
        //            // Get data from the second table
        //            string lscapplid1o = ds1o.Tables[1].Rows[0]["lscapplid"].ToString();
        //            string lscntcid1o = ds1o.Tables[1].Rows[0]["lschearid"].ToString();
        //            string displayLscntcid = lscntcid1o.Length >= 4 ? lscntcid1o.Substring(0, 4) : lscntcid1o;
        //            this.txtbHearingNum.Text = CustomFunctions.UnicodeNumEng2Ban(displayLscntcid);
        //            this.txtbHearingNum.Uid = displayLscntcid;

        //            this.dtpHearDate1.IsEnabled = false;

        //            // Disable selected row
        //            DisableSelectedRow();
        //            this.btnsave.IsEnabled = false;

        //            if (DateTime.TryParse(ds1o.Tables[1].Rows[0]["setvertime"].ToString(), out DateTime setvertime))
        //            {
        //                this.txtbHearingUpdateMessage.Text = "Last Update Time: " + setvertime.ToString("hh:mm:ss tt");
        //            }
        //            else
        //            {
        //                this.txtbHearingUpdateMessage.Text = "Last Update Time: Unknown";
        //            }
        //        }
        //        else
        //        {
        //            MessageBox.Show("No data returned from the server.", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        //        }
        //        Xceed.Wpf.Toolkit.MessageBox.Show("শুনানী সংরক্ষণ হয়েছে", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information);
        //    }
        //    else
        //    {
        //        MessageBox.Show("No data returned from the server.", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        //    }

        //    return true;
        //}


        private void DisableSelectedRow()
        {
            if (dgvHearing01.SelectedItem != null)
            {
                var selectedRow = dgvHearing01.ItemContainerGenerator.ContainerFromItem(dgvHearing01.SelectedItem) as DataGridRow;
                if (selectedRow != null)
                {
                    selectedRow.IsEnabled = false;
                    // Disable the selected row
                }
            }
        }


        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            StackPanel parentPanel = button.Parent as StackPanel;
            string tag = button.Tag.ToString();
            TextBox idTextBox = parentPanel.FindName($"idname_{tag}") as TextBox;
            TextBox targetTextBox = parentPanel.FindName($"sunanitxt_{tag}") as TextBox;

            if (idTextBox != null && targetTextBox != null)
            {
                await RetrieveTextFromDatabase(idTextBox, targetTextBox);
            }
        }

        private async Task<bool> RetrieveTextFromDatabase(TextBox idTextBox, TextBox targetTextBox)
        {
            try
            {
                string ID = CustomFunctions.UnicodeNumBan2Eng(idTextBox.Text);


                var pap1 = this.uimLsc1.SetParamForPlotDataSheet1(_txtid: ID);


                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);


                JObject jsonResponse = JObject.Parse(JsonDs1a);
                string spctxtValue = jsonResponse["Table"][0]["spctxt"].ToString();
                targetTextBox.Text = spctxtValue;
            }
            catch (Exception exp)
            {

                MessageBox.Show($"Error: {exp.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }

        private void CheckBox_Click(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            StackPanel parentPanel = checkBox.Parent as StackPanel;
            StackPanel mobileToPcPanel = parentPanel.FindName($"mobileToPcPanel_{checkBox.Tag}") as StackPanel;

            if (checkBox.IsChecked == true)
            {
                mobileToPcPanel.Visibility = Visibility.Visible;
            }
            else
            {
                mobileToPcPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void HeaderCheckBox_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = (sender as CheckBox).IsChecked ?? false;

            foreach (var item in dgvApplicationList.Items)
            {
                if (item is lsc_notice notice)
                {
                    notice.IsSelected = isChecked;
                }
            }


            dgvApplicationList.Items.Refresh();
        }

        private void ExpenderColor()
        {
            Expndr01.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr02.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr03.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr04.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr05.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr06.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr07.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr08.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr09.Foreground = new SolidColorBrush(Colors.Maroon);
            Expndr10.Foreground = new SolidColorBrush(Colors.Maroon);
        }


        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.dgvHearing01.ItemsSource = null;
            this.SelectedNoticeList.Clear();
            richTextBoxNotice.Document.Blocks.Clear();
            var selectedItems = dgvApplicationList.Items.OfType<lsc_notice>().Where(n => n.IsSelected).ToList();

            if (selectedItems.Count == 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহ করে শুনানির জন্য আবেদন নির্বাচন করুন", CustomBaseInfo.AppTitle,
                    MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }
            sunaniBodyPart.Visibility = Visibility.Visible;
            for (int i = 0; i < selectedItems.Count; i++)
            {
                selectedItems[i].slnum = i + 1;
                SelectedNoticeList.Add(selectedItems[i]);
            }

            this.dgvHearing01.ItemsSource = null;
            dgvHearing01.ItemsSource = SelectedNoticeList;
            this.dgvHearing01.Dispatcher.Invoke(() =>
            {
                dgvHearing01.Items.Refresh();
            });
            var selectedKhtnums = selectedItems.Select(item => item.khtnum).ToList();
            ComboBoxItem selectedItem = cmbCaseType.SelectedItem as ComboBoxItem;
            if (selectedItem != null)
            {
                switch (selectedItem.Tag.ToString())
                {
                    case "OBJ":
                        Expndr01.Header = "আপত্তিকারী পক্ষের বক্তব্য";
                        sunanitxt_01.Watermark = "আপত্তি শুনানী গ্রহণকারী অফিসারের বক্তব্য";
                        Expndr02.Header = "আপত্তি প্রতিপক্ষের বক্তব্য";
                        sunanitxt_02.Watermark = "আপত্তি প্রতিপক্ষের বক্তব্য";

                        cmbSidetype.Items.Clear();
                        cmbSidetype.Items.Add(new ComboBoxItem { Content = "আপত্তিকারীর পক্ষে" });
                        cmbSidetype.Items.Add(new ComboBoxItem { Content = "আপত্তি প্রতিপক্ষের পক্ষে" });
                        break;

                    case "APL":
                        Expndr01.Header = "আপিল পক্ষের বক্তব্য";
                        sunanitxt_01.Watermark = "আপিল শুনানী গ্রহণকারী অফিসারের বক্তব্য";
                        Expndr02.Header = "আপিল প্রতিপক্ষের বক্তব্য";
                        sunanitxt_02.Watermark = "আপিল প্রতিপক্ষের বক্তব্য";

                        cmbSidetype.Items.Clear();
                        cmbSidetype.Items.Add(new ComboBoxItem { Content = "আপিলকারীর পক্ষে" });
                        cmbSidetype.Items.Add(new ComboBoxItem { Content = "আপিল প্রতিপক্ষের পক্ষে" });
                        break;
                }
            }

            this.gridApplicationList.Visibility = Visibility.Collapsed;
            this.sunanigrid01.Visibility = Visibility.Visible;
            foreach (var item in dgvHearing01.Items)
            {
                if (item is lsc_notice checkBox)
                {
                    checkBox.IsSelected = false;
                }
            }
            gridApplicationList.Visibility = Visibility.Collapsed;
            ExpenderColor();

        }

        private void CheckBox_Click_1(object sender, RoutedEventArgs e)
        {

            ((lsc_notice)(this.dgvApplicationList.SelectedItem)).IsSelected = ((lsc_notice)(this.dgvApplicationList.SelectedItem)).IsSelected == true ? false : true;

        }

        public List<lsc_hearing03> OriginalHearList { get; set; } = new List<lsc_hearing03>();


        //private async void dgvHearing01_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        //{
        //    btnsave.Visibility = Visibility.Visible;
        //    sunaniExpandorPart.Visibility = Visibility.Visible;
        //    previousSunani_infoPart.Visibility = Visibility.Visible;
        //    //Expndr06.Visibility = Visibility.Collapsed;
        //    //Expndr01.Visibility = Visibility.Collapsed;
        //    //Expndr02.Visibility = Visibility.Collapsed;
        //    //Expndr03.Visibility = Visibility.Collapsed;
        //    //Expndr04.Visibility = Visibility.Collapsed;
        //    //multobiadeshChk.Visibility = Visibility.Collapsed;



        //    string x = CustomBaseInfo.SignedInUserList[0].rescode.ToString();
        //    CustomClasses.ResInfCodeBook y = CustomBaseInfo.StaffList.First(j => j.rescode == x);
        //    string res = y.resdesc;

        //    this.officerSeal01.Text = res.ToString();
        //    this.officerSeal01.Tag = x;
        //    this.officerSeal02.Text = res.ToString();
        //    this.officerSeal10.Text = res.ToString();

        //    this.dgvHearingPressentobjec1.ItemsSource = null;
        //    var selectedItem = this.dgvHearing01.SelectedItem as lsc_notice;

        //    string lsappid = selectedItem.lscapplid;
        //    string AppComCode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
        //    if (selectedItem != null)
        //    {
        //        var pap1 = this.uimLsc1.SetParamLscCaseApplicationListforhear(CompCode: AppComCode1, lsappid_: lsappid);
        //        string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1, CustomBaseInfo.AppCaseSysDbName);
        //        this.applicationlist = CustomFunctions.JsonStringToList<CustomClasses.hearingattendance01>(JsonDs1a, "Table");

        //        for (int i = 0; i < this.applicationlist.Count; i++)
        //        {
        //            this.applicationlist[i].slnum = i + 1; // Starting SL Number from 1
        //        }

        //        await ClearScreenContents02();
        //        this.dgvHearingPressentobjec1.ItemsSource = this.applicationlist;
        //        this.stkpOwnerNav2.Visibility = Visibility.Visible;
        //        this.btnsave.IsEnabled = true;
        //    }

        //    var pap2 = this.uimLsc1.SetParamLscGetAllhearinfo(CompCode: AppComCode1, lsappid_: lsappid);
        //    string JsonDs2a = await WpfProcessClass.GetDlrsAppJsonData(pap2, CustomBaseInfo.AppCaseSysDbName);

        //    if (!string.IsNullOrEmpty(JsonDs2a))
        //    {
        //        var hearingData = CustomFunctions.JsonStringToList<lsc_hearing03>(JsonDs2a, "Table");
        //        OriginalHearList = hearingData;
        //        var hearing = hearingData[0];
        //        if (hearing.nvktstat.Trim() == "1")
        //        {
        //            Expndr07.IsEnabled = false;
        //            Expndr08.IsEnabled = false;


        //            Expndr06.Visibility = Visibility.Visible;
        //            Expndr01.Visibility = Visibility.Visible;
        //            Expndr02.Visibility = Visibility.Visible;
        //            Expndr03.Visibility = Visibility.Visible;
        //            Expndr04.Visibility = Visibility.Visible;
        //            multobiadeshChk.Visibility = Visibility.Visible;
        //        }
        //    }
        //    else
        //    {
        //        // Handle the case where JsonDs2a is null or empty
        //        OriginalHearList = new List<lsc_hearing03>();
        //    }


        //}

        private async void dgvHearing01_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            btnsave.Visibility = Visibility.Visible;
            sunaniExpandorPart.Visibility = Visibility.Visible;
            previousSunani_infoPart.Visibility = Visibility.Visible;

            this.stkpOwnerNav2.Visibility = Visibility.Visible;

            string x = CustomBaseInfo.SignedInUserList[0].rescode.ToString();
            CustomClasses.ResInfCodeBook y = CustomBaseInfo.StaffList.First(j => j.rescode == x);
            string res = y.resdesc;

            this.officerSeal01.Text = res.ToString();
            this.officerSeal01.Tag = x;
            this.officerSeal02.Text = res.ToString();
            this.officerSeal10.Text = res.ToString();

            var selectedItem = this.dgvHearing01.SelectedItem as lsc_notice;

            if (selectedItem == null) return;

            lscaplid01.Text = selectedItem.lscapplid;
            string lsappid = selectedItem.lscapplid;
            string AppComCode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();

            var pap2 = this.uimLsc1.SetParamLscGetAllhearinfo(CompCode: AppComCode1, lsappid_: lsappid);
            string JsonDs2a = await WpfProcessClass.GetDlrsAppJsonData(pap2);

            if (JsonDs2a == null)
            {
                Expndr07.IsEnabled = true;
                Expndr08.IsEnabled = true;
                adeshDate7.IsEnabled = true;
                adesh01Date.IsEnabled = true;
                adesh1Date.IsEnabled = true;
                Expndr06.Visibility = Visibility.Collapsed;
                Expndr01.Visibility = Visibility.Collapsed;
                Expndr02.Visibility = Visibility.Collapsed;
                Expndr03.Visibility = Visibility.Collapsed;
                Expndr04.Visibility = Visibility.Collapsed;
                multobiadeshChk.Visibility = Visibility.Collapsed;
            }

            if (!string.IsNullOrEmpty(JsonDs2a))
            {
                var hearingData = CustomFunctions.JsonStringToList<lsc_hearing03>(JsonDs2a, "Table");
                OriginalHearList = hearingData;
                var hearing = hearingData[0];

                // Parse LSCNOTIC to check if it contains any notices
                List<(string nsl, string ndate, string ntext)> notices = ParseLSCNotic(hearing.lscnotic);
                if (notices.Any())
                {
                    Expndr07.IsEnabled = false; // Disable Expndr07 if LSCNOTIC has data
                }



                if (hearing.nvktstat?.Trim() == "1")
                {
                    Expndr07.IsEnabled = false;
                    Expndr08.IsEnabled = false;
                    adeshDate7.IsEnabled = false;
                    adesh01Date.IsEnabled = false;
                    adesh1Date.IsEnabled = false;
                    Expndr06.Visibility = Visibility.Visible;
                    Expndr01.Visibility = Visibility.Visible;
                    Expndr02.Visibility = Visibility.Visible;
                    Expndr03.Visibility = Visibility.Visible;
                    Expndr04.Visibility = Visibility.Visible;
                    multobiadeshChk.Visibility = Visibility.Visible;
                }

                UpdateRichTextBox(notices, hearing.noticdat, hearing.heardat, hearing.lschear); // Pass lschear here
            }

            await LoadHearingAttendance(lsappid, AppComCode1);
        }

        //private async void dgvHearing01_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        //{
        //    btnsave.Visibility = Visibility.Visible;
        //    sunaniExpandorPart.Visibility = Visibility.Visible;
        //    previousSunani_infoPart.Visibility = Visibility.Visible;

        //    this.stkpOwnerNav2.Visibility = Visibility.Visible;



        //    string x = CustomBaseInfo.SignedInUserList[0].rescode.ToString();
        //    CustomClasses.ResInfCodeBook y = CustomBaseInfo.StaffList.First(j => j.rescode == x);
        //    string res = y.resdesc;

        //    this.officerSeal01.Text = res.ToString();
        //    this.officerSeal01.Tag = x;
        //    this.officerSeal02.Text = res.ToString();
        //    this.officerSeal10.Text = res.ToString();


        //    var selectedItem = this.dgvHearing01.SelectedItem as lsc_notice;

        //    if (selectedItem == null) return;

        //    string lsappid = selectedItem.lscapplid;
        //    string AppComCode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();

        //    var pap2 = this.uimLsc1.SetParamLscGetAllhearinfo(CompCode: AppComCode1, lsappid_: lsappid);
        //    string JsonDs2a = await WpfProcessClass.GetDlrsAppJsonData(pap2, CustomBaseInfo.AppCaseSysDbName);

        //    if (!string.IsNullOrEmpty(JsonDs2a))
        //    {
        //        var hearingData = CustomFunctions.JsonStringToList<lsc_hearing03>(JsonDs2a, "Table");
        //        OriginalHearList = hearingData;
        //        var hearing = hearingData[0];

        //        if (hearing.nvktstat?.Trim() == "1")
        //        {
        //            //adesh01Date.Text = CustomFunctions.DateToBangla(hearing.noticdat?.ToString("dd-MMM-yyyy")).Replace("-", "/");
        //            //adesh1Date.Text = CustomFunctions.DateToBangla(hearing.heardat?.ToString("dd-MMM-yyyy")).Replace("-", "/");
        //            Expndr07.IsEnabled = false;
        //            Expndr08.IsEnabled = false;
        //            adeshDate7.IsEnabled = false;
        //            adesh01Date.IsEnabled = false;
        //            adesh1Date.IsEnabled = false;
        //            Expndr06.Visibility = Visibility.Visible;
        //            Expndr01.Visibility = Visibility.Visible;
        //            Expndr02.Visibility = Visibility.Visible;
        //            Expndr03.Visibility = Visibility.Visible;
        //            Expndr04.Visibility = Visibility.Visible;
        //            multobiadeshChk.Visibility = Visibility.Visible;

        //        }

        //        List<(string nsl, string ndate, string ntext)> notices = ParseLSCNotic(hearing.lscnotic);
        //        UpdateRichTextBox(notices, hearing.noticdat, hearing.heardat, hearing.lschear); // Pass lschear here
        //    }

        //    await LoadHearingAttendance(lsappid, AppComCode1);
        //}


        private async Task LoadHearingAttendance(string lsappid, string AppComCode1)
        {
            var pap1 = this.uimLsc1.SetParamLscCaseApplicationListforhear(CompCode: AppComCode1, lsappid_: lsappid);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

            if (!string.IsNullOrEmpty(JsonDs1a))
            {
                this.applicationlist = CustomFunctions.JsonStringToList<CustomClasses.hearingattendance01>(JsonDs1a, "Table");

                for (int i = 0; i < applicationlist.Count; i++)
                {
                    applicationlist[i].slnum = i + 1;
                }

                dgvHearingPressentobjec1.ItemsSource = applicationlist;
            }
            else
            {
                dgvHearingPressentobjec1.ItemsSource = null;
            }
        }


        private List<(string nsl, string ndate, string ntext)> ParseLSCNotic(string lscNoticXml)
        {
            var result = new List<(string nsl, string ndate, string ntext)>();
            if (string.IsNullOrWhiteSpace(lscNoticXml)) return result;

            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(lscNoticXml);

            foreach (XmlNode noticeNode in xmlDoc.SelectNodes("//notice"))
            {
                var nsl = noticeNode.SelectSingleNode("nsl")?.InnerText;
                var ndate = noticeNode.SelectSingleNode("ndate")?.InnerText;
                var ntext = noticeNode.SelectSingleNode("ntext")?.InnerText;

                if (!string.IsNullOrEmpty(nsl) && !string.IsNullOrEmpty(ndate) && !string.IsNullOrEmpty(ntext))
                {
                    result.Add((nsl, ndate, ntext));
                }
            }

            return result;
        }


        private void UpdateRichTextBox(List<(string nsl, string ndate, string ntext)> notices, DateTime? noticdat, DateTime? heardat, string lscHearXml)
        {
            var document = new System.Windows.Documents.FlowDocument();

            // Add notices
            if (noticdat.HasValue)
            {
                var paragraph = new System.Windows.Documents.Paragraph();
                paragraph.Inlines.Add(new System.Windows.Documents.Run(
                    $"১। {CustomFunctions.DateToBangla(noticdat.Value.ToString("dd-MMM-yyyy"))}")
                { FontWeight = FontWeights.Bold });
                paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());

                if (heardat.HasValue)
                {
                    paragraph.Inlines.Add(new System.Windows.Documents.Run(
                        $"আগামী {CustomFunctions.DateToBangla(heardat.Value.ToString("dd-MMM-yyyy"))} খ্রিঃ মামলার শুনানীর তারিখ ধার্যে নোটিশ জারী করা হোক")
                    { FontWeight = FontWeights.Normal }); // Normal font
                    //paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                }

                document.Blocks.Add(paragraph);
            }

            foreach (var (nsl, ndate, ntext) in notices)
            {
                var paragraph = new System.Windows.Documents.Paragraph();
                if (DateTime.TryParse(ndate, out DateTime parsedDate))
                {
                    paragraph.Inlines.Add(new System.Windows.Documents.Run(
                        $"{CustomFunctions.UnicodeNumEng2Ban(nsl)}।  {CustomFunctions.DateToBangla(parsedDate.ToString("dd-MMM-yyyy"))}")
                    { FontWeight = FontWeights.Bold });
                    paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                    paragraph.Inlines.Add(new System.Windows.Documents.Run(ntext) { FontWeight = FontWeights.Normal }); // Normal font
                }

                document.Blocks.Add(paragraph);
            }

            // Add LSCHEAR data
            if (!string.IsNullOrWhiteSpace(lscHearXml))
            {
                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(lscHearXml);

                foreach (XmlNode hearingNode in xmlDoc.SelectNodes("//hearing"))
                {
                    var hearsl = hearingNode.SelectSingleNode("hearsl")?.InnerText;
                    var heardate = hearingNode.SelectSingleNode("heardate")?.InnerText;
                    var analog = hearingNode.SelectSingleNode("analog")?.InnerText;
                    var objsph = hearingNode.SelectSingleNode("objsph")?.InnerText;
                    var optsph = hearingNode.SelectSingleNode("optsph")?.InnerText;
                    var bothsphsm = hearingNode.SelectSingleNode("bothsphsm")?.InnerText;
                    var sunaniofsph = hearingNode.SelectSingleNode("sunaniofsph")?.InnerText;
                    var ordrac = hearingNode.SelectSingleNode("ordrac")?.InnerText;
                    var multobi = hearingNode.SelectSingleNode("multobi")?.InnerText;

                    var paragraph = new System.Windows.Documents.Paragraph();
                    paragraph.Inlines.Add(new System.Windows.Documents.Run($"{CustomFunctions.UnicodeNumEng2Ban(hearsl)}।  {CustomFunctions.DateToBangla(heardat.Value.ToString("dd-MMM-yyyy"))}") { FontWeight = FontWeights.Bold });
                    paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());

                    if (!string.IsNullOrEmpty(analog))
                    {
                        paragraph.Inlines.Add(new System.Windows.Documents.Run("প্রারম্ভিক বক্তব্য-") { FontWeight = FontWeights.Bold });
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                        paragraph.Inlines.Add(new System.Windows.Documents.Run(analog) { FontWeight = FontWeights.Normal }); // Normal font
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                    }

                    if (!string.IsNullOrEmpty(objsph))
                    {
                        paragraph.Inlines.Add(new System.Windows.Documents.Run("আপত্তিকারিপক্ষের মালিকানার বর্ণনা-") { FontWeight = FontWeights.Bold });
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                        paragraph.Inlines.Add(new System.Windows.Documents.Run(objsph) { FontWeight = FontWeights.Normal }); // Normal font
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                    }

                    if (!string.IsNullOrEmpty(optsph))
                    {
                        paragraph.Inlines.Add(new System.Windows.Documents.Run("প্রতিপক্ষের মালিকানার বর্ণনা-") { FontWeight = FontWeights.Bold });
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                        paragraph.Inlines.Add(new System.Windows.Documents.Run(optsph) { FontWeight = FontWeights.Normal }); // Normal font
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                    }

                    if (!string.IsNullOrEmpty(bothsphsm))
                    {
                        paragraph.Inlines.Add(new System.Windows.Documents.Run("পর্যালোচনা-") { FontWeight = FontWeights.Bold });
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                        paragraph.Inlines.Add(new System.Windows.Documents.Run(bothsphsm) { FontWeight = FontWeights.Normal }); // Normal font
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                    }

                    if (!string.IsNullOrEmpty(sunaniofsph))
                    {
                        paragraph.Inlines.Add(new System.Windows.Documents.Run("শুনানী গ্রহণকারী অফিসারের মতামত-") { FontWeight = FontWeights.Bold });
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                        paragraph.Inlines.Add(new System.Windows.Documents.Run(sunaniofsph) { FontWeight = FontWeights.Normal }); // Normal font
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                    }

                    if (!string.IsNullOrEmpty(ordrac))
                    {
                        paragraph.Inlines.Add(new System.Windows.Documents.Run("আদেশ") { FontWeight = FontWeights.Bold });
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                        paragraph.Inlines.Add(new System.Windows.Documents.Run(ordrac) { FontWeight = FontWeights.Normal }); // Normal font
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                    }

                    if (!string.IsNullOrEmpty(multobi))
                    {
                        paragraph.Inlines.Add(new System.Windows.Documents.Run("মুলতবি") { FontWeight = FontWeights.Bold });
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                        paragraph.Inlines.Add(new System.Windows.Documents.Run(multobi) { FontWeight = FontWeights.Normal }); // Normal font
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                        paragraph.Inlines.Add(new System.Windows.Documents.LineBreak());
                    }

                    document.Blocks.Add(paragraph);
                }
            }

            richTextBoxNotice.Document = document;
        }


        private void casestatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            this.casestatus.Foreground = ((ComboBoxItem)this.casestatus.SelectedItem).Foreground;
            this.casestatus.Uid = ((ComboBoxItem)this.casestatus.SelectedItem).Uid;

            // Handle visibility of adeshDatePart
            if (adeshDatePart == null)
            {
                //MessageBox.Show("adeshDatePart is null. Check x:Name in XAML and ensure InitializeComponent() is called.");
                return;
            }

            var selectedItem = this.casestatus.SelectedItem as ComboBoxItem;

            if (selectedItem != null && selectedItem.Tag?.ToString() == "মুলতবি" || selectedItem.Tag?.ToString() == "দিনান্তর")
            {
                adeshDatePart.Visibility = Visibility.Visible;
                tamilcheckBox.Visibility = Visibility.Collapsed;

            }
            else if (selectedItem != null && selectedItem.Tag?.ToString() == "মঞ্জুর")
            {
                tamilcheckBox.Visibility = Visibility.Visible;
                adeshDatePart.Visibility = Visibility.Collapsed;
            }
            else
            {
                adeshDatePart.Visibility = Visibility.Collapsed;
                tamilcheckBox.Visibility = Visibility.Collapsed;
            }
        }

        private void btnHearlst_Click(object sender, RoutedEventArgs e)
        {
            RetriveSunanilist();
        }

        private void searchbtn02_Click(object sender, RoutedEventArgs e)
        {
            RetriveSunanilist();
        }

        private void SelectAllCheckBox01_Click(object sender, RoutedEventArgs e)
        {


            bool isChecked = (sender as CheckBox).IsChecked ?? false;
            foreach (LscHearingModel item in dgvHearing.Items)
            {
                item.IsSelected = isChecked;
            }
            dgvHearing.Items.Refresh();
        }

        private async void btninsert01_Click(object sender, RoutedEventArgs e)
        {

            Button button = sender as Button;
            StackPanel parentPanel = button.Parent as StackPanel;
            string tag = button.Tag.ToString();
            TextBox targetTextBox = parentPanel.FindName($"sunanitxt_{tag}") as TextBox;
            TextBlock rowIdTextBlock = parentPanel.FindName($"rowIdTextBlock_{tag}") as TextBlock;

            if (targetTextBox != null && rowIdTextBlock != null)
            {
                await InsertTextToDatabase(targetTextBox, rowIdTextBlock);
            }

        }

        private async Task<bool> InsertTextToDatabase(TextBox targetTextBox, TextBlock rowIdTextBlock)
        {
            try
            {

                string spctxt = targetTextBox.Text;
                var pap1 = this.uimLsc1.setinsertspktext(_spctxt: spctxt);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                if (string.IsNullOrEmpty(JsonDs1a))
                {
                    MessageBox.Show("Insertion failed. No response from the database.", "Insert Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return await Task.FromResult(false);
                }

                JObject jsonResponse = JObject.Parse(JsonDs1a);
                string rowId = jsonResponse["Table"][0]["rowid"]?.ToString();
                rowIdTextBlock.Text = rowId;

            }
            catch (Exception exp)
            {
                MessageBox.Show($"Error: {exp.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return await Task.FromResult(false);
            }

            return await Task.FromResult(true);
        }

        private async void CheckBox_Click_2(object sender, RoutedEventArgs e)
        {

            modalgrid.Visibility = Visibility.Visible;
            ParentContent.IsEnabled = false;
            gridApplicationList.IsEnabled = false;

            var animationDuration = TimeSpan.FromSeconds(0.6);

            // Use Dispatcher to delay animation start until layout is updated
            await Dispatcher.BeginInvoke(new Action(() =>
            {
                // Check if ActualWidth and ActualHeight are available
                double targetWidth = modalgrid.ActualWidth > 0 ? modalgrid.ActualWidth : 800; // Fallback to a default if needed
                double targetHeight = modalgrid.ActualHeight > 0 ? modalgrid.ActualHeight : 370;

                // Define the wipe animation with the specified duration
                var wipeAnimation = new RectAnimation
                {
                    From = new Rect(0, 0, 0, 0),
                    To = new Rect(0, 0, targetWidth, targetHeight),
                    Duration = new Duration(animationDuration)
                };

                // Apply a clipping mask using RectangleGeometry for the wipe effect
                var wipeClip = new RectangleGeometry
                {
                    Rect = new Rect(0, 0, 0, 0) // Start fully clipped at top-left
                };
                modalgrid.Clip = wipeClip;


                // Start the wipe animation
                wipeClip.BeginAnimation(RectangleGeometry.RectProperty, wipeAnimation);
            }), System.Windows.Threading.DispatcherPriority.Loaded);

        }



        private async Task<bool> ShowKhanentryWindow()
        {
            Window parentWindow = System.Windows.Application.Current.MainWindow;// Window.GetWindow(this);
            double targetTop = parentWindow.Top + parentWindow.ActualHeight * 0.25 / 4 + 90;
            double targetLeft = parentWindow.Left + parentWindow.ActualWidth * 0.25 / 2;

            var uc1 = new ucHearingWoNotice();// await this.CreateUserControl(this.uc1Name); //WpfProcessAccess.CreateUserControl(uc1Name1);                    
            if (uc1 == null)
                return await Task.FromResult(false);




            AppChildWindow1 win1 = new AppChildWindow1(uc1, uc1.Tag.ToString(), uc1.Tag.ToString())
            {
                Owner = parentWindow,
                Top = parentWindow.Top,
                Left = parentWindow.Left,
                Height = parentWindow.ActualHeight - parentWindow.ActualHeight * 0.25,
                Width = parentWindow.ActualWidth - parentWindow.ActualWidth * 0.25,
                Opacity = 0, // Start with invisible
            };

            uc1.Height = win1.Height;
            uc1.Width = win1.Width;
            win1.Show();

            uc1.cmbCaseType.SelectedIndex = this.cmbCaseType.SelectedIndex;
            uc1.cmbZoneToFind.SelectedIndex = this.cmbZoneToFind.SelectedIndex;
            uc1.cmbRSNum.SelectedIndex = this.cmbRSNum.SelectedIndex;
            uc1.cmbKhatStatus.SelectedIndex = this.cmbKhatStatus.SelectedIndex;
            uc1.autoDistSearch.ItemsSource = this.autoDistSearch.ItemsSource;
            uc1.autoDistSearch.SelectedValue = this.autoDistSearch.SelectedValue;
            uc1.autoThanaSearch.ItemsSource = this.autoThanaSearch.ItemsSource;
            uc1.autoThanaSearch.SelectedValue = this.autoThanaSearch.SelectedValue;
            uc1.autoMouzaSearch.ItemsSource = this.autoMouzaSearch.ItemsSource;
            uc1.autoMouzaSearch.SelectedValue = this.autoMouzaSearch.SelectedValue;
            uc1.autoSheetSearch.ItemsSource = this.autoSheetSearch.ItemsSource;
            uc1.autoSheetSearch.SelectedValue = this.autoSheetSearch.SelectedValue;


            win1.Height = parentWindow.Height - parentWindow.Height * 0.25;// 130;
            win1.Width = parentWindow.Width - parentWindow.Width * 0.25;// 80;

            string RsNum2MouzaSheetNum1 = this.cmbRSNum.Text.Trim() + "," + this.lblDiviName.Content.ToString().Trim() + "," + this.autoDistSearch.Text.Trim()
                                           + "," + this.autoThanaSearch.Text.Trim() + ", " + this.autoMouzaSearch.Text.Trim() + "," + this.autoSheetSearch.Text.Trim();



            Storyboard sb = new Storyboard();


            DoubleAnimation moveY = new DoubleAnimation(targetTop, new Duration(TimeSpan.FromSeconds(2)));
            Storyboard.SetTarget(moveY, win1);
            Storyboard.SetTargetProperty(moveY, new PropertyPath(Window.TopProperty));
            sb.Children.Add(moveY);


            DoubleAnimation moveX = new DoubleAnimation(targetLeft, new Duration(TimeSpan.FromSeconds(2)));
            Storyboard.SetTarget(moveX, win1);
            Storyboard.SetTargetProperty(moveX, new PropertyPath(Window.LeftProperty));
            sb.Children.Add(moveX);


            DoubleAnimation fade = new DoubleAnimation(1, new Duration(TimeSpan.FromSeconds(2)));
            Storyboard.SetTarget(fade, win1);
            Storyboard.SetTargetProperty(fade, new PropertyPath(Window.OpacityProperty));
            sb.Children.Add(fade);

            sb.Begin();

            return await Task.FromResult(true);
        }

        private async void dgvHearing02_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            this.dgvHearingPressentobjec1.ItemsSource = null;
            selectedHearing02Item = this.dgvHearing02.SelectedItem as CustomReportClasses.ReportCaseApplication;
            if (selectedHearing02Item != null)
            {
                string fullLscapplid = selectedHearing02Item.lscapplid;
                string AppComCode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
                var pap1 = this.uimLsc1.SetParamLscCaseApplicationListforhear(CompCode: AppComCode1, lsappid_: fullLscapplid);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                this.applicationlist = CustomFunctions.JsonStringToList<CustomClasses.hearingattendance01>(JsonDs1a, "Table");

                for (int i = 0; i < this.applicationlist.Count; i++)
                {
                    this.applicationlist[i].slnum = i + 1; // Starting SL Number from 1
                }

                this.dgvHearingPressentobjec1.ItemsSource = this.applicationlist;
                this.stkpOwnerNav2.Visibility = Visibility.Visible;
            }
        }

        private void dgvApplicationList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void modal_close_Click(object sender, RoutedEventArgs e)
        {
            var animationDuration = TimeSpan.FromSeconds(0.6);

            // Define the reverse wipe animation for closing
            var wipeAnimation = new RectAnimation
            {
                // Start from the full size of modalgrid
                From = new Rect(0, 0, modalgrid.ActualWidth, modalgrid.ActualHeight),

                To = new Rect(0, 0, 0, 0),
                Duration = new Duration(animationDuration)
            };


            var wipeClip = new RectangleGeometry
            {
                Rect = new Rect(0, 0, modalgrid.ActualWidth, modalgrid.ActualHeight) // Start fully visible
            };
            modalgrid.Clip = wipeClip;


            // Set visibility and state after the animation completes
            wipeAnimation.Completed += (s, ev) =>
            {

                modalgrid.Visibility = Visibility.Collapsed;
                ParentContent.IsEnabled = true;
                gridApplicationList.IsEnabled = true;
                ((CheckBox)ParentContent.FindName("OpenModalCheckbox")).IsChecked = false;
            };

            // Start the close wipe animation
            wipeClip.BeginAnimation(RectangleGeometry.RectProperty, wipeAnimation);






        }

        private void addingCheckBox_Click(object sender, RoutedEventArgs e)
        {

            var checkBox = sender as CheckBox;

            ComboBoxItem selectedItem = cmbCaseType.SelectedItem as ComboBoxItem;

            if (selectedItem != null)
            {
                // Check the Tag of the selected item
                switch (selectedItem.Tag.ToString())
                {
                    case "OBJ":
                        modalcmbSidetype.Items.Clear();
                        modalcmbSidetype.Items.Add(new ComboBoxItem { Content = "আপত্তিকারী" });
                        modalcmbSidetype.Items.Add(new ComboBoxItem { Content = "আপত্তি প্রতিপক্ষ" });
                        break;

                    case "APL":
                        modalcmbSidetype.Items.Clear();
                        modalcmbSidetype.Items.Add(new ComboBoxItem { Content = "আপিলকারী" });
                        modalcmbSidetype.Items.Add(new ComboBoxItem { Content = "আপিল প্রতিপক্ষ" });
                        break;
                }
            }

            if (checkBox != null)
            {
                if (checkBox.IsChecked == true)
                {
                    this.crudForm.Visibility = Visibility.Visible;
                    this.txtmamlanum01.Text = string.Empty;
                }
                else
                {
                    this.crudForm.Visibility = Visibility.Hidden;
                }

            }
        }

        private void modalbtnAddRow_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(this.modaltxtPsname.Text) || modalcmbSidetype.SelectedItem == null || string.IsNullOrWhiteSpace(modaltxtNid.Text))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহ পূর্বক সকল তথ্য দিন,ধন্যবাদ", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }
            var selectedSidetype = (modalcmbSidetype.SelectedItem as ComboBoxItem).Content.ToString();
            int newSLNumber = applicationlist01.Count + 1;
            var newAttendance = new CustomClasses.hearingattendance02(newSLNumber)
            {

                prsname = this.modaltxtPsname.Text,
                sidetype = selectedSidetype,
                prsphone = this.modaltxtNid.Text
            };
            this.applicationlist01.Add(newAttendance);
            this.modaldgvHearingPressentobjec1.ItemsSource = null;
            this.modaldgvHearingPressentobjec1.ItemsSource = this.applicationlist01;
            this.modaltxtPsname.Clear();
            this.modalcmbSidetype.SelectedItem = null;
            this.modaltxtNid.Clear();
        }


        private void modalbtnCloseOwner_Click(object sender, RoutedEventArgs e)
        {
            this.crudForm.Visibility = Visibility.Collapsed;
            addingCheckBox.IsChecked = false;
        }



        private async void btnsave02_Click(object sender, RoutedEventArgs e)
        {
            bool success = await AddEditCaseApplication();

            if (success)
            {

                Xceed.Wpf.Toolkit.MessageBox.Show("মামলা সংরক্ষণ হয়েছে,ধন্যবাদ", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("এই মুহূর্তে মামলা টি সংরক্ষণ করা যাচ্ছে না,পুনরায় চেষ্টা করুন", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }


        public async Task<bool> AddEditCaseApplication(string lscapplid1a = "NEWID")
        {
            try
            {
                var list2a = this.applicationlist01;
                if (list2a == null)
                {

                    Xceed.Wpf.Toolkit.MessageBox.Show("No data found in application list.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    return false;
                }
                var noticeList = new List<CustomClasses.lsc_notice>();

                string MainKhtnum = CustomFunctions.UnicodeNumBan2Eng(this.txtkhatnum01.Text.Trim());
                string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();
                string CurDag = CustomFunctions.UnicodeNumBan2Eng(this.txtdagnum.Text.Trim());
                string AplyDate1 = DateTime.Today.ToString();
                string mouza = this.autoMouzaSearch.SelectedValue.ToString();
                string rsnum = cmbRSNum.SelectedValue?.ToString();
                string lscapplid1 = "";

                string lscntcid1 = "0000";
                DateTime today = DateTime.Today;
                string NoticeDate1 = today.ToString("yyyy-MM-dd");

                ComboBoxItem selectedItem = (ComboBoxItem)cmbCaseType.SelectedItem;
                if (selectedItem != null)
                {
                    // Check the Tag of the selected ComboBoxItem
                    if (selectedItem.Tag.ToString() == "OBJ")
                    {
                        lscapplid1 = "OBJ" + CustomBaseInfo.AppComCode + mouza + "0"
                                     + DateTime.Parse(AplyDate1).ToString("yyMM")
                                     + "00000";
                    }
                    else
                    {
                        lscapplid1 = "APL" + CustomBaseInfo.AppComCode + mouza + "0"
                                     + DateTime.Parse(AplyDate1).ToString("yyMM")
                                     + "00000";
                    }
                }

                var Application00a = new CustomClasses.lsc_apply00(
                    lscapplid_: lscapplid1,
                    applydat_: AplyDate1,
                    comcod_: CustomBaseInfo.AppComCode,
                    shetnum_: shetnum1,
                    pltnum_: CurDag,
                    khtnum_: MainKhtnum,
                    unitcod_: mouza,
                    aplystat_: "শুনানীর জন্য প্রস্তুত",
                    rowid_: 0,
                    rowtime_: "01-Jan-1900"
                );

                var list1a = new List<CustomClasses.lsc_apply00> { Application00a };
                int reptslCounterOpottikari = 1;
                int reptslCounterApottiProtipokkho = 1;

                foreach (var item in list2a)
                {
                    item.lscapplid = lscapplid1;

                    if (item.sidetype == "আপত্তিকারী" || item.sidetype == "আপিলকারী")
                    {
                        item.reptsl = reptslCounterOpottikari;
                        reptslCounterOpottikari++;
                    }
                    else if (item.sidetype == "আপত্তি প্রতিপক্ষ" || item.sidetype == "আপিল প্রতিপক্ষ")
                    {
                        item.reptsl = reptslCounterApottiProtipokkho;
                        reptslCounterApottiProtipokkho++;
                    }
                }

                var tbl0 = CustomFunctions.ListToDataTable(list1a);
                tbl0.TableName = "tbl0";
                var tbl1 = CustomFunctions.ListToDataTable(list2a);
                tbl1.TableName = "tbl1";
                DataSet ds1 = new DataSet("ds1");
                ds1.Tables.Add(tbl0);
                ds1.Tables.Add(tbl1);

                string AppComCode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
                var pap1 = this.uimLsc1.SetParamLscUpdateCaseApplication(CompCode: AppComCode1, lscapplid1a: lscapplid1, applydat1a: AplyDate1, applyds1a: ds1);

                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                if (JsonDs1a == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return false;
                }

                dynamic jsonObject = JsonConvert.DeserializeObject(JsonDs1a);
                string lscapplid = "";
                string mamlanum = "";

                if (jsonObject.Table != null && jsonObject.Table.Count > 0)
                {

                    lscapplid = jsonObject.Table[0].lscapplid;
                    if (!string.IsNullOrEmpty(lscapplid) && lscapplid.Length >= 12)
                    {
                        mamlanum = lscapplid.Substring(0, 3) + "-" + lscapplid.Substring(lscapplid.Length - 9);
                    }
                }

                var NoticeInfo1a = new CustomClasses.lsc_notice(lscapplid_: lscapplid, lscntcid_: lscntcid1, lscntcdat_: NoticeDate1, nexprydat_: NoticeDate1, refntcid_: "", refnote_: "", noticetxt_: "", heardat_: DateTime.Today.ToString("yyyy-MM-dd"),
                    hearplace_: "", noticebyid_: "", rowid_: 0, rowtime_: "01-Jan-1900"
                );
                noticeList.Add(NoticeInfo1a);

                var tbl2 = CustomFunctions.ListToDataTable(noticeList);
                tbl2.TableName = "tbl1";
                DataSet ds2 = new DataSet("ds1");
                ds2.Tables.Add(tbl2);


                var pap2 = this.uimLsc1.SetParamLscUpdateCaseNoticeInfo(CompCode: AppComCode1, lscapplid1a: lscapplid, lscntcid1a: lscntcid1, lscntcdat1a: NoticeDate1, noticeds1a: ds2);
                string JsonDs12a = await WpfProcessClass.GetDlrsAppJsonData(pap2);
                if (JsonDs12a == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return await Task.FromResult(false);
                }
                this.txtmamlanum01.Text = mamlanum;
                await ClearScreenContents01();
                this.addingCheckBox.IsChecked = false;
                this.crudForm.Visibility = Visibility.Collapsed;
                return true;

            }

            catch (Exception ex)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show($"An error occurred: {ex.Message}", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }


        public async Task<bool> ClearScreenContents01()
        {
            this.txtdagnum.Text = string.Empty;
            this.txtkhatnum01.Text = string.Empty;
            this.applicationlist01.Clear();
            this.modaldgvHearingPressentobjec1.ItemsSource = null;
            return await Task.FromResult(true);
        }

        public async Task<bool> ClearScreenContents02()
        {
            this.autoUserSearch01.Text = string.Empty;
            this.autoUserSearch02.Text = string.Empty;
            this.txtPsname.Clear();
            this.idname_01.Clear();
            this.idname_02.Clear();
            this.idname_03.Clear();
            this.idname_04.Clear();
            this.idname_05.Clear();
            this.sunanitxt_01.Clear();
            this.sunanitxt_02.Clear();
            this.sunanitxt_03.Clear();
            this.sunanitxt_04.Clear();
            this.sunanitxt_05.Clear();

            this.rowIdTextBlock_01.Text = string.Empty;
            this.rowIdTextBlock_02.Text = string.Empty;
            this.rowIdTextBlock_03.Text = string.Empty;
            this.rowIdTextBlock_04.Text = string.Empty;
            this.rowIdTextBlock_05.Text = string.Empty;
            this.cmbSidetype.SelectedItem = null;
            this.txtNid.Clear();
            this.gridOwnerInfo.Visibility = Visibility.Collapsed;
            return await Task.FromResult(true);
        }



        private void sunanitxt_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Ensure the sender is a TextBox
            TextBox textBox = sender as TextBox;
            if (textBox == null) return;


            // Find the parent Expander
            Expander expander = FindParent<Expander>(textBox);

            if (expander != null)
            {

                if (!string.IsNullOrWhiteSpace(textBox.Text))
                {

                    expander.Foreground = new SolidColorBrush(Colors.Green);

                }
                else
                {

                    expander.Foreground = new SolidColorBrush(Colors.Red);
                }
            }
        }

        private T FindFirstChild<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;

            T foundChild = null;
            int childrenCount = VisualTreeHelper.GetChildrenCount(parent);

            for (int i = 0; i < childrenCount; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is T childType)
                {
                    foundChild = childType;
                    break;
                }

                foundChild = FindFirstChild<T>(child);
                if (foundChild != null) break;
            }

            return foundChild;
        }
        private T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parentObject = VisualTreeHelper.GetParent(child);

            // Traverse the tree until we find the correct type or reach the root
            while (parentObject != null && !(parentObject is T))
            {
                parentObject = VisualTreeHelper.GetParent(parentObject);
            }

            return parentObject as T;
        }

        private void AdeshCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            // Get the CheckBox that triggered the event
            var checkBox = sender as CheckBox;

            if (checkBox != null)
            {
                // Ensure only one CheckBox is checked at a time
                if (checkBox == MulotobiCheckBox)
                {
                    NispotiCheckBox.IsChecked = false;
                }
                else if (checkBox == NispotiCheckBox)
                {
                    MulotobiCheckBox.IsChecked = false;
                }

                // Update the TextBlock text based on the checked CheckBox content
                adesh_03_CheckBox_value.Text = checkBox.Content.ToString() + " করা হইল";
            }
        }

        private void AdeshCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {

            // Clear the TextBlock text when no CheckBox is selected
            if (!MulotobiCheckBox.IsChecked.GetValueOrDefault() && !NispotiCheckBox.IsChecked.GetValueOrDefault())
            {
                adesh_03_CheckBox_value.Text = "";
            }
        }

        private void adeshDate_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            string DateValue = this.adeshDate07.Text;
            this.adesh1Date.Uid = DateValue;
            this.adesh1Date.Text = CustomFunctions.DateToBangla(DateValue).Replace("-", "/");// CustomFunctions.DateToBangla();


            // Check if the DateTimePicker value is null
            if (adeshDate7.Value == null && adeshDate07.Value == null)
            {
                // Set Expander header color to red
                Expndr07.Foreground = new SolidColorBrush(Colors.Red);
            }
            else
            {
                // Set Expander header color to green
                Expndr07.Foreground = new SolidColorBrush(Colors.Green);
                adesh1Date.Foreground = new SolidColorBrush(Colors.Green);
            }



        }
        private void dtpHearDate1_ValueChanged1(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            string DateValue2 = this.noticeDate8.Text;
            this.adesh2Date.Uid = DateValue2;
            this.adesh2Date.Text = CustomFunctions.DateToBangla(DateValue2).Replace("-", "/");// CustomFunctions.DateToBangla();

            if (noticeDate8.Value == null)
            {
                nothivukto1.Visibility = Visibility.Collapsed;
                nothivukto0.Visibility = Visibility.Collapsed;
            }
            else
            {
                nothivukto1.Visibility = Visibility.Visible;
                nothivukto0.Visibility = Visibility.Visible;
            }
        }

        private void IsChecked(object sender, RoutedEventArgs e)
        {
            if (MulotobiCheckBox.IsChecked == true || NispotiCheckBox.IsChecked == true)
            {
                // Set Expander header color to green
                Expndr09.Foreground = new SolidColorBrush(Colors.Green);
            }
            else
            {
                // Set Expander header color to red
                Expndr09.Foreground = new SolidColorBrush(Colors.Red);
            }
        }

        private void raayStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Check if the selected item is not null

        }


        private void nothivukto_1_Unchecked(object sender, RoutedEventArgs e)
        {
            if (nothivukto0.IsChecked == false)
            {
                sunanitxt_08.Visibility = Visibility.Collapsed;
                sunanitxt_08.Clear();
            }
            Nothivuktochacked();
        }

        private void nothivukto_1_CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (nothivukto0.IsChecked == true)
            {
                nothivukto0.IsChecked = false;
            }
            sunanitxt_08.Visibility = Visibility.Visible;
            sunanitxt_08.Text = "হইয়াছে । ";
            sunanitxt_08.Foreground = new SolidColorBrush(Colors.ForestGreen);

            Expndr06.Visibility = Visibility.Visible;
            Expndr01.Visibility = Visibility.Visible;
            Expndr02.Visibility = Visibility.Visible;
            Expndr03.Visibility = Visibility.Visible;
            Expndr04.Visibility = Visibility.Visible;
            multobiadeshChk.Visibility = Visibility.Visible;
        }

        private void nothivukto_0_Unchecked(object sender, RoutedEventArgs e)
        {
            if (nothivukto1.IsChecked == false)
            {
                sunanitxt_08.Visibility = Visibility.Collapsed;
                sunanitxt_08.Clear();
            }
        }

        public void Nothivuktochacked()
        {
            Expndr06.Visibility = Visibility.Collapsed;
            Expndr01.Visibility = Visibility.Collapsed;
            Expndr02.Visibility = Visibility.Collapsed;
            Expndr03.Visibility = Visibility.Collapsed;
            Expndr04.Visibility = Visibility.Collapsed;
            multobiadeshChk.Visibility = Visibility.Collapsed;
        }
        private void nothivukto_0_CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (nothivukto1.IsChecked == true)
            {
                nothivukto1.IsChecked = false;
            }
            sunanitxt_08.Visibility = Visibility.Visible;
            sunanitxt_08.Text = "হয়নি । ";
            sunanitxt_08.Foreground = new SolidColorBrush(Colors.OrangeRed);
            Nothivuktochacked();
        }

        private void multobiDate_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            string multobiDateValue = this.multobiDate.Text;
            this.multobiDatetxt.Uid = multobiDateValue;
            this.multobiDatetxt.Text = CustomFunctions.DateToBangla(multobiDateValue).Replace("-", "/");// CustomFunctions.DateToBangla();
        }

        private void adeshDate7_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (adeshDate7.Value != null)
            {
                adeshDate07.IsEnabled = true;
                adesh1Date.Foreground = Brushes.Maroon;
            }
            else
            {
                adeshDate07.IsEnabled = false;
                adesh1Date.Foreground = Brushes.LightGray;
            }

            string DateValue01 = this.adeshDate7.Text;
            this.adesh01Date.Uid = DateValue01;
            this.adesh01Date.Text = CustomFunctions.DateToBangla(DateValue01).Replace("-", "/");// CustomFunctions.DateToBangla();
        }

        private void adeshDate3_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            string DateValue3 = this.adeshDate3.Text;
            this.adesh3Date.Uid = DateValue3;
            this.adesh3Date.Text = CustomFunctions.DateToBangla(DateValue3).Replace("-", "/");// CustomFunctions.DateToBangla();


            if (!string.IsNullOrEmpty(DateValue3))
            {
                string currentDate = adesh3Date.Text;
                sunanitxt_05.Text = $"উক্ত শুনানি মুলতবি করা হইল , পরবর্তি শুনানির দিন {currentDate} ইং তারিখে ধার্য করা হইল  ";
            }
            else
            {
                sunanitxt_05.Clear();
            }

        }

        private void multobichkBox_Checked(object sender, RoutedEventArgs e)
        {
            if (adeshchkBox.IsChecked == true)
            {
                adeshchkBox.IsChecked = false;
            }
            Expndr10.Visibility = Visibility.Visible;
        }

        private void multobichkBox_Unchecked(object sender, RoutedEventArgs e)
        {
            Expndr10.Visibility = Visibility.Collapsed;
            sunanitxt_10.Clear();
            sunanitxt_05.Clear();
            multobiDate.Value = null;
            raaystatus.SelectedIndex = 0;
            checkBox_10.IsChecked = false;
            idname_10.Text = string.Empty;
            rowIdTextBlock_10.Text = string.Empty;
            mobileToPcPanel_10.Visibility = Visibility.Collapsed;
        }

        private void adeshchkBox_Checked(object sender, RoutedEventArgs e)
        {
            if (multobichkBox.IsChecked == true)
            {
                multobichkBox.IsChecked = false;
            }
            Expndr05.Visibility = Visibility.Visible;
        }

        private void adeshchkBox_Unchecked(object sender, RoutedEventArgs e)
        {
            Expndr05.Visibility = Visibility.Collapsed;
            sunanitxt_05.Clear();
            casestatus.SelectedIndex = 0;
            tamilcheckBox.IsChecked = false;
            checkBox_05.IsChecked = false;
            checkBox_10.IsChecked = false;
            mobileToPcPanel_05.Visibility = Visibility.Collapsed;
            idname_05.Text = string.Empty;
            rowIdTextBlock_05.Text = string.Empty;

        }

        private void mamlagridmodal_close_Click(object sender, RoutedEventArgs e)
        {
            mamlaChangemodalgrid.Visibility = Visibility.Collapsed;
        }

        private void btnOwnerNav1Add_Click(object sender, RoutedEventArgs e)
        {
            gridOwnerInfomodal.Visibility = Visibility.Visible;
            mamlaChangemodalgrid.IsEnabled = false;

            foreach (var item in ListApply01Applicant)
            {
                txtkhtnum.Clear();
                this.txtkhtnum.Text = item.khtnum;

            }
        }

        private void btnCloseOwner1_Click(object sender, RoutedEventArgs e)
        {
            mamlaChangemodalgrid.IsEnabled = true;
            gridOwnerInfomodal.Visibility = Visibility.Collapsed;
        }

        private async void mamlaChangeBtn_Click(object sender, RoutedEventArgs e)
        {
            mamlaChangemodalgrid.Visibility = Visibility.Visible;

            await GetIndividualApplication();
        }




        public async Task<bool> GetIndividualApplication()
        {

            var selectedItem = this.dgvHearing01.SelectedItem as lsc_notice;


            string lsappid = selectedItem.lscapplid;

            string AppComCode1 = lsappid.Substring(3, 4);

            string unitcod1 = lsappid.Substring(7, 9);
            string CaseType1 = lsappid.Substring(0, 3);

            var pap1 = this.uimLsc1.SetParamLscIndivCaseApplicationInfo(CompCode: AppComCode1, unitcod1a: unitcod1, lscapplid1a: lsappid, pubusrid1a: "");
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return await Task.FromResult(false);
            }

            this.ApplicationList00 = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply00>(JsonDs1a, "Table");
            if (this.ApplicationList00.Count == 0)
                return await Task.FromResult(false);

            this.ListApply01Applicant = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs1a, "Table1");
            this.ListApply01Opponent = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs1a, "Table2");
            this.dgvApplicant.ItemsSource = this.ListApply01Applicant;
            this.dgvOpponent.ItemsSource = this.ListApply01Opponent;

            var item1 = this.ApplicationList00[0];
            this.txtDesiredLandArea.Text = item1.desirarea.Trim();
            this.txtSurveyLandArea.Text = item1.survarea.Trim();
            this.txtClaimedLandArea.Text = item1.claimarea.Trim();

            int idx1 = 0;
            foreach (ComboBoxItem item in this.cmbOwnerSource.Items)
            {
                if (item.Uid == item1.ownrsurc)
                    break;
                idx1++;
            }
            this.cmbOwnerSource.SelectedIndex = idx1;
            this.txtLandOwnershipDesc.Text = item1.ownrdref.Trim();
            this.txtCauoseOfCase.Text = item1.causeref.Trim();



            return await Task.FromResult(true);
        }

        private void SelectAllnoticeCheckBox_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = (sender as CheckBox).IsChecked ?? false;

            foreach (var item in dgvHearing01.Items)
            {
                if (item is lsc_notice notice)
                {
                    notice.IsSelected = isChecked;
                }
            }

            // Refresh the DataGrid to reflect changes
            dgvHearing01.Items.Refresh();
        }


        private async void MamlaPdfBtn_Click(object sender, RoutedEventArgs e)
        {
            await ObjectionReport();
        }

        public async Task ObjectionReport() //(Rayhan 08-jan-2025)
        {
            List<CustomReportClasses.ReportGeneralInfo> list3 = new List<CustomReportClasses.ReportGeneralInfo>();
            CustomReportClasses.ReportGeneralInfo test = new CustomReportClasses.ReportGeneralInfo();

            string lscapplid1 = lscaplid01.Text; //hidden feild
            string AppComCode1 = lscapplid1.Substring(3, 4);
            string unitcod1 = lscapplid1.Substring(7, 9);
            string CaseType1 = lscapplid1.Substring(0, 3);
            var pap1 = this.uimLsc1.SetParamLscIndivCaseApplicationInfo(CompCode: AppComCode1, unitcod1a: unitcod1, lscapplid1a: lscapplid1, pubusrid1a: "");
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            this.aplicationlist = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply00>(JsonDs1a, "Table");
            if (this.aplicationlist.Count == 0)
                return;

            this.ListApply01Applicant = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs1a, "Table1");
            this.ListApply01Opponent = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs1a, "Table2");

            List<Object> list2 = new List<Object>();
            list2.Add(aplicationlist);
            list2.Add(ListApply01Applicant);
            list2.Add(ListApply01Opponent);
            list3.Add(test);
            this.ucApplication101.chkApplicationList_Click(null, null);
            await this.ucAppForm1.GetIndividualApplicationInfo();
            string selectedText = autoMouzaSearch.SelectedText?.ToString();
            string mouza = selectedText?.Substring(selectedText.IndexOf('-') + 2);
            string dist = this.autoDistSearch.SelectedText?.ToString();
            string thana = this.autoThanaSearch.SelectedText?.ToString();
            string jlno = selectedText?.Substring(0, 3);
            string sheetNo = aplicationlist[0].shetnum;
            //string dagNo = autoDagSearch.SelectedValue?.ToString();
            list3[0].RptParVal1 = mouza.ToString().Trim();
            list3[0].RptParVal2 = thana.Split('-')[1].ToString().Trim();
            list3[0].RptParVal3 = dist.Split('-')[1].ToString().Trim();
            list3[0].RptParVal4 = jlno;
            list3[0].RptParVal5 = this.aplicationlist[0].grnum;
            list3[0].RptParVal6 = lscapplid1.Substring(17, 4) + "-" + lscapplid1.Substring(21);
            list3[0].RptParVal7 = sheetNo;
            list3[0].RptParVal8 = aplicationlist[0].pltnum;
            list3[0].RptParVal9 = this.ListApply01Opponent.FirstOrDefault()?.khtnum;

            LocalReport rpt1 = null;
            if (this.cmbCaseType.Uid == "আপত্তি")
            {
                rpt1 = await CaseReportSetup.GetLocalReport("CaseInfo.RptObjection1", list2, null, list3);
            }
            else if (this.cmbCaseType.Uid == "আপিল")
            {
                rpt1 = await CaseReportSetup.GetLocalReport("CaseInfo.RptApilForm", list2, null, list3);
            }

            if (rpt1 != null)
            {
                await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: "WindowTitle1", RptDisplayMode: "PrintLayout");
            }
        }

        private async void khatInfoBtn_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = this.dgvHearing01.SelectedItem as lsc_notice;

            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string khatnum1 = selectedItem.khtnum;

            await kthinf.ViewPrintKhatian01(rsnum1, unitcod1, khatnum1);
        }

        private void SelectAllPresentCheckBox_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = (sender as CheckBox).IsChecked ?? false;

            foreach (var item in dgvHearingPressentobjec1.Items)
            {
                if (item is hearingattendance01 notice)
                {
                    notice.IsSelected = isChecked;
                }
            }
            dgvHearingPressentobjec1.Items.Refresh();
        }

        private void txtPsname_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {

            // Regular expression to allow only Bangla characters
            Regex banglaRegex = new Regex(@"^[\u0980-\u09FF]+$");

            // Check if the input matches Bangla characters only
            if (!banglaRegex.IsMatch(e.Text))
            {
                e.Handled = true; // Reject the input
                Xceed.Wpf.Toolkit.MessageBox.Show("শুধুমাত্র বাংলা অক্ষর লিখুন।", "সতর্কতা", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void txtNid_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex numberRegex = new Regex(@"^[\d০-৯]+$");

            // Check if the input matches the allowed characters
            if (!numberRegex.IsMatch(e.Text))
            {
                e.Handled = true; // Reject the input
                Xceed.Wpf.Toolkit.MessageBox.Show("মোবাইল নাম্বার  শুধুমাত্র বাংলা বা ইংরেজি সংখ্যা লিখুন।", "সতর্কতা", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
