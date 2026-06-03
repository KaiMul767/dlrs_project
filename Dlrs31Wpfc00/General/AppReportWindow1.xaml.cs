using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Reporting.WinForms;
namespace Dlrs31Wpfc00.General
{
    /// <summary>
    /// Interaction logic for AppReportWindow1.xaml
    /// </summary>
    public partial class AppReportWindow1 : Window
    {
        public AppReportWindow1()
        {
            InitializeComponent();
        }
        public AppReportWindow1(LocalReport Rpt1, string RptDisplayMode = "PrintLayout", ZoomMode RptZoomMode = ZoomMode.PageWidth, int RptZoomPercent = 150,
          bool ShowPrintButton1 = true, bool ShowExportButton1 = true)
        {
            InitializeComponent();
            //this.rptViewer1.ProcessingMode = ProcessingMode.Local;
            var currentReportProperty = this.rptViewer1.GetType().GetProperty("CurrentReport", BindingFlags.NonPublic | BindingFlags.Instance);
            if (currentReportProperty != null)
            {
                var currentReport = currentReportProperty.GetValue(this.rptViewer1, null);
                var localReportField = currentReport.GetType().GetField("m_localReport", BindingFlags.NonPublic | BindingFlags.Instance);
                if (localReportField != null)
                {
                    localReportField.SetValue(currentReport, Rpt1);
                }
            }

            //double ScreenWidth1 = System.Windows.SystemParameters.VirtualScreenWidth;
            //double ScreenHeight1 = System.Windows.SystemParameters.VirtualScreenHeight;

            double screenWidth = System.Windows.SystemParameters.PrimaryScreenWidth;
            double screenhight = System.Windows.SystemParameters.PrimaryScreenHeight;

            if (RptDisplayMode == "Normal")
                this.rptViewer1.SetDisplayMode(DisplayMode.Normal);
            else
                this.rptViewer1.SetDisplayMode(DisplayMode.PrintLayout);

            //this.rptViewer1.ZoomMode = ZoomMode.PageWidth;
            this.rptViewer1.ShowPrintButton = ShowPrintButton1;
            this.rptViewer1.ShowExportButton = ShowExportButton1;
            //this.rptViewer1.ZoomPercent = (screenWidth <1600 ? 100 : 150);
            //this.rptViewer1.ZoomMode = ZoomMode.Percent;
            this.rptViewer1.ZoomPercent = RptZoomPercent;// (screenWidth <1600 ? 100 : 150);
            this.rptViewer1.ZoomMode = RptZoomMode;// ZoomMode.Percent;
            this.rptViewer1.RefreshReport();
        }
        public AppReportWindow1(string FileType = "PDF", string pdfName1 = "")
        {
            InitializeComponent();
            this.wfhRdlcViewer1.Visibility = Visibility.Collapsed;
            //if (File.Exists(pdfName1))
            //{
            //    this.wfhPDFViewer1.Visibility = Visibility.Visible;
            //    this.pdfViewer1.axAcroPDF1.src = pdfName1;
            //}
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;

            this.rptViewer1.RefreshReport();
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
                this.Close();
        }

        private void Window_Unloaded(object sender, RoutedEventArgs e)
        {
            //this.rptViewer1.LocalReport = null;
        }
    }
}
