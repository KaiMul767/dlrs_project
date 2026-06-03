using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs25WebApp;
using Dlrs25WebApp.Controllers;
using Dlrs31Wpfc00;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Net.Http;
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
using System.Xml.Linq;
using System.Xml.Serialization;
using static Dlrs00EntityLib.CustomClasses;

namespace DlrsManualEchallanv2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public FastObservableCollection<PaidTransactionInfo> PaidTransactions { get; set; } = new FastObservableCollection<PaidTransactionInfo>();
        public MainWindow()
        {
            InitializeComponent();
        }



        private async void btnUpdateList_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedItems = PaidTransactions.ToList();
                if (!selectedItems.Any())
                {
                    MessageBox.Show("কোনো লেনদেন নির্বাচন করা হয়নি।", "সতর্কতা", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string baseUrl = "https://ekpay.gov.bd/";
                string token = await GetTokenAsync();
                if (string.IsNullOrEmpty(token))
                {
                    MessageBox.Show("টোকেন আহরণে ব্যর্থ।", "ত্রুটি", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
              
                int successCount = 0, failCount = 0;
                int totalCount = selectedItems.Count; // মোট লেনদেন সংখ্যা

                foreach (var request in selectedItems)
                {
                  
                    string tranid = request.TRNID;
                    string amount = request.EkpayIpn?.trnx_amt.ToString() ?? "0";

                    uimLisLandInfo uimLinf1 = new uimLisLandInfo();
                    var pap1 = uimLinf1.GenerateChlrninfo(tranid);
                    string json = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                    var jObject = JObject.Parse(json);
                    var firstItem = jObject["Table"]?.FirstOrDefault();
                    string chlReqId = firstItem?["chlreqid"]?.ToString();

                    var challanPayload = new
                    {
                        REQUEST_ID = chlReqId,
                        REF_NO = tranid,
                        TRAN_DATE = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                        APPLICANT_NAME = request.Customer?.Name ?? "N/A",
                        REFERENCE_NAME = "KHATSALES",
                        MOBILE_NO = request.Customer?.Phone ?? "N/A",
                        ADDRESS = request.Customer?.Email ?? "N/A",
                        PURPOSE = "GENERAL",
                        TRANAMOUNT = amount,
                        PAY_TRXID = request.EKTRNID,
                        CREDIT_INFO = new[] { new { SLNO = 1, CREDIT_ACCOUNT = "1-4637-0001-1221", AMOUNT = amount } }
                    };

                    HttpResponseMessage response = await SendChallanRequestAsync(baseUrl, token, challanPayload);

                    if (!response.IsSuccessStatusCode && response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        token = await GetTokenAsync();
                        response = await SendChallanRequestAsync(baseUrl, token, challanPayload);
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        string result = await response.Content.ReadAsStringAsync();
                        var chalanres = JsonConvert.DeserializeObject<ChallanresPonse01>(result);
                        if (chalanres != null)
                        {
                            request.ChallanStatus = chalanres.STATUS;
                            request.ChallanMessage = chalanres.MESSAGE;
                            request.ChallanNo=chalanres.REQUEST_ID;
                  


                            if (chalanres.STATUS == "200")
                                successCount++;
                            else
                                failCount++;

                            if (chalanres.STATUS == "200")
                            {
                                var pap3 = uimLinf1.SaveParamChallanRes01(chalanres, tranid);
                                string jsonds1a = await WpfProcessClass.GetDlrsAppJsonData(pap3);
                            }
                        }
                    }
                    else
                    {
                        request.ChallanStatus = response.StatusCode.ToString();
                        request.ChallanMessage = "চ্যালান পাঠাতে ব্যর্থ";
                        failCount++;
                    }

                    dgvSum1.Items.Refresh(); // লাইভ আপডেট দেখানোর জন্য
                }

                lblchallaninfo.Content = $"মোট লেনদেন: {totalCount} | " +
                                         $"সফল চ্যালান: {successCount} | " +
                                         $"ব্যর্থ চ্যালান: {failCount}";

                if (failCount > 0)
                    lblchallaninfo.Background = Brushes.LightCoral;
                else
                    lblchallaninfo.Background = Brushes.LightGreen;

            }
            catch (Exception ex)
            {
                MessageBox.Show("ত্রুটি ঘটেছে: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }




        private async Task<HttpResponseMessage> SendChallanRequestAsync(string baseUrl, string token, object payload)
        {
            using var client = new HttpClient { BaseAddress = new Uri(baseUrl) };
            client.DefaultRequestHeaders.Remove("Authorization");
            client.DefaultRequestHeaders.Add("Authorization", token);
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

            return await client.PostAsync("echallan/api/challan/create", content);
        }
        private async Task<string> GetTokenAsync()
        {
            string baseUrl = "https://ekpay.gov.bd/";
            string username = "dlrs_challan";
            string key = "xN2!qzO#";

            using var client = new HttpClient { BaseAddress = new Uri(baseUrl) };
            var tokenRequest = new { username, key };
            var content = new StringContent(JsonConvert.SerializeObject(tokenRequest), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await client.PostAsync("echallan/api/authenticate", content);
            if (!response.IsSuccessStatusCode)
                return null;

            var responseContent = await response.Content.ReadAsStringAsync();
            dynamic tokenResult = JsonConvert.DeserializeObject(responseContent);

            if ((string)tokenResult.msg_code != "2000")
                return null;

            return (string)tokenResult.jwt_token;
        }

     



        XElement RemoveAllNamespaces(XElement xml)
        {
            return new XElement(xml.Name.LocalName,
                xml.HasElements
                    ? xml.Elements().Select(e => RemoveAllNamespaces(e))
                    : (object?)xml.Value
            );
        }

        private T DeserializeXml<T>(string xml) where T : class
        {
            try
            {
                var serializer = new XmlSerializer(typeof(T));
                using var reader = new StringReader(xml);
                return serializer.Deserialize(reader) as T;
            }
            catch
            {
                return null;
            }
        }

        private async Task<bool> FetchAndParsePaidTransactionsAsync()
        {
            try
            {
                loaderOverlay.Visibility = Visibility.Visible; // Loader দেখান
                PaidTransactions.Clear();

                var uimLinf1 = new uimLisLandInfo();
                var pap1 = uimLinf1.SetParamforgetTransInfo("0000");
                string json = await WebProcessClass.GetDlrsAppJsonData(pap1);

                if (string.IsNullOrWhiteSpace(json)) return false;

                var root = JObject.Parse(json);
                var tableArray = root["Table"] as JArray;
                if (tableArray == null) return false;

                var topTransactions = tableArray.Take(1000).ToList();
                var transactions = await Task.Run(() =>
                {
                    var list = new List<PaidTransactionInfo>();
                    int serial = 1; // ক্রমিক সংখ্যা শুরু

                    foreach (var item in topTransactions)
                    {
                        var transaction = new PaidTransactionInfo
                        {
                            SerialNo = serial++, // এখানে ক্রমিক সংখ্যা অ্যাসাইন
                            TRNID = item["TRNID"]?.ToString(),
                            EKTRNID = item["EKTRNID"]?.ToString(),
                            AMMOUNT = item["AMMOUNT"]?.ToString(),
                            TRNSTAT = item["TRNSTAT"]?.ToString(),
                            ROWTIME = DateTime.TryParse(item["ROWTIME"]?.ToString(), out var dt) ? dt : default,
                            Customer = new CustomerInfo(),
                            KhatianList = new List<KhatianInfo>()
                        };

                        // CUSTINF
                        string custinfXml = item["CUSTINF"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(custinfXml))
                        {
                            var xdoc = XDocument.Parse(custinfXml);

                            transaction.KhatianList.AddRange(
                                xdoc.Descendants("tbl1").Select(x => new KhatianInfo
                                {
                                    UnitCode = x.Element("unitcod")?.Value,
                                    KhatianNo = x.Element("khtnum")?.Value,
                                    ComCod = x.Element("comcod")?.Value,
                                    RsNum = x.Element("rsnum")?.Value,
                                    Mouza = x.Element("mouza")?.Value,
                                    Owner = x.Element("owner")?.Value,
                                    Division = x.Element("division")?.Value,
                                    District = x.Element("district")?.Value,
                                    Upazila = x.Element("upazila")?.Value,
                                    Survey = x.Element("survey")?.Value
                                }));

                            var cust = xdoc.Descendants("tbl2").FirstOrDefault();
                            if (cust != null)
                            {
                                transaction.Customer = new CustomerInfo
                                {
                                    Name = cust.Element("cust_name")?.Value,
                                    Email = cust.Element("cust_email")?.Value,
                                    Phone = cust.Element("cust_phone")?.Value,
                                    NID = cust.Element("cust_nid")?.Value,
                                    DOB = cust.Element("cust_dob")?.Value
                                };
                            }
                        }

                        // EKPAYINIRES
                        string ekpayIniXml = item["EKPAYINIRES"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(ekpayIniXml))
                            transaction.EkpayIni = DeserializeXml<EkpayIniResponse>(ekpayIniXml);

                        // EKPAYIPNREQ
                        string ekpayIpnXml = item["EKPAYIPNREQ"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(ekpayIpnXml))
                        {
                            var xdoc = XDocument.Parse(ekpayIpnXml);
                            var tbl1 = xdoc.Root?.Element("tbl1");
                            if (tbl1 != null)
                            {
                                using var reader = tbl1.CreateReader();
                                var serializer = new XmlSerializer(typeof(EkpayIpnRequest), new XmlRootAttribute("tbl1"));
                                transaction.EkpayIpn = (EkpayIpnRequest)serializer.Deserialize(reader);
                            }
                        }

                        // DLRSIPNRES
                        string dlrsIpnXml = item["DLRSIPNRES"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(dlrsIpnXml))
                            transaction.DlrsIpn = DeserializeXml<DlrsIpnResponse>(dlrsIpnXml);

                        list.Add(transaction);
                    }

                    return list;
                });

                PaidTransactions.Clear();
                PaidTransactions.AddRange(transactions);
                this.dgvSum1.ItemsSource = PaidTransactions;

                return true;
            }
            catch (Exception ex)
            {
                // Optional: log or show ex.Message
                return false;
            }
            finally
            {
                loaderOverlay.Visibility = Visibility.Collapsed; // Loader লুকান
            }

        }

  
        private async void btnShowSumList_Click(object sender, RoutedEventArgs e)
        {
            bool status = await FetchAndParsePaidTransactionsAsync();
        }
    }
}