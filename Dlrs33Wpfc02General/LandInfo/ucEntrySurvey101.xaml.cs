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
    /// Interaction logic for ucEntrySurvey101.xaml
    /// </summary>
    public partial class ucEntrySurvey101 : System.Windows.Controls.UserControl
    {

        private bool FrmInitialized = false;

        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();
        private List<CustomViewClasses.AreaListViewItem> MouzaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> ListAreaInfCodeBook = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> FilteredList = new List<CustomViewClasses.AreaListViewItem>();


        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();

        private string usrid1 = CustomBaseInfo.SignedInUserList[0].rescode;
        private string usrses1 = CustomBaseInfo.SignedInUserList[0].sessionid;
        private string termid1 = CustomBaseInfo.SignedInUserList[0].terminalid;
        private string sealid1 = CustomBaseInfo.SignedInUserList[0].sealid;
        private string sealdes1 = CustomBaseInfo.SignedInUserList[0].sealdesc;
        private DateTime rowtime1 = DateTime.Now;
        public ucEntrySurvey101()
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
                this.gridCodeEntry.Visibility = Visibility.Collapsed;
                await this.GetSurveyInformation();
            }
        }

        private async Task<bool> GetSurveyInformation()
        {
            this.dgvSurvey.ItemsSource = null;
            var pap1 = uimLinf1.SetParamForSurveyPrimaryInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: "%");
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.SurveyList1.Clear();
            this.SurveyList1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptSurveyInfo01>(JsonDs1a, "Table");
          
            this.dgvSurvey.ItemsSource = this.SurveyList1;
            if (this.SurveyList1.Count > 0) // Added on 05-Jun-2023 -- Hafiz
                this.btnAdd.Visibility = Visibility.Hidden;

            return await Task.FromResult(true);
        }
        private async void btnSurvey_Click(object sender, RoutedEventArgs e)
        {
            string btnNam1 = ((System.Windows.Controls.Button)sender).Name.ToString().Trim();
            switch (btnNam1)
            {
                case "btnAdd":
                    this.stkpCodeEntry.IsEnabled = true;
                    this.txtRsCode.IsEnabled = true;
                    this.btnUpdate.Tag = "Add";
                    await this.AddEdit();
                    this.txtRsCode.Focus();
                    break;
                case "btnEdit":
                    this.stkpCodeEntry.IsEnabled = true;
                    this.txtRsCode.IsEnabled = false;
                    this.btnUpdate.Tag = "Edit";
                    await this.AddEdit();
                    this.txtRsName.Focus();
                    break;
                case "btnUpdate":
                    await this.UpdateSurveyInf();
                    break;
                case "btnCancel":
                    this.btnUpdate.Tag = "None";
                    btnUpdate.IsEnabled = false;
                    btnAdd.IsEnabled = true;
                    btnEdit.IsEnabled = true;
                    this.chkAdEd.IsChecked = false;
                    this.ChkAdEd_Click(null, null);
                    break;
            }
        }

        private async Task<bool> UpdateSurveyInf()
        {
            string rsnum1 = this.txtRsCode.Text.Trim();
            rsnum1 = CustomFunctions.UnicodeNumBan2Eng(rsnum1);
            if (rsnum1.Length < 6)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অকার্য্যকর কোডটি সংরক্ষণ করা হয় নাই।\nকার্য্যকর কোড দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return await Task.FromResult(false);
            }
            if (this.txtRsCode.IsEnabled)
            {
                List<CustomReportClasses.RptSurveyInfo01> list1 = this.SurveyList1.FindAll(x => x.rsnum == rsnum1);
                if (list1.Count > 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("কোডটি ইতোমধ্যে সংরক্ষণ করা হয়েছে দরকার নাই।\nপুনরায় সংরক্ষণ করার দরকার নাই, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return await Task.FromResult(false);
                }
            }
            //if (MessageBox.Show("Confirm update", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
            //   MessageBoxImage.Question, MessageBoxResult.Yes, MessageBoxOptions.DefaultDesktopOnly) != MessageBoxResult.Yes)
            if (Xceed.Wpf.Toolkit.MessageBox.Show("তথ্য সংরক্ষণ নিশ্চিত", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Question, MessageBoxResult.Yes) != MessageBoxResult.Yes)
            {
                return await Task.FromResult(false);
            }


            string rsname1 = this.txtRsName.Text.Trim();
            string rsdesc1 = this.txtRsDesc.Text.Trim();
            string rsstatus1 = this.txtRsStatus.Text.Trim();
            string AddEdit1 = this.btnUpdate.Tag.ToString().Trim();
            var pap1 = this.uimLinf1.SetParamUpdateSurveyInf(CustomBaseInfo.AppComCode, rsnum1, rsname1, rsdesc1, rsstatus1, this.usrid1, this.usrses1, this.termid1, AddEdit1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return await Task.FromResult(false);
            }

            this.lblRsCode.Content = this.txtRsCode.Text.Trim();
            this.lblRsCode.Tag = rsnum1;

            btnUpdate.IsEnabled = false;
            btnAdd.IsEnabled = true;
            btnEdit.IsEnabled = true;
            await this.GetSurveyInformation();
            await this.ScrollSelectListViewItem(rsnum1);
            return await Task.FromResult(true);
        }
        private async Task<bool> ScrollSelectListViewItem(string rsnum1)
        {
            int z = 0;

            foreach (CustomReportClasses.RptSurveyInfo01 item3 in this.SurveyList1)
            {
                if (item3.rsnum == rsnum1)
                    break;
                z++;
            }
            this.dgvSurvey.ScrollIntoView(this.dgvSurvey.Items[z]);
            this.dgvSurvey.SelectedIndex = z;
            return await Task.FromResult(true);
        }

        private async Task<bool> AddEdit()
        {
            this.btnUpdate.IsEnabled = true;
            this.btnAdd.IsEnabled = false;
            this.btnEdit.IsEnabled = false;
            return await Task.FromResult(true);
        }
        private async void ChkAdEd_Click(object sender, RoutedEventArgs e)
        {
            if (this.chkAdEd.IsChecked == true)
            {
                if (this.dgvSurvey.SelectedIndex >= 0)
                {
                    CustomReportClasses.RptSurveyInfo01 item1 = (CustomReportClasses.RptSurveyInfo01)this.dgvSurvey.SelectedItem;
                    await this.showTextBoxData(item1.rsnum);
                }
            }
            this.gridCodeEntry.Visibility = (this.chkAdEd.IsChecked == true ? Visibility.Visible : Visibility.Collapsed);
        }
        private async Task<bool> showTextBoxData(string rsnum1)
        {
            List<CustomReportClasses.RptSurveyInfo01> subcod1 = this.SurveyList1.FindAll(x => x.rsnum == rsnum1);

            CustomReportClasses.RptSurveyInfo01[] row1 = this.SurveyList1.FindAll(x => x.rsnum == rsnum1).ToArray();

            string unitCod1 = CustomFunctions.UnicodeNumEng2Ban(row1[0].rsnum.ToString());
            this.txtRsCode.Text = unitCod1;
            this.lblRsCode.Content = CustomFunctions.UnicodeNumEng2Ban(row1[0].rsnum.ToString());
            this.lblRsCode.Tag = row1[0].rsnum.ToString();
            this.txtRsName.Text = row1[0].rsname.ToString();
            this.txtRsDesc.Text = row1[0].rsdesc.Trim();
            this.txtRsStatus.Text = row1[0].rsstatus.Trim();
            this.stkpCodeEntry.IsEnabled = false;
            return await Task.FromResult(true);
        }

        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            string rptname1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Uid;
            LocalReport rpt1 = null;
            string WindowTitle1 = "জরিপের প্রাথমিক তথ্য তালিকা";
            switch (rptname1)
            {
                case "SURVEYLIST":
                    rpt1 = await this.RptSurveyInf01();
                    break;
                case "SRVMOUZALIST":
                    WindowTitle1 = "জরিপের প্রাথমিক তথ্য-এর মৌজার তালিকা";
                    rpt1 = await this.RptSurveyInf02();
                    break;
            }
            if (rpt1 == null)
                return;

            string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
            string RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));
            await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode);
        }

        private async Task<LocalReport> RptSurveyInf01()
        {
            LocalReport rpt1 = null;
            if (this.SurveyList1.Count == 0)
                return await Task.FromResult(rpt1);

            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);
            list3[0].RptParVal1 = "জরিপের প্রাথমিক তথ্য তালিকা";
            rpt1 = await LandInfoReportSetup.GetLocalReport("LandInfo.RptSurveyInf01", this.SurveyList1, null, list3); // ( R_01_RptSetup.RptSetupItemList1(ds1, ds2);

            return await Task.FromResult(rpt1);
        }
        private async Task<LocalReport> RptSurveyInf02()
        {
            LocalReport rpt1 = null;
            if (this.MouzaAreaList.Count == 0)
                return await Task.FromResult(rpt1);

            var ListSurveyArea01 = new List<CustomReportClasses.RptSurveyAreaList01>();

            foreach (var item in this.MouzaAreaList)
            {
                var itm2 = new CustomReportClasses.RptSurveyAreaList01()
                {
                    slnum = item.slnum,
                    comcod = item.comcod,
                    unitcod = item.unitcod,
                    unitnam = item.unitnam,
                    unitrefs = item.unitrefs,
                    resanum = item.resanum,
                    unitcod1 = item.unitcod1,
                    unitdesc1 = item.unitdesc1
                };
                ListSurveyArea01.Add(itm2);
            }

            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);
            list3[0].RptParVal1 = this.SurveyList1[0].rsname.Trim() + "  জরিপের মৌজাসমূহের তালিকা";
            rpt1 = await LandInfoReportSetup.GetLocalReport("LandInfo.RptSurveyInf02", ListSurveyArea01, null, list3); // ( R_01_RptSetup.RptSetupItemList1(ds1, ds2);
            return await Task.FromResult(rpt1);

        }

        private void DgvSurvey_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.dgvSurvey.SelectedItem == null)
                return;

            this.chkAdEd.IsChecked = true;
            this.ChkAdEd_Click(null, null);
        }

        private void DgvSurvey_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key != Key.Return)
                return;

            this.DgvSurvey_MouseDoubleClick(null, null);
        }
        private void DgvSurvey_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvSurvey.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvSurvey.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }

        private void CodeValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void TxtRsCode_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (!e.Key.Equals(Key.Enter)) return;

            UIElement element = sender as UIElement;
            if (element != null) element.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
        }

        private async void btnShowMouzaList_Click(object sender, RoutedEventArgs e)
        {
            if (this.dgvSurvey.Items.Count == 0)
                return;

            if (this.dgvSurvey.SelectedIndex < 0)
                this.dgvSurvey.SelectedIndex = 0;

            this.dgvMouza.ItemsSource = null;

            // Get selected survey item
            CustomReportClasses.RptSurveyInfo01 item1 = (CustomReportClasses.RptSurveyInfo01)this.dgvSurvey.SelectedItem;

            this.lblRsName2.Content = item1.rsname.Trim();
            this.lblRsName2.Tag = item1.rsnum;

            // District / Thana code
            string unit1 = "";
            if (this.autoDistSearch.SelectedValue != null)
                unit1 = this.autoDistSearch.SelectedValue.ToString().Substring(0, 4);

            if (this.autoThanaSearch.SelectedValue != null)
                unit1 = this.autoThanaSearch.SelectedValue.ToString().Substring(0, 6);

            string rsnum1 = item1.rsnum;

            // Load Mouza info list for DataGrid
            var pap1 = uimLinf1.SetParamForRsMouzaInfoList(CustomBaseInfo.AppComCode, rsnum1, unit1, "PRIMARY");
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            this.MouzaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");
            this.dgvMouza.ItemsSource = this.MouzaAreaList;

            // Load Area Info Code Book for ComboBox
            uimLisGeneral uimGen1 = new uimLisGeneral();
            var pap2 = uimGen1.SetParamSysAreaInfCodeBook(CustomBaseInfo.AppComCode, unit1 + "%", "1234");
            string JsonDs2a = await WpfProcessClass.GetDlrsAppJsonData(pap2);
            if (JsonDs2a == null)
                return;

            // Trim leading zeros from unitcod for binding
            this.ListAreaInfCodeBook = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs2a, "Table")
                .Select(x => new CustomViewClasses.AreaListViewItem
                {
                    unitcod = x.unitcod,
                    unitnam = x.unitnam,
                    unitdesc1 = (x.unitcod != null && x.unitcod.Length >= 3
                     ? x.unitcod.Substring(x.unitcod.Length - 3, 3)
                     : x.unitcod) + " - " + x.unitnam
                })
                .ToList();

            this.cmbMouzaSearch.ItemsSource = this.ListAreaInfCodeBook;

           
        }
        private void autoSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            string uid1 = ((MenuItem)sender).Uid.ToString();
            AutoComplete auc1 = (uid1 == "District" ? this.autoDistSearch : this.autoThanaSearch);

            auc1.ItemsSource = (uid1 == "District" ? WpfProcessClass.DistrictAreaList : WpfProcessClass.ThanaAreaList);
            auc1.SelectedValue = ((MenuItem)sender).Tag.ToString().Trim();
            auc1.ToolTip = ((MenuItem)sender).Header.ToString().Trim();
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





        private async void AutoAreaSearch_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string name1 = ((AutoComplete)sender).Name.ToString();
            string tag1 = (name1 == "autoDistSearch" ? "DISTRICT" : (name1 == "autoThanaSearch" ? "THANA" : "MOUZA"));
            if (name1 == "autoDistSearch")
            {
                if (this.autoDistSearch.SelectedValue == null)
                    return;

                this.autoThanaSearch.SelectedValue = null;
                string tag1v = this.autoDistSearch.SelectedValue.ToString().Substring(0, 2) + "0000000";
                var div1 = WpfProcessClass.DivisionAreaList.FindAll(x => x.unitcod == tag1v);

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
                    break;
                case 4:
                    lst1 = new ObservableCollection<CustomViewClasses.AreaListViewItem>(
                        WpfProcessClass.ThanaAreaList.Where((x, match) => (x.unitcod.Substring(0, 4) == tag1.Substring(0, 4) && x.unitdesc1.Trim().Contains(Pattern.Trim()))).Take(100).OrderBy(y => y.unitnam));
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
        private async void AutoThanaSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.autoThanaSearch.ContextMenu.Items.Clear();
            await this.ValidateAreaSelection("DISTRICT");
            if (this.autoDistSearch.SelectedValue == null)
                return;

            string dist1 = this.autoDistSearch.SelectedValue.ToString().Substring(0, 4);
            List<CustomViewClasses.AreaListViewItem> list1 = WpfProcessClass.ThanaAreaList.FindAll(x => x.unitcod.Substring(0, 4) == dist1).OrderBy(y => y.unitnam).ToList();
            foreach (CustomViewClasses.AreaListViewItem thana1 in list1)
            {
                MenuItem mnui1 = new MenuItem() { Header = thana1.unitdesc1.Trim(), Tag = thana1.unitcod, Uid = "Thana" };
                mnui1.Click += autoSearch_ContextMenu_MouseClick;// this.autoThanaSearch_ContextMenu_MouseClick;
                this.autoThanaSearch.ContextMenu.Items.Add(mnui1);
            }
            this.AutoAreaSearch_MouseDoubleClick(sender, null);
        }
        private async Task<bool> ValidateAreaSelection(string area1 = "ALL") // "DIVISION"  "DISTRICT" "THANA" "MOUZA"
        {
            string dist1 = (this.autoDistSearch.SelectedValue == null ? "BBBB" : this.autoDistSearch.SelectedValue.ToString().Substring(0, 4));
            string thana1 = (this.autoThanaSearch.SelectedValue == null ? "CCCCCC" : this.autoThanaSearch.SelectedValue.ToString().Substring(0, 6));
            switch (area1)
            {
                case "DISTRICT":
                    if (dist1 != thana1.Substring(0, 4))
                    {
                        this.autoThanaSearch.SelectedValue = null;
                    }
                    break;
                case "THANA":
                    if (dist1 != thana1.Substring(0, 4))
                        this.autoThanaSearch.SelectedValue = null;

                    break;
                case "ALL":
                    if (this.autoDistSearch.SelectedValue == null || this.autoThanaSearch.SelectedValue == null)
                        return await Task.FromResult(false);
                    break;
                default:
                    break;
            }

            return await Task.FromResult(true);
        }
        private void AutoDistSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.autoDistSearch.ContextMenu.Items.Clear();
            List<CustomViewClasses.AreaListViewItem> list1 = WpfProcessClass.DistrictAreaList.OrderBy(y => y.unitnam).ToList();
            foreach (CustomViewClasses.AreaListViewItem dist1 in list1)
            {
                MenuItem mnui1 = new MenuItem() { Header = dist1.unitdesc1.Trim(), Tag = dist1.unitcod, Uid = "District" };
                mnui1.Click += autoSearch_ContextMenu_MouseClick;// this.autoDistSearch_ContextMenu_MouseClick;
                this.autoDistSearch.ContextMenu.Items.Add(mnui1);
            }
            this.AutoAreaSearch_MouseDoubleClick(sender, null);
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
        private void DgvMouza_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }

        private void DgvMouza_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {

        }

        private void DgvMouza_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {

        }

        private async void BtnAddMouza_Click(object sender, RoutedEventArgs e)
        
        {
            try
            {
                string rsnum1 = this.lblRsName2.Tag.ToString().Trim();
                rsnum1 = CustomFunctions.UnicodeNumBan2Eng(rsnum1);

                // 1️⃣ Try txtMouzaCode first
                //string unitcode = this.cmbMouzaSearch.SelectedValue?.ToString();

                string unitcod1 = this.txtMouzaCode.Text.Trim();

                // 2️⃣ If empty, then check ComboBox
                if (string.IsNullOrWhiteSpace(unitcod1))
                {
                    if (this.cmbMouzaSearch.SelectedValue != null)
                    {
                        unitcod1 = this.cmbMouzaSearch.SelectedValue.ToString();
                    }
                    else if (!string.IsNullOrWhiteSpace(this.cmbMouzaSearch.Text))
                    {
                        // If user typed but didn't select
                        unitcod1 = this.cmbMouzaSearch.Text.Trim();
                    }
                }

                // 3️⃣ If still empty → stop :: && string.IsNullOrWhiteSpace(unitcode)
                if (string.IsNullOrWhiteSpace(unitcod1))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("কোনো মৌজা কোড পাওয়া যায়নি।",
                        CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Normalize to 9 digits
                unitcod1 = (unitcod1 + "000000000").Substring(0, 9);
                unitcod1 = CustomFunctions.UnicodeNumBan2Eng(unitcod1);

                if (unitcod1.Substring(6, 3) == "000")
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("অকার্য্যকর কোডটি সংরক্ষণ করা হয় নাই।\nকার্য্যকর কোড দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।",
                        CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

                // Confirm
                if (Xceed.Wpf.Toolkit.MessageBox.Show("তথ্য সংরক্ষণ নিশ্চিত", CustomBaseInfo.AppTitle,
                        MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Yes) != MessageBoxResult.Yes)
                {
                    return;
                }

                this.txtMouzaCode.Text = "";
                string startdat1 = DateTime.Today.ToString("dd-MMM-yyyy");
                string finishdat1 = DateTime.Today.AddDays(90).ToString("dd-MMM-yyyy");
                string ursstatus1 = "চলমান";
                string remarks1 = "";
                string AddEdit1 = this.btnUpdate.Tag.ToString().Trim();

                var pap1 = this.uimLinf1.SetParamUpdateMouzaSurveyInf(CustomBaseInfo.AppComCode, rsnum1, unitcod1, startdat1, finishdat1,
                            ursstatus1, remarks1, this.usrid1, this.usrses1, this.termid1, AddEdit1);

                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage,
                        CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

                this.btnShowMouzaList_Click(null, null);
                await this.ScrollSelectListViewUnit(unitcod1);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(exp.Message.ToString(), CustomBaseInfo.AppTitle,
                    MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async Task<bool> ScrollSelectListViewUnit(string unitcod1)
        {
            this.dgvMouza.ItemsSource = null;
            int z = 0;

            foreach (CustomViewClasses.AreaListViewItem item3 in this.MouzaAreaList)
            {
                if (item3.unitcod == unitcod1)
                    break;
                z++;
            }
            this.dgvMouza.ItemsSource = this.MouzaAreaList;
            this.dgvMouza.ScrollIntoView(this.dgvMouza.Items[z]);
            this.dgvMouza.SelectedIndex = z;
            return await Task.FromResult(true);
        }

        private void btnmoujaSearch_Click(object sender, RoutedEventArgs e)
        {

        }



        private void CmbMouzaSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (this.ListAreaInfCodeBook == null) return;

            var textBox = sender as System.Windows.Controls.TextBox;
            string filter = textBox.Text.ToLower();
            string filterNoZeros = filter.TrimStart('0');

            var filtered = this.ListAreaInfCodeBook
                .Where(x =>
                    (!string.IsNullOrEmpty(x.unitnam) && x.unitnam.ToLower().Contains(filter)) ||
                    (!string.IsNullOrEmpty(x.unitcod) && x.unitcod.Contains(filterNoZeros))
                )
                .Select(x => new CustomViewClasses.AreaListViewItem
                {
                    unitcod = x.unitcod,
                    unitnam = x.unitnam,

                    // Show last 3 characters of unitcod + " - " + unitnam
                    unitdesc1 = (!string.IsNullOrEmpty(x.unitcod) && x.unitcod.Length >= 3
                                 ? x.unitcod.Substring(x.unitcod.Length - 3, 3)
                                 : x.unitcod) + " - " + x.unitnam
                })
                .ToList();

            cmbMouzaSearch.IsDropDownOpen = true;
            textBox.CaretIndex = filter.Length;
        }

        private void cmbMouzaSearch_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            string text = cmbMouzaSearch.Text.ToLower();

            if (string.IsNullOrWhiteSpace(text))
            {
                // Reset to full list
                cmbMouzaSearch.ItemsSource = ListAreaInfCodeBook;
            }
            else
            {
                // Filter by unitdesc1
                FilteredList = ListAreaInfCodeBook
                    .Where(x => !string.IsNullOrEmpty(x.unitdesc1) &&
                                x.unitdesc1.ToLower().Contains(text))
                    .ToList();

                cmbMouzaSearch.ItemsSource = FilteredList;
            }

            cmbMouzaSearch.IsDropDownOpen = true; // keep dropdown open while typing
            cmbMouzaSearch.Items.Refresh();
        }

        private void cmbMouzaSearch_Loaded(object sender, RoutedEventArgs e)
        {
            cmbMouzaSearch.ItemsSource = ListAreaInfCodeBook;
        }

        private void cmbMouzaSearch_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {

        }



        //private void btnmoujaSearch_Click(object sender, RoutedEventArgs e)
        //{
        //    string moujaname = this.txtMouzaname.Text.Trim();      
        //    this.dgvMouza.ItemsSource = null;     
        //    var matchedList = this.MouzaAreaList .Where(item => item.unitnam.Equals(moujaname, StringComparison.OrdinalIgnoreCase)) .ToList();       
        //    this.dgvMouza.ItemsSource = matchedList;
        //    if (matchedList.Count == 0)
        //    {
        //        Xceed.Wpf.Toolkit.MessageBox.Show("কোনো তথ্য পাওয়া যায় নাই, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
        //    }
        //}








    }
}

