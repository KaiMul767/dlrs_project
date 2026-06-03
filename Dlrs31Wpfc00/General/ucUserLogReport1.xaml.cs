using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs31Wpfc00.UserControls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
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

namespace Dlrs31Wpfc00.General
{
    /// <summary>
    /// Interaction logic for ucUserLogReport1.xaml
    /// </summary>
    public partial class ucUserLogReport1 : System.Windows.Controls.UserControl
    {
        private bool FrmInitialized = false;
        private List<CustomClasses.ResInfCodeBook> LocalUserList = new List<CustomClasses.ResInfCodeBook>();
        private List<CustomReportClasses.UserLogInfo> UserLogInfo1 = new List<CustomReportClasses.UserLogInfo>();
        private uimLisGeneral uimGen1 = new uimLisGeneral();
        private ManualResetEvent ResetExcelCreated;
        private Thread ExcelThread;
        public ucUserLogReport1()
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
                this.gvPleaseWait.Visibility = Visibility.Collapsed;
                this.xctk_dtpFrom.Value = DateTime.Today.AddDays(-2);
                this.xctk_dtpTo.Value = DateTime.Today;
                this.autoUserSearch.ContextMenu.Items.Clear();
                var lst1 = CustomBaseInfo.SignedInUserList.CopyList();
                foreach (CustomClasses.ResInfCodeBook item in CustomBaseInfo.StaffList)
                {
                    System.Windows.Controls.MenuItem mnu1 = new System.Windows.Controls.MenuItem { Header = item.resdesc1.Substring(6).Trim(), Tag = item.rescode };
                    mnu1.Click += this.autoUserSearch_ContextMenu_MouseClick;
                    this.autoUserSearch.ContextMenu.Items.Add(mnu1);
                }
                await this.GetUserList();
                await this.BindZonesList();
            }
        }

        private async Task<bool> BindZonesList()
        {

            this.cmbZoneToFind.Items.Clear();
            if (CustomBaseInfo.AppComCode == "0000")
                this.cmbZoneToFind.Items.Add(new ComboBoxItem { Content = "এডমিন প্যানেল ব্যবহারকারী", Tag = "0000" });

            foreach (var item in CustomBaseInfo.AllZoneInfList)
            {
                if (CustomBaseInfo.AppComCode == "0000" || CustomBaseInfo.AppComCode == item.comcod)
                    this.cmbZoneToFind.Items.Add(new ComboBoxItem { Content = item.comsnam, Tag = item.comcod });
            }

            if (this.cmbZoneToFind.Items.Count == 1)
            {
                this.cmbZoneToFind.IsEnabled = false;
                this.btnClear.Visibility = Visibility.Collapsed;
                this.txtRefKeyWord3.Width = 500;
            }
            return await Task.FromResult(true);
        }


        private async Task<bool> GetUserList()
        {
            string ZoneToFind = "%";
            string ZoneUser = "%";
            var pap1 = this.uimGen1.SetParamSysUserList(ZoneToFind, ZoneUser);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            var UserList1Master = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.AppUserList>(JsonDs1a, "Table");

            this.LocalUserList = CustomBaseInfo.StaffList.CopyList();
            this.autoUserSearch.ContextMenu.Items.Clear();
            foreach (CustomClasses.ResInfCodeBook item in this.LocalUserList) // WpfProcessClass.StaffList)
            {
                item.resdesc1 = item.resdesc1.Substring(6).Trim();

                var lst1 = UserList1Master.FindAll(x => x.rescode == item.rescode).ToList();
                if (lst1.Count > 0)
                    item.resdesc1 = item.resdesc1.Trim() + " (সাইন-ইন আইডি : " + lst1[0].signinnam.Trim() + ")";

                System.Windows.Controls.MenuItem mnu1 = new System.Windows.Controls.MenuItem { Header = item.resdesc1.Trim(), Tag = item.rescode, ToolTip = item.resdesc1 };
                mnu1.Click += this.autoUserSearch_ContextMenu_MouseClick;
                this.autoUserSearch.ContextMenu.Items.Add(mnu1);
            }
            return await Task.FromResult(true);
        }

        private void autoUserSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            try
            {
                this.autoUserSearch.ItemsSource = CustomBaseInfo.StaffList;
                this.autoUserSearch.SelectedValue = ((System.Windows.Controls.MenuItem)sender).Tag.ToString().Trim();

            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("UserCfg-01: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }
        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            /*
                সাইন-ইন হয়েছে।
                সাইন-আউট হয়েছে। 
                সাইন-ইন আইডি
                তথ্য সংরক্ষণ করা হয়েছে।

             */

            string userid1 = "%";
            this.gvPleaseWait.Visibility = Visibility.Collapsed;
            if (this.autoUserSearch.SelectedValue != null)
                userid1 = this.autoUserSearch.SelectedValue.ToString();

            string date1 = this.xctk_dtpFrom.Text.Trim();
            string date2 = this.xctk_dtpTo.Text.Trim();
            string trmid1 = this.txtTrmName.Text.Trim();
            string logref1 = this.txtRefKeyWord1.Text.Trim();
            string logref2 = this.txtRefKeyWord2.Text.Trim();
            string logref3 = this.txtRefKeyWord3.Text.Trim();
            string sesid1 = this.txtSesId.Text.Trim();
            if (logref3.Length == 0)
                logref3 = this.txtTrmId.Text.Trim();

            this.dgvLogInfo.ItemsSource = null;
            string comcod1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString(); // CustomBaseInfo.AppComCode
            string comnam1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Content.ToString();
            this.cmbZoneToFind.IsEnabled = false;
            var pap1 = this.uimGen1.SetParamSysUserLogInfo(comcod1, _userid1: userid1, _date1: date1, _date2: date2,
                       _trmid1: trmid1, _lofref1: logref1, _lofref2: logref2, _lofref3: logref3);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            this.UserLogInfo1 = CustomFunctions.JsonStringToList<CustomReportClasses.UserLogInfo>(JsonDs1a, "Table");

            if (sesid1.Length > 0)
                this.UserLogInfo1 = this.UserLogInfo1.FindAll(x => x.logses == sesid1).ToList();

            int sl1 = 1;
            foreach (var item in this.UserLogInfo1)
            {
                item.slnum = sl1.ToString();
                item.trnnum = comnam1;
                item.logbyname = item.logbyid + " - " + item.logbyname.Trim();
                sl1++;
            }

            this.dgvLogInfo.ItemsSource = this.UserLogInfo1;

            string tagRpt1 = ((ComboBoxItem)this.cmbReport.SelectedItem).Tag.ToString();
            string tagPrn1 = ((ComboBoxItem)this.cmbOutputOption.SelectedItem).Tag.ToString();
            if (tagPrn1 == "EXCEL" && this.UserLogInfo1.Count > 0)// && this.UserLogInfo1.Count <500)
            {
                this.gvPleaseWait.Visibility = Visibility.Visible;
                ResetExcelCreated = new ManualResetEvent(false);
                //await this.UserLogInfoList2ExcelFile();
                this.ExcelThread = new Thread(this.UserLogInfoList2ExcelFile);
                this.ExcelThread.SetApartmentState(ApartmentState.STA);
                this.ExcelThread.IsBackground = true;
                this.ExcelThread.Name = "Splash Screen";
                this.ExcelThread.Start();

                // Wait for the blocker to be signaled before continuing. This is essentially the same as: while(ResetSplashCreated.NotSet) {}
                //this.ResetExcelCreated.WaitOne();
                this.ResetExcelCreated.Set();
                System.Windows.Threading.Dispatcher.Run();
            }
        }

        private void UserLogInfoList2ExcelFile()
        {
            /*
            var exlapp1 = new Microsoft.Office.Interop.Excel.Application();
            Microsoft.Office.Interop.Excel.Workbook wbook1;// = new Excel.Workbook();
            Microsoft.Office.Interop.Excel.Worksheet wsheet1;// = new Excel.Worksheet();
            int rnd1 = new Random().Next(10000, 99999);
            string FilePath = Environment.GetEnvironmentVariable("TEMP") + "\\R" + rnd1 + ".xlsx";// ".xls";
            wbook1 = exlapp1.Workbooks.Add(XlWBATemplate.xlWBATWorksheet);
            if (exlapp1.ActiveWorkbook != null)
                exlapp1.ActiveWorkbook.SaveAs(FilePath);

            wbook1 = exlapp1.Workbooks.Open(FilePath);
            wsheet1 = (Microsoft.Office.Interop.Excel.Worksheet)wbook1.Sheets["Sheet1"];
            int ind = 3;
            wsheet1.Cells[ind, 1] = "জোনের নাম";
            wsheet1.Cells[ind, 2] = "ক্রমিক";
            wsheet1.Cells[ind, 3] = "লগের সময়";
            wsheet1.Cells[ind, 4] = "ইউজার আইডি";
            wsheet1.Cells[ind, 5] = "সেশন আইডি";
            wsheet1.Cells[ind, 6] = "কম্পিউটারের নাম";
            wsheet1.Cells[ind, 7] = "লগের বিবরণ";
            var range0 = wsheet1.Range["A" + ind.ToString() + ":G" + ind.ToString()];
            range0.Font.Bold = true;
            range0.Font.Color = System.Drawing.Color.Blue;
            ind = 4;
            // slnum, comcod, logsl, logtime, logbyid, logbyname, signinnam, logses, logtrm, trnnum, logref
            foreach (var item in this.UserLogInfo1)
            {
                wsheet1.Cells[ind, 1] = item.trnnum;
                wsheet1.Cells[ind, 2] = item.slnum;
                wsheet1.Cells[ind, 2].NumberFormat = "0. ";
                wsheet1.Cells[ind, 3] = item.logtime;//.ToString("dd-MMM-yyyy hh:mm:ss tt");
                wsheet1.Cells[ind, 3].NumberFormat = "dd-mmm-yyyy hh:hh:ss AM/PM";
                wsheet1.Cells[ind, 4] = item.signinnam;
                wsheet1.Cells[ind, 5] = item.logses;
                wsheet1.Cells[ind, 5].NumberFormat = "@";
                wsheet1.Cells[ind, 6] = item.logtrm;
                wsheet1.Cells[ind, 7] = item.logref;

                var range1 = wsheet1.Range["A" + ind.ToString() + ":G" + ind.ToString()];
                range1.Font.Color = System.Drawing.Color.Black;
                range1.Style.VerticalAlignment = XlVAlign.xlVAlignTop;
                var range0a = wsheet1.Range["C" + ind.ToString() + ":F" + ind.ToString()];
                range0a.Style.HorizontalAlignment = XlHAlign.xlHAlignCenter;
                var range0b = wsheet1.Range["G" + ind.ToString() + ":G" + ind.ToString()];
                range0b.Style.HorizontalAlignment = XlHAlign.xlHAlignLeft;

                ind++;
            }

            var range2a = wsheet1.Range["A:A"];
            range2a.ColumnWidth = 20;
            var range2 = wsheet1.Range["B:B"];
            range2.ColumnWidth = 8;
            var range3 = wsheet1.Range["C:C"];
            range3.ColumnWidth = 25;
            var range4 = wsheet1.Range["D:D"];
            range4.ColumnWidth = 20;
            var range5 = wsheet1.Range["E:E"];
            range5.ColumnWidth = 10;
            var range6 = wsheet1.Range["F:F"];
            range6.ColumnWidth = 20;
            var range7 = wsheet1.Range["G:G"];
            range7.ColumnWidth = 130;
            range7.WrapText = true;


            if (exlapp1.ActiveWorkbook != null)
                exlapp1.ActiveWorkbook.Save();

            if (exlapp1 != null)
            {
                if (wbook1 != null)
                {
                    if (wsheet1 != null)
                        Marshal.ReleaseComObject(wsheet1);
                    wbook1.Close(false, Type.Missing, Type.Missing);
                    Marshal.ReleaseComObject(wbook1);
                }
                exlapp1.Quit();
                Marshal.ReleaseComObject(exlapp1);
            }

            this.OpenExcelFile(FilePath);

            //Process myProcess = new Process();
            //string ProcessfileName = "excel";
            //myProcess.StartInfo.FileName = ProcessfileName;// "excel"; //"chrome.exe";//not the full application path
            //                                               //myProcess.StartInfo.FileName = "firefox"; //"firefox.exe";//not the full application path
            //myProcess.StartInfo.Arguments = FilePath;// fs.Name;// ToString();// @"C:\Temps\test.pdf"; //"/A \"page=2=OpenActions\" C:\\example.pdf";
            //myProcess.Start();  
            */
        }
        private void OpenExcelFile(string FilePath)
        {
            Process myProcess = new Process();
            string ProcessfileName = "excel";
            myProcess.StartInfo.FileName = ProcessfileName;// "excel"; //"chrome.exe";//not the full application path
                                                           //myProcess.StartInfo.FileName = "firefox"; //"firefox.exe";//not the full application path
            myProcess.StartInfo.Arguments = FilePath;// fs.Name;// ToString();// @"C:\Temps\test.pdf"; //"/A \"page=2=OpenActions\" C:\\example.pdf";
            myProcess.Start();
        }
        private async void autoUserSearch_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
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
            this.LocalUserList.Where((x, match) => (x.rescode + x.resdesc1).ToLower().Trim().Contains(Pattern.ToLower().Trim())).Take(100));
            return await Task.FromResult(list1);
        }
        private void autoUserSearch_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            this.autoUserSearch.ContextMenu.IsOpen = true;
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            //this.dgvLogInfo.ItemsSource = null;
            //this.UserLogInfo1.Clear();
            //this.autoUserSearch.SelectedValue = null;
            //this.txtTrmName.Text = string.Empty;
            //this.txtTrmId.Text = string.Empty;
            this.txtSesId.Text = string.Empty;
            //this.txtRefKeyWord1.Text = string.Empty;
            //this.txtRefKeyWord2.Text = string.Empty;
            //this.txtRefKeyWord3.Text = string.Empty;
            this.cmbOutputOption.SelectedIndex = 0;
            this.cmbZoneToFind.IsEnabled = true;
        }
    }
}

