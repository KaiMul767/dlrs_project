using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs11RptGenLib.General;
using Dlrs31Wpfc00.UserControls;
using iText.Kernel.Utils;
using Microsoft.Reporting.WinForms;
using Microsoft.Win32;
using Newtonsoft.Json;
using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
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
using System.Xml.Linq;

namespace Dlrs31Wpfc00.General
{
    /// <summary>
    /// Interaction logic for ucUserAuthConfig1.xaml
    /// </summary>
    public partial class ucUserAuthConfig1 : System.Windows.Controls.UserControl
    {
        private List<CustomClasses.ResInfCodeBook> LocalStaffList = new List<CustomClasses.ResInfCodeBook>();
        private List<CustomClasses.UserInterfaceAuth.AppUserList> UserList1Master = new List<CustomClasses.UserInterfaceAuth.AppUserList>();
        private List<CustomClasses.UserInterfaceAuth.AppUserList> UserList1 = new List<CustomClasses.UserInterfaceAuth.AppUserList>();
        private List<CustomClasses.UserInterfaceAuth.uiObjInfo> uiObjList = new List<CustomClasses.UserInterfaceAuth.uiObjInfo>();
        private List<CustomClasses.UserInterfaceAuth.uiObjInfo> uiSubObjList = new List<CustomClasses.UserInterfaceAuth.uiObjInfo>();    // Part Object List    
        private List<CustomClasses.UserInterfaceAuth.uiObjInfo> uiModuleList = new List<CustomClasses.UserInterfaceAuth.uiObjInfo>();    // Module List
        private List<CustomClasses.UserSealInf> UserSealList = new List<CustomClasses.UserSealInf>();

        private List<CustomViewClasses.AreaListViewItem> ListMouzaAreaMaster = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> ListMouzaAreaChild = new List<CustomViewClasses.AreaListViewItem>();
        private List<CustomViewClasses.AreaListViewItem> ListPermittedArea = new List<CustomViewClasses.AreaListViewItem>();
        private List<string> AppFormsListCfg = new List<string>();

        private uimLisGeneral uimGen1 = new uimLisGeneral();

        private bool FrmInitialized = false;
        private string usrimgpath2 = "/LMSUSERS";


        public ucUserAuthConfig1()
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
                this.stkpUser.Visibility = Visibility.Hidden;

                this.ChkShowImage.IsEnabled = false; // Temporary Blocked
                this.ChkShowSign.IsEnabled = false; // Temporary Blocked

                await this.BindZonesList();
                await this.Generate_uiSubObjList();

                var pap1 = uimGen1.SetParamSysResInfCodeBook("0000", "9[56]%", "5", "APPUSERONLY", CustomBaseInfo.SignedInUserList[0].rescode);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a != null)
                    this.LocalStaffList = CustomFunctions.JsonStringToList<CustomClasses.ResInfCodeBook>(JsonDs1a, "Table");


                foreach (CustomClasses.ResInfCodeBook item in this.LocalStaffList) // WpfProcessClass.StaffList)
                    item.resdesc1 = item.resdesc1.Substring(6).Trim();

                this.dgvAllUser.ItemsSource = this.LocalStaffList;
                this.ChkShowSeal_Click(null, null);

                if (CustomBaseInfo.AllZoneInfList.Count == 1)
                {
                    this.btnFind_Click(null, null);
                    this.btnFind.Visibility = Visibility.Hidden;
                }
            }
        }

        private async Task<bool> BindZonesList()
        {
            this.cmbZoneToFind.Items.Clear();
            this.cmbZoneToUpdate.Items.Clear();

            if (CustomBaseInfo.AllZoneInfList.Count > 1)
                this.cmbZoneToFind.Items.Add(new ComboBoxItem { Content = "জোন নির্বাচন করুন", Tag = "XXXX" });

            foreach (var item in CustomBaseInfo.AllZoneInfList)
            {
                this.cmbZoneToFind.Items.Add(new ComboBoxItem { Content = item.comsnam, Tag = item.comcod });
                this.cmbZoneToUpdate.Items.Add(new ComboBoxItem { Content = item.comsnam, Tag = item.comcod });
            }

            if (CustomBaseInfo.AllZoneInfList.Count > 1)
            {
                this.cmbZoneToFind.Items.Add(new ComboBoxItem { Content = "এডমিন প্যানেল ব্যবহারকারী", Tag = "0000" });
                this.cmbZoneToUpdate.Items.Add(new ComboBoxItem { Content = "এডমিন প্যানেল ব্যবহারকারী", Tag = "0000" });
            }
            else if (CustomBaseInfo.AllZoneInfList.Count == 1)
            {
                this.cmbZoneToFind.SelectedIndex = 0;
                this.cmbZoneToFind.IsEnabled = (this.cmbZoneToFind.Items.Count > 1);

                this.cmbZoneToUpdate.SelectedIndex = 0;
                this.cmbZoneToUpdate.IsEnabled = (this.cmbZoneToUpdate.Items.Count > 1);
            }

            return await Task.FromResult(true);
        }

        private async Task<bool> Generate_uiSubObjList()
        {
            this.dgvPermission.ItemsSource = null;
            this.uiSubObjList.Clear();
            List<CustomClasses.UserInterfaceAuth.uiObjInfo> uiList0 = this.uiModuleList.FindAll(y => y.objallow == true);
            foreach (CustomClasses.UserInterfaceAuth.uiObjInfo item in uiList0)
            {
                List<CustomClasses.UserInterfaceAuth.uiObjInfo> uiList1 = this.uiObjList.FindAll(x => x.moduleid == item.moduleid);
                foreach (CustomClasses.UserInterfaceAuth.uiObjInfo item1 in uiList1)
                {
                    this.uiSubObjList.Add(new CustomClasses.UserInterfaceAuth.uiObjInfo(_moduleid: item1.moduleid, _uicode: item1.uicode, _uitype: item1.uitype,
                        _objallow: item1.objallow, _uidesc: item1.uidesc, _slnum: item1.slnum, _fontbold: item1.fontbold));
                }
            }
            this.dgvPermission.ItemsSource = this.uiSubObjList;
            this.dgvPermission.SelectedIndex = 0;
            return await Task.FromResult(true);
        }
        private void autoUserSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            try
            {
                this.autoUserSearch.ItemsSource = this.LocalStaffList; // WpfProcessClass.StaffList;
                this.autoUserSearch.SelectedValue = ((System.Windows.Controls.MenuItem)sender).Tag.ToString().Trim();
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("UserCfg-01: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }
        private async Task<bool> ShowHideConfigurationOptions()
        {
            this.uiModuleList.Clear();
            this.uiObjList.Clear();
            string zonecode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            string _hccode1 = CustomBaseInfo.SignedInUserList[0].rescode;
            string _signInname1 = CustomBaseInfo.SignedInUserList[0].signinnam;
            var pap1 = this.uimGen1.SetParamToGetAuthModuleList(zonecode1, _hccode1, _signInname1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.uiModuleList = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.uiObjInfo>(JsonDs1a, "ModuleList1");
            this.uiObjList = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.uiObjInfo>(JsonDs1a, "uiObjList1");
            return await Task.FromResult(true);
        }

        private async Task<bool> GetUserList(string ZoneToFind1a)
        {
            try
            {
                string ZoneToFind = ZoneToFind1a;// CustomBaseInfo.AppComCode;// "%";
                string ZoneUser = "%";
                var pap1 = this.uimGen1.SetParamSysUserList(ZoneToFind, ZoneUser);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);

                this.UserList1Master = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.AppUserList>(JsonDs1a, "Table");

                this.autoUserSearch.ContextMenu.Items.Clear();
                foreach (CustomClasses.ResInfCodeBook item in this.LocalStaffList) // WpfProcessClass.StaffList)
                {                   
                    var lst1 = this.UserList1Master.FindAll(x => x.rescode == item.rescode).ToList();
                    if (lst1.Count > 0)
                        item.resdesc1 = item.resdesc1.Trim() + " (সাইন-ইন আইডি : " + lst1[0].signinnam.Trim() + ")";
                    MenuItem mnu1 = new MenuItem { Header = item.resdesc1.Trim(), Tag = item.rescode, ToolTip = item.resdesc1 };
                    mnu1.Click += this.autoUserSearch_ContextMenu_MouseClick;
                    this.autoUserSearch.ContextMenu.Items.Add(mnu1);
                }
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
        }

        private async void btnFind_Click(object sender, RoutedEventArgs e)
        {
            this.ChkShowImage.IsChecked = false;
            this.ChkShowSign.IsChecked = false;
            this.ChkShowSeal.IsChecked = false;
            this.stkpUserSeal.Visibility = Visibility.Collapsed;
            this.dtpSealDate.Value = DateTime.Today;
            if (this.btnFind.Content.ToString() == "পরবর্তী পদক্ষেপ")
            {
                this.stkpUser.Visibility = Visibility.Hidden;
                this.dgvPermission.ItemsSource = null;
                this.dgModule.ItemsSource = null;
                this.ListBoxUserList.ItemsSource = null;
                this.dgvMouzaArea.ItemsSource = null;
                this.cmbZoneToUpdate.IsEnabled = true;
                ((ComboBoxItem)this.cmbZoneToUpdate.Items[this.cmbZoneToUpdate.Items.Count - 1]).IsEnabled = true;
                this.cmbZoneToFind.Width = 150;
                this.autoUserSearch.Width = 350;
                this.stkpZoneSelect.Visibility = Visibility.Visible;
                this.btnFind.Content = "তথ্য দেখাও";
                return;
            }
            string ZoneToFind1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            if (ZoneToFind1 == "XXXX")
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("নির্দিষ্ট একটি জোন নির্বাচন করে পুনরায় চেষ্টা করুন। ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK);
                return;
            }
            await this.GetUserList(ZoneToFind1);
            this.stkpZoneSelect.Visibility = Visibility.Hidden;
            this.cmbZoneToFind.Width = 25;
            this.autoUserSearch.Width = 475;
            this.stkpUser.Visibility = Visibility.Visible;
            this.imgPhoto.Source = this.imgPhoto2.Source;
            this.imgSign.Source = this.imgSign2.Source;
            await this.LoadListBoxUserList();

            this.lblUserGroupTitle.Content = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Content.ToString();
            this.lblUserGroupTitle.Tag = ZoneToFind1;

            if (ZoneToFind1 == "0000")
            {
                this.cmbZoneToUpdate.IsEnabled = false;
                this.cmbZoneToUpdate.SelectedIndex = this.cmbZoneToUpdate.Items.Count - 1;
            }
            else
            {
                ((ComboBoxItem)this.cmbZoneToUpdate.Items[this.cmbZoneToUpdate.Items.Count - 1]).IsEnabled = false;
                if (ZoneToFind1 != "XXXX")
                {
                    foreach (ComboBoxItem item in this.cmbZoneToUpdate.Items)
                    {
                        if (item.Tag.ToString() == ZoneToFind1)
                        {
                            this.cmbZoneToUpdate.SelectedItem = item;
                            break;
                        }
                    }
                }
            }

            this.txtPrivCopyFromID.Text = "";
            this.txtSignInId.Text = "";
            this.txtUserPass1.Password = "";
            //this.txtUserPass1h.Password = "";
            this.txtSignInRmrk.Text = "";
            this.lblHrId.Content = "";
            this.lblHrId.Tag = "";
            this.txtHrNamDsg.Text = "";
            this.btnFind.Content = "পরবর্তী পদক্ষেপ";
            this.btnShowModules_Click(null, null);
            await this.GetPermittedAreaInformation();
        }

        private async Task<bool> GetPermittedAreaInformation()
        {
            this.ListMouzaAreaMaster.Clear();
            this.ListPermittedArea.Clear();
            this.cmbThana.Items.Clear();
            this.cmbZila.Items.Clear();
            this.dgvMouzaArea.ItemsSource = null;
            string ZoneToFind1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            if (ZoneToFind1 == "XXXX" || ZoneToFind1 == "0000")
            {
                this.borderArea1.Visibility = Visibility.Collapsed;
                this.ListBoxUserList.Height = 400;
                return await Task.FromResult(false);
            }
            else
                this.borderArea1.Visibility = Visibility.Visible;

            this.ListBoxUserList.Height = 205;
            var pap1 = this.uimGen1.SetParamSysAreaInfCodeBook(ZoneToFind1, "%", "4");
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.ListMouzaAreaMaster = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");
            foreach (var item in this.ListMouzaAreaMaster)
                item.rowid = 0;

            var ListDist1 = WpfProcessClass.DistrictAreaList.FindAll(x => x.comcod == ZoneToFind1).CopyList();
            foreach (var aread in ListDist1)
            {
                var mouExistList1 = this.ListMouzaAreaMaster.FindAll(x => x.unitcod.Substring(0, 4) == aread.unitcod.Substring(0, 4)).ToList();
                if (mouExistList1.Count == 0)
                    aread.rowid = -1;
            }
            ListDist1 = ListDist1.FindAll(x => x.rowid != -1).OrderBy(x => x.unitnam).ToList();
            foreach (var itemd in ListDist1)
                this.cmbZila.Items.Add(new ComboBoxItem() { Content = itemd.unitnam.Trim() + " " + itemd.unittype.Trim(), Uid = itemd.unitcod });
            if (this.cmbZila.Items.Count > 0)
                this.cmbZila.SelectedIndex = 0;
            return await Task.FromResult(true);
        }

        private async Task<bool> LoadListBoxUserList()
        {
            this.ListBoxUserList.ItemsSource = null;
            string ZoneToFind1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            this.UserList1 = this.UserList1Master.FindAll(x => (ZoneToFind1.Length == 0 ? true : x.comcod == ZoneToFind1)).CopyList();
            this.UserList1 = this.UserList1.OrderBy(x => x.rescode.Substring(0, 4)).ThenBy(y => y.signinnam).ToList();
            int sl1 = 1;
            foreach (var item in this.UserList1)
            {
                item.slnum = sl1.ToString() + ".";
                sl1++;
            }
            this.lblZoneTitle2.Visibility = (ZoneToFind1.Length > 0 ? Visibility.Collapsed : Visibility.Visible);
            this.ListBoxUserList.ItemsSource = this.UserList1;
            return await Task.FromResult(true);
        }
        private async Task<bool> ShowExistingUserInfo(string zonecode1, string rescode1)
        {
            try
            {
                this.imgPhoto.Source = this.imgPhoto2.Source;
                this.imgSign.Source = this.imgSign2.Source;
                this.dgvPermission.ItemsSource = null;
                this.uiSubObjList.Clear();
                this.ListPermittedArea.Clear();
                this.chkAllZila.IsChecked = false;
                this.chkAllThana.IsChecked = false;
                this.chkAllMouza.IsChecked = false;
                this.chkAllZila.IsEnabled = true;
                this.chkAllThana.IsEnabled = true;
                this.chkAllMouza.IsEnabled = true;
                this.stkpZilaList.Visibility = Visibility.Visible;
                this.stkpThanaList.Visibility = Visibility.Visible;

                var UserList1b = this.UserList1Master.FindAll(x => x.rescode == rescode1);
                this.lblHrId.Content = UserList1b[0].rescode;
                this.lblHrId.Tag = UserList1b[0].rescode;
                this.txtSignInId.Text = UserList1b[0].signinnam;
                this.txtHrNamDsg.Text = UserList1b[0].namedsg;
                this.txtSignInId.IsReadOnly = true;
                this.txtUserPass1.Password = "";
                this.txtSignInRmrk.Text = UserList1b[0].userrmrk.Trim();

                var UserList1a = UserList1b.FindAll(x => x.comcod == zonecode1 && x.rescode == rescode1);
                if (UserList1a.Count == 0)
                    return await Task.FromResult(false);

                foreach (ComboBoxItem item in this.cmbZoneToUpdate.Items)
                {
                    if (item.Tag.ToString() == zonecode1)
                    {
                        this.cmbZoneToUpdate.SelectedItem = item;
                        break;
                    }
                }

                

                foreach (CustomClasses.UserInterfaceAuth.uiObjInfo mitem in this.uiModuleList)
                    mitem.objallow = false;

                this.dgModule.Items.Refresh();

                string TerminalID = Environment.MachineName.ToString().Trim().ToUpper();
                string newPass1 = "";
                string newPass2 = "";

                string userPhone1 = "00000000000";
                //this.imgPhoto.Source = this.imgPhoto2.Source;
                foreach (CustomClasses.UserInterfaceAuth.uiObjInfo item in this.uiObjList)
                    item.objallow = false;

                this.dgvPermission.Items.Refresh();
                var pap1 = uimGen1.SetParamSysPermittedObjectInfo(zonecode1, UserList1a[0].signinnam);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                    return await Task.FromResult(false);

                var AuthList1 = CustomFunctions.JsonStringToList<CustomClasses.UserInterfaceAuth.uiObjSignInAuth>(JsonDs1a, "TblAuths");
                foreach (CustomClasses.UserInterfaceAuth.uiObjInfo item in this.uiObjList)
                {
                    var lis1a = AuthList1.FindAll(x => x.moduleid == item.moduleid && x.uicode == item.uicode).ToList();
                    if (lis1a.Count > 0)
                        item.objallow = true;

                }
                foreach (CustomClasses.UserInterfaceAuth.uiObjInfo mitem in this.uiModuleList)
                {
                    List<CustomClasses.UserInterfaceAuth.uiObjInfo> lst1 = this.uiObjList.FindAll(x => x.moduleid == mitem.moduleid && x.objallow == true);
                    mitem.objallow = (lst1.Count > 0 ? true : false);
                }
                this.dgModule.Items.Refresh();
                await this.Generate_uiSubObjList();

                this.ListPermittedArea = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "TblAreas");
                return await Task.FromResult(true);


            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("UserCfg-06: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);

            }
            return await Task.FromResult(true);
        }

        private void btnCopyPrivilege_Click(object sender, RoutedEventArgs e)
        {
            Xceed.Wpf.Toolkit.MessageBox.Show("এই বিষয়টি উন্নয়নের কাজ চলমান আছে। পরবর্তী ভার্ষনে পাওয়া যাবে।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK);
        }
        private async void btnUpdateUser_Click(object sender, RoutedEventArgs e)
        {
            string btnName = ((System.Windows.Controls.Button)sender).Name.Trim();// btnUpdateUserPwd     btnUpdateUser
            string rescode1 = this.lblHrId.Tag.ToString().Trim(); //this.lblHrId.Content.ToString().Trim();

            if (CustomBaseInfo.SignedInUserList[0].rescode == rescode1)
            {
                // You are not authorized to change your own privileges
                Xceed.Wpf.Toolkit.MessageBox.Show("আপনার অনুমতিসমূহ পরিবর্তনের জন্য অন্য ব্যবহারকারীর সহায়তা নিন", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return;
            }

            var bitmapSource = imgSign.Source as BitmapSource;
            if (bitmapSource == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("স্বাক্ষর ফরম্যাট সঠিক নয়।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return;
            }
            byte[] signBytes;
            PngBitmapEncoder encoder = new PngBitmapEncoder(); // or use JpegBitmapEncoder
            encoder.Frames.Add(BitmapFrame.Create(bitmapSource));
            using (MemoryStream ms = new MemoryStream())
            {
                encoder.Save(ms);
                signBytes = ms.ToArray();
            }
            string base64Signature = Convert.ToBase64String(signBytes);

            string signinnam1 = this.txtSignInId.Text.Trim().ToUpper();
            string hcpass1 = this.txtUserPass1.Password.Trim();
            string AddEdit1 = (this.UserList1Master.FindAll(x => x.rescode == rescode1).Count() > 0 ? "EDITEXIST" : "ADDNEW");
            string AddEdit2 = (this.UserList1.FindAll(x => x.rescode == rescode1).Count() > 0 ? "EDITEXISTZONE" : "ADDNEWZONE");
            if (rescode1.Length < 12 || signinnam1.Length < 4)
            {
                //Does not meet the requirements of SignIn Name or Password
                Xceed.Wpf.Toolkit.MessageBox.Show("সাইন-ইন আইডি অথবা পাসওয়ার্ড সঠিকভাবে দিন", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return;
            }
            if ((AddEdit1.Contains("ADDNEW") || (AddEdit1.Contains("EDITEXIST") && hcpass1.Length > 0)) && (hcpass1.Length < 4 || hcpass1.Length > 10))
            {
                // Password length must be 4 to 10 characters
                Xceed.Wpf.Toolkit.MessageBox.Show("পাসওয়ার্ড ৪ থেকে ১০ অক্ষরের মধ্যে লিখুন", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                return;
            }
            string zoneCode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            DataSet dsArea1 = await this.GetPermittedAreaList(zoneCode1, rescode1);

            if (Xceed.Wpf.Toolkit.MessageBox.Show("উপরোক্ত নির্বচনসমূহ সঠিক হলে হ্যাঁ-তে ক্লিক করুন", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
                MessageBoxImage.Question, MessageBoxResult.Cancel) != MessageBoxResult.Yes)
                return;

            string userrmrk1 = this.txtSignInRmrk.Text.Trim().ToUpper();
            byte[] UserAuth1 = null;

            string updatetype1 = "UPDATEGENERAL";// "UPDATEPRIVILEGES"

            if (btnName != "btnUpdateUserPwd") // To update all permission
            {
                foreach (CustomClasses.UserInterfaceAuth.uiObjInfo item in this.uiSubObjList)
                {
                    List<CustomClasses.UserInterfaceAuth.uiObjInfo> uiList1a = this.uiObjList.FindAll(x => x.moduleid == item.moduleid && x.uicode == item.uicode);
                    uiList1a[0].objallow = item.objallow;
                }

                this.dgvPermission.Items.Refresh();
                DataTable tbl1v = CustomFunctions.ListToDataTable(this.uiObjList);
                DataView dv1 = tbl1v.DefaultView;
                dv1.RowFilter = ("objallow=True");
                DataTable tbl1 = dv1.ToTable();

                if (tbl1.Rows.Count > 0)
                {
                    tbl1.TableName = "tblAuth";
                    tbl1.Columns.Remove("slnum");
                    tbl1.Columns.Remove("uidesc");
                    tbl1.Columns.Remove("uitype");
                    tbl1.Columns.Remove("fontbold");
                    tbl1.Columns.Remove("modulrmrk");

                    DataTable tbl2 = new DataTable("tblAuthID");
                    tbl2.Columns.Add("comcod", typeof(string));
                    tbl2.Columns.Add("rescode", typeof(string));
                    tbl2.Rows.Add(new object[] { zoneCode1, rescode1 });
                    //tbl2.Rows.Add(new object[] { CustomBaseInfo.AppComCode, rescode1 });

                    DataSet ds = new DataSet("DsAuth");
                    ds.Tables.Add(tbl1);
                    ds.Tables.Add(tbl2);

                    char[] xmlDSArray = ds.GetXml().ToCharArray().Reverse().ToArray();

                    //char[] xmlDSArray2 = xmlDSArray.Reverse().ToArray();
                    //string xmlDS2 = new string(xmlDSArray2);

                    string xmlDS = new string(xmlDSArray);

                    UserAuth1 = System.Text.ASCIIEncoding.Default.GetBytes(xmlDS);
                    updatetype1 = "UPDATEPRIVILEGES"; // "UPDATEGENERAL";
                }
            }
            DataSet ds1 = new DataSet("ds1");
            DataTable tbl3 = new DataTable("tbl1");
            tbl3.Columns.Add("PH", typeof(string));
            tbl3.Columns.Add("SG", typeof(string));
            DataRow row1 = tbl3.NewRow();
            row1["PH"] = "";
            row1["SG"] = base64Signature ?? "";
            tbl3.Rows.Add(row1);
            ds1.Tables.Add(tbl3);


            var pap1 = uimGen1.SetParamSysUpdateUserInf(zoneCode1, AddEdit1, rescode1, signinnam1, hcpass1, userrmrk1, updatetype1, UserAuth1, dsArea1, signature: ds1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুমতির তথ্য সংরক্ষণ করা সম্ভব হচ্ছে না। পুনরায় চেষ্টা করুন।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK);
                return;
            }

            if (AddEdit2.Contains("ADDNEWZONE"))
            {
                await this.GetUserList(zoneCode1);
                await this.LoadListBoxUserList();
            }

            var lst1 = this.UserList1.FindAll(x => x.rescode == rescode1).ToList();
            if (lst1.Count > 0)
                this.ListBoxUserList.SelectedItem = lst1[0];

            if (AddEdit2.Contains("ADDNEWZONE"))
                this.ListBoxUserList_MouseDoubleClick(null, null);

            if (CustomBaseInfo.AppUserLogLevel > 0)
                await WpfProcessClass.UpdateUserLogInfo(logref1: "অ্যাপ্লিকেশন ব্যবহারকারীর " + signinnam1 + " [" + rescode1 + "] -এর অনুমতির তথ্য সংরক্ষণ করা হয়েছে।");  // Message Log Entry

            Xceed.Wpf.Toolkit.MessageBox.Show("অনুমতির তথ্য সঠিকভাবে সংরক্ষণ করা হয়েছে", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
        }

        private async Task<DataSet> GetPermittedAreaList(string zoneCode1, string rescode1)
        {

            #region Remove Duplicate Entries from       this.ListPermittedArea
            var ListPermittedArea2 = this.ListPermittedArea.FindAll(x => x.unitcod == "000000000").ToList().CopyList();
            var ListPermittedArea3 = new List<CustomViewClasses.AreaListViewItem>();
            if (ListPermittedArea2.Count == 0)
            {
                ListPermittedArea2 = this.ListPermittedArea.FindAll(x => x.unitcod.Substring(4, 5) == "00000").ToList().CopyList();
                foreach (var item in this.ListPermittedArea)
                {
                    if (item.unitcod.Substring(4, 5) != "00000")
                    {
                        var lst1ff = ListPermittedArea2.FindAll(x => x.unitcod.Substring(0, 4) == item.unitcod.Substring(0, 4)).ToList();
                        if (lst1ff.Count > 0)
                            item.rowid = -1;
                    }
                }
                this.ListPermittedArea = this.ListPermittedArea.FindAll(x => x.rowid != -1).ToList();
                ListPermittedArea3 = this.ListPermittedArea.FindAll(x => x.unitcod.Substring(4, 5) != "00000" && x.unitcod.Substring(6, 3) == "000").ToList().CopyList();
                foreach (var item2 in this.ListPermittedArea)
                {
                    if (item2.unitcod.Substring(6, 3) != "000")
                    {
                        var lst1ff2 = ListPermittedArea3.FindAll(x => x.unitcod.Substring(0, 6) == item2.unitcod.Substring(0, 6)).ToList();
                        if (lst1ff2.Count > 0)
                            item2.rowid = -1;
                    }
                }
                this.ListPermittedArea = this.ListPermittedArea.FindAll(x => x.rowid != -1).ToList();
            }
            this.ListPermittedArea = this.ListPermittedArea.FindAll(x => x.unitcod.Substring(6, 3) != "000").ToList();
            if (ListPermittedArea2.Count > 0)
                this.ListPermittedArea = this.ListPermittedArea.Union(ListPermittedArea2).ToList();

            if (ListPermittedArea3.Count > 0)
                this.ListPermittedArea = this.ListPermittedArea.Union(ListPermittedArea3).ToList();
            #endregion

            DataTable dtp = CustomFunctions.ListToDataTable(this.ListPermittedArea);
            dtp.TableName = "dtp";

            DataSet dsp = new DataSet("dsp");
            dsp.Tables.Add(dtp);

            char[] xmlDSArray = dsp.GetXml().ToCharArray().Reverse().ToArray();
            string xmlDS = new string(xmlDSArray);
            string comUap = CustomFunctions.StrCompress(xmlDS);

            DataSet dsp1 = new DataSet("dsp1");
            DataTable dtp1 = new DataTable("dtp1");
            dtp1.Columns.Add("uap", typeof(string));
            dtp1.Rows.Add(new object[] { comUap });
            dsp1.Tables.Add(dtp1);
            return await Task.FromResult(dsp1);
        }

        private async void ListBoxUserList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.ListBoxUserList.Items.Count == 0)
                return;

            int i = this.ListBoxUserList.SelectedIndex;
            if (i < 0)
                return;
            string zonecod1 = this.UserList1[i].comcod;// ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            string rescode1 = this.UserList1[i].rescode;
            await this.ShowExistingUserInfo(zonecod1, rescode1);
            this.btnShowImage_Click(null, null);
            await this.ResetZilaThanaMouzaAfterUserSelect();
            //this.GetUserPhotoFromFTP(rescode1);
        }

        private async Task<bool> ResetZilaThanaMouzaAfterUserSelect()
        {
            this.cmbZila.SelectedIndex = 0;
            this.cmbZila_SelectionChanged(null, null);
            var lst1z = this.ListPermittedArea.FindAll(x => x.unitcod == "000000000").ToList();
            if (lst1z.Count > 0)
            {
                this.chkAllZila.IsChecked = true;
                this.chkAllZilaThanaMouza_Click(this.chkAllZila, null);
            }
            return await Task.FromResult(true);
        }

        private void ListBoxUserList_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.ListBoxUserList_MouseDoubleClick(null, null);
        }

        private void lblHeaderAllow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            string tag1 = this.lblHeaderAllow.Tag.ToString();
            foreach (CustomClasses.UserInterfaceAuth.uiObjInfo item in this.uiSubObjList)// this.uiObjList)
                item.objallow = (tag1 == "None" ? true : false);

            if (this.dgvPermission.Items.Count > 0)
            {
                this.dgvPermission.SelectedIndex = 0;
                this.dgvPermission.ScrollIntoView(this.dgvPermission.Items[0]);
            }

            this.dgvPermission.Items.Refresh();
            this.lblHeaderAllow.Tag = (tag1 == "None" ? "Allow" : "None");
        }
        private async void lblHeaderAllModule_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            string tag1 = this.lblHeaderAllModule.Tag.ToString();
            foreach (CustomClasses.UserInterfaceAuth.uiObjInfo item in this.uiModuleList)
                item.objallow = (tag1 == "None" ? true : false);

            this.dgModule.SelectedIndex = 0;
            this.dgModule.ScrollIntoView(this.dgModule.Items[0]);

            this.dgModule.Items.Refresh();
            this.lblHeaderAllModule.Tag = (tag1 == "None" ? "Allow" : "None");
            await this.Generate_uiSubObjList();
        }

        private async void chkModule_Click(object sender, RoutedEventArgs e)
        {
            await this.Generate_uiSubObjList();
        }

        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {

            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo();
            int i = this.ListBoxUserList.SelectedIndex;
            if (i < 0)
                return;
            string rescode1 = this.UserList1[i].rescode;
            var UserList1b = this.UserList1Master.FindAll(x => x.rescode == rescode1);
            list3[0].RptParVal2 = UserList1b[0].namedsg;
            list3[0].RptParVal3 = UserList1b[0].comsnam;

            LocalReport rpt1 = null;
            rpt1 = await GeneralReportSetup.GetLocalReport("General.UserResPerm", uiSubObjList, ListPermittedArea, list3);

            if (rpt1 != null)
            {
                await WpfProcessClass.ViewReportInWindow(
                    rpt1: rpt1,
                    WindowTitle1: "WindowTitle1",
                    RptDisplayMode: "PrintLayout"
                );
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
            var list1 = new ObservableCollection<CustomClasses.ResInfCodeBook>(
              this.LocalStaffList.Where((x, match) => (x.rescode + x.resdesc1).ToLower().Trim().Contains(Pattern.ToLower().Trim())).Take(100));
            return await Task.FromResult(list1);
        }

        private void autoUserSearch_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //this.autoUserSearch.IsDropDownOpen = true;
            this.autoUserSearch.ContextMenu.IsOpen = true;
        }
        private async void MnuPhoto_Click(object sender, RoutedEventArgs e)
        {
            if (this.txtHrNamDsg.Text.Trim().Length == 0)
                return;

            string strName1 = ((MenuItem)sender).Name.ToString();
            switch (strName1)
            {
                case "mnuAddPhoto":
                case "mnuAddSign":
                    await this.SelectUserPhotoFile(strName1);
                    break;
                case "mnuSavePhoto":
                case "mnuSaveSign":
                    await this.SaveUserPhotoToFile(strName1);
                    break;
                case "mnuRemovePhoto":
                    this.imgPhoto.Source = this.imgPhoto2.Source;
                    break;
                case "mnuRemoveSign":
                    this.imgSign.Source = this.imgSign2.Source;
                    break;
            }
        }

        private async Task<bool> GetUserPhotoFromFTP(string hccode)
        {
            try
            {
                if (this.ChkShowImage.IsChecked == false && this.ChkShowSign.IsChecked == false)
                    return await Task.FromResult(false);

                if (this.ChkShowImage.IsChecked == true)
                    this.imgPhoto.Source = await this.DownLoadImage(hccode, "_P.JPG");

                if (this.ChkShowSign.IsChecked == true)

                {
                    var pap1 = uimGen1.SetParamForSealSignature(hccode);
                    string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                    using JsonDocument doc = JsonDocument.Parse(JsonDs1a);
                    var root = doc.RootElement;
                    var table = root.GetProperty("Table")[0];
                    string resginfXml = table.GetProperty("resginf").GetString();
                    var xml = XDocument.Parse(resginfXml);
                    string sgValue = xml.Root
                        ?.Element("tbl1")
                        ?.Element("SG")
                        ?.Value;

                    byte[] imageBytes = Convert.FromBase64String(sgValue);
                    BitmapImage bitmap = new BitmapImage();
                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        bitmap.BeginInit();
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.StreamSource = ms;
                        bitmap.EndInit();
                        bitmap.Freeze();
                    }
                    imgSign.Source = bitmap;
                }

                this.imgSign.Source = await this.DownLoadImage(hccode, "_S.JPG");
            }
            catch (Exception exp)
            {
            }
            return await Task.FromResult(true);
        }

        private async Task<BitmapImage> DownLoadImage(string hccode, string fileEnd = "_P.JPG")
        {
            SftpClient sftp = await WpfProcessClass.CreateSftpClient();
            sftp.Connect();
            if (!sftp.IsConnected)
                return await Task.FromResult(new BitmapImage());

            string fileLink = CustomBaseInfo.AppDocsUrlList[0].ftp_Folder + usrimgpath2 + @"\Uid_" + hccode + fileEnd;// "_S.JPG";
            // sftp.WorkingDirectory + usrimgpath2 + @"\Uid_" + hccode + fileEnd;// "_S.JPG";
            int rnd1 = new Random().Next(10000, 99999);
            string fileFullName1 = Environment.GetEnvironmentVariable("TEMP") + "\\USR" + hccode + rnd1 + ".JPG";
            using (Stream fileStream = File.OpenWrite(fileFullName1))
                sftp.DownloadFile(fileLink, fileStream);

            Bitmap bmp = new Bitmap(fileFullName1);
            ////Bitmap bitmap2 = LmsImageManager.ResizeImaze(bmp, 320, 240); // If resize required
            Bitmap bitmap2 = bmp; // If resize not required

            TypeConverter sconverter = TypeDescriptor.GetConverter(typeof(Bitmap));
            string image = Convert.ToBase64String((byte[])sconverter.ConvertTo(bitmap2, typeof(byte[])));

            // byte to image Convert
            byte[] bytes = Convert.FromBase64String(image);
            MemoryStream mem = new MemoryStream(bytes);
            BitmapImage bmp2 = new BitmapImage();
            bmp2.BeginInit();
            bmp2.StreamSource = mem;
            bmp2.EndInit();
            sftp.Disconnect();
            //File.Delete(fileFullName1);
            return await Task.FromResult(bmp2);
        }


        private async Task<bool> SaveUserPhotoToFile(string strName1 = "mnuSavePhoto")
        {
            try
            {
                string usrid1 = this.lblHrId.Tag.ToString().Trim();

                if (usrid1.Length == 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("ছবি সম্পর্কিত পর্যাপ্ত তথ্য দেওয়া হয় নাই।\nপর্যাপ্ত তথ্য দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।",
                        CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
                    return await Task.FromResult(false);
                }

                int rnd1 = new Random().Next(10000, 99999);
                string fileFullName1 = Environment.GetEnvironmentVariable("TEMP") + "\\USR" + usrid1 + rnd1 + ".JPG";
                PngBitmapEncoder encoder = new PngBitmapEncoder();
                if (strName1 == "mnuSavePhoto") // For Photograph Image
                    encoder.Frames.Add(BitmapFrame.Create((BitmapSource)this.imgPhoto.Source));
                else if (strName1 == "mnuSaveSign")
                    encoder.Frames.Add(BitmapFrame.Create((BitmapSource)this.imgSign.Source));
                else
                    return await Task.FromResult(false);

                using (FileStream stream = new FileStream(fileFullName1, FileMode.Create))
                    encoder.Save(stream);

                SftpClient sftp = await WpfProcessClass.CreateSftpClient();

                sftp.Connect();
                if (!sftp.IsConnected)
                    return await Task.FromResult(false);


                string fileName1 = "Uid_" + usrid1 + "_P.JPG";// System.IO.Path.GetFileName(fileFullName1);
                if (strName1 == "mnuSaveSign") // For Signature Image
                    fileName1 = "Uid_" + usrid1 + "_S.JPG";

                string UploadSfptPath = CustomBaseInfo.AppDocsUrlList[0].ftp_Folder + usrimgpath2;// sftp.WorkingDirectory + usrimgpath2;
                //UploadSfptPath = UploadSfptPath == "" ? sftp.WorkingDirectory + this.folderDirectory : UploadSfptPath;

                if (Xceed.Wpf.Toolkit.MessageBox.Show((strName1 == "mnuSaveSign" ? "স্বাক্ষরের" : "পাসপোর্ট") + " ছবিটি সংক্ষনের জন্য হ্যাঁ-তে ক্লিক করুন", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Question, MessageBoxResult.Yes) != MessageBoxResult.Yes)
                {
                    return await Task.FromResult(false);
                }
                var stream1 = new FileStream(fileFullName1, FileMode.Open);

                sftp.ChangeDirectory(UploadSfptPath);
                sftp.UploadFile(stream1, fileName1);

                sftp.Disconnect();
                //File.Delete(fileFullName1);
                //uploadProgress.Visibility = Visibility.Collapsed;
                Xceed.Wpf.Toolkit.MessageBox.Show((strName1 == "mnuSaveSign" ? "স্বাক্ষরের" : "পাসপোর্ট") + " ছবিটি সঠিকভাবে সংরক্ষিত হয়েছে। ধন্যবাদ।", CustomBaseInfo.AppTitle,
                    MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);

            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("UserCfg-02: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
        }

        private async Task<bool> SelectUserPhotoFile(string strName1 = "mnuAddPhoto")
        {
            try
            {
                long threshold = 500000L;
                Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
                {
                    Title = "Select an image file",
                    Filter = "All supported images|*.jpg;*.jpeg;*.png;*.gif;*.pdf|JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|Portable Network Graphic (*.png)|*.png"
                };

                if (openFileDialog.ShowDialog() == false)
                    return await Task.FromResult(false);

                //this.txtFilePath.Text = System.IO.Path.GetFileName(openFileDialog.FileName);
                //this.txtFilePath.Tag = openFileDialog.FileName;// System.IO.Path.GetFileName(openFileDialog.FileName);
                //this.txtFilePath.Uid = System.IO.Path.GetExtension(openFileDialog.FileName).ToUpper();
                //this.txtFilePath.ToolTip = openFileDialog.FileName;

                string fileExt1 = System.IO.Path.GetExtension(openFileDialog.FileName).ToUpper();

                long size = new FileInfo(openFileDialog.FileName).Length;    // "File size > 500Kb";

                if (size > threshold)
                    return await Task.FromResult(false);

                Bitmap bmp = new Bitmap(openFileDialog.FileName);
                ////Bitmap bitmap2 = LmsImageManager.ResizeImaze(bmp, 320, 240); // If resize required
                Bitmap bitmap2 = bmp; // If resize not required

                TypeConverter converter = TypeDescriptor.GetConverter(typeof(Bitmap));
                string image = Convert.ToBase64String((byte[])converter.ConvertTo(bitmap2, typeof(byte[])));

                // byte to image Convert
                byte[] bytes = Convert.FromBase64String(image);
                MemoryStream mem = new MemoryStream(bytes);
                BitmapImage bmp2 = new BitmapImage();
                bmp2.BeginInit();
                bmp2.StreamSource = mem;
                bmp2.EndInit();

                if (strName1 == "mnuAddPhoto")
                    this.imgPhoto.Source = bmp2;
                else if (strName1 == "mnuAddSign")
                    this.imgSign.Source = bmp2;

            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("UserCfg-03: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
        }

        private async void btnShowModules_Click(object sender, RoutedEventArgs e)
        {
            this.dgModule.ItemsSource = null;
            await this.ShowHideConfigurationOptions();
            this.dgModule.ItemsSource = this.uiModuleList;
            await this.Generate_uiSubObjList();
            this.dgModule.Items.Refresh();

            if (this.ListBoxUserList.SelectedItem == null)
                return;

            string zonecode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            string rescode1 = ((CustomClasses.UserInterfaceAuth.AppUserList)this.ListBoxUserList.SelectedItem).rescode;

            await this.ShowExistingUserInfo(zonecode1, rescode1);
        }

        private async void btnFind2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.autoUserSearch.SelectedValue == null)
                    return;

                string zonecod1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
                string rescode1 = this.autoUserSearch.SelectedValue.ToString().Trim();
                var lst1 = LocalStaffList.FindAll(x => x.rescode == rescode1).ToList();  //  CustomBaseInfo.StaffList

                string hrInf1 = this.autoUserSearch.SelectedText.Trim();
                if (lst1.Count > 0)
                    hrInf1 = lst1[0].resdesc1.Trim();
                this.autoUserSearch.SelectedValue = null;
                //if (WpfProcessClass.StaffList.FindAll(x => x.rescode == rescode1).Count == 0)
                //if (this.LocalStaffList.FindAll(x => x.rescode == rescode1).Count == 0)
                //    return;

                this.txtSignInId.IsReadOnly = false;
                this.lblHrId.Content = rescode1;
                this.lblHrId.Tag = rescode1;
                this.txtHrNamDsg.Text = hrInf1;
                this.btnUpdateUser.Focus();
                this.txtSignInId.Text = "";
                this.txtUserPass1.Password = "";
                //this.txtUserPass1h.Password = "";
                this.txtSignInRmrk.Text = "";
                this.ListBoxUserList.SelectedIndex = -1;
                //if (this.UserList1.FindAll(x => x.rescode == rescode1).Count > 0)
                if (this.UserList1Master.FindAll(x => x.rescode == rescode1).Count > 0)
                {
                    await this.ShowExistingUserInfo(zonecod1, rescode1);
                    this.btnShowImage_Click(null, null);
                    await this.ResetZilaThanaMouzaAfterUserSelect();
                    //this.GetUserPhotoFromFTP(rescode1);
                    this.txtSignInId.Focus();

                    int j = 0;
                    foreach (CustomClasses.UserInterfaceAuth.AppUserList item in this.UserList1)
                    {
                        if (item.comcod == zonecod1 && item.rescode == rescode1)
                        {
                            this.ListBoxUserList.SelectedIndex = j;
                            this.ListBoxUserList.ScrollIntoView(this.ListBoxUserList.SelectedItem);
                            break;
                        }
                        j++;
                    }
                    ////return;
                }

            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("UserCfg-04: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void btnShowImage_Click(object sender, RoutedEventArgs e)
        {
            this.UserSealList.Clear();
            this.intUdSealNo.Value = 1;
            this.intUdSealNo.Maximum = 1;
            this.dtpSealDate.Value = DateTime.Today;
            this.ChkSealActive.IsChecked = false;
            this.txtSealDesc.Text = "";
            this.txtSealRmrk.Text = "";

            string hccode = this.lblHrId.Tag.ToString().Trim();
            if (hccode.Length == 0)
            {
                this.ChkShowImage.IsChecked = false;
                this.ChkShowSign.IsChecked = false;
                this.ChkShowSeal.IsChecked = false;
            }

            await this.GetUserPhotoFromFTP(hccode);

            if (this.ChkShowSeal.IsChecked == true)
                await this.GetUserSealFromDB(hccode);
        }
        private async Task<bool> GetUserSealFromDB(string hccode1)
        {
            this.stkpUserSeal.Visibility = Visibility.Collapsed;
            string zonecode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            //CustomClasses.ProcessAccessParams pap1 = uimGen1.SetParamSysUpdateUserInf(CustomBaseInfo.AppComCode, AddEdit1, rescode1, signinnam1, hcpass2, userrmrk1, updatetype1, UserAuth1);
            this.UserSealList.Clear();
            var pap1 = uimGen1.SetParamSysUserSealList(zonecode1, hccode1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                if (CustomBaseInfo.DatabaseErrorInfoList[0].errormessage.Contains("Unknown Error Occurred"))
                    return await Task.FromResult(false);
            }
            if (JsonDs1a != null)
                this.UserSealList = CustomFunctions.JsonStringToList<CustomClasses.UserSealInf>(JsonDs1a, "Table");

            this.intUdSealNo.Maximum = this.UserSealList.Count + 1;
            this.intUdSealNo.Value = (this.UserSealList.Count == 0 ? 1 : this.UserSealList.Count);
            this.intUdSealNo_ValueChanged(null, null);
            this.stkpUserSeal.Visibility = Visibility.Visible;
            return await Task.FromResult(true);
        }

        private async void btnUpdateUserSeal_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string zonecode1a = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
                string rescode1a = this.lblHrId.Tag.ToString();
                string sealid1a = ((int)this.intUdSealNo.Value).ToString("000");
                string sealdat1a = this.dtpSealDate.Text.Trim();
                string sealdesc1a = this.txtSealDesc.Text.Trim();
                string sealrmrk1a = this.txtSealRmrk.Text.Trim();
                string sealactive1a = (this.ChkSealActive.IsChecked == true ? "1" : "0");

                // string CompCode, string rescode1, string sealid1,  string sealdat1, string sealdesc1, string sealrmrk1, string sealactive1
                var pap1 = uimGen1.SetParamSysUpdateUserSeal(zonecode1a, rescode1a, sealid1a, sealdat1a, sealdesc1a, sealrmrk1a, sealactive1a);

                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("সীলমোহরের তথ্য সংরক্ষণ করা সম্ভব হচ্ছে না। পুনরায় চেষ্টা করুন।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK);
                    return;
                }

                //{ // Added on 30-Jun-2023
                //    string ZoneDbName1 = "XXXXXXXX";
                //    var lst1z = CustomBaseInfo.AllZoneInfList.FindAll(x => x.comcod == zonecode1a).ToList();
                //    if (lst1z.Count > 0)
                //        ZoneDbName1 = lst1z[0].zonedbname;
                //    //if (WpfProcessClass.FindDbName() == CustomBaseInfo.AppSysDbName)
                //    {
                //        pap1 = uimGen1.SetParamUpdateUserSeal(zonecode1a, rescode1a, sealid1a, sealdat1a, sealdesc1a, sealrmrk1a, sealactive1a);
                //        JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                //        if (JsonDs1a == null)
                //        {
                //            Xceed.Wpf.Toolkit.MessageBox.Show("সীলমোহরের তথ্য সংরক্ষণ করা সম্ভব হচ্ছে না। পুনরায় চেষ্টা করুন।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK);
                //            return;
                //        }
                //    }
                //}

                if (CustomBaseInfo.AppUserLogLevel > 0)
                    await WpfProcessClass.UpdateUserLogInfo(logref1: "সাইন-ইন আইডি " + this.txtSignInId.Text.Trim() + " [" + rescode1a + "] -এর সীলমোহর আইডি" +
                            CustomFunctions.UnicodeNumEng2Ban(sealid1a) + "-এর তথ্য সংরক্ষণ করা হয়েছে।");  // Message Log Entry

                Xceed.Wpf.Toolkit.MessageBox.Show("সীলমোহরের তথ্য সঠিকভাবে সংরক্ষণ করা হয়েছে", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);

                await this.GetUserSealFromDB(rescode1a);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("UserCfg-05: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }
        private void intUdSealNo_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            try
            {
                if (this.dtpSealDate == null)
                    return;

                string sealid1a = ((int)this.intUdSealNo.Value).ToString("000");
                this.dtpSealDate.Value = DateTime.Today;
                this.txtSealDesc.Text = "";
                this.txtSealRmrk.Text = "";
                this.ChkSealActive.IsChecked = false;

                var lst1 = this.UserSealList.FindAll(x => x.sealid == sealid1a).ToList();
                if (lst1.Count > 0)
                {
                    var item1 = lst1[0];
                    this.dtpSealDate.Value = item1.sealdat;
                    this.txtSealDesc.Text = item1.sealdesc.Trim();
                    this.txtSealRmrk.Text = item1.sealrmrk;
                    this.ChkSealActive.IsChecked = (item1.sealactive == 1 ? true : false);
                }
            }
            catch
            {

            }
        }

        private void ChkShowImage_Click(object sender, RoutedEventArgs e)
        {
            if (this.ChkShowImage.IsChecked == false)
                this.imgPhoto.Source = this.imgPhoto2.Source;
        }

        private void ChkShowSign_Click(object sender, RoutedEventArgs e)
        {
            if (this.ChkShowSign.IsChecked == false)
                this.imgSign.Source = this.imgSign2.Source;
        }

        private void ChkShowSeal_Click(object sender, RoutedEventArgs e)
        {
            this.stkpUserSeal.Visibility = Visibility.Collapsed;
        }

        private void cmbZila_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (this.cmbZila.Items.Count == 0)
                    return;

                this.dgvMouzaArea.ItemsSource = null;
                this.cmbThana.Items.Clear();

                string ZoneToFind1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
                string ZilaToFind1 = ((ComboBoxItem)this.cmbZila.SelectedItem).Uid.ToString();
                string ZilaNameToFind1 = ((ComboBoxItem)this.cmbZila.SelectedItem).Content.ToString();
                this.chkAllThana.Uid = ZilaToFind1;
                this.chkAllThana.Tag = ZilaNameToFind1;
                this.chkAllThana.IsChecked = false;
                this.chkAllMouza.IsChecked = false;
                this.chkAllMouza.IsEnabled = true;
                this.stkpThanaList.Visibility = Visibility.Visible;

                var ListThanaArea = WpfProcessClass.ThanaAreaList.FindAll(x => x.comcod == ZoneToFind1 && x.unitcod.Substring(0, 4) == ZilaToFind1.Substring(0, 4)).ToList().CopyList();
                foreach (var area0 in ListThanaArea)
                {
                    var mouExistList1 = this.ListMouzaAreaMaster.FindAll(x => x.unitcod.Substring(0, 6) == area0.unitcod.Substring(0, 6)).ToList();
                    if (mouExistList1.Count == 0)
                        area0.rowid = -1;
                }
                ListThanaArea = ListThanaArea.FindAll(x => x.rowid >= 0).OrderBy(x => x.unitnam).ToList();
                foreach (var item in ListThanaArea)
                    this.cmbThana.Items.Add(new ComboBoxItem() { Content = item.unitnam.Trim() + " " + item.unittype.Trim(), Uid = item.unitcod });

                if (this.cmbThana.Items.Count > 0)
                {
                    this.cmbThana.SelectedIndex = 0;
                    var lst1t = this.ListPermittedArea.FindAll(x => x.unitcod == ZilaToFind1).ToList();
                    if (lst1t.Count > 0)
                    {
                        this.chkAllThana.IsChecked = true;
                        this.chkAllZilaThanaMouza_Click(this.chkAllThana, null);
                    }
                }
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("UserCfg-09: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        private async void cmbThana_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.dgvMouzaArea.ItemsSource = null;
            if (this.cmbThana.Items.Count == 0)
                return;

            string ZoneToFind1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            string ThanaToFind1 = ((ComboBoxItem)this.cmbThana.SelectedItem).Uid.ToString();
            string ThanaNameToFind1 = ((ComboBoxItem)this.cmbThana.SelectedItem).Content.ToString();
            this.chkAllMouza.Uid = ThanaToFind1;
            this.chkAllMouza.Tag = ThanaNameToFind1;
            this.chkAllMouza.IsChecked = false;
            this.chkAllMouza.IsEnabled = true;
            var lst1m = this.ListPermittedArea.FindAll(x => x.unitcod == ThanaToFind1).ToList();
            if (lst1m.Count > 0)
            {
                this.chkAllMouza.IsChecked = true;
                this.chkAllZilaThanaMouza_Click(this.chkAllMouza, null);
                return;
            }
            await this.GetMouzaAreaInfData();
            this.stkpMouzaList.Visibility = Visibility.Visible;
        }

        private async Task<bool> GetMouzaAreaInfData()
        {
            this.dgvMouzaArea.ItemsSource = null;

            string unitcod1 = ((ComboBoxItem)this.cmbThana.SelectedItem).Uid.ToString();
            string unitnam1 = ((ComboBoxItem)this.cmbThana.SelectedItem).Content.ToString();
            this.chkAllMouza.Uid = unitcod1;
            this.chkAllMouza.Tag = unitnam1;
            this.chkAllMouza.IsChecked = false;
            string ZoneToFind1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            //CustomClasses.ProcessAccessParams pap1 = this.uimGen1.SetParamSysAreaInfCodeBook(ZoneToFind1, unitcod1 + "%", "4");
            //DataSet ds1 = WpfLsAdminClass.GetLmsDataSet(pap1);
            //if (ds1 == null)
            //    return;

            //var ListMouzaArea = ds1.Tables[0].DataTableToList<CustomViewClasses.AreaListViewItem>();
            //if (ListMouzaArea.Count == 0)
            //    return;

            this.ListMouzaAreaChild.Clear();
            this.ListMouzaAreaChild = this.ListMouzaAreaMaster.FindAll(x => x.comcod == ZoneToFind1 && x.unitcod.Substring(0, 6) == unitcod1.Substring(0, 6)).ToList().CopyList();

            if (this.ListMouzaAreaChild.Count == 0)
                return await Task.FromResult(false);

            int sl1 = 1;
            foreach (var mouza in this.ListMouzaAreaChild)
            {
                mouza.slnum = sl1.ToString() + ".";
                mouza.unitnam = mouza.unitnam.Trim() + " " + mouza.unittype.Trim();// + " (" + ThanaName1.Trim() + ")";
                var lst1p = this.ListPermittedArea.FindAll(x => x.unitcod == mouza.unitcod).ToList();
                mouza.rowid = (lst1p.Count > 0 ? 1 : 0);
                if (mouza.unitcod.Substring(6, 3) != "000")
                    mouza.unitdesc1 = CustomFunctions.UnicodeNumEng2Ban(mouza.unitcod.Substring(6, 3));
                sl1++;
            }
            this.dgvMouzaArea.ItemsSource = this.ListMouzaAreaChild;
            var itm2 = (CustomViewClasses.AreaListViewItem)this.dgvMouzaArea.Items[0];
            this.dgvMouzaArea.ScrollIntoView(itm2);
            return await Task.FromResult(true);
        }

        private async void chkAllZilaThanaMouza_Click(object sender, RoutedEventArgs e)
        {
            //chkAllZila,   chkAllThana,   chkAllMouza, chkdgvMouza
            var chk1 = (System.Windows.Controls.CheckBox)sender;
            string chk1Name = chk1.Name;
            string ZoneCode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
            string unitcod1 = chk1.Uid;
            string unitnam1 = chk1.Tag.ToString();
            bool chkval = (chk1.IsChecked == true ? true : false);
            switch (chk1Name)
            {
                case "chkAllZila":
                    this.chkAllThana.IsChecked = false;
                    this.chkAllThana.IsEnabled = !chkval;
                    this.chkAllMouza.IsChecked = false;
                    this.chkAllMouza.IsEnabled = !chkval;
                    break;
                case "chkAllThana":
                    this.chkAllMouza.IsChecked = false;
                    this.chkAllMouza.IsEnabled = !chkval;
                    break;
                //case "chkAllMouza":
                //    this.stkpMouzaList.Visibility = (chk1.IsChecked == true ? Visibility.Hidden : Visibility.Visible);
                //break;
                case "chkdgvMouza":
                    break;
            }

            this.stkpMouzaList.Visibility = Visibility.Visible;
            this.stkpThanaList.Visibility = Visibility.Visible;
            this.stkpZilaList.Visibility = Visibility.Visible;

            if (this.chkAllZila.IsChecked == true || this.chkAllZila.IsEnabled == false)
            {
                this.stkpZilaList.Visibility = Visibility.Hidden;
                this.stkpThanaList.Visibility = Visibility.Hidden;
            }
            if (this.chkAllThana.IsChecked == true || this.chkAllThana.IsEnabled == false)
            {
                this.stkpThanaList.Visibility = Visibility.Hidden;
                this.stkpMouzaList.Visibility = Visibility.Hidden;
            }

            if (this.chkAllMouza.IsChecked == true || this.chkAllMouza.IsEnabled == false)
            {
                this.stkpMouzaList.Visibility = Visibility.Hidden;
            }
            await this.AddRemovePermittedArea(unitcod1, unitnam1, chkval, chk1Name);
            //if (chk1.IsChecked == true)
            //    Xceed.Wpf.Toolkit.MessageBox.Show(chk1Name + " - " + chk1.Uid + " - " + chk1.Tag.ToString());            
        }
        private async Task<bool> AddRemovePermittedArea(string unitcod1, string unitnam1, bool chkval = false, string chk1Name1 = "")
        {
            try
            {
                string ZoneCode1 = ((ComboBoxItem)this.cmbZoneToFind.SelectedItem).Tag.ToString();
                if (!chkval)
                {
                    this.ListPermittedArea = this.ListPermittedArea.FindAll(x => x.unitcod != unitcod1).ToList();
                    //chkAllZila,   chkAllThana,   chkAllMouza, chkdgvMouza
                    switch (chk1Name1)
                    {
                        case "chkAllZila":
                            this.cmbZila_SelectionChanged(null, null);
                            break;
                        case "chkAllThana":
                            this.cmbThana_SelectionChanged(null, null);
                            break;
                    }
                }
                else
                {
                    var lstp1 = this.ListPermittedArea.FindAll(x => x.unitcod == unitcod1).ToList();
                    if (lstp1.Count > 0)
                        return await Task.FromResult(false);

                    var itm1 = new CustomViewClasses.AreaListViewItem()
                    {
                        comcod = ZoneCode1,
                        unitcod = unitcod1,
                        unitnam = unitnam1,
                        areatype = "",
                        areatypedes = "",
                        fbold = "Normal",
                        fcolor = "Black",
                        geocode = "",
                        resanum = "",
                        rowid = 1,
                        slnum = "",
                        unitcod1 = "",
                        unitdesc1 = "",
                        unitdesc2 = "",
                        unitrefs = "",
                        unittype = "",
                        ursstatus = ""
                    };
                    this.ListPermittedArea.Add(itm1);
                }
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("UserCfg-07: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
            return await Task.FromResult(true);
        }
        private void chkAlldgvMouzaList_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = (((System.Windows.Controls.CheckBox)sender).IsChecked == true);
            foreach (var item in this.ListMouzaAreaChild)
                item.rowid = (isChecked ? 1 : 0);
            this.dgvMouzaArea.Items.Refresh();
        }


        private void dgvAllUser_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }
    }
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (Visibility)value == Visibility.Visible;
        }
    }


    public class AuthObjGridToolTipConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                CustomClasses.UserInterfaceAuth.uiObjInfo obj1 = value as CustomClasses.UserInterfaceAuth.uiObjInfo;
                return string.Format("{0}: {1}", obj1.uitype, obj1.uidesc);
            }
            catch
            {
                return "";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
