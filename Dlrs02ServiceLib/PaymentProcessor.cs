using Dlrs00EntityLib;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dlrs00EntityLib.CustomClasses;

namespace Dlrs02ServiceLib
{
    public static class PaymentProcessor
    {

        public static async Task<CustomClasses.DlrsApiAccParms> SaveTransactionInfo(string transactionId, string token, Dlrs02ServiceLib.PaymentTokenResponse responsebody)
        {

            DataSet ds1 = new DataSet("ds1");
            DataTable tbl1 = new DataTable("tbl1");
            tbl1.Columns.Add("secure_token", typeof(string));
            tbl1.Columns.Add("token_exp_time", typeof(string));
            tbl1.Columns.Add("msg_code", typeof(string));
            tbl1.Columns.Add("msg_det", typeof(string));
            tbl1.Columns.Add("ack_tstamp", typeof(string));

            DataRow row1 = tbl1.NewRow();
            row1["secure_token"] = responsebody.secure_token ?? "";
            row1["token_exp_time"] = responsebody.token_exp_time ?? "";
            row1["msg_code"] = responsebody.msg_code ?? "";
            row1["msg_det"] = responsebody.msg_det ?? "";
            row1["ack_tstamp"] = responsebody.ack_tstamp ?? "";
            tbl1.Rows.Add(row1);
            ds1.Tables.Add(tbl1);

            var pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = "0000",
                ProcID = "KEY_SYS_KHATSELL01", // use your preferred ProcID
                parm01 = transactionId,
                parmJson1 = JsonConvert.SerializeObject(ds1, Formatting.Indented),
                ds1nam = ds1.DataSetName
            };

            return pap1;

        }

        public static async Task<CustomClasses.DlrsApiAccParms> SaveParamChallanRes01(ChallanresPonse01 challanres, string transid)
        {
            DataSet ds1 = new DataSet("ds1");
            DataTable tbl1 = new DataTable("tbl1");
            tbl1.Columns.Add("REQUEST_ID", typeof(string));
            tbl1.Columns.Add("REF_DATE", typeof(string));
            tbl1.Columns.Add("REF_NO", typeof(string));
            tbl1.Columns.Add("STATUS", typeof(string));
            tbl1.Columns.Add("SCROLL_NO", typeof(string));
            tbl1.Columns.Add("MESSAGE", typeof(string));
            tbl1.Columns.Add("APPLICANT_NAME", typeof(string));
            tbl1.Columns.Add("TRANAMOUNT", typeof(string));
            tbl1.Columns.Add("ack_timestamp", typeof(string));
            tbl1.Columns.Add("ekPayTrxId", typeof(string));

            DataRow row1 = tbl1.NewRow();
            row1["REQUEST_ID"] = challanres.REQUEST_ID ?? "";
            row1["REF_DATE"] = challanres.REF_DATE ?? "";
            row1["REF_NO"] = challanres.REF_NO ?? "";
            row1["STATUS"] = challanres.STATUS ?? "";
            row1["SCROLL_NO"] = challanres.SCROLL_NO ?? "";
            row1["MESSAGE"] = challanres.MESSAGE ?? "";
            row1["APPLICANT_NAME"] = challanres.APPLICANT_NAME ?? "";
            row1["TRANAMOUNT"] = challanres.TRANAMOUNT ?? "";
            row1["ack_timestamp"] = challanres.ack_timestamp != default(DateTime)
               ? challanres.ack_timestamp.ToString("yyyy-MM-dd HH:mm:ss")
               : "";

            row1["ekPayTrxId"] = challanres.ekPayTrxId ?? "";

            tbl1.Rows.Add(row1);
            ds1.Tables.Add(tbl1);


            var pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = "0000",
                ProcID = "KEY_SYS_KHATSELL_SAVE_ECHALANRES01", // use your preferred ProcID
                parm01 = transid,
                parmJson1 = JsonConvert.SerializeObject(ds1, Formatting.Indented),
                ds1nam = ds1.DataSetName

            };

            return pap1;
        }

        public static async Task<CustomClasses.DlrsApiAccParms> GenerateChlrninfo(string transid)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = "0000",
                ProcID = "KEY_SYS_KHATSELL_GenRequId_CHL02", // use your preferred ProcID
                parm01 = transid,
            };

            return pap1;

        }


        public static async Task<CustomClasses.DlrsApiAccParms> GetTransactionById(string transid)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = "0000",
                ProcID = "KEY_SYS_KHATSELL_INF01", // use your preferred ProcID
                parm01 = transid,
            };

            return pap1;

        }


        public static async Task<string> GetEkpayTokenAsync()
        {
            using (var client = new HttpClient())
            {
                var tokenUrl = "https://ekpay.gov.bd/echallan/api/authenticate";

                var tokenRequest = new
                {
                    username = "dlrs_challan",
                    key = "xN2!qzO#"
                };

                var tokenJson = JsonConvert.SerializeObject(tokenRequest);
                var tokenContent = new StringContent(tokenJson, Encoding.UTF8, "application/json");
                var tokenResponse = await client.PostAsync(tokenUrl, tokenContent);
                var tokenResult = await tokenResponse.Content.ReadAsStringAsync();

                dynamic tokenData = JsonConvert.DeserializeObject(tokenResult);
                return tokenData?.jwt_token;
            }
        }
    }
}
