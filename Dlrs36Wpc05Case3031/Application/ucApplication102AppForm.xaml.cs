using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs14RptCaseLib.CaseInfo;
using Dlrs31Wpfc00;
using Dlrs31Wpfc00.UserControls;
using Microsoft.Reporting.WinForms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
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
using Xceed.Wpf.Toolkit;

namespace Dlrs36Wpc05Case3031.Application
{
    /// <summary>
    /// Interaction logic for ucApplication102AppForm.xaml
    /// </summary>
    public partial class ucApplication102AppForm : UserControl
    {

        private const string ApiBaseUrl = "https://spg.sblesheba.com:6314";
        private const string Authorization = "Basic ZHVVc2VyMjAxNDE6ZHVVc2VyUGF5bWVudDIwMTQ=";



        public string AppComCode1 = "0000"; // "4105"
        public string RsNum1 = "000000";  //"201901";
        public string RsName1 = "বিডিএস-111";//"বিডিএস";
        public string UnitCode1 = "000000000";// "010508125";
        private string lscAplId;
        private string rsnum;
        private string comcod;
        private string unitcod;
        private string CurDag;
        public string shetnum1;
        //public string shetnum2;
        private string plotnum1;
        //private string kthnum1;
        private const int _callbackPort = 9090;



        private HttpListener _httpListener;
        private bool FrmInitialized = false;

        private List<CustomClasses.lsc_apply00> ApplicationList00 = new List<CustomClasses.lsc_apply00>();
        public List<CustomClasses.lsc_apply01> ListApply01Applicant = new List<CustomClasses.lsc_apply01>();
        public List<CustomClasses.lsc_apply01> ListApply01Opponent = new List<CustomClasses.lsc_apply01>();
        public List<CustomClasses.Transaction> Transaction = new List<CustomClasses.Transaction>();
        private static readonly Regex BanglaRegex = new Regex(@"^[\u0980-\u09FF]+$");


        private ObservableCollection<CustomReportClasses.RptKhtSearch01a> KhatianInfoList1 = new ObservableCollection<CustomReportClasses.RptKhtSearch01a>();
        private ObservableCollection<CustomReportClasses.RptKhtSearch01c> KhatianInfoList2 = new ObservableCollection<CustomReportClasses.RptKhtSearch01c>();
        private uimLisLandInfo uimLinf1 = new uimLisLandInfo();
        private uimLscCase3031 uimLsc1 = new uimLscCase3031();
        private ucApplication101 parentControl;

        List<CustomClasses.ReportCaseApplication> reportCaseApplications = new List<CustomClasses.ReportCaseApplication>();
        List<CustomClasses.PublicUserInfo> Reguserinf = new List<CustomClasses.PublicUserInfo>();
        List<CustomClasses.PublicUserInfo> matchingUsers = new List<CustomClasses.PublicUserInfo>();

        private static readonly Regex NumberRegex = new Regex(@"^[\d০-৯.,]+$");




        public ucApplication102AppForm()
        {
            InitializeComponent();
            this.Loaded += UcApplication102AppForm_Loaded;
        }

        private void UserControl_Initialized(object sender, EventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;
        }
        private void UcApplication102AppForm_Loaded(object sender, RoutedEventArgs e)
        {
            parentControl = FindParentControl<ucApplication101>(this);
            if (parentControl == null)
            {
                //ShowErrorMessage("Parent Control Not Found", "ucApplication101 parent control was not found. Some functionalities may not work correctly.");
                return;
            }
        }
        private T FindParentControl<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parentObject = VisualTreeHelper.GetParent(child);

            if (parentObject == null) return null;

            T parent = parentObject as T;
            if (parent != null)
                return parent;
            else
                return FindParentControl<T>(parentObject);
        }



        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DesignerProperties.GetIsInDesignMode(this))
                return;
            if (!this.FrmInitialized)
            {
                this.FrmInitialized = true;
                this.dgvApplicant.ItemsSource = this.ListApply01Applicant;
                this.dgvOpponent.ItemsSource = this.ListApply01Opponent;
            }
        }
        public async Task<bool> ClearScreenContents()
        {
            this.txtApplicationNum.Text = string.Empty;
            this.txtApplicationNum.Uid = string.Empty;
            //this.spltblk.Text =string.Empty;

            this.autoBdsDpKhatianSearch.Text = string.Empty;
            this.autoBdsDpKhatianSearch.Uid = string.Empty;
            this.autoSideTypeSearch.Text = string.Empty;
            this.txtApplicationNum.Uid = string.Empty;
            this.dtpApplyDate1.Value = DateTime.Today;
            this.dtpApplyDate1.IsEnabled = true;

            this.txtApplicationRef.Text = string.Empty;
            this.txtApplicationRef.Uid = string.Empty;
            this.txtApplicationGrNo.Text = string.Empty;
            this.txtApplicationGrNo.Uid = string.Empty;
            this.txtApplicationCrNo.Text = string.Empty;
            this.txtApplicationCrNo.Uid = string.Empty;
            this.txtApplicationCrNote.Text = string.Empty;


            this.dgvApplicant.ItemsSource = null;
            this.dgvOpponent.ItemsSource = null;
            this.ListApply01Applicant.Clear();
            this.ListApply01Opponent.Clear();
            this.txtDesiredLandArea.Text = string.Empty;
            this.txtSurveyLandArea.Text = string.Empty;
            this.txtClaimedLandArea.Text = string.Empty;

            this.cmbOwnerSource.SelectedIndex = 0;
            this.txtLandOwnershipDesc.Text = string.Empty;
            this.txtCauoseOfCase.Text = string.Empty;
            this.txtApplicationUserId.Text = string.Empty;
            this.txtApplicationUserName.Text = string.Empty;
            //this.txtApplicationCourtFee.Text = string.Empty;
            this.dtpApplicationFeePayDate.Value = DateTime.Today;
            this.txtApplicationNid.Text = string.Empty;

            this.chkAppApproved.IsChecked = false;
            this.chkAppApproved.Uid = "000000000000";// CustomBaseInfo.SignedInUserList[0].rescode;

            return await Task.FromResult(true);
        }

        private void dgvApplicant_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvApplicant.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvApplicant.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }
        private void dgvApplicant_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.dgvOwner_MouseDoubleClick(this.dgvApplicant, null);
        }
        private void dgvOpponent_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Space)
                this.dgvOwner_MouseDoubleClick(this.dgvOpponent, null);
        }
        private void dgvOpponent_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    this.dgvOpponent.CommitEdit(DataGridEditingUnit.Cell, false);
                    this.dgvOpponent.CommitEdit(DataGridEditingUnit.Row, false);
                    e.Handled = true;
                    break;
                default:
                    break;
            }
        }

        private async void btnAddUpdateOwner_Click(object sender, RoutedEventArgs e)
        {
            string btnName1 = ((System.Windows.Controls.Button)sender).Name;
            switch (btnName1)
            {
                case "btnNewOwner":
                    await this.ClearOwnerContent();
                    break;
                case "btnAddOwner":
                    if (FormValid())
                    {
                        await this.AddEditOwnerContent("ADD");
                    }

                    break;
                case "btnEditOwner":
                    if (FormValid())
                    {
                        await this.AddEditOwnerContent("EDIT");
                    }
                    break;
                case "btnCloseOwner":
                    await this.CloseOwnerContent();
                    break;
            }
        }

        private bool FormValid()
        {
            if (string.IsNullOrEmpty(txtPrsName.Text))
            {
                txtBoxRedAlert(txtPrsName);
                Xceed.Wpf.Toolkit.MessageBox.Show("আপত্তিকারীর নাম আবশ্যক !", "সতর্কবার্তা ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrEmpty(txtPrsFather.Text))
            {
                txtBoxRedAlert(txtPrsFather);
                Xceed.Wpf.Toolkit.MessageBox.Show("পিতার নাম আবশ্যক !", "সতর্কবার্তা ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrEmpty(txtPrsPhone.Text))
            {
                txtBoxRedAlert(txtPrsPhone);
                Xceed.Wpf.Toolkit.MessageBox.Show("মোবাইল নাম্বার নাম্বার আবশ্যক !", "সতর্কবার্তা ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!Regex.IsMatch(txtPrsPhone.Text, @"^\d{11}$"))
            {
                txtBoxRedAlert(txtPrsPhone);
                Xceed.Wpf.Toolkit.MessageBox.Show("১১ ডিজিটের মোবাইল নাম্বার দিন", "সতর্কবার্তা ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (this.nidchBox.IsChecked == true)
            {
                if (string.IsNullOrEmpty(this.txtPrsBirthReg.Text))
                {
                    txtBoxRedAlert(this.txtPrsBirthReg);
                    Xceed.Wpf.Toolkit.MessageBox.Show("জন্মনিবন্ধন নাম্বার আবশ্যক !", "সতর্কবার্তা ", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }


            }
            else
            {
                if (string.IsNullOrEmpty(this.txtPrsNidNum.Text))
                {
                    txtBoxRedAlert(txtPrsNidNum);
                    Xceed.Wpf.Toolkit.MessageBox.Show("জাতীয় পরিচয়পত্র নাম্বার আবশ্যক !", "সতর্কবার্তা ", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (!Regex.IsMatch(txtPrsNidNum.Text, @"^\d{10}$|^\d{13}$|^\d{17}$"))
                {
                    txtBoxRedAlert(txtPrsNidNum);
                    Xceed.Wpf.Toolkit.MessageBox.Show("জাতীয় পরিচয়পত্র নাম্বার ১০, ১৩ অথবা ১৭ ডিজিটের দিন", "সতর্কবার্তা ", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
            }


            if (string.IsNullOrEmpty(txtPrsAddress.Text))
            {
                txtBoxRedAlert(txtPrsAddress);
                Xceed.Wpf.Toolkit.MessageBox.Show("ঠিকানা আবশ্যক !", "সতর্কবার্তা ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }


            ResetBorders();
            return true;
        }
        public void txtBoxRedAlert(WatermarkTextBox textBox)
        {
            textBox.BorderBrush = Brushes.Red;
            textBox.Focus();
        }
        private void ResetBorders()
        {
            txtPrsName.BorderBrush = Brushes.Gray;
            txtPrsFather.BorderBrush = Brushes.Gray;
            txtPrsPhone.BorderBrush = Brushes.Gray;
            txtPrsNidNum.BorderBrush = Brushes.Gray;
            txtPrsAddress.BorderBrush = Brushes.Gray;
        }

        private async Task<bool> ClearOwnerContent()
        {
            this.txtkhtnum.Text = string.Empty;
            this.txtbOwnerInfoSlno.Text = string.Empty;
            this.txtPrsName.Text = string.Empty;
            this.txtPrsNidNum.Text = string.Empty;
            this.txtPrsBirthReg.Text = string.Empty;
            this.txtPrsPhone.Text = string.Empty;
            this.txtPrsEmail.Text = string.Empty;
            this.txtPrsFather.Text = string.Empty;
            this.txtPrsMother.Text = string.Empty;
            this.txtPrsspouse.Text = string.Empty;
            this.txtPrsAddress.Text = string.Empty;
            this.txtkhtshare.Text = string.Empty;
            this.txtsrvland.Text = string.Empty;
            this.txtownershare.Text = string.Empty;
            this.txttpltarea.Text = string.Empty;
            this.kplot.Text = string.Empty;


            return await Task.FromResult(true);
        }
        private async Task<bool> AddEditOwnerContent(string AddEdit = "ADD")
        {
            DataGrid dgv1 = null;
            string dgvName1 = this.txtbOwnerInfoSlno.Uid;
            if (dgvName1 == "dgvApplicant")
                dgv1 = this.dgvApplicant;


            if (AddEdit == "ADD")
            {
                var itemList1 = dgv1.Items.Cast<CustomClasses.lsc_apply01>().ToList();
                itemList1.Add(new CustomClasses.lsc_apply01()
                {
                    lscapplid = "",
                    reptsl = itemList1.Count + 1,
                    rowid = 0,
                    sidetype = this.txtbCaseType.Text.Trim() + (dgvName1 == "dgvApplicant" ? "কারী" : " প্রতিপক্ষ"),
                    khtnum = this.txtkhtnum.Text.Trim(),
                    prsname = this.txtPrsName.Text.Trim(),
                    prsnidnum = "",
                    prsbirth = "",
                    ownershare = "",
                    prsfather = this.txtPrsFather.Text.Trim(),
                    srvland = "",
                    khtshare = this.txtkhtshare.Text.Trim(),
                    tpltarea = "",
                    sharedplt = "",
                    prsphone = this.txtPrsPhone.Text.Trim(),
                    email = "",
                    prsspouse = "",
                    prsmother = "",
                    prsaddress = ""

                });

                if (dgvName1 == "dgvApplicant")
                    this.ListApply01Applicant = itemList1;


                dgv1.ItemsSource = itemList1;
                dgv1.SelectedIndex = itemList1.Count - 1;
            }
            if (dgv1.SelectedItem == null)
                return await Task.FromResult(false);
            var item1 = (CustomClasses.lsc_apply01)dgv1.SelectedItem;

            item1.prsname = this.txtPrsName.Text?.Trim() ?? string.Empty;
            item1.prsnidnum = this.txtPrsNidNum.Text?.Trim() ?? string.Empty;
            item1.prsbirth = this.txtPrsBirthReg.Text?.Trim() ?? string.Empty;
            item1.prsphone = this.txtPrsPhone.Text?.Trim() ?? string.Empty;
            item1.email = this.txtPrsEmail.Text?.Trim() ?? string.Empty;
            item1.prsfather = this.txtPrsFather.Text?.Trim() ?? string.Empty;
            item1.prsmother = this.txtPrsMother.Text?.Trim() ?? string.Empty;
            item1.khtshare = this.txtkhtshare.Text?.Trim() ?? string.Empty;
            item1.srvland = this.txtsrvland.Text?.Trim() ?? string.Empty;
            item1.prsspouse = this.txtPrsspouse.Text?.Trim() ?? string.Empty;
            item1.ownershare = this.txtownershare.Text?.Trim() ?? string.Empty;
            item1.tpltarea = this.txttpltarea.Text?.Trim() ?? string.Empty;
            item1.prsaddress = this.txtPrsAddress.Text?.Trim() ?? string.Empty;
            item1.sharedplt = this.kplot.Text?.Trim() ?? string.Empty;
            dgv1.Items.Refresh();
            dgv1.ScrollIntoView(item1);
            await ShowGridOwnerInformation(dgvName1);
            await ClearOwnerContent();
            return await Task.FromResult(true);
        }
        private async Task<bool> CloseOwnerContent()
        {

            this.gridOwnerInfo.Visibility = Visibility.Collapsed;
            this.dgvApplicant.IsEnabled = true;
            this.dgvOpponent.IsEnabled = true;
            return await Task.FromResult(false);
        }
        private async void dgvOwner_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var dgvName1 = ((DataGrid)sender).Name;
            await ShowGridOwnerInformation(dgvName1);
        }
        private async void btnOwnerInfo_Click(object sender, RoutedEventArgs e)
        {
            var dgvName1 = ((System.Windows.Controls.Button)sender).Uid;
            await ShowGridOwnerInformation(dgvName1);
        }
        private async Task<bool> ShowGridOwnerInformation(string dgvName1)
        {
            await this.ClearOwnerContent();
            DataGrid dgv1 = null;
            this.txtbOwnerInfoSlno.Uid = dgvName1;
            this.stkpCaseTypeAppati.Visibility = Visibility.Collapsed;
            this.stkpCaseTypeAppeal.Visibility = Visibility.Collapsed;
            this.dgvApplicant.IsEnabled = true;
            this.dgvOpponent.IsEnabled = true;
            if (dgvName1 == "dgvApplicant")
            {
                this.stkpCaseTypeAppati.Visibility = Visibility.Visible;
                this.dgvOpponent.IsEnabled = false;
                dgv1 = this.dgvApplicant;
            }

            this.gridOwnerInfo.Visibility = Visibility.Visible;
            if (dgv1.SelectedItem == null)
                return await Task.FromResult(false);

            var item1 = (CustomClasses.lsc_apply01)dgv1.SelectedItem;

            this.txtbOwnerInfoSlno.Text = item1.reptsl.ToString() + ")";
            this.txtPrsName.Text = item1.prsname;
            this.txtPrsNidNum.Text = item1.prsnidnum;
            this.txtPrsBirthReg.Text = item1.prsbirth;
            this.txtPrsPhone.Text = item1.prsphone;
            this.txtPrsEmail.Text = item1.email;
            this.txtPrsFather.Text = item1.prsfather;
            this.txtPrsMother.Text = item1.prsmother;
            this.txtPrsspouse.Text = item1.prsspouse;
            this.txtPrsAddress.Text = item1.prsaddress;
            this.txtkhtnum.Text = item1.khtnum;
            this.txttpltarea.Text = item1.tpltarea;
            this.txtkhtshare.Text = item1.khtshare;
            this.txtsrvland.Text = item1.srvland;
            this.txtownershare.Text = item1.ownershare;
            this.kplot.Text = item1.sharedplt;
            return await Task.FromResult(true);
        }
        private void ProcessPersons(ItemCollection items, List<CustomClasses.lsc_apply01> personList, string lscapplid, string sideType)
        {
            foreach (var item in items)
            {
                var reportCaseApplication = item as CustomClasses.ReportCaseApplication;
                if (reportCaseApplication == null) continue;

                var person = new CustomClasses.lsc_apply01
                {
                    lscapplid = lscapplid,
                    sidetype = sideType,
                    reptsl = reportCaseApplication.reptsl,
                    khtnum = reportCaseApplication.khtnum ?? "",
                    prsname = reportCaseApplication.prsname ?? "",
                    prsfather = reportCaseApplication.prsfather ?? "",
                    prsmother = reportCaseApplication.prsmother ?? "",
                    prsspouse = reportCaseApplication.prsspouse ?? "",
                    ownershare = reportCaseApplication.ownershare ?? "",
                    tpltarea = reportCaseApplication.tpltarea ?? "",

                    srvland = reportCaseApplication.srvland ?? "",
                    prsphone = reportCaseApplication.prsphone ?? "",
                    email = reportCaseApplication.email ?? "",
                    prsnidnum = reportCaseApplication.prsnidnum ?? "",
                    prsbirth = reportCaseApplication.prsbirth ?? "",
                    prsaddress = reportCaseApplication.prsaddress ?? "Address not provided",
                    khtshare = reportCaseApplication.khtshare ?? "",
                    sharedplt = reportCaseApplication.sharedplt ?? "",
                    rowid = 0
                };

                personList.Add(person);
            }
        }



        private async void PaymentBtn_Click(object sender, RoutedEventArgs e)
        {
            // Input validation code (unchanged from original)
            if (!string.IsNullOrEmpty(txtApplicationNid.Text) && !Regex.IsMatch(txtApplicationNid.Text, "^(\\d{10}|\\d{13}|\\d{17})$"))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("জাতীয় পরিচয় পত্র নম্বর অবশ্যই ১০, ১৩ অথবা ১৭ সংখ্যার হতে হবে।", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dgvApplicant.Items.Count == 0 || dgvOpponent.Items.Count == 0)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক বাদী-বিবাদী নির্বাচন করুন ", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dgvOpponent.Items.OfType<CustomClasses.lsc_apply01>().Any(item => string.IsNullOrEmpty(item.khtnum)))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("বিবাদীর খতিয়ান পাওয়া যায়নি ", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtDesiredLandArea.Text) || string.IsNullOrEmpty(txtSurveyLandArea.Text))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক প্রাপ্ত এবং পাপ্য জমির পরিমান উল্লেখ করুন ", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtApplicationUserId.Text))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক নিবন্ধন তথ্য দিন", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrEmpty(txtApplicationUserName.Text))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক নিবন্ধন তথ্য দিন", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string AppcaseNum = CustomFunctions.UnicodeNumBan2Eng(this.txtApplicationNum.Text.Trim());
            if (AppcaseNum.Length >= 5 && AppcaseNum.Substring(AppcaseNum.Length - 5) != "00000")
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("আপনি ইতিমধ্য পেমেন্ট সম্পূর্ণ করেছেন", "", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var amount = 200;
                var selectedMethod = "CHL";
                var paymentResponse = await InitiatePayment(amount, selectedMethod);

                if (paymentResponse.Success && !string.IsNullOrEmpty(paymentResponse.GatewayUrl))
                {
                    if (Xceed.Wpf.Toolkit.MessageBox.Show("আপনি কি ওয়েবসাইট থেকে মামলার ফি সম্পূর্ণ করতে চান ?",
                        "নিশ্চিত করুন", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        try
                        {
                            Process.Start(new ProcessStartInfo(paymentResponse.GatewayUrl) { UseShellExecute = true });
                        }
                        catch (Exception ex)
                        {
                            ShowErrorMessage($"Could not open browser: {ex.Message}");
                            return;
                        }

                        string token = await WaitForPaymentToken();
                        StopHttpListener();

                        if (!string.IsNullOrEmpty(token))
                        {
                            var verificationResponse = await VerifyTransaction(token);

                            if (verificationResponse?.Status == "200" && verificationResponse.TransactionId != null)
                            {
                                try
                                {
                                    await AddEditCaseApplication();
                                }
                                catch (Exception ex)
                                {
                                    ShowErrorMessage($"Failed to save case application: {ex.Message}");
                                    return;
                                }

                                if (verificationResponse.ResponseContent == null)
                                {
                                    ShowErrorMessage("Payment verification response is empty.");
                                    return;
                                }

                                try
                                {
                                    var dataSet = ConvertJsonToDataSet(verificationResponse.ResponseContent.ToString(), lscAplId, matchingUsers[0].pubusrid);

                                    if (dataSet?.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
                                    {
                                        var paymentResponseParams = uimLsc1?.SetParamEntryPaymentRecord(verificationResponse.TransactionId, dataSet);

                                        if (paymentResponseParams != null)
                                        {
                                            await SavePaymentResponse(paymentResponseParams);
                                            var ipnResponse = await NotifyIpnEndpoint(verificationResponse.ResponseContent);

                                            if (ipnResponse.status.Trim() == "200")
                                            {
                                                var updateStatusResult = await UpdatePaymentStatusToPaid(verificationResponse.TransactionId);

                                                if (updateStatusResult.Status == "success")
                                                {
                                                    string smsBody = $"{this.parentControl.autoMouzaSearch.SelectedText.ToString()} মৌজার {txtbCaseType.Text.Trim()} মামলা দায়ের সম্পন্ন হয়েছে। মামলা নম্বরঃ {CustomFunctions.UnicodeNumEng2Ban($"{lscAplId.Substring(17, 4)}-{lscAplId.Substring(21)}")}";
                                                    string phoneNumber = this.matchingUsers[0].usrphone.ToString();
                                                    await SendSmsAsync(smsBody, phoneNumber);
                                                    await GetReportTransactionAsync(verificationResponse.TransactionId);
                                                    ShowSuccess("পেমেন্ট সফল হয়েছে, ধন্যবাদ।");
                                                    return;
                                                }
                                            }

                                            else if (ipnResponse.status.Trim() == "400")
                                            {
                                                Xceed.Wpf.Toolkit.MessageBox.Show("লেনদেন ব্যর্থ হয়েছে, দয়া করে পরে আবার চেষ্টা করুন!");
                                                return;
                                            }
                                            else if (ipnResponse.status.Trim() == "500")
                                            {
                                                Xceed.Wpf.Toolkit.MessageBox.Show("এখনো লেনদেন চালু অবস্থায় রয়েছে, অনুগ্রহ করে অপেক্ষা করুন!");
                                                return;
                                            }
                                            else if (ipnResponse.status.Trim() == "600")
                                            {
                                                Xceed.Wpf.Toolkit.MessageBox.Show("ফেরত লেনদেন সম্পন্ন হয়েছে!");
                                                return;
                                            }
                                            else if (ipnResponse.status.Trim() == "700")
                                            {
                                                Xceed.Wpf.Toolkit.MessageBox.Show("কোনো প্রযুক্তিগত ত্রুটি ঘটেছে, অনুগ্রহ করে আবার চেষ্টা করুন!");
                                                return;
                                            }
                                            else if (ipnResponse.status.Trim() == "201")
                                            {
                                                Xceed.Wpf.Toolkit.MessageBox.Show("অবৈতনিক লেনদেন ঘটেছে");
                                                return;
                                            }
                                            else if (ipnResponse.status.Trim() == "401")
                                            {
                                                Xceed.Wpf.Toolkit.MessageBox.Show("আপনি পে মোড নির্বাচন করেন নি, দয়া করে আবার নির্বাচন করুন!");
                                                return;
                                            }
                                            else if (ipnResponse.status.Trim() == "5017")
                                            {
                                                Xceed.Wpf.Toolkit.MessageBox.Show("কিছু সমস্যা হয়েছে, অনুগ্রহ করে পেমেন্টের জন্য অপেক্ষা করুন!");
                                                return;
                                            }
                                            else if (ipnResponse.status.Trim() == "5555")
                                            {
                                                Xceed.Wpf.Toolkit.MessageBox.Show("সিস্টেম ত্রুটি ঘটেছে, দয়া করে আবার চেষ্টা করুন!");
                                                return;
                                            }

                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    ShowErrorMessage($"Error processing payment data: {ex.Message}");
                                    return;
                                }
                            }
                            else
                            {
                                ShowErrorMessage($"Payment verification failed: Status {verificationResponse?.Status ?? "Unknown"}");
                            }
                        }
                        else
                        {
                            ShowWarning("অনুগ্রহ পূর্বক পেমেন্ট সম্পন্ন করুন।");
                        }
                    }
                }
                else
                {
                    ShowErrorMessage($"Failed to initiate payment: {paymentResponse.Message}");
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"An unexpected error occurred: {ex.Message}");
            }
            finally
            {
                StopHttpListener();
            }
        }



        public async Task<string> GetAuthorizationTokenAsyn()
        {
            string tokenUrl = "https://idp.land.gov.bd/auth/realms/prod/protocol/openid-connect/token";

            var tokenRequestBody = new Dictionary<string, string>
    {
        { "client_id", "pritthi-land-sms" },
        { "client_secret", "UdeQo5ouC0YBMNoU5ZSlu8o6a9N8ccKR" },
        { "grant_type", "client_credentials" }
    };

            var tokenContent = new FormUrlEncodedContent(tokenRequestBody);

            try
            {
                using (var client = new HttpClient())
                {

                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    HttpResponseMessage tokenResponse = await client.PostAsync(tokenUrl, tokenContent);
                    if (tokenResponse.IsSuccessStatusCode)
                    {
                        string tokenResponseBody = await tokenResponse.Content.ReadAsStringAsync();
                        var tokenData = JsonConvert.DeserializeObject<dynamic>(tokenResponseBody);
                        return tokenData.access_token;
                    }
                    else
                    {
                        throw new Exception($"Token request failed with status code: {tokenResponse.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception during token request: {ex.Message}");
            }
        }


        public async Task<bool> SendSmsAsync(string message, string mobileNumber)
        {
            string token = await GetAuthorizationTokenAsyn();
            if (string.IsNullOrEmpty(token))
            {
                Console.WriteLine("Failed to get Token.");
                return false;
            }
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var smsData = new
                {
                    op = "SMS",
                    chunk = "S",
                    smsclass = "GENERAL",
                    sms = message,
                    mobile = mobileNumber,
                    charset = "ASCII",
                    validity = "1440"
                };

                string apiUrl = "https://lsg-micro-api.land.gov.bd/api/lsg-sms-service-v2/lsg/sms/send-sms";
                string json = JsonConvert.SerializeObject(smsData);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(apiUrl, content);
                string responseBody = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"SMS API Response: {responseBody}");
                return response.IsSuccessStatusCode;
            }
        }


        private async Task<(string Status, string Message)> UpdatePaymentStatusToPaid(string transactionId)
        {
            try
            {
                var paymentStatusParams = uimLsc1.SetParamUpdatePaymentStatus(transactionId);
                string jsonResponse = await WpfProcessClass.GetDlrsAppJsonData(paymentStatusParams);

                if (jsonResponse == null)
                {
                    return ("error", "No data returned from the stored procedure.");
                }

                var responseData = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                if (responseData?.Table != null && responseData.Table.Count > 0)
                {
                    return (
                        responseData.Table[0].status?.ToString(),
                        responseData.Table[0].message?.ToString()
                    );
                }

                return ("error", "No valid response data found.");
            }
            catch (Exception ex)
            {
                return ("error", ex.Message);
            }
        }




        private async Task<(string status, string message)> NotifyIpnEndpoint(string responseContent)
        {
            try
            {
                var verificationDetails = JsonConvert.DeserializeObject<dynamic>(responseContent);

                using (var client = new HttpClient())
                {
                    var ipnRequest = new
                    {
                        username = "dlrs_ipnuser",
                        password = "~ipndlrs@q1w2e3r4~",
                        trid = verificationDetails.TransactionId?.ToString() ?? "",
                        ttoken = verificationDetails.Token?.ToString() ?? "",
                        invno = verificationDetails.InvoiceNo?.ToString() ?? "",
                        invdt = verificationDetails.InvoiceDate?.ToString() ?? ""
                    };

                    var content = new StringContent(
                        JsonConvert.SerializeObject(ipnRequest),
                        Encoding.UTF8,
                        "application/json"
                    );

                    var response = await client.PostAsync(CustomBaseInfo.IpnEndpoint, content);
                    var ipnResponseContent = await response.Content.ReadAsStringAsync();


                    if (response.IsSuccessStatusCode)
                    {
                        string innerJson = JsonConvert.DeserializeObject<string>(ipnResponseContent);
                        var jsonResponse = JsonConvert.DeserializeObject<CustomClasses.apiresponse>(innerJson);

                        if (jsonResponse != null)
                        {

                            string status = jsonResponse.Status.ToString()?.Trim();
                            string message = jsonResponse.Message?.ToString();
                            return (status, message);

                        }
                    }


                    // Return failure status if the HTTP request failed
                    return ("Failed", $"Failed to send IPN notification: {ipnResponseContent}");
                }
            }
            catch (HttpRequestException ex)
            {
                return ("Error", $"HTTP request error: {ex.Message}");
            }
            catch (JsonException ex)
            {
                return ("Error", $"JSON deserialization error: {ex.Message}");
            }
            catch (Exception ex)
            {
                return ("Error", $"Error sending IPN notification: {ex.Message}");
            }
        }




        private async Task SavePaymentResponse(CustomClasses.DlrsApiAccParms paymentResponseParams)
        {
            try
            {
                string jsonResponse = await WpfProcessClass.GetDlrsAppJsonData(paymentResponseParams);

                if (jsonResponse == null)
                {
                    System.Diagnostics.Debug.WriteLine("Error saving payment response: No data returned from the stored procedure.");
                    return;
                }

                var responseData = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                if (responseData?.Table != null && responseData.Table.Count > 0)
                {
                    var status = responseData.Table[0].status?.ToString();
                    var message = responseData.Table[0].message?.ToString();

                    if (status == "success")
                    {
                        System.Diagnostics.Debug.WriteLine("Payment response saved successfully.");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"Status: {status}, Message: {message}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving payment response: {ex.Message}");
            }
        }

        private System.Data.DataSet ConvertJsonToDataSet(string json, string lscapplid, string pubornid)
        {
            if (string.IsNullOrEmpty(json))
            {
                throw new ArgumentNullException(nameof(json), "JSON string cannot be null or empty");
            }

            if (string.IsNullOrEmpty(lscapplid))
            {
                throw new ArgumentNullException(nameof(lscapplid), "lscapplid cannot be null or empty");
            }

            if (string.IsNullOrEmpty(pubornid))
            {
                throw new ArgumentNullException(nameof(pubornid), "pubornid cannot be null or empty");
            }

            var dataSet = new System.Data.DataSet("ds1");
            var dataTable = new System.Data.DataTable("tbl1");

            var columns = new[]
            {
        ("trid", typeof(string)), ("lscapplid", typeof(string)),
        ("pubornid", typeof(string)), ("trdt", typeof(string)),
        ("ttoken", typeof(string)), ("msg", typeof(string)),
        ("invno", typeof(string)), ("invdt", typeof(string)),
        ("stas", typeof(string)), ("brn", typeof(string)),
        ("rtamnt", typeof(decimal)), ("cpamnt", typeof(decimal)),
        ("extcrg", typeof(string)), ("stlmtdon", typeof(string)),
        ("stlmtdt", typeof(string)), ("custnm", typeof(string)),
        ("pymod", typeof(string)), ("scrlno", typeof(string)),
        ("svoutrl", typeof(string)), ("chalanl", typeof(string)),
        ("partynm", typeof(string)), ("paystat", typeof(string))
    };

            foreach (var (name, type) in columns)
            {
                dataTable.Columns.Add(name, type);
            }

            try
            {
                var jsonObject = JObject.Parse(json);
                var row = dataTable.NewRow();

                decimal SafeGetDecimal(JObject obj, string property)
                {
                    var token = obj[property];
                    if (token == null) return 0;
                    return decimal.TryParse(token.ToString(), out decimal value) ? value : 0;
                }

                string SafeGetString(JObject obj, string property)
                {
                    return obj[property]?.ToString() ?? string.Empty;
                }

                row["trid"] = SafeGetString(jsonObject, "TransactionId");
                row["lscapplid"] = lscapplid;
                row["pubornid"] = pubornid;
                row["trdt"] = SafeGetString(jsonObject, "TransactionDate");
                row["ttoken"] = SafeGetString(jsonObject, "Token");
                row["msg"] = SafeGetString(jsonObject, "Message");
                row["invno"] = SafeGetString(jsonObject, "InvoiceNo");
                row["invdt"] = SafeGetString(jsonObject, "InvoiceDate");
                row["stas"] = SafeGetString(jsonObject, "Status");
                row["brn"] = SafeGetString(jsonObject, "Branch");
                row["rtamnt"] = SafeGetDecimal(jsonObject, "RequestTotalAmount");
                row["cpamnt"] = SafeGetDecimal(jsonObject, "CustomerPaidAmount");
                row["extcrg"] = SafeGetString(jsonObject, "ExtraCharges");
                row["stlmtdon"] = SafeGetString(jsonObject, "SettlementDone");
                row["stlmtdt"] = SafeGetString(jsonObject, "SettlementDate");
                row["custnm"] = SafeGetString(jsonObject, "CustomerName");
                row["pymod"] = SafeGetString(jsonObject, "PayMode");
                row["scrlno"] = SafeGetString(jsonObject, "ScrollNo");
                row["svoutrl"] = SafeGetString(jsonObject, "SonaliVoucherLink");
                row["chalanl"] = SafeGetString(jsonObject, "ChallanLink");
                row["partynm"] = SafeGetString(jsonObject, "PartyName");
                row["paystat"] = "initiated";

                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);

                return dataSet;
            }
            catch (JsonReaderException ex)
            {
                throw new ArgumentException($"Invalid JSON format: {ex.Message}", nameof(json), ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error converting JSON to DataSet: {ex.Message}", ex);
            }
        }


        private async Task<bool> GetReportTransactionAsync(string trmid1)
        {
            try
            {

                string lscapplid1 = txtApplicationNum.Uid;
                txtApplicationNum.Text = CustomFunctions.UnicodeNumEng2Ban($"{lscapplid1.Substring(17, 4)}-{lscapplid1.Substring(21)}");
                txtApplicationNum.Uid = lscapplid1;

                string appComCode = lscapplid1.Substring(3, 4);
                string unitCode = lscapplid1.Substring(7, 9);
                string mouzaname = parentControl.autoMouzaSearch.SelectedText.ToString();
                string rsname = parentControl.cmbRSNum.Text.ToString();


                // Retrieve application info
                var paramLscInfo = uimLsc1.SetParamLscIndivCaseApplicationInfo(appComCode, unitCode, lscapplid1, string.Empty);
                string jsonApplicationData = await WpfProcessClass.GetDlrsAppJsonData(paramLscInfo);

                if (jsonApplicationData == null)
                {
                    ShowError(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage);
                    return false;
                }

                // Deserialize application data
                var applicationList = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply00>(jsonApplicationData, "Table");
                if (applicationList == null || applicationList.Count == 0)
                    return false;

                var applicantList = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(jsonApplicationData, "Table1");
                var opponentList = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(jsonApplicationData, "Table2");

                // Retrieve transaction info
                var paramPaymentInfo = uimLsc1.SetParamForPayment(appComCode, trmid1);
                string jsonTransactionData = await WpfProcessClass.GetDlrsAppJsonData(paramPaymentInfo);

                if (jsonTransactionData == null)
                {
                    ShowError(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage);
                    return false;
                }

                var transactionData = CustomFunctions.JsonStringToList<CustomClasses.Transaction>(jsonTransactionData, "Table");
                if (transactionData == null)
                    return false;

                string allapplicants = string.Join(" ,", applicantList.Select(a => a.prsname ?? "").Where(name => !string.IsNullOrWhiteSpace(name)));
                string alloponent = string.Join(" ,", opponentList.Select(a => a.prsname ?? "").Where(name => !string.IsNullOrWhiteSpace(name)));

                List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);
                list3[0].RptParVal1 = rsname ?? "";
                list3[0].RptParVal2 = mouzaname ?? "";
                list3[0].RptParVal3 = applicationList.Count > 0 ? applicationList[0].shetnum ?? "" : "";
                list3[0].RptParVal4 = applicationList.Count > 0 ? applicationList[0].pltnum ?? "" : "";
                list3[0].RptParVal5 = opponentList.Count > 0 ? opponentList[0].khtnum ?? "" : "";
                list3[0].RptParVal6 = applicationList.Count > 0 ? applicationList[0].spltnum ?? "" : "";
                list3[0].RptParVal7 = applicationList.Count > 0 ? applicationList[0].applydat.ToString("dd-MM-yyyy") ?? "" : "";
                list3[0].RptParVal8 = allapplicants;
                list3[0].RptParVal9 = alloponent;
                list3[0].RptParVal10 = "আপত্তি মামলা";
                list3[0].RptParVal13 = applicationList[0].lscapplid;

                var reportData = new List<object> { applicationList, applicantList, opponentList, transactionData, matchingUsers };
                LocalReport report = await CaseReportSetup.GetLocalReport("CaseInfo.RptTransactionsNew", reportData, null, list3);
                await WpfProcessClass.ViewReportInWindow(rpt1: report, WindowTitle1: "WindowTitle1", RptDisplayMode: "PrintLayout");

                return true;
            }
            catch (Exception ex)
            {

                ShowError($"An error occurred: {ex.Message}");
                return false;
            }
        }

        private void ShowError(string message)
        {
            Xceed.Wpf.Toolkit.MessageBox.Show(message, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
        }



        private async Task<(bool Success, string Message, string GatewayUrl)> InitiatePayment(decimal amount, string method)
        {
            try
            {
                string invoiceNo = $"INV{DateTime.Now:yyyyMMddHHmmssfff}";
                var customer = matchingUsers.FirstOrDefault();
                string customerName = customer?.usrname?.Trim() ?? "Unknown";
                string customerPhone = customer?.usrphone?.Trim() ?? "00000000000";
                var request = new
                {
                    InvoiceNo = invoiceNo,
                    InvoiceDate = DateTime.Now.ToString("yyyy-MM-dd"),
                    RequestTotalAmount = amount,
                    CustomerName = customerName,
                    CustomerContactNo = customerPhone,
                    // Using the fixed port 9090 
                    ResponseUrl = $"http://localhost:{_callbackPort}/response/",
                    AllowDuplicateInvoiceNoDate = "Y",
                    CreditInformations = new[]
                    {
                new
                {
                    SerialNo = 1,
                    CrAccountOrChallanNo = "0002601020864",
                    CrAmount = amount,
                    TranMode = method,
                    Onbehalf = customerName
                }
            }
                };

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", Authorization);
                    var jsonContent = JsonConvert.SerializeObject(request);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PostAsync($"{ApiBaseUrl}/api/v3/spgservice/CreatePaymentRequest", content);
                    string responseContent = await response.Content.ReadAsStringAsync();

                    if (string.IsNullOrEmpty(responseContent))
                        return (false, "Empty response from server.", null);

                    var responseData = JsonConvert.DeserializeObject<dynamic>(responseContent);
                    if (response.IsSuccessStatusCode && responseData?.Status == "200")
                    {
                        return (true, "Payment initiated successfully.", responseData.RedirectToGateway?.ToString());
                    }
                    else
                    {
                        return (false, responseData?.Message?.ToString() ?? "Payment request failed.", null);
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred: {ex.Message}", null);
            }
        }



        private void ShowWarning(string message)
        {
            Xceed.Wpf.Toolkit.MessageBox.Show(message, "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void ShowSuccess(string message)
        {
            Xceed.Wpf.Toolkit.MessageBox.Show(message, "Payment Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }


        private async Task<string> WaitForPaymentToken()
        {
            try
            {
                // Clean up any existing listener
                StopHttpListener();

                // Create a new listener on port 9090
                _httpListener = new HttpListener();
                _httpListener.Prefixes.Add($"http://localhost:{_callbackPort}/response/");

                try
                {
                    _httpListener.Start();
                }
                catch (HttpListenerException ex)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show($"Could not start listener on port {_callbackPort}: {ex.Message}",
                        "Listener Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return null;
                }

                // Wait for the callback from payment gateway
                var context = await _httpListener.GetContextAsync();
                var request = context.Request;
                string token = request.QueryString["Token"];
                string mode = request.QueryString["Mode"];

                // Send response to the browser
                string responseHtml = "<html><body><h1>Payment Processed</h1><p>You can close this window and return to the application.</p></body></html>";
                byte[] buffer = System.Text.Encoding.UTF8.GetBytes(responseHtml);
                context.Response.ContentLength64 = buffer.Length;
                context.Response.OutputStream.Write(buffer, 0, buffer.Length);
                context.Response.StatusCode = 200;
                context.Response.Close();

                if (mode == "success")
                {
                    return token;
                }
            }
            catch (HttpListenerException ex)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show($"Listener error: {ex.Message}",
                    "Listener Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (ObjectDisposedException)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("The payment listener was unexpectedly closed. Please try again.",
                    "Listener Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show($"Error while waiting for payment token: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return null;
        }




        private void StopHttpListener()
        {
            try
            {
                if (_httpListener != null)
                {
                    if (_httpListener.IsListening)
                    {
                        _httpListener.Stop();
                    }
                    _httpListener.Close();
                    _httpListener = null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error stopping HTTP listener: {ex.Message}");
            }
        }

        private async Task<CustomClasses.Transaction3> VerifyTransaction(string token)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", Authorization);

                    var verificationRequest = new { Token = token };
                    var content = new StringContent(JsonConvert.SerializeObject(verificationRequest), Encoding.UTF8, "application/json"
       );

                    var response = await client.PostAsync(
                        $"{ApiBaseUrl}/api/v3/spgservice/TransactionVerificationWithToken",
                        content
                    );

                    if (!response.IsSuccessStatusCode)
                    {
                        return new CustomClasses.Transaction3
                        {
                            TransactionId = "Error",
                            Message = $"HTTP Error: {response.StatusCode}",
                            Status = "Error"
                        };
                    }

                    var responseContent = await response.Content.ReadAsStringAsync();
                    var verificationResult = JsonConvert.DeserializeObject<CustomClasses.Transaction3>(responseContent);

                    if (verificationResult != null)
                    {
                        verificationResult.ResponseContent = responseContent;
                    }
                    else
                    {
                        verificationResult = new CustomClasses.Transaction3
                        {
                            TransactionId = "Error",
                            Message = "Failed to deserialize response.",
                            Status = "Error",
                            ResponseContent = responseContent
                        };
                    }

                    return verificationResult;
                }
            }
            catch (Exception ex)
            {
                return new CustomClasses.Transaction3
                {
                    TransactionId = "Error",
                    Message = ex.Message,
                    Status = "Error"
                };
            }
        }



        public async Task<bool> AddEditCaseApplication(string lscapplid1a = "NEWID")
        {
            try
            {

                var selectedTag = (parentControl.cmbKhatStatus.SelectedItem as ComboBoxItem)?.Tag?.ToString();

                if (selectedTag == "3")
                {
                    ProcessPersons(dgvApplicant.Items, ListApply01Applicant, lscapplid1a, "আপত্তিকারী");
                    ProcessPersons(dgvOpponent.Items, ListApply01Opponent, lscapplid1a, "আপত্তি প্রতিপক্ষ");
                }

                else
                {
                    ProcessPersons(dgvApplicant.Items, ListApply01Applicant, lscapplid1a, "আপিলকারী");
                    ProcessPersons(dgvOpponent.Items, ListApply01Opponent, lscapplid1a, "আপিল প্রতিপক্ষ");
                }

                var list2a = ListApply01Applicant.Concat(ListApply01Opponent).ToList();
                string MainKhtnum = ListApply01Opponent.FirstOrDefault()?.khtnum;
                shetnum1 = parentControl.autoSheetSearch.SelectedValue.ToString();
                CurDag = parentControl.autoDagSearch.SelectedValue?.ToString();
                string AplyDate1 = this.txtApplicationDate.Uid;


                string lscapplid1 = (this.txtbCaseType.Text == "আপত্তি" ? "OBJ" : "APL") + this.AppComCode1 + this.UnitCode1 + "0" + DateTime.Parse(AplyDate1).ToString("yyMM") + "00000";


                if (this.txtApplicationNum != null &&
                  this.txtApplicationNum.Uid != null &&
                  this.txtApplicationNum.Uid.Length >= 26 &&
                  this.txtApplicationNum.Uid.Substring(21, 5) != "00000")
                {
                    lscapplid1 = this.txtApplicationNum.Uid;
                }

                decimal CourtFees1 = 200.00m;

                var Application00a = new CustomClasses.lsc_apply00(
                    lscapplid_: lscapplid1,
                    applydat_: AplyDate1,
                    refnum_: this.txtApplicationRef.Text.Trim(),
                    grnum_: this.txtApplicationGrNo.Text.Trim() ?? "",
                    crnum_: this.txtApplicationCrNo.Text.Trim() ?? "",
                    crnote_: this.txtApplicationCrNote.Text.Trim(),
                    courtfee_: CourtFees1,
                    paydate_: this.txtApplicationFeePayDate.Uid,
                    pubusrid_: this.txtApplicationUserId.Uid,
                    comcod_: this.AppComCode1,
                    rsnum_: this.RsNum1,
                    rsname_: this.RsName1,
                    shetnum_: this.shetnum1,
                    pltnum_: this.CurDag,
                    spltnum_: this.spltblk.Text.Trim(),
                    khtnum_: MainKhtnum,
                    unitcod_: this.UnitCode1,
                    desirarea_: this.txtDesiredLandArea.Text.Trim(),
                    survarea_: this.txtSurveyLandArea.Text.Trim(),
                    claimarea_: this.txtClaimedLandArea.Text.Trim(),
                    ownrsurc_: ((ComboBoxItem)this.cmbOwnerSource.SelectedItem)?.Uid ?? string.Empty,
                    ownrdref_: this.txtLandOwnershipDesc.Text.Trim(),
                    causeref_: this.txtCauoseOfCase.Text.Trim(),
                    aprvbyid_: this.chkAppApproved.Uid,
                    aplystat_: "অনুমোদিত আবেদন",
                    rowid_: 0,
                    rowtime_: "01-Jan-1900"
                );

                var list1a = new List<CustomClasses.lsc_apply00> { Application00a };

                foreach (var item in list2a)
                {
                    item.lscapplid = lscapplid1;
                }

                var tbl0 = CustomFunctions.ListToDataTable(list1a);
                tbl0.TableName = "tbl0";
                var tbl1 = CustomFunctions.ListToDataTable(list2a);
                tbl1.TableName = "tbl1";

                System.Data.DataSet ds1 = new System.Data.DataSet("ds1");
                ds1.Tables.Add(tbl0);
                ds1.Tables.Add(tbl1);


                var pap1 = this.uimLsc1.SetParamLscUpdateCaseApplication(CompCode: this.AppComCode1, lscapplid1a: lscapplid1, applydat1a: AplyDate1, applyds1a: ds1);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

                if (JsonDs1a == null)
                    return false;

                System.Data.DataSet ds1o = JsonConvert.DeserializeObject<System.Data.DataSet>(JsonDs1a);
                string lscapplid1o = ds1o.Tables[0].Rows[0]["lscapplid"].ToString();
                this.txtApplicationNum.Uid = lscapplid1o;
                lscAplId = lscapplid1o;



                this.txtApplicationNum.Text = CustomFunctions.UnicodeNumEng2Ban(lscapplid1o.Substring(17, 4) + "-" + lscapplid1o.Substring(21));
                this.dtpApplyDate1.IsEnabled = false;

                Xceed.Wpf.Toolkit.MessageBox.Show("আপনার মামলাটি সংরক্ষণ হয়েছে,ধন্যবাদ।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Warning, MessageBoxResult.OK);

                return true;
            }
            catch (Exception ex)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show($"An error occurred: {ex.Message}", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private void chkAppApproved_Click(object sender, RoutedEventArgs e)
        {
            this.chkAppApproved.Uid = "000000000000";
            if (this.chkAppApproved.IsChecked == true)
                this.chkAppApproved.Uid = CustomBaseInfo.SignedInUserList[0].rescode;
        }

        private async void btnOwnerNav1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string ActtionName = ((System.Windows.Controls.Button)sender).Name.ToString().Trim();
                if (ActtionName == "btnOwnerNav1Add")
                {
                    await ShowGridOwnerInformation("dgvApplicant");
                    await this.ClearOwnerContent();
                    this.dgvApplicant.SelectedIndex = -1;
                    return;
                }

                if (this.dgvApplicant.Items.Count == 0)
                    return;

                if (ActtionName == "btnOwnerNav1Delete")
                {
                    var selectedItems = this.ListApply01Applicant.Where(item => item.IsSelected).ToList();

                    if (selectedItems.Count == 0)
                    {
                        Xceed.Wpf.Toolkit.MessageBox.Show("কোনও আইটেম নির্বাচন করা হয়নি।", CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    string message = "আপনি কি নিম্নলিখিত নির্বাচিত আইটেমগুলি মুছে ফেলতে চান?\n\n";
                    message += string.Join("\n", selectedItems.Select(item => $"ক্রমিক {CustomFunctions.UnicodeNumEng2Ban(item.reptsl.ToString())} - নাম: {item.prsname.Trim()}"));

                    if (Xceed.Wpf.Toolkit.MessageBox.Show(message, CustomBaseInfo.AppTitle, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                        return;

                    // Remove selected items and reassign indices
                    this.ListApply01Applicant = this.ListApply01Applicant.Where(item => !item.IsSelected).OrderBy(item => item.reptsl).ToList();
                    int sl1 = 1;
                    foreach (var item in this.ListApply01Applicant)
                    {
                        item.reptsl = sl1;
                        sl1++;
                    }

                    this.dgvApplicant.ItemsSource = this.ListApply01Applicant;
                    this.dgvApplicant.SelectedIndex = -1;
                    return;
                }

                if (this.dgvApplicant.SelectedIndex < 0)
                    this.dgvApplicant.SelectedIndex = 0;

                int index1 = this.dgvApplicant.SelectedIndex;
                var item1 = (CustomClasses.lsc_apply01)this.dgvApplicant.SelectedItem;

                switch (ActtionName)
                {
                    case "btnOwnerNav1Top":
                        index1 = 0;
                        break;
                    case "btnOwnerNav1Prev":
                        index1 = Math.Max(this.dgvApplicant.SelectedIndex - 1, 0);
                        break;
                    case "btnOwnerNav1Next":
                        index1 = Math.Min(this.dgvApplicant.SelectedIndex + 1, this.dgvApplicant.Items.Count - 1);
                        break;
                    case "btnOwnerNav1Bottom":
                        index1 = this.dgvApplicant.Items.Count - 1;
                        break;
                }

                this.dgvApplicant.SelectedIndex = index1;

                var item21 = (CustomClasses.lsc_apply01)this.dgvApplicant.Items[index1];
                this.dgvApplicant.ScrollIntoView(item21);
            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-18t: " + exp.Message, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
            }
        }


        private async void btnOwnerNav2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string ActtionName = ((System.Windows.Controls.Button)sender).Name.ToString().Trim();
                if (ActtionName == "btnOwnerNav2Add")
                {
                    await ShowGridOwnerInformation("dgvOpponent");
                    await this.ClearOwnerContent();
                    this.dgvOpponent.SelectedIndex = -1;
                    return;
                }
                if (this.dgvOpponent.Items.Count == 0)
                    return;

                if (this.dgvOpponent.SelectedIndex < 0)
                    this.dgvOpponent.SelectedIndex = 0;


                int index1 = this.dgvOpponent.SelectedIndex;
                var item1 = (CustomClasses.lsc_apply01)this.dgvOpponent.SelectedItem;

                var selectedItems = this.ListApply01Opponent.Where(item => item.IsSelected).ToList();

                if (ActtionName == "btnOwnerNav2Delete")
                {
                    string msg1 = "আপনি কি নিম্নলিখিত নির্বাচিত আইটেমগুলি মুছে ফেলতে চান?\n\n";
                    msg1 += string.Join("\n", selectedItems.Select(item => $"ক্রমিক {CustomFunctions.UnicodeNumEng2Ban(item.reptsl.ToString())} - নাম: {item.prsname.Trim()}"));
                    if (Xceed.Wpf.Toolkit.MessageBox.Show(msg1, CustomBaseInfo.AppTitle, MessageBoxButton.YesNoCancel,
                             MessageBoxImage.Question, MessageBoxResult.Cancel) != MessageBoxResult.Yes)
                        return;

                    this.ListApply01Opponent = this.ListApply01Opponent.Where(item => !item.IsSelected).OrderBy(item => item.reptsl).ToList();
                    int sl1 = 1;
                    foreach (var item in this.ListApply01Opponent)
                    {
                        item.reptsl = sl1;
                        sl1++;
                    }
                    this.dgvOpponent.ItemsSource = this.ListApply01Opponent;
                    this.dgvOpponent.SelectedIndex = -1;
                    return;
                }

                switch (ActtionName)
                {
                    //case "btnOwnerNav2Add":
                    //    await ShowGridOwnerInformation("dgvOpponent");
                    //    break;
                    case "btnOwnerNav2Top":
                        index1 = 0;
                        break;
                    case "btnOwnerNav2Prev":
                        index1 = this.dgvOpponent.SelectedIndex - 1;
                        if (index1 < 0)
                            index1 = 0;
                        break;
                    case "btnOwnerNav2Next":
                        index1 = this.dgvOpponent.SelectedIndex + 1;
                        if (index1 >= this.dgvOpponent.Items.Count)
                            index1 = this.dgvOpponent.Items.Count - 1;
                        break;
                    case "btnOwnerNav2Bottom":
                        index1 = this.dgvOpponent.Items.Count - 1;
                        break;
                        //case "btnOwnerNav2Delete":
                        //    break;
                }
                this.dgvOpponent.SelectedIndex = index1;

                var item21 = (CustomClasses.lsc_apply01)this.dgvOpponent.Items[index1];
                this.dgvOpponent.ScrollIntoView(item21);

            }
            catch (Exception exp)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("Khatian.Inf-18t: " + exp.Message.ToString(), CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            }
        }

        public void dtpApplyDate1_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            string DateValue = this.dtpApplyDate1.Text;
            this.txtApplicationDate.Uid = DateValue;
            this.txtApplicationDate.Text = CustomFunctions.DateToBangla(DateValue).Replace("-", "/");
            string lscapplid1 = (this.txtbCaseType.Text == "আপত্তি" ? "OBJ" : "APL") + this.AppComCode1 + this.UnitCode1
                + "0" + DateTime.Parse(this.txtApplicationDate.Uid).ToString("yyMM") + "00000";
            this.txtApplicationNum.Text = CustomFunctions.UnicodeNumEng2Ban(lscapplid1.Substring(17, 4) + "-" + lscapplid1.Substring(21));
            this.txtApplicationNum.Uid = lscapplid1;
        }

        private void dtpApplicationFeePayDate_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            string DateValue = this.dtpApplicationFeePayDate.Text;
            this.txtApplicationFeePayDate.Uid = DateValue;
            this.txtApplicationFeePayDate.Text = CustomFunctions.DateToBangla(DateValue).Replace("-", "/");
        }





        public async Task<bool> GetIndividualApplicationInfo()
        {

            string lscapplid1 = this.txtApplicationNum.Uid;
            await this.ClearScreenContents();

            this.txtApplicationNum.Text = CustomFunctions.UnicodeNumEng2Ban(lscapplid1.Substring(17, 4) + "-" + lscapplid1.Substring(21));
            this.txtApplicationNum.Uid = lscapplid1;

            string AppComCode1 = lscapplid1.Substring(3, 4);

            string unitcod1 = lscapplid1.Substring(7, 9);
            string CaseType1 = lscapplid1.Substring(0, 3);
            var pap1 = this.uimLsc1.SetParamLscIndivCaseApplicationInfo(CompCode: AppComCode1, unitcod1a: unitcod1, lscapplid1a: lscapplid1, pubusrid1a: "");
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show(CustomBaseInfo.DatabaseErrorInfoList[0].errormessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Stop);
                return await Task.FromResult(false);
            }

            //private uimLscCase3031.lsc_apply00 Application00 = new uimLscCase3031.lsc_apply00();
            this.ApplicationList00 = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply00>(JsonDs1a, "Table");
            if (this.ApplicationList00.Count == 0)
                return await Task.FromResult(false);

            this.ListApply01Applicant = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs1a, "Table1");
            this.ListApply01Opponent = CustomFunctions.JsonStringToList<CustomClasses.lsc_apply01>(JsonDs1a, "Table2");
            this.dgvApplicant.ItemsSource = this.ListApply01Applicant;
            this.dgvOpponent.ItemsSource = this.ListApply01Opponent;
            // this.txtApplicationCourtFee.Text = CustomFunctions.UnicodeNumEng2Ban(((ListApply01Applicant.Count() * 50) + (ListApply01Opponent.Count() * 50) + 20).ToString("#0.00"));

            var item1 = this.ApplicationList00[0];
            this.dtpApplyDate1.Value = item1.applydat;
            this.txtApplicationNum.Uid = item1.lscapplid;
            this.txtApplicationNum.Text = CustomFunctions.UnicodeNumEng2Ban(item1.lscapplid.Substring(17, 4) + "-" + item1.lscapplid.Substring(21));

            this.txtApplicationRef.Text = CustomFunctions.UnicodeNumEng2Ban(item1.refnum.Trim());
            this.txtApplicationRef.Uid = CustomFunctions.UnicodeNumBan2Eng(item1.refnum.Trim());

            this.txtApplicationGrNo.Text = CustomFunctions.UnicodeNumEng2Ban(item1.grnum.Trim());
            this.txtApplicationGrNo.Uid = CustomFunctions.UnicodeNumBan2Eng(item1.grnum.Trim());


            this.txtApplicationCrNo.Text = CustomFunctions.UnicodeNumEng2Ban(item1.crnum.Trim());
            this.txtApplicationCrNo.Uid = CustomFunctions.UnicodeNumBan2Eng(item1.crnum.Trim());

            this.txtApplicationCrNote.Text = item1.crnote.Trim();
            this.dtpApplicationFeePayDate.Value = item1.paydate;

            this.txtApplicationUserId.Text = CustomFunctions.UnicodeNumEng2Ban(item1.pubusrid.Trim());
            this.txtApplicationUserId.Uid = CustomFunctions.UnicodeNumBan2Eng(item1.pubusrid.Trim());





            this.txtDesiredLandArea.Text = item1.desirarea.Trim();
            this.txtSurveyLandArea.Text = item1.survarea.Trim();
            this.txtClaimedLandArea.Text = item1.claimarea.Trim();
            int idx1 = 0;
            foreach (ComboBoxItem item in this.cmbOwnerSource.Items)
            {
                if (item.Uid == item1.ownrsurc)
                    break;
                idx1++;
            }
            this.cmbOwnerSource.SelectedIndex = idx1;
            this.txtLandOwnershipDesc.Text = item1.ownrdref.Trim();
            this.txtCauoseOfCase.Text = item1.causeref.Trim();
            this.chkAppApproved.Uid = item1.aprvbyid.Trim();
            this.chkAppApproved.IsChecked = (item1.aprvbyid.Trim() != "000000000000");
            this.dtpApplyDate1.IsEnabled = false;
            this.txtbUpdateMessage.Text = "[Edit]";
            this.txtbApplyStat.Text = item1.aplystat.Trim();
            this.spltblk.Text = item1.spltnum.Trim();
            return await Task.FromResult(true);
        }



        public CustomReportClasses.RptKhtSearch01a _selectedKhatian;

        public void autoBdsDpKhatianSearch_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var autoComplete = sender as AutoComplete;
            if (autoComplete != null && autoComplete.SelectedItem != null)
            {
                _selectedKhatian = autoComplete.SelectedItem as CustomReportClasses.RptKhtSearch01a;
                UpdateAutoBdsDpKhatianSearchText();
            }
        }

        private void autoBdsDpKhatianSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (_selectedKhatian != null)
            {
                UpdateAutoBdsDpKhatianSearchText();
            }
            else
            {
                autoBdsDpKhatianSearch.Text = string.Empty;
            }
        }

        private void UpdateAutoBdsDpKhatianSearchText()
        {
            if (_selectedKhatian != null)
            {
                autoBdsDpKhatianSearch.Text = $"খতিয়ান নং - {CustomFunctions.UnicodeNumEng2Ban(_selectedKhatian.khtnum)}";
                autoBdsDpKhatianSearch.Tag = _selectedKhatian.khtnum;
                autoBdsDpKhatianSearch.ToolTip = autoBdsDpKhatianSearch.Text;
            }
        }


        private async void autoBdsDpKhatianSearch_PatternChanged(object sender, AutoComplete.AutoCompleteArgs args)
        {
            if (string.IsNullOrEmpty(args.Pattern))
            {
                args.CancelBinding = true;
                return;
            }

            try
            {
                // Assign values to global variables
                rsnum = parentControl.cmbRSNum.SelectedValue?.ToString();
                comcod = parentControl.autoMouzaSearch.SelectedValue?.ToString();
                unitcod = parentControl.autoMouzaSearch.SelectedValue?.ToString();
                CurDag = parentControl.autoDagSearch.SelectedValuePath?.ToString(); // pltnum
                shetnum1 = parentControl.autoSheetSearch.SelectedValue.ToString();


                var khatianList = await GetKhatianInfoList(args.Pattern, rsnum, comcod, unitcod, CurDag);
                args.DataSource = khatianList;

                if (khatianList.Count > 0)
                {
                    ((AutoComplete)sender).IsDropDownOpen = true;
                }
                else
                {
                    ((AutoComplete)sender).IsDropDownOpen = false;
                }

                ((AutoComplete)sender).ToolTip = null;
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error in autoBdsDpKhatianSearch_PatternChanged", ex);
                args.CancelBinding = true;
            }
        }
        private async Task<ObservableCollection<CustomReportClasses.RptKhtSearch01a>> GetKhatianInfoList(string Pattern, string rsnum, string comcod, string unitcod, string CurDag)
        {
            try
            {
                Pattern = CustomFunctions.UnicodeNumEng2Ban(Pattern);
                var pap1 = uimLinf1.SetParamSearchKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _01rsnum1: rsnum, _02unitcod1: unitcod, _12dagno1: CurDag,
                    _03khatnum1: Pattern, _05owner1: "%");

                var ds1 = await WpfProcessClass.GetDlrsAppJsonData(pap1: pap1);
                if (ds1 == null)
                    return new ObservableCollection<CustomReportClasses.RptKhtSearch01a>();

                var khatianList = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01a>(ds1, "Table");
                return new ObservableCollection<CustomReportClasses.RptKhtSearch01a>(
                    khatianList.Where(x => x.khtnum.Contains(Pattern)).Take(100)
                );
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error in GetKhatianInfoList", ex);
                return new ObservableCollection<CustomReportClasses.RptKhtSearch01a>();
            }
        }
        private async void autoBdsDpKhatianSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            try
            {

                var autoComplete = sender as AutoComplete;
                if (autoComplete == null)
                    return;

                var contextMenu = autoComplete.ContextMenu;
                if (contextMenu == null)
                    return;

                contextMenu.Items.Clear();

                // Get data from the parent control
                string rsnum = parentControl.cmbRSNum.SelectedValue?.ToString();
                string comcod = parentControl.autoMouzaSearch.SelectedValue?.ToString();
                string unitcod = parentControl.autoMouzaSearch.SelectedValue?.ToString();
                string CurDag = parentControl.autoDagSearch.SelectedValue?.ToString();
                string shetnum1 = parentControl.autoSheetSearch.SelectedValue?.ToString();

                plotnum1 = CurDag;



                if (this.KhatianInfoList1.Count == 0)
                {
                    await RetrieveKhatianInfoList(rsnum, comcod, unitcod, CurDag);
                }

                foreach (var khatian in this.KhatianInfoList1.OrderBy(y => y.khtnum))
                {
                    bool isEnabled = true; // Add your logic to enable/disable items
                    System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem()
                    {
                        Header = $"খতিয়ান নং - {CustomFunctions.UnicodeNumEng2Ban(khatian.khtnum)}",
                        Tag = khatian.khtnum,
                        Uid = unitcod,
                        CommandParameter = $"{rsnum}|{CurDag}",
                        IsEnabled = isEnabled,
                        FontWeight = (isEnabled ? FontWeights.Bold : FontWeights.Normal)
                    };
                    menuItem.Click += autoBdsDpKhatianSearch_ContextMenu_MouseClick;
                    contextMenu.Items.Add(menuItem);
                }

                // Optionally open the ContextMenu if items are present
                if (contextMenu.Items.Count > 0)
                {
                    contextMenu.IsOpen = true;
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Error in autoBdsDpKhatianSearch_GotFocus", ex);
            }
        }
        public async Task<bool> RetrieveKhatianInfoList(string rsnum, string comcod, string unitcod, string CurDag)
        {
            try
            {
                this.KhatianInfoList1.Clear();
                var pap1 = uimLinf1.SetParamSearchKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _01rsnum1: rsnum, _02unitcod1: unitcod, _12dagno1: CurDag,
                    _03khatnum1: "%", _05owner1: "%"
                );

                string jsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (jsonDs1a == null)
                    return false;

                this.KhatianInfoList1 = new ObservableCollection<CustomReportClasses.RptKhtSearch01a>(
                    CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01a>(jsonDs1a, "Table")
                );
            }
            catch (Exception exp)
            {
                ShowErrorMessage("Error in RetrieveKhatianInfoList", exp);
                return false;
            }
            return true;
        }

        public async Task<bool> RetrieveKhatianInfoList01(string rsnum, string comcod, string unitcod, string CurDag)
        {
            try
            {

                this.KhatianInfoList2.Clear();
                var pap1 = uimLinf1.SetParamSearchKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _01rsnum1: rsnum, _02unitcod1: unitcod, _12dagno1: CurDag,
                    _03khatnum1: "%", _05owner1: "%");


                string jsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (jsonDs1a == null)
                    return false;


                this.KhatianInfoList2 = new ObservableCollection<CustomReportClasses.RptKhtSearch01c>(CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01c>(jsonDs1a, "Table2"));

                if (KhatianInfoList2.Count > 0)
                {
                    string spltnum = KhatianInfoList2[0].spltnum;
                    this.spltblk.Text = spltnum;
                }

                return true;
            }
            catch (Exception exp)
            {

                ShowErrorMessage("Error in RetrieveKhatianInfoList", exp);
                return false;
            }
        }



        private void autoBdsDpKhatianSearch_ContextMenu_MouseClick(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Windows.Controls.MenuItem selectedItem = (System.Windows.Controls.MenuItem)sender;
                string[] parameters = selectedItem.CommandParameter.ToString().Split('|');
                string rsnum = parameters[0];
                string CurDag = parameters[1];
                string unitcod = selectedItem.Uid;
                string khatianNum = selectedItem.Tag.ToString();

                _selectedKhatian = this.KhatianInfoList1.FirstOrDefault(x => x.khtnum == khatianNum);
                if (_selectedKhatian != null)
                {
                    UpdateAutoBdsDpKhatianSearchText();
                }
            }
            catch (Exception exp)
            {
                ShowErrorMessage("Error in autoBdsDpKhatianSearch_ContextMenu_MouseClick", exp);
            }
        }
        private void autoBdsDpKhatianSearch_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.autoBdsDpKhatianSearch.ContextMenu.Items.Count > 0)
                this.autoBdsDpKhatianSearch.ContextMenu.IsOpen = true;
        }



        private void ShowErrorMessage(string message)
        {
            Xceed.Wpf.Toolkit.MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }


        private void ShowErrorMessage(string context, Exception ex)
        {
            string errorMessage = $"{context}: {ex.Message}";
            Xceed.Wpf.Toolkit.MessageBox.Show(errorMessage, CustomBaseInfo.AppTitle, MessageBoxButton.OK, MessageBoxImage.Error);
        }


        private Dictionary<int, string> GetSideTypes()
        {
            var selectedTag = (parentControl.cmbKhatStatus.SelectedItem as ComboBoxItem)?.Tag?.ToString();

            if (selectedTag == "4")
            {
                return new Dictionary<int, string>  {
            { 1, "আপিলকারী" },
            { 2, "আপিল প্রতিপক্ষ" }
        };
            }
            else
            {
                return new Dictionary<int, string>
        {
            { 1, "আপত্তিকারী" },
            { 2, "আপত্তি প্রতিপক্ষ" }
        };
            }
        }

        private void autoSideTypeSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            BindSideTypeData();
            PopulateContextMenu();
        }

        private void BindSideTypeData()
        {
            autoSideTypeSearch.ItemsSource = GetSideTypes();
        }

        private void PopulateContextMenu()
        {
            var autoComplete = autoSideTypeSearch;
            var contextMenu = autoComplete.ContextMenu;

            if (contextMenu == null)
                return;

            contextMenu.Items.Clear();

            foreach (var sideType in GetSideTypes())
            {
                System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem()
                {
                    Header = sideType.Value,
                    Tag = sideType.Key
                };
                menuItem.Click += autoSideTypeSearch_ContextMenu_Click;
                contextMenu.Items.Add(menuItem);
            }
        }




        private void autoSideTypeSearch_ContextMenu_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.MenuItem menuItem)
            {
                int key = (int)menuItem.Tag;
                string value = menuItem.Header.ToString();

                autoSideTypeSearch.SelectedValue = key;
                autoSideTypeSearch.Text = value;
                autoSideTypeSearch.ToolTip = value;
            }
        }

        private void autoSideTypeSearch_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var autoComplete = sender as AutoComplete;
            if (autoComplete?.ContextMenu != null && autoComplete.ContextMenu.Items.Count > 0)
            {
                autoComplete.ContextMenu.IsOpen = true;
            }
        }




        private bool IsKhtnumPresent(IEnumerable<object> items, string khtnum)
        {
            // Check if items or khtnum is null
            if (items == null || khtnum == null)
            {
                return false;
            }

            foreach (var item in items)
            {
                // Ensure each item is not null and is of the expected type
                if (item is CustomClasses.lsc_apply01 report && report.khtnum == khtnum)
                {
                    return true;
                }
            }
            return false;
        }



        private async void btnAddMamla_Click(object sender, RoutedEventArgs e)
        {
            if (this.autoBdsDpKhatianSearch.Text?.ToString() == "" || this.autoSideTypeSearch.Text?.ToString() == "")
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক খতিয়ান ও পক্ষ নির্বাচন করুন ", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                string rsnum = parentControl.cmbRSNum.SelectedValue?.ToString();
                string comcod = parentControl.autoMouzaSearch.SelectedValue?.ToString();
                string unitcod = parentControl.autoMouzaSearch.SelectedValue?.ToString();
                string CurDag = parentControl.autoDagSearch.SelectedValue?.ToString();
                string khtnum = autoBdsDpKhatianSearch.Tag?.ToString();
                string sideType = autoSideTypeSearch.Text?.ToString();

                //var itemsSourceToCheck = (sideType == "আপত্তিকারী" || sideType == "আপিলকারী")   ? dgvApplicant.ItemsSource : dgvOpponent.ItemsSource;

                if ((sideType == "আপত্তিকারী" || sideType == "আপিলকারী") && dgvApplicant.Items.Count > 0 ||
                 (sideType == "আপত্তি প্রতিপক্ষ" || sideType == "আপিল প্রতিপক্ষ") && dgvOpponent.Items.Count > 0)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("আপনি শুধুমাত্র একটি খতিয়ান যোগ করতে পারবেন", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if ((sideType == "আপত্তিকারী" || sideType == "আপিলকারী") && dgvApplicant.ItemsSource != null && IsKhtnumPresent(dgvApplicant.ItemsSource.Cast<object>(), khtnum) ||
               (sideType == "আপত্তি প্রতিপক্ষ" || sideType == "আপিল প্রতিপক্ষ") && dgvOpponent.ItemsSource != null && IsKhtnumPresent(dgvOpponent.ItemsSource.Cast<object>(), khtnum))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("ইতিমধ্য খটিয়ানটি সংযোজন করা হয়েছে ", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }


                // Prepare the API parameters
                uimLisLandInfo uimLinf = new uimLisLandInfo();
                CustomClasses.DlrsApiAccParms pap1 = uimLinf.SetParamSearchKhatianInfo(_CompCode: CustomBaseInfo.AppComCode, _01rsnum1: rsnum, _02unitcod1: unitcod,
                    _12dagno1: CurDag, _03khatnum1: khtnum, _05owner1: "%");

                string jsonData = await WpfProcessClass.GetDlrsAppJsonData(pap1: pap1);
                if (string.IsNullOrEmpty(jsonData))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("No data found.");
                    return;
                }

                List<CustomReportClasses.RptKhtSearch01a> KhatSearchList1a = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01a>(jsonData, "Table");
                List<CustomReportClasses.RptKhtSearch01b> KhatSearchList1b = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01b>(jsonData, "Table1");
                List<CustomReportClasses.RptKhtSearch01c> KhatSearchList1c = CustomFunctions.JsonStringToList<CustomReportClasses.RptKhtSearch01c>(jsonData, "Table2");

                int currentCount = (sideType == "আপত্তিকারী" || sideType == "আপিলকারী") ? dgvApplicant.Items.Count : dgvOpponent.Items.Count;

                foreach (var item in KhatSearchList1b)
                {
                    var match = KhatSearchList1c.FirstOrDefault(d3 => d3.khtnum == item.khtnum && d3.unitcod == item.unitcod && d3.comcod == item.comcod);

                    var report = new CustomClasses.lsc_apply01
                    {
                        reptsl = ++currentCount,
                        khtnum = item.khtnum,
                        prsname = item.ownname,
                        prsfather = item.fathernam,
                        prsmother = item.mothernam,
                        prsspouse = item.spousenam,
                        ownershare = item.ownrarea.ToString(),
                        tpltarea = match?.tpltarea.ToString(),
                        khtshare = match?.khtshare.ToString(),
                        sharedplt = match?.kpltarea.ToString(),
                        srvland = match != null ? (double.TryParse(match.kpltarea.ToString(), out double kpltarea) && double.TryParse(item.ownrarea.ToString(), out double ownrarea))
                                ? (kpltarea * ownrarea).ToString("F3")
                                : null
                            : null,
                        prsphone = item.phone01,
                        email = item.email01,
                        prsnidnum = item.nidnum,
                        prsbirth = item.bregnum,
                        prsaddress = item.address01,
                        sidetype = sideType
                    };

                    if (sideType == "আপত্তিকারী" || sideType == "আপিলকারী")
                    {
                        ListApply01Applicant.Add(report);
                    }
                    else if (sideType == "আপত্তি প্রতিপক্ষ" || sideType == "আপিল প্রতিপক্ষ")
                    {
                        ListApply01Opponent.Add(report);
                    }
                }

                if (sideType == "আপত্তিকারী" || sideType == "আপিলকারী")
                {
                    dgvApplicant.ItemsSource = null;
                    dgvApplicant.ItemsSource = ListApply01Applicant;
                }
                else if (sideType == "আপত্তি প্রতিপক্ষ" || sideType == "আপিল প্রতিপক্ষ")
                {
                    dgvOpponent.ItemsSource = null;
                    dgvOpponent.ItemsSource = ListApply01Opponent;
                }
            }
            catch (Exception ex)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("An error occurred: " + ex.Message);
            }
        }


        public void ClearControls()
        {
            autoBdsDpKhatianSearch.Text = string.Empty;
            autoBdsDpKhatianSearch.SelectedValue = null;
            autoSideTypeSearch.Text = string.Empty;
            autoSideTypeSearch.SelectedValue = null;
        }

        private void txtSurveyLandArea_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateBanglaNumber(txtSurveyLandArea);
            UpdateClaimedLandArea();
        }

        private void txtDesiredLandArea_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateBanglaNumber(txtDesiredLandArea);
            UpdateClaimedLandArea();
        }

        private void txtClaimedLandArea_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateBanglaNumber(txtClaimedLandArea);
        }

        private void UpdateBanglaNumber(System.Windows.Controls.TextBox textBox)
        {
            textBox.TextChanged -= txtSurveyLandArea_TextChanged;
            textBox.TextChanged -= txtDesiredLandArea_TextChanged;
            textBox.TextChanged -= txtClaimedLandArea_TextChanged;
            string banglaNumber = CustomFunctions.UnicodeNumEng2Ban(textBox.Text);
            textBox.Text = banglaNumber;
            textBox.CaretIndex = banglaNumber.Length;
            textBox.TextChanged += txtSurveyLandArea_TextChanged;
            textBox.TextChanged += txtDesiredLandArea_TextChanged;
            textBox.TextChanged += txtClaimedLandArea_TextChanged;
        }
        private void UpdateClaimedLandArea()
        {
            double surveyArea = ConvertBanglaToDouble(txtSurveyLandArea.Text);
            double desiredArea = ConvertBanglaToDouble(txtDesiredLandArea.Text);
            double claimedArea = surveyArea - desiredArea;
            txtClaimedLandArea.Text = CustomFunctions.UnicodeNumEng2Ban(claimedArea.ToString());
        }

        private double ConvertBanglaToDouble(string banglaNumber)
        {
            var banglaToEnglishMap = new Dictionary<char, char> // Mapping 
            {
                { '০', '0' }, { '১', '1' }, { '২', '2' }, { '৩', '3' },
                { '৪', '4' }, { '৫', '5' }, { '৬', '6' }, { '৭', '7' },
                { '৮', '8' }, { '৯', '9' }
            };

            var englishNumber = new string(banglaNumber.Select(c => banglaToEnglishMap.ContainsKey(c) ? banglaToEnglishMap[c] : c).ToArray());
            double.TryParse(englishNumber, out double result);
            return result;
        }

        private void txt_GotFocus(object sender, RoutedEventArgs e)
        {
            WatermarkTextBox wtxtBox = sender as WatermarkTextBox;
            wtxtBox.BorderBrush = Brushes.SteelBlue;
        }


        private async Task<bool> IsertValidation()
        {
            this.matchingUsers.Clear();
            this.Reguserinf.Clear();
            string usrname = this.usrnamereg.Text.Trim();
            string usrphone = this.mbnum.Text.Trim();
            string nid = this.txtRegnid.Text.Trim();
            Random random = new Random();
            int otpCode = random.Next(100000, 999999);
            string GeneratenewOtp = otpCode.ToString();
            var usr1a = new CustomClasses.PublicUserInfo()
            {
                pubusrid = "NEWID",
                usrname = usrname,
                usrnid = nid,
                usrphone = usrphone,
                usrpwd = "",
                usrcaptcha = "",
                usrmsgotp = GeneratenewOtp,
                usrrmrk = "নতুন ব্যবহারকারী নিবন্ধন"

            };

            var lst1 = new List<CustomClasses.PublicUserInfo>();
            lst1.Add(usr1a);
            var tbl1 = CustomFunctions.ListToDataTable(lst1);
            tbl1.TableName = "tbl1";
            System.Data.DataSet ds1 = new System.Data.DataSet("ds1");
            ds1.Tables.Add(tbl1);
            var pap2 = uimLsc1.SetParamLscUpdatePublicUser(CompCode: "0000", pubusrid1a: usr1a.pubusrid, pubusrds1a: ds1);
            string JsonDs2a = await WpfProcessClass.GetDlrsAppJsonData(pap2);

            if (JsonDs2a != null)
            {

                this.modalFormPart01.Visibility = Visibility.Collapsed;
                this.modalFormPart03.Visibility = Visibility.Visible;
                //this.otppanel.Visibility = Visibility.Visible;
                this.Reguserinf = CustomFunctions.JsonStringToList<CustomClasses.PublicUserInfo>(JsonDs2a, "Table");
                this.matchingUsers = Reguserinf.Where(item => item.usrnid == nid).ToList();
                //DateTime currentTime = DateTime.Now;


                //if (matchingUsers[0].usrotptime.AddMinutes(10) < currentTime)
                //{
                //    await GenerateNewOtp();
                //}

                //else
                //{

                //    string getOtp = matchingUsers[0].usrmsgotp.ToString().Trim();
                //    string smsbody = $"ও.টি.পি {getOtp} ভূমি রেকর্ড ও জরিপ অধিদপ্তর".Trim();
                //    string PHONENUM = matchingUsers[0].usrphone.ToString();
                //    await SendSmsAsync(smsbody, PHONENUM);
                //}

            }

            return await Task.FromResult(true);
        }


        private async Task<bool> GenerateNewOtp()
        {

            string usrname = this.usrnamereg.Text.Trim();
            string usrphone = this.mbnum.Text.Trim();
            string nid = this.txtRegnid.Text.Trim();

            Random random = new Random();
            int otpCode = random.Next(100000, 999999);
            string GeneratenewOtp = otpCode.ToString();
            var usr1a = new CustomClasses.PublicUserInfo()
            {
                pubusrid = this.matchingUsers[0].pubusrid.ToString(),
                usrname = usrname,
                usrnid = nid,
                usrphone = usrphone,
                usrpwd = "",
                usrcaptcha = "",
                usrmsgotp = GeneratenewOtp,
                usrrmrk = "নতুন ব্যবহারকারী নিবন্ধন"

            };


            var lst1 = new List<CustomClasses.PublicUserInfo>();
            lst1.Add(usr1a);
            var tbl1 = CustomFunctions.ListToDataTable(lst1);
            tbl1.TableName = "tbl1";
            System.Data.DataSet ds1 = new System.Data.DataSet("ds1");
            ds1.Tables.Add(tbl1);
            var pap2 = uimLsc1.SetParamLscUpdatePublicUser(CompCode: "0000", pubusrid1a: usr1a.pubusrid, pubusrds1a: ds1);
            string JsonDs2a = await WpfProcessClass.GetDlrsAppJsonData(pap2);

            if (JsonDs2a != null)
            {

                this.modalFormPart01.Visibility = Visibility.Collapsed;
                this.otppanel.Visibility = Visibility.Visible;
                this.Reguserinf = CustomFunctions.JsonStringToList<CustomClasses.PublicUserInfo>(JsonDs2a, "Table");
                this.matchingUsers = Reguserinf.Where(item => item.usrnid == nid).ToList();
                DateTime currentTime = DateTime.Now;
                string getOtp = matchingUsers[0].usrmsgotp.ToString().Trim();
                string smsbody = $"ও.টি.পি {getOtp} ভূমি রেকর্ড ও জরিপ অধিদপ্তর".Trim();
                string PHONENUM = matchingUsers[0].usrphone.ToString();
                await SendSmsAsync(smsbody, PHONENUM);

            }


            return await Task.FromResult(true);
        }

        private async void btnRegSv_Click(object sender, RoutedEventArgs e)
        {

            try
            {
                string usrname = this.usrnamereg.Text.Trim();
                string usrphone = this.mbnum.Text.Trim();
                string usrnid = this.txtRegnid.Text.Trim();
                string dateofbirth = this.UserBirthDate.Text.Trim().ToString();
                if (string.IsNullOrEmpty(usrname))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক আবেদনকারীর নাম দিন", "সতর্কবার্তা ", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(usrnid))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক জাতীয় পরিচয় পত্র নম্বর দিন", "সতর্কবার্তা ", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!Regex.IsMatch(usrnid, "^(\\d{10}|\\d{13}|\\d{17})$"))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("জাতীয় পরিচয় পত্র নম্বর অবশ্যই ১০, ১৩ অথবা ১৭ সংখ্যার হতে হবে।", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(usrphone))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক মোবাইল নম্বর দিন", "সতর্কবার্তা ", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!Regex.IsMatch(usrphone, "^(\\d{11})$"))
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("মোবাইল নম্বর অবশ্যই ১১ সংখ্যার হতে হবে।", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var pap1 = uimLsc1.SetParamUserRegAttemptInfo(CompCode: "0000", usrnid: usrnid);
                string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);
                if (JsonDs1a != null)
                {
                    Xceed.Wpf.Toolkit.MessageBox.Show("এই এনআইডি দিয়ে ইতিমধ্যে ব্যবহারকারী রয়েছে.", "সতর্কবার্তা ", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                await IsertValidation();
                // await retrivenid(usrnid, dateofbirth);

            }
            catch (Exception ex)
            {
                throw new Exception($"Exception during token request: {ex.Message}");
            }


        }




        //public async Task<bool> retrivenid(string usernid, string userbirthdate)

        //{
        //    string token = await GetAuthorizationForVerifyNidAsyn();
        //    if (string.IsNullOrEmpty(token))
        //    {
        //        Console.WriteLine("Failed to get Token.");
        //        return false;
        //    }
        //    using (HttpClient client = new HttpClient())
        //    {
        //        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        //        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        //        var smsData = new
        //        {
        //            dateOfBirth = userbirthdate,
        //            nid = usernid,

        //        };

        //        string apiUrl = "https://lsg-micro-api.land.gov.bd/api/broker-service/nid/details-v1";
        //        string json = JsonConvert.SerializeObject(smsData);
        //        StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

        //        HttpResponseMessage response = await client.PostAsync(apiUrl, content);
        //        string responseBody = await response.Content.ReadAsStringAsync();
        //        dynamic res = JsonConvert.DeserializeObject(responseBody);

        //        if (response.IsSuccessStatusCode == true && res.success==true)
        //        {
        //            JObject jsonObject = JObject.Parse(responseBody);
        //            string mobile = jsonObject["data"]?["mobile"]?.ToString() ?? "N/A";

        //            if (this.mbnum.Text.Trim().ToString() == mobile)

        //            {
        //                await IsertValidation();

        //            }
        //        }

        //        else if(response.IsSuccessStatusCode == true && res.success==false)
        //        {

        //            Xceed.Wpf.Toolkit.MessageBox.Show("কোনো নিবন্ধন তথ্য পাওয়া যায় নাই,ধন্যবাদ");
        //            return false; 
        //        }

        //        return response.IsSuccessStatusCode;
        //    }

        //    //  return await Task.FromResult(true);
        //}


        public async Task<bool> GetotpNum(string PhoneNum)
        {
            Random random = new Random();
            int otpCode = random.Next(100000, 999999);
            return await Task.FromResult(true);

        }


        //    public async Task<string> GetAuthorizationForVerifyNidAsyn()
        //    {
        //        string tokenUrl = "https://idp.land.gov.bd/auth/realms/prod/protocol/openid-connect/token";

        //        var tokenRequestBody = new Dictionary<string, string>
        //{
        //    { "client_id", "pritthi-land-nid" },
        //    { "client_secret", "GSKig7a07TemJYVS1IiYntslCoV3FtRX" },
        //    { "grant_type", "client_credentials" }
        //};

        //        var tokenContent = new FormUrlEncodedContent(tokenRequestBody);

        //        try
        //        {
        //            using (var client = new HttpClient())
        //            {

        //                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //                HttpResponseMessage tokenResponse = await client.PostAsync(tokenUrl, tokenContent);
        //                if (tokenResponse.IsSuccessStatusCode)
        //                {
        //                    string tokenResponseBody = await tokenResponse.Content.ReadAsStringAsync();
        //                    var tokenData = JsonConvert.DeserializeObject<dynamic>(tokenResponseBody);
        //                    return tokenData.access_token;
        //                }
        //                else
        //                {
        //                    throw new Exception($"Token request failed with status code: {tokenResponse.StatusCode}");
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            throw new Exception($"Exception during token request: {ex.Message}");
        //        }
        //    }


        private void clearcontents()
        {

            this.usrnamereg.Clear();
            this.txtRegnid.Clear();
            this.mbnum.Clear();
            this.passwordreg01.Clear();
            this.passwordreg02.Clear();
            this.UserBirthDate.Uid = string.Empty;
            this.UserBirthDate.Text = string.Empty;
            this.gridreginfo.Visibility = Visibility.Collapsed;


        }

        private void txtnewApplication01_Checked(object sender, RoutedEventArgs e)
        {
            this.gridreginfo.Visibility = Visibility.Visible;
            this.modalFormPart01.Visibility = Visibility.Visible;
            //this.otppanel.Visibility = Visibility.Collapsed;
            this.applicationFormPart.IsEnabled = true;
            this.txtexistApplication01.IsChecked = false;
        }

        private void txtnewApplication01_Unchecked(object sender, RoutedEventArgs e)
        {
            this.gridreginfo.Visibility = Visibility.Collapsed;
            this.applicationFormPart.IsEnabled = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.txtnewApplication01.IsChecked = false;
            ClearTextBoxes(modalFormPart01);

        }
        private void ClearTextBoxes(DependencyObject parent)
        {

            foreach (var child in LogicalTreeHelper.GetChildren(parent).OfType<DependencyObject>())
            {
                if (child is WatermarkTextBox textBox)
                {
                    textBox.Clear();
                }
                else
                {
                    ClearTextBoxes(child);
                }
            }
        }


        private bool isTextNumeric(string text)
        {

            return Regex.IsMatch(text, "^[0-9]+$");
        }

        private void usrnamereg_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {

            if (!Regex.IsMatch(e.Text, "^[A-Za-z .]+$"))
            {
                e.Handled = true;
            }
        }

        private void txtexistApplication01_Checked(object sender, RoutedEventArgs e)
        {
            this.stkprenid.Visibility = Visibility.Visible;
        }

        private void txtexistApplication01_Unchecked(object sender, RoutedEventArgs e)
        {
            this.stkprenid.Visibility = Visibility.Collapsed;
            this.txtApplicationUserId.Text = string.Empty;
            this.txtApplicationUserName.Text = string.Empty;
            this.txtApplicationNid.Text = string.Empty;

        }

        private void txtApplicationNid_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!NumberRegex.IsMatch(e.Text))
            {
                e.Handled = true;
                Xceed.Wpf.Toolkit.MessageBox.Show("শুধুমাত্র সংখ্যায় লিখুন।", "সতর্কতা", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void pubidcreate01_Click(object sender, RoutedEventArgs e)
        {
            this.Reguserinf.Clear();
            string nid = this.txtApplicationNid.Text.Trim();
            var pap1 = uimLsc1.SetParamUserRegAttemptInfo(CompCode: "0000", usrnid: nid);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

            if (JsonDs1a == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("কোন ব্যবহারকারী পাওয়া যায় নাই.", "সতর্কবার্তা ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            this.Reguserinf = CustomFunctions.JsonStringToList<CustomClasses.PublicUserInfo>(JsonDs1a, "Table");
            this.matchingUsers = Reguserinf.Where(item => item.usrnid == nid).ToList();
            this.txtApplicationUserId.Text = matchingUsers[0].pubusrid;
            this.txtApplicationUserId.Uid = matchingUsers[0].pubusrid;
            this.txtApplicationUserName.Text = matchingUsers[0].usrname;
            this.txtApplicationUserName.Uid = matchingUsers[0].usrname;
        }

        private void txtPrsEmail_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {

            var allowedRegex = new Regex(@"[a-z0-9._%+-@]");
            if (!allowedRegex.IsMatch(e.Text))
            {
                e.Handled = true;
                Xceed.Wpf.Toolkit.MessageBox.Show(
                    "ইমেইল সঠিকভাবে লিখুন এবং শুধুমাত্র ইংরেজি অক্ষর এবং সংখ্যা ব্যবহার করুন।",
                    "সতর্কতা",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
            }

        }

        private void PersonNameIsBangla_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {

            if (!BanglaRegex.IsMatch(e.Text))
            {
                e.Handled = true;
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহ করে ব্যাক্তির নাম বাংলা অক্ষর লিখুন।", "সতর্কতা", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void nidchBox_Checked(object sender, RoutedEventArgs e)
        {

            this.txtPrsNidNum.IsEnabled = false;
            this.txtPrsNidNum.Background = Brushes.LightGray;
            this.dobPanel.Visibility = Visibility.Visible;
        }

        private void nidchBox_Unchecked(object sender, RoutedEventArgs e)
        {

            this.txtPrsNidNum.IsEnabled = true;
            this.txtPrsNidNum.Background = Brushes.AliceBlue;
            this.dobPanel.Visibility = Visibility.Collapsed;
        }

        private void usrnamereg_TextChanged(object sender, TextChangedEventArgs e)
        {
            var textBox = sender as System.Windows.Controls.TextBox;
            if (textBox != null)
            {
                string currentText = textBox.Text;
                string filteredText = Regex.Replace(currentText, "[^A-Za-z .]", "");
                if (currentText != filteredText)
                {
                    textBox.Text = filteredText;
                    textBox.CaretIndex = filteredText.Length;
                }
            }
        }

        private void cheakotp_Click(object sender, RoutedEventArgs e)
        {

            if (this.otpbox01.Text.Trim().ToString() == this.matchingUsers[0].usrmsgotp.ToString())
            {
                this.otppanel.Visibility = Visibility.Collapsed;
                this.modalFormPart03.Visibility = Visibility.Visible;

            }

        }

        private async void savepubinf_Click(object sender, RoutedEventArgs e)
        {
            string usrname = this.usrnamereg.Text.Trim();
            string usrphone = this.mbnum.Text.Trim();
            string usrnid = this.txtRegnid.Text.Trim();
            string usrpass = this.passwordreg01.Password.Trim();
            string usrpass01 = this.passwordreg02.Password.Trim();

            if (string.IsNullOrEmpty(usrpass))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক  পাসওয়ার্ড দিন", "সতর্কবার্তা ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(usrpass) || usrpass != usrpass01)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক একই পাসওয়ার্ড দিন", "সতর্কবার্তা ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string nid = this.txtRegnid.Text.Trim();

            string hashPass = CustomFunctions.EncodePassword(usrpass);
            var usr1a = new CustomClasses.PublicUserInfo()
            {
                pubusrid = this.matchingUsers[0].pubusrid.ToString(),
                usrname = usrname,
                usrnid = nid,
                usrphone = usrphone,
                usrpwd = hashPass,
                usrcaptcha = "",
                usrmsgotp = this.matchingUsers[0].usrmsgotp.ToString(),
                usrrmrk = "নতুন ব্যবহারকারী নিবন্ধন"

            };



            var lst1 = new List<CustomClasses.PublicUserInfo>();
            lst1.Add(usr1a);
            var tbl1 = CustomFunctions.ListToDataTable(lst1);
            tbl1.TableName = "tbl1";
            System.Data.DataSet ds1 = new System.Data.DataSet("ds1");
            ds1.Tables.Add(tbl1);
            var pap2 = uimLsc1.SetParamLscUpdatePublicUser(CompCode: "0000", pubusrid1a: usr1a.pubusrid, pubusrds1a: ds1);
            string JsonDs2a = await WpfProcessClass.GetDlrsAppJsonData(pap2);
            if (JsonDs2a == null)
                return;


            this.txtApplicationUserId.Text = this.matchingUsers[0].pubusrid.ToString();
            this.txtApplicationUserName.Text = this.matchingUsers[0].usrname.ToString();
            clearcontents();
            Xceed.Wpf.Toolkit.MessageBox.Show("আপনার নিবন্ধন সম্পন্ন হয়েছে", "ধন্যবাদ", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void ResendOtp_Click(object sender, RoutedEventArgs e)
        {
            DateTime currentTime = DateTime.Now; // Get current system time

            if (matchingUsers.Count > 0)
            {
                DateTime otptime = matchingUsers[0].usrotptime; // Assuming rowtime is DateTime


                if (otptime.AddMinutes(10) < currentTime)
                {
                    await GenerateNewOtp();

                }
                else
                {
                    string getOtp = matchingUsers[0].usrmsgotp.ToString().Trim();
                    string smsbody = $"ও.টি.পি {getOtp} ভূমি রেকর্ড ও জরিপ অধিদপ্তর".Trim();
                    string PHONENUM = matchingUsers[0].usrphone.ToString();
                    await SendSmsAsync(smsbody, PHONENUM);

                }
            }
        }



        private void Userbirthdate_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {

            string DateValue = this.Userbirthdateset.Text;
            this.UserBirthDate.Uid = DateValue;
            this.UserBirthDate.Text = DateValue;
        }

        private async void caseDraftBtn_Click(object sender, RoutedEventArgs e)
        {
            if (this.dgvApplicant.ItemsSource == null || this.dgvOpponent.ItemsSource == null)
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক বাদী-বিবাদী  নির্বাচন করুন ", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(this.txtDesiredLandArea.Text) || string.IsNullOrEmpty(this.txtSurveyLandArea.Text))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক প্রাপ্ত এবং পাপ্য জমির পরিমান উল্লেখ করুন ", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(this.txtLandOwnershipDesc.Text) || string.IsNullOrEmpty(this.txtCauoseOfCase.Text))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক মালিকানা সত্ত্বের বিবরণ এবং মামলা দায়ের কারণ উল্লেখ করুন ", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(this.txtApplicationUserId.Text))
            {
                Xceed.Wpf.Toolkit.MessageBox.Show("অনুগ্রহপূর্বক নিবন্ধন তথ্য দিন", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            List<CustomReportClasses.CaseDraftInfoModel> caseInfoList = new List<CustomReportClasses.CaseDraftInfoModel>();
            List<CustomReportClasses.ReportGeneralInfo> list3 = await WpfProcessClass.GetRptGenInfo(ServerTime: DateTime.Now);


            caseInfoList.Add(new CustomReportClasses.CaseDraftInfoModel
            {
                Dist = parentControl.autoDistSearch.SelectedText.ToString(),
                Thana = parentControl.autoThanaSearch.SelectedText.ToString(),
                Mouza = parentControl.autoMouzaSearch.SelectedText.ToString(),
                Sheet = parentControl.autoSheetSearch.SelectedText.ToString(),
                Dag = parentControl.autoDagSearch.SelectedText.ToString(),
                DpKhatnum = this.autoBdsDpKhatianSearch.Text.ToString(),
                CaseSide = this.autoSideTypeSearch.SelectedText.ToString(),
                SDag = this.spltblk.Text,
                SurveyLand = this.txtSurveyLandArea.Text,
                DesiredLand = this.txtDesiredLandArea.Text,
                ClaimedArea = this.txtClaimedLandArea.Text,
                OwnerDesc = this.txtLandOwnershipDesc.Text,
                CseCause = this.txtCauoseOfCase.Text
            });


            var reportDataSet = new List<object> { ListApply01Applicant, ListApply01Opponent, caseInfoList, matchingUsers };
            LocalReport rpt1 = await CaseReportSetup.GetLocalReport("CaseInfo.RptObjectDraft", reportDataSet, null, list3);
            await WpfProcessClass.ViewReportInWindow(rpt1: rpt1, WindowTitle1: "WindowTitle1", RptDisplayMode: "PrintLayout");


        }

        private async void btnCancel02_Click(object sender, RoutedEventArgs e)
        {
            string nid = this.txtRegnid.Text.Trim();
            var pap1 = uimLsc1.SetParamInfoForPubDelete(CustomBaseInfo.AppComCode, nid);
            string JsonDs1a = await WpfProcessClass.GetDlrsAppJsonData(pap1);

            if (JsonDs1a == null)
                return;

            Xceed.Wpf.Toolkit.MessageBox.Show("আপনার রেজিস্ট্রেশন বাতিল করা হয়েছে,পুনরায় চেষ্টা করুন", "সতর্কবার্তা", MessageBoxButton.OK, MessageBoxImage.Warning);
        }


    }
}
