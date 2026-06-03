using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs31Wpfc00.UserControls;
using DocumentFormat.OpenXml.EMMA;
using MS.WindowsAPICodePack.Internal;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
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
using System.Windows.Threading;
using Windows.Devices.Geolocation;
using static Azure.Core.HttpHeader;


namespace Dlrs31Wpfc00.General
{
    /// <summary>
    /// Interaction logic for ucTerminalConfig1.xaml
    /// </summary>
    public partial class ucTerminalConfig1 : System.Windows.Controls.UserControl
    {
        private List<CustomClasses.ResInfCodeBook> LocalStaffList = new List<CustomClasses.ResInfCodeBook>();
        private List<CustomClasses.UserInterfaceAuth.AppUserList> TerminalUserList = new List<CustomClasses.UserInterfaceAuth.AppUserList>();
        private List<CustomClasses.UserInterfaceAuth.AppUserList> UserList1Master = new List<CustomClasses.UserInterfaceAuth.AppUserList>();

        private List<CustomClasses.ResInfCodeBook> TerminalList = new List<CustomClasses.ResInfCodeBook>();
        private List<CustomClasses.TerminalComponent> TerminalComponentList2 = new List<CustomClasses.TerminalComponent>();

        private uimLisGeneral uimGen1 = new uimLisGeneral();

        private bool FrmInitialized = false;
        private string Position1 = "";
        private double Latitude1 = 0.00;
        private double Longitude1 = 0.00;
        private string pubIp1 = "";
        private ManualResetEvent ResetExcelCreated;
        private Thread ExcelThread;
        public CustomClasses.GeoRootObject rootObject1 = new CustomClasses.GeoRootObject();
        public ucTerminalConfig1()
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
                this.stkpDetails.Visibility = Visibility.Hidden;
                this.FrmInitialized = true;
                await this.GetUserList();
                this.btnFind_Click(null, null);
            }
        }

        private async Task<bool> GetUserList()
        {
            string ZoneToFind = "%";
            string ZoneUser = "%";
            var pap1 = this.uimGen1.SetParamSysUserList(ZoneToFind, ZoneUser);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.UserList1Master = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.AppUserList>(JsonDs1a, "Table");

            this.LocalStaffList = CustomBaseInfo.StaffList.CopyList();
            this.autoUserSearch.ContextMenu.Items.Clear();
            foreach (CustomClasses.ResInfCodeBook item in this.LocalStaffList) // WpfProcessClass.StaffList)
            {
                item.resdesc1 = item.resdesc1.Substring(6).Trim();
                    var lst1 = this.UserList1Master.FindAll(x => x.rescode == item.rescode).ToList();
                    if (lst1.Count > 0)
                        item.resdesc1 = item.resdesc1.Trim() + " (সাইন-ইন আইডি : " + lst1[0].signinnam.Trim() + ")";
                    else
                        item.rowid = -1;
                    MenuItem mnu1 = new MenuItem { Header = item.resdesc1.Trim(), Tag = item.rescode, ToolTip = item.resdesc1 };
                    mnu1.Click += this.autoUserSearch_ContextMenu_MouseClick;
                    this.autoUserSearch.ContextMenu.Items.Add(mnu1);
            }
            this.LocalStaffList = this.LocalStaffList.FindAll(x => x.rowid >= 0).ToList();
            return await Task.FromResult(true);
        }
        private void autoUserSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            try
            {
                this.autoUserSearch.ItemsSource = this.LocalStaffList; // WpfProcessClass.StaffList;
                this.autoUserSearch.SelectedValue = ((MenuItem)sender).Tag.ToString().Trim();

            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("UserCfg-01: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void btnFind_Click(object sender, RoutedEventArgs e)
        {
            this.dgvRetInfo.ItemsSource = null;
            this.dgvTerminals.ItemsSource = null;
            this.lblSlNoR.Content = "";
            this.lblTermNameR.Content = "";
            this.lblTermIdR.Content = "";
            this.TerminalComponentList2.Clear();
            this.TerminalList.Clear();
            string _TerminalSlNo1 = "%" + this.txtTermIdF.Text.Trim() + "%";
            string _TerminalName1 = "%" + this.txtTermNameF.Text.Trim() + "%";

            var pap1 = uimGen1.SetParamSysRetriveTerminalConfig(CompCode: "0000", TerminalSlNo1: _TerminalSlNo1, TerminalName1: _TerminalName1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            var list2 = CustomFunctions.JsonStringToList<CustomClasses.TerminalInfo>(JsonDs1a, "Table");
            int sl1 = 1;
            foreach (var item in list2)
            {
                var item1 = new CustomClasses.ResInfCodeBook()
                {
                    slnum = sl1.ToString(),
                    comcod = "0000",
                    rescode = item.termsl,
                    resdesc = item.termid,
                    restype = item.termdes,
                    restdes = "", //item.termcfg,
                    resunit = item.termrmrk,
                    resphone = "",
                    resemail = "",
                    rowid = item.rowid,
                    rowtime = item.rowtime,
                    rescode1 = "",
                    resdesc1 = ""
                };
                this.TerminalList.Add(item1);
                sl1++;
            }

            //DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);

            //foreach (DataRow dr1 in ds1.Tables[0].Rows)
            //{
            //    // termsl, termid, termdes, termcfg, termrmrk, rowid, rowtime
            //    var item1 = new CustomClasses.ResInfCodeBook()
            //    {
            //        slnum = sl1.ToString(),
            //        comcod = "0000",
            //        rescode = dr1["termsl"].ToString(),
            //        resdesc = dr1["termid"].ToString(),
            //        restype = dr1["termdes"].ToString(),
            //        restdes = "", //dr1["termcfg"].ToString(),
            //        resunit = dr1["termrmrk"].ToString(),
            //        resphone = "",
            //        resemail = "",
            //        rowid = Convert.ToInt64(dr1["rowid"]),
            //        rowtime = Convert.ToDateTime(dr1["rowtime"]),
            //        rescode1 = "",
            //        resdesc1 = ""
            //    };
            //    this.TerminalList.Add(item1);
            //    sl1++;
            //}
            this.TerminalList = this.TerminalList.OrderBy(x => x.resdesc).ThenBy(y => y.rescode).ToList();
            sl1 = 1;
            foreach (var item in this.TerminalList)
            {
                item.slnum = sl1.ToString();
                sl1++;
            }

            this.dgvTerminals.ItemsSource = this.TerminalList;
        }
        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            string tagRpt1 = ((ComboBoxItem)this.cmbReport.SelectedItem).Tag.ToString();
            string tagPrn1 = ((ComboBoxItem)this.cmbOutputOption.SelectedItem).Tag.ToString();
            if (tagPrn1 == "EXCEL")
            {
                ResetExcelCreated = new ManualResetEvent(false);

                if (tagRpt1 == "TERMLIST" && tagPrn1 == "EXCEL")
                    this.ExcelThread = new Thread(this.TerminalList2ExcelFile);
                // await this.TerminalList2ExcelFile();
                else if (tagRpt1 == "TERMDETAILS" && tagPrn1 == "EXCEL")
                    this.ExcelThread = new Thread(this.TerminalDetails2ExcelFile);
                //await this.TerminalDetails2ExcelFile();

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
        private void TerminalList2ExcelFile()
        {

        }
        private void TerminalDetails2ExcelFile()
        {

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
        private async void btnUpdateComponentsInfo_Click(object sender, RoutedEventArgs e)
        {
            await WpfProcessClass.UpdateTerminalConfiguration();
        }

        private async void btnShowComponents_Click(object sender, RoutedEventArgs e)
        {
            this.ListBoxUserList.ItemsSource = null;
            this.TerminalUserList.Clear();
            this.dgvRetInfo.ItemsSource = null;
            await CustomFunctions.GetTerminalConfiguration();
            this.TerminalComponentList2.Clear();
            this.TerminalComponentList2 = CustomBaseInfo.TerminalComponentList1.CopyList();
            this.dgvRetInfo.ItemsSource = this.TerminalComponentList2;
            this.lblSlNoR.Content = "1";
            this.lblTermNameR.Content = CustomBaseInfo.AppTerminalName;
            this.lblTermIdR.Content = CustomBaseInfo.AppTerminalSlNo;


            var item1s = this.TerminalList.FindAll(x => x.rescode == this.TerminalComponentList2[0].tsl).ToList();
            if (item1s.Count == 0)
                return;
            this.lblSlNoR.Content = item1s[0].slnum;
            this.lblTermNameR.Content = item1s[0].resdesc;
            this.lblTermIdR.Content = item1s[0].rescode;
            int index1 = int.Parse(item1s[0].slnum) - 1;
            var item21 = (CustomClasses.ResInfCodeBook)this.dgvTerminals.Items[index1];
            this.dgvTerminals.ScrollIntoView(item21);
            this.dgvTerminals.SelectedItem = item21;
            await RetriveTerminalUserList(item21.rescode);
        }

        private async void btnRetriveComponentsInfo_Click(object sender, RoutedEventArgs e)
        {
            this.ListBoxUserList.ItemsSource = null;
            this.TerminalUserList.Clear();
            this.dgvRetInfo.ItemsSource = null;
            if (this.dgvTerminals.SelectedItem == null)
                return;

            var item1 = this.dgvTerminals.SelectedItem as CustomClasses.ResInfCodeBook;
            this.lblSlNoR.Content = item1.slnum;
            this.lblTermNameR.Content = item1.resdesc;
            this.lblTermIdR.Content = item1.rescode;
            this.TerminalComponentList2 = await WpfProcessClass.RetriveTerminalConfiguration(_TerminalSlNo1: item1.rescode, _TerminalName1: item1.resdesc);

            await RetriveTerminalUserList(item1.rescode);
            //if (this.TerminalComponentList2 != null)
            //{
            //    if (this.TerminalComponentList2.Count > 0)
            //    {
            //        this.stkpDetails.Visibility = Visibility.Visible;
            //        this.dgvRetInfo.ItemsSource = this.TerminalComponentList2;
            //        var pap1 = uimGen1.SetParamSysRetriveTerminalUser(CompCode: "0000", TerminalSlNo1: item1.rescode, UserID1: "%");

            //        string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            //        if (JsonDs1a == null)
            //            return;

            //        this.TerminalUserList = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.AppUserList>(JsonDs1a, "Table");

            //        int sl1 = 1;
            //        foreach (var item in this.TerminalUserList)
            //        {
            //            item.slnum = sl1.ToString("#") + ".";
            //            sl1++;
            //        }

            //        this.ListBoxUserList.ItemsSource = this.TerminalUserList;
            //    }
            //}
        }
        private async Task<bool> RetriveTerminalUserList(string item1_rescode)
        {
            if (this.TerminalComponentList2 != null)
            {
                if (this.TerminalComponentList2.Count > 0)
                {
                    this.stkpDetails.Visibility = Visibility.Visible;
                    this.dgvRetInfo.ItemsSource = this.TerminalComponentList2;
                    var pap1 = uimGen1.SetParamSysRetriveTerminalUser(CompCode: "0000", TerminalSlNo1: item1_rescode, UserID1: "%");

                    string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                    if (JsonDs1a == null)
                        return await Task.FromResult(false);

                    this.TerminalUserList = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.AppUserList>(JsonDs1a, "Table");

                    int sl1 = 1;
                    foreach (var item in this.TerminalUserList)
                    {
                        item.slnum = sl1.ToString("#") + ".";
                        item.namedsg = item.rescode.Substring(6,6) + " - " + item.namedsg.Trim();
                        sl1++;
                    }

                    this.ListBoxUserList.ItemsSource = this.TerminalUserList;
                }
            }
            return await Task.FromResult(true);
        }



        private void dgvTerminals_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            this.btnRetriveComponentsInfo_Click(null, null);
        }
        private void dgvTerminals_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvTerminals.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvTerminals.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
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
            //WpfProcessClass.StaffList.Where((x, match) => (x.rescode + x.resdesc).ToLower().Trim().Contains(Pattern.ToLower().Trim())
            this.LocalStaffList.Where((x, match) => (x.rescode + x.resdesc1).ToLower().Trim().Contains(Pattern.ToLower().Trim())).Take(100));
            return await Task.FromResult(list1);
        }
        private void autoUserSearch_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            this.autoUserSearch.ContextMenu.IsOpen = true;
        }
        private void btnAddUser_Click(object sender, RoutedEventArgs e)
        {
            if (this.autoUserSearch.SelectedValue == null)
                return;

            var rescode1 = this.autoUserSearch.SelectedValue.ToString();

            var list1 = this.UserList1Master.FindAll(x => x.rescode == rescode1).ToList();
            this.ListBoxUserList.ItemsSource = null;
            if (list1.Count > 0)
            {
                var List2 = this.TerminalUserList.FindAll(x => x.rescode == rescode1).ToList();
                if (List2.Count > 0)
                    return;
                string sln1 = (this.TerminalUserList.Count + 1).ToString("#") + ".";

                var obj1 = new CustomClasses.UserInterfaceAuth.AppUserList()
                {
                    slnum = sln1, // list1[0].slnum,
                    comcod = list1[0].comcod,
                    rescode = list1[0].rescode,
                    signinnam = list1[0].signinnam,
                    namedsg = list1[0].namedsg,
                    userrmrk = list1[0].userrmrk,
                    userpass = list1[0].userpass,
                    comsnam = list1[0].comsnam
                };
                this.TerminalUserList.Add(obj1);
            }
            this.ListBoxUserList.ItemsSource = this.TerminalUserList;
            this.autoUserSearch.SelectedValue = null;
        }
        private void dgvTerminals_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key != Key.Return)
                return;
            this.btnRetriveComponentsInfo_Click(null, null);
        }
        private async void btnUpdateUser_Click(object sender, RoutedEventArgs e)
        {
            DataTable tblu1 = new DataTable("tblU");
            tblu1.Columns.Add(new DataColumn("cod", typeof(string)));
            foreach (var item in this.TerminalUserList)
            {
                DataRow dr1 = tblu1.NewRow();
                dr1["cod"] = item.rescode;
                tblu1.Rows.Add(dr1);
            }
            DataSet ds1a = new DataSet("dsU");
            ds1a.Tables.Add(tblu1);
            string TerminalSlNo1 = this.lblTermIdR.Content.ToString();

            var pap1 = uimGen1.SetParamSysUpdateTerminalUser(CompCode: "0000", TerminalSlNo1: TerminalSlNo1, TerminalUserData1: ds1a);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("সংরক্ষণ করা সম্ভব হচ্ছে না।\nসঠিক তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, 
                    MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK);
                return;
            }

            Xceed.Wpf.Toolkit.MessageBox.Show("সঠিকভাবে সংরক্ষণ করা হয়েছে, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
        }

        private void btnRemoveUser_Click(object sender, RoutedEventArgs e)
        {
            if (this.ListBoxUserList.SelectedItem == null)
                return;
            var itm1 = (CustomClasses.UserInterfaceAuth.AppUserList)this.ListBoxUserList.SelectedItem;
            this.ListBoxUserList.ItemsSource = null;
            this.TerminalUserList = this.TerminalUserList.FindAll(x => x.rescode != itm1.rescode).ToList();
            this.ListBoxUserList.ItemsSource = this.TerminalUserList;
            this.autoUserSearch.SelectedValue = null;
        }
        private async void btnGetGeo1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var accessStatus = await Geolocator.RequestAccessAsync();
                if (accessStatus != GeolocationAccessStatus.Allowed)
                    return;

                var geolocator = new Geolocator { DesiredAccuracy = PositionAccuracy.High };
                var position1a = await geolocator.GetGeopositionAsync();
                Thread.Sleep(500);
                this.Latitude1 = position1a.Coordinate.Point.Position.Latitude;// 23.8171974477547;
                this.Longitude1 = position1a.Coordinate.Point.Position.Longitude; //90.3601419210936;
                this.Position1 = string.Format("Latitude: {0}, Longitude {1}", this.Latitude1, this.Longitude1);
                using HttpClient client = new();
                this.pubIp1 = await client.GetStringAsync("https://api.ipify.org");

                using HttpClient webClient = new();
                webClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR 1.0.3705;)");
                webClient.DefaultRequestHeaders.Add("Accept-Language", "de-de,de;q=0.8,en-us;q=0.5,en;q=0.3");

                string url1a = "https://nominatim.openstreetmap.org/reverse?format=json&lat=" + this.Latitude1.ToString() + "&lon=" + this.Longitude1.ToString();
                var jsonData2 = await webClient.GetByteArrayAsync(url1a);
                DataContractJsonSerializer ser2 = new DataContractJsonSerializer(typeof(CustomClasses.GeoRootObject));
               this.rootObject1 = (CustomClasses.GeoRootObject)ser2.ReadObject(new MemoryStream(jsonData2));
                this.txtLocation.Text = "Public IP: " + this.pubIp1 + "\n\nLocation:" + this.Position1 + "\n\nAddress:\n" + this.rootObject1.display_name.Trim();
                //this.txtLocation.Text = "Public IP: " + this.pubIp1 + "\n\nLocation:" + this.Position1 + "\n\nAddress:\n" + CustomBaseInfo.AppGeoNearAddress;

            }
            catch (Exception exp)
            {
                this.txtLocation.Text = "Public IP: " + this.pubIp1 + "\n\nLocation:" + this.Position1 + "\n\nAddress:\n" + CustomBaseInfo.AppGeoNearAddress;
                //Xceed.Wpf.Toolkit.MessageBox.Show(exp.Message, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK);               
            }
        }

    }
    [DataContract]
    public class RootObject
    {
        [DataMember]
        public string place_id { get; set; }
        [DataMember]
        public string licence { get; set; }
        [DataMember]
        public string osm_type { get; set; }
        [DataMember]
        public string osm_id { get; set; }
        [DataMember]
        public string lat { get; set; }
        [DataMember]
        public string lon { get; set; }
        [DataMember]
        public string display_name { get; set; }
        [DataMember]
        public Address address { get; set; }
        [DataMember]
        public string[] boundingbox { get; set; }
    }

    [DataContract]
    public class Address
    {
        [DataMember]
        public string quarter { get; set; }
        [DataMember]
        public string municipality { get; set; }
        [DataMember]
        public string suburb { get; set; }
        [DataMember]
        public string city { get; set; }
        [DataMember]
        public string state_district { get; set; }
        [DataMember]
        public string state { get; set; }
        [DataMember]
        public string postcode { get; set; }
        [DataMember]
        public string country { get; set; }
        [DataMember]
        public string country_code { get; set; }

    }
  

}
