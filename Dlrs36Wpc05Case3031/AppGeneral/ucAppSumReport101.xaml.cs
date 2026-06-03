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
    /// Interaction logic for ucAppSumReport101.xaml
    /// </summary>
    public partial class ucAppSumReport101 : UserControl
    {
        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();
        private uimLisGeneral uimGen1 = new uimLisGeneral();
        private List<CustomViewClasses.AreaListViewItem> CaseAppDivisionAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> CaseAppDistrictAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> CaseAppThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();
        private List<CustomViewClasses.AreaListViewItem> SurveyThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> MouzaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomReportClasses.ReportCaseApplication> Application00List = new List<CustomReportClasses.ReportCaseApplication>();
        private List<OwnerData> ownerinfo = new List<OwnerData>();
        private uimLscCase3031 uimLsc1 = new uimLscCase3031();
        private bool FrmInitialized = false;

        public ucAppSumReport101()
        {
            InitializeComponent();
        }




        private async Task<bool> GetSurveyInformation()
        {
            string ZoneId = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            string ZoneDbName = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Uid.ToString();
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
                this.dgvApplicationList01.Visibility = Visibility.Collapsed;
                this.dgvApplicationList.Visibility = Visibility.Collapsed;
                //await this.Objects_On_Init();
                await this.BindZonesList();
            }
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

        private async void cmbZoneToFind_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.cmbRSNum.ItemsSource = null;
            this.SurveyList1.Clear();
            await GetCaseAppDivisionDistrictThanaList();
            await GetSurveyInformation();
        }

        private async Task<bool> GetCaseAppDivisionDistrictThanaList()
        {
            // string ZoneId = await WpfProcessClass.FindDbName();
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


        private void AutoDistSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.autoDistSearch.ContextMenu.Items.Clear();
            var list1 = this.CaseAppDistrictAreaList.OrderBy(x => x.unitnam).ToList();

            Style menuItemStyle = new Style(typeof(MenuItem));
            menuItemStyle.Setters.Add(new Setter(MenuItem.FontSizeProperty, 16.0)); // Adjust this value to change the text size

            foreach (CustomViewClasses.AreaListViewItem dist1 in list1)
            {
                if (this.SurveyThanaAreaList.FindAll(x => x.unitcod1 == dist1.unitcod).Count > 0)
                {
                    MenuItem mnui1 = new MenuItem()
                    {
                        Header = dist1.unitdesc1.Trim(),
                        Tag = dist1.unitcod,
                        Uid = "District",
                        Style = menuItemStyle // Apply the style to the MenuItem
                    };
                    mnui1.Click += autoSearch_ContextMenu_MouseClick;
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
            else if (uid1 == "Thana")
            {
                auc1 = this.autoThanaSearch;
                auc1.ItemsSource = this.CaseAppThanaAreaList;
            }
            else
            {
                auc1 = this.autoThanaSearch;
                auc1.ItemsSource = this.MouzaAreaList;
            }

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

        private async Task<bool> ValidateAreaSelection(string area1 = "ALL") // "DISTRICT" "THANA" "MOUZA"
        {
            string dist1 = (this.autoDistSearch.SelectedValue == null ? "BBBB" : this.autoDistSearch.SelectedValue.ToString().Substring(0, 4));
            string thana1 = (this.autoThanaSearch.SelectedValue == null ? "CCCCCC" : this.autoThanaSearch.SelectedValue.ToString().Substring(0, 6));
            //string mouza1 = (this.autoMouzaSearch.SelectedValue == null ? "XXXXXXXXXX" : this.autoMouzaSearch.SelectedValue.ToString());
            bool isValid = true;

            switch (area1)
            {
                case "DISTRICT":
                    if (dist1 != thana1.Substring(0, 4))
                    {
                        this.autoThanaSearch.SelectedValue = null;
                        //this.autoMouzaSearch.SelectedValue = null;
                        isValid = false;
                    }
                    break;
                //case "THANA":
                //    if (dist1 != thana1.Substring(0, 4))
                //        this.autoThanaSearch.SelectedValue = null;

                //    if (thana1 != mouza1.Substring(0, 6))
                //    {
                //        this.autoMouzaSearch.SelectedValue = null;
                //        isValid = false;
                //    }
                //    break;
                case "ALL":
                    if (this.autoDistSearch.SelectedValue == null || this.autoThanaSearch.SelectedValue == null /*|| this.autoMouzaSearch.SelectedValue == null*/)
                        return false;
                    break;
                default:
                    break;
            }
            //if (!isValid)
            //{
            //    this.lblThanaCode.Content = "";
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
                //this.autoMouzaSearch.SelectedValue = null;
                string tag1v = this.autoDistSearch.SelectedValue.ToString().Substring(0, 2) + "0000000";
                var div1 = this.CaseAppDivisionAreaList.FindAll(x => x.unitcod == tag1v).ToList();
                if (div1.Count > 0)
                {
                    this.lblDiviName.Content = div1[0].unitdesc1;
                    this.lblDiviName.Tag = div1[0].unitcod;
                }
            }
            //else if (name1 == "autoMouzaSearch")
            //{
            //    if (this.autoMouzaSearch.SelectedValue == null)
            //        return;

            //    string tag2 = this.autoMouzaSearch.SelectedValue.ToString();
            //    List<CustomViewClasses.AreaListViewItem> list1 = this.MouzaAreaList.FindAll(x => x.unitcod == tag2);
            //    if (list1.Count > 0)
            //    {
            //        this.lblThanaCode.Content = CustomFunctions.UnicodeNumEng2Ban(list1[0].unitcod.Substring(6, 3));
            //    }
            //}
            else
            {
                await this.ValidateAreaSelection(tag1);
            }
        }


        private async void AutoThanaSearch_PatternChanged(object sender, Dlrs31Wpfc00.UserControls.AutoComplete.AutoCompleteArgs args)
        {
            if (this.autoDistSearch.SelectedValue == null)
                return;

            string tag1 = this.autoDistSearch.SelectedValue.ToString().Substring(0, 5);
            if (string.IsNullOrEmpty(args.Pattern))
                args.CancelBinding = true;
            else
                args.DataSource = await this.GetAreaNameList(args.Pattern, tag1);// this.GetThanaName(args.Pattern, tag1);
            this.autoThanaSearch.ToolTip = null;
        }

        private async void BtnNewNext_Click(object sender, RoutedEventArgs e)
        {
            this.dgvApplicationList.ItemsSource = null;
            GetTotalCase();
            if (this.btnNewNext.Content.ToString() == "পরবর্তী উপজেলা নির্বাচন")
            {
                this.btnNewNext.Content = "উপজেলা নির্বাচিত হোক";

                this.sktpAreabx01.IsEnabled = true;

                dgvApplicationList.Visibility = Visibility.Collapsed;
                dgvApplicationList01.Visibility = Visibility.Collapsed;

                return;
            }
            if (this.autoThanaSearch.SelectedValue == null)
                return;

            this.btnNewNext.Content = "পরবর্তী উপজেলা নির্বাচন";
            this.sktpAreabx01.IsEnabled = false;
            this.dgvApplicationList.Visibility = Visibility.Visible;

        }


        private async void GetTotalCase()
        {
            try
            {
                if (!await this.ValidateAreaSelection("THANA"))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("Please select a valid Thana.");
                    return;
                }
                if (this.autoThanaSearch.SelectedValue == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহ করে থানা নির্বাচন করুন");
                    return;

                }

                string selectDist = this.autoDistSearch.Text;
                string selectThana = this.autoThanaSearch.Text;
                string districtName = selectDist.Substring(selectDist.IndexOf('-') + 2);
                string thanaName = selectThana.Substring(selectThana.IndexOf('-') + 2);
                string comcode = CustomBaseInfo.AppComCode;

                string selectedThana = this.autoThanaSearch.SelectedValue.ToString();
                string thanaCode = selectedThana.Substring(0, 6);
                string casetypeTag01 = ((ComboBoxItem)this.casetype.SelectedItem)?.Tag?.ToString();
                var parms = uimLsc1.SetParamTotalCaseInfo(comcode, thanaCode, casetypeTag01);

                string jsonResult = await WpfProcessClass.GetDlrsAppJsonData(parms);
                if (jsonResult != null)
                {
                    List<MouzaData> mouzaList = CustomFunctions.JsonStringToList<MouzaData>(jsonResult, "Table");

                    for (int i = 0; i < mouzaList.Count; i++)
                    {
                        mouzaList[i].dist = districtName;
                        mouzaList[i].thana = thanaName;
                        mouzaList[i].slnum = (i + 1).ToString();
                    }

                    this.dgvApplicationList.ItemsSource = null;
                    this.dgvApplicationList.ItemsSource = mouzaList;
                }
                else
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("ডাটা পাওয়া যায় নাই ", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }


        }

        public class MouzaData
        {
            public string slnum { get; set; }
            public string dist { get; set; }
            public string thana { get; set; }
            public string unitcod { get; set; }
            public string unitnam { get; set; }
            public string unittype { get; set; }
            public int total_kth { get; set; }
            public int total_sheet { get; set; }
            public int total_cases { get; set; }
        }

        public class OwnerData
        {
            public string slnum { get; set; }
            public string lscapplid { get; set; }
            public string lscapplid_sub { get; set; }
            public string sidetype { get; set; }
            public string prsname { get; set; }
            public string op_prsname { get; set; }
            public string shetnum { get; set; }
            public string aplystat { get; set; }
            public string khtnum { get; set; }
            public string pltnum { get; set; }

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
            this.dgvApplicationList01.ItemsSource = null;
            dgvApplicationList01.Visibility = Visibility.Visible;


            if (dgvApplicationList.SelectedItem is MouzaData selectedRow)
            {
                string unitcode = selectedRow.unitcod;
                string casetype = ((ComboBoxItem)this.casetype.SelectedItem).Tag.ToString();
                var pap1 = uimLsc1.SetParamTotalOwnerInfo(unitcode, casetype);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }



                this.ownerinfo = CustomFunctions.JsonStringToList<OwnerData>(JsonDs1a, "Table");




                for (int i = 0; i < this.ownerinfo.Count; i++)
                {
                    this.ownerinfo[i].slnum = (i + 1).ToString();
                }
                this.dgvApplicationList01.ItemsSource = this.ownerinfo;
            }
            else
            {
                MessageBox.Show("Please select a row in the main grid first.");
            }
        }



        private void dgvApplicationList_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.dgvApplicationList_MouseDoubleClick(sender, null);
        }

        private void cmbKhatStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.casetype.Foreground = ((ComboBoxItem)this.casetype.SelectedItem).Foreground;
        }
    }
}
