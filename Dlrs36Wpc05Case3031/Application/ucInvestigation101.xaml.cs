using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs12RptKhatianLib;
using Dlrs12RptKhatianLib.LandInfo;
using Dlrs14RptCaseLib.CaseInfo;
using Dlrs31Wpfc00;
using Microsoft.Reporting.WinForms;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Policy;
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

namespace Dlrs36Wpc05Case3031.Application
{
    /// <summary>
    /// Interaction logic for ucInvestigation101.xaml
    /// </summary>
    public partial class ucInvestigation101 : UserControl
    {
        private int EntryEditStep1 = 0;     // 0 - আপত্তি মামলা,   1 - আপিল মামলা

       private uimLisGeneral umgen=new uimLisGeneral();

        private List<CustomReportClasses.RptsalesSum01> listsalessum01 = new List<CustomReportClasses.RptsalesSum01>();
        private List<CustomClasses.AllZoneInfCodeBook> AllZoneInfList01 = new List<CustomClasses.AllZoneInfCodeBook>();
        private string Apptittle = "অনলাইন ভূমি রেকর্ড ও জরিপ ব্যবস্থাপনা পদ্ধতি";
        private string rpttype = "";
        private string daterange = "";

        public ucInvestigation101()
        {
            InitializeComponent();
        }
        public ucInvestigation101(int Step1)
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
            this.dtpDateFrom.Value = DateTime.Today.AddDays(-30);
            this.dtpDateTo.Value = DateTime.Today;


            CustomClasses.DlrsApiAccParms pap1 = umgen.SetParamSysAllZoneCodeBook("0000", "0", "");
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
          
            this.AllZoneInfList01 = CustomFunctions.JsonStringToList<CustomClasses.AllZoneInfCodeBook>(JsonDs1a, "Table");

            if (AllZoneInfList01.Count > 1)
                this.cmbUnit.Items.Add(new ComboBoxItem() { Content = "সকল জোন", Tag = "%", Uid = "" });
            foreach (var item in AllZoneInfList01)
            {
                this.cmbUnit.Items.Add(new ComboBoxItem() { Content = item.comsnam, Tag = item.comcod, Uid = item.zonedbname });
            }

            this.cmbUnit.SelectedIndex = 0;

        }

   

        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);         
            list3[0].RptParVal1 = rpttype;
            list3[0].RptParVal2 = daterange;


            LocalReport rpt1 = null;
            rpt1 = await LandInfoReportSetup.GetLocalReport("LandInfo.RptSalesSum01", listsalessum01, null, list3);

            if (rpt1 != null)
            {
                await WpfProcessClass.ViewReportInWindow(
                    rpt1: rpt1,
                    WindowTitle1: "WindowTitle1",
                    RptDisplayMode: "PrintLayout"
                );
            }
        }




        private async void btnShowSumList_Click(object sender, RoutedEventArgs e)
        {
            this.dgvSum1.ItemsSource = null;
            this.listsalessum01.Clear();
            string DateFrom1 = Convert.ToDateTime(this.dtpDateFrom.Value).ToString("dd-MMM-yyyy");
            string DateTo1 = Convert.ToDateTime(this.dtpDateTo.Value).ToString("dd-MMM-yyyy");
   
            string sumlevel = "";
            if (chkZONE.IsChecked == true) sumlevel += "Z";
            if (chkZila.IsChecked == true) sumlevel += "D";
            if (chkUpaZila.IsChecked == true) sumlevel += "U";
            if (chkMouza.IsChecked == true) sumlevel += "M";

           
            List<string> rptParts = new List<string>();
            if (chkZONE.IsChecked == true) rptParts.Add("জোন");
            if (chkZila.IsChecked == true) rptParts.Add("জেলা");
            if (chkUpaZila.IsChecked == true) rptParts.Add("উপজেলা");
            if (chkMouza.IsChecked == true) rptParts.Add("মৌজা");

            if (rptParts.Count > 0)
            {
                rpttype = string.Join(", ", rptParts) + " ভিত্তিক খতিয়ান বিক্রয়ের রিপোর্ট";
            }
            else
            {
                rpttype = "রিপোর্ট"; 
            }

            
            daterange = CustomFunctions.DateToBangla(DateFrom1)+ " হইতে " + CustomFunctions.DateToBangla(DateTo1) + " পর্যন্ত";

            string zoneid = (cmbUnit.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "";
            var pap1 = umgen.SetParamSysgetSalesSUM(zoneid, DateFrom1, DateTo1, sumlevel);
            string Jsonds1 = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (string.IsNullOrWhiteSpace(Jsonds1))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("কোনো ডাটা পাওয়া যায়নি।", this.Apptittle, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            this.listsalessum01 = CustomFunctions.JsonStringToList<CustomReportClasses.RptsalesSum01>(Jsonds1, "Table");
            int i = 1;
            foreach (var item in listsalessum01)
            {
                item.slnum = i++;
            }

            this.dgvSum1.ItemsSource = listsalessum01;
       

        }

        private void chkGroups_Click(object sender, RoutedEventArgs e)
        {




        }

        private void dgvSum1_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }
    }
}
