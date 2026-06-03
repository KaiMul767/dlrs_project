using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using System.Globalization;
namespace Dlrs31Wpfc00
{
    public class DlrsAppCtrlCalsses1
    {
    }
   
    #region RDLC report direct printing class
    public class RdlcDirectPrint
    {
        private int m_currentPageIndex;
        private IList<Stream> m_streams;


        // Export the given report as an EMF (Enhanced Metafile) file.
        public async Task<bool> PrintReport(LocalReport report1, string PageSize = "A4", string PrinterName = "")
        {
            /*
                MarginTop = ReportViewer1.LocalReport.GetDefaultPageSettings.Margins.Top
                MarginLeft = ReportViewer1.LocalReport.GetDefaultPageSettings.Margins.Left
                MarginRight = ReportViewer1.LocalReport.GetDefaultPageSettings.Margins.Right
                MarginBottom = ReportViewer1.LocalReport.GetDefaultPageSettings.Margins.Bottom
              
                <PageHeight>11.69in</PageHeight>
                <PageWidth>8.27in</PageWidth>
                <LeftMargin>0.5in</LeftMargin>
                <RightMargin>0.25in</RightMargin>
                <TopMargin>0.5in</TopMargin>
                <BottomMargin>0.25in</BottomMargin>

             * For DeviceInfo Setup Pleae Visit -- Hafiz
              https://msdn.microsoft.com/en-us/library/hh231593.aspx
   

                string deviceInfo =
                  @"<DeviceInfo>
                    <OutputFormat>EMF</OutputFormat>
                    <PageWidth>8.25in</PageWidth>
                    <PageHeight>11.75in</PageHeight>
                    <MarginTop>0.5in</MarginTop>
                    <MarginLeft>0.75in</MarginLeft>
                    <MarginRight>0.25in</MarginRight>
                    <MarginBottom>0.25in</MarginBottom>
                </DeviceInfo>";
            */

            ReportPageSettings ps1 = report1.GetDefaultPageSettings();
            string pageWidth1 = (ps1.PaperSize.Width / 100.00).ToString("##0.00").Trim();
            string pageHeight1 = (ps1.PaperSize.Height / 100.00).ToString("##0.00").Trim();
            string topmargin1 = (ps1.Margins.Top / 100.00).ToString("##0.00").Trim();
            string leftMargin1 = (ps1.Margins.Left / 100.00).ToString("##0.00").Trim();
            string rightMargin1 = (ps1.Margins.Right / 100.00).ToString("##0.00").Trim();
            string bottomMargin1 = (ps1.Margins.Bottom / 100.00).ToString("##0.00").Trim();

            string deviceInfo1 =
              @"<DeviceInfo>" +
                "<OutputFormat>EMF</OutputFormat>" +
                "<PageWidth>" + (ps1.IsLandscape ? pageHeight1 : pageWidth1) + "in</PageWidth>" +
                "<PageHeight>" + (ps1.IsLandscape ? pageWidth1 : pageHeight1) + "in</PageHeight>" +
                "<MarginTop>" + topmargin1 + "in</MarginTop>" +
                "<MarginLeft>" + leftMargin1 + "in</MarginLeft>" +
                "<MarginRight>" + rightMargin1 + "in</MarginRight>" +
                "<MarginBottom>" + bottomMargin1 + "in</MarginBottom>" +
            "</DeviceInfo>";

            //MessageBox.Show(ps1.PaperSize.Kind + "\n" + deviceInfo1);

            Warning[] warnings;
            m_streams = new List<Stream>();
            //report1.Render("Image", deviceInfo, CreateStream,  out warnings);
            report1.Render("Image", deviceInfo1, CreateStream, out warnings);

            foreach (Stream stream in m_streams)
                stream.Position = 0;

            if (m_streams == null || m_streams.Count == 0)
                throw new Exception("Error: no stream to print.");
            PrintDocument printDoc = new PrintDocument();
            printDoc.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize(ps1.PaperSize.Kind.ToString(),
                                                                                            int.Parse(ps1.PaperSize.Width.ToString()),
                                                                                            int.Parse(ps1.PaperSize.Height.ToString()));
            printDoc.DefaultPageSettings.Landscape = (ps1.IsLandscape);
            //PrintDocument pd = new PrintDocument();
            //pd.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("PaperA4", 840, 1180);
            //pd.Print();
            if (PrinterName.Length > 0)
                printDoc.PrinterSettings.PrinterName = PrinterName; // "ASIT_SLK-TE321"

            if (!printDoc.PrinterSettings.IsValid)
            {
                throw new Exception("Error: cannot find the default printer.");
            }
            else
            {
                printDoc.PrintPage += new PrintPageEventHandler(PrintPage);
                m_currentPageIndex = 0;
                printDoc.Print();
            }
            return await Task.FromResult(true);
        }
        private Stream CreateStream(string name, string fileNameExtension, Encoding encoding, string mimeType, bool willSeek)
        {
            Stream stream = new MemoryStream();
            m_streams.Add(stream);
            return stream;
        }
        private void PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs ev)
        {
            Metafile pageImage = new Metafile(m_streams[m_currentPageIndex]);

            // Adjust rectangular area with printer margins.
            System.Drawing.Rectangle adjustedRect = new System.Drawing.Rectangle(
                ev.PageBounds.Left - (int)ev.PageSettings.HardMarginX,
                ev.PageBounds.Top - (int)ev.PageSettings.HardMarginY,
                ev.PageBounds.Width,
                ev.PageBounds.Height);

            // Draw a white background for the report
            ev.Graphics.FillRectangle(System.Drawing.Brushes.White, adjustedRect);

            // Draw the report content
            ev.Graphics.DrawImage(pageImage, adjustedRect);

            // Prepare for the next page. Make sure we haven't hit the end.
            m_currentPageIndex++;
            ev.HasMorePages = (m_currentPageIndex < m_streams.Count);
        }

        public void Dispose()
        {
            if (m_streams != null)
            {
                foreach (Stream stream in m_streams)
                    stream.Close();
                m_streams = null;
            }
        }

    }

    public static class DlrsAppImageManager
    {
        public static Bitmap ResizeImaze(Bitmap bitmap1 = null, int expWidth = 640, int expHeight = 480)
        {
            try
            {
                Bitmap bitmap2 = new Bitmap(expWidth, expHeight);

                double ratioX = (double)bitmap2.Width / (double)bitmap1.Width;
                double ratioY = (double)bitmap2.Height / (double)bitmap1.Height;
                double ratio = ratioX < ratioY ? ratioX : ratioY;

                int newHeight = Convert.ToInt32(bitmap1.Height * ratio);
                int newWidth = Convert.ToInt32(bitmap1.Width * ratio);

                using (Graphics g = Graphics.FromImage(bitmap2))
                {
                    g.DrawImage(bitmap1, 0, 0, newWidth, newHeight);
                }

                return bitmap2;
            }
            catch
            {
                return null;
            }
        }
    }
    #endregion
    #region TreeView Customization Class
    // This class is used for managing Treeviews in Code Book entry forms.
    // Used in Content\HmsResDict01.xaml resource file
    public class TreeViewLineConverter : IValueConverter
    {
        // Used in LmsResDict01.xaml for controlling TreeViewItem Style
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            TreeViewItem item = (TreeViewItem)value;
            ItemsControl ic = ItemsControl.ItemsControlFromItemContainer(item);
            return ic.ItemContainerGenerator.IndexFromContainer(item) == ic.Items.Count - 1;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return false;
        }
    }



    #endregion

}
