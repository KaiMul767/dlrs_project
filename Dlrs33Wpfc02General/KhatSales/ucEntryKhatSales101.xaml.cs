using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs12RptKhatianLib.LandInfo;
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

namespace Dlrs33Wpfc02General.KhatSales
{
    /// <summary>
    /// Interaction logic for ucEntryKhatSales101.xaml
    /// </summary>
    public partial class ucEntryKhatSales101 : System.Windows.Controls.UserControl
    {
        private bool FrmInitialized = false;
        private string ZilaThanaMouzaName1 = "";
        private List<CustomReportClasses.RptKhatianList1> KhatianTransList1 = new List<CustomReportClasses.RptKhatianList1>();
        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();

        private List<CustomViewClasses.AreaListViewItem> SurveyThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> MouzaAreaList = new List<CustomViewClasses.AreaListViewItem>();

        private List<CustomViewClasses.UserKhatListViewItem> UserKhatList1 = new List<CustomViewClasses.UserKhatListViewItem>();
        private List<CustomViewClasses.MapSheetInfoList> MapSheetInfoList1 = new List<CustomViewClasses.MapSheetInfoList>();

        private List<CustomReportClasses.RptSalesToken1> SalesTokenList1 = new List<CustomReportClasses.RptSalesToken1>();

        private string usrid1 = CustomBaseInfo.SignedInUserList[0].rescode;
        private string usrses1 = CustomBaseInfo.SignedInUserList[0].sessionid;
        private string termid1 = CustomBaseInfo.SignedInUserList[0].terminalid;
        private string sealid1 = CustomBaseInfo.SignedInUserList[0].sealid;
        private string sealdes1 = CustomBaseInfo.SignedInUserList[0].sealdesc;
        private DateTime rowtime1 = DateTime.Now;

        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();

        private List<CustomReportClasses.RptKhtSearch01b> KhatSearchList1b = new List<CustomReportClasses.RptKhtSearch01b>();
        private List<CustomReportClasses.RptKhtSearch01c> KhatSearchList1c = new List<CustomReportClasses.RptKhtSearch01c>();
        public ucEntryKhatSales101()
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
        private async Task<bool> ActivateAuthObjects()
        {
            //if (CustomBaseInfo.SignedInUserAuthList.Find(x => x.uicode == "WPF_frmEntryKhatian101_btnKhatListDelete") == null)
            //    this.btnKhatListDelete.Visibility = Visibility.Collapsed;

            //if (CustomBaseInfo.SignedInUserAuthList.Find(x => x.uicode == "WPF_frmEntryKhatian101_chkSpecialEdit") == null)
            //    this.stkpSpecialEdit.Visibility = Visibility.Collapsed;

            //if (this.stkpSpecialEdit.Visibility == Visibility.Visible && !(this.EntryEditStep1 == 2 || this.EntryEditStep1 == 5))
            //    this.stkpSpecialEdit.Visibility = Visibility.Collapsed;
            return await Task.FromResult(true);
        }
        private async Task<bool> Objects_On_Init()
        {
            this.xctk_dtpFrom.Value = DateTime.Today;
            this.xctk_dtpTo.Value = DateTime.Today;
            this.stkpKhatList.Visibility = Visibility.Collapsed;
            this.btnGenerate.IsEnabled = false;
            await this.GetSurveyInformation();
            //this.cmbKhatStatus.IsEnabled = false;
            this.cmbLanTypeFilter.Items.Clear();
            this.cmbLanTypeFilter.Items.Add(new ComboBoxItem() { Content = "", Tag = "00" });
            foreach (CustomViewClasses.LandTypeListViewItem item in WpfProcessClass.LandTypeCategoryList)
                this.cmbLanTypeFilter.Items.Add(new ComboBoxItem() { Content = item.ltdesc, Tag = item.ltcode });
            this.stkpThana.Visibility = Visibility.Visible;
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
            return await Task.FromResult(true);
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

        private void CmbKhatStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.cmbKhatStatus.Foreground = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Foreground;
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


        private async void BtnNewNext_Click(object sender, RoutedEventArgs e)
        {
            if (this.btnNewNext.Content.ToString() == "অন্য তালিকা")
            {

                this.btnNewNext.Content = "তালিকা দেখাও";
                this.stkpKhatList.Visibility = Visibility.Collapsed;
                this.txtKhtNum.IsEnabled = true;
                return;
            }
            await this.ShowKhatianList();
            this.stkpKhatList.Visibility = Visibility.Visible;
            this.btnNewNext.Content = "অন্য তালিকা";
            this.txtKhtNum.IsEnabled = false;
        }

        private async Task<bool> ShowKhatianList()
        {
            if (this.autoMouzaSearch.SelectedValue == null)
                return await Task.FromResult(false);

            this.dgvKhatList.ItemsSource = null;
            this.KhatianTransList1.Clear();

            await this.GetKhatianTransactionList();
            if (this.KhatianTransList1.Count > 0)
                this.dgvKhatList.ItemsSource = this.KhatianTransList1;

            this.ZilaThanaMouzaName1 = this.cmbRSNum.Text.Trim() + ", বিভাগ : " + this.lblDiviName.Content.ToString().Trim() + ", জেলা : " + this.autoDistSearch.Text.Trim()
                                        + ", উপজেলা/থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

            return await Task.FromResult(true);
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
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = "";
            if (this.autoMouzaSearch.SelectedValue != null)
                unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();

            string shetnum1 = "";
            if (this.autoSheetSearch.SelectedValue != null)
                shetnum1 = this.autoSheetSearch.SelectedValue.ToString();

            if (unitcod1.Length == 0)
                return await Task.FromResult(false);

            string lantype1 = ((ComboBoxItem)(this.cmbLanTypeFilter.SelectedItem)).Tag.ToString();
            lantype1 = (lantype1 == "00" ? "%" : lantype1);

            string khtstatus1 = "%";
            if (CustomBaseInfo.AppUserLogLevel > 0)
                await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর খতিয়ানসমূহের তালিকা দৃশ্য/প্রিন্ট করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry

            var pap1 = this.uimLinf1.SetParamShowKhatianTransList(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                _shetnum1: shetnum1, _lantype1: lantype1, _khtstatus1: khtstatus1);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.KhatianTransList1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatianList1>(JsonDs1a, "Table");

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
                //    this.lblThanaCode.Content = AppCustomFunctions.UnicodeNumEng2Ban(list1[0].unitcod.Substring(6, 3));
                //    this.lblReSaNum.Content = AppCustomFunctions.UnicodeNumEng2Ban(list1[0].resanum.Trim());
                //}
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

            //AppCustomClasses.ProcessAccessParams pap1 = uimGen1.SetParamAreaInfCodeBook(CustomBaseInfo.AppComCode, tag1.Substring(0, 6), "4");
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

        private async void AutoMouzaSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (this.autoMouzaSearch.SelectedValue == null)
                return;

            await this.RetriveMapInfoList();
            await this.RetriveUserKhatianPermissionInfo();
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
        private async Task<bool> RetriveUserKhatianPermissionInfo()
        {
            try
            {
                foreach (var item in this.MapSheetInfoList1)
                    item.mapref = "Active";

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
                this.cmbUsrKhat.ItemsSource = this.UserKhatList1;
                if (this.UserKhatList1.Count == 0)
                    await Task.FromResult(false);

                DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
                if (ds1.Tables[1].Rows.Count == 0)
                    return await Task.FromResult(false);

                foreach (var item in this.MapSheetInfoList1)
                    item.mapref = "Inactive";

                string[] sheets1 = ds1.Tables[1].Rows[0]["shetnums"].ToString().Split(',');
                foreach (string sheet1 in sheets1)
                {
                    string sht1 = sheet1.Trim();
                    var sheetList1 = this.MapSheetInfoList1.FindAll(x => x.shetnum.Trim() == sht1);
                    if (sheetList1.Count > 0)
                        sheetList1[0].mapref = "Active";
                }
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-5a: " + exp.Message.ToString(), CustomBaseInfo.AppTitle,
                    MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
        }
        private void CmbUsrKhat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.cmbUsrKhat.SelectedItem == null)
                return;

            CustomViewClasses.UserKhatListViewItem item1 = (CustomViewClasses.UserKhatListViewItem)this.cmbUsrKhat.SelectedItem;
            this.txtKhtNum.Text = item1.khtnumb.Trim();
            this.txtKhtNum.Tag = item1.khtnume.Trim();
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
                bool isEnabled1 = (sht1.mapref.Trim() == "Active" ? true : false);
                MenuItem mnui1 = new MenuItem()
                {
                    Header = sht1.shetdesc.Trim(),
                    Tag = sht1.shetnum,
                    Uid = unitcod1,
                    CommandParameter = rsnum1,
                    IsEnabled = isEnabled1,
                    FontWeight = (isEnabled1 ? FontWeights.Bold : FontWeights.Normal)
                };
                mnui1.Click += autoSheetSearch_ContextMenu_MouseClick;
                this.autoSheetSearch.ContextMenu.Items.Add(mnui1);
            }
            this.AutoAreaSearch_MouseDoubleClick(sender, null);
        }
        private void autoSheetSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            string rsnum1 = ((MenuItem)sender).CommandParameter.ToString();
            string unitcod1 = ((MenuItem)sender).Uid.ToString();
            this.autoSheetSearch.ItemsSource = this.MapSheetInfoList1.FindAll(x => x.unitcod == unitcod1 && x.rsnum == rsnum1).ToList();
            this.autoSheetSearch.SelectedValue = ((MenuItem)sender).Tag.ToString();
            this.autoSheetSearch.ToolTip = ((MenuItem)sender).Header.ToString().Trim();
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

            this.txtKhtSalesNote.Text = "";
            CustomReportClasses.RptKhatianList1 item1 = (CustomReportClasses.RptKhatianList1)this.dgvKhatList.SelectedItem;
            string rsnum1 = item1.rsnum.Trim();
            string unitcod1 = item1.unitcod.Trim();
            string khatnum1 = item1.khtnum.Trim();
            string rptName1 = "KHATIAN";
            this.lblLanType1.Content = item1.ltname.Trim();
            this.lblSheetNo1.Content = item1.shetnumb.Trim();
            this.lblKhatNo1.Content = CustomFunctions.UnicodeNumEng2Ban(khatnum1);

            this.txtKhtNum.Text = CustomFunctions.UnicodeNumEng2Ban(khatnum1);
            string _01rsnum1a = rsnum1;// this.cmbRSNum.SelectedValue.ToString();
            string _02unitcod1a = unitcod1;// this.autoDistSearch.SelectedValue.ToString().Substring(0, 4);

            //if (this.autoThanaSearch.SelectedValue != null)
            //    _02unitcod1a = this.autoThanaSearch.SelectedValue.ToString().Substring(0, 6);

            //if (this.autoMouzaSearch.SelectedValue != null)
            //    _02unitcod1a = this.autoMouzaSearch.SelectedValue.ToString();

            string _03khatnum1a = khatnum1;// AppCustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());

            _03khatnum1a = (_03khatnum1a.Length == 0 ? "%" : _03khatnum1a);

            string _04khtstatus1a = "";// ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
            _04khtstatus1a = (_04khtstatus1a.Length == 0 ? "%" : _04khtstatus1a);
            string _05owner1a = "";// this.txtOwnerName.Text.Trim();
            string _06father1a = "";// this.txtFatherName.Text.Trim();
            string _07mother1a = "";// this.txtMotherName.Text.Trim();
            string _08spouse1a = "";// this.txtSpouseName.Text.Trim();
            string _09nid1a = "";// AppCustomFunctions.UnicodeNumBan2Eng(this.txtNationalIDNum.Text.Trim());
            string _10breg1a = "";// AppCustomFunctions.UnicodeNumBan2Eng(this.txtBirthRegNum.Text.Trim());
            string _11addr1a = "";// this.txtAddress.Text.Trim();
            string _12dagno1a = "";// AppCustomFunctions.UnicodeNumBan2Eng(this.txtPltNum.Text.Trim());
            _12dagno1a = (_12dagno1a.Length == 0 ? "%" : _12dagno1a);
            string _13skhatnum1a = "";// this.txtSKhtNum.Text.Trim();
            string _14sdagno1a = "";// this.txtSPltNum.Text.Trim();
            string _15csdagno1a = "";// this.txtCPltNum.Text.Trim();
            string _16ltcode1a = "00";// ((ComboBoxItem)this.cmbLanType.SelectedItem).Tag.ToString().Trim();
            _16ltcode1a = (_16ltcode1a == "00" ? "%" : _16ltcode1a);

            string _17phone01a = "";// this.txtPhoneNum.Text.Trim();
            string _18email01a = "";// this.txtEmailID.Text.Trim();
            /*
             string _01rsnum1, string _02unitcod1 = "XXXXXX", string _03khatnum1 = "%",
            string _04khtstatus1 = "%", string _05owner1 = "%", string _06father1 = "%", string _07mother1 = "%", string _08spouse1 = "%", string _09nid1 = "%", 
            string _10breg1 = "%", string _11addr1 = "%", string _12dagno1 = "%", string _13skhatnum1 = "%", string _14sdagno1 = "%", string _15csdagno1 = "%"
            string _16ltcode1 = "%"           @Desc16 = Land Type (ltcode)
             */
            //this.btnGenerate.IsEnabled = false;
            this.dgvOwner.ItemsSource = null;
            this.dgvPlot.ItemsSource = null;

            var pap1 = uimLinf1.SetParamSearchKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _01rsnum1: _01rsnum1a, _02unitcod1: _02unitcod1a,
                       _03khatnum1: _03khatnum1a, _04khtstatus1: _04khtstatus1a, _05owner1: _05owner1a, _06father1: _06father1a, _07mother1: _07mother1a,
                       _08spouse1: _08spouse1a, _09nid1: _09nid1a, _10breg1: _10breg1a, _11addr1: _11addr1a, _12dagno1: _12dagno1a, _13skhatnum1: _13skhatnum1a,
                       _14sdagno1: _14sdagno1a, _15csdagno1: _15csdagno1a, _16ltcode1: _16ltcode1a, _17phone01a: _17phone01a, _18email01a: _18email01a,
                       ReqSource1: "PRIVATE"); // "PUBLIC" -- Changed on 15-May-2025  Hafiz

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            var KhatSearchList1a = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01a>(JsonDs1a, "Table");
            this.KhatSearchList1b = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01b>(JsonDs1a, "Table1");
            this.KhatSearchList1c = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01c>(JsonDs1a, "Table2");

            if (KhatSearchList1a.Count == 0 || this.KhatSearchList1b.Count == 0 || this.KhatSearchList1c.Count == 0)
                return;

            string rmrks1 = KhatSearchList1a[0].kremark.Trim();
            this.txtbKhtRmrk.Text = Regex.Replace(rmrks1, @"\r\n?|\n", ", ");
            this.txtbKhtRmrk.ToolTip = rmrks1;

            this.dgvOwner.ItemsSource = this.KhatSearchList1b;
            this.dgvPlot.ItemsSource = this.KhatSearchList1c;
            this.btnGenerate.IsEnabled = (this.KhatSearchList1b.Count > 0);
            this.chkPrintToken.IsChecked = (this.KhatSearchList1b.Count > 0);
            this.cmbSalesTyper.SelectedIndex = 0;
            this.udSalesQty.Value = 1;
            // await this.ViewPrintKhatian01(rsnum1, unitcod1, khatnum1, rptName1);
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
        private void btnFindKhat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string khtnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtFindKhat.Text.Trim());
                string ownerNam1 = this.txtFindOwner.Text.Trim();
                this.txtFindKhat.Text = "";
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
                this.DgvKhatList_MouseDoubleClick(null, null);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-18F: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }
        private void btnKhatListNav_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.dgvKhatList.Items.Count == 0)
                    return;

                if (this.dgvKhatList.SelectedIndex < 0)
                    this.dgvKhatList.SelectedIndex = 0;

                //string InvMode1 = this.lblInvMode.Tag.ToString();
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

        private async Task<bool> ViewPrintKhatian01(string rsnum1 = "XXXXXX", string unitcod1 = "XXXXXXXXX", string khatnum1 = "", string rptName1 = "", string Email1 = "")
        {
            string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);
            if (CustomBaseInfo.AppUserLogLevel > 0)
                await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + (rptName1 == "DRAFTKHATIAN" ? "খসড়া" : "পূর্ণাঙ্গ") + " খতিয়ান নম্বর - " + khatnum1b + " দৃশ্য/মুদ্রণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry

            LocalReport rpt1 = null;
            string WindowTitle1 = "";
            CustomClasses.DlrsApiAccParms pap1 = null;
            DataSet ds1 = null;
            string JsonDs1a = "";
            switch (rptName1)
            {
                case "KHATIAN":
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

                    string QrCodeStr1 = list2[0].rsname + ", " + list3[0].RptParVal1 + ", জে. এল: " + list2[0].jlnum.Trim() + ", " + list2[0].mouzades.Trim() + " মৌজা, "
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
                    //            "তাং- " + AppCustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[4].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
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
                    WindowTitle1 = list3[0].RptParVal1;
                    break;
            }
            if (rpt1 == null)
                return await Task.FromResult(false);

            string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
            if (pout1 == "DP")
            {
                RdlcDirectPrint DirectPrint1 = new RdlcDirectPrint();
                await DirectPrint1.PrintReport(rpt1, PrinterName: "");
                //DirectPrint1.PrintReport(rpt1, PrinterName: "PRNCASH");
                DirectPrint1.Dispose();
            }
            else
            {
                string RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));
                await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode);
            }
            return await Task.FromResult(true);
        }

        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
            string rptName1 = "KHATIAN"; // ((ComboBoxItem)this.cmbRptName.SelectedItem).Tag.ToString();
            //string rptUid1 = "KHATIAN"; // ((ComboBoxItem)this.cmbRptName.SelectedItem).Uid.ToString();
            //string rsnum1 = "XXXXXX", string unitcod1 = "XXXXXXXXX", string khatnum1 = "", string rptName1 = "KHATIAN")
            await this.ViewPrintKhatian01(rsnum1, unitcod1, khatnum1, rptName1);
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

        private async void btnUpdateSalesToken_Click(object sender, RoutedEventArgs e)
        {
            string rsnum1 = "";
            if (this.cmbRSNum.SelectedValue != null)
                rsnum1 = this.cmbRSNum.SelectedValue.ToString();

            string unitcod1 = "000000000";
            if (this.autoMouzaSearch.SelectedValue != null)
                unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();

            string khatnum1 = "";
            if (this.txtKhtNum.Text.Trim().Length > 0 && this.cmbSalesTyper.SelectedIndex == 0)
                khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());

            string salqty1 = "0" + this.udSalesQty.Value.ToString();
            string salamt1 = "0" + this.udSalesAmount.Value.ToString();
            string salrmrk1 = this.cmbSalesTyper.Text.Trim() + (khatnum1.Length > 0 ? ", খতিয়ান নং- " + khatnum1 + ", শীট নং- " + this.lblSheetNo1.Content.ToString()
                                + ", মৌজা : " + this.autoMouzaSearch.Text.Trim() : "")
                              + (this.txtKhtSalesNote.Text.Trim().Length > 0 ? ", " + this.txtKhtSalesNote.Text.Trim() : "");

            var pap1 = this.uimLinf1.SetParamForUpdateSalesToken(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                _khtnum1: khatnum1, _salqty1: salqty1, _salamt1: salamt1, _salrmrk1: salrmrk1, _usrid1: this.usrid1, _usrses1: this.usrses1, _termid1: this.termid1);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);

            string tkn1 = ds1.Tables[0].Rows[0]["tokennum"].ToString();
            string tktime1 = Convert.ToDateTime(ds1.Tables[0].Rows[0]["rowtime"]).ToString("dd-MMM-yyyy hh:mm tt");
            this.chkPrintToken.IsChecked = false;
            this.lblTokenNum1.Content = CustomFunctions.UnicodeNumEng2Ban(Convert.ToInt64(tkn1.Substring(16)).ToString());
            this.lblTokenNum1.Tag = tkn1;
            this.lblTokenTime1.Content = CustomFunctions.DateToBangla(tktime1);
            this.lblTokenTime1.Tag = tktime1;
        }

        private async void btnPrintToken_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //string _CompCode, string _rsnum1, string _unitcod1, string _token1,
                //string _saldat1, string _saldat2, string _salstatus1 = "ACTIVE"
                string rsnum1 = "";
                if (this.cmbRSNum.SelectedValue != null)
                    rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = "000000000";
                if (this.autoMouzaSearch.SelectedValue != null)
                    unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                unitcod1 = unitcod1.Substring(0, 6) + "%";
                string token1 = this.lblTokenNum1.Tag.ToString().Trim();
                if (token1.Length == 0)
                    return;

                string saldat1 = this.lblTokenTime1.Tag.ToString();
                string saldat2 = this.lblTokenTime1.Tag.ToString();
                string salstatus1 = "ACTIVE";
                var pap1 = this.uimLinf1.SetParamForRetriveSalesTokenList(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                _token1: token1, _saldat1: saldat1, _saldat2: saldat2, _salstatus1: salstatus1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

                List<CustomReportClasses.RptSalesToken1> list1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptSalesToken1>(JsonDs1a, "Table");

                string pout1 = "DP";// "PP";// ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
                List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo();
                list3[0].RptCompName = "ভূমি রেকর্ড ও জরিপ অধিদপ্তর";
                list3[0].RptParVal1 = "খতিয়ান/ম্যাপ বিক্রয় রশিদ";
                list3[0].RptParVal2 = CustomFunctions.DateToBangla(list1[0].tokendat.ToString("dd-MMM-yyyy hh:mm tt"));// this.lblTokenTime1.Content.ToString();
                list3[0].RptParVal3 = this.termid1 + ", " + CustomBaseInfo.SignedInUserList[0].signinnam + ", " + this.usrses1 + ", " + list1[0].ServerTime.ToString("dd-MMM-yyyy hh:mm tt");
                string WindowTitle1 = "Token Print Window";
                LocalReport rpt1 = await LandInfoReportSetup.GetLocalReport("LandInfo.RptSalesToken1", list1, null, list3);

                if (pout1 == "DP")
                {
                    RdlcDirectPrint DirectPrint1 = new RdlcDirectPrint();
                    //DirectPrint1.PrintReport(rpt1, PrinterName: "");
                    await DirectPrint1.PrintReport(rpt1, PrinterName: "PRNCASH");
                    DirectPrint1.Dispose();
                }
                else
                {
                    string RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));
                    await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode, RptZoomMode: ZoomMode.Percent, RptZoomPercent: 150);
                }
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-28F: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void btnTokenList_Click(object sender, RoutedEventArgs e)
        {
            this.dgvSales.ItemsSource = null;
            string rsnum1 = "";
            if (this.cmbRSNum.SelectedValue != null)
                rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = "000000000";
            if (this.autoMouzaSearch.SelectedValue != null)
                unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();

            unitcod1 = unitcod1.Substring(0, 6) + "%";
            string token1 = "%";
            string saldat1 = this.xctk_dtpFrom.Text.Trim(); // DateTime.Today.ToString("dd-MMM-yyyy");
            string saldat2 = this.xctk_dtpTo.Text.Trim();   // DateTime.Today.ToString("dd-MMM-yyyy"); 
            string salstatus1 = "ACTIVE";
            var pap1 = this.uimLinf1.SetParamForRetriveSalesTokenList(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
            _token1: token1, _saldat1: saldat1, _saldat2: saldat2, _salstatus1: salstatus1);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            this.SalesTokenList1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptSalesToken1>(JsonDs1a, "Table");
            this.SalesTokenList1 = this.SalesTokenList1.OrderByDescending(x => x.tokennum).ToList();

            foreach (var item in this.SalesTokenList1)
            {
                item.usrses = item.tokennum.Substring(7);
                item.termid = CustomFunctions.DateToBangla(item.tokendat.ToString("dd-MMM-yyyy hh:mm tt"));
            }

            this.dgvSales.ItemsSource = this.SalesTokenList1;
            int totalQty = this.SalesTokenList1.Sum(x => x.tokenpcs);
            decimal totalAmt = this.SalesTokenList1.Sum(x => x.tnetam);
            this.lblTotalQty.Content = totalQty.ToString("00");
            this.lblTotalAmt.Content = totalAmt.ToString("#,##0.00");
        }

        private void dgvSales_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvSales.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvSales.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }
        private void dgvSales_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.dgvSales_MouseDoubleClick(sender, null);
        }
        private void dgvSales_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.dgvSales.ItemsSource == null)
                return;

            if (this.dgvSales.SelectedItem == null)
                return;

            CustomReportClasses.RptSalesToken1 item1 = (CustomReportClasses.RptSalesToken1)this.dgvSales.SelectedItem;

            this.lblTokenNum1.Content = CustomFunctions.UnicodeNumEng2Ban(Convert.ToInt64(item1.tokennum.Substring(16)).ToString());
            this.lblTokenNum1.Tag = item1.tokennum;
            this.lblTokenTime1.Content = CustomFunctions.DateToBangla(item1.tokendat.ToString("dd-MMM-yyyy hh:mm tt"));
            this.lblTokenTime1.Tag = item1.tokendat.ToString("dd-MMM-yyyy hh:mm tt");
        }
        private void udSalesQty_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (this.udSalesAmount == null)
                return;

            int Qty1 = (this.udSalesQty.Value == null ? 0 : int.Parse(this.udSalesQty.Value.ToString()));
            this.udSalesAmount.Value = Qty1 * 100;
        }
    }
}
