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

namespace Dlrs36Wpc05Case3031.AppGeneral
{
    /// <summary>
    /// Interaction logic for ucAppRegisterInfo.xaml
    /// </summary>
    public partial class ucAppRegisterInfo : UserControl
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
        // private List<OwnerData> ownerinfo = new List<OwnerData>();
        private uimLscCase3031 uimLsc1 = new uimLscCase3031();
        private bool FrmInitialized = false;
        public ucAppRegisterInfo()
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
                await this.BindZonesList();
                this.FrmInitialized = true;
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



        private async Task<bool> GetSurveyInformation()
        {
            string ZoneId = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            string ZoneDbName = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Uid.ToString();
            if (ZoneId == "XXXX")
                return await Task.FromResult(false);
           
            this.cmbRSNum.IsEnabled = true;

            //var pap1 = this.uimLinf1.SetParamForSurveyPrimaryInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: "%");
            //string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1, CustomBaseInfo.AppDbName);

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
                auc1 = this.autoMouzaSearch;
                auc1.ItemsSource = this.MouzaAreaList;
            }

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

        //private void AutoThanaSearch_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
        //{

        //}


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
            //if (!isValid)
            //{
            //    this.lblThanaCode.Content = "";
            //}
            return await Task.FromResult(true);
        }



        //private async Task<bool> ValidateAreaSelection(string area1 = "ALL") // "DISTRICT" "THANA" "MOUZA"
        //{
        //    string dist1 = (this.autoDistSearch.SelectedValue == null ? "BBBB" : this.autoDistSearch.SelectedValue.ToString().Substring(0, 4));
        //    string thana1 = (this.autoThanaSearch.SelectedValue == null ? "CCCCCC" : this.autoThanaSearch.SelectedValue.ToString().Substring(0, 6));
        //    //string mouza1 = (this.autoMouzaSearch.SelectedValue == null ? "XXXXXXXXXX" : this.autoMouzaSearch.SelectedValue.ToString());
        //    bool isValid = true;

        //    switch (area1)
        //    {
        //        case "DISTRICT":
        //            if (dist1 != thana1.Substring(0, 4))
        //            {
        //                this.autoThanaSearch.SelectedValue = null;
        //                //this.autoMouzaSearch.SelectedValue = null;
        //                isValid = false;
        //            }
        //            break;
        //        //case "THANA":
        //        //    if (dist1 != thana1.Substring(0, 4))
        //        //        this.autoThanaSearch.SelectedValue = null;

        //        //    if (thana1 != mouza1.Substring(0, 6))
        //        //    {
        //        //        this.autoMouzaSearch.SelectedValue = null;
        //        //        isValid = false;
        //        //    }
        //        //    break;
        //        case "ALL":
        //            if (this.autoDistSearch.SelectedValue == null || this.autoThanaSearch.SelectedValue == null || this.autoMouzaSearch.SelectedValue == null)
        //                return false;
        //            break;
        //        default:
        //            break;
        //    }
        //    //if (!isValid)
        //    //{
        //    //    this.lblThanaCode.Content = "";
        //    //}
        //    return await Task.FromResult(true);
        //}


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

        private void cmbKhatStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            this.cmbRptName.Foreground = ((ComboBoxItem)this.cmbRptName.SelectedItem).Foreground;
        }

        private async void BtnNewNext_Click(object sender, RoutedEventArgs e)
        {
            string rptName1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Tag.ToString();
            string rptUid1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Uid.ToString();

            if (rptName1 == "GRREPORT01")
            {
                List<CustomReportClasses.ReportGeneralInfo> PrintSrc = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);
                string selectedText = autoThanaSearch.SelectedText?.ToString();
                string thana = selectedText?.Substring(selectedText.IndexOf('-') + 2);
                string AppComCode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
                string unitcod1 = this.autoThanaSearch.SelectedValue.ToString();
                var pap1 = this.uimLsc1.SetAllRegister01(CompCode: AppComCode1, unitcod1a: unitcod1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                if (JsonDs1a == null)
                {
                    return;
                }

                string tag3 = this.autoMouzaSearch?.SelectedValue?.ToString();

                // Filter allItems based on tag3 if it is not null or empty
                var allItems = CustomFunctions.JsonStringToList<CustomReportClasses.ReportCaseApplication>(JsonDs1a, "Table");

                if (!string.IsNullOrWhiteSpace(tag3))
                {
                    // Only include items matching the selected tag3
                    allItems = allItems.Where(item => item.unitcod == tag3).ToList();
                }
                var pap1a = uimLinf1.SetParamForRsMouzaInfoList(CustomBaseInfo.AppComCode, this.cmbRSNum.SelectedValue.ToString(), unitcod1.Substring(0, 6));
                string JsonDs1aa = await WpfProcessClass.GetDlrsAppJsonData(pap1a);

                if (JsonDs1aa == null)
                {
                    return;
                }

                // Load MouzaAreaList based on tag3
                if (!string.IsNullOrWhiteSpace(tag3))
                {
                    this.MouzaAreaList = CustomFunctions
                        .JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1aa, "Table")
                        .Where(area => area.unitcod == tag3) // Filter by selected tag3
                        .ToList();
                }
                else
                {
                    this.MouzaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1aa, "Table");
                }

                // Use a dictionary for efficient lookup
                var areaDictionary = MouzaAreaList.ToDictionary(area => area.unitcod, area => area.unitnam);

                // Enrich allItems with unitdes
                foreach (var item in allItems)
                {
                    if (areaDictionary.TryGetValue(item.unitcod, out var unitnam))
                    {
                        item.unitdes = unitnam; // Assign unitdes if a match is found
                    }
                }

                var list3 = allItems
                    .Where(item => item.aplystat == "অনুমোদিত আবেদন" || item.aplystat == "আবেদন সম্পন্ন")
                    .ToList();

                foreach (var item in list3)
                {
                    if (item.grnum.StartsWith("O", StringComparison.OrdinalIgnoreCase))
                    {
                        item.status = "আপত্তি মামলা";
                        item.grnum = item.grnum.Length > 3 ? item.grnum.Substring(3) : string.Empty; // Remove first 3 characters
                    }
                    else if (item.grnum.StartsWith("A", StringComparison.OrdinalIgnoreCase))
                    {
                        item.status = "আপিল মামলা";
                        item.grnum = item.grnum.Length > 3 ? item.grnum.Substring(3) : string.Empty; // Remove first 3 characters
                    }
                }

                var reportParams = new CustomReportClasses.ReportGeneralInfo() { RptParVal1 = thana, RptParVal2 = "43" };
                LocalReport rpt1 = await CaseReportSetup.GetLocalReport("CaseInfo.RptGenRegister1", list3, null, new List<CustomReportClasses.ReportGeneralInfo> { reportParams });
                await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: "WindowTitle1", RptDisplayMode: "PrintLayout");
            }

            else if (rptName1 == "COURTFEE01")
            {
                if (this.autoThanaSearch.SelectedValue == null)
                    return;
                List<CustomReportClasses.ReportGeneralInfo> PrintSrc = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);
                string selectedText = this.autoMouzaSearch.SelectedText?.ToString();
                //     string mouza = selectedText?.Substring(selectedText.IndexOf('-') + 2);
                string AppComCode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
                string unitcod1 = this.autoThanaSearch.SelectedValue.ToString();
                string selectedText1 = this.autoDistSearch.SelectedText?.ToString();
                string zila = selectedText1?.Substring(selectedText1.IndexOf('-') + 2);
                string selectedText2 = this.autoThanaSearch.SelectedText?.ToString();
                string thana = selectedText2?.Substring(selectedText2.IndexOf('-') + 2);


                var pap1 = this.uimLsc1.SetAllRegister01(CompCode: AppComCode1, unitcod1a: unitcod1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                {

                    return;
                }
                //AppCustomClasses.ProcessAccessParams pap1 = uimGen1.SetParamAreaInfCodeBook(CustomBaseInfo.AppComCode, tag1.Substring(0, 6), "4");
                string tag2 = this.autoThanaSearch.SelectedValue.ToString();

                //AppCustomClasses.ProcessAccessParams pap1 = uimGen1.SetParamAreaInfCodeBook(CustomBaseInfo.AppComCode, tag1.Substring(0, 6), "4");
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                var pap12 = uimLinf1.SetParamForRsMouzaInfoList(CustomBaseInfo.AppComCode, rsnum1, tag2.Substring(0, 6));
                string JsonDs1aa = await WpfProcessClass.GetDlrsAppJsonData(pap12);
                if (JsonDs1a == null)
                    return;

                this.MouzaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1aa, "Table");

                // Step 1: Deserialize JSON into allItems
                var allItems = CustomFunctions.JsonStringToList<CustomReportClasses.ReportCaseApplication>(JsonDs1a, "Table");


                // Step 2: Enrich allItems with unitdes from MouzaAreaList
                foreach (var item in allItems)
                {
                    // Find the matching unitcod in MouzaAreaList
                    var matchingArea = MouzaAreaList.FirstOrDefault(area => area.unitcod == item.unitcod);
                    if (matchingArea != null)
                    {
                        // Assign unitdes from the matching AreaListViewItem
                        item.unitdes = matchingArea.unitnam;

                    }
                }
                //var allItems = CustomFunctions.JsonStringToList<CustomReportClasses.ReportCaseApplication>(JsonDs1a, "Table");
                var list3 = allItems.Where(item => item.aplystat == "অনুমোদিত আবেদন" || item.aplystat == "আবেদন সম্পন্ন").ToList();

                // Assuming 'status' is a property in ReportCaseApplication class
                foreach (var item in list3)
                {
                    if (item.grnum.StartsWith("O", StringComparison.OrdinalIgnoreCase))
                    {
                        item.status = "আপত্তি মামলা";
                        item.grnum = item.grnum.Length > 3 ? item.grnum.Substring(3) : string.Empty; // Remove first 3 characters
                    }
                    else if (item.grnum.StartsWith("A", StringComparison.OrdinalIgnoreCase))
                    {
                        item.status = "আপিল মামলা";
                        item.grnum = item.grnum.Length > 3 ? item.grnum.Substring(3) : string.Empty; // Remove first 3 characters
                    }
                }
                foreach (var item in list3)
                {
                    if (item.crnum.StartsWith("O", StringComparison.OrdinalIgnoreCase))
                    {
                        item.status = "আপত্তি মামলা";
                        item.crnum = item.crnum.Length > 3 ? item.crnum.Substring(3) : string.Empty; // Remove first 3 characters
                    }
                    else if (item.crnum.StartsWith("A", StringComparison.OrdinalIgnoreCase))
                    {
                        item.status = "আপিল মামলা";
                        item.crnum = item.crnum.Length > 3 ? item.crnum.Substring(3) : string.Empty; // Remove first 3 characters
                    }
                }

                // string jlno = selectedText?.Substring(0, 3);
                var reportParams = new CustomReportClasses.ReportGeneralInfo() { RptParVal1 = zila, RptParVal2 = thana };
                LocalReport rpt1 = await CaseReportSetup.GetLocalReport("CaseInfo.RptCourtFeeReg1", list3, null, new List<CustomReportClasses.ReportGeneralInfo> { reportParams });
                await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: "WindowTitle1", RptDisplayMode: "PrintLayout");

            }

            else if (rptName1 == "MOUJAWAR")
            {
                if (this.autoMouzaSearch.SelectedValue == null)
                    return;

                List<CustomReportClasses.ReportGeneralInfo> PrintSrc = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);
                string selectedText = autoThanaSearch.SelectedText?.ToString();
                string thana = selectedText?.Substring(selectedText.IndexOf('-') + 2);
                string selectedText1 = autoDistSearch.SelectedText?.ToString();
                string jila = selectedText1?.Substring(selectedText1.IndexOf('-') + 2);
                string AppComCode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
                string thanaCode = this.autoThanaSearch.SelectedValue.ToString();
                string Mouja = this.autoThanaSearch.SelectedValue.ToString();
                //string Mouja = "010510043";
                string Mouja1 = this.autoMouzaSearch.SelectedText?.ToString();
                string Mouja2 = Mouja1?.Substring(Mouja1.IndexOf('-') + 2);
                string jlno = Mouja1?.Substring(0, 3);
                var pap1 = this.uimLsc1.SetAllRegister01(CompCode: AppComCode1, unitcod1a: Mouja);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                {

                    return;
                }

                var allItems = CustomFunctions.JsonStringToList<CustomReportClasses.ReportCaseApplication>(JsonDs1a, "Table");
                var list3 = allItems.Where(item => item.aplystat == "অনুমোদিত আবেদন" || item.aplystat == "আবেদন সম্পন্ন").ToList();

                // Assuming 'status' is a property in ReportCaseApplication class
                foreach (var item in list3)
                {
                    if (item.grnum.StartsWith("O", StringComparison.OrdinalIgnoreCase))
                    {
                        item.status = "আপত্তি মামলা";
                        item.grnum = item.grnum.Length > 3 ? item.grnum.Substring(3) : string.Empty; // Remove first 3 characters
                    }
                    else if (item.grnum.StartsWith("A", StringComparison.OrdinalIgnoreCase))
                    {
                        item.status = "আপিল মামলা";
                        item.grnum = item.grnum.Length > 3 ? item.grnum.Substring(3) : string.Empty; // Remove first 3 characters
                    }
                }



                //var reportParams = new CustomReportClasses.ReportGeneralInfo() { RptParVal3 = jila, RptParVal4 = thana, RptParVal1= Mouja2, RptParVal2= jlno };
                var reportParams = new CustomReportClasses.ReportGeneralInfo() { RptParVal3 = jila, RptParVal4 = thana, RptParVal1 = Mouja2, RptParVal2 = jlno };
                // Generate and view the report
                LocalReport rpt1 = await CaseReportSetup.GetLocalReport("CaseInfo.RptMoujaOwariReg", list3, null, new List<CustomReportClasses.ReportGeneralInfo> { reportParams });
                await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: "Mouja Owari Report", RptDisplayMode: "PrintLayout");
            }



        }

        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {



        }

        private async void AutoMouzaSearch_GotFocus(object sender, RoutedEventArgs e)
        {

            this.MouzaAreaList.Clear();
            this.autoMouzaSearch.ContextMenu.Items.Clear();
            await this.ValidateAreaSelection("THANA");
            if (this.autoThanaSearch.SelectedValue == null)
                return;

            string tag1 = this.autoThanaSearch.SelectedValue.ToString();

            //AppCustomClasses.ProcessAccessParams pap1 = uimGen1.SetParamAreaInfCodeBook(CustomBaseInfo.AppComCode, tag1.Substring(0, 6), "4");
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


    }

}
