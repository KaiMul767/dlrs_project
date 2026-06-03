using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs31Wpfc00;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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

namespace Dlrs36Wpc05Case3031.AppGeneral
{
    /// <summary>
    /// Interaction logic for ucAppGeneral101.xaml
    /// </summary>
    public partial class ucAppGeneral101 : UserControl
    {
        private List<CustomClasses.PublicUserInfo> pubusrlist1 = new List<CustomClasses.PublicUserInfo>();
        private uimLscCase3031 uimLsc1 = new uimLscCase3031();
        public ucAppGeneral101()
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
            if (DesignerProperties.GetIsInDesignMode(this))
                return;
        }

        private async void btnAddPublscUser_Click(object sender, RoutedEventArgs e)
        {
            await AddEditPublscUser("NEWID");
        }

        private async Task<bool> AddEditPublscUser(string pubusrid1 = "NEWID")
        {
            var usr1a = new CustomClasses.PublicUserInfo()
            {
                pubusrid = (pubusrid1 == "NEWID" ? "000000000000" : pubusrid1),
                usrname = "SULTANA KAMAL",
                usrnid = "555522223333",
                usrphone = "015552225556",
                usrpwd = "AAASSECFRFFF",
                usrcaptcha = "785142A56",
                usrmsgotp = "253654",
                usrrmrk = "TEST ENTRY",
                rowid = 0,
                rowtime = DateTime.Now
            };

            var lst1 = new List<CustomClasses.PublicUserInfo>();
            lst1.Add(usr1a);

            var tbl1 = CustomFunctions.ListToDataTable(lst1);
            tbl1.TableName = "tbl1";

            DataSet ds1 = new DataSet("ds1");
            ds1.Tables.Add(tbl1);
            {
                //DataTable tbl1 = new DataTable("tbl1");
                //tbl1.Columns.Add("pubusrid", typeof(string));
                //tbl1.Columns.Add("usrname", typeof(string));
                //tbl1.Columns.Add("usrnid", typeof(string));
                //tbl1.Columns.Add("usrphone", typeof(string));
                //tbl1.Columns.Add("usrpwd", typeof(string));
                //tbl1.Columns.Add("usrcaptcha", typeof(string));
                //tbl1.Columns.Add("usrmsgotp", typeof(string));
                //tbl1.Columns.Add("usrrmrk", typeof(string));
                //tbl1.Rows.Add(new object[] { usr1a });


                //foreach (AppReportClasses.RptKhatianList1 item in _khatList1)
                //{
                //    DataRow dr1 = tbl1.NewRow();
                //    dr1["kn"] = item.khtnum.Trim();
                //    tbl1.Rows.Add(dr1);
                //}
                //ds1.Tables.Add(tbl1);
                //return ds1;
            }

            var pap1 = this.uimLsc1.SetParamLscUpdatePublicUser(CompCode: "0000", pubusrid1a: pubusrid1, pubusrds1a: ds1);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return await Task.FromResult(false);
            }
            this.pubusrlist1 = CustomFunctions.JsonStringToList<CustomClasses.PublicUserInfo>(JsonDs1a, "Table");
            this.dgv1.ItemsSource = this.pubusrlist1;
            return await Task.FromResult(true);
        }

        private async void btnEditPublscUser_Click(object sender, RoutedEventArgs e)
        {
            string pubusrid1a = (this.txtPubUsrId.Text.Trim().Length == 12 ? this.txtPubUsrId.Text.Trim() : "XXXXXXXXXXXX");

            await AddEditPublscUser(pubusrid1a);
        }
    }
}
