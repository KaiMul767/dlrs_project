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
    /// Interaction logic for ucRptKhatian102.xaml
    /// </summary>
    public partial class ucRptKhatian102 : System.Windows.Controls.UserControl
    {
        private bool FrmInitialized = false;

        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();
        private List<CustomViewClasses.AreaListViewItem> SurveyThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> MouzaAreaList = new List<CustomViewClasses.AreaListViewItem>();

        private List<CustomReportClasses.RptKhtSearch01a> KhatSearchList1a = new List<CustomReportClasses.RptKhtSearch01a>();
        private List<CustomReportClasses.RptKhtSearch01b> KhatSearchList1b = new List<CustomReportClasses.RptKhtSearch01b>();
        private List<CustomReportClasses.RptKhtSearch01c> KhatSearchList1c = new List<CustomReportClasses.RptKhtSearch01c>();

        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();
        public ucRptKhatian102()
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

        private async Task<bool> Objects_On_Init()
        {
            await this.GetSurveyInformation();
            this.cmbLanType.Items.Clear();
            this.cmbLanType.Items.Add(new ComboBoxItem() { Content = "", Tag = "00" });
            foreach (CustomViewClasses.LandTypeListViewItem item in WpfProcessClass.LandTypeCategoryList)
                this.cmbLanType.Items.Add(new ComboBoxItem() { Content = item.ltdesc, Tag = item.ltcode });

            // this.stkpPrint.Visibility = Visibility.Hidden;
            return await Task.FromResult(true);
        }

        private async Task<bool> ActivateAuthObjects()
        {
            if (CustomBaseInfo.SignedInUserAuthList.Find(x => x.uicode == "WPF_frmReportKhatian102_btnGenerate") == null)
            {
                //this.cmbRptName.IsEnabled = false;
                //this.cmbOutputOption.SelectedIndex = 2;
                //this.cmbOutputOption.IsEnabled = false;
                //this.btnGenerate.Visibility = Visibility.Hidden;
                this.stkpPrint.Visibility = Visibility.Hidden;
            }
            return await Task.FromResult(true);
        }

        private async Task<bool> CleanAllContentsInfo()
        {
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
        private async void CmbRSNum_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.autoDistSearch.SelectedValue = null;
            this.autoThanaSearch.SelectedValue = null;
            this.autoMouzaSearch.SelectedValue = null;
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

        private void autoSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            string uid1 = ((MenuItem)sender).Uid.ToString();
            AutoComplete auc1 = (uid1 == "District" ? this.autoDistSearch : (uid1 == "Thana" ? this.autoThanaSearch : this.autoMouzaSearch));

            auc1.ItemsSource = (uid1 == "District" ? WpfProcessClass.DistrictAreaList : (uid1 == "Thana" ? WpfProcessClass.ThanaAreaList : this.MouzaAreaList));
            auc1.SelectedValue = ((MenuItem)sender).Tag.ToString().Trim();
            auc1.ToolTip = ((MenuItem)sender).Header.ToString().Trim();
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
            if (!isValid)
            {
                this.txtKhtNum.Text = "";
            }

            return await Task.FromResult(true);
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
            else
            {
                await this.ValidateAreaSelection(tag1);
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

        private void TxtBanglaOn_LostFocus(object sender, RoutedEventArgs e)
        {
            Xceed.Wpf.Toolkit.WatermarkTextBox txt1 = (Xceed.Wpf.Toolkit.WatermarkTextBox)sender;
            txt1.Tag = CustomFunctions.UnicodeNumBan2Eng(txt1.Text);
            txt1.Text = CustomFunctions.UnicodeNumEng2Ban(txt1.Tag.ToString());
        }

        private async void BtnFindResult_Click(object sender, RoutedEventArgs e)
        {
            if (this.autoDistSearch.SelectedValue == null)
                return;

            string _01rsnum1a = this.cmbRSNum.SelectedValue.ToString();
            string _02unitcod1a = this.autoDistSearch.SelectedValue.ToString().Substring(0, 4);

            if (this.autoThanaSearch.SelectedValue != null)
                _02unitcod1a = this.autoThanaSearch.SelectedValue.ToString().Substring(0, 6);

            if (this.autoMouzaSearch.SelectedValue != null)
                _02unitcod1a = this.autoMouzaSearch.SelectedValue.ToString();

            string _03khatnum1a = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
            _03khatnum1a = (_03khatnum1a.Length == 0 ? "%" : _03khatnum1a);
            string _04khtstatus1a = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
            _04khtstatus1a = (_04khtstatus1a.Length == 0 ? "%" : _04khtstatus1a);
            string _05owner1a = this.txtOwnerName.Text.Trim();
            string _06father1a = this.txtFatherName.Text.Trim();
            string _07mother1a = this.txtMotherName.Text.Trim();
            string _08spouse1a = this.txtSpouseName.Text.Trim();
            string _09nid1a = CustomFunctions.UnicodeNumBan2Eng(this.txtNationalIDNum.Text.Trim());
            string _10breg1a = CustomFunctions.UnicodeNumBan2Eng(this.txtBirthRegNum.Text.Trim());
            string _11addr1a = this.txtAddress.Text.Trim();
            string _12dagno1a = CustomFunctions.UnicodeNumBan2Eng(this.txtPltNum.Text.Trim());
            _12dagno1a = (_12dagno1a.Length == 0 ? "%" : _12dagno1a);
            string _13skhatnum1a = this.txtSKhtNum.Text.Trim();
            string _14sdagno1a = this.txtSPltNum.Text.Trim();
            string _15csdagno1a = this.txtCPltNum.Text.Trim();
            string _16ltcode1a = ((ComboBoxItem)this.cmbLanType.SelectedItem).Tag.ToString().Trim();
            _16ltcode1a = (_16ltcode1a == "00" ? "%" : _16ltcode1a);

            string _17phone01a = this.txtPhoneNum.Text.Trim();
            string _18email01a = this.txtEmailId.Text.Trim();
            /*
             string _01rsnum1, string _02unitcod1 = "XXXXXX", string _03khatnum1 = "%",
            string _04khtstatus1 = "%", string _05owner1 = "%", string _06father1 = "%", string _07mother1 = "%", string _08spouse1 = "%", string _09nid1 = "%", 
            string _10breg1 = "%", string _11addr1 = "%", string _12dagno1 = "%", string _13skhatnum1 = "%", string _14sdagno1 = "%", string _15csdagno1 = "%"
            string _16ltcode1 = "%"           @Desc16 = Land Type (ltcode)
             */
            var pap1 = uimLinf1.SetParamSearchKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _01rsnum1: _01rsnum1a, _02unitcod1: _02unitcod1a,
                        _03khatnum1: _03khatnum1a, _04khtstatus1: _04khtstatus1a, _05owner1: _05owner1a, _06father1: _06father1a, _07mother1: _07mother1a,
                        _08spouse1: _08spouse1a, _09nid1: _09nid1a, _10breg1: _10breg1a, _11addr1: _11addr1a, _12dagno1: _12dagno1a, _13skhatnum1: _13skhatnum1a,
             _14sdagno1: _14sdagno1a, _15csdagno1: _15csdagno1a, _16ltcode1: _16ltcode1a, _17phone01a: _17phone01a, _18email01a: _18email01a);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            this.KhatSearchList1a = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01a>(JsonDs1a, "Table");
            this.KhatSearchList1b = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01b>(JsonDs1a, "Table1");
            this.KhatSearchList1c = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01c>(JsonDs1a, "Table2");

            this.dgvKhatList.ItemsSource = this.KhatSearchList1a;
            this.dgvOwner.ItemsSource = this.KhatSearchList1b;
            this.dgvPlot.ItemsSource = this.KhatSearchList1c;
        }

        private void DgvKhat_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {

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
            if (this.dgvKhatList.ItemsSource == null)
                return;

            if (this.dgvKhatList.SelectedItem == null)
                return;

            CustomReportClasses.RptKhtSearch01a item1 = (CustomReportClasses.RptKhtSearch01a)this.dgvKhatList.SelectedItem;
            string rsnum1 = item1.rsnum.Trim();
            string unitcod1 = item1.unitcod.Trim();
            string khatnum1 = item1.khtnum.Trim();
            await this.ShowOwnerPlotView01("dgvKhatList", unitcod1, khatnum1);
        }

        private void DgvOwner_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvOwner.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvOwner.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }

        private void DgvOwner_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.DgvOwner_MouseDoubleClick(sender, null);
        }

        private async void DgvOwner_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.dgvOwner.ItemsSource == null)
                return;

            if (this.dgvOwner.SelectedItem == null)
                return;

            CustomReportClasses.RptKhtSearch01b item1 = (CustomReportClasses.RptKhtSearch01b)this.dgvOwner.SelectedItem;
            string rsnum1 = item1.rsnum.Trim();
            string unitcod1 = item1.unitcod.Trim();
            string khatnum1 = item1.khtnum.Trim();
            await this.ShowOwnerPlotView01("dgvOwner", unitcod1, khatnum1);
        }

        private void DgvPlot_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvPlot.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvPlot.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }

        private async void DgvPlot_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.dgvPlot.ItemsSource == null)
                return;

            if (this.dgvPlot.SelectedItem == null)
                return;

            CustomReportClasses.RptKhtSearch01c item1 = (CustomReportClasses.RptKhtSearch01c)this.dgvPlot.SelectedItem;
            string rsnum1 = item1.rsnum.Trim();
            string unitcod1 = item1.unitcod.Trim();
            string khatnum1 = item1.khtnum.Trim();
            await this.ShowOwnerPlotView01("dgvPlot", unitcod1, khatnum1);
        }

        private void DgvPlot_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.DgvPlot_MouseDoubleClick(sender, null);
        }
        private async Task<bool> ShowOwnerPlotView01(string gridname1, string unitcod1, string khatnum1)
        {
            if (gridname1 != "dgvKhatList")
            {
                int rowidx1k = this.KhatSearchList1a.FindIndex(x => x.unitcod == unitcod1 && x.khtnum == khatnum1);
                if (rowidx1k > 0)
                {
                    this.dgvKhatList.ScrollIntoView(this.KhatSearchList1a[rowidx1k]);
                    this.dgvKhatList.SelectedIndex = rowidx1k;
                }
            }
            if (gridname1 != "dgvOwner")
            {
                int rowidx1o = this.KhatSearchList1b.FindIndex(x => x.unitcod == unitcod1 && x.khtnum == khatnum1);
                if (rowidx1o >= 0)
                {
                    this.dgvOwner.ScrollIntoView(this.KhatSearchList1b[rowidx1o]);
                    this.dgvOwner.SelectedIndex = rowidx1o;
                }
            }
            if (gridname1 != "dgvPlot")
            {
                int rowidx1p = this.KhatSearchList1c.FindIndex(x => x.unitcod == unitcod1 && x.khtnum == khatnum1);
                if (rowidx1p >= 0)
                {
                    this.dgvPlot.ScrollIntoView(this.KhatSearchList1c[rowidx1p]);
                    this.dgvPlot.SelectedIndex = rowidx1p;
                }
            }
            return await Task.FromResult(true);
        }
        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {

            if (this.dgvKhatList.ItemsSource == null)
                return;

            if (this.dgvKhatList.SelectedItem == null)
                return;

            CustomReportClasses.RptKhtSearch01a item1 = (CustomReportClasses.RptKhtSearch01a)this.dgvKhatList.SelectedItem;
            string rsnum1 = item1.rsnum.Trim();
            string unitcod1 = item1.unitcod.Trim();
            string khatnum1 = item1.khtnum.Trim();
            string mouzades1 = item1.mouzades.Trim() + ", " + this.lblDiviName.Content.ToString().Substring(4).Trim();

            string rptName1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Tag.ToString();
            if (rptName1 == "KHATIAN" || rptName1 == "DRAFTKHATIAN")
            {
                await this.ViewPrintKhatian01(rsnum1, unitcod1, khatnum1, rptName1, mouzades1);
                return;
            }
            //else if (rptName1 == "KHATLIST")
            //{
            //    //this.ViewPrintKhatianList01(rsnum1, unitcod1);
            //    return;
            //}
            //else if (rptName1 == "ENTPLOTLIST01")
            //{
            //   // this.ViewPrintEntPlotList01(rsnum1, unitcod1);
            //    return;
            //}
            //else if (rptName1 == "KHATVERIFY01")
            //{
            //    //this.ViewPrintKhatianVerifyReport01(rsnum1, unitcod1);
            //    return;
            //}

            //else if (unitcod1.Length == 0 || khatnum1.Length == 0)
            //{
            //    System.Windows.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
            //            MessageBoxImage.Stop, MessageBoxResult.OK, MessageBoxOptions.None);
            //    return;
            //}
        }

        private async Task<bool> ViewPrintKhatian01(string rsnum1 = "XXXXXX", string unitcod1 = "XXXXXXXXX", string khatnum1 = "", string rptName1 = "", string ZilaThanaMouzaName1 = "")
        {

            if (rptName1.Length == 0)
                rptName1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Tag.ToString();

            //string ZilaThanaMouzaName1 = this.cmbRSNum.Text.Trim() + ", " + this.lblDiviName.Content.ToString().Trim() + ", জেলা : " + this.autoDistSearch.Text.Trim()
            //                           + ", থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

            string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);
            if (CustomBaseInfo.AppUserLogLevel > 0)
                await WpfProcessClass.UpdateUserLogInfo(logref1: ZilaThanaMouzaName1 + " -এর " + (rptName1 == "DRAFTKHATIAN" ? "খসড়া" : "পূর্ণাঙ্গ")
                    + " খতিয়ান নম্বর - " + khatnum1b + " দৃশ্য/মুদ্রণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry

            string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
            if (pout1.Contains("PDF"))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("সার্ভিসটি বর্তমান বন্ধ আছে, ধন্যবাদ", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }

            LocalReport rpt1 = null;
            string WindowTitle1 = "";
            CustomClasses.DlrsApiAccParms pap1 = null;
            DataSet ds1 = null;
            switch (rptName1)
            {
                case "KHATIAN":
                    pap1 = uimLinf1.SetParamPrintKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _khatnum1: khatnum1, _printtype1: "STANDARD");

                    string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                    if (JsonDs1a == null)
                        return await Task.FromResult(false);

                    List<CustomReportClasses.RptKhatian1a> list1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatian1a>(JsonDs1a, "Table");
                    List<CustomReportClasses.RptKhatian1b> list2 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatian1b>(JsonDs1a, "Table1");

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
                    else if (list2[0].khtstatus.Contains("চূড়ান্ত প্রকাশনা স্তর"))
                        list3[0].RptParVal2 = "চূড়ান্ত প্রকাশনা স্তর -এর কার্যক্রম চলমান";
                    else if (list2[0].khtstatus.Contains("চূড়ান্ত প্রকাশনা সম্পাদিত"))
                        list3[0].RptParVal2 = "চূড়ান্ত প্রকাশনা সম্পাদিত";

                    string QrCodeStr1 = list2[0].rsname + ", " + list3[0].RptParVal1 + ", জে. এল: " + list2[0].jlnum.Trim() + ", " + list2[0].mouzades.Trim() + " মৌজা, "
                                     + list2[0].thanades.Trim() + ", " + list2[0].distdes.Trim()
                                     + ", মোট জমি: " + list2[0].tkpltarea1.Trim() + (list2[0].tkpltarea1.Trim().Length > 0 ? " একর " : "")
                                     + list2[0].tkpltarea2.Trim() + " অযুতাংশ";

             
                    if (ulist1.Count > 0) // (ds1.Tables[2].Rows.Count > 0)
                    {
                        list3[0].RptParVal3 = ulist1[0].usrname.Trim();// ds1.Tables[2].Rows[0]["usrname"].ToString().Trim();

                        list3[0].RptParVal3 = list3[0].RptParVal3 + (list3[0].RptParVal3.Length < 40 ? "\n" : ", ") +
                            "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ulist1[0].rowtime).ToString("dd/MM/yyyy HH:mm"));

                    }
                    //list2[0].resanum = await WpfProcessClass.QRCodeImageToString(QrCodeStr1);
                    //if (ds1.Tables[2].Rows.Count == 0 && ds1.Tables[4].Rows.Count > 0)
                    //{
                    //    list3[0].RptParVal3 = ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                    //    list3[0].RptParVal3 = list3[0].RptParVal3 + (list3[0].RptParVal3.Length < 40 ? "\n" : ", ") +
                    //            "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[4].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));

                    //}
                    if (ulist2.Count > 0) //(ds1.Tables[3].Rows.Count > 0)
                    {
                        list3[0].RptParVal4 = ulist2[0].usrname.Trim(); //ds1.Tables[3].Rows[0]["usrname"].ToString().Trim();
                        list3[0].RptParVal4 = list3[0].RptParVal4 + (list3[0].RptParVal4.Length < 40 ? "\n" : ", ") +
                            "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ulist2[0].rowtime).ToString("dd/MM/yyyy HH:mm"));

                    }
                    //if (ds1.Tables[4].Rows.Count > 0 && ds1.Tables[2].Rows.Count == 0 && ds1.Tables[3].Rows.Count == 0 && list2[0].khtstatus.Contains("তসদিক স্তর"))
                    if (ulist3.Count > 0 && ulist1.Count == 0 && ulist1.Count == 0 && list2[0].khtstatus.Contains("তসদিক স্তর"))
                    {
                        list3[0].RptParVal4 = ulist3[0].usrname.Trim(); //ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                        list3[0].RptParVal4 = list3[0].RptParVal4 + (list3[0].RptParVal4.Length < 40 ? "\n" : ", ") +
                                "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ulist3[0].rowtime).ToString("dd/MM/yyyy HH:mm"));
                    }

                    if (list2[0].khtnum.Trim() != list2[0].ekhtnum.Trim())
                    {
                        list3[0].RptParVal5 = "(বুঝারত খতিয়ান নং - " + list2[0].ekhtnum.Trim() + ")";
                    }

                    if (ulist4.Count > 0) //(ds1.Tables[5].Rows.Count > 0)
                    {
                        list3[0].RptParVal6 = ulist4[0].usrname.Trim(); //ds1.Tables[5].Rows[0]["usrname"].ToString().Trim();
                        list3[0].RptParVal6 = list3[0].RptParVal6 + (list3[0].RptParVal6.Length < 40 ? "\n" : ", ") +
                            "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ulist4[0].rowtime).ToString("dd/MM/yyyy HH:mm"));
                    }

                    //if (ds1.Tables[4].Rows.Count > 0 && ds1.Tables[2].Rows.Count == 0 && ds1.Tables[3].Rows.Count == 0 && ds1.Tables[5].Rows.Count == 0 && list2[0].khtstatus.Contains("আপত্তি স্তর"))
                    if (ulist3.Count > 0 && ulist1.Count == 0 && ulist2.Count == 0 && ulist4.Count == 0 && list2[0].khtstatus.Contains("আপত্তি স্তর"))
                    {
                        list3[0].RptParVal6 = ulist3[0].usrname.Trim(); //ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                        list3[0].RptParVal6 = list3[0].RptParVal6 + (list3[0].RptParVal6.Length < 40 ? "\n" : ", ") +
                                "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ulist3[0].rowtime).ToString("dd/MM/yyyy HH:mm"));
                    }

                    if (ulist5.Count > 0) //(ds1.Tables[6].Rows.Count > 0)
                    {
                        list3[0].RptParVal7 = ulist5[0].usrname.Trim(); //ds1.Tables[6].Rows[0]["usrname"].ToString().Trim();
                        list3[0].RptParVal7 = list3[0].RptParVal7 + (list3[0].RptParVal7.Length < 40 ? "\n" : ", ") +
                            "তাং-" + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ulist5[0].rowtime).ToString("dd/MM/yyyy HH:mm"));

                    }

                    //if (ds1.Tables[4].Rows.Count > 0 && ds1.Tables[2].Rows.Count == 0 && ds1.Tables[3].Rows.Count == 0 && ds1.Tables[5].Rows.Count == 0 &&
                    //    ds1.Tables[6].Rows.Count == 0 && list2[0].khtstatus.Contains("আপিল স্তর"))

                    if (ulist3.Count > 0 && ulist1.Count == 0 && ulist2.Count == 0 && ulist4.Count == 0 && ulist5.Count == 0 && list2[0].khtstatus.Contains("আপিল স্তর"))
                    {
                        list3[0].RptParVal7 = ulist3[0].usrname.Trim(); //ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                        list3[0].RptParVal7 = list3[0].RptParVal7 + (list3[0].RptParVal7.Length < 40 ? "\n" : ", ") +
                                "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ulist3[0].rowtime).ToString("dd/MM/yyyy HH:mm"));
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
                    string rptname1 = "LandInfo.RptKhatian01" + (list3[0].RptParVal2 == "চূড়ান্ত প্রকাশনা সম্পাদিত" ? "fq" : "dw");
                    rpt1 = await LandInfoReportSetup.GetLocalReport(rptname1, list1, list2, list3);
                    WindowTitle1 = list3[0].RptParVal1;

                    break;
                case "DRAFTKHATIAN":
                    pap1 = uimLinf1.SetParamPrintKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _khatnum1: khatnum1, _printtype1: "DRAFT");

                    string JsonDs1b = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                    if (JsonDs1b == null)
                        return await Task.FromResult(false);

                    List<CustomReportClasses.RptKhatDraftOwner1> dlist1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatDraftOwner1>(JsonDs1b, "Table");
                    List<CustomReportClasses.RptKhatDraftPlot1> dlist2 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatDraftPlot1>(JsonDs1b, "Table1");
                    List<CustomReportClasses.RptKhatDraftMain1b> dlist3 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatDraftMain1b>(JsonDs1b, "Table2");

                    List<object> dListAll = new List<object>
                    {
                        dlist1,
                        dlist2,
                        dlist3
                    };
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

    }
}

