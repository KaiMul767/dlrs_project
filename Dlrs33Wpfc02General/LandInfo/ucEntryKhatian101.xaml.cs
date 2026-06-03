using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs12RptKhatianLib.LandInfo;
using Dlrs31Wpfc00;
using Dlrs31Wpfc00.UserControls;
using iText.Kernel.Pdf;
using Microsoft.Reporting.WinForms;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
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
using System.Xml.Linq;

namespace Dlrs33Wpfc02General.LandInfo
{
    /// <summary>
    /// Interaction logic for ucEntryKhatian101.xaml
    /// </summary>
    public partial class ucEntryKhatian101 : System.Windows.Controls.UserControl
    {
        private bool FrmInitialized = false;
        private string ZilaThanaMouzaName1 = "";

        private string SelectedRsNum1 = "XXXX";
        private string SelectedUnitCode1 = "XXXXXXXXX";
        private string SelectedKhtStatus1 = "XXXXXXXXXXX";

        private List<CustomReportClasses.RptKhatianList1> KhatianTransList1 = new List<CustomReportClasses.RptKhatianList1>();
        private List<CustomReportClasses.RptSurveyInfo01> SurveyList1 = new List<CustomReportClasses.RptSurveyInfo01>();

        private List<CustomViewClasses.AreaListViewItem> SurveyThanaAreaList = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> MouzaAreaList = new List<CustomViewClasses.AreaListViewItem>();

        private List<CustomViewClasses.KhatOwnerListViewItem> KhatOwnerList1 = new List<CustomViewClasses.KhatOwnerListViewItem>();
        private List<CustomViewClasses.KhatPlotListViewItem> KhatPlotList1 = new List<CustomViewClasses.KhatPlotListViewItem>();

        private List<CustomViewClasses.MapSheetInfoList> MapSheetInfoList1 = new List<CustomViewClasses.MapSheetInfoList>();
        //--------------------

        private CustomViewClasses.BackupsOfKahtInfo BackupsOfKahtInfo1 = new CustomViewClasses.BackupsOfKahtInfo();

        private List<CustomViewClasses.KhatOwnerListViewItem> BkpKhatOwnerList1 = new List<CustomViewClasses.KhatOwnerListViewItem>();
        private List<CustomViewClasses.KhatPlotListViewItem> BkpKhatPlotList1 = new List<CustomViewClasses.KhatPlotListViewItem>();

        private List<CustomViewClasses.UserKhatListViewItem> UserKhatList1 = new List<CustomViewClasses.UserKhatListViewItem>();

        //------------------------
        private List<CustomViewClasses.PlotDataListViewItem> PlotDataList = new List<CustomViewClasses.PlotDataListViewItem>();

        //--BackgroundWorker
        private BackgroundWorker bgWorker1 = new BackgroundWorker() { WorkerReportsProgress = true, WorkerSupportsCancellation = true };
        private ManualResetEvent _shutdownEvent = new ManualResetEvent(false);
        private ManualResetEvent _pauseEvent = new ManualResetEvent(true);
        private bool BwIsPaused { get { return !_pauseEvent.WaitOne(0); } }
        private bool BwIsStarted = false;

        //------------------------------
        private uimLisGeneral uimGen1 = new uimLisGeneral();
        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();

        private string usrid1 = CustomBaseInfo.SignedInUserList[0].rescode;
        private string usrses1 = CustomBaseInfo.SignedInUserList[0].sessionid;
        private string termid1 = CustomBaseInfo.SignedInUserList[0].terminalid;
        private string sealid1 = CustomBaseInfo.SignedInUserList[0].sealid;
        private string sealdes1 = CustomBaseInfo.SignedInUserList[0].sealdesc;
        private DateTime rowtime1 = DateTime.Now;

        private int EntryEditStep1 = 0;     // 0 - বুঝারত স্তর ("DarkBlue"),   1 - তসদিক স্তর ("Red"), 2 - খসড়া প্রকাশনা স্তর ("Maroon"), 
                                            // 3 - আপত্তি স্তর ("DarkViolet"), 4 - আপিল স্তর ("Black"), 5 - চূড়ান্ত যাঁচ স্তর (Black), 6 - চূড়ান্ত প্রকাশনা স্তর ("Black")
        private int ActualKhatStep1 = 0;
        private string[] ForColor = { "DarkBlue", "Red", "Maroon", "DarkViolet", "Black", "Black", "Black" };

        private string MaxKhtstatus1 = "বুঝারত স্তর";
        private int MaxEntryEditStep1 = 0;

        private bool IsEntryEditBlockd = false;
        private string MouzaEntryStatus = "চলমান";

        // Click Count of Save Buttons 
        private int btnSavePrimary_Count = 0;
        private int btnSaveOwner_Count = 0;
        private int btnSavePlot_Count = 0;

        private KhatianPrimKey SelectedKhatian = null;
        private string rfileName1 = "";

        private class KhatianPrimKey
        {
            public string ReqSource { set; get; } = "LOCAL";
            public string RSNum { set; get; }
            public string UnitCod { set; get; }
            public string SheetNum { set; get; }
            public string KhatNum { set; get; }
            public string KhatStatus { set; get; }
            public string DivCod { get { return UnitCod.Substring(0, 2) + "0000000"; } }
            public string DistCod { get { return UnitCod.Substring(0, 4) + "00000"; } }
            public string ThanaCod { get { return UnitCod.Substring(0, 6) + "000"; } }

        }


        public ucEntryKhatian101()
        {
            InitializeComponent();
        }
        public ucEntryKhatian101(int Step1)
        {
            InitializeComponent();
            this.EntryEditStep1 = Step1;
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
            if (CustomBaseInfo.SignedInUserAuthList.Find(x => x.uicode == "WPF_frmEntryKhatian101_btnKhatListDelete") == null)
                this.btnKhatListDelete.Visibility = Visibility.Collapsed;

            if (CustomBaseInfo.SignedInUserAuthList.Find(x => x.uicode == "WPF_frmEntryKhatian101_chkSpecialEdit") == null)
                this.stkpSpecialEdit.Visibility = Visibility.Collapsed;

            if (CustomBaseInfo.SignedInUserAuthList.Find(x => x.uicode == "WPF_frmEntryKhatian101_chkStepOver") == null)
                this.stkpStepOver.Visibility = Visibility.Hidden;

            if (CustomBaseInfo.SignedInUserAuthList.Find(x => x.uicode == "WPF_frmEntryKhatian101_chkPermittedKhatList") == null)
            {
                this.chkPermittedKhatList.IsChecked = true;
                this.chkPermittedKhatList.IsEnabled = false;
            }

            if (this.stkpSpecialEdit.Visibility == Visibility.Visible && !(this.EntryEditStep1 == 2 || this.EntryEditStep1 == 5 || this.EntryEditStep1 == 6))
                this.stkpSpecialEdit.Visibility = Visibility.Collapsed;

            return await Task.FromResult(true);
        }

        private void PanelVisible(StackPanel _stkp1, bool _isVisible)
        {
            _stkp1.Visibility = _isVisible ? Visibility.Visible : Visibility.Collapsed;
            _stkp1.IsEnabled = _isVisible;
        }

        private async Task<bool> Objects_On_Init()
        {
            // Temporary Stop until further decision to send SMS to Land Owner -- Hafiz 26-May-2025
            this.btnSendSMS.Visibility = Visibility.Hidden;

            this.bgWorker1.ProgressChanged += new ProgressChangedEventHandler(bgWorker1_ProgressChanged);
            this.bgWorker1.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bgWorker1_RunWorkerCompleted);

            await this.GetSurveyInformation();
            this.chkPrevKhatList.IsChecked = false;
            this.PanelVisible(this.stkpKhatEntry, false);
            this.PanelVisible(this.stkpKhatList, false);

            this.stkpKhatNote.IsEnabled = (EntryEditStep1 <= 1 ? false : true);

            this.txtSlNum1n.Visibility = Visibility.Hidden;
            this.txtSlNum1p.Visibility = Visibility.Hidden;
            this.chkAddPlot.Visibility = (this.chkAddPlot.IsChecked == false ? Visibility.Visible : Visibility.Hidden);
            this.btnUpdateSinglePlot.Visibility = this.chkAddPlot.Visibility;

            this.chkSpecialEdit.IsChecked = false;
            this.chkStepOver.IsChecked = false;

            this.btnEditOwner.IsEnabled = false;
            this.btnEditPlot.IsEnabled = false;
            this.cmbLanType.Items.Clear();
            foreach (CustomViewClasses.LandTypeListViewItem item in WpfProcessClass.LandTypeCategoryList)
                this.cmbLanType.Items.Add(new ComboBoxItem() { Content = item.ltdesc, Tag = item.ltcode });

            this.cmbLanTypeFilter.Items.Clear();
            this.cmbLanTypeFilter.Items.Add(new ComboBoxItem() { Content = "", Tag = "00" });
            foreach (CustomViewClasses.LandTypeListViewItem item in WpfProcessClass.LandTypeCategoryList)
                this.cmbLanTypeFilter.Items.Add(new ComboBoxItem() { Content = item.ltdesc, Tag = item.ltcode });

            this.cmbKhatStatus.IsEnabled = false;
            this.cmbKhatStatus.SelectedIndex = this.EntryEditStep1;
            this.stkpThana.Visibility = Visibility.Visible;
            this.dgvKhatList.Columns[1].Visibility = (this.EntryEditStep1 >= 2 ? Visibility.Visible : Visibility.Collapsed);
            this.dgvKhatList.Columns[8].Visibility = (!(this.EntryEditStep1 == 2 || this.EntryEditStep1 == 6) ? Visibility.Visible : Visibility.Collapsed);
            this.GridProgressBar.Visibility = Visibility.Collapsed;
            this.txtFindKhat.Visibility = this.dgvKhatList.Columns[1].Visibility;
            return await Task.FromResult(true);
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
                if (list1.Count > 0)
                {
                    this.lblThanaCode.Content = CustomFunctions.UnicodeNumEng2Ban(list1[0].unitcod.Substring(6, 3));
                    this.lblReSaNum.Content = CustomFunctions.UnicodeNumEng2Ban(list1[0].resanum.Trim());
                }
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
             
                if (this.btnNewNext.Content.ToString() == "অন্য খতিয়ান নির্বাচন করা হোক")
                {
                    await this.CleanAllContentsInfo();
                    this.stkpKhatSelect.IsEnabled = true;
                    this.PanelVisible(this.stkpKhatEntry, false);
                    this.chkPrevKhatList.IsEnabled = true;
                    this.stkpKhatList.Visibility = (this.chkPrevKhatList.IsChecked == true ? Visibility.Visible : Visibility.Collapsed);
                    this.PanelVisible(this.stkpPrint, (this.chkPrevKhatList.IsChecked == true ? true : false));
                    this.btnNewNext.Content = "এই খতিয়ান নির্বাচন করা হোক";
                    return;
                }
                if (!await this.ValidateAreaSelection("ALL"))
                    return;

                if (!await this.ShowIndividualKhatianInfo())
                    return;

                await this.PlotDataInfoList();

                this.stkpKhatSelect.IsEnabled = false;
                this.PanelVisible(this.stkpKhatEntry, true);
                this.PanelVisible(this.stkpPrint, true);
                this.btnNewNext.Content = "অন্য খতিয়ান নির্বাচন করা হোক";

                this.ZilaThanaMouzaName1 = this.cmbRSNum.Text.Trim() + ", বিভাগ : " + this.lblDiviName.Content.ToString().Trim() + ", জেলা : " + this.autoDistSearch.Text.Trim()
                                            + ", উপজেলা/থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

                string specialAddEdit = (this.chkSpecialEdit.IsChecked == true ? "প্রকাশনা স্তরে বিশেষ সংশোধন - " : "");
                string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);
                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: specialAddEdit + this.ZilaThanaMouzaName1 + " -এর " + this.cmbKhatStatus.Text.Trim() + " খতিয়ান নম্বর - "
                        + khatnum1b + " -এর তথ্য সংযোজন/সাবিমট প্রক্রিয়া শুরু করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-19: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                                  MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }
        private async Task<bool> PlotDataInfoList()
        {
            try
            {
                this.PlotDataList.Clear();
                string rsnum1 = this.SelectedKhatian.RSNum;// this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.SelectedKhatian.UnitCod;// this.autoMouzaSearch.SelectedValue.ToString();
                string shetnum1 = this.SelectedKhatian.SheetNum;// this.autoSheetSearch.SelectedValue.ToString();

                var pap1 = uimLinf1.SetParamForPlotDataSheet(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _shetnum1: shetnum1);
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
                    string plt2a = dr1["pltnum"].ToString().Trim();
                    plt2a = (plt2a.Contains("/") ? plt2a.Substring(plt2a.IndexOf("/") + 1) : plt2a);
                    var itm1a = new CustomViewClasses.PlotDataListViewItem()
                    {
                        slnum = "",
                        pltnum = dr1["pltnum"].ToString().Trim(),
                        pltnum2 = long.Parse(plt2a).ToString("000000000000"),
                        pltarea = Convert.ToDouble(dr1["tpltarea"]).ToString("###0.0000"),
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
                //this.dgvPlotData.ItemsSource = this.PlotDataList;
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-18: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                    MessageBoxImage.Stop, MessageBoxResult.OK);
            }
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
        private async void btnOwnerNav_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.dgvOwner.Items.Count == 0)
                    return;

                if (this.dgvOwner.SelectedIndex < 0)
                    this.dgvOwner.SelectedIndex = 0;

                //string InvMode1 = this.lblInvMode.Tag.ToString();
                string ActtionName = ((System.Windows.Controls.Button)sender).Name.ToString().Trim();
                int index1 = this.dgvOwner.SelectedIndex;
                CustomViewClasses.KhatOwnerListViewItem item1 = (CustomViewClasses.KhatOwnerListViewItem)this.dgvOwner.SelectedItem;

                //this.OrderItemList.Add(new vmEntryFrontDesk1.OrderItem()   newold = "NewRow"
                if (ActtionName == "btnOwnerDelete")
                {
                    if (this.KhatOwnerList1[index1].ownver != this.EntryEditStep1)
                        return;

                    MessageBoxResult msgresult = Xceed.Wpf.Toolkit.MessageBox.Show("Are you confirm to delete item\n" + this.KhatOwnerList1[index1].ownrgrp.Trim() + ". "
                        + this.KhatOwnerList1[index1].ownrnum.Trim() + ". ", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
                    if (msgresult != MessageBoxResult.Yes)
                        return;

                    this.dgvOwner.ItemsSource = null;
                    this.dgvPrimaryOwner.ItemsSource = null;
                    this.KhatOwnerList1.RemoveAt(index1);

                    if (this.EntryEditStep1 > 0)
                        await this.CompareOwnersStep1WithStep0();

                    this.LblTotalOwnerAreaTitle_MouseDoubleClick(null, null);

                    this.dgvOwner.ItemsSource = this.KhatOwnerList1;
                    this.dgvPrimaryOwner.ItemsSource = this.KhatOwnerList1.ToList();
                    //this.dgvOwner.Items.Refresh();
                    //decimal TotalownerArea = this.KhatOwnerList1 .Sum(x => decimal.Parse(CustomFunctions.UnicodeNumBan2Eng(x.ownrarea)));
                    //this.lblTotalOwnerArea.Content = CustomFunctions.UnicodeNumEng2Ban(TotalownerArea.ToString().Trim());
                    //this.btnTotal_Click(null, null);

                    if (this.KhatOwnerList1.Count > 0)
                    {
                        this.dgvOwner.SelectedIndex = (this.KhatOwnerList1.Count <= index1 ? this.KhatOwnerList1.Count - 1 : index1);
                    }
                    return;
                }
                switch (ActtionName)
                {
                    case "btnOwnerTop":
                        index1 = 0;
                        break;
                    case "btnOwnerPrev":
                        index1 = this.dgvOwner.SelectedIndex - 1;
                        if (index1 < 0)
                            index1 = 0;
                        break;
                    case "btnOwnerNext":
                        index1 = this.dgvOwner.SelectedIndex + 1;
                        if (index1 >= this.dgvOwner.Items.Count)
                            index1 = this.dgvOwner.Items.Count - 1;
                        break;
                    case "btnOwnerBottom":
                        index1 = this.dgvOwner.Items.Count - 1;
                        break;
                }
                this.dgvOwner.SelectedIndex = index1;

                CustomViewClasses.KhatOwnerListViewItem item21 = (CustomViewClasses.KhatOwnerListViewItem)this.dgvOwner.Items[index1];
                this.dgvOwner.ScrollIntoView(item21);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-8: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }


        private void BtndgvOwnerHeader_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnPlotNav_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.dgvPlot.Items.Count == 0)
                    return;

                if (this.dgvPlot.SelectedIndex < 0)
                    this.dgvPlot.SelectedIndex = 0;

                string ActtionName = ((System.Windows.Controls.Button)sender).Name.ToString().Trim();
                int index1 = this.dgvPlot.SelectedIndex;
                CustomViewClasses.KhatPlotListViewItem item1 = (CustomViewClasses.KhatPlotListViewItem)this.dgvPlot.SelectedItem;

                if (ActtionName == "btnPlotDelete")
                {

                    if (this.KhatPlotList1[index1].pltver != this.EntryEditStep1)
                        return;
                    MessageBoxResult msgresult = Xceed.Wpf.Toolkit.MessageBox.Show("Are you confirm to delete item\n" + this.KhatPlotList1[index1].slnum.Trim() + ". "
                        + this.KhatPlotList1[index1].pltnum.Trim() + ". ", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
                    if (msgresult != MessageBoxResult.Yes)
                        return;

                    this.dgvPlot.ItemsSource = null;
                    this.dgvPrimaryPlot.ItemsSource = null;

                    this.KhatPlotList1.RemoveAt(index1);
                    //if (this.EntryEditStep1 > 0)
                    //    this.GetComparisonInformation();//   this.ComparePlotsStep1WithStep0();

                    this.LblTotalPlotAreaTitle_MouseDoubleClick(null, null);
                    this.dgvPlot.ItemsSource = this.KhatPlotList1;
                    this.dgvPrimaryPlot.ItemsSource = this.KhatPlotList1.ToList();

                    //this.dgvPlot.Items.Refresh();
                    //decimal TotalownerArea = this.KhatOwnerList1.Sum(x => decimal.Parse(CustomFunctions.UnicodeNumBan2Eng(x.ownrarea)));
                    //this.lblTotalOwnerArea.Content = CustomFunctions.UnicodeNumEng2Ban(TotalownerArea.ToString().Trim());

                    if (this.KhatPlotList1.Count > 0)
                    {
                        this.dgvPlot.SelectedIndex = (this.KhatPlotList1.Count <= index1 ? this.KhatPlotList1.Count - 1 : index1);
                    }
                    return;
                }
                switch (ActtionName)
                {
                    case "btnPlotTop":
                        index1 = 0;
                        break;
                    case "btnPlotPrev":
                        index1 = this.dgvPlot.SelectedIndex - 1;
                        if (index1 < 0)
                            index1 = 0;
                        break;
                    case "btnPlotNext":
                        index1 = this.dgvPlot.SelectedIndex + 1;
                        if (index1 >= this.dgvPlot.Items.Count)
                            index1 = this.dgvPlot.Items.Count - 1;
                        break;
                    case "btnPlotBottom":
                        index1 = this.dgvPlot.Items.Count - 1;
                        break;
                }
                this.dgvPlot.SelectedIndex = index1;

                CustomViewClasses.KhatPlotListViewItem item21 = (CustomViewClasses.KhatPlotListViewItem)this.dgvPlot.Items[index1];
                this.dgvPlot.ScrollIntoView(item21);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-7: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private void BtndgvPlotHeader_Click(object sender, RoutedEventArgs e)
        {

        }

        private void AutoAreaSearch_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender == null) // 28-Jun-2024
                return;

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

            if (this.SelectedKhatian != null && area1 == "ALL" && this.txtKhtNum.Text.Trim().Length > 0) // Added on 10-Jul-2024
            {
                this.SelectedKhatian.KhatNum = this.txtKhtNum.Text.Trim();
                return await Task.FromResult(true);
            }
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
                       || this.autoMouzaSearch.SelectedValue == null || this.autoSheetSearch.SelectedValue == null
                       || this.txtKhtNum.Text.Trim().Length == 0)
                        return false;
                    break;
                default:
                    break;
            }
            if (!isValid)
            {
                this.lblThanaCode.Content = "";
                this.lblReSaNum.Content = "";
                this.txtKhtNum.Text = "";
            }
            if (this.SelectedKhatian == null && area1 == "ALL") // Added on 10-Jul-2024
            {
                this.SelectedKhatian = new KhatianPrimKey()
                {
                    ReqSource = "LOCAL",
                    RSNum = this.cmbRSNum.SelectedValue.ToString(),
                    UnitCod = this.autoMouzaSearch.SelectedValue.ToString(),
                    SheetNum = this.autoSheetSearch.SelectedValue.ToString(),
                    KhatNum = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim()),
                    KhatStatus = ((ComboBoxItem)this.cmbKhatStatus.Items[this.EntryEditStep1]).Content.ToString().Trim()
                };
                return await Task.FromResult(true);
            }
            /*
             *    string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
              this.SelectedKhatian = new KhatianPrimKey() {RSNum = rsnum1, UnitCod = unitcod1, SheetNum = sheetnum1, KhatNum = "", 
                KhatStatus = ((ComboBoxItem)this.cmbKhatStatus.Items[this.EntryEditStep1]).Content.ToString().Trim() };
             */
            return await Task.FromResult(true);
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

        private async void AutoDistSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            this.autoDistSearch.ContextMenu.Items.Clear();
            List<CustomViewClasses.AreaListViewItem> list1 = WpfProcessClass.DistrictAreaList.ToList();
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
            this.autoSheetSearch.SelectedValue = null;
            string dist1 = this.autoDistSearch.SelectedValue.ToString().Substring(0, 4);
            List<CustomViewClasses.AreaListViewItem> list1 = WpfProcessClass.ThanaAreaList.FindAll(x => x.unitcod.Substring(0, 4) == dist1).ToList();
            list1 = await WpfProcessClass.GetPermittedArea(list1);// WpfProcessClass.GetPermittedArea(list1);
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
            this.MouzaAreaList.Clear();
            //CustomClasses.ProcessAccessParams pap1 = uimGen1.SetParamAreaInfCodeBook(CustomBaseInfo.AppComCode, tag1.Substring(0, 6), "4");
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            var pap1 = this.uimLinf1.SetParamForRsMouzaInfoList(CustomBaseInfo.AppComCode, rsnum1, tag1.Substring(0, 6));
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            this.MouzaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");
            this.MouzaAreaList = await WpfProcessClass.GetPermittedArea(this.MouzaAreaList);

            string dist1 = this.autoThanaSearch.SelectedValue.ToString().Substring(0, 6);
            List<CustomViewClasses.AreaListViewItem> list1 = this.MouzaAreaList.FindAll(x => x.unitcod.Substring(0, 6) == dist1).ToList();
            foreach (CustomViewClasses.AreaListViewItem thana1 in list1)
            {
                MenuItem mnui1 = new MenuItem() { Header = thana1.unitdesc1.Trim(), Tag = thana1.unitcod, Uid = "Mouza" };
                mnui1.Click += autoSearch_ContextMenu_MouseClick;
                this.autoMouzaSearch.ContextMenu.Items.Add(mnui1);
            }
            this.AutoAreaSearch_MouseDoubleClick(sender, null);
        }

        private async void BtnAddEditOwner_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string objName1 = ((System.Windows.Controls.Button)sender).Name;
                this.dgvOwner.ItemsSource = null;
                this.dgvPrimaryOwner.ItemsSource = null;
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitCode1 = this.autoMouzaSearch.SelectedValue.ToString();
                string khatNum1 = this.txtKhtNum.Tag.ToString().Trim();
                string ownerGrp1 = this.txtOwnerGrp.Text.Trim();
                string ownerNum1 = this.txtOwnerSlNum.Text.Trim();
                string ownerNam1 = this.txtOwnerName.Text.Trim();
                string Gender1 = this.lblGender.Tag.ToString();
                string NationalIDNum1 = this.txtNationalIDNum.Text.Trim();
                string BirthRegNum1 = this.txtBirthRegNum.Text.Trim();
                string FatherName1 = this.txtFatherName.Text.Trim();
                string MotherName1 = this.txtMotherName.Text.Trim();
                string SpouseName1 = this.txtSpouseName.Text.Trim();
                string Phone1 = this.txtPhoneNum.Text.Trim();
                string Email1 = this.txtEmailId.Text.Trim();
                string ownerAddress1 = this.txtOwnerAddress.Text.Trim();
                string ownerArea1 = CustomFunctions.UnicodeNumBan2Eng(this.txtOwnerArea.Text.Trim());
                ownerArea1 = decimal.Parse("0" + ownerArea1).ToString("###0.000;(###0.000); ");// (ownerArea1.Length == 0 ? "0" : ownerArea1);
                ownerArea1 = CustomFunctions.UnicodeNumEng2Ban(ownerArea1);
                int Index1 = (this.txtSlNum1n.Text == "XXXX" ? -1 : int.Parse(this.txtSlNum1n.Text.Trim()));

                //List<CustomViewClasses.KhatOwnerListViewItem> item1a = this.KhatOwnerList1.FindAll(x => x.unitcod == unitCode1 && x.khtnum.Trim() == khatNum1.Trim() &&
                //        x.ownrgrp.Trim() == ownerGrp1 && x.ownrnum.Trim() == ownerNum1);

                if (Index1 >= 0 && objName1 == "btnEditOwner")
                {
                    CustomViewClasses.KhatOwnerListViewItem item1a = this.KhatOwnerList1[Index1];
                    item1a.ownrgrp = ownerGrp1;
                    item1a.ownrnum = ownerNum1;
                    item1a.ownver = this.MaxEntryEditStep1;// this.EntryEditStep1;
                    item1a.ownname = ownerNam1;
                    item1a.gender = Gender1;
                    item1a.nidnum = NationalIDNum1;
                    item1a.bregnum = BirthRegNum1;
                    item1a.fathernam = FatherName1;
                    item1a.mothernam = MotherName1;
                    item1a.spousenam = SpouseName1;
                    item1a.phone01 = Phone1;
                    item1a.email01 = Email1;
                    item1a.address01 = ownerAddress1;
                    item1a.ownrarea = ownerArea1;
                }
                else if (objName1 == "btnAddOwner")
                {
                    // Corredtion done on 19-Aug-2023 -- Hafiz
                    List<CustomViewClasses.KhatOwnerListViewItem> item1b = this.KhatOwnerList1.FindAll(x => x.rsnum == rsnum1 && x.unitcod == unitCode1 && x.khtnum.Trim() == khatNum1.Trim()
                        && x.ownname.Trim() == ownerNam1 && x.fathernam.Trim() == FatherName1 && x.ownver == this.MaxEntryEditStep1);
                    if (item1b.Count == 0)
                    {
                        int sln2 = this.KhatOwnerList1.Count + 1;
                        ownerGrp1 = (ownerGrp1.Length == 0 ? "১" : ownerGrp1);
                        ownerNum1 = (ownerNum1.Length == 0 ? CustomFunctions.UnicodeNumEng2Ban(sln2.ToString()) : ownerNum1);
                        CustomViewClasses.KhatOwnerListViewItem item1 = new CustomViewClasses.KhatOwnerListViewItem(
                            _rsnum: rsnum1,
                            _unitcod: unitCode1,
                            _khtnum: khatNum1,
                            _ownrgrp: ownerGrp1,
                            _ownrnum: ownerNum1,
                            _ownver: this.MaxEntryEditStep1, // this.EntryEditStep1,
                            _ownname: ownerNam1,
                            _gender: Gender1,
                            _nidnum: NationalIDNum1,
                            _bregnum: BirthRegNum1,
                            _fathernam: FatherName1,
                            _mothernam: MotherName1,
                            _spousenam: SpouseName1,
                            _phone01: Phone1,
                            _email01: Email1,
                            _address01: ownerAddress1,
                            _ownrarea: ownerArea1,
                            _common_color: this.ForColor[this.MaxEntryEditStep1], // this.ForColor[this.EntryEditStep1],
                            _common_sthru: "Collapsed"
                        );
                        this.KhatOwnerList1.Add(item1);
                    }
                }
                if (this.EntryEditStep1 > 0)
                    await this.GetComparisonInformation();//  this.CompareOwnersStep1WithStep0();

                this.LblTotalOwnerAreaTitle_MouseDoubleClick(null, null);
                this.dgvOwner.ItemsSource = this.KhatOwnerList1;
                this.dgvPrimaryOwner.ItemsSource = this.KhatOwnerList1;
                this.BtnClearOwner_Click(null, null);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-8.o: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void BtnCopyOwner_Click(object sender, RoutedEventArgs e)
        {
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhatNameToCopy.Text.Trim());
            string khtstatus1 = this.MaxKhtstatus1;// ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString();
            if (unitcod1.Length == 0 || khatnum1.Length == 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                          MessageBoxImage.Stop, MessageBoxResult.OK);
                return;
            }

            var pap1 = this.uimLinf1.SetParamShowKhatianOwnerInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _khatnum1: khatnum1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (CustomBaseInfo.DatabaseErrorInfoList.Count > 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                      MessageBoxImage.Stop, MessageBoxResult.OK);
                return;
            }
            DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
            this.dgvOwner.ItemsSource = null;
            this.dgvPrimaryOwner.ItemsSource = null;
            this.txtKhatNameToCopy.Text = "";
            this.KhatOwnerList1.Clear();
            string khatnum1a = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
            foreach (DataRow ow in ds1.Tables[0].Rows)
            {
                // comcod, unitcod, khtnum, ownrgrp, ownrnum, ownname, fhname, phone01, email01, addr01, ownrarea, rowid, rowtime 
                //string abc = string.Format("{0:0.0000}", ow["ownrarea"]);

                CustomViewClasses.KhatOwnerListViewItem item1 = new CustomViewClasses.KhatOwnerListViewItem(
                    _rsnum: ow["rsnum"].ToString(),
                    _unitcod: ow["unitcod"].ToString(),
                    _khtnum: khatnum1a, //ow["khtnum"].ToString(),
                    _ownrgrp: CustomFunctions.UnicodeNumEng2Ban(ow["ownrgrp"].ToString()),
                    _ownrnum: CustomFunctions.UnicodeNumEng2Ban(ow["ownrnum"].ToString()),
                    _ownver: this.MaxEntryEditStep1, // this.EntryEditStep1,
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
                    _khtstatus: khtstatus1,
                    _common_color: "DarkBlue",
                    _common_sthru: "Collapsed"
                );
                this.KhatOwnerList1.Add(item1);
            }

            this.LblTotalOwnerAreaTitle_MouseDoubleClick(null, null);
            this.dgvOwner.ItemsSource = this.KhatOwnerList1;
            this.dgvPrimaryOwner.ItemsSource = this.KhatOwnerList1;
            this.BtnClearOwner_Click(null, null);
        }

        private async Task<bool> PlotNumIsValid()
        {
            try
            {
                string validStr = "0123456789০১২৩৪৫৬৭৮৯/";
                char[] PltNum1 = this.txtPlotNum.Text.Trim().ToArray();
                if (PltNum1.Length == 0)
                    return await Task.FromResult(false);

                foreach (var item in PltNum1)
                {
                    if (!validStr.Contains(item.ToString()))
                        return await Task.FromResult(false);
                }

                double plotnum1 = double.Parse(CustomFunctions.UnicodeNumBan2Eng(this.txtPlotNum.Text.Trim().Replace('/', '.')));
                if (plotnum1 <= 0)
                    return await Task.FromResult(false);
            }
            catch
            {
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }

        private async Task<bool> KhatShareIsValid()
        {
            try
            {

                string tpa1 = CustomFunctions.UnicodeNumBan2Eng(this.txtTPlotArea.Text.Trim().Replace(",", ""));
                string kts1 = "0" + CustomFunctions.UnicodeNumBan2Eng(this.txtKhatShare.Text.Trim());
                bool tpa3 = decimal.TryParse(tpa1, out decimal tpa2);
                bool kts3 = decimal.TryParse(kts1, out decimal kts2);
                if (tpa2 <= 0 || kts2 <= 0 || kts2 > 1)
                    return await Task.FromResult(false);

                string tkpa1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKPlotArea.Text.Trim().Replace(",", ""));
                bool tkpa3 = decimal.TryParse(tkpa1, out decimal tkpa2);

                if (tkpa2 <= 0 || (tpa2 * kts2) > (tkpa2 + 0.1m) || ((tpa2 * kts2) + 0.1m) < tkpa2)
                    return await Task.FromResult(false);
            }
            catch
            {
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }
        private async void BtnAddEditPlot_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!await this.PlotNumIsValid())
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("দাগ নম্বর সঠিক হয় নাই। সঠিক দাগ নম্বর দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                          MessageBoxImage.Information, MessageBoxResult.OK);
                    this.txtPlotNum.Focus();
                    return;
                }

                // Tobe activate after approval of Management -- Hafiz 29-Aug-2019
                //if (!this.KhatShareIsValid())
                //{
                //    System.Windows.MessageBox.Show("খতিয়ানের অংশ সঠিক হয় নাই। সঠিক অংশ দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                //        MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.None);
                //    this.txtKhatShare.Focus();
                //    return;
                //}
                string objName1 = ((System.Windows.Controls.Button)sender).Name;
                this.dgvPlot.ItemsSource = null;
                this.dgvPrimaryPlot.ItemsSource = null;
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitCode1 = this.autoMouzaSearch.SelectedValue.ToString();
                string khatNum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                string slnum1 = this.txtPlotSlNum.Text.Trim();
                string plotnum1 = this.txtPlotNum.Text.Trim();
                string lutype1 = this.lblLUType2.Content.ToString(); // "কৃষি"   "অকৃষি"
                string kriuse1 = (lutype1 == "কৃষি" ? this.lblLUType1.Content.ToString().Trim() : "");
                string nkriuse1 = (lutype1 == "অকৃষি" ? this.lblLUType1.Content.ToString().Trim() : "");
                string lucode1 = this.txtLandUse.Tag.ToString().Trim();
                string luname1 = this.txtLandUse.Text.Trim().Substring(8).Trim();
                string tplotarea1 = this.txtTPlotArea.Text.Trim();// this.lblTPlotArea.Content.ToString().Trim();
                tplotarea1 = CustomFunctions.UnicodeNumEng2Ban(decimal.Parse("0" + CustomFunctions.UnicodeNumBan2Eng(tplotarea1)).ToString("###0.0000"));
                string khtshare1 = this.txtKhatShare.Text.Trim();
                khtshare1 = CustomFunctions.UnicodeNumEng2Ban(decimal.Parse("0" + CustomFunctions.UnicodeNumBan2Eng(khtshare1)).ToString("###0.000"));
                string kplotArea1 = this.txtKPlotArea.Text.Trim();
                kplotArea1 = CustomFunctions.UnicodeNumEng2Ban(decimal.Parse("0" + CustomFunctions.UnicodeNumBan2Eng(kplotArea1)).ToString("###0.0000"));
                string skhtnum1 = this.txtSKhtNum.Text.Trim();
                string spltnum1 = this.txtSPlotNum.Text.Trim();
                string cpltnum1 = this.txtCPlotNum.Text.Trim();
                string kpltrmrk1 = this.txtKpltRmrk.Text.Trim();
                int Index1 = (this.txtSlNum1p.Text == "XXXX" ? -1 : int.Parse(this.txtSlNum1p.Text.Trim()));
                if (Index1 >= 0 && objName1 == "btnEditPlot")
                {
                    CustomViewClasses.KhatPlotListViewItem item1a = this.KhatPlotList1[Index1];
                    item1a.slnum = slnum1;
                    item1a.pltver = this.MaxEntryEditStep1;// this.EntryEditStep1;
                    item1a.pltnum = plotnum1;
                    item1a.kriuse = kriuse1;
                    item1a.nkriuse = nkriuse1;
                    item1a.lutype = lutype1;
                    item1a.lucode = lucode1;
                    item1a.luname = luname1;
                    item1a.tpltarea = tplotarea1;
                    item1a.khtshare = khtshare1;
                    item1a.kpltarea = kplotArea1;
                    item1a.kpltrmrk = kpltrmrk1;
                    item1a.skhtnum = skhtnum1;
                    item1a.spltnum = spltnum1;
                    item1a.cpltnum = cpltnum1;
                }
                else if (objName1 == "btnAddPlot")
                {
                    // Correction done on 19-Aug-2023 -- Hafiz
                    List<CustomViewClasses.KhatPlotListViewItem> item1b = this.KhatPlotList1.FindAll(x => x.unitcod == unitCode1 && x.khtnum.Trim() == khatNum1
                        && x.pltnum.Trim() == plotnum1 && x.pltver == this.MaxEntryEditStep1);
                    if (item1b.Count == 0)
                    {
                        int sln2 = this.KhatPlotList1.Count + 1;
                        slnum1 = (slnum1.Length == 0 ? CustomFunctions.UnicodeNumEng2Ban(sln2.ToString()) : slnum1);
                        CustomViewClasses.KhatPlotListViewItem item1 = new CustomViewClasses.KhatPlotListViewItem(
                            _rsnum: rsnum1,
                            _unitcod: unitCode1,
                            _khtnum: khatNum1,
                            _slnum: slnum1,
                            _pltver: this.MaxEntryEditStep1, //this.EntryEditStep1,
                            _pltnum: plotnum1,
                            _kriuse: kriuse1,
                            _nkriuse: nkriuse1,
                            _lutype: lutype1,
                            _lucode: lucode1,
                            _luname: luname1,
                            _tpltarea: tplotarea1,
                            _khtshare: khtshare1,
                            _kpltarea: kplotArea1,
                            _kpltrmrk: kpltrmrk1,
                            _skhtnum: skhtnum1,
                            _spltnum: spltnum1,
                            _cpltnum: cpltnum1,
                            _common_color: this.ForColor[this.MaxEntryEditStep1],// this.ForColor[this.EntryEditStep1],
                            _common_sthru: "Collapsed"
                        );
                        #region Re-written as above -- Hafiz 02-Feb-2020

                        //CustomViewClasses.KhatPlotListViewItem item1 = new CustomViewClasses.KhatPlotListViewItem()
                        //{
                        //    rsnum = rsnum1,
                        //    unitcod = unitCode1,
                        //    khtnum = khatNum1,
                        //    slnum = slnum1,
                        //    pltver = this.EntryEditStep1,
                        //    pltnum = plotnum1,
                        //    kriuse = kriuse1,
                        //    nkriuse = nkriuse1,
                        //    lutype = lutype1,
                        //    lucode = lucode1,
                        //    luname = luname1,
                        //    tpltarea = tplotarea1,
                        //    khtshare = khtshare1,
                        //    kpltarea = kplotArea1,
                        //    kpltrmrk = kpltrmrk1,
                        //    skhtnum = skhtnum1,
                        //    spltnum = spltnum1,
                        //    cpltnum = cpltnum1,
                        //    pltnum_color = "DarkBlue",
                        //    kriuse_color = "DarkBlue",
                        //    nkriuse_color = "DarkBlue",
                        //    lutype_color = "DarkBlue",
                        //    luname_color = "DarkBlue",
                        //    tpltarea_color = "DarkBlue",
                        //    khtshare_color = "DarkBlue",
                        //    kpltarea_color = "DarkBlue",
                        //    kpltrmrk_color = "DarkBlue",
                        //    skhtnum_color = "DarkBlue",
                        //    spltnum_color = "DarkBlue",
                        //    cpltnum_color = "DarkBlue",

                        //    pltnum_sthru = "Collapsed",
                        //    kriuse_sthru = "Collapsed",
                        //    nkriuse_sthru = "Collapsed",
                        //    lutype_sthru = "Collapsed",
                        //    luname_sthru = "Collapsed",
                        //    tpltarea_sthru = "Collapsed",
                        //    khtshare_sthru = "Collapsed",
                        //    kpltarea_sthru = "Collapsed",
                        //    kpltrmrk_sthru = "Collapsed",
                        //    skhtnum_sthru = "Collapsed",
                        //    spltnum_sthru = "Collapsed",
                        //    cpltnum_sthru = "Collapsed"
                        //};
                        #endregion
                        this.KhatPlotList1.Add(item1);
                    }
                }
                if (this.EntryEditStep1 > 0)
                    await this.GetComparisonInformation();//  this.ComparePlotsStep1WithStep0();

                this.LblTotalPlotAreaTitle_MouseDoubleClick(null, null);
                this.dgvPlot.ItemsSource = this.KhatPlotList1;
                this.dgvPrimaryPlot.ItemsSource = this.KhatPlotList1;

                this.BtnClearPlot_Click(null, null);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-15: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private void DgvPlot_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.dgvPlot.Items.Count == 0)
                return;

            if (this.dgvPlot.SelectedIndex < 0)
                this.dgvPlot.SelectedIndex = 0;

            int index1 = this.dgvPlot.SelectedIndex;
            this.txtSlNum1p.Text = index1.ToString();

            CustomViewClasses.KhatPlotListViewItem item1 = this.KhatPlotList1[index1];
            if (item1.pltver != this.EntryEditStep1)
                return;

            this.txtPlotSlNum.Text = item1.slnum;
            this.txtPlotNum.Text = item1.pltnum;
            this.txtTPlotArea.Text = item1.tpltarea.Trim();
            this.txtKhatShare.Text = item1.khtshare.Trim();
            this.txtKPlotArea.Text = item1.kpltarea.Trim();
            this.txtKpltRmrk.Text = item1.kpltrmrk.Trim();
            this.txtSKhtNum.Text = item1.skhtnum.Trim();
            this.txtSPlotNum.Text = item1.spltnum.Trim();
            this.txtCPlotNum.Text = item1.cpltnum.Trim();

            this.lstItem.ItemsSource = WpfProcessClass.LandUseCategoryList;
            this.lstItem.SelectedValue = item1.lucode;
            this.lstItem_MouseDoubleClick(null, null);

            this.btnAddPlot.IsEnabled = false;
            this.btnEditPlot.IsEnabled = true;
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

        private void DgvPlot_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.DgvPlot_MouseDoubleClick(null, null);
        }

        private async Task<bool> CleanAllContentsInfo()
        {
            this.SelectedKhatian = null;
            this.btnSavePrimary_Count = 0;
            this.btnSaveOwner_Count = 0;
            this.btnSavePlot_Count = 0;

            this.stkpKhatNameCopy.Visibility = Visibility.Visible;
            this.BackupsOfKahtInfo1 = new CustomViewClasses.BackupsOfKahtInfo();
            this.btnFinalUpdate.IsEnabled = true;
            this.chkAllKhatRmrk.IsChecked = false;
            this.stkpAllKhatRmrk.Visibility = Visibility.Collapsed;
            this.GridList.Visibility = Visibility.Collapsed;
            this.stkpReadOnlyKhatian.Visibility = Visibility.Collapsed;
            this.chkSpecialEdit.IsEnabled = true;
            this.chkSpecialEdit.IsChecked = false;
            this.lblLUType1.Content = "";
            this.lblLUType2.Content = "";
            this.cmbLanType.SelectedIndex = 0;
            this.txtKhatRmrk.Text = "";
            this.txtKhatNote.Text = "";
            this.txtOwnerGrp.Text = "";
            this.txtOwnerSlNum.Text = "";
            this.txtOwnerName.Text = "";
            this.txtEmailId.Text = "";
            this.txtNationalIDNum.Text = "";
            this.txtBirthRegNum.Text = "";
            this.txtFatherName.Text = "";
            this.txtMotherName.Text = "";
            this.txtSpouseName.Text = "";
            this.txtOwnerArea.Text = "";
            this.txtOwnerAddress.Text = "";
            this.chkMale.IsChecked = true;
            this.chkFemale.IsChecked = true;
            this.chk3rdGen.IsChecked = true;
            this.chkClibGen.IsChecked = true;
            this.chkOtherGen.IsChecked = true;
            this.ChkGender_Click(this.chkMale, null);

            this.txtPlotSlNum.Text = "";
            this.txtPlotNum.Text = "";
            this.txtTPlotArea.Text = "";
            this.txtKhatShare.Text = "";
            this.txtKPlotArea.Text = "";
            this.txtKpltRmrk.Text = "";
            this.txtSKhtNum.Text = "";
            this.txtSPlotNum.Text = "";
            this.txtCPlotNum.Text = "";
            this.txtLandUse.Text = "";
            this.txtLandUse.Tag = "";

            this.lblLUType1.Content = "";
            this.lblLUType2.Content = "";

            this.btnAddOwner.IsEnabled = true;
            this.btnEditOwner.IsEnabled = false;

            this.btnAddPlot.IsEnabled = true;
            this.btnEditPlot.IsEnabled = false;

            this.txtSlNum1n.Text = "XXXX";
            this.txtSlNum1p.Text = "XXXX";

            this.lblTotalOwnerArea.Content = "0.00";
            this.lblTotalTPlotArea.Content = "0.0000";
            this.lblTotalKPlotArea.Content = "0.0000";

            this.dgvPrimaryOwner.ItemsSource = null;
            this.dgvPrimaryPlot.ItemsSource = null;
            this.dgvOwner.ItemsSource = null;
            this.dgvPlot.ItemsSource = null;
            this.KhatOwnerList1.Clear();
            this.KhatPlotList1.Clear();

            this.BkpKhatOwnerList1.Clear();
            this.BkpKhatPlotList1.Clear();

            this.tabControl1.SelectedIndex = 0;
            return await Task.FromResult(true);
        }
        private async void DgvOwner_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.dgvOwner.Items.Count == 0)
                return;

            if (this.dgvOwner.SelectedIndex < 0)
                this.dgvOwner.SelectedIndex = 0;

            int index1 = this.dgvOwner.SelectedIndex;
            CustomViewClasses.KhatOwnerListViewItem item1 = this.KhatOwnerList1[index1];
            if (item1.ownver != this.EntryEditStep1)
                return;

            this.txtSlNum1n.Text = index1.ToString();
            this.txtOwnerGrp.Text = item1.ownrgrp;
            this.txtOwnerSlNum.Text = item1.ownrnum;
            this.txtOwnerName.Text = item1.ownname;
            this.txtNationalIDNum.Text = item1.nidnum;
            this.txtBirthRegNum.Text = item1.bregnum;
            this.txtFatherName.Text = item1.fathernam;
            this.txtMotherName.Text = item1.mothernam;
            this.txtSpouseName.Text = item1.spousenam;
            this.txtPhoneNum.Text = item1.phone01;
            this.txtEmailId.Text = item1.email01;
            this.txtOwnerArea.Text = item1.ownrarea;
            this.txtOwnerAddress.Text = item1.address01;
            await this.FindOwnerGender(item1.gender);
            this.btnAddOwner.IsEnabled = false;
            this.btnEditOwner.IsEnabled = true;
        }

        private async Task<bool> FindOwnerGender(string OwnerGender = "পুরুষ")
        {
            System.Windows.Controls.CheckBox chkBox1 = new System.Windows.Controls.CheckBox();
            this.chkMale.IsChecked = false;
            this.chkFemale.IsChecked = false;
            this.chk3rdGen.IsChecked = false;
            this.chkClibGen.IsChecked = false;
            this.chkOtherGen.IsChecked = false;

            switch (OwnerGender)
            {
                case "পুরুষ":
                    this.chkMale.IsChecked = true;
                    chkBox1 = this.chkMale;
                    break;
                case "মহিলা":
                    this.chkFemale.IsChecked = true;
                    chkBox1 = this.chkFemale;
                    break;
                case "হিজড়া":
                    this.chk3rdGen.IsChecked = true;
                    chkBox1 = this.chk3rdGen;
                    break;
                case "প্রতিষ্ঠান":
                    this.chkClibGen.IsChecked = true;
                    chkBox1 = this.chkClibGen;
                    break;
                case "অন্যান্য":
                    this.chkOtherGen.IsChecked = true;
                    chkBox1 = this.chkOtherGen;
                    break;
            }
            this.ChkGender_Click(chkBox1, null);
            return await Task.FromResult(true);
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
                this.DgvOwner_MouseDoubleClick(null, null);
        }

        private async void BtnSavePrimary_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);
                string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();
                string ltcode1 = ((ComboBoxItem)this.cmbLanType.SelectedItem).Tag.ToString();
                //string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
                string khtstatus1 = this.MaxKhtstatus1;

                //string taxam1 = decimal.Parse("0" + CustomFunctions.UnicodeNumBan2Eng(this.txtTaxAmt.Text.Trim())).ToString();
                string kremark1 = this.txtKhatRmrk.Text.Trim();
                string khtnote1 = this.txtKhatNote.Text.Trim();
                if (unitcod1.Length == 0 || khatnum1.Length == 0 || ltcode1.Length == 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত প্রাথমিক তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                            MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }

                // Start Backup of Old Information
                string bkpref1 = CustomBaseInfo.SignedInUserList[0].signinnam.Trim() + " : " + this.ZilaThanaMouzaName1 + " -এর " + khtstatus1 + " খতিয়ান নম্বর - " + khatnum1b
                            + " -এর প্রাথমিক তথ্য সংরক্ষণের পূর্বে Backup করা হয়েছে";
                var pap1b = this.uimLinf1.SetParamForBackupKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                        _khtnum1: khatnum1, _bkpref1: bkpref1, _usrid1: this.usrid1, _sealid1: this.sealid1, _sealdes1: this.sealdes1, _usrses1: this.usrses1, _termid1: this.termid1);

                string JsonDs1b = await WpfProcessClass.GetDlrsAppJsonData(pap1b);
                // End of Backup


                var pap1 = this.uimLinf1.SetParamForUpdatePrimaryKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _khtnum1: khatnum1,
                    _shetnum1: shetnum1, _ltcode1: ltcode1, _kremark1: kremark1, _khtnote1: khtnote1, _khtstatus1: khtstatus1, _usrid1: this.usrid1, _sealid1: this.sealid1, _sealdes1: this.sealdes1,
                    _usrses1: this.usrses1, _termid1: this.termid1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return;

                this.tabOwnerEntry.Visibility = Visibility.Visible;
                this.tabPlotEntry.Visibility = Visibility.Visible;


                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + this.cmbKhatStatus.Text.Trim() + " খতিয়ান নম্বর - " + khatnum1b
                                                            + " -এর প্রাথমিক তথ্য সঠিকভাবে সংরক্ষণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry
                this.ActualKhatStep1 = this.EntryEditStep1; // Added on 01-July-2020
                Xceed.Wpf.Toolkit.MessageBox.Show("প্রাথমিক তথ্য সঠিকভাবে সংরক্ষণ করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
                this.btnSavePrimary_Count++;
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-8.k: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void BtnSaveOwner_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);
                if (unitcod1.Length == 0 || khatnum1.Length == 0)// || this.KhatOwnerList1.Count == 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                              MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }
                // Start Backup of Old Information
                //string khtstatus1 = this.cmbKhatStatus.Text.Trim();
                string khtstatus1 = this.MaxKhtstatus1;
                string bkpref1 = CustomBaseInfo.SignedInUserList[0].signinnam.Trim() + " : " + this.ZilaThanaMouzaName1 + " -এর " + khtstatus1 + " খতিয়ান নম্বর - " + khatnum1b
                            + " -এর মালিকের তথ্য সংরক্ষণের পূর্বে Backup করা হয়েছে";
                var pap1b = this.uimLinf1.SetParamForBackupKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                        _khtnum1: khatnum1, _bkpref1: bkpref1, _usrid1: this.usrid1, _sealid1: this.sealid1, _sealdes1: this.sealdes1, _usrses1: this.usrses1, _termid1: this.termid1);
                string JsonDs1b = await WpfProcessClass.GetDlrsAppJsonData(pap1b);
                // End of Backup

                //List<CustomViewClasses.KhatOwnerListViewItem> Lst1 = this.KhatOwnerList1.FindAll(x => x.ownver == this.EntryEditStep1).ToList();
                List<CustomViewClasses.KhatOwnerListViewItem> Lst1 = this.KhatOwnerList1.FindAll(x => x.ownver == this.MaxEntryEditStep1).ToList();
                var pap1 = this.uimLinf1.SetParamForUpdateKhatianOwnerInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                        _khatnum1: khatnum1, _khatOwnerList1: Lst1);// this.KhatOwnerList1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (CustomBaseInfo.DatabaseErrorInfoList.Count > 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("মালিকের তথ্য এন্ট্রি বিভ্রাটের কারনে সংরক্ষণ করা যাচ্ছে না।\nতথ্যাদি পরিক্ষা ও সংশোধন করে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle,
                        MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }
                //this.tabOwnerEntry.Visibility = Visibility.Visible;
                //this.tabPlotEntry.Visibility = Visibility.Visible;

                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + khtstatus1 + " খতিয়ান নম্বর - " + khatnum1b
                                                            + " -এর মালিকের তথ্য সঠিকভাবে সংরক্ষণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry

                Xceed.Wpf.Toolkit.MessageBox.Show("মালিকের তথ্য সঠিকভাবে সংরক্ষণ করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
                this.btnSaveOwner_Count++;
                // Added on 13-Jan-2023
                if (this.btnSaveOwner_Count > 0 && this.btnSavePlot_Count > 0)
                    this.btnSendSMS_Click(null, null);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-8.a: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void BtnSavePlot_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);
                if (unitcod1.Length == 0 || khatnum1.Length == 0)// || this.KhatPlotList1.Count == 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                             MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }
                // Start Backup of Old Information
                //string khtstatus1 = this.cmbKhatStatus.Text.Trim();
                string khtstatus1 = this.MaxKhtstatus1;
                string bkpref1 = CustomBaseInfo.SignedInUserList[0].signinnam.Trim() + " : " + this.ZilaThanaMouzaName1 + " -এর " + khtstatus1 + " খতিয়ান নম্বর - " + khatnum1b
                            + " -এর দাগের তথ্য সংরক্ষণের পূর্বে Backup করা হয়েছে";
                var pap1b = this.uimLinf1.SetParamForBackupKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                        _khtnum1: khatnum1, _bkpref1: bkpref1, _usrid1: this.usrid1, _sealid1: this.sealid1, _sealdes1: this.sealdes1, _usrses1: this.usrses1, _termid1: this.termid1);
                string JsonDs1b = await WpfProcessClass.GetDlrsAppJsonData(pap1b);
                // End of Backup

                //List<CustomViewClasses.KhatPlotListViewItem> Lst1 = this.KhatPlotList1.FindAll(x => x.pltver == this.EntryEditStep1).ToList();
                List<CustomViewClasses.KhatPlotListViewItem> Lst1 = this.KhatPlotList1.FindAll(x => x.pltver == this.MaxEntryEditStep1).ToList();
                var pap1 = this.uimLinf1.SetParamForUpdateKhatianPlotInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1,
                        _unitcod1: unitcod1, _khatnum1: khatnum1, _khatPlotList1: Lst1);//  this.KhatPlotList1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                if (CustomBaseInfo.DatabaseErrorInfoList.Count > 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("দাগের তথ্য এন্ট্রি বিভ্রাটের কারনে সংরক্ষণ করা যাচ্ছে না।\nতথ্যাদি পরিক্ষা ও সংশোধন করে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle,
                        MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);

                    return;
                }
                //this.tabOwnerEntry.Visibility = Visibility.Visible;
                //this.tabPlotEntry.Visibility = Visibility.Visible;

                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + khtstatus1 + " খতিয়ান নম্বর - " + khatnum1b + " -এর দাগের তথ্য সঠিকভাবে সংরক্ষণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry

                if (this.chkAddPlot.IsChecked == true)
                {
                    this.btnUpdateSinglePlot_Click(null, null);
                }

                Xceed.Wpf.Toolkit.MessageBox.Show("দাগের তথ্য সঠিকভাবে সংরক্ষণ করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
                this.btnSavePlot_Count++;
                // Added on 13-Jan-2023
                if (this.btnSaveOwner_Count > 0 && this.btnSavePlot_Count > 0)
                    this.btnSendSMS_Click(null, null);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-8.b: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }
        private async Task<bool> ShowIndividualKhatianInfo()
        {
            try
            {
                this.lblOwnerAreaError.Visibility = Visibility.Hidden;
                if (this.SelectedKhatian == null)
                    return await Task.FromResult(false);

                //if (this.autoMouzaSearch.SelectedValue == null || this.autoSheetSearch.SelectedValue == null || this.SelectedKhatian == null)
                //    return false;

                this.stkpPrimaryUpdatePanel.Visibility = Visibility.Visible;
                this.txtReadOnlyKhatStatus.Visibility = (this.stkpPrimaryUpdatePanel.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible);

                string rsnum1 = this.SelectedKhatian.RSNum;// this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.SelectedKhatian.UnitCod;// this.autoMouzaSearch.SelectedValue.ToString();
                string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                string shetnum1 = this.SelectedKhatian.SheetNum;// this.autoSheetSearch.SelectedValue.ToString();



                string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
                this.MaxKhtstatus1 = khtstatus1;
                this.MaxEntryEditStep1 = int.Parse(((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Tag.ToString().Trim());

                if (unitcod1.Length == 0 || khatnum1.Length == 0 || shetnum1.Length == 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                            MessageBoxImage.Stop, MessageBoxResult.OK);
                    return false;
                }
                string kht1n = CustomFunctions.UnicodeNumEng2Ban(this.txtKhtNum.Text.Trim());
                List<CustomViewClasses.UserKhatListViewItem> khtPermit1 = this.UserKhatList1.FindAll(x => x.rsnum == rsnum1 && x.unitcod == unitcod1 && x.khtnumb.Trim() == kht1n).ToList();

                var pap1 = this.uimLinf1.SetParamShowKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _khtver: "CURRENT", _rsnum1: rsnum1,
                    _unitcod1: unitcod1, _khatnum1: khatnum1, _shetnum1: shetnum1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);

                if (CustomBaseInfo.DatabaseErrorInfoList.Count > 0) // Tobe tested
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                        MessageBoxImage.Stop, MessageBoxResult.OK);
                    return await Task.FromResult(false);
                }
                DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);

                if (khtPermit1.Count > 0 && ds1.Tables[0].Rows.Count == 0 && this.IsEntryEditBlockd == true)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("এই মৌজার খতিয়ান বর্তমান অবস্থাঃ '" + this.MouzaEntryStatus + "'।\nঅতএব, নতুন " + khtstatus1 + " খতিয়ান এন্ট্রি সম্ভব নয়।, ধন্যবাদ।",
                        CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                    return false;
                }
                else if (khtPermit1.Count == 0 && ds1.Tables[0].Rows.Count == 0)
                {
                    //if (EntryEditStep1 == 2)
                    //    System.Windows.MessageBox.Show("এই খতিয়ান নম্বরটি তথ্যভান্ডরে অন্তর্ভুক্ত হয় নাই।\nঅন্তর্ভুক্ত নম্বর দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                    //                MessageBoxImage.Stop, MessageBoxResult.OK, MessageBoxOptions.None);
                    //else
                    //    System.Windows.MessageBox.Show("এই খতিয়ান নম্বরটি আপনার অনুমতি বহির্ভূত।\nঅনুমতির অন্তর্ভুক্ত নম্বর দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                    //        MessageBoxImage.Stop, MessageBoxResult.OK, MessageBoxOptions.None);

                    if (!(this.EntryEditStep1 == 2 || this.EntryEditStep1 == 6)) //(this.EntryEditStep1 < 2)
                    {
                        Xceed.Wpf.Toolkit.MessageBox.Show("এই খতিয়ান নম্বরটি আপনার অনুমতি বহির্ভূত।\nঅনুমতির অন্তর্ভুক্ত নম্বর দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle,
                            MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                        return false;
                    }
                    else
                    {
                        if (this.chkSpecialEdit.IsChecked == true)
                        {
                            MessageBoxResult msgresult = Xceed.Wpf.Toolkit.MessageBox.Show("এই খতিয়ানটি তথ্যভান্ডরে অন্তর্ভুক্ত হয় নাই।\nআপনি কি এটি অন্তর্ভুক্ত করতে চান?",
                                               CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
                            if (msgresult != MessageBoxResult.Yes)
                                return false;
                        }
                    }
                }

                if (ds1.Tables[0].Rows.Count == 0 && this.MouzaEntryStatus == "খসড়া প্রকাশনা সম্পাদিত" && this.EntryEditStep1 == 3) // Added on 25-Feb-2020
                {
                    MessageBoxResult msgresult = Xceed.Wpf.Toolkit.MessageBox.Show("এই খতিয়ানটি তথ্যভান্ডরে অন্তর্ভুক্ত হয় নাই।\nআপনি কি এটি অন্তর্ভুক্ত করতে চান?",
                       CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
                    if (msgresult != MessageBoxResult.Yes)
                        return false;

                    this.ActualKhatStep1 = 3;
                }
                this.stkpKhatList.Visibility = Visibility.Collapsed;
                if (ds1.Tables[0].Rows.Count == 0)
                {
                    this.tabOwnerEntry.Visibility = Visibility.Collapsed;
                    this.tabPlotEntry.Visibility = Visibility.Collapsed;
                    return await Task.FromResult(true);
                }

                DataRow dr1 = ds1.Tables[0].Rows[0];
                //string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
                string khtstatus2 = dr1["khtstatus"].ToString().Trim();

                this.ActualKhatStep1 = (khtstatus2 == "বুঝারত স্তর" ? 0 : (khtstatus2 == "তসদিক স্তর" ? 1 : (khtstatus2 == "খসড়া প্রকাশনা স্তর" || khtstatus2 == "খসড়া প্রকাশনা সম্পাদিত" ? 2 :
                                       (khtstatus2 == "আপত্তি স্তর" ? 3 : (khtstatus2 == "আপিল স্তর" ? 4 : (khtstatus2 == "চূড়ান্ত যাঁচ স্তর" ? 5 : 6))))));

                this.MaxKhtstatus1 = khtstatus2;
                this.MaxEntryEditStep1 = this.ActualKhatStep1;
                //-- New Addition on 16-Jan-2020
                bool updateSucceed = false;
                if (this.EntryEditStep1 == 3 && khtstatus1 == "আপত্তি স্তর" && khtstatus2 == "খসড়া প্রকাশনা সম্পাদিত" && khtPermit1.Count > 0)
                {
                    //নিম্নলিখিত প্রসেসের মাধ্যমে খতিয়ানটি "খসড়া প্রকাশনা সম্পাদিত" স্তর থেকে "আপত্তি স্তর" -এ সাবমিট হবে।
                    updateSucceed = await this.FinalKhatianUpdate(rsnum1a: rsnum1, unitcod1a: unitcod1, khatnum1a: khatnum1, khtstatus1a: khtstatus2, khtstatus1n: khtstatus1);
                    khtstatus2 = (updateSucceed ? khtstatus1 : khtstatus2);
                    this.ActualKhatStep1 = (updateSucceed ? 3 : 2);
                    await this.ShowIndividualKhatianInfo();
                    //return true;
                }
                //-- End of New Addition on 16-Jan-2020
                this.txtReadOnlyKhatStatus.Text = "খতিয়ানটি " + khtstatus2 + " - এর অন্তর্ভুক্ত";
                this.txtReadOnlyKhatStatus.Foreground = (khtstatus2 == "বুঝারত স্তর" ? System.Windows.Media.Brushes.DarkBlue : 
                    (khtstatus2 == "তসদিক স্তর" ? System.Windows.Media.Brushes.Red :  (khtstatus2 == "খসড়া প্রকাশনা স্তর" ? System.Windows.Media.Brushes.Maroon : 
                    (khtstatus2 == "আপত্তি স্তর" ? System.Windows.Media.Brushes.DarkViolet : System.Windows.Media.Brushes.Black))));

                #region Optional Matter, Maybe activate later after management instruction -- Hafiz 02-Feb-2020

                //if (khtstatus1 != khtstatus2)
                //{
                //    this.stkpReadOnlyKhatian.Visibility = Visibility.Visible;
                //    this.txtReadOnlyKhatStatus.Visibility = Visibility.Visible;
                //    //if (this.EntryEditStep1 == 0)
                //    //{
                //    //    System.Windows.MessageBox.Show("এই খতিয়ানটি বর্তমানে " + khtstatus2 + " -এর অন্তর্ভুক্ত।\nসঠিক তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                //    //        MessageBoxImage.Stop, MessageBoxResult.OK, MessageBoxOptions.None);
                //    //    return false;
                //    //}
                //    //else if (this.EntryEditStep1 == 1)
                //    //    this.stkpReadOnlyKhatian.Visibility = Visibility.Visible;
                //    //System.Windows.MessageBox.Show("এই খতিয়ানটির " + khtstatus2 + " -এর কাজ সম্পন্ন হয়েছে।\nকেবলমত্র খতিয়ানটি দৃশ্যমান করা হলো, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                //    //    MessageBoxImage.Stop, MessageBoxResult.OK, MessageBoxOptions.None);
                //}

                #endregion
                this.chkPrevKhatList.IsEnabled = false;
                this.chkSpecialEdit.IsEnabled = false;
                foreach (ComboBoxItem item in this.cmbLanType.Items)
                {
                    if (item.Tag.ToString().Trim() == dr1["ltcode"].ToString().Trim())
                    {
                        this.cmbLanType.SelectedItem = item;
                        break;
                    }
                }

                List<CustomViewClasses.MapSheetInfoList> ShtLst1 = this.MapSheetInfoList1.FindAll(x => x.rsnum == rsnum1 && x.unitcod == unitcod1).ToList();
                this.autoSheetSearch.ItemsSource = ShtLst1;
                this.autoSheetSearch.SelectedValue = dr1["shetnum"].ToString().Trim();

                this.txtKhatRmrk.Text = dr1["kremark"].ToString().Trim();
                this.txtKhatNote.Text = dr1["khtnote"].ToString().Trim();
                //-- Edited on 31-Oct-2023 --------
                //this.cmbLanType.IsEnabled = (this.EntryEditStep1 <= 1 || this.EntryEditStep1 == 3 || this.EntryEditStep1 == 4
                //|| this.EntryEditStep1 == 5 || this.chkSpecialEdit.IsChecked == true);

                this.cmbLanType.IsEnabled = (this.EntryEditStep1 <= 1 || this.EntryEditStep1 == 3 || this.EntryEditStep1 == 4
                    || this.EntryEditStep1 == 5 || this.EntryEditStep1 == 6 || this.chkSpecialEdit.IsChecked == true);
                this.tabOwnerEntry.Visibility = Visibility.Visible;
                this.tabPlotEntry.Visibility = Visibility.Visible;
                this.dgvOwner.ItemsSource = null;
                this.dgvPlot.ItemsSource = null;
                this.dgvPrimaryOwner.ItemsSource = null;
                this.dgvPrimaryPlot.ItemsSource = null;

                this.KhatPlotList1.Clear();
                this.KhatOwnerList1.Clear();

                foreach (DataRow pl in ds1.Tables[1].Rows)
                {
                    CustomViewClasses.KhatPlotListViewItem item1 = new CustomViewClasses.KhatPlotListViewItem(
                        _rsnum: pl["rsnum"].ToString(),
                        _unitcod: pl["unitcod"].ToString(),
                        _khtnum: pl["khtnum"].ToString(),
                        _slnum: CustomFunctions.UnicodeNumEng2Ban(pl["slnum"].ToString().Trim()),
                        _pltnum: CustomFunctions.UnicodeNumEng2Ban(pl["pltnum"].ToString().Trim()),
                        _pltver: this.ActualKhatStep1, //this.EntryEditStep1,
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
                        _common_color: this.ForColor[this.ActualKhatStep1],// "DarkBlue",
                        _common_sthru: "Collapsed"
                    );
                    #region Re-write the above way -- 02-Feb-2020
                    //CustomViewClasses.KhatPlotListViewItem item1 = new CustomViewClasses.KhatPlotListViewItem()
                    //{
                    //    rsnum = pl["rsnum"].ToString(),
                    //    unitcod = pl["unitcod"].ToString(),
                    //    khtnum = pl["khtnum"].ToString(),
                    //    slnum = CustomFunctions.UnicodeNumEng2Ban(pl["slnum"].ToString().Trim()),
                    //    pltnum = CustomFunctions.UnicodeNumEng2Ban(pl["pltnum"].ToString().Trim()),
                    //    pltver = this.EntryEditStep1,
                    //    kriuse = pl["kriuse"].ToString().Trim(),
                    //    nkriuse = pl["nkriuse"].ToString().Trim(),
                    //    lutype = pl["lutype"].ToString().Trim(),
                    //    lucode = pl["lucode"].ToString().Trim(),
                    //    luname = pl["luname"].ToString().Trim(),
                    //    tpltarea = CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.0000}", pl["tpltarea"])),
                    //    khtshare = CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.000}", pl["khtshare"])),
                    //    kpltarea = CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.0000}", pl["kpltarea"])),
                    //    kpltrmrk = pl["kpltrmrk"].ToString().Trim(),
                    //    skhtnum = pl["skhtnum"].ToString().Trim(),
                    //    spltnum = pl["spltnum"].ToString().Trim(),
                    //    cpltnum = pl["cpltnum"].ToString().Trim(),
                    //    pltnum_color = "DarkBlue",
                    //    kriuse_color = "DarkBlue",
                    //    nkriuse_color = "DarkBlue",
                    //    lutype_color = "DarkBlue",
                    //    luname_color = "DarkBlue",
                    //    tpltarea_color = "DarkBlue",
                    //    khtshare_color = "DarkBlue",
                    //    kpltarea_color = "DarkBlue",
                    //    kpltrmrk_color = "DarkBlue",
                    //    skhtnum_color = "DarkBlue",
                    //    spltnum_color = "DarkBlue",
                    //    cpltnum_color = "DarkBlue",

                    //    pltnum_sthru = "Collapsed",
                    //    kriuse_sthru = "Collapsed",
                    //    nkriuse_sthru = "Collapsed",
                    //    lutype_sthru = "Collapsed",
                    //    luname_sthru = "Collapsed",
                    //    tpltarea_sthru = "Collapsed",
                    //    khtshare_sthru = "Collapsed",
                    //    kpltarea_sthru = "Collapsed",
                    //    kpltrmrk_sthru = "Collapsed",
                    //    skhtnum_sthru = "Collapsed",
                    //    spltnum_sthru = "Collapsed",
                    //    cpltnum_sthru = "Collapsed",
                    //};
                    #endregion
                    this.KhatPlotList1.Add(item1);
                }

                foreach (DataRow ow in ds1.Tables[2].Rows)
                {
                    //string abc = string.Format("{0:0.0000}", ow["ownrarea"]);
                    CustomViewClasses.KhatOwnerListViewItem item1 = new CustomViewClasses.KhatOwnerListViewItem(
                        _rsnum: ow["rsnum"].ToString(),
                        _unitcod: ow["unitcod"].ToString(),
                        _khtnum: ow["khtnum"].ToString(),
                        _ownrgrp: CustomFunctions.UnicodeNumEng2Ban(ow["ownrgrp"].ToString()),
                        _ownrnum: CustomFunctions.UnicodeNumEng2Ban(ow["ownrnum"].ToString()),
                        _ownver: this.ActualKhatStep1, //this.EntryEditStep1,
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
                        _khtstatus: khtstatus2,
                        _common_color: this.ForColor[this.ActualKhatStep1],// "DarkBlue",
                        _common_sthru: "Collapsed"

                    );
                    #region Re-write the above way -- 02-Feb-2020

                    //CustomViewClasses.KhatOwnerListViewItem item1 = new CustomViewClasses.KhatOwnerListViewItem()
                    //{
                    //    rsnum = ow["rsnum"].ToString(),
                    //    unitcod = ow["unitcod"].ToString(),
                    //    khtnum = ow["khtnum"].ToString(),
                    //    ownrgrp = CustomFunctions.UnicodeNumEng2Ban(ow["ownrgrp"].ToString()),
                    //    ownrnum = CustomFunctions.UnicodeNumEng2Ban(ow["ownrnum"].ToString()),
                    //    ownver = this.EntryEditStep1,
                    //    ownname = ow["ownname"].ToString().Trim(),
                    //    gender = ow["gender"].ToString().Trim(),
                    //    nidnum = ow["nidnum"].ToString(),
                    //    bregnum = ow["bregnum"].ToString().Trim(),
                    //    fathernam = ow["fathernam"].ToString().Trim(),
                    //    mothernam = ow["mothernam"].ToString().Trim(),
                    //    spousenam = ow["spousenam"].ToString().Trim(),
                    //    phone01 = ow["phone01"].ToString().Trim(),
                    //    email01 = ow["email01"].ToString().Trim(),
                    //    address01 = ow["address01"].ToString().Trim(),
                    //    ownrarea = CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.000}", ow["ownrarea"])),
                    //    ownname_color = "DarkBlue",
                    //    gender_color = "DarkBlue",
                    //    nidnum_color = "DarkBlue",
                    //    bregnum_color = "DarkBlue",
                    //    fathernam_color = "DarkBlue",
                    //    mothernam_color = "DarkBlue",
                    //    ownrarea_color = "DarkBlue",
                    //    spousenam_color = "DarkBlue",
                    //    phone01_color = "DarkBlue",
                    //    email01_color = "DarkBlue",
                    //    address01_color = "DarkBlue",
                    //    ownname_sthru = "Collapsed",
                    //    gender_sthru = "Collapsed",
                    //    nidnum_sthru = "Collapsed",
                    //    bregnum_sthru = "Collapsed",
                    //    fathernam_sthru = "Collapsed",
                    //    mothernam_sthru = "Collapsed",
                    //    spousenam_sthru = "Collapsed",
                    //    phone01_sthru = "Collapsed",
                    //    email01_sthru = "Collapsed",
                    //    address01_sthru = "Collapsed",
                    //    ownrarea_sthru = "Collapsed",
                    //    khtstatus = khtstatus2
                    //};
                    #endregion
                    this.KhatOwnerList1.Add(item1);
                }
                if (this.KhatOwnerList1.Count > 0 || this.KhatPlotList1.Count > 0)
                    this.btnSavePrimary_Count = 1;

                if (this.KhatOwnerList1.Count > 0)
                    this.btnSaveOwner_Count = 1;

                if (this.KhatPlotList1.Count > 0)
                    this.btnSavePlot_Count = 1;

                //-- Correction under progress on 31-Jan-2020 ------------------
                if (khtstatus2 != "বুঝারত স্তর")
                {
                    this.BackupsOfKahtInfo1 = new CustomViewClasses.BackupsOfKahtInfo();
                    var pap1b = this.uimLinf1.SetParamShowKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _khtver: "BACKUPS01", _rsnum1: rsnum1,
                      _unitcod1: unitcod1, _khatnum1: khatnum1, _shetnum1: shetnum1);
                    string JsonDs1b = await WpfProcessClass.GetDlrsAppJsonData(pap1b);
                    if (JsonDs1b == null)
                        return await Task.FromResult(false);
                    DataSet ds1b = JsonConvert.DeserializeObject<DataSet>(JsonDs1b);
                    if (ds1b != null)
                        this.BackupsOfKahtInfo1 = new CustomViewClasses.BackupsOfKahtInfo(ds1b);

                    if (this.BackupsOfKahtInfo1.BkpPrimayList.Count > 0)
                        await this.GetComparisonInformation();
                }

                { // Note
                    // Code goes from here to set comparatives in different version datas in  grids 
                    // Temporary blocked for now -- 02-Feb-2020 5:37 PM
                    //if (khtstatus2 == "তসদিক স্তর" || khtstatus2 == "খসড়া প্রকাশনা স্তর" || khtstatus2 == "খসড়া প্রকাশনা সম্পাদিত")
                    //(this.EntryEditStep1 == 1 && khtstatus1 == "তসদিক স্তর" && khtstatus2 == "তসদিক স্তর")   // if তসদিক স্তর then call বুঝারত স্তর from KHTDAT1 column
                    //{
                    //    this.ShowIndividualKhatian_Backup1("DATA1"); // call বুঝারত স্তর from KHTDAT1 column
                    //    this.CompareOwnersStep1WithStep0();
                    //    this.ComparePlotsStep1WithStep0();
                    //}
                    //else if (this.EntryEditStep1 == 3)   // if আপত্তি স্তর then call বুঝারত স্তর from KHTDAT1, তসদিক স্তর from KHTDAT2 column, খসড়া প্রকাশনা সম্পাদিত from KHTDAT3
                    //{
                    //    this.ShowIndividualKhatian_Backup1("DATA1"); // call বুঝারত স্তর from KHTDAT1 column
                    //    this.CompareOwnersStep1WithStep0();
                    //    this.ComparePlotsStep1WithStep0();

                    //    ////this.ShowIndividualKhatian_Backup1("DATA2"); // call তসদিক স্তর from KHTDAT2 column
                    //    ////this.ShowIndividualKhatian_Backup1("DATA3"); // call খসড়া প্রকাশনা সম্পাদিত from KHTDAT3 column
                    //}
                    //else if (this.EntryEditStep1 == 4)   // if আপিল স্তর then call বুঝারত স্তর, তসদিক স্তর এবং আপত্তি স্তর from KHTDAT2 column
                    //{
                    //    this.ShowIndividualKhatian_Backup1("DATA1"); // call বুঝারত স্তর from KHTDAT1 column
                    //    this.ShowIndividualKhatian_Backup1("DATA2"); // call তসদিক স্তর from KHTDAT2 column
                    //    this.ShowIndividualKhatian_Backup1("DATA3"); // call খসড়া প্রকাশনা সম্পাদিত from KHTDAT3 column
                    //    this.ShowIndividualKhatian_Backup1("DATA4"); // call আপত্তি স্তর from KHTDAT4 column
                    //}
                }
                //-- End of Correction under progress on 31-Jan-2020 ------------------

                this.LblTotalOwnerAreaTitle_MouseDoubleClick(null, null);
                this.LblTotalPlotAreaTitle_MouseDoubleClick(null, null);
                this.dgvOwner.ItemsSource = this.KhatOwnerList1;
                this.dgvPlot.ItemsSource = this.KhatPlotList1;
                this.dgvPrimaryOwner.ItemsSource = this.KhatOwnerList1.ToList();
                this.dgvPrimaryPlot.ItemsSource = this.KhatPlotList1.ToList();

                this.stkpKhatNameCopy.Visibility = (khtstatus1 == khtstatus2 && this.EntryEditStep1 == 0 ? Visibility.Visible : Visibility.Hidden);
                this.stkpPrimaryUpdatePanel.Visibility = (khtstatus1 == khtstatus2 && khtPermit1.Count > 0 ? Visibility.Visible : Visibility.Hidden);
                this.stkpOwnerUpdatePanel.Visibility = (khtstatus1 == khtstatus2 && khtPermit1.Count > 0 ? Visibility.Visible : Visibility.Hidden);
                this.stkpPlotUpdatePanel.Visibility = (khtstatus1 == khtstatus2 && khtPermit1.Count > 0 ? Visibility.Visible : Visibility.Hidden);

                this.btnOwnerDelete.IsEnabled = (khtstatus1 == khtstatus2 && khtPermit1.Count > 0 ? true : false);
                this.btnPlotDelete.IsEnabled = (khtstatus1 == khtstatus2 && khtPermit1.Count > 0 ? true : false);
                // Start of Special Edit Execution -- Hafiz 05-Jan-2020
                //if (this.chkSpecialEdit.IsChecked == true && ((this.EntryEditStep1 == 2) && (khtstatus1 == "খসড়া প্রকাশনা স্তর"
                //    && (khtstatus2 == "খসড়া প্রকাশনা স্তর" || khtstatus2 == "খসড়া প্রকাশনা সম্পাদিত")))
                //    || ((this.EntryEditStep1 == 6) && (khtstatus1 == "চূড়ান্ত প্রকাশনা স্তর" && (khtstatus2 == "চূড়ান্ত প্রকাশনা স্তর" || khtstatus2 == "চূড়ান্ত প্রকাশনা সম্পাদিত"))))
                //{
                //    this.stkpPrimaryUpdatePanel.Visibility = Visibility.Visible;
                //    this.stkpOwnerUpdatePanel.Visibility = Visibility.Visible;
                //    this.stkpPlotUpdatePanel.Visibility = Visibility.Visible;
                //    this.stkpFinalUpdatePanel.Visibility = Visibility.Hidden;
                //    this.btnOwnerDelete.IsEnabled = true;
                //    this.btnPlotDelete.IsEnabled = true;
                //}


                bool isDraftStep = this.EntryEditStep1 == 2
                       && khtstatus1 == "খসড়া প্রকাশনা স্তর"
                       && (khtstatus2 == "খসড়া প্রকাশনা স্তর" || khtstatus2 == "খসড়া প্রকাশনা সম্পাদিত");

                bool isFinalStep = this.EntryEditStep1 == 6
                       && khtstatus1 == "চূড়ান্ত প্রকাশনা স্তর"
                       && (khtstatus2 == "চূড়ান্ত প্রকাশনা স্তর" || khtstatus2 == "চূড়ান্ত প্রকাশনা সম্পাদিত");

                if (this.chkSpecialEdit.IsChecked == true && (isDraftStep || isFinalStep))
                {
                    this.stkpPrimaryUpdatePanel.Visibility = Visibility.Visible;
                    this.stkpOwnerUpdatePanel.Visibility = Visibility.Visible;
                    this.stkpPlotUpdatePanel.Visibility = Visibility.Visible;
                    this.stkpFinalUpdatePanel.Visibility = Visibility.Hidden;
                    this.btnOwnerDelete.IsEnabled = true;
                    this.btnPlotDelete.IsEnabled = true;
                }


                // End of Special Edit Execution
                this.stkpReadOnlyKhatian.Visibility = (this.stkpPrimaryUpdatePanel.Visibility == Visibility.Visible || this.stkpSpecialEdit.Visibility == Visibility.Visible ?
                    Visibility.Collapsed : Visibility.Visible);
                this.txtReadOnlyKhatStatus.Visibility = (this.stkpPrimaryUpdatePanel.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible);
                return await Task.FromResult(true);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-8.c: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
        }

        private async Task<bool> GetComparisonInformation()
        {
            this.dgvOwner.ItemsSource = null;
            this.dgvPlot.ItemsSource = null;
            this.KhatOwnerList1 = this.KhatOwnerList1.FindAll(x => x.ownver == this.MaxEntryEditStep1).ToList();
            this.KhatPlotList1 = this.KhatPlotList1.FindAll(x => x.pltver == this.MaxEntryEditStep1).ToList();
            int BkpKhatStep1 = this.ActualKhatStep1 - 1;
            var BackupsOfKahtFun1 = new CustomViewClasses.BackupsOfKahtInfo();
            #region Comparison Owner Information 
            var lstOwner1b = this.BackupsOfKahtInfo1.BkpOwnerList.FindAll(x => x.ownver == BkpKhatStep1).OrderBy(y => y.ownrgrp).ThenBy(z => z.ownrnum).ToList();
            foreach (var oitm in lstOwner1b)
            {
                string ocolor = this.ForColor[oitm.ownver];
                var Curritem1 = this.KhatOwnerList1.FindAll(x => x.ownver == this.MaxEntryEditStep1 && x.ownrgrp == oitm.ownrgrp && x.ownrnum == oitm.ownrnum).ToList(); // Added on 03-Feb-2020
                if (Curritem1.Count > 0)
                {
                    var ci1 = Curritem1[0];
                    ci1.ownname_color = this.ForColor[ci1.ownver];
                    ci1.gender_color = this.ForColor[ci1.ownver];
                    ci1.nidnum_color = this.ForColor[ci1.ownver];
                    ci1.bregnum_color = this.ForColor[ci1.ownver];
                    ci1.fathernam_color = this.ForColor[ci1.ownver];
                    ci1.mothernam_color = this.ForColor[ci1.ownver];
                    ci1.spousenam_color = this.ForColor[ci1.ownver];
                    ci1.phone01_color = this.ForColor[ci1.ownver];
                    ci1.email01_color = this.ForColor[ci1.ownver];
                    ci1.address01_color = this.ForColor[ci1.ownver];
                    ci1.ownrarea_color = this.ForColor[ci1.ownver];

                    if (ci1.ownname.Trim() != oitm.ownname.Trim() || ci1.gender.Trim() != oitm.gender.Trim() || ci1.nidnum.Trim() != oitm.nidnum.Trim() ||
                        ci1.bregnum.Trim() != oitm.bregnum.Trim() || ci1.fathernam.Trim() != oitm.fathernam.Trim() || ci1.mothernam.Trim() != oitm.mothernam.Trim() ||
                        ci1.spousenam.Trim() != oitm.spousenam.Trim() || ci1.phone01.Trim() != oitm.phone01.Trim() || ci1.email01.Trim() != oitm.email01.Trim() ||
                        ci1.address01.Trim() != oitm.address01.Trim() || ci1.ownrarea.Trim() != oitm.ownrarea.Trim())
                    {
                        CustomViewClasses.KhatOwnerListViewItem item1 = new CustomViewClasses.KhatOwnerListViewItem(
                           _rsnum: oitm.rsnum,
                           _unitcod: oitm.unitcod,
                           _khtnum: oitm.khtnum,
                           _ownrgrp: oitm.ownrgrp,
                           _ownrnum: oitm.ownrnum,
                           _ownver: oitm.ownver,
                           _ownname: oitm.ownname.Trim(),
                           _gender: oitm.gender.Trim(),
                           _nidnum: oitm.nidnum.Trim(),
                           _bregnum: oitm.bregnum.Trim(),
                           _fathernam: oitm.fathernam.Trim(),
                           _mothernam: oitm.mothernam.Trim(),
                           _spousenam: oitm.spousenam.Trim(),
                           _phone01: oitm.phone01.Trim(),
                           _email01: oitm.email01.Trim(),
                           _address01: oitm.address01.Trim(),
                           _ownrarea: oitm.ownrarea.Trim(),
                           _khtstatus: oitm.khtstatus,
                           _common_color: ocolor,
                           _common_sthru: "Collapsed"
                           );

                        BackupsOfKahtFun1.SetOwnerStricThtue(ci1, item1);

                        if ((item1.ownname + item1.gender + item1.nidnum + item1.bregnum + item1.fathernam + item1.mothernam
                            + item1.spousenam + item1.phone01 + item1.email01 + item1.address01 + item1.ownrarea).Length > 0)
                        {
                            this.KhatOwnerList1.Add(item1);
                        }
                    }

                    BackupsOfKahtFun1.ExchangeOwnerColor(ci1, oitm);
                }
                else if (Curritem1.Count == 0)
                {
                    CustomViewClasses.KhatOwnerListViewItem item1 = new CustomViewClasses.KhatOwnerListViewItem(
                          _rsnum: oitm.rsnum,
                          _unitcod: oitm.unitcod,
                          _khtnum: oitm.khtnum,
                          _ownrgrp: oitm.ownrgrp,
                          _ownrnum: oitm.ownrnum,
                          _ownver: oitm.ownver,
                          _ownname: oitm.ownname.Trim(),
                          _gender: oitm.gender.Trim(),
                          _nidnum: oitm.nidnum.Trim(),
                          _bregnum: oitm.bregnum.Trim(),
                          _fathernam: oitm.fathernam.Trim(),
                          _mothernam: oitm.mothernam.Trim(),
                          _spousenam: oitm.spousenam.Trim(),
                          _phone01: oitm.phone01.Trim(),
                          _email01: oitm.email01.Trim(),
                          _address01: oitm.address01.Trim(),
                          _ownrarea: oitm.ownrarea.Trim(),
                          _khtstatus: oitm.khtstatus,
                          _common_color: ocolor,
                          _common_sthru: "Collapsed",
                          _phone01_sthru: (oitm.phone01.Trim().Length > 0 ? "Visible" : "Collapsed"),
                          _email01_sthru: (oitm.email01.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _ownname_sthru: (oitm.ownname.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _ownrarea_sthru: (oitm.ownrarea.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _spousenam_sthru: (oitm.spousenam.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _fathernam_sthru: (oitm.fathernam.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _mothernam_sthru: (oitm.mothernam.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _address01_sthru: (oitm.address01.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _nidnum_sthru: (oitm.nidnum.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _bregnum_sthru: (oitm.bregnum.Trim().Length > 0 ? "Visible" : "Collapsed")
                          );


                    if ((item1.ownname + item1.gender + item1.nidnum + item1.bregnum + item1.fathernam + item1.mothernam
                        + item1.spousenam + item1.phone01 + item1.email01 + item1.address01 + item1.ownrarea).Length > 0)
                    {
                        this.KhatOwnerList1.Add(item1);
                    }
                }
            }
            var lstOwner1b1 = this.BackupsOfKahtInfo1.BkpOwnerList.FindAll(x => x.ownver == BkpKhatStep1 - 1).OrderBy(y => y.ownrgrp).ThenBy(z => z.ownrnum).ToList();
            foreach (var oitmb1 in lstOwner1b1)
            {
                string ocolor1b = this.ForColor[oitmb1.ownver];
                var Curritem1b = this.KhatOwnerList1.FindAll(x => x.ownver == this.MaxEntryEditStep1 && x.ownrgrp == oitmb1.ownrgrp && x.ownrnum == oitmb1.ownrnum).ToList();
                // Added on 03-Feb-2020
                if (Curritem1b.Count > 0)
                {
                    var ci1b = Curritem1b[0];
                    ci1b.ownname_color = this.ForColor[ci1b.ownver];
                    ci1b.gender_color = this.ForColor[ci1b.ownver];
                    ci1b.nidnum_color = this.ForColor[ci1b.ownver];
                    ci1b.bregnum_color = this.ForColor[ci1b.ownver];
                    ci1b.fathernam_color = this.ForColor[ci1b.ownver];
                    ci1b.mothernam_color = this.ForColor[ci1b.ownver];
                    ci1b.spousenam_color = this.ForColor[ci1b.ownver];
                    ci1b.phone01_color = this.ForColor[ci1b.ownver];
                    ci1b.email01_color = this.ForColor[ci1b.ownver];
                    ci1b.address01_color = this.ForColor[ci1b.ownver];
                    ci1b.ownrarea_color = this.ForColor[ci1b.ownver];

                    if (ci1b.ownname.Trim() != oitmb1.ownname.Trim() || ci1b.gender.Trim() != oitmb1.gender.Trim() || ci1b.nidnum.Trim() != oitmb1.nidnum.Trim() ||
                        ci1b.bregnum.Trim() != oitmb1.bregnum.Trim() || ci1b.fathernam.Trim() != oitmb1.fathernam.Trim() || ci1b.mothernam.Trim() != oitmb1.mothernam.Trim() ||
                        ci1b.spousenam.Trim() != oitmb1.spousenam.Trim() || ci1b.phone01.Trim() != oitmb1.phone01.Trim() || ci1b.email01.Trim() != oitmb1.email01.Trim() ||
                        ci1b.address01.Trim() != oitmb1.address01.Trim() || ci1b.ownrarea.Trim() != oitmb1.ownrarea.Trim())
                    {

                        CustomViewClasses.KhatOwnerListViewItem item111 = new CustomViewClasses.KhatOwnerListViewItem(
                    _rsnum: oitmb1.rsnum,
                    _unitcod: oitmb1.unitcod,
                    _khtnum: oitmb1.khtnum,
                    _ownrgrp: oitmb1.ownrgrp,
                    _ownrnum: oitmb1.ownrnum,
                    _ownver: oitmb1.ownver,
                    _ownname: oitmb1.ownname.Trim(),
                    _gender: oitmb1.gender.Trim(),
                    _nidnum: oitmb1.nidnum.Trim(),
                    _bregnum: oitmb1.bregnum.Trim(),
                    _fathernam: oitmb1.fathernam.Trim(),
                    _mothernam: oitmb1.mothernam.Trim(),
                    _spousenam: oitmb1.spousenam.Trim(),
                    _phone01: oitmb1.phone01.Trim(),
                    _email01: oitmb1.email01.Trim(),
                    _address01: oitmb1.address01.Trim(),
                    _ownrarea: oitmb1.ownrarea.Trim(),
                    _khtstatus: oitmb1.khtstatus,
                    _ownname_color: oitmb1.ownname_color,
                    _gender_color: oitmb1.gender_color,
                    _nidnum_color: oitmb1.nidnum_color,
                    _bregnum_color: oitmb1.bregnum_color,
                    _fathernam_color: oitmb1.fathernam_color,
                    _mothernam_color: oitmb1.mothernam_color,
                    _spousenam_color: oitmb1.spousenam_color,
                    _phone01_color: oitmb1.phone01_color,
                    _email01_color: oitmb1.email01_color,
                    _address01_color: oitmb1.address01_color,
                    _ownrarea_color: oitmb1.ownrarea_color,
                    _ownname_sthru: oitmb1.ownname_sthru,
                    _gender_sthru: oitmb1.gender_sthru,
                    _nidnum_sthru: oitmb1.nidnum_sthru,
                    _bregnum_sthru: oitmb1.bregnum_sthru,
                    _fathernam_sthru: oitmb1.fathernam_sthru,
                    _mothernam_sthru: oitmb1.mothernam_sthru,
                    _spousenam_sthru: oitmb1.spousenam_sthru,
                    _phone01_sthru: oitmb1.phone01_sthru,
                    _email01_sthru: oitmb1.email01_sthru,
                    _address01_sthru: oitmb1.address01_sthru,
                    _ownrarea_sthru: oitmb1.ownrarea_sthru
                    );
                        if ((item111.ownname + item111.gender + item111.nidnum + item111.bregnum + item111.fathernam + item111.mothernam
                             + item111.spousenam + item111.phone01 + item111.email01 + item111.address01 + item111.ownrarea).Length > 0)
                        {
                            this.KhatOwnerList1.Add(item111);
                        }
                    }
                    BackupsOfKahtFun1.ExchangeOwnerColor(ci1b, oitmb1);
                }
                else if (Curritem1b.Count == 0)
                {
                    CustomViewClasses.KhatOwnerListViewItem item1 = new CustomViewClasses.KhatOwnerListViewItem(
                          _rsnum: oitmb1.rsnum,
                          _unitcod: oitmb1.unitcod,
                          _khtnum: oitmb1.khtnum,
                          _ownrgrp: oitmb1.ownrgrp,
                          _ownrnum: oitmb1.ownrnum,
                          _ownver: oitmb1.ownver,
                          _ownname: oitmb1.ownname.Trim(),
                          _gender: oitmb1.gender.Trim(),
                          _nidnum: oitmb1.nidnum.Trim(),
                          _bregnum: oitmb1.bregnum.Trim(),
                          _fathernam: oitmb1.fathernam.Trim(),
                          _mothernam: oitmb1.mothernam.Trim(),
                          _spousenam: oitmb1.spousenam.Trim(),
                          _phone01: oitmb1.phone01.Trim(),
                          _email01: oitmb1.email01.Trim(),
                          _address01: oitmb1.address01.Trim(),
                          _ownrarea: oitmb1.ownrarea.Trim(),
                          _khtstatus: oitmb1.khtstatus,
                          _common_color: ocolor1b,
                          _common_sthru: "Collapsed",
                          _phone01_sthru: (oitmb1.phone01.Trim().Length > 0 ? "Visible" : "Collapsed"),
                          _email01_sthru: (oitmb1.email01.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _ownname_sthru: (oitmb1.ownname.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _ownrarea_sthru: (oitmb1.ownrarea.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _spousenam_sthru: (oitmb1.spousenam.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _fathernam_sthru: (oitmb1.fathernam.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _mothernam_sthru: (oitmb1.mothernam.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _address01_sthru: (oitmb1.address01.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _nidnum_sthru: (oitmb1.nidnum.Trim().Length > 0 ? "Visible" : "Collapsed"),
                           _bregnum_sthru: (oitmb1.bregnum.Trim().Length > 0 ? "Visible" : "Collapsed")
                          );
                    if ((item1.ownname + item1.gender + item1.nidnum + item1.bregnum + item1.fathernam + item1.mothernam
                        + item1.spousenam + item1.phone01 + item1.email01 + item1.address01 + item1.ownrarea).Length > 0)
                    {
                        this.KhatOwnerList1.Add(item1);
                    }
                }
                //this.KhatOwnerList1 = this.KhatOwnerList1.OrderByDescending(a => a.ownver).ThenBy(b => b.ownrgrp).ThenBy(c => c.ownrnum).ToList();
                this.KhatOwnerList1 = this.KhatOwnerList1.OrderBy(x => int.Parse(CustomFunctions.UnicodeNumBan2Eng(x.ownrgrp))).ThenBy(y => int.Parse(CustomFunctions.UnicodeNumBan2Eng(y.ownrnum))).ThenByDescending(z => z.ownver).ToList();
                var lstPlot1b = this.BackupsOfKahtInfo1.BkpPlotList.FindAll(x => x.pltver == BkpKhatStep1).OrderBy(y => y.slnum).ToList();
                foreach (var pitm in lstPlot1b)
                {
                    string pcolor = this.ForColor[pitm.pltver];
                    var Curritem2 = this.KhatPlotList1.FindAll(x => x.pltver == this.MaxEntryEditStep1 && x.slnum == pitm.slnum); // Added on 03-Feb-2020
                    if (Curritem2.Count > 0)
                    {
                        var ci2 = Curritem2[0];
                        ci2.pltnum_color = this.ForColor[ci2.pltver];
                        ci2.kriuse_color = this.ForColor[ci2.pltver];
                        ci2.nkriuse_color = this.ForColor[ci2.pltver];
                        ci2.lutype_color = this.ForColor[ci2.pltver];
                        ci2.luname_color = this.ForColor[ci2.pltver];
                        ci2.tpltarea_color = this.ForColor[ci2.pltver];
                        ci2.khtshare_color = this.ForColor[ci2.pltver];
                        ci2.kpltarea_color = this.ForColor[ci2.pltver];
                        ci2.kpltrmrk_color = this.ForColor[ci2.pltver];
                        ci2.skhtnum_color = this.ForColor[ci2.pltver];
                        ci2.spltnum_color = this.ForColor[ci2.pltver];
                        ci2.cpltnum_color = this.ForColor[ci2.pltver];

                        if (ci2.pltnum.Trim() != pitm.pltnum.Trim() || ci2.lucode.Trim() != pitm.lucode.Trim() || ci2.tpltarea.Trim() != pitm.tpltarea.Trim() ||
                            ci2.khtshare.Trim() != pitm.khtshare.Trim() || ci2.kpltarea.Trim() != pitm.kpltarea.Trim() || ci2.kpltrmrk.Trim() != pitm.kpltrmrk.Trim() ||
                            ci2.skhtnum.Trim() != pitm.skhtnum.Trim() || ci2.spltnum.Trim() != pitm.spltnum.Trim() || ci2.cpltnum.Trim() != pitm.cpltnum.Trim())
                        {
                            CustomViewClasses.KhatPlotListViewItem item2 = new CustomViewClasses.KhatPlotListViewItem(
                            _rsnum: pitm.rsnum,
                            _unitcod: pitm.unitcod,
                            _khtnum: pitm.khtnum,
                            _slnum: pitm.slnum,
                            _pltver: pitm.pltver,
                            _pltnum: pitm.pltnum.Trim(),
                            _kriuse: pitm.kriuse.Trim(),
                            _nkriuse: pitm.nkriuse.Trim(),
                            _lutype: pitm.lutype.Trim(),
                            _lucode: pitm.lucode.Trim(),
                            _luname: pitm.luname.Trim(),
                            _tpltarea: pitm.tpltarea.Trim(),
                            _khtshare: pitm.khtshare.Trim(),
                            _kpltarea: pitm.kpltarea.Trim(),
                            _kpltrmrk: pitm.kpltrmrk.Trim(),
                            _skhtnum: pitm.skhtnum.Trim(),
                            _spltnum: pitm.spltnum.Trim(),
                            _cpltnum: pitm.cpltnum.Trim(),
                            _common_color: pcolor,
                            _common_sthru: "Collapsed"
                            );
                            BackupsOfKahtFun1.SetPlotStricThtue(ci2, item2);

                            if ((item2.pltnum + item2.lucode + item2.tpltarea + item2.khtshare + item2.kpltarea + item2.kpltrmrk +
                                item2.skhtnum + item2.spltnum + item2.cpltnum).Length > 0)
                            {
                                this.KhatPlotList1.Add(item2);
                            }

                        }
                        BackupsOfKahtFun1.ExchangePlotColor(ci2, pitm);
                    }
                    else if (Curritem2.Count == 0)
                    {
                        CustomViewClasses.KhatPlotListViewItem item2 = new CustomViewClasses.KhatPlotListViewItem(
                            _rsnum: pitm.rsnum,
                            _unitcod: pitm.unitcod,
                            _khtnum: pitm.khtnum,
                            _slnum: pitm.slnum,
                            _pltver: pitm.pltver,
                            _pltnum: pitm.pltnum.Trim(),
                            _kriuse: pitm.kriuse.Trim(),
                            _nkriuse: pitm.nkriuse.Trim(),
                            _lutype: pitm.lutype.Trim(),
                            _lucode: pitm.lucode.Trim(),
                            _luname: pitm.luname.Trim(),
                            _tpltarea: pitm.tpltarea.Trim(),
                            _khtshare: pitm.khtshare.Trim(),
                            _kpltarea: pitm.kpltarea.Trim(),
                            _kpltrmrk: pitm.kpltrmrk.Trim(),
                            _skhtnum: pitm.skhtnum.Trim(),
                            _spltnum: pitm.spltnum.Trim(),
                            _cpltnum: pitm.cpltnum.Trim(),
                            _common_color: pcolor,
                            _common_sthru: "Collapsed",
                            _pltnum_sthru: (pitm.pltnum.Trim().Length > 0 ? "Visible" : "Collapsed"),
                            _nkriuse_sthru: (pitm.nkriuse.Trim().Length > 0 ? "Visible" : "Collapsed"),
                            _luname_sthru: (pitm.luname.Trim().Length > 0 ? "Visible" : "Collapsed"),
                            _tpltarea_sthru: (pitm.tpltarea.Trim().Length > 0 ? "Visible" : "Collapsed"),
                            _khtshare_sthru: (pitm.khtshare.Trim().Length > 0 ? "Visible" : "Collapsed"),
                            _kpltarea_sthru: (pitm.kpltarea.Trim().Length > 0 ? "Visible" : "Collapsed"),
                            _kpltrmrk_sthru: (pitm.kpltrmrk.Trim().Length > 0 ? "Visible" : "Collapsed")
                            );

                        if ((item2.pltnum + item2.lucode + item2.tpltarea + item2.khtshare + item2.kpltarea + item2.kpltrmrk +
                            item2.skhtnum + item2.spltnum + item2.cpltnum).Length > 0)
                        {
                            this.KhatPlotList1.Add(item2);
                        }
                    }
                }
            }
            #endregion

            #region Comparison Plot Information 
            var lstPlot1b1 = this.BackupsOfKahtInfo1.BkpPlotList.FindAll(x => x.pltver == BkpKhatStep1 - 1).OrderBy(y => y.slnum).ToList();
            foreach (var pitmb1 in lstPlot1b1)
            {

                string pcolor1b = this.ForColor[pitmb1.pltver];
                var Curritem2 = this.KhatPlotList1.FindAll(x => x.pltver == this.MaxEntryEditStep1 && x.slnum == pitmb1.slnum); // Added on 03-Feb-2020
                if (Curritem2.Count > 0)
                {
                    var ci2 = Curritem2[0];
                    ci2.pltnum_color = this.ForColor[ci2.pltver];
                    ci2.kriuse_color = this.ForColor[ci2.pltver];
                    ci2.nkriuse_color = this.ForColor[ci2.pltver];
                    ci2.lutype_color = this.ForColor[ci2.pltver];
                    ci2.luname_color = this.ForColor[ci2.pltver];
                    ci2.tpltarea_color = this.ForColor[ci2.pltver];
                    ci2.khtshare_color = this.ForColor[ci2.pltver];
                    ci2.kpltarea_color = this.ForColor[ci2.pltver];
                    ci2.kpltrmrk_color = this.ForColor[ci2.pltver];
                    ci2.skhtnum_color = this.ForColor[ci2.pltver];
                    ci2.spltnum_color = this.ForColor[ci2.pltver];
                    ci2.cpltnum_color = this.ForColor[ci2.pltver];

                    if (ci2.pltnum.Trim() != pitmb1.pltnum.Trim() || ci2.lucode.Trim() != pitmb1.lucode.Trim() || ci2.tpltarea.Trim() != pitmb1.tpltarea.Trim() ||
                        ci2.khtshare.Trim() != pitmb1.khtshare.Trim() || ci2.kpltarea.Trim() != pitmb1.kpltarea.Trim() || ci2.kpltrmrk.Trim() != pitmb1.kpltrmrk.Trim() ||
                        ci2.skhtnum.Trim() != pitmb1.skhtnum.Trim() || ci2.spltnum.Trim() != pitmb1.spltnum.Trim() || ci2.cpltnum.Trim() != pitmb1.cpltnum.Trim())
                    {

                        CustomViewClasses.KhatPlotListViewItem item222 = new CustomViewClasses.KhatPlotListViewItem(
                     _rsnum: pitmb1.rsnum,
                        _unitcod: pitmb1.unitcod,
                        _khtnum: pitmb1.khtnum,
                        _slnum: pitmb1.slnum,
                        _pltver: pitmb1.pltver,
                        _pltnum: pitmb1.pltnum.Trim(),
                        _kriuse: pitmb1.kriuse.Trim(),
                        _nkriuse: pitmb1.nkriuse.Trim(),
                        _lutype: pitmb1.lutype.Trim(),
                        _lucode: pitmb1.lucode.Trim(),
                        _luname: pitmb1.luname.Trim(),
                        _tpltarea: pitmb1.tpltarea.Trim(),
                        _khtshare: pitmb1.khtshare.Trim(),
                        _kpltarea: pitmb1.kpltarea.Trim(),
                        _kpltrmrk: pitmb1.kpltrmrk.Trim(),
                        _skhtnum: pitmb1.skhtnum.Trim(),
                        _spltnum: pitmb1.spltnum.Trim(),
                        _cpltnum: pitmb1.cpltnum.Trim(),
                        _pltnum_color: pitmb1.pltnum_color,
                        _kriuse_color: pitmb1.kriuse_color,
                        _nkriuse_color: pitmb1.nkriuse_color,
                        _lutype_color: pitmb1.lutype_color,
                        _luname_color: pitmb1.luname_color,
                        _tpltarea_color: pitmb1.tpltarea_color,
                        _khtshare_color: pitmb1.khtshare_color,
                        _kpltarea_color: pitmb1.kpltarea_color,
                        _kpltrmrk_color: pitmb1.kpltrmrk_color,
                        _skhtnum_color: pitmb1.skhtnum_color,
                        _spltnum_color: pitmb1.spltnum_color,
                        _cpltnum_color: pitmb1.cpltnum_color,
                        _pltnum_sthru: pitmb1.pltnum_sthru,
                        _kriuse_sthru: pitmb1.kriuse_sthru,
                        _nkriuse_sthru: pitmb1.nkriuse_sthru,
                        _lutype_sthru: pitmb1.lutype_sthru,
                        _luname_sthru: pitmb1.luname_sthru,
                        _tpltarea_sthru: pitmb1.tpltarea_sthru,
                        _khtshare_sthru: pitmb1.khtshare_sthru,
                        _kpltarea_sthru: pitmb1.kpltarea_sthru,
                        _kpltrmrk_sthru: pitmb1.kpltrmrk_sthru,
                        _skhtnum_sthru: pitmb1.skhtnum_sthru,
                        _spltnum_sthru: pitmb1.spltnum_sthru,
                        _cpltnum_sthru: pitmb1.cpltnum_sthru
                    );
                        if ((item222.pltnum + item222.lucode + item222.tpltarea + item222.khtshare + item222.kpltarea + item222.kpltrmrk.Trim() +
                                   item222.skhtnum + item222.spltnum + item222.cpltnum).Length > 0)
                            this.KhatPlotList1.Add(item222);
                    }
                    else if (Curritem2.Count == 0)
                    {
                        CustomViewClasses.KhatPlotListViewItem item2 = new CustomViewClasses.KhatPlotListViewItem(
                            _rsnum: pitmb1.rsnum,
                            _unitcod: pitmb1.unitcod,
                            _khtnum: pitmb1.khtnum,
                            _slnum: pitmb1.slnum,
                            _pltver: pitmb1.pltver,
                            _pltnum: pitmb1.pltnum.Trim(),
                            _kriuse: pitmb1.kriuse.Trim(),
                            _nkriuse: pitmb1.nkriuse.Trim(),
                            _lutype: pitmb1.lutype.Trim(),
                            _lucode: pitmb1.lucode.Trim(),
                            _luname: pitmb1.luname.Trim(),
                            _tpltarea: pitmb1.tpltarea.Trim(),
                            _khtshare: pitmb1.khtshare.Trim(),
                            _kpltarea: pitmb1.kpltarea.Trim(),
                            _kpltrmrk: pitmb1.kpltrmrk.Trim(),
                            _skhtnum: pitmb1.skhtnum.Trim(),
                            _spltnum: pitmb1.spltnum.Trim(),
                            _cpltnum: pitmb1.cpltnum.Trim(),
                            _common_color: pcolor1b,
                            _common_sthru: "Collapsed",
                            _pltnum_sthru: (pitmb1.pltnum.Trim().Length > 0 ? "Visible" : "Collapsed"),
                            _nkriuse_sthru: (pitmb1.nkriuse.Trim().Length > 0 ? "Visible" : "Collapsed"),
                            _luname_sthru: (pitmb1.luname.Trim().Length > 0 ? "Visible" : "Collapsed"),
                            _tpltarea_sthru: (pitmb1.tpltarea.Trim().Length > 0 ? "Visible" : "Collapsed"),
                            _khtshare_sthru: (pitmb1.khtshare.Trim().Length > 0 ? "Visible" : "Collapsed"),
                            _kpltarea_sthru: (pitmb1.kpltarea.Trim().Length > 0 ? "Visible" : "Collapsed"),
                            _kpltrmrk_sthru: (pitmb1.kpltrmrk.Trim().Length > 0 ? "Visible" : "Collapsed")
                            );

                        if ((item2.pltnum + item2.lucode + item2.tpltarea + item2.khtshare + item2.kpltarea + item2.kpltrmrk +
                            item2.skhtnum + item2.spltnum + item2.cpltnum).Length > 0)
                        {
                            this.KhatPlotList1.Add(item2);
                        }
                    }
                }
            }
            //this.KhatPlotList1 = this.KhatPlotList1.OrderBy(a => a.pltver).ThenBy(b => b.slnum).ToList();
            this.KhatPlotList1 = this.KhatPlotList1.OrderBy(x => int.Parse(CustomFunctions.UnicodeNumBan2Eng(x.slnum))).ThenByDescending(z => z.pltver).ToList();
            if (this.KhatPlotList1.Count > 0)
            {
                int plMaxvar1 = this.KhatPlotList1.Max(x => x.pltver);
                foreach (var item in this.KhatPlotList1)
                {
                    if (item.pltver < plMaxvar1)
                    {
                        var lstItm1 = this.KhatPlotList1.FindAll(x => x.pltnum == item.pltnum && x.pltver == plMaxvar1).ToList();
                        if (lstItm1.Count > 0)
                        {
                            var itm1 = lstItm1[0];
                            item.kriuse = (item.kriuse.Trim() == itm1.kriuse.Trim() ? "" : item.kriuse);
                            item.nkriuse = (item.nkriuse.Trim() == itm1.nkriuse.Trim() ? "" : item.nkriuse);
                            item.lutype = (item.lutype.Trim() == itm1.lutype.Trim() ? "" : item.lutype);
                            item.luname = (item.luname.Trim() == itm1.luname.Trim() ? "" : item.luname);
                            item.tpltarea = (item.tpltarea.Trim() == itm1.tpltarea.Trim() ? "" : item.tpltarea);
                            item.khtshare = (item.khtshare.Trim() == itm1.khtshare.Trim() ? "" : item.khtshare);
                            item.kpltarea = (item.kpltarea.Trim() == itm1.kpltarea.Trim() ? "" : item.kpltarea);
                            item.kpltrmrk = (item.kpltrmrk.Trim() == itm1.kpltrmrk.Trim() ? "" : item.kpltrmrk);
                            item.skhtnum = (item.skhtnum.Trim() == itm1.skhtnum.Trim() ? "" : item.skhtnum);
                            item.spltnum = (item.spltnum.Trim() == itm1.spltnum.Trim() ? "" : item.spltnum);
                            item.cpltnum = (item.cpltnum.Trim() == itm1.cpltnum.Trim() ? "" : item.cpltnum);
                        }

                        item.pltnum_sthru = (item.pltnum.Trim().Length > 0 ? "Visible" : "Collapsed");
                        item.kriuse_sthru = (item.kriuse.Trim().Length > 0 ? "Visible" : "Collapsed");
                        item.nkriuse_sthru = (item.nkriuse.Trim().Length > 0 ? "Visible" : "Collapsed");
                        item.lutype_sthru = (item.lutype.Trim().Length > 0 ? "Visible" : "Collapsed");
                        item.luname_sthru = (item.luname.Trim().Length > 0 ? "Visible" : "Collapsed");
                        item.tpltarea_sthru = (item.tpltarea.Trim().Length > 0 ? "Visible" : "Collapsed");
                        item.khtshare_sthru = (item.khtshare.Trim().Length > 0 ? "Visible" : "Collapsed");
                        item.kpltarea_sthru = (item.kpltarea.Trim().Length > 0 ? "Visible" : "Collapsed");
                        item.kpltrmrk_sthru = (item.kpltrmrk.Trim().Length > 0 ? "Visible" : "Collapsed");
                        item.skhtnum_sthru = (item.skhtnum.Trim().Length > 0 ? "Visible" : "Collapsed");
                        item.spltnum_sthru = (item.spltnum.Trim().Length > 0 ? "Visible" : "Collapsed");
                        item.cpltnum_sthru = (item.cpltnum.Trim().Length > 0 ? "Visible" : "Collapsed");
                    }
                }
            }

            if (this.KhatOwnerList1.Count > 0)
            {
                int owMaxvar1 = this.KhatOwnerList1.Max(x => x.ownver);
                foreach (var itemo in this.KhatOwnerList1)
                {
                    if (itemo.ownver < owMaxvar1)
                    {
                        var lstItm2 = this.KhatOwnerList1.FindAll(x => x.ownrnum == itemo.ownrnum && x.ownver == owMaxvar1).ToList();
                        if (lstItm2.Count > 0)
                        {
                            var itm2 = lstItm2[0];
                            itemo.ownname = (itemo.ownname.Trim() == itm2.ownname.Trim() ? "" : itemo.ownname);
                            itemo.gender = (itemo.gender.Trim() == itm2.gender.Trim() ? "" : itemo.gender);
                            itemo.nidnum = (itemo.nidnum.Trim() == itm2.nidnum.Trim() ? "" : itemo.nidnum);
                            itemo.bregnum = (itemo.bregnum.Trim() == itm2.bregnum.Trim() ? "" : itemo.bregnum);
                            itemo.fathernam = (itemo.fathernam.Trim() == itm2.fathernam.Trim() ? "" : itemo.fathernam);
                            itemo.mothernam = (itemo.mothernam.Trim() == itm2.mothernam.Trim() ? "" : itemo.mothernam);
                            itemo.spousenam = (itemo.spousenam.Trim() == itm2.spousenam.Trim() ? "" : itemo.spousenam);
                            itemo.phone01 = (itemo.phone01.Trim() == itm2.phone01.Trim() ? "" : itemo.phone01);
                            itemo.email01 = (itemo.email01.Trim() == itm2.email01.Trim() ? "" : itemo.email01);
                            itemo.address01 = (itemo.address01.Trim() == itm2.address01.Trim() ? "" : itemo.address01);
                            itemo.ownrarea = (itemo.ownrarea.Trim() == itm2.ownrarea.Trim() ? "" : itemo.ownrarea);
                        }
                        itemo.ownname_sthru = (itemo.ownname.Trim().Length > 0 ? "Visible" : "Collapsed");
                        itemo.gender_sthru = (itemo.gender.Trim().Length > 0 ? "Visible" : "Collapsed");
                        itemo.nidnum_sthru = (itemo.nidnum.Trim().Length > 0 ? "Visible" : "Collapsed");
                        itemo.bregnum_sthru = (itemo.bregnum.Trim().Length > 0 ? "Visible" : "Collapsed");
                        itemo.fathernam_sthru = (itemo.fathernam.Trim().Length > 0 ? "Visible" : "Collapsed");
                        itemo.mothernam_sthru = (itemo.mothernam.Trim().Length > 0 ? "Visible" : "Collapsed");
                        itemo.spousenam_sthru = (itemo.spousenam.Trim().Length > 0 ? "Visible" : "Collapsed");
                        itemo.phone01_sthru = (itemo.phone01.Trim().Length > 0 ? "Visible" : "Collapsed");
                        itemo.email01_sthru = (itemo.email01.Trim().Length > 0 ? "Visible" : "Collapsed");
                        itemo.address01_sthru = (itemo.address01.Trim().Length > 0 ? "Visible" : "Collapsed");
                        itemo.ownrarea_sthru = (itemo.ownrarea.Trim().Length > 0 ? "Visible" : "Collapsed");
                    }
                }
            }

            #endregion
            this.dgvOwner.ItemsSource = this.KhatOwnerList1;
            this.dgvPlot.ItemsSource = this.KhatPlotList1;
            return await Task.FromResult(true);
        }

        private async void TxtPlotNum_LostFocus(object sender, RoutedEventArgs e)
        {
            this.TxtBanglaOn_LostFocus(sender, e);
            await this.FindPlotArea(this.txtPlotNum.Text);
        }
        private async Task<bool> FindPlotArea(string PlotNum1)
        {
            PlotNum1 = CustomFunctions.UnicodeNumBan2Eng(PlotNum1);
            var lst1 = this.PlotDataList.FindAll(x => x.pltnum == PlotNum1).ToList();
            if (lst1.Count == 0)
                return await Task.FromResult(false);

            this.txtTPlotArea.Text = lst1[0].pltarea;
            this.txtTPlotArea.IsEnabled = false;

            var lst2 = WpfProcessClass.LandUseCategoryList.FindAll(x => x.lucode == lst1[0].lucode).ToList();

            if (lst2.Count == 0)
                return await Task.FromResult(false);

            this.txtLandUse.Text = lst2[0].ludesc.Trim();
            this.txtLandUse.Tag = lst2[0].lucode;
            this.lblLUType1.Content = lst2[0].mluname;
            this.lblLUType2.Content = lst2[0].lutype;// .mluname;
            this.txtLandUse.IsEnabled = false;
            return await Task.FromResult(true);
        }

        //private async Task<int> GetReportPageCount(string rsnum, string unitcod, string khatnum)
        //{
        //    // Replace this logic with your actual report page count calculation
        //    int pageCount = await ReportService.CalculatePageCount(rsnum, unitcod, khatnum);
        //    return pageCount;
        //}


        public void SetPageNumber(LocalReport report, int currentPageInReport, int totalPages)
        {

            ReportParameter pageNumberParam = new ReportParameter("PageNumber",
                $"Page {currentPageInReport} of {totalPages}");
            report.SetParameters(pageNumberParam);
        }

        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                string rptName1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Tag.ToString();
                string rptUid1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Uid.ToString();
                string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();

                if (rptName1 == "KHATLIST")
                {
                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর খতিয়ানের সূচী দৃশ্য/মুদ্রণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry

                    await this.ViewPrintKhatianList01(rsnum1, unitcod1, rptUid1, pout1);
                    return;
                }
                else if (rptName1 == "LINK_KHATIAN")
                {
                    this.cmbOutputOption.SelectedIndex = 1;
                    await this.GetLinkKhatian();
                    return;

                }
                else if (rptName1 == "ENTPLOTLIST01" || rptName1 == "ENTPLOTLIST01A" || rptName1 == "ENTPLOTLIST01B" || rptName1 == "ENTPLOTLIST01C")
                {
                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর এন্ট্রিকৃত দাগের সূচী দৃশ্য/মুদ্রণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry

                    await this.ViewPrintEntPlotList01(rsnum1, unitcod1, rptName1);
                    return;
                }
                else if (rptName1 == "KHATVERIFY01")
                {
                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর যাচাই প্রতিবেদন-১ দৃশ্য/মুদ্রণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry

                    await this.ViewPrintKhatianVerifyReport01(rsnum1, unitcod1, "WITHOUTVERIFY");
                    return;
                }
                else if (rptName1 == "KHATVERIFY02")
                {
                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর যাচাই প্রতিবেদন-২ দৃশ্য/মুদ্রণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry

                    await this.ViewPrintKhatianVerifyReport01(rsnum1, unitcod1, "WITHVERIFY");
                    return;
                }
                else if (this.stkpKhatList.Visibility == Visibility.Visible && (rptName1 == "KHATIAN" || rptName1 == "DRAFTKHATIAN"))
                {
                    if (this.dgvKhatList.SelectedItem == null)
                        return;

                    khatnum1 = ((CustomReportClasses.RptKhatianList1)this.dgvKhatList.SelectedItem).khtnum.Trim();

                    await this.ViewPrintKhatian01(rsnum1, unitcod1, khatnum1, rptName1);
                    return;
                }
                if (rptName1 == "MARKED_KHATIAN" && this.KhatianTransList1.Count > 0)
                {
                    if (this.dgvKhatList.ItemsSource == null)
                        return;

                    this.cmbOutputOption.SelectedIndex = 1;
                    List<CustomReportClasses.RptKhatianList1> lst1 = this.KhatianTransList1.FindAll(x => x.mark1 == 1);//.ToList();
                    foreach (CustomReportClasses.RptKhatianList1 item1 in lst1)
                    {
                        string rsnum1a = item1.rsnum.Trim();
                        string unitcod1a = item1.unitcod.Trim();
                        string khatnum1a = item1.khtnum.Trim();
                        await this.ViewPrintKhatian01(rsnum1a, unitcod1a, khatnum1a, "KHATIAN");
                        item1.mark1 = 0;
                    }
                    this.dgvKhatList.Items.Refresh();

                    //this.BtnPrintMarked_Click(null, null);
                    return;
                }
                else if (unitcod1.Length == 0 || khatnum1.Length == 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                            MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }

                await this.ViewPrintKhatian01(rsnum1, unitcod1, khatnum1, rptName1);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-8.d: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }
        private async Task<bool> GetLinkKhatian()
        {
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
            string rptName1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Tag.ToString();
            string rptUid1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Uid.ToString();

            if (this.dgvKhatList.SelectedItem == null)
                return await Task.FromResult(false);

            khatnum1 = ((CustomReportClasses.RptKhatianList1)this.dgvKhatList.SelectedItem).khtnum.Trim();
            List<CustomReportClasses.RptKhatianList1> lst1 = this.KhatianTransList1.FindAll(x => x.pkhtnum == khatnum1);

            int StartPageNo = 0;
            int TotalPageCount = 0;
            List<LocalReport> ReportList1 = new List<LocalReport>();
            List<int> StartPageList = new List<int>();

            lst1 = lst1.OrderBy(x => x.shetnum).ThenBy(y => y.khtnum).ToList();

            RdlcDirectPrint DirectPrint1 = new RdlcDirectPrint();

            foreach (CustomReportClasses.RptKhatianList1 item1 in lst1)
            {
                try
                {
                    string rsnum1a = item1.rsnum.Trim();
                    string unitcod1a = item1.unitcod.Trim();
                    string khatnum1a = item1.khtnum.Trim();
                    string slnum1a = CustomFunctions.UnicodeNumBan2Eng(item1.slnum.Trim().Replace(".", ""));

                    var Rpt1 = await ViewPrintKhatian05(
                        rsnum1: rsnum1a,
                        unitcod1: unitcod1a,
                        khatnum1: khatnum1a,
                        rptName1: "KHATIAN",
                        startpage: StartPageNo,
                        totalpage: TotalPageCount
                    );

                    // Corrected Render method call
                    Warning[] warnings;
                    string[] streamIds;
                    string mimeType, encoding, fileNameExtension;
                    byte[] renderedBytes = Rpt1.Render(
                        "PDF",
                        null,
                        out mimeType,
                        out encoding,
                        out fileNameExtension,
                        out streamIds,
                        out warnings
                    );

                    int currentReportPageCount = GetPageCount(renderedBytes);

                    StartPageList.Add(StartPageNo);
                    TotalPageCount += currentReportPageCount;
                    StartPageNo = TotalPageCount;

                    ReportList1.Add(Rpt1);
                    await Task.Delay(500);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing report for item {item1.rsnum}: {ex.Message}");
                }
            }

            int ix = 0;
            string defaultPrinter = new PrinterSettings().PrinterName;
            foreach (LocalReport Rpt1a in ReportList1)
            {
                try
                {
                    int currentStartPage = StartPageList[ix];
                    Rpt1a.SetParameters(new ReportParameter("StartPageNo1", currentStartPage.ToString()));
                    Rpt1a.SetParameters(new ReportParameter("TotalPageNo1", TotalPageCount.ToString()));
                    await DirectPrint1.PrintReport(Rpt1a, PrinterName: defaultPrinter);

                    ix++;
                }
                catch (Exception ex)
                {
                   
                    Xceed.Wpf.Toolkit.MessageBox.Show($"প্রিন্ট করতে সমস্যা হয়েছে: {ex.Message}");
                }
            }

            DirectPrint1.Dispose();
            Xceed.Wpf.Toolkit.MessageBox.Show("রিপোর্ট মুদ্রিত হয়েছে");
            return await Task.FromResult(true);
        }

        // Estimate page count method
        //private int GetPageCount(byte[] pdfBytes)
        //{


        //    try
        //    {
        //        using (MemoryStream ms = new MemoryStream(pdfBytes))
        //        {
        //            using (PdfReader reader = new PdfReader(ms))
        //            {
        //                return reader.NumberOfPages;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Page count error: {ex.Message}");
        //        return 1; // Default to 1 page if count fails
        //    }

        //}

        public static int GetPageCount(byte[] pdfBytes)
        {
            using (MemoryStream ms = new MemoryStream(pdfBytes))
            using (PdfReader reader = new PdfReader(ms))
            using (PdfDocument pdfDoc = new PdfDocument(reader))
            {
                return pdfDoc.GetNumberOfPages();
            }
        }

    

        private string ConvertToBanglaDigitsCustom(string input)
        {
            string[] englishDigits = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };
            string[] banglaDigits = { "০", "১", "২", "৩", "৪", "৫", "৬", "৭", "৮", "৯" };

            for (int i = 0; i < englishDigits.Length; i++)
            {
                input = input.Replace(englishDigits[i], banglaDigits[i]);
            }

            return input;
        }

        private async Task<bool> ViewPrintEntPlotList01(string rsnum1, string unitcod1, string rptName1)
        {
            string shetnum1 = "";
            if (this.autoSheetSearch.SelectedValue != null)
                shetnum1 = this.autoSheetSearch.SelectedValue.ToString();

            if (unitcod1.Length == 0)
                return await Task.FromResult(false);

            var pap1 = this.uimLinf1.SetParamShowEntPlotList(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _shetnum1: shetnum1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            var EntPlotList1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptEntPlotList1>(JsonDs1a, "Table");
            if (rptName1 == "ENTPLOTLIST01C")
                EntPlotList1 = await this.PrepareSabekHalPlotList(EntPlotList1);

            if (rptName1 == "ENTPLOTLIST01B")
            {
                EntPlotList1 = EntPlotList1.FindAll(x => x.khtnum.Trim() == "1" || x.pkhtnum.Trim() == "1" || x.khtnum.Trim() == "1/1").ToList();
                foreach (var item in EntPlotList1)
                {
                    if (item.pkhtnum.Trim().Length > 0 && item.pkhtnum.Trim() != item.khtnum.Trim())
                        item.khtnum = item.pkhtnum.Trim() + " (" + item.khtnum.Trim() + ")";
                }
            }
            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo();
            list3[0].RptParVal1 = "জরিপের নাম : " + this.cmbRSNum.Text.Trim().Trim() + ", বিভাগ : " + this.lblDiviName.Content.ToString().Trim()
                                 + ", জেলা : " + this.autoDistSearch.Text.Trim() + ", উপজেলা/থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

            list3[0].RptParVal2 = this.txtbTotalLand.Text.Trim();
            // (rptName1 == "ENTPLOTLIST01" || rptName1 == "ENTPLOTLIST01A" || rptName1 == "ENTPLOTLIST01B")
            //string rptFileName1 = "LandInfo.RptEntPlotList01" + (rptName1 == "ENTPLOTLIST01A" ? "a" : (rptName1 == "ENTPLOTLIST01B" ? "b" : ""));

            string rptFileName1 = "LandInfo.RptEntPlotList01" + (rptName1 == "ENTPLOTLIST01A" ? "a" :
                        (rptName1 == "ENTPLOTLIST01B" ? "b" : (rptName1 == "ENTPLOTLIST01C" ? "c" : "")));

            //LocalReport rpt1 = LandInfoReportSetup.GetLocalReport("LandInfo.RptEntPlotList01", EntPlotList1, null, list3);

            LocalReport rpt1 = await LandInfoReportSetup.GetLocalReport(rptFileName1, EntPlotList1, null, list3);
            string WindowTitle1 = list3[0].RptParVal1;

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

        private async Task<List<CustomReportClasses.RptEntPlotList1>> PrepareSabekHalPlotList(List<CustomReportClasses.RptEntPlotList1> lst1)
        {
            var lst2 = new List<CustomReportClasses.RptEntPlotList1>();
            foreach (var item in lst1)
            {
                string spltnum1 = item.spltnum.Trim().Replace(" ", ",").Replace(".", ",");
                spltnum1 = CustomFunctions.UnicodeNumBan2Eng(spltnum1.Trim());
                int pl1 = 0;
                bool pl2 = false;
                if (!spltnum1.Contains(",") || spltnum1.Length == 0)
                {
                    pl1 = 0;
                    pl2 = int.TryParse("0" + spltnum1, out pl1);
                    item.slnum = pl1.ToString("000000");
                    lst2.Add(item);
                }
                else
                {
                    string[] splts1 = spltnum1.Split(',');
                    foreach (var splt1 in splts1)
                    {
                        if (splt1.Trim().Length > 0)
                        {
                            item.spltnum = splt1.Trim();
                            pl1 = 0;
                            pl2 = int.TryParse("0" + splt1, out pl1);
                            item.slnum = pl1.ToString("000000");
                            lst2.Add(item);
                        }
                    }
                }
            }
            lst2 = lst2.OrderBy(x => x.slnum).ToList();
            int sl1 = 1;
            string ospltnum = "XXXXXXXXXX";
            List<spltgrp> lstSplt1 = new List<spltgrp>();
            foreach (var item in lst2)
            {
                var lst1a = lstSplt1.FindAll(x => x.spltnum == item.spltnum).ToList();
                if (lst1a.Count == 0)
                    lstSplt1.Add(new spltgrp() { spltnum = item.spltnum, cnt1 = 1 });
                else
                    lst1a[0].cnt1 = lst1a[0].cnt1 + 1;

                item.slnum = sl1.ToString("00") + ".";
                sl1++;
                ospltnum = item.spltnum;
            }

            var lstc2 = lstSplt1.FindAll(x => x.cnt1 == 1).ToList();
            foreach (var item in lstc2)
            {
                var lstc3 = lst2.FindAll(x => x.spltnum == item.spltnum).ToList();
                if (lstc3.Count > 0)
                    lstc3[0].lucode = "XXXXXX";
            }

            return await Task.FromResult(lst2);
        }
        private class spltgrp
        {
            public string spltnum { get; set; }
            public int cnt1 { get; set; }
        }

        private class khatinf1
        {
            public string shetnum { get; set; }
            public string khtnum { get; set; }
            public Int64 nkhtnum { get; set; }
        }

        private async Task<bool> ViewPrintKhatianVerifyReport01(string rsnum1, string unitcod1, string verify1 = "WITHOUTVERIFY")
        {
            var pap1 = this.uimLinf1.SetParamShowKhatianVerify(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _verify1: verify1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            List<CustomReportClasses.RptKhtVarify01a> list1a = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtVarify01a>(JsonDs1a, "Table");
            List<CustomReportClasses.RptKhtVarify01b> list1b = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtVarify01b>(JsonDs1a, "Table1");

            DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);

            // Start of Missing Khatian and Plot List added with verification -- Hafiz -- 29-Aug-2019 at 10:43 PM
            // Still under construction ----------
            string MissingKhat1 = "";
            string Shtnum1 = "XXXXXXX";
            string MissingPlot1 = "";

            #region Old Version as of 31-Mar-2021

            //foreach (DataRow drk in ds1.Tables[2].Rows)
            //{
            //    if (drk["shetnum"].ToString() != Shtnum1)
            //    {
            //        Shtnum1 = drk["shetnum"].ToString();
            //        MissingKhat1 += (MissingKhat1.Length > 0 ? "\n" : "") + "শীট নং " + Shtnum1 + ":\n";
            //    }
            //    MissingKhat1 += drk["khtnum"].ToString() + ", ";
            //}

            //foreach (DataRow drp in ds1.Tables[3].Rows)
            //{
            //    MissingPlot1 += drp["pltnum"].ToString() + ", ";
            //}
            #endregion Old Version as of 31-Mar-2021

            //Missing Plot: 19-36, 38, 35, 48-54, 56, 582-625, 725 -- Example Tobe Developed --- 05-Apr-2021 -- Hafiz
            // ---- New Addition on 05-Apr-2021 --- Hafiz

            var sheetList1 = new List<string>();
            var khatList1 = new List<khatinf1>();
            var khatList1f = new List<khatinf1>();

            foreach (DataRow drk in ds1.Tables[2].Rows)
            {
                if (drk["shetnum"].ToString() != Shtnum1)
                {
                    Shtnum1 = drk["shetnum"].ToString();
                    MissingKhat1 += (MissingKhat1.Length > 0 ? "\n" : "") + "শীট নং " + Shtnum1 + ":\n";
                    sheetList1.Add(Shtnum1);
                }
                MissingKhat1 += drk["khtnum"].ToString() + ", ";
                Int64 thisVal1k1 = 0;
                bool isVal1k1 = Int64.TryParse(drk["khtnum"].ToString(), out thisVal1k1);

                khatList1.Add(new khatinf1() { shetnum = Shtnum1, khtnum = drk["khtnum"].ToString(), nkhtnum = thisVal1k1 });
            }

            khatList1 = khatList1.OrderBy(k => k.shetnum).ThenBy(k => k.nkhtnum).ToList();

            foreach (var shtno1 in sheetList1)
            {
                var khatList1a = khatList1.FindAll(x => x.shetnum == shtno1).OrderBy(y => y.nkhtnum).ToList();
                Int64 lastVal1k = 0;
                var khtList1k = new List<khatinf1>();
                Int64 count1k = 1;
                foreach (var kht1a in khatList1a)
                {
                    Int64 thisVal1k = 0;
                    bool isVal1k = Int64.TryParse(kht1a.khtnum, out thisVal1k);

                    if ((thisVal1k - lastVal1k) > 1)
                    {
                        if (khtList1k.Count > 0)
                        {
                            if (khtList1k[khtList1k.Count - 1].khtnum.Replace("-", "") != lastVal1k.ToString())
                                khtList1k.Add(new khatinf1() { shetnum = shtno1, khtnum = "-" + lastVal1k.ToString(), nkhtnum = lastVal1k });
                        }
                        khtList1k.Add(new khatinf1() { shetnum = shtno1, khtnum = thisVal1k.ToString(), nkhtnum = thisVal1k });
                    }
                    if ((thisVal1k - lastVal1k) == 1 && khatList1a.Count == count1k)
                    {
                        khtList1k.Add(new khatinf1() { shetnum = shtno1, khtnum = "-" + thisVal1k.ToString(), nkhtnum = thisVal1k });
                    }

                    if (!kht1a.khtnum.Contains("/"))
                        lastVal1k = thisVal1k;
                    count1k++;
                }
                foreach (var kht2 in khtList1k)
                    khatList1f.Add(new khatinf1() { shetnum = kht2.shetnum, khtnum = kht2.khtnum, nkhtnum = kht2.nkhtnum });
            }

            Int64 lastVal1 = 0;
            var pltList1 = new List<string>();
            Int64 count1 = 1;
            foreach (DataRow drp in ds1.Tables[3].Rows)
            {
                MissingPlot1 += drp["pltnum"].ToString() + ", ";

                Int64 thisVal1 = 0;
                bool isVal1 = Int64.TryParse(drp["pltnum"].ToString(), out thisVal1);

                if ((thisVal1 - lastVal1) > 1)
                {
                    if (pltList1.Count > 0)
                    {
                        if (pltList1[pltList1.Count - 1].Replace("-", "") != lastVal1.ToString())
                            pltList1.Add("-" + lastVal1.ToString());
                    }
                    pltList1.Add(thisVal1.ToString());
                }
                if ((thisVal1 - lastVal1) == 1 && ds1.Tables[3].Rows.Count == count1)
                {
                    pltList1.Add("-" + thisVal1.ToString());
                }

                if (!drp["pltnum"].ToString().Contains("/"))
                    lastVal1 = thisVal1;
                count1++;
            }

            if (this.chkSpecialEdit.IsChecked == true)
            {
                string Shtnum1k = "XXXXXXX";
                MissingKhat1 = "";
                //khatList1f = khatList1f.OrderBy(x => x.shetnum).ThenBy(y => y.khtnum).ToList();
                foreach (var kht3 in khatList1f)
                {
                    if (kht3.shetnum != Shtnum1k)
                    {
                        Shtnum1k = kht3.shetnum;
                        MissingKhat1 += (MissingKhat1.Length > 0 ? "\n" : "") + "শীট নং " + Shtnum1k + ":\n";
                    }
                    MissingKhat1 = (kht3.khtnum.Contains("-") ? MissingKhat1.Substring(0, MissingKhat1.Length - 2) : MissingKhat1) + kht3.khtnum + ", ";
                }

                var khtlst1a = this.KhatianTransList1.FindAll(x => x.khtstatus == "বুঝারত স্তর" || x.khtstatus == "তসদিক স্তর" || x.khtstatus == "খসড়া প্রকাশনা স্তর");
                if (khtlst1a.Count > 0)  //--N'বুঝারত স্তর', N'তসদিক স্তর', N'খসড়া প্রকাশনা স্তর' will not shown as ছুট খতিয়ান-- 03-Apr-2021   --Hafiz 
                    MissingKhat1 = "";

                //DataTable tbl1 = CustomFunctions.ListToDataTable<string>(pltList1);
                MissingPlot1 = "";
                foreach (var item in pltList1)
                    MissingPlot1 = (item.Contains("-") ? MissingPlot1.Substring(0, MissingPlot1.Length - 2) : MissingPlot1) + item + ", ";
            }
            // ---- End of New Addition on 05-Apr-2021 --- Hafiz

            MissingKhat1 = MissingKhat1.Trim();
            MissingPlot1 = MissingPlot1.Trim();
            MissingKhat1 = (MissingKhat1.Length > 0 ? MissingKhat1.Substring(0, MissingKhat1.Length - 1) : MissingKhat1);
            MissingKhat1 = CustomFunctions.UnicodeNumEng2Ban(MissingKhat1);

            MissingPlot1 = (MissingPlot1.Length > 0 ? MissingPlot1.Substring(0, MissingPlot1.Length - 1) : MissingPlot1);
            MissingPlot1 = CustomFunctions.UnicodeNumEng2Ban(MissingPlot1);
            // End of Missing Khatian and Plot List added with verification -- Hafiz -- 29-Aug-2019 at 10:43 PM

            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo();
            list3[0].RptParVal1 = "জরিপের নাম : " + this.cmbRSNum.Text.Trim().Trim() + ", বিভাগ : " + this.lblDiviName.Content.ToString().Trim()
                                 + ", জেলা : " + this.autoDistSearch.Text.Trim() + ", উপজেলা/থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

            list3[0].RptParVal2 = this.txtbTotalLand.Text.Trim();

            list3[0].RptParVal3 = MissingKhat1;// "১৩২, ৬১৫, ৮৭৩, ৪৯৮, ২১৬, ১২৩, ১৩২, ৬১৫, ৮৭৩, ৪৯৮, ২১৬, ৩৪৯৮, ২৩৪, ৬৭৮, ৮৭৩, ৪৯৮, ২১৬, ৩৪৯৮, ২৩৪, ৬৭৮, ১২৩, ১৩২, ৬১৫, ৮৭৩, ৪৯৮, ২১৬, ৩৪৯৮, ২৩৪, ৬৭৮, ১২৩";
            list3[0].RptParVal4 = MissingPlot1;// "১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩, ১১, ২২, ৩৩";
            LocalReport rpt1 = await LandInfoReportSetup.GetLocalReport("LandInfo.RptKhatVerify01", list1a, list1b, list3);
            string WindowTitle1 = list3[0].RptParVal1;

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

        private async Task<bool> ViewPrintKhatianList01(string rsnum1 = "XXXXXX", string unitcod1 = "XXXXXXXXX", string orderby1 = "khtnum",string pout1="XXXXX")
        {
            try
            {
                //this.KhatianTransList1
                List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo();
                list3[0].RptCompName = "মৌজা ভিত্তিক খতিয়ানের তালিকা";
                list3[0].RptParVal1 = "জরিপের নাম : " + this.cmbRSNum.Text.Trim().Trim() + ", বিভাগ : " + this.lblDiviName.Content.ToString().Trim()
                                     + ", জেলা : " + this.autoDistSearch.Text.Trim() + ", উপজেলা/থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

                list3[0].RptParVal2 = this.txtbTotalLand.Text.Trim();
                var lista = this.KhatianTransList1.CopyList();
                if (orderby1 == "EKHTNUM")
                {
                    foreach (var item in lista)
                    {
                        int number1 = 0;
                        bool success = Int32.TryParse(item.ekhtnum, out number1);
                        item.mark1 = number1;
                    }
                    lista = lista.OrderBy(x => x.mark1).ToList();
                    int slnum1 = 1;
                    foreach (var item in lista)
                    {
                        item.slnum = CustomFunctions.UnicodeNumEng2Ban(slnum1.ToString()) + ".";
                        slnum1++;
                    }
                    list3[0].RptCompName = list3[0].RptCompName + " (প্রাথমিক নং অনুযায়ী)";
                }
                LocalReport rpt1 = await LandInfoReportSetup.GetLocalReport("LandInfo.RptKhatList01", lista, null, list3);
                string WindowTitle1 = list3[0].RptParVal1;

                //string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();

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
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-8.e: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
        }
        public async Task<bool> ViewPrintKhatian01(string rsnum1 = "XXXXXX", string unitcod1 = "XXXXXXXXX", string khatnum1 = "", string rptName1 = "")
        {
            try
            {
                /*
                    <ComboBoxItem Content="পূর্ণাঙ্গ খতিয়ান" Tag="KHATIAN" />
                    <ComboBoxItem Content="খসড়া খতিয়ান" Tag="DRAFTKHATIAN" />
                    <ComboBoxItem Content="খতিয়ানের সূচী" Tag="KHATLIST" />
               */
                if (rptName1.Length == 0)
                    rptName1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Tag.ToString();

                string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);
                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + (rptName1 == "DRAFTKHATIAN" ? "খসড়া" : "পূর্ণাঙ্গ") + " খতিয়ান নম্বর - " + khatnum1b + " দৃশ্য/মুদ্রণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry
                string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
                if (pout1.Contains("PDF"))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("সার্ভিসটি বর্তমান বন্ধ আছে, ধন্যবাদ", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                    return await Task.FromResult(false);
                }
                LocalReport rpt1 = null;
                string WindowTitle1 = "";
                CustomClasses.DlrsApiAccParms pap1 = null;
                string JsonDs1a = "";
                DataSet ds1 = null;
                switch (rptName1)
                {
                    case "KHATIAN":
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

                        string QrCodeStr1 = list2[0].rsname + ", " + list3[0].RptParVal1 + ", জে. এল: " + list2[0].jlnum.Trim() + ", " + list2[0].mouzades.Trim() + " মৌজা, "
                                          + list2[0].thanades.Trim() + ", " + list2[0].distdes.Trim()
                                          + ", মোট জমি: " + list2[0].tkpltarea1.Trim() + (list2[0].tkpltarea1.Trim().Length > 0 ? " একর " : "")
                                          + list2[0].tkpltarea2.Trim() + " অযুতাংশ";


                        //if (ds1.Tables[2].Rows.Count == 0 && ds1.Tables[4].Rows.Count > 0)
                        //{
                        //    list3[0].RptParVal3 = ds1.Tables[4].Rows[0]["usrname"].ToString().Trim();
                        //    list3[0].RptParVal3 = list3[0].RptParVal3 + (list3[0].RptParVal3.Length < 40 ? "\n" : ", ") +
                        //            "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[4].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                        //}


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
                            list3[0].RptParVal7 = ds1.Tables[4].Rows[0]["sealdesc"].ToString().Trim();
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
                       // string rptname1 = "LandInfo.RptKhatian01" + (list3[0].RptParVal2 == "চূড়ান্ত প্রকাশনা সম্পাদিত" ? "fq" : "dw");
                        string rptname1 = "LandInfo.RptKhatian01fq - Copy";
                        rpt1 = await LandInfoReportSetup.GetLocalReport(rptname1, list1, list2, list3);
                        WindowTitle1 = list3[0].RptParVal1;
                        break;

                    case "DRAFTKHATIAN":
                        pap1 = this.uimLinf1.SetParamPrintKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _khatnum1: khatnum1, _printtype1: "DRAFT");
                        JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                        if (JsonDs1a == null)
                            return await Task.FromResult(false);

                        ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
                        List<CustomReportClasses.RptKhatDraftOwner1> dlist1 = ds1.Tables[0].DataTableToList<CustomReportClasses.RptKhatDraftOwner1>().ToList();
                        List<CustomReportClasses.RptKhatDraftPlot1> dlist2 = ds1.Tables[1].DataTableToList<CustomReportClasses.RptKhatDraftPlot1>().ToList();
                        List<CustomReportClasses.RptKhatDraftMain1b> dlist3 = ds1.Tables[2].DataTableToList<CustomReportClasses.RptKhatDraftMain1b>().ToList();
                        List<object> dListAll = new List<object> { dlist1, dlist2, dlist3 };
                        List<CustomReportClasses.ReportGeneralInfo> list3a = await WpfProcessClass.GetRptGenInfo();
                        string ltBrac1a = (dlist3[0].pkhtnum.Trim().Length > 0 ? " (" : "");
                        string rtBrac1a = (dlist3[0].pkhtnum.Trim().Length > 0 ? ")" : "");
                        list3a[0].RptParVal1 = "খতিয়ান নং - " + dlist3[0].pkhtnum.Trim() + ltBrac1a + CustomFunctions.UnicodeNumEng2Ban(khatnum1) + rtBrac1a;

                        //list3a[0].RptParVal1 = "খতিয়ান নং - " + CustomFunctions.UnicodeNumEng2Ban(khatnum1);
                        if (dlist3[0].khtstatus.Contains("বুঝারত স্তর") || dlist3[0].khtstatus.Contains("তসদিক স্তর"))
                            list3a[0].RptParVal2 = dlist3[0].khtstatus + " -এর " + (dlist3[0].khtstatus.Contains("বুঝারত স্তর") ? "এন্ট্রি" : "যাচাই") + " চলমান";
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
                    await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode, ShowExportButton1: false);
                }
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-8.g: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
        }

        private async Task<LocalReport> ViewPrintKhatian05(string rsnum1 = "XXXXXX", string unitcod1 = "XXXXXXXXX", string khatnum1 = "", string rptName1 = "",
       int startpage = 1, int totalpage = 1)
        {
            try
            {

                if (rptName1.Length == 0)
                    rptName1 = ((ComboBoxItem)this.cmbRptName.SelectedItem).Tag.ToString();

                string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);
                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + (rptName1 == "DRAFTKHATIAN" ? "খসড়া" : "পূর্ণাঙ্গ") + " খতিয়ান নম্বর - " + khatnum1b + " দৃশ্য/মুদ্রণ করা হয়েছে", logtype1: "ZONELOG");  // Message Log Entry

                LocalReport rpt1 = null;
                string WindowTitle1 = "";
                CustomClasses.DlrsApiAccParms pap1 = null;
                string JsonDs1a = "";
                DataSet ds1 = null;
                switch (rptName1)
                {
                    case "KHATIAN":
                        pap1 = this.uimLinf1.SetParamPrintKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _khatnum1: khatnum1, _printtype1: "STANDARD");
                        JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                        if (JsonDs1a == null)
                            return null;

                        ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
                        List<CustomReportClasses.RptKhatian1a> list1 = ds1.Tables[0].DataTableToList<CustomReportClasses.RptKhatian1a>().ToList();
                        List<CustomReportClasses.RptKhatian1b> list2 = ds1.Tables[1].DataTableToList<CustomReportClasses.RptKhatian1b>().ToList();
                        list1 = await WpfProcessClass.ResetKhatRemark(list1);
                        if (list1 == null)
                            return null;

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

                            list3[0].RptFooter1 = list3[0].RptFooter1 + ", lkh: " + khatnum1;

                            QrCodeStr1 = list2[0].rsname + ", " + list3[0].RptParVal1 + ", জে. এল: " + list2[0].jlnum.Trim() + ", " + list2[0].mouzades.Trim() + " মৌজা, "
                                       + list2[0].thanades.Trim() + ", " + list2[0].distdes.Trim()
                                       + ", মোট জমি: " + list2[0].tkpltarea1.Trim() + (list2[0].tkpltarea1.Trim().Length > 0 ? " একর " : "")
                                       + list2[0].tkpltarea2.Trim() + " অযুতাংশ";
                        }

                        if (ds1.Tables[2].Rows.Count > 0)
                        {
                            //list3[0].RptParVal3 = ds1.Tables[2].Rows[0]["usrname"].ToString().Trim();
                            list3[0].RptParVal3 = ds1.Tables[2].Rows[0]["sealdesc"].ToString().Trim().Replace("\n", ", ");

                            list3[0].RptParVal3 = list3[0].RptParVal3 + (list3[0].RptParVal3.Length < 40 ? "\n" : ", ") +
                                "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[2].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                        }
                        list2[0].resanum = WpfProcessClass.QRCodeImageToString(QrCodeStr1);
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
                            list3[0].RptParVal7 = ds1.Tables[4].Rows[0]["sealdesc"].ToString().Trim();
                            list3[0].RptParVal7 = list3[0].RptParVal7 + (list3[0].RptParVal7.Length < 40 ? "\n" : ", ") +
                                    "তাং- " + CustomFunctions.UnicodeNumEng2Ban(Convert.ToDateTime(ds1.Tables[4].Rows[0]["rowtime"]).ToString("dd/MM/yyyy HH:mm"));
                        }

                        list3[0].RptParVal8 = startpage.ToString().Trim();
                        list3[0].RptParVal9 = totalpage.ToString().Trim();

                        // চূড়ান্ত প্রকাশনা সম্পাদিত (link khatian)                     
                        string rptname1 = "LandInfo.RptKhatian01" + (list3[0].RptParVal2 == "চূড়ান্ত প্রকাশনা সম্পাদিত" ? "fq3" : "dw");
                        rpt1 = await LandInfoReportSetup.GetLocalReport(rptname1, list1, list2, list3);

                        WindowTitle1 = list3[0].RptParVal1;
                        break;
                }
                return rpt1;

            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-8.g: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return null;
            }
        }

        private string FindSpouseType(string Gender1)
        {
            string gender2 = "";

            switch (Gender1)
            {
                case "পুরুষ":
                    gender2 = "স্ত্রী: ";
                    break;
                case "মহিলা":
                    gender2 = "স্বামী: ";
                    break;
                case "হিজড়া":
                    gender2 = "স্বামী/স্ত্রী: ";
                    break;
                default:
                    this.chkOtherGen.IsChecked = true;
                    this.lblGender.Tag = this.chkOtherGen.Content.ToString();
                    this.lblSpouseTitle.Content = "তত্ত্বাবধায়ক: ";
                    break;
            }
            return gender2;
        }
        private void ChkGender_Click(object sender, RoutedEventArgs e)
        {
            string objName = ((System.Windows.Controls.CheckBox)sender).Name;
            this.chkMale.IsChecked = false;
            this.chkFemale.IsChecked = false;
            this.chk3rdGen.IsChecked = false;
            this.chkClibGen.IsChecked = false;
            this.chkOtherGen.IsChecked = false;
            // স্বামী/ স্ত্রী/ তত্ত্বাবধায়কের
            switch (objName)
            {
                case "chkMale":
                    this.chkMale.IsChecked = true;
                    this.lblGender.Tag = this.chkMale.Content.ToString();
                    this.lblSpouseTitle.Content = "স্ত্রীর নাম :";
                    break;
                case "chkFemale":
                    this.chkFemale.IsChecked = true;
                    this.lblGender.Tag = this.chkFemale.Content.ToString();
                    this.lblSpouseTitle.Content = "স্বামীর নাম :";
                    break;
                case "chk3rdGen":
                    this.chk3rdGen.IsChecked = true;
                    this.lblGender.Tag = this.chk3rdGen.Content.ToString();
                    this.lblSpouseTitle.Content = "স্বামী/স্ত্রীর নাম :";
                    break;
                case "chkClibGen":
                    this.chkClibGen.IsChecked = true;
                    this.lblGender.Tag = this.chkClibGen.Content.ToString();
                    this.lblSpouseTitle.Content = "তত্ত্বাবধায়কের নাম :";
                    break;
                case "chkOtherGen":
                    this.chkOtherGen.IsChecked = true;
                    this.lblGender.Tag = this.chkOtherGen.Content.ToString();
                    this.lblSpouseTitle.Content = "তত্ত্বাবধায়কের নাম :";
                    break;
            }

            if (this.chkMale.IsChecked == false && this.chkFemale.IsChecked == false && this.chk3rdGen.IsChecked == false
                && this.chkClibGen.IsChecked == false && this.chkOtherGen.IsChecked == false)
            {
                this.chkMale.IsChecked = true;
                this.lblGender.Tag = this.chkMale.Content.ToString();
                this.lblSpouseTitle.Content = "স্ত্রীর নাম :";
            }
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
                //item.mapref = "Active";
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
        private async void CmbRSNum_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.autoDistSearch.SelectedValue = null;
            this.autoThanaSearch.SelectedValue = null;
            this.autoMouzaSearch.SelectedValue = null;
            this.autoSheetSearch.SelectedValue = null;
            this.txtKhtNum.Text = "";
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

        private void autoSheetSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            string rsnum1 = ((MenuItem)sender).CommandParameter.ToString();
            string unitcod1 = ((MenuItem)sender).Uid.ToString();
            this.autoSheetSearch.ItemsSource = this.MapSheetInfoList1.FindAll(x => x.unitcod == unitcod1 && x.rsnum == rsnum1).ToList();
            this.autoSheetSearch.SelectedValue = ((MenuItem)sender).Tag.ToString();
            this.autoSheetSearch.ToolTip = ((MenuItem)sender).Header.ToString().Trim();
        }
        private async void AutoMouzaSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (this.autoMouzaSearch.SelectedValue == null)
                return;

            //string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            //string mouza1 = this.autoMouzaSearch.SelectedValue.ToString();
            //this.BuildRsSheetInformationList(rsnum1, mouza1);

            await this.RetriveMapInfoList();
            await this.RetriveUserKhatianPermissionInfo();
        }

        private void TxtKPlotArea_GotFocus(object sender, RoutedEventArgs e)
        {
            if (this.txtKPlotArea.Text.Trim().Length > 0)
                return;

            this.TxtKPlotArea_MouseDoubleClick(null, null);
        }

        private void TxtKPlotArea_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //string tpa1 = CustomFunctions.UnicodeNumBan2Eng(this.lblTPlotArea.Content.ToString().Replace(",", ""));
            string tpa1 = CustomFunctions.UnicodeNumBan2Eng(this.txtTPlotArea.Text.Trim().Replace(",", ""));
            string kts1 = "0" + CustomFunctions.UnicodeNumBan2Eng(this.txtKhatShare.Text.Trim());
            bool tpa3 = decimal.TryParse(tpa1, out decimal tpa2);
            bool kts3 = decimal.TryParse(kts1, out decimal kts2);
            kts2 = (kts2 > 1 || kts2 < 0 ? 0 : kts2);
            string kpa1 = CustomFunctions.UnicodeNumEng2Ban((tpa2 * kts2).ToString("##0.0000"));
            this.txtKhatShare.Text = CustomFunctions.UnicodeNumEng2Ban(kts2.ToString("#0.000"));
            this.txtKPlotArea.Text = kpa1;
        }

        private void LblTotalOwnerAreaTitle_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            this.lblTotalOwnerArea.Content = "0.000";
            decimal ta1 = 0.00m;
            int maxver1 = -1;
            int recCount1 = this.KhatOwnerList1.Count;
            if (recCount1 > 0)
                maxver1 = this.KhatOwnerList1.Max(x => x.ownver);

            //List<CustomViewClasses.KhatOwnerListViewItem> lst1 = this.KhatOwnerList1.FindAll(x => x.ownver == this.EntryEditStep1).ToList();
            List<CustomViewClasses.KhatOwnerListViewItem> lst1 = this.KhatOwnerList1.FindAll(x => x.ownver == maxver1).ToList();
            foreach (CustomViewClasses.KhatOwnerListViewItem item in lst1)
            {
                bool ta3 = decimal.TryParse(CustomFunctions.UnicodeNumBan2Eng(item.ownrarea), out decimal ta2);
                ta1 += ta2;
            }
            this.lblTotalOwnerArea.Content = CustomFunctions.UnicodeNumEng2Ban(ta1.ToString("#0.000"));

            //this.KhatOwnerList1 = this.KhatOwnerList1.FindAll(x => x.ownname.Trim().Length > 0).ToList();
            foreach (var item in this.KhatOwnerList1)
            {
                if (item.ownrgrp.Trim().Length == 0)
                    item.ownrgrp = "৯৯";

                if (item.ownrnum.Trim().Length == 0)
                    item.ownrnum = "৯৯৯";
            }

            this.KhatOwnerList1 = this.KhatOwnerList1.OrderBy(x => int.Parse(CustomFunctions.UnicodeNumBan2Eng(x.ownrgrp))).ThenBy(y => int.Parse(CustomFunctions.UnicodeNumBan2Eng(y.ownrnum))).ThenByDescending(z => z.ownver).ToList();
            this.lblOwnerAreaError.Visibility = (ta1 == 1.0000m || (recCount1 == 0 && ta1 == 0.0000m) ? Visibility.Hidden : Visibility.Visible);
        }

        private void LblTotalPlotAreaTitle_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            this.lblTotalTPlotArea.Content = "0.0000";
            this.lblTotalKPlotArea.Content = "0.0000";
            decimal tpa1 = 0.00m;
            decimal kpa1 = 0.00m;
            int maxver1 = -1;
            if (this.KhatPlotList1.Count > 0)
                maxver1 = this.KhatPlotList1.Max(x => x.pltver);

            List<CustomViewClasses.KhatPlotListViewItem> Lst1 = this.KhatPlotList1.FindAll(x => x.pltver == maxver1).ToList();
            //List<CustomViewClasses.KhatPlotListViewItem> Lst1 = this.KhatPlotList1.FindAll(x => x.pltver == this.EntryEditStep1).ToList();

            foreach (CustomViewClasses.KhatPlotListViewItem item in Lst1)
            {
                bool tpa3 = decimal.TryParse(CustomFunctions.UnicodeNumBan2Eng(item.tpltarea), out decimal tpa2);
                bool kpa3 = decimal.TryParse(CustomFunctions.UnicodeNumBan2Eng(item.kpltarea), out decimal kpa2);
                tpa1 += tpa2;
                kpa1 += kpa2;
            }
            this.lblTotalTPlotArea.Content = CustomFunctions.UnicodeNumEng2Ban(tpa1.ToString("##0.0000"));
            this.lblTotalKPlotArea.Content = CustomFunctions.UnicodeNumEng2Ban(kpa1.ToString("##0.0000"));
            this.KhatPlotList1 = this.KhatPlotList1.OrderBy(x => int.Parse(CustomFunctions.UnicodeNumBan2Eng(x.slnum))).ThenByDescending(z => z.pltver).ToList();
        }

        private void BtnClearOwner_Click(object sender, RoutedEventArgs e)
        {
            this.txtSlNum1n.Text = "XXXX";
            this.txtOwnerSlNum.Text = "";
            this.txtOwnerName.Text = "";
            this.txtNationalIDNum.Text = "";
            this.txtBirthRegNum.Text = "";
            this.txtSpouseName.Text = "";
            this.txtPhoneNum.Text = "";
            this.txtOwnerArea.Text = "";
            this.btnAddOwner.IsEnabled = true;
            this.btnEditOwner.IsEnabled = false;
            if (sender != null)
            {
                this.chkMale.IsChecked = true;
                this.ChkGender_Click(this.chkMale, null);
                this.txtOwnerGrp.Text = "";
                this.txtFatherName.Text = "";
                this.txtMotherName.Text = "";
                this.txtOwnerAddress.Text = "";
            }

            if (this.EntryEditStep1 > 0)
                this.txtOwnerName.Focus();
            else
                this.txtOwnerGrp.Focus();
        }

        private void BtnClearPlot_Click(object sender, RoutedEventArgs e)
        {
            this.txtSlNum1p.Text = "XXXX";
            this.txtPlotSlNum.Text = "";
            this.txtPlotNum.Text = "";
            this.txtKpltRmrk.Text = "";
            this.txtTPlotArea.Text = "";
            this.txtKhatShare.Text = "";
            this.txtKPlotArea.Text = "";

            if (sender != null)
            {
                this.txtLandUse.Text = "";
                this.txtLandUse.Tag = "";
                this.lblLUType1.Content = "";
                this.lblLUType2.Content = "";

                this.txtSKhtNum.Text = "";
                this.txtSPlotNum.Text = "";
                this.txtCPlotNum.Text = "";
            }
            this.btnAddPlot.IsEnabled = true;
            this.btnEditPlot.IsEnabled = false;

            this.txtPlotNum.Focus();
        }

        private async void ChkPrevKhatList_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.autoMouzaSearch.SelectedValue == null)
                    return;

                if (this.chkPrevKhatList.IsChecked == false)
                {
                    this.chkSpecialEdit.IsEnabled = true;
                    this.chkSpecialEdit.IsChecked = false;
                    this.chkStepOver.IsChecked = false;
                }
                else
                {
                    this.chkSpecialEdit.IsEnabled = false;
                }

                this.cmbLanTypeFilter.SelectedIndex = 0;
                this.cmbKhatStatusFilter.SelectedIndex = 0;

                this.txtLinkKhtNum.Text = "";
                this.txtExistKhtNum.Text = "";
                this.txtRenamedKhtNum.Text = "";

                if (this.EntryEditStep1 == 2 || this.EntryEditStep1 == 6)
                {
                    this.chkStepOver.IsChecked = false;
                    //this.chkStepOver_Click(null, null);
                    this.chkStepOver.Visibility = Visibility.Collapsed;
                }
                this.xtkpSpecialManagement1.Visibility = (this.chkSpecialEdit.IsChecked == true && this.EntryEditStep1 <= 2 ? Visibility.Visible : Visibility.Collapsed);
                this.xtkpSpecialManagement2.Visibility = (this.chkSpecialEdit.IsChecked == true && this.EntryEditStep1 == 6 ? Visibility.Visible : Visibility.Collapsed);

                // New addition 21-Jul-2023 -- Hafiz
                this.chkStepOver_Click(null, null);
                //this.StkpSetpTransfer.Visibility = (this.chkStepOver.IsChecked == true ? Visibility.Visible : Visibility.Collapsed);

                //this.btnMarkBujharat2Tasdik.Visibility = (this.chkSpecialEdit.IsChecked == true && this.EntryEditStep1 == 1 ? Visibility.Visible : Visibility.Collapsed);
                //this.btnMarkTasdik2Draft.Visibility = (this.chkSpecialEdit.IsChecked == true && this.EntryEditStep1 == 2 ? Visibility.Visible : Visibility.Collapsed);
                //this.btnMarkDraft2Final.Visibility = (this.chkSpecialEdit.IsChecked == true && this.EntryEditStep1 == 6 ? Visibility.Visible : Visibility.Collapsed);
                //this.btnMarkApatti2Apeal.Visibility = (this.chkSpecialEdit.IsChecked == true && this.EntryEditStep1 == 4 ? Visibility.Visible : Visibility.Collapsed);
                //this.btnMarkApatti2Final.Visibility = (this.chkSpecialEdit.IsChecked == true && this.EntryEditStep1 == 6 ? Visibility.Visible : Visibility.Collapsed);
                //this.btnMarkApeal2Final.Visibility = (this.chkSpecialEdit.IsChecked == true && this.EntryEditStep1 == 6 ? Visibility.Visible : Visibility.Collapsed);
                bool IsChecked1 = (((System.Windows.Controls.CheckBox)sender).IsChecked == true ? true : false);
                this.dgvKhatList.ItemsSource = null;
                this.KhatianTransList1.Clear();
                if (IsChecked1 == true)
                {
                    await this.GetKhatianTransactionList();
                    if (this.KhatianTransList1.Count > 0)
                        this.dgvKhatList.ItemsSource = this.KhatianTransList1;
                }
                if (this.EntryEditStep1 == 2)
                {
                    List<CustomReportClasses.RptKhatianList1> lst1 = this.KhatianTransList1.FindAll(x => !x.khtstatus.Contains("খসড়া প্রকাশনা স্তর"));   //x.khtstatus.Contains("খসড়া প্রকাশনা সম্পাদিত"));
                    this.btnReasignKhat.Visibility = (lst1.Count == 0 && this.KhatianTransList1.Count > 0 ? Visibility.Visible : Visibility.Collapsed);
                }
                //else if (this.EntryEditStep1 == 6)
                //{
                //    List<CustomReportClasses.RptKhatianList1> lst1f = this.KhatianTransList1.FindAll(x => !x.khtstatus.Contains("চূড়ান্ত প্রকাশনা স্তর"));   //x.khtstatus.Contains("চূড়ান্ত প্রকাশনা সম্পাদিত"));
                //    this.btnFinalPubKhat.Visibility = (lst1f.Count == 0 && this.KhatianTransList1.Count > 0 ? Visibility.Visible : Visibility.Collapsed);

                //}

                this.stkpSheetNo.IsEnabled = !IsChecked1;
                this.PanelVisible(this.stkpKhatEntry, !IsChecked1 && (this.stkpKhatSelect.IsEnabled == false));
                this.PanelVisible(this.stkpKhatList, IsChecked1);
                this.PanelVisible(this.stkpPrint, IsChecked1 || (this.stkpKhatSelect.IsEnabled == false));

                this.ZilaThanaMouzaName1 = this.cmbRSNum.Text.Trim() + ", বিভাগ : " + this.lblDiviName.Content.ToString().Trim() + ", জেলা : " + this.autoDistSearch.Text.Trim()
                                            + ", উপজেলা/থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-8.h: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }
        private async void BtnFilterList_Click(object sender, RoutedEventArgs e)
        {
            this.dgvKhatList.ItemsSource = null;
            await this.GetKhatianTransactionList();

            if (this.KhatianTransList1.Count > 0)
                this.dgvKhatList.ItemsSource = this.KhatianTransList1;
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

            string khtstatus1 = ((ComboBoxItem)(this.cmbKhatStatusFilter.SelectedItem)).Content.ToString().Trim();
            khtstatus1 = (khtstatus1.Length == 0 ? "%" : khtstatus1);


            if (CustomBaseInfo.AppUserLogLevel > 0)
                await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর খতিয়ানসমূহের তালিকা দৃশ্য/প্রিন্ট করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry


            var pap1 = this.uimLinf1.SetParamShowKhatianTransList(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                _shetnum1: shetnum1, _lantype1: lantype1, _khtstatus1: khtstatus1);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.KhatianTransList1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhatianList1>(JsonDs1a, "Table");

            //-- Added on 04-Apr-2021 ----------------------
            if (this.chkPermittedKhatList.IsChecked == true)
            {
                foreach (var item in this.KhatianTransList1)
                {
                    var lst1 = this.UserKhatList1.FindAll(x => x.rsnum == rsnum1 && x.unitcod == unitcod1 && x.khtnume.Trim() == item.khtnum.Trim()).ToList();
                    if (lst1.Count == 0)
                        item.mark1 = 1;
                }
                this.KhatianTransList1 = this.KhatianTransList1.FindAll(x => x.mark1 == 0).ToList();

                int sl1 = 1;
                foreach (var item in this.KhatianTransList1)
                {
                    item.slnum = CustomFunctions.UnicodeNumEng2Ban(sl1.ToString()) + ".";
                    sl1++;
                }
            }
            //----------------------------------------------
            decimal ttkpltarea = this.KhatianTransList1.Sum(x => x.tkpltarea);
            string[] ttkpltareab = ttkpltarea.ToString("#0.000000").Split('.');
            this.txtbTotalLand.Text = "এই মৌজায় এ পর্যন্ত এন্ট্রিকৃত সর্বমোট জমির পরিমাণ = " + CustomFunctions.UnicodeNumEng2Ban(ttkpltareab[0]) + " একর "
                                      + (ttkpltareab.Length > 1 ? CustomFunctions.UnicodeNumEng2Ban(ttkpltareab[1].Substring(0, 4)) + " শতাংশ" : "");

            this.iuSlFrom.Minimum = 1;
            this.iuSlFrom.Maximum = this.KhatianTransList1.Count;
            this.iuSlTo.Minimum = 1;
            this.iuSlTo.Maximum = this.KhatianTransList1.Count;
            this.iuSlFrom.Value = 1;
            this.iuSlTo.Value = this.KhatianTransList1.Count;

            return await Task.FromResult(true);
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
            //  private List<CustomReportClasses.RptKhatianList1> KhatianTransList1 = new List<CustomReportClasses.RptKhatianList1>();
            if (this.dgvKhatList.ItemsSource == null)
                return;

            if (this.dgvKhatList.SelectedItem == null)
                return;

            CustomReportClasses.RptKhatianList1 item1 = (CustomReportClasses.RptKhatianList1)this.dgvKhatList.SelectedItem;
            string rsnum1 = item1.rsnum.Trim();
            string unitcod1 = item1.unitcod.Trim();
            string khatnum1 = item1.khtnum.Trim();

            await this.ViewPrintKhatian01(rsnum1, unitcod1, khatnum1);
        }

        private async void TxtLandUse_TextChanged(object sender, TextChangedEventArgs e)
        {
            await this.FilterLandUseCode(this.txtLandUse.Text.Trim());
        }

        private async void TxtLandUse_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtLandUse.IsEnabled == false)
            {
                this.txtKhatShare.Focus();
                return;
            }

            this.GridList.Visibility = Visibility.Visible;
            await this.FilterLandUseCode(this.txtLandUse.Text.Trim());
        }
        private void lstItem_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.lstItem_MouseDoubleClick(sender, null);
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
        private void StkpPlotNumEntry2_GotFocus(object sender, RoutedEventArgs e)
        {
            this.GridList.Visibility = Visibility.Collapsed;
        }

        private void StkpPlotGrid_GotFocus(object sender, RoutedEventArgs e)
        {
            this.GridList.Visibility = Visibility.Collapsed;
        }

        private async void BtnFinalUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);
                string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
                //string taxam1 = decimal.Parse("0" + CustomFunctions.UnicodeNumBan2Eng(this.txtTaxAmt.Text.Trim())).ToString();
                //string kremark1 = this.txtKhatRmrk.Text.Trim();
                //string khtnote1 = this.txtKhatNote.Text.Trim();
                if (unitcod1.Length == 0 || khatnum1.Length == 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("পরবর্তী স্তরে সাবমিটের জন্য পর্যাপ্ত তথ্য দেওয়া নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                            MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }

                MessageBoxResult msgresult = Xceed.Wpf.Toolkit.MessageBox.Show("আপনি কি খভিয়ান নং - " + khatnum1b + " পরবর্তী স্তরে সাবমিট করতে চান?",
                                          CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
                if (msgresult != MessageBoxResult.Yes)
                    return;

                bool updateSucceed = await this.FinalKhatianUpdate(rsnum1a: rsnum1, unitcod1a: unitcod1, khatnum1a: khatnum1, khtstatus1a: khtstatus1, khtstatus1n: khtstatus1);


                //// Start Backup of Old Information
                //string bkpref1 = CustomBaseInfo.SignedInUserList[0].signinnam.Trim() + " : " + this.ZilaThanaMouzaName1 + " -এর " + khtstatus1 + " খতিয়ান নম্বর - " + khatnum1b 
                //            + " -এর তথ্য পরবর্তী স্তরে সাবমিটের পূর্বে Backup করা হয়েছে";
                //CustomClasses.ProcessAccessParams pap1b = this.uimLinf1.SetParamForBackupKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                //        _khtnum1: khatnum1, _bkpref1: bkpref1, _usrid1: this.usrid1, _usrses1: this.usrses1, _termid1: this.termid1);
                //DataSet ds1b = WpfProcessClass.GetLmsDataSet(pap1b);
                //// End of Backup


                //CustomClasses.ProcessAccessParams pap1 = this.uimLinf1.SetParamForFinalUpdateKhatianStatus(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _khtnum1: khatnum1,
                //        _khtstatus1: khtstatus1, _usrid1: this.usrid1, _usrses1: this.usrses1, _termid1: this.termid1);
                //// string _CompCode, string _rsnum1, string _unitcod1, string _khtnum1, string _khtstatus1, string _usrid1, string _usrses1, string _termid1
                //DataSet ds1 = WpfProcessClass.GetLmsDataSet(pap1);
                //if (ds1 == null)
                //{
                //    return;
                //}

                //if (CustomBaseInfo.AppUserLogLevel > 0)
                //    WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + this.cmbKhatStatus.Text.Trim() + " খতিয়ান নম্বর - " 
                //        + khatnum1b + " -এর তথ্য পরবর্তী স্তরের জন্য সঠিকভাবে সাবমিট করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry
                if (updateSucceed)
                {
                    //this.tabOwnerEntry.Visibility = Visibility.Visible;
                    //this.tabPlotEntry.Visibility = Visibility.Visible;
                    this.btnFinalUpdate.IsEnabled = false;
                    Xceed.Wpf.Toolkit.MessageBox.Show(khtstatus1 + " -এর এন্ট্রি পরবর্তী স্তরের জন্য সঠিকভাবে সাবমিট করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle,
                        MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);

                    //Blocked on 13-Jan-2023 -- Hafiz
                    // this.btnSendSMS_Click(null, null);
                }
                else
                {

                }
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("প্রক্রিয়াটি যথাযথভাবে সম্পন্ন করা সম্ভব হয়নি।\nঅনুগ্রহ করে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                     MessageBoxImage.Error, MessageBoxResult.OK);
            }
        }

        private async Task<bool> FinalKhatianUpdate(string rsnum1a = "XXXXXX", string unitcod1a = "XXXXXXXXX", string khatnum1a = "XXXXXX", string khtstatus1a = "XXXXXX", string khtstatus1n = "XXXXXX")
        {
            try
            {
                string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1a);
                // Start Backup of Old Information
                string bkpref1 = CustomBaseInfo.SignedInUserList[0].signinnam.Trim() + " : " + this.ZilaThanaMouzaName1 + " -এর " + khtstatus1a + " খতিয়ান নম্বর - " + khatnum1b
                            + " -এর তথ্য পরবর্তী স্তরে সাবমিটের পূর্বে Backup করা হয়েছে";
                var pap1b = this.uimLinf1.SetParamForBackupKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1a, _unitcod1: unitcod1a,
                        _khtnum1: khatnum1a, _bkpref1: bkpref1, _usrid1: this.usrid1, _sealid1: this.sealid1, _sealdes1: this.sealdes1, _usrses1: this.usrses1, _termid1: this.termid1);
                string JsonDs1b = await WpfProcessClass.GetDlrsAppJsonData(pap1b);
                // End of Backup

                var pap1 = this.uimLinf1.SetParamForFinalUpdateKhatianStatus(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1a, _unitcod1: unitcod1a,
                    _khtnum1: khatnum1a, _khtstatus1: khtstatus1a, _usrid1: this.usrid1, _sealid1: this.sealid1, _sealdes1: this.sealdes1, _usrses1: this.usrses1,
                    _termid1: this.termid1, _khtstatus1n: khtstatus1n);
                // string _CompCode, string _rsnum1, string _unitcod1, string _khtnum1, string _khtstatus1, string _usrid1, string _usrses1, string _termid1
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);

                DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
                if (ds1.Tables[0].Rows.Count == 0)
                    return await Task.FromResult(false);

                if (Convert.ToInt64(ds1.Tables[0].Rows[0]["recount"]) == 0)
                    return await Task.FromResult(false);

                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + khtstatus1a + " খতিয়ান নম্বর - "
                        + khatnum1b + " -এর তথ্য পরবর্তী স্তরের জন্য সঠিকভাবে সাবমিট করা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry
               
                return await Task.FromResult(true);
            }
            catch (Exception exp)
            {
                return await Task.FromResult(false);
            }
        }
        #region Start of Backup Khatian Informations


        private async Task<bool> ShowIndividualKhatian_Backup1(string khtver1 = "DATA1")
        {
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
            string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();
            if (unitcod1.Length == 0 || khatnum1.Length == 0 || shetnum1.Length == 0)
            {
                return await Task.FromResult(false);
            }
            // CustomClasses.ProcessAccessParams pap1 = this.uimLinf1.SetParamShowKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _khtver: "DATA1", _rsnum1: rsnum1, _unitcod1: unitcod1, _khatnum1: khatnum1, _shetnum1: shetnum1);
            var pap1 = this.uimLinf1.SetParamShowKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _khtver: khtver1, _rsnum1: rsnum1, _unitcod1: unitcod1, _khatnum1: khatnum1, _shetnum1: shetnum1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (CustomBaseInfo.DatabaseErrorInfoList.Count > 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                     MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
            DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
            if (ds1.Tables[0].Rows.Count == 0)
                return await Task.FromResult(false);

            DataRow dr1 = ds1.Tables[0].Rows[0];
            string khtstatus1 = dr1["khtstatus"].ToString();

            foreach (DataRow pl in ds1.Tables[1].Rows)
            {
                CustomViewClasses.KhatPlotListViewItem item1 = new CustomViewClasses.KhatPlotListViewItem()
                {
                    rsnum = pl["rsnum"].ToString(),
                    unitcod = pl["unitcod"].ToString(),
                    khtnum = pl["khtnum"].ToString(),
                    slnum = CustomFunctions.UnicodeNumEng2Ban(pl["slnum"].ToString()),
                    pltnum = CustomFunctions.UnicodeNumEng2Ban(pl["pltnum"].ToString()),
                    pltver = 0,
                    kriuse = pl["kriuse"].ToString(),
                    nkriuse = pl["nkriuse"].ToString(),
                    lutype = pl["lutype"].ToString(),
                    lucode = pl["lucode"].ToString(),
                    luname = pl["luname"].ToString(),
                    tpltarea = CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.0000}", pl["tpltarea"])),
                    khtshare = CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.000}", pl["khtshare"])),
                    kpltarea = CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.0000}", pl["kpltarea"])),
                    kpltrmrk = pl["kpltrmrk"].ToString().Trim(),
                    skhtnum = pl["skhtnum"].ToString().Trim(),
                    spltnum = pl["spltnum"].ToString().Trim(),
                    cpltnum = pl["cpltnum"].ToString().Trim(),
                    khtstatus = khtstatus1
                };
                this.BkpKhatPlotList1.Add(item1);
            }
            foreach (DataRow ow in ds1.Tables[2].Rows)
            {
                // comcod, unitcod, khtnum, ownrgrp, ownrnum, ownname, fhname, addr01, ownrarea, rowid, rowtime 
                //string abc = string.Format("{0:0.0000}", ow["ownrarea"]);
                CustomViewClasses.KhatOwnerListViewItem item1 = new CustomViewClasses.KhatOwnerListViewItem()
                {
                    rsnum = ow["rsnum"].ToString(),
                    unitcod = ow["unitcod"].ToString(),
                    khtnum = ow["khtnum"].ToString(),
                    ownrgrp = CustomFunctions.UnicodeNumEng2Ban(ow["ownrgrp"].ToString()),
                    ownrnum = CustomFunctions.UnicodeNumEng2Ban(ow["ownrnum"].ToString()),
                    ownver = 0,
                    ownname = ow["ownname"].ToString(),
                    gender = ow["gender"].ToString(),
                    nidnum = ow["nidnum"].ToString(),
                    bregnum = ow["bregnum"].ToString(),
                    fathernam = ow["fathernam"].ToString(),
                    mothernam = ow["mothernam"].ToString(),
                    spousenam = ow["spousenam"].ToString(),
                    phone01 = ow["phone01"].ToString(),
                    email01 = ow["email01"].ToString(),
                    address01 = ow["address01"].ToString(),
                    ownrarea = CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.000}", ow["ownrarea"])),
                    ownname_color = "DarkBlue",
                    gender_color = "DarkBlue",
                    nidnum_color = "DarkBlue",
                    bregnum_color = "DarkBlue",
                    fathernam_color = "DarkBlue",
                    mothernam_color = "DarkBlue",
                    ownrarea_color = "DarkBlue",
                    spousenam_color = "DarkBlue",
                    phone01_color = "DarkBlue",
                    email01_color = "DarkBlue",
                    address01_color = "DarkBlue",
                    khtstatus = khtstatus1
                };
                this.BkpKhatOwnerList1.Add(item1);
            }
            return await Task.FromResult(false);
        }

        private async Task<bool> CompareOwnersStep1WithStep0()
        {
            List<CustomViewClasses.KhatOwnerListViewItem> ChangeOwnerList1 = new List<CustomViewClasses.KhatOwnerListViewItem>();
            this.KhatOwnerList1 = this.KhatOwnerList1.FindAll(x => x.ownver == this.EntryEditStep1).ToList();
            foreach (CustomViewClasses.KhatOwnerListViewItem item1a in this.KhatOwnerList1)
            {
                string rsnum1 = item1a.rsnum.Trim();
                string unitCode1 = item1a.unitcod.Trim();
                string khatNum1 = item1a.khtnum.Trim();
                string ownerGrp1 = item1a.ownrgrp.Trim();
                string ownerNum1 = item1a.ownrnum.Trim();
                string ownerNam1 = item1a.ownname.Trim();
                string Gender1 = item1a.gender.Trim();
                string NationalIDNum1 = item1a.nidnum.Trim();
                string BirthRegNum1 = item1a.bregnum.Trim();
                string FatherName1 = item1a.fathernam.Trim();
                string MotherName1 = item1a.mothernam.Trim();
                string SpouseName1 = item1a.spousenam.Trim();
                string Phone1 = item1a.phone01.Trim();
                string Email1 = item1a.email01.Trim();
                string ownerAddress1 = item1a.address01.Trim();
                string ownerArea1 = item1a.ownrarea.Trim();

                List<CustomViewClasses.KhatOwnerListViewItem> item1b = this.BkpKhatOwnerList1.FindAll(x => x.rsnum == rsnum1 && x.unitcod == unitCode1 && x.khtnum.Trim() == khatNum1.Trim()
                    && x.ownrgrp.Trim() == ownerGrp1 && x.ownrnum.Trim() == ownerNum1 && x.ownver == 0);
                if (item1b.Count > 0)
                {
                    CustomViewClasses.KhatOwnerListViewItem item1c = new CustomViewClasses.KhatOwnerListViewItem()
                    {
                        rsnum = item1b[0].rsnum,
                        unitcod = item1b[0].unitcod,
                        khtnum = item1b[0].khtnum,
                        ownrgrp = item1b[0].ownrgrp,
                        ownrnum = item1b[0].ownrnum,
                        ownver = item1b[0].ownver,
                        ownname = (ownerNam1 != item1b[0].ownname.Trim() ? item1b[0].ownname.Trim() : ""),
                        gender = (Gender1 != item1b[0].gender.Trim() ? item1b[0].gender.Trim() : ""),
                        nidnum = (NationalIDNum1 != item1b[0].nidnum.Trim() ? item1b[0].nidnum.Trim() : ""),
                        bregnum = (BirthRegNum1 != item1b[0].bregnum.Trim() ? item1b[0].bregnum.Trim() : ""),
                        fathernam = (FatherName1 != item1b[0].fathernam.Trim() ? item1b[0].fathernam.Trim() : ""),
                        mothernam = (MotherName1 != item1b[0].mothernam.Trim() ? item1b[0].mothernam.Trim() : ""),
                        spousenam = (SpouseName1 != item1b[0].spousenam.Trim() ? item1b[0].spousenam.Trim() : ""),
                        phone01 = (Phone1 != item1b[0].phone01.Trim() ? item1b[0].phone01.Trim() : ""),
                        email01 = (Phone1 != item1b[0].email01.Trim() ? item1b[0].email01.Trim() : ""),
                        address01 = (ownerAddress1 != item1b[0].address01.Trim() ? item1b[0].address01.Trim() : ""),
                        ownrarea = (ownerArea1 != item1b[0].ownrarea.Trim() ? item1b[0].ownrarea.Trim() : ""),
                        ownname_color = "DarkBlue",
                        gender_color = "DarkBlue",
                        nidnum_color = "DarkBlue",
                        bregnum_color = "DarkBlue",
                        fathernam_color = "DarkBlue",
                        mothernam_color = "DarkBlue",
                        ownrarea_color = "DarkBlue",
                        spousenam_color = "DarkBlue",
                        phone01_color = "DarkBlue",
                        email01_color = "DarkBlue",
                        address01_color = "DarkBlue",

                        ownname_sthru = (ownerNam1 != item1b[0].ownname.Trim() && item1b[0].ownname.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        gender_sthru = (Gender1 != item1b[0].gender.Trim() && item1b[0].gender.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        nidnum_sthru = (NationalIDNum1 != item1b[0].nidnum.Trim() && item1b[0].nidnum.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        bregnum_sthru = (BirthRegNum1 != item1b[0].bregnum.Trim() && item1b[0].bregnum.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        fathernam_sthru = (FatherName1 != item1b[0].fathernam.Trim() && item1b[0].fathernam.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        mothernam_sthru = (MotherName1 != item1b[0].mothernam.Trim() && item1b[0].mothernam.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        spousenam_sthru = (SpouseName1 != item1b[0].spousenam.Trim() && item1b[0].spousenam.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        phone01_sthru = (Phone1 != item1b[0].phone01.Trim() && item1b[0].phone01.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        email01_sthru = (Email1 != item1b[0].email01.Trim() && item1b[0].email01.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        address01_sthru = (ownerAddress1 != item1b[0].address01.Trim() && item1b[0].address01.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        ownrarea_sthru = (ownerArea1 != item1b[0].ownrarea.Trim() && item1b[0].ownrarea.Trim().Length > 0 ? "Visible" : "Collapsed")
                    };


                    if ((item1c.ownname + item1c.gender + item1c.nidnum + item1c.bregnum + item1c.fathernam + item1c.mothernam + item1c.spousenam + item1c.phone01 + item1c.email01 +
                        item1c.address01 + item1c.ownrarea).Length > 0)
                    {
                        ChangeOwnerList1.Add(item1c);
                        item1a.ownname_color = (ownerNam1 != item1b[0].ownname.Trim() ? "Red" : item1a.ownname_color);
                        item1a.gender_color = (Gender1 != item1b[0].gender.Trim() ? "Red" : item1a.gender_color);
                        item1a.nidnum_color = (NationalIDNum1 != item1b[0].nidnum.Trim() ? "Red" : item1a.nidnum_color);
                        item1a.bregnum_color = (BirthRegNum1 != item1b[0].bregnum.Trim() ? "Red" : item1a.bregnum_color);
                        item1a.fathernam_color = (FatherName1 != item1b[0].fathernam.Trim() ? "Red" : item1a.fathernam_color);
                        item1a.mothernam_color = (MotherName1 != item1b[0].mothernam.Trim() ? "Red" : item1a.mothernam_color);
                        item1a.spousenam_color = (SpouseName1 != item1b[0].spousenam.Trim() ? "Red" : item1a.spousenam_color);
                        item1a.phone01_color = (Phone1 != item1b[0].phone01.Trim() ? "Red" : item1a.phone01_color);
                        item1a.email01_color = (Phone1 != item1b[0].email01.Trim() ? "Red" : item1a.email01_color);
                        item1a.address01_color = (ownerAddress1 != item1b[0].address01.Trim() ? "Red" : item1a.address01_color);
                        item1a.ownrarea_color = (ownerArea1 != item1b[0].ownrarea.Trim() ? "Red" : item1a.ownrarea_color);
                    }
                }
                else
                {
                    item1a.ownname_color = "Red";
                    item1a.gender_color = "Red";
                    item1a.nidnum_color = "Red";
                    item1a.bregnum_color = "Red";
                    item1a.fathernam_color = "Red";
                    item1a.mothernam_color = "Red";
                    item1a.spousenam_color = "Red";
                    item1a.phone01_color = "Red";
                    item1a.email01_color = "Red";
                    item1a.address01_color = "Red";
                    item1a.ownrarea_color = "Red";
                }
            }

            foreach (CustomViewClasses.KhatOwnerListViewItem itemc in ChangeOwnerList1)
            {
                this.KhatOwnerList1.Add(itemc);
            }
            foreach (CustomViewClasses.KhatOwnerListViewItem itemk in this.BkpKhatOwnerList1)
            {
                List<CustomViewClasses.KhatOwnerListViewItem> lst1a = this.KhatOwnerList1.FindAll(x => x.rsnum == itemk.rsnum && x.unitcod == itemk.unitcod && x.khtnum.Trim() == itemk.khtnum.Trim()
                    && x.ownrgrp.Trim() == itemk.ownrgrp.Trim() && x.ownrnum.Trim() == itemk.ownrnum.Trim());// && x.ownver == 0);
                if (lst1a.Count == 0)
                {
                    CustomViewClasses.KhatOwnerListViewItem item1d = new CustomViewClasses.KhatOwnerListViewItem()
                    {
                        rsnum = itemk.rsnum,
                        unitcod = itemk.unitcod,
                        khtnum = itemk.khtnum,
                        ownrgrp = itemk.ownrgrp,
                        ownrnum = itemk.ownrnum,
                        ownver = itemk.ownver,
                        ownname = itemk.ownname.Trim(),
                        gender = itemk.gender.Trim(),
                        nidnum = itemk.nidnum.Trim(),
                        bregnum = itemk.bregnum.Trim(),
                        fathernam = itemk.fathernam.Trim(),
                        mothernam = itemk.mothernam.Trim(),
                        spousenam = itemk.spousenam.Trim(),
                        phone01 = itemk.phone01.Trim(),
                        email01 = itemk.email01.Trim(),
                        address01 = itemk.address01.Trim(),
                        ownrarea = itemk.ownrarea.Trim(),
                        ownname_color = "DarkBlue",
                        gender_color = "DarkBlue",
                        nidnum_color = "DarkBlue",
                        bregnum_color = "DarkBlue",
                        fathernam_color = "DarkBlue",
                        mothernam_color = "DarkBlue",
                        ownrarea_color = "DarkBlue",
                        spousenam_color = "DarkBlue",
                        phone01_color = "DarkBlue",
                        email01_color = "DarkBlue",
                        address01_color = "DarkBlue",

                        ownname_sthru = "Visible",
                        gender_sthru = "Visible",
                        nidnum_sthru = "Visible",
                        bregnum_sthru = "Visible",
                        fathernam_sthru = "Visible",
                        mothernam_sthru = "Visible",
                        spousenam_sthru = "Visible",
                        phone01_sthru = "Visible",
                        email01_sthru = "Visible",
                        address01_sthru = "Visible",
                        ownrarea_sthru = "Visible"
                    };
                    this.KhatOwnerList1.Add(item1d);
                }
            }
            return await Task.FromResult(true);
        }

        private async Task<bool> ComparePlotsStep1WithStep0()
        {
            List<CustomViewClasses.KhatPlotListViewItem> ChangePlotList1 = new List<CustomViewClasses.KhatPlotListViewItem>();
            this.KhatPlotList1 = this.KhatPlotList1.FindAll(x => x.pltver == this.EntryEditStep1).ToList();
            foreach (CustomViewClasses.KhatPlotListViewItem item1a in this.KhatPlotList1)
            {
                string rsnum1 = item1a.rsnum.Trim();
                string unitCode1 = item1a.unitcod.Trim();
                string khatNum1 = item1a.khtnum.Trim();
                string slnum1 = item1a.slnum.Trim();
                string plotnum1 = item1a.pltnum.Trim();
                string lutype1 = item1a.lutype.Trim(); // "কৃষি"   "অকৃষি"
                string kriuse1 = item1a.kriuse.Trim();
                string nkriuse1 = item1a.nkriuse.Trim();
                string lucode1 = item1a.lucode.Trim();
                string luname1 = item1a.luname.Trim();
                string tplotarea1 = item1a.tpltarea.Trim();
                string khtshare1 = item1a.khtshare.Trim();
                string kplotArea1 = item1a.kpltarea.Trim();
                string skhtnum1 = item1a.skhtnum.Trim();
                string spltnum1 = item1a.spltnum.Trim();
                string cpltnum1 = item1a.cpltnum.Trim();
                string kpltrmrk1 = item1a.kpltrmrk.Trim();
                List<CustomViewClasses.KhatPlotListViewItem> item1b = this.BkpKhatPlotList1.FindAll(x => x.rsnum == rsnum1 && x.unitcod == unitCode1 && x.khtnum.Trim() == khatNum1.Trim()
                         && x.slnum.Trim() == slnum1 && x.pltver == 0);
                if (item1b.Count > 0)
                {
                    CustomViewClasses.KhatPlotListViewItem item1c = new CustomViewClasses.KhatPlotListViewItem()
                    {
                        rsnum = item1b[0].rsnum,
                        unitcod = item1b[0].unitcod,
                        khtnum = item1b[0].khtnum,
                        slnum = item1b[0].slnum,
                        pltver = item1b[0].pltver,
                        pltnum = (plotnum1 != item1b[0].pltnum.Trim() ? item1b[0].pltnum.Trim() : ""),
                        kriuse = (kriuse1 != item1b[0].kriuse.Trim() ? item1b[0].kriuse.Trim() : ""),
                        nkriuse = (nkriuse1 != item1b[0].nkriuse.Trim() ? item1b[0].nkriuse.Trim() : ""),
                        lutype = (lutype1 != item1b[0].lutype.Trim() ? item1b[0].lutype.Trim() : ""),
                        luname = (luname1 != item1b[0].luname.Trim() ? item1b[0].luname.Trim() : ""),
                        tpltarea = (tplotarea1 != item1b[0].tpltarea.Trim() ? item1b[0].tpltarea.Trim() : ""),
                        khtshare = (khtshare1 != item1b[0].khtshare.Trim() ? item1b[0].khtshare.Trim() : ""),
                        kpltarea = (kplotArea1 != item1b[0].kpltarea.Trim() ? item1b[0].kpltarea.Trim() : ""),
                        kpltrmrk = (kpltrmrk1 != item1b[0].kpltrmrk.Trim() ? item1b[0].kpltrmrk.Trim() : ""),
                        skhtnum = (skhtnum1 != item1b[0].skhtnum.Trim() ? item1b[0].skhtnum.Trim() : ""),
                        spltnum = (spltnum1 != item1b[0].spltnum.Trim() ? item1b[0].spltnum.Trim() : ""),
                        cpltnum = (cpltnum1 != item1b[0].cpltnum.Trim() ? item1b[0].cpltnum.Trim() : ""),

                        pltnum_color = "DarkBlue",
                        kriuse_color = "DarkBlue",
                        nkriuse_color = "DarkBlue",
                        lutype_color = "DarkBlue",
                        luname_color = "DarkBlue",
                        tpltarea_color = "DarkBlue",
                        khtshare_color = "DarkBlue",
                        kpltarea_color = "DarkBlue",
                        kpltrmrk_color = "DarkBlue",
                        skhtnum_color = "DarkBlue",
                        spltnum_color = "DarkBlue",
                        cpltnum_color = "DarkBlue",

                        pltnum_sthru = (plotnum1 != item1b[0].pltnum.Trim() && item1b[0].pltnum.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        kriuse_sthru = (kriuse1 != item1b[0].kriuse.Trim() && item1b[0].kriuse.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        nkriuse_sthru = (nkriuse1 != item1b[0].nkriuse.Trim() && item1b[0].nkriuse.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        lutype_sthru = (lutype1 != item1b[0].lutype.Trim() && item1b[0].lutype.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        luname_sthru = (luname1 != item1b[0].luname.Trim() && item1b[0].luname.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        tpltarea_sthru = (tplotarea1 != item1b[0].tpltarea.Trim() && item1b[0].tpltarea.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        khtshare_sthru = (khtshare1 != item1b[0].khtshare.Trim() && item1b[0].khtshare.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        kpltarea_sthru = (kplotArea1 != item1b[0].kpltarea.Trim() && item1b[0].kpltarea.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        kpltrmrk_sthru = (kpltrmrk1 != item1b[0].kpltrmrk.Trim() && item1b[0].kpltrmrk.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        skhtnum_sthru = (skhtnum1 != item1b[0].skhtnum.Trim() && item1b[0].skhtnum.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        spltnum_sthru = (spltnum1 != item1b[0].spltnum.Trim() && item1b[0].spltnum.Trim().Length > 0 ? "Visible" : "Collapsed"),
                        cpltnum_sthru = (cpltnum1 != item1b[0].cpltnum.Trim() && item1b[0].cpltnum.Trim().Length > 0 ? "Visible" : "Collapsed")
                    };

                    if ((item1c.pltnum + item1c.kriuse + item1c.nkriuse + item1c.lutype + item1c.luname + item1c.tpltarea + item1c.khtshare + item1c.kpltarea
                        + item1c.kpltrmrk + item1c.skhtnum + item1c.spltnum + item1c.cpltnum).Length > 0)
                    {
                        ChangePlotList1.Add(item1c);
                        item1a.pltnum_color = (plotnum1 != item1b[0].pltnum.Trim() ? "Red" : item1a.pltnum_color);
                        item1a.kriuse_color = (kriuse1 != item1b[0].kriuse.Trim() ? "Red" : item1a.kriuse_color);
                        item1a.nkriuse_color = (nkriuse1 != item1b[0].nkriuse.Trim() ? "Red" : item1a.nkriuse_color);
                        item1a.lutype_color = (lutype1 != item1b[0].lutype.Trim() ? "Red" : item1a.lutype_color);
                        item1a.luname_color = (luname1 != item1b[0].luname.Trim() ? "Red" : item1a.luname_color);
                        item1a.tpltarea_color = (tplotarea1 != item1b[0].tpltarea.Trim() ? "Red" : item1a.tpltarea_color);
                        item1a.khtshare_color = (khtshare1 != item1b[0].khtshare.Trim() ? "Red" : item1a.khtshare_color);
                        item1a.kpltarea_color = (kplotArea1 != item1b[0].kpltarea.Trim() ? "Red" : item1a.kpltarea_color);
                        item1a.kpltrmrk_color = (kpltrmrk1 != item1b[0].kpltrmrk.Trim() ? "Red" : item1a.kpltrmrk_color);
                        item1a.skhtnum_color = (skhtnum1 != item1b[0].skhtnum.Trim() ? "Red" : item1a.skhtnum_color);
                        item1a.spltnum_color = (spltnum1 != item1b[0].spltnum.Trim() ? "Red" : item1a.spltnum_color);
                        item1a.cpltnum_color = (cpltnum1 != item1b[0].cpltnum.Trim() ? "Red" : item1a.cpltnum_color);
                    }
                }
                else
                {
                    item1a.pltnum_color = "Red";
                    item1a.kriuse_color = "Red";
                    item1a.nkriuse_color = "Red";
                    item1a.lutype_color = "Red";
                    item1a.luname_color = "Red";
                    item1a.tpltarea_color = "Red";
                    item1a.khtshare_color = "Red";
                    item1a.kpltarea_color = "Red";
                    item1a.kpltrmrk_color = "Red";
                    item1a.skhtnum_color = "Red";
                    item1a.spltnum_color = "Red";
                    item1a.cpltnum_color = "Red";
                }
            }
            foreach (CustomViewClasses.KhatPlotListViewItem itemc in ChangePlotList1)
            {
                this.KhatPlotList1.Add(itemc);
            }
            foreach (CustomViewClasses.KhatPlotListViewItem itemk in this.BkpKhatPlotList1)
            {
                List<CustomViewClasses.KhatPlotListViewItem> lst1a = this.KhatPlotList1.FindAll(x => x.rsnum == itemk.rsnum && x.unitcod == itemk.unitcod && x.khtnum.Trim() == itemk.khtnum.Trim() && x.slnum.Trim() == itemk.slnum.Trim());// && x.pltver == 0);
                if (lst1a.Count == 0)
                {
                    CustomViewClasses.KhatPlotListViewItem item1d = new CustomViewClasses.KhatPlotListViewItem()
                    {
                        rsnum = itemk.rsnum,
                        unitcod = itemk.unitcod,
                        khtnum = itemk.khtnum,
                        slnum = itemk.slnum,
                        pltver = itemk.pltver,
                        pltnum = itemk.pltnum.Trim(),
                        kriuse = itemk.kriuse.Trim(),
                        nkriuse = itemk.nkriuse.Trim(),
                        lutype = itemk.lutype.Trim(),
                        luname = itemk.luname.Trim(),
                        tpltarea = itemk.tpltarea.Trim(),
                        khtshare = itemk.khtshare.Trim(),
                        kpltarea = itemk.kpltarea.Trim(),
                        kpltrmrk = itemk.kpltrmrk.Trim(),

                        skhtnum = itemk.skhtnum.Trim(),
                        spltnum = itemk.spltnum.Trim(),
                        cpltnum = itemk.cpltnum.Trim(),

                        pltnum_color = "DarkBlue",
                        kriuse_color = "DarkBlue",
                        nkriuse_color = "DarkBlue",
                        lutype_color = "DarkBlue",
                        luname_color = "DarkBlue",
                        tpltarea_color = "DarkBlue",
                        khtshare_color = "DarkBlue",
                        kpltarea_color = "DarkBlue",
                        kpltrmrk_color = "DarkBlue",
                        skhtnum_color = "DarkBlue",
                        spltnum_color = "DarkBlue",
                        cpltnum_color = "DarkBlue",

                        pltnum_sthru = "Visible",
                        kriuse_sthru = "Visible",
                        nkriuse_sthru = "Visible",
                        lutype_sthru = "Visible",
                        luname_sthru = "Visible",
                        tpltarea_sthru = "Visible",
                        khtshare_sthru = "Visible",
                        kpltarea_sthru = "Visible",
                        kpltrmrk_sthru = "Visible",
                        skhtnum_sthru = "Visible",
                        spltnum_sthru = "Visible",
                        cpltnum_sthru = "Visible",
                    };
                    this.KhatPlotList1.Add(item1d);
                }
            }
            return await Task.FromResult(true);
        }
        #endregion  End of Backup Khatian Informations

        private async Task<bool> RetriveUserKhatianPermissionInfo()
        {
            try
            {
                foreach (var item in this.MapSheetInfoList1)
                    item.mapref = "Active";

                this.UserKhatList1.Clear();
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                if (this.autoMouzaSearch.SelectedValue == null)
                    return await Task.FromResult(false);
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
                List<CustomViewClasses.AreaListViewItem> mouzaStat1 = this.MouzaAreaList.FindAll(x => x.unitcod == unitcod1).ToList();
                if (mouzaStat1.Count <= 0)
                    return await Task.FromResult(false);

                this.MouzaEntryStatus = mouzaStat1[0].ursstatus.Trim();//"চলমান" // "খসড়া প্রকাশনা সম্পাদিত";
                this.IsEntryEditBlockd = (this.MouzaEntryStatus.Contains("চলমান") ? false : true);// "খসড়া প্রকাশনা সম্পাদিত") true;

                if (this.MouzaEntryStatus == "খসড়া প্রকাশনা সম্পাদিত" && (this.EntryEditStep1 == 3 || this.EntryEditStep1 == 4)) // Added on 03-Apr-2021
                    this.IsEntryEditBlockd = false;

                var pap1 = this.uimLinf1.SetParamShowUserKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _khtstatus1: khtstatus1, _userid1: this.usrid1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);
                this.UserKhatList1 = CustomFunctions.JsonStringToList<CustomViewClasses.UserKhatListViewItem>(JsonDs1a, "Table");

                DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
                this.cmbUsrKhat.ItemsSource = this.UserKhatList1;
                if (this.UserKhatList1.Count == 0)
                    return await Task.FromResult(false); ;

                if (ds1.Tables[1].Rows.Count == 0)
                    return await Task.FromResult(false); ;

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
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-19a: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                                                MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }

        private async void btnKhatListNav_Click(object sender, RoutedEventArgs e)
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

                //this.OrderItemList.Add(new vmEntryFrontDesk1.OrderItem()   newold = "NewRow"
                if (ActtionName == "btnKhatListDelete")
                {
                    string rsnum1 = item1.rsnum;
                    string unitcod1 = item1.unitcod;
                    string khatnum1 = item1.khtnum.Trim();
                    string khatnum1b = item1.khtnumb.Trim();
                    string khtstatus1 = item1.khtstatus.Trim();
                    // "Are you confirm to delete item\n" + this.KhatianTransList1[index1].khtnumb.Trim() + ". "
                    MessageBoxResult msgresult = Xceed.Wpf.Toolkit.MessageBox.Show("আপনি কি খতিয়ান নং - " + khatnum1b + " স্থায়ীভাবে মুছে ফেলতে চান?",
                                        CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
                    if (msgresult != MessageBoxResult.Yes)
                        return;

                    // Start Backup of Old Information
                    string bkpref1 = CustomBaseInfo.SignedInUserList[0].signinnam.Trim() + " : " + this.ZilaThanaMouzaName1 + " -এর " + khtstatus1 + " খতিয়ান নম্বর - "
                        + khatnum1b + " -এর সমুদয় তথ্য মুছে ফেলা হয়েছে";
                    var pap1b = this.uimLinf1.SetParamForBackupKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                            _khtnum1: khatnum1, _bkpref1: bkpref1, _usrid1: this.usrid1, _sealid1: this.sealid1, _sealdes1: this.sealdes1, _usrses1: this.usrses1, _termid1: this.termid1);
                    string JsonDs1b = await WpfProcessClass.GetDlrsAppJsonData(pap1b);

                    // End of Backup

                    var pap1 = this.uimLinf1.SetParamForDeleteKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                            _khtnum1: khatnum1, _usrid1: this.usrid1, _sealid1: this.sealid1, _sealdes1: this.sealdes1, _usrses1: this.usrses1, _termid1: this.termid1);
                    string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                    if (JsonDs1a == null)
                    {
                        Xceed.Wpf.Toolkit.MessageBox.Show("বিশেষ কারনে " + khatnum1b + " নং খতিয়ানটি মুছা সম্ভব হচ্ছে না।\nঅনুগ্রহ করে সিস্টেম অ্যাডমিনের সহায়তা নিন। ধন্যবাদ।",
                            CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                        return;
                    }
                    this.dgvKhatList.ItemsSource = null;
                    this.KhatianTransList1.RemoveAt(index1);

                    this.dgvKhatList.ItemsSource = this.KhatianTransList1;

                    if (this.KhatianTransList1.Count > 0)
                    {
                        this.dgvKhatList.SelectedIndex = (this.KhatianTransList1.Count <= index1 ? this.KhatianTransList1.Count - 1 : index1);
                        this.dgvKhatList.Focus();
                    }
                    string specialAddEdit = (this.chkSpecialEdit.IsChecked == true ? "প্রকাশনা স্তরে বিশেষ সংশোধন - " : "");
                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        await WpfProcessClass.UpdateUserLogInfo(logref1: specialAddEdit + this.ZilaThanaMouzaName1 + " -এর " + khtstatus1 + " খতিয়ান নম্বর - "
                            + khatnum1b + " -এর সমুদয় তথ্য মুছে ফেলা হয়েছে।", logtype1: "ZONELOG");  // Message Log Entry
                    return;
                }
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
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-18F: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }
        private void CmbUsrKhat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.cmbUsrKhat.SelectedItem == null)
                return;

            CustomViewClasses.UserKhatListViewItem item1 = (CustomViewClasses.UserKhatListViewItem)this.cmbUsrKhat.SelectedItem;
            this.txtKhtNum.Text = item1.khtnumb.Trim();
            this.txtKhtNum.Tag = item1.khtnume.Trim();
        }

        private async void BtnReasignKhat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.cmbLanTypeFilter.SelectedIndex = 0;
                this.cmbKhatStatusFilter.SelectedIndex = 0;
                this.BtnFilterList_Click(null, null);

                MessageBoxResult msgresult = Xceed.Wpf.Toolkit.MessageBox.Show("খসড়া প্রকাশনা সম্পাদনে আপনি কি নিশ্চিত?",
                                          CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
                if (msgresult != MessageBoxResult.Yes)
                    return;

                //this.ZilaThanaMouzaName1 = "জেলা : " + this.autoDistSearch.Text.Trim() + ", উপজেলা/থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর খসড়া প্রকাশনা সম্পাদনের কার্যক্রম শুরু।", logtype1: "ZONELOG");  // Message Log Entry

                List<CustomReportClasses.RptKhatianList1> newKhtTransList1 = new List<CustomReportClasses.RptKhatianList1>();
                List<CustomReportClasses.RptKhatianList1> ownKhatlist1 = this.KhatianTransList1.FindAll(x => x.ltcode != "02").OrderBy(y => y.ownname).ToList();

                // Blocked on 22-Oct-2019 -- Hafiz
                //List<CustomReportClasses.RptKhatianList1> govKhatlist1 = this.KhatianTransList1.FindAll(x => x.ltcode == "02" && !(x.khtnum.Trim() == "1" || x.khtnum.Trim() == "1/1")).OrderBy(y => y.ownname).ToList();
                // Blocked on 22-Oct-2019 -- Hafiz
                //int newkhat1 = 2;
                //foreach (CustomReportClasses.RptKhatianList1 gitem in govKhatlist1)
                //{
                //    newKhtTransList1.Add(new CustomReportClasses.RptKhatianList1() { khtnum = newkhat1.ToString().Trim(), ekhtnum = gitem.khtnum.Trim() });
                //    newkhat1++;
                //}

                List<CustomReportClasses.RptKhatianList1> govKhatlist1 = this.KhatianTransList1.FindAll(x => x.ltcode == "02").ToList();

                int newkhat1 = int.Parse("0" + CustomFunctions.UnicodeNumBan2Eng(this.txtLinkKhtNum.Text.Trim()));
                var lstErr = this.KhatianTransList1.FindAll(x => x.ltcode == "02" && x.khtnum.Trim() == newkhat1.ToString()).ToList();
                if (newkhat1 == 0 || lstErr.Count > 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।",
                        CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }

                foreach (CustomReportClasses.RptKhatianList1 oitem in ownKhatlist1)
                {
                    string newkhat2 = newkhat1.ToString().Trim();
                    var lsterr2 = govKhatlist1.FindAll(x => x.khtnum.Trim() == newkhat2);
                    if (lsterr2.Count > 0)
                    {
                        Xceed.Wpf.Toolkit.MessageBox.Show(CustomFunctions.UnicodeNumEng2Ban(newkhat2)
                            + " নং বর্তমান খতিয়ানের তথ্য বিভ্রাটের কারনে সংরক্ষণ করা যাচ্ছে না।\nতথ্যাদি পরিক্ষা ও সংশোধন করে পুনরায় চেষ্টা করুন, ধন্যবাদ।",
                            CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                        return;
                    }
                    newKhtTransList1.Add(new CustomReportClasses.RptKhatianList1() { khtnum = newkhat2, ekhtnum = oitem.khtnum.Trim() });
                    newkhat1++;
                }

                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                if (unitcod1.Length == 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                             MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }
                var pap1 = this.uimLinf1.SetParamForReassignPrimaryKhatianNum(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1,
                    _unitcod1: unitcod1, _newKhtTransList1: newKhtTransList1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return;


                if (CustomBaseInfo.DatabaseErrorInfoList.Count > 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("তথ্য বিভ্রাটের কারনে সংরক্ষণ করা যাচ্ছে না।\nতথ্যাদি পরিক্ষা ও সংশোধন করে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle,
                         MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }
                this.ChkPrevKhatList_Click(this.chkPrevKhatList, null);

                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর খসড়া প্রকাশনা সম্পাদনের কার্যক্রম শেষ।", logtype1: "ZONELOG");  // Message Log Entry

                Xceed.Wpf.Toolkit.MessageBox.Show("তথ্য সঠিকভাবে সংরক্ষণ করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("তথ্য সংরক্ষণ প্রক্রিয়া সম্পন্ন হয় নাই। পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private void ChkAlldgvKhatList_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.dgvKhatList.ItemsSource = null;
                int MarkVal1 = (((System.Windows.Controls.CheckBox)sender).IsChecked == true ? 1 : 0);
                int minVal1 = 0;
                int maxVal1 = 0;
                if (this.iuSlFrom.Value != null)
                    minVal1 = (int)this.iuSlFrom.Value;

                if (this.iuSlTo.Value != null)
                    maxVal1 = (int)this.iuSlTo.Value;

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
            catch (Exception exp)
            {
                return;
            }
        }

        private async void BtnKhatLink_Click(object sender, RoutedEventArgs e)
        {
            string pkhtnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtLinkKhtNum.Text.Trim());
            var khatLinkList1 = this.KhatianTransList1.FindAll(x => x.mark1 > 0).ToList();
            if (pkhtnum1.Length == 0 || khatLinkList1.Count == 0)
                return;

            this.dgvKhatList.ItemsSource = null;
            this.KhatianTransList1.Clear();
            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = "";
            if (this.autoMouzaSearch.SelectedValue != null)
                unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            if (unitcod1.Length == 0)
                return;

            string addRemoveLink1 = (((System.Windows.Controls.Button)sender).Name == "btnRemoveKhatLink" ? "REMOVELINK" : "ADDLINK");
            var pap1 = this.uimLinf1.SetParamForUpdateKhatianLinks(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1,
                _pkhtnum1: pkhtnum1, _khatLinkList1: khatLinkList1, _addRemoveLink1: addRemoveLink1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            this.BtnFilterList_Click(null, null);
        }

        private async void BtnReplaceKhatNum_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string khtnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtExistKhtNum.Text.Trim());
                string khtnum2 = CustomFunctions.UnicodeNumBan2Eng(this.txtRenamedKhtNum.Text.Trim());

                if (khtnum1.Length == 0 || khtnum2.Length == 0)
                    return;

                //this.dgvKhatList.ItemsSource = null;
                this.KhatianTransList1.Clear();
                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = "";
                if (this.autoMouzaSearch.SelectedValue != null)
                    unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();

                if (unitcod1.Length == 0)
                    return;

                var pap1 = this.uimLinf1.SetParamForReplaceKhatianNumber(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _khtnum1: khtnum1, _khtnum2: khtnum2);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return;
                if (CustomBaseInfo.DatabaseErrorInfoList.Count > 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                         MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }

                this.BtnFilterList_Click(null, null);
                this.dgvKhatList.ItemsSource = null;
                var item1 = this.KhatianTransList1.FindAll(x => x.khtnum == khtnum2);
                int index1 = -1;
                if (item1.Count > 0)
                    index1 = this.KhatianTransList1.IndexOf(item1[0]);

                if (index1 >= 0)
                {
                    this.dgvKhatList.ItemsSource = this.KhatianTransList1;
                    this.dgvKhatList.SelectedIndex = index1;
                    CustomReportClasses.RptKhatianList1 item21 = (CustomReportClasses.RptKhatianList1)this.dgvKhatList.Items[index1];
                    this.dgvKhatList.ScrollIntoView(item21);
                }
                this.txtExistKhtNum.Text = "";
                this.txtRenamedKhtNum.Text = "";
                Xceed.Wpf.Toolkit.MessageBox.Show("খতিয়ান নম্বর পরিবর্তন সম্পন্ন হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(exp.Message.Trim(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private void CmbKhatStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.cmbKhatStatusFilter.Foreground = ((ComboBoxItem)this.cmbKhatStatusFilter.SelectedItem).Foreground;
        }

        private async void btnFinalPubKhat_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // code started from here -- Hafiz 23-Jan-2020 at 2:53 AM
                this.cmbLanTypeFilter.SelectedIndex = 0;
                this.cmbKhatStatusFilter.SelectedIndex = 0;

                //this.BtnFilterList_Click(null, null);

                var newList1 = this.KhatianTransList1.FindAll(x => x.mark1 == 1 && x.khtstatus == "চূড়ান্ত প্রকাশনা স্তর").ToList();

                if (newList1.Count == 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("চূড়ান্ত প্রকাশনার জন্য পর্যাপ্ত তথ্য পাওয়া যায় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle,
                            MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }

                MessageBoxResult msgresult = Xceed.Wpf.Toolkit.MessageBox.Show("চূড়ান্ত প্রকাশনা সম্পাদনে আপনি কি নিশ্চিত?",
                                          CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
                if (msgresult != MessageBoxResult.Yes)
                    return;

                //this.ZilaThanaMouzaName1 = "জেলা : " + this.autoDistSearch.Text.Trim() + ", উপজেলা/থানা : " + this.autoThanaSearch.Text.Trim() + ", মৌজা : " + this.autoMouzaSearch.Text.Trim();

                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর চূড়ান্ত প্রকাশনা সম্পাদনের কার্যক্রম শুরু।", logtype1: "ZONELOG");  // Message Log Entry

                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                if (unitcod1.Length == 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                             MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }
                var pap1 = this.uimLinf1.SetParamForKhatianFinalPublication(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1, _unitcod1: unitcod1, _KhatList1: newList1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                if (JsonDs1a == null)
                {
                    if (CustomBaseInfo.DatabaseErrorInfoList.Count > 0)
                        Xceed.Wpf.Toolkit.MessageBox.Show("তথ্য বিভ্রাটের কারনে সংরক্ষণ করা যাচ্ছে না।\nতথ্যাদি পরিক্ষা ও সংশোধন করে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle,
                             MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                    return;
                }
                this.ChkPrevKhatList_Click(this.chkPrevKhatList, null);

                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর এই পর্যায়ের আংশিক চূড়ান্ত প্রকাশনা সম্পাদনের কার্যক্রম সম্পন্ন ।", logtype1: "ZONELOG");  // Message Log Entry

                Xceed.Wpf.Toolkit.MessageBox.Show("তথ্য সঠিকভাবে সংরক্ষণ করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("তথ্য সংরক্ষণ প্রক্রিয়া সম্পন্ন হয় নাই। পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        //private List<CustomReportClasses.RptKhatianList1> LevelChKhatTrnList1 = null; // Level Changed Khatian List
        private async void btnMarkLevelChange_Click(object sender, RoutedEventArgs e)
        {
            if (this.BwIsStarted)
                return;

            System.Windows.Controls.Button btn1 = (System.Windows.Controls.Button)sender;

            List<CustomReportClasses.RptKhatianList1> list1a = null;
            string _status1 = "xxxxxxxxxx", _status2 = "yyyyyyyyyy";

            switch (btn1.Name)
            {
                case "btnMarkBujharat2Tasdik":
                    _status1 = "বুঝারত স্তর";
                    _status2 = "তসদিক স্তর";
                    break;
                case "btnMarkTasdik2Draft":
                    _status1 = "তসদিক স্তর";
                    _status2 = "খসড়া প্রকাশনা স্তর";
                    break;
                case "btnMarkDraft2Final":
                    _status1 = "খসড়া প্রকাশনা সম্পাদিত";
                    _status2 = "চূড়ান্ত প্রকাশনা স্তর";
                    break;
                case "btnMarkDraft2Apatti":
                    _status1 = "খসড়া প্রকাশনা সম্পাদিত";
                    _status2 = "আপত্তি স্তর";
                    break;
                case "btnMarkApatti2Apeal":
                    _status1 = "আপত্তি স্তর";
                    _status2 = "আপিল স্তর";
                    break;
                case "btnMarkApatti2FinVerify": // New Add - June -2023
                    _status1 = "আপত্তি স্তর";
                    _status2 = "চূড়ান্ত যাঁচ স্তর";
                    break;
                case "btnMarkApatti2Final":
                    _status1 = "আপত্তি স্তর";
                    _status2 = "চূড়ান্ত প্রকাশনা স্তর";
                    break;
                case "btnMarkApeal2FinVerify": // New Add - June -2023
                    _status1 = "আপিল স্তর";
                    _status2 = "চূড়ান্ত যাঁচ স্তর";
                    break;
                case "btnMarkApeal2Final":
                    _status1 = "আপিল স্তর";
                    _status2 = "চূড়ান্ত প্রকাশনা স্তর";
                    break;
                case "btnMarkFinVerify2Final": // New Add - June -2023
                    _status1 = "চূড়ান্ত যাঁচ স্তর";
                    _status2 = "চূড়ান্ত প্রকাশনা স্তর";
                    break;
            }
            // চূড়ান্ত যাঁচ স্তর
            list1a = await this.ValidKhatList(_status1, _status2);
            if (list1a == null)
                return;

            this.GridProgressBar.Visibility = Visibility.Visible;
            //this.txtbBwTitle1.Text = "\"খসড়া প্রকাশনা সম্পাদিত\" থেকে \"চূড়ান্ত প্রকাশনা স্তর\" -এ সংরক্ষণ প্রক্রিয়া।";
            this.txtbBwTitle1.Text = "\"" + _status1 + "\" থেকে \"" + _status2 + "\" -এ সংরক্ষণ প্রক্রিয়া।";
            this.SelectedRsNum1 = this.cmbRSNum.SelectedValue.ToString();
            this.SelectedUnitCode1 = this.autoMouzaSearch.SelectedValue.ToString();
            this.SelectedKhtStatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();

            if (!this.BwIsStarted)
            {
                this.BwIsStarted = true;
                switch (btn1.Name)
                {
                    case "btnMarkBujharat2Tasdik":
                        this.bgWorker1.DoWork += new DoWorkEventHandler(bgWorker_DoWork_Bujharat2Tasdik);
                        break;
                    case "btnMarkTasdik2Draft":
                        this.bgWorker1.DoWork += new DoWorkEventHandler(bgWorker_DoWork_Tasdik2Draft);
                        break;
                    case "btnMarkDraft2Final":
                        this.bgWorker1.DoWork += new DoWorkEventHandler(bgWorker_DoWork_Draft2Final);
                        break;
                    case "btnMarkDraft2Apatti":
                        this.bgWorker1.DoWork += new DoWorkEventHandler(bgWorker_DoWork_Draft2Apatti);
                        break;
                    case "btnMarkApatti2Apeal":
                        this.bgWorker1.DoWork += new DoWorkEventHandler(bgWorker_DoWork_Apatti2Apeal);
                        //await DoWork_Apatti2Apeal();
                        break;
                    case "btnMarkApatti2FinVerify":
                        this.bgWorker1.DoWork += new DoWorkEventHandler(bgWorker_DoWork_Apatti2FinVerify);
                        break;
                    case "btnMarkApatti2Final":
                        this.bgWorker1.DoWork += new DoWorkEventHandler(bgWorker_DoWork_Apatti2Final);
                        break;
                    case "btnMarkApeal2FinVerify":
                        this.bgWorker1.DoWork += new DoWorkEventHandler(bgWorker_DoWork_Apeal2FinVerify);
                        break;
                    case "btnMarkApeal2Final":
                        this.bgWorker1.DoWork += new DoWorkEventHandler(bgWorker_DoWork_Apeal2Final);
                        break;
                    case "btnMarkFinVerify2Final":
                        this.bgWorker1.DoWork += new DoWorkEventHandler(bgWorker_DoWork_FinVerify2Final);
                        break;
                }

                //this.bgWorker1.ProgressChanged += new ProgressChangedEventHandler(bgWorker1_ProgressChanged);
                //this.bgWorker1.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bgWorker1_RunWorkerCompleted);

                if (this.bgWorker1.IsBusy != true)
                {
                    this.bgWorker1.RunWorkerAsync();
                }
            }
        }

        private async Task<List<CustomReportClasses.RptKhatianList1>> ValidKhatList(string _khtstatusFrom = "XXXXXXXXXXXX", string _khtstatusTo = "YYYYYYYYYY")
        {
            var list1a = this.KhatianTransList1.FindAll(x => x.mark1 == 1 && x.khtstatus == _khtstatusFrom);
            List<CustomReportClasses.RptKhatianList1> list1b = null;
            // "বুঝারত স্তর"  "তসদিক স্তর"  "খসড়া প্রকাশনা সম্পাদিত" "আপত্তি স্তর"  "আপিল স্তর"   "চূড়ান্ত যাঁচ স্তর"  "চূড়ান্ত প্রকাশনা স্তর"     
            if (list1a.Count == 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(_khtstatusFrom + " সম্পাদনের পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।",
                    CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(list1b);
            }
            MessageBoxResult msgresult = Xceed.Wpf.Toolkit.MessageBox.Show(_khtstatusTo + " -এ সংরক্ষণ প্রক্রিয়া সম্পাদনে আপনি কি নিশ্চিত?",
                                      CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
            if (msgresult != MessageBoxResult.Yes)
                return await Task.FromResult(list1b);

            return await Task.FromResult(list1a);
        }
        private async void bgWorker_DoWork_Bujharat2Tasdik(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;

            string rsnum1 = this.SelectedRsNum1;       // this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.SelectedUnitCode1;  // this.autoMouzaSearch.SelectedValue.ToString();

            if (this.EntryEditStep1 != 0) // "বুঝারত স্তর"
                return;

            string khtstatus1 = "তসদিক স্তর";
            string khtstatus2 = "বুঝারত স্তর";

            var list1 = this.KhatianTransList1.FindAll(x => x.mark1 == 1 && x.khtstatus.Trim() == khtstatus2).ToList();
            int k = 1, n = list1.Count;
            foreach (var item1 in list1)
            {
                this._pauseEvent.WaitOne(Timeout.Infinite);
                if (this._shutdownEvent.WaitOne(0))
                    break;

                if ((worker.CancellationPending == true))
                {
                    e.Cancel = true;
                    break;
                }
                else
                {
                    string khatnum1 = item1.khtnum.Trim();// CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                    string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);

                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        Task.Run(() => WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + khtstatus2 + " খতিয়ান নম্বর - "
                                                         + khatnum1b + " -এর তথ্য সরাসরি " + khtstatus1 + "-এ সঠিকভাবে সাবমিট করা হয়েছে।", logtype1: "ZONELOG")).Wait();  // Message Log Entry
                                                                                                                                             //+ khatnum1b + " -এর তথ্য সরাসরি চূড়ান্ত প্রকাশনা স্তর-এ সঠিকভাবে সাবমিট করা হয়েছে।");  // Message Log Entry

                    bool updateSucceed = Task.Run(() => this.FinalKhatianUpdate(rsnum1a: rsnum1, unitcod1a: unitcod1, khatnum1a: khatnum1, khtstatus1a: khtstatus2, khtstatus1n: khtstatus2)).Result;
                    var item2 = this.KhatianTransList1.FindAll(x => x.slnum.Trim() == item1.slnum.Trim());
                    //   khtstatus2 = (updateSucceed ? khtstatus1 : khtstatus2);
                    item2[0].khtstatus = (updateSucceed ? khtstatus1 : item2[0].khtstatus); //khtstatus1;
                    item2[0].khtstatus_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatus)).Result;
                    item2[0].khtstatusp = (updateSucceed ? khtstatus2 : item2[0].khtstatusp);
                    item2[0].khtstatusp_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatusp)).Result;
                    item2[0].mark1 = 0;
                    // Report progress to UI
                    int progressPercent = (100 * k) / n;
                    worker.ReportProgress(progressPercent);

                    Thread.Sleep(500); // Simulate time delay
                    k++;
                }
                e.Result = "Process completed"; // Any value
            }
        }

        private async void bgWorker_DoWork_Tasdik2Draft(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;

            string rsnum1 = this.SelectedRsNum1;       // this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.SelectedUnitCode1;  // this.autoMouzaSearch.SelectedValue.ToString();

            if (this.EntryEditStep1 != 1) // "তসদিক স্তর"
                return;

            string khtstatus1 = "খসড়া প্রকাশনা স্তর";
            string khtstatus2 = "তসদিক স্তর";

            var list1 = this.KhatianTransList1.FindAll(x => x.mark1 == 1 && x.khtstatus.Trim() == khtstatus2).ToList();
            int k = 1, n = list1.Count;
            foreach (var item1 in list1)
            {
                this._pauseEvent.WaitOne(Timeout.Infinite);
                if (this._shutdownEvent.WaitOne(0))
                    break;

                if ((worker.CancellationPending == true))
                {
                    e.Cancel = true;
                    break;
                }
                else
                {
                    string khatnum1 = item1.khtnum.Trim();// CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                    string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);

                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        Task.Run(() => WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + khtstatus2 + " খতিয়ান নম্বর - "
                                                        + khatnum1b + " -এর তথ্য সরাসরি " + khtstatus1 + "-এ সঠিকভাবে সাবমিট করা হয়েছে।", logtype1: "ZONELOG")).Wait();  // Message Log Entry
                                                                                                                                            //+ khatnum1b + " -এর তথ্য সরাসরি চূড়ান্ত প্রকাশনা স্তর-এ সঠিকভাবে সাবমিট করা হয়েছে।");  // Message Log Entry

                    bool updateSucceed = Task.Run(() => this.FinalKhatianUpdate(rsnum1a: rsnum1, unitcod1a: unitcod1, khatnum1a: khatnum1, khtstatus1a: khtstatus2, khtstatus1n: khtstatus2)).Result;
                    var item2 = this.KhatianTransList1.FindAll(x => x.slnum.Trim() == item1.slnum.Trim());
                    item2[0].khtstatus = (updateSucceed ? khtstatus1 : item2[0].khtstatus); //khtstatus1;
                    item2[0].khtstatus_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatus)).Result;
                    item2[0].khtstatusp = (updateSucceed ? khtstatus2 : item2[0].khtstatusp);
                    item2[0].khtstatusp_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatusp)).Result;
                    item2[0].mark1 = 0;
                    // Report progress to UI
                    int progressPercent = (100 * k) / n;
                    worker.ReportProgress(progressPercent);

                    Thread.Sleep(500); // Simulate time delay
                    k++;
                }
                e.Result = "Process completed"; // Any value
            }
        }

        private async void bgWorker_DoWork_Draft2Apatti(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;

            string rsnum1 = this.SelectedRsNum1;       // this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.SelectedUnitCode1;  // this.autoMouzaSearch.SelectedValue.ToString();

            if (this.EntryEditStep1 != 3) // "আপত্তি স্তর"
                return;

            string khtstatus1 = "আপত্তি স্তর";
            string khtstatus2 = "খসড়া প্রকাশনা সম্পাদিত";
            var list1 = this.KhatianTransList1.FindAll(x => x.mark1 == 1 && x.khtstatus.Trim() == khtstatus2).ToList();
            int k = 1, n = list1.Count;
            foreach (var item1 in list1)
            {
                this._pauseEvent.WaitOne(Timeout.Infinite);
                if (this._shutdownEvent.WaitOne(0))
                    break;

                if ((worker.CancellationPending == true))
                {
                    e.Cancel = true;
                    break;
                }
                else
                {
                    string khatnum1 = item1.khtnum.Trim();// CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                    string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);
                   
                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        Task.Run(() => WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + khtstatus2 + " খতিয়ান নম্বর - "
                            + khatnum1b + " -এর তথ্য সরাসরি " + khtstatus1 + "-এ সঠিকভাবে সাবমিট করা হয়েছে।", logtype1: "ZONELOG")).Wait(); 
                    // Message Log Entry
                    //+ khatnum1b + " -এর তথ্য সরাসরি চূড়ান্ত প্রকাশনা স্তর-এ সঠিকভাবে সাবমিট করা হয়েছে।");  // Message Log Entry
                  
                    bool updateSucceed = Task.Run(() => this.FinalKhatianUpdate(rsnum1a: rsnum1, unitcod1a: unitcod1, khatnum1a: khatnum1, khtstatus1a: khtstatus2, khtstatus1n: khtstatus1)).Result;
                    var item2 = this.KhatianTransList1.FindAll(x => x.slnum.Trim() == item1.slnum.Trim());
                    item2[0].khtstatus = (updateSucceed ? khtstatus1 : item2[0].khtstatus); //khtstatus1;
                    item2[0].khtstatus_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatus)).Result;
                    item2[0].khtstatusp = (updateSucceed ? khtstatus2 : item2[0].khtstatusp);
                    item2[0].khtstatusp_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatusp)).Result;
                    item2[0].mark1 = 0;
                    // Report progress to UI
                    int progressPercent = (100 * k) / n;
                    worker.ReportProgress(progressPercent);

                    Thread.Sleep(500); // Simulate time delay
                    k++;
                }
                e.Result = "Process completed"; // Any value
            }
        }

        private async void bgWorker_DoWork_Draft2Final(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;

            string rsnum1 = this.SelectedRsNum1;       // this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.SelectedUnitCode1;  // this.autoMouzaSearch.SelectedValue.ToString();

            if (this.EntryEditStep1 != 6) // "চূড়ান্ত প্রকাশনা স্তর"
                return;

            string khtstatus1 = "চূড়ান্ত প্রকাশনা স্তর";
            string khtstatus2 = "খসড়া প্রকাশনা সম্পাদিত";
            var list1 = this.KhatianTransList1.FindAll(x => x.mark1 == 1 && x.khtstatus.Trim() == khtstatus2).ToList();
            int k = 1, n = list1.Count;
            foreach (var item1 in list1)
            {
                this._pauseEvent.WaitOne(Timeout.Infinite);
                if (this._shutdownEvent.WaitOne(0))
                    break;

                if ((worker.CancellationPending == true))
                {
                    e.Cancel = true;
                    break;
                }
                else
                {
                    string khatnum1 = item1.khtnum.Trim();// CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                    string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);

                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        Task.Run(() => WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + khtstatus2 + " খতিয়ান নম্বর - "
                             + khatnum1b + " -এর তথ্য সরাসরি " + khtstatus1 + "-এ সঠিকভাবে সাবমিট করা হয়েছে।", logtype1: "ZONELOG")).Wait();  // Message Log Entry

                    //+ khatnum1b + " -এর তথ্য সরাসরি চূড়ান্ত প্রকাশনা স্তর-এ সঠিকভাবে সাবমিট করা হয়েছে।");  // Message Log Entry

                    bool updateSucceed = Task.Run(() => this.FinalKhatianUpdate(rsnum1a: rsnum1, unitcod1a: unitcod1, khatnum1a: khatnum1, khtstatus1a: khtstatus2, khtstatus1n: khtstatus2)).Result;
                    var item2 = this.KhatianTransList1.FindAll(x => x.slnum.Trim() == item1.slnum.Trim());
                    item2[0].khtstatus = (updateSucceed ? khtstatus1 : item2[0].khtstatus); //khtstatus1;
                    item2[0].khtstatus_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatus)).Result;
                    item2[0].khtstatusp = (updateSucceed ? khtstatus2 : item2[0].khtstatusp);
                    item2[0].khtstatusp_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatusp)).Result;
                    item2[0].mark1 = 0;
                    // Report progress to UI
                    int progressPercent = (100 * k) / n;
                    worker.ReportProgress(progressPercent);

                    Thread.Sleep(500); // Simulate time delay
                    k++;
                }
                e.Result = "Process completed"; // Any value
            }
        }

        private async void bgWorker_DoWork_Apatti2Apeal(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;

            string rsnum1 = this.SelectedRsNum1;       // this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.SelectedUnitCode1;  // this.autoMouzaSearch.SelectedValue.ToString();


            if (this.EntryEditStep1 != 3)
                return;

            string khtstatus1 = "আপিল স্তর";
            string khtstatus2 = "আপত্তি স্তর";

            var list1 = this.KhatianTransList1.FindAll(x => x.mark1 == 1 && x.khtstatus.Trim() == khtstatus2).ToList();
            int k = 1, n = list1.Count;
            foreach (var item1 in list1)
            {
                this._pauseEvent.WaitOne(Timeout.Infinite);
                if (this._shutdownEvent.WaitOne(0))
                    break;

                if ((worker.CancellationPending == true))
                {
                    e.Cancel = true;
                    break;
                }
                else
                {
                    string khatnum1 = item1.khtnum.Trim();// CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                    string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);

                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        Task.Run(() => WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + khtstatus2 + " খতিয়ান নম্বর - "
                                                        + khatnum1b + " -এর তথ্য সরাসরি " + khtstatus1 + "-এ সঠিকভাবে সাবমিট করা হয়েছে।", logtype1: "ZONELOG")).Wait();  // Message Log Entry
                                                                                                                                            //+ khatnum1b + " -এর তথ্য সরাসরি চূড়ান্ত প্রকাশনা স্তর-এ সঠিকভাবে সাবমিট করা হয়েছে।");  // Message Log Entry

                    bool updateSucceed = Task.Run(() => this.FinalKhatianUpdate(rsnum1a: rsnum1, unitcod1a: unitcod1, khatnum1a: khatnum1, khtstatus1a: khtstatus2, khtstatus1n: khtstatus2)).Result;
                    var item2 = this.KhatianTransList1.FindAll(x => x.slnum.Trim() == item1.slnum.Trim());
                    item2[0].khtstatus = (updateSucceed ? khtstatus1 : item2[0].khtstatus); //khtstatus1;
                    item2[0].khtstatus_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatus)).Result;
                    item2[0].khtstatusp = (updateSucceed ? khtstatus2 : item2[0].khtstatusp);
                    item2[0].khtstatusp_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatusp)).Result;
                    item2[0].mark1 = 0;
                    // Report progress to UI
                    int progressPercent = (100 * k) / n;
                    worker.ReportProgress(progressPercent);

                    Thread.Sleep(500); // Simulate time delay
                    k++;
                }
                e.Result = "Process completed"; // Any value
            }
        }

        private async void bgWorker_DoWork_Apatti2FinVerify(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;

            string rsnum1 = this.SelectedRsNum1;       // this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.SelectedUnitCode1;  // this.autoMouzaSearch.SelectedValue.ToString();

            if (this.EntryEditStep1 != 5)
                return;

            string khtstatus1 = "চূড়ান্ত যাঁচ স্তর";
            string khtstatus2 = "আপত্তি স্তর";

            var list1 = this.KhatianTransList1.FindAll(x => x.mark1 == 1 && x.khtstatus.Trim() == khtstatus2).ToList();
            int k = 1, n = list1.Count;
            foreach (var item1 in list1)
            {
                this._pauseEvent.WaitOne(Timeout.Infinite);
                if (this._shutdownEvent.WaitOne(0))
                    break;

                if ((worker.CancellationPending == true))
                {
                    e.Cancel = true;
                    break;
                }
                else
                {
                    string khatnum1 = item1.khtnum.Trim();// CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                    string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);

                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        Task.Run(() => WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + khtstatus2 + " খতিয়ান নম্বর - "
                                                        + khatnum1b + " -এর তথ্য সরাসরি " + khtstatus1 + "-এ সঠিকভাবে সাবমিট করা হয়েছে।", logtype1: "ZONELOG")).Wait();  // Message Log Entry
                                                                                                                                            //+ khatnum1b + " -এর তথ্য সরাসরি চূড়ান্ত প্রকাশনা স্তর-এ সঠিকভাবে সাবমিট করা হয়েছে।");  // Message Log Entry

                    bool updateSucceed = Task.Run(() => this.FinalKhatianUpdate(rsnum1a: rsnum1, unitcod1a: unitcod1, khatnum1a: khatnum1, khtstatus1a: khtstatus2, khtstatus1n: khtstatus2)).Result;
                    var item2 = this.KhatianTransList1.FindAll(x => x.slnum.Trim() == item1.slnum.Trim());
                    item2[0].khtstatus = (updateSucceed ? khtstatus1 : item2[0].khtstatus); //khtstatus1;
                    item2[0].khtstatus_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatus)).Result;
                    item2[0].khtstatusp = (updateSucceed ? khtstatus2 : item2[0].khtstatusp);
                    item2[0].khtstatusp_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatusp)).Result;
                    item2[0].mark1 = 0;
                    // Report progress to UI
                    int progressPercent = (100 * k) / n;
                    worker.ReportProgress(progressPercent);

                    Thread.Sleep(500); // Simulate time delay
                    k++;
                }
                e.Result = "Process completed"; // Any value
            }
        }

        private async void bgWorker_DoWork_Apatti2Final(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;

            string rsnum1 = this.SelectedRsNum1;       // this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.SelectedUnitCode1;  // this.autoMouzaSearch.SelectedValue.ToString();

            if (this.EntryEditStep1 != 6)// "চূড়ান্ত প্রকাশনা স্তর"
                return;

            string khtstatus1 = "চূড়ান্ত প্রকাশনা স্তর";
            string khtstatus2 = "আপত্তি স্তর";

            var list1 = this.KhatianTransList1.FindAll(x => x.mark1 == 1 && x.khtstatus.Trim() == khtstatus2).ToList();
            int k = 1, n = list1.Count;
            foreach (var item1 in list1)
            {
                this._pauseEvent.WaitOne(Timeout.Infinite);
                if (this._shutdownEvent.WaitOne(0))
                    break;

                if ((worker.CancellationPending == true))
                {
                    e.Cancel = true;
                    break;
                }
                else
                {
                    string khatnum1 = item1.khtnum.Trim();// CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                    string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);

                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        Task.Run(() => WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + khtstatus2 + " খতিয়ান নম্বর - "
                                                        + khatnum1b + " -এর তথ্য সরাসরি " + khtstatus1 + "-এ সঠিকভাবে সাবমিট করা হয়েছে।", logtype1: "ZONELOG")).Wait();  // Message Log Entry
                                                                                                                                            //+ khatnum1b + " -এর তথ্য সরাসরি চূড়ান্ত প্রকাশনা স্তর-এ সঠিকভাবে সাবমিট করা হয়েছে।");  // Message Log Entry

                    bool updateSucceed = Task.Run(() => this.FinalKhatianUpdate(rsnum1a: rsnum1, unitcod1a: unitcod1, khatnum1a: khatnum1, khtstatus1a: khtstatus2, khtstatus1n: khtstatus2)).Result;
                    var item2 = this.KhatianTransList1.FindAll(x => x.slnum.Trim() == item1.slnum.Trim());
                    item2[0].khtstatus = (updateSucceed ? khtstatus1 : item2[0].khtstatus); //khtstatus1;
                    item2[0].khtstatus_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatus)).Result;
                    item2[0].khtstatusp = (updateSucceed ? khtstatus2 : item2[0].khtstatusp);
                    item2[0].khtstatusp_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatusp)).Result;
                    item2[0].mark1 = 0;
                    // Report progress to UI
                    int progressPercent = (100 * k) / n;
                    worker.ReportProgress(progressPercent);

                    Thread.Sleep(500); // Simulate time delay
                    k++;
                }
                e.Result = "Process completed"; // Any value
            }
        }

        private async void bgWorker_DoWork_Apeal2FinVerify(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;

            string rsnum1 = this.SelectedRsNum1;       // this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.SelectedUnitCode1;  // this.autoMouzaSearch.SelectedValue.ToString();

            if (this.EntryEditStep1 != 4) // "আপিল স্তর"
                return;

            string khtstatus1 = "চূড়ান্ত যাঁচ স্তর";
            string khtstatus2 = "আপিল স্তর";

            var list1 = this.KhatianTransList1.FindAll(x => x.mark1 == 1 && x.khtstatus.Trim() == khtstatus2).ToList();
            int k = 1, n = list1.Count;
            foreach (var item1 in list1)
            {
                this._pauseEvent.WaitOne(Timeout.Infinite);
                if (this._shutdownEvent.WaitOne(0))
                    break;

                if ((worker.CancellationPending == true))
                {
                    e.Cancel = true;
                    break;
                }
                else
                {
                    string khatnum1 = item1.khtnum.Trim();// CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                    string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);

                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        Task.Run(() => WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + khtstatus2 + " খতিয়ান নম্বর - "
                                                        + khatnum1b + " -এর তথ্য সরাসরি " + khtstatus1 + "-এ সঠিকভাবে সাবমিট করা হয়েছে।", logtype1: "ZONELOG")).Wait();  // Message Log Entry
                                                                                                                                            //+ khatnum1b + " -এর তথ্য সরাসরি চূড়ান্ত প্রকাশনা স্তর-এ সঠিকভাবে সাবমিট করা হয়েছে।");  // Message Log Entry

                    bool updateSucceed = Task.Run(() => this.FinalKhatianUpdate(rsnum1a: rsnum1, unitcod1a: unitcod1, khatnum1a: khatnum1, khtstatus1a: khtstatus2, khtstatus1n: khtstatus2)).Result;
                    var item2 = this.KhatianTransList1.FindAll(x => x.slnum.Trim() == item1.slnum.Trim());
                    item2[0].khtstatus = (updateSucceed ? khtstatus1 : item2[0].khtstatus); //khtstatus1;
                    item2[0].khtstatus_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatus)).Result;
                    item2[0].khtstatusp = (updateSucceed ? khtstatus2 : item2[0].khtstatusp);
                    item2[0].khtstatusp_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatusp)).Result;
                    item2[0].mark1 = 0;
                    // Report progress to UI
                    int progressPercent = (100 * k) / n;
                    worker.ReportProgress(progressPercent);

                    Thread.Sleep(500); // Simulate time delay
                    k++;
                }
                e.Result = "Process completed"; // Any value
            }
        }
        private async void bgWorker_DoWork_Apeal2Final(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;

            string rsnum1 = this.SelectedRsNum1;       // this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.SelectedUnitCode1;  // this.autoMouzaSearch.SelectedValue.ToString();

            if (this.EntryEditStep1 != 6) // "চূড়ান্ত প্রকাশনা স্তর"
                return;

            string khtstatus1 = "চূড়ান্ত প্রকাশনা স্তর";
            string khtstatus2 = "আপিল স্তর";

            var list1 = this.KhatianTransList1.FindAll(x => x.mark1 == 1 && x.khtstatus.Trim() == khtstatus2).ToList();
            int k = 1, n = list1.Count;
            foreach (var item1 in list1)
            {
                this._pauseEvent.WaitOne(Timeout.Infinite);
                if (this._shutdownEvent.WaitOne(0))
                    break;

                if ((worker.CancellationPending == true))
                {
                    e.Cancel = true;
                    break;
                }
                else
                {
                    string khatnum1 = item1.khtnum.Trim();// CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                    string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);

                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        Task.Run(() => WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + khtstatus2 + " খতিয়ান নম্বর - "
                                                        + khatnum1b + " -এর তথ্য সরাসরি " + khtstatus1 + "-এ সঠিকভাবে সাবমিট করা হয়েছে।", logtype1: "ZONELOG")).Wait();  // Message Log Entry
                                                                                                                                            //+ khatnum1b + " -এর তথ্য সরাসরি চূড়ান্ত প্রকাশনা স্তর-এ সঠিকভাবে সাবমিট করা হয়েছে।");  // Message Log Entry

                    bool updateSucceed = Task.Run(() => this.FinalKhatianUpdate(rsnum1a: rsnum1, unitcod1a: unitcod1, khatnum1a: khatnum1, khtstatus1a: khtstatus2, khtstatus1n: khtstatus2)).Result;
                    var item2 = this.KhatianTransList1.FindAll(x => x.slnum.Trim() == item1.slnum.Trim());
                    item2[0].khtstatus = (updateSucceed ? khtstatus1 : item2[0].khtstatus); //khtstatus1;
                    item2[0].khtstatus_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatus)).Result;
                    item2[0].khtstatusp = (updateSucceed ? khtstatus2 : item2[0].khtstatusp);
                    item2[0].khtstatusp_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatusp)).Result;
                    item2[0].mark1 = 0;
                    // Report progress to UI
                    int progressPercent = (100 * k) / n;
                    worker.ReportProgress(progressPercent);

                    Thread.Sleep(500); // Simulate time delay
                    k++;
                }
                e.Result = "Process completed"; // Any value
            }
        }
        private async void bgWorker_DoWork_FinVerify2Final(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;

            string rsnum1 = this.SelectedRsNum1;       // this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.SelectedUnitCode1;  // this.autoMouzaSearch.SelectedValue.ToString();

            if (this.EntryEditStep1 != 5) // "চূড়ান্ত যাঁচ স্তর"
                return;

            string khtstatus1 = "চূড়ান্ত প্রকাশনা স্তর";
            string khtstatus2 = "চূড়ান্ত যাঁচ স্তর";

            var list1 = this.KhatianTransList1.FindAll(x => x.mark1 == 1 && x.khtstatus.Trim() == khtstatus2).ToList();
            int k = 1, n = list1.Count;
            foreach (var item1 in list1)
            {
                this._pauseEvent.WaitOne(Timeout.Infinite);
                if (this._shutdownEvent.WaitOne(0))
                    break;

                if ((worker.CancellationPending == true))
                {
                    e.Cancel = true;
                    break;
                }
                else
                {
                    string khatnum1 = item1.khtnum.Trim();// CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
                    string khatnum1b = CustomFunctions.UnicodeNumEng2Ban(khatnum1);

                    if (CustomBaseInfo.AppUserLogLevel > 0)
                        Task.Run(() => WpfProcessClass.UpdateUserLogInfo(logref1: this.ZilaThanaMouzaName1 + " -এর " + khtstatus2 + " খতিয়ান নম্বর - "
                                                        + khatnum1b + " -এর তথ্য সরাসরি " + khtstatus1 + "-এ সঠিকভাবে সাবমিট করা হয়েছে।", logtype1: "ZONELOG")).Wait();  // Message Log Entry
                                                                                                                                            //+ khatnum1b + " -এর তথ্য সরাসরি চূড়ান্ত প্রকাশনা স্তর-এ সঠিকভাবে সাবমিট করা হয়েছে।");  // Message Log Entry

                    bool updateSucceed = Task.Run(() => this.FinalKhatianUpdate(rsnum1a: rsnum1, unitcod1a: unitcod1, khatnum1a: khatnum1, khtstatus1a: khtstatus2, khtstatus1n: khtstatus2)).Result;
                    var item2 = this.KhatianTransList1.FindAll(x => x.slnum.Trim() == item1.slnum.Trim());
                    item2[0].khtstatus = (updateSucceed ? khtstatus1 : item2[0].khtstatus); //khtstatus1;
                    item2[0].khtstatus_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatus)).Result;
                    item2[0].khtstatusp = (updateSucceed ? khtstatus2 : item2[0].khtstatusp);
                    item2[0].khtstatusp_color = Task.Run(() => this.FindStatusColor(item2[0].khtstatusp)).Result;
                    item2[0].mark1 = 0;

                    // Report progress to UI
                    int progressPercent = (100 * k) / n;
                    worker.ReportProgress(progressPercent);

                    Thread.Sleep(500); // Simulate time delay
                    k++;
                }
                e.Result = "Process completed"; // Any value
            }
        }

        private void bgWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if ((e.Cancelled == true))
            {
                this.txtProgress.Text = "প্রক্রিয়াটি বন্ধ আছে।";//"Canceled!";
            }

            else if (!(e.Error == null))
            {
                this.txtProgress.Text = ("Error: " + e.Error.Message);
            }
            else
            {
                this.txtProgress.Text = "প্রক্রিয়াটি সম্পন্ন হয়েছে।";//"Done!";
            }
            this.BwIsStarted = false;
            System.Threading.Thread.Sleep(3000);
            this.GridProgressBar.Visibility = Visibility.Collapsed;

            this.dgvKhatList.Items.Refresh();
        }
        private void bgWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            this.progBar1.Value = e.ProgressPercentage * 1.00;
            this.txtProgress.Text = (e.ProgressPercentage.ToString() + "%");
        }

        private void btnBwStop_Click(object sender, RoutedEventArgs e)
        {
            if (this.bgWorker1.IsBusy)
            {
                this._pauseEvent.Set();
                this.bgWorker1.CancelAsync();
                this.progBar1.Value = 0;
                this.BwIsStarted = false;
                this.GridProgressBar.Visibility = Visibility.Collapsed;
            }
            else
                this.txtbBwStatus.Text = "প্রক্রিয়াটি আরম্ভ হয় নাই।";// "Not Started Yet";
        }
        private void btnBwPause_Click(object sender, RoutedEventArgs e)
        {
            if (this.bgWorker1.IsBusy)
            {
                if (this.BwIsPaused)
                {
                    this.txtbBwStatus.Text = "প্রক্রিয়া চলমান আছে।";// "Work-in-progress";
                    this.btnBwPause.Content = "সাময়িক বন্ধ";// "Pause";
                    this._pauseEvent.Set();
                }
                else
                {
                    this.txtbBwStatus.Text = "প্রক্রিয়াটি সাময়িক বন্ধ আছে।";// "Paused";
                    this.btnBwPause.Content = "পুনরায় চালু";// "Resume";
                    this._pauseEvent.Reset();
                }
            }
            else
                this.txtbBwStatus.Text = "প্রক্রিয়াটি আরম্ভ হয় নাই।";// "Not Started Yet";
        }

        private async void chkAllKhatRmrk_Click(object sender, RoutedEventArgs e)
        {
            this.dgvAllKhatRmrk.ItemsSource = null;
            this.stkpAllKhatRmrk.Visibility = (this.chkAllKhatRmrk.IsChecked == true ? Visibility.Visible : Visibility.Collapsed);

            if (this.chkAllKhatRmrk.IsChecked != true)
                return;

            string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string khatnum1 = CustomFunctions.UnicodeNumBan2Eng(this.txtKhtNum.Text.Trim());
            string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();
            string khtstatus1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
            if (unitcod1.Length == 0 || khatnum1.Length == 0 || shetnum1.Length == 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                        MessageBoxImage.Stop, MessageBoxResult.OK);
                return;
            }
            string kht1n = CustomFunctions.UnicodeNumEng2Ban(this.txtKhtNum.Text.Trim());
            List<CustomViewClasses.UserKhatListViewItem> khtPermit1 = this.UserKhatList1.FindAll(x => x.rsnum == rsnum1 && x.unitcod == unitcod1 && x.khtnumb.Trim() == kht1n);
            var pap1 = this.uimLinf1.SetParamShowKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _khtver: "REMARKS", _rsnum1: rsnum1,
                _unitcod1: unitcod1, _khatnum1: khatnum1, _shetnum1: shetnum1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            if (CustomBaseInfo.DatabaseErrorInfoList.Count > 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                    MessageBoxImage.Stop, MessageBoxResult.OK);
                return;
            }
            DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
            this.dgvAllKhatRmrk.ItemsSource = ds1.Tables[0].DefaultView;
        }
        private void txtPlotNum_GotFocus(object sender, RoutedEventArgs e)
        {
            this.txtLandUse.IsEnabled = true;
            this.txtTPlotArea.IsEnabled = true;
        }
        private async void btnUpdateSinglePlot_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var newPltList1 = new List<CustomViewClasses.PlotDataListViewItem>();
                foreach (var item in this.KhatPlotList1)
                {
                    string pltnum2a = CustomFunctions.UnicodeNumBan2Eng(item.pltnum.Trim());
                    string pltnum2b = (pltnum2a.Contains("/") ? pltnum2a.Substring(pltnum2a.IndexOf("/", 1) + 1) : pltnum2a);
                    string tpltarea2a = CustomFunctions.UnicodeNumBan2Eng(item.tpltarea);
                    string lucode2a = CustomFunctions.UnicodeNumBan2Eng(item.lucode);
                    var lstp1 = this.PlotDataList.FindAll(x => x.pltnum.Trim() == pltnum2a);
                    if (lstp1.Count == 0 && pltnum2b.Length > 0 && tpltarea2a.Length > 0)
                    {
                        var itm1a = new CustomViewClasses.PlotDataListViewItem()
                        {
                            slnum = "",
                            pltnum = pltnum2a,
                            pltnum2 = long.Parse(pltnum2b).ToString("000000000000"),
                            pltarea = Convert.ToDouble(tpltarea2a).ToString("###0.0000"),
                            lutype = item.lutype,
                            lucode = lucode2a,
                            luname = item.luname
                        };
                        newPltList1.Add(itm1a);
                    }
                }

                if (newPltList1.Count == 0)
                    return;

                string rsnum1 = this.cmbRSNum.SelectedValue.ToString();
                string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
                string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();
                foreach (var itemp in newPltList1)
                {
                    var pap1 = this.uimLinf1.SetParamForUpdatesSinglePlotData(_CompCode: CustomBaseInfo.AppComCode, _rsnum1: rsnum1,
                       _unitcod1: unitcod1, _shetnum1: shetnum1, _pltnum1: itemp.pltnum, _tpltarea1: itemp.pltarea, _lucode1: itemp.lucode, _AddEdit1: "AddNew");
                    string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                    if (JsonDs1a == null)
                        return;
                }
                await this.PlotDataInfoList();
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-21: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK,
                                  MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void btnSendSMS_Click(object sender, RoutedEventArgs e)
        {
            int tag1 = int.Parse("0" + ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Tag.ToString());

            if (CustomBaseInfo.AppComCode != "4101") // No more SMS other than Test Zone -- Hafiz 14-Jun-2025
                return;

            if (this.chkSpecialEdit.IsChecked == true)
            {
                if (Xceed.Wpf.Toolkit.MessageBox.Show("Would you like send message to alnd owner", CustomBaseInfo.AppTitle, 
                    MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes)
                return;
            }
            /*
              <ComboBox x:Name="cmbKhatStatus" Width="180" SelectionChanged="CmbKhatStatus_SelectionChanged" SelectedIndex="0" Background="Transparent" IsTabStop="False" >
                <ComboBoxItem Content="বুঝারত স্তর" Tag="0" Foreground="DarkBlue" />
                <ComboBoxItem Content="তসদিক স্তর" Tag="1" Foreground="Red" />
                <ComboBoxItem Content="খসড়া প্রকাশনা স্তর" Tag="2" Foreground="Maroon" />
                <ComboBoxItem Content="আপত্তি স্তর" Tag="3" Foreground="DarkViolet" />
                <ComboBoxItem Content="আপিল স্তর" Tag="4" Foreground="Black" />
                <ComboBoxItem Content="চূড়ান্ত যাঁচ স্তর" Tag="5" Foreground="Black" />            
                <ComboBoxItem Content="চূড়ান্ত প্রকাশনা স্তর" Tag="6" Foreground="Black" />
            </ComboBox>
             */

            if (!(tag1 == 0 || tag1 == 1 || tag1 == 3))
                return;

            var list1 = this.KhatOwnerList1.FindAll(x => x.phone01.Length > 0 && x.ownrgrp == "১" && x.ownrnum == "১").ToList();
            if (list1.Count == 0)
                return;
            var item1o = list1[0];

            var list2 = this.KhatPlotList1.FindAll(x => x.pltnum.Length > 0).ToList();
            if (list2.Count == 0)
                return;

            var item1p = list2[0];

            var lstmn1 = this.MouzaAreaList.FindAll(x => x.unitcod == item1o.unitcod).ToList();
            string unitnam1 = lstmn1[0].unitnam.Trim();


            decimal kpltarea1 = 0.00m;
            bool iskp1 = decimal.TryParse("0" + CustomFunctions.UnicodeNumBan2Eng(item1p.kpltarea), out kpltarea1);

            //string msgbody1a = CustomFunctions.UnicodeNumEng2Ban(
            //                "মালিকের নাম: " + CustomFunctions.RemoveExtraSpaces(item1o.ownname.Trim()) + ", মৌজার নাম: " + unitnam1 + ", জেএল নং- " + item1o.unitcod.Substring(6)
            //               + (item1p.spltnum.Trim().Length > 0 ? ", আরএস দাগ: " + item1p.spltnum.Trim() : "") + ", বিডিএস দাগ: " + item1p.pltnum.ToString()
            //               + ", রেকর্ডকৃত জমির পরিমান: " + (Math.Floor(kpltarea1) > 0 ? Math.Floor(kpltarea1).ToString("#") + " একর " : "")
            //               + ((kpltarea1 - Math.Floor(kpltarea1)) > 0 ? (kpltarea1 - Math.Floor(kpltarea1)).ToString("#.00##").Substring(1) + " শতক" : "")
            //               + "।\n\nআপনার খতিয়ানটি সংশ্লিষ্ট মৌজার জরিপ ক্যাম্প থেকে সংগ্রহ করার জন্য অনুরোধ করা হলো।");

            //string stat1 = item1p.khtstatus.Trim();
            string stat1 = ((ComboBoxItem)this.cmbKhatStatus.SelectedItem).Content.ToString().Trim();
            string stat2 = (stat1 == "বুঝারত স্তর" || stat1 == "তসদিক স্তর" || stat1 == "খসড়া প্রকাশনা স্তর" ? stat1 + " " : "");
            /*
              <ComboBoxItem Content="বুঝারত স্তর" Tag="0" Foreground="DarkBlue" />
                                        <ComboBoxItem Content="তসদিক স্তর" Tag="1" Foreground="Red" />
                                        <ComboBoxItem Content="খসড়া প্রকাশনা স্তর" Tag="2" Foreground="Maroon" />
             */

            string msgbody1a = CustomFunctions.UnicodeNumEng2Ban(
                            "মালিকের নাম: " + CustomFunctions.RemoveExtraSpaces(item1o.ownname.Trim()) + ", মৌজার নাম: " + unitnam1 + ", জেএল নং- " + item1o.unitcod.Substring(6)
                           + (item1p.spltnum.Trim().Length > 0 ? ", আরএস দাগ: " + item1p.spltnum.Trim() : "") + ", বিডিএস " + stat2 + "খতিয়ান নং- " + item1p.khtnum.ToString()
                           + ", বিডিএস দাগ: " + item1p.pltnum.ToString()
                           + ", রেকর্ডকৃত জমির পরিমান: " + (Math.Floor(kpltarea1) > 0 ? Math.Floor(kpltarea1).ToString("#") + " একর " : "")
                           + ((kpltarea1 - Math.Floor(kpltarea1)) > 0 ? (kpltarea1 - Math.Floor(kpltarea1)).ToString("#.0000##").Substring(1) + " অযুতাংশ" : "")
                           + "।\n\nআপনার খতিয়ানটি সংশ্লিষ্ট মৌজার জরিপ ক্যাম্প থেকে সংগ্রহ করার জন্য অনুরোধ করা হলো।");

            string msgref1a = CustomFunctions.UnicodeNumEng2Ban(item1o.unitcod + ", " + unitnam1 + ", " + "" + item1o.khtnum);
            string pnNo1 = item1o.phone01;

            // For Testing -- 26-Apr-2022 Temporary setup for demonstration
            //{
            //    pnNo1 = this.txtKhatNote.Text.Trim(); 
            //    msgbody1a = "Sample SMS for Trial\n\n" + msgbody1a;
            //}
            pnNo1 = CustomFunctions.UnicodeNumBan2Eng(pnNo1);
            if (pnNo1.Length > 0)
                await WpfProcessClass.UpdateShortMessageThroughAPI(msgsendto1: pnNo1, msgref1: msgref1a, msgbody1: msgbody1a);  // SMS Log Entry

            msgbody1a = "The following message has been sent successfully\n\n" + msgbody1a;
            Xceed.Wpf.Toolkit.MessageBox.Show(msgbody1a, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
        }


        private void chkStepOver_Click(object sender, RoutedEventArgs e)
        {
            this.StkpSetpTransfer.Visibility = (this.chkStepOver.IsChecked == true ? Visibility.Visible : Visibility.Collapsed);

            this.btnMarkBujharat2Tasdik.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 0 ? Visibility.Visible : Visibility.Collapsed);
            this.btnMarkTasdik2Draft.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 1 ? Visibility.Visible : Visibility.Collapsed);
            this.btnMarkDraft2Apatti.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 3 ? Visibility.Visible : Visibility.Collapsed);
            this.btnMarkApatti2Apeal.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 3 ? Visibility.Visible : Visibility.Collapsed);

            // Temporary Disable -- Hafiz -- 15-Aug-2023
            {
                this.btnMarkApatti2FinVerify.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 5 && false ? Visibility.Visible : Visibility.Collapsed);
                this.btnMarkDraft2Final.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 6 && false ? Visibility.Visible : Visibility.Collapsed);
                this.btnMarkApatti2Final.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 6 && false ? Visibility.Visible : Visibility.Collapsed);
                this.btnMarkApeal2Final.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 6 && false ? Visibility.Visible : Visibility.Collapsed);
            }

            this.btnMarkApeal2FinVerify.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 4 ? Visibility.Visible : Visibility.Collapsed);
            this.btnMarkFinVerify2Final.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 5 ? Visibility.Visible : Visibility.Collapsed);

            /* Old Before July-2023
              this.btnMarkBujharat2Tasdik.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 1 ? Visibility.Visible : Visibility.Collapsed);
            this.btnMarkTasdik2Draft.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 2 ? Visibility.Visible : Visibility.Collapsed);
            this.btnMarkDraft2Final.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 6 ? Visibility.Visible : Visibility.Collapsed);
            this.btnMarkApatti2Apeal.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 4 ? Visibility.Visible : Visibility.Collapsed);

            this.btnMarkApatti2FinVerify.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 5 ? Visibility.Visible : Visibility.Collapsed);
            this.btnMarkApatti2Final.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 6 ? Visibility.Visible : Visibility.Collapsed);

            this.btnMarkApeal2FinVerify.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 5 ? Visibility.Visible : Visibility.Collapsed);
            this.btnMarkApeal2Final.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 6 ? Visibility.Visible : Visibility.Collapsed);
            this.btnMarkFinVerify2Final.Visibility = (this.chkStepOver.IsChecked == true && this.EntryEditStep1 == 6 ? Visibility.Visible : Visibility.Collapsed);

             */

            /*
             *   private int EntryEditStep1 = 0;     // 0 - বুঝারত স্তর ("DarkBlue"),   1 - তসদিক স্তর ("Red"), 2 - খসড়া প্রকাশনা স্তর ("Maroon"), 
                                                     // 3 - আপত্তি স্তর ("DarkViolet"), 4 - আপিল স্তর ("Black"), 5 - চূড়ান্ত যাঁচ স্তর (Black), 6 - চূড়ান্ত প্রকাশনা স্তর ("Black")
             * 
            0 -> 1  <Button x:Name="btnMarkBujharat2Tasdik" Content="বুঝারত স্তর থেকে তসদিক স্তর" 
            1 -> 2  <Button x:Name="btnMarkTasdik2Draft" Content="তসদিক স্তর থেকে খসড়া প্রকাশনা স্তর" 
            2.5->6  <Button x:Name="btnMarkDraft2Final" Content="খসড়া প্রকাশনা সম্পাদিত থেকে চূড়ান্ত প্রকাশনা স্তর" 
            3 -> 4  <Button x:Name="btnMarkApatti2Apeal" Content="আপত্তি স্তর থেকে আপিল স্তর"                                         
            3 -> 5  <Button x:Name="btnMarkApatti2FinVerify" Content="আপত্তি স্তর থেকে চূড়ান্ত যাঁচ স্তর" 
            3 -> 6  <Button x:Name="btnMarkApatti2Final" Content="আপত্তি স্তর থেকে চূড়ান্ত প্রকাশনা স্তর" 
            4 -> 5  <Button x:Name="btnMarkApeal2FinVerify" Content="আপিল স্তর থেকে চূড়ান্ত যাঁচ স্তর" 
            4 -> 6  <Button x:Name="btnMarkApeal2Final" Content="আপিল স্তর থেকে চূড়ান্ত প্রকাশনা স্তর" 
            5 -> 6  <Button x:Name="btnMarkFinVerify2Final" Content="চূড়ান্ত যাঁচ স্তর থেকে চূড়ান্ত প্রকাশনা স্তর" 
             */
        }


        private async Task<string> FindStatusColor(string statusdesc = "বুঝারত স্তর")
        {
            string colordesc1 = (statusdesc == "বুঝারত স্তর" ? "DarkBlue" : (statusdesc == "তসদিক স্তর" ? "Red" :
                    (statusdesc == "খসড়া প্রকাশনা স্তর" ? "Maroon" : (statusdesc == "আপত্তি স্তর" ? "DarkViolet" : "Black"))));

            return await Task.FromResult(colordesc1);

            //foreach (ComboBoxItem cbitem in this.cmbKhatStatus.Items)
            //{
            //    if(cbitem.Content.ToString() == statusdesc)
            //    {
            //        colordesc1 = cbitem.Foreground.ToString();
            //        break;
            //    }

            //}
            //< ComboBox x: Name = "cmbKhatStatus" Width = "180" SelectionChanged = "CmbKhatStatus_SelectionChanged" SelectedIndex = "0" Background = "Transparent" IsTabStop = "False" >
            //                               < ComboBoxItem Content = "বুঝারত স্তর" Tag = "0" Foreground = "DarkBlue" />
            //                               < ComboBoxItem Content = "তসদিক স্তর" Tag = "1" Foreground = "Red" />
            //                               < ComboBoxItem Content = "খসড়া প্রকাশনা স্তর" Tag = "2" Foreground = "Maroon" />
            //                               < ComboBoxItem Content = "আপত্তি স্তর" Tag = "3" Foreground = "DarkViolet" />
            //                               < ComboBoxItem Content = "আপিল স্তর" Tag = "4" Foreground = "Black" />
            //                               < ComboBoxItem Content = "চূড়ান্ত যাঁচ স্তর" Tag = "5" Foreground = "Black" />
            //                               < ComboBoxItem Content = "চূড়ান্ত প্রকাশনা স্তর" Tag = "6" Foreground = "Black" />
            //                           </ ComboBox >
            //return await Task.FromResult(colordesc1);
        }

        public async Task<bool> SetRsNumDivDistMouza(string rsnum1, string unitcod1, string sheetnum1, string RsNum2MouzaSheetNum1)
        {
            //this.cmbRSNum.SelectedValue = rsnum1;

            string[] strText1 = RsNum2MouzaSheetNum1.Split(',');
            if (strText1.Length < 6)
            {
                Window w1 = Window.GetWindow(this);
                w1.Close();
                return await Task.FromResult(false);
            }
            this.txtbcmbRSNum.Text = strText1[0];
            this.txtbcmbRSNum.Uid = rsnum1;
            this.txtblblDiviName.Text = strText1[1];
            this.txtbautoDistSearch.Text = strText1[2];
            this.txtbautoThanaSearch.Text = strText1[3];
            this.txtbautoMouzaSearch.Text = strText1[4];
            this.txtbautoMouzaSearch.Uid = unitcod1;
            this.txtbautoSheetSearch.Text = strText1[5];
            this.txtbautoSheetSearch.Uid = sheetnum1;
            this.lblThanaCode.Content = CustomFunctions.UnicodeNumEng2Ban(unitcod1.Substring(6, 3));

            this.SelectedKhatian = new KhatianPrimKey()
            {
                ReqSource = "OUTSOURCE",
                RSNum = rsnum1,
                UnitCod = unitcod1,
                SheetNum = sheetnum1,
                KhatNum = "",
                KhatStatus = ((ComboBoxItem)this.cmbKhatStatus.Items[this.EntryEditStep1]).Content.ToString().Trim()
            };


            this.txtbcmbRSNum.Visibility = Visibility.Visible;
            this.cmbRSNum.Visibility = Visibility.Collapsed;

            this.txtblblDiviName.Visibility = Visibility.Visible;
            this.lblDiviName.Visibility = Visibility.Collapsed;

            this.txtbautoDistSearch.Visibility = Visibility.Visible;
            this.autoDistSearch.Visibility = Visibility.Collapsed;

            this.txtbautoThanaSearch.Visibility = Visibility.Visible;
            this.autoThanaSearch.Visibility = Visibility.Collapsed;

            this.txtbautoThanaSearch.Visibility = Visibility.Visible;
            this.autoThanaSearch.Visibility = Visibility.Collapsed;

            this.txtbautoMouzaSearch.Visibility = Visibility.Visible;
            this.autoMouzaSearch.Visibility = Visibility.Collapsed;

            this.txtbautoSheetSearch.Visibility = Visibility.Visible;
            this.autoSheetSearch.Visibility = Visibility.Collapsed;
            return await Task.FromResult(true);
        }


        private void btnpltsearch_Click(object sender, RoutedEventArgs e)
        {
            this.dgvPlot.ItemsSource = null;
            string Dugnum = CustomFunctions.UnicodeNumEng2Ban(this.txtdagnum01.Text.Trim());
            this.dgvPlot.ItemsSource = this.KhatPlotList1;
            if (!string.IsNullOrWhiteSpace(Dugnum))
            {
                var item = this.KhatPlotList1.FirstOrDefault(x => x.pltnum.Equals(Dugnum, StringComparison.OrdinalIgnoreCase));
                if (item != null)
                {
                    this.dgvPlot.SelectedItem = item;
                    this.dgvPlot.ScrollIntoView(item);
                }
            }
        }
    }
}
