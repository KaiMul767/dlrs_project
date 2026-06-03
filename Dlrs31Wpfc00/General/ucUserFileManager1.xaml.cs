using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net;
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
using Dlrs00EntityLib;

using Microsoft.Win32;
using Microsoft.WindowsAPICodePack.Dialogs;
using Renci.SshNet;
namespace Dlrs31Wpfc00.General
{
    /// <summary>
    /// Interaction logic for ucUserFileManager1.xaml
    /// </summary>
    public partial class ucUserFileManager1 : System.Windows.Controls.UserControl
    {
        private bool FrmInitialized = false;
        private string ftpuser = CustomBaseInfo.AppDocsUrlList[0].usernam;
        private string ftppass = CustomBaseInfo.AppDocsUrlList[0].passwrd;
        private string ftpStr1 = CustomBaseInfo.AppDocsUrlList[0].localip_ftp + "LMSSHARE/";

        #region --- Edited -- 29-Sep-2023

        //testing sftp
        private string sftpStr1 = "";
        string host = CustomBaseInfo.AppDocsUrlList[0].realip;// @"yourSftpServer.com";
        string username = CustomBaseInfo.AppDocsUrlList[0].usernam;//"root";
        string password = CustomBaseInfo.AppDocsUrlList[0].passwrd;//@"p4ssw0rd";
        string port = "22";
        string rootdirectory = "";
        private string folderDirectory = "/" + CustomBaseInfo.AppDocsUrlList[0].ftpdir + "/LMSSHARE/";
        #endregion  -- End of Edit

        public ucUserFileManager1()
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
                //this.GetDirectoryList(this.ftpStr1);
                await this.GetDirectoryList(this.sftpStr1 + this.lblFolderPath.Tag.ToString().Trim());
            }
        }

        private void BtnLoadFileName_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                long threshold = 5000000L;
                Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
                {
                    Title = "Select a Document",
                    Filter = "All supported documents|*.pdf;*.doc;*.xls;*.docx;*.xlsx;*.jpg;*.jpeg;*.png;*.gif|JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|Portable Network Graphic (*.png)|*.png|All Files (*.*)|*.*"
                };
                // Filter = "All supported graphics|*.jpg;*.jpeg;*.png|JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|Portable Network Graphic (*.png)|*.png"
                if (openFileDialog.ShowDialog() == false)
                    return;
                long size = new FileInfo(openFileDialog.FileName).Length;    // "File size > 5000Kb";

                if (size > threshold)
                {
                    this.txtUploadFileName.Text = "File size is more than limit 5.00 MB";// 5000KB";
                    return;
                }

                this.txtUploadFileName.Text = openFileDialog.FileName;// System.IO.Path.GetFileName(openFileDialog.FileName);
                this.txtUploadFileName.ToolTip = openFileDialog.FileName;
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("FileMan-1: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        #region Edited By Hridoy -- 30-Aug-2020
        private async Task<bool> GetDirectoryList(string ftpStr2)
        {
            SftpClient sftp = port.Length > 0 ? new SftpClient(host, int.Parse(port), username, password) : new SftpClient(host, username, password);
            try
            {
                string tag = "";

                this.lstFolder.Items.Clear();

                if (this.lblFolderPath.Tag.ToString().Length > 0 && ftpStr2 != rootdirectory)
                {

                    if ((ftpStr2.Length - 1) == ftpStr2.LastIndexOf('/'))
                    {
                        tag = ftpStr2.Substring(0, ftpStr2.LastIndexOf('/'));
                        tag = tag.Substring(0, tag.LastIndexOf('/') + 1);
                    }
                    else
                    {
                        tag = ftpStr2.Substring(0, ftpStr2.LastIndexOf('/') + 1);
                    }

                    ListBoxItem item2 = new ListBoxItem() { Content = "<Parent Directory>", Tag = tag, Uid = "DIR", Name = "", FontWeight = FontWeights.Bold };
                    this.lstFolder.Items.Add(item2);
                }
                sftp.Connect();

                sftpStr1 = ftpStr2.Length > 0 ? ftpStr2 : CustomBaseInfo.AppDocsUrlList[0].ftp_Folder + this.folderDirectory;
                rootdirectory = rootdirectory == "" ? CustomBaseInfo.AppDocsUrlList[0].ftp_Folder + this.folderDirectory : rootdirectory;

                //sftpStr1 = ftpStr2.Length > 0 ? ftpStr2 : sftp.WorkingDirectory + this.folderDirectory;
                //rootdirectory = rootdirectory == "" ? sftp.WorkingDirectory + this.folderDirectory : rootdirectory;
                var files = sftp.ListDirectory(sftpStr1);

                foreach (var item in files)
                {
                    if (item.IsDirectory)
                    {
                        ListBoxItem item2 = new ListBoxItem() { Content = "<Dir> " + item.Name, Tag = item.FullName, Uid = "DIR", FontWeight = FontWeights.Bold };
                        this.lstFolder.Items.Add(item2);
                        //this.lstFolder.Items.Add(item2);
                    }
                }
                ListBoxItem item2a = new ListBoxItem() { Content = "", Tag = "", Uid = "DIR", Height = 5, IsEnabled = false };
                this.lstFolder.Items.Add(item2a);
                foreach (var item in files)
                {
                    if (!item.IsDirectory)
                    {
                        ListBoxItem item2 = new ListBoxItem() { Content = item.Name, Tag = item.FullName, Uid = "FILE" };
                        this.lstFolder.Items.Add(item2);
                    }

                }
                sftp.Disconnect();
            }
            catch (Exception)
            {
                return await Task.FromResult(false);
                //throw;
            }
            return await Task.FromResult(true);
        }
        private async void BtnUpdateDocFile_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                SftpClient sftp = port.Length > 0 ? new SftpClient(host, int.Parse(port), username, password) : new SftpClient(host, username, password);
                sftp.Connect();
                if (!sftp.IsConnected)
                    return;
                if (this.txtUploadFileName.Text.Trim().Length == 0)
                    return;

                string fileFullName1 = this.txtUploadFileName.Text.Trim();
                string fileName1 = System.IO.Path.GetFileName(fileFullName1);
                string UploadSfptPath = this.lblFolderPath.Tag.ToString();

                UploadSfptPath = UploadSfptPath == "" ? CustomBaseInfo.AppDocsUrlList[0].ftp_Folder + this.folderDirectory : UploadSfptPath;
                // UploadSfptPath = UploadSfptPath == "" ? sftp.WorkingDirectory + this.folderDirectory : UploadSfptPath;
                if (Xceed.Wpf.Toolkit.MessageBox.Show("Confirm update document/file", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Question, MessageBoxResult.Yes) != MessageBoxResult.Yes)
                {
                    return;
                }
                var stream = new FileStream(fileFullName1, FileMode.Open);


                sftp.ChangeDirectory(UploadSfptPath);
                sftp.UploadFile(stream, fileName1);

                sftp.Disconnect();
                //uploadProgress.Visibility = Visibility.Collapsed;
                Xceed.Wpf.Toolkit.MessageBox.Show("Successfully uploaded the file " + fileName1, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);


            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Member.Gen-2: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            this.txtUploadFileName.Text = "";
            this.txtUploadFileName.Tag = null;
            this.txtUploadFileName.ToolTip = null;

            await this.GetDirectoryList(this.lblFolderPath.Tag.ToString().Trim());
        }

        private void BtnDownloadDocFile_Click(object sender, RoutedEventArgs e)
        {
            SftpClient sftp = port.Length > 0 ? new SftpClient(host, int.Parse(port), username, password) : new SftpClient(host, username, password);

            try
            {
                if (this.lstFolder.SelectedItem == null)
                    return;

                /*
                var dialog1 = new System.Windows.Forms.FolderBrowserDialog();
                var result1 = dialog1.ShowDialog();
                string FileDir1 = dialog1.SelectedPath;                 
                 */


                ListBoxItem item1 = (ListBoxItem)this.lstFolder.SelectedItem;
                if (item1.Uid == "DIR" || this.txtFileName.Tag == null)
                    return;

                string fileLink = ((ListBoxItem)this.lstFolder.SelectedItem).Tag.ToString();
                string outputpath = this.txtFileName.Tag.ToString().Trim() + "\\" + item1.Content.ToString();
                sftp.Connect();
                using (Stream fileStream = File.OpenWrite(outputpath))
                {
                    sftp.DownloadFile(fileLink, fileStream);
                }
                sftp.Disconnect();
                Xceed.Wpf.Toolkit.MessageBox.Show("Successfully downloaded the file " + outputpath, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("FileMan-1: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private string GetFolderPath(string Url)
        {
            var root = "Root" + ">" + Url.Replace(rootdirectory, "");
            if (root.Contains("/"))
            {
                root = root.Replace("/", ">");
            }
            return root;
        }


        private async void BtnCreateFolder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.txtFileName.Text.Trim() == "")
                    return;
                SftpClient sftp = port.Length > 0 ? new SftpClient(host, int.Parse(port), username, password) : new SftpClient(host, username, password);

                string subDir = this.txtFileName.Text.Trim().Replace(' ', '_');
                sftp.Connect();
                string dirpath = this.lblFolderPath.Tag.ToString();

                dirpath = dirpath == "" ? CustomBaseInfo.AppDocsUrlList[0].ftp_Folder + this.folderDirectory : dirpath;
                //dirpath = dirpath == "" ? sftp.WorkingDirectory + this.folderDirectory : dirpath;
                dirpath = dirpath.Length - 1 != dirpath.LastIndexOf('/') ? dirpath + '/' : dirpath;
                string newFolderurl = dirpath + subDir;
                sftp.CreateDirectory(newFolderurl);
                sftp.Disconnect();
                this.txtFileName.Text = "";
                this.txtFileName.Tag = null;
                this.txtFileName.ToolTip = null;
                await this.GetDirectoryList(dirpath);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("FileMan-5: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void BtnDeleteFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SftpClient sftp = port.Length > 0 ? new SftpClient(host, int.Parse(port), username, password) : new SftpClient(host, username, password);

                if (this.lstFolder.SelectedItem == null)
                    return;
                ListBoxItem item1 = (ListBoxItem)this.lstFolder.SelectedItem;
                if (item1.Uid == "DIR")
                    return;

                string filepath = item1.Tag.ToString().Trim();
                string fileNam1 = System.IO.Path.GetFileName(filepath);

                sftp.Connect();
                sftp.DeleteFile(filepath);
                if (Xceed.Wpf.Toolkit.MessageBox.Show("Confirm delete document/file\n" + fileNam1, CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
                MessageBoxImage.Question, MessageBoxResult.Yes) != MessageBoxResult.Yes)
                {
                    return;
                }
                string UploadSfptPath = this.lblFolderPath.Tag.ToString();

                UploadSfptPath = UploadSfptPath == "" ? CustomBaseInfo.AppDocsUrlList[0].ftp_Folder + this.folderDirectory : UploadSfptPath;
                //UploadSfptPath = UploadSfptPath == "" ? sftp.WorkingDirectory + this.folderDirectory : UploadSfptPath;
                //string fileNam2 = this.ftpStr1 + this.lblFolderPath.Tag.ToString() + fileNam1;

                await this.GetDirectoryList(UploadSfptPath);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("FileMan-5: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void BtnDeleteFolder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SftpClient sftp = port.Length > 0 ? new SftpClient(host, int.Parse(port), username, password) : new SftpClient(host, username, password);

                if (this.lstFolder.SelectedItem == null)
                    return;
                ListBoxItem item1 = (ListBoxItem)this.lstFolder.SelectedItem;
                if (item1.Uid != "DIR")
                    return;

                string subDir1 = item1.Tag.ToString().Trim();
                if (subDir1.Length == 0)
                    return;

                if (Xceed.Wpf.Toolkit.MessageBox.Show("Confirm remove directory/folder\n" + subDir1, CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
                MessageBoxImage.Question, MessageBoxResult.Yes) != MessageBoxResult.Yes)
                {
                    return;
                }
                sftp.Connect();
                sftp.DeleteDirectory(subDir1);
                string UploadSfptPath = this.lblFolderPath.Tag.ToString();

                UploadSfptPath = UploadSfptPath == "" ? CustomBaseInfo.AppDocsUrlList[0].ftp_Folder + this.folderDirectory : UploadSfptPath;
                //UploadSfptPath = UploadSfptPath == "" ? sftp.WorkingDirectory + this.folderDirectory : UploadSfptPath;
                sftp.Disconnect();

                await this.GetDirectoryList(UploadSfptPath);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("FileMan-5: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void BtnRenameFileFolder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SftpClient sftp = port.Length > 0 ? new SftpClient(host, int.Parse(port), username, password) : new SftpClient(host, username, password);

                if (this.lstFolder.SelectedItem == null)
                    return;

                ListBoxItem item1 = (ListBoxItem)this.lstFolder.SelectedItem;

                string DirFileName1 = item1.Tag.ToString().Trim();
                string renamedFile = this.txtUploadFileName.Text.Trim();
                if (renamedFile.Length == 0)
                    return;
                string dirpath = this.lblFolderPath.Tag.ToString().Trim();

                sftp.Connect();

                dirpath = dirpath == "" ? CustomBaseInfo.AppDocsUrlList[0].ftp_Folder + this.folderDirectory : dirpath;
                //dirpath = dirpath == "" ? sftp.WorkingDirectory + this.folderDirectory : dirpath;
                dirpath = dirpath.Length - 1 != dirpath.LastIndexOf('/') ? dirpath + '/' : dirpath;
                string newFIleName = dirpath + renamedFile;
                sftp.RenameFile(DirFileName1, newFIleName);
                await this.GetDirectoryList(dirpath);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("FileMan-7: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }
        #endregion

        #region Blocked Fro SFTP

        //private void GetDirectoryList(string ftpStr2)
        //{
        //    try
        //    {
        //        this.lstFolder.Items.Clear();

        //        if (this.lblFolderPath.Tag.ToString().Length > 0)
        //        {
        //            ListBoxItem item2 = new ListBoxItem() { Content = "<Parent Directory>", Tag = "", Uid = "DIR", FontWeight = FontWeights.Bold };
        //            this.lstFolder.Items.Add(item2);
        //        }
        //        FtpWebRequest request1 = (FtpWebRequest)WebRequest.Create(ftpStr2);
        //        request1.Method = WebRequestMethods.Ftp.ListDirectory;
        //        request1.Credentials = new NetworkCredential(this.ftpuser, this.ftppass);
        //        FtpWebResponse response1 = (FtpWebResponse)request1.GetResponse();
        //        Stream responseStream1 = response1.GetResponseStream();
        //        StreamReader reader1 = new StreamReader(responseStream1);
        //        string names1 = reader1.ReadToEnd();
        //        reader1.Close();
        //        response1.Close();
        //        List<string> DirList1 = names1.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();

        //        FtpWebRequest request2 = (FtpWebRequest)WebRequest.Create(ftpStr2);
        //        request2.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
        //        request2.Credentials = new NetworkCredential(ftpuser, ftppass);
        //        FtpWebResponse response2 = (FtpWebResponse)request2.GetResponse();
        //        Stream responseStream2 = response2.GetResponseStream();
        //        StreamReader reader2 = new StreamReader(responseStream2);
        //        string names2 = reader2.ReadToEnd();
        //        reader2.Close();
        //        response2.Close();
        //        List<string> DirList2 = names2.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
        //        int findex1 = 0;
        //        foreach (string item in DirList2)
        //        {
        //            if (item.Contains("<DIR>"))
        //            {
        //                ListBoxItem item2 = new ListBoxItem() { Content = "<Dir> " + DirList1[findex1], Tag = DirList1[findex1], Uid = "DIR", FontWeight = FontWeights.Bold };
        //                this.lstFolder.Items.Add(item2);
        //                //this.lstFolder.Items.Add(item2);
        //            }
        //            findex1++;
        //        }
        //        ListBoxItem item2a = new ListBoxItem() { Content = "", Tag = "", Uid = "DIR", Height = 5, IsEnabled = false };
        //        this.lstFolder.Items.Add(item2a);

        //        findex1 = 0;
        //        foreach (string item in DirList2)
        //        {
        //            if (!item.Contains("<DIR>"))
        //            {
        //                ListBoxItem item2 = new ListBoxItem() { Content = DirList1[findex1], Tag = DirList1[findex1], Uid = "FILE" };
        //                this.lstFolder.Items.Add(item2);
        //                //   this.lstFile.Items.Add(item2);
        //            }
        //            findex1++;
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        return;
        //        //throw;
        //    }
        //}

        //private void BtnUpdateDocFile_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        if (this.txtUploadFileName.Text.Trim().Length == 0)
        //            return;

        //        string fileFullName1 = this.txtUploadFileName.Text.Trim();
        //        string fileName1 = System.IO.Path.GetFileName(fileFullName1);

        //        if (Xceed.Wpf.Toolkit.MessageBox.Show("Confirm update document/file", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
        //            MessageBoxImage.Question, MessageBoxResult.Yes) != MessageBoxResult.Yes)
        //        {
        //            return;
        //        }
        //        string filePath1 = this.ftpStr1 + this.lblFolderPath.Tag.ToString().Trim() + fileName1;
        //        string filepath2 = fileFullName1;
        //        WebClient client = new WebClient
        //        {
        //            Credentials = new System.Net.NetworkCredential(this.ftpuser, this.ftppass)
        //        };

        //        client.UploadProgressChanged += UploadProgressChanged;
        //        client.UploadFileCompleted += UploadCompletedCallback;
        //        client.UploadFileAsync(new Uri(filePath1), "STOR", filepath2);
        //    }
        //    catch (Exception exp)
        //    {
        //        Xceed.Wpf.Toolkit.MessageBox.Show("Member.Gen-2: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
        //    }
        //    this.txtUploadFileName.Text = "";
        //    this.txtUploadFileName.Tag = null;
        //    this.txtUploadFileName.ToolTip = null;

        //    this.GetDirectoryList(this.ftpStr1 + this.lblFolderPath.Tag.ToString().Trim());
        //}


        //private void BtnDownloadDocFile_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        if (this.lstFolder.SelectedItem == null)
        //            return;

        //        ListBoxItem item1 = (ListBoxItem)this.lstFolder.SelectedItem;
        //        if (item1.Uid == "DIR" || this.txtFileName.Tag == null)
        //            return;

        //        string fileName1 = ((ListBoxItem)this.lstFolder.SelectedItem).Tag.ToString();
        //        string outputpath1 = this.txtFileName.Tag.ToString().Trim() + "\\" + fileName1;
        //        string ftpStr3 = this.ftpStr1 + this.lblFolderPath.Tag.ToString().Trim() + fileName1;
        //        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpStr3);
        //        request.Method = WebRequestMethods.Ftp.DownloadFile;

        //        //Enter FTP Server credentials.
        //        request.Credentials = new NetworkCredential(this.ftpuser, this.ftppass);
        //        request.UsePassive = true;
        //        request.UseBinary = true;
        //        request.EnableSsl = false;

        //        //Fetch the Response and read it into a MemoryStream object.
        //        FtpWebResponse response = (FtpWebResponse)request.GetResponse();
        //        using (Stream responseStream = response.GetResponseStream())
        //        {
        //            using (Stream fileStream = new FileStream(outputpath1, FileMode.CreateNew))
        //            {
        //                responseStream.CopyTo(fileStream);
        //            }
        //        }
        //        Xceed.Wpf.Toolkit.MessageBox.Show("Successfully downloaded the file " + outputpath1, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Exclamation, MessageBoxResult.OK);
        //    }
        //    catch (Exception exp)
        //    {
        //        Xceed.Wpf.Toolkit.MessageBox.Show("FileMan-1: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
        //    }
        //}

        //private void LstFolder_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        //{
        //    if (this.lstFolder.SelectedItem == null)
        //        return;

        //    string lblFolderPath2 = this.lblFolderPath.Tag.ToString();
        //    ListBoxItem item1 = (ListBoxItem)this.lstFolder.SelectedItem;
        //    if (item1.Uid == "DIR")
        //    {
        //        if (item1.Tag.ToString().Trim().Length == 0 && lblFolderPath2.Length > 0)
        //        {
        //            lblFolderPath2 = lblFolderPath2.Substring(0, lblFolderPath2.Length - 1);
        //            if (lblFolderPath2.Contains('\\'))
        //                lblFolderPath2 = lblFolderPath2.Substring(0, lblFolderPath2.LastIndexOf('\\') + 1);
        //            else
        //                lblFolderPath2 = "";
        //        }

        //        lblFolderPath2 = lblFolderPath2 + item1.Tag.ToString().Trim() + (item1.Tag.ToString().Trim().Length > 0 ? @"\" : "");

        //        this.lblFolderPath.Tag = lblFolderPath2;
        //        this.lblFolderPath.Content = "Root" + (lblFolderPath2.Length > 0 ? ">" + lblFolderPath2.Substring(0, lblFolderPath2.Length - 1).Replace('\\', '>') : "");
        //        this.lblFolderPath.ToolTip = this.lblFolderPath.Content.ToString();
        //        this.GetDirectoryList(this.ftpStr1 + lblFolderPath2);
        //        return;
        //    }
        //    if (this.txtFileName.Tag == null)
        //        return;

        //    string folder1 = this.txtFileName.Tag.ToString().Trim();
        //    string filenam1 = item1.Tag.ToString();

        //    this.txtFileName.Text = folder1 + @"\" + filenam1;
        //}


        //private void BtnCreateFolder_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        string subDir = this.txtFileName.Text.Trim().Replace(' ', '_');
        //        string currentDir = this.ftpStr1 + this.lblFolderPath.Tag.ToString() + subDir;
        //        FtpWebRequest reqFTP = (FtpWebRequest)FtpWebRequest.Create(currentDir);
        //        reqFTP.Method = WebRequestMethods.Ftp.MakeDirectory;
        //        reqFTP.UseBinary = true;
        //        reqFTP.Credentials = new NetworkCredential(this.ftpuser, this.ftppass);
        //        FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
        //        response.Close();
        //        this.txtFileName.Text = "";
        //        this.txtFileName.Tag = null;
        //        this.txtFileName.ToolTip = null;
        //        this.GetDirectoryList(this.ftpStr1 + this.lblFolderPath.Tag.ToString().Trim());
        //    }
        //    catch (Exception exp)
        //    {
        //        Xceed.Wpf.Toolkit.MessageBox.Show("FileMan-5: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
        //    }
        //}
        //private void BtnDeleteFile_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        if (this.lstFolder.SelectedItem == null)
        //            return;
        //        ListBoxItem item1 = (ListBoxItem)this.lstFolder.SelectedItem;
        //        if (item1.Uid == "DIR")
        //            return;

        //        string fileNam1 = item1.Tag.ToString().Trim();

        //        if (Xceed.Wpf.Toolkit.MessageBox.Show("Confirm delete document/file\n" + fileNam1, CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
        //        MessageBoxImage.Question, MessageBoxResult.Yes) != MessageBoxResult.Yes)
        //        {
        //            return;
        //        }
        //        string fileNam2 = this.ftpStr1 + this.lblFolderPath.Tag.ToString() + fileNam1;
        //        FtpWebRequest reqFTP = (FtpWebRequest)FtpWebRequest.Create(fileNam2);
        //        reqFTP.Method = WebRequestMethods.Ftp.DeleteFile;
        //        reqFTP.UseBinary = true;
        //        reqFTP.Credentials = new NetworkCredential(this.ftpuser, this.ftppass);
        //        FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
        //        response.Close();
        //        this.GetDirectoryList(this.ftpStr1 + this.lblFolderPath.Tag.ToString().Trim());
        //    }
        //    catch (Exception exp)
        //    {
        //        Xceed.Wpf.Toolkit.MessageBox.Show("FileMan-5: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
        //    }
        //}

        //private void BtnDeleteFolder_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        if (this.lstFolder.SelectedItem == null)
        //            return;
        //        ListBoxItem item1 = (ListBoxItem)this.lstFolder.SelectedItem;
        //        if (item1.Uid != "DIR")
        //            return;

        //        string subDir1 = item1.Tag.ToString().Trim();
        //        if (subDir1.Length == 0)
        //            return;

        //        if (Xceed.Wpf.Toolkit.MessageBox.Show("Confirm remove directory/folder\n" + subDir1, CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
        //        MessageBoxImage.Question, MessageBoxResult.Yes) != MessageBoxResult.Yes)
        //        {
        //            return;
        //        }
        //        string subDir2 = this.ftpStr1 + this.lblFolderPath.Tag.ToString() + subDir1;
        //        FtpWebRequest reqFTP = (FtpWebRequest)FtpWebRequest.Create(subDir2);
        //        reqFTP.Method = WebRequestMethods.Ftp.RemoveDirectory;
        //        reqFTP.UseBinary = true;
        //        reqFTP.Credentials = new NetworkCredential(this.ftpuser, this.ftppass);
        //        FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
        //        response.Close();
        //        this.GetDirectoryList(this.ftpStr1 + this.lblFolderPath.Tag.ToString().Trim());
        //    }
        //    catch (Exception exp)
        //    {
        //        Xceed.Wpf.Toolkit.MessageBox.Show("FileMan-5: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
        //    }
        //}

        //private void BtnRenameFileFolder_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        if (this.lstFolder.SelectedItem == null)
        //            return;

        //        ListBoxItem item1 = (ListBoxItem)this.lstFolder.SelectedItem;

        //        string DirFileName1 = item1.Tag.ToString().Trim();
        //        string renamedFile = this.txtUploadFileName.Text.Trim();
        //        if (renamedFile.Length == 0)
        //            return;

        //        string fileToMove = this.ftpStr1 + this.lblFolderPath.Tag.ToString() + DirFileName1;

        //        FtpWebRequest ftpRenameFile = (FtpWebRequest)WebRequest.Create(fileToMove);
        //        ftpRenameFile.Credentials = new NetworkCredential(this.ftpuser, this.ftppass);

        //        ftpRenameFile.Method = WebRequestMethods.Ftp.Rename;
        //        ftpRenameFile.RenameTo = renamedFile;
        //        ftpRenameFile.UseBinary = false;
        //        ftpRenameFile.UsePassive = true;
        //        FtpWebResponse renameResponse = (FtpWebResponse)ftpRenameFile.GetResponse();
        //        renameResponse.Close();
        //        this.GetDirectoryList(this.ftpStr1 + this.lblFolderPath.Tag.ToString().Trim());
        //    }
        //    catch (Exception exp)
        //    {
        //        Xceed.Wpf.Toolkit.MessageBox.Show("FileMan-7: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
        //    }
        //}

        #endregion
        private void UploadCompletedCallback(object sender, UploadFileCompletedEventArgs e)
        {
            //this.stkpMapImage.Opacity = 1;
            //this.stkpMapImage.Visibility = Visibility.Visible;
            this.stkpFileInfo.Visibility = Visibility.Collapsed;
        }

        private void UploadProgressChanged(object sender, UploadProgressChangedEventArgs e)
        {
            //this.stkpMapImage.Opacity = 0.5;
            //this.stkpMapImage.Visibility = Visibility.Collapsed;
            this.stkpFileInfo.Visibility = Visibility.Visible;
            txtbUploadpro.Text = $"{e.UserState} uploaded {(e.BytesSent / 1048576.0).ToString("0.00")} MB of {(e.TotalBytesToSend / 1048576.0).ToString("##.##")} MB. {e.ProgressPercentage} % complete...";
        }

        private void BtnLoadFolderName_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                /*
                    var dialog1 = new System.Windows.Forms.FolderBrowserDialog();
                    var result1 = dialog1.ShowDialog();
                    string FileDir1 = dialog1.SelectedPath; 
                            OR
                */

                CommonOpenFileDialog dialog = new CommonOpenFileDialog
                {
                    IsFolderPicker = true
                };
                CommonFileDialogResult result = dialog.ShowDialog();

                this.txtFileName.Text = dialog.FileName;// .DefaultDirectory.ToString();// .se .RestoreDirectory . .SelectedPath;// System.IO.Path.GetFileName(openFileDialog.FileName);
                this.txtFileName.Tag = dialog.FileName;
                this.txtFileName.ToolTip = null;
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("FileMan-1: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void LstFolder_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.lstFolder.SelectedItem == null)
                return;
            string folderPath = "";
            ListBoxItem item1 = (ListBoxItem)this.lstFolder.SelectedItem;
            if (item1.Uid == "DIR")
            {
                folderPath = item1.Tag.ToString().Trim();
                this.lblFolderPath.Tag = folderPath;
                this.lblFolderPath.ToolTip = this.lblFolderPath.Content = GetFolderPath(folderPath);
                await this.GetDirectoryList(folderPath);
                return;
            }


            if (this.txtFileName.Tag == null)
                return;

            string folder1 = this.txtFileName.Tag.ToString().Trim();
            string filenam1 = item1.Tag.ToString();

            this.txtFileName.Text = folder1 + @"\" + filenam1;
        }

        private void LstFolder_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
            {
                this.LstFolder_MouseDoubleClick(null, null);
                if (this.lstFolder.Items.Count > 0)
                    this.lstFolder.SelectedIndex = 0;
            }
        }

        private void BtnGetForRename_Click(object sender, RoutedEventArgs e)
        {
            this.txtUploadFileName.Text = "";

            if (this.lstFolder.SelectedItem == null)
                return;

            ListBoxItem item1 = (ListBoxItem)this.lstFolder.SelectedItem;

            string DirFileName1 = item1.Tag.ToString().Trim();
            if (DirFileName1.Length == 0)
                return;

            this.txtUploadFileName.Text = DirFileName1;
        }
    }
}
