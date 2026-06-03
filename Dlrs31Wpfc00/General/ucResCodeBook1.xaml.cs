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
    /// Interaction logic for ucResCodeBook1.xaml
    /// </summary>
    public partial class ucResCodeBook1 : System.Windows.Controls.UserControl
    {
        private bool FrmInitialized = false;
        private List<List<CustomClasses.ResInfCodeBook>> LListResInfCodeBook { get; set; }
        private List<CustomClasses.ResInfCodeBook> ListResInfMainCodeBook { get; set; }
        private List<CustomClasses.ResInfCodeBook> ListResInfMain1CodeBook { get; set; }
        private List<CustomClasses.ResInfCodeBook> ListResInfMain2CodeBook { get; set; }

        private List<CustomViewClasses.GenDetailsListInfo> ListGenDetailsInfo { get; set; }

        private uimLisGeneral uimGen1 = new uimLisGeneral();

        private string ResManinGroup = "";
        public ucResCodeBook1()
        {
            InitializeComponent();
        }
        public ucResCodeBook1(string MainGroup = "")
        {
            InitializeComponent();

            if (DesignerProperties.GetIsInDesignMode(this))
                return;

            this.ResManinGroup = MainGroup;
            this.UnCheckedAllPopups();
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
                this.dgvRes.Visibility = Visibility.Hidden;

                await this.GetGroupResInfData();
                if (this.ListResInfMain1CodeBook.Count == 0)
                    return;

                this.ListResInfMain2CodeBook = this.ListResInfMainCodeBook.FindAll(x => x.rescode.Substring(0, 2) == "95"
                            && x.rescode.Substring(7, 5) == "00000" && x.rescode.Substring(4, 8) != "00000000").ToList();

                this.cmbMainGroup.ItemsSource = this.ListResInfMain2CodeBook;
                this.cmbMainGroup.SelectedIndex = 0;
                this.cmbMainGroup.ToolTip = this.cmbMainGroup.Text.ToString();
                this.cmbMainGroup_DropDownClosed(this.cmbMainGroup, null);
                string grup = "%";
                await this.GetResInfData(grup);
            }
        }
        private async Task<bool> ActivateAuthObjects()
        {
            if (CustomBaseInfo.SignedInUserAuthList.Find(x => x.uicode.Contains("frmResCodeBook1_chkAdEd")) == null)
                this.chkAdEd.Visibility = Visibility.Hidden;

            if (CustomBaseInfo.AllZoneInfList.Count == 1)
                this.chkAdEd.Visibility = Visibility.Hidden;

            this.gridCodeEntry.Visibility = Visibility.Collapsed;
            return await Task.FromResult(true);
        }
        private void UnCheckedAllPopups()
        {
            this.chkAdEd.IsChecked = false;
            this.chkExtraInfo.IsChecked = false;
        }
        private async Task<bool> GetGroupResInfData()
        {
            this.ListResInfMain1CodeBook = new List<CustomClasses.ResInfCodeBook>();
            var pap1 = uimGen1.SetParamSysResInfCodeBook("0000", this.ResManinGroup + "%", "1234");
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.ListResInfMainCodeBook = CustomFunctions.JsonStringToList<CustomClasses.ResInfCodeBook>(JsonDs1a, "Table");

            foreach (var item in this.ListResInfMainCodeBook)
            {
                item.restype = CustomFunctions.UnicodeNumEng2Ban(item.rescode.Substring(0, 4)) + " - " + item.resdesc.Trim();
                item.restdes = CustomFunctions.UnicodeNumEng2Ban(item.rescode.Substring(0, 9)) + " - " + item.resdesc.Trim();
            }

            this.ListResInfMain1CodeBook = this.ListResInfMainCodeBook.FindAll(x => x.rescode.Substring(4, 8) == "00000000").ToList();
            return await Task.FromResult(true);
        }
        private async Task<bool> GetResInfData(string mGrp1)
        {
            string strLevels = "12345";
            var pap1 = uimGen1.SetParamSysResInfCodeBook("0000", mGrp1, strLevels);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

            if (JsonDs1a == null)
                return await Task.FromResult(false);

            var ListResInfCodeBook0a =  CustomFunctions.JsonStringToList<CustomClasses.ResInfCodeBook>(JsonDs1a, "Table");

            this.LListResInfCodeBook = await this.GetGroupListSirInfCodeBook(ListResInfCodeBook0a);
            return await Task.FromResult(true);
        }

        private async Task<List<List<CustomClasses.ResInfCodeBook>>> GetGroupListSirInfCodeBook(List<CustomClasses.ResInfCodeBook> ListResInfCodeBook0a)
        {
            var ListSirInfCodeBook1a = ListResInfCodeBook0a.FindAll(x => x.rescode.Substring(2, 10) == "0000000000"); ;
            var ListSirInfCodeBook2a = ListResInfCodeBook0a.FindAll(x => x.rescode.Substring(4, 8) == "00000000" && x.rescode.Substring(2, 10) != "0000000000");
            var ListSirInfCodeBook3a = ListResInfCodeBook0a.FindAll(x => x.rescode.Substring(7, 5) == "00000" && x.rescode.Substring(4, 8) != "00000000");
            var ListSirInfCodeBook4a = ListResInfCodeBook0a.FindAll(x => x.rescode.Substring(9, 3) == "000" && x.rescode.Substring(7, 5) != "00000");
            var ListSirInfCodeBook5a = ListResInfCodeBook0a.FindAll(x => x.rescode.Substring(9, 3) != "000");
            // **/**/***/**/***
            // 01/23 /456/78/9AB

            var LListResInfCodeBook1a = new List<List<CustomClasses.ResInfCodeBook>>();
            LListResInfCodeBook1a.Add(ListResInfCodeBook0a);
            LListResInfCodeBook1a.Add(ListSirInfCodeBook1a);
            LListResInfCodeBook1a.Add(ListSirInfCodeBook2a);
            LListResInfCodeBook1a.Add(ListSirInfCodeBook3a);
            LListResInfCodeBook1a.Add(ListSirInfCodeBook4a);
            LListResInfCodeBook1a.Add(ListSirInfCodeBook5a);

            return await Task.FromResult(LListResInfCodeBook1a);
        }

        private void CodeValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]");
            e.Handled = regex.IsMatch(e.Text);
        }



        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            string mGrp1 = this.cmbMainGroup.SelectedValue.ToString().Substring(0, 9);
            mGrp1 = (mGrp1.Substring(7, 2) == "00" ? mGrp1.Substring(0, 7) : mGrp1);
            mGrp1 = (mGrp1.Length == 7 && mGrp1.Substring(4, 3) == "000" ? mGrp1.Substring(0, 4) : mGrp1);
            mGrp1 = (mGrp1.Length == 4 && mGrp1.Substring(2, 2) == "00" ? mGrp1.Substring(0, 2) : mGrp1);

            string strLevels = "১২৩৪৫";

            await this.GetResInfData(mGrp1);
            if (this.LListResInfCodeBook == null)
                return;

            var list1 = this.LListResInfCodeBook[0].ToList();


            var list3 = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);
            list3[0].RptParVal1 = "সহায়ক কোড বিন্যাসের তালিকা (স্তর - " + strLevels + ")";
            LocalReport rpt1 = await GeneralReportSetup.GetLocalReport("General.RptResCodeBook1", list1, null, list3); // ( R_01_RptSetup.RptSetupItemList1(ds1, ds2);
            string WindowTitle1 = list3[0].RptParVal1;
            string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
            string RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));
            await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode);
        }
        private void cmbMainGroup_DropDownClosed(object sender, EventArgs e)
        {

        }
        private async void TreeRes_GotFocus(object sender, RoutedEventArgs e)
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
        private async Task<bool> ShowExtraData(string Code1)
        {
            var row1 = this.LListResInfCodeBook[0].FindAll(x => x.rescode == Code1).ToArray();
            return await Task.FromResult(true);
        }
        private async Task<bool> ScrollSelectListViewItem(string rescode1)
        {
            var item22 = this.dgvRes.Items.OfType<CustomViewClasses.ResListViewItem>().ToList().FindAll(x => x.rescode == rescode1);
            if (item22.Count > 0)
            {
                this.dgvRes.ScrollIntoView(item22[0]);
                this.dgvRes.SelectedItem = item22[0];
            }
            return await Task.FromResult(true);
        }
        private void DgvRes_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.dgvRes.SelectedItem == null)
                return;

            this.chkAdEd.IsChecked = true;
            this.ChkAdEd_Click(null, null);
        }

        private void DgvRes_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key != Key.Return)
                return;

            this.DgvRes_MouseDoubleClick(null, null);
        }

        private void DgvRes_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvRes.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvRes.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }

        private async void btnRes_Click(object sender, RoutedEventArgs e)
        {
            string btnNam1 = ((System.Windows.Controls.Button)sender).Name.ToString().Trim();
            switch (btnNam1)
            {
                case "btnAdd":
                    this.spnlCodeEntry.IsEnabled = true;
                    this.txtResCode1.IsEnabled = false;
                    this.txtResCode2.IsEnabled = false;// (true && this.chkLevel2.IsChecked == true);
                    this.txtResCode3.IsEnabled = true;
                    this.txtResCode4.IsEnabled = true;
                    this.txtResCode5.IsEnabled = true;
                    this.btnUpdate.Tag = "Add";
                    await this.AddEdit();
                    this.txtResCode5.Focus();
                    break;
                case "btnEdit":
                    this.spnlCodeEntry.IsEnabled = true;
                    this.txtResCode1.IsEnabled = false;
                    this.txtResCode2.IsEnabled = false;
                    this.txtResCode3.IsEnabled = false;
                    this.txtResCode4.IsEnabled = false;
                    this.txtResCode5.IsEnabled = false;
                    this.btnUpdate.Tag = "Edit";
                    await this.AddEdit();
                    this.txtresdesc.Focus();
                    break;
                case "btnUpdate":
                    await this.UpdateResInf();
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
        private async Task<bool> AddEdit()
        {
            this.btnUpdate.IsEnabled = true;
            this.btnAdd.IsEnabled = false;
            this.btnEdit.IsEnabled = false;
            return await Task.FromResult(true);
        }

        private async Task<bool> UpdateResInf()
        {
            string Rescode1 = this.txtResCode1.Text.Trim() + this.txtResCode2.Text.Trim() + this.txtResCode3.Text.Trim() + this.txtResCode4.Text.Trim() + this.txtResCode5.Text.Trim();
            if (Rescode1.Length == 0)
                return await Task.FromResult(false);

            Rescode1 = CustomFunctions.UnicodeNumBan2Eng(Rescode1);
            if ((Rescode1.Substring(2, 2) == "00" && Rescode1.Substring(4, 8) != "00000000")
               || (Rescode1.Substring(4, 3) == "000" && Rescode1.Substring(7, 5) != "00000") || (Rescode1.Substring(7, 2) == "00" && Rescode1.Substring(9, 3) != "000"))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অকার্য্যকর কোডটি সংরক্ষণ করা হয় নাই।\nকার্য্যকর কোড দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return await Task.FromResult(false);
            }
            if (this.txtResCode5.IsEnabled)
            {
                var list1 = this.LListResInfCodeBook[0].FindAll(x => x.rescode == Rescode1);
                if (list1.Count > 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("কোডটি ইতোমধ্যে সংরক্ষণ করা হয়েছে।\nপুনরায় সংরক্ষণ করার দরকার নাই, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return await Task.FromResult(false);
                }
            }
            if (Xceed.Wpf.Toolkit.MessageBox.Show("তথ্য সংরক্ষণ নিশ্চিত", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
               MessageBoxImage.Question, MessageBoxResult.Yes) != MessageBoxResult.Yes)
            {
                return await Task.FromResult(false);
            }


            string Resdesc1 = this.txtresdesc.Text.Trim();
            string Sirtype1 = "";// this.txtrestype.Text.Trim();
            string Sirtdesc1 = this.txtrestdes.Text.Trim();
            string sirUnit1 = "";// this.txtresunit.Text.Trim();
            string sirphone1 = this.txtresphone.Text.Trim();
            string siremail1 = this.txtresemail.Text.Trim();

            string AddEdit1 = this.btnUpdate.Tag.ToString().Trim();

            var pap1 = this.uimGen1.SetParamSysUpdateResInf("0000", Rescode1, Resdesc1, Sirtype1, Sirtdesc1, sirUnit1, sirphone1, siremail1, AddEdit1);

            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return await Task.FromResult(false);
            }            

            this.lblResCode.Content = this.txtResCode1.Text.Trim() + "-" + this.txtResCode2.Text.Trim() + "-" + this.txtResCode3.Text.Trim() + "-"
                                     + this.txtResCode4.Text.Trim() + "-" + this.txtResCode5.Text.Trim();
            this.lblResCode.Tag = Rescode1;

            btnUpdate.IsEnabled = false;
            btnAdd.IsEnabled = true;
            btnEdit.IsEnabled = true;

            string mGrp1 = this.cmbMainGroup.SelectedValue.ToString().Substring(0, 9);
            mGrp1 = (mGrp1.Substring(7, 2) == "00" ? mGrp1.Substring(0, 7) : mGrp1);
            mGrp1 = (mGrp1.Length == 7 && mGrp1.Substring(4, 3) == "000" ? mGrp1.Substring(0, 4) : mGrp1);
            mGrp1 = (mGrp1.Length == 4 && mGrp1.Substring(2, 2) == "00" ? mGrp1.Substring(0, 2) : mGrp1);

            await this.AddEditTreeNode(AddEdit1, Rescode1, Resdesc1);
            await this.GetResInfData(mGrp1);

            await this.PrepareListView();

            await this.ScrollSelectListViewItem(Rescode1);
            return await Task.FromResult(true);

        }

        private async Task<bool> AddEditTreeNode(string AddEdit1, string Rescode1, string Resdesc1)
        {
            TreeViewItem tvi1 = new TreeViewItem()
            {
                Tag = Rescode1,
                ContextMenu = await this.GetContextMenu(),
                Header = CustomFunctions.UnicodeNumEng2Ban((Rescode1.Substring(2, 10) == "0000000000" ? Rescode1.Substring(0, 2) : (Rescode1.Substring(4, 8) == "00000000" ? Rescode1.Substring(2, 2) :
                    (Rescode1.Substring(7, 5) == "00000" ? Rescode1.Substring(4, 3) : (Rescode1.Substring(9, 3) == "000" ? Rescode1.Substring(7, 2) :
                    Rescode1.Substring(9, 3)))))) + " - " + Resdesc1
            };
            string psircode1 = (Rescode1.Substring(4, 8) == "00000000" ? Rescode1.Substring(0, 2) + "0000000000" : (Rescode1.Substring(7, 5) == "00000" ? Rescode1.Substring(0, 4) + "00000000" :
                (Rescode1.Substring(9, 3) == "000" ? Rescode1.Substring(0, 7) + "00000" : Rescode1.Substring(0, 9) + "000")));

            System.Windows.Controls.TreeView tv1a = null;


            tv1a = (System.Windows.Controls.TreeView)treeRes;

            if (tv1a == null)
                return await Task.FromResult(false);

            #region Editing Description
            if (AddEdit1.Contains("Edit"))
            {
                foreach (TreeViewItem item1a in tv1a.Items)
                {
                    if (item1a.Tag.ToString() == Rescode1)
                    {
                        item1a.Header = tvi1.Header;
                        break;
                    }
                    else if (item1a.Items.Count > 0)
                    {
                        foreach (TreeViewItem item1b in item1a.Items)
                        {
                            if (item1b.Tag.ToString() == Rescode1)
                            {
                                item1b.Header = tvi1.Header;
                                break;
                            }
                            else if (item1b.Items.Count > 0)
                            {
                                foreach (TreeViewItem item1c in item1b.Items)
                                {
                                    if (item1c.Tag.ToString() == Rescode1)
                                    {
                                        item1c.Header = tvi1.Header;
                                        break;
                                    }
                                    else if (item1c.Items.Count > 0)
                                    {
                                        foreach (TreeViewItem item1d in item1c.Items)
                                        {
                                            if (item1d.Tag.ToString() == Rescode1)
                                            {
                                                item1d.Header = tvi1.Header;
                                                break;
                                            }
                                            else if (item1d.Items.Count > 0)
                                            {
                                                foreach (TreeViewItem item1f in item1d.Items)
                                                {
                                                    if (item1f.Tag.ToString() == Rescode1)
                                                    {
                                                        item1f.Header = tvi1.Header;
                                                        break;
                                                    }
                                                }

                                            }
                                        }

                                    }
                                }
                            }
                        }
                    }
                }
                tvi1.IsSelected = true;
                return await Task.FromResult(true);
            }

            #endregion

            #region Adding New Code and Description
            foreach (TreeViewItem item1a in tv1a.Items)
            {
                if (item1a.Tag.ToString() == psircode1)
                {
                    item1a.Items.Add(tvi1);
                    break;
                }
                else if (item1a.Items.Count > 0)
                {
                    foreach (TreeViewItem item1b in item1a.Items)
                    {
                        if (item1b.Tag.ToString() == psircode1)
                        {
                            item1b.Items.Add(tvi1);
                            item1b.IsExpanded = true;
                            break;
                        }
                        else if (item1b.Items.Count > 0)
                        {
                            foreach (TreeViewItem item1c in item1b.Items)
                            {
                                if (item1c.Tag.ToString() == psircode1)
                                {
                                    item1c.Items.Add(tvi1);
                                    item1c.IsExpanded = true;
                                    break;
                                }
                                else if (item1c.Items.Count > 0)
                                {
                                    foreach (TreeViewItem item1d in item1c.Items)
                                    {
                                        if (item1d.Tag.ToString() == psircode1)
                                        {
                                            item1d.Items.Add(tvi1);
                                            item1d.IsExpanded = true;
                                            break;
                                        }

                                    }
                                }

                            }
                        }
                    }

                }
            }
            #endregion

            tvi1.IsSelected = true;
            return await Task.FromResult(true);
        }

        private async Task<ContextMenu> GetContextMenu()
        {
            ContextMenu cm1 = new ContextMenu();
            MenuItem mi1 = new MenuItem
            {
                Header = "সংযোজন",
                Tag = "Add"
            };
            mi1.Click += this.ContextMenu_OnClick;
            MenuItem mi2 = new MenuItem
            {
                Header = "পরিবর্তন",
                Tag = "Edit"
            };
            mi2.Click += this.ContextMenu_OnClick;
            MenuItem mi3 = new MenuItem
            {
                Header = "দৃশ্যমান",
                Tag = "View"
            };
            mi3.Click += this.ContextMenu_OnClick;
            MenuItem mi4 = new MenuItem
            {
                Header = "বিস্তরিত তথ্য",
                Tag = "Add/Edit Extra Info"
            };
            mi4.Click += this.ContextMenu_OnClick;

            cm1.Items.Add(mi1);
            cm1.Items.Add(mi2);
            cm1.Items.Add(mi3);
            cm1.Items.Add(mi4);
            return await Task.FromResult(cm1);
        }


        private void lbldgExtraInfoRptSlno_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }


        private void txtRes_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {

        }

        private void chkExtraInfo_Click(object sender, RoutedEventArgs e)
        {

        }

        private async void ChkAdEd_Click(object sender, RoutedEventArgs e)
        {
            //this.stkpcanvasCode.Height = 300;
            this.stkpExtraCode.Visibility = Visibility.Collapsed;
            this.chkExtraInfo.IsChecked = false;
            if (this.chkAdEd.IsChecked == true)
            {
                if (this.dgvRes.SelectedIndex >= 0)
                {
                    CustomViewClasses.ResListViewItem item1 = (CustomViewClasses.ResListViewItem)this.dgvRes.SelectedItem;
                    //if (item1.rescode.Substring(4, 8) == "00000000")
                    //{
                    //    this.chkAdEd.IsChecked = false;
                    //    return;
                    //}
                    await this.showTextBoxData(item1.rescode);
                }
                this.chkExtraInfo.IsChecked = false;
                this.chkExtraInfo_Click(null, null);
                //this.gridCodeEntry.Visibility = Visibility.Visible;
            }
            this.gridCodeEntry.Visibility = (this.chkAdEd.IsChecked == true ? Visibility.Visible : Visibility.Collapsed);


            //if (this.dgvRes.SelectedItem == null)
            //    return;

            //var item1 = (CustomViewClasses.ResListViewItem)this.dgvRes.SelectedItem;
            //this.chkAdEd.IsChecked = true;
            //this.showTextBoxData(item1.rescode);
            //this.btnCancel.Focus();
        }
        private async void btnShowList_Click(object sender, RoutedEventArgs e)
        {
            this.stklstv.IsEnabled = false;
            // Important Note Level Wise Codebook to be prepare as Levels are defined under spnlLevel
            // Note that, it is not considerd for Code Book Tree and List View Preparation --- Hafiz 30-Dev-2015

            if (this.cmbMainGroup.SelectedValue == null)
                return;

            this.UnCheckedAllPopups();
            this.treeRes.Items.Clear();

            if (btnShowList.Content.ToString() == "পরবর্তী তালিকা")
            {
                //this.spnlLevel.IsEnabled = true;
                this.dgvRes.Visibility = Visibility.Hidden;
                this.cmbMainGroup.IsEnabled = true;

                this.btnShowList.Content = "তালিকা দেখাও";
                return;
            }
            //this.spnlLevel.IsEnabled = false;
            this.dgvRes.Visibility = Visibility.Visible;
            this.cmbMainGroup.IsEnabled = false;

            string mGrp1 = this.cmbMainGroup.SelectedValue.ToString().Substring(0, 9);
            mGrp1 = (mGrp1.Substring(7, 2) == "00" ? mGrp1.Substring(0, 7) : mGrp1);
            mGrp1 = (mGrp1.Length == 7 && mGrp1.Substring(4, 3) == "000" ? mGrp1.Substring(0, 4) : mGrp1);
            mGrp1 = (mGrp1.Length == 4 && mGrp1.Substring(2, 2) == "00" ? mGrp1.Substring(0, 2) : mGrp1);

            await this.GetResInfData(mGrp1);
            await this.BindTree(mGrp1, this.treeRes, this.LListResInfCodeBook, await this.GetContextMenu());
            await this.PrepareListView();

            this.btnShowList.Content = "পরবর্তী তালিকা";
            this.stklstv.IsEnabled = true;
            ////this.btnExpandCollapse_Click(new Button() { Name = "btnExpandAll" }, null);
        }
        private async void ContextMenu_OnClick(object sender, RoutedEventArgs e)
        {
            string ItemTxt1 = ((MenuItem)sender).Tag.ToString();// .Header.ToString();

            string rescode1a = "XXXXXXXXXXXX";
            if (this.dgvRes.SelectedItem != null)
            {
                CustomViewClasses.ResListViewItem itm1 = (CustomViewClasses.ResListViewItem)this.dgvRes.SelectedItem;
                rescode1a = itm1.rescode;
            }

            if (rescode1a == "XXXXXXXXXXXX")
                return;

            await this.showTextBoxData(rescode1a);

            this.chkAdEd.IsChecked = true;
            this.ChkAdEd_Click(null, null);

            switch (ItemTxt1)
            {
                case "Add":
                    this.btnRes_Click(new System.Windows.Controls.Button() { Name = "btnAdd" }, null);
                    break;
                case "Edit":
                    this.btnRes_Click(new System.Windows.Controls.Button() { Name = "btnEdit" }, null);
                    break;
                case "View":
                    this.btnAdd.IsEnabled = false;
                    this.btnEdit.IsEnabled = false;
                    this.btnUpdate.IsEnabled = false;
                    break;
                case "Add/Edit Extra Info":
                    this.TreeRes_GotFocus(this.treeRes, null);
                    break;
            }
        }
        private async Task<bool> showTextBoxData(string Code1)
        {
            this.txtblMnGr.Text = "";
            string cod1 = Code1.Substring(0, 2) + "0000000000";
            string cod2 = Code1.Substring(0, 4) + "00000000";
            string cod3 = Code1.Substring(0, 7) + "00000";
            string cod4 = Code1.Substring(0, 9) + "000";

            var maincod1 = this.ListResInfMainCodeBook.FindAll(x => x.rescode == cod1);
            var subcod1 = this.ListResInfMainCodeBook.FindAll(x => x.rescode == cod2);
            var subcod2 = this.ListResInfMainCodeBook.FindAll(x => x.rescode == cod3);
            var subcod3 = this.ListResInfMainCodeBook.FindAll(x => x.rescode == cod4);
            //var subcod4 = this.LListResInfCodeBook[4].FindAll(x => x.rescode == cod4);

            string MainDesc1 = (maincod1.Count > 0 && maincod1[0].rescode != Code1 ? "১ম স্তর : " + maincod1[0].rescode1.Trim() + " " + maincod1[0].resdesc.Trim() : "");
            MainDesc1 += (maincod1.Count > 0 && subcod1.Count > 0 && subcod1[0].rescode != Code1 ? "\n২য় স্তর : " + subcod1[0].rescode1.Trim() + " " + subcod1[0].resdesc.Trim() : "");
            MainDesc1 += (maincod1.Count > 0 && subcod1.Count > 0 && subcod2.Count > 0 && subcod2[0].rescode != Code1 ? "\n৩য় স্তর : " + subcod2[0].rescode1.Trim() + " " + subcod2[0].resdesc.Trim() : "");
            MainDesc1 += (maincod1.Count > 0 && subcod1.Count > 0 && subcod2.Count > 0 && subcod3.Count > 0 && subcod3[0].rescode != Code1 ? "\n৪র্থ স্তর : " + subcod3[0].rescode1.Trim()
                + " " + subcod3[0].resdesc.Trim() : "");

            this.txtblMnGr.Text = CustomFunctions.UnicodeNumEng2Ban(MainDesc1);

            CustomClasses.ResInfCodeBook[] row1 = this.LListResInfCodeBook[0].FindAll(x => x.rescode == Code1).ToArray();

            string resCod1 = row1[0].rescode.Trim();
            this.txtResCode1.Text = CustomFunctions.UnicodeNumEng2Ban(resCod1.Substring(0, 2));
            this.txtResCode2.Text = CustomFunctions.UnicodeNumEng2Ban(resCod1.Substring(2, 2));
            this.txtResCode3.Text = CustomFunctions.UnicodeNumEng2Ban(resCod1.Substring(4, 3));
            this.txtResCode4.Text = CustomFunctions.UnicodeNumEng2Ban(resCod1.Substring(7, 2));
            this.txtResCode5.Text = CustomFunctions.UnicodeNumEng2Ban(resCod1.Substring(9, 3));
            this.lblResCode.Content = CustomFunctions.UnicodeNumEng2Ban(row1[0].rescode1.ToString());
            this.lblResCode.Tag = resCod1;

            this.txtresdesc.Text = row1[0].resdesc.Trim();
            this.txtresphone.Text = row1[0].resphone.Trim();
            this.txtresemail.Text = row1[0].resemail.Trim();
            this.txtrestdes.Text = row1[0].restdes.Trim();
            this.spnlCodeEntry.IsEnabled = false;

            string resCod2 = resCod1.Substring(0, 2);

            ////// Details view shows based on following options
            ////if (resCod1.Substring(9, 3) == "000" || !(resCod2 == "25" || resCod2 == "51" || resCod2 == "55" || resCod2 == "98" || resCod2 == "99"))
            ////    this.chkExtraInfo.Visibility = Visibility.Hidden;
            ////else
            ////    this.chkExtraInfo.Visibility = Visibility.Visible;

            ////this.chkExtraInfo.IsChecked = false;
            ////this.stkpExtraCode.Visibility = Visibility.Collapsed;
            ////this.chkExtraInfo_Click(null, null);
            return await Task.FromResult(true);
        }
        private async Task<bool> BindTree(string mGrp1, System.Windows.Controls.TreeView tv1, List<List<CustomClasses.ResInfCodeBook>> LListResInfCodeBook, ContextMenu mnu1)
        {
            if (mGrp1.Length > 7)
            {
                await this.BindTree4th(tv1, LListResInfCodeBook, mnu1);
                return await Task.FromResult(true);
            }
            else if (mGrp1.Length > 4)
            {
                await this.BindTree3rd(tv1, LListResInfCodeBook, mnu1);
                return await Task.FromResult(true);
            }
            else if (mGrp1.Length > 2)
            {
                await this.BindTree2nd(tv1, LListResInfCodeBook, mnu1);
                return await Task.FromResult(true);
            }

            //00 - 00 - 000 - 00 - 000
            //0-2, 2-2, 4-3, 7-2, 9-3 
            //0-2,  0-4, 0-7, 0-9, 
            string cod1, cod2, cod3, cod4;
            foreach (var ac1 in LListResInfCodeBook[1])
            {
                cod1 = ac1.rescode.Substring(0, 2);
                TreeViewItem tvi1 = new TreeViewItem()
                {
                    Header = CustomFunctions.UnicodeNumEng2Ban(ac1.rescode.Substring(0, 2)) + " - " + ac1.resdesc.Trim(),
                    Tag = ac1.rescode,
                    ToolTip = ac1.resdesc1,
                    ContextMenu = mnu1
                };
                var acList2 = LListResInfCodeBook[2].FindAll(x => x.rescode.Substring(0, 2) == cod1);
                foreach (var ac2 in acList2)
                {
                    cod2 = ac2.rescode.Substring(0, 4);
                    TreeViewItem tvi2 = new TreeViewItem()
                    {
                        Header = CustomFunctions.UnicodeNumEng2Ban(ac2.rescode.Substring(2, 2)) + " - " + ac2.resdesc.Trim(),
                        Tag = ac2.rescode,
                        ToolTip = ac2.resdesc1,
                        ContextMenu = mnu1
                    };
                    var acList3 = LListResInfCodeBook[3].FindAll(x => x.rescode.Substring(0, 4) == cod2);
                    foreach (var ac3 in acList3)
                    {
                        cod3 = ac3.rescode.Substring(0, 7);
                        TreeViewItem tvi3 = new TreeViewItem()
                        {
                            Header = CustomFunctions.UnicodeNumEng2Ban(ac3.rescode.Substring(4, 3)) + " - " + ac3.resdesc.Trim(),
                            Tag = ac3.rescode,
                            ToolTip = ac3.resdesc1,
                            ContextMenu = mnu1
                        };
                        var acList4 = LListResInfCodeBook[4].FindAll(x => x.rescode.Substring(0, 7) == cod3);
                        foreach (var ac4 in acList4)
                        {
                            cod4 = ac4.rescode.Substring(0, 9);
                            TreeViewItem tvi4 = new TreeViewItem()
                            {
                                Header = CustomFunctions.UnicodeNumEng2Ban(ac4.rescode.Substring(7, 2)) + " - " + ac4.resdesc.Trim(),
                                Tag = ac4.rescode,
                                ToolTip = ac4.resdesc1,
                                ContextMenu = mnu1
                            };
                            var acList5 = LListResInfCodeBook[5].FindAll(x => x.rescode.Substring(0, 9) == cod4);
                            foreach (var ac5 in acList5)
                            {
                                TreeViewItem tvi5 = new TreeViewItem()
                                {
                                    Header = CustomFunctions.UnicodeNumEng2Ban(ac5.rescode.Substring(9, 3)) + " - " + ac5.resdesc.Trim(),
                                    Tag = ac5.rescode,
                                    ToolTip = ac5.resdesc1,
                                    ContextMenu = mnu1
                                };
                                tvi4.Items.Add(tvi5);
                            }
                            tvi3.Items.Add(tvi4);
                        }
                        tvi2.Items.Add(tvi3);
                    }
                    tvi1.Items.Add(tvi2);
                }
                tv1.Items.Add(tvi1);
                tvi1.IsExpanded = true;
            }
            return await Task.FromResult(true);
        }
        private async Task<bool> BindTree2nd(System.Windows.Controls.TreeView tv1, List<List<CustomClasses.ResInfCodeBook>> LListResInfCodeBook, ContextMenu mnu1)
        {
            string cod2, cod3, cod4;
            foreach (var ac2 in LListResInfCodeBook[2])
            {
                cod2 = ac2.rescode.Substring(0, 4);
                TreeViewItem tvi2 = new TreeViewItem() { Header = ac2.rescode.Substring(2, 2) + " - " + ac2.resdesc.Trim(), Tag = ac2.rescode, ToolTip = ac2.resdesc1, ContextMenu = mnu1 };
                var acList3 = LListResInfCodeBook[3].FindAll(x => x.rescode.Substring(0, 4) == cod2);
                foreach (var ac3 in acList3)
                {
                    cod3 = ac3.rescode.Substring(0, 7);
                    TreeViewItem tvi3 = new TreeViewItem() { Header = ac3.rescode.Substring(4, 3) + " - " + ac3.resdesc.Trim(), Tag = ac3.rescode, ToolTip = ac3.resdesc1, ContextMenu = mnu1 };
                    var acList4 = LListResInfCodeBook[4].FindAll(x => x.rescode.Substring(0, 7) == cod3);
                    foreach (var ac4 in acList4)
                    {
                        cod4 = ac4.rescode.Substring(0, 9);
                        TreeViewItem tvi4 = new TreeViewItem() { Header = ac4.rescode.Substring(7, 2) + " - " + ac4.resdesc.Trim(), Tag = ac4.rescode, ToolTip = ac4.resdesc1, ContextMenu = mnu1 };
                        var acList5 = LListResInfCodeBook[5].FindAll(x => x.rescode.Substring(0, 9) == cod4);
                        foreach (var ac5 in acList5)
                        {
                            TreeViewItem tvi5 = new TreeViewItem() { Header = ac5.rescode.Substring(9, 3) + " - " + ac5.resdesc.Trim(), Tag = ac5.rescode, ToolTip = ac5.resdesc1, ContextMenu = mnu1 };
                            tvi4.Items.Add(tvi5);
                        }
                        tvi3.Items.Add(tvi4);
                    }
                    tvi2.Items.Add(tvi3);
                }
                tv1.Items.Add(tvi2);
                tvi2.IsExpanded = true;
            }
            return await Task.FromResult(true);
        }
        private async Task<bool> BindTree3rd(System.Windows.Controls.TreeView tv1, List<List<CustomClasses.ResInfCodeBook>> LListResInfCodeBook, ContextMenu mnu1)
        {
            string cod3, cod4;
            foreach (var ac3 in LListResInfCodeBook[3])
            {
                cod3 = ac3.rescode.Substring(0, 7);
                TreeViewItem tvi3 = new TreeViewItem() { Header = ac3.rescode.Substring(4, 3) + " - " + ac3.resdesc.Trim(), Tag = ac3.rescode, ToolTip = ac3.resdesc1, ContextMenu = mnu1 };
                var acList4 = LListResInfCodeBook[4].FindAll(x => x.rescode.Substring(0, 7) == cod3);
                foreach (var ac4 in acList4)
                {
                    cod4 = ac4.rescode.Substring(0, 9);
                    TreeViewItem tvi4 = new TreeViewItem() { Header = ac4.rescode.Substring(7, 2) + " - " + ac4.resdesc.Trim(), Tag = ac4.rescode, ToolTip = ac4.resdesc1, ContextMenu = mnu1, IsExpanded = false };
                    var acList5 = LListResInfCodeBook[5].FindAll(x => x.rescode.Substring(0, 9) == cod4);
                    foreach (var ac5 in acList5)
                    {
                        TreeViewItem tvi5 = new TreeViewItem() { Header = ac5.rescode.Substring(9, 3) + " - " + ac5.resdesc.Trim(), Tag = ac5.rescode, ToolTip = ac5.resdesc1, ContextMenu = mnu1 };
                        tvi4.Items.Add(tvi5);
                    }
                    tvi3.Items.Add(tvi4);
                }
                tv1.Items.Add(tvi3);
                tvi3.IsExpanded = true;
            }
            return await Task.FromResult(true);
        }
        private async Task<bool> BindTree4th(System.Windows.Controls.TreeView tv1, List<List<CustomClasses.ResInfCodeBook>> LListResInfCodeBook, ContextMenu mnu1)
        {
            string cod4;
            foreach (var ac4 in LListResInfCodeBook[4])
            {
                cod4 = ac4.rescode.Substring(0, 9);
                TreeViewItem tvi4 = new TreeViewItem() { Header = ac4.rescode.Substring(7, 2) + " - " + ac4.resdesc.Trim(), Tag = ac4.rescode, ToolTip = ac4.resdesc1, ContextMenu = mnu1 };
                var acList5 = LListResInfCodeBook[5].FindAll(x => x.rescode.Substring(0, 9) == cod4);
                foreach (var ac5 in acList5)
                {
                    TreeViewItem tvi5 = new TreeViewItem() { Header = ac5.rescode.Substring(9, 3) + " - " + ac5.resdesc.Trim(), Tag = ac5.rescode, ToolTip = ac5.resdesc1, ContextMenu = mnu1 };
                    tvi4.Items.Add(tvi5);
                }
                tv1.Items.Add(tvi4);
                tvi4.IsExpanded = true;
            }
            return await Task.FromResult(true);
        }

        private async Task<bool> PrepareListView()
        {
            var lst111a = this.LListResInfCodeBook[0].AsEnumerable().Select((x, index) => new
            {
                slnum = (index + 1).ToString() + ".",
                x.rescode,
                x.rescode1,
                x.restype,
                x.resdesc,
                x.restdes,
                x.resunit,
                x.resphone,
                x.resemail
            }).ToList();
            List<CustomViewClasses.ResListViewItem> list1 = new List<CustomViewClasses.ResListViewItem>();

            foreach (var itema in lst111a)
            {
                list1.Add(new CustomViewClasses.ResListViewItem()
                {
                    slnum = CustomFunctions.UnicodeNumEng2Ban(itema.slnum),
                    rescode = itema.rescode,
                    rescode1 = CustomFunctions.UnicodeNumEng2Ban(itema.rescode1),
                    restype = itema.restype,
                    resdesc = itema.resdesc,
                    restdes = itema.restdes,
                    resunit = itema.resunit,
                    resphone = itema.resphone,
                    resemail = itema.resemail,
                    fbold = (itema.rescode.Substring(9, 3) == "000" ? "Bold" : "Normal"),
                    fcolor = (itema.rescode.Substring(2, 10) == "0000000000" ? "Maroon" : (itema.rescode.Substring(4, 8) == "00000000" ? "Blue" :
                         (itema.rescode.Substring(7, 5) == "00000" ? "DarkGreen" : "Black")))
                });
            }

            //this.lvSir.ItemsSource = list1;
            this.dgvRes.ItemsSource = list1;
            this.dgvRes.ContextMenu = await this.GetContextMenu();
            return await Task.FromResult(true);
        }

        private async void btnExpandCollapse_Click(object sender, RoutedEventArgs e)
        {
            bool ExpandCollapse = (((System.Windows.Controls.Button)sender).Name == "btnExpandAll" ? true : false);
            foreach (TreeViewItem treevi1 in this.treeRes.Items)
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
        private async void AutoCompleteResCode_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
        {
            if (string.IsNullOrEmpty(args.Pattern))
                args.CancelBinding = true;
            else
                args.DataSource = await this.GetResInfList(args.Pattern);
        }
        private async Task<ObservableCollection<CustomClasses.ResInfCodeBook>> GetResInfList(string Pattern)
        {
            Pattern = CustomFunctions.UnicodeNumEng2Ban(Pattern);
            var list1 = new ObservableCollection<CustomClasses.ResInfCodeBook>(this.LListResInfCodeBook[0]
                .Where((x, match) => (x.resdesc1.Trim()).Contains(Pattern.Trim())).Take(100));
            return await Task.FromResult(list1);
        }
        private async void BtnFindAreaCode_Click(object sender, RoutedEventArgs e)
        {
            if (this.AutoCompleteResCode.SelectedValue == null)
                return;

            string rescode1 = this.AutoCompleteResCode.SelectedValue.ToString().Trim();
            this.AutoCompleteResCode.SelectedValue = null;

            if (rescode1.Length == 0)
                return;

            await this.ScrollSelectListViewItem(rescode1);
        }
    }
}
