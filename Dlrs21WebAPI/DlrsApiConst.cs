using Dlrs00EntityLib;
using Dlrs02ServiceLib;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Security.Cryptography;
using Newtonsoft.Json;
using System.Data;
using System.Net;

namespace Dlrs21WebAPI
{
    public class DlrsApiConst
    {
        public const string Issuer = "DlrsUser01";
        public const string Audience = "DlrsApiUser";
        public static string key = GetSecreatKey();// "28216481291932476666777888333-888-777";// "this is my custom Secret key for authentication";//"282164812919324767788";

        public const string AuthSchemes = "Identity.Application" + "," + JwtBearerDefaults.AuthenticationScheme;

        private static string GetSecreatKey()
        {
            byte[] keyBytes = new byte[64]; // 512-bit key
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(keyBytes);
            }
            string secretKey = Convert.ToBase64String(keyBytes);
            return secretKey;
        }
     
        public async Task<List<string>> GetZoneList(CustomClasses.ZoneKeyInfo model)
        {
            DlrsApiCustomConfigInfo config1 = DlrsApiCustomFuns.GetApiCustomConfig();

            List<string?> lstCfg1 = new List<string?>();
            if (config1.ApiSecretKey != null && model.ZoneKey == config1.ApiSecretKey)
            {
                lstCfg1.Add(config1.AppVerifyType);
                lstCfg1.Add(config1.AppVersion);
                lstCfg1.Add(config1.AppModuleID);
                lstCfg1.Add(config1.AppRuntimeMode);

                var zones = new List<string>()
                {
                "4105,ঢাকা জোন (DHAKA)",
                "4111,চট্টগ্রাম জোন (CHATTOGRAM)",
                "4116,কুমিল্লা জোন (CUMILLA)",
                "4121,নোয়াখালী জোন (NOAKHALI)",
                "4126,রাজশাহী জোন (RAJSHAHI)",
                "4131,বগুড়া জোন (BOGURA)",
                "4136,বরিশাল জোন (BARISHAL)",
                "4141,খুলনা জোন (KHULNA)",
                "4146,সিলেট জোন (SYLHET)",
                "4151,দিনাজপুর জোন (DINAJPUR)",
                "4156,পাবনা জোন (PABNA)",
                "4161,পটুয়াখালী জোন (PATUAKHALI)",
                "4166,যশোর জোন (JASHORE)",
                "4171,ময়মনসিংহ জোন (MYMENSHINGH)",
                "4176,জামালপুর জোন (JAMALPUR)",
                "4181,টাংগাইল জোন (TANGAIL)",
                "4186,রংপুর জোন (RANGPUR)",
                "4191,ফরিদপুর জোন (FARIDPUR)",
                "4198,দিয়ারা জরিপ (DIARA-SURVEY)",
                "4103,ডি.এল.আর.এস প্রেস (DLRS PRESS)"
                //"4101,নমুনা জোন (DEMO)"
                };
                if(config1.AppModuleID.ToUpper().Contains("GENERAL"))
                    lstCfg1 = lstCfg1.Union(zones).ToList();
            }
            return await Task.FromResult(lstCfg1);
        }

        public async Task<CustomClasses.JwtTokenInfo> CreateToken(CustomClasses.JwtTokenUser model)
        {
            CustomClasses.JwtTokenInfo tokeninf = new CustomClasses.JwtTokenInfo();
            try
            {
                string[] userzone1 = model.UserId.Split(',');
                string userid1 = userzone1[0];
                string zoneid1 = "0000";
                string zoneKey1 = "";
                string termsl1 = "UNKNOWN";
                //string appcat1 = "DESKTOP";
                if (userzone1.Length > 1)
                    zoneKey1 = userzone1[1];

                if (userzone1.Length > 2)
                    zoneid1 = userzone1[2];

                if (userzone1.Length > 3)
                    termsl1 = userzone1[3];
              
                //if (userzone1.Length > 4)
                //    appcat1 = userzone1[4];

                DlrsApiCustomConfigInfo config1 = DlrsApiCustomFuns.GetApiCustomConfig();
                
                string? parm05a = "";
                string? parm06a = "";
                string? parm07a = "";
                //---For Recreate Alternet Token ------------------
                if (model.Password.Length > 30)
                {
                    string newSecretid1n = CustomFunctions.StrDecompress(model.Password);
                    string newSecretid2n = new String(newSecretid1n.ToCharArray().Reverse().ToArray());
                    string[] SecretArray1 = newSecretid2n.Split(',');
                    string sesotp1 = SecretArray1[2];
                    zoneKey1 = SecretArray1[3];
                    model.Password = SecretArray1[4];
                    parm05a = userzone1[1];
                    parm06a = sesotp1;
                    parm07a = "RTKN-" + config1.AppVersion;
                }
                //---------------------                
                tokeninf.UserId = userzone1[0];
                tokeninf.Password = "NotApplicable";
                if (config1.ApiSecretKey == null || zoneKey1.Length == 0 || zoneKey1 != config1.ApiSecretKey
                    || (config1.AppModuleID.ToUpper().Contains("SURVEYGENERAL") && zoneid1 == "0000"))
                {
                    tokeninf.ExpiryMinutes = 0.00;
                    tokeninf.istokenstr = false;
                    tokeninf.tokenstr = "";
                    tokeninf.createtime = DateTime.UtcNow;
                    tokeninf.expirytime = DateTime.UtcNow;
                    tokeninf.tokenmsg = "Failed to create token by condition";
                }
                else
                {
                    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(DlrsApiConst.key));
                    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                    tokeninf.createtime = DateTime.UtcNow;
                    double incr1 = (config1.AppModuleID.ToUpper().Contains("WEB") ? 20.00 : 1.00);
                    tokeninf.expirytime = DateTime.UtcNow.AddMinutes((double)(config1.AppTokenExpiryMin ?? 0.00) * incr1);
                    var token = new JwtSecurityToken(DlrsApiConst.Issuer, DlrsApiConst.Audience, expires: tokeninf.expirytime, signingCredentials: creds);
                    var tokenstr1 = new JwtSecurityTokenHandler().WriteToken(token);
                    string[] tokenstr1part = tokenstr1.Split('.');
                    CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms()
                    {
                        ComCod = zoneid1,
                        DbName = "DLRSLSINF_0000SYSDB",
                        ProcName = "dbo.SYS_SP_LIS_REPORT_CODEBOOK_01",
                        ProcID = "SYS_USERSIGNVER01",
                        parm01 = userid1,
                        parm02 = CustomFunctions.EncodePassword(userid1 + model.Password),
                        parm05 = (parm05a.Length > 0 ? parm05a : tokenstr1part[2]),
                        parm06 = parm06a,
                        parm07 = parm07a,
                        parm08 = termsl1,
                        parm09 = config1.AppVerifyType
                    };

                    var ds1 = await Task.Run(() => new DlrsApiDataService(pap1a: pap1).GetDataSet());
                    if (ds1.Tables[0].Rows.Count > 0)//(user == model.UserId && password == model.Password)
                    {
                        string rescode1 = ds1.Tables[0].Rows[0]["rescode"].ToString().Trim();
                        string usrpass1 = Convert.ToInt64(ds1.Tables[0].Rows[0]["userpass"]).ToString("#").Trim();
                        string otp1 = ds1.Tables[0].Rows[0]["sessionid"].ToString().Trim();
                        string newSecretid1 = usrpass1 + "," + otp1 + "," + config1.ApiSecretKey + "," + model.Password;
                        newSecretid1 = newSecretid1.Length.ToString().Trim() + "," + newSecretid1;
                        tokeninf.UserId = ds1.Tables[0].Rows[0]["signinnam"].ToString().Trim();
                        tokeninf.Password = CustomFunctions.StrCompress(new String(newSecretid1.ToCharArray().Reverse().ToArray()));
                        tokeninf.tokenstr = tokenstr1;// new JwtSecurityTokenHandler().WriteToken(token);
                        string tkncnt1 = ds1.Tables[0].Rows[0]["userrmrk"].ToString().Trim();
                        tokeninf.tokenmsg = "Token " + tkncnt1 + " created successfully";
                        tokeninf.istokenstr = true;
                        tokeninf.ExpiryMinutes = (double)config1.AppTokenExpiryMin;
                        //SMS Code goes Here -- Hafiz -- 06-May-2025

                        string phn1 = ds1.Tables[0].Rows[0]["userphone"].ToString().Trim();
                        string zonname1 = "";

                        if (config1.AppVerifyType.Contains("SMSCODE"))
                        {
                            if (ds1.Tables[2].Rows.Count > 0)
                                zonname1 = ds1.Tables[2].Rows[0]["comsnam"].ToString().Trim();

                            if (phn1.Length == 11 && parm07a.Length == 0)// && false) // Temporary Stop SMS
                                await DlrsApiCustomFuns.SendOTP2User(phn1, otp1, zonname1, tokeninf.UserId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                tokeninf.tokenmsg = ex.Message;
            }
            return await Task.FromResult(tokeninf);
        }


        public async Task<string> GetQueryResults(CustomClasses.DlrsApiAccParms pap1a)
        {
            DlrsApiCustomConfigInfo config1 = DlrsApiCustomFuns.GetApiCustomConfig();
            var ApipProcessHelper1 = new DlrsApiProcessHelper();
            string JsonDs1 = "";
            if (pap1a.ProcID.ToUpper().Substring(0, 8).Contains("API_FUN_"))
            {                
                JsonDs1 = await DlrsApiCustomFuns.GetResultFromApiFunction(pap1a, config1);
            }
            else
            {
                CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms()
                {
                    ComCod = pap1a.ComCod,
                    DbName = "DLRSLSINF_0000SYSDB",
                    ProcName = "dbo.SYS_SP_LIS_REPORT_CODEBOOK_01",
                    ProcID = "SYS_PROCESSIDNAME1",
                    parm01 = pap1a.ProcID
                };

                var ds1 = await Task.Run(() => new DlrsApiDataService(pap1a: pap1).GetDataSet());
                pap1a.DbName = ds1.Tables[0].Rows[0]["dbname"].ToString();
                pap1a.ProcName = ds1.Tables[0].Rows[0]["spname"].ToString();
                pap1a.ProcID = ds1.Tables[0].Rows[0]["procid"].ToString();

                pap1a = await ApipProcessHelper1.SetParmPreProcess(pap1a: pap1a);
                var ds1a = await Task.Run(() => new DlrsApiDataService(pap1a: pap1a).GetDataSet());
                JsonDs1 = await ApipProcessHelper1.DataSetPostProcess(ds1a: ds1a, pap1a: pap1a);
                //JsonDs1 = JsonConvert.SerializeObject(ds1a, Newtonsoft.Json.Formatting.Indented);
            }

            JsonDs1 = CustomFunctions.StrCompress(JsonDs1);
            return await Task.FromResult(JsonDs1);
        }

        public static DataSet CreateIpnDataSet(Dlrs02ServiceLib.DlrsApiIpnRepClases.IpnResponseModel ipn)
        {
            DataSet ds = new DataSet("dsIpn");

            DataTable tbl1 = new DataTable("tbl1");
            tbl1.Columns.AddRange(new[]
            {
            new DataColumn("secure_token"), new DataColumn("msg_code"), new DataColumn("msg_det"),
            new DataColumn("req_timestamp"), new DataColumn("mer_reg_id"), new DataColumn("ipn_info"),
            new DataColumn("redirect_to"), new DataColumn("dgtl_sign"), new DataColumn("ord_desc"),
            new DataColumn("remarks"), new DataColumn("trnx_amt"), new DataColumn("trnx_id"),
            new DataColumn("mer_trnx_id"), new DataColumn("curr"), new DataColumn("pi_trnx_id"),
            new DataColumn("pi__charge"), new DataColumn("ekpay_charge"), new DataColumn("pi_discount"),
            new DataColumn("total_ser_chrg"), new DataColumn("discount"), new DataColumn("promo_discount"),
            new DataColumn("total_pabl_amt")
        });

            DataRow row1 = tbl1.NewRow();
            row1["secure_token"] = ipn.secure_token ?? "";
            row1["msg_code"] = ipn.msg_code ?? "";
            row1["msg_det"] = ipn.msg_det ?? "";
            row1["req_timestamp"] = ipn.req_timestamp ?? "";
            row1["mer_reg_id"] = ipn.basic_Info?.mer_reg_id ?? "";
            row1["ipn_info"] = ipn.basic_Info?.ipn_info ?? "";
            row1["redirect_to"] = ipn.basic_Info?.redirect_to ?? "";
            row1["dgtl_sign"] = ipn.basic_Info?.dgtl_sign ?? "";
            row1["ord_desc"] = ipn.basic_Info?.ord_desc ?? "";
            row1["remarks"] = ipn.basic_Info?.remarks ?? "";
            row1["trnx_amt"] = ipn.trnx_info?.trnx_amt ?? "";
            row1["trnx_id"] = ipn.trnx_info?.trnx_id ?? "";
            row1["mer_trnx_id"] = ipn.trnx_info?.mer_trnx_id ?? "";
            row1["curr"] = ipn.trnx_info?.curr ?? "";
            row1["pi_trnx_id"] = ipn.trnx_info?.pi_trnx_id ?? "";
            row1["pi__charge"] = ipn.trnx_info?.pi__charge ?? "";
            row1["ekpay_charge"] = ipn.trnx_info?.ekpay_charge ?? "";
            row1["pi_discount"] = ipn.trnx_info?.pi_discount ?? "";
            row1["total_ser_chrg"] = ipn.trnx_info?.total_ser_chrg ?? "";
            row1["discount"] = ipn.trnx_info?.discount ?? "";
            row1["promo_discount"] = ipn.trnx_info?.promo_discount ?? "";
            row1["total_pabl_amt"] = ipn.trnx_info?.total_pabl_amt ?? "";
            tbl1.Rows.Add(row1);

            DataTable tbl2 = new DataTable("tbl2");
            tbl2.Columns.AddRange(new[]
            {
            new DataColumn("cust_id"), new DataColumn("cust_name"),
            new DataColumn("cust_mobo_no"), new DataColumn("cust_email"),
            new DataColumn("cust_mail_addr")
        });

            DataRow row2 = tbl2.NewRow();
            row2["cust_id"] = ipn.cust_info?.cust_id ?? "";
            row2["cust_name"] = ipn.cust_info?.cust_name ?? "";
            row2["cust_mobo_no"] = ipn.cust_info?.cust_mobo_no ?? "";
            row2["cust_email"] = ipn.cust_info?.cust_email ?? "";
            row2["cust_mail_addr"] = ipn.cust_info?.cust_mail_addr ?? "";
            tbl2.Rows.Add(row2);

            ds.Tables.Add(tbl1);
            ds.Tables.Add(tbl2);

            return ds;
        }


        public static DataSet CreateConfirmationDataSet(Dlrs02ServiceLib.DlrsApiIpnRepClases.DlrsIpnResponse result)
        {
            var ds2 = new DataSet("ds2");
            var tbl4 = new DataTable("tbl4");

            tbl4.Columns.Add("ack_code", typeof(string));
            tbl4.Columns.Add("ack_msg", typeof(string));
            tbl4.Columns.Add("ack_timestamp", typeof(string));

            var row4 = tbl4.NewRow();
            row4["ack_code"] = result.ack_code;
            row4["ack_msg"] = result.ack_msg;

            string ackTime = DateTime.UtcNow.AddHours(6).ToString("yyyy-MM-dd HH:mm:ss") + " GMT+6";
            row4["ack_timestamp"] = ackTime;

            result.ack_timestamp = ackTime;

            tbl4.Rows.Add(row4);
            ds2.Tables.Add(tbl4);

            return ds2;
        }



    }
}
