using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dlrs02ServiceLib
{
    public class DlrsApiIpnRepClases
    {
        public class SearchTransactionRequest
        {
            public string tranid { get; set; } = string.Empty;
            public string transDate { get; set; } = string.Empty; // format: yyyy-MM-dd
        }

        public class IpnResponseModel
        {
            public string secure_token { get; set; }
            public string msg_code { get; set; }
            public string msg_det { get; set; }
            public string req_timestamp { get; set; }
            public BasicInfo basic_Info { get; set; }
            public CustInfo cust_info { get; set; }
            public TrnxInfo trnx_info { get; set; }
            public PiDetInfo pi_det_info { get; set; }
        }

        public class BasicInfo
        {
            public string mer_reg_id { get; set; }
            public string ipn_info { get; set; }
            public string redirect_to { get; set; }
            public string dgtl_sign { get; set; }
            public string ord_desc { get; set; }
            public string remarks { get; set; }
        }

        public class CustInfo
        {
            public string cust_id { get; set; }
            public string cust_name { get; set; }
            public string cust_mobo_no { get; set; }
            public string cust_email { get; set; }
            public string cust_mail_addr { get; set; }
        }

        public class TrnxInfo
        {
            public string trnx_amt { get; set; }
            public string trnx_id { get; set; }
            public string mer_trnx_id { get; set; }
            public string curr { get; set; }
            public string pi_trnx_id { get; set; }

            [JsonProperty("pi _charge")]
            public string pi__charge { get; set; }

            public string ekpay_charge { get; set; }
            public string pi_discount { get; set; }
            public string total_ser_chrg { get; set; }
            public string discount { get; set; }
            public string promo_discount { get; set; }
            public string total_pabl_amt { get; set; }
        }

        public class PiDetInfo
        {
            public string pay_timestamp { get; set; }
            public string pi_name { get; set; }
            public string pi_type { get; set; }
            public string card_holder_name { get; set; }
            public string pi_number { get; set; }

            [JsonProperty("pi_gateway ")]
            public string pi_gateway { get; set; }
        }


        public class dbipnres
        {
            public string trnid { get; set; }
            public string trnstat { get; set; }

        }

        public class DlrsIpnResponse
        {
            public string ack_code { get; set; }
            public string ack_msg { get; set; }
            public string ack_timestamp { get; set; }
        }
    }
}

