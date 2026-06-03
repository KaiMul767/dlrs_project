using Dlrs00EntityLib;
using Dlrs06AppUil;
using System;
using System.Collections.Generic;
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
    /// Interaction logic for ucUtilitySMS101List.xaml
    /// </summary>
    public partial class ucUtilitySMS101List : System.Windows.Controls.UserControl
    {
        private bool FrmInitialized = false;

        private List<CustomReportClasses.SMSLogInfo> SMSLogInfoList1 = new List<CustomReportClasses.SMSLogInfo>();
        private uimLisGeneral uimGen1 = new uimLisGeneral();
        public ucUtilitySMS101List()
        {
            InitializeComponent();
        }

        private void UserControl_Initialized(object sender, EventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;

            if (!this.FrmInitialized)
            {
                this.FrmInitialized = true;
                this.xctk_dtpFrom.Value = DateTime.Today.AddDays(-2);
                this.xctk_dtpTo.Value = DateTime.Today;
                this.cmbZoneToFind.Items.Add(new ComboBoxItem { Content = CustomBaseInfo.CompInfList[0].comsnam, Tag = CustomBaseInfo.AppComCode });
            }
        }
        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            string userid1 = "%";
            string date1 = this.xctk_dtpFrom.Text.Trim();
            string date2 = this.xctk_dtpTo.Text.Trim();
            string trmid1 = "%";
            string sesid1 = this.txtSesId.Text.Trim();
            string logref1 = this.txtRefKeyWord1.Text.Trim();
            string logref2 = this.txtRefKeyWord2.Text.Trim();
            string logref3 = this.txtRefKeyWord3.Text.Trim();

            this.dgvSMSLogs.ItemsSource = null;
            string comcod1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString(); // WpfLsAdminClass.AppComCode
            string comnam1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Content.ToString();
            var pap1 = this.uimGen1.SetParamSMSLogInfo(CustomBaseInfo.AppComCode, _userid1: userid1,
                _date1: date1, _date2: date2, _trmid1: trmid1, _lofref1: logref1, _lofref2: logref2, _lofref3: logref3);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            this.SMSLogInfoList1 = CustomFunctions.JsonStringToList<CustomReportClasses.SMSLogInfo>(JsonDs1a, "Table");

            if (sesid1.Length > 0)
                this.SMSLogInfoList1 = this.SMSLogInfoList1.FindAll(x => x.msgses == sesid1).ToList();
            int sl1 = 1;
            foreach (var item in this.SMSLogInfoList1)
            {
                item.slnum = sl1;
                item.comcod = comnam1;
                item.msgbyname = item.msgbyid + " - " + item.msgbyname.Trim();
                sl1++;
            }

            this.dgvSMSLogs.ItemsSource = this.SMSLogInfoList1;

            string tagRpt1 = ((ComboBoxItem)this.cmbReport.SelectedItem).Tag.ToString();
            string tagPrn1 = ((ComboBoxItem)this.cmbOutputOption.SelectedItem).Tag.ToString();
            if (tagPrn1 == "EXCEL" && this.SMSLogInfoList1.Count > 0)// && this.UserLogInfo1.Count <500)
                await this.SMSLogInfo1List2ExcelFile();
        }
        private async Task<bool> SMSLogInfo1List2ExcelFile()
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
            wsheet1.Cells[ind, 3] = "এস এম এস এর সময়";
            wsheet1.Cells[ind, 4] = "ইউজার আইডি";
            wsheet1.Cells[ind, 5] = "সেশন আইডি";
            wsheet1.Cells[ind, 6] = "কম্পিউটারের নাম";
            wsheet1.Cells[ind, 7] = "মোবাইল নম্বর";
            wsheet1.Cells[ind, 8] = "এস এম এস রেফঃ";
            wsheet1.Cells[ind, 9] = "প্রেরিত এস এম এস";
            wsheet1.Cells[ind, 10] = "পাঠানোর স্ট্যাটাস";
            var range0 = wsheet1.Range["A" + ind.ToString() + ":G" + ind.ToString()];
            range0.Font.Bold = true;
            range0.Font.Color = System.Drawing.Color.Blue;
            ind = 4;
            // slnum, comcod, msgsl, msgtime, msgbyid, signinnam, msgbyname, msgses, msgtrm, msgsendto, msgref, msgbody, msgapires, msgstatus, msgqty 
            foreach (var item in this.SMSLogInfoList1)
            {
                wsheet1.Cells[ind, 1] = item.comcod;
                wsheet1.Cells[ind, 2] = item.slnum;
                wsheet1.Cells[ind, 2].NumberFormat = "0. ";
                wsheet1.Cells[ind, 3] = item.msgtime;//.ToString("dd-MMM-yyyy hh:mm:ss tt");
                wsheet1.Cells[ind, 3].NumberFormat = "dd-mmm-yyyy hh:hh:ss AM/PM";
                wsheet1.Cells[ind, 4] = item.signinnam;
                wsheet1.Cells[ind, 5].NumberFormat = "@";
                wsheet1.Cells[ind, 5] = item.msgses;
                wsheet1.Cells[ind, 6] = item.msgtrm;
                wsheet1.Cells[ind, 7].NumberFormat = "@";
                wsheet1.Cells[ind, 7] = item.msgsendto;
                wsheet1.Cells[ind, 8] = item.msgref;
                wsheet1.Cells[ind, 9] = item.msgbody;
                wsheet1.Cells[ind, 10] = item.msgstatus;

                var range1 = wsheet1.Range["A" + ind.ToString() + ":G" + ind.ToString()];
                range1.Font.Color = System.Drawing.Color.Black;
                range1.Style.VerticalAlignment = XlVAlign.xlVAlignTop;
                var range0a = wsheet1.Range["C" + ind.ToString() + ":F" + ind.ToString()];
                range0a.Style.HorizontalAlignment = XlHAlign.xlHAlignCenter;
                var range0b = wsheet1.Range["G" + ind.ToString() + ":G" + ind.ToString()];
                range0b.Style.HorizontalAlignment = XlHAlign.xlHAlignLeft;
                var range0c = wsheet1.Range["H" + ind.ToString() + ":H" + ind.ToString()];
                range0c.Style.HorizontalAlignment = XlHAlign.xlHAlignLeft;
                var range0d = wsheet1.Range["I" + ind.ToString() + ":I" + ind.ToString()];
                range0d.Style.HorizontalAlignment = XlHAlign.xlHAlignLeft;
                var range0e = wsheet1.Range["J" + ind.ToString() + ":J" + ind.ToString()];
                range0e.Style.HorizontalAlignment = XlHAlign.xlHAlignLeft;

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
            range7.ColumnWidth = 15;
            range7.WrapText = true;
            var range8 = wsheet1.Range["H:H"];
            range8.ColumnWidth = 20;
            range8.WrapText = true;
            var range9 = wsheet1.Range["I:I"];
            range9.ColumnWidth = 130;
            range9.WrapText = true;
            var range10 = wsheet1.Range["J:J"];
            range10.ColumnWidth = 15;
            range10.WrapText = true;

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
            //Xceed.Wpf.Toolkit.MessageBox.Show("LogRef-01: " + FilePath, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            await this.OpenExcelFile(FilePath);

            //Process myProcess = new Process();
            //string ProcessfileName = "excel";
            //myProcess.StartInfo.FileName = ProcessfileName;// "excel"; //"chrome.exe";//not the full application path
            //                                               //myProcess.StartInfo.FileName = "firefox"; //"firefox.exe";//not the full application path
            //myProcess.StartInfo.Arguments = FilePath;// fs.Name;// ToString();// @"C:\Temps\test.pdf"; //"/A \"page=2=OpenActions\" C:\\example.pdf";
            //myProcess.Start();
            */
            return await Task.FromResult(true);
        }
        private async Task<bool> OpenExcelFile(string FilePath)
        {
            Process myProcess = new Process();
            string ProcessfileName = "excel";
            myProcess.StartInfo.FileName = ProcessfileName;// "excel"; //"chrome.exe";//not the full application path
                                                           //myProcess.StartInfo.FileName = "firefox"; //"firefox.exe";//not the full application path
            myProcess.StartInfo.Arguments = FilePath;// fs.Name;// ToString();// @"C:\Temps\test.pdf"; //"/A \"page=2=OpenActions\" C:\\example.pdf";
            myProcess.Start();
            return await Task.FromResult(true);
        }
    }
}
