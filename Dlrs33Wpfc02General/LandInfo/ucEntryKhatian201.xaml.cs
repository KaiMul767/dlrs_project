using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs11RptGenLib.General;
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

namespace Dlrs33Wpfc02General.LandInfo
{
    /// <summary>
    /// Interaction logic for ucEntryKhatian201.xaml
    /// </summary>
    public partial class ucEntryKhatian201 : System.Windows.Controls.UserControl
    {
        private bool FrmInitialized = false;
        private string ZilaThanaMouzaName1 = "";

        private List<CustomClasses.UserInterfaceAuth.AppUserList> UserList1 = new List<CustomClasses.UserInterfaceAuth.AppUserList>();
        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();
        private List<CustomViewClasses.AreaListViewItem> SurveyThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> MouzaAreaList = new List<CustomViewClasses.AreaListViewItem>();

        private List<CustomViewClasses.MapSheetInfoList> MapSheetInfoList1 = new List<CustomViewClasses.MapSheetInfoList>();
        private List<CustomViewClasses.UserKhatListViewItem> UserKhatList1 = new List<CustomViewClasses.UserKhatListViewItem>();
        private List<CustomViewClasses.UserKhatListViewItem> UserKhatList1gv = new List<CustomViewClasses.UserKhatListViewItem>();
        private List<CustomViewClasses.UserKhatListViewSum> UserKhatSumList1 = new List<CustomViewClasses.UserKhatListViewSum>();
        private List<CustomReportClasses.UserKhatListViewSum01> UserKhatSumList001 = new List<CustomReportClasses.UserKhatListViewSum01>();
        private List<CustomViewClasses.UserKhatListViewSum> UserKhatSumList1bkp = new List<CustomViewClasses.UserKhatListViewSum>();

        private uimLisGeneral uimGen1 = new uimLisGeneral();

        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();

        private string usrid1 = CustomBaseInfo.SignedInUserList[0].rescode;
        private string usrses1 = CustomBaseInfo.SignedInUserList[0].sessionid;
        private string termid1 = CustomBaseInfo.SignedInUserList[0].terminalid;
        private string sealid1 = CustomBaseInfo.SignedInUserList[0].sealid;
        private string sealdes1 = CustomBaseInfo.SignedInUserList[0].sealdesc;
        private DateTime rowtime1 = DateTime.Now;
        public ucEntryKhatian201()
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
                this.chkIndProgress.IsChecked = true;
                if (this.btnNewNext.Content.ToString() == "অন্য মৌজা নির্বাচন")
                {
                    this.stkpKhatAssign.Visibility = Visibility.Collapsed;
                    this.stkprint01.Visibility = Visibility.Collapsed;
                    await this.ClearContents();
                    this.stkpKhatSelect.IsEnabled = true;
                    this.btnNewNext.Content = "খতিয়ান বন্টন";

                    return;
                }
                if (!await this.ValidateAreaSelection("ALL"))
                    return;

                if (!await this.ShowUserKhatianInfo())
                    return;

                this.stkpKhatAssign.Visibility = Visibility.Visible;
                this.stkprint01.Visibility = Visibility.Visible;
                this.stkpKhatSelect.IsEnabled = false;
                this.btnNewNext.Content = "অন্য মৌজা নির্বাচন";

                this.ZilaThanaMouzaName1 = this.cmbRSNum.Text.Trim() + ", বিভাগ : " + this.lblDiviName.Content.ToString().Trim() + ", জেলা : " + this.autoDistSearch.Text.Trim()
                                            + ", উপজেলা/থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর খতিয়ান বন্টন প্রক্রিয়া শুরু করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-19aa: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                                  MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async Task<bool> ClearContents()
        {
            this.dgvUserKhat.ItemsSource = null;
            this.dgvUserSum.ItemsSource = null;
            this.UserKhatList1.Clear();
            this.UserKhatSumList1.Clear();
            this.autoUserSearch.SelectedValue = null;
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

            string tag1 = this.autoThanaSearch.SelectedValue.ToString();

            //CustomClasses.ProcessAccessParams pap1 = uimGen1.SetParamAreaInfCodeBook(CustomBaseInfo.AppComCode, tag1.Substring(0, 6), "4");
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            var pap1 = uimLinf1.SetParamForRsMouzaInfoList(CustomBaseInfo.AppComCode, rsnum1, tag1.Substring(0, 6));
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

            //string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            //string mouza1 = this.autoMouzaSearch.SelectedValue.ToString();
            //this.BuildRsSheetInformationList(rsnum1, mouza1);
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

        private void ListBoxUserList_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {

        }

        private async void BtnAddKhat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.autoUserSearch.SelectedValue == null)
                    return;

                this.dgvUserKhat.ItemsSource = null;
                //this.UserKhatList1.Clear();
                //private List<CustomViewClasses.UserKhatListViewItem> UserKhatList1 = new List<CustomViewClasses.UserKhatListViewItem>();
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();

                string uid1 = "";
                string unm1 = "";
                if (this.autoUserSearch.SelectedValue != null)
                {
                    uid1 = this.autoUserSearch.SelectedValue.ToString();
                    unm1 = this.UserList1.FindAll(x => x.rescode == uid1).ToList()[0].namedsg.Trim();// WpfProcessClass.StaffList.FindAll(x => x.rescode == uid1).ToList()[0].resdesc.Trim();
                }
                bool IsUserKhatList1Oaky1 = false;

                if (this.txtKhatList.Text.Trim().Length == 0)
                    IsUserKhatList1Oaky1 = await this.BuildUserKhatList1Opt01(rsnum1, unitcod1, khtstatus1, uid1, unm1);
                else
                    IsUserKhatList1Oaky1 = await this.BuildUserKhatList1Opt02(rsnum1, unitcod1, khtstatus1, uid1, unm1);

                if (!IsUserKhatList1Oaky1)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("তথ্য প্রদান সঠিক হয় নাই।\nপ্রদত্ত তথ্য যাঁচাই করে পুনরায় চেষ্টা করুন।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                }

                this.BtnRefreshKhat_Click(new System.Windows.Controls.Button() { Name = "btnAddShow" }, null);
                if (uid1.Length > 0)
                {
                    this.dgvUserSum.ItemsSource = null;
                    string sheetnums1 = this.txtSheets.Text.Trim();
                    var itemList1 = this.UserKhatSumList1.FindAll(x => x.useride == uid1);
                    if (itemList1.Count > 0)
                        itemList1[0].shetnums = sheetnums1;
                    this.dgvUserSum.ItemsSource = this.UserKhatSumList1;
                }
                foreach (var item1 in this.UserKhatSumList1)
                {
                    if (item1.useride == uid1)
                    {
                        this.dgvUserSum.SelectedItem = item1;
                        break;
                    }
                }

                this.DgvUserSum_MouseDoubleClick(null, null);
                //this.dgvUserKhat.ItemsSource = this.UserKhatList1;
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-18.d: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async Task<bool> BuildUserKhatList1Opt01(string rsnum1, string unitcod1, string khtstatus1, string uid1, string unm1)
        {
            var Prev_UserKhatList1 = this.UserKhatList1.CopyList();
            try
            {
                int kno1 = int.Parse("0" + CustomFunctions.UnicodeNumBan2Eng(this.txtKhatFrom.Text.Trim()));
                int kno2 = int.Parse("0" + CustomFunctions.UnicodeNumBan2Eng(this.txtKhatTo.Text.Trim()));
                int kno1m = Math.Min(kno1, kno2);
                int kno2m = Math.Max(kno1, kno2);

                string[] sheetnums1 = this.txtSheets.Text.Split(',');
                string sheetnums1a = "";
                foreach (var sht1 in sheetnums1)
                {
                    int s1 = -1;
                    bool s2 = int.TryParse("0" + CustomFunctions.UnicodeNumBan2Eng(sht1.Trim()), out s1);
                    if (s2 && s1 >= 0)
                        sheetnums1a += CustomFunctions.UnicodeNumEng2Ban(sht1.Trim()) + ", ";
                }
                sheetnums1a = sheetnums1a.Trim();
                if (sheetnums1a.Length > 3)
                    this.txtSheets.Text = sheetnums1a.Substring(0, sheetnums1a.Length - 1);

                if (kno1m == 0 && kno2m == 0)
                    return await Task.FromResult(false);

                int sl1 = this.UserKhatList1.Count() + 1;

                for (int x = kno1m; x <= kno2m; x++)
                {

                    List<CustomViewClasses.UserKhatListViewItem> itm1 = this.UserKhatList1.FindAll(y => y.khtnumes == x * 1.00m);
                    if (itm1.Count > 0)
                    {
                        itm1[0].useride = uid1;
                        itm1[0].useridb = CustomFunctions.UnicodeNumEng2Ban(uid1);
                        itm1[0].usernam = unm1;
                    }
                    else
                    {
                        CustomViewClasses.UserKhatListViewItem item1 = new CustomViewClasses.UserKhatListViewItem()
                        {
                            rsnum = rsnum1,
                            unitcod = unitcod1,
                            khtstatus = khtstatus1,
                            slnum = "", //CustomFunctions.UnicodeNumEng2Ban(sl1.ToString()),
                            khtnume = x.ToString("0000000000"),
                            khtnumb = CustomFunctions.UnicodeNumEng2Ban(x.ToString()),
                            useride = uid1,
                            useridb = CustomFunctions.UnicodeNumEng2Ban(uid1),
                            usernam = unm1,
                            khtnumes = x * 1.00m
                        };
                        this.UserKhatList1.Add(item1);
                        ++sl1;
                    }
                }
            }
            catch (Exception exp)
            {
                this.UserKhatList1.Clear();
                this.UserKhatList1 = Prev_UserKhatList1.CopyList();
                //Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-18.b: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }
        private async Task<bool> BuildUserKhatList1Opt02(string rsnum1, string unitcod1, string khtstatus1, string uid1, string unm1)
        {
            var Prev_UserKhatList1 = this.UserKhatList1.CopyList();
            try
            {
                string[] sheetnums1 = this.txtSheets.Text.Split(',');
                string sheetnums1a = "";
                foreach (var sht1 in sheetnums1)
                {
                    int s1 = -1;
                    bool s2 = int.TryParse("0" + CustomFunctions.UnicodeNumBan2Eng(sht1.Trim()), out s1);
                    if (s2 && s1 >= 0)
                        sheetnums1a += CustomFunctions.UnicodeNumEng2Ban(sht1.Trim()) + ", ";
                }
                sheetnums1a = sheetnums1a.Trim();
                if (sheetnums1a.Length > 3)
                    this.txtSheets.Text = sheetnums1a.Substring(0, sheetnums1a.Length - 1);

                string[] khtlist1 = this.txtKhatList.Text.Split(',');

                int sl1 = this.UserKhatList1.Count() + 2;
                foreach (string kht1 in khtlist1)
                {
                    int x = int.Parse("0" + CustomFunctions.UnicodeNumBan2Eng(kht1.Trim()));
                    List<CustomViewClasses.UserKhatListViewItem> itm1 = this.UserKhatList1.FindAll(y => y.khtnumes == x * 1.00m);
                    if (itm1.Count > 0)
                    {
                        itm1[0].useride = uid1;
                        itm1[0].useridb = CustomFunctions.UnicodeNumEng2Ban(uid1);
                        itm1[0].usernam = unm1;
                    }
                    else
                    {
                        CustomViewClasses.UserKhatListViewItem item1 = new CustomViewClasses.UserKhatListViewItem()
                        {
                            rsnum = rsnum1,
                            unitcod = unitcod1,
                            khtstatus = khtstatus1,
                            slnum = "", //CustomFunctions.UnicodeNumEng2Ban(sl1.ToString()),
                            khtnume = x.ToString("0000000000"),
                            khtnumb = CustomFunctions.UnicodeNumEng2Ban(x.ToString()),
                            useride = uid1,
                            useridb = CustomFunctions.UnicodeNumEng2Ban(uid1),
                            usernam = unm1,
                            khtnumes = x * 1.00m
                        };
                        this.UserKhatList1.Add(item1);
                        ++sl1;
                    }
                }
            }
            catch (Exception exp)
            {
                this.UserKhatList1.Clear();
                this.UserKhatList1 = Prev_UserKhatList1.CopyList();
                //Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-18.c: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }

        private async void BtnRefreshKhat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.lbltotalKhat.Content = "";
                this.lblEntryKhat.Content = "";
                this.lblDuesKhat.Content = "";

                this.chkIndProgress.IsChecked = true;
                var KhatEntryProgressList1 = new List<CustomViewClasses.UserKhatListViewItem>();
                if (this.chkProgress.IsChecked == true)
                {
                    string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                    string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                    string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
                    var pap1 = uimLinf1.SetParamShowKhatianEntryProgressInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1,
                        _unitcod1: unitcod1, _khtstatus1: khtstatus1);

                    string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                    if (JsonDs1a == null)
                        return;

                    KhatEntryProgressList1 = CustomFunctions.JsonStringToList<CustomViewClasses.UserKhatListViewItem>(JsonDs1a, "Table");
                }
                //-------------------            

                this.dgvUserKhat.ItemsSource = null;
                this.dgvUserSum.ItemsSource = null;
                string ShowName = ((System.Windows.Controls.Button)sender).Name;// "btnFirstShow", "btnAddShow", "btnDeleteShow", "BtnRefreshKhat"
                if (ShowName != "btnFirstShow")
                    this.UserKhatSumList1bkp = this.UserKhatSumList1.FindAll(x => x.entrylock == 1 || x.shetnums.Trim().Length > 0).CopyList();
                //this.UserList1.FindAll(x => x.rescode == uid1).ToList()[0].namedsg.Trim();//
                foreach (CustomViewClasses.UserKhatListViewItem item in this.UserKhatList1)
                {
                    string xx = "0000000000" + CustomFunctions.UnicodeNumBan2Eng(item.khtnumb.Trim());
                    string yy = xx.Substring(xx.Length - 10, 10);
                    //string khte = item.khtnume.Trim();
                    //item.khtnume = yy;
                    item.khtnumes = decimal.Parse(yy.Replace('/', '.'));
                    item.khtrmrks = "";
                    if (item.useridb.Substring(6) != item.usernam.Substring(0, 6))
                        item.usernam = item.useridb.Substring(6) + " - " + item.usernam.Trim() + " [" + item.signinnam + "]";

                    var entry1 = KhatEntryProgressList1.FindAll(x => x.khtnume.Trim() == item.khtnume.Trim());
                    if (entry1.Count > 0)
                        item.khtrmrks = entry1[0].khtrmrks;
                }

                this.UserKhatList1 = this.UserKhatList1.OrderBy(x => x.khtnumes).ToList();
                int sl1 = 1;
                foreach (CustomViewClasses.UserKhatListViewItem item in this.UserKhatList1)
                {
                    item.slnum = CustomFunctions.UnicodeNumEng2Ban(sl1.ToString()) + ".";
                    sl1++;
                }
                this.UserKhatSumList1.Clear();

                var result1 = this.UserKhatList1.GroupBy(x => new { x.useride, x.useridb, x.usernam })
                    .Select(g => new { g.Key.useride, g.Key.useridb, g.Key.usernam, khatCount = g.Count() });

                if (this.UserKhatList1.Count == 0)
                    return;

                result1 = result1.OrderBy(x => x.useride).ToList();
                sl1 = 1;
                int khatcount1 = 0;
                int EntryKhatcount1 = 0;

                foreach (var item in result1)
                {
                    CustomViewClasses.UserKhatListViewSum sum1 = new CustomViewClasses.UserKhatListViewSum()
                    {
                        slnum = CustomFunctions.UnicodeNumEng2Ban(sl1.ToString()) + ".",
                        useride = item.useride,
                        useridb = item.useridb,
                        usernam = item.usernam,
                        khtrang = "",
                        totkhtb = CustomFunctions.UnicodeNumEng2Ban(item.khatCount.ToString()),
                        entrykhtb = "",
                        dueskhtb = "",
                        shetnums = "",
                        entrylock = 0
                    };
                    if (this.chkProgress.IsChecked == true)
                    {
                        int cnt1 = this.UserKhatList1.FindAll(x => x.useride == item.useride && x.khtrmrks.Trim().Length > 0).Count();
                        sum1.entrykhtb = CustomFunctions.UnicodeNumEng2Ban(cnt1.ToString());
                        sum1.dueskhtb = CustomFunctions.UnicodeNumEng2Ban((item.khatCount - cnt1).ToString());
                        EntryKhatcount1 += cnt1;
                    }
                    khatcount1 += item.khatCount;
                    this.UserKhatSumList1.Add(sum1);
                    sl1++;
                }
                this.lbltotalKhat.Content = CustomFunctions.UnicodeNumEng2Ban(khatcount1.ToString());
                this.lblEntryKhat.Content = (EntryKhatcount1 == 0 ? "" : CustomFunctions.UnicodeNumEng2Ban(EntryKhatcount1.ToString()));
                this.lblDuesKhat.Content = (EntryKhatcount1 == 0 ? "" : CustomFunctions.UnicodeNumEng2Ban((khatcount1 - EntryKhatcount1).ToString()));

                int khtCount1 = this.UserKhatList1.Count;
                string useride1 = this.UserKhatList1[0].useride;
                string khtnum1 = this.UserKhatList1[0].khtnumb;
                string khtnum2 = "";
                for (int k = 1; k < khtCount1; k++)
                {
                    if (this.UserKhatList1[k].useride != useride1)
                    {
                        khtnum2 = khtnum1 + "-" + this.UserKhatList1[k - 1].khtnumb;
                        var UserKhatSumList2 = this.UserKhatSumList1.FindAll(x => x.useride == useride1);
                        if (UserKhatSumList2.Count > 0 && this.cmbKhatStatus.SelectedIndex < 2)
                            UserKhatSumList2[0].khtrang = (UserKhatSumList2[0].khtrang.Trim().Length > 0 ? UserKhatSumList2[0].khtrang + ", " : "") + khtnum2;
                        useride1 = this.UserKhatList1[k].useride;
                        khtnum1 = this.UserKhatList1[k].khtnumb;
                    }
                }
                khtnum2 = khtnum1 + "-" + this.UserKhatList1[khtCount1 - 1].khtnumb;
                var UserKhatSumList3 = this.UserKhatSumList1.FindAll(x => x.useride == useride1);
                if (UserKhatSumList3.Count > 0 && this.cmbKhatStatus.SelectedIndex < 2)
                    UserKhatSumList3[0].khtrang = (UserKhatSumList3[0].khtrang.Trim().Length > 0 ? UserKhatSumList3[0].khtrang + ", " : "") + khtnum2;

                foreach (var item in this.UserKhatSumList1bkp)
                {
                    var lst1 = this.UserKhatSumList1.FindAll(x => x.useride == item.useride);
                    if (lst1.Count > 0)
                    {
                        lst1[0].shetnums = CustomFunctions.UnicodeNumEng2Ban(item.shetnums.Trim());
                        lst1[0].entrylock = item.entrylock;
                    }
                }
                this.dgvUserKhat.ItemsSource = this.UserKhatList1;
                this.dgvUserSum.ItemsSource = this.UserKhatSumList1;
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-18.a: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }
        private void DgvUserKhat_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }

        private void DgvUserKhat_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvUserKhat.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvUserKhat.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }

        private void DgvUserKhat_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.DgvUserKhat_MouseDoubleClick(null, null);
        }

        private void DgvUserSum_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            this.txtSheets.Text = "";
            this.txtKhatList.Text = "";

            if (this.dgvUserSum.ItemsSource == null)
                return;

            var item1 = (CustomViewClasses.UserKhatListViewSum)this.dgvUserSum.SelectedItem;
            if (item1 == null)
                return;

            var item2 = this.UserKhatList1.FindAll(x => x.useride == item1.useride).ToList();

            if (item2 == null)
                return;

            if (this.chkIndProgress.IsChecked == true)
            {
                int x = 1;
                foreach (var item2a in item2)
                {
                    item2a.slnum = CustomFunctions.UnicodeNumEng2Ban(x.ToString()) + ".";
                    x++;
                }
                this.dgvUserKhat.ItemsSource = item2;
                this.lbla2UserID.Content = item1.usernam;
                this.lbla2UserID.Tag = item1.useride;
                this.lblSheets.Content = item1.shetnums;
                this.lblSheets.Tag = item1.shetnums;
                this.lblLocked.Content = (item1.entrylock == 1 ? "এন্ট্রি বন্ধ আছে" : "এন্ট্রি চালু আছে");
                this.lblLocked.Tag = item1.entrylock.ToString();
            }
            else
            {
                int x = 1;
                foreach (var item2a in this.UserKhatList1)
                {
                    item2a.slnum = CustomFunctions.UnicodeNumEng2Ban(x.ToString()) + ".";
                    x++;
                }
                this.dgvUserKhat.ItemsSource = this.UserKhatList1;
                this.dgvUserKhat.ScrollIntoView(item2[0]);
                this.dgvUserKhat.SelectedItem = item2[0];
                this.lbla2UserID.Content = "";
                this.lbla2UserID.Tag = "";
                this.lblSheets.Content = "";
                this.lblLocked.Content = "";
                this.lblLocked.Tag = "0";
            }
        }

        private void DgvUserSum_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvUserSum.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvUserSum.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }

        private void DgvUserSum_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.DgvUserSum_MouseDoubleClick(null, null);
        }

        private void btnKhatNav_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.dgvUserKhat.Items.Count == 0)
                    return;

                if (this.dgvUserKhat.SelectedIndex < 0)
                    this.dgvUserKhat.SelectedIndex = 0;

                //string InvMode1 = this.lblInvMode.Tag.ToString();
                string ActtionName = ((System.Windows.Controls.Button)sender).Name.ToString().Trim();
                int index1 = this.dgvUserKhat.SelectedIndex;
                CustomViewClasses.UserKhatListViewItem item1 = (CustomViewClasses.UserKhatListViewItem)this.dgvUserKhat.SelectedItem;

                //this.OrderItemList.Add(new vmEntryFrontDesk1.OrderItem()   newold = "NewRow"
                if (ActtionName == "btnKhatDelete")
                {
                    MessageBoxResult msgresult = Xceed.Wpf.Toolkit.MessageBox.Show("Are you confirm to delete item\n" + this.UserKhatList1[index1].khtnumb,
                                        CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
                    if (msgresult != MessageBoxResult.Yes)
                        return;

                    this.dgvUserKhat.ItemsSource = null;
                    foreach (var item2 in this.UserKhatList1)
                    {
                        if (item1.khtnume == item2.khtnume && item1.useride == item2.useride)
                        {
                            this.UserKhatList1.Remove(item2);
                            break;
                        }
                    }

                    //this.UserKhatList1 = this.UserKhatList1.FindAll(x => x.khtnume != item1.khtnume && x.useride == item1.useride).CopyList();
                    //this.UserKhatList1.RemoveAt(index1);
                    this.DgvUserSum_MouseDoubleClick(null, null);

                    ////this.dgvUserKhat.ItemsSource = this.UserKhatList1;

                    ////if (this.UserKhatList1.Count > 0)
                    ////{
                    ////    this.dgvUserKhat.SelectedIndex = (this.UserKhatList1.Count <= index1 ? this.UserKhatList1.Count - 1 : index1);
                    ////}
                    return;
                }
                switch (ActtionName)
                {
                    case "btnKhatTop":
                        index1 = 0;
                        break;
                    case "btnKhatPrev":
                        index1 = this.dgvUserKhat.SelectedIndex - 1;
                        if (index1 < 0)
                            index1 = 0;
                        break;
                    case "btnKhatNext":
                        index1 = this.dgvUserKhat.SelectedIndex + 1;
                        if (index1 >= this.dgvUserKhat.Items.Count)
                            index1 = this.dgvUserKhat.Items.Count - 1;
                        break;
                    case "btnKhatBottom":
                        index1 = this.dgvUserKhat.Items.Count - 1;
                        break;
                }
                this.dgvUserKhat.SelectedIndex = index1;

                CustomViewClasses.UserKhatListViewItem item21 = (CustomViewClasses.UserKhatListViewItem)this.dgvUserKhat.Items[index1];
                this.dgvUserKhat.ScrollIntoView(item21);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-18: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void BtnUpdatehKhat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
                string a2user1 = this.lbla2UserID.Tag.ToString();
                string sheetnums1 = CustomFunctions.UnicodeNumBan2Eng(this.lblSheets.Tag.ToString().Trim());
                string entrylock1 = this.lblLocked.Tag.ToString();
                if (unitcod1.Length == 0 || a2user1.Length == 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                        MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }

                var UserKhatList1a = this.UserKhatList1.FindAll(x => x.useride == a2user1).OrderBy(y => y.khtnume).ToList().CopyList();

                var pap1 = uimLinf1.SetParamUpdateKhatAssignInf(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                    _khtstatus1: khtstatus1, _a2usrid1: a2user1, _userKhatList1: UserKhatList1a, _shetnums1: sheetnums1, _entrylock1: entrylock1, _usrid1: this.usrid1,
                    _usrses1: this.usrses1, _termid1: this.termid1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return;

                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর খতিয়ান বন্টনের তথ্য সংরক্ষণ করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry

                Xceed.Wpf.Toolkit.MessageBox.Show("তথ্য সঠিকভাবে সংরক্ষণ করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-18a: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async Task<bool> ShowUserKhatianInfo()
        {
            this.UserKhatList1.Clear();
            this.UserKhatSumList1bkp.Clear();
            this.lbltotalKhat.Content = "";
            this.txtSheets.Text = "";
            this.txtKhatList.Text = "";
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
            if (unitcod1.Length == 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                         MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }

            var pap1 = uimLinf1.SetParamShowUserKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _khtstatus1: khtstatus1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.UserKhatList1 = CustomFunctions.JsonStringToList<CustomViewClasses.UserKhatListViewItem>(JsonDs1a, "Table");
            this.UserKhatSumList1bkp = CustomFunctions.JsonStringToList<CustomViewClasses.UserKhatListViewSum>(JsonDs1a, "Table1");

            if (this.UserKhatList1.Count > 0)
                this.BtnRefreshKhat_Click(new System.Windows.Controls.Button() { Name = "btnFirstShow" }, null);
            return await Task.FromResult(true);
        }

        private void BtnDeleteKhat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MessageBoxResult msgresult = Xceed.Wpf.Toolkit.MessageBox.Show("Are you confirm to delete items between the given range\n",
                                           CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
                if (msgresult != MessageBoxResult.Yes)
                    return;

                this.dgvUserKhat.ItemsSource = null;

                if (this.txtKhatList.Text.Trim().Length > 0)
                {
                    string[] khtlist1 = this.txtKhatList.Text.Trim().Split(',');
                    foreach (var kht1 in khtlist1)
                    {
                        decimal khtNum1 = decimal.Parse(CustomFunctions.UnicodeNumBan2Eng(kht1.Trim()));
                        this.UserKhatList1 = this.UserKhatList1.FindAll(x => x.khtnumes != khtNum1).ToList();
                    }
                }
                else
                {
                    string startnum = CustomFunctions.UnicodeNumBan2Eng(this.txtKhatFrom.Text.Trim());
                    string endnum = CustomFunctions.UnicodeNumBan2Eng(this.txtKhatTo.Text.Trim());
                    if (startnum.Length == 0 || endnum.Length == 0)
                        return;



                    decimal minNum1 = Math.Min(decimal.Parse(startnum), decimal.Parse(endnum));
                    decimal maxNum1 = Math.Max(decimal.Parse(startnum), decimal.Parse(endnum));
                    this.UserKhatList1 = this.UserKhatList1.FindAll(x => !(x.khtnumes >= minNum1 && x.khtnumes <= maxNum1)).ToList();
                }
                if (this.UserKhatList1.Count > 0)
                {
                    this.dgvUserKhat.ItemsSource = this.UserKhatList1;
                    this.dgvUserKhat.SelectedIndex = 0;
                }

                this.BtnRefreshKhat_Click(new System.Windows.Controls.Button() { Name = "btnDeleteShow" }, null);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-28: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private void chkIndProgress_Click(object sender, RoutedEventArgs e)
        {
            this.DgvUserSum_MouseDoubleClick(null, null);
        }

        private async void btnRptGenerate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var KhatEntryProgressList1 = new List<CustomViewClasses.UserKhatListViewItem>();
                string rsnum1 = this.cmbRSNum.SelectedValue?.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue?.ToString();
                string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem)?.Content.ToString().Trim();

                if (string.IsNullOrEmpty(rsnum1) || string.IsNullOrEmpty(unitcod1) || string.IsNullOrEmpty(khtstatus1))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("Please select all required parameters.", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var pap1 = uimLinf1.SetParamShowKhatianEntryProgressInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _khtstatus1: khtstatus1);

                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("No data retrieved from the server.", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                KhatEntryProgressList1 = CustomFunctions.JsonStringToList<CustomViewClasses.UserKhatListViewItem>(JsonDs1a, "Table");

                this.UserKhatSumList001 = this.UserKhatSumList1
                    .Select(item => new CustomReportClasses.UserKhatListViewSum01
                    {
                        // Map properties explicitly
                        slnum = item.slnum,
                        useride = item.useride,
                        useridb = item.useridb,
                        usernam = item.usernam,
                        khtrang = item.khtrang,
                        totkhtb = item.totkhtb,
                        entrykhtb = item.entrykhtb,
                        dueskhtb = item.dueskhtb,
                        shetnums = item.shetnums,
                        entrylock = item.entrylock,

                    })
                    .ToList();

                // list3[0].RptParVal7 = khtstatus1;
                // this.UserKhatSumList1;
                List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);
                list3[0].RptParVal4 = this.autoDistSearch.SelectedText.Substring(this.autoDistSearch.SelectedText.IndexOf('-') + 1).Trim();
                list3[0].RptParVal5 = this.autoThanaSearch.SelectedText.Substring(this.autoThanaSearch.SelectedText.IndexOf('-') + 1).Trim();
                list3[0].RptParVal6 = this.autoMouzaSearch.SelectedText.Substring(this.autoMouzaSearch.SelectedText.IndexOf('-') + 1).Trim();
                list3[0].RptParVal7 = this.autoMouzaSearch.SelectedText.Substring(0, this.autoMouzaSearch.SelectedText.IndexOf('-')).Trim();
                list3[0].RptParVal8 = khtstatus1;

                LocalReport rpt1 = await GeneralReportSetup.GetLocalReport("General.RptOfficerKhtEntryCount", this.UserKhatSumList001, null, list3);
                string WindowTitle1 = list3[0].RptParVal1;
                string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
                string RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));
                await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode);

                //await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: "WindowTitle1", RptDisplayMode: "PrintLayout");

                Xceed.Wpf.Toolkit.MessageBox.Show("Report generation successful.", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Error during report generation: " + exp.Message, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void lblSheets_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            string sheetnums1a = this.lblSheets.Content.ToString().Trim();
            if (sheetnums1a.Length > 0)
                this.txtSheets.Text = this.lblSheets.Content.ToString();
        }

        private void txtSheets_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            string sheetnums1a = this.txtSheets.Text.Trim();
            if (!sheetnums1a.Contains("-"))
                return;

            string[] sheetnums1 = CustomFunctions.UnicodeNumBan2Eng(sheetnums1a).Split('-');
            if (sheetnums1.Length < 2)
                return;

            string sheetnums2 = "";
            int sl1 = -1;
           bool TrySl1 = int.TryParse(sheetnums1[0], out sl1);
            int sl2 = -1;
            bool TrySl2 = int.TryParse(sheetnums1[1], out sl2);
            for (int sl1a = sl1; sl1a <= sl2; sl1a++)
            {
                sheetnums2 += CustomFunctions.UnicodeNumEng2Ban(sl1a.ToString("000")) + ",";
            }
            sheetnums2 = sheetnums2.Trim();
            if (sheetnums2.Length > 3)
                this.txtSheets.Text = sheetnums2.Substring(0, sheetnums2.Length - 1);
        }
    }
}
