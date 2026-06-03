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
    /// Interaction logic for ucLandUseCode1.xaml
    /// </summary>
    public partial class ucLandUseCode1 : System.Windows.Controls.UserControl
    {

        private bool FrmInitialized = false;

        private List<CustomReportClasses.RptLandUseList1> LandUseList1 = new List<CustomReportClasses.RptLandUseList1>();

        private uimLisGeneral uimGen1 = new uimLisGeneral();
        public ucLandUseCode1()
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

                this.gridCodeEntry.Visibility = Visibility.Collapsed;
                await this.ActivateAuthObjects();
                await this.GetLandUseInfoList();
                await this.BindLandUseTree(this.treeLUse, await this.GetContextMenu());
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
            if (this.dgvLUse.SelectedItem != null)
            {
                CustomReportClasses.RptLandUseList1 itm1 = (CustomReportClasses.RptLandUseList1)this.dgvLUse.SelectedItem;
                areacode1 = itm1.lucode;
            }

            if (areacode1 == "XXXXXXXXX")
                return;

            await this.showTextBoxData(areacode1);

            this.chkAdEd.IsChecked = true;
            this.ChkAdEd_Click(null, null);

            switch (ItemTxt1)
            {
                case "Add":
                    this.btnLUse_Click(new System.Windows.Controls.Button() { Name = "btnAdd" }, null);
                    break;
                case "Edit":
                    this.btnLUse_Click(new System.Windows.Controls.Button() { Name = "btnEdit" }, null);
                    break;
                case "View":
                    this.btnAdd.IsEnabled = false;
                    this.btnEdit.IsEnabled = false;
                    this.btnUpdate.IsEnabled = false;
                    break;
                case "Add/Edit Extra Info":
                    this.TreeLUse_GotFocus(this.treeLUse, null);
                    break;
            }
        }
        private async Task<bool> showTextBoxData(string lucode1)
        {
            this.txtblMnGr.Text = "";

            List<CustomReportClasses.RptLandUseList1> subcod1 = this.LandUseList1.FindAll(x => x.lucode == lucode1);

            string MainDesc1 = "ভূমির শ্রেণি : " + subcod1[0].mluname.Trim();
            MainDesc1 += (subcod1[0].lucode.Substring(2, 3) != "000" ? "                ভূমির ধরণ : " + subcod1[0].lutype.Trim() : "");

            this.txtblMnGr.Text = CustomFunctions.UnicodeNumEng2Ban(MainDesc1);

            CustomReportClasses.RptLandUseList1[] row1 = this.LandUseList1.FindAll(x => x.lucode == lucode1).ToArray();

            string unitCod1 = CustomFunctions.UnicodeNumEng2Ban(row1[0].lucode.ToString());
            this.txtLUseCode1.Text = unitCod1.Substring(0, 2);
            this.txtLUseCode2.Text = unitCod1.Substring(2, 3);
            this.lblLUseCode.Content = CustomFunctions.UnicodeNumEng2Ban(row1[0].lucodeb.ToString());
            this.lblLUseCode.Tag = row1[0].lucode.ToString();

            this.txtLuName.Text = row1[0].luname.ToString();
            this.txtLuType.Text = row1[0].lutype.Trim();
            this.stkpCodeEntry.IsEnabled = false;
            return await Task.FromResult(true);
        }

        private async Task<bool> ActivateAuthObjects()
        {
            try
            {
                if (CustomBaseInfo.SignedInUserAuthList.Find(x => x.uicode.Contains("frmLUseCodeBook1_chkAdEd")) == null)
                    this.chkAdEd.Visibility = Visibility.Hidden;

                if (CustomBaseInfo.AllZoneInfList.Count == 1)
                    this.chkAdEd.Visibility = Visibility.Hidden;

            }
            catch (Exception exp)
            {
                WpfProcessClass.ShowCatchErrorMessage("LandUseInfo.01", exp);
            }
            return await Task.FromResult(true);
        }

        private async Task<bool> BindLandUseTree(System.Windows.Controls.TreeView tv1, ContextMenu mnu1)
        {
            if (this.LandUseList1.Count == 0)
                return await Task.FromResult(false);

            tv1.Items.Clear();
            int idx0 = 0;
            var brush0 = System.Windows.Media.Brushes.Maroon;
            foreach (ComboBoxItem cbi1 in this.cmbMainLandUse.Items)
            {
                string tag1 = cbi1.Tag.ToString();
                string head1 = cbi1.Content.ToString();
                if (tag1 == "00000")
                    continue;
                brush0 = (idx0 == 0 ? System.Windows.Media.Brushes.Maroon : (idx0 == 1 ? System.Windows.Media.Brushes.Blue
                       : (idx0 == 2 ? System.Windows.Media.Brushes.DarkGreen : (idx0 == 3 ? System.Windows.Media.Brushes.DarkMagenta : System.Windows.Media.Brushes.DarkOrange))));
                TreeViewItem tvi1 = new TreeViewItem()
                {
                    Header = head1,
                    Tag = tag1,
                    ToolTip = head1,
                    ContextMenu = mnu1,
                    IsExpanded = false,
                    FontWeight = FontWeights.Bold,
                    Foreground = brush0
                };
                var lst2 = LandUseList1.FindAll(x => x.mlucode == tag1).ToList();
                var brush1 = System.Windows.Media.Brushes.Black;
                int idx1 = 0;
                foreach (var item in lst2)
                {
                    brush1 = (idx1 == 0 ? System.Windows.Media.Brushes.Black : (idx1 == 1 ? System.Windows.Media.Brushes.Blue
                        : (idx1 == 2 ? System.Windows.Media.Brushes.DarkGreen : (idx1 == 3 ? System.Windows.Media.Brushes.DarkMagenta : System.Windows.Media.Brushes.DarkOrange))));
                    string head2 = item.lucode.Substring(2, 3) + " - " + item.luname;
                    string toolTip2 = "[" + head1 + "] " + item.lucode + " - " + item.luname;
                    TreeViewItem tvi2 = new TreeViewItem()
                    {
                        Header = head2,
                        Tag = item.lucode,
                        ToolTip = toolTip2,
                        ContextMenu = mnu1,
                        IsExpanded = true,
                        FontWeight = FontWeights.Normal,
                        Foreground = brush1
                    };
                    tvi1.Items.Add(tvi2);
                    idx1 = (idx1 > 3 ? 0 : idx1 + 1);
                }
                tv1.Items.Add(tvi1);
                idx0 = (idx0 > 3 ? 0 : idx0 + 1);
            }
            return await Task.FromResult(true);
        }

        private async Task<bool> GetLandUseInfoList()
        {
            this.dgvLUse.ItemsSource = null;

            var pap1 = uimGen1.SetParamSysLandUseCodeBook(CompCode: CustomBaseInfo.AppComCode);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.LandUseList1.Clear();
            this.LandUseList1 = CustomFunctions.JsonStringToList<CustomReportClasses.RptLandUseList1>(JsonDs1a, "Table");
            var lsit2 = CustomFunctions.JsonStringToList<CustomReportClasses.RptLandUseMainGroupList1>(JsonDs1a, "Table1");
            this.cmbMainLandUse.Items.Clear();
            this.cmbMainLandUse.Items.Add(new ComboBoxItem() { Content = "সকল ভূমির শ্রেণি", Tag = "00000" });
            foreach (var item in lsit2)
                this.cmbMainLandUse.Items.Add(new ComboBoxItem()
                {
                    Content = CustomFunctions.UnicodeNumEng2Ban(item.mlucode.Trim().Substring(0, 2) + " - " + item.mluname.Trim()),
                    Tag = item.mlucode.Trim()
                });
            /*
            DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
            this.cmbMainLandUse.Items.Clear();
            this.cmbMainLandUse.Items.Add(new ComboBoxItem() { Content = "সকল ভূমির শ্রেণি", Tag = "00000" });

            foreach (DataRow dr1 in ds1.Tables[1].Rows)
                this.cmbMainLandUse.Items.Add(new ComboBoxItem()
                {
                    Content = CustomFunctions.UnicodeNumEng2Ban(dr1["mlucode"].ToString().Trim().Substring(0, 2) + " - " + dr1["mluname"].ToString().Trim()),
                    Tag = dr1["mlucode"].ToString().Trim()
                });
            */
            this.cmbMainLandUse.SelectedIndex = 0;
            ////int sl1 = 1;
            ////foreach (DataRow dr1 in ds1.Tables[0].Rows)
            ////{
            ////    this.LandUseList1.Add(new CustomReportClasses.RptLandUseList1()
            ////    {
            ////        slnum = CustomFunctions.UnicodeNumEng2Ban(sl1.ToString()) + ".",
            ////        rsnum = CustomFunctions.UnicodeNumEng2Ban(dr1["rsnum"].ToString()),
            ////        rsname = dr1["rsname"].ToString(),
            ////        rsdesc = dr1["rsdesc"].ToString(),
            ////        fbold = "Normal",
            ////        fcolor = "Black"
            ////    });
            ////    sl1++;
            ////}
            this.dgvLUse.ItemsSource = this.LandUseList1;
            return await Task.FromResult(true);
        }
        private async void btnLUse_Click(object sender, RoutedEventArgs e)
        {
            string btnNam1 = ((System.Windows.Controls.Button)sender).Name.ToString().Trim();
            switch (btnNam1)
            {
                case "btnAdd":
                    this.stkpCodeEntry.IsEnabled = true;
                    this.txtLUseCode1.IsEnabled = false;
                    this.txtLUseCode2.IsEnabled = true;
                    this.btnUpdate.Tag = "Add";
                    await this.AddEdit();
                    this.txtLUseCode2.Focus();
                    break;
                case "btnEdit":
                    this.stkpCodeEntry.IsEnabled = true;
                    this.txtLUseCode1.IsEnabled = false;
                    this.txtLUseCode2.IsEnabled = false;
                    this.btnUpdate.Tag = "Edit";
                    await this.AddEdit();
                    this.txtLuName.Focus();
                    break;
                case "btnUpdate":
                    await this.UpdateLandUseInf();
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
        private async Task<bool> UpdateLandUseInf()
        {
            string lucode1 = this.txtLUseCode1.Text.Trim() + this.txtLUseCode2.Text.Trim();
            if (lucode1.Length == 0)
                return await Task.FromResult(false);
            lucode1 = CustomFunctions.UnicodeNumBan2Eng(lucode1);
            if (lucode1.Substring(2, 3) == "000")
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অকার্য্যকর কোডটি সংরক্ষণ করা হয় নাই।\nকার্য্যকর কোড দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return await Task.FromResult(false);
            }
            if (this.txtLUseCode2.IsEnabled)
            {
                List<CustomReportClasses.RptLandUseList1> list1 = this.LandUseList1.FindAll(x => x.lucode == lucode1);
                if (list1.Count > 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("কোডটি ইতোমধ্যে সংরক্ষণ করা হয়েছে।\nপুনরায় সংরক্ষণ করার দরকার নাই, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return await Task.FromResult(false);
                }
            }
            //if (MessageBox.Show("Confirm update", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
            //   MessageBoxImage.Question, MessageBoxResult.Yes, MessageBoxOptions.DefaultDesktopOnly) != MessageBoxResult.Yes)
            if (Xceed.Wpf.Toolkit.MessageBox.Show("তথ্য সংরক্ষণ নিশ্চিত", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
                MessageBoxImage.Question, MessageBoxResult.Yes) != MessageBoxResult.Yes)
            {
                return await Task.FromResult(false);
            }

            string luname1 = this.txtLuName.Text.Trim();
            string lutype1 = this.txtLuType.Text.Trim();
            string AddEdit1 = this.btnUpdate.Tag.ToString().Trim();
            var pap1 = uimGen1.SetParamSysUpdateLandUseInf("0000", lucode1, luname1, lutype1, AddEdit1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                await Task.FromResult(false);
            }

            this.lblLUseCode.Content = this.txtLUseCode1.Text.Trim() + "-" + this.txtLUseCode2.Text.Trim();
            this.lblLUseCode.Tag = lucode1;

            btnUpdate.IsEnabled = false;
            btnAdd.IsEnabled = true;
            btnEdit.IsEnabled = true;
            await this.GetLandUseInfoList();

            if (lucode1.Substring(2, 3) == "000")
                lucode1 = lucode1.Substring(0, 2) + "001";

            await this.ScrollSelectListViewItem(lucode1);
            return await Task.FromResult(true);
        }
        private async Task<bool> AddEdit()
        {
            this.btnUpdate.IsEnabled = true;
            this.btnAdd.IsEnabled = false;
            this.btnEdit.IsEnabled = false;
            return await Task.FromResult(true);
        }
        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {

            if (this.LandUseList1.Count == 0)
                return;

            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);
            list3[0].RptParVal1 = "ভূমির শ্রেণিবিন্যাসের কোড বহি";
            LocalReport rpt1 = await GeneralReportSetup.GetLocalReport("General.RptLUseCodeBook1", this.LandUseList1, null, list3); // ( R_01_RptSetup.RptSetupItemList1(ds1, ds2);
            string WindowTitle1 = list3[0].RptParVal1;
            string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
            string RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));
            await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode);
        }

        private async void BtnFindLUseCode_Click(object sender, RoutedEventArgs e)
        {
            if (this.AutoCompleteLUseCode.SelectedValue == null)
                return;

            string lucode1 = this.AutoCompleteLUseCode.SelectedValue.ToString().Trim();
            this.AutoCompleteLUseCode.SelectedValue = null;

            if (lucode1.Length == 0)
                return;

            await this.ScrollSelectListViewItem(lucode1);
        }

        private void TxtLUseCode2_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (!e.Key.Equals(Key.Enter)) return;

            UIElement element = sender as UIElement;
            if (element != null) element.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
        }

        private async void TreeLUse_GotFocus(object sender, RoutedEventArgs e)
        {
            System.Windows.Controls.TreeView tv1a = (System.Windows.Controls.TreeView)sender;
            if (tv1a.SelectedItem == null)
                return;
            string tagCode = ((TreeViewItem)tv1a.SelectedItem).Tag.ToString().Trim();
            if (this.chkAdEd.IsChecked == true)
                await this.showTextBoxData(tagCode);

            if (tagCode.Substring(2, 3) == "000")
                tagCode = tagCode.Substring(0, 2) + "001";
            await this.ScrollSelectListViewItem(tagCode);
        }

        private async Task<bool> ScrollSelectListViewItem(string lucode1)
        {
            int z = 0;

            foreach (CustomReportClasses.RptLandUseList1 item3 in this.LandUseList1)
            {
                if (item3.lucode == lucode1)
                    break;
                z++;
            }

            this.dgvLUse.ScrollIntoView(this.dgvLUse.Items[z]);
            this.dgvLUse.SelectedIndex = z;
            return await Task.FromResult(true);
        }
        private void DgvLUse_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.dgvLUse.SelectedItem == null)
                return;

            if (this.chkAdEd.Visibility == Visibility.Visible)
            {
                this.chkAdEd.IsChecked = true;
                this.ChkAdEd_Click(null, null);
            }
        }

        private void DgvLUse_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key != Key.Return)
                return;

            this.DgvLUse_MouseDoubleClick(null, null);
        }
        private void CodeValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]");
            e.Handled = regex.IsMatch(e.Text);
        }
        private void DgvLUse_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvLUse.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvLUse.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }

        private async void ChkAdEd_Click(object sender, RoutedEventArgs e)
        {
            if (this.chkAdEd.IsChecked == true)
            {
                if (this.dgvLUse.SelectedIndex >= 0)
                {
                    CustomReportClasses.RptLandUseList1 item1 = (CustomReportClasses.RptLandUseList1)this.dgvLUse.SelectedItem;
                    await this.showTextBoxData(item1.lucode);
                }

            }
            this.gridCodeEntry.Visibility = (this.chkAdEd.IsChecked == true ? Visibility.Visible : Visibility.Collapsed);
        }

        private async void btnExpandCollapse_Click(object sender, RoutedEventArgs e)
        {
            bool ExpandCollapse = (((System.Windows.Controls.Button)sender).Name == "btnExpandAll" ? true : false);
            foreach (TreeViewItem treevi1 in this.treeLUse.Items)
                await this.TreeViewItemsExpandCollapse(treevi1, ExpandCollapse);
        }
        private async Task<bool> TreeViewItemsExpandCollapse(TreeViewItem treevX, bool ExpandCollapse = false)
        {
            //Note: Recursion: Self-Calling Methods
            treevX.IsExpanded = ExpandCollapse;
            foreach (TreeViewItem treevY in treevX.Items)
            {
                treevY.IsExpanded = ExpandCollapse;
                if (treevY.Items.Count > 0)
                    await TreeViewItemsExpandCollapse(treevY, ExpandCollapse);
            }
            return await Task.FromResult(true);
        }

        private async void AutoCompleteLUseCode_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
        {
            if (string.IsNullOrEmpty(args.Pattern))
                args.CancelBinding = true;
            else
                args.DataSource = await this.GetLandUseList(args.Pattern);
        }
        private async Task<ObservableCollection<CustomReportClasses.RptLandUseList1>> GetLandUseList(string Pattern)
        {
            Pattern = CustomFunctions.UnicodeNumEng2Ban(Pattern);
            string mcode1 = ((ComboBoxItem)this.cmbMainLandUse.SelectedItem).Tag.ToString();
            mcode1 = (mcode1 == "00000" ? "" : mcode1);
            List<CustomReportClasses.RptLandUseList1> list1 = this.LandUseList1;
            if (mcode1.Length > 0)
                list1 = list1.FindAll(x => x.mlucode == mcode1).ToList();
            var list2 = new ObservableCollection<CustomReportClasses.RptLandUseList1>(list1.Where((x, match) => (x.ludesc.Trim()).Contains(Pattern.Trim())).Take(100));

            return await Task.FromResult(list2);
        }
    }
}
