using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs14RptCaseLib.CaseInfo;
using Dlrs31Wpfc00;
using Dlrs31Wpfc00.UserControls;
using Microsoft.Reporting.WinForms;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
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

namespace Dlrs36Wpc05Case3031.Application
{
    /// <summary>
    /// Interaction logic for ucApplication101.xaml
    /// </summary>
    public partial class ucApplication101 : UserControl
    {
        private bool FrmInitialized = false;
        private int EntryEditStep1 = 0;     // 0 - আপত্তি মামলা,   1 - আপিল মামলা

        private string StatusInfo1 = "Application"; // "Hearing" ;          

        private List<CustomViewClasses.AreaListViewItem> CaseAppDivisionAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> CaseAppDistrictAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> CaseAppThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();

        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();
        private List<CustomViewClasses.AreaListViewItem> SurveyThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> MouzaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.MapSheetInfoList> SheetInfoList1 = new List<CustomViewClasses.MapSheetInfoList>();
        private List<CustomViewClasses.PloatInfo> DagInfoList1 = new List<CustomViewClasses.PloatInfo>();

        private List<CustomReportClasses.UserWiseCasepermInfo> UserWiseCasepermInfo = new List<CustomReportClasses.UserWiseCasepermInfo>();

        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();
        private static uimLisGeneral uimGen1 = new uimLisGeneral();
        private CustomViewClasses.PloatInfo _lastSelectedPlotInfo;

        private List<CustomReportClasses.ReportCaseApplication> Application00List = new List<CustomReportClasses.ReportCaseApplication>();

        private List<CustomReportClasses.ReportCaseApplication> selectedapplicationlist = new List<CustomReportClasses.ReportCaseApplication>();

        private uimLscCase3031 uimLsc1 = new uimLscCase3031();


        public List<CustomClasses.lsc_apply01> ListApply01Applicant = new List<CustomClasses.lsc_apply01>();
        public List<CustomClasses.lsc_apply01> ListApply01Opponent = new List<CustomClasses.lsc_apply01>();
        public List<CustomClasses.lsc_apply00> aplicationlist = new List<CustomClasses.lsc_apply00>();


        private string usrid1 = CustomBaseInfo.SignedInUserList[0].rescode;
        public ucApplication101()
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;
            InitializeComponent();

        }

        public ucApplication101(int Step1 = 0, string Status1 = "Notice1")
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;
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
                this.FrmInitialized = true;
                this.cmbCaseType.SelectedIndex = this.EntryEditStep1;
                this.cmbKhatStatus.SelectedIndex = this.EntryEditStep1 + 3;
                this.ucAppForm1.txtbCaseType.Text = this.cmbCaseType.Uid;

            }
        }




        private void cmbCaseType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.cmbCaseType.Foreground = ((ComboBoxItem)this.cmbCaseType.SelectedItem).Foreground;
            this.cmbCaseType.Uid = ((ComboBoxItem)this.cmbCaseType.SelectedItem).Uid;


        }
        private async Task<bool> BindZonesList()
        {           
            this.cmbZoneToFind.Items.Clear();
            if (CustomBaseInfo.AllZoneInfList.Count>1)
                this.cmbZoneToFind.Items.Add(new ComboBoxItem { Content = "জোন নির্বাচন করুন", Tag = "XXXX", Uid = "XXXXXXXXXXXX" });

            foreach (var item in CustomBaseInfo.AllZoneInfList)
                this.cmbZoneToFind.Items.Add(new ComboBoxItem { Content = item.comsnam, Tag = item.comcod, Uid = item.zonedbname });

            this.cmbZoneToFind.SelectedIndex = 0;
            this.cmbZoneToFind.IsEnabled = (this.cmbZoneToFind.Items.Count > 1);
           
            return await Task.FromResult(true);
        }

        private async Task<bool> Objects_On_Init()
        {
            this.gridApplicationList.Visibility = Visibility.Collapsed;
            this.stkpTabControl1.Visibility = Visibility.Collapsed;
            this.dtpDateFrom.Value = DateTime.Today.AddDays(-15);
            this.dtpDateTo.Value = DateTime.Today;
            this.PrepareReportItems(this.StatusInfo1);

            return await Task.FromResult(true);
        }
        private void PrepareReportItems(string StatusInfo1a = "Application")
        {
            this.cmbRptName.Items.Clear();
            this.cmbRptName.Items.Add(new ComboBoxItem() { Content = "আপত্তি/আপিল মামলা ফরম", Tag = "APPLYFORM01", Uid = "APPLYFORM01", Foreground = Brushes.Blue });
            // this.cmbRptName.Items.Add(new ComboBoxItem() { Content = "জেনারেল রেজিস্টার", Tag = "GRREPORT01", Uid = "GRREPORT01", Foreground = Brushes.Maroon });
            // this.cmbRptName.Items.Add(new ComboBoxItem() { Content = "কোর্ট ফি রেজিস্টার", Tag = "COURTFEE01", Uid = "COURTFEE01", Foreground = Brushes.Blue });


            //// this.cmbRptName.Items.Add(new ComboBoxItem() { Content = "আপত্তি মামলা নোটিশ", Tag = "NOTICE01", Uid = "NOTICE01", Foreground = Brushes.Blue });
            // this.cmbRptName.Items.Add(new ComboBoxItem() { Content = "মৌজাওয়ারী", Tag = "MOUJAWAR", Uid = "MOUJAWAR", Foreground = Brushes.Blue });
            this.cmbRptName.SelectedIndex = 0;
        }

        private async void cmbZoneToFind_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.cmbRSNum.ItemsSource = null;
            this.SurveyList1.Clear();
            await GetSurveyInformation();
            await GetCaseAppDivisionDistrictThanaList();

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

        private void CmbKhatStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.cmbKhatStatus.Foreground = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Foreground;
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


        private void ClearDpSideControls()
        {
            if (ucAppForm1 != null)
            {
                ucAppForm1.ClearControls();
            }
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
                    this.autoDagSearch.Text = string.Empty;
                    this.autoDagSearch.SelectedValue = null;
                    ClearDpSideControls();


                    break;
                case "Thana":
                    auc1 = this.autoThanaSearch;
                    auc1.ItemsSource = this.CaseAppThanaAreaList;
                    this.autoSheetSearch.Text = string.Empty;
                    this.autoSheetSearch.SelectedValue = null;
                    this.autoDagSearch.Text = string.Empty;
                    this.autoDagSearch.SelectedValue = null;
                    ClearDpSideControls();
                    break;
                case "Mouza":
                    auc1 = this.autoMouzaSearch;
                    auc1.ItemsSource = this.MouzaAreaList;
                    this.autoSheetSearch.Text = string.Empty;
                    this.autoSheetSearch.SelectedValue = null;
                    this.autoDagSearch.Text = string.Empty;
                    this.autoDagSearch.SelectedValue = null;
                    ClearDpSideControls();
                    break;
                case "SHEET":
                    auc1 = this.autoSheetSearch;
                    auc1.ItemsSource = this.SheetInfoList1;
                    this.autoDagSearch.Text = string.Empty;
                    this.autoDagSearch.SelectedValue = null;
                    ClearDpSideControls();
                    break;
                case "DAGNO":
                    auc1 = this.autoDagSearch;
                    auc1.ItemsSource = this.DagInfoList1;
                    ClearDpSideControls();
                    break;
                default:
                    return; // Exit if unknown Uid
            }

            auc1.SelectedValue = menuItem.Tag.ToString().Trim();
            auc1.ToolTip = menuItem.Header.ToString().Trim();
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





        //Mouza Start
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
            string ZoneDbName = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Uid.ToString();
            if (ZoneId == "XXXX")
                return;

            var pap1 = this.uimLinf1.SetParamForSurveyThanaInfoList(ZoneId, rsnum1); // (CustomBaseInfo.AppComCode, rsnum1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            this.SurveyThanaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");
        }

        private async void BtnNewNext_Click(object sender, RoutedEventArgs e)
        {

            string rsnum = cmbRSNum.SelectedValue?.ToString();
            string comcod = autoMouzaSearch.SelectedValue?.ToString();
            string unitcod = autoMouzaSearch.SelectedValue?.ToString();
            string CurDag = autoDagSearch.SelectedValue?.ToString();
            string shetnum1 = autoSheetSearch.SelectedValue?.ToString();
            //string casetype = "";

            await this.ucAppForm1.RetrieveKhatianInfoList(rsnum, comcod, unitcod, CurDag);
            this.chkApplicationList.IsChecked = false;
            this.chkApplicationList_Click(null, null);
            await this.ucAppForm1.RetrieveKhatianInfoList01(rsnum, comcod, unitcod, CurDag);

            if (CurDag != null)
            {
                ucAppForm1.applicationFormPart.Visibility = Visibility.Visible;
                this.alertInfo.Visibility = Visibility.Collapsed;
            }
            else { this.alertInfo.Visibility = Visibility.Visible; }


            if (this.btnNewNext.Content.ToString() == "পরবর্তী মৌজা নির্বাচন")
            {
                ucAppForm1.applicationFormPart.Visibility = Visibility.Collapsed;
                this.btnNewNext.Content = "মৌজাটি নির্বাচিত হোক";
                this.stkpSelectMouza.IsEnabled = true;
                this.stkpTabControl1.Visibility = Visibility.Collapsed;
                this.ucAppForm1.spltblk.Text = string.Empty;
                this.ucAppForm1.txtexistApplication01.IsChecked = false;
                this.ucAppForm1.txtnewApplication01.IsChecked = false;
                return;
            }
            if (this.autoMouzaSearch.SelectedValue == null)
                return;
            this.ucAppForm1.AppComCode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            this.ucAppForm1.RsNum1 = this.cmbRSNum.SelectedValue.ToString();
            this.ucAppForm1.RsName1 = this.cmbRSNum.Text.Trim();
            this.ucAppForm1.UnitCode1 = this.autoMouzaSearch.SelectedValue.ToString();
            this.ucAppForm1.applicationFormPart.IsEnabled = true;
            this.btnNewNext.Content = "পরবর্তী মৌজা নির্বাচন";
            this.stkpSelectMouza.IsEnabled = false;
            this.tabCtrl1.SelectedIndex = 0;
            //this.ucAppForm1.txtbCaseType.Text = this.cmbCaseType.Uid;
            await this.ucAppForm1.ClearScreenContents();
            this.ucAppForm1.dtpApplyDate1_ValueChanged(this.ucAppForm1.dtpApplyDate1, null);
            this.ucAppForm1.gridOwnerInfo.Visibility = Visibility.Collapsed;
            this.stkpTabControl1.Visibility = Visibility.Visible;


        }

        private async Task<bool> VerifyDate(string unitcode, string casetype, string todayDateTime)
        {
            try
            {
                CustomClasses.DlrsApiAccParms pap1 = uimLsc1.setverifydate(
                    CustomBaseInfo.AppComCode, unitcode, casetype, todayDateTime
                );

                string ds1 = await WpfProcessClass.GetDlrsAppJsonData(pap1: pap1);

                if (string.IsNullOrEmpty(ds1))
                {
                    return false;
                }

                var response = JsonConvert.DeserializeObject<dynamic>(ds1);

                if (response != null && response.Table != null)
                {
                    if (DateTime.TryParse(todayDateTime, out DateTime today))
                    {
                        foreach (var row in response.Table)
                        {
                            DateTime startDate = DateTime.Parse(row.STARTDATE.ToString());
                            DateTime endDate = DateTime.Parse(row.ENDDATE.ToString());

                            DateTime? extendDate = null;
                            if (row.EXTENDDATE != null && row.EXTENDDATE.ToString() != "N/A")
                            {
                                if (DateTime.TryParse(row.EXTENDDATE.ToString(), out DateTime parsedExtendDate))
                                {
                                    extendDate = parsedExtendDate;
                                }
                            }

                            if ((today >= startDate && today <= endDate) ||
                                (extendDate.HasValue && today >= startDate && today <= extendDate.Value))
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in VerifyDate: {ex.Message}");
            }

            return false;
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

        public async void chkApplicationList_Click(object sender, RoutedEventArgs e)
        {
            this.gridApplicationList.Visibility = Visibility.Collapsed;

            if (this.chkApplicationList.IsChecked == true)
            {
                await this.GetApplicationList();
                this.gridApplicationList.Visibility = Visibility.Visible;
            }
        }
        private async void btnShowApplyList_Click(object sender, RoutedEventArgs e)
        {
            await this.GetApplicationList();
        }

        private async Task<bool> GetApplicationList()
        {
            this.dgvApplicationList.ItemsSource = null;
            this.Application00List.Clear();
            string AppComCode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string CaseType1 = ((ComboBoxItem)this.cmbCaseType.SelectedItem).Tag.ToString();
            string ApplyStatus1 = ((ComboBoxItem)this.cmbApplyStatus.SelectedItem).Tag.ToString();
            string shet = this.autoSheetSearch.SelectedValue?.ToString() ?? "";
            string DateFrom1 = Convert.ToDateTime(this.dtpDateFrom.Value).ToString("dd-MMM-yyyy");// "01-Jun-2024"
            string DateTo1 = Convert.ToDateTime(this.dtpDateTo.Value).ToString("dd-MMM-yyyy");// "30-Jun-2024";
            string dagnum = this.autoDagSearch.SelectedValue?.ToString() ?? "";


            var pap1 = this.uimLsc1.SetParamLscCaseApplicationList(CompCode: AppComCode1, unitcod1a: unitcod1, CaseType1a: CaseType1,
                    DateFrom1a: DateFrom1, DateTo1a: DateTo1, Status1a: ApplyStatus1, shetnum01: shet, _dag: dagnum);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                return await Task.FromResult(false);
            }
            this.Application00List = CustomFunctions.JsonStringToList<CustomReportClasses.ReportCaseApplication>(JsonDs1a, "Table");

            string ApplNum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtCaseApplicationNum1s.Text.Trim());
            if (ApplNum1.Length > 0)
                this.Application00List = this.Application00List.FindAll(x => x.lscapplid.Contains(ApplNum1)).ToList();

            string ApplName1 = CustomFunctions.UnicodeNumEng2Ban(this.txtCaseApplicantName1.Text.Trim());
            if (ApplName1.Length > 0)
                this.Application00List = this.Application00List.FindAll(x => x.spltnum.Contains(ApplName1)).ToList();

            string APPDAGNUM1 = CustomFunctions.UnicodeNumBan2Eng(this.txtDAG01.Text.Trim());
            if (APPDAGNUM1.Length > 0)
                this.Application00List = this.Application00List.FindAll(x => x.pltnum.Contains(APPDAGNUM1)).ToList();

            string Appskhtnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtskhat0.Text.Trim());
            if (Appskhtnum1.Length > 0)
                this.Application00List = this.Application00List.FindAll(x => x.khtnum.Contains(Appskhtnum1)).ToList();

            string Appskhtnum = CustomFunctions.UnicodeNumEng2Ban(this.txtskhat1.Text.Trim());
            if (Appskhtnum.Length > 0)
                this.Application00List = this.Application00List.FindAll(x => x.skhtnum.Contains(Appskhtnum)).ToList();

            this.dgvApplicationList.ItemsSource = this.Application00List;
            return await Task.FromResult(true);
        }



        private void dgvApplicationList_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvApplicationList.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvApplicationList.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }

        private async void dgvApplicationList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ucAppForm1.applicationFormPart.Visibility = Visibility.Visible;
            this.alertInfo.Visibility = Visibility.Collapsed;
            if (this.dgvApplicationList.SelectedItem == null)
                return;

            var item1 = (CustomReportClasses.ReportCaseApplication)this.dgvApplicationList.SelectedItem;
            this.ucAppForm1.dtpApplyDate1.Value = item1.applydat;
            this.ucAppForm1.txtApplicationNum.Uid = item1.lscapplid;
            this.ucAppForm1.Uid = item1.lscapplid;
            this.ucAppForm1.Tag = item1.applydat.ToString("dd-MMM-yyyy");
            this.tiAppForm1.ToolTip = this.cmbCaseType.Text + " নং - " + CustomFunctions.UnicodeNumEng2Ban(item1.lscapplid.Substring(17, 4) + "-" + item1.lscapplid.Substring(21))
                                    + ", তারিখ: " + CustomFunctions.DateToBangla(item1.applydat.ToString("dd-MMM-yyyy")).Replace("-", "/")
                                    + (item1.refnum.Trim().Length > 0 ? ", সুত্র নং: " + CustomFunctions.UnicodeNumEng2Ban(item1.refnum.Trim()) : "")
                                    + (item1.grnum.Trim().Length > 0 ? ", জি আর নং: " + CustomFunctions.UnicodeNumEng2Ban(item1.grnum.Trim()) : "")
                                    + (item1.crnum.Trim().Length > 0 ? ", সি আর নং: " + CustomFunctions.UnicodeNumEng2Ban(item1.crnum.Trim()) : "")
                                    + (item1.crnote.Trim().Length > 0 ? ", বিবরণ: " + CustomFunctions.UnicodeNumEng2Ban(item1.crnote.Trim()) : "");


            this.ucAppForm1.txtApplicationNum.Text = CustomFunctions.UnicodeNumEng2Ban(item1.lscapplid.Substring(17, 4) + "-" + item1.lscapplid.Substring(21));

            this.chkApplicationList.IsChecked = false;
            this.chkApplicationList_Click(null, null);
            await this.ucAppForm1.GetIndividualApplicationInfo();
        }

        private void dgvApplicationList_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.dgvApplicationList_MouseDoubleClick(sender, null);
        }
        private void cmbRptName_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.cmbRptName.Items.Count > 0)
                this.cmbRptName.Foreground = ((ComboBoxItem)this.cmbRptName.SelectedItem).Foreground;
        }


        private async Task<bool> Getreport01()
        {

            List<CustomReportClasses.ReportGeneralInfo> list3 = new List<CustomReportClasses.ReportGeneralInfo>();
            CustomReportClasses.ReportGeneralInfo test = new CustomReportClasses.ReportGeneralInfo();

            string lscapplid1 = ucAppForm1.txtApplicationNum.Uid;
            if (lscapplid1.Substring(lscapplid1.Length - 5) == "00000")
                return false;

            string AppComCode1 = lscapplid1.Substring(3, 4);
            string unitcod1 = lscapplid1.Substring(7, 9);
            string CaseType1 = lscapplid1.Substring(0, 3);
            var pap1 = this.uimLsc1.SetParamLscIndivCaseApplicationInfo(CompCode: AppComCode1, unitcod1a: unitcod1, lscapplid1a: lscapplid1, pubusrid1a: "");
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            this.aplicationlist = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply00>(JsonDs1a, "Table");
            this.ListApply01Applicant = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs1a, "Table1");
            this.ListApply01Opponent = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs1a, "Table2");

            List<Object> list2 = new List<Object>();
            list2.Add(aplicationlist);
            list2.Add(ListApply01Applicant);
            list2.Add(ListApply01Opponent);
            list3.Add(test);

            var uimLsc = new uimLscCase3031();
            var pap2 = uimLsc.CaseMouzaParmDate(CompCode: AppComCode1, unitcod1a: unitcod1, casetype: "আপত্তি মামলা");
            string JsonDs12a = await WpfProcessClass.GetDlrsAppJsonData(pap2);
            var casemoujaperm = CustomFunctions.JsonStringToList<CustomClasses.Mouzacaseparm>(JsonDs12a, "Table").Where(x => x.unitcod == unitcod1).ToList();



            string selectedText = autoMouzaSearch.SelectedText?.ToString();
            string mouza = selectedText?.Substring(selectedText.IndexOf('-') + 2);
            string dist = this.autoDistSearch.SelectedText?.ToString();
            string thana = this.autoThanaSearch.SelectedText?.ToString();
            string jlno = selectedText?.Substring(0, 3);
            string skhtnum = aplicationlist[0].skhtnum;

            list3[0].RptParVal1 = mouza.ToString().Trim();
            list3[0].RptParVal2 = thana.Split('-')[1].ToString().Trim();
            list3[0].RptParVal3 = dist.Split('-')[1].ToString().Trim();
            list3[0].RptParVal4 = jlno;
            list3[0].RptParVal5 = this.aplicationlist[0].grnum;
            list3[0].RptParVal6 = lscapplid1.Substring(17, 4) + "-" + lscapplid1.Substring(21);
            list3[0].RptParVal7 = aplicationlist.FirstOrDefault()?.shetnum;
            list3[0].RptParVal8 = aplicationlist.FirstOrDefault()?.pltnum;
            list3[0].RptParVal9 = this.ListApply01Opponent.FirstOrDefault()?.khtnum;
            list3[0].RptParVal10 = skhtnum;
            list3[0].RptParVal13 = casemoujaperm[0].SEALDESC;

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

            return await Task.FromResult(true);
        }


        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            string rptName1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Tag.ToString();
            string rptUid1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Uid.ToString();

            if (rptName1 == "APPLYFORM01")
            {
                if (this.chkApplicationList.IsChecked == false)
                {
                    await Getreport01();
                }

                else
                {
                    if (this.dgvApplicationList.SelectedItem == null)
                        return;
                    List<CustomReportClasses.ReportGeneralInfo> list3 = new List<CustomReportClasses.ReportGeneralInfo>();
                    CustomReportClasses.ReportGeneralInfo test = new CustomReportClasses.ReportGeneralInfo();
                    var selectedItem = dgvApplicationList.SelectedItems[0] as CustomReportClasses.ReportCaseApplication;
                    String lsc = selectedItem.lscapplid;
                    if (this.dgvApplicationList.SelectedItem == null)
                        return;
                    var item1 = (CustomReportClasses.ReportCaseApplication)this.dgvApplicationList.SelectedItem;


                    string lscapplid1 = item1.lscapplid;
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
                    var uimLsc = new uimLscCase3031();
                    var pap2 = uimLsc.CaseMouzaParmDate(CompCode: AppComCode1, unitcod1a: unitcod1, casetype: "আপত্তি মামলা");
                    string JsonDs12a = await WpfProcessClass.GetDlrsAppJsonData(pap2);
                    var casemoujaperm = CustomFunctions.JsonStringToList<CustomClasses.Mouzacaseparm>(JsonDs12a, "Table").Where(x => x.unitcod == unitcod1).ToList();
                    List<Object> list2 = new List<Object>();
                    list2.Add(aplicationlist);
                    list2.Add(ListApply01Applicant);
                    list2.Add(ListApply01Opponent);


                    //this.ucAppForm1.dtpApplyDate1.Value = item1.applydat;
                    //this.ucAppForm1.txtApplicationNum.Uid = item1.lscapplid;
                    //this.ucAppForm1.Uid = item1.lscapplid;
                    //this.ucAppForm1.Tag = item1.applydat.ToString("dd-MMM-yyyy");
                    list3.Add(test);
                    //this.chkApplicationList_Click(null, null);
                    //await this.ucAppForm1.GetIndividualApplicationInfo();
                    string selectedText = autoMouzaSearch.SelectedText?.ToString();
                    string mouza = selectedText?.Substring(selectedText.IndexOf('-') + 2);
                    string dist = this.autoDistSearch.SelectedText?.ToString();
                    string thana = this.autoThanaSearch.SelectedText?.ToString();
                    string jlno = selectedText?.Substring(0, 3);
                    string skhtnum = item1.skhtnum;


                    //set all param value in report
                    list3[0].RptParVal1 = mouza.ToString().Trim();
                    list3[0].RptParVal2 = thana.Split('-')[1].ToString().Trim();
                    list3[0].RptParVal3 = dist.Split('-')[1].ToString().Trim();
                    list3[0].RptParVal4 = jlno;
                    list3[0].RptParVal5 = this.aplicationlist[0].grnum;
                    list3[0].RptParVal6 = lsc.Substring(17, 4) + "-" + lsc.Substring(21);
                    list3[0].RptParVal7 = item1.shetnum;
                    list3[0].RptParVal8 = item1.pltnum;
                    list3[0].RptParVal9 = this.ListApply01Opponent.FirstOrDefault()?.khtnum;
                    list3[0].RptParVal10 = skhtnum;
                    list3[0].RptParVal13 = casemoujaperm[0].SEALDESC; ;


                    LocalReport rpt1 = null;
                    if (this.cmbCaseType.Uid == "আপত্তি")
                    {
                        rpt1 = await CaseReportSetup.GetLocalReport("CaseInfo.RptObjection1", list2, null, list3);
                        //rpt1 = await CaseReportSetup.GetLocalReport("CaseInfo.RptApil", list2, null, list3);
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


            }

        }


        public static string QRCodeImageToString(string qrtext)
        {
            QRCoder.QRCodeGenerator qrGenerator = new QRCoder.QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(qrtext, QRCoder.QRCodeGenerator.ECCLevel.H);
            var qrCode = new QRCoder.Base64QRCode(qrData);
            var Output1 = qrCode.GetGraphic(8);
            return Output1;
        }

        private async void AutoMouzaSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (this.autoMouzaSearch.SelectedValue == null)
                return;
            await this.RetriveMapInfoList();
        }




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
                     this.SheetInfoList1.Where((x, match) => (x.rsnum == tag1 && x.shetdesc.Trim().Contains(Pattern.Trim()))).Take(100));
            return await Task.FromResult(list1);
        }
        private async Task<bool> RetriveMapInfoList()
        {
            try
            {
                this.SheetInfoList1.Clear();
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                var pap1 = this.uimLinf1.SetParamForMapInfoList(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);
                this.SheetInfoList1 = CustomFunctions.JsonStringToList<CustomViewClasses.MapSheetInfoList>(JsonDs1a, "Table1");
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
                this.autoDagSearch.Text = "";
                this.autoSheetSearch.ContextMenu.Items.Clear();
                if (this.autoMouzaSearch.SelectedValue == null)
                    return;

                if (this.SheetInfoList1.Count == 0)
                {
                    await this.RetriveMapInfoList();

                }
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();

                List<CustomViewClasses.MapSheetInfoList> list1 = this.SheetInfoList1.FindAll(x => x.unitcod == unitcod1 && x.rsnum == rsnum1).OrderBy(y => y.shetnum).ToList();
                foreach (CustomViewClasses.MapSheetInfoList sht1 in list1)
                {
                    bool isEnabled1 = true;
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




        private async void AutoDagSearch_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
        {
            if (this.autoSheetSearch.SelectedValue == null)
                return;

            string tag1 = this.autoSheetSearch.SelectedValue.ToString().Trim();
            if (string.IsNullOrEmpty(args.Pattern))
            {
                return;
            }
            else
            {
                args.DataSource = await this.GetPlotInfoList(args.Pattern, tag1);
            }

            ((AutoComplete)sender).ToolTip = null;
        }
        private async Task<ObservableCollection<CustomViewClasses.PloatInfo>> GetPlotInfoList(string Pattern, string tag1)
        {
            Pattern = CustomFunctions.UnicodeNumEng2Ban(Pattern);
            var list1 = new ObservableCollection<CustomViewClasses.PloatInfo>(
                this.DagInfoList1.Where((x, match) => (x.shetnum == tag1)).Take(100));
            return await Task.FromResult(list1);
        }
        private async Task<bool> RetrivePlotInfoList()
        {
            try
            {
                this.DagInfoList1.Clear();
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();
                var pap1 = this.uimLinf1.SetParamForPlotDataSheet(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _shetnum1: shetnum1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);
                this.DagInfoList1 = CustomFunctions.JsonStringToList<CustomViewClasses.PloatInfo>(JsonDs1a, "Table");

            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-7: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
        }
        private async void AutoDagSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                this.autoDagSearch.ContextMenu.Items.Clear();

                if (this.autoSheetSearch.SelectedValue == null)
                    return;

                if (this.DagInfoList1.Count == 0)
                {
                    await this.RetrivePlotInfoList();
                }

                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();

                List<CustomViewClasses.PloatInfo> list1 = this.DagInfoList1
                    .Where(x => x.unitcod == unitcod1 && x.rsnum == rsnum1 && x.shetnum == shetnum1)
                    .OrderBy(y => y.pltnum)
                    .ToList();

                this.autoDagSearch.ContextMenu.BeginInit();

                foreach (CustomViewClasses.PloatInfo plt1 in list1)
                {
                    string plotnum = plt1.pltnum;
                    MenuItem mnui1 = new MenuItem()
                    {
                        Header = $"দাগ নম্বর - {CustomFunctions.UnicodeNumEng2Ban(plotnum)}",
                        Tag = plotnum,
                        Uid = "DAGNO",
                        CommandParameter = $"{rsnum1}|{shetnum1}|{plt1.unitcod}|{plotnum}",
                        IsEnabled = true,
                        FontWeight = FontWeights.Bold
                    };
                    mnui1.Click += autoSearch_ContextMenu_MouseClick;
                    this.autoDagSearch.ContextMenu.Items.Add(mnui1);
                }

                this.autoDagSearch.ContextMenu.EndInit();
                this.AutoAreaSearch_MouseDoubleClick(sender, null);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-21: " + exp.Message, CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }





        private void AutoDagSearch_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedPlotInfo = (CustomViewClasses.PloatInfo)this.autoDagSearch.SelectedItem;

            if (selectedPlotInfo != null)
            {
                string sensitivePlotNumber = selectedPlotInfo.pltnum;
                this.autoDagSearch.Text = selectedPlotInfo.DisplayPlotNumber;
                this.autoDagSearch.ToolTip = selectedPlotInfo.DisplayPlotNumber;
            }
        }
        private void AutoDagSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (_lastSelectedPlotInfo != null)
            {
                this.autoDagSearch.SelectedItem = _lastSelectedPlotInfo;
                this.autoDagSearch.Text = $"দাগ নম্বর - {CustomFunctions.UnicodeNumEng2Ban(_lastSelectedPlotInfo.pltnum)}";
                this.autoDagSearch.ToolTip = _lastSelectedPlotInfo.pltnum.Trim();
            }
        }
        private void AutoDagSearch_MouseLeave(object sender, MouseEventArgs e)
        {
            var selectedItem = this.autoDagSearch.SelectedItem;
            if (selectedItem != null)
            {
                this.autoDagSearch.Text = $"দাগ নম্বর - {CustomFunctions.UnicodeNumEng2Ban(((CustomViewClasses.PloatInfo)selectedItem).pltnum)}";
            }
        }

        public bool AreAllChecked
        {
            get => Application00List.All(a => a.IsSelected);
            set
            {
                foreach (var item in Application00List)
                    item.IsSelected = value;
            }
        }

        private void HeaderCheckBox_Checked(object sender, RoutedEventArgs e)
        {

            AreAllChecked = true;


        }

        private void HeaderCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            AreAllChecked = false;
        }



        private void HeaderCheckBox_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = (sender as CheckBox).IsChecked ?? false;

            foreach (var item in dgvApplicationList.Items)
            {
                if (item is CustomReportClasses.ReportCaseApplication application)
                {
                    application.IsSelected = isChecked;
                }
            }

            this.dgvApplicationList.Items.Refresh();

        }

        private void CheckBox_Click(object sender, RoutedEventArgs e)
        {
            ((CustomReportClasses.ReportCaseApplication)(this.dgvApplicationList.SelectedItem)).IsSelected = ((CustomReportClasses.ReportCaseApplication)(this.dgvApplicationList.SelectedItem)).IsSelected == true ? false : true;

        }

        private void autoSheetSearch_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void autoDagSearch_GotFocus_1(object sender, RoutedEventArgs e)
        {

        }


    }
}
