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


namespace Dlrs36Wpc05Case3031.AppGeneral
{
    /// <summary>
    /// Interaction logic for ucAccepMoujatime01.xaml
    /// </summary>
    public partial class ucAccepMoujatime01 : UserControl
    {

        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();
        private static uimLisGeneral uimGen1 = new uimLisGeneral();
        private List<CustomViewClasses.AreaListViewItem> CaseAppDivisionAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> CaseAppDistrictAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> CaseAppThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();
        private List<CustomViewClasses.AreaListViewItem> SurveyThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> MouzaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomReportClasses.ReportCaseApplication> Application00List = new List<CustomReportClasses.ReportCaseApplication>();
        private List<CustomClasses.Mouzacaseparm> casemoujaperm1 = new List<CustomClasses.Mouzacaseparm>();
        private List<CustomClasses.Mouzacaseparm> casemoujaperm2 = new List<CustomClasses.Mouzacaseparm>();


        public List<CustomClasses.ResInfCodeBook> LocalStaffList = new List<CustomClasses.ResInfCodeBook>();
        private List<CustomClasses.ResInfCodeBook> ListResInfUserCodeBook { get; set; }
        private List<CustomClasses.UserInterfaceAuth.AppUserList> UserList1Master = new List<CustomClasses.UserInterfaceAuth.AppUserList>();
        private uimLscCase3031 uimLsc1 = new uimLscCase3031();
        private bool FrmInitialized = false;
        private int EntryEditStep1 = 0;

        private string StatusInfo1 = "";

        public ucAccepMoujatime01()
        {
            InitializeComponent();

        }
        public ucAccepMoujatime01(int Step1 = 0, string Status1 = "MoujatimePerm")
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
                await this.GetResInfList();
                this.FrmInitialized = true;
                this.cmbCaseType.SelectedIndex = this.EntryEditStep1;
                this.autoUserSearch.ItemsSource = this.LocalStaffList;
            }
        }


        private async Task<bool> GetResInfList()
        {
            string ZoneToFind = "%";
            string ZoneUser = "%";
            var pap1 = uimGen1.SetParamSysUserList(ZoneToFind, ZoneUser);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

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

        private async void cmbZoneToFind_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.cmbRSNum.ItemsSource = null;
            this.SurveyList1.Clear();
            await GetSurveyInformation();
            await GetCaseAppDivisionDistrictThanaList();
        }

        private async Task<bool> GetCaseAppDivisionDistrictThanaList()
        {
            // string ZoneId = await WpfProcessClass.FindDbName();
            string ZoneId = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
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
            //this.autoMouzaSearch.SelectedValue = null;
            this.lblDiviName.Content = "";
            this.lblDiviName.Tag = "";
            this.SurveyThanaAreaList.Clear();
            if (this.cmbRSNum.SelectedValue == null)
                return;

            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string ZoneId = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            if (ZoneId == "XXXX")
                return;

            var pap1 = this.uimLinf1.SetParamForSurveyThanaInfoList(ZoneId, rsnum1); // (CustomBaseInfo.AppComCode, rsnum1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);// CustomBaseInfo.AppDbName);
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
            AutoComplete auc1;

            if (uid1 == "District")
            {
                auc1 = this.autoDistSearch;
                auc1.ItemsSource = this.CaseAppDistrictAreaList;
            }
            else
            {
                auc1 = this.autoThanaSearch;
                auc1.ItemsSource = this.CaseAppThanaAreaList;
            }
            //else
            //{
            //    // auc1 = this.autoMouzaSearch;
            //    //  auc1.ItemsSource = this.MouzaAreaList;
            //}

            auc1.SelectedValue = ((MenuItem)sender).Tag.ToString().Trim();
            auc1.ToolTip = ((MenuItem)sender).Header.ToString().Trim();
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

        private async void AutoAreaSearch_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string name1 = ((AutoComplete)sender).Name.ToString();
            string tag1 = (name1 == "autoDistSearch" ? "DISTRICT" : (name1 == "autoThanaSearch" ? "THANA" : "MOUZA"));
            if (name1 == "autoDistSearch")
            {
                if (this.autoDistSearch.SelectedValue == null)
                    return;

                this.autoThanaSearch.SelectedValue = null;
                //  this.autoMouzaSearch.SelectedValue = null;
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

        private async Task<bool> ValidateAreaSelection(string area1 = "ALL") // "DISTRICT" "THANA" "ALL"
        {
            string dist1 = (this.autoDistSearch.SelectedValue == null ? "BBBB" : this.autoDistSearch.SelectedValue.ToString().Substring(0, 4));
            string thana1 = (this.autoThanaSearch.SelectedValue == null ? "CCCCCC" : this.autoThanaSearch.SelectedValue.ToString().Substring(0, 6));
            bool isValid = true;

            switch (area1)
            {
                case "DISTRICT":
                    if (dist1 != thana1.Substring(0, 4))
                    {
                        this.autoThanaSearch.SelectedValue = null;
                        isValid = false;
                    }
                    break;
                case "THANA":
                    if (dist1 != thana1.Substring(0, 4))
                    {
                        this.autoThanaSearch.SelectedValue = null;
                        isValid = false;
                    }
                    break;
                case "ALL":
                    if (this.autoDistSearch.SelectedValue == null || this.autoThanaSearch.SelectedValue == null)
                    {
                        return false;
                    }
                    break;
                default:
                    break;
            }

            return await Task.FromResult(isValid);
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

        private async Task<bool> GetMouzaList()
        {
            string AppComCode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            string unitcod1 = this.autoThanaSearch.SelectedValue.ToString();
            string unitName = this.autoThanaSearch.SelectedText.ToString();
            string CaseType1 = ((ComboBoxItem)this.cmbCaseType.SelectedItem).Tag.ToString();
            this.thanaHeader.Text = unitName + " উপজেলার অন্তর্ভুক্ত মৌজা সমূহের ";
            this.casetypeHeader.Text = CaseType1 + "র সময়কাল";

            var pap1 = this.uimLsc1.CaseMouzaParmDate(CompCode: AppComCode1, unitcod1a: unitcod1, casetype: CaseType1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

            if (JsonDs1a == null)
            {
                return await Task.FromResult(false);
            }

            var casemoujaperm = CustomFunctions.JsonStringToList<CustomClasses.Mouzacaseparm>(JsonDs1a, "Table");


            var blankStartDateView = casemoujaperm.FindAll(x => string.IsNullOrWhiteSpace(x.startdate));
            var nonBlankStartDateView = casemoujaperm.FindAll(x => !string.IsNullOrWhiteSpace(x.startdate));

            this.casemoujaperm1 = blankStartDateView;
            this.casemoujaperm2 = nonBlankStartDateView;



            string APPjlNUM1 = CustomFunctions.UnicodeNumBan2Eng(this.SearchTextBox.Text.Trim());
            if (APPjlNUM1.Length > 0)
                blankStartDateView = blankStartDateView.FindAll(x =>
                      (x.jlnum != null && x.jlnum.ToLower().Contains(APPjlNUM1)) || (x.unitnam != null && x.unitnam.ToLower().Contains(APPjlNUM1))).ToList();


            string APPjlNUM2 = CustomFunctions.UnicodeNumBan2Eng(this.SearchTextBox.Text.Trim());
            if (APPjlNUM2.Length > 0)
                nonBlankStartDateView = nonBlankStartDateView.FindAll(x =>
                      (x.jlnum != null && x.jlnum.ToLower().Contains(APPjlNUM1)) || (x.unitnam != null && x.unitnam.ToLower().Contains(APPjlNUM2))).ToList();


            for (int i = 0; i < blankStartDateView.Count; i++)
            {
                blankStartDateView[i].sl = i + 1;
            }

            for (int i = 0; i < nonBlankStartDateView.Count; i++)
            {
                nonBlankStartDateView[i].sl = i + 1;
            }

            this.dvgmoujaperm2.ItemsSource = nonBlankStartDateView;
            this.dvgmoujaperm1.ItemsSource = blankStartDateView;

            return await Task.FromResult(true);
        }
        private async void BtnNewNext_Click(object sender, RoutedEventArgs e)
        {
            if (this.autoDistSearch.SelectedValue == null || this.autoThanaSearch.SelectedValue == null)
                return;
            await GetMouzaList();
            this.searchPart.Visibility = Visibility.Visible;
            this.dgvSomoykal.Visibility = Visibility.Visible;
            this.dgvSomoykal2.Visibility = Visibility.Visible;
            this.somoykalPart.Visibility = Visibility.Collapsed;

            if (this.btnNewNext.Content.ToString() == "পরবর্তী থানা নির্বাচন")
            {
                btnNewNext.Content = "থানাটি নির্বাচিত হোক";
                searchPart.Visibility = Visibility.Collapsed;
                dgvSomoykal.Visibility = Visibility.Collapsed;
                dgvSomoykal2.Visibility = Visibility.Collapsed;
                somoykalPart.Visibility = Visibility.Collapsed;

                this.stkpArea01.IsEnabled = true;
                return;
            }
            btnNewNext.Content = "পরবর্তী থানা নির্বাচন";
            searchPart.Visibility = Visibility.Visible;
            dgvSomoykal.Visibility = Visibility.Visible;
            dgvSomoykal2.Visibility = Visibility.Visible;
            this.stkpArea01.IsEnabled = false;
        }

        private void cmbKhatStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.cmbCaseType.Foreground = ((ComboBoxItem)this.cmbCaseType.SelectedItem).Foreground;
        }

        private void CheckBox_Click1(object sender, RoutedEventArgs e)
        {
            var checkbox = sender as CheckBox;
            if (checkbox != null)
            {
                var dataItem = (checkbox.DataContext as Dlrs00EntityLib.CustomClasses.Mouzacaseparm);
                if (dataItem != null)
                {

                    dataItem.IsChecked = checkbox.IsChecked == true;
                    UpdateZellHeader1();
                }
            }

        }
        private void CheckBox_Click2(object sender, RoutedEventArgs e)
        {
            var checkbox = sender as CheckBox;
            if (checkbox != null)
            {
                var dataItem = (checkbox.DataContext as Dlrs00EntityLib.CustomClasses.Mouzacaseparm);
                if (dataItem != null)
                {

                    dataItem.IsChecked = checkbox.IsChecked == true;
                    UpdateZellHeader2();
                }
            }

        }
        private void UpdateZellHeader1()
        {
            int checkedCount = this.casemoujaperm1.Count(x => x.IsChecked);

            if (checkedCount > 0)
            {
                zellHeader1.Text = $"{checkedCount} টি নির্বাচিত মৌজার সময়কাল ও সীল নির্ধারণ";
            }
            else
            {
                zellHeader1.Text = "মৌজা নির্বাচন করুন ";
            }
        }

        private void UpdateZellHeader2()
        {
            int checkedCount1 = this.casemoujaperm2.Count(x => x.IsChecked);


            if (checkedCount1 > 0)
            {

                zellHeader2.Text = $"{checkedCount1} টি নির্বাচিত মৌজার সময়কাল ও সীল পরিবর্তন";
            }
            else
            {
                zellHeader2.Text = "মৌজা নির্বাচন করুন ";
            }
        }


        private void dtpmamlastartDate1_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            string DateValue = this.dtpmamlastartDate1.Text;
            this.txtMamlaStartDate.Uid = DateValue;
            this.txtMamlaStartDate.Text = DateValue;
        }

        private void dtpmamlaendDate1_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            string DateValue = this.dtpmamlaendDate1.Text;
            this.txtMamlaEndDate.Uid = DateValue;
            this.txtMamlaEndDate.Text = DateValue;


        }
        private void dtpmamlaextDate1_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            string DateValue = this.dtpmamlaextDate2.Text;
            this.txtMamlaExtDate02.Uid = DateValue;
            this.txtMamlaExtDate02.Text = DateValue;
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.autoUserSearch.SelectedValue == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক রাজস্ব অফিসার নির্বাচন করুন। ", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;

                }

                var selectedItems = (dvgmoujaperm1.ItemsSource as IEnumerable<CustomClasses.Mouzacaseparm>)?.Where(item => item.IsChecked).ToList();

                if (selectedItems == null || !selectedItems.Any())
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("Please select at least one item.", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var firstUser = CustomBaseInfo.SignedInUserList?.FirstOrDefault();
                string alocateby = firstUser?.rescode;
                string extendby = firstUser?.rescode;
                string JsonDs1a = null;

                foreach (var selectedItem in selectedItems)
                {
                    string unitCode = selectedItem.unitcod;
                    string casetype = ((ComboBoxItem)cmbCaseType.SelectedItem).Tag.ToString();
                    string AplyDate1 = txtMamlaStartDate.Uid;
                    string AplyDate2 = txtMamlaEndDate.Uid;
                    string AplyDate3 = "";//txtMamlaExtDate02
                    string allocatedto = autoUserSearch.SelectedValue.ToString();

                    var pap1 = uimLsc1.CaseMouzaParmDateinsert(CompCode: CustomBaseInfo.AppComCode, unitcod1a: unitCode, casetype_: casetype, startdt_: AplyDate1,
                        endt_: AplyDate2, extdt_: AplyDate3, allocatedby_: alocateby, extendby_: extendby, alocateto: allocatedto);

                    JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                    if (JsonDs1a == null)
                    {
                        Xceed.Wpf.Toolkit.MessageBox.Show($"Failed to process unit code {unitCode}.", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                        continue;
                    }
                }
                this.somoykalPart.Visibility = Visibility.Collapsed;
                this.MainWindowAllTables.IsEnabled = true;
                this.dvgmoujaperm1.ItemsSource = null;
                await GetMouzaList();

            }
            catch (Exception ex)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show($"An error occurred: {ex.Message}", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }




        private void AutoUserSearch_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            this.autoUserSearch.ContextMenu.IsOpen = true;

        }

        private async void AutoUserSearch_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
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

        private async void unitSearchBtn_Click(object sender, RoutedEventArgs e)
        {

            await GetMouzaList();
        }

        private void AdNmoujaTime01_Click(object sender, RoutedEventArgs e)
        {
            var items = this.dvgmoujaperm1.ItemsSource as IEnumerable<CustomClasses.Mouzacaseparm>;

            if (!items.Any(item => item.IsChecked))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("সময়কাল নির্ধারণের জন্য অনুগ্রহ পূর্বক মৌজা নির্বাচন করুন.", "", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            this.MainWindowAllTables.IsEnabled = false;
            this.somoykalPart.Visibility = Visibility.Visible;
        }

        private async void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.autoUserSearch02.SelectedValue == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক রাজস্ব অফিসার নির্বাচন করুন। ", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;

                }

                var selectedItems = (dvgmoujaperm2.ItemsSource as IEnumerable<CustomClasses.Mouzacaseparm>)?.Where(item => item.IsChecked).ToList();

                if (selectedItems == null || !selectedItems.Any())
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("Please select at least one item.", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var firstUser = CustomBaseInfo.SignedInUserList?.FirstOrDefault();
                string alocateby = firstUser?.rescode;
                string extendby = firstUser?.rescode;
                string JsonDs1a = null;

                foreach (var selectedItem in selectedItems)
                {
                    string unitCode = selectedItem.unitcod;
                    string casetype = ((ComboBoxItem)cmbCaseType.SelectedItem).Tag.ToString();
                    string AplyDate1 = "";
                    string AplyDate2 = "";
                    string AplyDate3 = txtMamlaExtDate02.Uid;
                    string allocatedto = autoUserSearch02.SelectedValue.ToString();

                    var pap1 = uimLsc1.CaseMouzaParmDateinsert(CompCode: CustomBaseInfo.AppComCode, unitcod1a: unitCode, casetype_: casetype, startdt_: AplyDate1,
                        endt_: AplyDate2, extdt_: AplyDate3, allocatedby_: alocateby, extendby_: extendby, alocateto: allocatedto);

                    JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                    if (JsonDs1a == null)
                    {
                        Xceed.Wpf.Toolkit.MessageBox.Show($"Failed to process unit code {unitCode}.", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                        continue;
                    }
                }
                this.somoykalPart2.Visibility = Visibility.Collapsed;
                this.MainWindowAllTables.IsEnabled = true;
                this.dvgmoujaperm2.ItemsSource = null;
                await GetMouzaList();


            }
            catch (Exception ex)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show($"An error occurred: {ex.Message}", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnChangeTime_Click(object sender, RoutedEventArgs e)
        {
            var items = this.dvgmoujaperm2.ItemsSource as IEnumerable<CustomClasses.Mouzacaseparm>;

            if (!items.Any(item => item.IsChecked))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("সময়/সীল পরিবর্তন করতে অনুগ্রহ পূর্বক মৌজা নির্বাচন করুন.", "", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            this.somoykalPart2.Visibility = Visibility.Visible;
            this.MainWindowAllTables.IsEnabled = false;
        }
        private void Button_Click_Cancle(object sender, RoutedEventArgs e)
        {
            this.somoykalPart.Visibility = Visibility.Collapsed;
            this.MainWindowAllTables.IsEnabled = true;
        }
        private void Button_Click_Cancle_1(object sender, RoutedEventArgs e)
        {
            this.somoykalPart2.Visibility = Visibility.Collapsed;
            this.MainWindowAllTables.IsEnabled = true;
        }
    }
}
