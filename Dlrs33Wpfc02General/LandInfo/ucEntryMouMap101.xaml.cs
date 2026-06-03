using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs31Wpfc00;
using Dlrs31Wpfc00.General;
using Dlrs31Wpfc00.UserControls;
using Dlrs33Wpfc02General.MapInfo;
using DocumentFormat.OpenXml.Drawing.Wordprocessing;
using GMap.NET;
using GMap.NET.WindowsForms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProjNet.CoordinateSystems;
using ProjNet.CoordinateSystems.Transformations;
using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms.Integration;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static Dlrs33Wpfc02General.MapInfo.JsonViwerWindow;

namespace Dlrs33Wpfc02General.LandInfo
{
    /// <summary>
    /// Interaction logic for ucEntryMouMap101.xaml
    /// </summary>
    public partial class ucEntryMouMap101 : System.Windows.Controls.UserControl
    {
        ////Point? lastCenterPositionOnTarget;
        ////Point? lastMousePositionOnTarget;
        ////Point? lastDragPoint;        
        private bool FrmInitialized = false;
        private string ZilaThanaMouzaName1 = "";
        private List<CustomReportClasses.RptKhatianList1> KhatianTransList1 = new List<CustomReportClasses.RptKhatianList1>();
        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();

        private List<CustomViewClasses.AreaListViewItem> SurveyThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> MouzaAreaList = new List<CustomViewClasses.AreaListViewItem>();

        private List<CustomViewClasses.PlotDataListViewItem> PlotDataList = new List<CustomViewClasses.PlotDataListViewItem>();


        private List<CustomViewClasses.MapFileListViewItem> MapFileList = new List<CustomViewClasses.MapFileListViewItem>();
        private List<CustomViewClasses.MapDataListViewItem> MapDataList = new List<CustomViewClasses.MapDataListViewItem>();

        //private List<CustomViewClasses.RsSheetInfoList> RsSheetInfoList1 = new List<CustomViewClasses.RsSheetInfoList>();
        private List<CustomViewClasses.MapSheetInfoList> MapSheetInfoList1 = new List<CustomViewClasses.MapSheetInfoList>();
        private List<CustomViewClasses.MapjsonListViewItem> MapjsonList = new List<CustomViewClasses.MapjsonListViewItem>();


        private uimLisGeneral uimGen1 = new uimLisGeneral();
        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();

        private string usrid1 = CustomBaseInfo.SignedInUserList[0].rescode;
        private string usrses1 = CustomBaseInfo.SignedInUserList[0].sessionid;
        private string termid1 = CustomBaseInfo.SignedInUserList[0].terminalid;
        private string sealid1 = CustomBaseInfo.SignedInUserList[0].sealid;
        private string sealdes1 = CustomBaseInfo.SignedInUserList[0].sealdesc;
        private DateTime rowtime1 = DateTime.Now;

        private string mappath1 = CustomBaseInfo.AppLocalDocsPath + @"DlrsMaps\Map_";  // @"C:\Temps\DlrsFiles\DlrsMaps\Map_";
        private string docpath1 = CustomBaseInfo.AppLocalDocsPath + @"DlrsDocs\Doc_";   //@"C:\Temps\DlrsFiles\DlrsDocs\Doc_";

        //----------------------------------------------------------
        private string mappath2 = CustomBaseInfo.AppDocsUrlList[0].localip_ftp + "LMSMAPS/Map_";
        private string docpath2 = CustomBaseInfo.AppDocsUrlList[0].localip_ftp + "LMSDOCS/Doc_";
        private string ftpuser = CustomBaseInfo.AppDocsUrlList[0].usernam;
        private string ftppass = CustomBaseInfo.AppDocsUrlList[0].passwrd;

        //---------------------------------------------------------
        private string selectedJsonContent = null;
        private WindowsFormsHost FORMHOST;// Host;
        private JsonViwerWindow JsonViwerWindow;

        //private string mappath2 = CustomBaseInfo.AppCloudDocsPath + @"DlrsMaps/Map_"; // "ftp://163.47.35.34/DlrsFiles/" // "ftp://123.200.23.60/DlrsFiles/"
        //private string docpath2 = CustomBaseInfo.AppCloudDocsPath + @"DlrsDocs/Doc_"; // "ftp://163.47.35.34/DlrsFiles/" // "ftp://123.200.23.60/DlrsFiles/"
        //private string ftpuser = "ZSOUSER01";   // "ZSOUSER01";
        //private string ftppass = "zso@a1";      // "zso@a2";
        //private string ftpuser = "ftpuser001";// "asitm7";
        //private string ftppass = "123321";// "asitm74321";

        #region --- Edited - 30-Aug-2020
        //testing sftp
        private string sftpStr1 = "";
        string host = CustomBaseInfo.AppDocsUrlList[0].realip;// @"yourSftpServer.com";
        string username = CustomBaseInfo.AppDocsUrlList[0].usernam;//"root";
        string password = CustomBaseInfo.AppDocsUrlList[0].passwrd;//@"p4ssw0rd";
        string port = "22";
        private string FolderDir = "/" + CustomBaseInfo.AppDocsUrlList[0].ftpdir + "/LMSMAPS/Map_";
        private string FolderDir1 = "/" + CustomBaseInfo.AppDocsUrlList[0].ftpdir + "/LMSMAPS";
        string rootdirectory = "";
        string SftpMapDir = "";
        //LMS4101/
        //------------------------------------------------
        #endregion  -- End of Edit
        //LsGeneralWpfSetup

        //------------------------------------------------

        private string tempFilePath = string.Empty;
        public ucEntryMouMap101()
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
                await this.PanelVisible(this.stkpIndex, false);
                await this.PanelVisible(this.stkpMapData, false);
                await this.PanelVisible(this.stkpMapInfo, false);
                await this.Objects_On_Init();
                ////this.ActivateAuthObjects();
                ////this.GetSectionInfData();
                ////this.btnShowList_Click(null, null)
            }
        }

        private async Task<bool> Objects_On_Init()
        {
            ////if (CustomBaseInfo.AppComCode == "4101")
            ////{
            ////    this.ftpuser = "ftpuser001";// "asitm7";
            ////    this.ftppass = "123321";// "asitm74321";
            ////}
            await this.GetSurveyInformation();
            this.stkpFindMuza.Visibility = Visibility.Visible;
            this.chkFtpPathselect.IsChecked = true;
            return await Task.FromResult(true);
        }

        private async Task<bool> PanelVisible(StackPanel _stkp1, bool _isVisible)
        {
            _stkp1.Visibility = _isVisible ? Visibility.Visible : Visibility.Collapsed;
            _stkp1.IsEnabled = _isVisible;
            return await Task.FromResult(true);
        }

        private async Task<bool> GetSurveyInformation()
        {
            var pap1 = uimLinf1.SetParamForSurveyPrimaryInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: "%");
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);
            this.SurveyList1.Clear();
            this.SurveyList1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptSurveyInfo01>(JsonDs1a, "Table");

            //this.SurveyList1.Clear();
            //int sl1 = 1;
            //foreach (DataRow dr1 in ds1.Tables[0].Rows)
            //{
            //    this.SurveyList1.Add(new CustomReportClasses.RptSurveyInfo01()
            //    {
            //        slnum = CustomFunctions.UnicodeNumEng2Ban(sl1.ToString()) + ".",
            //        rsnum = dr1["rsnum"].ToString(),
            //        rsnumb = CustomFunctions.UnicodeNumEng2Ban(dr1["rsnum"].ToString()),
            //        rsname = dr1["rsname"].ToString(),
            //        rsdesc = dr1["rsdesc"].ToString(),
            //        rsstatus = dr1["rsstatus"].ToString()
            //    });
            //    sl1++;
            //}
            this.SurveyList1 = this.SurveyList1.OrderByDescending(x => x.rsnum).ToList();
            this.cmbRSNum.ItemsSource = this.SurveyList1;
            this.cmbRSNum.IsEnabled = (this.SurveyList1.Count > 1);
            return await Task.FromResult(true);
        }
        //private void BuildRsInformationList(string rsnum1, string mouza1)
        //{
        //    this.RsSheetInfoList1.Clear();

        //    AppCustomClasses.ProcessAccessParams pap1 = uimLinf1.SetParamForRsSheetInfoList(CustomBaseInfo.AppComCode, rsnum1, mouza1);
        //    DataSet ds1 = WpfProcessClass.GetLmsDataSet(pap1);
        //    if (ds1 == null)
        //        return;

        //    this.RsSheetInfoList1 = ds1.Tables[0].DataTableToList<CustomViewClasses.RsSheetInfoList>();
        //}
        private void autoSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            string uid1 = ((MenuItem)sender).Uid.ToString();
            AutoComplete auc1 = (uid1 == "District" ? this.autoDistSearch : (uid1 == "Thana" ? this.autoThanaSearch : this.autoMouzaSearch));

            auc1.ItemsSource = (uid1 == "District" ? WpfProcessClass.DistrictAreaList : (uid1 == "Thana" ? WpfProcessClass.ThanaAreaList : this.MouzaAreaList));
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
            }
            else
            {
                await this.ValidateAreaSelection(tag1);
            }
        }

        private async Task<bool> ValidateAreaSelection(string area1 = "ALL") // "DIVISION"  "DISTRICT" "THANA" "MOUZA"
        {
            string dist1 = (this.autoDistSearch.SelectedValue == null ? "BBBB" : this.autoDistSearch.SelectedValue.ToString().Substring(0, 4));
            string thana1 = (this.autoThanaSearch.SelectedValue == null ? "CCCCCC" : this.autoThanaSearch.SelectedValue.ToString().Substring(0, 6));
            string mouza1 = (this.autoMouzaSearch.SelectedValue == null ? "XXXXXXXXXX" : this.autoMouzaSearch.SelectedValue.ToString());
            switch (area1)
            {
                case "DISTRICT":
                    if (dist1 != thana1.Substring(0, 4))
                    {
                        this.autoThanaSearch.SelectedValue = null;
                        this.autoMouzaSearch.SelectedValue = null;
                    }
                    break;
                case "THANA":
                    if (dist1 != thana1.Substring(0, 4))
                        this.autoThanaSearch.SelectedValue = null;

                    if (thana1 != mouza1.Substring(0, 6))
                    {
                        this.autoMouzaSearch.SelectedValue = null;
                    }
                    break;
                case "ALL":
                    if (this.autoDistSearch.SelectedValue == null || this.autoThanaSearch.SelectedValue == null || this.autoMouzaSearch.SelectedValue == null)
                        return await Task.FromResult(false);
                    break;
                default:
                    break;
            }

            return await Task.FromResult(true);
        }

        private async void BtnNewNext_Click(object sender, RoutedEventArgs e)
        {
            if (this.btnNewNext.Content.ToString() == "অন্য মৌজা")
            {
                this.stkpFindMuza.Visibility = Visibility.Visible;
                this.stkpFindMuza.IsEnabled = true;
                await this.PanelVisible(this.stkpIndex, false);
                await this.PanelVisible(this.stkpMapData, false);
                await this.PanelVisible(this.stkpMapInfo, false);
                await this.ClearControls();
                //this.ucPdf1.axAcroPDF1.src = "";
                this.ucMap1.MapImg1.Source = this.ucMap1.MapImg1NS.Source;
                this.ucMap1.Visibility = Visibility.Visible;
                //this.wfhPDFViewer1.Visibility = Visibility.Collapsed;
                this.ucMap1.slider1.Value = 1;
                this.btnNewNext.Content = "তথ্য দেখাও";
                return;
            }

            if (!await this.ValidateAreaSelection("ALL"))
                return;

            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string mouza1 = this.autoMouzaSearch.SelectedValue.ToString();
            ////this.BuildRsInformationList(rsnum1, mouza1);
            this.stkpFindMuza.IsEnabled = false;
            this.stkpFindMuza.Visibility = Visibility.Collapsed;
            await this.PanelVisible(this.stkpIndex, true);

            this.btnNewNext.Content = "অন্য মৌজা";
            await this.RetriveMapInfoList();
            this.BtnMapInfo_Click(null, null);

            this.ZilaThanaMouzaName1 = this.cmbRSNum.Text.Trim() + ",  বিভাগ : " + this.lblDiviName.Content.ToString().Trim() + ", জেলা : " + this.autoDistSearch.Text.Trim()
                                           + ", উপজেলা/থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

            if (CustomBaseInfo.AppUserLogLevel > 0)
                await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর মৌজা ম্যাপ ও দাগের তথ্য গ্রহণ ও উপস্থাপন প্রক্রিয়া শুরু করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry
        }

        private async Task<bool> ClearControls()
        {
            this.txtLandUse.Text = "";
            this.txtLandUse.Tag = "00000";
            this.lblLUType1.Content = "";
            this.lblLUType2.Content = "";
            this.lblZilaThanaMouza.Content = "";
            this.autoSheetSearch.SelectedValue = null;
            this.xctkIudFileNum.Value = 0;
            this.txtFileRmrk.Text = "";
            this.txtSheetNum.Text = "";
            this.txtFilePath.Text = "";
            this.txtFilePath.Tag = "";
            this.txtFilePath.Uid = "";
            this.txtFilePath.ToolTip = null;
            //this.ucPdf1.axAcroPDF1.src = "";
            this.ucMap1.Visibility = Visibility.Collapsed;
            this.ucMap2.Visibility = Visibility.Collapsed;
            //this.wfhPDFViewer1.Visibility = Visibility.Collapsed;
            this.dgvMapFileInfo.ItemsSource = null;
            this.dgvMapData.ItemsSource = null;
            this.dgvPlotData.ItemsSource = null;
            this.MapFileList.Clear();
            this.MapDataList.Clear();
            this.PlotDataList.Clear();
            return await Task.FromResult(true);
        }
        private async void BtnMapInfo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.txtFileRmrk.Text = "";
                this.xctkIudFileNum.Value = 0;
                this.txtSheetNum.Text = "";
                this.txtFilePath.Text = "";
                this.txtFilePath.Tag = "";
                this.txtFilePath.Uid = "";
                this.txtFilePath.ToolTip = null;
                this.txtPlotNum.Text = "";
                this.txtTPlotArea.Text = "";
                //this.ucPdf1.axAcroPDF1.src = "";
                this.ucMap1.Visibility = Visibility.Visible;
                //this.wfhPDFViewer1.Visibility = Visibility.Collapsed;
                this.dgvMapFileInfo.ItemsSource = null;
                this.dgvMapData.ItemsSource = null;
                this.dgvPlotData.ItemsSource = null;
                this.MapFileList.Clear();
                this.MapDataList.Clear();
                this.PlotDataList.Clear();

                if (this.autoSheetSearch.SelectedValue != null)
                {
                    this.txtSheetNum.Text = this.autoSheetSearch.SelectedValue.ToString();
                    await this.RetrivePlotInfo();
                    await this.RetriveMapInfo();
                    this.btnshowmap_Click(null, null);
                }
                await this.PanelVisible(this.stkpMapInfo, false);
                await this.PanelVisible(this.stkpMapData, true);
                await this.PanelVisible(this.stkpMapInfo, true);
                this.ucMap1.slider1.Value = 1;
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Map.Inf-5aa: " + exp.Message.ToString() + "\nপুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async Task<bool> RetriveMapjsonInfoList1()
        {
            try
            {
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();// CustomFunctions.UnicodeNumBan2Eng(this.txtVersNum.Text.Trim());
                string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();

                if (shetnum1 == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("ম্যাপের সম্পর্কিত পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK);
                    return await Task.FromResult(false);
                }
                var pap1 = uimLinf1.SetParamForMapjsonInfoList(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, __shetnum1: shetnum1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);

                DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
                if (ds1.Tables[0].Rows.Count == 0)
                {
                    return await Task.FromResult(false);
                }
                int i = 1;
                foreach (DataRow dr1 in ds1.Tables[1].Rows)
                {
                    this.MapjsonList.Add(new CustomViewClasses.MapjsonListViewItem()
                    {
                        slnum = i.ToString() + ".",
                        Ccod = dr1["Ccod"].ToString().Trim(),
                        Ucod = dr1["Ucod"].ToString().Trim(),
                        RsNum = dr1["RsNum"].ToString().Trim(),
                        ShtNum = dr1["ShtNum"].ToString().Trim(),
                        fds = dr1["fds"].ToString().Trim()
                    });

                    string compressedFds = dr1["fds"].ToString().Trim();
                    string decompressedFds = CustomFunctions.StrDecompress(compressedFds);
                    this.JsonViwerWindow.LoadGeoJSON(decompressedFds);
                    i++;
                }
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Map.Inf-5i: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
        }
        private async Task<bool> RetriveMapInfoList()
        {
            try
            {
                this.lvPagesIndex.ItemsSource = null;
                this.MapSheetInfoList1.Clear();
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                var pap1 = uimLinf1.SetParamForMapInfoList(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);

                this.MapSheetInfoList1 = CustomFunctions.JsonStringToList<CustomViewClasses.MapSheetInfoList>(JsonDs1a, "Table1");

                this.lvPagesIndex.ItemsSource = this.MapSheetInfoList1;

                this.ucMap1.txtMaptitle.Text = "জরিপ: " + this.cmbRSNum.Text.Trim() + ", বিভাগ: " + this.lblDiviName.Content.ToString().Trim().Substring(5)
                                               + ", জেলা: " + this.autoDistSearch.SelectedText.Trim().Substring(5)
                                               + ", উপজেলা/থানা: " + this.autoThanaSearch.SelectedText.Trim().Substring(5) + ", মৌজা: " + this.autoMouzaSearch.SelectedText.Trim().Substring(6)
                                               + ", জে.এল: " + this.autoMouzaSearch.SelectedText.Trim().Substring(0, 3);// + ", রেঃ সাঃ " + this.lblReSaNum.Content.ToString().Trim();

                this.lblZilaThanaMouza.Content = this.lblDiviName.Content.ToString().Trim().Substring(5) + " > " + this.autoDistSearch.SelectedText.Trim().Substring(5)
                                                + " > " + this.autoThanaSearch.SelectedText.Trim().Substring(5) + " > " + this.autoMouzaSearch.SelectedText.Trim().Substring(6);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Map.Inf-5: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
        }

        private async Task<bool> RetrivePlotInfo()
        {
            this.dgvPlotData.ItemsSource = null;
            this.PlotDataList.Clear();

            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();// CustomFunctions.UnicodeNumBan2Eng(this.txtVersNum.Text.Trim());
            string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();// CustomFunctions.UnicodeNumBan2Eng(this.txtSheetNum.Text.Trim());
            //string filename1 = this.mappath1 + "File_Not_Selected.jpg";
            if (rsnum1.Length == 0 && shetnum1.Length == 0)
            {
                this.ucMap1.MapImg1.Source = this.ucMap1.MapImg1NS.Source;
                //this.SetmapImageSource(filename1);
                return await Task.FromResult(false);
            }

            var pap1 = uimLinf1.SetParamForPlotDataSheet(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _shetnum1: shetnum1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);

            if (ds1.Tables[0].Rows.Count == 0)
            {
                return await Task.FromResult(false); ;
            }
            foreach (DataRow dr1 in ds1.Tables[0].Rows)
            {
                string lucode1 = dr1["lucode"].ToString().Trim();
                string lutype1 = "";
                string luname1 = "";
                var lu1a = WpfProcessClass.LandUseCategoryList.FindAll(x => x.lucode == lucode1).ToList();
                if (lu1a.Count > 0)
                {
                    lutype1 = lu1a[0].lutype.Trim();
                    luname1 = lucode1 + " - " + lu1a[0].luname.Trim();
                }
                string plt1 = dr1["pltnum"].ToString().Trim();
                string plt1a = (plt1.Contains("/") ? plt1.Substring(plt1.IndexOf("/") + 1) : plt1);
                long plt2 = long.Parse("0" + plt1a);
                string plta = Convert.ToDouble(dr1["tpltarea"]).ToString("###0.0000");
                var itm1a = new CustomViewClasses.PlotDataListViewItem()
                {
                    slnum = "",
                    pltnum = plt1,
                    pltnum2 = plt2.ToString("000000000000"),
                    pltarea = plta,
                    lutype = lutype1,
                    lucode = dr1["lucode"].ToString().Trim(),
                    luname = luname1
                };
                this.PlotDataList.Add(itm1a);
            }
            this.PlotDataList = this.PlotDataList.OrderBy(x => x.pltnum2).ToList();
            int k = 1;
            foreach (CustomViewClasses.PlotDataListViewItem item in this.PlotDataList)
            {
                item.slnum = k.ToString() + ".";
                k++;
            }
            this.dgvPlotData.ItemsSource = this.PlotDataList;
            return await Task.FromResult(true);
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9.]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private async Task<bool> RetriveMapInfo()
        {
            this.dgvMapData.ItemsSource = null;
            this.dgvMapFileInfo.ItemsSource = null;
            this.ucMap1.MapImg1.Source = this.ucMap1.MapImg1NS.Source;
            this.MapDataList.Clear();
            this.MapFileList.Clear();

            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();
            if (rsnum1.Length == 0 && shetnum1.Length == 0)
            {
                this.ucMap1.MapImg1.Source = this.ucMap1.MapImg1NS.Source;
                return await Task.FromResult(false);
            }

            var pap1 = uimLinf1.SetParamForMapDataSheet(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _shetnum1: shetnum1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
            if (ds1.Tables[0].Rows.Count == 0)
            {
                //System.Windows.MessageBox.Show("প্রদত্ত শীটে তথ্য পাওয়া যায় নাই।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation,
                //    MessageBoxResult.OK, MessageBoxOptions.None);
                return await Task.FromResult(false);
            }

            int i = 1;
            foreach (DataRow dr1 in ds1.Tables[1].Rows)
            {
                this.MapDataList.Add(new CustomViewClasses.MapDataListViewItem()
                {
                    slnum = i.ToString() + ".",
                    idnum = dr1["idnum"].ToString().Trim(),
                    xindex = dr1["xindex"].ToString().Trim(),
                    yindex = dr1["yindex"].ToString().Trim(),
                    zindex = dr1["zindex"].ToString().Trim(),
                    ecode = dr1["ecode"].ToString().Trim()
                });
                i++;
            }
            this.dgvMapData.ItemsSource = this.MapDataList;

            i = 1;
            foreach (DataRow dr1 in ds1.Tables[2].Rows)
            {
                var item1a = new CustomViewClasses.MapFileListViewItem()
                {
                    slnum = i.ToString() + ".",
                    mapfilenum = dr1["mapfilenum"].ToString().Trim(),
                    mapfilename = dr1["mapfilename"].ToString().Trim(),
                    mapfiletype = dr1["mapfiletype"].ToString().Trim(),
                    maptypecode = dr1["maptypecode"].ToString().Trim(),
                    maptypedesc = dr1["maptypecode"].ToString().Trim() + " - aaaaaaa",
                    mapfiledesc = dr1["mapfiledesc"].ToString().Trim(),
                    mapfiletime = dr1["mapfiletime"].ToString().Trim()
                };
                if (this.MapFileList.FindAll(x => x.mapfilenum.Trim() == dr1["mapfilenum"].ToString().Trim()).Count == 0)
                {
                    foreach (ComboBoxItem citem in this.cmbFileType.Items)
                    {
                        if (citem.Uid == item1a.maptypecode)
                        {
                            item1a.maptypedesc = "(" + citem.Content.ToString().Trim() + ")";
                            break;
                        }
                    }
                    this.MapFileList.Add(item1a);
                }
                i++;
            }

            this.dgvMapFileInfo.ItemsSource = this.MapFileList;
            return await Task.FromResult(true);

            ////string uid1 = ((ComboBoxItem)this.cmbMapImageNum.SelectedItem).Uid;
            ////string filename2 = unitcod1 + "_" + rsnum1 + "_" + shetnum1 + "_" + uid1 + ".jpg";
            ////string filename1 = this.mappath1 + filename2;

            ////if (this.chkFtpPathselect.IsChecked == true)
            ////{
            ////    ////this.FileDownload_Click(filename2);
            ////    this.DownloadFileFTP(filename2);
            ////    if (!File.Exists(this.tempFilePath))
            ////    {
            ////        this.ucMap1.MapImg1.Source = this.ucMap1.MapImg1NF.Source;
            ////        //this.tempFilePath = this.mappath1 + "File_Not_Found.jpg";
            ////        return;
            ////    }

            ////    this.SetmapImageSource(this.tempFilePath);
            ////}
            ////else
            ////{
            ////    if (!File.Exists(filename1))
            ////    {
            ////        this.ucMap1.MapImg1.Source = this.ucMap1.MapImg1NF.Source;
            ////        //filename1 = this.mappath1 + "File_Not_Found.jpg";
            ////        return;
            ////    }
            ////    this.SetmapImageSource(filename1);
            ////}
        }

        private async Task<bool> SetmapImageSource(string txtSender, string fileExt = ".JPG")
        {
            try
            {
                if (fileExt == ".JPG")
                {
                    this.ucMap1.Visibility = Visibility.Visible;
                    //this.wfhPDFViewer1.Visibility = Visibility.Collapsed;
                    Bitmap bmp = new Bitmap(txtSender);
                    ////Bitmap bitmap2 = LmsImageManager.ResizeImaze(bmp, 320, 240); // If resize required
                    Bitmap bitmap2 = bmp; // If resize not required

                    TypeConverter converter = TypeDescriptor.GetConverter(typeof(Bitmap));
                    string image = Convert.ToBase64String((byte[])converter.ConvertTo(bitmap2, typeof(byte[])));

                    // byte to image Convert
                    byte[] bytes = Convert.FromBase64String(image);
                    MemoryStream mem = new MemoryStream(bytes);
                    BitmapImage bmp2 = new BitmapImage();
                    bmp2.BeginInit();
                    bmp2.StreamSource = mem;
                    bmp2.EndInit();

                    this.ucMap1.MapImg1.Source = bmp2;
                }
                else if (fileExt == ".PDF")
                {
                    this.ucMap1.Visibility = Visibility.Collapsed;
                    Process myProcess = new Process();
                    string ProcessfileName = "Acrobat.exe";// chrome.exe";
                    myProcess.StartInfo.FileName = ProcessfileName;// "excel"; //"chrome.exe";//not the full application path
                    //                                               //myProcess.StartInfo.FileName = "firefox"; //"firefox.exe";//not the full application path
                    myProcess.StartInfo.Arguments = txtSender;// fs.Name;// ToString();// @"C:\Temps\test.pdf"; //"/A \"page=2=OpenActions\" C:\\example.pdf";
                    myProcess.Start();
                }
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Map.Inf-2: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }

        private async void BtnExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            /*
            try
            {
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();// CustomFunctions.UnicodeNumBan2Eng(this.txtVersNum.Text.Trim());
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();//  CustomFunctions.UnicodeNumBan2Eng(this.txtSheetNum.Text.Trim());

                if (this.MapDataList.Count == 0 || unitcod1.Length == 0 || rsnum1.Length == 0 || shetnum1.Length == 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("ম্যাপের সম্পর্কিত পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                         MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }
                int rnd1 = new Random().Next(10000, 99999);
                string FilePath = this.docpath1 + unitcod1 + "_" + rsnum1 + "_" + shetnum1 + "_" + rnd1 + ".xls";
                string filerDir = System.IO.Path.GetDirectoryName(FilePath);
                if (!Directory.Exists(filerDir))
                    FilePath = Environment.GetEnvironmentVariable("TEMP") + "\\Doc_" + unitcod1 + "_" + rsnum1 + "_" + shetnum1 + "_" + rnd1 + ".xls";

                MsExcel.Application xlapp1 = new MsExcel.Application
                {
                    Visible = false,
                    DisplayAlerts = false
                };

                MsExcel.Workbook excelworkBook;
                MsExcel.Worksheet excelSheet;

                excelworkBook = xlapp1.Workbooks.Add(Type.Missing);
                excelSheet = (MsExcel.Worksheet)excelworkBook.ActiveSheet;
                excelSheet.Name = "Sheet" + shetnum1;// CustomFunctions.UnicodeNumBan2Eng(this.txtSheetNum.Text.Trim());// "Test work sheet";
                excelSheet.Cells[1, 1] = "ID";
                excelSheet.Cells[1, 2] = "X";
                excelSheet.Cells[1, 3] = "Y";
                excelSheet.Cells[1, 4] = "Z";
                excelSheet.Cells[1, 5] = "CODE";
                int rowid = 2;
                foreach (CustomViewClasses.MapDataListViewItem item in this.MapDataList)
                {
                    excelSheet.Cells[rowid, 1] = item.idnum;
                    excelSheet.Cells[rowid, 2] = item.xindex;
                    excelSheet.Cells[rowid, 3] = item.yindex;
                    excelSheet.Cells[rowid, 4] = item.zindex;
                    excelSheet.Cells[rowid, 5] = item.ecode;
                    rowid++;
                }

                //string FilePath = Environment.GetEnvironmentVariable("TEMP") + "\\MapDataFile-" + rnd1 + ".xlsx"; // This File Name will be based on Mouza and Sheet No.
                excelworkBook.SaveAs(FilePath, MsExcel.XlFileFormat.xlExcel8); //Excel 97-2003 Workbook
                excelworkBook.Close();

                Process myProcess = new Process();
                //string ProcessfileName = (RenderFormat1 == "PDF" ? "chrome" : (RenderFormat1 == "Word" ? "winword" : (RenderFormat1 == "Excel" ? "excel" : "xxxxx")));
                string ProcessfileName = "excel";
                myProcess.StartInfo.FileName = ProcessfileName; //  "excel"; //"chrome.exe";//not the full application path
                                                                //  myProcess.StartInfo.FileName = "firefox"; //"firefox.exe";//not the full application path
                myProcess.StartInfo.Arguments = FilePath;       //  fs.Name;// ToString();// @"C:\Temps\test.pdf"; //"/A \"page=2=OpenActions\" C:\\example.pdf";
                myProcess.Start();

                string shetnum1b = CustomFunctions.UnicodeNumEng2Ban(shetnum1);
                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর ম্যাপ শীট নং-" + shetnum1b + " -এর ম্যাপের তথ্য (ডাটা) Excel File -এ সংরক্ষণ করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Map.Inf-2a: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            */
        }

        private void AutoDivSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.AutoAreaSearch_MouseDoubleClick(sender, null);
        }

        private void AutoDistSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.autoDistSearch.ContextMenu.Items.Clear();
            List<CustomViewClasses.AreaListViewItem> list1 = WpfProcessClass.DistrictAreaList.OrderBy(y => y.unitnam).ToList();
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

            string dist1 = this.autoDistSearch.SelectedValue.ToString().Substring(0, 4);
            List<CustomViewClasses.AreaListViewItem> list1 = WpfProcessClass.ThanaAreaList.FindAll(x => x.unitcod.Substring(0, 4) == dist1).OrderBy(y => y.unitnam).ToList();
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
            string dist1 = this.autoThanaSearch.SelectedValue.ToString().Substring(0, 6);
            List<CustomViewClasses.AreaListViewItem> list1 = this.MouzaAreaList.FindAll(x => x.unitcod.Substring(0, 6) == dist1).OrderBy(y => y.unitnam).ToList();
            foreach (CustomViewClasses.AreaListViewItem thana1 in list1)
            {
                MenuItem mnui1 = new MenuItem() { Header = thana1.unitdesc1.Trim(), Tag = thana1.unitcod, Uid = "Mouza" };
                mnui1.Click += autoSearch_ContextMenu_MouseClick;// this.autoMouzaSearch_ContextMenu_MouseClick;
                this.autoMouzaSearch.ContextMenu.Items.Add(mnui1);
            }
            this.AutoAreaSearch_MouseDoubleClick(sender, null);
        }

        private async Task<bool> DownloadFileFTP(string filename)
        {
            try
            {
                SftpClient sftp = port.Length > 0 ? new SftpClient(host, int.Parse(port), username, password) : new SftpClient(host, username, password);
                int rnd1 = new Random().Next(10000, 99999);
                sftp.Connect();

                this.tempFilePath = Environment.GetEnvironmentVariable("TEMP") + "\\R" + rnd1 + "_" + filename; // this.tempFilePath = @"C:\Temps\DlrsFiles1" + "\\R" + rnd1 + "_" + filename;                
                this.mappath2 = CustomBaseInfo.AppDocsUrlList[0].ftp_Folder + this.FolderDir;
                //this.mappath2 = sftp.WorkingDirectory + this.FolderDir;
                string sftpfullpath = this.mappath2 + filename;

                using (Stream fileStream = File.OpenWrite(this.tempFilePath))
                {
                    sftp.DownloadFile(sftpfullpath, fileStream);
                }
                sftp.Disconnect();

            }
            catch (Exception exp)
            {
                //MessageBox.Show(exp.Message);
                //this.tempFilePath = this.mappath1 + "File_Not_Found.jpg";
                this.tempFilePath = "NOTHING_FILE_SELECTED";
            }
            return await Task.FromResult(true);
        }

        //private void DownloadFileFTP(string filename)
        //{
        //    try
        //    {
        //        int rnd1 = new Random().Next(10000, 99999);

        //        this.tempFilePath = Environment.GetEnvironmentVariable("TEMP") + "\\R" + rnd1 + "_" + filename;
        //        string ftpfullpath = this.mappath2 + filename;

        //        using (WebClient request = new WebClient())
        //        {
        //            request.Credentials = new NetworkCredential(this.ftpuser, this.ftppass);
        //            byte[] fileData = request.DownloadData(ftpfullpath);

        //            using (FileStream file = File.Create(this.tempFilePath))
        //            {
        //                file.Write(fileData, 0, fileData.Length);
        //                file.Close();
        //            }
        //            //MessageBox.Show("Download Complete");
        //        }
        //    }
        //    catch (Exception exp)
        //    {
        //        //MessageBox.Show(exp.Message);
        //        //this.tempFilePath = this.mappath1 + "File_Not_Found.jpg";
        //        this.tempFilePath = "NOTHING_FILE_SELECTED";
        //    }
        //}

        private async Task<bool> SaveMapDataIntoDatabase(string shetnum1)
        {
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString(); // CustomFunctions.UnicodeNumBan2Eng(this.txtVersNum.Text.Trim());
                                                                    //string shetnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtSheetNum.Text.Trim());
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string shetnum2 = "XXXXXXXX";
            if (this.autoSheetSearch.SelectedValue != null)
                shetnum2 = this.autoSheetSearch.SelectedValue.ToString();

            if (this.MapDataList.Count == 0 || unitcod1.Length == 0 || rsnum1.Length == 0 || shetnum1.Length == 0 || shetnum1 != shetnum2)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("ম্যাপ সম্পর্কিত পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                        MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }

            string MapRef1 = this.txtFilePath.Tag.ToString();
            MapRef1 = (MapRef1.Length == 0 ? "This is a test map information" : MapRef1);
            string mapurl1 = this.mappath1 + unitcod1 + "_" + rsnum1 + "_" + shetnum1 + ".jpg";

            string AddEdit1 = "NEW";
            var pap1 = uimLinf1.SetParamForUpdateMapData(_CompCode: CustomBaseInfo.AppComCode, _MapDataList1: this.MapDataList, _rsnum1: rsnum1, _unitcod1: unitcod1,
               _shetnum1: shetnum1, _mapref1: MapRef1, _mapurl1: mapurl1, _usrid1: this.usrid1, _usrses1: this.usrses1, _termid1: this.termid1, _AddEdit1: AddEdit1);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            string shetnum1b = CustomFunctions.UnicodeNumEng2Ban(shetnum1);
            if (CustomBaseInfo.AppUserLogLevel > 0)
                await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর ম্যাপ শীট নং-" + shetnum1b + " -এর ম্যাপের তথ্য (ডাটা) সংযোজন করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry

            Xceed.Wpf.Toolkit.MessageBox.Show("ম্যাপ সম্পর্কিত তথ্য সঠিকভাবে সংরক্ষণ করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            return await Task.FromResult(true);
        }


        //private bool DeleteFTPfile(string filePath1)
        //{
        //    try
        //    {
        //        WebRequest webRequest = FtpWebRequest.Create(filePath1);
        //        webRequest.Credentials = new NetworkCredential(this.ftpuser, this.ftppass);
        //        FtpWebRequest ftpRequest = (FtpWebRequest)webRequest;
        //        ftpRequest.Method = WebRequestMethods.Ftp.DeleteFile;
        //        FtpWebResponse ftpResponse = (FtpWebResponse)webRequest.GetResponse();
        //        ftpResponse.Close();
        //        return true;
        //    }
        //    catch (Exception exp)
        //    {
        //        return false;
        //    }
        //}

        //private void SaveMapImageIntoFolder(string uid1)
        //{
        //    string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
        //    string rsnum1 = this.cmbRSNum.SelectedValue.ToString(); //CustomFunctions.UnicodeNumBan2Eng(this.txtVersNum.Text.Trim());
        //    string shetnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtSheetNum.Text.Trim());
        //    string shetnum2 = "XXXXXXXX";
        //    if (this.autoSheetSearch.SelectedValue != null)
        //        shetnum2 = this.autoSheetSearch.SelectedValue.ToString();

        //    //if (this.MapDataList.Count == 0 || unitcod1.Length == 0 || rsnum1.Length == 0 || shetnum1.Length == 0)
        //    if (unitcod1.Length == 0 || rsnum1.Length == 0 || shetnum1.Length == 0 || shetnum1 != shetnum2)
        //    {
        //        Xceed.Wpf.Toolkit.MessageBox.Show("ম্যাপের ছবি সম্পর্কিত পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle,
        //                MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
        //        return;
        //    }

        //    string FileExt1 = (this.wfhPDFViewer1.Visibility == Visibility.Visible ? ".PDF" : ".JPG");

        //    //string filePath = this.mappath1 + unitcod1 + "_" + rsnum1 + "_" + shetnum1 + ".jpg";
        //    string filePath1a = unitcod1 + "_" + rsnum1 + "_" + shetnum1 + "_" + uid1 + FileExt1;//".PDF" ".jpg";
        //    string filePath1 = (this.chkFtpPathselect.IsChecked == true ? this.mappath2 : this.mappath1) + filePath1a; // + unitcod1 + "_" + rsnum1 + "_" + shetnum1 + "_" + uid1 + FileExt1;//".PDF" ".jpg";
        //    string filepath2a = this.txtFilePath.Text.Trim();
        //    string filepath2 = this.txtFilePath.Tag.ToString().Trim();
        //    if (this.chkFtpPathselect.IsChecked == true)
        //    {
        //        WebClient client = new WebClient
        //        {
        //            Credentials = new System.Net.NetworkCredential(this.ftpuser, this.ftppass)
        //        };

        //        client.UploadProgressChanged += UploadProgressChanged;
        //        client.UploadFileCompleted += UploadCompletedCallback;

        //        client.UploadFileAsync(new Uri(filePath1), "STOR", filepath2);
        //    }


        //    string shetnum1b = CustomFunctions.UnicodeNumEng2Ban(shetnum1);
        //    if (CustomBaseInfo.AppUserLogLevel > 0)
        //        WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর ম্যাপ শীট নং-" + shetnum1b + " -এর ম্যাপের ফাইল \"" + filePath1a + "\" (" + filepath2a + ") সংযোজন করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry


        //    //else if (FileExt1 == ".JPG")
        //    //{
        //    //    PngBitmapEncoder encoder = new PngBitmapEncoder();
        //    //    encoder.Frames.Add(BitmapFrame.Create((BitmapSource)this.ucMap1.MapImg1.Source));
        //    //    using (FileStream stream = new FileStream(filePath1, FileMode.Create))
        //    //        encoder.Save(stream);
        //    //}
        //    else //if (FileExt1 == ".PDF")
        //    {
        //        System.IO.File.Copy(filepath2, filePath1, true);
        //    }
        //    //var encoder = new PngBitmapEncoder();
        //    //encoder.Frames.Add(BitmapFrame.Create((BitmapSource)this.ucMap1.MapImg1.Source));
        //    //using (FileStream stream = new FileStream(filePath, FileMode.Create))
        //    //    encoder.Save(stream);
        //    this.dgvMapFileInfo.ItemsSource = null;
        //    string filenum1 = (FileExt1.Contains("PDF") ? "P" : "J") + uid1;
        //    //int FileIndex1 = this.MapFileList.FindIndex(x => x.mapfilename.Trim().ToUpper() == filePath1.ToUpper());
        //    List<CustomViewClasses.MapFileListViewItem> FileExists1 = this.MapFileList.FindAll(x => x.mapfilenum.Trim() == filenum1);
        //    int slnum1 = this.MapFileList.Count + 1;

        //    if (FileExists1.Count == 0)
        //    {
        //        CustomViewClasses.MapFileListViewItem item1f = new CustomViewClasses.MapFileListViewItem()
        //        {
        //            slnum = slnum1.ToString() + ".",
        //            mapfilenum = filenum1, //(FileExt1.Contains("PDF") ? "P" : "J") + uid1,
        //            mapfilename = System.IO.Path.GetFileName(filePath1),
        //            mapfiletype = FileExt1.Replace(".", ""),
        //            mapfiledesc = this.txtFileRmrk.Text.Trim(),
        //            mapfiletime = DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt")
        //        };
        //        this.MapFileList.Add(item1f);
        //    }
        //    else
        //    {
        //        FileExists1[0].mapfiledesc = this.txtFileRmrk.Text.Trim();
        //        FileExists1[0].mapfiletime = DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt");
        //        //this.MapFileList[FileIndex1].mapfiledesc = this.txtFileRmrk.Text.Trim();
        //        //this.MapFileList[FileIndex1].mapfiletime = DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt");
        //    }
        //    this.dgvMapFileInfo.ItemsSource = this.MapFileList;
        //    this.SaveMapFilesInfoIntoDatabase(rsnum1, unitcod1, shetnum1);
        //    Xceed.Wpf.Toolkit.MessageBox.Show("ম্যাপের ছবি সঠিকভাবে সংরক্ষণ করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
        //}

        //------------------------------------
        //private void FileDownload_Click(string filename)
        //{
        //    int rnd1 = new Random().Next(10000, 99999);
        //    string ftpfullpath = this.mappath2 + filename;
        //    this.tempFilePath = Environment.GetEnvironmentVariable("TEMP") + "\\R" + rnd1 + "_" + filename;

        //    ////var ftpfullpath = mappath2 + filename;
        //    ////var localpath = mappath1 + filename;

        //    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpfullpath);
        //    request.Method = WebRequestMethods.Ftp.DownloadFile;
        //    request.KeepAlive = true;
        //    request.UsePassive = false;
        //    request.UseBinary = true;
        //    request.Credentials = new NetworkCredential(this.ftpuser, this.ftppass);

        //    if (!this.checkFileExists(request))
        //        return;

        //    FtpWebResponse response = (FtpWebResponse)request.GetResponse();

        //    Stream responseStream = response.GetResponseStream();
        //    StreamReader reader = new StreamReader(responseStream);
        //    using (FileStream writer = new FileStream(this.tempFilePath, FileMode.Create))
        //    {
        //        long length = response.ContentLength;
        //        int bufferSize = 2048;
        //        int readCount;
        //        byte[] buffer = new byte[2048];

        //        readCount = responseStream.Read(buffer, 0, bufferSize);
        //        while (readCount > 0)
        //        {
        //            writer.Write(buffer, 0, readCount);
        //            readCount = responseStream.Read(buffer, 0, bufferSize);
        //        }
        //    }
        //    reader.Close();
        //    response.Close();
        //}
        ////private bool checkFileExists(WebRequest request)
        //private bool checkFileExists(FtpWebRequest request)
        //{
        //    try
        //    {
        //        request.GetResponse();
        //        return true;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}
        private async void BtnSelectFile_Click(object sender, RoutedEventArgs e)
        {
            //<ComboBoxItem Content = "নতুন শীট সংযোজন" Tag = "NEWSHEET" Uid = "000" Foreground = "Brown" />
            //<ComboBoxItem Content = "ম্যাপের ডাটা ফাইল" Tag = "MAPDATA" Uid = "000" Foreground = "DarkCyan" />
            //<ComboBoxItem Content = "দাগের মোট পরিমাণ" Tag = "PLOTDATA" Uid = "000" Foreground = "Navy" />
            //<ComboBoxItem Content = "ম্যাপের সাধারণ ফাইল" Tag = "MAPIMAGE" Uid = "001" Foreground = "Purple" />
            //<ComboBoxItem Content = "সি.এস (CS) ম্যাপ ফাইল" Tag = "MAPIMAGE" Uid = "002" Foreground = "Purple" />
            //<ComboBoxItem Content = "এস.এ (SA) ম্যাপ ফাইল" Tag = "MAPIMAGE" Uid = "003" Foreground = "Purple" />
            //<ComboBoxItem Content = "আর.এস (RS) ম্যাপ ফাইল" Tag = "MAPIMAGE" Uid = "004" Foreground = "Purple" />
            //<ComboBoxItem Content = "সি.এস-আর.এস ওভারলে/পেন্টাগ্রাফ ফাইল" Tag = "MAPIMAGE" Uid = "005" Foreground = "Purple" />
            //<ComboBoxItem Content = "সি.এস-আর.এস-বর্তমান ওভারলে/পেন্টাগ্রাফ ফাইল" Tag = "MAPIMAGE" Uid = "006" Foreground = "Purple" />
            //<ComboBoxItem Content = "আর.এস-বর্তমান ওভারলে/পেন্টাগ্রাফ ফাইল (দাগ নম্বর বিহীন)" Tag = "MAPIMAGE" Uid = "007" Foreground = "Purple" />
            //<ComboBoxItem Content = "আর.এস-বর্তমান ওভারলে/পেন্টাগ্রাফ ফাইল (দাগ নম্বর সহ)" Tag = "MAPIMAGE" Uid = "008" Foreground = "Purple" />
            //<ComboBoxItem Content = "বর্তমান খসড়া ম্যাপ ফাইল (দাগ নম্বর বিহীন)" Tag = "MAPIMAGE" Uid = "009" Foreground = "Purple" />
            //<ComboBoxItem Content = "বর্তমান খসড়া ম্যাপ ফাইল (দাগ নম্বর সহ)" Tag = "MAPIMAGE" Uid = "010" Foreground = "Purple" />
            //< ComboBoxItem Content = "বর্তমান চূড়ান্ত ম্যাপ ফাইল" Tag = "MAPIMAGE" Uid = "019" Foreground = "Purple" />
            string type1 = ((ComboBoxItem)this.cmbFileType.SelectedItem).Tag.ToString().Trim();
            string uid1 = ((ComboBoxItem)this.cmbFileType.SelectedItem).Uid.ToString().Trim();
            switch (type1)
            {
                case "PLOTDATA":
                    await this.SelectPlotDataFile();
                    break;
                case "MAPDATA":
                    await this.SelectMapDataFile();
                    break;
                case "MAPIMAGE":
                    await this.SelectMapImageFile();
                    break;
                case "MAPJSONDATA":
                    await this.SelectMapjsonFile();
                    break;
            }
        }

        private async Task<bool> SelectMapjsonFile()
        {
            try
            {
                long threshold = 5000000L; // 5000 KB
                Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
                {
                    Title = "Select a JSON File",
                    Filter = "JSON Files|*.json"
                };

                this.txtFilePath.Text = "";
                this.txtFilePath.Tag = "";
                this.txtFilePath.Uid = "";
                this.txtFilePath.ToolTip = null;

                if (openFileDialog.ShowDialog() == false)
                    return await Task.FromResult(false);

                this.txtFilePath.Text = System.IO.Path.GetFileName(openFileDialog.FileName);
                this.txtFilePath.Tag = openFileDialog.FileName;
                this.txtFilePath.Uid = System.IO.Path.GetExtension(openFileDialog.FileName);
                this.txtFilePath.ToolTip = openFileDialog.FileName;

                long size = new FileInfo(openFileDialog.FileName).Length;
                if (size > threshold)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("File size exceeds 5000 KB. Please select a smaller file.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return await Task.FromResult(false);
                }

                string jsonFilePath = openFileDialog.FileName;
                string jsonContent;

                using (StreamReader reader = new StreamReader(jsonFilePath))
                {
                    jsonContent = await reader.ReadToEndAsync(); // Asynchronously read the file
                }
                this.selectedJsonContent = jsonContent;
                return await Task.FromResult(true);
            }
            catch (Exception exp)
            {
                // Handle any exceptions
                Xceed.Wpf.Toolkit.MessageBox.Show($"An error occurred while selecting the JSON file: {exp.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return await Task.FromResult(false);
            }
        }

        private async void BtnSaveFileInfo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string type1 = ((ComboBoxItem)this.cmbFileType.SelectedItem).Tag.ToString().Trim();
                string uid1 = int.Parse(this.xctkIudFileNum.Value.ToString()).ToString("000");// ((ComboBoxItem)this.cmbFileType.SelectedItem).Uid.ToString().Trim();
                string shetnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtSheetNum.Text.Trim());
                switch (type1)
                {
                    case "NEWSHEET":
                        await this.SaveNewSheetInfoIntoDatabase();
                        break;
                    case "PLOTDATA":
                        await this.SavePlotDataIntoDatabase(shetnum1);
                        break;
                    case "MAPDATA":
                        await this.SaveMapDataIntoDatabase(shetnum1);
                        break;
                    case "MAPIMAGE":
                        await this.SaveMapImageIntoFolder(uid1);
                        break;
                    case "MAPJSONDATA":
                        await this.SavejsonDataIntoDatabase(shetnum1, this.selectedJsonContent);
                        break;
                }
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Mouza.Map.Inf-1: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        //private async Task<bool> SavejsonDataIntoDatabase(string shetnum, string jsondata)
        //{
        //    try
        //    {
        //        if (this.selectedJsonContent == null)
        //        {
        //            MessageBox.Show("জিওজেসন ফাইলটি সিলেক্ট করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information);
        //            return false;
        //        }

        //        JObject geoJsonObject;
        //        try
        //        {
        //            geoJsonObject = JsonConvert.DeserializeObject<JObject>(jsondata);
        //        }
        //        catch (JsonException ex)
        //        {
        //            MessageBox.Show("Invalid GeoJSON format: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        //            return false;
        //        }

        //        var crs = geoJsonObject["crs"]?["properties"]?["name"]?.ToString() ?? "EPSG:4326";

        //        ICoordinateTransformation transform = null;
        //        if (!crs.Contains("EPSG:4326"))
        //        {
        //            if (crs.Contains("EPSG:32646") || crs.Contains("EPSG:32645"))
        //            {
        //                var csFactory = new CoordinateSystemFactory();
        //                var ctFactory = new CoordinateTransformationFactory();

        //                var sourceCs = csFactory.CreateFromWkt(
        //                    crs.Contains("EPSG:32646") ? CoordinateSystemWkt.EPSG32646 : CoordinateSystemWkt.EPSG32645);
        //                var targetCs = GeographicCoordinateSystem.WGS84;

        //                transform = ctFactory.CreateFromCoordinateSystems(sourceCs, targetCs);

        //                if (geoJsonObject["features"] is JArray featuresArray)
        //                {
        //                    foreach (var feature in featuresArray)
        //                    {
        //                        if (feature["geometry"] is JObject geometry && geometry["type"]?.ToString() == "Polygon")
        //                        {
        //                            if (geometry["coordinates"] is JArray coordinatesArray)
        //                            {
        //                                var transformedCoordinates = new JArray();
        //                                foreach (var ring in coordinatesArray)
        //                                {
        //                                    var transformedRing = new JArray();
        //                                    foreach (var coordinate in ring)
        //                                    {
        //                                        try
        //                                        {
        //                                            var point = new double[] { (double)coordinate[0], (double)coordinate[1] };
        //                                            var transformedPoint = transform.MathTransform.Transform(point);
        //                                            transformedRing.Add(new JArray(transformedPoint[0], transformedPoint[1]));
        //                                        }
        //                                        catch (Exception coordEx)
        //                                        {
        //                                            MessageBox.Show("Coordinate transformation failed: " + coordEx.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        //                                            return false;
        //                                        }
        //                                    }
        //                                    transformedCoordinates.Add(transformedRing);
        //                                }
        //                                geometry["coordinates"] = transformedCoordinates;
        //                            }
        //                        }
        //                    }
        //                }

        //                // Update CRS
        //                geoJsonObject["crs"] = JObject.Parse(@"{""type"":""name"",""properties"":{""name"":""EPSG:4326""}}");
        //            }
        //            else
        //            {
        //                MessageBox.Show($"Unsupported CRS: {crs}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        //                return false;
        //            }
        //        }

        //        jsondata = JsonConvert.SerializeObject(geoJsonObject);

        //        string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
        //        string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();

        //        var pap1 = uimLinf1.SetParamForUpdateMapFilesInfo1(CustomBaseInfo.AppComCode, jsondata, rsnum1, unitcod1, shetnum);
        //        string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1, CustomBaseInfo.AppDbName).ConfigureAwait(false);

        //        if (JsonDs1a == null)
        //        {
        //            MessageBox.Show("জিওজেসন ফাইলটি সংরক্ষণ করা করা সম্ভব হচ্ছে না.", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information);
        //            return false;
        //        }

        //        string shetnum1b = CustomFunctions.UnicodeNumEng2Ban(shetnum);
        //        if (CustomBaseInfo.AppUserLogLevel > 0)
        //            await WpfProcessClass.UpdateUserLogInfo($"{this.ZilaThanaMouzaName1} -এর ম্যাপ শীট নং-{shetnum1b} -এর দাগের তথ্য সংযোজন করা হয়েছে।", logtype1: "ZONELOG");

        //        MessageBox.Show("জিওজেসন ফাইলটি সংরক্ষণ করা হয়েছে,ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information);

        //        return true;
        //    }
        //    catch (Exception exp)
        //    {
        //        MessageBox.Show("Mouza.Map.Inf-1Map: " + exp.Message, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error);
        //        return false;
        //    }
        //}


        private async Task<bool> SavejsonDataIntoDatabase(string shetnum, string jsondata)
        {
            try
            {
                if (this.selectedJsonContent == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("জিওজেসন ফাইলটি সিলেক্ট করুন, ধন্যবাদ।",
                        CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                    return false;
                }

                JObject geoJsonObject;

                try
                {
                    geoJsonObject = JsonConvert.DeserializeObject<JObject>(jsondata);
                }
                catch (JsonException ex)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("Invalid GeoJSON format: " + ex.Message, "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                // Extract CRS (Coordinate Reference System) from the GeoJSON
                var crs = geoJsonObject["crs"]?["properties"]?["name"]?.ToString() ?? "EPSG:4326";
                ICoordinateTransformation transform = null;

                // If CRS is not EPSG:4326, attempt transformation
                if (!crs.Contains("EPSG:4326"))
                {
                    if (crs.Contains("EPSG:32646") || crs.Contains("EPSG:32645"))
                    {
                        var csFactory = new CoordinateSystemFactory();
                        var ctFactory = new CoordinateTransformationFactory();
                        var sourceCs = csFactory.CreateFromWkt(
                            crs.Contains("EPSG:32646") ? CoordinateSystemWkt.EPSG32646 : CoordinateSystemWkt.EPSG32645
                        );
                        var targetCs = GeographicCoordinateSystem.WGS84; // Target CRS is EPSG:4326 (WGS84)
                        transform = ctFactory.CreateFromCoordinateSystems(sourceCs, targetCs);

                        // Transform the coordinates in the GeoJSON
                        TransformCoordinates(geoJsonObject, transform);

                        // Update CRS in the GeoJSON object
                        geoJsonObject["crs"] = JObject.Parse(@"{""type"":""name"",""properties"":{""name"":""EPSG:4326""}}");
                    }
                    else
                    {
                        // Unsupported CRS
                        Xceed.Wpf.Toolkit.MessageBox.Show($"Unsupported CRS: {crs}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }
                }

                // Serialize the updated GeoJSON object back to string
                jsondata = JsonConvert.SerializeObject(geoJsonObject);

                // **Now Validate the Transformed GeoJSON**
                if (!IsValidGeoJson(geoJsonObject))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("জিওজেসন ডাটা সঠিক নয় বা প্রয়োজনীয় ফিল্ড অনুপস্থিত!",
                        CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                // Fetch values from UI elements
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();

                // Call the method to update map files info in the database
                var pap1 = uimLinf1.SetParamForUpdateMapFilesInfo1(CustomBaseInfo.AppComCode, jsondata, rsnum1, unitcod1, shetnum);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                if (JsonDs1a == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("জিওজেসন ফাইলটি সংরক্ষণ করা সম্ভব হচ্ছে না.",
                        CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                    return false;
                }

                // Convert sheet number to Bengali for logging
                string shetnum1b = CustomFunctions.UnicodeNumEng2Ban(shetnum);
                if (CustomBaseInfo.AppUserLogLevel > 0)
                {
                    await WpfProcessClass.UpdateUserLogInfo($"{this.ZilaThanaMouzaName1} -এর ম্যাপ শীট নং-{shetnum1b} -এর দাগের তথ্য সংযোজন করা হয়েছে।", logtype1: "ZONELOG");
                }

                // Success Message
                Xceed.Wpf.Toolkit.MessageBox.Show("জিওজেসন ফাইলটি সংরক্ষণ করা হয়েছে, ধন্যবাদ।",
                    CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                return true;
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Mouza.Map.Inf-1Map: " + exp.Message, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }


        // 🔹 Validate GeoJSON Structure
        private bool IsValidGeoJson(JObject geoJson)
        {
            if (geoJson == null) return false;

            // 1. Check that it is a FeatureCollection
            if (geoJson["type"]?.ToString() != "FeatureCollection")
                return false;

            // 2. Check that CRS is present and its properties contain the name "EPSG:4326"
            var crs = geoJson["crs"]?["properties"]?["name"]?.ToString();
            if (string.IsNullOrEmpty(crs) || (crs != "EPSG:4326" && crs != "EPSG:32646"))
            {
                return false;
            }


            // 3. Validate "features" array
            if (!(geoJson["features"] is JArray features) || features.Count == 0)
                return false;

            // 4. Loop through each feature to check its validity
            foreach (var feature in features)
            {
                // 4.1 Ensure the feature has geometry and it's a Polygon
                if (feature["geometry"] == null || feature["geometry"]["type"]?.ToString() != "Polygon")
                    return false;

                // 4.2 Validate the "coordinates" array for Polygon type
                var coordinates = feature["geometry"]["coordinates"];
                if (coordinates == null || !(coordinates is JArray coordinatesArray) || coordinatesArray.Count == 0)
                    return false;

                // 4.3 Loop through each ring of coordinates and validate them
                foreach (var ring in coordinatesArray)
                {
                    if (!(ring is JArray coordinateRing)) return false;
                    if (coordinateRing.Count < 3) return false;  // Polygons must have at least 3 coordinates

                    // 4.4 Validate each coordinate
                    foreach (var coord in coordinateRing)
                    {
                        if (!(coord is JArray point) || point.Count != 2) return false;

                        var lat = point[1];
                        var lon = point[0];

                        // Check if the coordinates are valid (numbers and within reasonable ranges)
                        if (!(lat.Type == JTokenType.Float || lat.Type == JTokenType.Integer)) return false;
                        if (!(lon.Type == JTokenType.Float || lon.Type == JTokenType.Integer)) return false;
                        if ((double)lat < -90 || (double)lat > 90) return false;  // Latitude must be between -90 and 90
                        if ((double)lon < -180 || (double)lon > 180) return false;  // Longitude must be between -180 and 180
                    }
                }

                // 4.5 Validate the "properties" field for required keys (FID, Id, Dag_No)
                var properties = feature["properties"];
                if (properties == null ||
                    properties["FID"] == null ||
                    properties["Id"] == null ||
                    properties["Dag_No"] == null)
                {
                    return false;  // Missing required properties
                }

                // 4.6 Additional checks for types
                if (!(properties["FID"] is JValue fid) || !(properties["Id"] is JValue id) || !(properties["Dag_No"] is JValue dagNo))
                    return false;

                // Validate types for "FID" and "Id" (should be integers), "Dag_No" should be a string
                //if (fid.Type != JTokenType.Integer || id.Type != JTokenType.Integer || dagNo.Type != JTokenType.String)
                //    return false;

                // 4.7 Optionally validate specific ranges or constraints for properties
                if ((int)fid < 0 || (int)id < 0)  // Example: FID and Id should not be negative
                    return false;
                if (string.IsNullOrWhiteSpace(dagNo.ToString()))  // Ensure Dag_No is not empty
                    return false;
            }

            // 5. If all validations passed
            return true;
        }

        private void TransformCoordinates(JObject geoJsonObject, ICoordinateTransformation transform)
        {
            if (geoJsonObject["features"] is JArray featuresArray)
            {
                foreach (var feature in featuresArray)
                {
                    if (feature["geometry"] is JObject geometry && geometry["type"]?.ToString() == "Polygon")
                    {
                        if (geometry["coordinates"] is JArray coordinatesArray)
                        {
                            var transformedCoordinates = new JArray();
                            foreach (var ring in coordinatesArray)
                            {
                                var transformedRing = new JArray();
                                foreach (var coordinate in ring)
                                {
                                    try
                                    {
                                        var point = new double[] { (double)coordinate[0], (double)coordinate[1] };
                                        var transformedPoint = transform.MathTransform.Transform(point);
                                        transformedRing.Add(new JArray(transformedPoint[0], transformedPoint[1]));
                                    }
                                    catch (Exception coordEx)
                                    {
                                        Xceed.Wpf.Toolkit.MessageBox.Show("Coordinate transformation failed: " + coordEx.Message,
                                            "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                                        return;
                                    }
                                }
                                transformedCoordinates.Add(transformedRing);
                            }
                            geometry["coordinates"] = transformedCoordinates;
                        }
                    }
                }
            }
        }

        private async Task<bool> SaveNewSheetInfoIntoDatabase()
        {
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString(); //CustomFunctions.UnicodeNumBan2Eng(this.txtVersNum.Text.Trim());
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string shetnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtSheetNum.Text.Trim());
            string shetnum2 = CustomFunctions.UnicodeNumBan2Eng(this.txtSheetNum2.Text.Trim());

            int shetnum1i = 0;
            bool IsConvInt1 = int.TryParse(shetnum1, out shetnum1i);

            int shetnum2i = 0;
            bool IsConvInt2 = int.TryParse(shetnum2, out shetnum2i);

            ///---------------

            if (shetnum1i <= 0 || shetnum2i <= 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("নতুন শীট নং সম্পর্কিত পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nনতুন শীট নং দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                        MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }

            //if (this.MapSheetInfoList1.FindAll(x => x.shetnum == shetnum1).Count > 0)
            //{
            //    Xceed.Wpf.Toolkit.MessageBox.Show("প্রদত্ত ম্যাপের শীট নং ইতোমধ্যে সংযুক্ত করা হয়েছে।\nনতুন শীট নং দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
            //             MessageBoxImage.Stop, MessageBoxResult.OK);
            //    return await Task.FromResult(false);
            //}

            if (unitcod1.Length == 0 || rsnum1.Length == 0 || shetnum1.Length == 0 || shetnum2.Length == 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("ম্যাপের শীট নং সম্পর্কিত পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                        MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }

            var Sheetlist1 = new List<string>();
            for (int i = shetnum1i; i <= shetnum2i; i++)
            {
                string shetnum1i1 = i.ToString("000");
                if (Sheetlist1.Contains(shetnum1i1))
                    continue;
                if (this.MapSheetInfoList1.FindAll(x => x.shetnum == shetnum1i1).Count == 0)
                    Sheetlist1.Add(shetnum1i1);
            }   
            //shetnum1 = shetnum1i.ToString("000");


            this.ucMap1.Visibility = Visibility.Visible;
            //this.wfhPDFViewer1.Visibility = Visibility.Collapsed;
            this.ucMap1.MapImg1.Source = this.ucMap1.MapImg1NS.Source;
            this.dgvMapData.ItemsSource = null;
            this.dgvPlotData.ItemsSource = null;
            this.dgvMapFileInfo.ItemsSource = null;
            this.MapDataList.Clear();
            this.PlotDataList.Clear();
            this.MapFileList.Clear();

            string MapRef1 = this.txtFileRmrk.Text.Trim();
            string mapurl1 = "";
            string AddEdit1 = "NEW";
            foreach (string shetnum1i1 in Sheetlist1)
            {
                shetnum1 = shetnum1i1; // Use the current sheet number from the list
                var pap1 = uimLinf1.SetParamForUpdateMapData(_CompCode: CustomBaseInfo.AppComCode, _MapDataList1: this.MapDataList, _rsnum1: rsnum1, _unitcod1: unitcod1,
               _shetnum1: shetnum1, _mapref1: MapRef1, _mapurl1: mapurl1, _usrid1: this.usrid1, _usrses1: this.usrses1, _termid1: this.termid1, _AddEdit1: AddEdit1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);

                string shetnum1b = CustomFunctions.UnicodeNumEng2Ban(shetnum1);
                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর ম্যাপ শীট নং-" + shetnum1b + " সংযোজন করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry
            }
            await this.RetriveMapInfoList();
            Xceed.Wpf.Toolkit.MessageBox.Show("ম্যাপ শীট নং সঠিকভাবে সংযোজন করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            return await Task.FromResult(true);
        }

        private async Task<bool> SavePlotDataIntoDatabase(string shetnum1)
        {
            //System.Windows.MessageBox.Show("এই বিষয়টি অল্প কিছুদিনের মধ্যেই কার্য্যকর হবে।\nধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning,
            //    MessageBoxResult.OK, MessageBoxOptions.None);

            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();// CustomFunctions.UnicodeNumBan2Eng(this.txtVersNum.Text.Trim());
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();

            //string shetnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtSheetNum.Text.Trim());
            string shetnum2 = "XXXXXXXX";
            if (this.autoSheetSearch.SelectedValue != null)
                shetnum2 = this.autoSheetSearch.SelectedValue.ToString();

            if (this.PlotDataList.Count == 0 || unitcod1.Length == 0 || rsnum1.Length == 0 || shetnum1.Length == 0 || shetnum1 != shetnum2)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("দাগ সম্পর্কিত পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                        MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
            this.dgvPlotData.ItemsSource = null;
            this.PlotDataList = this.PlotDataList.FindAll(x => decimal.Parse("0" + x.pltarea) > 0).ToList();
            this.dgvPlotData.ItemsSource = this.PlotDataList;


            //string mapurl1 = this.mappath1 + unitcod1 + "_" + rsnum1 + "_" + shetnum1 + ".jpg";
            string AddEdit1 = "NEW";
            var pap1 = uimLinf1.SetParamForUpdatePlotData(_CompCode: CustomBaseInfo.AppComCode, _PlotDataList1: this.PlotDataList, _rsnum1: rsnum1,
                _unitcod1: unitcod1, _shetnum1: shetnum1, _usrid1: this.usrid1, _usrses1: this.usrses1, _termid1: this.termid1, _AddEdit1: AddEdit1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            string shetnum1b = CustomFunctions.UnicodeNumEng2Ban(shetnum1);
            if (CustomBaseInfo.AppUserLogLevel > 0)
                await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর ম্যাপ শীট নং-" + shetnum1b + " -এর দাগের তথ্য সংযোজন করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry

            Xceed.Wpf.Toolkit.MessageBox.Show("দাগ সম্পর্কিত তথ্য সঠিকভাবে সংরক্ষণ করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            return await Task.FromResult(true);
        }

        private async Task<bool> SelectPlotDataFile()
        {
            //System.Windows.MessageBox.Show("এই বিষয়টি অল্প কিছুদিনের মধ্যেই কার্য্যকর হবে।\nধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning,
            //    MessageBoxResult.OK, MessageBoxOptions.None);

            /*
            try
            {
                long threshold = 500000L;
                Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
                {
                    Title = "Select an Excel File",
                    Filter = "All supported Excel|*.xls;*.xlsx"
                };
                this.txtFilePath.Text = "";
                this.txtFilePath.Tag = "";
                this.txtFilePath.Uid = "";
                this.txtFilePath.ToolTip = null;

                if (openFileDialog.ShowDialog() == false)
                    return await Task.FromResult(false);

                this.txtFilePath.Text = System.IO.Path.GetFileName(openFileDialog.FileName);
                this.txtFilePath.Tag = openFileDialog.FileName;
                this.txtFilePath.Uid = System.IO.Path.GetExtension(openFileDialog.FileName);
                this.txtFilePath.ToolTip = openFileDialog.FileName;

                long size = new FileInfo(openFileDialog.FileName).Length;    // "File size > 500Kb";

                if (size > threshold)
                    return await Task.FromResult(false);

                string txtSender = openFileDialog.FileName;
                this.PlotDataList.Clear();
                this.dgvPlotData.ItemsSource = null;

                MsExcel.Application xlapp1 = new MsExcel.Application
                {
                    Visible = false,
                    DisplayAlerts = false
                };


                MsExcel.Workbook xlWorkbook = xlapp1.Workbooks.Open(txtSender);
                MsExcel._Worksheet xlWorksheet = xlWorkbook.Sheets[1];
                MsExcel.Range xlRange = xlWorksheet.UsedRange;

                int rowCount = xlRange.Rows.Count;
                int colCount = xlRange.Columns.Count;

                //iterate over the rows and columns and print to the console as it appears in the file
                //excel is not zero based!!
                for (int i = 2; i <= rowCount; i++)
                {
                    this.PlotDataList.Add(new CustomViewClasses.PlotDataListViewItem()
                    {
                        slnum = i.ToString(),
                        pltnum = xlRange.Cells[i, 2].Value2.ToString().Trim(),
                        pltnum2 = long.Parse(xlRange.Cells[i, 2].Value2.ToString().Trim()).ToString("000000000000"),
                        pltarea = Convert.ToDouble(xlRange.Cells[i, 3].Value2).ToString("###0.0000").Trim()
                    });
                }

                //cleanup
                GC.Collect();
                GC.WaitForPendingFinalizers();

                //rule of thumb for releasing com objects:
                //  never use two dots, all COM objects must be referenced and released individually
                //  ex: [somthing].[something].[something] is bad

                //release com objects to fully kill excel process from running in the background
                Marshal.ReleaseComObject(xlRange);
                Marshal.ReleaseComObject(xlWorksheet);

                //close and release
                xlWorkbook.Close();
                Marshal.ReleaseComObject(xlWorkbook);

                //quit and release
                xlapp1.Quit();
                Marshal.ReleaseComObject(xlapp1);
                this.PlotDataList = this.PlotDataList.OrderBy(x => x.pltnum2).ToList();
                int k = 1;
                foreach (CustomViewClasses.PlotDataListViewItem item in this.PlotDataList)
                {
                    item.slnum = k.ToString() + ".";
                    k++;
                }
                this.dgvPlotData.ItemsSource = this.PlotDataList;
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Map.Inf-5xls: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            */

            return await Task.FromResult(true);
        }

        private async Task<bool> SelectMapDataFile()
        {
            try
            {
                long threshold = 500000L;
                Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
                {
                    Title = "Select a Text File",
                    Filter = "All supported Text|*.txt"
                };
                this.txtFilePath.Text = "";
                this.txtFilePath.Tag = "";
                this.txtFilePath.Uid = "";
                this.txtFilePath.ToolTip = null;

                if (openFileDialog.ShowDialog() == false)
                    return await Task.FromResult(false);

                this.txtFilePath.Text = System.IO.Path.GetFileName(openFileDialog.FileName);
                this.txtFilePath.Tag = openFileDialog.FileName;
                this.txtFilePath.Uid = System.IO.Path.GetExtension(openFileDialog.FileName);
                this.txtFilePath.ToolTip = openFileDialog.FileName;

                long size = new FileInfo(openFileDialog.FileName).Length;    // "File size > 500Kb";

                if (size > threshold)
                    return await Task.FromResult(false);

                string txtSender = openFileDialog.FileName;

                this.dgvMapData.ItemsSource = null;
                this.MapDataList.Clear();
                string[] lines = File.ReadAllLines(txtSender);
                int i = 1;
                foreach (string line in lines)
                {
                    string[] l1 = line.Split(',');
                    //if(l1.Length == 5)
                    this.MapDataList.Add(new CustomViewClasses.MapDataListViewItem()
                    {
                        slnum = i.ToString() + ".",
                        idnum = l1[0].Trim(),
                        xindex = l1[1].Trim(),
                        yindex = l1[2].Trim(),
                        zindex = l1[3].Trim(),
                        ecode = l1[4].Trim()
                    });
                    i++;
                }
                this.dgvMapData.ItemsSource = this.MapDataList;

            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Map.Inf-3: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
        }

        private async Task<bool> SaveMapImageIntoFolder(string uid1)
        {
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString(); //CustomFunctions.UnicodeNumBan2Eng(this.txtVersNum.Text.Trim());
            string shetnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtSheetNum.Text.Trim());
            string shetnum2 = "XXXXXXXX";
            if (this.autoSheetSearch.SelectedValue != null)
                shetnum2 = this.autoSheetSearch.SelectedValue.ToString();

            //if (this.MapDataList.Count == 0 || unitcod1.Length == 0 || rsnum1.Length == 0 || shetnum1.Length == 0)
            if (unitcod1.Length == 0 || rsnum1.Length == 0 || shetnum1.Length == 0 || shetnum1 != shetnum2)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("ম্যাপের ছবি সম্পর্কিত পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle,
                        MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
            string FileExt1 = ".JPG";// (this.wfhPDFViewer1.Visibility == Visibility.Visible ? ".PDF" : ".JPG");
            SftpClient sftp = this.port.Length > 0 ? new SftpClient(host, int.Parse(port), username, password) : new SftpClient(host, username, password);

            //string filePath = this.mappath1 + unitcod1 + "_" + rsnum1 + "_" + shetnum1 + ".jpg";


            //-- Correction on 16-Sep-2020
            //string filePath1a = unitcod1 + "_" + rsnum1 + "_" + shetnum1 + "_" + uid1 + FileExt1;//".PDF" ".jpg";

            string typecode1 = ((ComboBoxItem)this.cmbFileType.SelectedItem).Uid.ToString();
            string filePath1a = CustomBaseInfo.AppComCode + "_" + unitcod1 + "_" + rsnum1 + "_" + shetnum1 + "_" + typecode1 + "_" + uid1 + FileExt1;//".PDF" ".jpg";

            if (this.chkFtpPathselect.IsChecked == true)
            {
                sftp.Connect();
                this.mappath2 = CustomBaseInfo.AppDocsUrlList[0].ftp_Folder + this.FolderDir;// sftp.WorkingDirectory + this.FolderDir;
            }

            string filePath1 = (this.chkFtpPathselect.IsChecked == true ? this.mappath2 : this.mappath1) + filePath1a; // + unitcod1 + "_" + rsnum1 + "_" + shetnum1 + "_" + uid1 + FileExt1;//".PDF" ".jpg";
            string filepath2a = this.txtFilePath.Text.Trim();
            string filepath2 = this.txtFilePath.Tag.ToString().Trim();
            if (this.chkFtpPathselect.IsChecked == true && sftp.IsConnected == true)
            {

                var stream = new FileStream(filepath2, FileMode.Open);

                // Set progress bar maximum on foreground thread
                //uploadProgress.Maximum = (int)stream.Length;
                // Upload with progress callback
                sftp.ChangeDirectory(CustomBaseInfo.AppDocsUrlList[0].ftp_Folder + this.FolderDir1);
                //sftp.ChangeDirectory(sftp.WorkingDirectory + this.FolderDir1);

                sftp.UploadFile(stream, System.IO.Path.GetFileName(filePath1));
                sftp.Disconnect();
            }

            string shetnum1b = CustomFunctions.UnicodeNumEng2Ban(shetnum1);
            if (CustomBaseInfo.AppUserLogLevel > 0)
                await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর ম্যাপ শীট নং-" + shetnum1b + " -এর ম্যাপের ফাইল \"" + filePath1a + "\" (" + filepath2a + ") সংযোজন করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry


            else //if (FileExt1 == ".PDF")
            {
                System.IO.File.Copy(filepath2, filePath1, true);
            }

            this.dgvMapFileInfo.ItemsSource = null;
            string filenum1 = (FileExt1.Contains("PDF") ? "P" : "J") + uid1;
            List<CustomViewClasses.MapFileListViewItem> FileExists1 = this.MapFileList.FindAll(x => x.mapfilenum.Trim() == filenum1);
            int slnum1 = this.MapFileList.Count + 1;

            if (FileExists1.Count == 0)
            {
                CustomViewClasses.MapFileListViewItem item1f = new CustomViewClasses.MapFileListViewItem()
                {
                    slnum = slnum1.ToString() + ".",
                    mapfilenum = filenum1, //(FileExt1.Contains("PDF") ? "P" : "J") + uid1,
                    mapfilename = System.IO.Path.GetFileName(filePath1),
                    mapfiletype = FileExt1.Replace(".", ""),
                    maptypecode = typecode1,
                    maptypedesc = typecode1 + " - aaaaaaa",
                    mapfiledesc = this.txtFileRmrk.Text.Trim(),
                    mapfiletime = DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt")
                };

                foreach (ComboBoxItem citem in this.cmbFileType.Items)
                {
                    if (citem.Uid == item1f.maptypecode)
                    {
                        item1f.maptypedesc = "(" + citem.Content.ToString().Trim() + ")";
                        break;
                    }
                }
                this.MapFileList.Add(item1f);
            }
            else
            {
                FileExists1[0].mapfiledesc = this.txtFileRmrk.Text.Trim();
                FileExists1[0].mapfiletime = DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt");
            }
            this.dgvMapFileInfo.ItemsSource = this.MapFileList;
            await this.SaveMapFilesInfoIntoDatabase(rsnum1, unitcod1, shetnum1);
            Xceed.Wpf.Toolkit.MessageBox.Show("ম্যাপের ছবি সঠিকভাবে সংরক্ষণ করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            return await Task.FromResult(true);
        }

        private async Task<bool> SelectMapImageFile()
        {
            try
            {
                long threshold = 5000000L;
                Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
                {
                    Title = "Select an image file",
                    Filter = "All supported images|*.jpg;*.jpeg;*.png;*.gif;*.pdf|JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|Portable Network Graphic (*.png)|*.png|Portable Document File (*.pdf)|*.pdf"
                };

                if (openFileDialog.ShowDialog() == false)
                    return await Task.FromResult(false);

                this.txtFilePath.Text = System.IO.Path.GetFileName(openFileDialog.FileName);
                this.txtFilePath.Tag = openFileDialog.FileName;// System.IO.Path.GetFileName(openFileDialog.FileName);
                this.txtFilePath.Uid = System.IO.Path.GetExtension(openFileDialog.FileName).ToUpper();
                this.txtFilePath.ToolTip = openFileDialog.FileName;

                string fileExt1 = System.IO.Path.GetExtension(openFileDialog.FileName).ToUpper();

                long size = new FileInfo(openFileDialog.FileName).Length;    // "File size > 5000Kb";

                if (size > threshold)
                    return await Task.FromResult(false);

                await this.SetmapImageSource(openFileDialog.FileName, fileExt1);

                ////////Bitmap bitmap2 = LmsImageManager.ResizeImaze(bmp, 320, 240); // If resize required
                ////Bitmap bitmap2 = bmp; // If resize not required

                ////TypeConverter converter = TypeDescriptor.GetConverter(typeof(Bitmap));
                ////string image = Convert.ToBase64String((byte[])converter.ConvertTo(bitmap2, typeof(byte[])));

                ////// byte to image Convert
                ////byte[] bytes = Convert.FromBase64String(image);
                ////MemoryStream mem = new MemoryStream(bytes);
                ////BitmapImage bmp2 = new BitmapImage();
                ////bmp2.BeginInit();
                ////bmp2.StreamSource = mem;
                ////bmp2.EndInit();

                ////this.ucMap1.MapImg1.Source = bmp2;
                ////////if (this.chkAutoClose.IsChecked == true)
                ////////    this.btnCloseMemPhoto_Click(null, null);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Map.Inf.Gen-2: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }

        private async Task<bool> SaveMapFilesInfoIntoDatabase(string rsnum1, string unitcod1, string shetnum1)
        {
            string MapRef1 = this.txtFilePath.Tag.ToString();
            MapRef1 = (MapRef1.Length == 0 ? "This is map information" : MapRef1);
            string mapurl1 = "";
            string AddEdit1 = "NEW";
            var pap1 = uimLinf1.SetParamForUpdateMapFilesInfo(_CompCode: CustomBaseInfo.AppComCode, _MapDataList1: this.MapFileList, _unitcod1: unitcod1, _rsnum1: rsnum1,
               _shetnum1: shetnum1, _mapref1: MapRef1, _mapurl1: mapurl1, _usrid1: this.usrid1, _usrses1: this.usrses1, _termid1: this.termid1, _AddEdit1: AddEdit1);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            string shetnum1b = CustomFunctions.UnicodeNumEng2Ban(shetnum1);
            if (CustomBaseInfo.AppUserLogLevel > 0)
                await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর ম্যাপ শীট নং-" + shetnum1b + " -এর ম্যাপের ফাইলের তথ্য বিবরণী সংরক্ষণ করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry

            return await Task.FromResult(true);
        }

        private async Task<bool> UploadCompletedCallback(object sender, UploadFileCompletedEventArgs e)
        {
            this.stkpMapImage.Opacity = 1;
            //this.stkpMapImage.Visibility = Visibility.Visible;
            this.stkpFileInfo.Visibility = Visibility.Collapsed;
            return await Task.FromResult(true);
        }

        private async Task<bool> UploadProgressChanged(object sender, UploadProgressChangedEventArgs e)
        {
            this.stkpMapImage.Opacity = 0.5;
            //this.stkpMapImage.Visibility = Visibility.Collapsed;
            this.stkpFileInfo.Visibility = Visibility.Visible;
            txtbUploadpro.Text = $"{e.UserState} uploaded {(e.BytesSent / 1048576.0).ToString("0.00")} MB of {(e.TotalBytesToSend / 1048576.0).ToString("##.##")} MB. {e.ProgressPercentage} % complete...";
            return await Task.FromResult(true);
        }

        private async void AutoSheetSearch_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
        {
            string tag1 = this.cmbRSNum.SelectedValue.ToString().Trim();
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

        private void AutoSheetSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.autoSheetSearch.ContextMenu.Items.Clear();
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            //var list1 = this.RsSheetInfoList1.FindAll(x => x.unitcod == unitcod1 && x.rsnum == rsnum1).OrderBy(y => y.shetnum).ToList();
            List<CustomViewClasses.MapSheetInfoList> list1 = this.MapSheetInfoList1.FindAll(x => x.unitcod == unitcod1 && x.rsnum == rsnum1).OrderBy(y => y.shetnum).ToList();

            foreach (CustomViewClasses.MapSheetInfoList sht1 in list1)
            {
                MenuItem mnui1 = new MenuItem() { Header = sht1.shetdesc.Trim(), Tag = sht1.shetnum, Uid = unitcod1, CommandParameter = rsnum1 };
                mnui1.Click += this.autoSheetSearch_ContextMenu_MouseClick; ;
                this.autoSheetSearch.ContextMenu.Items.Add(mnui1);
            }
            //this.AutoAreaSearch_MouseDoubleClick(sender, null);
        }

        private void autoSheetSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            string unitcod1 = ((MenuItem)sender).Uid.ToString();
            string rsnum1 = ((MenuItem)sender).CommandParameter.ToString();
            //this.autoSheetSearch.ItemsSource = this.RsSheetInfoList1.FindAll(x => x.unitcod == unitcod1 && x.rsnum == rsnum1).ToList();
            this.autoSheetSearch.ItemsSource = this.MapSheetInfoList1.FindAll(x => x.unitcod == unitcod1 && x.rsnum == rsnum1).ToList();
            this.autoSheetSearch.SelectedValue = ((MenuItem)sender).Tag.ToString().Trim();
            this.autoSheetSearch.ToolTip = ((MenuItem)sender).Header.ToString().Trim();
        }

        private void lvPagesIndexLabel_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                System.Windows.Controls.Label lbl1 = (System.Windows.Controls.Label)sender;
                if (lbl1.Tag == null)
                    return;

                this.autoSheetSearch.ItemsSource = this.MapSheetInfoList1;
                this.autoSheetSearch.SelectedValue = lbl1.Tag.ToString();
                this.BtnMapInfo_Click(null, null);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Map.Inf-5bb: " + exp.Message.ToString() + "\nপুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void CmbRSNum_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.autoDistSearch.SelectedValue = null;
            this.autoThanaSearch.SelectedValue = null;
            this.autoMouzaSearch.SelectedValue = null;
            this.autoSheetSearch.SelectedValue = null;
            this.lblDiviName.Content = "";
            this.lblDiviName.Tag = "";

            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            var pap1 = uimLinf1.SetParamForSurveyThanaInfoList(CustomBaseInfo.AppComCode, rsnum1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            this.SurveyThanaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");
        }

        private void lvPagesIndex_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Space || e.Key == Key.Return)
            {
                CustomViewClasses.MapSheetInfoList itm1 = (CustomViewClasses.MapSheetInfoList)lvPagesIndex.SelectedItem;
                int idx1 = this.MapSheetInfoList1.FindIndex(x => x.shetnum == itm1.shetnum);
                this.lvPagesIndex.SelectedIndex = idx1;
                System.Windows.Controls.Label lbl1 = new System.Windows.Controls.Label() { Content = itm1.shetnumb, Tag = itm1.shetnum };
                this.lvPagesIndexLabel_MouseDoubleClick(lbl1, null);
            }
        }

        private async void BtnSavePlotInfo_Click(object sender, RoutedEventArgs e)
        {
            if (this.autoSheetSearch.SelectedValue == null)
                return;

            string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();
            await this.SavePlotDataIntoDatabase(shetnum1);
        }

        private void BtnAddEditPlot_Click(object sender, RoutedEventArgs e)
        {
            if (this.autoSheetSearch.SelectedValue == null)
                return;

            this.dgvPlotData.ItemsSource = null;
            string pltnum1 = int.Parse("0" + this.txtPlotNum.Text.Trim()).ToString().Trim();
            string pltarea1 = decimal.Parse("0" + this.txtTPlotArea.Text.Trim()).ToString("###0.0000");
            string luname1 = this.txtLandUse.Text.Trim();
            if (luname1.Length == 0)
            {
                this.txtLandUse.Tag = "00000";
                this.lblLUType1.Content = "";
                this.lblLUType2.Content = "";
            }
            string lucode1 = this.txtLandUse.Tag.ToString();
            string lutype1 = this.lblLUType2.Content.ToString();
            int plindex1 = this.PlotDataList.FindIndex(x => x.pltnum.Trim() == pltnum1);
            CustomViewClasses.PlotDataListViewItem item1 = new CustomViewClasses.PlotDataListViewItem();
            if (plindex1 < 0)
            {
                plindex1 = this.PlotDataList.Count + 1;
                string plt1a = (pltnum1.Contains("/") ? pltnum1.Substring(pltnum1.IndexOf("/") + 1) : pltnum1);
                string pltnum2a = long.Parse("0" + plt1a).ToString("000000000000");

                item1 = new CustomViewClasses.PlotDataListViewItem()
                {
                    slnum = plindex1.ToString() + ".",
                    pltnum = pltnum1,
                    pltnum2 = pltnum2a,
                    pltarea = pltarea1,
                    lucode = lucode1,
                    luname = luname1,
                    lutype = lutype1
                };
                this.PlotDataList.Add(item1);
            }
            else
            {
                item1 = this.PlotDataList[plindex1];
                item1.pltarea = pltarea1;
                item1.lutype = lutype1;
                item1.lucode = lucode1;
                item1.luname = luname1;
            }
            this.dgvPlotData.ItemsSource = this.PlotDataList;
            this.dgvPlotData.ScrollIntoView(item1);
            this.txtPlotNum.Text = "";
            this.txtTPlotArea.Text = "";
            this.txtLandUse.Tag = "00000";
            this.txtLandUse.Text = "";
            this.lblLUType1.Content = "";
            this.lblLUType2.Content = "";
        }

        private void DgvPlotData_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvPlotData.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvPlotData.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }

        private async void DgvPlotData_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.dgvPlotData.Items.Count == 0)
                return;

            if (this.dgvPlotData.SelectedIndex < 0)
                this.dgvPlotData.SelectedIndex = 0;

            int index1 = this.dgvPlotData.SelectedIndex;
            CustomViewClasses.PlotDataListViewItem item1 = this.PlotDataList[index1];

            this.txtPlotNum.Text = item1.pltnum;
            this.txtTPlotArea.Text = item1.pltarea;

            this.txtLandUse.Tag = "00000";
            this.txtLandUse.Text = "";
            this.lblLUType1.Content = "";
            this.lblLUType2.Content = "";
            var lu1a = WpfProcessClass.LandUseCategoryList.FindAll(x => x.lucode == item1.lucode).ToList();
            if (lu1a.Count > 0)
            {
                this.txtLandUse.Text = lu1a[0].ludesc.Trim();
                this.txtLandUse.Tag = lu1a[0].lucode;
                this.lblLUType1.Content = lu1a[0].mluname;
                this.lblLUType2.Content = lu1a[0].lutype;// .mluname;
            }
            await this.HighlightPolygonOnMap(item1.pltnum);
        }

        private async Task<bool> HighlightPolygonOnMap(string dagNumber)
        {
            foreach (GMapPolygon polygon in this.JsonViwerWindow.geoJsonOverlay.Polygons)
            {
                await ResetPolygonStyle(polygon);
            }

            foreach (var polygon in this.JsonViwerWindow.geoJsonOverlay.Polygons)
            {
                if (polygon.Tag != null && polygon.Tag.ToString() == dagNumber)
                {

                    PointLatLng center = await this.GetPolygonCenter(polygon);
                    this.JsonViwerWindow.gMapControl1.Position = center;
                    this.JsonViwerWindow.gMapControl1.Zoom = 20;
                    polygon.Stroke = new System.Drawing.Pen(System.Drawing.Color.FromArgb(255, 0, 0), 2);
                    polygon.Fill = new SolidBrush(System.Drawing.Color.FromArgb(0, System.Drawing.Color.Red));
                    return await Task.FromResult(true);
                }
            }
            //Xceed.Wpf.Toolkit.MessageBox.Show("ম্যাপের ছবি সঠিকভাবে সংরক্ষণ করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            Xceed.Wpf.Toolkit.MessageBox.Show($"Polygon with DAG number {dagNumber} not found on the map.", "Polygon Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
            return await Task.FromResult(true);
        }

        public async Task<bool> ResetPolygonStyle(GMapPolygon polygon)
        {
            polygon.Stroke = new System.Drawing.Pen(System.Drawing.Color.FromArgb(0xFF, 0x9F, 0x2A)); // Default black outline
            polygon.Fill = new SolidBrush(System.Drawing.Color.FromArgb(0, System.Drawing.Color.Green)); // Default semi-transparent blue fill
            return await Task.FromResult(true);
        }

        private async Task<PointLatLng> GetPolygonCenter(GMapPolygon polygon)
        {
            double latSum = 0;
            double lngSum = 0;
            int pointCount = polygon.Points.Count;

            foreach (var point in polygon.Points)
            {
                latSum += point.Lat;
                lngSum += point.Lng;
            }
            var Point1 = new PointLatLng(latSum / pointCount, lngSum / pointCount);
            //return new PointLatLng(latSum / pointCount, lngSum / pointCount);
            return await Task.FromResult(Point1);
        }

        private void DgvPlotData_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.DgvPlotData_MouseDoubleClick(null, null);
        }

        private async void BtnExportToExcel2_Click(object sender, RoutedEventArgs e)
        {

            /*
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();// CustomFunctions.UnicodeNumBan2Eng(this.txtVersNum.Text.Trim());
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();//  CustomFunctions.UnicodeNumBan2Eng(this.txtSheetNum.Text.Trim());

            if (this.PlotDataList.Count == 0 || unitcod1.Length == 0 || rsnum1.Length == 0 || shetnum1.Length == 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("ম্যাপের সম্পর্কিত পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                    MessageBoxImage.Stop, MessageBoxResult.OK);
                return;
            }
            int rnd1 = new Random().Next(10000, 99999);
            string FilePath = this.docpath1 + unitcod1 + "_" + rsnum1 + "_" + shetnum1 + "_" + rnd1 + ".xls";

            string filerDir = System.IO.Path.GetDirectoryName(FilePath);
            if (!Directory.Exists(filerDir))
                FilePath = Environment.GetEnvironmentVariable("TEMP") + "\\Doc_" + unitcod1 + "_" + rsnum1 + "_" + shetnum1 + "_" + rnd1 + ".xls";


            MsExcel.Application xlapp1 = new MsExcel.Application
            {
                Visible = false,
                DisplayAlerts = false
            };

            MsExcel.Workbook excelworkBook;
            MsExcel.Worksheet excelSheet;

            excelworkBook = xlapp1.Workbooks.Add(Type.Missing);
            excelSheet = (MsExcel.Worksheet)excelworkBook.ActiveSheet;
            excelSheet.Name = "Sheet" + shetnum1;// CustomFunctions.UnicodeNumBan2Eng(this.txtSheetNum.Text.Trim());// "Test work sheet";
            excelSheet.Cells[1, 1] = "Sl No";
            excelSheet.Cells[1, 2] = "Plot No";
            excelSheet.Cells[1, 3] = "Plot Area";
            excelSheet.Cells[1, 4] = "L.Use Code";
            excelSheet.Cells[1, 5] = "Land Use";
            excelSheet.Cells[1, 6] = "Land Type";

            int rowid = 2;
            foreach (CustomViewClasses.PlotDataListViewItem item in this.PlotDataList)
            {
                excelSheet.Cells[rowid, 1] = item.slnum;
                excelSheet.Cells[rowid, 2] = item.pltnum;
                excelSheet.Cells[rowid, 3] = item.pltarea;
                excelSheet.Cells[rowid, 4] = item.lucode;
                excelSheet.Cells[rowid, 5] = item.luname;
                excelSheet.Cells[rowid, 6] = item.lutype;
                rowid++;
            }

            excelworkBook.SaveAs(FilePath, MsExcel.XlFileFormat.xlExcel8); //Excel 97-2003 Workbook
            excelworkBook.Close();

            Process myProcess = new Process();
            //string ProcessfileName = (RenderFormat1 == "PDF" ? "chrome" : (RenderFormat1 == "Word" ? "winword" : (RenderFormat1 == "Excel" ? "excel" : "xxxxx")));
            string ProcessfileName = "excel";
            myProcess.StartInfo.FileName = ProcessfileName; //  "excel"; //"chrome.exe";//not the full application path
                                                            //  myProcess.StartInfo.FileName = "firefox"; //"firefox.exe";//not the full application path
            myProcess.StartInfo.Arguments = FilePath;       //  fs.Name;// ToString();// @"C:\Temps\test.pdf"; //"/A \"page=2=OpenActions\" C:\\example.pdf";
            myProcess.Start();

            string shetnum1b = CustomFunctions.UnicodeNumEng2Ban(shetnum1);
            if (CustomBaseInfo.AppUserLogLevel > 0)
                await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর ম্যাপ শীট নং-" + shetnum1b + " -এর দাগের তথ্য (ডাটা) Excel File -এ সংরক্ষণ করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry
            */
        }

        private void DgvMapFileInfo_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvMapFileInfo.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvMapFileInfo.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }

        private void DgvMapFileInfo_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return) // || e.Key == Key.Space)
                this.DgvMapFileInfo_MouseDoubleClick(null, null);
        }

        private async void DgvMapFileInfo_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

            if (this.dgvMapFileInfo.Items.Count == 0)
                return;

            if (this.dgvMapFileInfo.SelectedIndex < 0)
                this.dgvMapFileInfo.SelectedIndex = 0;

            int index1 = this.dgvMapFileInfo.SelectedIndex;
            CustomViewClasses.MapFileListViewItem item1 = this.MapFileList[index1];

            //string uid1 = ((ComboBoxItem)this.cmbMapImageNum.SelectedItem).Uid;
            string filename2 = item1.mapfilename.Substring(4);// unitcod1 + "_" + rsnum1 + "_" + shetnum1 + "_" + uid1 + ".jpg";
            string filename1 = this.mappath1 + filename2;

            string fileext1 = "." + item1.mapfiletype.Trim();
            this.ucMap1.Visibility = Visibility.Visible;
            //this.wfhPDFViewer1.Visibility = Visibility.Collapsed;
            if (this.chkFtpPathselect.IsChecked == true)
            {
                ////this.FileDownload_Click(filename2);
                await this.DownloadFileFTP(filename2);
                if (!File.Exists(this.tempFilePath))
                {
                    this.ucMap1.MapImg1.Source = this.ucMap1.MapImg1NS.Source;
                    //this.tempFilePath = this.mappath1 + "File_Not_Found.jpg";
                    return;
                }

                await this.SetmapImageSource(this.tempFilePath, fileext1);
            }
            else
            {
                if (!File.Exists(filename1))
                {
                    this.ucMap1.MapImg1.Source = this.ucMap1.MapImg1NS.Source;
                    //filename1 = this.mappath1 + "File_Not_Found.jpg";
                    return;
                }
                await this.SetmapImageSource(filename1, fileext1);
            }
        }

        private async void BtnRemoveMapFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.dgvMapFileInfo.SelectedIndex < 0)
                    return;
                CustomViewClasses.MapFileListViewItem item1 = (CustomViewClasses.MapFileListViewItem)this.dgvMapFileInfo.SelectedItem;
                string Filenam1 = item1.mapfilename.Trim();
                string filenum1 = item1.mapfilenum;

                MessageBoxResult msgresult = Xceed.Wpf.Toolkit.MessageBox.Show("আপনি কি [" + item1.slnum + " (" + filenum1 + ") " + Filenam1 + "] ফাইলটি স্থায়ীভাবে মুছে ফেলতে চান?",
                              CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
                if (msgresult != MessageBoxResult.Yes)
                    return;

                string rsnum1 = this.cmbRSNum.SelectedValue.ToString(); //CustomFunctions.UnicodeNumBan2Eng(this.txtVersNum.Text.Trim());
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();// CustomFunctions.UnicodeNumBan2Eng(this.txtSheetNum.Text.Trim());

                string filePath1 = (this.chkFtpPathselect.IsChecked == true ? this.mappath2 : this.mappath1) + Filenam1.Substring(4);//".PDF" ".jpg";
                bool IsFileDelete = false;
                if (this.chkFtpPathselect.IsChecked == true)
                {
                    IsFileDelete = await this.DeleteFTPfile(filePath1);

                    ////WebRequest webRequest = FtpWebRequest.Create(filePath1);
                    ////webRequest.Credentials = new NetworkCredential(this.ftpuser, this.ftppass);
                    ////FtpWebRequest ftpRequest = (FtpWebRequest)webRequest;
                    ////ftpRequest.Method = WebRequestMethods.Ftp.DeleteFile;
                    ////FtpWebResponse ftpResponse = (FtpWebResponse)webRequest.GetResponse();
                    ////ftpResponse.Close();
                }
                else
                {
                    System.IO.File.Delete(filePath1);
                    IsFileDelete = true;
                }
                if (!IsFileDelete)
                {
                    MessageBoxResult msgresult1 = Xceed.Wpf.Toolkit.MessageBox.Show(item1.slnum + " (" + filenum1 + ") " + Filenam1
                        + "\nফাইলটি পাওয়া যায় নাই। কেবলমাত্র টেবিলে রেকর্ডটি কি মুছে ফেলতে চান?",
                           CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
                    if (msgresult1 != MessageBoxResult.Yes)
                        return;
                }

                this.dgvMapFileInfo.ItemsSource = null;
                this.MapFileList = this.MapFileList.FindAll(x => x.mapfilenum.Trim() != filenum1).ToList();
                this.dgvMapFileInfo.ItemsSource = this.MapFileList;
                await this.SaveMapFilesInfoIntoDatabase(rsnum1, unitcod1, shetnum1);

                //------------------
                //this.ucPdf1.axAcroPDF1.src = "";
                //this.ucMap1.MapImg1.Source = this.ucMap1.MapImg1NS.Source;

                //this.ucMap1.Visibility = Visibility.Visible;
                //this.wfhPDFViewer1.Visibility = Visibility.Collapsed;
                //this.ucMap1.slider1.Value = 1;
                //---------------------
                string shetnum1b = CustomFunctions.UnicodeNumEng2Ban(shetnum1);
                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর ম্যাপ শীট নং-" + shetnum1b + " -এর ম্যাপের ফাইল \"" + Filenam1 + "\" স্থায়ীভাবে মুছে ফেলা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry

                Xceed.Wpf.Toolkit.MessageBox.Show("ফাইলটি স্থায়ীভাবে মুছে ফেলা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Mouza.Map.Inf-1: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async Task<bool> DeleteFTPfile(string filePath1)
        {
            try
            {
                SftpClient sftp = port.Length > 0 ? new SftpClient(host, int.Parse(port), username, password) : new SftpClient(host, username, password);
                sftp.Connect();
                sftp.DeleteFile(filePath1);
                sftp.Disconnect();
            }
            catch (Exception exp)
            {
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }

        private async void BtnUpdateMapFileList_Click(object sender, RoutedEventArgs e)
        {
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString(); //CustomFunctions.UnicodeNumBan2Eng(this.txtVersNum.Text.Trim());
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();// CustomFunctions.UnicodeNumBan2Eng(this.txtSheetNum.Text.Trim());
            await this.SaveMapFilesInfoIntoDatabase(rsnum1, unitcod1, shetnum1);

            Xceed.Wpf.Toolkit.MessageBox.Show("ম্যাপের ছবির বিবরণী সঠিকভাবে সংরক্ষণ করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                MessageBoxImage.Information, MessageBoxResult.OK);
        }

        private void btnShowWin_Click(object sender, RoutedEventArgs e)
        {
            if (this.ucMap1.Visibility == Visibility.Visible)// && this.wfhPDFViewer1.Visibility == Visibility.Collapsed)
            {
                var mpv1 = new XctkMapImageViewer();
                mpv1.Width = 1200;
                mpv1.MapImg1.Source = this.ucMap1.MapImg1.Source;
                var w1 = new Dlrs31Wpfc00.General.AppChildWindow1(uc1: mpv1, FrmTag: "", FrmTag2: "");
                //w1.UcGrid1.Children.Add(mpv1);
                w1.Show();
            }
            //else if (this.ucMap1.Visibility == Visibility.Collapsed && this.wfhPDFViewer1.Visibility == Visibility.Visible)
            //{
            //    var mpv1a = new UserControls.PDFViewerControl1();
            //    mpv1a.Width = 1200;
            //    mpv1a.axAcroPDF1.src = this.ucPdf1.axAcroPDF1.src;
            //    var wfh1 = new System.Windows.Forms.Integration.WindowsFormsHost();
            //    wfh1.Child = mpv1a;
            //    var w1a = new LsGeneralWpf.General.AppChildWindow();
            //    w1a.UcGrid1.Children.Add(wfh1);
            //    w1a.Show();
            //}
        }

        private async void TxtLandUse_GotFocus(object sender, RoutedEventArgs e)
        {
            this.GridList.Visibility = Visibility.Visible;
            await this.FilterLandUseCode(this.txtLandUse.Text.Trim());
        }

        private async void TxtLandUse_TextChanged(object sender, TextChangedEventArgs e)
        {
            await this.FilterLandUseCode(this.txtLandUse.Text.Trim());
        }

        private void lstItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.lstItem.ItemsSource == null)
                return;
            CustomReportClasses.RptLandUseList1 item1 = (CustomReportClasses.RptLandUseList1)this.lstItem.SelectedItem;
            if (item1 == null)
                return;

            this.txtLandUse.Text = item1.ludesc.Trim();
            this.txtLandUse.Tag = item1.lucode;
            this.lblLUType1.Content = item1.mluname;
            this.lblLUType2.Content = item1.lutype;// .mluname;
            if (sender != null)
            {
                this.GridList.Visibility = Visibility.Collapsed;
                this.txtTPlotArea.Focus();
            }
        }

        private async Task<bool> FilterLandUseCode(string ludesc1)
        {
            this.lstItem.ItemsSource = null;
            //this.lstItem.DisplayMemberPath = "ludesc";
            //this.lstItem.SelectedValuePath = "lucode";
            ludesc1 = CustomFunctions.UnicodeNumEng2Ban(ludesc1);
            this.lstItem.ItemsSource = WpfProcessClass.LandUseCategoryList.FindAll(x => x.ludesc.Contains(ludesc1)).OrderBy(x => x.luname).ToList();
            return await Task.FromResult(true);
        }
        private void lstItem_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.lstItem_MouseDoubleClick(sender, null);
        }

        private void stkpPlotNumEntry2_GotFocus(object sender, RoutedEventArgs e)
        {
            this.GridList.Visibility = Visibility.Collapsed;
        }

        private async void btnshowmap_Click(object sender, RoutedEventArgs e)
        {
            string shetnum1 = this.autoSheetSearch.SelectedValue?.ToString();

            if (string.IsNullOrEmpty(shetnum1))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(" অনুগ্রহ করে শীট নম্বর সিলেক্ট করুন।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            this.stkpMapImage.Children.Clear();
            this.ucMap1.Visibility = Visibility.Collapsed;
            FORMHOST = new WindowsFormsHost();
            this.JsonViwerWindow = new JsonViwerWindow();
            this.JsonViwerWindow.PlotDataListMap = this.PlotDataList;
            //this.JsonViwerWindow.MouseDoubleClick += JsonViwerWindow_MouseDoubleClick;
            this.JsonViwerWindow.gMapControl1.OnPolygonDoubleClick += GMapControl1_OnPolygonDoubleClick;
            FORMHOST.Child = this.JsonViwerWindow;
            this.stkpMapImage.Visibility = Visibility.Visible;
            this.stkpMapImage.Children.Add(FORMHOST);
            await this.RetriveMapjsonInfoList1();
        }

        private async void GMapControl1_OnPolygonDoubleClick(GMap.NET.WindowsForms.GMapPolygon item, System.Windows.Forms.MouseEventArgs e)
        {
            string dagNumber = item?.Tag?.ToString();
            //await RetriveZilaThanaMouja(dagNumber);
            await this.ShowKhanentryWindow(dagNumber);
        }

        private async Task<bool> RetriveZilaThanaMouja(string dagnum)
        {

            this.ZilaThanaMouzaName1 = this.cmbRSNum.Text.Trim() + ",  বিভাগ : " + this.lblDiviName.Content.ToString().Trim() + ", জেলা : " + this.autoDistSearch.Text.Trim()
                                          + ", উপজেলা/থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim() + ",দাগ নং: " + dagnum;
            // Access the parent window
            Window parentWindow = Window.GetWindow(this);

            if (parentWindow != null)
            {
                // Get the dimensions and position of the parent window
                double targetTop = parentWindow.Top + parentWindow.ActualHeight * 0.25 / 4 + 90;
                double targetLeft = parentWindow.Left + parentWindow.ActualWidth * 0.25 / 2;

                // Create and configure the new window
                Window win1 = new Window()
                {
                    Title = "মৌজা ম্যাপ ও দাগের তথ্য গ্রহণ ও উপস্থাপন",
                    Owner = parentWindow,
                    Top = parentWindow.Top,
                    Left = parentWindow.Left,
                    Height = parentWindow.ActualHeight - parentWindow.ActualHeight * 0.25,
                    Width = parentWindow.ActualWidth - parentWindow.ActualWidth * 0.25,
                    Opacity = 0, // Start with invisible
                    Content = new TextBlock
                    {
                        Text = ZilaThanaMouzaName1,
                        VerticalAlignment = System.Windows.VerticalAlignment.Top,
                        HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(10) // Optional margin for better presentation
                    }
                };

                // Show the window
                win1.Show();

                // Create and configure the storyboard for animations
                Storyboard sb = new Storyboard();

                // Animate the Top property
                DoubleAnimation moveY = new DoubleAnimation(targetTop, new Duration(TimeSpan.FromSeconds(2)));
                Storyboard.SetTarget(moveY, win1);
                Storyboard.SetTargetProperty(moveY, new PropertyPath(Window.TopProperty));
                sb.Children.Add(moveY);

                // Animate the Left property
                DoubleAnimation moveX = new DoubleAnimation(targetLeft, new Duration(TimeSpan.FromSeconds(2)));
                Storyboard.SetTarget(moveX, win1);
                Storyboard.SetTargetProperty(moveX, new PropertyPath(Window.LeftProperty));
                sb.Children.Add(moveX);

                // Animate the Opacity property
                DoubleAnimation fade = new DoubleAnimation(1, new Duration(TimeSpan.FromSeconds(2)));
                Storyboard.SetTarget(fade, win1);
                Storyboard.SetTargetProperty(fade, new PropertyPath(Window.OpacityProperty));
                sb.Children.Add(fade);

                // Begin the storyboard
                sb.Begin();

                return await Task.FromResult(true);
            }
            else
            {
                // Handle the case where the parent window is not found
                return await Task.FromResult(false);
            }
        }

        private async Task<bool> ShowKhanentryWindow(string dagnum)
        {
            try
            {
                Window parentWindow = System.Windows.Application.Current.MainWindow;// Window.GetWindow(this);
                double targetTop = parentWindow.Top + parentWindow.ActualHeight * 0.25 / 4 + 90;
                double targetLeft = parentWindow.Left + parentWindow.ActualWidth * 0.25 / 2;

                var uc1 = new ucEntryKhatian101(0);// await this.CreateUserControl(this.uc1Name); //WpfProcessAccess.CreateUserControl(uc1Name1);                    
                if (uc1 == null)
                    return await Task.FromResult(false);

                uc1.stkpPrint.Visibility = Visibility.Collapsed;

                //uc1.autoDistSearch.SelectedValue = this.autoDistSearch.SelectedValue;
                //uc1.autoThanaSearch.ItemsSource = this.autoThanaSearch.ItemsSource;
                //uc1.autoThanaSearch.SelectedValue = uc1.autoThanaSearch.SelectedValue;
                //uc1.Tag = (this.frmTag.Length > 0 ? this.frmTag : uc1.Tag);
                //uc1.Tag = (this.frmTag2.Length > 0 ? uc1.Tag + "," + this.frmTag2 : uc1.Tag);

                AppChildWindow1 win1 = new AppChildWindow1(uc1, uc1.Tag.ToString(), uc1.Tag.ToString())
                {
                    Owner = parentWindow,
                    Top = parentWindow.Top,
                    Left = parentWindow.Left,
                    Height = parentWindow.ActualHeight - parentWindow.ActualHeight * 0.25,
                    Width = parentWindow.ActualWidth - parentWindow.ActualWidth * 0.25,
                    Opacity = 0, // Start with invisible
                };

                uc1.Height = win1.Height;
                uc1.Width = win1.Width;
                win1.Show();

                uc1.cmbRSNum.SelectedIndex = this.cmbRSNum.SelectedIndex;
                uc1.autoDistSearch.ItemsSource = this.autoDistSearch.ItemsSource;
                uc1.autoDistSearch.SelectedValue = this.autoDistSearch.SelectedValue;

                win1.Height = parentWindow.Height - parentWindow.Height * 0.25;// 130;
                win1.Width = parentWindow.Width - parentWindow.Width * 0.25;// 80;

                string RsNum2MouzaSheetNum1 = this.cmbRSNum.Text.Trim() + "," + this.lblDiviName.Content.ToString().Trim() + "," + this.autoDistSearch.Text.Trim()
                                               + "," + this.autoThanaSearch.Text.Trim() + ", " + this.autoMouzaSearch.Text.Trim() + "," + this.autoSheetSearch.Text.Trim();
                await uc1.SetRsNumDivDistMouza(this.cmbRSNum.SelectedValue.ToString(), this.autoMouzaSearch.SelectedValue.ToString(),
                        this.autoSheetSearch.SelectedValue.ToString(), RsNum2MouzaSheetNum1);

                // Create and configure the storyboard for animations
                Storyboard sb = new Storyboard();

                // Animate the Top property
                DoubleAnimation moveY = new DoubleAnimation(targetTop, new Duration(TimeSpan.FromSeconds(2)));
                Storyboard.SetTarget(moveY, win1);
                Storyboard.SetTargetProperty(moveY, new PropertyPath(Window.TopProperty));
                sb.Children.Add(moveY);

                // Animate the Left property
                DoubleAnimation moveX = new DoubleAnimation(targetLeft, new Duration(TimeSpan.FromSeconds(2)));
                Storyboard.SetTarget(moveX, win1);
                Storyboard.SetTargetProperty(moveX, new PropertyPath(Window.LeftProperty));
                sb.Children.Add(moveX);

                // Animate the Opacity property
                DoubleAnimation fade = new DoubleAnimation(1, new Duration(TimeSpan.FromSeconds(2)));
                Storyboard.SetTarget(fade, win1);
                Storyboard.SetTargetProperty(fade, new PropertyPath(Window.OpacityProperty));
                sb.Children.Add(fade);

                // Begin the storyboard
                sb.Begin();
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Map.Inf-5cc: " + exp.Message.ToString() + "\nপুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
        }
    }
}
