using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs31Wpfc00;
using Dlrs31Wpfc00.UserControls;
using Newtonsoft.Json;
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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Dlrs36Wpc05Case3031.Application
{
    /// <summary>
    /// Interaction logic for ucUserCaselog101.xaml
    /// </summary>
    public partial class ucUserCaselog101 : UserControl
    {

        private bool FrmInitialized = false;
        private string ZilaThanaMouzaName1 = "";
        private List<CustomReportClasses.ReportCaseApplication> Application00List = new List<CustomReportClasses.ReportCaseApplication>();

        private uimLscCase3031 uimLsc1 = new uimLscCase3031();
        private List<CustomClasses.UserInterfaceAuth.AppUserList> UserList1 = new List<CustomClasses.UserInterfaceAuth.AppUserList>();
        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();
        private List<CustomViewClasses.AreaListViewItem> SurveyThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> MouzaAreaList = new List<CustomViewClasses.AreaListViewItem>();

        private List<CustomViewClasses.MapSheetInfoList> MapSheetInfoList1 = new List<CustomViewClasses.MapSheetInfoList>();
        private List<CustomViewClasses.UserKhatListViewItem> UserKhatList1 = new List<CustomViewClasses.UserKhatListViewItem>();
        private List<CustomViewClasses.UserKhatListViewItem> UserKhatList1gv = new List<CustomViewClasses.UserKhatListViewItem>();
        private List<CustomViewClasses.UserKhatListViewSum> UserKhatSumList1 = new List<CustomViewClasses.UserKhatListViewSum>();
        private List<CustomViewClasses.UserKhatListViewSum> UserKhatSumList1bkp = new List<CustomViewClasses.UserKhatListViewSum>();
        private List<CustomViewClasses.MouzaCaseListViewItem> MouzaCaseListViewItem01 = new List<CustomViewClasses.MouzaCaseListViewItem>();
        private List<string> selectedA2USRIDList = new List<string>();
        private List<A2UsrAppIdCount> a2UsrIdWiseAppIdCounts = new List<A2UsrAppIdCount>();




        private uimLisGeneral uimGen1 = new uimLisGeneral();

        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();

        private string usrid1 = CustomBaseInfo.SignedInUserList[0].rescode;
        private string usrses1 = CustomBaseInfo.SignedInUserList[0].sessionid;
        private string termid1 = CustomBaseInfo.SignedInUserList[0].terminalid;
        private string sealid1 = CustomBaseInfo.SignedInUserList[0].sealid;
        private string sealdes1 = CustomBaseInfo.SignedInUserList[0].sealdesc;
        private DateTime rowtime1 = DateTime.Now;
        public ucUserCaselog101()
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

                await this.Objects_On_Init();
                //this.ActivateAuthObjects();
                //this.GetSectionInfData();
                //this.btnShowList_Click(null, null);
            }
        }
        private void PanelVisible(StackPanel _stkp1, bool _isVisible)
        {
            _stkp1.Visibility = _isVisible ? Visibility.Visible : Visibility.Collapsed;
            _stkp1.IsEnabled = _isVisible;
        }
        private async Task<bool> Objects_On_Init()
        {
            await this.GetSurveyInformation();
            this.cmbKhatStatus.SelectedIndex = 0;
            //this.cmbKhatStatus.IsEnabled = false;

            this.stkpKhatAssign.Visibility = Visibility.Collapsed;
            this.autoUserSearch.ContextMenu.Items.Clear();

           
            var pap1 = this.uimGen1.SetParamSysUserList(CustomBaseInfo.AppComCode, "%");

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.UserList1 = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.AppUserList>(JsonDs1a, "Table");

            foreach (CustomClasses.UserInterfaceAuth.AppUserList item in this.UserList1)
            {
                item.namedsg = CustomFunctions.UnicodeNumEng2Ban(item.rescode.Substring(6)) + " - " + item.namedsg.Trim() + " [" + item.signinnam.Trim() + "]";
                             
                    MenuItem mnu1 = new MenuItem { Header = item.namedsg.Trim(), Tag = item.rescode, ToolTip = item.namedsg.Trim() };
                    mnu1.Click += this.autoUserSearch_ContextMenu_MouseClick;
                    this.autoUserSearch.ContextMenu.Items.Add(mnu1);              
            }

            return await Task.FromResult(true);
        }

        private void autoUserSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            try
            {
                this.autoUserSearch.ItemsSource = this.UserList1;// WpfProcessClass.StaffList;
                this.autoUserSearch.SelectedValue = ((MenuItem)sender).Tag.ToString().Trim();
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khat.Permission-01: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                    MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }
        private async Task<bool> GetSurveyInformation()
        {
            var pap1 = this.uimLinf1.SetParamForSurveyPrimaryInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: "%");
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
            }
            else
            {
                await this.ValidateAreaSelection(tag1);
            }
        }
        private async void BtnNewNext_Click(object sender, RoutedEventArgs e)
        {
            try
            {


                if (this.autoDistSearch.SelectedValue == null || this.autoThanaSearch.SelectedValue == null || this.autoMouzaSearch.SelectedValue == null)
                {

                    // Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক মৌজা নির্বাচন করুন।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning, MessageBoxResult.OK);
                    return;
                }


                if (this.btnNewNext.Content.ToString() == "অন্য মৌজা নির্বাচন")
                {
                    this.stkpKhatAssign.Visibility = Visibility.Collapsed;
                    await this.ClearContents();
                    this.stkpKhatSelect.IsEnabled = true;
                    this.btnNewNext.Content = "খতিয়ান বন্টন";

                    return;
                }

                this.stkpKhatAssign.Visibility = Visibility.Visible;
                this.stkpKhatSelect.IsEnabled = false;
                this.btnNewNext.Content = "অন্য মৌজা নির্বাচন";

                this.ZilaThanaMouzaName1 = this.cmbRSNum.Text.Trim() + ", বিভাগ : " + this.lblDiviName.Content.ToString().Trim() + ", জেলা : " + this.autoDistSearch.Text.Trim()
                                            + ", উপজেলা/থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর খতিয়ান বন্টন প্রক্রিয়া শুরু করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry
                if (!await this.ValidateAreaSelection("ALL"))
                    return;

                if (!await this.ShowUserKhatianInfo())
                    return;

                if (!await this.ShowUserKhatianInfo01())
                    return;


            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-19aa: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                                  MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }
        private async Task<bool> ClearContents()
        {
            // this.dgvUserKhat.ItemsSource = null;
            this.dgvUserSum.ItemsSource = null;
            this.UserKhatList1.Clear();
            this.UserKhatSumList1.Clear();
            this.autoUserSearch.SelectedValue = null;
            this.lbla2UserID.Content = null;
            this.txtKhatFrom.Text = "";
            this.txtKhatTo.Text = "";
            this.txtKhatList.Text = "";
            return await Task.FromResult(true);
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
                    if (this.autoDistSearch.SelectedValue == null || this.autoThanaSearch.SelectedValue == null || this.autoMouzaSearch.SelectedValue == null)
                        return false;
                    break;
                default:
                    break;
            }

            return await Task.FromResult(true);
        }

        private void TxtBanglaOn_LostFocus(object sender, RoutedEventArgs e)
        {
            Xceed.Wpf.Toolkit.WatermarkTextBox txt1 = (Xceed.Wpf.Toolkit.WatermarkTextBox)sender;
            txt1.Tag = CustomFunctions.UnicodeNumBan2Eng(txt1.Text);
            txt1.Text = CustomFunctions.UnicodeNumEng2Ban(txt1.Tag.ToString());
        }
        private async void AutoDistSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.autoDistSearch.ContextMenu.Items.Clear();
            List<CustomViewClasses.AreaListViewItem> list1 = WpfProcessClass.DistrictAreaList.OrderBy(x => x.unitnam).ToList();
            //.FindAll(x => x.unitcod.Substring(0, 2) == div1).OrderBy(y => y.unitcod).ToList();
            // list1 = await WpfProcessClass.GetPermittedArea(list1);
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
            string dist1 = this.autoDistSearch.SelectedValue.ToString().Substring(0, 4);
            List<CustomViewClasses.AreaListViewItem> list1 = WpfProcessClass.ThanaAreaList.FindAll(x => x.unitcod.Substring(0, 4) == dist1).OrderBy(y => y.unitnam).ToList();
            //  list1 = await WpfProcessClass.GetPermittedArea(list1);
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

            string tag1 = this.autoThanaSearch.SelectedValue.ToString();

            //CustomClasses.ProcessAccessParams pap1 = uimGen1.SetParamAreaInfCodeBook(CustomBaseInfo.AppComCode, tag1.Substring(0, 6), "4");
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            var pap1 = uimLinf1.SetParamForRsMouzaInfoList(CustomBaseInfo.AppComCode, rsnum1, tag1.Substring(0, 6));
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            this.MouzaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");
            // this.MouzaAreaList = await WpfProcessClass.GetPermittedArea(this.MouzaAreaList);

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

        private async void AutoMouzaSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (this.autoMouzaSearch.SelectedValue == null)
                return;


            await this.RetriveMapInfoList();
        }


        private async void CmbRSNum_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.autoDistSearch.SelectedValue = null;
            this.autoThanaSearch.SelectedValue = null;
            this.autoMouzaSearch.SelectedValue = null;
            this.lblDiviName.Content = "";
            this.lblDiviName.Tag = "";
            this.SurveyThanaAreaList.Clear();
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            var pap1 = this.uimLinf1.SetParamForSurveyThanaInfoList(CustomBaseInfo.AppComCode, rsnum1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            this.SurveyThanaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");
        }

        private async void AutoUserSearch_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
        {
            if (string.IsNullOrEmpty(args.Pattern))
                args.CancelBinding = true;
            else
                args.DataSource = await this.GetUserListUserDesc(args.Pattern);
        }

        private async Task<ObservableCollection<CustomClasses.UserInterfaceAuth.AppUserList>> GetUserListUserDesc(string Pattern)
        {
            // match on contain (could do starts with)
            var list1 = new ObservableCollection<CustomClasses.UserInterfaceAuth.AppUserList>(
            this.UserList1.Where((x, match) => (x.rescode + x.namedsg).ToLower().Trim().Contains(Pattern.ToLower().Trim())).Take(100));
            return await Task.FromResult(list1);
        }




        private void AutoUserSearch_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            this.autoUserSearch.ContextMenu.IsOpen = true;
        }

        private void ListBoxUserList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }

        private void ListBoxUserList_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private async void BtnAddKhat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.lbla2UserID.Tag = this.autoUserSearch.SelectedValue;
                this.lbla2UserID.Content = this.autoUserSearch.SelectedText;
                string userid = this.lbla2UserID.Tag?.ToString();
                string username = this.lbla2UserID.Content?.ToString();

                if (string.IsNullOrEmpty(userid) || string.IsNullOrEmpty(username))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("ব্যবহারকারী নির্বাচন করুন।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string unitcod1 = this.autoMouzaSearch.SelectedValue?.ToString();
                string plotnumfrom = CustomFunctions.UnicodeNumBan2Eng(this.txtKhatFrom.Text.Trim());
                string plotnumto = CustomFunctions.UnicodeNumBan2Eng(this.txtKhatTo.Text.Trim());

                if (!int.TryParse(plotnumfrom, out int plotNumFromInt) || !int.TryParse(plotnumto, out int plotNumToInt))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("দাগ নম্বর সঠিকভাবে প্রদান করা হয় নাই।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                        MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }

                var existingItems = dgvUserSum1.ItemsSource as List<A2UsrAppIdCount>;
                var currentItems = existingItems != null ?
                    new List<A2UsrAppIdCount>(existingItems) :
                    new List<A2UsrAppIdCount>();

                var pap12 = uimLsc1.SetParamLscCaseApplicationList02(CompCode: CustomBaseInfo.AppComCode, unitcod1a: unitcod1, Status1a: "");
                string JsonDs2a = await WpfProcessClass.GetDlrsAppJsonData(pap12);
                this.Application00List = CustomFunctions.JsonStringToList<CustomReportClasses.ReportCaseApplication>(JsonDs2a, "Table");

                Func<int, int, int> calculateCount = (from, to) =>
                {
                    if (this.Application00List == null) return 0;

                    var filteredApplications = this.Application00List
                        .Where(x => int.TryParse(x.pltnum, out int pltnumInt) &&
                                    pltnumInt >= from &&
                                    pltnumInt <= to &&
                                    (x.aplystat == "অনুমোদিত আবেদন" || x.aplystat == "নোটিশকৃত"));

                    var statusCondition = (this.cmbKhatStatus.SelectedItem as ComboBoxItem)?.Tag?.ToString();
                    return filteredApplications.Count(x =>
                        (statusCondition == "আপত্তি স্তর" && x.lscapplid.StartsWith("OBJ")) ||
                        (statusCondition == "আপিল স্তর" && x.lscapplid.StartsWith("APL")));
                };

                foreach (var entry in currentItems.ToList())
                {
                    if (string.IsNullOrEmpty(entry.PlotRange)) continue;

                    var ranges = entry.PlotRange.Split(',')
                        .Select(r =>
                        {
                            var parts = r.Split('-').Select(int.Parse).ToArray();
                            return (start: parts[0], end: parts[1]);
                        })
                        .ToList();

                    var newRanges = new List<(int start, int end)>();
                    foreach (var range in ranges)
                    {
                        if (entry.A2USRID == userid)
                        {
                            if (plotNumToInt < range.start || plotNumFromInt > range.end)
                            {
                                newRanges.Add(range);
                            }
                        }
                        else
                        {
                            if (plotNumToInt < range.start || plotNumFromInt > range.end)
                            {
                                newRanges.Add(range);
                            }
                            else
                            {
                                if (range.start < plotNumFromInt)
                                {
                                    newRanges.Add((range.start, plotNumFromInt - 1));
                                }
                                if (range.end > plotNumToInt)
                                {
                                    newRanges.Add((plotNumToInt + 1, range.end));
                                }
                            }
                        }
                    }

                    if (entry.A2USRID == userid)
                    {
                        newRanges.Add((plotNumFromInt, plotNumToInt));
                    }

                    if (newRanges.Any())
                    {
                        newRanges = newRanges.OrderBy(r => r.start).ToList();
                        var mergedRanges = new List<(int start, int end)>();
                        var current = newRanges[0];

                        for (int i = 1; i < newRanges.Count; i++)
                        {
                            if (current.end + 1 >= newRanges[i].start)
                            {
                                current = (current.start, Math.Max(current.end, newRanges[i].end));
                            }
                            else
                            {
                                mergedRanges.Add(current);
                                current = newRanges[i];
                            }
                        }
                        mergedRanges.Add(current);

                        entry.PlotRange = string.Join(",", mergedRanges.Select(r => $"{r.start}-{r.end}"));
                        entry.ApplicationIdCount = mergedRanges.Sum(r => calculateCount(r.start, r.end));
                    }
                    else
                    {
                        currentItems.Remove(entry);
                    }
                }

                if (!currentItems.Any(x => x.A2USRID == userid))
                {
                    currentItems.Add(new A2UsrAppIdCount
                    {
                        A2USRID = userid,
                        RESDESC = username,
                        ApplicationIdCount = calculateCount(plotNumFromInt, plotNumToInt),
                        PlotRange = $"{plotNumFromInt}-{plotNumToInt}"
                    });
                }

                for (int i = 0; i < currentItems.Count; i++)
                {
                    currentItems[i].slnum = i + 1;
                }

                dgvUserSum1.ItemsSource = currentItems;
            }
            catch (Exception ex)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show($"An error occurred: {ex.Message}\n\nStack Trace: {ex.StackTrace}", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void DgvUserKhat_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }


        //private async void BtnUpdatehKhat_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        string rsnum1 = this.cmbRSNum.SelectedValue?.ToString();
        //        string unitcod1 = this.autoMouzaSearch.SelectedValue?.ToString();
        //        string usrid1 = this.usrid1;
        //        string usrses1 = this.usrses1;
        //        string termid1 = this.termid1;

        //        if (string.IsNullOrEmpty(unitcod1))
        //        {
        //            Xceed.Wpf.Toolkit.MessageBox.Show("মৌজা নির্বাচন করুন।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        //            return;
        //        }

        //        var currentItems = dgvUserSum1.ItemsSource as List<A2UsrAppIdCount>;
        //        if (currentItems == null || !currentItems.Any())
        //        {
        //            Xceed.Wpf.Toolkit.MessageBox.Show("কোন তথ্য পাওয়া যায়নি।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        //            return;
        //        }

        //        string permstg = (this.cmbKhatStatus.SelectedItem as ComboBoxItem)?.Tag?.ToString();

        //        List<string> savedA2usrid = new List<string>();

        //        foreach (var item in currentItems)
        //        {

        //            string a2usrid = item.A2USRID;
        //            string plotRange = item.PlotRange;

        //            int activestatusInt = item.IsEntryLocked ? 1 : 0;




        //            if (string.IsNullOrEmpty(a2usrid) || string.IsNullOrEmpty(plotRange))
        //            {
        //                continue;
        //            }

        //            var UserKhatList1aa = new List<CustomReportClasses.ReportCaseApplication>();
        //            var ranges = plotRange.Split(',');
        //            foreach (var range in ranges)
        //            {
        //                var plotNums = range.Split('-');
        //                if (plotNums.Length != 2) continue;

        //                if (!int.TryParse(plotNums[0], out int plotNumFromInt) || !int.TryParse(plotNums[1], out int plotNumToInt))
        //                {
        //                    continue;
        //                }

        //                var rangeApplications = this.Application00List?
        //                    .Where(x => int.TryParse(x.pltnum, out int pltnumInt) &&
        //                                pltnumInt >= plotNumFromInt &&
        //                                pltnumInt <= plotNumToInt &&
        //                                (x.aplystat == "অনুমোদিত আবেদন" || x.aplystat == "নোটিশকৃত"))
        //                    .OrderBy(y => y.pltnum)
        //                    .ToList();

        //                if (rangeApplications != null)
        //                {
        //                    UserKhatList1aa.AddRange(rangeApplications);
        //                }
        //            }

        //            if (UserKhatList1aa.Any())
        //            {
        //                if (permstg == "আপত্তি স্তর")
        //                {
        //                    UserKhatList1aa = UserKhatList1aa.Where(x => x.lscapplid.StartsWith("OBJ")).ToList();
        //                }
        //                else if (permstg == "আপিল স্তর")
        //                {
        //                    UserKhatList1aa = UserKhatList1aa.Where(x => x.lscapplid.StartsWith("APL")).ToList();
        //                }

        //                var pap1 = uimLsc1.SetParamUpdateAPPLICATIONAssignInf(
        //                    _CompCode: CustomBaseInfo.AppComCode,
        //                    _rsnum1: rsnum1,
        //                    _unitcod1: unitcod1,
        //                    _a2usrid1: a2usrid,
        //                    _permstage: permstg,
        //                    _userKhatList1: UserKhatList1aa,
        //                    _usrid1: usrid1,
        //                    _usrses1: usrses1,
        //                    _termid1: termid1,
        //                    _plotRange: plotRange,
        //                    _activestutus: activestatusInt

        //                );

        //                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1, CustomBaseInfo.AppCaseSysDbName);
        //                if (JsonDs1a == null)
        //                {
        //                    Xceed.Wpf.Toolkit.MessageBox.Show($"ব্যবহারকারী {item.RESDESC} এর জন্য রেঞ্জ {plotRange} সংরক্ষণ করা যায়নি।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        //                }
        //                else
        //                {
        //                    savedA2usrid.Add(a2usrid);
        //                }
        //            }
        //        }

        //        var papDelete = uimLsc1.SetParamDeleteRemainingData(
        //            _CompCode: CustomBaseInfo.AppComCode,
        //            _rsnum1: rsnum1,
        //            _unitcod1: unitcod1,
        //            _usrid1: usrid1,
        //            _usrses1: usrses1,
        //            _termid1: termid1,
        //            _permstg: permstg,
        //            _savedA2usrid: savedA2usrid


        //        );

        //        string JsonDsDelete = await WpfProcessClass.GetDlrsAppJsonData(papDelete, CustomBaseInfo.AppCaseSysDbName);
        //        if (JsonDsDelete == null)
        //        {
        //            Xceed.Wpf.Toolkit.MessageBox.Show("অবশিষ্ট তথ্য মুছে ফেলা যায়নি।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
        //        }

        //        if (CustomBaseInfo.AppUserLogLevel > 0)
        //            await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর খতিয়ান বন্টনের তথ্য সংরক্ষণ করা হয়েছে।", logtype1: "ZONELOG");

        //        Xceed.Wpf.Toolkit.MessageBox.Show("তথ্য সঠিকভাবে সংরক্ষণ করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
        //    }
        //    catch (Exception exp)
        //    {
        //        Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-18a: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
        //    }
        //}



        private async void BtnUpdatehKhat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Console.WriteLine("Update button clicked");


                string rsnum1 = this.cmbRSNum.SelectedValue?.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue?.ToString();
                string usrid1 = this.usrid1;
                string usrses1 = this.usrses1;
                string termid1 = this.termid1;


                if (string.IsNullOrEmpty(unitcod1))
                {
                    MessageBox.Show("মৌজা নির্বাচন করুন।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }


                var currentItems = dgvUserSum1.ItemsSource as List<A2UsrAppIdCount>;
                if (currentItems == null || !currentItems.Any())
                {
                    MessageBox.Show("কোন তথ্য পাওয়া যায়নি।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }


                string permstg = (this.cmbKhatStatus.SelectedItem as ComboBoxItem)?.Tag?.ToString();
                Console.WriteLine($"Selected permission stage: {permstg}");

                List<string> savedA2usrid = new List<string>();


                foreach (var item in currentItems)
                {
                    string a2usrid = item.A2USRID;
                    string plotRange = item.PlotRange;
                    int activestatusInt = item.IsEntryLocked ? 1 : 0;

                    Console.WriteLine($"Processing user ID: {a2usrid}, Plot Range: {plotRange}, Active Status: {activestatusInt}");

                    if (string.IsNullOrEmpty(a2usrid) || string.IsNullOrEmpty(plotRange))
                    {
                        Console.WriteLine("Skipping item due to missing a2usrid or plotRange");
                        continue;
                    }

                    var UserKhatList1aa = new List<CustomReportClasses.ReportCaseApplication>();
                    var ranges = plotRange.Split(',');

                    foreach (var range in ranges)
                    {
                        var plotNums = range.Split('-');
                        if (plotNums.Length != 2) continue;

                        if (!int.TryParse(plotNums[0], out int plotNumFromInt) || !int.TryParse(plotNums[1], out int plotNumToInt))
                        {
                            Console.WriteLine($"Invalid plot number range: {range}");
                            continue;
                        }


                        var rangeApplications = this.Application00List?.Where(x => int.TryParse(x.pltnum, out int pltnumInt) && pltnumInt >= plotNumFromInt && pltnumInt <= plotNumToInt &&
                                        (x.aplystat == "অনুমোদিত আবেদন" || x.aplystat == "নোটিশকৃত")).OrderBy(y => y.pltnum).ToList();

                        if (rangeApplications != null && rangeApplications.Any())
                        {
                            UserKhatList1aa.AddRange(rangeApplications);
                        }
                    }

                    Console.WriteLine($"Filtered applications count: {UserKhatList1aa.Count}");


                    if (UserKhatList1aa.Any())
                    {
                        if (permstg == "আপত্তি স্তর")
                        {
                            UserKhatList1aa = UserKhatList1aa.Where(x => x.lscapplid.StartsWith("OBJ")).ToList();
                        }
                        else if (permstg == "আপিল স্তর")
                        {
                            UserKhatList1aa = UserKhatList1aa.Where(x => x.lscapplid.StartsWith("APL")).ToList();
                        }
                    }

                    Console.WriteLine($"Applications after stage filter: {UserKhatList1aa.Count}");


                    if (UserKhatList1aa.Any())
                    {
                        var pap1 = uimLsc1.SetParamUpdateAPPLICATIONAssignInf(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                            _a2usrid1: a2usrid, _permstage: permstg, _userKhatList1: UserKhatList1aa, _usrid1: usrid1, _usrses1: usrses1,
                            _termid1: termid1, _plotRange: plotRange, _activestutus: activestatusInt
                        );

                        string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                        if (string.IsNullOrEmpty(JsonDs1a))
                        {
                            Console.WriteLine($"Error: Data not saved for user {item.RESDESC} with range {plotRange}");
                            MessageBox.Show($"ব্যবহারকারী {item.RESDESC} এর জন্য রেঞ্জ {plotRange} সংরক্ষণ করা যায়নি।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        else
                        {
                            savedA2usrid.Add(a2usrid);
                            Console.WriteLine($"Successfully saved data for user {a2usrid}");
                        }
                    }
                }


                var papDelete = uimLsc1.SetParamDeleteRemainingData(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _usrid1: usrid1,
                    _usrses1: usrses1, _termid1: termid1, _permstg: permstg, _savedA2usrid: savedA2usrid);

                string JsonDsDelete = await WpfProcessClass.GetDlrsAppJsonData(papDelete);
                if (string.IsNullOrEmpty(JsonDsDelete))
                {
                    Console.WriteLine("Error: Remaining data deletion failed.");
                    MessageBox.Show("অবশিষ্ট তথ্য মুছে ফেলা যায়নি।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                }


                if (CustomBaseInfo.AppUserLogLevel > 0)
                {
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর খতিয়ান বন্টনের তথ্য সংরক্ষণ করা হয়েছে।", logtype1: "ZONELOG");
                }

                MessageBox.Show("তথ্য সঠিকভাবে সংরক্ষণ করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                Console.WriteLine("Process completed successfully.");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"Exception: {exp.Message}");
                MessageBox.Show("Khatian.Inf-18a: " + exp.Message, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
            }
        }

        private async Task<bool> ShowUserKhatianInfo()
        {
            this.UserKhatList1.Clear();
            this.UserKhatSumList1bkp.Clear();
            // this.lbltotalKhat.Content = "";
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();

            if (unitcod1.Length == 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                         MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }

            var pap1 = uimLinf1.SetParamShowcasepermissionInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);
            this.MouzaCaseListViewItem01 = CustomFunctions.JsonStringToList<CustomViewClasses.MouzaCaseListViewItem>(JsonDs1a, "Table");
            var expandedMouzaCaseListViewItems = new List<CustomViewClasses.MouzaCaseListViewItem>();
            int slNumCounter = 1; // Initialize serial number counter

            foreach (var item in MouzaCaseListViewItem01)
            {
                item.ParseUserAppId();
                if (!string.IsNullOrEmpty(item.ApplicationIDs))
                {
                    var appIds = item.ApplicationIDs.Split(',');

                    foreach (var appId in appIds)
                    {
                        var fullAppId = $"{item.BaseID}{appId}";
                        var newItem = new CustomViewClasses.MouzaCaseListViewItem
                        {
                            slnum = slNumCounter++, // Assign serial number
                            COMCOD = item.COMCOD,
                            RSNUM = item.RSNUM,
                            UNITCOD = item.UNITCOD,
                            A2USRID = item.A2USRID,
                            USERAPPID = item.USERAPPID,
                            USRID = item.USRID,
                            RESDESC = item.RESDESC,
                            USRSES = item.USRSES,
                            TERMID = item.TERMID,
                            ROWID = item.ROWID,
                            ROWTIME = item.ROWTIME,
                            ApplicationIDs = fullAppId,
                            ApplicationIDssubstr = fullAppId.Length > 10 ? fullAppId.Substring(fullAppId.Length - 10) : fullAppId,

                        };
                        expandedMouzaCaseListViewItems.Add(newItem);
                    }
                }
            }


            this.MouzaCaseListViewItem01 = expandedMouzaCaseListViewItems;


            if ((this.cmbKhatStatus.SelectedItem as ComboBoxItem)?.Tag?.ToString() == "আপত্তি স্তর")
            {
                MouzaCaseListViewItem01 = MouzaCaseListViewItem01.Where(x => x.ApplicationIDs.StartsWith("OBJ")).ToList();
            }
            else
            {
                MouzaCaseListViewItem01 = MouzaCaseListViewItem01.Where(x => x.ApplicationIDs.StartsWith("APL")).ToList();
            }

            // Reassign SLNUM after filtering
            slNumCounter = 1; // Reset counter for filtered items
            foreach (var item in MouzaCaseListViewItem01)
            {
                item.slnum = slNumCounter++;
            }


            this.dgvUserSum.ItemsSource = this.MouzaCaseListViewItem01;

            return await Task.FromResult(true);

        }

        private async Task<bool> ShowUserKhatianInfo01()
        {
            this.UserKhatList1.Clear();
            this.UserKhatSumList1bkp.Clear();
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();

            if (unitcod1.Length == 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                         MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }

            var pap1 = uimLinf1.SetParamShowcasepermissionInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);


            this.MouzaCaseListViewItem01 = CustomFunctions.JsonStringToList<CustomViewClasses.MouzaCaseListViewItem>(JsonDs1a, "Table");
            var expandedMouzaCaseListViewItems = new List<CustomViewClasses.MouzaCaseListViewItem>();


            foreach (var item in MouzaCaseListViewItem01)
            {
                item.ParseUserAppId();


                if (!string.IsNullOrEmpty(item.ApplicationIDs))
                {
                    var appIds = item.ApplicationIDs.Split(',');

                    foreach (var appId in appIds)
                    {
                        var newItem = new CustomViewClasses.MouzaCaseListViewItem
                        {
                            COMCOD = item.COMCOD,
                            RSNUM = item.RSNUM,
                            UNITCOD = item.UNITCOD,
                            A2USRID = item.A2USRID,
                            USERAPPID = item.USERAPPID,
                            PlotRange = item.PlotRange,
                            USRID = item.USRID,
                            RESDESC = item.RESDESC,
                            USRSES = item.USRSES,
                            TERMID = item.TERMID,
                            ROWID = item.ROWID,
                            ROWTIME = item.ROWTIME,
                            ApplicationIDs = $"{item.BaseID}{appId}",
                            activestatus = item.activestatus
                        };
                        expandedMouzaCaseListViewItems.Add(newItem);
                    }
                }
            }

            this.MouzaCaseListViewItem01 = expandedMouzaCaseListViewItems;

            if ((this.cmbKhatStatus.SelectedItem as ComboBoxItem)?.Tag?.ToString() == "আপত্তি স্তর")
            {
                MouzaCaseListViewItem01 = MouzaCaseListViewItem01.Where(x => x.ApplicationIDs.StartsWith("OBJ")).ToList();
            }
            else
            {
                MouzaCaseListViewItem01 = MouzaCaseListViewItem01.Where(x => x.ApplicationIDs.StartsWith("APL")).ToList();

            }

            this.a2UsrIdWiseAppIdCounts = this.MouzaCaseListViewItem01
        .GroupBy(item => item.A2USRID)
        .Select(group => new A2UsrAppIdCount
        {
            A2USRID = group.Key,
            RESDESC = group.First().RESDESC,
            PlotRange = group.First().PlotRange,
            ApplicationIdCount = group.Count(),
            activestatus = group.First().activestatus == "0" ? "খোলা আছে" : "বন্ধ আছে",
            IsEntryLocked = group.First().activestatus == "0" ? false : true
        })
        .ToList();

            for (int i = 0; i < a2UsrIdWiseAppIdCounts.Count; i++)
            {
                a2UsrIdWiseAppIdCounts[i].slnum = i + 1;
            }




            this.dgvUserSum1.ItemsSource = a2UsrIdWiseAppIdCounts;

            return await Task.FromResult(true);
        }




        public class A2UsrAppIdCount : INotifyPropertyChanged
        {

            public int slnum { get; set; }
            private string _plotRange;
            // public bool IsEntryLocked { get; set; }
            public bool IsEntryLocked { get; set; }
            private int _applicationIdCount;
            public string activestatus { get; set; }
            public string A2USRID { get; set; }
            public string RESDESC { get; set; }

            public string PlotRange
            {
                get => _plotRange;
                set
                {
                    if (_plotRange != value)
                    {
                        _plotRange = value;
                        OnPropertyChanged(nameof(PlotRange));
                    }
                }
            }

            public int ApplicationIdCount
            {
                get => _applicationIdCount;
                set
                {
                    if (_applicationIdCount != value)
                    {
                        _applicationIdCount = value;
                        OnPropertyChanged(nameof(ApplicationIdCount));
                    }
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;

            protected virtual void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private void CheckBox_Click(object sender, RoutedEventArgs e)
        {
            var checkBox = sender as CheckBox;
            if (checkBox != null)
            {
                var dataGridRow = FindParent<DataGridRow>(checkBox);
                if (dataGridRow != null)
                {
                    var selectedItem = (A2UsrAppIdCount)dataGridRow.DataContext;
                    var selectedA2USRID = selectedItem.A2USRID;
                    if (checkBox.IsChecked == true)
                    {
                        if (!selectedA2USRIDList.Contains(selectedA2USRID))
                        {
                            selectedA2USRIDList.Add(selectedA2USRID);
                        }
                    }
                    else
                    {
                        if (selectedA2USRIDList.Contains(selectedA2USRID))
                        {
                            selectedA2USRIDList.Remove(selectedA2USRID);
                        }
                    }

                    int slNumCounter = 1;

                    var processedItems = MouzaCaseListViewItem01
                        .Select(item => {
                            var fullAppId = item.ApplicationIDs;
                            return new CustomViewClasses.MouzaCaseListViewItem
                            {
                                slnum = slNumCounter++,
                                COMCOD = item.COMCOD,
                                RSNUM = item.RSNUM,
                                UNITCOD = item.UNITCOD,
                                A2USRID = item.A2USRID,
                                USERAPPID = item.USERAPPID,
                                USRID = item.USRID,
                                RESDESC = item.RESDESC,
                                USRSES = item.USRSES,
                                TERMID = item.TERMID,
                                ROWID = item.ROWID,
                                ROWTIME = item.ROWTIME,
                                ApplicationIDs = fullAppId,
                                ApplicationIDssubstr = fullAppId.Length > 10 ? fullAppId.Substring(fullAppId.Length - 10) : fullAppId
                            };
                        })
                        .ToList();

                    if (selectedA2USRIDList.Count == 0)
                    {
                        dgvUserSum.ItemsSource = processedItems;
                    }
                    else
                    {
                        var filteredItems = processedItems
                            .Where(item => selectedA2USRIDList.Contains(item.A2USRID))
                            .ToList();


                        int filteredSlNumCounter = 1;
                        foreach (var item in filteredItems)
                        {
                            item.slnum = filteredSlNumCounter++;
                        }

                        dgvUserSum.ItemsSource = filteredItems;
                    }

                }
            }
        }



        private T FindParent<T>(DependencyObject child) where T : DependencyObject
        {

            if (child == null) return null;

            DependencyObject parentObject = VisualTreeHelper.GetParent(child);
            if (parentObject is T parent)
            {
                return parent;
            }
            else
            {
                return FindParent<T>(parentObject);
            }
        }

        private void dgvUserSum_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }



        private void CheckBox_LockEntry_Click(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.DataContext is A2UsrAppIdCount selectedItem)
            {

                selectedItem.IsEntryLocked = checkBox.IsChecked == true;
                int activestatus = selectedItem.IsEntryLocked ? 1 : 0;


            }
        }



    }
}
