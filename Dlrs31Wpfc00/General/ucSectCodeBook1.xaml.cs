using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs11RptGenLib.General;
using Dlrs31Wpfc00.UserControls;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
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
    /// Interaction logic for ucSectCodeBook1.xaml
    /// </summary>
    public partial class ucSectCodeBook1 : System.Windows.Controls.UserControl
    {
        private bool FrmInitialized = false;

        private List<CustomViewClasses.SectListViewItem> ListSectInfCodeBook = new List<CustomViewClasses.SectListViewItem>();
        private List<CustomViewClasses.SectListViewItem> ListSectInfMain1CodeBook = new List<CustomViewClasses.SectListViewItem>();
        private List<CustomViewClasses.SectListViewItem> ListSectInfMain2CodeBook = new List<CustomViewClasses.SectListViewItem>();
        private List<CustomViewClasses.SectListViewItem> ListSectInfMain3CodeBook = new List<CustomViewClasses.SectListViewItem>();
        private List<CustomViewClasses.GenDetailsListInfo> ListGenDetailsInfo { get; set; }

        private List<CustomClasses.CompInfCodeBook> localCompInfList;

        private uimLisGeneral uimGen1 = new uimLisGeneral();

        public ucSectCodeBook1()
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
                await this.GetSectionInfData();
                this.btnShowList_Click(null, null);
            }
        }
        private async Task<bool> ActivateAuthObjects()
        {
            if (CustomBaseInfo.SignedInUserAuthList.Find(x => x.uicode == "WPF_frmSectCodeBook1_chkAdEd") == null)
                this.chkAdEd.Visibility = Visibility.Hidden;
            return await Task.FromResult(true);
        }
        private async Task<bool> GetSectionInfData()
        {
            List<CustomClasses.CompSecCodeBook> list1 = CustomBaseInfo.CompInfList[0].SectionList;
            this.ListSectInfCodeBook.Clear();
            this.ListSectInfMain1CodeBook.Clear();
            this.ListSectInfMain2CodeBook.Clear();
            this.ListSectInfMain3CodeBook.Clear();

            this.ListSectInfMain1CodeBook.Add(new CustomViewClasses.SectListViewItem()
            {
                sectcod = list1[0].sectcod.Substring(0, 4) + "00000000",
                sectcod1 = list1[0].sectcod.Substring(0, 4) + "-000-00-000",
                sectname = "ভূমি রেকর্ড ও জরিপ অধিদপ্তর",
                sectdesc = "ভূমি রেকর্ড ও জরিপ অধিদপ্তর",
                sectdesc1 = CustomFunctions.UnicodeNumEng2Ban(list1[0].sectcod.Substring(0, 4) + "00000000") + " - " + "ভূমি রেকর্ড ও জরিপ অধিদপ্তর"
            });

            this.ListSectInfCodeBook.Add(new CustomViewClasses.SectListViewItem()
            {
                sectcod = list1[0].sectcod.Substring(0, 4) + "00000000",
                sectcod1 = list1[0].sectcod.Substring(0, 4) + "-000-00-000",
                sectname = "ভূমি রেকর্ড ও জরিপ অধিদপ্তর",
                sectdesc = "ভূমি রেকর্ড ও জরিপ অধিদপ্তর",
                sectdesc1 = CustomFunctions.UnicodeNumEng2Ban(list1[0].sectcod.Substring(0, 4) + "00000000") + " - " + "ভূমি রেকর্ড ও জরিপ অধিদপ্তর"
            });


            foreach (CustomClasses.CompSecCodeBook item in list1)
            {
                string code1 = item.sectcod.Substring(0, 4) + "-" + item.sectcod.Substring(4, 3) + "-" + item.sectcod.Substring(7, 2) + "-" + item.sectcod.Substring(9, 3);

                this.ListSectInfCodeBook.Add(new CustomViewClasses.SectListViewItem()
                {
                    sectcod = item.sectcod,
                    sectcod1 = code1,
                    sectname = item.sectname,
                    sectdesc = item.sectdesc,
                    sectdesc1 = CustomFunctions.UnicodeNumEng2Ban(item.sectcod) + " - " + item.sectname
                });

                if (item.sectcod.Substring(7, 5) == "00000" && item.sectcod.Substring(4, 8) != "00000000")
                    this.ListSectInfMain2CodeBook.Add(new CustomViewClasses.SectListViewItem()
                    {
                        sectcod = item.sectcod,
                        sectcod1 = code1,
                        sectname = item.sectname,
                        sectdesc = item.sectdesc,
                        sectdesc1 = CustomFunctions.UnicodeNumEng2Ban(item.sectcod) + " - " + item.sectname
                    });
                else if (item.sectcod.Substring(9, 3) == "000" && item.sectcod.Substring(7, 5) != "00000")
                    this.ListSectInfMain3CodeBook.Add(new CustomViewClasses.SectListViewItem()
                    {
                        sectcod = item.sectcod,
                        sectcod1 = code1,
                        sectname = item.sectname,
                        sectdesc = item.sectdesc,
                        sectdesc1 = CustomFunctions.UnicodeNumEng2Ban(item.sectcod) + " - " + item.sectname
                    });
            }

            this.ListSectInfCodeBook.Sort(delegate (CustomViewClasses.SectListViewItem x, CustomViewClasses.SectListViewItem y)
            {
                return (x.sectcod).CompareTo(y.sectcod);
            });
            return await Task.FromResult(true);
        }
        private async void btnShowList_Click(object sender, RoutedEventArgs e)
        {
            await this.BindSectTree(this.treeSect, this.ListSectInfMain1CodeBook, this.ListSectInfMain2CodeBook, this.ListSectInfMain3CodeBook,
                this.ListSectInfCodeBook, await this.GetContextMenu());
            this.stklstv.IsEnabled = false;
            await this.PrepareListView();
            this.stklstv.IsEnabled = true;
        }
        private async Task<bool> PrepareListView()
        {
            string level1 = "1,2";
            level1 = level1 + (this.chkLevel3.IsChecked == true ? ",3" : "");
            level1 = level1 + (this.chkLevel4.IsChecked == true ? ",4" : "");

            //this.lvSect.ItemsSource = null;
            this.dgvSect.ItemsSource = null;
            var lst111a = this.ListSectInfCodeBook.AsEnumerable().Select((x, index) => new { slnum = (index + 1).ToString() + ".", x.sectcod, x.sectcod1, x.sectname, x.sectdesc }).ToList();
            if (this.chkLevel3.IsChecked == false)
            {
                this.chkLevel4.IsChecked = false;
                lst111a = lst111a.FindAll(x => x.sectcod.Substring(7, 5) == "00000").ToList();
            }
            else if (this.chkLevel4.IsChecked == false)
                lst111a = lst111a.FindAll(x => x.sectcod.Substring(9, 3) == "000").ToList();

            List<CustomViewClasses.SectListViewItem> list1 = new List<CustomViewClasses.SectListViewItem>();
            foreach (var itema in lst111a)
            {
                list1.Add(new CustomViewClasses.SectListViewItem()
                {
                    slnum = CustomFunctions.UnicodeNumEng2Ban(itema.slnum),
                    sectcod = itema.sectcod,
                    sectcod1 = CustomFunctions.UnicodeNumEng2Ban(itema.sectcod1),
                    sectname = itema.sectname,
                    sectdesc = itema.sectdesc,
                    fbold = (itema.sectcod.Substring(9, 3) == "000" ? "Bold" : "Normal"),
                    fcolor = (itema.sectcod.Substring(4, 8) == "00000000" ? "Maroon" : (itema.sectcod.Substring(7, 5) == "00000" ? "Blue" : "Black"))
                });
            }
            /*
             * =IIf((Fields!sectcod.Value.ToString().Substring(7,5)="00000"), "Blue",IIf((Fields!sectcod.Value.ToString().Substring(9,3)="000"),"DarkGreen","Black"))
             =IIf((Fields!sectcod.Value.ToString().Substring(7,5)="00000"),"DarkBlue",IIf((Fields!sectcod.Value.ToString().Substring(9,3)="000"),"Blue","Black"))
             */
            //this.lvSect.ItemsSource = list1;
            this.dgvSect.ItemsSource = list1;
            this.dgvSect.ContextMenu = await this.GetContextMenu();
            return await Task.FromResult(true);
        }
        public async Task<bool> BindSectTree(System.Windows.Controls.TreeView tv1, List<CustomViewClasses.SectListViewItem> ListSectInfMain1CodeBook, List<CustomViewClasses.SectListViewItem> ListSectInfMain2CodeBook,
           List<CustomViewClasses.SectListViewItem> ListSectInfMain3CodeBook, List<CustomViewClasses.SectListViewItem> ListSectInfCodeBook, ContextMenu mnu1)
        {
            tv1.Items.Clear();
            string level1 = "1,2";
            level1 = level1 + (this.chkLevel3.IsChecked == true ? ",3" : "");
            level1 = level1 + (this.chkLevel4.IsChecked == true ? ",4" : "");
            var ac1 = ListSectInfMain1CodeBook[0];
            string cod1 = ac1.sectcod.Substring(0, 4);

            TreeViewItem tvi1 = new TreeViewItem()
            {
                Header = CustomFunctions.UnicodeNumEng2Ban(ac1.sectcod.Substring(0, 4) + " - " + ac1.sectname),
                Tag = ac1.sectcod,
                ToolTip = CustomFunctions.UnicodeNumEng2Ban(ac1.sectcod.Substring(0, 4) + " - " + ac1.sectname),
                ContextMenu = mnu1,
                IsExpanded = true
            };
            List<CustomViewClasses.SectListViewItem> list2 = ListSectInfMain2CodeBook.FindAll(x => x.sectcod.Substring(0, 4) == cod1);
            foreach (CustomViewClasses.SectListViewItem ac2 in list2)
            {
                string cod2 = ac2.sectcod.Substring(0, 7);
                TreeViewItem tvi2 = new TreeViewItem()
                {
                    Header = CustomFunctions.UnicodeNumEng2Ban(ac2.sectcod.Substring(4, 3) + " - " + ac2.sectname.Trim()),
                    Tag = ac2.sectcod,
                    ToolTip = CustomFunctions.UnicodeNumEng2Ban(ac2.sectcod1 + " - " + ac2.sectname.Trim()),
                    ContextMenu = mnu1,
                    IsExpanded = true
                };

                List<CustomViewClasses.SectListViewItem> list3 = ListSectInfMain3CodeBook.FindAll(x => x.sectcod.Substring(0, 7) == cod2 && level1.Contains("3"));
                foreach (CustomViewClasses.SectListViewItem ac3 in list3)
                {
                    string cod3 = ac3.sectcod.Substring(0, 9);
                    TreeViewItem tvi3 = new TreeViewItem()
                    {
                        Header = CustomFunctions.UnicodeNumEng2Ban(ac3.sectcod.Substring(7, 2) + " - " + ac3.sectname.Trim()),
                        Tag = ac3.sectcod,
                        ToolTip = CustomFunctions.UnicodeNumEng2Ban(ac3.sectcod1 + " - " + ac3.sectname.Trim()),
                        ContextMenu = mnu1
                    };

                    List<CustomViewClasses.SectListViewItem> list4 = ListSectInfCodeBook.FindAll(x => x.sectcod.Substring(0, 9) == cod3 && x.sectcod.Substring(9, 3) != "000" && level1.Contains("4"));
                    foreach (CustomViewClasses.SectListViewItem ac4 in list4)
                    {
                        TreeViewItem tvi4 = new TreeViewItem()
                        {
                            Header = CustomFunctions.UnicodeNumEng2Ban(ac4.sectcod.Substring(9, 3) + " - " + ac4.sectname.Trim()),
                            Tag = ac4.sectcod,
                            ToolTip = CustomFunctions.UnicodeNumEng2Ban(ac4.sectcod1 + " - " + ac4.sectname.Trim()),
                            ContextMenu = mnu1
                        };
                        tvi3.Items.Add(tvi4);
                    }
                    tvi2.Items.Add(tvi3);
                }
                tvi1.Items.Add(tvi2);
            }
            tv1.Items.Add(tvi1);
            //tvi1.IsExpanded = true;

            //foreach (CustomViewClasses.SectListViewItem ac1 in ListSectInfMain1CodeBook)
            //{

            //}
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
        private async void ContextMenu_OnClick(object sender, RoutedEventArgs e)
        {
            string ItemTxt1 = ((MenuItem)sender).Tag.ToString();// .Header.ToString();


            //if (this.treeSect.SelectedItem == null)
            //    return;
            //var tvi = (TreeViewItem)this.treeSect.SelectedItem;
            //string x = tvi.Tag.ToString();



            string sectcode1 = "XXXXXXXXXXXX";
            if (this.dgvSect.SelectedItem != null)
            {
                CustomViewClasses.SectListViewItem itm1 = (CustomViewClasses.SectListViewItem)this.dgvSect.SelectedItem;
                sectcode1 = itm1.sectcod;
            }

            if (sectcode1 == "XXXXXXXXXXXX")
                return;

            await this.showTextBoxData(sectcode1);

            this.chkAdEd.IsChecked = true;
            this.ChkAdEd_Click(null, null);

            switch (ItemTxt1)
            {
                case "Add":
                    this.btnSect_Click(new System.Windows.Controls.Button() { Name = "btnAdd" }, null);
                    break;
                case "Edit":
                    this.btnSect_Click(new System.Windows.Controls.Button() { Name = "btnEdit" }, null);
                    break;
                case "View":
                    this.btnAdd.IsEnabled = false;
                    this.btnEdit.IsEnabled = false;
                    this.btnUpdate.IsEnabled = false;
                    break;
                case "Add/Edit Extra Info":
                    this.treeSect_GotFocus(this.treeSect, null);
                    break;
            }
        }
        private async void treeSect_GotFocus(object sender, RoutedEventArgs e)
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
        private async Task<bool> showTextBoxData(string Code1)
        {
            this.txtblMnGr.Text = "";
            string cod2 = Code1.Substring(0, 4) + "00000000";
            string cod3 = Code1.Substring(0, 7) + "00000";
            string cod4 = Code1.Substring(0, 9) + "000";

            List<CustomViewClasses.SectListViewItem> subcod1 = this.ListSectInfMain1CodeBook.FindAll(x => x.sectcod == cod2);
            List<CustomViewClasses.SectListViewItem> subcod2 = this.ListSectInfMain2CodeBook.FindAll(x => x.sectcod == cod3);
            List<CustomViewClasses.SectListViewItem> subcod3 = this.ListSectInfMain3CodeBook.FindAll(x => x.sectcod == cod4);

            string MainDesc1 = (subcod1.Count > 0 && subcod1[0].sectcod != Code1 ? "দফতর : " + subcod1[0].sectcod1.Trim() + " " + subcod1[0].sectname.Trim() : "");
            MainDesc1 += (subcod1.Count > 0 && subcod2.Count > 0 && subcod2[0].sectcod != Code1 ? "\nবিভাগ : " + subcod2[0].sectcod1.Trim() + " " + subcod2[0].sectname.Trim() : "");
            MainDesc1 += (subcod1.Count > 0 && subcod2.Count > 0 && subcod3.Count > 0 && subcod3[0].sectcod != Code1 ? "\nশাখা : " + subcod3[0].sectcod1.Trim() + " " + subcod3[0].sectname.Trim() : "");

            this.txtblMnGr.Text = CustomFunctions.UnicodeNumEng2Ban(MainDesc1);


            CustomViewClasses.SectListViewItem[] row1 = this.ListSectInfCodeBook.FindAll(x => x.sectcod == Code1).ToArray();

            string sectCod1 = CustomFunctions.UnicodeNumEng2Ban(row1[0].sectcod.ToString());
            this.txtSectCode2.Text = sectCod1.Substring(0, 4);
            this.txtSectCode3.Text = sectCod1.Substring(4, 3);
            this.txtSectCode4.Text = sectCod1.Substring(7, 2);
            this.txtSectCode5.Text = sectCod1.Substring(9, 3);
            this.lblSectCode.Content = CustomFunctions.UnicodeNumEng2Ban(row1[0].sectcod1.ToString());
            this.lblSectCode.Tag = row1[0].sectcod.ToString();// sectCod1;

            this.txtsectdesc.Text = row1[0].sectname.ToString();
            this.txtsecttdes.Text = row1[0].sectdesc;
            this.stkpCodeEntry.IsEnabled = false;

            this.chkExtraInfo.Visibility = Visibility.Visible;
            this.chkExtraInfo.IsChecked = false;
            this.chkExtraInfo_Click(null, null);
            return await Task.FromResult(true);
        }
        private async void btnExpandCollapse_Click(object sender, RoutedEventArgs e)
        {
            bool ExpandCollapse = (((System.Windows.Controls.Button)sender).Name == "btnExpandAll" ? true : false);
            foreach (TreeViewItem treevi1 in treeSect.Items)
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
            return await Task.FromResult(true);
        }
        private async Task<bool> ShowExtraData(string Code1)
        {
            //this.txtblCodeExtra.Text = "";

            CustomViewClasses.SectListViewItem[] row1 = this.ListSectInfCodeBook.FindAll(x => x.sectcod == Code1).ToArray();

            //this.txtblCodeExtra.Text = Code1.Substring(0, 2) + "-" + Code1.Substring(2, 2) + "-" + Code1.Substring(4, 3) + "-" + Code1.Substring(7, 2) + "-" + Code1.Substring(9, 3) + " : " + row1[0].sirdesc.Trim();
            return await Task.FromResult(true);
        }

        private async Task<bool> ScrollSelectListViewItem(string sectcode1)
        {
            int z = 0;

            foreach (CustomViewClasses.SectListViewItem item3 in this.ListSectInfCodeBook)
            {
                if (item3.sectcod == sectcode1)
                    break;
                z++;
            }

            //this.lvSect.ScrollIntoView(this.lvSect.Items[z]);
            //this.lvSect.SelectedIndex = z;

            this.dgvSect.ScrollIntoView(this.dgvSect.Items[z]);
            this.dgvSect.SelectedIndex = z;
            return await Task.FromResult(true);
        }
        private async void BtnFindAreaCode_Click(object sender, RoutedEventArgs e)
        {
            if (this.AutoCompleteSectCode.SelectedValue == null)
                return;

            string sectcode1 = this.AutoCompleteSectCode.SelectedValue.ToString().Trim();
            this.AutoCompleteSectCode.SelectedValue = null;

            if (sectcode1.Length == 0)
                return;

            await this.ScrollSelectListViewItem(sectcode1);
        }
        private async void ChkAdEd_Click(object sender, RoutedEventArgs e)
        {
            //this.stkpcanvasCode.Height = 300;
            this.stkpExtraCode.Visibility = Visibility.Collapsed;
            this.chkExtraInfo.IsChecked = false;
            if (this.chkAdEd.IsChecked == true)
            {
                //if (lvSect.SelectedIndex >= 0)
                //{
                //    var item1 = (vmSectCodeBook1.SectListViewItem)this.lvSect.SelectedItem;
                //    this.showTextBoxData(item1.sectcod);
                //}
                if (this.dgvSect.SelectedIndex >= 0)
                {
                    CustomViewClasses.SectListViewItem item1 = (CustomViewClasses.SectListViewItem)this.dgvSect.SelectedItem;
                    if (item1.sectcod.Substring(4, 8) == "00000000")
                    {
                        this.chkAdEd.IsChecked = false;
                        return;
                    }
                    await this.showTextBoxData(item1.sectcod);
                }
                this.chkExtraInfo.IsChecked = false;
                this.chkExtraInfo_Click(null, null);
                //this.gridCodeEntry.Visibility = Visibility.Visible;
            }
            this.gridCodeEntry.Visibility = (this.chkAdEd.IsChecked == true ? Visibility.Visible : Visibility.Collapsed);
        }
        private async void AutoCompleteSectCode_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
        {

            if (string.IsNullOrEmpty(args.Pattern))
                args.CancelBinding = true;
            else
                args.DataSource = await this.GetSectionList(args.Pattern);
        }

        private async Task<ObservableCollection<CustomViewClasses.SectListViewItem>> GetSectionList(string Pattern)
        {
            Pattern = CustomFunctions.UnicodeNumEng2Ban(Pattern);
            var list1 = new ObservableCollection<CustomViewClasses.SectListViewItem>(this.ListSectInfCodeBook.Where((x, match) => (x.sectdesc1.Trim()).Contains(Pattern.Trim())).Take(100));
            return await Task.FromResult(list1);
        }
        private void CodeValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]");
            e.Handled = regex.IsMatch(e.Text);
        }

        private async void TreeSect_GotFocus(object sender, RoutedEventArgs e)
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
        private void DgvSect_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvSect.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvSect.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }

        private void DgvSect_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key != Key.Return)
                return;

            this.DgvSect_MouseDoubleClick(null, null);
        }

        private void DgvSect_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.dgvSect.SelectedItem == null)
                return;

            this.chkAdEd.IsChecked = true;
            this.ChkAdEd_Click(null, null);
            ////if (this.chkAdEd.IsChecked == true)
            ////{
            ////    var item1 = (CustomViewClasses.SectListViewItem)this.dgvSect.SelectedItem;
            ////    this.showTextBoxData(item1.sectcod);
            ////    this.btnCancel.Focus();
            ////}
        }
        private void chkExtraInfo_Click(object sender, RoutedEventArgs e)
        {
            this.stkpExtraCode.Visibility = (this.chkExtraInfo.IsChecked == true ? Visibility.Visible : Visibility.Collapsed);
        }

        private void TxtSectCode5_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (!e.Key.Equals(Key.Enter)) return;

            UIElement element = sender as UIElement;
            if (element != null) element.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
        }
        private async void btnSect_Click(object sender, RoutedEventArgs e)
        {

            string btnNam1 = ((System.Windows.Controls.Button)sender).Name.ToString().Trim();
            switch (btnNam1)
            {
                case "btnAdd":
                    this.stkpCodeEntry.IsEnabled = true;
                    this.txtSectCode2.IsEnabled = false;
                    this.txtSectCode3.IsEnabled = false;// (true && this.chkLevel2.IsChecked == true);
                    this.txtSectCode4.IsEnabled = (true && this.chkLevel3.IsChecked == true); ;
                    this.txtSectCode5.IsEnabled = (true && this.chkLevel4.IsChecked == true); ;
                    this.btnUpdate.Tag = "Add";
                    await this.AddEdit();
                    this.txtSectCode3.Focus();
                    break;
                case "btnEdit":
                    this.stkpCodeEntry.IsEnabled = true;
                    this.txtSectCode2.IsEnabled = false;
                    this.txtSectCode3.IsEnabled = false;
                    this.txtSectCode4.IsEnabled = false;
                    this.txtSectCode5.IsEnabled = false;
                    this.btnUpdate.Tag = "Edit";
                    await this.AddEdit();
                    this.txtsectdesc.Focus();
                    break;
                case "btnUpdate":
                    await this.UpdateSetInf();
                    break;
                case "btnCancel":
                    this.btnUpdate.Tag = "None";
                    this.btnUpdate.IsEnabled = false;
                    this.btnAdd.IsEnabled = true;
                    this.btnEdit.IsEnabled = true;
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
        private async Task<bool> UpdateSetInf()
        {
            string SectCode1 = this.txtSectCode2.Text.Trim() + this.txtSectCode3.Text.Trim() + this.txtSectCode4.Text.Trim() + this.txtSectCode5.Text.Trim();
            if (SectCode1.Length == 0)
                return await Task.FromResult(false);

            SectCode1 = CustomFunctions.UnicodeNumBan2Eng(SectCode1);
            if ((SectCode1.Substring(2, 2) == "00" && SectCode1.Substring(4, 8) != "00000000")
               || (SectCode1.Substring(4, 3) == "000" && SectCode1.Substring(7, 5) != "00000") || (SectCode1.Substring(7, 2) == "00" && SectCode1.Substring(9, 3) != "000"))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অকার্য্যকর কোডটি সংরক্ষণ করা হয় নাই।\nকার্য্যকর কোড দিয়ে পুনরায় চেষ্টা করুন, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return await Task.FromResult(false);
            }
            if (this.txtSectCode5.IsEnabled)
            {
                List<CustomViewClasses.SectListViewItem> list1 = this.ListSectInfCodeBook.FindAll(x => x.sectcod == SectCode1);
                if (list1.Count > 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("কোডটি ইতোমধ্যে সংরক্ষণ করা হয়েছে।\nপুনরায় সংরক্ষণ করার দরকার নাই, ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return await Task.FromResult(false);
                }
            }
            //if (MessageBox.Show("Confirm update", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
            //   MessageBoxImage.Question, MessageBoxResult.Yes, MessageBoxOptions.DefaultDesktopOnly) != MessageBoxResult.Yes)
            if (Xceed.Wpf.Toolkit.MessageBox.Show("তথ্য সংরক্ষণ নিশ্চিত", CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Yes) != MessageBoxResult.Yes)
            {
                return await Task.FromResult(false);
            }
            string SectDesc1 = this.txtsectdesc.Text.Trim();
            string SecttDesc1 = this.txtsecttdes.Text.Trim();
            string AddEdit1 = this.btnUpdate.Tag.ToString().Trim();
            var pap1 = this.uimGen1.SetParamSysUpdateSectInf(CustomBaseInfo.AppComCode, SectCode1, SectDesc1, SecttDesc1, AddEdit1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return await Task.FromResult(false); ;
            }

            ////if (this.chkExtraInfo.IsChecked == true)
            ////{
            ////    var pap1d = this.vmGenList1.SetParamUpdateGenInf(CustomBaseInfo.AppComCode, "SIRINF", SectCode1, this.ListGenDetailsInfo);
            ////    DataSet ds2d = WpfProcessClass.GetLmsDataSet(pap1: pap1d);
            ////    if (ds2d == null)
            ////    {
            ////        MessageBox.Show(WpfProcessClass.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
            ////        return;
            ////    }
            ////}

            this.lblSectCode.Content = this.txtSectCode2.Text.Trim() + "-" + this.txtSectCode3.Text.Trim() + "-" + this.txtSectCode4.Text.Trim() + "-" + this.txtSectCode5.Text.Trim();
            this.lblSectCode.Tag = SectCode1;

            btnUpdate.IsEnabled = false;
            btnAdd.IsEnabled = true;
            btnEdit.IsEnabled = true;

            await WpfProcessClass.GetAdminCompanyInfoList();
            await this.GetSectionInfData();
            await this.AddEditTreeNode(AddEdit1, SectCode1, SectDesc1);
            await this.PrepareListView();

            await this.ScrollSelectListViewItem(SectCode1);
            return await Task.FromResult(true);
        }
        private async Task<bool> AddEditTreeNode(string AddEdit1, string SectCode1, string SectDesc1)
        {
            string treeh1 = (SectCode1.Substring(2, 10) == "0000000000" ? SectCode1.Substring(0, 2) : (SectCode1.Substring(4, 8) == "00000000" ? SectCode1.Substring(2, 2) :
                    (SectCode1.Substring(7, 5) == "00000" ? SectCode1.Substring(4, 3) : (SectCode1.Substring(9, 3) == "000" ? SectCode1.Substring(7, 2) : SectCode1.Substring(9, 3))))) + " - " + SectDesc1;
            TreeViewItem tvi1 = new TreeViewItem()
            {
                Tag = SectCode1,
                ContextMenu = await this.GetContextMenu(),
                Header = CustomFunctions.UnicodeNumEng2Ban(treeh1)
            };
            string psircode1 = (SectCode1.Substring(4, 8) == "00000000" ? SectCode1.Substring(0, 2) + "0000000000" : (SectCode1.Substring(7, 5) == "00000" ? SectCode1.Substring(0, 4) + "00000000" :
                (SectCode1.Substring(9, 3) == "000" ? SectCode1.Substring(0, 7) + "00000" : SectCode1.Substring(0, 9) + "000")));

            System.Windows.Controls.TreeView tv1a = null;

            tv1a = (System.Windows.Controls.TreeView)this.treeSect;

            if (tv1a == null)
                return await Task.FromResult(false);

            #region Editing Description
            if (AddEdit1.Contains("Edit"))
            {
                foreach (TreeViewItem item1a in tv1a.Items)
                {
                    if (item1a.Tag.ToString() == SectCode1)
                    {
                        item1a.Header = tvi1.Header;
                        break;
                    }
                    else if (item1a.Items.Count > 0)
                    {
                        foreach (TreeViewItem item1b in item1a.Items)
                        {
                            if (item1b.Tag.ToString() == SectCode1)
                            {
                                item1b.Header = tvi1.Header;
                                break;
                            }
                            else if (item1b.Items.Count > 0)
                            {
                                foreach (TreeViewItem item1c in item1b.Items)
                                {
                                    if (item1c.Tag.ToString() == SectCode1)
                                    {
                                        item1c.Header = tvi1.Header;
                                        break;
                                    }
                                    else if (item1c.Items.Count > 0)
                                    {
                                        foreach (TreeViewItem item1d in item1c.Items)
                                        {
                                            if (item1d.Tag.ToString() == SectCode1)
                                            {
                                                item1d.Header = tvi1.Header;
                                                break;
                                            }
                                            else if (item1d.Items.Count > 0)
                                            {
                                                foreach (TreeViewItem item1f in item1d.Items)
                                                {
                                                    if (item1f.Tag.ToString() == SectCode1)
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
     
        private async void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            LocalReport rpt1 = new LocalReport();
            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo();
            list3[0].RptCompName = "ভূমি রেকর্ড ও জরিপ অধিদপ্তর, বাংলাদেশ";
            list3[0].RptParVal1 = "প্রতিষ্ঠানের দফতরসমূহ বিন্যাসের তালিকা";
            List<CustomClasses.CompInfCodeBook> list1 = CustomBaseInfo.CompInfList;
            string level1 = "1,2";
            level1 = level1 + (this.chkLevel3.IsChecked == true ? ",3" : "");
            level1 = level1 + (this.chkLevel4.IsChecked == true ? ",4" : "");
            list3[0].RptCompAdd3 = level1;

            rpt1 = await GeneralReportSetup.GetLocalReport("General.RptSectCodeBook1", list1, null, list3);
            string WindowTitle1 = "প্রতিষ্ঠানের দফতরসমূহ বিন্যাসের তালিকা";
            string pout1 = ((ComboBoxItem)(this.cmbOutputOption.SelectedItem)).Tag.ToString().Trim();
            string RptDisplayMode = (pout1 == "PDF" || pout1 == "PDF2" || pout1 == "WORD" || pout1 == "EXCEL" ? pout1 : (pout1 == "NP" ? "Normal" : "PrintLayout"));
            await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: WindowTitle1, RptDisplayMode: RptDisplayMode);
        }
    }
}
