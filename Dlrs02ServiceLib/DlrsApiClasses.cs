using Dlrs00EntityLib;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static Dlrs00EntityLib.CustomClasses;
using static Dlrs00EntityLib.CustomClasses.UserInterfaceAuth;

namespace Dlrs02ServiceLib
{
    class DlrsApiClasses
    {
    }
    public class DlrsApiCustomConfigInfo
    {
        public string? ApiSecretKey { get; set; } = "XXXXXXX";
        public string? AppVerifyType { get; set; } = "SMSCODE"; // "QRCODE"
        public string? AppVersion { get; set; } = "999999.9";
        public string? AppModuleID { get; set; } = "";// LandSurveyGeneral"; //"LandSurveyAdmin" //LsWebGeneral
        public string? AppRuntimeMode { get; set; } = "Integrated"; // "Individual"
        public double? AppTokenExpiryMin { get; set; } = 10.00;
    }

    public class Customer
    {
        public string CustName { get; set; }
        public string CustEmail { get; set; }
        public string CustPhone { get; set; }
        public string CustNid { get; set; }
        public DateTime CustDob { get; set; }

    }

    public class PaymentTokenResponse
    {
        public string secure_token { get; set; }
        public string token_exp_time { get; set; }
        public string msg_code { get; set; }
        public string msg_det { get; set; }
        public string ack_tstamp { get; set; }
    }

    public class EkpayChallanResponse
    {
        public string REQUEST_ID { get; set; }
        public string REF_DATE { get; set; }
        public string REF_NO { get; set; }
        public string STATUS { get; set; }
        public string SCROLL_NO { get; set; }
        public string MESSAGE { get; set; }
        public string APPLICANT_NAME { get; set; }
        public string TRANAMOUNT { get; set; }
        public string ack_timestamp { get; set; }
        public string ekPayTrxId { get; set; }
    }

    public class PaymentResponse
    {

        public string Status { get; set; }
        public string Message { get; set; }
        public string Token { get; set; }
        public string TransactionId { get; set; }
        public string TokenExpireTime { get; set; }
        public string RedirectUrl { get; set; }
        public string ResultPageUrl { get; set; }
        public string Response { get; set; }
        public string amount { get; set; }
    }

    public class PaymentRequest
    {
        public Customer Customer { get; set; }
        public List<Khatian> KhatianList { get; set; }
    }

    [Serializable]
    public class Khatian
    {
        public string unitcod { get; set; }
        public string KhtNum { get; set; }
        public string Mouza { get; set; }
        public string Owner { get; set; }
        public string Division { get; set; }
        public string District { get; set; }
        public string Upazila { get; set; }
        public string Survey { get; set; }
    }

    public class Transaction
    {
        public string trnid { get; set; }
        public string trnstat { get; set; }
    }
    public class TransactionResponse
    {
        public List<Transaction> Table { get; set; }
    }
    public class Table1
    {
        public string TRNID { get; set; }
        public string EKTRNID { get; set; }
        public string EKPAYTRID { get; set; }
        public string CUSTINF { get; set; }
        public object KHATINF { get; set; }
        public string EKPAYINIRES { get; set; }
        public string EKPAYIPNREQ { get; set; }
        public string DLRSIPNRES { get; set; }
        public string AMMOUNT { get; set; }
        public string TRNSTAT { get; set; }
        public string CHLREQID { get; set; }
        public DateTime CHLDATE { get; set; }
        public object CHLRESP { get; set; }
        public int ROWID { get; set; }
        public DateTime ROWTIME { get; set; }
    }

    public class RootObject
    {
        public List<Table1> Table { get; set; }
    }

}
