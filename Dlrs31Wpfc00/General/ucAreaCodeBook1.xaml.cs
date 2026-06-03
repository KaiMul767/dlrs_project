using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs11RptGenLib.General;
using Dlrs31Wpfc00.UserControls;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Interaction logic for ucAreaCodeBook1.xaml
    /// </summary>
    public partial class ucAreaCodeBook1 : System.Windows.Controls.UserControl
    {
        private bool FrmInitialized = false;
        private List<CustomViewClasses.AreaListViewItem> ListAreaInfCodeBookZila { get; set; }
        private List<CustomViewClasses.AreaListViewItem> ListAreaInfCodeBook { get; set; }
        private List<CustomViewClasses.AreaListViewItem> ListAreaInfMainCodeBook { get; set; }
        private List<CustomViewClasses.AreaListViewItem> ListAreaInfMain1CodeBook { get; set; }
        private List<CustomViewClasses.AreaListViewItem> ListAreaInfMain2CodeBook { get; set; }
        private List<CustomViewClasses.GenDetailsListInfo> ListGenDetailsInfo { get; set; }
        private List<CustomClasses.ResInfCodeBook> LocalStaffList = new List<CustomClasses.ResInfCodeBook>();
        private List<CustomClasses.UserInterfaceAuth.AppUserList> UserList1Master = new List<CustomClasses.UserInterfaceAuth.AppUserList>();
        
        private uimLisGeneral uimGen1 = new uimLisGeneral();

        private string AreaManinGroup = "";
        public ucAreaCodeBook1()
        {
            InitializeComponent();
        }

        public ucAreaCodeBook1(string MainGroup = "")
        {
            InitializeComponent();

            if (DesignerProperties.GetIsInDesignMode(this))
                return;

            this.AreaManinGroup = MainGroup;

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
                this.ListAreaInfCodeBook = new List<CustomViewClasses.AreaListViewItem>();
                this.stkpDataView.Visibility = Visibility.Collapsed;
                this.gridCodeEntry.Visibility = Visibility.Collapsed;
                await this.ActivateAuthObjects();
                await this.GetGroupAreaInfData();
                if (this.ListAreaInfMain1CodeBook.Count == 0)
                    return;
          
                this.cmbZone.ItemsSource = CustomBaseInfo.AllZoneInfList;

                if (CustomBaseInfo.AllZoneInfList.Count == 1)
                {
                    this.cmbZone.SelectedValue = CustomBaseInfo.AllZoneInfList[0].comcod;
                    this.cmbZone_SelectionChanged(null, null);
                    this.cmbZone.IsEnabled = false;
                }
                var pap1 = uimGen1.SetParamSysResInfCodeBook("0000", "9[56]%", "5", "APPUSERONLY", CustomBaseInfo.SignedInUserList[0].rescode);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a != null)
                    this.LocalStaffList = CustomFunctions.JsonStringToList<CustomClasses.ResInfCodeBook>(JsonDs1a, "Table");
                foreach (CustomClasses.ResInfCodeBook item in this.LocalStaffList)
                    item.resdesc1 = item.resdesc1.Substring(6).Trim();

                string zonecode1 = this.cmbZone.SelectedValue.ToString();
                await this.GetUserList(zonecode1);
            }
            this.gridCodeEntry.Visibility = Visibility.Collapsed;
        }
        private async Task<bool> GetGroupAreaInfData()
        {
            var pap1 = this.uimGen1.SetParamSysAreaInfCodeBook(CustomBaseInfo.AppComCode, this.AreaManinGroup + "%", "123");
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.ListAreaInfMainCodeBook = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");
            this.ListAreaInfMain1CodeBook = this.ListAreaInfMainCodeBook.FindAll(x => x.unitcod.Substring(4, 5) == "00000").ToList();
            return await Task.FromResult(true);
        }

        private void GetAreaInfData()
        {

        }
        private async Task<bool> GetMouzaAreaInfData(string unitcod1)
        {
            this.dgvArea.ItemsSource = null;
            var pap1 = this.uimGen1.SetParamSysAreaInfCodeBook(CustomBaseInfo.AppComCode, unitcod1 + "%", "1234");
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.ListAreaInfCodeBook = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");

            foreach (var areaItem in this.ListAreaInfCodeBook)
            {
                areaItem.StaffResDesc1 = this.LocalStaffList
                    .FirstOrDefault(staff => staff?.rescode == areaItem.rescode)
                    ?.resdesc1 ?? string.Empty;
            }
            this.dgvArea.ItemsSource = this.ListAreaInfCodeBook;
            return await Task.FromResult(true);
        }

        private async Task<bool> ActivateAuthObjects()
        {
           
            if (CustomBaseInfo.SignedInUserAuthList.Find(x => x.uicode.Contains("frmAreaCodeBook1_chkAdEd")) == null)
                this.chkAdEd.Visibility = Visibility.Hidden;

            if (CustomBaseInfo.AllZoneInfList.Count == 1)
                this.chkAdEd.Visibility = Visibility.Hidden;

            return await Task.FromResult(true);
        }

        private async void AutoCompleteAreaCode_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
        {
            if (string.IsNullOrEmpty(args.Pattern))
                args.CancelBinding = true;
            else
                args.DataSource = await this.GetAreaInfList(args.Pattern);
        }

        private async Task<ObservableCollection<CustomViewClasses.AreaListViewItem>> GetAreaInfList(string Pattern)
        {
            Pattern = CustomFunctions.UnicodeNumEng2Ban(Pattern);
            var list1 = new ObservableCollection<CustomViewClasses.AreaListViewItem>(this.ListAreaInfCodeBook.Where((x, match) => (x.unitdesc2.Trim()).Contains(Pattern.Trim())).Take(100));
            return await Task.FromResult(list1);
        }
        private async void BtnFindAreaCode_Click(object sender, RoutedEventArgs e)
        {
            if (this.AutoCompleteAreaCode.SelectedValue == null)
                return;

            string unitcode1 = this.AutoCompleteAreaCode.SelectedValue.ToString().Trim();
            this.AutoCompleteAreaCode.SelectedValue = null;

            if (unitcode1.Length == 0)
                return;

            await this.ScrollSelectListViewItem(unitcode1);
        }
        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            string gv1 = this.cmbZila.SelectedValue.ToString().Trim();// this.cmbMainGroup2.SelectedValue.ToString().Trim();
            string gv2 = ((ComboBoxItem)this.cmbThana.SelectedItem).Tag.ToString().Trim();
            gv1 = (gv1 != gv2 ? gv2 : gv1);

            string unitcod1 = (gv1.Substring(2, 7) == "0000000" ? gv1.Substring(0, 2) : (gv1.Substring(4, 5) == "00000" ? gv1.Substring(0, 4) : gv1.Substring(0, 6)));
            string level1 = "1234";
            var pap1 = this.uimGen1.SetParamSysAreaInfCodeBook(CustomBaseInfo.AppComCode, unitcod1 + "%", level1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return;

            List<CustomViewClasses.AreaListViewItem> list1a = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(JsonDs1a, "Table");

            List<CustomReportClasses.RptAreaCodeBook1> list1 = new List<CustomReportClasses.RptAreaCodeBook1>();
            foreach (CustomViewClasses.AreaListViewItem item in list1a)
            {
                list1.Add(new CustomReportClasses.RptAreaCodeBook1()
                {
                    slnum = item.slnum,
                    comcod = item.comcod,
                    unitcod = item.unitcod,
                    unitcod1 = item.unitcod1,
                    unitnam = item.unitnam + " " + item.unittype,// + (item.unitcod.Substring(2, 7) == "0000000" ? " বিভাগ" : (item.unitcod.Substring(4, 5) == "00000" ? " জেলা" : (item.unitcod.Substring(6, 3) == "000" ? " থানা" : ""))),
                    unitdesc1 = item.unitdesc1,
                    resanum = item.resanum.Trim(),
                    geocode = item.geocode.Trim(),
                    areatype = item.areatype.Trim(),
                    areatypedes = item.areatypedes,
                    unitrefs = item.unitrefs
                });
            }

            string strLevels = "৪";

            if (list1.Count == 0)
                return;

            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);

            string ZoneCode1 = this.cmbZone.SelectedValue.ToString();
            string ZilaCode1 = this.cmbZila.SelectedValue.ToString();

            var zone1a = CustomBaseInfo.AllZoneInfList.FindAll(x => x.comcod == ZoneCode1).ToList();
            var zila1a = this.ListAreaInfCodeBookZila.FindAll(x => x.unitcod == ZilaCode1).ToList();

            string Thana1 = "";
            if (this.cmbThana.SelectedIndex > 0)
                Thana1 = this.cmbThana.Text + ", ";

            string ZoneZilaThana = Thana1 + zila1a[0].unitnam + " জেলা, " + zone1a[0].comsnam;
            list3[0].RptCompName = "ভূমি রেকর্ড ও জরিপ অধিদপ্তর, বাংলাদেশ";
            list3[0].RptParVal1 = "মৌজার তালিকা - " + ZoneZilaThana;// (স্তর - " + strLevels + ")";
            LocalReport rpt1 = await GeneralReportSetup.GetLocalReport("General.RptAreaCodeBook1", list1, null, list3); // ( R_01_RptSetup.RptSetupItemList1(ds1, ds2);
            string WindowTitle1 = list3[0].RptParVal1;
            string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
            string RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));
            await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode);
        }

        private async void TreeArea_GotFocus(object sender, RoutedEventArgs e)
        {
            System.Windows.Controls.TreeView tv1a = (System.Windows.Controls.TreeView)sender;
            if (tv1a.SelectedItem == null)
                return;

            string tagCode = ((TreeViewItem)tv1a.SelectedItem).Tag.ToString().Trim();
            if (this.chkAdEd.IsChecked == true)
                await this.showTextBoxData(tagCode);

            if (this.chkExtraInfo.IsChecked == true)
                await this.ShowExtraData(tagCode);

            await this.ScrollSelectListViewItem(tagCode);
        }
        private async Task<bool> ScrollSelectListViewItem(string unitcod1)
        {
            int z = 0;

            foreach (CustomViewClasses.AreaListViewItem item3 in this.ListAreaInfCodeBook)
            {
                if (item3.unitcod == unitcod1)
                    break;
                z++;
            }
            if (this.dgvArea.Items.Count > 0)
            {
                z = (this.dgvArea.Items.Count == z ? z - 1 : z);
                this.dgvArea.ScrollIntoView(this.dgvArea.Items[z]);
                this.dgvArea.SelectedIndex = z;
            }
            return await Task.FromResult(false);
        }
        private async Task<bool> ShowExtraData(string Code1)
        {
            CustomViewClasses.AreaListViewItem[] row1 = this.ListAreaInfCodeBook.FindAll(x => x.unitcod == Code1).ToArray();
            return await Task.FromResult(false);
        }
        private void DgvArea_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.dgvArea.SelectedItem == null)
                return;

            this.chkAdEd.IsChecked = true;
            this.ChkAdEd_Click(null, null);
        }
        private void CodeValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]");
            e.Handled = regex.IsMatch(e.Text);
        }
        private void DgvArea_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key != Key.Return)
                return;

            this.DgvArea_MouseDoubleClick(null, null);
        }

        private void DgvArea_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvArea.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvArea.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }
        private async Task<ContextMenu> GetContextMenu()
        {
            ContextMenu cm1 = new ContextMenu();
            MenuItem mi1 = new MenuItem
            {
                Header = "Add"
            };
            mi1.Click += this.ContextMenu_OnClick;
            MenuItem mi2 = new MenuItem
            {
                Header = "Edit"
            };
            mi2.Click += this.ContextMenu_OnClick;
            MenuItem mi3 = new MenuItem
            {
                Header = "View"
            };
            mi3.Click += this.ContextMenu_OnClick;
            MenuItem mi4 = new MenuItem
            {
                Header = "Add/Edit Extra Info"
            };
            mi4.Click += this.ContextMenu_OnClick;

            cm1.Items.Add(mi1);
            cm1.Items.Add(mi2);
            cm1.Items.Add(mi3);
            cm1.Items.Add(mi4);
            return await Task.FromResult(cm1);
        }
        private async void ContextMenu_OnClick(object sender, RoutedEventArgs e)
        {
            string ItemTxt1 = ((MenuItem)sender).Header.ToString();

            string areacode1 = "XXXXXXXXX";
            if (this.dgvArea.SelectedItem != null)
            {
                CustomViewClasses.AreaListViewItem itm1 = (CustomViewClasses.AreaListViewItem)this.dgvArea.SelectedItem;
                areacode1 = itm1.unitcod;
            }

            if (areacode1 == "XXXXXXXXX")
                return;

            await this.showTextBoxData(areacode1);

            this.chkAdEd.IsChecked = true;
            this.ChkAdEd_Click(null, null);

            switch (ItemTxt1)
            {
                case "Add":
                    this.btnArea_Click(new System.Windows.Controls.Button() { Name = "btnAdd" }, null);
                    break;
                case "Edit":
                    this.btnArea_Click(new System.Windows.Controls.Button() { Name = "btnEdit" }, null);
                    break;
                case "View":
                    this.btnAdd.IsEnabled = false;
                    this.btnEdit.IsEnabled = false;
                    this.btnUpdate.IsEnabled = false;
                    break;
                case "Add/Edit Extra Info":
                    this.TreeArea_GotFocus(this.treeArea, null);
                    break;
            }
        }
        private async Task<bool> showTextBoxData(string Code1)
        {
            this.autoUserSearch.Text = string.Empty;
            this.autoUserSearch.SelectedValue = null;
            this.txtblMnGr.Text = "";
            string cod1 = Code1.Substring(0, 2) + "0000000";
            string cod2 = Code1.Substring(0, 4) + "00000";
            string cod3 = Code1.Substring(0, 6) + "000";

            //List<CustomViewClasses.AreaListViewItem> subcod1 = this.ListAreaInfMain2CodeBook.FindAll(x => x.unitcod == cod1);
            //List<CustomViewClasses.AreaListViewItem> subcod2 = this.ListAreaInfMain2CodeBook.FindAll(x => x.unitcod == cod2);
            //List<CustomViewClasses.AreaListViewItem> subcod3 = this.ListAreaInfMain2CodeBook.FindAll(x => x.unitcod == cod3);

            //string MainDesc1 = (subcod1.Count > 0 && subcod1[0].unitcod != Code1 ? "বিভাগ : " + subcod1[0].unitdesc1.Trim() : "");
            //MainDesc1 += (subcod1.Count > 0 && subcod2.Count > 0 && subcod2[0].unitcod != Code1 ? "\nজেলা : " + subcod2[0].unitdesc1.Trim() : "");
            //MainDesc1 += (subcod1.Count > 0 && subcod2.Count > 0 && subcod3.Count > 0 && subcod3[0].unitcod != Code1 ? "\nথানা : " + subcod3[0].unitdesc1.Trim() : "");

            //this.txtblMnGr.Text = CustomFunctions.UnicodeNumEng2Ban(MainDesc1);

            CustomViewClasses.AreaListViewItem[] row1 = this.ListAreaInfCodeBook.FindAll(x => x.unitcod == Code1).ToArray();
            string usrresnum = row1?[0]?.rescode?.Trim() ?? string.Empty;
            
            var item = this.LocalStaffList?
               .FirstOrDefault(x => x?.rescode == usrresnum);

            if (item != null)
            {
                var lst1 = this.UserList1Master?
                    .Where(x => x?.rescode == item.rescode)
                    .ToList();

                if (lst1 != null && lst1.Count > 0 && !string.IsNullOrWhiteSpace(lst1[0]?.signinnam))
                {
                    item.resdesc1 = (item.resdesc1?.Trim() ?? string.Empty) +
                                    " (সাইন-ইন আইডি : " + lst1[0].signinnam.Trim() + ")";
                }
            }

            string unitCod1 = CustomFunctions.UnicodeNumEng2Ban(row1[0].unitcod.ToString());
            this.txtUnitCod1.Text = unitCod1.Substring(0, 2);
            this.txtUnitCod2.Text = unitCod1.Substring(2, 2);
            this.txtUnitCod3.Text = unitCod1.Substring(4, 2);
            this.txtUnitCod4.Text = unitCod1.Substring(6, 3);
            this.lblUnitCod.Content = CustomFunctions.UnicodeNumEng2Ban(row1[0].unitcod.ToString());
            this.lblUnitCod.Tag = row1[0].unitcod.ToString();

            this.txtunitnam.Text = row1[0].unitnam.ToString();
            this.txtresanum.Text = row1[0].resanum.Trim();
            this.txtgeocode.Text = row1[0].geocode.Trim();
            this.txtunitrefs.Text = row1[0].unitrefs.Trim();
            string unittype1 = row1[0].unittype.Trim();
            string areatype1 = row1[0].areatype.Trim();

            if (!string.IsNullOrWhiteSpace(item?.resdesc1))
            {
                this.autoUserSearch.Text = item.resdesc1.Trim();
                this.autoUserSearch.SelectedValue = item.rescode;
            }

            //this.cmbAreaType.SelectedIndex = 0;
            foreach (ComboBoxItem aitem in this.cmbAreaType.Items)
            {
                if (aitem.Uid == areatype1)
                {
                    this.cmbAreaType.SelectedItem = aitem;
                    break;
                }
            }
            this.cmbUnitType.SelectedIndex = 0;
            foreach (ComboBoxItem utype in this.cmbUnitType.Items)
            {
                if (utype.Content.ToString() == unittype1)
                {
                    this.cmbUnitType.SelectedItem = utype;
                    break;
                }
            }

            this.stkpCodeEntry.IsEnabled = false;
            this.chkExtraInfo.Visibility = Visibility.Hidden;// Visibility.Visible;  Temporary Stopped
            this.chkExtraInfo.IsChecked = false;
            this.chkExtraInfo_Click(null, null);
            return await Task.FromResult(false);
        }
        private async void btnExpandCollapse_Click(object sender, RoutedEventArgs e)
        {
            bool ExpandCollapse = (((System.Windows.Controls.Button)sender).Name == "btnExpandAll" ? true : false);
            foreach (TreeViewItem treevi1 in treeArea.Items)
                await this.TreeViewItemsExpandCollapse(treevi1, ExpandCollapse);
        }
        private async Task<bool> TreeViewItemsExpandCollapse(TreeViewItem treevX, bool ExpandCollapse = false)
        {
            //Note: 
            treevX.IsExpanded = ExpandCollapse;
            foreach (TreeViewItem treevY in treevX.Items)
            {
                treevY.IsExpanded = ExpandCollapse;
                if (treevY.Items.Count > 0)
                    await TreeViewItemsExpandCollapse(treevY, ExpandCollapse);
            }

            return await Task.FromResult(false);
        }
        private async void btnArea_Click(object sender, RoutedEventArgs e)
        {
            string btnNam1 = ((System.Windows.Controls.Button)sender).Name.ToString().Trim();
            switch (btnNam1)
            {
                case "btnAdd":
                    this.stkpCodeEntry.IsEnabled = true;
                    this.txtUnitCod1.IsEnabled = false;
                    this.txtUnitCod2.IsEnabled = false;// (true && this.chkLevel2.IsChecked == true);
                    this.txtUnitCod3.IsEnabled = false;
                    this.txtUnitCod4.IsEnabled = true;
                    this.btnUpdate.Tag = "Add";
                    await this.AddEdit();
                    this.txtUnitCod1.Focus();
                    break;
                case "btnEdit":
                    this.stkpCodeEntry.IsEnabled = true;
                    this.txtUnitCod1.IsEnabled = false;
                    this.txtUnitCod2.IsEnabled = false;
                    this.txtUnitCod3.IsEnabled = false;
                    this.txtUnitCod4.IsEnabled = false;
                    this.btnUpdate.Tag = "Edit";
                    await this.AddEdit();
                    this.txtunitnam.Focus();
                    break;
                case "btnUpdate":
                    await this.UpdateAreaInf();
                    break;
                case "btnCancel":
                    this.btnUpdate.Tag = "None";
                    btnUpdate.IsEnabled = false;
                    btnAdd.IsEnabled = true;
                    btnEdit.IsEnabled = true;
                    this.chkAdEd.IsChecked = false;
                    this.ChkAdEd_Click(null, null);
                    break;
            }

        }

        private async Task<bool> UpdateAreaInf()
        {
            string unitCod1 = this.txtUnitCod1.Text.Trim() + this.txtUnitCod2.Text.Trim() + this.txtUnitCod3.Text.Trim() + this.txtUnitCod4.Text.Trim();
            if (unitCod1.Length == 0)
                return await Task.FromResult(false);

            unitCod1 = CustomFunctions.UnicodeNumBan2Eng(unitCod1);
            if ((unitCod1.Substring(2, 2) == "00" && unitCod1.Substring(4, 5) != "00000") || (unitCod1.Substring(4, 2) == "00" && unitCod1.Substring(6, 3) != "000"))
            {
                System.Windows.MessageBox.Show("অকার্য্যকর কোডটি সংরক্ষণ করা হয় নাই।\nকার্য্যকর কোড দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return await Task.FromResult(false);
            }
            if (this.txtUnitCod4.IsEnabled)
            {
                List<CustomViewClasses.AreaListViewItem> list1 = this.ListAreaInfCodeBook.FindAll(x => x.unitcod == unitCod1);
                if (list1.Count > 0)
                {
                    System.Windows.MessageBox.Show("কোডটি ইতোমধ্যে সংরক্ষণ করা হয়েছে।\nপুনরায় সংরক্ষণ করার দরকার নাই, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return await Task.FromResult(false);
                }
            }
            //if (MessageBox.Show("Confirm update", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
            //   MessageBoxImage.Question, MessageBoxResult.Yes, MessageBoxOptions.DefaultDesktopOnly) != MessageBoxResult.Yes)
            if (System.Windows.MessageBox.Show("তথ্য সংরক্ষণ নিশ্চিত", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
             MessageBoxImage.Question, MessageBoxResult.Yes, System.Windows.MessageBoxOptions.None) != MessageBoxResult.Yes)
            {
                return await Task.FromResult(false);
            }

            string ZoneCode = ((CustomClasses.AllZoneInfCodeBook)this.cmbZone.SelectedItem).comcod;
            string unitnam1 = this.txtunitnam.Text.Trim();
            string resanum1 = this.txtresanum.Text.Trim();
            string geocode1 = this.txtgeocode.Text.Trim();
            string areatype1 = ((ComboBoxItem)this.cmbAreaType.SelectedItem).Uid;
            string unitrefs1 = this.txtunitrefs.Text.Trim();
            string unittype1 = ((ComboBoxItem)this.cmbUnitType.SelectedItem).Content.ToString();
            string AddEdit1 = this.btnUpdate.Tag.ToString().Trim();

            string lattitude = this.txtlattitute.Text.Trim();
            string longitude = this.txtlonggitude.Text.Trim();
            string unitresnum = this.autoUserSearch.SelectedValue.ToString().Trim();

            // CustomBaseInfo.AppComCode
            var pap1 = this.uimGen1.SetParamSysUpdateAreaInf(ZoneCode, unitCod1, unitnam1, unitrefs1, resanum1, geocode1, areatype1, unittype1, AddEdit1, lattitude, longitude, unitresnum);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                System.Windows.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return await Task.FromResult(false);
            }

            this.lblUnitCod.Content = this.txtUnitCod1.Text.Trim() + "-" + this.txtUnitCod2.Text.Trim() + "-" + this.txtUnitCod3.Text.Trim() + "-" + this.txtUnitCod4.Text.Trim();
            this.lblUnitCod.Tag = unitCod1;

            btnUpdate.IsEnabled = false;
            btnAdd.IsEnabled = true;
            btnEdit.IsEnabled = true;
            //this.btnShowThanaMouza.Content = "তালিকা দেখাও";
            //this.btnShowThanaMouza_Click(null, null);
            await this.BindAreaTreeWithZone(this.treeArea, await this.GetContextMenu());
            await this.ScrollSelectListViewItem(unitCod1);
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
        private async Task<bool> AddEdit()
        {
            this.btnUpdate.IsEnabled = true;
            this.btnAdd.IsEnabled = false;
            this.btnEdit.IsEnabled = false;
            return await Task.FromResult(false);
        }

        private void chkExtraInfo_Click(object sender, RoutedEventArgs e)
        {
            this.stkpExtraCode.Visibility = (this.chkExtraInfo.IsChecked == true ? Visibility.Visible : Visibility.Collapsed);
        }
        private async void ChkAdEd_Click(object sender, RoutedEventArgs e)
        {
            this.stkpExtraCode.Visibility = Visibility.Collapsed;
            this.chkExtraInfo.IsChecked = false;
            if (this.chkAdEd.IsChecked == true)
            {
                if (this.dgvArea.SelectedIndex >= 0)
                {
                    CustomViewClasses.AreaListViewItem item1 = (CustomViewClasses.AreaListViewItem)this.dgvArea.SelectedItem;
                    if (item1.unitcod.Substring(4, 5) == "00000")
                    {
                        this.chkAdEd.IsChecked = false;
                        return;
                    }
                    await this.showTextBoxData(item1.unitcod);
                }
                this.chkExtraInfo.IsChecked = false;
                this.chkExtraInfo_Click(null, null);
            }
            this.gridCodeEntry.Visibility = (this.chkAdEd.IsChecked == true ? Visibility.Visible : Visibility.Collapsed);
        }
        private void txtArea_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (!e.Key.Equals(Key.Enter)) return;

            UIElement element = sender as UIElement;
            if (element != null) element.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
        }             

        private void lbldgExtraInfoRptSlno_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }

        private async void btnShowThanaMouza_Click(object sender, RoutedEventArgs e)
        {
            if (this.btnShowThanaMouza.Content.ToString() == "পরবর্তী তালিকা")
            {
                this.stkpDataView.Visibility = Visibility.Collapsed;
                this.stkpThanaSelection.IsEnabled = true;
                this.dgvArea.ItemsSource = null;
                this.treeArea.Items.Clear();
                this.ListAreaInfCodeBook.Clear();
                this.chkAdEd.IsChecked = false;
                this.ChkAdEd_Click(null, null);
                this.btnShowThanaMouza.Content = "তালিকা দেখাও";
                return;
            }
            await this.BindAreaTreeWithZone(this.treeArea, await this.GetContextMenu());
            this.stkpThanaSelection.IsEnabled = false;
            this.btnShowThanaMouza.Content = "পরবর্তী তালিকা";
        }

        private async Task<bool> BindAreaTreeWithZone(System.Windows.Controls.TreeView tv1, ContextMenu mnu1)
        {
            if (this.cmbZila.SelectedItem == null)
                return await Task.FromResult(false);

            if (this.cmbThana.SelectedItem == null)
                return await Task.FromResult(false);

            this.stkpDataView.Visibility = Visibility.Visible;
            tv1.Items.Clear();
            string gv1 = this.cmbZila.SelectedValue.ToString().Trim();// this.cmbMainGroup2.SelectedValue.ToString().Trim();
            string gv2 = ((ComboBoxItem)this.cmbThana.SelectedItem).Tag.ToString().Trim();
            gv1 = (gv1 != gv2 ? gv2 : gv1);

            string unitcod1a = (gv1.Substring(2, 7) == "0000000" ? gv1.Substring(0, 2) : (gv1.Substring(4, 5) == "00000" ? gv1.Substring(0, 4) : gv1.Substring(0, 6)));

            int dzl1 = (gv1.Substring(2, 7) == "0000000" ? 2 : 4);
            int dzl2 = (gv1.Substring(2, 7) == "0000000" ? 2 : (gv1.Substring(4, 5) == "00000" ? 4 : 6));
            string main1val = gv1.Substring(0, 2) + "0000000";
            string main2val = gv1.Substring(0, dzl1);
            string main3val = gv1.Substring(0, dzl2);

            this.dgvArea.ItemsSource = null;
            this.ListAreaInfCodeBook.Clear();

            await this.GetMouzaAreaInfData(unitcod1a);
            int ZoneIndex = this.cmbZone.SelectedIndex;
            string ZoneID = CustomBaseInfo.AllZoneInfList[ZoneIndex].comcod.Trim();
            string ZoneName = CustomBaseInfo.AllZoneInfList[ZoneIndex].comsnam.Trim();
            TreeViewItem tvi1 = new TreeViewItem() { Header = ZoneName, Tag = ZoneID, ToolTip = ZoneID + " - " + ZoneName, ContextMenu = mnu1, IsExpanded = true };

            var list2 = this.ListAreaInfCodeBook.FindAll(x => x.comcod == ZoneID && x.unitcod.Substring(2, 7) != "0000000"
                        && x.unitcod.Substring(4, 5) == "00000").ToList();

            if (list2.Count == 0)
                list2 = this.ListAreaInfMain1CodeBook.FindAll(x => x.unitcod.Substring(0, dzl1) == main2val && x.unitcod.Substring(2, 7) != "0000000" && x.unitcod.Substring(4, 5) == "00000").ToList();

            foreach (CustomViewClasses.AreaListViewItem ac2 in list2)//ListAreaInfMain1CodeBook)
            {
                string cod2 = ac2.unitcod.Substring(0, 4);
                TreeViewItem tvi2 = new TreeViewItem()
                {
                    Header = CustomFunctions.UnicodeNumEng2Ban(ac2.unitcod.Substring(0, 4) + " - " + ac2.unitdesc1.Trim().Substring(10)),
                    Tag = ac2.unitcod,
                    ToolTip = CustomFunctions.UnicodeNumEng2Ban(ac2.unitcod1 + " - " + ac2.unitdesc1.Trim()),
                    ContextMenu = mnu1,
                    IsExpanded = true,
                    FontWeight = FontWeights.Bold,
                    Foreground = System.Windows.Media.Brushes.Red
                };
                var list3 = ListAreaInfCodeBook.FindAll(x => x.unitcod.Substring(4, 5) != "00000" && x.unitcod.Substring(6, 3) == "000" && x.unitcod.Substring(0, 4) == cod2
                    && x.unitcod.Substring(0, dzl2) == main3val);

                //if(list3.Count ==0)
                //    list3 = ListAreaInfMain2CodeBook.FindAll(x => x.unitcod.Substring(4, 5) != "00000" && x.unitcod.Substring(0, 4) == cod2  && x.unitcod.Substring(0, dzl2) == main3val);
                int idx3 = 0;
                var brush3 = System.Windows.Media.Brushes.Maroon;
                foreach (CustomViewClasses.AreaListViewItem ac3 in list3)
                {
                    string cod3 = ac3.unitcod.Substring(0, 6);
                    brush3 = (idx3 == 0 ? System.Windows.Media.Brushes.Maroon : (idx3 == 1 ? System.Windows.Media.Brushes.Blue
                     : (idx3 == 2 ? System.Windows.Media.Brushes.DarkGreen : (idx3 == 3 ? System.Windows.Media.Brushes.DarkMagenta : System.Windows.Media.Brushes.DarkOrange))));
                    TreeViewItem tvi3 = new TreeViewItem()
                    {
                        Header = CustomFunctions.UnicodeNumEng2Ban(ac3.unitcod.Substring(4, 2) + " - " + ac3.unitnam.Trim() + " " + ac3.unittype.Trim()),
                        Tag = ac3.unitcod,
                        ToolTip = CustomFunctions.UnicodeNumEng2Ban(ac3.unitcod1 + " - " + ac3.unitnam.Trim()),
                        ContextMenu = mnu1,
                        IsExpanded = (list3.Count == 1),// true
                        FontWeight = FontWeights.Bold,
                        Foreground = brush3
                    };
                    var list4 = this.ListAreaInfCodeBook.FindAll(x => x.unitcod.Substring(6, 3) != "000" && x.unitcod.Substring(0, 6) == cod3);
                    int idx4 = 0;
                    var brush4 = System.Windows.Media.Brushes.Maroon;
                    foreach (CustomViewClasses.AreaListViewItem ac4 in list4)
                    {
                        string cod4 = ac4.unitcod.Substring(0, 6);
                        brush4 = (idx4 == 0 ? System.Windows.Media.Brushes.Maroon : (idx4 == 1 ? System.Windows.Media.Brushes.Blue
                     : (idx4 == 2 ? System.Windows.Media.Brushes.DarkGreen : (idx4 == 3 ? System.Windows.Media.Brushes.DarkMagenta : System.Windows.Media.Brushes.DarkOrange))));
                        TreeViewItem tvi4 = new TreeViewItem()
                        {
                            Header = CustomFunctions.UnicodeNumEng2Ban(ac4.unitcod.Substring(6, 3) + " - " + ac4.unitnam.Trim()),
                            Tag = ac4.unitcod,
                            ToolTip = CustomFunctions.UnicodeNumEng2Ban(ac4.unitcod1 + " - " + ac4.unitnam.Trim()),
                            ContextMenu = mnu1,
                            FontWeight = FontWeights.Normal,
                            Foreground = brush4
                        };
                        tvi3.Items.Add(tvi4);
                        idx4 = (idx4 > 3 ? 0 : idx4 + 1);
                    }
                    tvi2.Items.Add(tvi3);
                    idx3 = (idx3 > 3 ? 0 : idx3 + 1);
                }
                //tv1.Items.Add(tvi2);
                tvi1.Items.Add(tvi2);
            }
            tv1.Items.Add(tvi1);
            return await Task.FromResult(true);
        }
        private async Task<bool> ShowlblGridTitle()
        {
            if (this.cmbZila.SelectedValue == null)
                return await Task.FromResult(false);
            this.lblDivision.Content = "";
            if (this.ListAreaInfCodeBookZila.Count <= 0)
                await Task.FromResult(false);

            string ZilaCode = this.cmbZila.SelectedValue.ToString();
            var lst1 = this.ListAreaInfMainCodeBook.FindAll(x => x.unitcod == ZilaCode.Substring(0, 2) + "0000000").ToList();
            this.lblDivision.Content = lst1[0].unitnam.Trim();
            this.cmbThana.Items.Clear();
            var lst2 = this.ListAreaInfMainCodeBook.FindAll(x => x.unitcod.Substring(0, 4) == ZilaCode.Substring(0, 4) && x.unitcod.Substring(6, 3) == "000" && x.unitcod.Substring(4, 5) != "00000").ToList();
            this.cmbThana.Items.Add(new ComboBoxItem() { Content = "সকল উপজেলা/থানা", Tag = ZilaCode });
            foreach (var item in lst2)
                this.cmbThana.Items.Add(new ComboBoxItem() { Content = item.unitnam.Trim(), Tag = item.unitcod });
            this.cmbThana.SelectedIndex = 0;
            return await Task.FromResult(false);
        }
        private void cmbZone_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.cmbZone.SelectedValue == null)
                return;

            string ZoneCode = this.cmbZone.SelectedValue.ToString().Trim();
            int ZoneIndex = this.cmbZone.SelectedIndex;
            this.ListAreaInfCodeBookZila = this.ListAreaInfMainCodeBook.FindAll(x => x.comcod == ZoneCode && x.unitcod.Substring(4, 5) == "00000" && x.unitcod.Substring(2, 7) != "0000000").ToList();
            this.cmbZila.ItemsSource = this.ListAreaInfCodeBookZila;
            this.cmbZila.SelectedIndex = 0;
        }

        private async void cmbZila_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            await this.ShowlblGridTitle();
        }

        private void autoUserSearch_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            this.autoUserSearch.ContextMenu.IsOpen = true;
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
    }
}
