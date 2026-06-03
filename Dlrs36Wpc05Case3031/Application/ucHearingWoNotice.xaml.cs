using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs31Wpfc00;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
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

namespace Dlrs36Wpc05Case3031.Application
{
    /// <summary>
    /// Interaction logic for ucHearingWoNotice.xaml
    /// </summary>
    public partial class ucHearingWoNotice : UserControl
    {
        public List<CustomClasses.hearingattendance02> applicationlist = new List<CustomClasses.hearingattendance02>();
        public List<CustomReportClasses.ReportCaseApplication> Applicationlist = new List<CustomReportClasses.ReportCaseApplication>();


        private uimLscCase3031 uimLsc1 = new uimLscCase3031();
        public ucHearingWoNotice()
        {          
            InitializeComponent();
        }


        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;
        }

        private void UserControl_Initialized(object sender, EventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;
        }

        private async void btnsave01_Click(object sender, RoutedEventArgs e)
        {
            bool success = await AddEditCaseApplication();

            if (success)
            {
                MessageBox.Show("মামলা সংরক্ষণ হয়েছে", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("এই মুহূর্তে মামলা টি সংরক্ষণ করা যাচ্ছে না,পুনরায় চেষ্টা করুন.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }



        }

        private void btnAddRow_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtPsname.Text) || cmbSidetype.SelectedItem == null || string.IsNullOrWhiteSpace(txtNid.Text))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহ পূর্বক সকল তথ্য দিন,ধন্যবাদ", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }
            var selectedSidetype = (cmbSidetype.SelectedItem as ComboBoxItem).Content.ToString();
            int newSLNumber = applicationlist.Count + 1;
            var newAttendance = new CustomClasses.hearingattendance02(newSLNumber)
            {

                prsname = this.txtPsname.Text,
                sidetype = selectedSidetype,
                prsphone = this.txtNid.Text
            };
            this.applicationlist.Add(newAttendance);
            this.dgvHearingPressentobjec1.ItemsSource = null;
            this.dgvHearingPressentobjec1.ItemsSource = this.applicationlist;
            this.txtPsname.Clear();
            this.cmbSidetype.SelectedItem = null;
            this.txtNid.Clear();
        }

        private void btnCloseOwner_Click(object sender, RoutedEventArgs e)
        {
            this.gridOwnerInfo.Visibility = Visibility.Collapsed;

        }

        private void dgvHearingPressentobjec1_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }




        public class ReportCaseApplication
        {
            public int reptsl { get; set; }
            public string khtnum { get; set; }
            public string prsname { get; set; }
            public string prsfather { get; set; }
            public string prsmother { get; set; }
            public string prsspouse { get; set; }
            public string ownershare { get; set; }
            public string tpltarea { get; set; }
            public string khtshare { get; set; }
            public string sharedplt { get; set; }
            public string srvland { get; set; }
            public string prsphone { get; set; }
            public string email { get; set; }
            public string prsnidnum { get; set; }
            public string prsbirth { get; set; }
            public string prsaddress { get; set; }
            public string sidetype { get; set; }
        }


        private async void RetriveSunanilist()
        {
            this.dgvDirectHearlist.ItemsSource = null;
            string unitcod1 = this.autoMouzaSearch.SelectedValue.ToString();
            string appcompcode = CustomBaseInfo.AppComCode;

            var pap1 = this.uimLsc1.SetParamLscCaseRetriveHearinfFromHearingstat(comcode: appcompcode, unitcod_: unitcod1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            this.Applicationlist = CustomFunctions.JsonStringToList<CustomReportClasses.ReportCaseApplication>(JsonDs1a, "Table");

            ComboBoxItem selectedItem = (ComboBoxItem)cmbCaseType.SelectedItem;

            List<CustomReportClasses.ReportCaseApplication> filteredList = new List<CustomReportClasses.ReportCaseApplication>(); // Declare here

            if (selectedItem != null)
            {

                if (selectedItem.Tag.ToString() == "OBJ")
                {
                    filteredList = this.Applicationlist
                        .Where(app => app.lscapplid.StartsWith("OBJ"))
                        .ToList();
                }
                else
                {

                    filteredList = this.Applicationlist
                        .Where(app => app.lscapplid.StartsWith("APL"))
                        .ToList();
                }
            }


            var filteredList02 = filteredList.Where(item => item.aplystat == "শুনানীর জন্য প্রস্তুত").ToList();
            this.dgvDirectHearlist.ItemsSource = filteredList02;
        }


        public async Task<bool> AddEditCaseApplication(string lscapplid1a = "NEWID")
        {
            try
            {
                var list2a = this.applicationlist;

                string MainKhtnum = this.txtkhatnum01.Text;
                string shetnum1 = this.autoSheetSearch.SelectedValue.ToString();
                string CurDag = this.txtdagnum.Text;
                string AplyDate1 = DateTime.Today.ToString();
                string mouza = this.autoMouzaSearch.SelectedValue.ToString();
                string rsnum = cmbRSNum.SelectedValue?.ToString();
                string lscapplid1 = "";

                ComboBoxItem selectedItem = (ComboBoxItem)cmbCaseType.SelectedItem;

                if (selectedItem != null)
                {
                    // Check the Tag of the selected ComboBoxItem
                    if (selectedItem.Tag.ToString() == "OBJ")
                    {
                        lscapplid1 = "OBJ" + CustomBaseInfo.AppComCode + mouza + "0"
                                     + DateTime.Parse(AplyDate1).ToString("yyMM")
                                     + "00000";
                    }
                    else
                    {
                        lscapplid1 = "APL" + CustomBaseInfo.AppComCode + mouza + "0"
                                     + DateTime.Parse(AplyDate1).ToString("yyMM")
                                     + "00000";
                    }
                }
                //if (this.txtmamlanum01.Uid.Substring(22, 5) != "00000")
                //    lscapplid1 = this.txtmamlanum01.Uid;

                var Application00a = new CustomClasses.lsc_apply00(
                    lscapplid_: lscapplid1,
                    applydat_: AplyDate1,

                    comcod_: CustomBaseInfo.AppComCode,
                    //rsnum_: rsnum,
                    //rsname_: this.RsName1,
                    shetnum_: shetnum1,
                    pltnum_: CurDag,
                    //spltnum_: this.spltblk.Text.Trim(),
                    khtnum_: MainKhtnum,
                    unitcod_: mouza,
                    //desirarea_: this.txtDesiredLandArea.Text.Trim(),
                    //survarea_: this.txtSurveyLandArea.Text.Trim(),
                    //claimarea_: this.txtClaimedLandArea.Text.Trim(),
                    //ownrsurc_: ((ComboBoxItem)this.cmbOwnerSource.SelectedItem)?.Uid ?? string.Empty,
                    //ownrdref_: this.txtLandOwnershipDesc.Text.Trim(),
                    //causeref_: this.txtCauoseOfCase.Text.Trim(),
                    //aprvbyid_: this.chkAppApproved.Uid,
                    aplystat_: "শুনানীর জন্য প্রস্তুত",
                    rowid_: 0,
                    rowtime_: "01-Jan-1900"
                );

                var list1a = new List<CustomClasses.lsc_apply00> { Application00a };

                int reptslCounterOpottikari = 1;
                int reptslCounterApottiProtipokkho = 1;

                foreach (var item in list2a)
                {
                    item.lscapplid = lscapplid1;

                    if (item.sidetype == "আপত্তিকারী" || item.sidetype == "আপিলকারী")
                    {
                        item.reptsl = reptslCounterOpottikari;
                        reptslCounterOpottikari++;
                    }
                    else if (item.sidetype == "আপত্তি প্রতিপক্ষ" || item.sidetype == "আপিল প্রতিপক্ষ")
                    {
                        item.reptsl = reptslCounterApottiProtipokkho;
                        reptslCounterApottiProtipokkho++;
                    }
                }


                var tbl0 = CustomFunctions.ListToDataTable(list1a);
                tbl0.TableName = "tbl0";

                var tbl1 = CustomFunctions.ListToDataTable(list2a);
                tbl1.TableName = "tbl1";

                DataSet ds1 = new DataSet("ds1");
                ds1.Tables.Add(tbl0);
                ds1.Tables.Add(tbl1);


                var pap1 = this.uimLsc1.SetParamLscUpdateCaseApplicationHearState(
                    CompCode: CustomBaseInfo.AppComCode,
                    lscapplid1a: lscapplid1,
                    applydat1a: AplyDate1,
                    applyds1a: ds1
                );

                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                if (JsonDs1a == null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return false;
                }

                dynamic jsonObject = JsonConvert.DeserializeObject(JsonDs1a);
                string mamlanum = "";

                if (jsonObject.Table != null && jsonObject.Table.Count > 0)
                {

                    string lscapplid = jsonObject.Table[0].lscapplid;
                    if (!string.IsNullOrEmpty(lscapplid) && lscapplid.Length >= 12)
                    {
                        mamlanum = lscapplid.Substring(0, 3) + "-" + lscapplid.Substring(lscapplid.Length - 9);
                    }
                }
                this.txtmamlanum01.Text = mamlanum;

                //DataSet ds1o = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
                //string lscapplid1o = ds1o.Tables[0].Rows[0]["lscapplid"].ToString();

                //this.txtApplicationNum.Uid = lscapplid1o;
                //this.txtApplicationNum.Text = AppCustomFunctions.UnicodeNumEng2Ban(lscapplid1o.Substring(17, 4) + "-" + lscapplid1o.Substring(21));
                //this.dtpApplyDate1.IsEnabled = false;
                //this.txtbUpdateMessage.Text = "Last Update Time: " + Convert.ToDateTime(ds1o.Tables[0].Rows[0]["servertime"]).ToString("hh:mm:ss tt");

                return true;
            }
            catch (Exception ex)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show($"An error occurred: {ex.Message}", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private void btnNewNext_Click(object sender, RoutedEventArgs e)
        {
            RetriveSunanilist();
        }


        private void SunaniPrepare_Click(object sender, RoutedEventArgs e)
        {
            var selectedItems = dgvDirectHearlist.Items
                .Cast<CustomReportClasses.ReportCaseApplication>()
                .Where(item => item.IsSelected)
                .Select(item => new CustomReportClasses.ReportCaseApplication
                {
                    slnum = item.slnum,
                    applid1 = item.applid1,
                    lscapplid = item.lscapplid,
                    //lscapplid = item.lscapplid.Length >= 8 ? item.lscapplid.Substring(item.lscapplid.Length - 8) : item.lscapplid,
                    applydat = item.applydat,
                    applydat1 = item.applydat1,
                    refnum = item.refnum,
                    grnum = item.grnum,
                    crnum = item.crnum,
                    crnote = item.crnote,
                    courtfee = item.courtfee,
                    paydate = item.paydate,
                    pubusrid = item.pubusrid,
                    comcod = item.comcod,
                    rsnum = item.rsnum,
                    rsname = item.rsname,
                    unitcod = item.unitcod,
                    shetnum = item.shetnum,
                    khtnum = item.khtnum,
                    pltnum = item.pltnum,
                    rpltnum = item.rpltnum,
                    spltnum = item.spltnum,
                    desirarea = item.desirarea,
                    survarea = item.survarea,
                    claimarea = item.claimarea,
                    ownrsurc = item.ownrsurc,
                    ownrdref = item.ownrdref,
                    causeref = item.causeref,
                    aprvbyid = item.aprvbyid,
                    aplystat = item.aplystat,
                    rowid = item.rowid,
                    rowtime = item.rowtime,
                    sidetype1a = item.sidetype1a,
                    reptsl1a = item.reptsl1a,
                    prsname1a = item.prsname1a,
                    prsnidnum1a = item.prsnidnum1a,
                    prsphone1a = item.prsphone1a,
                    prsfather1a = item.prsfather1a,
                    prsaddress1a = item.prsaddress1a,
                    sidetype2o = item.sidetype2o,
                    reptsl2o = item.reptsl2o,
                    prsname2o = item.prsname2o,
                    prsnidnum2o = item.prsnidnum2o,
                    prsphone2o = item.prsphone2o,
                    prsfather2o = item.prsfather2o,
                    prsaddress2o = item.prsaddress2o,
                    IsSelected = item.IsSelected
                })
                .ToList();

            var ucHearing = FindOpenUcApplication107Hearing();
            if (ucHearing != null)
            {
                ucHearing.SelectedItems = selectedItems;
                Window parentWindow = Window.GetWindow(this);
                parentWindow.Close();

                ucHearing.dgvHearing01.Visibility = Visibility.Collapsed;
                ucHearing.gridApplicationList.Visibility = Visibility.Collapsed;
                ucHearing.sunanigrid01.Visibility = Visibility.Visible;
                ucHearing.dgvHearing02.Visibility = Visibility.Visible;


            }
        }

        private void CheckBox_Click(object sender, RoutedEventArgs e)
        {
            var checkBox = sender as CheckBox;
            if (checkBox != null)
            {
                var row = FindAncestor<DataGridRow>(checkBox);
                if (row != null)
                {
                    row.IsSelected = checkBox.IsChecked ?? false;
                }
            }
        }

        private void HeaderCheckBox_Click(object sender, RoutedEventArgs e)
        {
            bool isChecked = ((CheckBox)sender).IsChecked ?? false;
            foreach (var item in dgvDirectHearlist.Items.Cast<CustomReportClasses.ReportCaseApplication>())
            {
                item.IsSelected = isChecked;
            }
        }

        private ucApplication107Hearing FindOpenUcApplication107Hearing()
        {
            var mainWindow = System.Windows.Application.Current.MainWindow;
            var tabControl = FindVisualChild<TabControl>(mainWindow);

            if (tabControl != null)
            {
                var selectedTabItem = tabControl.SelectedItem as TabItem;
                if (selectedTabItem != null)
                {
                    string selectedTabItemTag = selectedTabItem.Tag?.ToString();
                    string cleanedTag = Regex.Replace(selectedTabItemTag, @"^\d+\.\s*", "");

                    if (cleanedTag == "আপিল মামলার শুনানি" || cleanedTag == "আপত্তি মামলার শুনানি")
                    {
                        var stackPanel = selectedTabItem.Content as StackPanel;
                        if (stackPanel != null)
                        {
                            var ucHearing = FindVisualChild<ucApplication107Hearing>(stackPanel);
                            if (ucHearing != null)
                            {
                                return ucHearing;
                            }
                        }
                    }
                }

                foreach (TabItem tabItem in tabControl.Items)
                {
                    string tabItemTag = tabItem.Tag?.ToString();
                    string cleanedTag = Regex.Replace(tabItemTag, @"^\d+\.\s*", "");

                    if (cleanedTag == "আপিল মামলার শুনানি" || cleanedTag == "আপত্তি মামলার শুনানি")
                    {
                        var stackPanel = tabItem.Content as StackPanel;
                        if (stackPanel != null)
                        {
                            var ucHearing = FindVisualChild<ucApplication107Hearing>(stackPanel);
                            if (ucHearing != null)
                            {
                                Debug.WriteLine("Found ucApplication107Hearing in StackPanel.");
                                return ucHearing;
                            }
                            else
                            {
                                Debug.WriteLine("ucApplication107Hearing not found in StackPanel.");
                            }
                        }
                        else
                        {
                            Debug.WriteLine("Content is not a StackPanel.");
                        }
                    }
                }
            }

            return null;
        }



        //handller for checkbox
        private static T FindAncestor<T>(DependencyObject current) where T : DependencyObject
        {
            do
            {
                if (current is T)
                {
                    return (T)current;
                }
                current = VisualTreeHelper.GetParent(current);
            }
            while (current != null);
            return null;
        }


        //find child
        private T FindVisualChild<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                    {
                        Debug.WriteLine($"Found {typeof(T).Name} in the visual tree.");
                        return (T)child;
                    }

                    T childItem = FindVisualChild<T>(child);
                    if (childItem != null)
                    {
                        return childItem;
                    }
                }
            }
            return null;
        }

        private void CheckBox_Click_1(object sender, RoutedEventArgs e)
        {


            var checkBox = sender as CheckBox;

            ComboBoxItem selectedItem = cmbCaseType.SelectedItem as ComboBoxItem;

            if (selectedItem != null)
            {
                // Check the Tag of the selected item
                switch (selectedItem.Tag.ToString())
                {
                    case "OBJ":
                        cmbSidetype.Items.Clear();
                        cmbSidetype.Items.Add(new ComboBoxItem { Content = "আপত্তিকারী" });
                        cmbSidetype.Items.Add(new ComboBoxItem { Content = "আপত্তি প্রতিপক্ষ" });
                        break;

                    case "APL":
                        cmbSidetype.Items.Clear();
                        cmbSidetype.Items.Add(new ComboBoxItem { Content = "আপিলকারী" });
                        cmbSidetype.Items.Add(new ComboBoxItem { Content = "আপিল প্রতিপক্ষ" });
                        break;
                }
            }

            if (checkBox != null)
            {
                if (checkBox.IsChecked == true)
                {
                    this.gridOwnerInfo.Visibility = Visibility.Visible;
                }
                else
                {
                    this.gridOwnerInfo.Visibility = Visibility.Collapsed;
                }

            }
        }
    }
}
