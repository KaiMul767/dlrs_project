using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Dlrs00EntityLib
{

    [Serializable]
    public class CustomClasses
    {
        #region Application Common Classes

        [Serializable]
        public class DlrsApiAccParms
        {
            public string ComCod { get; set; } = "";
            public string ProcName { get; set; } = "";
            public string ProcID { get; set; } = "";
            public string DbName { get; set; } = "";
            public string UserID { get; set; } = "";
            public string UserPwd { get; set; } = "";
            public string parmJson1 { get; set; } = "";
            public string parmJson2 { get; set; } = "";
            public byte[] parmBin01 { get; set; } = null;
            public string parm01 { get; set; } = "";
            public string parm02 { get; set; } = "";
            public string parm03 { get; set; } = "";
            public string parm04 { get; set; } = "";
            public string parm05 { get; set; } = "";
            public string parm06 { get; set; } = "";
            public string parm07 { get; set; } = "";
            public string parm08 { get; set; } = "";
            public string parm09 { get; set; } = "";
            public string parm10 { get; set; } = "";
            public string parm11 { get; set; } = "";
            public string parm12 { get; set; } = "";
            public string parm13 { get; set; } = "";
            public string parm14 { get; set; } = "";
            public string parm15 { get; set; } = "";
            public string parm16 { get; set; } = "";
            public string parm17 { get; set; } = "";
            public string parm18 { get; set; } = "";
            public string parm19 { get; set; } = "";
            public string parm20 { get; set; } = "";
            public string ds1nam { get; set; } = "";
            public string ds2nam { get; set; } = "";
            public DlrsApiAccParms()
            {

            }
            public DlrsApiAccParms(string _ComCod = "XXXX", string _ProcName = "XXXXXX", string _ProcID = "XXXXXX",
                    string _DbName = "", string _UserID = "", string _UserPwd = "", string _parmJson1 = "", string _parmJson2 = "",
                    byte[] _parmBin01 = null, string _parm01 = "", string _parm02 = "", string _parm03 = "", string _parm04 = "", string _parm05 = "",
                    string _parm06 = "", string _parm07 = "", string _parm08 = "", string _parm09 = "", string _parm10 = "", string _parm11 = "",
                    string _parm12 = "", string _parm13 = "", string _parm14 = "", string _parm15 = "", string _parm16 = "", string _parm17 = "",
                    string _parm18 = "", string _parm19 = "", string _parm20 = "", string _ds1nam = "", string _ds2nam = "")
            {
                this.ComCod = _ComCod;
                this.ProcName = _ProcName;
                this.ProcID = _ProcID;
                this.DbName = _DbName;
                this.UserID = _UserID;
                this.UserPwd = _UserPwd;
                this.parmJson1 = _parmJson1;
                this.parmJson2 = _parmJson2;
                this.parmBin01 = _parmBin01;
                this.parm01 = _parm01;
                this.parm02 = _parm02;
                this.parm03 = _parm03;
                this.parm04 = _parm04;
                this.parm05 = _parm05;
                this.parm06 = _parm06;
                this.parm07 = _parm07;
                this.parm08 = _parm08;
                this.parm09 = _parm09;
                this.parm10 = _parm10;
                this.parm11 = _parm11;
                this.parm12 = _parm12;
                this.parm13 = _parm13;
                this.parm14 = _parm14;
                this.parm15 = _parm15;
                this.parm16 = _parm16;
                this.parm17 = _parm17;
                this.parm18 = _parm18;
                this.parm19 = _parm19;
                this.parm20 = _parm20;
                this.ds1nam = _ds1nam;
                this.ds2nam = _ds2nam;
            }
        }

        public class ZoneKeyInfo
        {
            public string ZoneKey { get; set; } = "";
        }

        //[Serializable]
        public class JwtTokenUser
        {
            public string UserId { get; set; } = "NOUSER";
            public string Password { get; set; } = "#$^&%##%&";
            public double ExpiryMinutes { get; set; } = 0.00;
            public double GeoLatitude { get; set; } = 0.00;
            public double GeoLongitude { get; set; } = 0.00;
        }

        //[Serializable]
        public class JwtTokenInfo : JwtTokenUser
        {
            public bool istokenstr { get; set; } = false;
            public string tokenstr { get; set; } = "Nothing";
            public DateTime createtime { get; set; } = DateTime.UtcNow;
            public DateTime expirytime { get; set; } = DateTime.UtcNow.AddMinutes(10);
            public string tokenmsg { get; set; } = "Failed to create token by default";
        }
        [Serializable]
        public class OutputOptions
        {
            public string content { get; set; }
            public string tooltip { get; set; }
            public string foreground { get; set; }
            public string tag { get; set; }
        }

        [Serializable]
        public class AppMessages
        {
            // Under Construction
            private string MsgId { get; set; }
            private string MsgTitleBan { get; set; }
            private string MsgTitleEng { get; set; }
            private string MsgDecription { get; set; }
            private bool MsgActive { get; set; }

            public AppMessages(string _MsgId = "XXXX", string _MsgTitleBan = "অনির্ধারিত", string _MsgTitleEng = "UNKNOWN", string _MsgDecription = "প্রযোজ্য নয়", bool _MsgActive = true)
            {
                this.MsgId = _MsgId;
                this.MsgTitleBan = _MsgTitleBan;
                this.MsgTitleEng = _MsgTitleEng;
                this.MsgDecription = _MsgDecription;
                this.MsgActive = _MsgActive;
            }
            public static List<AppMessages> CaptionList()
            {
                List<AppMessages> lst1 = new List<AppMessages>
                {
                    new AppMessages("1001", "", "", "", true)
                };

                return lst1;
            }


        }

        [Serializable]
        public class MessageInfo    // For SMS
        {
            //slnum msgid   msgtime fromnum fromnam msgsrid msgtonum msgbody msgrmrk
            public int slnum { get; set; } = 0;
            public string msgid { get; set; } = "";
            public DateTime msgtime { get; set; } = DateTime.UtcNow;
            public string fromnum { get; set; } = "";
            public string fromnam { get; set; } = "";
            public string msgsrid { get; set; } = "";
            public string msgtonum { get; set; } = "";
            public string msgbody { get; set; } = "";
            public string msgrmrk { get; set; } = "";
        }

        [Serializable]
        public class MessageResponse
        {
            public string RespString { get; set; } = "";
            public string MsgStatus { get; set; } = "";

        }

        [Serializable]
        public class smssingleapiparam   // For SMS
        {
            public string api_key { get; set; }
            public string api_secret { get; set; }
            public string request_type { get; set; }
            public string message_type { get; set; }
            public string mobile { get; set; }
            public string message_body { get; set; }
        }

        [Serializable]
        public class smsbulkapiparam   // For SMS
        {
            public string api_key { get; set; }
            public string api_secret { get; set; }
            public string request_type { get; set; }
            public string message_type { get; set; }
            public string mobile { get; set; }
            public string message_body { get; set; }
            public string isPromotional { get; set; }
            public string campaign_title { get; set; }
        }
        [Serializable]
        public class DatabaseErrorInfo
        {
            public Int32 errornumber { get; set; }
            public Int32 errorseverity { get; set; }
            public Int32 errorstate { get; set; }
            public string errorprocedure { get; set; }
            public string process_id { get; set; }
            public Int32 errorline { get; set; }
            public string errormessage { get; set; }

            // select error_number() as errornumber, error_severity() as errorseverity, error_state() as errorstate,
            // error_procedure() as errorprocedure, @Desc01 as process_id, error_line() as errorline, error_message() as errormessage;
        }

        [Serializable]
        public class TerminalInfo
        {
            //termsl, termid, termdes, termcfg, termrmrk, rowid, rowtime
            public string termsl { get; set; }
            public string termid { get; set; }
            public string termdes { get; set; }
            public string termcfg { get; set; }
            public string termrmrk { get; set; }
            public long rowid { get; set; }
            public DateTime rowtime { get; set; }
        }

        [Serializable]
        public class TerminalComponent
        {
            public string tsl { get; set; }         // Terminal Serial No.
            public string sln { get; set; }         // Component Serial No.
            public string grp { get; set; }         // Group Name
            public string cnm { get; set; }         // Component Name
            public string cds { get; set; }         // Component Description
        }

        [Serializable]
        public class AppVersionInfo
        {
            //select app_database = db_name(), app_version = @Lisversion, sql_version = @@version, server_name = @@servername, servic_ename = @@servicename, server_time = getdate()
            public string app_database { get; set; }
            public string app_version { get; set; }
            public string sql_version { get; set; }
            public string server_name { get; set; }
            public string servic_ename { get; set; }
            public DateTime server_time { get; set; }
        }

        public class Messages
        {
            public string message { get; set; }
        }

        public class PublicUsersignInfo
        {
            [Required(ErrorMessage = "এনআইডি নম্বর আবশ্যক")]
            public string usrnid { get; set; }

            [Required(ErrorMessage = "পাসওয়ার্ড আবশ্যক")]
            public string usrpwd { get; set; }


        }
        [Serializable]
        public class AppDocsUrlInfo
        {
            // comcod, realhttp, localhttp, realftp, localftp, realip, localip, servernam, usernam, passwrd, ftpdir, virtualdir, localip_ftp, realip_ftp, realip_virtualdir, localip_virtualdir, ftp_prot, ftp_Folder
            public string comcod { get; set; }
            public string realhttp { get; set; }
            public string localhttp { get; set; }
            public string realftp { get; set; }
            public string localftp { get; set; }
            public string realip { get; set; }
            public string localip { get; set; }
            public string servernam { get; set; }
            public string usernam { get; set; }
            public string passwrd { get; set; }
            public string ftpdir { get; set; }
            public string virtualdir { get; set; }
            public string realip_ftp { get; set; }
            public string localip_ftp { get; set; }
            public string realip_virtualdir { get; set; }
            public string localip_virtualdir { get; set; }
            public string ftp_prot { get; set; }
            public string ftp_Folder { get; set; }
            /*
                <htpr>http</htpr>
                <htpl>http</htpl>
                <ftpr>ftp</ftpr>
                <ftpl>ftp</ftpl>
                <urlr>192.168.1.111</urlr>
                <urll>192.168.1.111</urll>
                <cnam>ASITDEV2</cnam>
                <luid>HMSFTPUSER1</luid>
                <lpwd>ASIT321</lpwd>
                <fdir>HMS6501</fdir>
                <vird>HMS6501FILES</vird>
             */


        }

        [Serializable]
        public class MenuItemClass
        {
            //Header = citem1.Header, Uid = citem1.Uid, Tag
            public string mnHeader { get; set; }
            public string mnUid { get; set; }
            public string mnTag { get; set; }
        }

        #endregion Application Common Classes

        #region General Entity Classes

        [Serializable]
        public class AllZoneInfCodeBook
        {
            //select comcod, comsnam, comnam, comadd1, comadd2, comadd3, comadd4, sisterof, activcom, comsl, slnum, zonesame, zonedbname
            public string comcod { get; set; } = "0000";
            public string comsnam { get; set; } = "";
            public string comnam { get; set; } = "";
            public string comadd1 { get; set; } = "";
            public string comadd2 { get; set; } = "";
            public string comadd3 { get; set; } = "";
            public string comadd4 { get; set; } = "";
            public string sisterof { get; set; } = "";
            public int activcom { get; set; } = 0;
            public int comsl { get; set; } = 0;
            public string slnum { get; set; } = "";
            public string zonesame { get; set; } = "";
            public string zonedbname { get; set; } = "";

            public AllZoneInfCodeBook()
            {
            }

            public AllZoneInfCodeBook(string _comcod = "", string _comsnam = "", string _comnam = "", string _comadd1 = "", string _comadd2 = "",
                string _comadd3 = "", string _comadd4 = "", string _sisterof = "", int _activcom = 0, int _comsl = 0, string _slnum = "",
                string _zonesame = "", string _zonedbname = "")
            {
                this.comcod = _comcod;
                this.comsnam = _comsnam;
                this.comnam = _comnam;
                this.comadd1 = _comadd1;
                this.comadd2 = _comadd2;
                this.comadd3 = _comadd3;
                this.comadd4 = _comadd4;
                this.sisterof = _sisterof;
                this.activcom = _activcom;
                this.comsl = _comsl;
                this.slnum = _slnum;
                this.zonesame = _zonesame;
                this.zonedbname = _zonedbname;
            }
        }

        [Serializable]
        public class SurveyInfo
        {
            // slnum	rsnum	rsnumb	rsname	rsdesc	rsstatus
            public string slnum { get; set; }
            public string rsnum { get; set; }
            public string rsnumb { get; set; }
            public string rsname { get; set; }
            public string rsdesc { get; set; }
            public string rsstatus { get; set; }
        }


        [Serializable]
        public class CompInfCodeBook
        {
            // Return Recordset from   [dbo].[SP_ENTRY_VIEW_REPORT_CODEBOOK], COMPBRNSECLIST01
            // select comcod, comsnam, comnam, comadd1, comadd2, comadd3, comadd4, sisterof, activcom, comsl, slnum, comlogo, comlabel, comcpcod = comcod + sisterof 
            // from dbo.hmsfn_compinf(convert(int, @Desc01)) where comcod = @ComCod;
            // select comcod, brncod, brnsnam, brnnam, brnadd, brntel, brnactive, brntype, brnsl, brnlogo, brnlabel from dbo.hmsfn_compbrn(convert(int, @Desc01)) where comcod = @ComCod;
            // select comcod, sectcod, sectname, sectdesc, rowid from compsec where comcod = @ComCod and right(sectcod, 8)<>'00000000' 
            // and left(sectcod, 4) not in (select brncod from dbo.hmsfn_compbrn(convert(int, @Desc01)) where comcod = @ComCod and brnactive=0);            
            public string comcod { get; set; }
            public string comsnam { get; set; }
            public string comnam { get; set; }
            public string comadd1 { get; set; }
            public string comadd2 { get; set; }
            public string comadd3 { get; set; }
            public string comadd4 { get; set; }
            public string sisterof { get; set; }
            public int activcom { get; set; }
            public int comsl { get; set; }
            public string slnum { get; set; }
            public Byte[] comlogo { get; set; }
            public Byte[] comlabel { get; set; }
            public string comcpcod { get; set; }

            public List<CompBrnCodeBook> BranchList { get; set; }

            public List<CompSecCodeBook> SectionList { get; set; }
            public CompInfCodeBook()
            {
            }

            public CompInfCodeBook(string _comcod = "", string _comsnam = "", string _comnam = "", string _comadd1 = "",
                    string _comadd2 = "", string _comadd3 = "", string _comadd4 = "", string _sisterof = "",
                    int _activcom = 0, int _comsl = 0, string _slnum = "", Byte[] _comlogo = null, Byte[] _comlabel = null, string _comcpcod = "",
                    List<CompBrnCodeBook> _branchlist = null, List<CompSecCodeBook> _sectionlist = null)
            {
                this.comcod = _comcod;
                this.comsnam = _comsnam;
                this.comnam = _comnam;
                this.comadd1 = _comadd1;
                this.comadd2 = _comadd2;
                this.comadd3 = _comadd3;
                this.comadd4 = _comadd4;
                this.sisterof = _sisterof;
                this.activcom = _activcom;
                this.comsl = _comsl;
                this.slnum = _slnum;
                this.comlogo = _comlogo;
                this.comlabel = _comlabel;
                this.comcpcod = _comcpcod;
                this.BranchList = _branchlist;
                this.SectionList = _sectionlist;
            }
        }

        [Serializable]
        public class CompBrnCodeBook    // comcod, brncod, brnsnam, brnnam, brnadd, brntel, brnactive, brntype, brnsl, brnlogo, brnlabel 
        {
            public string comcod { get; set; }
            public string brncod { get; set; }
            public string brnsnam { get; set; }
            public string brnnam { get; set; }
            public string brnadd { get; set; }
            public string brntel { get; set; }
            public int brnactive { get; set; }
            public string brntype { get; set; }
            public int brnsl { get; set; }
            public Byte[] brnlogo { get; set; }
            public Byte[] brnlabel { get; set; }

            public CompBrnCodeBook()
            {

            }

            public CompBrnCodeBook(string _comcod = "", string _brncod = "", string _brnsnam = "", string _brnnam = "", string _brnadd = "",
                    string _brntel = "", int _brnactive = 0, string _brntype = "", int _brnsl = 0, Byte[] _brnlogo = null, Byte[] _brnlabel = null)
            {
                this.comcod = _comcod;
                this.brncod = _brncod;
                this.brnsnam = _brnsnam;
                this.brnnam = _brnnam;
                this.brnadd = _brnadd;
                this.brntel = _brntel;
                this.brnactive = _brnactive;
                this.brntype = _brntype;
                this.brnsl = _brnsl;
                this.brnlogo = _brnlogo;
                this.brnlabel = _brnlabel;
            }
        }

        [Serializable]
        public class CompSecCodeBook // comcod, sectcod, sectname, sectdesc, rowid
        {
            public string comcod { get; set; }
            public string sectcod { get; set; }
            public string sectname { get; set; }
            public string sectdesc { get; set; }
            public Int64 rowid { get; set; }
            public CompSecCodeBook()
            {

            }
            public CompSecCodeBook(string _comcod = "", string _sectcod = "", string _sectname = "", string _sectdesc = "", Int64 _rowid = 0)
            {
                this.comcod = _comcod;
                this.sectcod = _sectcod;
                this.sectname = _sectname;
                this.sectdesc = _sectdesc;
                this.rowid = _rowid;
            }
        }

        [Serializable]
        public class AreaInfCodeBook
        {
            public string comcod { get; set; }
            public string unitcod { get; set; }
            public string unitnam { get; set; }
            public string unitrefs { get; set; }
            public string rsnum { get; set; }
            public Int64 rowid { get; set; }
            public DateTime rowtime { get; set; }
        }

        [Serializable]
        public class ResInfCodeBook
        {
            public string slnum { get; set; }
            public string comcod { get; set; }
            public string rescode { get; set; }
            public string resdesc { get; set; }
            public string restype { get; set; }
            public string restdes { get; set; }
            public string resunit { get; set; }
            public string resphone { get; set; }
            public string resemail { get; set; }
            public Int64 rowid { get; set; }
            public DateTime rowtime { get; set; }
            public string rescode1 { get; set; }
            public string resdesc1 { get; set; }
        }


        [Serializable]
        public class UserSealInf
        {
            //select comcod, rescode, sealid, sealdat, sealdesc, sealrmrk, sealactive, rowid, rowtime from dbo.sys_userseal

            public string comcod { get; set; }
            public string rescode { get; set; }
            public string sealid { get; set; }
            public DateTime sealdat { get; set; }
            public string sealdesc { get; set; }
            public string sealrmrk { get; set; }
            public int sealactive { get; set; }
            public Int64 rowid { get; set; }
            public DateTime rowtime { get; set; }
        }
        [DataContract]
        public class GeoRootObject
        {
            [DataMember]
            public string place_id { get; set; } = "";
            [DataMember]
            public string licence { get; set; } = "";
            [DataMember]
            public string osm_type { get; set; } = "";
            [DataMember]
            public string osm_id { get; set; } = "";
            [DataMember]
            public string lat { get; set; } = "";
            [DataMember]
            public string lon { get; set; } = "";
            [DataMember]
            public string display_name { get; set; } = "";
            [DataMember]
            public GeoAddress address { get; set; }
            [DataMember]
            public string[] boundingbox { get; set; }
        }

        [DataContract]
        public class GeoAddress
        {
            [DataMember]
            public string quarter { get; set; }
            [DataMember]
            public string municipality { get; set; }
            [DataMember]
            public string suburb { get; set; }
            [DataMember]
            public string city { get; set; }
            [DataMember]
            public string state_district { get; set; }
            [DataMember]
            public string state { get; set; }
            [DataMember]
            public string postcode { get; set; }
            [DataMember]
            public string country { get; set; }
            [DataMember]
            public string country_code { get; set; }

        }


        public class ThanaMouzaStatusInfo
        {
            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string unitnam { get; set; }
            public string upzcod { get; set; }
            public string upazila { get; set; }

        }


        public class ThanaMouzaStatusInfoMap01
        {
            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string unitnam { get; set; }
            public string upzcod { get; set; }
            public string upazila { get; set; }
            public string shetnum { get; set; }
            public string maplat { get; set; } = "";
            public string maplng { get; set; } = "";
        }

        #endregion General Entity Classes

        [Serializable]
        public class PaymentRequest
        {
            public Customer Customer { get; set; }
            public List<Khatian> KhatianList { get; set; }
        }
        public class PaymentResultModel
        {
            public string TransactionId { get; set; }
            public string CustomerName { get; set; }
            public string CustomerEmail { get; set; }
            public string CustomerPhone { get; set; }
            public string CustomerNid { get; set; }
            public string CustomerDob { get; set; }

            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string Owner { get; set; }
            public string Mouza { get; set; }
            public string District { get; set; }
            public string Upazila { get; set; }
            public string Survey { get; set; }
            public string khtnum { get; set; }
            public string unitcod { get; set; }

            public string Message { get; set; }
            public string Amount { get; set; }
            public string SecureToken { get; set; }
        }

        public class CasePaymentResultModel
        {
            // Customer information from XML
            public string CustomerName { get; set; }
            public string CustomerEmail { get; set; }
            public string CustomerPhone { get; set; }
            public string CustomerNid { get; set; }
            public string CustomerId { get; set; }

            public string Amount { get; set; }
            public string TransactionId { get; set; }
            public string LscApplId { get; set; }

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
            public string Response { get; set; } // for failure/debug info
            public string amount { get; set; }
        }



        [Serializable]
        public class Customer
        {
            public string CustName { get; set; }
            public string CustEmail { get; set; }
            public string CustPhone { get; set; }
            public string CustNid { get; set; }
            public DateTime CustDob { get; set; }

        }
        [Serializable]
        public class Khatian
        {
            public string unitcod { get; set; }
            public string KhtNum { get; set; }
            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string Mouza { get; set; }
            public string Owner { get; set; }
            public string Division { get; set; }
            public string District { get; set; }
            public string Upazila { get; set; }
            public string Survey { get; set; }
        }



        public class PaymentTokenResponse
        {
            public string secure_token { get; set; }
            public string token_exp_time { get; set; }
            public string msg_code { get; set; }
            public string msg_det { get; set; }
            public string ack_tstamp { get; set; }
        }

        //search model

        public class KhatianSearchModel
        {
            public string? compcode { get; set; }
            public string? rsnum { get; set; }
            public string? unitcod { get; set; }
            public string? khatnum1 { get; set; }
            public string? ownname { get; set; }
            public string? Father { get; set; }
            public string? Mother { get; set; }
            public string? nid { get; set; }
            public string? BirthId { get; set; }
            public string? FormerLedger { get; set; }
            public string? CurDag { get; set; }
            public string? FormerDag { get; set; }
            public string? CSDag { get; set; }
            public string? OwnAdd { get; set; }
            public string? spousenam { get; set; }
            public string? PhnNo { get; set; }
        }


        public class Shetinfolist
        {
            public string unitcod { get; set; }
            public string rsnum { get; set; }
            public string shetnum { get; set; }
            public string mapref { get; set; }
            public string mapurl { get; set; }
            public string rsnumb { get; set; }
            public string shetnumb { get; set; }
            public string shetdesc { get; set; }
        }


        #region Case3031 Related Classes



        public class Transaction
        {
            public string TRID { get; set; }
            public string LSCAPPLID { get; set; }
            public string PUBORNID { get; set; }
            public DateTime TRDT { get; set; }
            public string TTOKEN { get; set; }
            public string MSG { get; set; }
            public string INVNO { get; set; }
            public DateTime INVDT { get; set; }
            public string STAS { get; set; }
            public string BRN { get; set; }
            public decimal RTAMNT { get; set; }
            public decimal CPAMNT { get; set; }
            public string EXTCRG { get; set; }
            public string STLMTDON { get; set; }
            public DateTime STLMTDT { get; set; }
            public string CUSTNM { get; set; }
            public string PYMOD { get; set; }
            public string SCRLNO { get; set; }
            public string SVOUTRL { get; set; }
            public string CHALANL { get; set; }
            public string PARTYNM { get; set; }
            public int ROWID { get; set; }
            public DateTime ROWTIME { get; set; }
            public string PAYSTAT { get; set; }
        }

        //[Serializable]
        public class PublicUserInfo
        {
            // select pubusrid, usrname, usrnid, usrphone, usrpwd, usrcaptcha, usrmsgotp, usrrmrk, rowid, rowtime from dbo_lsc.lsc_pubusrinf
            public string pubusrid { get; set; }
            public string usrname { get; set; }
            public string usrnid { get; set; }
            public string usrphone { get; set; }
            public string useremail { get; set; }
            public string usrpwd { get; set; }
            public string usrcaptcha { get; set; }
            public string usrmsgotp { get; set; }
            public DateTime usrotptime { get; set; }
            public string usrrmrk { get; set; }
            public Int64 rowid { get; set; }
            public DateTime rowtime { get; set; }
        }

        public class GPublicUserInfoForMap01
        {
            public string pubusrid { get; set; }
            public string usrname { get; set; }
            public string usrdob { get; set; }
            public string usrcomcode { get; set; }
            public string usrnid { get; set; }
            public string usrphone { get; set; }
            public string usrpwd { get; set; }
            public string usrcaptcha { get; set; }
            public string usrmsgotp { get; set; }
            public DateTime? usrotptime { get; set; }
            public string usrrmrk { get; set; }
            public long? rowid { get; set; }
            public DateTime? rowtime { get; set; }
        }

        public class Mouzacaseparm
        {
            // select pubusrid, usrname, usrnid, usrphone, usrpwd, usrcaptcha, usrmsgotp, usrrmrk, rowid, rowtime from dbo_lsc.lsc_pubusrinf
            public int sl { get; set; }
            public bool IsChecked { get; set; }
            public string jlnum { get; set; }
            public string unitcod { get; set; }
            public string unitnam { get; set; }
            public string startdate { get; set; }
            public string enddate { get; set; }
            public string extenddate { get; set; }
            public string extratime { get; set; }
            public string allocatedto { get; set; }
            public string SEALDESC { get; set; }

            public Int64 rowid { get; set; }
            public DateTime rowtime { get; set; }
        }

        public class lsc_apply00
        {
            //select lscapplid, applydat, refnum, grnum, crnum, crnote, courtfee, paydate, pubusrid, comcod, rsnum, rsname, unitcod, khtnum, ekhtnum, rkhtnum,
            //      skhtnum, pltnum, rpltnum, spltnum, desirarea, survarea, claimarea, ownrsurc, ownrdref, causeref, aprvbyid, rowid, rowtime from dbo_lsc.lsc_apply00

            //select lscapplid, applydat, refnum, grnum, crnum, crnote, courtfee, paydate, pubusrid, comcod, rsnum, rsname, unitcod, khtnum, ekhtnum, rkhtnum,
            //      skhtnum, pltnum, rpltnum, spltnum, desirarea, survarea, claimarea, ownrsurc, ownrdref, causeref, aprvbyid, rowid, rowtime from #tblapp1;

            public string lscapplid { get; set; }
            public DateTime applydat { get; set; }
            public string refnum { get; set; }
            public string grnum { get; set; }
            public string crnum { get; set; }
            public string crnote { get; set; }
            public decimal courtfee { get; set; }
            public DateTime paydate { get; set; }
            public string pubusrid { get; set; }
            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string rsname { get; set; }
            public string unitcod { get; set; }
            public string khtnum { get; set; }
            public string shetnum { get; set; }
            public string pltnum { get; set; }
            public string skhtnum { get; set; }
            public string spltnum { get; set; }
            public string desirarea { get; set; }
            public string survarea { get; set; }
            public string claimarea { get; set; }
            public string ownrsurc { get; set; }
            public string ownrdref { get; set; }
            public string OthersDtls { get; set; }
            public string causeref { get; set; }
            public string aprvbyid { get; set; }
            public string aplystat { get; set; }
            public long rowid { get; set; }
            public DateTime rowtime { get; set; }
            public lsc_apply00()
            {

            }
            public lsc_apply00(string lscapplid_, string applydat_ = "01-Jan-1900", string refnum_ = "", string grnum_ = "", string crnum_ = "", string crnote_ = "", decimal courtfee_ = 0.00m,
                string paydate_ = "01-Jan-1900", string pubusrid_ = "", string comcod_ = "0000", string rsnum_ = "", string rsname_ = "", string unitcod_ = "000000000", string khtnum_ = "",
                string shetnum_ = "", string pltnum_ = "", string spltnum_ = "", string desirarea_ = "",
                string survarea_ = "", string claimarea_ = "", string ownrsurc_ = "", string ownrdref_ = "", string causeref_ = "", string aprvbyid_ = "", string aplystat_ = "",
                long rowid_ = 0, string rowtime_ = "01-Jan-1900")
            {
                this.lscapplid = lscapplid_;
                this.applydat = DateTime.Parse(applydat_);
                this.refnum = refnum_;
                this.grnum = grnum_;
                this.crnum = crnum_;
                this.crnote = crnote_;
                this.courtfee = courtfee_;
                this.paydate = DateTime.Parse(paydate_);
                this.pubusrid = pubusrid_;
                this.comcod = comcod_;
                this.rsnum = rsnum_;
                this.rsname = rsname_;
                this.unitcod = unitcod_;
                this.khtnum = khtnum_;
                this.shetnum = shetnum_;
                this.pltnum = pltnum_;
                this.spltnum = spltnum_;
                this.desirarea = desirarea_;
                this.survarea = survarea_;
                this.claimarea = claimarea_;
                this.ownrsurc = ownrsurc_;
                this.ownrdref = ownrdref_;
                this.causeref = causeref_;
                this.aprvbyid = aprvbyid_;
                this.aplystat = aplystat_;
                this.rowid = rowid_;
                this.rowtime = DateTime.Parse(rowtime_);
            }
        }


        //[Serializable]
        public class lsc_apply01
        {
            // select lscapplid, sidetype, reptsl, prsname, prsnidnum, prsbirthreg, prsphone, prsemail, prsfather, prsmother, prsspouse, prsaddress, rowid from dbo_lsc.lsc_apply01
            public string lscapplid { get; set; }
            public bool IsSelected { get; set; }
            public string sidetype { get; set; }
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

            public long rowid { get; set; }
            public lsc_apply01()
            {

            }

            public lsc_apply01(string lscapplid_, string sidetype_ = "", int reptsl_ = 0, string khtnum_ = "", string prsname_ = "", string prsfather_ = "", string prsmother_ = "", string prsspouse_ = "", string ownershare_ = "", string tpltarea_ = "", string khtshare_ = "", string sharedplt_ = "", string srvland_ = "", string prsphone_ = "", string email_ = "", string prsnidnum_ = "",
               string prsbirth_ = "", string prsaddress_ = "", long rowid_ = 0)
            {
                this.lscapplid = lscapplid_;
                this.sidetype = sidetype_;
                this.reptsl = reptsl_;
                this.khtnum = khtnum_;
                this.prsname = prsname_;
                this.prsfather = prsfather_;
                this.prsmother = prsmother_;
                this.prsspouse = prsspouse_;
                this.ownershare = ownershare_;
                this.tpltarea = tpltarea_;
                this.khtshare = khtshare_;
                this.sharedplt = sharedplt_;
                this.srvland = srvland_;
                this.prsphone = prsphone_;
                this.email = email_;
                this.prsnidnum = prsnidnum_;
                this.prsbirth = prsbirth_;
                this.prsaddress = prsaddress_;

                this.rowid = rowid_;
            }
        }

        public class lsc_notice
        {
            public int slnum { get; set; }

            public string lscapplid { get; set; }
            public string lscntcid { get; set; }

            public bool IsSelected { get; set; }

            //public string LscapplidLast10Digits => lscapplid.Length > 9 ? lscapplid.Substring(lscapplid.Length - 9) : lscapplid;
            public string LscapplidLast09Digits { get; set; }

            public DateTime lscntcdat { get; set; }
            public DateTime nexprydat { get; set; }
            public string refntcid { get; set; }
            public string khtnum { get; set; }
            public string skhtnum { get; set; }
            public string pltnum { get; set; }
            public string spltnum { get; set; }
            public string aplystat { get; set; }
            public string sidetype { get; set; }
            public string refnote { get; set; }
            public string noticetxt { get; set; }
            public DateTime heardat { get; set; }
            public string noticeplace { get; set; }
            public string hearplace { get; set; }
            public string noticebyid { get; set; }
            public long rowid { get; set; }
            public DateTime rowtime { get; set; }

            public lsc_notice()
            {

            }
            public lsc_notice(string lscapplid_, string lscntcid_, string lscntcdat_ = "01-Jan-1900", string nexprydat_ = "01-Jan-1900", string refntcid_ = "",
                string refnote_ = "", string noticetxt_ = "", string heardat_ = "01-Jan-1900", string hearplace_ = "",
                string noticebyid_ = "", long rowid_ = 0, string rowtime_ = "01-Jan-1900")
            {
                this.lscapplid = lscapplid_;
                this.lscntcid = lscntcid_;
                this.lscntcdat = DateTime.Parse(lscntcdat_);
                this.nexprydat = DateTime.Parse(nexprydat_);
                this.refntcid = refntcid_;
                this.refnote = refnote_;
                this.noticetxt = noticetxt_;
                this.heardat = DateTime.Parse(heardat_);
                this.hearplace = hearplace_;
                this.noticebyid = noticebyid_;
                this.rowid = rowid_;
                this.rowtime = DateTime.Parse(rowtime_);
            }
        }

        public class hearingattendance
        {
            public string slnum { get; set; }
            public string psname { get; set; }
            public string sidetype { get; set; }
            public string nid { get; set; }
            public bool IsSelected { get; set; }
            public hearingattendance(string _slnum = "", string _psname = "", string _sidetype = "", string _nid = "")
            {
                this.slnum = _slnum;
                this.psname = _psname;
                this.sidetype = _sidetype;
                this.nid = _nid;
                this.IsSelected = false;
            }
        }

        public class hearingattendance01
        {
            public int slnum { get; set; }
            public string prsname { get; set; }
            public string sidetype { get; set; }
            public string prsphone { get; set; }
            public bool IsSelected { get; set; }
            public hearingattendance01(int _slnum, string _psname = "", string _sidetype = "", string prsphn_ = "")
            {
                this.slnum = _slnum;
                this.prsname = _psname;
                this.sidetype = _sidetype;
                this.prsphone = prsphn_;
                this.IsSelected = false;
            }
        }

        public class hearingattendance02
        {
            public int slnum { get; set; }
            public string lscapplid { get; set; }
            public int reptsl { get; set; }
            public string prsname { get; set; }
            public string sidetype { get; set; }
            public string prsphone { get; set; }
            public bool IsSelected { get; set; }
            public hearingattendance02(int _slnum, string _lscapplid = "", int _reptsl = 1, string _psname = "", string _sidetype = "", string prsphn_ = "")
            {
                this.slnum = _slnum;
                this.lscapplid = _lscapplid;
                this.reptsl = _reptsl;
                this.prsname = _psname;
                this.sidetype = _sidetype;
                this.prsphone = prsphn_;
                this.IsSelected = false;
            }
        }

        public class LscHearingModel
        {
            public List<LscNoticDetail> LscNoticDetails { get; set; }
            public List<LscHearDetail> LscHearDetails { get; set; }
            public int slnum { get; set; }
            public string Lscapplid { get; set; }
            public bool IsSelected { get; set; }
            public string LscapplidLast09Digits { get; set; }
            public string Lschearid { get; set; }
            public string LschearidFourDigits { get; set; }
            public string lscntcid { get; set; }
            public DateTime Heardat { get; set; }
            public DateTime Lscntcdat { get; set; }
            public string Refhearid { get; set; }
            public string Hrefnote { get; set; }
            public string Hrattend { get; set; }  // Raw XML Data for Attendance
            public string objHrattend { get; set; }  // Objectors' names
            public string resHrattend { get; set; }  // Respondents' names

            //public string Lschotice { get; set; } 
            public string lscnotice { get; set; }
            public string lscnotic { get; set; }
            public DateTime noticdat { get; set; }
            public DateTime heardat { get; set; }
            public string nsl { get; set; }
            public string lschear { get; set; }
            public string ntext { get; set; }
            public string Lschattn { get; set; }
            public string noticyid { get; set; }
            public string hearbyid { get; set; }
            public string Hearstat { get; set; }
            public string Statnote { get; set; }
            public int Rowid { get; set; }
            public DateTime Rowtime { get; set; }
            public string Comcod { get; set; }
            public string Unitcod { get; set; }
            public DateTime Applydat { get; set; }
            public string Refnum { get; set; }
            public string Grnum { get; set; }
            public string Crnum { get; set; }
            public string Crnote { get; set; }
            public decimal Courtfee { get; set; }
            public DateTime? Paydate { get; set; }
            public string Pubusrid { get; set; }
            public string Rsnum { get; set; }
            public string Rsname { get; set; }
            public string Shetnum { get; set; }
            public string Pltnum { get; set; }
            public string Spltnum { get; set; }
            public string Khtnum { get; set; }
            public string Desirarea { get; set; }
            public string Survarea { get; set; }
            public string Claimarea { get; set; }
            public string Ownrsurc { get; set; }
            public string Ownrdref { get; set; }
            public string Causeref { get; set; }
            public string Aplystat { get; set; }
            public string Aprvbyid { get; set; }
            public int ApplyRowID { get; set; }
            public DateTime ApplyRowTime { get; set; }
            public string hearsl { get; set; }
            public string heardate { get; set; }
            public string analog { get; set; }
            public string Objsph { get; set; }
            public string Optsph { get; set; }
            public string Bothsphsm { get; set; }
            public string Sunaniofsph { get; set; }
            public string Ordrac { get; set; }
            public string nextdate { get; set; }
            public string hearby_resdesc { get; set; }
            public string noticy_resdesc { get; set; }
            public void ProcessHrattendData()
            {
                if (string.IsNullOrEmpty(Hrattend))
                    return;
                try
                {
                    XDocument xml = XDocument.Parse(Hrattend);
                    var persons = xml.Descendants("person");

                    // Extract objectors
                    var objectors = persons
                        .Where(p => p.Element("sidetype")?.Value == "আপত্তিকারী" ||
                                    p.Element("sidetype")?.Value == "আপত্তিকারীর পক্ষে")
                        .Select(p => p.Element("name")?.Value)
                        .Where(name => !string.IsNullOrEmpty(name))
                        .ToList();

                    // Extract respondents
                    var respondents = persons
                        .Where(p => p.Element("sidetype")?.Value == "আপত্তি প্রতিপক্ষ" ||
                                    p.Element("sidetype")?.Value == "আপত্তি প্রতিপক্ষের পক্ষে")
                        .Select(p => p.Element("name")?.Value)
                        .Where(name => !string.IsNullOrEmpty(name))
                        .ToList();

                    // Format names into comma-separated strings
                    objHrattend = string.Join(", ", objectors);
                    resHrattend = string.Join(", ", respondents);
                }
                catch (Exception ex)
                {
                    objHrattend = $"Error processing objectors: {ex.Message}";
                    resHrattend = $"Error processing respondents: {ex.Message}";
                }
            }
        }

        public class ApilUserCaseData
        {
            public string lscapplid { get; set; }
            public string comcod { get; set; }
            public string unitcod { get; set; }
            public DateTime applydat { get; set; }
            public string grnum { get; set; }
            public string crnum { get; set; }
            public string pubusrid { get; set; }
            public string rsnum { get; set; }
            public string shetnum { get; set; }
            public string pltnum { get; set; }
            public string spltnum { get; set; }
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
            public string prsbirth { get; set; }
            public string prsnidnum { get; set; }
            public string prsaddress { get; set; }
            public string sidetype { get; set; }
            public string aplystat { get; set; }
            public string ShortLscapplid
            {
                get
                {
                    if (string.IsNullOrEmpty(lscapplid))
                        return string.Empty;

                    if (lscapplid.Length >= 9)
                        return lscapplid.Substring(lscapplid.Length - 9);

                    return lscapplid;
                }
            }
        }

        public class Transaction3
        {
            public string TransactionId { get; set; }
            public DateTime TransactionDate { get; set; }
            public string Token { get; set; }
            public string Message { get; set; }
            public string InvoiceNo { get; set; }
            public DateTime InvoiceDate { get; set; }
            public string Status { get; set; }
            public string Branch { get; set; }
            public decimal RequestTotalAmount { get; set; }
            public decimal CustomerPaidAmount { get; set; }
            public decimal ExtraCharges { get; set; }
            public string SettlementDone { get; set; }
            public DateTime SettlementDate { get; set; }
            public string CustomerName { get; set; }
            public string PayMode { get; set; }
            public string PartyName { get; set; }
            public string ScrollNo { get; set; }
            public string SonaliVoucherLink { get; set; }
            public string ChallanLink { get; set; }
            public string ResponseContent { get; set; }
        }

        public class LscNoticDetail
        {
            public string Nsl { get; set; }
            public string NDate { get; set; }
            public string Ntext { get; set; }
            public string hearbyid { get; set; }
        }

        public class LscHearDetail
        {
            public string HearSl { get; set; }
            public string HearDate { get; set; }
            public string Analog { get; set; }
            public string ObjSph { get; set; }
            public string OptSph { get; set; }
            public string BothSphSm { get; set; }
            public string Sunaniofsph { get; set; }
            public string Multobi { get; set; }
            public string Ordrac { get; set; }
            public string NextDate { get; set; }
            public string objHrattend { get; set; }  // Objectors' names
            public string resHrattend { get; set; }  // Respondents' names

            public void ProcessHrattendData(string hrattendXml)
            {
                if (string.IsNullOrEmpty(hrattendXml))
                    return;

                try
                {
                    XDocument xml = XDocument.Parse(hrattendXml);
                    var persons = xml.Descendants("person");

                    var objectors = persons
                        .Where(p => p.Element("sidetype")?.Value == "আপত্তিকারী" ||
                                    p.Element("sidetype")?.Value == "আপত্তিকারীর পক্ষে")
                        .Select(p => p.Element("name")?.Value)
                        .Where(name => !string.IsNullOrEmpty(name))
                        .ToList();

                    var respondents = persons
                        .Where(p => p.Element("sidetype")?.Value == "আপত্তি প্রতিপক্ষ" ||
                                    p.Element("sidetype")?.Value == "আপত্তি প্রতিপক্ষের পক্ষে")
                        .Select(p => p.Element("name")?.Value)
                        .Where(name => !string.IsNullOrEmpty(name))
                        .ToList();

                    objHrattend = string.Join(Environment.NewLine,
                        objectors.Select((name, index) => $"{index + 1}. {name}"));

                    resHrattend = string.Join(Environment.NewLine,
                        respondents.Select((name, index) => $"{index + 1}. {name}"));
                }
                catch (Exception ex)
                {
                    objHrattend = $"Error processing objectors: {ex.Message}";
                    resHrattend = $"Error processing respondents: {ex.Message}";
                }
            }
        }

        public class lsc_hearing01
        {
            public string lscapplid { get; set; }
            public string lschearid { get; set; }
            public DateTime heardat { get; set; }
            public string refhearid { get; set; }
            public string hrefnote { get; set; }
            public string hrattend { get; set; }
            public string lschotice { get; set; }
            public string lsaplicantspc { get; set; }
            public string lsopntspc { get; set; }
            public string lsspcsumury { get; set; }
            public string hearbyid { get; set; }
            public string hactbyid { get; set; }
            public string hearstat { get; set; }
            public string statnote { get; set; }
            public long rowid { get; set; }
            public DateTime rowtime { get; set; }
            public lsc_hearing01()
            {

            }

            public lsc_hearing01(string lscapplid_, string lschearid_, string heardat_ = "01-Jan-1900", string refhearid_ = "", string hrefnote_ = "", string hrattend_ = "", string lschotice_ = "", string lsdetails_ = "",
                string lsaplicantspc_ = "", string lsopntspc_ = "", string lsspcsumury_ = "", string hearbyid_ = "",
                string hactbyid_ = "", string hearstat_ = "", string statnote_ = "", long rowid_ = 0, string rowtime_ = "01-Jan-1900")
            {
                this.lscapplid = lscapplid_;
                this.lschearid = lschearid_;
                this.heardat = DateTime.Parse(heardat_);
                this.refhearid = refhearid_;
                this.hrefnote = hrefnote_;
                this.hrattend = hrattend_;
                this.lschotice = lschotice_;
                this.lsaplicantspc = lsaplicantspc_;
                this.lsopntspc = lsopntspc_;
                this.lsspcsumury = lsspcsumury_;
                this.hearbyid = hearbyid_;
                this.hactbyid = hactbyid_;
                this.hearstat = hearstat_;
                this.statnote = statnote_;
                this.rowid = rowid_;
                this.rowtime = DateTime.Parse(rowtime_);
            }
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

        public class lsc_hearing02
        {
            public string lscapplid { get; set; }
            public string lschearid { get; set; }
            public DateTime heardat { get; set; }
            public string refhearid { get; set; }
            public string hrefnote { get; set; }
            public string lsaplicantspc { get; set; }
            public string lsopntspc { get; set; }
            public string lsbothspc { get; set; }
            public string hearofspc { get; set; }
            public string orderaction { get; set; }
            public string hearbyid { get; set; }
            public string hactbyid { get; set; }
            public string hearstat { get; set; }
            public string statnote { get; set; }
            public long rowid { get; set; }
            public DateTime rowtime { get; set; }
            public lsc_hearing02()
            {

            }

            public lsc_hearing02(string lscapplid_, string lschearid_, string heardat_ = "01-Jan-1900", string refhearid_ = "", string hrefnote_ = "",
                string lsaplicantspc_ = "", string lsopntspc_ = "", string lsbothspc_ = "", string hearofspc_ = "", string orderaction_ = "", string hearbyid_ = "",
                string hactbyid_ = "", string hearstat_ = "", string statnote_ = "", long rowid_ = 0, string rowtime_ = "01-Jan-1900")
            {
                this.lscapplid = lscapplid_;
                this.lschearid = lschearid_;
                this.heardat = DateTime.Parse(heardat_);
                this.refhearid = refhearid_;
                this.hrefnote = hrefnote_;
                this.lsaplicantspc = lsaplicantspc_;
                this.lsopntspc = lsopntspc_;
                this.lsbothspc = lsbothspc_;
                this.hearofspc = hearofspc_;
                this.orderaction = orderaction_;
                this.hearbyid = hearbyid_;
                this.hactbyid = hactbyid_;
                this.hearstat = hearstat_;
                this.statnote = statnote_;
                this.rowid = rowid_;
                this.rowtime = DateTime.Parse(rowtime_);
            }
        }
        #endregion
        public class apiresponse //updated 25-03-25
        {
            public string Message { get; set; }
            public string Status { get; set; }
        }

        public class IpnRequestModel
        {
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string Trid { get; set; } = string.Empty;
            public string Ttoken { get; set; } = string.Empty;
            public string Invno { get; set; } = string.Empty;
            public string Invdt { get; set; } = string.Empty;

        }





        #region User Authentication Class
        [Serializable]
        public class SignInInfo
        {
            //select comcod, rescode, signinnam, userpass, userrmrk, namesub, username, sealid, sealdesc, sessionid, terminalid, userphone, useremail from #tblsignin1
            //select comcod, rescode, perdesc from #tblsignin1 
            public string comcod { get; set; }
            public string rescode { get; set; }
            public string signinnam { get; set; }
            public string userpass { get; set; }
            public string userrmrk { get; set; }
            public string namesub { get; set; }
            public string username { get; set; }
            public string sealid { get; set; }
            public string sealdesc { get; set; }
            public string sessionid { get; set; }
            public string terminalid { get; set; }
            public string userphone { get; set; }
            public string useremail { get; set; }
            public SignInInfo()
            {

            }
        }
        [Serializable]
        public class SignInAuthInfo
        {
            //comcod, rescode, perdesc, ref.value('uap[1]', 'varchar(max)') as unitcodes
            public string comcod { get; set; }
            public string rescode { get; set; }
            public string perdesc { get; set; }
            public string unitcodes { get; set; }
        }

        [Serializable]
        public class UserInterfaceAuth
        {
            public List<uiObjInfo> uiObjInfoList { get; set; }

            public UserInterfaceAuth()
            {

            }
           
            [Serializable]
            public class AppUserList
            {
                public string slnum { get; set; }
                public string comcod { get; set; }
                public string rescode { get; set; }
                public string signinnam { get; set; }
                public string namedsg { get; set; }
                public string userrmrk { get; set; }
                public string userpass { get; set; }
                public string comsnam { get; set; }
            }

            [Serializable]
            public class uiObjInfo
            {
                public string slnum { get; set; }
                public string moduleid { get; set; }
                public string uicode { get; set; }
                public string uitype { get; set; }
                public string uidesc { get; set; }
                public bool objallow { get; set; }
                public string fontbold { get; set; }
                public string modulrmrk { get; set; }
                public uiObjInfo()
                {

                }
                public uiObjInfo(string _slnum = "", string _moduleid = "", string _uicode = "", string _uitype = "", string _uidesc = "", bool _objallow = false, string _fontbold = "Bold")
                {
                    this.slnum = _slnum;
                    this.moduleid = _moduleid;
                    this.uicode = _uicode;
                    this.uitype = _uitype;
                    this.uidesc = _uidesc;
                    this.objallow = _objallow;
                    this.fontbold = _fontbold;
                    switch (_moduleid)
                    {
                        case "Khatian": this.modulrmrk = "খতিয়ান বিষয়ক"; break;
                        case "Survey": this.modulrmrk = "জরিপ বিষয়ক"; break;
                        case "Case3031": this.modulrmrk = "মামলা বিষয়ক"; break;
                        case "General": this.modulrmrk = "অন্যান্য সাধারণ"; break;

                    }
                }
            }

            [Serializable]
            public class uiObjSignInAuth
            {
                public string moduleid { get; set; }
                public string uicode { get; set; }
                public bool objallow { get; set; }
            }

            [Serializable]
            public class AppFormClass
            {
                public string FormId { get; set; }
            }          
        }
        #endregion User Authentication Class

       
        [Serializable]
        public class AppMenuItem
        {
            public string Header { get; set; } = "";
            public string Uid { get; set; } = "";
            public string Tag { get; set; } = "";
            public string ToolTip { get; set; } = "";
            public string forcolor { get; set; } = "Black";
            public List<AppMenuItem> Items = new List<AppMenuItem>();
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

        public class ChallanresPonse01
        {
            public string REQUEST_ID { get; set; }
            public string REF_DATE { get; set; }
            public string REF_NO { get; set; }
            public string STATUS { get; set; }
            public string SCROLL_NO { get; set; }
            public string MESSAGE { get; set; }
            public string APPLICANT_NAME { get; set; }
            public string TRANAMOUNT { get; set; }
            public DateTime ack_timestamp { get; set; }
            public string ekPayTrxId { get; set; }
        }
        public class DlrsIpnResponse
        {
            public string ack_code { get; set; }
            public string ack_msg { get; set; }
            public string ack_timestamp { get; set; }
        }
        public class dbipnres
        {
            public string trnid { get; set; }
            public string trnstat { get; set; }

        }

        //added by NUr For convert image to base64 bit (30 aug 2025)
        public static class ImageHelper
        {
            public static string ToBase64(string relativePath)
            {
                try
                {
                    string fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath.TrimStart('/', '\\'));
                    if (!File.Exists(fullPath)) return "";

                    byte[] imageBytes = File.ReadAllBytes(fullPath);
                    string extension = Path.GetExtension(fullPath).ToLower();
                    string mimeType;

                    if (extension == ".jpg" || extension == ".jpeg")
                        mimeType = "image/jpeg";
                    else if (extension == ".png")
                        mimeType = "image/png";
                    else if (extension == ".gif")
                        mimeType = "image/gif";
                    else if (extension == ".svg")
                        mimeType = "image/svg+xml";
                    else
                        mimeType = "application/octet-stream";

                    return $"data:{mimeType};base64,{Convert.ToBase64String(imageBytes)}";
                }
                catch
                {
                    return "";
                }
            }
        }



        public class PaidTransactionInfo : INotifyPropertyChanged
        {
            private string _challanStatus;
            public string ChallanStatus
            {
                get => _challanStatus;
                set { _challanStatus = value; OnPropertyChanged(nameof(ChallanStatus)); }
            }

            private string _challanMessage;
            public string ChallanMessage
            {
                get => _challanMessage;
                set { _challanMessage = value; OnPropertyChanged(nameof(ChallanMessage)); }
            }

            private string _challanNo;
            public string ChallanNo
            {
                get => _challanNo;
                set { _challanNo = value; OnPropertyChanged(nameof(ChallanNo)); }
            }

            private int _serialNo;
            public int SerialNo
            {
                get => _serialNo;
                set { _serialNo = value; OnPropertyChanged(nameof(SerialNo)); }
            }

            public bool IsSelected { get; set; }
            public string TRNID { get; set; }
            public string EKTRNID { get; set; }
            public string AMMOUNT { get; set; }
            public string TRNSTAT { get; set; }
            public DateTime ROWTIME { get; set; }

            public List<KhatianInfo> KhatianList { get; set; } = new List<KhatianInfo>();
            public CustomerInfo Customer { get; set; } = new CustomerInfo();

            public EkpayIniResponse EkpayIni { get; set; }
            public EkpayIpnRequest EkpayIpn { get; set; }
            public DlrsIpnResponse DlrsIpn { get; set; }

            public event PropertyChangedEventHandler PropertyChanged;
            protected void OnPropertyChanged(string propertyName) =>
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        public class EkpayIniResponse
        {
            public string Token { get; set; }
            public string Expiration { get; set; }
            public string MsgCode { get; set; }
            public string MsgDetail { get; set; }
            public string Timestamp { get; set; }
        }

        // From EKPAYIPNREQ XML
        public class EkpayIpnRequest
        {
            public string secure_token { get; set; }
            public string msg_code { get; set; }
            public string msg_det { get; set; }
            public string req_timestamp { get; set; }
            public string mer_reg_id { get; set; }
            public string ipn_info { get; set; }
            public string redirect_to { get; set; }
            public string dgtl_sign { get; set; }
            public string ord_desc { get; set; }
            public string remarks { get; set; }
            public decimal trnx_amt { get; set; }
            public string trnx_id { get; set; }
            public string mer_trnx_id { get; set; }
            public string curr { get; set; }
            public string pi_trnx_id { get; set; }
            public string pi__charge { get; set; }
            public decimal ekpay_charge { get; set; }
            public decimal pi_discount { get; set; }
            public decimal total_ser_chrg { get; set; }
            public decimal discount { get; set; }
            public decimal promo_discount { get; set; }
            public decimal total_pabl_amt { get; set; }
        }
        public class KhatianInfo
        {
            public string UnitCode { get; set; }
            public string KhatianNo { get; set; }
            public string ComCod { get; set; }
            public string RsNum { get; set; }
            public string Mouza { get; set; }
            public string Owner { get; set; }
            public string Division { get; set; }
            public string District { get; set; }
            public string Upazila { get; set; }
            public string Survey { get; set; }
        }
        public class CustomerInfo
        {
            public string Name { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string NID { get; set; }
            public string DOB { get; set; }
        }


        public class FastObservableCollection<T> : ObservableCollection<T>
        {
            public void AddRange(IEnumerable<T> items)
            {
                if (items == null) return;

                foreach (var item in items)
                    Items.Add(item); // directly to the internal list

                OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
            }
        }



        public class PaymentRequestModel
        {
            public string Amount { get; set; }
            public string userpubid { get; set; }
            public string Method { get; set; }
            public lsc_apply00 Apply00 { get; set; }
            public List<lsc_apply01> Apply01 { get; set; }
            public string mamlaHeadVal { get; set; }
            public string mamlaTypeId { get; set; }

        }





    }
}
