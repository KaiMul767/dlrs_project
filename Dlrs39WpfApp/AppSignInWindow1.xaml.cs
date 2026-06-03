using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs31Wpfc00;
using System;
using System.Collections.Generic;
using System.Linq;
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
using System.Runtime.Serialization.Json;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Policy;
using System.Reflection.Emit;
using System.Security.Cryptography;
using Windows.Devices.Geolocation;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using System.Windows.Threading;
using System.Text.Json;

namespace Dlrs39WpfApp
{
    /// <summary>
    /// Interaction logic for AppSignInWindow1.xaml
    /// </summary>
    public partial class AppSignInWindow1 : Window
    {
        private bool FrmInitialized = false;
        private uimLisGeneral uimGen1 = new uimLisGeneral();
        private List<CustomClasses.ResInfCodeBook> LocalStaffList = new List<CustomClasses.ResInfCodeBook>();
        public AppMainWindow1 lmsMainWindow1 = new AppMainWindow1();
        public string ExitType = "";

        public string Position1 = "";
        public bool isStartGeo1 = true;
        public double Latitude1 = 0.00, Longitude1 = 0.00;
        public string AppGeoLocationStr = "";
        public CustomClasses.GeoRootObject rootObject1 = new CustomClasses.GeoRootObject();
        private DispatcherTimer qrTimer1 = new DispatcherTimer();
        public AppSignInWindow1()
        {
            InitializeComponent();
        }
        public AppSignInWindow1(AppMainWindow1 mainWin1 = null)
        {
            try
            {
                InitializeComponent();
                this.lmsMainWindow1 = mainWin1;
                this.txblMsg1.Visibility = Visibility.Hidden;

                //this.lmsMainWindow1 = mainWin1;
                //this.lmsMainWindow1.Title = CustomBaseInfo.AppTitle;
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                Application.Current.Shutdown();
            }
        }

        private void Window_Initialized(object sender, EventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;
        }
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;

            try
            {

                if (!this.FrmInitialized)
                {
                    this.stkpChangePass.Visibility = Visibility.Collapsed;
                    this.Height = 245 + (this.ChkPass.IsChecked == true ? 120 : 0) + 20;
                    this.stkpZoneList.Visibility = Visibility.Hidden;
                    this.txtZoneID.ContextMenu.Items.Clear();


                    /*
                    var lstCfg1 = await CustomBaseInfo.GetDlrsApiZoneList(this.stkpZoneList.Uid);
                    if (lstCfg1 == null)
                    {
                        string msg1 = "প্রিয় মহোদয়,\nআপনার কম্পিউটারটি সঠিকভাবে কনফিগার করা হয়নি।\nঅতঃপর পুনরায় চেষ্টা করুন, ধন্যবাদ।";
                        Xceed.Wpf.Toolkit.MessageBox.Show(msg1, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                        return;
                    }
                    if (lstCfg1.Count < 3)
                    {
                        string msg1 = "প্রিয় মহোদয়,\nআপনার কম্পিউটারটি সঠিকভাবে কনফিগার করা হয়নি।\nঅতঃপর পুনরায় চেষ্টা করুন, ধন্যবাদ।";
                        Xceed.Wpf.Toolkit.MessageBox.Show(msg1, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                        return;
                    }

                    CustomBaseInfo.AppVerifyType = lstCfg1[0];
                    CustomBaseInfo.AppVersion = lstCfg1[1];
                    CustomBaseInfo.AppModuleID = lstCfg1[2];
                    CustomBaseInfo.AppRuntimeMode = lstCfg1[3];

                    if (lstCfg1.Count > 4)
                    {
                        for (int i = 4; i < lstCfg1.Count; i++)
                        {
                            string[] zitem = lstCfg1[i].ToString().Split(',');
                            var mi1 = new MenuItem { Header = zitem[1].Trim(), Tag = zitem[1].Trim(), Uid = zitem[0].Trim() };
                            mi1.Click += Mi1_Click;
                            this.txtZoneID.ContextMenu.Items.Add(mi1);
                        }
                        this.stkpZoneList.Visibility = Visibility.Visible;
                    }

                    */
                    await this.GetApiconfigurationInfo();
                    this.qrTimer1.Interval = TimeSpan.FromSeconds(1);
                    this.qrTimer1.Tick += this.qrTimer1_Tick;
                    this.qrTimer1.Stop();


                    this.FrmInitialized = true;
                    //--------------this.ChkPass_Click(null, null);

                    //---- Temporary Block for hiding login screen
                    if (CustomBaseInfo.VersionType == "1") // Development & Testing Version (0 for Published Version)
                    {
                        //CustomBaseInfo.VersionType = "0";
                        // For Temporary Use. For Distribution block the following If block
                        // if (CustomBaseInfo.StaffList != null)

                        this.txtSignInName.Text = "ADMIN";
                        this.PasswordBox1.Password = "12345";
                        this.txtZoneID.Text = "DHAKA";// "PATUAKHALI"; // 

                        this.btnSingIn_Click(new Button() { Name = "btnSingIn" }, null);
                    }
                    this.WindowState = WindowState.Normal;
                }
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async Task<bool> GetApiconfigurationInfo()
        {
            var lstCfg1 = await CustomBaseInfo.GetDlrsApiZoneList(this.stkpZoneList.Uid);
            if (lstCfg1 == null)
            {
                string msg1 = "প্রিয় মহোদয়,\nআপনার কম্পিউটারটি সঠিকভাবে সার্ভারের সাথে সংযুক্ত হয়নি।\nঅতঃপর পুনরায় চেষ্টা করুন, ধন্যবাদ।";
                Xceed.Wpf.Toolkit.MessageBox.Show(msg1, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
            if (lstCfg1.Count < 3)
            {
                string msg1 = "প্রিয় মহোদয়,\nআপনার কম্পিউটারটি সঠিকভাবে কনফিগার করা হয়নি।\nঅতঃপর পুনরায় চেষ্টা করুন, ধন্যবাদ।";
                Xceed.Wpf.Toolkit.MessageBox.Show(msg1, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }

            CustomBaseInfo.AppVerifyType = lstCfg1[0];
            CustomBaseInfo.AppVersion = lstCfg1[1];
            CustomBaseInfo.AppModuleID = lstCfg1[2];
            CustomBaseInfo.AppRuntimeMode = lstCfg1[3];

            if (lstCfg1.Count > 4)
            {
                for (int i = 4; i < lstCfg1.Count; i++)
                {
                    string[] zitem = lstCfg1[i].ToString().Split(',');
                    var mi1 = new MenuItem { Header = zitem[1].Trim(), Tag = zitem[1].Trim(), Uid = zitem[0].Trim() };
                    mi1.Click += Mi1_Click;
                    this.txtZoneID.ContextMenu.Items.Add(mi1);
                }
                this.stkpZoneList.Visibility = Visibility.Visible;
            }
            return await Task.FromResult(true);
        }

        private void Mi1_Click(object sender, RoutedEventArgs e)
        {
            MenuItem mi1a = (MenuItem)sender;
            this.txtZoneID.Text = mi1a.Header.ToString();
            this.txtZoneID.Tag = mi1a.Tag.ToString();
            this.txtZoneID.Uid = mi1a.Uid;
        }

        private async void ChkPass_Click(object sender, RoutedEventArgs e)
        {
            this.OtpBox1.Text = "";
            this.OtpBox1.Uid = "";
            this.NewPasswordBox1.Password = "";
            this.NewPasswordBox2.Password = "";

            if (CustomBaseInfo.AppGeoLocation.Length < 30)
                this.btnFindLocation_Click(null, null);

            this.stkbutton.Visibility = (this.ChkPass.IsChecked == true ? Visibility.Hidden : Visibility.Visible);
            this.stkpChangePass.Visibility = (this.ChkPass.IsChecked == true ? Visibility.Visible : Visibility.Collapsed);
            this.Height = 245 + (this.ChkPass.IsChecked == true ? 120 : 0) + 20;

            this.stkpOtpChangepass.Visibility = Visibility.Collapsed;
            this.stkpPassword.Visibility = Visibility.Visible;

            if (this.ChkPass.IsChecked == true)
                this.Height = this.Height - 35;
        }

        private async void btnFindLocation_Click(object sender, RoutedEventArgs e)
        {
            if (CustomBaseInfo.VersionType == "1") // For 1 = Stop, 2 = Show -- Splash Screen
            {
                CustomBaseInfo.AppGeoLocation = "Latitude: 23.8171974477547, Longitude 90.3601419210936";
                this.btnSingIn.IsEnabled = true;
                return;
            }
            this.btnSingIn.IsEnabled = false;
            await this.ActivateGeoCoordinateWatcher();
            if (CustomBaseInfo.AppGeoLocation.Length > 30)// || CustomBaseInfo.AppPublicIP == "0.0.0.0")
            {
                //this.btnFindLocation.Background = new SolidColorBrush(Colors.LightGreen);

                this.btnFindLocation.Content = new Image()
                {
                    Source = new BitmapImage(new Uri("/Dlrs31Wpfc00;component/Images/Location1a.jpeg", UriKind.Relative))
                };
                this.btnFindLocation.ToolTip = CustomBaseInfo.AppGeoAdvLocation;
                this.btnSingIn.IsEnabled = true;
            }

            if(CustomBaseInfo.AppModuleID.Trim().Length == 0)
                await this.GetApiconfigurationInfo();
        }


        private async Task<bool> GetGeoAddress()
        {
            try
            {
                var accessStatus = await Geolocator.RequestAccessAsync();

                if (accessStatus != GeolocationAccessStatus.Allowed)
                {
                    // throw new Exception("Location access denied.");
                    this.Latitude1 = 0.00;
                    this.Longitude1 = 0.00;
                    this.Position1 = string.Format("Latitude: {0}, Longitude {1}", this.Latitude1, this.Longitude1);
                    this.rootObject1 = new CustomClasses.GeoRootObject();
                    return await Task.FromResult(true);
                }

                var geolocator = new Geolocator { DesiredAccuracy = PositionAccuracy.High };
                var position1a = await geolocator.GetGeopositionAsync();
                Thread.Sleep(500);
                this.Latitude1 = position1a.Coordinate.Point.Position.Latitude;// 23.8171974477547;
                this.Longitude1 = position1a.Coordinate.Point.Position.Longitude; //90.3601419210936;
                this.Position1 = string.Format("Latitude: {0}, Longitude {1}", this.Latitude1, this.Longitude1);

                using HttpClient webClient = new();
                webClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.2; .NET CLR 1.0.3705;)");
                webClient.DefaultRequestHeaders.Add("Accept-Language", "de-de,de;q=0.8,en-us;q=0.5,en;q=0.3");

                string url1a = "https://nominatim.openstreetmap.org/reverse?format=json&lat=" + this.Latitude1.ToString() + "&lon=" + this.Longitude1.ToString();
                var jsonData2 = await webClient.GetByteArrayAsync(url1a);
                DataContractJsonSerializer ser2 = new DataContractJsonSerializer(typeof(CustomClasses.GeoRootObject));
                this.rootObject1 = (CustomClasses.GeoRootObject)ser2.ReadObject(new MemoryStream(jsonData2));

            }
            catch (Exception)
            {
                this.rootObject1 = new CustomClasses.GeoRootObject();
            }
            return await Task.FromResult(true);
        }
        public async Task<bool> ActivateGeoCoordinateWatcher()
        {
            await this.GetGeoAddress();
            await this.GetNetworkPublicIP();
            CustomBaseInfo.AppGeoLocation = this.Position1;
            if (rootObject1.display_name != null)
                CustomBaseInfo.AppGeoNearAddress = rootObject1.display_name.Trim();
            CustomBaseInfo.AppGeoAdvLocation = "Public IP: " + CustomBaseInfo.AppPublicIP + ", [" + CustomBaseInfo.AppGeoLocation + "] " + CustomBaseInfo.AppGeoNearAddress;
            return await Task.FromResult(true);
        }


        private void btnCancel_Loaded(object sender, RoutedEventArgs e)
        {
            this.txtSignInName.Focus();
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (this.ExitType.Length == 0)
                Application.Current.Shutdown();
        }

        private void txtZoneID_LostFocus(object sender, RoutedEventArgs e)
        {
            string ZoneId = "XXXX";// this.txtZoneID.Uid;
            string ZoneName1 = this.txtZoneID.Text.Trim().ToUpper();
            if (ZoneName1.Length == 0)
                return;
            foreach (MenuItem mitm1 in this.txtZoneID.ContextMenu.Items)
            {
                if (ZoneName1.Length > 2 && mitm1.Header.ToString().ToUpper().Contains(ZoneName1))
                {
                    ZoneId = mitm1.Uid;
                    ZoneName1 = mitm1.Header.ToString().ToUpper();
                    break;
                }
            }
            CustomBaseInfo.AppComCode = ZoneId;
            CustomBaseInfo.AppZoneName = ZoneName1;
        }

        private void txtZoneID_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            this.txtZoneID.ContextMenu.PlacementTarget = this.txtZoneID; //sender as UIElement;
            this.txtZoneID.ContextMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
            this.txtZoneID.ContextMenu.IsOpen = true;
        }

        private void txtSignInName_GotFocus(object sender, RoutedEventArgs e)
        {
            if (CustomBaseInfo.AppGeoLocation.Length < 30)
                this.btnFindLocation_Click(null, null);
        }

        private void PasswordBox1_GotFocus(object sender, RoutedEventArgs e)
        {
            if (CustomBaseInfo.AppGeoLocation.Length < 30)
                this.btnFindLocation_Click(null, null);
        }

        private void OtpBox1_GotFocus(object sender, RoutedEventArgs e)
        {
            if (CustomBaseInfo.AppGeoLocation.Length < 30)
                this.btnFindLocation_Click(null, null);
        }

        private void Mailto_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
        {
            System.Diagnostics.Process.Start("mailto:info@pirthe.com?Subject=The%20subject%20of%20the%20mail");
        }
        private void Hyperlink_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
        {
            System.Diagnostics.Process.Start("http://pirthe.com");
        }

        private async void btnSingIn_Click(object sender, RoutedEventArgs e)
        {
            string btnName1 = ((Button)sender).Name;
            CustomBaseInfo.CompInfList = null;
            CustomBaseInfo.SignedInUserList = null;
            this.ExitType = "GoMainWindow";
            string? UserSignInName = this.txtSignInName.Text.Trim();
            string? UserSignInPass = this.PasswordBox1.Password.Trim();
            string? ZoneId = "0000";
            string? zonename1 = this.txtZoneID.Text.Trim().ToUpper();

            if (zonename1.Length > 2 && this.stkpZoneList.Visibility == Visibility.Visible)
            {
                foreach (MenuItem item in this.txtZoneID.ContextMenu.Items)
                {
                    if (item.Header.ToString().ToUpper().Contains(zonename1))
                    {
                        ZoneId = item.Uid;
                        zonename1 = item.Header.ToString().ToUpper();
                        break;
                    }
                }
            }
            CustomBaseInfo.AppComCode = ZoneId;
            CustomBaseInfo.AppZoneName = zonename1;

            if (btnName1 == "btnSingIn" && (UserSignInName.Length < 5 || UserSignInPass.Length < 4))
            {
                string alart1 = "প্রিয় মহোদয়,\nপ্রথমে আপনার ইউজার আইডি এবং পাসওয়ার্ড লিখুন।\nঅতঃপর পুনরায় চেষ্টা করুন, ধন্যবাদ।";

                this.txtSignInName.Clear();
                this.PasswordBox1.Clear();
                this.txtSignInName.Focus();
                this.txblMsg1.Visibility = Visibility.Visible;
                WpfProcessClass.ShowDatabaseErrorMessage(alart1);
                return;
            }
            await CustomFunctions.GetTerminalConfiguration();           
            string msg1 = await CustomBaseInfo.GetApiToken(_userId1: UserSignInName, _password1: UserSignInPass, _zoneKey1: this.stkpZoneList.Uid);
            if (!CustomBaseInfo.ApiToken.istokenstr)
            {
                this.txblMsg1.Visibility = Visibility.Visible;
                return;
            }
            this.txblMsg1.Visibility = Visibility.Hidden;
            string userOtp1 = "";
            if (CustomBaseInfo.AppVerifyType == "QRCODE")
            {
                this.gridQRCode.Visibility = Visibility.Visible;
                string[] tokenpart1 = CustomBaseInfo.ApiToken.tokenstr.Split('.');
                string strQRcode1 = WpfProcessClass.QRCodeImageToString(tokenpart1[2]);
                byte[] binaryData = Convert.FromBase64String(strQRcode1);
                BitmapImage bi = new BitmapImage();
                bi.BeginInit();
                bi.StreamSource = new MemoryStream(binaryData);
                bi.EndInit();

                this.QrCodeImage.Source = bi;
                this.QrCodeImage.Uid = tokenpart1[2];
                this.qrTimer1.Start();
                return;
            }
            else if (CustomBaseInfo.AppVerifyType == "SMSCODE")
            {
                string[] zonename2 = zonename1.Split('(');
                //Microsoft.VisualBasic.Interaction.Beep();
                this.gridMain.IsEnabled = false;
                userOtp1 = Microsoft.VisualBasic.Interaction.InputBox("এস.এম.এস এ পাঠানো " + zonename2[0].Trim() + " -এর ও.টি.পি. লিখুন :", CustomBaseInfo.AppTitle, "");
                if (userOtp1.Trim().Length == 0)
                {
                    string alart1 = "প্রিয় মহোদয়,\nও.টি.পি. প্রদানের সময় অতিক্রান্ত হয়ে গিয়েছে\nঅথবা ও.টি.পি. এবং পাসওয়ার্ড সঠিকভাবে লেখা হয়নি।\nপুনরায় চেষ্টা করুন, ধন্যবাদ।";
                    Xceed.Wpf.Toolkit.MessageBox.Show(alart1, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                    this.gridMain.IsEnabled = true;
                    return;
                }
                if (userOtp1.Trim().Length > 0)
                    await this.ShowApplicationMainWindow(userOtp1);

                this.gridMain.IsEnabled = true;
            }
        }
        private async void qrTimer1_Tick(object sender, EventArgs e)
        {
            this.qrTimer1.Stop();
            await this.VerifyQRCodeInfo();

        }
        private async Task<bool> VerifyQRCodeInfo()
        {
            string userOtp1 = "";
            string? UserSignInName = this.txtSignInName.Text.Trim();
            string? UserSignInPass = this.PasswordBox1.Password.Trim();
            //this.gridQRCode.Visibility = Visibility.Visible;
            for (int i = 0; i < 20; i++)
            {
                Thread.Sleep(3000);
                // For Mobile App QR Code Update Through Mobile Scan
                //var pap1 = uimGen1.SetParamSys2GetSesionIdByQR(CustomBaseInfo.AppComCode, UserSignInName, UserSignInPass, CustomBaseInfo.AppTerminalSlNo, this.QrCodeImage.Uid);

                // For OTP Received After Mobile Verification
                var pap1 = uimGen1.SetParamSys2GetSesionIdByQR(CustomBaseInfo.AppComCode, UserSignInName, UserSignInPass, CustomBaseInfo.AppTerminalSlNo, this.QrCodeImage.Uid);
                //pap1.parm16 = "ForQRPermissionList";
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a != null)
                {
                    var Result1 = CustomFunctions.JsonStringToList<CustomClasses.SignInInfo>(JsonDs1a, "Table");
                    if (Result1.Count > 0)
                    {
                        userOtp1 = Result1[0].sessionid;
                        if (userOtp1.Length > 0)
                            break;
                    }
                }
            }
            this.gridQRCode.Visibility = Visibility.Collapsed;
            if (userOtp1.Trim().Length == 0)
            {
                string alart1 = "প্রিয় মহোদয়,\nকিউ আর কোড প্রদানের সময় অতিক্রান্ত হয়ে গিয়েছে।\nপুনরায় চেষ্টা করুন, ধন্যবাদ।";
                Xceed.Wpf.Toolkit.MessageBox.Show(alart1, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }

            if (userOtp1.Trim().Length > 0)
                await this.ShowApplicationMainWindow(userOtp1);

            return await Task.FromResult(true);
        }

        private async Task<bool> ShowApplicationMainWindow(string userOtp1 = "xxxx")
        {
            string btnName1 = btnSingIn.Name;
            bool ChkPass1 = (this.ChkPass.IsChecked == true);
            string NewUserSignInPass1 = this.NewPasswordBox1.Password.Trim();
            string NewUserSignInPass2 = this.NewPasswordBox2.Password.Trim();

            string UserSignInName = this.txtSignInName.Text.Trim();
            string UserSignInPass = this.PasswordBox1.Password.Trim();
            string ZoneId = CustomBaseInfo.AppComCode;

            var pap1 = uimGen1.SetParamSysSignVer(ZoneId, UserSignInName, UserSignInPass, CustomBaseInfo.AppTerminalName, NewUserSignInPass1, NewUserSignInPass1,
                userOtp1, "OTP-" + CustomBaseInfo.AppVersion, CustomBaseInfo.AppTerminalSlNo);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                string alart1 = "প্রিয় মহোদয়,\nআপনার অনুমতিসমূহ গ্রহণের জন্য এডমিন ইউজারের সহায়তা নিন।\nঅতঃপর পুনরায় চেষ্টা করুন, ধন্যবাদ।";
                Xceed.Wpf.Toolkit.MessageBox.Show(alart1, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
            CustomBaseInfo.SignedInUserList = CustomFunctions.JsonStringToList<CustomClasses.SignInInfo>(JsonDs1a, "TblSignIn");
            var frmlist1 = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.AppFormClass>(JsonDs1a, "TblForms");
            CustomBaseInfo.SignedInUserAuthList = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.uiObjSignInAuth>(JsonDs1a, "TblAuths");
            WpfProcessClass.PermittedAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "TblAreas");
            CustomBaseInfo.OutputOptionsList = CustomFunctions.JsonStringToList<CustomClasses.OutputOptions>(JsonDs1a, "TblOutOpt");

            var AllZoneInfList1 = CustomFunctions.JsonStringToList<CustomClasses.AllZoneInfCodeBook>(JsonDs1a, "TblZone");
            CustomBaseInfo.AllZoneInfList = AllZoneInfList1.OrderBy(x => x.slnum).ThenBy(y => y.comcod).ToList();


            CustomBaseInfo.CompInfList = CustomFunctions.JsonStringToList<CustomClasses.CompInfCodeBook>(JsonDs1a, "TblComp");
            CustomBaseInfo.CompInfList[0].BranchList = CustomFunctions.JsonStringToList<CustomClasses.CompBrnCodeBook>(JsonDs1a, "TblBrn");
            CustomBaseInfo.CompInfList[0].SectionList = CustomFunctions.JsonStringToList<CustomClasses.CompSecCodeBook>(JsonDs1a, "TblSec");

            CustomBaseInfo.StaffList = CustomFunctions.JsonStringToList<CustomClasses.ResInfCodeBook>(JsonDs1a, "TblStaffs");
            CustomBaseInfo.AppDocsUrlList = CustomFunctions.JsonStringToList<CustomClasses.AppDocsUrlInfo>(JsonDs1a, "TblDocs");
            CustomBaseInfo.AppVersionList = CustomFunctions.JsonStringToList<CustomClasses.AppVersionInfo>(JsonDs1a, "TblVers");
            WpfProcessClass.DivisionAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "TblDivision");
            WpfProcessClass.DistrictAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "TblDistrict");
            WpfProcessClass.ThanaAreaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "TblThana");
            WpfProcessClass.LandTypeCategoryList = CustomFunctions.JsonStringToList<CustomViewClasses.LandTypeListViewItem>(JsonDs1a, "TblLandType");
            WpfProcessClass.LandUseCategoryList = CustomFunctions.JsonStringToList<CustomReportClasses.RptLandUseList1>(JsonDs1a, "TblLandUse");
            WpfProcessClass.LandUseMainCategoryList = CustomFunctions.JsonStringToList<CustomReportClasses.RptLandUseMainGroupList1>(JsonDs1a, "TblLandMain");

            string TitlePanel1 = (CustomBaseInfo.AllZoneInfList.Count > 1 ? "অ্যাডমিন মডিউল" : CustomBaseInfo.AllZoneInfList[0].comsnam.Trim());
            CustomBaseInfo.AppTitle = "অনলাইন ভূমি রেকর্ড ও জরিপ ব্যবস্থাপনা পদ্ধতি" + " - " + TitlePanel1; // CustomBaseInfo.AllZoneInfList[0].comsnam.Trim();

            CustomBaseInfo.AppFormsList = new List<string>();
            if (frmlist1 != null)
            {
                foreach (var item in frmlist1)
                    CustomBaseInfo.AppFormsList.Add(item.FormId);
            }
            if (btnName1 == "btnSubmit" && ChkPass1 && (this.OtpBox1.Text.Trim() != this.OtpBox1.Uid && this.OtpBox1.Uid.Length == 0
            || NewUserSignInPass1 != NewUserSignInPass2 || NewUserSignInPass1.Length == 0 || NewUserSignInPass2.Length == 0))
            {
                string alart1 = "প্রিয় মহোদয়,\nও.টি.পি. এবং নতুন পাসওয়ার্ড (২বার) সঠিকভাবে লিখুন।\nঅতঃপর পুনরায় চেষ্টা করুন, ধন্যবাদ।";
                Xceed.Wpf.Toolkit.MessageBox.Show(alart1, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return await Task.FromResult(false);
            }
            if (btnName1 == "btnSubmit" && ChkPass1 && CustomBaseInfo.SignedInUserList != null)
            {
                string alart1 = "প্রিয় মহোদয়,\nপাসওয়ার্ড পরিবর্তন সঠিকভাবে সম্পন্ন হয়েছে। ধন্যবাদ।";
                Xceed.Wpf.Toolkit.MessageBox.Show(alart1, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
                this.PasswordBox1.Password = "";
                this.OtpBox1.Text = "";
                this.OtpBox1.Uid = "";
                this.NewPasswordBox1.Password = "";
                this.NewPasswordBox2.Password = "";
                this.txblMsg1.Visibility = Visibility.Hidden;
                this.ChkPass.IsChecked = false;
                this.ChkPass_Click(null, null);
                this.PasswordBox1.Focus();
                return await Task.FromResult(false);
            }

            if (!await WpfProcessClass.VerifyTerminalInfo(CustomBaseInfo.SignedInUserList[0].rescode))
            {
                this.txblMsg1.Text = "দুঃখিত। এই কম্পিউটারটি আপনার জন্য নিবন্ধিত নয়।";// "This terminal is not registered for this user";
                this.txblMsg1.Visibility = Visibility.Visible;
                CustomBaseInfo.CompInfList = null;
                return await Task.FromResult(false);
            }
            if (CustomBaseInfo.AppUserLogLevel > 0)
                await WpfProcessClass.UpdateUserLogInfo(logref1: "সঠিকভাবে সাইন-ইন হয়েছে। (WSID : " + CustomBaseInfo.AppTerminalSlNo
                    + ") " + CustomBaseInfo.AppGeoAdvLocation);  // Message Log Entry

            this.lmsMainWindow1.Title = CustomBaseInfo.AppTitle;
            this.lmsMainWindow1.lblZoneName.Content = TitlePanel1;
            this.lmsMainWindow1.WindowState = WindowState.Minimized;
            this.lmsMainWindow1.Show();

            this.Close();
            return await Task.FromResult(true);
        }

        private void btnRequestOtp_Click(object sender, RoutedEventArgs e)
        {

        }

        private async void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (CustomBaseInfo.AppUserLogLevel > 0)
                await WpfProcessClass.UpdateUserLogInfo(logref1: "সাইন-ইন বাতিল করা হয়েছে। (WSID : " + CustomBaseInfo.AppTerminalSlNo
                     + ") " + CustomBaseInfo.AppGeoAdvLocation); // Message Log Entry

            Application.Current.Shutdown();
        }

        private async Task<bool> GetNetworkPublicIP()
        {
            try
            {
                using HttpClient client = new();
                CustomBaseInfo.AppPublicIP = await client.GetStringAsync("https://api.ipify.org");
                //CustomBaseInfo.AppPublicIP = new System.Net.WebClient().DownloadString("https://api.ipify.org");
            }
            catch (Exception)
            {
                CustomBaseInfo.AppPublicIP = "0.0.0.0";
            }

            return await Task.FromResult(true);
        }
        //-------------------------------------------

    }
}
