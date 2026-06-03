using Dlrs00EntityLib;
using Dlrs31Wpfc00;
using Dlrs31Wpfc00.General;
using Dlrs31Wpfc00.UserControls;
using Dlrs32Wpfc01Admin.AdminLInfo;
using Dlrs33Wpfc02General.KhatSales;
using Dlrs33Wpfc02General.LandInfo;
using Dlrs36Wpc05Case3031.AppGeneral;
using Dlrs36Wpc05Case3031.Application;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Dlrs39WpfApp
{
    /// <summary>
    /// Interaction logic for AppMainWindow1.xaml
    /// </summary>
    public partial class AppMainWindow1 : Window
    {
        private bool FrmInitialized = false;
        private DispatcherTimer timer1 = new DispatcherTimer();
        private DispatcherTimer timer2 = new DispatcherTimer();

        private int TabItemIndex1 = 1;
        private int TabItemIndex1p = -1;
        private string uc1Name = "Nothing";
        private string frmTag = "Nothing";
        private string frmTag2 = "Nothing";
        private List<CustomClasses.AppMenuItem> MenuItemList = new List<CustomClasses.AppMenuItem>();

        private double psWidth = System.Windows.SystemParameters.PrimaryScreenWidth;
        private double psHeight = System.Windows.SystemParameters.PrimaryScreenHeight;

        private double XpValue = 0;
        private double YpValue = 0;

        public AppMainWindow1()
        {
            InitializeComponent();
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

            if (this.FrmInitialized)
                return;

            this.FrmInitialized = true;

            //this.lblZoneName.Content = (CustomBaseInfo.AllZoneInfList.Count>1 ? "অ্যাডমিন প্যানেল" : CustomBaseInfo.AllZoneInfList[0].comsnam);
            this.timer1.Interval = TimeSpan.FromSeconds(30);
            this.timer1.Tick += this.timer1_Tick;
            this.timer1.Start();

            this.timer2.Interval = TimeSpan.FromSeconds(900); //900
            this.timer2.Tick += this.timer2_Tick;
            this.timer2.Start();

            this.timer2_Tick(null, null);
            // List<CustomClasses.ResInfCodeBook> empname1 = CustomBaseInfo.StaffList.FindAll(x => x.rescode == CustomBaseInfo.SignedInUserList[0].rescode);
            this.lblSignInNam.Content = CustomBaseInfo.SignedInUserList[0].signinnam;
            //this.lblSignInNam.ToolTip = (empname1 == null ? CustomBaseInfo.SignedInUserList[0].username.ToString() : empname1[0].resdesc.Trim());
            this.lblSignInNam.ToolTip = CustomBaseInfo.SignedInUserList[0].username;
            this.lblSessionId.Content = CustomFunctions.UnicodeNumEng2Ban(CustomBaseInfo.SignedInUserList[0].sessionid);
            this.lblTerminalId.Content = CustomBaseInfo.SignedInUserList[0].terminalid.ToString();

            if (CustomBaseInfo.DlrsApiClient.BaseAddress.ToString().Contains("192.168.0")) //  .Contains("192.168.0.152:8024"))
                this.lblTerminalId.Content = this.lblTerminalId.Content.ToString() + "-Local";

            this.lblAppVersionId.Uid = CustomBaseInfo.AppVersion;
            this.lblAppVersionId.Content = CustomFunctions.UnicodeNumEng2Ban(CustomBaseInfo.AppVersion);

            //// CustomBaseInfo.AppFormsList = WpfProcessClass.FormsList(); // Temporary Inclusion

            await this.AddContextMenu();
            await this.AddDashBoardMenu();
            await this.AddMenuDashBoad();
            EventManager.RegisterClassHandler(typeof(Window), Window.PreviewKeyUpEvent, new KeyEventHandler(Window_PreviewKeyUp));
            this.WindowState = WindowState.Maximized;
        }
        private async Task<bool> AddContextMenu()
        {
            if (CustomBaseInfo.AppFormsList.Count == 0)
                return await Task.FromResult(false);
            await this.GenAppMenuItem();
            ContextMenu cm1 = new ContextMenu() { FontSize = 14, FontWeight = FontWeights.Bold };
            foreach (CustomClasses.AppMenuItem mnui1 in this.MenuItemList)
            {
                if (mnui1.Uid.ToString().Contains("MenuItemGroup"))
                {
                    MenuItem mnui2 = new MenuItem() { Header = mnui1.Header, Foreground = Brushes.DodgerBlue }; // 
                    foreach (CustomClasses.AppMenuItem citem1 in mnui1.Items)
                    {
                        string[] muid2 = citem1.Uid.ToString().Split(',');
                        if (CustomBaseInfo.AppFormsList.FirstOrDefault(x => x.Contains(muid2[0])) != null)
                        {
                            MenuItem mnui2c = new MenuItem()
                            {
                                Header = citem1.Header,
                                Uid = citem1.Uid,
                                Tag = "Tab," + (citem1.Tag == null ? "" : citem1.Tag.ToString()),
                                Height = 25,
                                Foreground = (citem1.forcolor != "Black" ? new BrushConverter().ConvertFromString(citem1.forcolor) as Brush : Brushes.Black)
                            };
                            //var mnui2c = new MenuItem() { Header = citem1.Header, Uid = citem1.Uid, Tag = "Window", Height = 25 };
                            CustomBaseInfo.TreeMenuItemList1.Add(new CustomClasses.MenuItemClass
                            {
                                mnHeader = mnui2c.Header.ToString().Substring(2),
                                mnTag = mnui2c.Tag.ToString(),
                                mnUid = mnui2c.Uid.ToString()
                            });
                            mnui2c.Click += this.MenuItem1_Click;
                            mnui2.Items.Add(mnui2c);
                        }
                    }
                    if (mnui2.Items.Count > 0)
                        cm1.Items.Add(mnui2);
                }
                else
                {
                    string[] muid1 = mnui1.Uid.ToString().Split(',');
                    if (CustomBaseInfo.AppFormsList.FirstOrDefault(x => x.Contains(muid1[0])) != null)
                    {
                        MenuItem mnui1c = new MenuItem() { Header = mnui1.Header, Uid = mnui1.Uid, Tag = "Tab," + (mnui1.Tag == null ? "" : mnui1.Tag.ToString()), Height = 25 };
                        //var mnui1c = new MenuItem() { Header = mnui1.Header, Uid = mnui1.Uid, Tag = "Window", Height = 25 };
                        //mnui1c.Tag = "Window";
                        //mnui1c.Height = 25;
                        mnui1c.Click += this.MenuItem1_Click;
                        cm1.Items.Add(mnui1c);
                    }
                }
            }
            cm1.Items.Add(new Separator());
            //MenuItem mir17 = new MenuItem() { Header = "_Window Based Screen" }; 
            MenuItem mir17 = new MenuItem() { Header = "স্বতন্ত্রভাবে ফরম দেখানোর মেনু", Foreground = Brushes.Maroon }; // Brushes.DarkGreen
            foreach (CustomClasses.AppMenuItem mnui1 in this.MenuItemList)
            {
                if (mnui1.Uid.ToString().Contains("MenuItemGroup"))
                {
                    MenuItem mnui2 = new MenuItem() { Header = mnui1.Header, Foreground = Brushes.DodgerBlue };
                    foreach (CustomClasses.AppMenuItem citem1 in mnui1.Items)
                    {
                        string[] muid2 = citem1.Uid.ToString().Split(',');
                        if (CustomBaseInfo.AppFormsList.FirstOrDefault(x => x.Contains(muid2[0])) != null)
                        {
                            MenuItem mnui2c = new MenuItem() { Header = citem1.Header, Uid = citem1.Uid, Tag = "Window", Height = 25, Foreground = Brushes.Black, FontWeight = FontWeights.Normal };
                            mnui2c.Foreground = (citem1.forcolor != "Black" ? new BrushConverter().ConvertFromString(citem1.forcolor) as Brush : Brushes.Black);

                            mnui2c.Click += this.MenuItem1_Click;
                            mnui2.Items.Add(mnui2c);
                        }
                    }
                    if (mnui2.Items.Count > 0)
                        mir17.Items.Add(mnui2);
                }
                else
                {
                    string[] muid1 = mnui1.Uid.ToString().Split(',');
                    if (CustomBaseInfo.AppFormsList.FirstOrDefault(x => x.Contains(muid1[0])) != null)
                    {
                        MenuItem mnui1c = new MenuItem() { Header = mnui1.Header, Uid = mnui1.Uid, Tag = "Window", Height = 25 };
                        //mnui1c.Tag = "Window";
                        //mnui1c.Height = 25;
                        mnui1c.Click += this.MenuItem1_Click;
                        mir17.Items.Add(mnui1c);
                    }
                }
            }
            cm1.Items.Add(mir17);
            cm1.Items.Add(new Separator());
            if (cm1.Items.Count > 0)
            {
                cm1.Items.Add(new Separator());
                //MenuItem mir18 = new MenuItem() { Header = "_Close All Windows", Tag = "ClearWindows", Uid = "CLEAR_ALL_WINDOWS", Height = 25 };
                MenuItem mir18 = new MenuItem() { Header = "♦ পৃথক ফরমসমূহ বন্ধ করুন", Tag = "ClearWindows", Uid = "CLEAR_ALL_WINDOWS", Height = 25, Foreground = Brushes.Navy };
                mir18.Click += this.MenuItem1_Click;
                cm1.Items.Add(mir18);

                cm1.Items.Add(new Separator());
                //MenuItem mir19 = new MenuItem() { Header = "Close All _Tabs", Tag = "ClearTabs", Uid = "CLEAR_ALL_TABS", Height = 35 };
                MenuItem mir19 = new MenuItem() { Header = "♦ সকল ট্যাব পৃষ্ঠা বন্ধ করুন", Tag = "ClearTabs", Uid = "CLEAR_ALL_TABS", Height = 35, Foreground = Brushes.Navy };
                mir19.Click += this.MenuItem1_Click;
                cm1.Items.Add(mir19);
            }

            cm1.Items.Add(new Separator());
            //MenuItem mir20 = new MenuItem() { Header = "E_xit Application", Tag = "EXIT", Uid = "EXIT_APPLICATION", Height = 35 };
            MenuItem mir20 = new MenuItem() { Header = "♦ এপ্লিকেশন বন্ধ করুন", Tag = "EXIT", Uid = "EXIT_APPLICATION", Height = 35, Foreground = Brushes.Navy };
            mir20.Click += this.MenuItem1_Click;
            cm1.Items.Add(mir20);
            this.imgClIcon.ContextMenu = cm1;
            this.UcGrid1.ContextMenu = cm1;
            this.btnDLRS.ContextMenu = cm1;
            this.TabUcGrid1.ContextMenu = new ContextMenu();
            return await Task.FromResult(true);
        }
        private async Task<bool> AddDashBoardMenu()
        {
            this.ucDashboard1.tvMenu1.Items.Clear();
            if (CustomBaseInfo.AppFormsList == null)
                return await Task.FromResult(false);
            if (CustomBaseInfo.AppFormsList.Count == 0)
                return await Task.FromResult(false);

            //ContextMenu cm2 = this.UcGrid1.ContextMenu;
            foreach (object item1 in this.btnDLRS.ContextMenu.Items)
            {
                if (item1 is MenuItem)
                {
                    MenuItem mnui1 = item1 as MenuItem;
                    TreeViewItem t1 = new TreeViewItem() { Header = mnui1.Header, Tag = mnui1.Tag, Uid = mnui1.Uid, Foreground = mnui1.Foreground };
                    foreach (object item2 in mnui1.Items)
                    {
                        if (item2 is MenuItem)
                        {
                            MenuItem mnui2 = item2 as MenuItem;
                            TreeViewItem t2 = new TreeViewItem() { Header = mnui2.Header, Tag = mnui2.Tag, Uid = mnui2.Uid, Foreground = mnui2.Foreground };
                            foreach (object item3 in mnui2.Items)
                            {
                                MenuItem mnui3 = item3 as MenuItem;
                                TreeViewItem t3 = new TreeViewItem() { Header = mnui3.Header, Tag = mnui3.Tag, Uid = mnui3.Uid, FontWeight = FontWeights.Normal, Foreground = mnui3.Foreground };
                                t3.KeyUp += TreeItem_KeyUp;
                                t3.MouseDoubleClick += TreeItem_MouseDoubleClick;
                                t2.Items.Add(t3);
                            }
                            if (t2.Items.Count == 0)
                            {
                                t2.FontWeight = FontWeights.Normal;
                                t2.KeyUp += TreeItem_KeyUp;
                                t2.MouseDoubleClick += TreeItem_MouseDoubleClick;
                            }
                            t1.Items.Add(t2);
                        }
                    }
                    if (t1.Items.Count == 0)
                    {

                        t1.KeyUp += TreeItem_KeyUp;
                        t1.MouseDoubleClick += TreeItem_MouseDoubleClick;
                    }
                    else
                    {
                        t1.Header = t1.Header.ToString().ToUpper();
                        t1.IsExpanded = true;
                    }
                    this.ucDashboard1.tvMenu1.Items.Add(t1);
                }
            }
            return await Task.FromResult(true);
        }

        private async Task<bool> AddMenuDashBoad()
        {
            var mnuList2d = this.MenuItemList.FindAll(x => x.Uid.ToString().Contains("MenuItemGroup")).ToList();
            foreach (CustomClasses.AppMenuItem mnui2d in mnuList2d)
            {
                StackPanel stkp1d = new StackPanel() { Orientation = Orientation.Vertical };
                stkp1d.Children.Add(new TextBlock()
                {
                    Text = mnui2d.Header.ToString(),
                    Foreground = Brushes.DodgerBlue,
                    FontSize = 16,
                    MinWidth = 170
                });
                foreach (CustomClasses.AppMenuItem citem1 in mnui2d.Items)
                {
                    string[] muid2 = citem1.Uid.ToString().Split(',');
                    if (CustomBaseInfo.AppFormsList.FirstOrDefault(x => x.Contains(muid2[0])) != null)
                    {
                        MenuItem mnui2c = new MenuItem()
                        {
                            Header = citem1.Header.Trim(),
                            FontWeight = FontWeights.Light,
                            //FontFamily = new FontFamily("Arial Narrow"),
                            Foreground = (citem1.forcolor != "Black" ? new BrushConverter().ConvertFromString(citem1.forcolor) as Brush : Brushes.Black),
                            FontSize = 16,
                            IsTabStop = false,
                            Uid = citem1.Uid,
                            Tag = "TabWindow," + (citem1.Tag == null ? "" : citem1.Tag.ToString()),
                            Cursor = Cursors.Hand,
                            ToolTip = citem1.ToolTip,
                            Padding = new Thickness(-30, 0, -45, 0)
                        };

                        mnui2c.MouseDoubleClick += this.MenuItem1_Click;
                        //mnui2c.Click += this.MenuItem1_Click;
                        stkp1d.Children.Add(mnui2c);
                    }
                }
                if (stkp1d.Children.Count > 1)
                    this.ucDashboard1.stkpMenu.Children.Add(stkp1d);
            }

            this.ucDashboard1.mnuCloseTabs.Click += this.MenuItem1_Click;
            this.ucDashboard1.mnuCloseWindows.Click += this.MenuItem1_Click;
            return await Task.FromResult(true);
        }
        private async void TreeItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            string ObjectTag = ((TreeViewItem)sender).Tag.ToString();
            string ObjUid = ((TreeViewItem)sender).Uid.ToString();
            await this.MenuItemsClick(ObjectTag, ObjUid);
        }

        private async void TreeItem_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
            {
                string ObjectTag = ((TreeViewItem)sender).Tag.ToString();
                string ObjUid = ((TreeViewItem)sender).Uid.ToString();
                await this.MenuItemsClick(ObjectTag, ObjUid);
            }
        }
        private async Task<bool> GenAppMenuItem()
        {
            this.MenuItemList.Clear();
           
            this.MenuItemList = await WpfProcessClass.GetCommonMenuItemList();//.ToList();
            CustomBaseInfo.AppMenuItemList = this.MenuItemList;
            return await Task.FromResult(true);
        }

        private async void MenuItem1_Click(object sender, RoutedEventArgs e)
        {
            string ObjectTag = ((MenuItem)sender).Tag.ToString();
            string ObjUid = ((MenuItem)sender).Uid.ToString();
            await this.MenuItemsClick(ObjectTag, ObjUid);
        }
        private async Task<bool> MenuItemsClick(string ObjectTag, string ObjUid)
        {
            //string ObjectTag = ((MenuItem)sender).Tag.ToString();
            //string ObjUid = ((MenuItem)sender).Uid.ToString();

            string[] ObjectTag1 = ObjectTag.Split(',');
            if (ObjectTag1[0] == "TabWindow")
                ObjectTag1[0] = (this.ucDashboard1.rbtnTab.IsChecked == true ? "Tab" : "Window");
            switch (ObjectTag1[0])
            {
                case "EXIT":
                    this.Close();
                    break;
                case "Window":

                    if (CustomBaseInfo.AppFormsList.Count == 0)
                        return await Task.FromResult(false);

                    foreach (string item1 in CustomBaseInfo.AppFormsList)
                    {
                        //if (item1.GetType().ToString().Trim().Contains(((MenuItem)sender).Tag.ToString().Trim()))
                        string[] tagPart1 = ObjUid.Trim().Split(',');
                        //if (item1.GetType().ToString().Trim().Contains(tagPart1[0]))
                        if (item1.Contains(tagPart1[0]))
                        {
                            string frmTag1 = (tagPart1.Length > 1 ? tagPart1[1] : "");
                            string frmTag2 = (tagPart1.Length > 2 ? tagPart1[2] : "");
                            this.uc1Name = item1;
                            this.frmTag = frmTag1;
                            this.frmTag2 = frmTag2;
                            break;
                        }
                    }

                    UserControl uc1 = await this.CreateUserControl(this.uc1Name); //WpfProcessAccess.CreateUserControl(uc1Name1);                    
                    if (uc1 == null)
                        return await Task.FromResult(false);

                    uc1.Tag = (this.frmTag.Length > 0 ? this.frmTag : uc1.Tag);
                    uc1.Tag = (this.frmTag2.Length > 0 ? uc1.Tag + "," + this.frmTag2 : uc1.Tag);

                    AppChildWindow1 win1 = new AppChildWindow1(uc1, this.frmTag, this.frmTag2) { Owner = this };
                    win1.Top = this.Height;
                    win1.Left = this.Width * -1;
                    win1.Show();
                    win1.Height = this.Height - this.Height * 0.25;// 130;
                    win1.Width = this.Width - this.Width * 0.25;// 80;
                    //win1.Top = this.Top + this.Height * 0.25 / 4 + 90;
                    //win1.Left = this.Left + this.Width * 0.25 / 2;
                    double Top1 = this.Top + this.Height * 0.25 / 4 + 90;
                    double Left1 = this.Left + this.Width * 0.25 / 2;

                    Storyboard sb = new Storyboard();

                    //Random rnd1 = new Random();
                    //int rnd2 = rnd1.Next(1, 100);

                    //if (rnd2 % 2 == 0 || rnd2 % 5 == 0 || rnd2 % 7 == 0)
                    //{
                    //    var movex = new DoubleAnimation() { From = 0, To = win1.Width, Duration = TimeSpan.FromSeconds(1) };
                    //    Storyboard.SetTarget(movex, win1);
                    //    Storyboard.SetTargetProperty(movex, new PropertyPath(Grid.WidthProperty));
                    //    sb.Children.Add(movex);
                    //}
                    //if (rnd2 % 3 == 0 || rnd2 % 5 == 0 || rnd2 % 11 == 0)
                    //{
                    //    var movey = new DoubleAnimation() { From = 0, To = win1.Height, Duration = TimeSpan.FromSeconds(1) };
                    //    Storyboard.SetTarget(movey, win1);
                    //    Storyboard.SetTargetProperty(movey, new PropertyPath(Grid.HeightProperty));
                    //    sb.Children.Add(movey);
                    //}

                    DoubleAnimation moveX = new DoubleAnimation(Left1, new Duration(TimeSpan.FromSeconds(2)));
                    Storyboard.SetTarget(moveX, win1);
                    Storyboard.SetTargetProperty(moveX, new PropertyPath("(Canvas.Left)"));
                    sb.Children.Add(moveX);

                    DoubleAnimation moveY = new DoubleAnimation(Top1, new Duration(TimeSpan.FromSeconds(2)));
                    Storyboard.SetTarget(moveY, win1);
                    Storyboard.SetTargetProperty(moveY, new PropertyPath("(Canvas.Top)"));
                    sb.Children.Add(moveY);

                    DoubleAnimation fade = new DoubleAnimation() { From = 0, To = 1, Duration = TimeSpan.FromSeconds(2) };
                    Storyboard.SetTarget(fade, win1);
                    Storyboard.SetTargetProperty(fade, new PropertyPath(Grid.OpacityProperty));
                    sb.Children.Add(fade);
                    sb.Begin();
                    break;
                case "Tab":

                    if (CustomBaseInfo.AppFormsList.Count == 0)
                        return await Task.FromResult(false);

                    foreach (string item1 in CustomBaseInfo.AppFormsList)
                    {
                        //if (item1.GetType().ToString().Trim().Contains(((MenuItem)sender).Tag.ToString().Trim()))
                        string[] tagPart1 = ObjUid.Trim().Split(',');
                        //if (item1.GetType().ToString().Trim().Contains(tagPart1[0]))
                        if (item1.Contains(tagPart1[0]))
                        {
                            string frmTag1 = (tagPart1.Length > 1 ? tagPart1[1] : "");
                            string frmTag2 = (tagPart1.Length > 2 ? tagPart1[2] : "");
                            this.uc1Name = item1;
                            this.frmTag = frmTag1;
                            this.frmTag2 = frmTag2;
                            break;
                        }
                    }

                    UserControl uc1t = await this.CreateUserControl(this.uc1Name); //WpfProcessAccess.CreateUserControl(uc1Name1);
                    if (uc1t == null)
                        return await Task.FromResult(false); ;

                    uc1t.Tag = (this.frmTag.Length > 0 ? this.frmTag : uc1t.Tag);
                    uc1t.Tag = (this.frmTag2.Length > 0 ? uc1t.Tag + "," + this.frmTag2 : uc1t.Tag);

                    ++this.TabItemIndex1;
                    string BanNum1 = CustomFunctions.UnicodeNumEng2Ban(this.TabItemIndex1.ToString("00"));
                    string header1 = (ObjectTag1[1].Length == 0 ? "Page - " + BanNum1 : BanNum1 + ". " + ObjectTag1[1]);
                    //string header1 = (ObjectTag1[1].Length == 0 ? "Page - " + this.TabItemIndex1.ToString("00") : this.TabItemIndex1.ToString("00") + ". " + ObjectTag1[1]);
                    TabItemWithButton tbi1c = new TabItemWithButton(_header1: header1, _uc1: uc1t);
                    tbi1c.btn1.MouseDoubleClick += Btn1_MouseDoubleClick;
                    tbi1c.btn1.KeyUp += Btn1_KeyUp;
                    this.TabUcGrid1.Items.Add(tbi1c);
                    this.TabUcGrid1.SelectedIndex = this.TabUcGrid1.Items.Count - 1;
                    this.TabUcGrid1.Visibility = Visibility.Visible;
                    break;
                case "ClearWindows":
                    if (this.OwnedWindows.Count <= 0)
                        break;

                    MessageBoxResult msgresultw = Xceed.Wpf.Toolkit.MessageBox.Show("আপনি কি সকল ফরম বন্ধ করতে চান", CustomBaseInfo.AppTitle,
                          MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
                    if (msgresultw != MessageBoxResult.Yes)
                        return await Task.FromResult(false);

                    foreach (Window item in this.OwnedWindows)
                        item.Close();
                    break;
                case "ClearTabs":
                    int tabcnt = this.TabUcGrid1.Items.Count - 1;
                    if (tabcnt <= 0)
                        break;

                    MessageBoxResult msgresult = Xceed.Wpf.Toolkit.MessageBox.Show("আপনি কি সকল ট্যাব বন্ধ করতে চান", CustomBaseInfo.AppTitle,
                            MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
                    if (msgresult != MessageBoxResult.Yes)
                        return await Task.FromResult(false);

                    for (int i = tabcnt; i > 0; i--)
                        this.TabUcGrid1.Items.RemoveAt(i);

                    this.TabItemIndex1 = 1;
                    this.TabItemIndex1p = -1;
                    this.TabUcGrid1.SelectedIndex = 0;
                    break;
                default:
                    break;
            }
            return await Task.FromResult(true);
        }
        private void Btn1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
                this.RemoveTabItem(((Button)sender).Tag.ToString());
        }
        private void Btn1_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            this.RemoveTabItem(((Button)sender).Tag.ToString());
        }
        private void RemoveTabItem(string tag1 = "Nothing")
        {
            foreach (TabItem item1 in this.TabUcGrid1.Items)
            {
                if (tag1 == item1.Tag.ToString())
                {
                    this.TabUcGrid1.Items.Remove(item1);
                    break;
                }
            }

            if (this.TabUcGrid1.Items.Count == 1)
            {
                this.TabItemIndex1 = 1;
                this.TabUcGrid1.SelectedIndex = 0;
            }
            this.TabItemIndex1p = -1;
            this.TabUcGrid1_SelectionChanged(null, null);
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            this.tbArrivalDateTime.Text = DateTime.Now.ToString("dd-MMM-yyyy ddd hh:mm tt");
        }
        private async void timer2_Tick(object sender, EventArgs e)
        {
            await WpfProcessClass.GetAppVersionInfo();
            DateTime tTime1 = DateTime.Now.AddMinutes(-60);
            DateTime tTime2 = DateTime.Now.AddMinutes(60);
            DateTime Stime = CustomBaseInfo.AppVersionList[0].server_time;

            bool timeFailure = !(Stime >= tTime1 && Stime <= tTime2);
            if (CustomBaseInfo.AppVersion != CustomBaseInfo.AppVersionList[0].app_version || timeFailure)
            {
                string MsgInfo1 = "!! এই জোনের এপ্লিকেশনটির নতুন সংস্করণ প্রকাশিত হয়েছে !!\nএই সংস্করণটি এখন আর কার্য্যকর নাই।"
                         + "\nনতুনটি ইনস্টল করতে সিস্টেম রক্ষণাবেক্ষণকরীর সহায়তা নিন, ধন্যবাদ।";

                if (timeFailure)
                    MsgInfo1 = "!!এই কম্পিউটারটির ঘড়ি ডাটাবেইজ সার্ভারের ঘড়ির সাথে সময়ের অমিল পাওয়া যাচ্ছে !!"
                                + "\nএপ্লিকেশনটি এই অবস্থায় কার্য্যক্ষম নয়। দয়া করে এটি কার্য্যক্ষম করতে"
                                + "\n সিস্টেম রক্ষণাবেক্ষণকরীর সহায়তা নিন, ধন্যবাদ।";

                Xceed.Wpf.Toolkit.MessageBox.Show("WpfProAcc-01: " + MsgInfo1, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                //Environment.Exit(0);
                Application.Current.Shutdown();
                return;
            }
        }
        private async void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (this.XpValue == 0)
            {
                this.XpValue = this.Width;
                this.YpValue = this.Height;
            }
            await this.ResizeZoom(this.Width / this.XpValue * 0.98, this.Height / this.YpValue * 0.98, ReqestSource: "Window");
        }
        private async Task<bool> ResizeZoom(double XScaleValue, double YScaleValue, string ReqestSource = "Slider")
        {
            ScaleTransform scaler = this.UcGrid1.LayoutTransform as ScaleTransform;

            if (scaler == null)
            {
                this.UcGrid1.LayoutTransform = new ScaleTransform(XScaleValue, YScaleValue);

            }
            else if (scaler.HasAnimatedProperties)
            {
                // Do nothing because the value is being changed by animation.
                // Setting scaler.ScaleX will cause infinite recursion due to the
                // binding specified in the XAML.
            }
            else
            {
                scaler.ScaleX = XScaleValue;
                scaler.ScaleY = YScaleValue;
            }
            return await Task.FromResult(true);
        }
        private void SliderZoom(object sender, ExecutedRoutedEventArgs e)
        {
            //int.Parse(e.Parameter.ToString().Trim()) - 1;
            if (e.Parameter.ToString().Trim() == "ZoomOut")
                this.slider1.Value += 0.1;// slider1.TickFrequency;
            else
                this.slider1.Value -= 0.1;
        }
        private void Hyperlink_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.settlement.gov.bd");
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (this.Visibility != Visibility.Visible)
            {
                Application.Current.Shutdown();
                return;
            }

            //if (System.Windows.MessageBox.Show("আপনি কি এই অ্যাপ্লিকেশন নিশ্চিতভাবে বন্ধ করতে চান", //Are you confirm to close application 
            //            CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
            //            MessageBoxImage.Question, MessageBoxResult.Cancel, MessageBoxOptions.DefaultDesktopOnly) == MessageBoxResult.Yes)

            //if (System.Windows.MessageBox.Show("আপনি কি এই অ্যাপ্লিকেশন নিশ্চিতভাবে বন্ধ করতে চান", //Are you confirm to close applicatio 
            //            CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
            //            MessageBoxImage.Question, MessageBoxResult.Cancel, MessageBoxOptions.None) == MessageBoxResult.Yes)

            if (Xceed.Wpf.Toolkit.MessageBox.Show("আপনি কি এই অ্যাপ্লিকেশন নিশ্চিতভাবে বন্ধ করতে চান", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
               MessageBoxImage.Question, MessageBoxResult.Cancel) == MessageBoxResult.Yes)
            {
                /*
                  if (CustomBaseInfo.AppUserLogLevel > 0)
                      WpfProcessClass.UpdateUserLogInfo(logref1: "সঠিকভাবে সাইন-আউট হয়েছে। (WSID : " + CustomBaseInfo.AppTerminalSlNo + ")");  // Message Log Entry
                */
                //------------MessageBoxManager.Unregister();
                Application.Current.Shutdown();
            }
            else
                e.Cancel = true;
        }
        private void Window_PreviewKeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                IInputElement inputElement = Keyboard.FocusedElement;
                if (inputElement != null)
                {
                    System.Windows.Controls.Primitives.TextBoxBase textBoxBase = inputElement as System.Windows.Controls.Primitives.TextBoxBase;
                    if (textBoxBase != null)
                    {
                        if (!textBoxBase.AcceptsReturn)
                        {
                            MoveFocus_Next(textBoxBase);
                        }

                        return;
                    }
                    if (
                        MoveFocus_Next(inputElement as ComboBox)
                        ||
                        MoveFocus_Next(inputElement as Button)
                        ||
                        MoveFocus_Next(inputElement as DatePicker)
                        ||
                        MoveFocus_Next(inputElement as CheckBox)
                        ||
                        MoveFocus_Next(inputElement as DataGrid)
                        ||
                        MoveFocus_Next(inputElement as TabItem)
                        ||
                        MoveFocus_Next(inputElement as RadioButton)
                        ||
                        MoveFocus_Next(inputElement as ListBox)
                        ||
                        MoveFocus_Next(inputElement as ListView)
                        ||
                        MoveFocus_Next(inputElement as PasswordBox)
                        ||
                        MoveFocus_Next(inputElement as Window)
                        ||
                        MoveFocus_Next(inputElement as Page)
                        ||
                        MoveFocus_Next(inputElement as Frame)
                    )
                    {
                        return;
                    }
                }
            }
        }
        private bool MoveFocus_Next(UIElement uiElement)
        {
            if (uiElement != null)
            {
                uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                return true;
            }
            return false;
        }
        private void Window_StateChanged(object sender, EventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
            {
                this.Height = psHeight;// System.Windows.SystemParameters.VirtualScreenHeight;
                this.Width = psWidth;// System.Windows.SystemParameters.VirtualScreenWidth;
                this.Left = 0;
                this.Top = 0;
            }
            else if (this.WindowState == WindowState.Normal)
            {
                this.Height = psHeight * 0.98;// System.Windows.SystemParameters.VirtualScreenHeight * 0.85;
                this.Width = psWidth * 0.98;// System.Windows.SystemParameters.VirtualScreenWidth * 0.85;
                Rect workArea = SystemParameters.WorkArea;
                this.Left = (workArea.Width - this.Width) / 2 + workArea.Left;
                this.Top = (workArea.Height - this.Height) / 2 + workArea.Top;
            }
        }
        public void ShowContextMenue(object sender, ExecutedRoutedEventArgs e)
        {
            this.BtnDLRS_Click(null, null);
        }
        private void BtnDLRS_Click(object sender, RoutedEventArgs e)
        {
            this.btnDLRS.ContextMenu.PlacementTarget = this.btnDLRS; //sender as UIElement;
            this.btnDLRS.ContextMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Top;
            this.btnDLRS.ContextMenu.IsOpen = true;
        }

        private void txtTitle2_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.TabUcGrid1.SelectedIndex = 0;
        }

        private void tbArrivalDateTime_MouseUp(object sender, MouseButtonEventArgs e)
        {
            this.dtpMW1.IsDropDownOpen = true;
        }

        private void TabUcGrid1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.TabUcGrid1.SelectedItem == null)
                return;

            if (this.TabItemIndex1p == this.TabUcGrid1.SelectedIndex)
                return;

            this.TabItemIndex1p = this.TabUcGrid1.SelectedIndex;
            TabItem tabItem = this.TabUcGrid1.Items[this.TabUcGrid1.SelectedIndex] as TabItem;
            DoubleAnimation anim = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(1000));
            UserControl uc1t = (UserControl)(this.TabUcGrid1.SelectedIndex <= 0 ? this.ucDashboard1 : ((TabItemWithButton)this.TabUcGrid1.SelectedItem).uc1);
            DoubleAnimation anim1 = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(1000));
            tabItem.BeginAnimation(TabItem.OpacityProperty, anim);
            uc1t.BeginAnimation(TabItem.OpacityProperty, anim1);

            if (this.TabUcGrid1.SelectedIndex <= 0)
            {
                this.txtTitle2.Text = "প্রধান ড্যাশবোর্ড" + " - " + this.lblZoneName.Content.ToString();// CustomBaseInfo.CompInfList[0].comsnam;
                return;
            }

            if (((TabItemWithButton)this.TabUcGrid1.SelectedItem).uc1.Tag != null)
            {
                this.txtTitle2.Text = uc1t.Tag.ToString().ToUpper() + " - " + this.lblZoneName.Content.ToString(); // CustomBaseInfo.CompInfList[0].comsnam;   
            }
        }

        private async void slider1_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            await this.ResizeZoom(this.slider1.Value, this.slider1.Value);
            this.slider1.ToolTip = (this.slider1.Value).ToString("##0%");
        }

        private void Hyperlink_SupportNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
        {
            System.Diagnostics.Process.Start("http://pirthe.com");
        }

        private void btnAppClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public async Task<UserControl> CreateUserControl(string ucName1)
        {
            //var list1 = CustomBaseInfo.OutputOptionsList;
            UserControl usrCtrl1 = null;
            string[] ucName1a = ucName1.Split(',');
            switch (ucName1a[0])
            {
                case "Khatian.frmEntryKhatian101_0": usrCtrl1 = new ucEntryKhatian101(0); break;
                case "Khatian.frmEntryKhatian101_1": usrCtrl1 = new ucEntryKhatian101(1); break;
                case "Khatian.frmEntryKhatian101_2": usrCtrl1 = new ucEntryKhatian101(2); break;
                case "Khatian.frmEntryKhatian101_3": usrCtrl1 = new ucEntryKhatian101(3); break;
                case "Khatian.frmEntryKhatian101_4": usrCtrl1 = new ucEntryKhatian101(4); break;
                case "Khatian.frmEntryKhatian101_5": usrCtrl1 = new ucEntryKhatian101(5); break;
                case "Khatian.frmEntryKhatian101_6": usrCtrl1 = new ucEntryKhatian101(6); break;

                case "Khatian.frmEntryKhatian201": usrCtrl1 = new ucEntryKhatian201(); break;
                case "Khatian.frmReportKhatian101": usrCtrl1 = new ucRptKhatian101(); break;
                case "Khatian.frmReportKhatian102": usrCtrl1 = new ucRptKhatian102(); break;
                case "Khatian.frmReportKhatian103": usrCtrl1 = new ucRptKhatian103(); break;
                case "Khatian.frmEntryKhSales101": usrCtrl1 = new ucEntryKhatSales101(); break;

                case "Survey.frmEntryMouMap101": usrCtrl1 = new ucEntryMouMap101(); break;
                case "Survey.frmEntrySurvey101": usrCtrl1 = new ucEntrySurvey101(); break;
                case "Survey.frmDashBoard101": usrCtrl1 = new ucRptAdmin101(); break;

                case "General.frmAreaCodeBook1": usrCtrl1 = new ucAreaCodeBook1(); break;

                case "Case3031.frmApplication101_0": usrCtrl1 = new ucApplication101(0, "Application"); break;

                case "Case3031.frmHearingInf101_0": usrCtrl1 = new ucApplication107Hearing(0, "Hearing"); break; //new 

                case "Case3031.frmHearingInf101_1": usrCtrl1 = new ucApplication107Hearing(1, "Hearing"); break; //new 
 
                case "Case3031.frmInvestigation101_0": usrCtrl1 = new ucInvestigation101(0); break;

                case "Case3031.frmmamlaperiod01": usrCtrl1 = new ucAccepMoujatime01(1, "MoujatimePerm"); break;

                case "Case3031.frmCase101":
                case "Case3031.frmCase101_0": usrCtrl1 = new ucUserCaselog101(); break;

                case "Case3031.frmApplication101_1": usrCtrl1 = new ucApplication101(1, "Application"); break;

                case "Case3031.frmInvestigation101_1": usrCtrl1 = new ucInvestigation101(1); break;

                case "Case3031.frmProgressInfo_01": usrCtrl1 = new ucApplicationProgressInfo01(); break;//rayhan 241012

                case "Case3031.frmCaseNotice0_4": usrCtrl1 = new ucApplication104Notices(0, "Notice1"); break;//shakkhor

                case "Case3031.frmCaseNotice0_5": usrCtrl1 = new ucApplication104Notices(1, "Notice1"); break;//shakkhor(আপিল)

                case "Case3031.frmAppGeneral101": usrCtrl1 = new ucAppGeneral101(); break;

                case "Case3031.frmAppSumReport101": usrCtrl1 = new ucAppSumReport101(); break;

                case "Case3031.frmRegisterInfo_01": usrCtrl1 = new ucAppRegisterInfo(); break;

                case "General.frmResCodeBook1": usrCtrl1 = new ucResCodeBook1(); break;

                case "General.frmSectCodeBook1": usrCtrl1 = new ucSectCodeBook1(); break;

                case "General.frmLUseCodeBook1": usrCtrl1 = new ucLandUseCode1(); break;

                case "General.frmUserConfig1": usrCtrl1 = new ucUserAuthConfig1(); break;

                case "General.frmTerminalConfig1": usrCtrl1 = new ucTerminalConfig1(); break;

                case "General.frmUserLogReport1": usrCtrl1 = new ucUserLogReport1(); break;

                case "General.frmFileManager1": usrCtrl1 = new ucUserFileManager1(); break;

                case "General.frmUtilitySMS101": usrCtrl1 = new ucUtilitySMS101(); break;

                default: usrCtrl1 = new ucUnderConstOpt1(); break;
            }
            //return usrCtrl1;
            return await Task.FromResult(usrCtrl1);
        }


    }
}
