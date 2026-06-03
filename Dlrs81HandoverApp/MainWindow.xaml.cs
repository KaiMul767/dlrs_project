using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs31Wpfc00;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Dlrs81HandoverApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<RptClasses.ToBeHandOver> ToBeHoList1 = new List<RptClasses.ToBeHandOver>();
        private List<RptClasses.ToBeKhatHandOver> ToBeHoKhatList1 = new List<RptClasses.ToBeKhatHandOver>();
        private uimLisGeneral uc001 = new uimLisGeneral();

        public List<CustomViewClasses.AreaListViewItem> ListAreaInfMainCodeBook { get; set; }
        private string Apptittle = "অনলাইন ভূমি রেকর্ড ও জরিপ ব্যবস্থাপনা পদ্ধতি";


        private uimHandOver uih1 = new uimHandOver();


        private uimLisGeneral uimGen2 = new uimLisGeneral();
        public string AreaManinGroup { get; private set; }

        private class ToBeHandOverSummary
        {
            // slnum, comcod, divnam, zonename, rsnum, unitcod, rsname, rsdesc, zilanam, upzilanam, mouzanam, khtcunt, survyid, survynam
            public int slnum { get; set; }
            public string comcod { get; set; }
            public string divnam { get; set; }
            public string zonename { get; set; }
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string rsname { get; set; }
            public string rsdesc { get; set; }
            public string zilanam { get; set; }
            public string upzilanam { get; set; }
            public string mouzanam { get; set; }
            public int khtcunt { get; set; }
            public string survyid { get; set; }
            public string survynam { get; set; }
            public string fcolcor { get { return (unitcod.Substring(4, 5) == "00000" ? "Maroon" : (unitcod.Substring(6, 3) == "000" ? "Blue" : "Black")); } }
            public string fbold { get { return (unitcod.Substring(6, 3) == "000" ? "Bold" : "Normal"); } }

        }


        public MainWindow()
        {
            InitializeComponent();
        }

        private async void chkGroups_Click(object sender, RoutedEventArgs e)
        {
            await this.FilterSummaryGrid();
        }

        private async Task<bool> FilterSummaryGrid()
        {
            this.dgvKhtList.ItemsSource = null;
            this.ToBeHoKhatList1.Clear();
            this.dgvSum1.ItemsSource = null;
            var ToBeHoList2 = this.ToBeHoList1.CopyList();
            if (this.chkZila.IsChecked == false)
                ToBeHoList2 = ToBeHoList2.FindAll(x => x.unitcod.Substring(4, 5) != "00000").ToList();

            if (this.chkUpaZila.IsChecked == false)
                if (this.chkZila.IsChecked == true)
                    ToBeHoList2 = ToBeHoList2.FindAll(x => x.unitcod.Substring(6, 3) != "000" || x.unitcod.Substring(4, 5) == "00000").ToList();
                else
                    ToBeHoList2 = ToBeHoList2.FindAll(x => x.unitcod.Substring(6, 3) != "000").ToList();

            if (this.chkMouza.IsChecked == false)
                ToBeHoList2 = ToBeHoList2.FindAll(x => x.unitcod.Substring(6, 3) == "000").ToList();

            var ToBeHoList3 = new List<ToBeHandOverSummary>();// ToBeHoList2.CopyList();
            int sl1 = 1;
            foreach (var item in ToBeHoList2)
            {
                var lista = await srvmap.GetNewSurveylist(comcod1: item.comcod, rsnum1: item.rsnum);
                var item1 = new ToBeHandOverSummary()
                {
                    slnum = sl1,
                    comcod = item.comcod,
                    divnam = item.divnam,
                    zonename = item.zonename,
                    rsnum = item.rsnum,
                    unitcod = item.unitcod,
                    rsname = item.rsname,
                    rsdesc = item.rsdesc,
                    zilanam = item.zilanam,
                    upzilanam = item.upzilanam,
                    mouzanam = item.mouzanam,
                    khtcunt = item.khtcunt,
                    survyid = lista[0].pubrsnum,
                    survynam = lista[0].pubrsnam
                };
                ToBeHoList3.Add(item1);
                //item.slnum = sl1;
                //item.divnam = (item.unitcod.Substring(6, 3) == "000" ? "Bold" : "Normal");
                sl1++;
            }

            this.dgvSum1.ItemsSource = ToBeHoList3;
            return await Task.FromResult(true);
        }

        private async void dgvSum1_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (this.dgvSum1.SelectedItem == null)
                return;
            var item1 = (ToBeHandOverSummary)this.dgvSum1.SelectedItem;

            await this.ShowKhatianList(item1);
        }

        private async Task<bool> ShowKhatianList(ToBeHandOverSummary item1)
        {
            string comcod1 = item1.comcod;
            string rsnum1 = item1.rsnum;
            string unitcod1 = item1.unitcod;

            this.dgvKhtList.ItemsSource = null;
            this.ToBeHoKhatList1.Clear();
            this.lblMouzaDesc.Content = "";
            if (unitcod1.Substring(6, 3) == "000")
                return await Task.FromResult(false);

            this.lblMouzaDesc.Content = item1.rsnum + "-" + item1.rsname + " জরিপ, " + item1.zilanam + ", " + item1.upzilanam + ", "
                                        + item1.mouzanam + ", মোট খতিয়ান = " + item1.khtcunt.ToString();

            var pap1 = this.uih1.SetParamSysKhatListTobeTransfer(comcod1, rsnum1, unitcod1);
            string JsonDs1a = await HoAppProcClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.ToBeHoKhatList1 = CustomFunctions.JsonStringToList<RptClasses.ToBeKhatHandOver>(JsonDs1a, "Table");
            this.ToBeHoKhatList1 = this.ToBeHoKhatList1.FindAll(x => x.ownname.Trim().Length > 0).ToList();
            this.dgvKhtList.ItemsSource = this.ToBeHoKhatList1;
            return await Task.FromResult(true);
        }

        private async void btnShowSumList_Click(object sender, RoutedEventArgs e)
        {

            await this.ShowSummaryInfo();
            //this.chkGroups_Click(null, null);
        }

        private async Task<bool> ShowSummaryInfo()
        {
            var pap1 = this.uih1.SetParamSysKhatCountTobeTransfer();
            string JsonDs1a = await HoAppProcClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
                return await Task.FromResult(false);

            this.ToBeHoList1 = CustomFunctions.JsonStringToList<RptClasses.ToBeHandOver>(JsonDs1a, "Table");
            //this.ToBeHoList1 = this.ToBeHoList1.FindAll(x => x.unitcod.Substring(0, 4) == "0807").ToList(); // Temporary for Dinajpur only 
            await this.FilterSummaryGrid();
            return await Task.FromResult(true);
        }
        private void btnShowKhatList_Click(object sender, RoutedEventArgs e)
        {
            this.dgvSum1_MouseDoubleClick(null, null);
        }

        private async void btnUpdateList_Click(object sender, RoutedEventArgs e)
        {
            await this.UpdatePublishedKhatian();

        }

        //public class retval
        //{

        //    //{"responseBody":"{\"message\":\"khatian inserted successfully\",\"status\":200,\"ref_id\":510}"}
        //    public string message { get; set; }
        //    public string status { get; set; }
        //    public string ref_id { get; set; }
        //}

        public class retval
        {
            public bool success { get; set; }
            public int status_code { get; set; }
            public string message { get; set; }
            public int data { get; set; }

        }
        private bool HasNullValues(JObject jsonData)
        {

            return jsonData.Properties().Any(property => property.Value.Type == JTokenType.Null);
        }

        private async Task<bool> UpdatePublishedKhatian()
        {
            try
            {
                var ToBeHoKhatList2 = this.ToBeHoKhatList1
                    .Where(x => x.apicunt == 1 && !x.IsUpdated)
                    .ToList();

                if (!ToBeHoKhatList2.Any())
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("চিহ্নিত খতিয়ান ইতিমধ্যে প্রেরণ করা হয়েছে",
                        this.Apptittle, MessageBoxButton.OK, MessageBoxImage.Information);
                    return false;
                }

                var hoKhatianUpdate = new HoKhatianUpdate();

                // --- Get area info ---
                var pap21 = this.uimGen2.SetParamSysAreaInfCodeBook(
                    CustomBaseInfo.AppComCode, this.AreaManinGroup + "%", "123");

                string JsonDs1af = await WpfProcessClass.GetDlrsAppJsonData(pap21);
                if (string.IsNullOrWhiteSpace(JsonDs1af))
                    return false; // this is before loop, so it's OK to exit

                var areaList = CustomFunctions.JsonStringToList<CustomViewClasses.AreaListViewItem>(
                                   JsonDs1af, "Table") ?? new List<CustomViewClasses.AreaListViewItem>();

                var firstUnit = ToBeHoKhatList2[0].unitcod ?? "";
                var Geocode1 = areaList
                    .FirstOrDefault(x => !string.IsNullOrEmpty(x.unitcod)
                                      && x.unitcod.Length >= 6
                                      && firstUnit.Length >= 6
                                      && x.unitcod.Substring(0, 6) == firstUnit.Substring(0, 6))
                    ?.geocode;

                if (string.IsNullOrWhiteSpace(Geocode1))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("Geocode Missing. Please Try again later",
                        CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                    return false;
                }

                var Geocode = CustomFunctions.UnicodeNumBan2Eng(Geocode1);
                var divcode = Geocode.Length >= 2 ? Geocode.Substring(0, 2) : "";
                var discode = Geocode.Length >= 4 ? Geocode.Substring(2, 2) : "";
                var upzilacode = Geocode.Length >= 6 ? Geocode.Substring(4, 2) : "";

                // --- Process khatians ---
                for (int n1 = 1; n1 <= 5; n1++)
                {
                    foreach (var item in ToBeHoKhatList2)
                    {
                        if (item.IsUpdated)
                            continue;

                        try
                        {
                            var pap1 = this.uih1.SetParamSysIndividualKhatInfo(
                                item.comcod, item.rsnum, item.unitcod, item.khtnum);

                            string JsonDs1a = await HoAppProcClass.GetDlrsAppJsonData(pap1);
                            if (string.IsNullOrWhiteSpace(JsonDs1a))
                            {
                                item.status1 = "Blocked";
                                item.status2 = "Empty response";
                                item.status3 = "Not processed";
                                continue; // ⬅️ not return
                            }

                            // --- Validate dataset ---
                            DataSet ds1 = JsonConvert.DeserializeObject<DataSet>(JsonDs1a);
                            if (ds1 == null || ds1.Tables.Count < 3
                                || ds1.Tables[0].Rows.Count == 0
                                || ds1.Tables[1].Rows.Count == 0
                                || ds1.Tables[2].Rows.Count == 0)
                            {
                                item.status1 = "Blocked";
                                item.status2 = "Record missing";
                                item.status3 = "Not processed";
                                continue;
                            }

                            // --- Null check ---
                            JObject jsonData = JObject.Parse(JsonDs1a);
                            if (this.HasNullValues(jsonData))
                            {
                                item.status1 = "Blocked";
                                item.status2 = "Data missing";
                                item.status3 = "Not processed";
                                continue;
                            }

                            // --- Update ho khatian ---
                            var khatianUpdateResponse = await hoKhatianUpdate.UpdateKhatianInfo(
                                JsonDs1a, Geocode, divcode, discode, upzilacode);

                            string retval1 = khatianUpdateResponse.ResponseBody;
                            if (string.IsNullOrWhiteSpace(retval1))
                            {
                                item.status1 = "Blocked";
                                item.status2 = "API empty";
                                item.status3 = "Not processed";
                                continue;
                            }

                            var responseOuter = JsonConvert.DeserializeObject<retval>(retval1);
                            if (responseOuter == null)
                            {
                                item.status1 = "Blocked";
                                item.status2 = "Invalid API response";
                                item.status3 = "Not processed";
                                continue;
                            }

                            var result2 = new retval
                            {
                                data = responseOuter.data,
                                status_code = responseOuter.status_code,
                                message = responseOuter.message?.ToString()
                            };

                            var pap2 = this.uih1.SetParamSysUpdateKhatStatusInfo(
                                item.comcod,
                                item.rsnum,
                                item.unitcod,
                                item.khtnum,
                                result2.data.ToString() ?? "",
                                result2.status_code.ToString() ?? "",
                                result2.message ?? "",
                                Geocode,
                                khatianUpdateResponse.Pubrsnum1,
                                khatianUpdateResponse.Pubrsnam1
                            );

                            string JsonDs2a = await HoAppProcClass.GetDlrsAppJsonData(pap2);
                            if (string.IsNullOrWhiteSpace(JsonDs2a))
                            {
                                item.status1 = "Blocked";
                                item.status2 = "Update status failed";
                                item.status3 = "Not processed";
                                continue;
                            }

                            // --- Success ---
                            item.apicunt = 1;
                            item.status1 = result2.data.ToString();
                            item.status2 = result2.message;
                            item.status3 = result2.status_code.ToString();
                            item.IsUpdated = true;

                            this.dgvKhtList.ScrollIntoView(this.dgvKhtList.Items[item.slnum - 1]);
                        }
                        catch (Exception exItem)
                        {
                            // 🔴 Only this khatian fails, not the loop
                            item.status1 = "Blocked";
                            item.status2 = "Exception";
                            item.status3 = exItem.Message;
                            continue;
                        }
                    }

                    this.dgvKhtList.Items.Refresh();

                    if (ToBeHoKhatList2.All(x => x.IsUpdated))
                        break;
                }
            }
            catch (Exception exp)
            {
                // This is only a last fallback
                Xceed.Wpf.Toolkit.MessageBox.Show("KhatHandOver-01: " + exp.Message,
                    CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
            }

            return true;
        }




        private void chkdgvKhtList1_Click(object sender, RoutedEventArgs e)
        {
            CheckBox chk1 = sender as CheckBox;
            int cnt1 = (chk1.IsChecked == true ? 1 : 0);

            foreach (var item in this.ToBeHoKhatList1)
                item.apicunt = cnt1;

            this.dgvKhtList.Items.Refresh();// .ItemsSource = this.ToBeHoKhatList1;
        }
    }
}