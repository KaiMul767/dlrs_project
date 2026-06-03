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
using System.Text.Json;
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
using System.Xml.Linq;

namespace Dlrs33Wpfc02General.LandInfo
{
    /// <summary>
    /// Interaction logic for ucRptKhatian103.xaml
    /// </summary>
    public partial class ucRptKhatian103 : System.Windows.Controls.UserControl
    {
        private bool FrmInitialized = false;
        private string ZilaThanaMouzaName1 = "";

        private List<CustomReportClasses.RptKhatianList1> KhatianTransList1 = new List<CustomReportClasses.RptKhatianList1>();
        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();
        private List<CustomViewClasses.AreaListViewItem> SurveyThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> MouzaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.MapSheetInfoList> MapSheetInfoList1 = new List<CustomViewClasses.MapSheetInfoList>();
        private List<CustomViewClasses.UserKhatListViewItem> UserKhatList1 = new List<CustomViewClasses.UserKhatListViewItem>();

        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();

        private string usrid1 = CustomBaseInfo.SignedInUserList[0].rescode;
        private string usrses1 = CustomBaseInfo.SignedInUserList[0].sessionid;
        private string termid1 = CustomBaseInfo.SignedInUserList[0].terminalid;
        private string sealid1 = CustomBaseInfo.SignedInUserList[0].sealid;
        private string sealdes1 = CustomBaseInfo.SignedInUserList[0].sealdesc;

        public ucRptKhatian103()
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
            //if (CustomBaseInfo.SignedInUserAuthList.Find(x => x.uicode == "WPF_frmEntryKhatian101_chkSpecialEdit") == null)
            //    this.stkpSpecialEdit.Visibility = Visibility.Collapsed;

            //if (this.stkpSpecialEdit.Visibility == Visibility.Visible && this.EntryEditStep1 != 2)
            //    this.stkpSpecialEdit.Visibility = Visibility.Collapsed;
            return await Task.FromResult(true);
        }
        private async Task<bool> Objects_On_Init()
        {
            this.chkChangeArea.IsChecked = true;
            this.stkpKhatInfo.Visibility = Visibility.Collapsed;
            await this.GetSurveyInformation();
            return await Task.FromResult(true);
        }
        private async Task<bool> GetSurveyInformation()
        {
            var pap1 = this.uimLinf1.SetParamForSurveyPrimaryInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: "%");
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

        private async Task<bool> CleanAllContentsInfo()
        {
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
            var pap1 = uimLinf1.SetParamForSurveyThanaInfoList(CustomBaseInfo.AppComCode, rsnum1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            this.SurveyThanaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");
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

        private async void AutoMouzaSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (this.autoMouzaSearch.SelectedValue == null)
                return;

            //string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            //string mouza1 = this.autoMouzaSearch.SelectedValue.ToString();
            //this.BuildRsSheetInformationList(rsnum1, mouza1);
            //await this.RetriveMapInfoList();

            await this.RetriveUserKhatianPermissionInfo();
        }

        private async Task<bool> RetriveUserKhatianPermissionInfo()
        {
            try
            {
                this.UserKhatList1.Clear();
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                if (this.autoMouzaSearch.SelectedValue == null)
                    return await Task.FromResult(false);

                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
                List<CustomViewClasses.AreaListViewItem> mouzaStat1 = this.MouzaAreaList.FindAll(x => x.unitcod == unitcod1).ToList();
                if (mouzaStat1.Count <= 0)
                    return await Task.FromResult(false);

                var pap1 = this.uimLinf1.SetParamShowUserKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _khtstatus1: khtstatus1, _userid1: this.usrid1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);

                this.UserKhatList1 = CustomFunctions.JsonStringToList<CustomViewClasses.UserKhatListViewItem>(JsonDs1a, "Table");
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-19a: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                                                MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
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
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-5t: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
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
            try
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
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-19b: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                                   MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }
        private void autoSheetSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            string rsnum1 = ((MenuItem)sender).CommandParameter.ToString();
            string unitcod1 = ((MenuItem)sender).Uid.ToString();
            this.autoSheetSearch.ItemsSource = this.MapSheetInfoList1.FindAll(x => x.unitcod == unitcod1 && x.rsnum == rsnum1).ToList();
            this.autoSheetSearch.SelectedValue = ((MenuItem)sender).Tag.ToString();
            this.autoSheetSearch.ToolTip = ((MenuItem)sender).Header.ToString().Trim();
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
                string rptUid1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Uid.ToString();

                if (rptName1 == "KHATLIST")
                {
                    this.dgvKhatList.ItemsSource = null;
                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর খতিয়ানের সূচী দৃশ্য/মুদ্রণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry
                    await this.GetKhatianTransactionList(rptUid1);

                    if (this.KhatianTransList1.Count == 0)
                        return;

                    //this.GetKhatianSubmitStatus();
                    this.dgvKhatList.ItemsSource = this.KhatianTransList1;
                    this.tabKhatList.Visibility = Visibility.Visible;
                    this.tabControl1.SelectedIndex = 0;
                }
                this.chkChangeArea.IsChecked = false;
                this.stkpKhatInfo.Visibility = Visibility.Visible;
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Rpt-8aF: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async Task<bool> GetKhatianTransactionList(string rptUid1)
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

            string lantype1 = "00";// ((ComboBoxItem)(this.cmbLanType.SelectedItem)).Tag.ToString();
            lantype1 = (lantype1 == "00" ? "%" : lantype1);

            string khtstatus1 = ((ComboBoxItem)(this.cmbKhatStatus.SelectedItem)).Content.ToString().Trim();
            khtstatus1 = (khtstatus1.Length == 0 ? "%" : khtstatus1);

            var pap1 = this.uimLinf1.SetParamShowGazettedKhatianList(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _shetnum1: shetnum1, _submit1: rptUid1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.KhatianTransList1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatianList1>(JsonDs1a, "Table");
            if (this.KhatianTransList1.Count == 0)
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

        private void GetKhatianSubmitStatus()
        {
            try
            {
                foreach (var item in this.KhatianTransList1)
                {
                    item.comcod = "True";
                    item.khtstatusp = "হস্তান্তরযোগ্য খতিয়ান";
                    item.rowtime = "";
                    item.signinnam = "";
                }
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Rpt-8ak: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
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
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Rpt-18Fh: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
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
                string RptDisplayMode = "PrintLayout";
                if (pout1 != "SS")
                    RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));

                if (pout1.Contains("PDF"))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("সার্ভিসটি বর্তমান বন্ধ আছে, ধন্যবাদ", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                    return await Task.FromResult(false);
                }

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
                            this.tabControl1.SelectedIndex = 1;
                            //return;
                        }
                        if (ViewPrint1 == "PP")
                        {
                            pap1 = this.uimLinf1.SetParamPrintKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _khatnum1: khatnum1, _printtype1: "STANDARD");
                            JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                            if (JsonDs1a == null)
                                return await Task.FromResult(false);
                            ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
                            List<CustomReportClasses.RptKhatian1a> list1 = ds1.Tables[0].DataTableToList<CustomReportClasses.RptKhatian1a>().ToList();
                            List<CustomReportClasses.RptKhatian1b> list2 = ds1.Tables[1].DataTableToList<CustomReportClasses.RptKhatian1b>().ToList();
                            list1 = await WpfProcessClass.ResetKhatRemark(list1);
                            if (list1 == null)
                                return await Task.FromResult(false);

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

                            QrCodeStr1 = list2[0].rsname + ", " + list3[0].RptParVal1 + ", জে. এল: " + list2[0].jlnum.Trim() + ", " + list2[0].mouzades.Trim() + " মৌজা, "
                                               + list2[0].thanades.Trim() + ", " + list2[0].distdes.Trim()
                                               + ", মোট জমি: " + list2[0].tkpltarea1.Trim() + (list2[0].tkpltarea1.Trim().Length > 0 ? " একর " : "")
                                               + list2[0].tkpltarea2.Trim() + " অযুতাংশ";

                           
                            if (ds1.Tables[2].Rows.Count > 0)
                            {
                                //list3[0].RptParVal3 = ds1.Tables[2].Rows[0]["usrname"].ToString().Trim();
                                list3[0].RptParVal3 = ds1.Tables[2].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                                list3[0].RptParVal3 = list3[0].RptParVal3 + (list3[0].RptParVal3.Length < 40 ? "\n" : ", ") +
                                    "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[2].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                            }                        

                            if (ds1.Tables[3].Rows.Count > 0)
                            {
                                //list3[0].RptParVal4 = ds1.Tables[3].Rows[0]["usrname"].ToString().Trim();
                                list3[0].RptParVal4 = ds1.Tables[3].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                                list3[0].RptParVal4 = list3[0].RptParVal4 + (list3[0].RptParVal4.Length < 40 ? "\n" : ", ") +
                                    "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[3].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));

                            }

                            if (ds1.Tables[4].Rows.Count > 0 && ds1.Tables[2].Rows.Count == 0 && ds1.Tables[3].Rows.Count == 0 && list2[0].khtstatus.Contains("তসদিক স্তর"))
                            {
                                //list3[0].RptParVal4 = ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                                list3[0].RptParVal4 = ds1.Tables[4].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                                list3[0].RptParVal4 = list3[0].RptParVal4 + (list3[0].RptParVal4.Length < 40 ? "\n" : ", ") +
                                        "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[4].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                            }

                            if (list2[0].khtnum.Trim() != list2[0].ekhtnum.Trim())
                            {
                                list3[0].RptParVal5 = "(বুঝারত খতিয়ান নং - " + list2[0].ekhtnum.Trim() + ")";
                            }

                            if (ds1.Tables[5].Rows.Count > 0)
                            {
                                //list3[0].RptParVal6 = ds1.Tables[5].Rows[0]["usrname"].ToString().Trim();
                                list3[0].RptParVal6 = ds1.Tables[5].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                                list3[0].RptParVal6 = list3[0].RptParVal6 + (list3[0].RptParVal6.Length < 40 ? "\n" : ", ") +
                                    "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[5].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                            }

                            if (ds1.Tables[4].Rows.Count > 0 && ds1.Tables[2].Rows.Count == 0 && ds1.Tables[3].Rows.Count == 0 && ds1.Tables[5].Rows.Count == 0 && list2[0].khtstatus.Contains("আপত্তি স্তর"))
                            {
                                //list3[0].RptParVal6 = ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                                list3[0].RptParVal6 = ds1.Tables[4].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                                list3[0].RptParVal6 = list3[0].RptParVal6 + (list3[0].RptParVal6.Length < 40 ? "\n" : ", ") +
                                        "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[4].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                            }

                            if (ds1.Tables[6].Rows.Count > 0)
                            {
                                //list3[0].RptParVal7 = ds1.Tables[6].Rows[0]["usrname"].ToString().Trim();
                                list3[0].RptParVal7 = ds1.Tables[6].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                                list3[0].RptParVal7 = list3[0].RptParVal7 + (list3[0].RptParVal7.Length < 40 ? "\n" : ", ") +
                                    "তাং-" + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[6].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                            }
                            if (ds1.Tables[7].Rows.Count > 0)
                            {
                                //list3[0].RptParVal8 = ds1.Tables[7].Rows[0]["usrname"].ToString().Trim();
                                list3[0].RptParVal8 = ds1.Tables[7].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                                list3[0].RptParVal8 = list3[0].RptParVal8 + (list3[0].RptParVal8.Length < 40 ? "\n" : ", ") +
                                    "তাং-" + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[7].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                            }

                            if (ds1.Tables[4].Rows.Count > 0 && ds1.Tables[2].Rows.Count == 0 && ds1.Tables[3].Rows.Count == 0 && ds1.Tables[5].Rows.Count == 0 &&
                                ds1.Tables[6].Rows.Count == 0 && list2[0].khtstatus.Contains("আপিল স্তর"))
                            {
                                //list3[0].RptParVal7 = ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                                list3[0].RptParVal7 = ds1.Tables[4].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");
                                list3[0].RptParVal7 = list3[0].RptParVal7 + (list3[0].RptParVal7.Length < 40 ? "\n" : ", ") +
                                        "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[4].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                            }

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

                                //--------------- 20-Aug-2025 ----------
                                var pap0 = uimLinf1.SetParamForSignature(unitcod1);
                                string JsonDs12a = await WpfProcessClass.GetDlrsAppJsonData(pap0);
                                string sealdesc1 = string.Empty;
                                string sgBase64 = string.Empty;   // declare here at method level

                                if (!string.IsNullOrEmpty(JsonDs12a))
                                {
                                    using var doc = JsonDocument.Parse(JsonDs12a);
                                    var root = doc.RootElement;

                                    if (root.TryGetProperty("Table", out JsonElement tableArray) && tableArray.GetArrayLength() > 0)
                                    {
                                        var table = tableArray[0];

                                        string resginfXml = table.GetProperty("resginf").GetString() ?? "";
                                        sealdesc1 = table.GetProperty("sealdesc").GetString() ?? "";

                                        if (!string.IsNullOrEmpty(resginfXml))
                                        {
                                            var xml = XDocument.Parse(resginfXml);
                                            string sgValue = xml.Root?.Element("tbl1")?.Element("SG")?.Value;

                                            if (!string.IsNullOrEmpty(sgValue))
                                                sgBase64 = sgValue;   // assign, not declare
                                        }
                                    }
                                }
                                list3[0].RptParVal6 = sgBase64;
                                list3[0].RptParVal7 = sealdesc1;
                            }

                            list2[0].resanum = WpfProcessClass.QRCodeImageToString(QrCodeStr1);

                            // চূড়ান্ত প্রকাশনা সম্পাদিত
                            //string rptname1 = "LandInfo.RptKhatian01" + (list3[0].RptParVal2 == "চূড়ান্ত প্রকাশনা সম্পাদিত" ? "f" : ""); //dwc
                            string rptname1 = "LandInfo.RptKhatian01" + (list3[0].RptParVal2 == "চূড়ান্ত প্রকাশনা সম্পাদিত" ? "fq" : "dw"); //dwc // fq

                            rpt1 = await LandInfoReportSetup.GetLocalReport(rptname1, list1, list2, list3);
                            // Testing 
                            if (rpt1 == null)
                                return await Task.FromResult(false);
                            WindowTitle1 = list3[0].RptParVal1;
                            await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode, ShowExportButton1: false);
                        }
                        break;
                }
                return await Task.FromResult(true);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Rpt-8ah: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
        }

        private void DgvKhatList_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.DgvKhatList_MouseDoubleClick(sender, null);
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
                if (sl1 >= minVal1 && sl1 <= maxVal1 && item.comcod == "True")
                    item.mark1 = MarkVal1;
                sl1++;
            }
            this.dgvKhatList.ItemsSource = this.KhatianTransList1;
            this.dgvKhatList.Items.Refresh();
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
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-18t: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private void chkChangeArea_Click(object sender, RoutedEventArgs e)
        {
            this.stkpKhatInfo.Visibility = Visibility.Collapsed;
        }

        private async void btnSubmitKhatian_Click(object sender, RoutedEventArgs e)
        {
            this.chkSubmitKhatian.IsChecked = false;
            this.dgvKhatList.ItemsSource = this.KhatianTransList1;
            string UsrSeal1 = (CustomBaseInfo.SignedInUserList[0].sealdesc.Trim().Length == 0 ?
                            CustomBaseInfo.SignedInUserList[0].username.Trim() : CustomBaseInfo.SignedInUserList[0].sealdesc.Trim());
            UsrSeal1 = UsrSeal1.Replace("\r", "").Trim().Replace("\n", ", ");
            await WpfProcessClass.GetAppVersionInfo();
            string TimeStr1 = CustomBaseInfo.AppVersionList[0].server_time.ToString("dd-MMM-yyyy hh:mm:ss tt");

            foreach (var item in this.KhatianTransList1)
            {
                if (item.mark1 == 1 && item.khtstatusp == "হস্তান্তরযোগ্য খতিয়ান")
                {
                    await this.UpdateKhatianHanover(item);
                    item.khtstatusp = "হস্তান্তরিত খতিয়ান";
                    item.rowtime = TimeStr1;
                    item.signinnam = UsrSeal1;
                    item.comcod = "False";
                }
                item.mark1 = 0;
            }
            this.dgvKhatList.Items.Refresh();
            //this.dgvKhatList.ItemsSource = this.KhatianTransList1;
        }

        private async Task<bool> UpdateKhatianHanover(CustomReportClasses.RptKhatianList1 item1)
        {
            try
            {
                // string _CompCode, string _rsnum1, string _unitcod1, string _khtnum1, string _userid1, string _sealid1, string _userses1, string _termid1
                var pap1 = this.uimLinf1.SetParamForUpdateKhatianHandover(
                    _CompCode: CustomBaseInfo.AppComCode, _rsnum1: item1.rsnum, _unitcod1: item1.unitcod, _khtnum1: item1.khtnum.Trim(),
                    _userid1: CustomBaseInfo.SignedInUserList[0].rescode, _sealid1: CustomBaseInfo.SignedInUserList[0].sealid,
                    _userses1: CustomBaseInfo.SignedInUserList[0].sessionid, _termid1: CustomBaseInfo.SignedInUserList[0].terminalid);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);

                return await Task.FromResult(true);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Rpt-8ak: " + exp.Message.ToString(), CustomBaseInfo.AppTitle,
                    MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
        }
    }
}
