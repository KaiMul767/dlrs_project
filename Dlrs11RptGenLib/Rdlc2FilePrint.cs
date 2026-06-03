using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Configuration;
using System.Windows.Forms;
using System.Reflection;
using static System.Net.Mime.MediaTypeNames;
namespace Dlrs11RptGenLib
{
    public static class Rdlc2FilePrint
    {
        public static async Task<bool> PrintPDFView(LocalReport rpt1 = null, string RenderFileName1 = "", bool OpeFile1 = true)
        {
            try
            {
                await PrintToFile(rpt1, "PDF", RenderFileName1, OpeFile1);
            }
            catch (Exception)
            {
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }
        public static async Task<string> PrintPdfFile(LocalReport rpt1 = null, string RenderFileName1 = "", bool OpeFile1 = true)
        {
            try
            {
                return await PrintToFile(rpt1, "PDF2", RenderFileName1, OpeFile1);
            }
            catch (Exception)
            {
                return await Task.FromResult("XXXXXXXXXXXXXXXXXXX");
            }
        }

        public static async Task<bool> PrintWordView(LocalReport rpt1 = null, string RenderFileName1 = "", bool OpeFile1 = true)
        {
            try
            {
                await PrintToFile(rpt1, "Word", RenderFileName1, OpeFile1);
            }
            catch (Exception)
            {
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }

        public static async Task<bool> PrintExcelView(LocalReport rpt1 = null, string RenderFileName1 = "", bool OpeFile1 = true)
        {
            try
            {
                await PrintToFile(rpt1, "Excel", RenderFileName1, OpeFile1);
            }
            catch (Exception)
            {
                return await Task.FromResult(false);
            }
            return await Task.FromResult(true);
        }

        private static async Task<string> PrintToFile(LocalReport rpt1 = null, string RenderFormat1 = "PDF", string RenderFileName1 = "", bool OpeFile1 = true, string deviceInfo1 = null)
        {
            try
            {
                if (rpt1 == null)
                    return "XXXXXXXXXXXXXXXXXXX";

                if (!(RenderFormat1 == "PDF" || RenderFormat1 == "PDF2" || RenderFormat1 == "Word" || RenderFormat1 == "Excel"))
                    return "XXXXXXXXXXXXXXXXXXX";

                Warning[] warnings;
                string[] streamids;
                string mimeType;
                string encoding;
                string extension;
                int rnd1 = new Random().Next(10000, 99999);

                string RenderFormat2 = (RenderFormat1 == "PDF" || RenderFormat1 == "PDF2" ? "PDF" : RenderFormat1);
                //var deviceInfo = @"<DeviceInfo><EmbedFonts>None</EmbedFonts></DeviceInfo>";
                deviceInfo1 = @"<DeviceInfo><EmbedFonts>SolaimanLipi</EmbedFonts></DeviceInfo>";

                byte[] bytes = rpt1.Render(RenderFormat2, deviceInfo1, out mimeType, out encoding, out extension, out streamids, out warnings);
                // byte[] bytes = rpt1.Render(RenderFormat2, null, out mimeType, out encoding, out extension, out streamids, out warnings);

                string fileExt = (RenderFormat1 == "PDF" || RenderFormat1 == "PDF2" ? ".pdf" : (RenderFormat1 == "Word" ? ".doc" : (RenderFormat1 == "Excel" ? ".xls" : ".xxx")));
                //string FilePath = Environment.GetEnvironmentVariable("TEMP") + "\\R" + rnd1 + fileExt;// ".xls";
                string FilePath = Path.GetTempPath() + "R" + rnd1 + fileExt;// ".xls";
                //string FilePath = "R" + rnd1 + fileExt;// ".xls";
                if (RenderFileName1.Length > 0)
                    FilePath = RenderFileName1 + "-" + rnd1 + fileExt;

                FileStream fs = new FileStream(FilePath, FileMode.Create);  //(FPath + "\\test.pdf", FileMode.Create);//(@"C:\Temps\test.pdf", FileMode.Create);
                fs.Write(bytes, 0, bytes.Length);
                fs.Close();
                if (OpeFile1 == false)
                    return await Task.FromResult(FilePath);

                if (RenderFormat1 == "PDF2")
                    return await Task.FromResult(FilePath);

                //myProcess.StartInfo.FileName = "AcroRd32"; //"AcroRd32.exe";//not the full application path
                string ProcessfileName = (RenderFormat1 == "PDF" ? "chrome" : (RenderFormat1 == "Word" ? "winword" : (RenderFormat1 == "Excel" ? "excel" : "xxxxx")));
                Process myProcess = new Process();
                myProcess.StartInfo.FileName = ProcessfileName;// "excel"; //"chrome.exe";//not the full application path
                //myProcess.StartInfo.FileName = "firefox"; //"firefox.exe";//not the full application path
                myProcess.StartInfo.Arguments = fs.Name;// ToString();// @"C:\Temps\test.pdf"; //"/A \"page=2=OpenActions\" C:\\example.pdf";
                myProcess.Start();
                //return FilePath;
                return await Task.FromResult(FilePath);
            }
            catch (Exception exp)
            {
                //return "XXXXXXXXXXXXXXXXXXX";
                return await Task.FromResult("XXXXXXXXXXXXXXXXXXX");
            }
        }

        public static async Task<bool> ViewOpenFile(string RenderFormat1 = "PDF", string FileName1 = "")
        {
            if (FileName1.Length == 0)
                return false;
            if (!File.Exists(FileName1))
                return await Task.FromResult(false);

            //myProcess.StartInfo.FileName = "AcroRd32"; //"AcroRd32.exe";//not the full application path
            string ProcessfileName = (RenderFormat1 == "PDF" ? "chrome" : (RenderFormat1 == "Word" ? "winword" : (RenderFormat1 == "Excel" ? "excel" : "xxxxx")));
            Process myProcess = new Process();
            myProcess.StartInfo.FileName = ProcessfileName;// "excel"; //"chrome.exe";//not the full application path
                                                           //myProcess.StartInfo.FileName = "firefox"; //"firefox.exe";//not the full application path
            myProcess.StartInfo.Arguments = FileName1;// fs.Name;// ToString();// @"C:\Temps\test.pdf"; //"/A \"page=2=OpenActions\" C:\\example.pdf";
            myProcess.Start();
            return await Task.FromResult(true);
        }

        //---------- Following are Extra Inactive Code ---------------------------------
        public static async Task<bool> PrintPDFs(string pdfFileName)
        {
            try
            {
                Process proc = new Process();
                proc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                proc.StartInfo.Verb = "print";

                //Define location of adobe reader/command line
                //switches to launch adobe in "print" mode
                //proc.StartInfo.FileName = @"C:\Program Files (x86)\Adobe\Reader 11.0\Reader\AcroRd32.exe";
                var productAttribute = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>();
                string productName = productAttribute?.Product ?? "UnknownProduct";

                //string ii = System.IO.Path.Combine(Environment.CurrentDirectory, Application.ProductName + ".EXE");
                string ii = System.IO.Path.Combine(Environment.CurrentDirectory, productName + ".EXE");
                Configuration Config1 = ConfigurationManager.OpenExeConfiguration(ii);
                ii = Config1.AppSettings.Settings["PDFReader"].Value.ToString().Trim();

                proc.StartInfo.FileName = ii;// @"C:\Program Files\Adobe\Reader 10.0\Reader\AcroRd32.exe";
                proc.StartInfo.Arguments = String.Format(@"/p /h {0}", pdfFileName);
                proc.StartInfo.UseShellExecute = false;
                proc.StartInfo.CreateNoWindow = true;

                proc.Start();
                proc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                if (proc.HasExited == false)
                {
                    proc.WaitForExit(10000);
                }

                proc.EnableRaisingEvents = true;

                proc.Close();
                KillAdobe("AcroRd32");
                return await Task.FromResult(true);
            }
            catch
            {
                return await Task.FromResult(false);
            }
        }

        //For whatever reason, sometimes adobe likes to be a stage 5 clinger.
        //So here we kill it with fire.
        private static bool KillAdobe(string name)
        {
            foreach (Process clsProcess in Process.GetProcesses().Where(
                            clsProcess => clsProcess.ProcessName.StartsWith(name)))
            {
                clsProcess.Kill();
                return true;
            }
            return false;
        }
    }//END Class
    /*
     * // using iTextsharp
     
    public static void CombineMultiplePDFs(string[] fileNames, string outFile)
    {
        int pageOffset = 0;
        ArrayList master = new ArrayList();
        int f = 0;
        Document document = null;
        PdfCopy writer = null;
        while (f < fileNames.Length)
        {
            // we create a reader for a certain document
            PdfReader reader = new PdfReader(fileNames[f]);
            reader.ConsolidateNamedDestinations();
            // we retrieve the total number of pages
            int n = reader.NumberOfPages;
            pageOffset += n;
            if (f == 0)
            {
                // step 1: creation of a document-object
                document = new Document(reader.GetPageSizeWithRotation(1));
                // step 2: we create a writer that listens to the document
                writer = new PdfCopy(document, new FileStream(outFile, FileMode.Create));
                // step 3: we open the document
                document.Open();
            }
            // step 4: we add content
            for (int i = 0; i < n; )
            {
                ++i;
                if (writer != null)
                {
                    PdfImportedPage page = writer.GetImportedPage(reader, i);
                    writer.AddPage(page);
                }
            }
            PRAcroForm form = reader.AcroForm;
            if (form != null && writer != null)
            {
                writer.CopyAcroForm(reader);
            }
            f++;
        }
        // step 5: we close the document
        if (document != null)
        {
            document.Close();
        }
    }
     */


    /*
     * 
     protected void convertToImageButton_Click(object sender, EventArgs e)
{
 // Create a HTML to Image converter object with default settings
 HtmlToImageConverter htmlToImageConverter = new HtmlToImageConverter();

 // Set license key received after purchase to use the converter in licensed mode
 // Leave it not set to use the converter in demo mode
 htmlToImageConverter.LicenseKey = "4W9+bn19bn5ue2B+bn1/YH98YHd3d3c=";

 // Set HTML Viewer width in pixels which is the equivalent in converter of the browser window width
 htmlToImageConverter.HtmlViewerWidth = int.Parse(htmlViewerWidthTextBox.Text);

 // Set HTML viewer height in pixels to convert the top part of a HTML page 
 // Leave it not set to convert the entire HTML
 if (htmlViewerHeightTextBox.Text.Length > 0)
 htmlToImageConverter.HtmlViewerHeight = int.Parse(htmlViewerHeightTextBox.Text);

 // Set if the created image has a transparent background
 htmlToImageConverter.TransparentBackground = SelectedImageFormat() == System.Drawing.Imaging.ImageFormat.Png ? transparentBackgroundCheckBox.Checked : false;

 // Set the maximum time in seconds to wait for HTML page to be loaded 
 // Leave it not set for a default 60 seconds maximum wait time
 htmlToImageConverter.NavigationTimeout = int.Parse(navigationTimeoutTextBox.Text);

 // Set an adddional delay in seconds to wait for JavaScript or AJAX calls after page load completed
 // Set this property to 0 if you don't need to wait for such asynchcronous operations to finish
 if (conversionDelayTextBox.Text.Length > 0)
 htmlToImageConverter.ConversionDelay = int.Parse(conversionDelayTextBox.Text);

 System.Drawing.Image[] imageTiles = null;

 if (convertUrlRadioButton.Checked)
 {
 string url = urlTextBox.Text;

 // Convert the HTML page given by an URL to a set of Image objects
 imageTiles = htmlToImageConverter.ConvertUrlToImageTiles(url);
 }
 else
 {
 string htmlString = htmlStringTextBox.Text;
 string baseUrl = baseUrlTextBox.Text;

 // Convert a HTML string with a base URL to a set of Image objects
 imageTiles = htmlToImageConverter.ConvertHtmlToImageTiles(htmlString, baseUrl);
 }

 // Save the first image tile to a memory buffer

 System.Drawing.Image outImage = imageTiles[0];

 // Create a memory stream where to save the image
 System.IO.MemoryStream imageOutputStream = new System.IO.MemoryStream();

 // Save the image to memory stream
 outImage.Save(imageOutputStream, SelectedImageFormat());

 // Write the memory stream to a memory buffer
 imageOutputStream.Position = 0;
 byte[] outImageBuffer = imageOutputStream.ToArray();

 // Close the output memory stream
 imageOutputStream.Close();

 // Send the image as response to browser

 string imageFormatName = imageFormatComboBox.SelectedValue.ToLower();

 // Set response content type
 Response.AddHeader("Content-Type", "image/" + (imageFormatName == "jpg" ? "jpeg" : imageFormatName));

 // Instruct the browser to open the image file as an attachment or inline
 Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}; size={1}", "HTML_to_Image." + imageFormatName, outImageBuffer.Length.ToString()));

 // Write the image buffer to HTTP response
 Response.BinaryWrite(outImageBuffer);

 // End the HTTP response and stop the current page processing
 Response.End();
}
     
     */
}
