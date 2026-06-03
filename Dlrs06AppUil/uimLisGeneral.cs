using Dlrs00EntityLib;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Dlrs06AppUil
{
    [Serializable]
    public class uimLisGeneral
    {

        #region Retrive Information From API Functions Only

        public CustomClasses.DlrsApiAccParms SetParamToSendSMSMessage(string CompCode, string _pnNo1, string _msgbody1a)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "API_FUN_APP_SEND_MESSAGE01";
            pap1.parm01 = _pnNo1;
            pap1.parm02 = _msgbody1a;
            return pap1;
        }


        public CustomClasses.DlrsApiAccParms SetParamToGetAuthModuleList(string CompCode, string _hccode, string _signinnam)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "API_FUN_APP_AUTHMODULELIST01";
            pap1.parm01 = _hccode;
            pap1.parm02 = _signinnam;
            return pap1;
        }
        public CustomClasses.DlrsApiAccParms SetParamToGetMenuItemList(string CompCode, string _hccode)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "API_FUN_APP_MENUELIST01";
            pap1.parm01 = _hccode;
            return pap1;
        }



        #endregion Retrive Information From API Functions Only
        #region Retrive/Update Information From/To database

        #region DLRSLSINF_0000SYSDB
        public CustomClasses.DlrsApiAccParms SetParamSysAllZoneCodeBook(string CompCode, string versType, string versnum)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_ALLZONELIST01",
                parm01 = versType,
                parm02 = versnum
            };
            return pap1;
        }
        public CustomClasses.DlrsApiAccParms SetcompInf(string compid)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = compid,
                ProcID = "KEY_COMPINFO01",
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysPhone2UserInf(string CompCode, string userPhone1 = "")
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_FINDPHONE2USER01",
                parm01 = userPhone1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSys2GetSesionIdByQR(string CompCode, string UserSignInName1, string UserSignInPass1, string AppTerminalSlNo1, string QRCode1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_USERSESIONQR01",
                parm01 = UserSignInName1,
                parm02 = UserSignInPass1,
                parm03 = AppTerminalSlNo1,
                parm04 = QRCode1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysSignIn(string CompCode, string SignInName = "XXXXXXXX", string hcPass = "XXXXXXXXXXXX", string TerminalID = "UNKNOWN",
            string newPass1 = "ABCD", string newPass2 = "EFGH", string userOtp1 = "", string OtpVers1 = "", string TerminalSl = "")
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_USERSIGNIN01",
                parm01 = SignInName,
                parm02 = hcPass,
                parm03 = TerminalID,
                parm04 = newPass1,
                parm05 = newPass2,
                parm06 = userOtp1,
                parm07 = OtpVers1,
                parm08 = TerminalSl
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysSignVer(string CompCode, string SignInName = "XXXXXXXX", string hcPass = "XXXXXXXXXXXX", string TerminalID = "UNKNOWN",
           string newPass1 = "ABCD", string newPass2 = "EFGH", string userOtp1 = "", string OtpVers1 = "", string TerminalSl = "")
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_USERSIGNVER01",
                parm01 = SignInName,
                parm02 = hcPass,
                parm03 = TerminalID,
                parm04 = newPass1,
                parm05 = newPass2,
                parm06 = userOtp1,
                parm07 = OtpVers1,
                parm08 = TerminalSl
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysPermittedObjectInfo(string CompCode, string SignInName = "XXXXXXXX")
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_USEROBJECTINF01",
                parm01 = SignInName,
                parm02 = CustomBaseInfo.SignedInUserList[0].rescode
            };
            return pap1;
        }


        public CustomClasses.DlrsApiAccParms SetParamSysCompBrnSecCodeBook(string CompCode, string versType, string versnum)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_COMPBRNSECLIST01",
                parm01 = versType,
                parm02 = versnum
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysVersionGenInf()
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ProcID = "KEY_SYS_VERSIONCHK01";
            return pap1;
        }

      

        public CustomClasses.DlrsApiAccParms SetParamSysDocsUrlInf(string CompCode)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_SYS_DOCSURLINF01";
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysResInfCodeBook(string CompCode, string FilterGroup = "%",
            string FilterLevel = "1", string FilterControl = "", string OwnUserId1 = "xxxxxxxxxxxx")
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_RESCODLIST01",
                parm01 = FilterGroup, // "%";
                parm02 = FilterLevel, // "12345";
                parm03 = FilterControl,
                parm04 = OwnUserId1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysAreaInfCodeBook(string CompCode, string AreaManinGroup1, string AreaLevel1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_LANDAREALIST01",
                parm01 = AreaManinGroup1,
                parm02 = AreaLevel1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysLandTypeCodeBook(string CompCode)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_LANDTYPELIST01"
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysLandUseCodeBook(string CompCode)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_LANDUSELIST01"
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysUpdateLandUseInf(string CompCode, string _lucode1, string _luname1, string _lutype1, string _addEdit1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_UPDATE_LUSECODE01",
                parm01 = _lucode1,
                parm02 = _luname1,
                parm03 = _lutype1,
                parm10 = _addEdit1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysUpdateResInf(string CompCode, string sircode1, string sirdesc1,
            string sirtype1, string sirtdes1, string sirunit1, string sirphone1, string siremail1, string AddEdit1)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_SYS_UPDATE_RESINF01";
            pap1.parm01 = sircode1;
            pap1.parm02 = sirdesc1;
            pap1.parm03 = sirtype1;
            pap1.parm04 = sirtdes1;
            pap1.parm05 = sirunit1;
            pap1.parm06 = sirphone1;
            pap1.parm07 = siremail1;
            pap1.parm10 = AddEdit1;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysUpdateMobileSMSLog(string CompCode, string msgbyid1a, string msgses1a, string msgtrm1a,
              string msgsendto1a, string msgref1a, string msgbody1a, string msgapires1a, string msgstatus1a)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_SYS_UPDATE_SENDSMSLOGS01";
            pap1.parm01 = msgbyid1a;
            pap1.parm02 = msgses1a;
            pap1.parm03 = msgtrm1a;
            pap1.parm04 = msgsendto1a;
            pap1.parm05 = msgref1a;
            pap1.parm06 = msgbody1a;
            pap1.parm07 = msgapires1a;
            pap1.parm08 = msgstatus1a;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysUpdateAreaInf(string CompCode, string _unitcod, string _unitnam, string _unitrefs,
          string _resanum, string _geocode, string _areatype, string _unittype, string AddEdit1, string lattitude, string longitute, string unitresnum)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_UPDATE_AREACODE01",
                parm01 = _unitcod,
                parm02 = _unitnam,
                parm03 = _unitrefs,
                parm04 = _resanum,
                parm05 = _geocode,
                parm06 = _areatype,
                parm07 = _unittype,
                parm10 = AddEdit1,
                parm11 = lattitude,
                parm12 = longitute,
                parm13 = unitresnum
            };
            return pap1;
        }
        public CustomClasses.DlrsApiAccParms SetParamUserLogInfo(string CompCode, string _userid1 = "%", string _date1 = "01-Oct-2019",
           string _date2 = "31-Oct-2019", string _trmid1 = "%", string _lofref1 = "%", string _lofref2 = "%", string _lofref3 = "%")
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_USERLOGLIST01",
                parm01 = _userid1,
                parm02 = _date1,
                parm03 = _date2,
                parm04 = _trmid1,
                parm05 = _lofref1,
                parm06 = _lofref2,
                parm07 = _lofref3
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysUpdateSectInf(string CompCode, string sectcode1, string sectdesc1, string secttdes1, string AddEdit1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_UPDATE_COMPSEC01",
                parm01 = sectcode1,
                parm02 = sectdesc1,
                parm03 = secttdes1,
                parm10 = AddEdit1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysUserList(string CompCode, string FilterGroup = "%")
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_SYS_APPUSERLIST01";
            pap1.parm01 = FilterGroup;
            pap1.parm02 = CustomBaseInfo.SignedInUserList[0].rescode;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysUpdateUserInf(string CompCode, string AddEdit, string hccode1, string signinnam1,
            string hcpass1, string userrmrk1, string updatetype1, byte[] UserAuth1, DataSet dsarea1, DataSet signature)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_SYS_UPDATE_USERINF01";
            pap1.parmJson1 = JsonConvert.SerializeObject(dsarea1, Formatting.Indented);
            pap1.parmJson2 = JsonConvert.SerializeObject(signature, Formatting.Indented);
            pap1.ds1nam = (dsarea1 == null ? "ds1a" : dsarea1.DataSetName);
            pap1.ds2nam = (dsarea1 == null ? "ds2a" : signature.DataSetName);
            pap1.parmBin01 = UserAuth1;
            pap1.parm01 = AddEdit;  //  = "CHANGEPASS"
            pap1.parm02 = hccode1;
            pap1.parm03 = signinnam1;
            pap1.parm04 = hcpass1;
            pap1.parm05 = userrmrk1;
            pap1.parm06 = updatetype1; // "UPDATEGENERAL" // "UPDATPRIVILEGES"
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysUserSealList(string CompCode, string rescode1 = "XXXXXXXXXXXX")
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_SYS_USERSEALLIST01";
            pap1.parm01 = rescode1;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysUpdateUserSeal(string CompCode, string rescode1, string sealid1, string sealdat1, string sealdesc1, string sealrmrk1, string sealactive1)
        {
            // rescode, sealid, sealdat, sealdesc, sealrmrk, sealactive
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_SYS_UPDATE_SEALINF01";
            pap1.parm01 = rescode1;
            pap1.parm02 = sealid1;
            pap1.parm03 = sealdat1;
            pap1.parm04 = sealdesc1;
            pap1.parm05 = sealrmrk1;
            pap1.parm06 = sealactive1;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysUpdateTerminalConfig(string CompCode, string TerminalSlNo1,
           string TerminalName1, string Terminalsdes1, DataSet TerminalData1)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_UPDATE_TERMINALCFG01";
            pap1.parmJson1 = JsonConvert.SerializeObject(TerminalData1, Formatting.Indented);
            pap1.ds1nam = (TerminalData1 == null ? "ds1a" : TerminalData1.DataSetName);
            //pap1.parmXml01 = TerminalData1;
            pap1.parm01 = TerminalSlNo1;
            pap1.parm02 = TerminalName1;
            pap1.parm03 = Terminalsdes1;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysUpdateTerminalUser(string CompCode, string TerminalSlNo1, DataSet TerminalUserData1)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_SYS_UPDATE_TERMINALUSER01";
            pap1.parmJson1 = JsonConvert.SerializeObject(TerminalUserData1, Formatting.Indented);
            pap1.ds1nam = (TerminalUserData1 == null ? "ds1a" : TerminalUserData1.DataSetName);
            //pap1.parmXml01 = TerminalUserData1;
            pap1.parm01 = TerminalSlNo1;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysRetriveTerminalConfig(string CompCode, string TerminalSlNo1, string TerminalName1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_TERMINALCFG01",
                parm01 = TerminalSlNo1,
                parm02 = TerminalName1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysRetriveTerminalUser(string CompCode, string TerminalSlNo1 = "%", string UserID1 = "%")
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_TERMINALUSER01",
                parm01 = TerminalSlNo1,
                parm02 = UserID1
            };
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysUserLogInfo(string CompCode, string _userid1 = "%", string _date1 = "01-Oct-2019",
           string _date2 = "31-Oct-2019", string _trmid1 = "%", string _lofref1 = "%", string _lofref2 = "%", string _lofref3 = "%")
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SYS_USERLOGLIST01",
                parm01 = _userid1,
                parm02 = _date1,
                parm03 = _date2,
                parm04 = _trmid1,
                parm05 = _lofref1,
                parm06 = _lofref2,
                parm07 = _lofref3
            };
            return pap1;
        }

        #endregion DLRSLSINF_0000SYSDB


        public CustomClasses.DlrsApiAccParms SetParamDocsUrlInf(string CompCode)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_SYS_DOCSURLINF01";
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamUpdateUserLog(string CompCode, string logbyid1a, string logses1a, string logtrm1a,
                string trnnum1a, string logref1a, DataSet logdata1a)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_UPDATE_USERLOGS01";
            pap1.parmJson1 = JsonConvert.SerializeObject(logdata1a, Formatting.Indented);
            pap1.ds1nam = (logdata1a == null ? "ds1a" : logdata1a.DataSetName);
            //pap1.parmXml01 = logdata1a;
            pap1.parm01 = logbyid1a;
            pap1.parm02 = logses1a;
            pap1.parm03 = logtrm1a;
            pap1.parm04 = trnnum1a;
            pap1.parm05 = logref1a;
            return pap1;
        }
        public CustomClasses.DlrsApiAccParms SetParamSysUpdateUserLog(string CompCode, string logbyid1a, string logses1a, string logtrm1a,
            string trnnum1a, string logref1a, DataSet logdata1a)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_SYS_UPDATE_USERLOGS01";
            pap1.parmJson1 = JsonConvert.SerializeObject(logdata1a, Formatting.Indented);
            pap1.ds1nam = (logdata1a == null ? "ds1a" : logdata1a.DataSetName);
            //pap1.parmXml01 = logdata1a;
            pap1.parm01 = logbyid1a;
            pap1.parm02 = logses1a;
            pap1.parm03 = logtrm1a;
            pap1.parm04 = trnnum1a;
            pap1.parm05 = logref1a;
            return pap1;
        }
        public CustomClasses.DlrsApiAccParms SetParamUpdateMobileSMSLog(string CompCode, string msgbyid1a, string msgses1a, string msgtrm1a,
                string msgsendto1a, string msgref1a, string msgbody1a, string msgapires1a, string msgstatus1a)
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_UPDATE_SENDSMSLOGS01";
            pap1.parm01 = msgbyid1a;
            pap1.parm02 = msgses1a;
            pap1.parm03 = msgtrm1a;
            pap1.parm04 = msgsendto1a;
            pap1.parm05 = msgref1a;
            pap1.parm06 = msgbody1a;
            pap1.parm07 = msgapires1a;
            pap1.parm08 = msgstatus1a;
            return pap1;
        }


        public CustomClasses.DlrsApiAccParms SetParamSMSLogInfo(string CompCode, string _userid1 = "%", string _date1 = "01-Oct-2019",
                string _date2 = "31-Oct-2019", string _trmid1 = "%", string _lofref1 = "%", string _lofref2 = "%", string _lofref3 = "%")
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_SMSLOGSLIST01",
                parm01 = _userid1,
                parm02 = _date1,
                parm03 = _date2,
                parm04 = _trmid1,
                parm05 = _lofref1,
                parm06 = _lofref2,
                parm07 = _lofref3
            };
            return pap1;
        }
        public CustomClasses.DlrsApiAccParms SetParamSysMouzaStatusList01(string CompCode1, string RsNum1 = "%", string UnitCod1 = "%", string KhatSales1 = "")
        {
            return new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode1,
                ProcID = "KEY_SYS_PUBVIEWMOUZALIST01",
                parm02 = RsNum1,
                parm03 = UnitCod1,
                parm04 = KhatSales1 // "KHATSALES"
            };
        }
        public CustomClasses.DlrsApiAccParms SetParamAreaInfCodeBook(string CompCode, string AreaManinGroup1, string AreaLevel1)
        {
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode,
                ProcID = "KEY_LANDAREALIST01",
                parm01 = AreaManinGroup1,
                parm02 = AreaLevel1
            };
            return pap1;
        }

        #endregion  Retrive/Update Information From/To database

        public CustomClasses.DlrsApiAccParms SetParamAppUserList(string CompCode, string FilterGroup = "%")
        {
            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = CompCode;
            pap1.ProcID = "KEY_APPUSERLIST01";
            pap1.parm01 = FilterGroup;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysMouzaStatusListMap01(string CompCode1, string RsNum1 = "%", string UnitCod1 = "%")
        {
            return new CustomClasses.DlrsApiAccParms
            {
                ComCod = CompCode1,
                ProcID = "KEY_SYS_PUBVIEWMAPLIST01",
                parm02 = RsNum1,
                parm03 = UnitCod1
            };
        }
        public CustomClasses.DlrsApiAccParms SetParamForSealSignature(string hccode)
        {

            var pap1 = new CustomClasses.DlrsApiAccParms();
            pap1.ComCod = "0000";
            pap1.ProcID = "KEY_SYS_FINDSEALSIGNATUREBYRESCODE";
            pap1.parm02 = hccode;
            return pap1;
        }

        public CustomClasses.DlrsApiAccParms SetParamSysGetServiceReceipant()
        {
            string today = DateTime.Today.ToString("yyyy-MM-dd");
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {

                ProcID = "KEY_SYS_KHTSELES_SERVICE_COUNT",
                parm02 = today
            };
            return pap1;
        }


        public CustomClasses.DlrsApiAccParms SetParamSysgetSalesSUM(string comcode,string fromdate,string todate,string level)
        {
           
            CustomClasses.DlrsApiAccParms pap1 = new CustomClasses.DlrsApiAccParms
            {

                ProcID = "KEY_SYS_KHTSALSUM01",
                ComCod = comcode,
                parm02 = fromdate,
                parm03= todate,
                parm04= level


            };
            return pap1;
        }


    }
}
