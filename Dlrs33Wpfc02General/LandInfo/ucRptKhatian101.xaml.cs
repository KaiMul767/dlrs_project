using Dlrs00EntityLib;
using Dlrs12RptKhatianLib.LandInfo;
using Dlrs06AppUil;
using Dlrs31Wpfc00;
using Dlrs31Wpfc00.UserControls;
using System;
using System.Collections.Generic;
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


using Microsoft.Reporting.WinForms;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Dlrs11RptGenLib;



namespace Dlrs33Wpfc02General.LandInfo
{
    /// <summary>
    /// Interaction logic for ucRptKhatian101.xaml
    /// </summary>
    public partial class ucRptKhatian101 : System.Windows.Controls.UserControl
    {
        private bool FrmInitialized = false;
        private string ZilaThanaMouzaName1 = "";
        LocalReport rpt1Email = null;
        private List<CustomReportClasses.RptKhatianList1> KhatianTransList1 = new List<CustomReportClasses.RptKhatianList1>();
        private List<CustomReportClasses.RptKhatianNIDPhoneList> KhatianNIDPhoneList1 = new List<CustomReportClasses.RptKhatianNIDPhoneList>();
        private List<CustomReportClasses.RptKhatianSMSList> KhatianSMSTransList1 = new List<CustomReportClasses.RptKhatianSMSList>();

        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();

        private List<CustomViewClasses.AreaListViewItem> SurveyThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> MouzaAreaList = new List<CustomViewClasses.AreaListViewItem>();

        private List<CustomViewClasses.KhatOwnerListViewItem> KhatOwnerList1 = new List<CustomViewClasses.KhatOwnerListViewItem>();
        private List<CustomViewClasses.KhatPlotListViewItem> KhatPlotList1 = new List<CustomViewClasses.KhatPlotListViewItem>();

        private List<CustomViewClasses.MapSheetInfoList> MapSheetInfoList1 = new List<CustomViewClasses.MapSheetInfoList>();

        //--------------------
        private List<CustomViewClasses.KhatOwnerListViewItem> BkpKhatOwnerList1 = new List<CustomViewClasses.KhatOwnerListViewItem>();
        private List<CustomViewClasses.KhatPlotListViewItem> BkpKhatPlotList1 = new List<CustomViewClasses.KhatPlotListViewItem>();

        private List<CustomViewClasses.KhatOwnerListViewItem> BkpKhatOwnerList2 = new List<CustomViewClasses.KhatOwnerListViewItem>();
        private List<CustomViewClasses.KhatPlotListViewItem> BkpKhatPlotList2 = new List<CustomViewClasses.KhatPlotListViewItem>();

        private List<CustomViewClasses.KhatOwnerListViewItem> BkpKhatOwnerList3 = new List<CustomViewClasses.KhatOwnerListViewItem>();
        private List<CustomViewClasses.KhatPlotListViewItem> BkpKhatPlotList3 = new List<CustomViewClasses.KhatPlotListViewItem>();

        private List<CustomViewClasses.UserKhatListViewItem> UserKhatList1 = new List<CustomViewClasses.UserKhatListViewItem>();
        private List<CustomReportClasses.RptKhtSearch01b> KhatSearchList1b = new List<CustomReportClasses.RptKhtSearch01b>();
        private List<CustomReportClasses.RptKhtSearch01c> KhatSearchList1c = new List<CustomReportClasses.RptKhtSearch01c>();
        private List<CustomReportClasses.UserLogInfo> UserLogInfo1 = new List<CustomReportClasses.UserLogInfo>();
        //--------------------
        private uimLisGeneral uimGen1 = new uimLisGeneral();
        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();

        private string usrid1 = CustomBaseInfo.SignedInUserList[0].rescode;
        private string usrses1 = CustomBaseInfo.SignedInUserList[0].sessionid;
        private string termid1 = CustomBaseInfo.SignedInUserList[0].terminalid;
        private string sealid1 = CustomBaseInfo.SignedInUserList[0].sealid;
        private string sealdes1 = CustomBaseInfo.SignedInUserList[0].sealdesc;

        public IEnumerable KhatSearchList1a { get; private set; }
        private string rfileName1 = "";
        public ucRptKhatian101()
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
                await this.CleanAllContentsInfo();
                await this.ActivateAuthObjects();
                await this.Objects_On_Init();           
           
            }
        }
        private async Task<bool> ActivateAuthObjects()
        {
            if (CustomBaseInfo.SignedInUserAuthList.Find(x => x.uicode == "WPF_frmReportKhatian101_cmbOutputOption") == null)
                this.cmbOutputOption.IsEnabled = false;

     
            return await Task.FromResult(true);
        }
     

        private async Task<bool> Objects_On_Init()
        {
            this.chkChangeArea.IsChecked = true;
            this.stkpKhatInfo.Visibility = Visibility.Collapsed;
         

            foreach (TabItem item in this.tabControl1.Items)
                item.Visibility = Visibility.Collapsed;

            await this.GetSurveyInformation();
            this.cmbLanType.Items.Clear();
            this.cmbLanType.Items.Add(new ComboBoxItem() { Content = "", Tag = "00" });
            foreach (CustomViewClasses.LandTypeListViewItem item in WpfProcessClass.LandTypeCategoryList)
                this.cmbLanType.Items.Add(new ComboBoxItem() { Content = item.ltdesc, Tag = item.ltcode });
            return await Task.FromResult(true);
        }

        private async Task<bool> GetSurveyInformation()
        {
            var pap1 = uimLinf1.SetParamForSurveyPrimaryInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: "%");
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            var SurveyList1a = CustomFunctions.JsonStringToList<CustomClasses.SurveyInfo>(JsonDs1a, "Table");
            this.SurveyList1.Clear();
            int sl1 = 1;
            foreach (var item in SurveyList1a)
            {
                this.SurveyList1.Add(new CustomReportClasses.RptSurveyInfo01()
                {
                    slnum = CustomFunctions.UnicodeNumEng2Ban(sl1.ToString()) + ".",
                    rsnum = item.rsnum,
                    rsnumb = CustomFunctions.UnicodeNumEng2Ban(item.rsnum),
                    rsname = item.rsname,
                    rsdesc = item.rsdesc,
                    rsstatus = item.rsstatus
                });
                sl1++;
            }
            this.SurveyList1 = this.SurveyList1.OrderByDescending(x => x.rsnum).ToList();
            this.cmbRSNum.ItemsSource = this.SurveyList1;
            this.cmbRSNum.IsEnabled = (this.SurveyList1.Count > 1);
            return await Task.FromResult(true);
        }

        private void autoSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            string uid1 = ((MenuItem)sender).Uid.ToString();
            AutoComplete auc1 = (uid1 == "District" ? this.autoDistSearch : (uid1 == "Thana" ? this.autoThanaSearch : this.autoMouzaSearch));

            auc1.ItemsSource = (uid1 == "District" ? WpfProcessClass.DistrictAreaList : (uid1 == "Thana" ? WpfProcessClass.ThanaAreaList : this.MouzaAreaList));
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
                this.autoSheetSearch.SelectedValue = null;
                string tag1v = this.autoDistSearch.SelectedValue.ToString().Substring(0, 2) + "0000000";
                List<CustomViewClasses.AreaListViewItem> div1 = WpfProcessClass.DivisionAreaList.FindAll(x => x.unitcod == tag1v);
                if (div1.Count > 0)
                {
                    this.lblDiviName.Content = div1[0].unitdesc1;
                    this.lblDiviName.Tag = div1[0].unitcod;
                }
            }
            else if (name1 == "autoMouzaSearch")
            {
                if (this.autoMouzaSearch.SelectedValue == null)
                    return;

                string tag2 = this.autoMouzaSearch.SelectedValue.ToString();
                List<CustomViewClasses.AreaListViewItem> list1 = this.MouzaAreaList.FindAll(x => x.unitcod == tag2);
                //if (list1.Count > 0)
                //{
                //    this.lblThanaCode.Content = CustomFunctions.UnicodeNumEng2Ban(list1[0].unitcod.Substring(6, 3));
                //    this.lblReSaNum.Content = CustomFunctions.UnicodeNumEng2Ban(list1[0].resanum.Trim());
                //}
            }
            else
            {
                await this.ValidateAreaSelection(tag1);
            }
        }

        private async void BtnNewNext_Click(object sender, RoutedEventArgs e)
        {
            //if (this.btnNewNext.Content.ToString() == "অন্য খতিয়ান নির্বাচন করা হোক")
            //{
            //    this.CleanAllContentsInfo();
            //    this.stkpKhatSelect.IsEnabled = true;
            //    this.PanelVisible(this.stkpKhatEntry, false);
            //    this.chkPrevKhatList.IsEnabled = true;
            //    this.stkpKhatList.Visibility = (this.chkPrevKhatList.IsChecked == true ? Visibility.Visible : Visibility.Collapsed);
            //    this.PanelVisible(this.stkpPrint, (this.chkPrevKhatList.IsChecked == true ? true : false));

            //    this.btnNewNext.Content = "এই খতিয়ান নির্বাচন করা হোক";

            //    return;
            //}
            if (!await this.ValidateAreaSelection("ALL"))
                return;

            if (!await this.ShowIndividualKhatianInfo())
                return;

            this.stkpKhatSelect.IsEnabled = false;

            this.stkpKhatSelect1.IsEnabled = false;

            this.ZilaThanaMouzaName1 = this.cmbRSNum.Text.Trim() + ", বিভাগ : " + this.lblDiviName.Content.ToString().Trim() + ", জেলা : " + this.autoDistSearch.Text.Trim()
                                        + ", থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

            // string specialAddEdit = (this.chkSpecialEdit.IsChecked == true ? "প্রকাশনা স্তরে বিশেষ সংশোধন - " : "");
            string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
            string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);
            //if (CustomBaseInfo.AppUserLogLevel > 0)
            //    WpfProcessClass.UpdateUserLogInfo(logref1: specialAddEdit + this.ZilaThanaMouzaName1 + " -এর " + this.cmbKhatStatus.Text.Trim() + " খতিয়ান নম্বর - "
            //        + khatnum1b + " -এর তথ্য সংযোজন/সাবিমট প্রক্রিয়া শুরু করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry
        }
        private void CmbKhatStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.cmbKhatStatus.Foreground = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Foreground;
        }
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9.]+");
            e.Handled = regex.IsMatch(e.Text);
        }
        private void BanNumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^০-৯.]+");
            e.Handled = regex.IsMatch(e.Text);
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

        private async void AutoDistSearch_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
        {
            string tag1 = "00";// this.autoDivSearch.SelectedValue.ToString().Substring(0, 2);
            if (string.IsNullOrEmpty(args.Pattern))
                args.CancelBinding = true;
            else
                args.DataSource = await this.GetAreaNameList(args.Pattern, tag1);// this.GetDistrictName(args.Pattern, tag1);
            this.autoDistSearch.ToolTip = null;
        }

        private async void AutoThanaSearch_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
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

        private async void AutoMouzaSearch_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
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

        private async Task<ObservableCollection<CustomViewClasses.AreaListViewItem>> GetAreaNameList(string Pattern, string tag1)
        {
            Pattern = CustomFunctions.UnicodeNumEng2Ban(Pattern);
            ObservableCollection<CustomViewClasses.AreaListViewItem> lst1 = new ObservableCollection<CustomViewClasses.AreaListViewItem>();
            switch (tag1.Length)
            {
                case 2:
                    var lst1d = await WpfProcessClass.GetPermittedArea(WpfProcessClass.DistrictAreaList);
                    lst1 = new ObservableCollection<CustomViewClasses.AreaListViewItem>(
                       lst1d.Where((x, match) => (x.unitdesc1.Trim().Contains(Pattern.Trim()))).Take(100).OrderBy(y => y.unitnam));

                    lst1 = new ObservableCollection<CustomViewClasses.AreaListViewItem>(lst1.Where(x => this.SurveyThanaAreaList.Any(y => y.unitcod1 == x.unitcod)));
                    break;
                case 4:
                    var lst1t = await WpfProcessClass.GetPermittedArea(WpfProcessClass.ThanaAreaList);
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
                    if (this.autoDistSearch.SelectedValue == null || this.autoThanaSearch.SelectedValue == null
                       || this.autoMouzaSearch.SelectedValue == null || this.txtKhtNum.Text.Trim().Length == 0)
                        return await Task.FromResult(false);
                    break;
                default:
                    break;
            }
            //if (!isValid)
            //{
            //    this.lblThanaCode.Content = "";
            //    this.lblReSaNum.Content = "";
            //    this.txtKhtNum.Text = "";
            //}

            return await Task.FromResult(true);
        }
        private void TxtBanglaOn_LostFocus(object sender, RoutedEventArgs e)
        {
            Xceed.Wpf.Toolkit.WatermarkTextBox txt1 = (Xceed.Wpf.Toolkit.WatermarkTextBox)sender;
            txt1.Tag = CustomFunctions.UnicodeNumBan2Eng(txt1.Text);
            if (txt1.Name == "txtKhatShare")
            {
                txt1.Tag = decimal.Parse("0" + txt1.Tag.ToString()).ToString("###0.000");
            }
            txt1.Text = CustomFunctions.UnicodeNumEng2Ban(txt1.Tag.ToString());
        }
        private async void AutoDistSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.autoDistSearch.ContextMenu.Items.Clear();
            List<CustomViewClasses.AreaListViewItem> list1 = WpfProcessClass.DistrictAreaList.OrderBy(x => x.unitnam).ToList();
            //.FindAll(x => x.unitcod.Substring(0, 2) == div1).OrderBy(y => y.unitcod).ToList();
            list1 = await WpfProcessClass.GetPermittedArea(list1);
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

        private async void AutoThanaSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.autoThanaSearch.ContextMenu.Items.Clear();
            await this.ValidateAreaSelection("DISTRICT");
            if (this.autoDistSearch.SelectedValue == null)
                return;

            this.autoMouzaSearch.SelectedValue = null;
            this.autoSheetSearch.SelectedValue = null;
            string dist1 = this.autoDistSearch.SelectedValue.ToString().Substring(0, 4);
            List<CustomViewClasses.AreaListViewItem> list1 = WpfProcessClass.ThanaAreaList.FindAll(x => x.unitcod.Substring(0, 4) == dist1).OrderBy(y => y.unitnam).ToList();
            list1 = await WpfProcessClass.GetPermittedArea(list1);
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

        private async void AutoMouzaSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.MouzaAreaList.Clear();
            this.autoMouzaSearch.ContextMenu.Items.Clear();
            await this.ValidateAreaSelection("THANA");
            if (this.autoThanaSearch.SelectedValue == null)
                return;

            this.autoSheetSearch.SelectedValue = null;

            string tag1 = this.autoThanaSearch.SelectedValue.ToString();

            //CustomClasses.ProcessAccessParams pap1 = uimGen1.SetParamAreaInfCodeBook(CustomBaseInfo.AppComCode, tag1.Substring(0, 6), "4");
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();

            var pap1 = this.uimLinf1.SetParamForRsMouzaInfoList(CustomBaseInfo.AppComCode, rsnum1, tag1.Substring(0, 6));
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            this.MouzaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");
            this.MouzaAreaList = await WpfProcessClass.GetPermittedArea(this.MouzaAreaList);

            string dist1 = this.autoThanaSearch.SelectedValue.ToString().Substring(0, 6);
            List<CustomViewClasses.AreaListViewItem> list1 = this.MouzaAreaList.FindAll(x => x.unitcod.Substring(0, 6) == dist1).OrderBy(y => y.unitnam).ToList();
            foreach (CustomViewClasses.AreaListViewItem thana1 in list1)
            {
                MenuItem mnui1 = new MenuItem() { Header = thana1.unitdesc1.Trim(), Tag = thana1.unitcod, Uid = "Mouza" };
                mnui1.Click += autoSearch_ContextMenu_MouseClick;
                this.autoMouzaSearch.ContextMenu.Items.Add(mnui1);
            }
            this.AutoAreaSearch_MouseDoubleClick(sender, null);
        }

        private async Task<bool> CleanAllContentsInfo()
        {
            this.cmbLanType.SelectedIndex = 0;
            this.txtOwnerName.Text = "";
            this.txtNationalIDNum.Text = "";
            this.txtBirthRegNum.Text = "";
            this.txtFatherName.Text = "";
            this.txtMotherName.Text = "";
            this.txtSpouseName.Text = "";
            this.txtPhoneNum.Text = "";

            this.KhatOwnerList1.Clear();
            this.KhatPlotList1.Clear();

            this.BkpKhatOwnerList1.Clear();
            this.BkpKhatPlotList1.Clear();

            this.BkpKhatOwnerList2.Clear();
            this.BkpKhatPlotList2.Clear();

            this.BkpKhatOwnerList3.Clear();
            this.BkpKhatPlotList3.Clear();

            return await Task.FromResult(true);
        }



        private async Task<bool> ShowIndividualKhatianInfo()
        {
            if (this.autoMouzaSearch.SelectedValue == null || this.autoSheetSearch.SelectedValue == null)
                return await Task.FromResult(false);

            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
            string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();
            string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
            int StatusStep1 = this.cmbKhatStatus.SelectedIndex;
            if (unitcod1.Length == 0 || khatnum1.Length == 0 || shetnum1.Length == 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                          MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
            string kht1n = CustomFunctions.UnicodeNumEng2Ban(this.txtKhtNum.Text.Trim());
            List<CustomViewClasses.UserKhatListViewItem> khtPermit1 = this.UserKhatList1.FindAll(x => x.rsnum == rsnum1 && x.unitcod == unitcod1 && x.khtnumb.Trim() == kht1n);

            var pap1 = this.uimLinf1.SetParamShowKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _khtver: "CURRENT", _rsnum1: rsnum1, _unitcod1: unitcod1, _khatnum1: khatnum1, _shetnum1: shetnum1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);

            //this.SurveyThanaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");


            if (ds1.Tables[0].Rows.Count == 0)
            {

                return await Task.FromResult(true);
            }

            DataRow dr1 = ds1.Tables[0].Rows[0];

            //string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
            string khtstatus2 = dr1["khtstatus"].ToString().Trim();

            // this.chkPrevKhatList.IsEnabled = false;
            // this.chkSpecialEdit.IsEnabled = false;
            foreach (ComboBoxItem item in this.cmbLanType.Items)
            {
                if (item.Tag.ToString().Trim() == dr1["ltcode"].ToString().Trim())
                {
                    this.cmbLanType.SelectedItem = item;
                    break;
                }
            }

            List<CustomViewClasses.MapSheetInfoList> ShtLst1 = this.MapSheetInfoList1.FindAll(x => x.rsnum == rsnum1 && x.unitcod == unitcod1).ToList();
            this.autoSheetSearch.ItemsSource = ShtLst1;
            this.autoSheetSearch.SelectedValue = dr1["shetnum"].ToString().Trim();

            /*
                comcod, unitcod, khtnum, pltnum, slnum, lutype, lucode, kriuse = iif(lutype = 'KR', lucode, '00'), nkriuse = iif(lutype = 'NK', lucode, '00'), khtshare, tpltarea = kpltarea, kpltarea, rowid, rowtime             
             */
            foreach (DataRow pl in ds1.Tables[1].Rows)
            {
                CustomViewClasses.KhatPlotListViewItem item1 = new CustomViewClasses.KhatPlotListViewItem()
                {
                    rsnum = pl["rsnum"].ToString(),
                    unitcod = pl["unitcod"].ToString(),
                    khtnum = pl["khtnum"].ToString(),
                    slnum = CustomFunctions.UnicodeNumEng2Ban(pl["slnum"].ToString().Trim()),
                    pltnum = CustomFunctions.UnicodeNumEng2Ban(pl["pltnum"].ToString().Trim()),
                    pltver = StatusStep1,
                    kriuse = pl["kriuse"].ToString().Trim(),
                    nkriuse = pl["nkriuse"].ToString().Trim(),
                    lutype = pl["lutype"].ToString().Trim(),
                    lucode = pl["lucode"].ToString().Trim(),
                    luname = pl["luname"].ToString().Trim(),
                    tpltarea = CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.0000}", pl["tpltarea"])),
                    khtshare = CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.000}", pl["khtshare"])),
                    kpltarea = CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.0000}", pl["kpltarea"])),
                    kpltrmrk = pl["kpltrmrk"].ToString().Trim(),
                    skhtnum = pl["skhtnum"].ToString().Trim(),
                    spltnum = pl["spltnum"].ToString().Trim(),
                    cpltnum = pl["cpltnum"].ToString().Trim(),
                    pltnum_color = "DarkBlue",
                    kriuse_color = "DarkBlue",
                    nkriuse_color = "DarkBlue",
                    lutype_color = "DarkBlue",
                    luname_color = "DarkBlue",
                    tpltarea_color = "DarkBlue",
                    khtshare_color = "DarkBlue",
                    kpltarea_color = "DarkBlue",
                    kpltrmrk_color = "DarkBlue",
                    skhtnum_color = "DarkBlue",
                    spltnum_color = "DarkBlue",
                    cpltnum_color = "DarkBlue",

                    pltnum_sthru = "Collapsed",
                    kriuse_sthru = "Collapsed",
                    nkriuse_sthru = "Collapsed",
                    lutype_sthru = "Collapsed",
                    luname_sthru = "Collapsed",
                    tpltarea_sthru = "Collapsed",
                    khtshare_sthru = "Collapsed",
                    kpltarea_sthru = "Collapsed",
                    kpltrmrk_sthru = "Collapsed",
                    skhtnum_sthru = "Collapsed",
                    spltnum_sthru = "Collapsed",
                    cpltnum_sthru = "Collapsed"
                };
                this.KhatPlotList1.Add(item1);
            }

            foreach (DataRow ow in ds1.Tables[2].Rows)
            {
                // comcod, unitcod, khtnum, ownrgrp, ownrnum, ownname, fhname, phone01, email01, addr01, ownrarea, rowid, rowtime 
                //string abc = string.Format("{0:0.0000}", ow["ownrarea"]);
                CustomViewClasses.KhatOwnerListViewItem item1 = new CustomViewClasses.KhatOwnerListViewItem()
                {
                    rsnum = ow["rsnum"].ToString(),
                    unitcod = ow["unitcod"].ToString(),
                    khtnum = ow["khtnum"].ToString(),
                    ownrgrp = CustomFunctions.UnicodeNumEng2Ban(ow["ownrgrp"].ToString()),
                    ownrnum = CustomFunctions.UnicodeNumEng2Ban(ow["ownrnum"].ToString()),
                    ownver = StatusStep1,
                    ownname = ow["ownname"].ToString().Trim(),
                    gender = ow["gender"].ToString().Trim(),
                    nidnum = ow["nidnum"].ToString(),
                    bregnum = ow["bregnum"].ToString().Trim(),
                    fathernam = ow["fathernam"].ToString().Trim(),
                    mothernam = ow["mothernam"].ToString().Trim(),
                    spousenam = ow["spousenam"].ToString().Trim(),
                    phone01 = ow["phone01"].ToString().Trim(),
                    email01 = ow["email01"].ToString().Trim(),
                    address01 = ow["address01"].ToString().Trim(),
                    ownrarea = CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.000}", ow["ownrarea"])),
                    ownname_color = "DarkBlue",
                    gender_color = "DarkBlue",
                    nidnum_color = "DarkBlue",
                    bregnum_color = "DarkBlue",
                    fathernam_color = "DarkBlue",
                    mothernam_color = "DarkBlue",
                    ownrarea_color = "DarkBlue",
                    spousenam_color = "DarkBlue",
                    phone01_color = "DarkBlue",
                    email01_color = "DarkBlue",
                    address01_color = "DarkBlue",
                    ownname_sthru = "Collapsed",
                    gender_sthru = "Collapsed",
                    nidnum_sthru = "Collapsed",
                    bregnum_sthru = "Collapsed",
                    fathernam_sthru = "Collapsed",
                    mothernam_sthru = "Collapsed",
                    spousenam_sthru = "Collapsed",
                    phone01_sthru = "Collapsed",
                    email01_sthru = "Collapsed",
                    address01_sthru = "Collapsed",
                    ownrarea_sthru = "Collapsed"
                };
                this.KhatOwnerList1.Add(item1);
            }
            if (StatusStep1 == 1)   // if তসদিক স্তর then call বুঝারত স্তর from KHTDAT1 column
            {
                await this.CompareOwnersStep1WithStep0();
                await this.ComparePlotsStep1WithStep0();
            }

            this.LblTotalOwnerAreaTitle_MouseDoubleClick(null, null);
            this.LblTotalPlotAreaTitle_MouseDoubleClick(null, null);
            // End of  Special Edit Execution
            // this.stkpReadOnlyKhatian.Visibility = (this.stkpPrimaryUpdatePanel.Visibility == Visibility.Visible || this.stkpSpecialEdit.Visibility == Visibility.Visible ?
            //                                       Visibility.Collapsed : Visibility.Visible);           
            return await Task.FromResult(true);
        }

        private void TxtPlotNum_LostFocus(object sender, RoutedEventArgs e)
        {
            this.TxtBanglaOn_LostFocus(sender, e);
        }

        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.autoMouzaSearch.SelectedValue == null)
                    return;

                this.ZilaThanaMouzaName1 = this.cmbRSNum.Text.Trim() + ", বিভাগ : " + this.lblDiviName.Content.ToString().Trim() + ", জেলা : " + this.autoDistSearch.Text.Trim()
                                            + ", থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);
                string rptName1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Tag.ToString();
                string ViewPrint1 = ((ComboBoxItem)this.cmbOutputOption.SelectedItem).Tag.ToString().Trim();
                string rptUid1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Uid.ToString();
                if (rptName1 == "KHATLIST")
                {
                    this.dgvKhatList.ItemsSource = null;
                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর খতিয়ানের সূচী দৃশ্য/মুদ্রণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry
                    await this.GetKhatianTransactionList();

                    if (this.KhatianTransList1.Count == 0)
                        return;


                    this.dgvKhatList.ItemsSource = this.KhatianTransList1;
                    if (ViewPrint1 != "SS")
                        await this.ViewPrintKhatianList01(rptUid1);

                    this.tabKhatList.Visibility = Visibility.Visible;
                    this.tabControl1.SelectedIndex = 0;
                }
                else if (rptName1 == "KHATSMSLIST")
                {
                    this.tabKhatSMSList.Visibility = Visibility.Visible;
                    this.tabControl1.SelectedIndex = 6;
                    await this.GetKhatianSMSTransactionList();
                    return;
                }
                else if (rptName1 == "ENTPLOTLIST01" || rptName1 == "ENTPLOTLIST01A" || rptName1 == "ENTPLOTLIST01B" || rptName1 == "ENTPLOTLIST01C")
                {
                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর এন্ট্রিকৃত দাগের সূচী দৃশ্য/মুদ্রণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry

                    await this.ViewPrintEntPlotList01(rsnum1, unitcod1, rptName1);
                    return;
                }
                else if (rptName1 == "KHATVERIFY01")
                {
                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর যাচাই প্রতিবেদন-১ দৃশ্য/মুদ্রণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry

                    await this.ViewPrintKhatianVerifyReport01(rsnum1, unitcod1, "WITHOUTVERIFY");
                    return;
                }
                else if (rptName1 == "KHATVERIFY02")
                {
                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর যাচাই প্রতিবেদন-২ দৃশ্য/মুদ্রণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry

                    await this.ViewPrintKhatianVerifyReport01(rsnum1, unitcod1, "WITHVERIFY");
                    return;
                }
                else if (rptName1 == "KHATAUDIT01")
                {

                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর খতিয়ান নম্বর - " + khatnum1b + " -এর লগ অডিট দৃশ্য/মুদ্রণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry

                    await this.KhatianAuditLogReport(khatnum1b);
                    return;
                }
                else if (rptName1 == "MARKED_KHATIAN" && this.KhatianTransList1.Count > 0)
                {
                    //this.BtnPrintMarked_Click(null, null);

                    if (this.dgvKhatList.ItemsSource == null)
                        return;

                    //// The following statement is marked block for preventing khatian save as PDF file -- Hafiz 20-Nov-2023
                    //if (!(this.cmbOutputOption.SelectedIndex == 1 || this.cmbOutputOption.SelectedIndex == 4))
                    this.cmbOutputOption.SelectedIndex = 1;	//	1 - Direct Print, 4 - Save as PDF file

                    List<CustomReportClasses.RptKhatianList1> lst1 = this.KhatianTransList1.FindAll(x => x.mark1 == 1);//.ToList();
                    this.rfileName1 = "";
                    string file1a = "";
                    int TimerCount = 1;
                    bool isMarked1a = (rptName1 == "MARKED_KHATIAN");
                    foreach (CustomReportClasses.RptKhatianList1 item1 in lst1)
                    {
                        string rsnum1a = item1.rsnum.Trim();
                        string unitcod1a = item1.unitcod.Trim();
                        string khatnum1a = item1.khtnum.Trim();
                        string slnum1a = CustomFunctions.UnicodeNumBan2Eng(item1.slnum.Trim().Replace(".", ""));
                        if (this.cmbOutputOption.SelectedIndex == 4)
                            file1a = @"D:\Temps\DLRS_temp\KHAT_PDFs\F" + item1.unitcod + "_" + int.Parse(slnum1a).ToString("00000");

                        await this.ViewPrintKhatian01(rsnum1a, unitcod1a, khatnum1a, "KHATIAN");
                        item1.mark1 = 0;
                        TimerCount++;
                        if (TimerCount > 40)
                        {
                            await WpfProcessClass.GetAppVersionInfo();
                            TimerCount = 1;
                        }
                    }

                    if (lst1.Count > 0 && this.rfileName1.Length > 5 && this.cmbOutputOption.SelectedIndex == 4)
                    {
                        string MergedfileName1 = @"D:\Temps\DLRS_temp\KHAT_PDFs\F" + lst1[0].unitcod + "_ALL_" + DateTime.Now.ToString("yyyyMMdd_hhmmsstt") + ".PDF";

                        // Following Statement for Merged all single khatian PDF into single PDF File -- Hafiz 18-Nov-2023
                        await WpfProcessClass.MergePdfFiles(files1: this.rfileName1, MergedfileName1: MergedfileName1, isDeleteAfterMarged: true);

                        // Following Statement for Open the PDF File -- Hafiz 18-Nov-2023
                        await Rdlc2FilePrint.ViewOpenFile(RenderFormat1: "PDF", FileName1: MergedfileName1);

                        // Following Statement for Open and Direct Print the PDF File -- Hafiz 18-Nov-2023
                        //WpfProcessClass.ExecuteRawFilePrinter(MergedfileName1);
                    }
                    this.dgvKhatList.Items.Refresh();
                    this.cmbOutputOption.SelectedIndex = 0;

                    return;
                }
                else if (unitcod1.Length == 0 || khatnum1.Length == 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                              MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }
                await this.ViewPrintKhatian01(rsnum1, unitcod1, khatnum1, rptName1);
                this.chkChangeArea.IsChecked = false;
                this.stkpKhatInfo.Visibility = Visibility.Visible;
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Rpt-8aF: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }
        private async Task<bool> KhatianAuditLogReport(string khatnum1b)
        {
            if (khatnum1b.Length == 0)
                return await Task.FromResult(false);

            string userid1 = "%";
            string date1 = "01-Jan-2019";
            string date2 = DateTime.Today.AddDays(30).ToString("dd-MMM-yyyy");
            string trmid1 = "%";
            string logref1 = this.ZilaThanaMouzaName1;
            string logref2 = ((ComboBoxItem)this.cmbRptOption.SelectedItem).Tag.ToString();
            string logref3 = (khatnum1b.Length == 0 ? "" : "খতিয়ান নম্বর - " + khatnum1b + " %");
            this.dgvLogInfo.ItemsSource = null;
            var pap1 = this.uimGen1.SetParamUserLogInfo(CustomBaseInfo.AppComCode, _userid1: userid1, _date1: date1, _date2: date2,
                _trmid1: trmid1, _lofref1: logref1, _lofref2: logref2, _lofref3: logref3);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.UserLogInfo1 = CustomFunctions.JsonStringToList<CustomReportClasses.UserLogInfo>(JsonDs1a, "Table");

            string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
            if (pout1 == "SS")
            {
                this.dgvLogInfo.ItemsSource = this.UserLogInfo1;
                this.tabKhatAudit.Visibility = Visibility.Visible;
                this.tabControl1.SelectedIndex = 3;
                return await Task.FromResult(true);
            }
            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo();
            list3[0].RptParVal1 = "জরিপের নাম : " + this.cmbRSNum.Text.Trim().Trim() + ", বিভাগ : " + this.lblDiviName.Content.ToString().Trim() + ", জেলা : " + this.autoDistSearch.Text.Trim()
                    + ", থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim() + ", খতিয়ান নম্বর - " + khatnum1b;

            list3[0].RptParVal2 = this.txtbTotalLand.Text.Trim();
            LocalReport rpt1 = await LandInfoReportSetup.GetLocalReport("LandInfo.RptUserLogInf01", this.UserLogInfo1, null, list3);
            string WindowTitle1 = list3[0].RptParVal1;
            string RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));
            await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode);
            return await Task.FromResult(true);
        }

        private async Task<bool> ViewPrintEntPlotList01(string rsnum1, string unitcod1, string rptName1)
        {
            this.txtbTotalLand.Text = "";
            string shetnum1 = "";
            if (this.autoSheetSearch.SelectedValue != null)
                shetnum1 = this.autoSheetSearch.SelectedValue.ToString();

            if (unitcod1.Length == 0)
                return await Task.FromResult(false);

            var pap1 = this.uimLinf1.SetParamShowEntPlotList(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _shetnum1: shetnum1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            var EntPlotList1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptEntPlotList1>(JsonDs1a, "Table");

            if (rptName1 == "ENTPLOTLIST01C")
                EntPlotList1 = await this.PrepareSabekHalPlotList(EntPlotList1);

            if (rptName1 == "ENTPLOTLIST01B")
            {
                EntPlotList1 = EntPlotList1.FindAll(x => x.khtnum.Trim() == "1" || x.pkhtnum.Trim() == "1" || x.khtnum.Trim() == "1/1").ToList();
                foreach (var item in EntPlotList1)
                {
                    if (item.pkhtnum.Trim().Length > 0 && item.pkhtnum.Trim() != item.khtnum.Trim())
                        item.khtnum = item.pkhtnum.Trim() + " (" + item.khtnum.Trim() + ")";
                }
            }

            string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
            if (pout1 == "SS")
            {
                if (rptName1 == "ENTPLOTLIST01")
                {
                    this.dgvKhatPlotList.ItemsSource = EntPlotList1.ToList();
                    this.tabControl1.SelectedIndex = 1;
                    this.tabKhatPlotList.Visibility = Visibility.Visible;
                }
                else if (rptName1 == "ENTPLOTLIST01A")
                {
                    int sl1 = 1;
                    foreach (var item in EntPlotList1)
                    {
                        item.slnum = sl1.ToString("00") + ".";
                        sl1++;
                    }
                    this.stkpHalSabek.Visibility = Visibility.Visible;
                    this.stkpSabekHal.Visibility = Visibility.Collapsed;
                    this.dgvHalSabek.ItemsSource = EntPlotList1.ToList();
                    this.tabControl1.SelectedIndex = 2;
                    this.tabHalSabek.Visibility = Visibility.Visible;
                }
                else if (rptName1 == "ENTPLOTLIST01B")
                {
                    this.dgvekkhat.ItemsSource = EntPlotList1.ToList();
                    this.tabControl1.SelectedIndex = 2;
                    this.tabHalSabek.Visibility = Visibility.Visible;
                }
                else if (rptName1 == "ENTPLOTLIST01C")
                {
                    this.stkpHalSabek.Visibility = Visibility.Collapsed;
                    this.stkpSabekHal.Visibility = Visibility.Visible;
                    this.dgvSabekHal.ItemsSource = EntPlotList1.ToList();
                    this.tabControl1.SelectedIndex = 2;
                    this.tabHalSabek.Visibility = Visibility.Visible;
                }
                return await Task.FromResult(false);
            }
            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo();
            list3[0].RptParVal1 = "জরিপের নাম : " + this.cmbRSNum.Text.Trim().Trim() + ", বিভাগ : " + this.lblDiviName.Content.ToString().Trim()
                                 + ", জেলা : " + this.autoDistSearch.Text.Trim() + ", থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

            list3[0].RptParVal2 = this.txtbTotalLand.Text.Trim();

            // (rptName1 == "ENTPLOTLIST01" || rptName1 == "ENTPLOTLIST01A" || rptName1 == "ENTPLOTLIST01B" || rptName1 == "ENTPLOTLIST01C");
            string rptFileName1 = "LandInfo.RptEntPlotList01" + (rptName1 == "ENTPLOTLIST01A" ? "a" :
                (rptName1 == "ENTPLOTLIST01B" ? "b" : (rptName1 == "ENTPLOTLIST01C" ? "c" : "")));
            //LocalReport rpt1 = LandInfoReportSetup.GetLocalReport("LandInfo.RptEntPlotList01", EntPlotList1, null, list3);

            LocalReport rpt1 = await LandInfoReportSetup.GetLocalReport(rptFileName1, EntPlotList1, null, list3);
            string WindowTitle1 = list3[0].RptParVal1;
            if (pout1 == "DP")
            {
                RdlcDirectPrint DirectPrint1 = new RdlcDirectPrint();
                await DirectPrint1.PrintReport(rpt1, PrinterName: "");
                await DirectPrint1.PrintReport(rpt1, PrinterName: "PRNCASH");
                DirectPrint1.Dispose();
            }
            else
            {
                string RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));
                await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode);
            }
            return await Task.FromResult(true);
        }
        
        private async Task<List<CustomReportClasses.RptEntPlotList1>> PrepareSabekHalPlotList(List<CustomReportClasses.RptEntPlotList1> lst1)
        {
            var lst2 = new List<CustomReportClasses.RptEntPlotList1>();
            foreach (var item in lst1)
            {
                string spltnum1 = item.spltnum.Trim().Replace(" ", ",").Replace(".", ",");
                spltnum1 = CustomFunctions.UnicodeNumBan2Eng(spltnum1.Trim());
                int pl1 = 0;
                bool pl2 = false;
                if (!spltnum1.Contains(",") || spltnum1.Length == 0)
                {
                    pl1 = 0;
                    pl2 = int.TryParse("0" + spltnum1, out pl1);
                    item.slnum = pl1.ToString("000000");
                    lst2.Add(item);
                }
                else
                {
                    string[] splts1 = spltnum1.Split(',');
                    foreach (var splt1 in splts1)
                    {
                        if (splt1.Trim().Length > 0)
                        {
                            item.spltnum = splt1.Trim();
                            pl1 = 0;
                            pl2 = int.TryParse("0" + splt1, out pl1);
                            item.slnum = pl1.ToString("000000");
                            lst2.Add(item);
                        }
                    }
                }
            }
            lst2 = lst2.OrderBy(x => x.slnum).ToList();
            int sl1 = 1;
            string ospltnum = "XXXXXXXXXX";
            List<spltgrp> lstSplt1 = new List<spltgrp>();
            foreach (var item in lst2)
            {
                var lst1a = lstSplt1.FindAll(x => x.spltnum == item.spltnum).ToList();
                if (lst1a.Count == 0)
                    lstSplt1.Add(new spltgrp() { spltnum = item.spltnum, cnt1 = 1 });
                else
                    lst1a[0].cnt1 = lst1a[0].cnt1 + 1;

                item.slnum = sl1.ToString("00") + ".";
                sl1++;
                ospltnum = item.spltnum;
            }

            var lstc2 = lstSplt1.FindAll(x => x.cnt1 == 1).ToList();
            foreach (var item in lstc2)
            {
                var lstc3 = lst2.FindAll(x => x.spltnum == item.spltnum).ToList();
                if (lstc3.Count > 0)
                    lstc3[0].lucode = "XXXXXX";
            }

            return await Task.FromResult(lst2);
        }
        
        
        private class spltgrp
        {
            public string spltnum { get; set; }
            public int cnt1 { get; set; }
        }
        private async Task<bool> ViewPrintKhatianVerifyReport01(string rsnum1, string unitcod1, string verify1 = "WITHOUTVERIFY")
        {
            string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
            var pap1 = this.uimLinf1.SetParamShowKhatianVerify(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _verify1: verify1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            List<CustomReportClasses.RptKhtVarify01a> list1a = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtVarify01a>(JsonDs1a, "Table");
            List<CustomReportClasses.RptKhtVarify01b> list1b = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtVarify01b>(JsonDs1a, "Table1");
            DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);

            if (pout1 == "SS")
            {
                var item1 = list1a.Count();
                this.dgvKhatVry.ItemsSource = list1a;
                this.lblTotSht.Content = item1;
                var item2 = list1a.Sum(x => (x.khtcount));
                this.dgvKhatVry.ItemsSource = list1a;
                this.lblTotKhat.Content = item2;
                var item3 = list1a.Sum(x => (x.tkpltarea));
                this.dgvKhatVry.ItemsSource = list1a;
                this.lblTotPlot.Content = item3;
                var item4 = list1a.Sum(x => (x.pltcount));
                this.dgvKhatVry.ItemsSource = list1a;
                this.lblTotDag.Content = item4;
                var list1b1 = list1b.FindAll(x => x.group1.Contains("A-TPLT-MISMATCH")).ToList();
                var list1b2 = list1b.FindAll(x => x.group1.Contains("B-KPLT-MISMATCH")).ToList();
                var i = 1;
                foreach (var item1a in list1a)
                {
                    item1a.rsnum = i.ToString() + ".";
                    i++;
                }

                var j = 1;
                foreach (var item2a in list1b1)
                {
                    item2a.rsnum = j.ToString() + ".";
                    j++;
                }
                var k = 1;
                foreach (var item2b in list1b2)
                {
                    item2b.rsnum = k.ToString() + ".";
                    k++;
                }

                this.dgvKhatVry2.ItemsSource = list1b2;
                this.dgvKhatVry3.ItemsSource = list1b1;
                this.tabKhatVry.Visibility = Visibility.Visible;
                this.tabControl1.SelectedIndex = 5;
                return await Task.FromResult(true);
            }
            // Start of Missing Khatian and Plot List added with verification -- Hafiz -- 29-Aug-2019 at 10:43 PM
            // Still under construction ----------
            string MissingKhat1 = "";
            string Shtnum1 = "XXX";
            string MissingPlot1 = "";
            foreach (DataRow drk in ds1.Tables[2].Rows)
            {
                if (drk["shetnum"].ToString() != Shtnum1)
                {
                    Shtnum1 = drk["shetnum"].ToString();
                    MissingKhat1 += (MissingKhat1.Length > 0 ? "\n" : "") + "শীট নং " + Shtnum1 + ":\n";
                }
                MissingKhat1 += drk["khtnum"].ToString() + ", ";
            }
            foreach (DataRow drp in ds1.Tables[3].Rows)
            {
                MissingPlot1 += drp["pltnum"].ToString() + ", ";
            }
            MissingKhat1 = MissingKhat1.Trim();
            MissingPlot1 = MissingPlot1.Trim();
            MissingKhat1 = (MissingKhat1.Length > 0 ? MissingKhat1.Substring(0, MissingKhat1.Length - 2) : MissingKhat1);
            MissingKhat1 = CustomFunctions.UnicodeNumEng2Ban(MissingKhat1);

            MissingPlot1 = (MissingPlot1.Length > 0 ? MissingPlot1.Substring(0, MissingPlot1.Length - 2) : MissingPlot1);
            MissingPlot1 = CustomFunctions.UnicodeNumEng2Ban(MissingPlot1);
            // End of Missing Khatian and Plot List added with verification -- Hafiz -- 29-Aug-2019 at 10:43 PM
            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo();
            list3[0].RptParVal1 = "জরিপের নাম : " + this.cmbRSNum.Text.Trim().Trim() + ", বিভাগ : " + this.lblDiviName.Content.ToString().Trim()
                                 + ", জেলা : " + this.autoDistSearch.Text.Trim() + ", থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

            list3[0].RptParVal2 = this.txtbTotalLand.Text.Trim();
            list3[0].RptParVal3 = MissingKhat1;// "১৩২, ৬১৫, ৮৭৩, ৪৯৮, ২১৬, ১২৩, ১৩২, ৬১৫, ৮৭৩, ৪৯৮, ২১৬, ৩৪৯৮, ২৩৪, ৬৭৮, ৮৭৩, ৪৯৮, ২১৬, ৩৪৯৮, ২৩৪, ৬৭৮, ১২৩, ১৩২, ৬১৫, ৮৭৩, ৪৯৮, ২১৬, ৩৪৯৮, ২৩৪, ৬৭৮, ১২৩";
            list3[0].RptParVal4 = MissingPlot1;// "১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩";
            LocalReport rpt1 = await LandInfoReportSetup.GetLocalReport("LandInfo.RptKhatVerify01", list1a, list1b, list3);
            string WindowTitle1 = list3[0].RptParVal1;

            if (pout1 == "DP")
            {
                RdlcDirectPrint DirectPrint1 = new RdlcDirectPrint();
                await DirectPrint1.PrintReport(rpt1, PrinterName: "");
                await DirectPrint1.PrintReport(rpt1, PrinterName: "PRNCASH");
                DirectPrint1.Dispose();
            }
            else
            {
                string RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));
                await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode);
            }
            return await Task.FromResult(true);
        }


        private async Task<bool> ViewPrintKhatianList01(string orderby1 = "khtnum")
        {
            //this.KhatianTransList1
            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo();
            list3[0].RptParVal1 = "জরিপের নাম : " + this.cmbRSNum.Text.Trim().Trim() + ", বিভাগ : " + this.lblDiviName.Content.ToString().Trim()
                                 + ", জেলা : " + this.autoDistSearch.Text.Trim() + ", থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

            list3[0].RptParVal2 = this.txtbTotalLand.Text.Trim();
            var lista = this.KhatianTransList1.CopyList();
            if (orderby1 == "EKHTNUM")
            {
                foreach (var item in lista)
                {
                    int number1 = 0;
                    bool success = Int32.TryParse(item.ekhtnum, out number1);
                    item.mark1 = number1;
                }
                lista = lista.OrderBy(x => x.mark1).ToList();
                int slnum1 = 1;
                foreach (var item in lista)
                {
                    item.slnum = CustomFunctions.UnicodeNumEng2Ban(slnum1.ToString()) + ".";
                    slnum1++;
                }
                list3[0].RptCompName = list3[0].RptCompName + " (প্রাথমিক নং অনুযায়ী)";
            }

            LocalReport rpt1 = await LandInfoReportSetup.GetLocalReport("LandInfo.RptKhatList01", lista, null, list3);
            string WindowTitle1 = list3[0].RptParVal1;

            string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();

            if (pout1 == "DP")
            {
                RdlcDirectPrint DirectPrint1 = new RdlcDirectPrint();
                await DirectPrint1.PrintReport(rpt1, PrinterName: "");
                await DirectPrint1.PrintReport(rpt1, PrinterName: "PRNCASH");
                DirectPrint1.Dispose();
            }
            else
            {
                string RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));
                object value = await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode);
            }
            return await Task.FromResult(true);
        }

        private async Task<bool> ViewPrintKhatian01(string rsnum1 = "XXXXXX", string unitcod1 = "XXXXXXXXX", string khatnum1 = "",
            string rptName1 = "", string Email1 = "", string FilNname1 = "", bool isMarked1 = false)
        {
            //if (rptName1.Length == 0)
            //    return;
            string QrCodeStr1 = "Unknown";
            try
            {
                string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);
                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + (rptName1 == "DRAFTKHATIAN" ? "খসড়া" : "পূর্ণাঙ্গ") + " খতিয়ান নম্বর - " + khatnum1b + " দৃশ্য/মুদ্রণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry
                string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
                if (pout1.Contains("PDF"))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("সার্ভিসটি বর্তমান বন্ধ আছে, ধন্যবাদ", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                    return await Task.FromResult(false);
                }

                string RptDisplayMode = "PrintLayout";
                if (pout1 != "SS")
                    RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));

                LocalReport rpt1 = null;
                string WindowTitle1 = "";
                CustomClasses.DlrsApiAccParms pap1 = null;
                DataSet ds1 = null;
                string JsonDs1a = "";
                switch (rptName1)
                {
                    case "KHATIAN":
                        string ViewPrint1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
                        //if (Email1.Length > 0)
                        //    ViewPrint1 = "PDF";

                        if (ViewPrint1 == "SS")
                        {
                            string shetnum1a = "VIEWONLY";// this.autoSheetSearch.SelectedValue.ToString();
                            pap1 = this.uimLinf1.SetParamShowKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _khtver: "CURRENT", _rsnum1: rsnum1, _unitcod1: unitcod1,
                                _khatnum1: khatnum1, _shetnum1: shetnum1a);
                            JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                            if (JsonDs1a == null)
                                return await Task.FromResult(false);
                            ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
                            DataRow dr1 = ds1.Tables[0].Rows[0];
                            var list2p = new List<CustomViewClasses.KhatPlotListViewItem>();
                            var list3p = new List<CustomViewClasses.KhatOwnerListViewItem>();
                            foreach (DataRow pl in ds1.Tables[1].Rows)
                            {
                                CustomViewClasses.KhatPlotListViewItem item1p = new CustomViewClasses.KhatPlotListViewItem(
                                    _rsnum: pl["rsnum"].ToString(),
                                    _unitcod: pl["unitcod"].ToString(),
                                    _khtnum: pl["khtnum"].ToString(),
                                    _slnum: CustomFunctions.UnicodeNumEng2Ban(pl["slnum"].ToString().Trim()),
                                    _pltnum: CustomFunctions.UnicodeNumEng2Ban(pl["pltnum"].ToString().Trim()),
                                    _pltver: 0,
                                    _kriuse: pl["kriuse"].ToString().Trim(),
                                    _nkriuse: pl["nkriuse"].ToString().Trim(),
                                    _lutype: pl["lutype"].ToString().Trim(),
                                    _lucode: pl["lucode"].ToString().Trim(),
                                    _luname: pl["luname"].ToString().Trim(),
                                    _tpltarea: CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.0000}", pl["tpltarea"])),
                                    _khtshare: CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.000}", pl["khtshare"])),
                                    _kpltarea: CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.0000}", pl["kpltarea"])),
                                    _kpltrmrk: pl["kpltrmrk"].ToString().Trim(),
                                    _skhtnum: pl["skhtnum"].ToString().Trim(),
                                    _spltnum: pl["spltnum"].ToString().Trim(),
                                    _cpltnum: pl["cpltnum"].ToString().Trim(),
                                    _common_color: "DarkBlue",
                                    _common_sthru: "Collapsed"
                                );
                                list2p.Add(item1p);
                            }

                            foreach (DataRow ow in ds1.Tables[2].Rows)
                            {
                                //string abc = string.Format("{0:0.0000}", ow["ownrarea"]);
                                CustomViewClasses.KhatOwnerListViewItem item1o = new CustomViewClasses.KhatOwnerListViewItem(
                                    _rsnum: ow["rsnum"].ToString(),
                                    _unitcod: ow["unitcod"].ToString(),
                                    _khtnum: ow["khtnum"].ToString(),
                                    _ownrgrp: CustomFunctions.UnicodeNumEng2Ban(ow["ownrgrp"].ToString()),
                                    _ownrnum: CustomFunctions.UnicodeNumEng2Ban(ow["ownrnum"].ToString()),
                                    _ownver: 0,
                                    _ownname: ow["ownname"].ToString().Trim(),
                                    _gender: ow["gender"].ToString().Trim(),
                                    _nidnum: ow["nidnum"].ToString(),
                                    _bregnum: ow["bregnum"].ToString().Trim(),
                                    _fathernam: ow["fathernam"].ToString().Trim(),
                                    _mothernam: ow["mothernam"].ToString().Trim(),
                                    _spousenam: ow["spousenam"].ToString().Trim(),
                                    _phone01: ow["phone01"].ToString().Trim(),
                                    _email01: ow["email01"].ToString().Trim(),
                                    _address01: ow["address01"].ToString().Trim(),
                                    _ownrarea: CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.000}", ow["ownrarea"])),
                                    _khtstatus: "",
                                    _common_color: "DarkBlue",
                                    _common_sthru: "Collapsed"

                                );

                                list3p.Add(item1o);
                            }

                            this.txtKhatRmrk.Text = dr1["kremark"].ToString().Trim();
                            this.lblTotalPrimaryOwnerArea.Content = double.Parse(ds1.Tables[2].Compute("Sum(ownrarea)", "").ToString()).ToString("#,##0.000");
                            this.lblTotPrimTPlArea.Content = double.Parse(ds1.Tables[1].Compute("Sum(kpltarea)", "").ToString()).ToString("#,##0.0000");
                            this.dgvPrimaryOwner.ItemsSource = list3p;
                            this.dgvPrimaryPlot.ItemsSource = list2p;
                            this.tabFullKhat.Visibility = Visibility.Visible;
                            this.tabControl1.SelectedIndex = 4;
                            //return;
                        }
                        if (ViewPrint1 != "SS")
                        {
                            pap1 = this.uimLinf1.SetParamPrintKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _khatnum1: khatnum1, _printtype1: "STANDARD");
                            JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                            if (JsonDs1a == null)
                                return await Task.FromResult(false);


                            List<CustomReportClasses.RptKhatian1a> list1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatian1a>(JsonDs1a, "Table");
                            List<CustomReportClasses.RptKhatian1b> list2 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatian1b>(JsonDs1a, "Table1");
                            list1 = await WpfProcessClass.ResetKhatRemark(list1);
                            if (list1 == null)
                                return await Task.FromResult(false);

                            List<CustomReportClasses.UserSealInfo> ulist1 = CustomFunctions.JsonStringToList<CustomReportClasses.UserSealInfo>(JsonDs1a, "Table2");
                            List<CustomReportClasses.UserSealInfo> ulist2 = CustomFunctions.JsonStringToList<CustomReportClasses.UserSealInfo>(JsonDs1a, "Table3");
                            List<CustomReportClasses.UserSealInfo> ulist3 = CustomFunctions.JsonStringToList<CustomReportClasses.UserSealInfo>(JsonDs1a, "Table4");
                            List<CustomReportClasses.UserSealInfo> ulist4 = CustomFunctions.JsonStringToList<CustomReportClasses.UserSealInfo>(JsonDs1a, "Table5");
                            List<CustomReportClasses.UserSealInfo> ulist5 = CustomFunctions.JsonStringToList<CustomReportClasses.UserSealInfo>(JsonDs1a, "Table6");
                            List<CustomReportClasses.UserSealInfo> ulist6 = CustomFunctions.JsonStringToList<CustomReportClasses.UserSealInfo>(JsonDs1a, "Table7");


                            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo();
                            string ltBrac1 = (list2[0].pkhtnum.Trim().Length > 0 ? " (" : "");
                            string rtBrac1 = (list2[0].pkhtnum.Trim().Length > 0 ? ")" : "");

                            list3[0].RptParVal1 = "খতিয়ান নং - " + list2[0].pkhtnum.Trim() + ltBrac1 + CustomFunctions.UnicodeNumEng2Ban(khatnum1) + rtBrac1;

                            if (list2[0].khtstatus.Contains("বুঝারত স্তর") || list2[0].khtstatus.Contains("তসদিক স্তর"))
                                list3[0].RptParVal2 = list2[0].khtstatus + " -এর " + (list2[0].khtstatus.Contains("বুঝারত স্তর") ? "এন্ট্রি" : "যাচাই") + " চলমান";
                            else if (list2[0].khtstatus.Contains("খসড়া প্রকাশনা স্তর"))
                                list3[0].RptParVal2 = "খসড়া প্রকাশনা স্তর -এর কার্যক্রম চলমান";
                            // বুঝারত স্তর -এর এন্ট্রি চলমান
                            else if (list2[0].khtstatus.Contains("খসড়া প্রকাশনা সম্পাদিত"))
                                list3[0].RptParVal2 = "খসড়া প্রকাশনা সম্পাদিত";
                            else if (list2[0].khtstatus.Contains("আপত্তি স্তর"))
                                list3[0].RptParVal2 = "আপত্তি স্তর -এর কার্যক্রম চলমান";
                            else if (list2[0].khtstatus.Contains("আপিল স্তর"))
                                list3[0].RptParVal2 = "আপিল স্তর -এর কার্যক্রম চলমান";
                            else if (list2[0].khtstatus.Contains("চূড়ান্ত যাঁচ স্তর"))
                                list3[0].RptParVal2 = "চূড়ান্ত যাঁচ স্তর -এর কার্যক্রম চলমান";
                            else if (list2[0].khtstatus.Contains("চূড়ান্ত প্রকাশনা স্তর"))
                                list3[0].RptParVal2 = "চূড়ান্ত প্রকাশনা স্তর -এর কার্যক্রম চলমান";
                            else if (list2[0].khtstatus.Contains("চূড়ান্ত প্রকাশনা সম্পাদিত"))
                                list3[0].RptParVal2 = "চূড়ান্ত প্রকাশনা সম্পাদিত";


                            //string QrCodeStr1 = list2[0].rsname + ", " + list3[0].RptParVal1 + ", জেলা: " + list2[0].distdes.Trim() 
                            //                    + ", উপজেলা/থানা: " + list2[0].thanades.Trim() + ", মৌজা: " + list2[0].mouzades.Trim() + ", জে. এল: " + list2[0].jlnum.Trim()
                            //                    + ", মোট জমি: " + list2[0].tkpltarea1.Trim() + (list2[0].tkpltarea1.Trim().Length > 0 ? " একর " : "") + list2[0].tkpltarea2.Trim() + " অযুতাংশ";

                            QrCodeStr1 = list2[0].rsname + ", " + list3[0].RptParVal1 + ", জে. এল: " + list2[0].jlnum.Trim() + ", " + list2[0].mouzades.Trim() + " মৌজা, "
                                                + list2[0].thanades.Trim() + ", " + list2[0].distdes.Trim()
                                                + ", মোট জমি: " + list2[0].tkpltarea1.Trim() + (list2[0].tkpltarea1.Trim().Length > 0 ? " একর " : "")
                                                + list2[0].tkpltarea2.Trim() + " অযুতাংশ";

                            if (list3[0].RptParVal2 == "চূড়ান্ত প্রকাশনা সম্পাদিত")
                            {
                                list3[0].RptCompName = "বি:দ্র: চূড়ান্ত নং - " + list2[0].pkhtnum.Trim() + ltBrac1 + CustomFunctions.UnicodeNumEng2Ban(khatnum1) + rtBrac1;
                                list3[0].RptCompName = list3[0].RptCompName + ", প্রাথমিক নং - " + list2[0].ekhtnum;
                                if (list3[0].RptParVal1.Contains("("))
                                    list3[0].RptParVal1 = list3[0].RptParVal1.Substring(0, list3[0].RptParVal1.IndexOf("("));

                                QrCodeStr1 = list2[0].rsname + ", " + list3[0].RptParVal1 + ", জে. এল: " + list2[0].jlnum.Trim() + ", " + list2[0].mouzades.Trim() + " মৌজা, "
                                             + list2[0].thanades.Trim() + ", " + list2[0].distdes.Trim()
                                             + ", মোট জমি: " + list2[0].tkpltarea1.Trim() + (list2[0].tkpltarea1.Trim().Length > 0 ? " একর " : "")
                                             + list2[0].tkpltarea2.Trim() + " অযুতাংশ";
                            }

                            if (ulist1.Count > 0) // (ds1.Tables[2].Rows.Count > 0)
                            {
                                //list3[0].RptParVal3 = ulist1[0].usrname.Trim();// ds1.Tables[2].Rows[0]["usrname"].ToString().Trim();
                                list3[0].RptParVal3 = ulist1[0].sealdesc.Trim();// ds1.Tables[2].Rows[0]["sealdesc"].ToString().Trim();
                                list3[0].RptParVal3 = list3[0].RptParVal3 + (list3[0].RptParVal3.Length < 40 ? "\n" : ", ") +
                                    "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ulist1[0].rowtime).ToString("dd/MM/yyyy HH:mm"));

                            }
                            list2[0].resanum = WpfProcessClass.QRCodeImageToString(QrCodeStr1);
                            //if (ds1.Tables[2].Rows.Count == 0 && ds1.Tables[4].Rows.Count > 0)
                            //{
                            //    list3[0].RptParVal3 = ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                            //    list3[0].RptParVal3 = list3[0].RptParVal3 + (list3[0].RptParVal3.Length < 40 ? "\n" : ", ") +
                            //            "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[4].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));

                            //}

                            if (ulist2.Count > 0) //(ds1.Tables[3].Rows.Count > 0)
                            {
                                //list3[0].RptParVal4 = ulist2[0].usrname.Trim(); //ds1.Tables[3].Rows[0]["usrname"].ToString().Trim();
                                list3[0].RptParVal4 = ulist2[0].sealdesc.Trim();
                                list3[0].RptParVal4 = list3[0].RptParVal4 + (list3[0].RptParVal4.Length < 40 ? "\n" : ", ") +
                                    "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ulist2[0].rowtime).ToString("dd/MM/yyyy HH:mm"));
                            }

                            //if (ds1.Tables[4].Rows.Count > 0 && ds1.Tables[2].Rows.Count == 0 && ds1.Tables[3].Rows.Count == 0 && list2[0].khtstatus.Contains("তসদিক স্তর"))
                            if (ulist3.Count > 0 && ulist1.Count == 0 && ulist1.Count == 0 && list2[0].khtstatus.Contains("তসদিক স্তর"))
                            {
                                //list3[0].RptParVal4 = ulist3[0].usrname.Trim(); //ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                                list3[0].RptParVal4 = ulist3[0].sealdesc.Trim();
                                list3[0].RptParVal4 = list3[0].RptParVal4 + (list3[0].RptParVal4.Length < 40 ? "\n" : ", ") +
                                        "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ulist3[0].rowtime).ToString("dd/MM/yyyy HH:mm"));
                            }

                            if (list2[0].khtnum.Trim() != list2[0].ekhtnum.Trim())
                            {
                                list3[0].RptParVal5 = "(বুঝারত খতিয়ান নং - " + list2[0].ekhtnum.Trim() + ")";
                            }

                            if (ulist4.Count > 0) //(ds1.Tables[5].Rows.Count > 0)
                            {
                                //list3[0].RptParVal6 = ulist4[0].usrname.Trim(); //ds1.Tables[5].Rows[0]["usrname"].ToString().Trim();
                                list3[0].RptParVal6 = ulist4[0].sealdesc.Trim();
                                list3[0].RptParVal6 = list3[0].RptParVal6 + (list3[0].RptParVal6.Length < 40 ? "\n" : ", ") +
                                    "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ulist4[0].rowtime).ToString("dd/MM/yyyy HH:mm"));
                            }
                            //if (ds1.Tables[4].Rows.Count > 0 && ds1.Tables[2].Rows.Count == 0 && ds1.Tables[3].Rows.Count == 0 && ds1.Tables[5].Rows.Count == 0 && list2[0].khtstatus.Contains("আপত্তি স্তর"))
                            if (ulist3.Count > 0 && ulist1.Count == 0 && ulist2.Count == 0 && ulist4.Count == 0 && list2[0].khtstatus.Contains("আপত্তি স্তর"))
                            {
                                //list3[0].RptParVal6 = ulist3[0].usrname.Trim(); //ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                                list3[0].RptParVal6 = ulist3[0].sealdesc.Trim();
                                list3[0].RptParVal6 = list3[0].RptParVal6 + (list3[0].RptParVal6.Length < 40 ? "\n" : ", ") +
                                        "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ulist3[0].rowtime).ToString("dd/MM/yyyy HH:mm"));
                            }

                            if (ulist5.Count > 0) //(ds1.Tables[6].Rows.Count > 0)
                            {
                                //list3[0].RptParVal7 = ulist5[0].usrname.Trim(); //ds1.Tables[6].Rows[0]["usrname"].ToString().Trim();
                                list3[0].RptParVal7 = ulist5[0].sealdesc.Trim();
                                list3[0].RptParVal7 = list3[0].RptParVal7 + (list3[0].RptParVal7.Length < 40 ? "\n" : ", ") +
                                    "তাং-" + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ulist5[0].rowtime).ToString("dd/MM/yyyy HH:mm"));
                            }
                            //if (ds1.Tables[4].Rows.Count > 0 && ds1.Tables[2].Rows.Count == 0 && ds1.Tables[3].Rows.Count == 0 && ds1.Tables[5].Rows.Count == 0 &&
                            //ds1.Tables[6].Rows.Count == 0 && list2[0].khtstatus.Contains("আপিল স্তর"))

                            if (ulist3.Count > 0 && ulist1.Count == 0 && ulist2.Count == 0 && ulist4.Count == 0 && ulist5.Count == 0 && list2[0].khtstatus.Contains("আপিল স্তর"))
                            {
                                //list3[0].RptParVal7 = ulist3[0].usrname.Trim(); //ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                                list3[0].RptParVal7 = ulist3[0].sealdesc.Trim();
                                list3[0].RptParVal7 = list3[0].RptParVal7 + (list3[0].RptParVal7.Length < 40 ? "\n" : ", ") +
                                        "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ulist3[0].rowtime).ToString("dd/MM/yyyy HH:mm"));
                            }
                            // চূড়ান্ত প্রকাশনা সম্পাদিত
                            //string rptname1 = "LandInfo.RptKhatian01" + (list3[0].RptParVal2 == "চূড়ান্ত প্রকাশনা সম্পাদিত" ? "f" : ""); //dwc
                            string rptname1 = "LandInfo.RptKhatian01" + (list3[0].RptParVal2 == "চূড়ান্ত প্রকাশনা সম্পাদিত" ? "fq" : "dw"); //dwc // fq
                            rpt1 = await LandInfoReportSetup.GetLocalReport(rptname1, list1, list2, list3);
                            // Testing 

                            //if (rptname1 == "LandInfo.RptKhatian01fq")
                            if (pout1 == "PDF" && isMarked1)
                            {
                                string file1a = FilNname1;
                                //string file1a = @"D:\Temps\DLRS_temp\KHAT_PDFs\F" + list1[0].unitcod + "_" + int.Parse(Email1).ToString("00000");
                                //PrintToFile(LocalReport rpt1 = null, string RenderFormat1 = "PDF", string RenderFileName1 = "", bool OpeFile1 = true, string deviceInfo1 = null)
                                //LocalReport rpt1 = null, string RenderFileName1 = "", bool OpeFile1 = true
                                //string rfileName1 = Rdlc2FilePrint.PrintPdfFile(rpt1: rpt1, RenderFileName1: file1a, OpeFile1: false);
                                string rfileName1a = await Rdlc2FilePrint.PrintPdfFile(rpt1: rpt1, RenderFileName1: file1a, OpeFile1: false);
                                this.rfileName1 = this.rfileName1 + "#" + rfileName1a;
                                //string rfileName2 = @"D:\Temps\DLRS_temp\KHAT_PDFs\FILE2.PDF";
                                //if (!File.Exists(rfileName2))
                                //{
                                //	File.Copy(rfileName1, rfileName2);
                                //}
                                //else
                                //{
                                //	this.MergePdfFiles(rfileName1, rfileName2);
                                //}
                                //////File.Delete(rfileName1);
                                return await Task.FromResult(false);
                            }

                            WindowTitle1 = list3[0].RptParVal1;
                        }
                        break;
                    case "DRAFTKHATIAN":
                        pap1 = this.uimLinf1.SetParamPrintKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _khatnum1: khatnum1, _printtype1: "DRAFT");

                        string JsonDs1b = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                        if (JsonDs1b == null)
                            return await Task.FromResult(false);

                        List<CustomReportClasses.RptKhatDraftOwner1> dlist1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatDraftOwner1>(JsonDs1b, "Table");
                        List<CustomReportClasses.RptKhatDraftPlot1> dlist2 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatDraftPlot1>(JsonDs1b, "Table1");
                        List<CustomReportClasses.RptKhatDraftMain1b> dlist3 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatDraftMain1b>(JsonDs1b, "Table2");

                        List<object> dListAll = new List<object> { dlist1, dlist2, dlist3 };

                        List<CustomReportClasses.ReportGeneralInfo> list3a = await WpfProcessClass.GetRptGenInfo();
                        string ltBrac1a = (dlist3[0].pkhtnum.Trim().Length > 0 ? " (" : "");
                        string rtBrac1a = (dlist3[0].pkhtnum.Trim().Length > 0 ? ")" : "");

                        list3a[0].RptParVal1 = "খতিয়ান নং - " + dlist3[0].pkhtnum.Trim() + ltBrac1a + CustomFunctions.UnicodeNumEng2Ban(khatnum1) + rtBrac1a;

                        //list3a[0].RptParVal1 = "খতিয়ান নং - " + CustomFunctions.UnicodeNumEng2Ban(khatnum1);
                        if (dlist3[0].khtstatus.Contains("বুঝারত স্তর") || dlist3[0].khtstatus.Contains("তসদিক স্তর"))
                            list3a[0].RptParVal2 = dlist3[0].khtstatus + "-এর " + (dlist3[0].khtstatus.Contains("বুঝারত স্তর") ? "এন্ট্রি" : "যাচাই") + " চলমান";
                        else if (dlist3[0].khtstatus.Contains("খসড়া প্রকাশনা স্তর"))
                            list3a[0].RptParVal2 = "খসড়া প্রকাশনা";

                        rpt1 = await LandInfoReportSetup.GetLocalReport("LandInfo.RptKhatDraft01", dListAll, null, list3a);
                        WindowTitle1 = list3a[0].RptParVal1;
                        break;
                }
                if (rpt1 == null)
                    return await Task.FromResult(false);
                if (Email1.Length > 0)
                {
                    this.rpt1Email = rpt1;
                    return await Task.FromResult(true);
                }
                pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
                RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));



                if (pout1 == "DP")
                {
                    RdlcDirectPrint DirectPrint1 = new RdlcDirectPrint();
                    await DirectPrint1.PrintReport(rpt1, PrinterName: "");
                    //DirectPrint1.PrintReport(rpt1, PrinterName: "PRNCASH");
                    DirectPrint1.Dispose();
                }
                else if (pout1 != "SS")
                {
                    await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode, ShowExportButton1: false);
                }
                return await Task.FromResult(true);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Rpt-8aG: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
        }
        public async Task<bool> MergePdfFiles(string files1 = "", string MaegedfileName1 = "")
        {
            try
            {
                string[] fileArray = files1.Split('#');// new string[3];
                                                       //fileArray[0] = "C:\\Temps\\PFMS_Docs\\File1a.pdf";
                                                       //fileArray[1] = "C:\\Temps\\PFMS_Docs\\File1b.pdf";

                /* Tobe Corrected ASAP : 18-May-2025 Hafiz
                                iTextSharp.text.pdf.PdfReader reader = null;
                                iTextSharp.text.Document sourceDocument = null;
                                iTextSharp.text.pdf.PdfCopy pdfCopyProvider = null;
                                iTextSharp.text.pdf.PdfImportedPage importedPage;
                                string outputPdfPath = MaegedfileName1;// "C:\\Temps\\PFMS_Docs\\newFile.pdf";

                                sourceDocument = new iTextSharp.text.Document();
                                pdfCopyProvider = new iTextSharp.text.pdf.PdfCopy(sourceDocument, new System.IO.FileStream(outputPdfPath, System.IO.FileMode.Create));
                                //output file Open  
                                sourceDocument.Open();

                                //files list wise Loop  
                                for (int f = 0; f < fileArray.Length; f++)
                                {
                                    string file1a = fileArray[f].Trim();
                                    if (file1a.Length == 0)
                                        continue;

                                    int pages = await this.TotalPageCount(file1a);

                                    reader = new iTextSharp.text.pdf.PdfReader(file1a);
                                    //Add pages in new file  
                                    for (int i = 1; i <= pages; i++)
                                    {
                                        importedPage = pdfCopyProvider.GetImportedPage(reader, i);
                                        pdfCopyProvider.AddPage(importedPage);
                                    }
                                    reader.Close();
                                }
                                //save the output file  
                                sourceDocument.Close();
                                for (int q = 0; q < fileArray.Length; q++)
                                {
                                    string file1b = fileArray[q].Trim();
                                    if (file1b.Length == 0)
                                        continue;
                                    File.Delete(file1b);
                                    //MessageBox.Show(file1b);
                                }
                */
            }
            catch (Exception exp)
            {
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }
        private async Task<int> TotalPageCount(string file)
        {
            using (StreamReader sr = new StreamReader(System.IO.File.OpenRead(file)))
            {
                Regex regex = new Regex(@"/Type\s*/Page[^s]");
                MatchCollection matches = regex.Matches(sr.ReadToEnd());

                return await Task.FromResult(matches.Count);
            }
        }

        private string FindSpouseType(string Gender1)
        {
            string gender2 = "";

            switch (Gender1)
            {
                case "পুরুষ":
                    gender2 = "স্ত্রী: ";
                    break;
                case "মহিলা":
                    gender2 = "স্বামী: ";
                    break;
                case "হিজড়া":
                    gender2 = "স্বামী/স্ত্রী: ";
                    break;
            }
            return gender2;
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
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-5: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                        MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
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
                     this.MapSheetInfoList1.Where((x, match) => (x.rsnum == tag1 && x.shetdesc.Trim().Contains(Pattern.Trim()))).Take(100));
            return await Task.FromResult(list1);
        }
        private async void AutoSheetSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.autoSheetSearch.ContextMenu.Items.Clear();
            if (this.autoMouzaSearch.SelectedValue == null)
                return;

            if (this.MapSheetInfoList1.Count == 0)
            {
                await this.RetriveMapInfoList();
                await this.RetriveUserKhatianPermissionInfo();
            }
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();

            List<CustomViewClasses.MapSheetInfoList> list1 = this.MapSheetInfoList1.FindAll(x => x.unitcod == unitcod1 && x.rsnum == rsnum1).OrderBy(y => y.shetnum).ToList();
            foreach (CustomViewClasses.MapSheetInfoList sht1 in list1)
            {
                MenuItem mnui1 = new MenuItem() { Header = sht1.shetdesc.Trim(), Tag = sht1.shetnum, Uid = unitcod1, CommandParameter = rsnum1 };
                mnui1.Click += autoSheetSearch_ContextMenu_MouseClick; ;
                this.autoSheetSearch.ContextMenu.Items.Add(mnui1);
            }
            this.AutoAreaSearch_MouseDoubleClick(sender, null);
        }

        private async void CmbRSNum_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.autoDistSearch.SelectedValue = null;
            this.autoThanaSearch.SelectedValue = null;
            this.autoMouzaSearch.SelectedValue = null;
            this.autoSheetSearch.SelectedValue = null;
            this.txtKhtNum.Text = "";
            this.lblDiviName.Content = "";
            this.lblDiviName.Tag = "";

            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            var pap1 = this.uimLinf1.SetParamForSurveyThanaInfoList(CustomBaseInfo.AppComCode, rsnum1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            this.SurveyThanaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");
        }
        private void autoSheetSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            string rsnum1 = ((MenuItem)sender).CommandParameter.ToString();
            string unitcod1 = ((MenuItem)sender).Uid.ToString();
            this.autoSheetSearch.ItemsSource = this.MapSheetInfoList1.FindAll(x => x.unitcod == unitcod1 && x.rsnum == rsnum1).ToList();
            this.autoSheetSearch.SelectedValue = ((MenuItem)sender).Tag.ToString();
            this.autoSheetSearch.ToolTip = ((MenuItem)sender).Header.ToString().Trim();
        }
        private async void AutoMouzaSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (this.autoMouzaSearch.SelectedValue == null)
                return;

            //string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            //string mouza1 = this.autoMouzaSearch.SelectedValue.ToString();
            //this.BuildRsSheetInformationList(rsnum1, mouza1);

            await this.RetriveMapInfoList();
            await this.RetriveUserKhatianPermissionInfo();
        }

        private void LblTotalOwnerAreaTitle_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

            decimal ta1 = 0.00m;
            int StatusStep1 = this.cmbKhatStatus.SelectedIndex;
            List<CustomViewClasses.KhatOwnerListViewItem> lst1 = this.KhatOwnerList1.FindAll(x => x.ownver == StatusStep1).ToList();
            foreach (CustomViewClasses.KhatOwnerListViewItem item in lst1)
            {
                bool ta3 = decimal.TryParse(CustomFunctions.UnicodeNumBan2Eng(item.ownrarea), out decimal ta2);
                ta1 += ta2;
            }

            this.KhatOwnerList1 = this.KhatOwnerList1.OrderBy(x => int.Parse(CustomFunctions.UnicodeNumBan2Eng(x.ownrgrp))).ThenBy(y => int.Parse(CustomFunctions.UnicodeNumBan2Eng(y.ownrnum))).ThenByDescending(z => z.ownver).ToList();
        }

        private void LblTotalPlotAreaTitle_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

            decimal tpa1 = 0.00m;
            decimal kpa1 = 0.00m;
            int StatusStep1 = this.cmbKhatStatus.SelectedIndex;
            List<CustomViewClasses.KhatPlotListViewItem> Lst1 = this.KhatPlotList1.FindAll(x => x.pltver == StatusStep1).ToList();
            foreach (CustomViewClasses.KhatPlotListViewItem item in Lst1)
            {
                bool tpa3 = decimal.TryParse(CustomFunctions.UnicodeNumBan2Eng(item.tpltarea), out decimal tpa2);
                bool kpa3 = decimal.TryParse(CustomFunctions.UnicodeNumBan2Eng(item.kpltarea), out decimal kpa2);
                tpa1 += tpa2;
                kpa1 += kpa2;
            }

            this.KhatPlotList1 = this.KhatPlotList1.OrderBy(x => int.Parse(CustomFunctions.UnicodeNumBan2Eng(x.slnum))).ThenByDescending(z => z.pltver).ToList();
        }


        private async Task<bool> GetKhatianTransactionList()
        {
            this.iuSlFrom.Minimum = 0;
            this.iuSlFrom.Maximum = 0;
            this.iuSlTo.Minimum = 0;
            this.iuSlTo.Maximum = 0;
            this.iuSlFrom.Value = 0;
            this.iuSlTo.Value = 0;

            this.dgvKhatList.ItemsSource = null;
            this.KhatianTransList1.Clear();
            this.KhatianNIDPhoneList1.Clear();
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = "";
            if (this.autoMouzaSearch.SelectedValue != null)
                unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();

            string shetnum1 = "";
            if (this.autoSheetSearch.SelectedValue != null)
                shetnum1 = this.autoSheetSearch.SelectedValue.ToString();

            if (unitcod1.Length == 0)
                return await Task.FromResult(false);

            string lantype1 = ((ComboBoxItem)(this.cmbLanType.SelectedItem)).Tag.ToString();
            lantype1 = (lantype1 == "00" ? "%" : lantype1);

            string khtstatus1 = ((ComboBoxItem)(this.cmbKhatStatus.SelectedItem)).Content.ToString().Trim();
            khtstatus1 = (khtstatus1.Length == 0 ? "%" : khtstatus1);

            var pap1 = this.uimLinf1.SetParamShowKhatianTransList(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                _shetnum1: shetnum1, _lantype1: lantype1, _khtstatus1: khtstatus1, _nidphone1: "WITHNIDPHONE", _nidphone2: "P");

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.KhatianTransList1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatianList1>(JsonDs1a, "Table");
            this.KhatianNIDPhoneList1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatianNIDPhoneList>(JsonDs1a, "Table1");

            if (KhatianTransList1.Count == 0)
                return await Task.FromResult(false);

            decimal ttkpltarea = this.KhatianTransList1.Sum(x => x.tkpltarea);
            string[] ttkpltareab = ttkpltarea.ToString("#0.000000").Split('.');
            this.txtbTotalLand.Text = "এই মৌজায় এ পর্যন্ত এন্ট্রিকৃত সর্বমোট জমির পরিমাণ = " + CustomFunctions.UnicodeNumEng2Ban(ttkpltareab[0]) + " একর "
                                      + CustomFunctions.UnicodeNumEng2Ban(ttkpltareab[1].Substring(0, 4)) + " শতাংশ";
            this.iuSlFrom.Minimum = 1;
            this.iuSlFrom.Maximum = this.KhatianTransList1.Count;
            this.iuSlTo.Minimum = 1;
            this.iuSlTo.Maximum = this.KhatianTransList1.Count;
            this.iuSlFrom.Value = 1;
            this.iuSlTo.Value = this.KhatianTransList1.Count;
            return await Task.FromResult(true);
        }
        private async Task<bool> GetKhatianSMSTransactionList()
        {
            this.dgvKhatSMSList.ItemsSource = null;
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = "";
            if (this.autoMouzaSearch.SelectedValue != null)
                unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();

            string shetnum1 = "";
            if (this.autoSheetSearch.SelectedValue != null)
                shetnum1 = this.autoSheetSearch.SelectedValue.ToString();

            if (unitcod1.Length == 0)
                return await Task.FromResult(false);

            string lantype1 = ((ComboBoxItem)(this.cmbLanType.SelectedItem)).Tag.ToString();
            lantype1 = (lantype1 == "00" ? "%" : lantype1);

            string khtstatus1 = ((ComboBoxItem)(this.cmbKhatStatus.SelectedItem)).Content.ToString().Trim();
            khtstatus1 = (khtstatus1.Length == 0 ? "%" : khtstatus1);

            var pap1 = this.uimLinf1.SetParamShowKhatianSMSTransList(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                _shetnum1: shetnum1, _lantype1: lantype1, _khtstatus1: khtstatus1);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.KhatianSMSTransList1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatianSMSList>(JsonDs1a, "Table");

            if (this.KhatianSMSTransList1.Count == 0)
                return await Task.FromResult(false);

            foreach (var item in this.KhatianSMSTransList1)
            {
                item.comcod = CustomFunctions.UnicodeNumEng2Ban(item.slnum.ToString()) + ".";

                //item.smstxt = "মালিকের নাম: " + item.ownname.Trim() + ", মৌজার নাম: " + item.unitnam.Trim() + ", জেএল নং- " + item.unitcod.Substring(6)
                //             + (item.spltnum.Trim().Length > 0 ? ", আরএস দাগ: " + item.spltnum.Trim() : "") + ", বিডিএস দাগ: " + item.pltnumb.ToString()
                //             + ", রেকর্ডকৃত জমির পরিমান: " + (Math.Floor(item.kpltarea) > 0 ? Math.Floor(item.kpltarea).ToString("#") + " একর " : "")
                //             + ((item.kpltarea - Math.Floor(item.kpltarea)) > 0 ? (item.kpltarea - Math.Floor(item.kpltarea)).ToString("#.00##").Substring(1) + " শতক" : "")
                //             + "।\n\nআপনার খতিয়ানটি সংশ্লিষ্ট মৌজার জরিপ ক্যাম্প থেকে সংগ্রহ করার জন্য অনুরোধ করা হলো।";

                string stat1 = item.khtstatus.Trim();
                string stat2 = (stat1 == "বুঝারত স্তর" || stat1 == "তসদিক স্তর" || stat1 == "খসড়া প্রকাশনা স্তর" ? stat1 + " " : "");
                /*
                  <ComboBoxItem Content="বুঝারত স্তর" Tag="0" Foreground="DarkBlue" />
                                            <ComboBoxItem Content="তসদিক স্তর" Tag="1" Foreground="Red" />
                                            <ComboBoxItem Content="খসড়া প্রকাশনা স্তর" Tag="2" Foreground="Maroon" />
                 */

                item.smstxt = CustomFunctions.UnicodeNumEng2Ban("মালিকের নাম: " + item.ownname.Trim() + ", মৌজার নাম: " + item.unitnam.Trim() + ", জেএল নং- " + item.unitcod.Substring(6)
                             + (item.spltnum.Trim().Length > 0 ? ", আরএস দাগ: " + item.spltnum.Trim() : "") + ", বিডিএস " + stat2 + "খতিয়ান নং- " + item.khtnum.Trim()
                             + ", বিডিএস দাগ: " + item.pltnum.ToString()
                             + ", রেকর্ডকৃত জমির পরিমান: " + (Math.Floor(item.kpltarea) > 0 ? Math.Floor(item.kpltarea).ToString("#") + " একর " : "")
                             + ((item.kpltarea - Math.Floor(item.kpltarea)) > 0 ? (item.kpltarea - Math.Floor(item.kpltarea)).ToString("#.0000##").Substring(1) + " অযুতাংশ" : "")
                             + "।\n\nআপনার খতিয়ানটি সংশ্লিষ্ট মৌজার জরিপ ক্যাম্প থেকে সংগ্রহ করার জন্য অনুরোধ করা হলো।");
                item.smsstatus = "অপেক্ষামান";
                /*
                 dbo.UnicodeNumEng2Ban(N'মালিকের নাম: ' + ltrim(rtrim(b.ownname)) 
			+ N', মৌজার নাম: ' + c.unitnam + N', জেএল নং- ' + right(a.unitcod, 3) 
			+ N', আরএস দাগ: ' + a.spltnum + N', বিডিএস দাগ: ' + a.pltnum + N', রেকর্ডকৃত জমির পরিমান: ' 
			+ iif(floor(a.kpltarea)> 0, convert(nvarchar(20), floor(a.kpltarea)) + N' একর ', '') 
			+ iif((a.kpltarea - floor(a.kpltarea))> 0, substring(format((a.kpltarea - floor(a.kpltarea)), '#.00##'), 2, 10) + N' শতক', '')) + N'।'
			+ N' আপনার খতিয়ানটি সংশ্লিষ্ট মৌজার জরিপ ক্যাম্প থেকে সংগ্রহ করার জন্য অনুরোধ করা হলো।'
                 */

                item.smstxt = CustomFunctions.UnicodeNumEng2Ban(item.smstxt);
            }
            this.dgvKhatSMSList.ItemsSource = this.KhatianSMSTransList1;
            return await Task.FromResult(true);
        }

        private void DgvKhatList_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvKhatList.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvKhatList.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }

        private void DgvKhatList_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.DgvKhatList_MouseDoubleClick(sender, null);
        }

        private async void DgvKhatList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //  private List<CustomReportClasses.RptKhatianList1> KhatianTransList1 = new List<CustomReportClasses.RptKhatianList1>();
            if (this.dgvKhatList.ItemsSource == null)
                return;

            if (this.dgvKhatList.SelectedItem == null)
                return;

            CustomReportClasses.RptKhatianList1 item1 = (CustomReportClasses.RptKhatianList1)this.dgvKhatList.SelectedItem;
            string rsnum1 = item1.rsnum.Trim();
            string unitcod1 = item1.unitcod.Trim();
            string khatnum1 = item1.khtnum.Trim();

            await this.ViewPrintKhatian01(rsnum1, unitcod1, khatnum1, "KHATIAN");

        }

        #region Start of Backup Khatian Informations
        private async Task<bool> CompareOwnersStep1WithStep0()
        {
            List<CustomViewClasses.KhatOwnerListViewItem> ChangeOwnerList1 = new List<CustomViewClasses.KhatOwnerListViewItem>();
            int StatusStep1 = this.cmbKhatStatus.SelectedIndex;
            this.KhatOwnerList1 = this.KhatOwnerList1.FindAll(x => x.ownver == StatusStep1).ToList();
            foreach (CustomViewClasses.KhatOwnerListViewItem item1a in this.KhatOwnerList1)
            {
                string rsnum1 = item1a.rsnum.Trim();
                string unitCode1 = item1a.unitcod.Trim();
                string khatNum1 = item1a.khtnum.Trim();
                string ownerGrp1 = item1a.ownrgrp.Trim();
                string ownerNum1 = item1a.ownrnum.Trim();
                string ownerNam1 = item1a.ownname.Trim();
                string Gender1 = item1a.gender.Trim();
                string NationalIDNum1 = item1a.nidnum.Trim();
                string BirthRegNum1 = item1a.bregnum.Trim();
                string FatherName1 = item1a.fathernam.Trim();
                string MotherName1 = item1a.mothernam.Trim();
                string SpouseName1 = item1a.spousenam.Trim();
                string Phone1 = item1a.phone01.Trim();
                string Email1 = item1a.email01.Trim();
                string ownerAddress1 = item1a.address01.Trim();
                string ownerArea1 = item1a.ownrarea.Trim();

                List<CustomViewClasses.KhatOwnerListViewItem> item1b = this.BkpKhatOwnerList1.FindAll(x => x.rsnum == rsnum1 && x.unitcod == unitCode1 && x.khtnum.Trim() == khatNum1.Trim()
                    && x.ownrgrp.Trim() == ownerGrp1 && x.ownrnum.Trim() == ownerNum1 && x.ownver == 0);
                if (item1b.Count > 0)
                {
                    CustomViewClasses.KhatOwnerListViewItem item1c = new CustomViewClasses.KhatOwnerListViewItem()
                    {
                        rsnum = item1b[0].rsnum,
                        unitcod = item1b[0].unitcod,
                        khtnum = item1b[0].khtnum,
                        ownrgrp = item1b[0].ownrgrp,
                        ownrnum = item1b[0].ownrnum,
                        ownver = item1b[0].ownver,
                        ownname = (ownerNam1 != item1b[0].ownname.Trim() ? item1b[0].ownname.Trim() : ""),
                        gender = (Gender1 != item1b[0].gender.Trim() ? item1b[0].gender.Trim() : ""),
                        nidnum = (NationalIDNum1 != item1b[0].nidnum.Trim() ? item1b[0].nidnum.Trim() : ""),
                        bregnum = (BirthRegNum1 != item1b[0].bregnum.Trim() ? item1b[0].bregnum.Trim() : ""),
                        fathernam = (FatherName1 != item1b[0].fathernam.Trim() ? item1b[0].fathernam.Trim() : ""),
                        mothernam = (MotherName1 != item1b[0].mothernam.Trim() ? item1b[0].mothernam.Trim() : ""),
                        spousenam = (SpouseName1 != item1b[0].spousenam.Trim() ? item1b[0].spousenam.Trim() : ""),
                        phone01 = (Phone1 != item1b[0].phone01.Trim() ? item1b[0].phone01.Trim() : ""),
                        email01 = (Phone1 != item1b[0].email01.Trim() ? item1b[0].email01.Trim() : ""),
                        address01 = (ownerAddress1 != item1b[0].address01.Trim() ? item1b[0].address01.Trim() : ""),
                        ownrarea = (ownerArea1 != item1b[0].ownrarea.Trim() ? item1b[0].ownrarea.Trim() : ""),
                        ownname_color = "DarkBlue",
                        gender_color = "DarkBlue",
                        nidnum_color = "DarkBlue",
                        bregnum_color = "DarkBlue",
                        fathernam_color = "DarkBlue",
                        mothernam_color = "DarkBlue",
                        ownrarea_color = "DarkBlue",
                        spousenam_color = "DarkBlue",
                        phone01_color = "DarkBlue",
                        email01_color = "DarkBlue",
                        address01_color = "DarkBlue",

                        ownname_sthru = (ownerNam1 != item1b[0].ownname.Trim() && item1b[0].ownname.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        gender_sthru = (Gender1 != item1b[0].gender.Trim() && item1b[0].gender.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        nidnum_sthru = (NationalIDNum1 != item1b[0].nidnum.Trim() && item1b[0].nidnum.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        bregnum_sthru = (BirthRegNum1 != item1b[0].bregnum.Trim() && item1b[0].bregnum.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        fathernam_sthru = (FatherName1 != item1b[0].fathernam.Trim() && item1b[0].fathernam.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        mothernam_sthru = (MotherName1 != item1b[0].mothernam.Trim() && item1b[0].mothernam.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        spousenam_sthru = (SpouseName1 != item1b[0].spousenam.Trim() && item1b[0].spousenam.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        phone01_sthru = (Phone1 != item1b[0].phone01.Trim() && item1b[0].phone01.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        email01_sthru = (Email1 != item1b[0].email01.Trim() && item1b[0].email01.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        address01_sthru = (ownerAddress1 != item1b[0].address01.Trim() && item1b[0].address01.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        ownrarea_sthru = (ownerArea1 != item1b[0].ownrarea.Trim() && item1b[0].ownrarea.Trim().Length > 0 ? "Visible" : "Collapsed")
                    };


                    if ((item1c.ownname + item1c.gender + item1c.nidnum + item1c.bregnum + item1c.fathernam + item1c.mothernam + item1c.spousenam + item1c.phone01 + item1c.email01 +
                        item1c.address01 + item1c.ownrarea).Length > 0)
                    {
                        ChangeOwnerList1.Add(item1c);
                        item1a.ownname_color = (ownerNam1 != item1b[0].ownname.Trim() ? "Red" : item1a.ownname_color);
                        item1a.gender_color = (Gender1 != item1b[0].gender.Trim() ? "Red" : item1a.gender_color);
                        item1a.nidnum_color = (NationalIDNum1 != item1b[0].nidnum.Trim() ? "Red" : item1a.nidnum_color);
                        item1a.bregnum_color = (BirthRegNum1 != item1b[0].bregnum.Trim() ? "Red" : item1a.bregnum_color);
                        item1a.fathernam_color = (FatherName1 != item1b[0].fathernam.Trim() ? "Red" : item1a.fathernam_color);
                        item1a.mothernam_color = (MotherName1 != item1b[0].mothernam.Trim() ? "Red" : item1a.mothernam_color);
                        item1a.spousenam_color = (SpouseName1 != item1b[0].spousenam.Trim() ? "Red" : item1a.spousenam_color);
                        item1a.phone01_color = (Phone1 != item1b[0].phone01.Trim() ? "Red" : item1a.phone01_color);
                        item1a.email01_color = (Email1 != item1b[0].email01.Trim() ? "Red" : item1a.email01_color);
                        item1a.address01_color = (ownerAddress1 != item1b[0].address01.Trim() ? "Red" : item1a.address01_color);
                        item1a.ownrarea_color = (ownerArea1 != item1b[0].ownrarea.Trim() ? "Red" : item1a.ownrarea_color);
                    }
                }
                else
                {
                    item1a.ownname_color = "Red";
                    item1a.gender_color = "Red";
                    item1a.nidnum_color = "Red";
                    item1a.bregnum_color = "Red";
                    item1a.fathernam_color = "Red";
                    item1a.mothernam_color = "Red";
                    item1a.spousenam_color = "Red";
                    item1a.phone01_color = "Red";
                    item1a.email01_color = "Red";
                    item1a.address01_color = "Red";
                    item1a.ownrarea_color = "Red";
                }
            }

            foreach (CustomViewClasses.KhatOwnerListViewItem itemc in ChangeOwnerList1)
            {
                this.KhatOwnerList1.Add(itemc);
            }
            foreach (CustomViewClasses.KhatOwnerListViewItem itemk in this.BkpKhatOwnerList1)
            {
                List<CustomViewClasses.KhatOwnerListViewItem> lst1a = this.KhatOwnerList1.FindAll(x => x.rsnum == itemk.rsnum && x.unitcod == itemk.unitcod && x.khtnum.Trim() == itemk.khtnum.Trim()
                    && x.ownrgrp.Trim() == itemk.ownrgrp.Trim() && x.ownrnum.Trim() == itemk.ownrnum.Trim());// && x.ownver == 0);
                if (lst1a.Count == 0)
                {
                    CustomViewClasses.KhatOwnerListViewItem item1d = new CustomViewClasses.KhatOwnerListViewItem()
                    {
                        rsnum = itemk.rsnum,
                        unitcod = itemk.unitcod,
                        khtnum = itemk.khtnum,
                        ownrgrp = itemk.ownrgrp,
                        ownrnum = itemk.ownrnum,
                        ownver = itemk.ownver,
                        ownname = itemk.ownname.Trim(),
                        gender = itemk.gender.Trim(),
                        nidnum = itemk.nidnum.Trim(),
                        bregnum = itemk.bregnum.Trim(),
                        fathernam = itemk.fathernam.Trim(),
                        mothernam = itemk.mothernam.Trim(),
                        spousenam = itemk.spousenam.Trim(),
                        phone01 = itemk.phone01,
                        email01 = itemk.email01,
                        address01 = itemk.address01.Trim(),
                        ownrarea = itemk.ownrarea.Trim(),
                        ownname_color = "DarkBlue",
                        gender_color = "DarkBlue",
                        nidnum_color = "DarkBlue",
                        bregnum_color = "DarkBlue",
                        fathernam_color = "DarkBlue",
                        mothernam_color = "DarkBlue",
                        ownrarea_color = "DarkBlue",
                        spousenam_color = "DarkBlue",
                        phone01_color = "DarkBlue",
                        email01_color = "DarkBlue",
                        address01_color = "DarkBlue",

                        ownname_sthru = "Visible",
                        gender_sthru = "Visible",
                        nidnum_sthru = "Visible",
                        bregnum_sthru = "Visible",
                        fathernam_sthru = "Visible",
                        mothernam_sthru = "Visible",
                        spousenam_sthru = "Visible",
                        phone01_sthru = "Visible",
                        email01_sthru = "Visible",
                        address01_sthru = "Visible",
                        ownrarea_sthru = "Visible"
                    };
                    this.KhatOwnerList1.Add(item1d);
                }
            }
            return await Task.FromResult(true);
        }
        private async Task<bool> ComparePlotsStep1WithStep0()
        {
            List<CustomViewClasses.KhatPlotListViewItem> ChangePlotList1 = new List<CustomViewClasses.KhatPlotListViewItem>();
            int StatusStep1 = this.cmbKhatStatus.SelectedIndex;
            this.KhatPlotList1 = this.KhatPlotList1.FindAll(x => x.pltver == StatusStep1).ToList();
            foreach (CustomViewClasses.KhatPlotListViewItem item1a in this.KhatPlotList1)
            {
                string rsnum1 = item1a.rsnum.Trim();
                string unitCode1 = item1a.unitcod.Trim();
                string khatNum1 = item1a.khtnum.Trim();
                string slnum1 = item1a.slnum.Trim();
                string plotnum1 = item1a.pltnum.Trim();
                string lutype1 = item1a.lutype.Trim(); // "কৃষি"   "অকৃষি"
                string kriuse1 = item1a.kriuse.Trim();
                string nkriuse1 = item1a.nkriuse.Trim();
                string lucode1 = item1a.lucode.Trim();
                string luname1 = item1a.luname.Trim();
                string tplotarea1 = item1a.tpltarea.Trim();
                string khtshare1 = item1a.khtshare.Trim();
                string kplotArea1 = item1a.kpltarea.Trim();
                string skhtnum1 = item1a.skhtnum.Trim();
                string spltnum1 = item1a.spltnum.Trim();
                string cpltnum1 = item1a.cpltnum.Trim();
                string kpltrmrk1 = item1a.kpltrmrk.Trim();
                List<CustomViewClasses.KhatPlotListViewItem> item1b = this.BkpKhatPlotList1.FindAll(x => x.rsnum == rsnum1 && x.unitcod == unitCode1 && x.khtnum.Trim() == khatNum1.Trim()
                         && x.slnum.Trim() == slnum1 && x.pltver == 0);
                if (item1b.Count > 0)
                {
                    CustomViewClasses.KhatPlotListViewItem item1c = new CustomViewClasses.KhatPlotListViewItem()
                    {
                        rsnum = item1b[0].rsnum,
                        unitcod = item1b[0].unitcod,
                        khtnum = item1b[0].khtnum,
                        slnum = item1b[0].slnum,
                        pltver = item1b[0].pltver,
                        pltnum = (plotnum1 != item1b[0].pltnum.Trim() ? item1b[0].pltnum.Trim() : ""),
                        kriuse = (kriuse1 != item1b[0].kriuse.Trim() ? item1b[0].kriuse.Trim() : ""),
                        nkriuse = (nkriuse1 != item1b[0].nkriuse.Trim() ? item1b[0].nkriuse.Trim() : ""),
                        lutype = (lutype1 != item1b[0].lutype.Trim() ? item1b[0].lutype.Trim() : ""),
                        luname = (luname1 != item1b[0].luname.Trim() ? item1b[0].luname.Trim() : ""),
                        tpltarea = (tplotarea1 != item1b[0].tpltarea.Trim() ? item1b[0].tpltarea.Trim() : ""),
                        khtshare = (khtshare1 != item1b[0].khtshare.Trim() ? item1b[0].khtshare.Trim() : ""),
                        kpltarea = (kplotArea1 != item1b[0].kpltarea.Trim() ? item1b[0].kpltarea.Trim() : ""),
                        kpltrmrk = (kpltrmrk1 != item1b[0].kpltrmrk.Trim() ? item1b[0].kpltrmrk.Trim() : ""),
                        skhtnum = (skhtnum1 != item1b[0].skhtnum.Trim() ? item1b[0].skhtnum.Trim() : ""),
                        spltnum = (spltnum1 != item1b[0].spltnum.Trim() ? item1b[0].spltnum.Trim() : ""),
                        cpltnum = (cpltnum1 != item1b[0].cpltnum.Trim() ? item1b[0].cpltnum.Trim() : ""),

                        pltnum_color = "DarkBlue",
                        kriuse_color = "DarkBlue",
                        nkriuse_color = "DarkBlue",
                        lutype_color = "DarkBlue",
                        luname_color = "DarkBlue",
                        tpltarea_color = "DarkBlue",
                        khtshare_color = "DarkBlue",
                        kpltarea_color = "DarkBlue",
                        kpltrmrk_color = "DarkBlue",
                        skhtnum_color = "DarkBlue",
                        spltnum_color = "DarkBlue",
                        cpltnum_color = "DarkBlue",

                        pltnum_sthru = (plotnum1 != item1b[0].pltnum.Trim() && item1b[0].pltnum.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        kriuse_sthru = (kriuse1 != item1b[0].kriuse.Trim() && item1b[0].kriuse.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        nkriuse_sthru = (nkriuse1 != item1b[0].nkriuse.Trim() && item1b[0].nkriuse.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        lutype_sthru = (lutype1 != item1b[0].lutype.Trim() && item1b[0].lutype.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        luname_sthru = (luname1 != item1b[0].luname.Trim() && item1b[0].luname.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        tpltarea_sthru = (tplotarea1 != item1b[0].tpltarea.Trim() && item1b[0].tpltarea.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        khtshare_sthru = (khtshare1 != item1b[0].khtshare.Trim() && item1b[0].khtshare.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        kpltarea_sthru = (kplotArea1 != item1b[0].kpltarea.Trim() && item1b[0].kpltarea.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        kpltrmrk_sthru = (kpltrmrk1 != item1b[0].kpltrmrk.Trim() && item1b[0].kpltrmrk.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        skhtnum_sthru = (skhtnum1 != item1b[0].skhtnum.Trim() && item1b[0].skhtnum.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        spltnum_sthru = (spltnum1 != item1b[0].spltnum.Trim() && item1b[0].spltnum.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        cpltnum_sthru = (cpltnum1 != item1b[0].cpltnum.Trim() && item1b[0].cpltnum.Trim().Length > 0 ? "Visible" : "Collapsed")
                    };

                    if ((item1c.pltnum + item1c.kriuse + item1c.nkriuse + item1c.lutype + item1c.luname + item1c.tpltarea + item1c.khtshare + item1c.kpltarea
                        + item1c.kpltrmrk + item1c.skhtnum + item1c.spltnum + item1c.cpltnum).Length > 0)
                    {
                        ChangePlotList1.Add(item1c);
                        item1a.pltnum_color = (plotnum1 != item1b[0].pltnum.Trim() ? "Red" : item1a.pltnum_color);
                        item1a.kriuse_color = (kriuse1 != item1b[0].kriuse.Trim() ? "Red" : item1a.kriuse_color);
                        item1a.nkriuse_color = (nkriuse1 != item1b[0].nkriuse.Trim() ? "Red" : item1a.nkriuse_color);
                        item1a.lutype_color = (lutype1 != item1b[0].lutype.Trim() ? "Red" : item1a.lutype_color);
                        item1a.luname_color = (luname1 != item1b[0].luname.Trim() ? "Red" : item1a.luname_color);
                        item1a.tpltarea_color = (tplotarea1 != item1b[0].tpltarea.Trim() ? "Red" : item1a.tpltarea_color);
                        item1a.khtshare_color = (khtshare1 != item1b[0].khtshare.Trim() ? "Red" : item1a.khtshare_color);
                        item1a.kpltarea_color = (kplotArea1 != item1b[0].kpltarea.Trim() ? "Red" : item1a.kpltarea_color);
                        item1a.kpltrmrk_color = (kpltrmrk1 != item1b[0].kpltrmrk.Trim() ? "Red" : item1a.kpltrmrk_color);
                        item1a.skhtnum_color = (skhtnum1 != item1b[0].skhtnum.Trim() ? "Red" : item1a.skhtnum_color);
                        item1a.spltnum_color = (spltnum1 != item1b[0].spltnum.Trim() ? "Red" : item1a.spltnum_color);
                        item1a.cpltnum_color = (cpltnum1 != item1b[0].cpltnum.Trim() ? "Red" : item1a.cpltnum_color);
                    }
                }
                else
                {
                    item1a.pltnum_color = "Red";
                    item1a.kriuse_color = "Red";
                    item1a.nkriuse_color = "Red";
                    item1a.lutype_color = "Red";
                    item1a.luname_color = "Red";
                    item1a.tpltarea_color = "Red";
                    item1a.khtshare_color = "Red";
                    item1a.kpltarea_color = "Red";
                    item1a.kpltrmrk_color = "Red";
                    item1a.skhtnum_color = "Red";
                    item1a.spltnum_color = "Red";
                    item1a.cpltnum_color = "Red";
                }
            }
            foreach (CustomViewClasses.KhatPlotListViewItem itemc in ChangePlotList1)
            {
                this.KhatPlotList1.Add(itemc);
            }
            foreach (CustomViewClasses.KhatPlotListViewItem itemk in this.BkpKhatPlotList1)
            {
                List<CustomViewClasses.KhatPlotListViewItem> lst1a = this.KhatPlotList1.FindAll(x => x.rsnum == itemk.rsnum && x.unitcod == itemk.unitcod && x.khtnum.Trim() == itemk.khtnum.Trim() && x.slnum.Trim() == itemk.slnum.Trim());// && x.pltver == 0);
                if (lst1a.Count == 0)
                {
                    CustomViewClasses.KhatPlotListViewItem item1d = new CustomViewClasses.KhatPlotListViewItem()
                    {
                        rsnum = itemk.rsnum,
                        unitcod = itemk.unitcod,
                        khtnum = itemk.khtnum,
                        slnum = itemk.slnum,
                        pltver = itemk.pltver,
                        pltnum = itemk.pltnum.Trim(),
                        kriuse = itemk.kriuse.Trim(),
                        nkriuse = itemk.nkriuse.Trim(),
                        lutype = itemk.lutype.Trim(),
                        luname = itemk.luname.Trim(),
                        tpltarea = itemk.tpltarea.Trim(),
                        khtshare = itemk.khtshare.Trim(),
                        kpltarea = itemk.kpltarea.Trim(),
                        kpltrmrk = itemk.kpltrmrk.Trim(),

                        skhtnum = itemk.skhtnum.Trim(),
                        spltnum = itemk.spltnum.Trim(),
                        cpltnum = itemk.cpltnum.Trim(),

                        pltnum_color = "DarkBlue",
                        kriuse_color = "DarkBlue",
                        nkriuse_color = "DarkBlue",
                        lutype_color = "DarkBlue",
                        luname_color = "DarkBlue",
                        tpltarea_color = "DarkBlue",
                        khtshare_color = "DarkBlue",
                        kpltarea_color = "DarkBlue",
                        kpltrmrk_color = "DarkBlue",
                        skhtnum_color = "DarkBlue",
                        spltnum_color = "DarkBlue",
                        cpltnum_color = "DarkBlue",

                        pltnum_sthru = "Visible",
                        kriuse_sthru = "Visible",
                        nkriuse_sthru = "Visible",
                        lutype_sthru = "Visible",
                        luname_sthru = "Visible",
                        tpltarea_sthru = "Visible",
                        khtshare_sthru = "Visible",
                        kpltarea_sthru = "Visible",
                        kpltrmrk_sthru = "Visible",
                        skhtnum_sthru = "Visible",
                        spltnum_sthru = "Visible",
                        cpltnum_sthru = "Visible",
                    };
                    this.KhatPlotList1.Add(item1d);
                }
            }
            return await Task.FromResult(true);
        }
        #endregion  End of Backup Khatian Informations

        private async Task<bool> RetriveUserKhatianPermissionInfo()
        {
            try
            {
                this.UserKhatList1.Clear();
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
                List<CustomViewClasses.AreaListViewItem> mouzaStat1 = this.MouzaAreaList.FindAll(x => x.unitcod == unitcod1).ToList();
                var pap1 = this.uimLinf1.SetParamShowUserKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                    _khtstatus1: khtstatus1, _userid1: this.usrid1);

                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);

                this.UserKhatList1 = CustomFunctions.JsonStringToList<CustomViewClasses.UserKhatListViewItem>(JsonDs1a, "Table");
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-5a: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                        MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
        }
        private void btnKhatListNav_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.dgvKhatList.Items.Count == 0)
                    return;

                if (this.dgvKhatList.SelectedIndex < 0)
                    this.dgvKhatList.SelectedIndex = 0;

                string ActtionName = ((System.Windows.Controls.Button)sender).Name.ToString().Trim();
                int index1 = this.dgvKhatList.SelectedIndex;
                CustomReportClasses.RptKhatianList1 item1 = (CustomReportClasses.RptKhatianList1)this.dgvKhatList.SelectedItem;
                switch (ActtionName)
                {
                    case "btnKhatListTop":
                        index1 = 0;
                        break;
                    case "btnKhatListPrev":
                        index1 = this.dgvKhatList.SelectedIndex - 1;
                        if (index1 < 0)
                            index1 = 0;
                        break;
                    case "btnKhatListNext":
                        index1 = this.dgvKhatList.SelectedIndex + 1;
                        if (index1 >= this.dgvKhatList.Items.Count)
                            index1 = this.dgvKhatList.Items.Count - 1;
                        break;
                    case "btnKhatListBottom":
                        index1 = this.dgvKhatList.Items.Count - 1;
                        break;
                }
                this.dgvKhatList.SelectedIndex = index1;

                CustomReportClasses.RptKhatianList1 item21 = (CustomReportClasses.RptKhatianList1)this.dgvKhatList.Items[index1];
                this.dgvKhatList.ScrollIntoView(item21);

            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-18: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }


        private void ChkAlldgvKhatList_Click(object sender, RoutedEventArgs e)
        {
            this.dgvKhatList.ItemsSource = null;
            int MarkVal1 = (((System.Windows.Controls.CheckBox)sender).IsChecked == true ? 1 : 0);
            int minVal1 = (int)this.iuSlFrom.Value;
            int maxVal1 = (int)this.iuSlTo.Value;
            int sl1 = 1;
            foreach (var item in this.KhatianTransList1)
            {
                item.mark1 = 0;
                if (sl1 >= minVal1 && sl1 <= maxVal1)
                    item.mark1 = MarkVal1;
                sl1++;
            }
            this.dgvKhatList.ItemsSource = this.KhatianTransList1;
            this.dgvKhatList.Items.Refresh();
        }

        private void cmbRptName_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.cmbRptName.Foreground = ((ComboBoxItem)this.cmbRptName.SelectedItem).Foreground;
            if (this.cmbRptOption == null)
                return;

            string rptName1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Tag.ToString();
            this.cmbRptOption.Visibility = (rptName1 == "KHATAUDIT01" ? Visibility.Visible : Visibility.Collapsed);
        }

        private async void dgvKhatSMSList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            //  private List<CustomReportClasses.RptKhatianList1> KhatianTransList1 = new List<CustomReportClasses.RptKhatianList1>();
            if (this.dgvKhatSMSList.ItemsSource == null)
                return;

            if (this.dgvKhatSMSList.SelectedItem == null)
                return;

            CustomReportClasses.RptKhatianSMSList item1 = (CustomReportClasses.RptKhatianSMSList)this.dgvKhatSMSList.SelectedItem;
            string rsnum1 = item1.rsnum.Trim();
            string unitcod1 = item1.unitcod.Trim();
            string khatnum1 = item1.khtnum.Trim();

            await this.ViewPrintKhatian01(rsnum1, unitcod1, khatnum1, "KHATIAN");
        }

        private void dgvKhatSMSList_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.dgvKhatSMSList_MouseDoubleClick(sender, null);
        }

        private void dgvKhatSMSList_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvKhatSMSList.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvKhatSMSList.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }

        private void stkpKhatSMSListNav_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.dgvKhatSMSList.Items.Count == 0)
                    return;

                if (this.dgvKhatSMSList.SelectedIndex < 0)
                    this.dgvKhatSMSList.SelectedIndex = 0;

                string ActtionName = ((System.Windows.Controls.Button)sender).Name.ToString().Trim();
                int index1 = this.dgvKhatSMSList.SelectedIndex;
                CustomReportClasses.RptKhatianSMSList item1 = (CustomReportClasses.RptKhatianSMSList)this.dgvKhatSMSList.SelectedItem;
                switch (ActtionName)
                {
                    case "btnKhatSMSListTop":
                        index1 = 0;
                        break;
                    case "btnKhatSMSListPrev":
                        index1 = this.dgvKhatSMSList.SelectedIndex - 1;
                        if (index1 < 0)
                            index1 = 0;
                        break;
                    case "btnKhatSMSListNext":
                        index1 = this.dgvKhatSMSList.SelectedIndex + 1;
                        if (index1 >= this.dgvKhatSMSList.Items.Count)
                            index1 = this.dgvKhatSMSList.Items.Count - 1;
                        break;
                    case "btnKhatSMSListBottom":
                        index1 = this.dgvKhatSMSList.Items.Count - 1;
                        break;
                }
                this.dgvKhatSMSList.SelectedIndex = index1;
                CustomReportClasses.RptKhatianSMSList item21 = (CustomReportClasses.RptKhatianSMSList)this.dgvKhatSMSList.Items[index1];
                this.dgvKhatSMSList.ScrollIntoView(item21);

            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-18: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private void chkAlldgvKhatSMSList_Click(object sender, RoutedEventArgs e)
        {
            this.dgvKhatSMSList.ItemsSource = null;
            int MarkVal1 = (((System.Windows.Controls.CheckBox)sender).IsChecked == true ? 1 : 0);

            int sl1 = 1;
            foreach (var item in this.KhatianSMSTransList1)
            {
                item.mark1 = 0;

                item.mark1 = MarkVal1;
                sl1++;
            }
            this.dgvKhatSMSList.ItemsSource = this.KhatianSMSTransList1;
            this.dgvKhatSMSList.Items.Refresh();
        }

        private void btnFindKhat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string khtnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtFindKhat.Text.Trim());
                string ekhtnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtFindEKhat.Text.Trim());
                string ownerNam1 = this.txtFindOwner.Text.Trim();
                this.txtFindKhat.Text = "";
                this.txtFindEKhat.Text = "";
                int index1 = 0;// this.dgvKhatList.SelectedIndex;
                if (khtnum1.Length > 0)
                {
                    foreach (var item in this.KhatianTransList1)
                    {
                        if (item.khtnum.Trim() == khtnum1)
                            break;
                        index1++;
                    }
                }
                else if (ekhtnum1.Length > 0)
                {
                    foreach (var item in this.KhatianTransList1)
                    {
                        if (item.ekhtnum.Trim() == ekhtnum1)
                            break;
                        index1++;
                    }
                }
                else if (ownerNam1.Length > 0)
                {
                    if (this.dgvKhatList.SelectedItem == null)
                        this.dgvKhatList.SelectedIndex = 0;

                    index1 = this.dgvKhatList.SelectedIndex;
                    for (int i = index1; i < this.KhatianTransList1.Count; i++)
                    {
                        if (this.KhatianTransList1[i].ownname.Trim().Contains(ownerNam1))
                        {
                            index1 = i;
                            break;
                        }

                    }
                }
                this.dgvKhatList.SelectedIndex = index1;

                CustomReportClasses.RptKhatianList1 item21 = (CustomReportClasses.RptKhatianList1)this.dgvKhatList.Items[index1];
                this.dgvKhatList.ScrollIntoView(item21);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Rpt-18F: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void btnSendSMS_Click(object sender, RoutedEventArgs e)
        {
            int tag1 = int.Parse("0" + ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Tag.ToString());           

            var list1 = this.KhatianSMSTransList1.FindAll(x => x.mark1 == 1).ToList();
            foreach (var item in list1)
            {
                string pnNo1 = item.phone01.Trim();
                string msgbody1a = CustomFunctions.RemoveExtraSpaces(item.smstxt.Trim());

                // For Testing -- 26-Apr-2022 Temporary setup for demonestration
                //{
                //    // Zso Dhaka : 01715345380, Momin Sir : 01740583591, Rubel : 01819610755, Shuvo : 01927825079
                //    pnNo1 = this.txtFindSMSOwner.Text.Trim();
                //    msgbody1a = "Sample SMS for Trial\n\n" + msgbody1a;
                //}

                pnNo1 = CustomFunctions.UnicodeNumBan2Eng(pnNo1);
                string msgref1a = CustomFunctions.UnicodeNumEng2Ban(item.unitcod) + ", " + item.unitnam + ", " + item.khtnumb;
                if (pnNo1.Length > 0)
                    await WpfProcessClass.UpdateShortMessageThroughAPI(msgsendto1: pnNo1, msgref1: msgref1a, msgbody1: msgbody1a);  // SMS Log Entry
            }
        }

        private void btnFindSMSKhat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string khtnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtFindSMSKhat.Text.Trim());
                string ekhtnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtFindSMSEKhat.Text.Trim());
                string ownerNam1 = this.txtFindSMSOwner.Text.Trim();
                this.txtFindSMSKhat.Text = "";
                this.txtFindSMSEKhat.Text = "";
                int index1 = 0;// this.dgvKhatList.SelectedIndex;
                if (khtnum1.Length > 0)
                {
                    foreach (var item in this.KhatianSMSTransList1)
                    {
                        if (item.khtnum.Trim() == khtnum1)
                            break;
                        index1++;
                    }
                }
                else if (ekhtnum1.Length > 0)
                {
                    foreach (var item in this.KhatianSMSTransList1)
                    {
                        if (item.ekhtnum.Trim() == ekhtnum1)
                            break;
                        index1++;
                    }
                }
                else if (ownerNam1.Length > 0)
                {
                    if (this.dgvKhatSMSList.SelectedItem == null)
                        this.dgvKhatSMSList.SelectedIndex = 0;

                    index1 = this.dgvKhatSMSList.SelectedIndex;
                    for (int i = index1; i < this.KhatianSMSTransList1.Count; i++)
                    {
                        if (this.KhatianSMSTransList1[i].ownname.Trim().Contains(ownerNam1))
                        {
                            index1 = i;
                            break;
                        }

                    }
                }
                this.dgvKhatSMSList.SelectedIndex = index1;

                CustomReportClasses.RptKhatianSMSList item21 = (CustomReportClasses.RptKhatianSMSList)this.dgvKhatSMSList.Items[index1];
                this.dgvKhatSMSList.ScrollIntoView(item21);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.SMSRpt-18F: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void btnSendEmail_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CustomReportClasses.RptKhatianSMSList item1 = (CustomReportClasses.RptKhatianSMSList)this.dgvKhatSMSList.SelectedItem;
                if (item1 == null)
                    return;

                if (item1.spltnum.Trim().Length == 0)
                    return;

                this.rpt1Email = null;
                await this.ViewPrintKhatian01(rsnum1: item1.rsnum, unitcod1: item1.unitcod, khatnum1: item1.khtnum.Trim(), rptName1: "KHATIAN", Email1: "ForEmail");
                if (this.rpt1Email == null)
                    return;

                string RenderFileName1 = "";// "TEST1.PDF";
                string PdfFileName1 = await Rdlc2FilePrint.PrintPdfFile(rpt1: this.rpt1Email, RenderFileName1: RenderFileName1, OpeFile1: false);


                // For awal@pirthe.com
                //{
                string sendFromMail = "awal@pirthe.com";// "rubel.gm@pirthe.com";
                string sendPassword = "rubel@123456"; //"rubel12345";
                string senderhost = "shared122.accountservergroup.com"; // "smtp.gmail.com"; for gmail
                int senderport = 587;
                //}

                // For rubel@zsodhaka.gov.bd // https://mail.zsodhaka.gov.bd
                //{
                //string sendFromMail = "rubel@zsodhaka.gov.bd";
                //string sendPassword = "Pirthe@321123";
                //string senderhost = "smtp.bcc.gov.bd";
                //int senderport = 587;
                //}

                string sendToMail = item1.email01.Trim();// item1.pltnum.Trim();// "hafiz6906@gmail.com"; // "hafiz@asitsl.com";//
                //Xceed.Wpf.Toolkit.MessageBox.Show("Mail Send Start =>" + sendToMail, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
                if (sendToMail.Length == 0)
                    return;

                MailMessage mm = new MailMessage(sendFromMail, sendToMail);
                mm.Subject = "খতিয়ান নং " + item1.khtnumb + " এর বিবরনী।";
                mm.Body = item1.smstxt.Trim();// "This is a test description";
                mm.IsBodyHtml = false;
                mm.Attachments.Add(new Attachment(PdfFileName1));
                //mm.Attachments.Add(new Attachment("RptKhatian0146.pdf"));// "LandSurvey1.ico"); ;//);
                //mm.Attachments.Add(new Attachment(eTest.Attachments.InputStream, fileName));

                SmtpClient smtp = new SmtpClient();
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Host = senderhost;// "shared122.accountservergroup.com";
                                       //smtp.Host = "smtp.gmail.com";
                smtp.EnableSsl = true;
                NetworkCredential NetworkCred = new NetworkCredential(sendFromMail, sendPassword);
                smtp.UseDefaultCredentials = true;
                smtp.Credentials = NetworkCred;
                smtp.Port = senderport;// 587;
                smtp.Send(mm);

                //Xceed.Wpf.Toolkit.MessageBox.Show("End of Mail Send", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
                string pnNo1 = sendToMail;
                string msgtitle = "খতিয়ান নং " + item1.khtnumb.Trim() + " ই-মেইল এর মাধ্যমে প্রেরণ সম্পন্ন হয়েছে।";
                string msgbody1a = msgtitle + " " + item1.smstxt.Trim();
                string msgref1a = CustomFunctions.UnicodeNumEng2Ban(item1.unitcod) + ", " + item1.unitnam + ", " + item1.khtnumb;
                if (pnNo1.Length > 0)
                {
                    await WpfProcessClass.UpdateShortMessageThroughAPI(msgsendto1: pnNo1, msgref1: msgref1a, msgbody1: msgbody1a);  // SMS Log Entry

                    //var pap1 = uimGen1.SetParamUpdateMobileSMSLog(CompCode: CustomBaseInfo.AppComCode, msgbyid1a: CustomBaseInfo.SignedInUserList[0].rescode,
                    //   msgses1a: CustomBaseInfo.SignedInUserList[0].sessionid, msgtrm1a: CustomBaseInfo.SignedInUserList[0].terminalid, msgsendto1a: pnNo1,
                    //   msgref1a: msgref1a, msgbody1a: msgbody1a, msgapires1a: "Email From " + sendFromMail + " to " + sendToMail, msgstatus1a: "SUCCESS");

                    //string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                    Xceed.Wpf.Toolkit.MessageBox.Show(msgtitle, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void chkChangeArea_Click(object sender, RoutedEventArgs e)
        {
            this.stkpKhatInfo.Visibility = Visibility.Collapsed;
            foreach (TabItem item in this.tabControl1.Items)
                item.Visibility = Visibility.Collapsed;
        }

        private void txtKhtNum_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}

