using Dlrs00EntityLib;
using Dlrs31Wpfc00.UserControls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Dlrs31Wpfc00.General
{
    /// <summary>
    /// Interaction logic for ucMainDashboard1.xaml
    /// </summary>
    public partial class ucMainDashboard1 : System.Windows.Controls.UserControl
    {
        private bool FrmInitialized = false;
        private int TabItemIndex1 = 1;
        private int TabItemIndex1p = -1;
        public ucMainDashboard1()
        {
            InitializeComponent();
        }

        private void UserControl_Initialized(object sender, EventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (!this.FrmInitialized)
            {
                this.FrmInitialized = true;
                //this.tvMenu1.Height = this.Height;
            }
        }

        private void btnTvManage_Click(object sender, RoutedEventArgs e)
        {
            string btnName = ((System.Windows.Controls.Button)sender).Name.ToString();
            switch (btnName)
            {
                case "btnTvExpand":
                    foreach (TreeViewItem tvi1 in this.tvMenu1.Items)
                    {
                        foreach (TreeViewItem tvi2 in tvi1.Items)
                            tvi2.IsExpanded = true;

                        tvi1.IsExpanded = true;
                    }
                    break;
                case "btnTvCollapsed":
                    foreach (TreeViewItem tvi1 in this.tvMenu1.Items)
                    {
                        foreach (TreeViewItem tvi2 in tvi1.Items)
                            tvi2.IsExpanded = false;

                        tvi1.IsExpanded = false;
                    }
                    break;
                case "btnTvFind":
                    break;

            }
        }
        private void chkDashboardItems_Click(object sender, RoutedEventArgs e)
        {
            if (this.chkDashboardItems.IsChecked == true)
            {
                this.bordertabCtrlDash1.Visibility = Visibility.Visible;
                this.btnDashBoard.ContextMenu.IsOpen = true;
                //this.btnDbOk_Click(null, null);               
            }
            else
            {
                MessageBoxResult msgresult = Xceed.Wpf.Toolkit.MessageBox.Show("আপনি কি ড্যাশবোর্ডের ট্যাবসমূহ দেখা বন্ধ করতে চান", CustomBaseInfo.AppTitle,
                    MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Cancel);
                if (msgresult != MessageBoxResult.Yes)
                {
                    this.chkDashboardItems.IsChecked = true;
                    return;
                }

                this.bordertabCtrlDash1.Visibility = Visibility.Collapsed;
                int tabcnt = this.tabCtrlDash1.Items.Count - 1;
                for (int i = tabcnt; i > 0; i--)
                    this.tabCtrlDash1.Items.RemoveAt(i);
                this.TabItemIndex1 = 1;
                this.TabItemIndex1p = -1;
            }
            //this.scrlvGrapg.Visibility = (this.chkDashboardItems.IsChecked == true ? Visibility.Visible : Visibility.Collapsed);
        }


        private void tabCtrlDash1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            if (this.tabCtrlDash1.SelectedItem == null)
                return;


            if (this.TabItemIndex1p == this.tabCtrlDash1.SelectedIndex)
                return;

            this.TabItemIndex1p = this.tabCtrlDash1.SelectedIndex;
        }

        private void btnDashBoard_Click(object sender, RoutedEventArgs e)
        {
            this.btnDashBoard.ContextMenu.IsOpen = true;
        }

        private void AutoCompleteMenuItem_DropDownClosed(object sender, EventArgs e)
        {
            var txt1 = this.AutoCompleteMenuItem.Text.Trim();
            foreach (TreeViewItem tvi1 in this.tvMenu1.Items)
            {
                foreach (TreeViewItem tvi2 in tvi1.Items)
                    if (tvi2.Header.ToString().Substring(2) == txt1)
                    {
                        tvi1.IsExpanded = true;
                        tvi2.IsSelected = true;
                        tvi2.BringIntoView();
                        //tvi2.Background= Brushes.Blue;

                        return;
                    }
            }
        }

        private void AutoCompleteMenuItem_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
        {
            if (string.IsNullOrEmpty(args.Pattern))
                args.CancelBinding = true;
            else
                args.DataSource = this.GetUserTreeViewItemSearch(args.Pattern);
        }

        private ObservableCollection<CustomClasses.MenuItemClass> GetUserTreeViewItemSearch(string Pattern)
        {
            // match on contain (could do starts with)
            return new ObservableCollection<CustomClasses.MenuItemClass>(
            CustomBaseInfo.TreeMenuItemList1.Where((x, match) => (x.mnHeader).ToLower().Trim().Contains(Pattern.ToLower().Trim())));
        }
        //--------------




        private void btnDbOk_Click(object sender, RoutedEventArgs e)
        {
            this.btnDashBoard.ContextMenu.IsOpen = false;
            ++this.TabItemIndex1;
            string MnuNum1 = this.TabItemIndex1.ToString("00");
            string ObjectTag1 = "Dashboard";
            string header1 = (ObjectTag1.Length == 0 ? "Page - " + MnuNum1 : MnuNum1 + ". " + ObjectTag1);

            UserControls.TabItemWithButton tbi1db = new UserControls.TabItemWithButton(_header1: header1, _uc1: new System.Windows.Controls.UserControl(), _btnExist: true) { Width = 130, Tag = "ACCOUNTS" };
            //TabItemWithButton tbi1db = new TabItemWithButton(_header1: header1, _uc1: new UserControl(), _btnExist: true) { Width = 130, Tag = "ACCOUNTS" };
            tbi1db.btn1.MouseDoubleClick += Btn1_MouseDoubleClick;
            tbi1db.btn1.KeyUp += Btn1_KeyUp;
            this.tabCtrlDash1.Items.Add(tbi1db);

            this.chkDashboardItems.IsChecked = true;
            this.bordertabCtrlDash1.Visibility = Visibility.Visible;
        }
        private async void Btn1_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
                await this.RemoveTabItem(((System.Windows.Controls.Button)sender).Tag.ToString());
        }
        private async void Btn1_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            await this.RemoveTabItem(((System.Windows.Controls.Button)sender).Tag.ToString());
        }
        private async Task<bool> RemoveTabItem(string tag1 = "Nothing")
        {
            foreach (TabItem item1 in this.tabCtrlDash1.Items)
            {
                if (tag1 == item1.Tag.ToString())
                {
                    this.tabCtrlDash1.Items.Remove(item1);
                    break;
                }
            }
            //if (this.tabCtrlDash1.Items.Count == 0)
            //{
            //    this.TabItemIndex1 = 1;
            //    this.chkDashboardItems.IsChecked = false;
            //}

            this.TabItemIndex1p = -1;
            return await Task.FromResult(true);
        }

    }
}
