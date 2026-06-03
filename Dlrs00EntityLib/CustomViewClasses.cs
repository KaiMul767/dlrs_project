using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Linq;

namespace Dlrs00EntityLib
{
    public class CustomViewClasses
    {

        [Serializable]
        public static class DevUserAuth
        {
            public static readonly string DevUserID = "SYSADMIN2";   // "SYSADMIN1";
            public static readonly string DevUserPass = "2222";       // "1111";
        }

        [Serializable]
        public class AreaListViewItem
        {
            // slnum, comcod, unitcod, unitnam, unitrefs, ursstatus, resanum, rowid, unitcod1, unitdesc1, unitdesc2,
            // fbold, fcolor, unittype, geocode, areatype, areatypedes,            
            public string slnum { get; set; }
            public string comcod { get; set; }
            public string unitcod { get; set; }
            public string unitnam { get; set; }
            public string unittype { get; set; }
            public string unitrefs { get; set; }
            public string rescode { get; set; }
            public string ursstatus { get; set; }
            public string resanum { get; set; }
            public string geocode { get; set; }
            public string areatype { get; set; }
            public string areatypedes { get; set; }
            public long rowid { get; set; }
            public string unitcod1 { get; set; }
            public string unitdesc1 { get; set; }
            public string unitdesc2 { get; set; }
            public string fbold { get; set; }
            public string fcolor { get; set; }
            public string StaffResDesc1 { get; set; } = string.Empty;
        }

        public class boundarydata
        {
            // slnum, comcod, unitcod, unitnam, unitrefs, ursstatus, resanum, rowid, unitcod1, unitdesc1, unitdesc2,
            // fbold, fcolor, unittype, geocode, areatype, areatypedes,            

            public string unitcod { get; set; }
            public string unitnam { get; set; }
            public string boundary { get; set; }
        }

        [Serializable]
        public class LandTypeListViewItem
        {
            // ltcode, ltname, ptitle, ltdesc
            public string ltcode { get; set; }
            public string ltname { get; set; }
            public string ptitle { get; set; }
            public string ltdesc { get; set; }
        }

        [Serializable]
        public class ResListViewItem
        {
            public string slnum { get; set; }
            public string rescode { get; set; }
            public string rescode1 { get; set; }
            public string resdesc { get; set; }
            public string restype { get; set; }
            public string restdes { get; set; }
            public string resunit { get; set; }
            public string resphone { get; set; }
            public string resemail { get; set; }
            public string fbold { get; set; }
            public string fcolor { get; set; }
        }

        [Serializable]
        public class SectListViewItem
        {
            public string slnum { get; set; }
            public string sectcod { get; set; }
            public string sectcod1 { get; set; }
            public string sectname { get; set; }
            public string sectdesc { get; set; }
            public string sectdesc1 { get; set; }
            public string fbold { get; set; }
            public string fcolor { get; set; }
        }

       
        [Serializable]
        public class GenDetailsListInfo
        {
            public int slnum { get; set; }
            public string tblcode { get; set; }
            public string gencode { get; set; }
            public string gendesc { get; set; }
            public string repeatsl { get; set; }
            public string dataval { get; set; }
        }

        [Serializable]
        public class DraftTransactionList
        {
            // slnum, comcod, draftnum, draftnum1, draftrmrk, draftbyid, draftuser, draftbynam, draftses, drafttrm, rowid, rowtime1

            public int slnum { get; set; }
            public string comcod { get; set; }
            public string draftnum { get; set; }
            public string draftnum1 { get; set; }
            public string draftrmrk { get; set; }
            public string draftbyid { get; set; }
            public string draftuser { get; set; }
            public string draftbynam { get; set; }
            public string draftses { get; set; }
            public string drafttrm { get; set; }
            public long rowid { get; set; }
            public string rowtime1 { get; set; }

        }

        public class TerminalInfo
        {
            [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
            private static extern bool GetVolumeInformation(string Volume, StringBuilder VolumeName, uint VolumeNameSize, out uint SerialNumber, out uint SerialNumberLength,
            out uint flags, StringBuilder fs, uint fs_size);

            public int slnum { get; set; }
            public string InfoTitle { get; set; }
            public string InfoValue { get; set; }

            public List<TerminalInfo> GetDriveInfo()
            {
                List<TerminalInfo> list1 = new List<TerminalInfo>();
                StringBuilder volumename = new StringBuilder(256);
                StringBuilder fstype = new StringBuilder(256);
                bool ok = false;
                int sl1 = 1;
                foreach (string drives in Environment.GetLogicalDrives())
                {
                    ok = GetVolumeInformation(drives, volumename, (uint)volumename.Capacity - 1, out uint serialNum,
                                           out uint serialNumLength, out uint flags, fstype, (uint)fstype.Capacity - 1);
                    if (ok)
                    {
                        list1.Add(new TerminalInfo() { slnum = sl1, InfoTitle = "Dirve Name : ", InfoValue = drives });
                        list1.Add(new TerminalInfo() { slnum = sl1, InfoTitle = "Volume Serial No of " + drives + " : ", InfoValue = serialNum.ToString() });
                        if (volumename != null)
                            list1.Add(new TerminalInfo() { slnum = sl1, InfoTitle = "Volume Name of " + drives + " : ", InfoValue = volumename.ToString() });

                        if (fstype != null)
                            list1.Add(new TerminalInfo() { slnum = sl1, InfoTitle = "FileType of " + drives + " : ", InfoValue = fstype.ToString() });

                    }
                    ok = false;
                    sl1++;
                }
                return list1;
            }
        }

        public List<TerminalInfo> TerminalConfigure()
        {
            TerminalInfo ts1 = new TerminalInfo();
            return ts1.GetDriveInfo();
        }



        public class PloatInfo
        {
            public string unitcod { get; set; }
            public string rsnum { get; set; }
            public string shetnum { get; set; }
            public string pltnum { get; set; }
            public string DisplayPlotNumber
            {
                get
                {
                    int displayLength = 4;
                    string displayPlotNum = pltnum.Length <= displayLength ? pltnum : pltnum.Substring(pltnum.Length - displayLength);
                    return $"দাগ নম্বর - {CustomFunctions.UnicodeNumEng2Ban(displayPlotNum)}";
                }
            }
        }
        #region Khatian Related Information 
        [Serializable]
        public class KhatPrimaryInfo
        {
            //ComCod, rsnum, unitcod, khtnum, khtver, ltcode, ltname, kremark, khtstatus, usrid, usrses, termid, rowid, rowtime
            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string khtnum { get; set; }
            public int khtver { get; set; }
            public string ltcode { get; set; }
            public string ltname { get; set; }
            public string kremark { get; set; }
            public string khtstatus { get; set; }
            public string usrid { get; set; }
            public string usrses { get; set; }
            public string termid { get; set; }
            public Int64 rowid { get; set; }
            public DateTime rowtime { get; set; }
        }

        [Serializable]
        public class KhatOwnerListViewItem
        {
            #region Class Properties

            // comcod, rsnum, unitcod, khtnum, ownrgrp, ownrnum, ownname, gender, nidnum, bregnum, fathernam, mothernam, spousenam, phone01, email01, address01, ownrarea, rowid, rowtime
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string khtnum { get; set; }
            public string ownrgrp { get; set; }
            public string ownrnum { get; set; }
            public int ownver { get; set; }
            public string ownname { get; set; }
            public string gender { get; set; }
            public string nidnum { get; set; }
            public string bregnum { get; set; }
            public string fathernam { get; set; }
            public string mothernam { get; set; }
            public string spousenam { get; set; }
            public string phone01 { get; set; }
            public string email01 { get; set; }
            public string address01 { get; set; }
            public string ownrarea { get; set; }
            public string khtstatus { get; set; }

            public string ownname_color { get; set; } //  1
            public string gender_color { get; set; } //  1
            public string nidnum_color { get; set; } //  1
            public string bregnum_color { get; set; } //  1
            public string fathernam_color { get; set; } //  1
            public string mothernam_color { get; set; } //  1
            public string spousenam_color { get; set; } //  1
            public string phone01_color { get; set; } //  1
            public string email01_color { get; set; } //  1
            public string address01_color { get; set; } //  1C 
            public string ownrarea_color { get; set; } //  1

            public string ownname_sthru { get; set; } //  1
            public string gender_sthru { get; set; } //  1
            public string nidnum_sthru { get; set; } //  1
            public string bregnum_sthru { get; set; } //  1
            public string fathernam_sthru { get; set; } //  1
            public string mothernam_sthru { get; set; } //  1
            public string spousenam_sthru { get; set; } //  1
            public string phone01_sthru { get; set; } //  1
            public string email01_sthru { get; set; } //  1
            public string address01_sthru { get; set; } //  1
            public string ownrarea_sthru { get; set; } //  1
            #endregion
            public KhatOwnerListViewItem()
            {

            }
            public KhatOwnerListViewItem(string _rsnum = "", string _unitcod = "", string _khtnum = "", string _ownrgrp = "", string _ownrnum = "", int _ownver = 0,
                string _ownname = "", string _gender = "", string _nidnum = "", string _bregnum = "", string _fathernam = "", string _mothernam = "", string _spousenam = "",
                string _phone01 = "", string _email01 = "", string _address01 = "", string _ownrarea = "", string _khtstatus = "", string _ownname_color = "", string _gender_color = "",
                string _nidnum_color = "", string _bregnum_color = "", string _fathernam_color = "", string _mothernam_color = "", string _spousenam_color = "",
                string _phone01_color = "", string _email01_color = "", string _address01_color = "", string _ownrarea_color = "", string _ownname_sthru = "", string _gender_sthru = "",
                string _nidnum_sthru = "", string _bregnum_sthru = "", string _fathernam_sthru = "", string _mothernam_sthru = "", string _spousenam_sthru = "",
                string _phone01_sthru = "", string _email01_sthru = "", string _address01_sthru = "", string _ownrarea_sthru = "", string _common_color = "DarkBlue",
                string _common_sthru = "Collapsed")
            {
                this.rsnum = _rsnum;
                this.unitcod = _unitcod;
                this.khtnum = _khtnum;
                this.ownrgrp = _ownrgrp;
                this.ownrnum = _ownrnum;
                this.ownver = _ownver;
                this.ownname = _ownname;
                this.gender = _gender;
                this.nidnum = _nidnum;
                this.bregnum = _bregnum;
                this.fathernam = _fathernam;
                this.mothernam = _mothernam;
                this.spousenam = _spousenam;
                this.phone01 = _phone01;
                this.email01 = _email01;
                this.address01 = _address01;
                this.ownrarea = _ownrarea;
                this.khtstatus = _khtstatus;

                this.ownname_color = (_ownname_color.Length == 0 ? _common_color : _ownname_color);
                this.gender_color = (_gender_color.Length == 0 ? _common_color : _gender_color);
                this.nidnum_color = (_nidnum_color.Length == 0 ? _common_color : _nidnum_color);
                this.bregnum_color = (_bregnum_color.Length == 0 ? _common_color : _bregnum_color);
                this.fathernam_color = (_fathernam_color.Length == 0 ? _common_color : _fathernam_color);
                this.mothernam_color = (_mothernam_color.Length == 0 ? _common_color : _mothernam_color);
                this.spousenam_color = (_spousenam_color.Length == 0 ? _common_color : _spousenam_color);
                this.phone01_color = (_phone01_color.Length == 0 ? _common_color : _phone01_color);
                this.email01_color = (_email01_color.Length == 0 ? _common_color : _email01_color);

                this.address01_color = (_address01_color.Length == 0 ? _common_color : _address01_color);
                this.ownrarea_color = (_ownrarea_color.Length == 0 ? _common_color : _ownrarea_color);
                this.ownname_sthru = (_ownname_sthru.Length == 0 ? _common_sthru : _ownname_sthru);
                this.gender_sthru = (_gender_sthru.Length == 0 ? _common_sthru : _gender_sthru);
                this.nidnum_sthru = (_nidnum_sthru.Length == 0 ? _common_sthru : _nidnum_sthru);
                this.bregnum_sthru = (_bregnum_sthru.Length == 0 ? _common_sthru : _bregnum_sthru);
                this.fathernam_sthru = (_fathernam_sthru.Length == 0 ? _common_sthru : _fathernam_sthru);
                this.mothernam_sthru = (_mothernam_sthru.Length == 0 ? _common_sthru : _mothernam_sthru);
                this.spousenam_sthru = (_spousenam_sthru.Length == 0 ? _common_sthru : _spousenam_sthru);
                this.phone01_sthru = (_phone01_sthru.Length == 0 ? _common_sthru : _phone01_sthru);
                this.email01_sthru = (_email01_sthru.Length == 0 ? _common_sthru : _email01_sthru);
                this.address01_sthru = (_address01_sthru.Length == 0 ? _common_sthru : _address01_sthru);
                this.ownrarea_sthru = (_ownrarea_sthru.Length == 0 ? _common_sthru : _ownrarea_sthru);
            }
        }

        [Serializable]
        public class KhatPlotListViewItem
        {
            #region Class Properties

            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string khtnum { get; set; }
            public string slnum { get; set; }
            public int pltver { get; set; }
            public string pltnum { get; set; }
            public string kriuse { get; set; }
            public string nkriuse { get; set; }
            public string lutype { get; set; }
            public string lucode { get; set; }
            public string luname { get; set; }
            public string tpltarea { get; set; }
            public string khtshare { get; set; }
            public string kpltarea { get; set; }
            public string kpltrmrk { get; set; }
            public string skhtnum { get; set; }
            public string spltnum { get; set; }
            public string cpltnum { get; set; }
            public string khtstatus { get; set; }

            public string pltnum_color { get; set; }  //  4
            public string kriuse_color { get; set; }
            public string nkriuse_color { get; set; }
            public string lutype_color { get; set; }
            public string luname_color { get; set; }    // 3            
            public string tpltarea_color { get; set; }
            public string khtshare_color { get; set; } // 7
            public string kpltarea_color { get; set; }
            public string kpltrmrk_color { get; set; }     // 9
            public string skhtnum_color { get; set; }
            public string spltnum_color { get; set; }
            public string cpltnum_color { get; set; }

            public string pltnum_sthru { get; set; }  //  4
            public string kriuse_sthru { get; set; }
            public string nkriuse_sthru { get; set; }
            public string lutype_sthru { get; set; }
            public string luname_sthru { get; set; }    // 3            
            public string tpltarea_sthru { get; set; }
            public string khtshare_sthru { get; set; } // 7
            public string kpltarea_sthru { get; set; }
            public string kpltrmrk_sthru { get; set; }     // 9
            public string skhtnum_sthru { get; set; }
            public string spltnum_sthru { get; set; }
            public string cpltnum_sthru { get; set; }
            #endregion
            public KhatPlotListViewItem()
            {

            }

            public KhatPlotListViewItem(string _rsnum = "", string _unitcod = "", string _khtnum = "", string _slnum = "", int _pltver = 0, string _pltnum = "", string _kriuse = "", string _nkriuse = "",
                string _lutype = "", string _lucode = "", string _luname = "", string _tpltarea = "", string _khtshare = "", string _kpltarea = "", string _kpltrmrk = "", string _skhtnum = "",
                string _spltnum = "", string _cpltnum = "", string _khtstatus = "", string _pltnum_color = "", string _kriuse_color = "", string _nkriuse_color = "", string _lutype_color = "",
                string _luname_color = "", string _tpltarea_color = "", string _khtshare_color = "", string _kpltarea_color = "", string _kpltrmrk_color = "", string _skhtnum_color = "",
                string _spltnum_color = "", string _cpltnum_color = "", string _pltnum_sthru = "", string _kriuse_sthru = "", string _nkriuse_sthru = "", string _lutype_sthru = "",
                string _luname_sthru = "", string _tpltarea_sthru = "", string _khtshare_sthru = "", string _kpltarea_sthru = "", string _kpltrmrk_sthru = "", string _skhtnum_sthru = "",
                string _spltnum_sthru = "", string _cpltnum_sthru = "", string _common_color = "DarkBlue", string _common_sthru = "Collapsed")
            {
                this.rsnum = _rsnum;
                this.unitcod = _unitcod;
                this.khtnum = _khtnum;
                this.slnum = _slnum;
                this.pltver = _pltver;
                this.pltnum = _pltnum;
                this.kriuse = _kriuse;
                this.nkriuse = _nkriuse;
                this.lutype = _lutype;
                this.lucode = _lucode;
                this.luname = _luname;
                this.tpltarea = _tpltarea;
                this.khtshare = _khtshare;
                this.kpltarea = _kpltarea;
                this.kpltrmrk = _kpltrmrk;
                this.skhtnum = _skhtnum;
                this.spltnum = _spltnum;
                this.cpltnum = _cpltnum;
                this.khtstatus = _khtstatus;

                this.pltnum_color = (_pltnum_color.Length == 0 ? _common_color : _pltnum_color);
                this.kriuse_color = (_kriuse_color.Length == 0 ? _common_color : _kriuse_color);
                this.nkriuse_color = (_nkriuse_color.Length == 0 ? _common_color : _nkriuse_color);
                this.lutype_color = (_lutype_color.Length == 0 ? _common_color : _lutype_color);
                this.luname_color = (_luname_color.Length == 0 ? _common_color : _luname_color);
                this.tpltarea_color = (_tpltarea_color.Length == 0 ? _common_color : _tpltarea_color);
                this.khtshare_color = (_khtshare_color.Length == 0 ? _common_color : _khtshare_color);
                this.kpltarea_color = (_kpltarea_color.Length == 0 ? _common_color : _kpltarea_color);
                this.kpltrmrk_color = (_kpltrmrk_color.Length == 0 ? _common_color : _kpltrmrk_color);
                this.skhtnum_color = (_skhtnum_color.Length == 0 ? _common_color : _skhtnum_color);
                this.spltnum_color = (_spltnum_color.Length == 0 ? _common_color : _spltnum_color);
                this.cpltnum_color = (_cpltnum_color.Length == 0 ? _common_color : _cpltnum_color);

                this.pltnum_sthru = (_pltnum_sthru.Length == 0 ? _common_sthru : _pltnum_sthru);
                this.kriuse_sthru = (_kriuse_sthru.Length == 0 ? _common_sthru : _kriuse_sthru);
                this.nkriuse_sthru = (_nkriuse_sthru.Length == 0 ? _common_sthru : _nkriuse_sthru);
                this.lutype_sthru = (_lutype_sthru.Length == 0 ? _common_sthru : _lutype_sthru);
                this.luname_sthru = (_luname_sthru.Length == 0 ? _common_sthru : _luname_sthru);
                this.tpltarea_sthru = (_tpltarea_sthru.Length == 0 ? _common_sthru : _tpltarea_sthru);
                this.khtshare_sthru = (_khtshare_sthru.Length == 0 ? _common_sthru : _khtshare_sthru);
                this.kpltarea_sthru = (_kpltarea_sthru.Length == 0 ? _common_sthru : _kpltarea_sthru);
                this.kpltrmrk_sthru = (_kpltrmrk_sthru.Length == 0 ? _common_sthru : _kpltrmrk_sthru);
                this.skhtnum_sthru = (_skhtnum_sthru.Length == 0 ? _common_sthru : _skhtnum_sthru);
                this.spltnum_sthru = (_spltnum_sthru.Length == 0 ? _common_sthru : _spltnum_sthru);
                this.cpltnum_sthru = (_cpltnum_sthru.Length == 0 ? _common_sthru : _cpltnum_sthru);
            }
        }



        [Serializable]
        public class BackupsOfKahtInfo
        {
            #region Properties Declaration         
            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string khtnum { get; set; }
            public string ekhtnum { get; set; }
            public string pkhtnum { get; set; }
            public string shetnum { get; set; }
            public string ltcode { get; set; }
            public string kremark { get; set; }
            public string khtstatus { get; set; }
            public string usrid { get; set; }
            public string usrses { get; set; }
            public string termid { get; set; }
            public Int64 rowid { get; set; }
            public DateTime rowtime { get; set; }
            public int curkhtver { get; set; }
            public List<KhatPrimaryInfo> BkpPrimayList { get; set; }
            public List<KhatPlotListViewItem> BkpPlotList { get; set; }
            public List<KhatOwnerListViewItem> BkpOwnerList { get; set; }
            #endregion
            public BackupsOfKahtInfo()
            {
                this.BkpPrimayList = new List<KhatPrimaryInfo>();
                this.BkpPlotList = new List<KhatPlotListViewItem>();
                this.BkpOwnerList = new List<KhatOwnerListViewItem>();
            }
            public BackupsOfKahtInfo(DataSet kds1)
            {
                #region Set Khatian Current Primary Info
                DataRow dr1 = kds1.Tables[0].Rows[0];
                this.comcod = dr1["comcod"].ToString();
                this.rsnum = dr1["rsnum"].ToString();
                this.unitcod = dr1["unitcod"].ToString();
                this.khtnum = dr1["khtnum"].ToString();
                this.ekhtnum = dr1["ekhtnum"].ToString();
                this.pkhtnum = dr1["pkhtnum"].ToString();
                this.shetnum = dr1["shetnum"].ToString();
                this.ltcode = dr1["comcod"].ToString();
                this.kremark = dr1["kremark"].ToString().Trim();
                this.khtstatus = dr1["khtstatus"].ToString();
                this.usrid = dr1["usrid"].ToString();
                this.usrses = dr1["usrses"].ToString();
                this.termid = dr1["termid"].ToString();
                this.rowid = Convert.ToInt64(dr1["rowid"]);
                this.rowtime = Convert.ToDateTime(dr1["rowtime"]);
                this.curkhtver = Convert.ToInt32(dr1["curkhtver"]);
                #endregion
                #region Set Backup Primary Information List
                this.BkpPrimayList = new List<KhatPrimaryInfo>();
                foreach (DataRow drk1 in kds1.Tables[1].Rows)
                {
                    this.BkpPrimayList.Add(new KhatPrimaryInfo()
                    {
                        comcod = drk1["comcod"].ToString(),
                        rsnum = drk1["rsnum"].ToString(),
                        unitcod = drk1["unitcod"].ToString(),
                        khtnum = drk1["khtnum"].ToString(),
                        khtver = Convert.ToInt32(drk1["khtver"]),
                        ltcode = drk1["ltcode"].ToString(),
                        ltname = drk1["ltname"].ToString(),
                        kremark = drk1["kremark"].ToString().Trim(),
                        khtstatus = drk1["khtstatus"].ToString(),
                        usrid = drk1["usrid"].ToString(),
                        usrses = drk1["usrses"].ToString(),
                        termid = drk1["termid"].ToString(),
                        rowid = Convert.ToInt64(drk1["rowid"]),
                        rowtime = Convert.ToDateTime(drk1["rowtime"])
                    });
                }

                #endregion
                string[] Color1 = { "DarkBlue", "Red", "Maroon", "DarkViolet", "Black", "Black", "Black" };
                #region Set Backup Plot List
                this.BkpPlotList = new List<KhatPlotListViewItem>();
                foreach (DataRow drp1 in kds1.Tables[2].Rows)
                {
                    string color2p = Color1[Convert.ToInt32(drp1["khtver"])];
                    this.BkpPlotList.Add(new KhatPlotListViewItem(
                        _rsnum: drp1["rsnum"].ToString(),
                        _unitcod: drp1["unitcod"].ToString(),
                        _khtnum: drp1["khtnum"].ToString(),
                        _slnum: CustomFunctions.UnicodeNumEng2Ban(drp1["slnum"].ToString()),
                        _pltnum: CustomFunctions.UnicodeNumEng2Ban(drp1["pltnum"].ToString().Trim()),
                        _pltver: Convert.ToInt32(drp1["khtver"]),
                        _kriuse: drp1["kriuse"].ToString(),
                        _nkriuse: drp1["nkriuse"].ToString(),
                        _lutype: drp1["lutype"].ToString(),
                        _lucode: drp1["lucode"].ToString(),
                        _luname: drp1["luname"].ToString(),
                        _tpltarea: CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.0000}", drp1["tpltarea"])),
                        _khtshare: CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.000}", drp1["khtshare"])),
                        _kpltarea: CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.0000}", drp1["kpltarea"])),
                        _kpltrmrk: drp1["kpltrmrk"].ToString(),
                        _skhtnum: drp1["skhtnum"].ToString(),
                        _spltnum: drp1["spltnum"].ToString(),
                        _cpltnum: drp1["cpltnum"].ToString(),
                        _khtstatus: drp1["khtstatus"].ToString(),
                        _common_color: color2p,
                        _common_sthru: "Collapsed"
                    ));
                }
                #endregion
                this.RefreshPlotStatus(1);
                this.RefreshPlotStatus(2);
                this.RefreshPlotStatus(3);
                this.RefreshPlotStatus(4);

                #region Set Backup Owner List
                this.BkpOwnerList = new List<KhatOwnerListViewItem>();
                foreach (DataRow dro1 in kds1.Tables[3].Rows)
                {
                    string color1o = Color1[Convert.ToInt32(dro1["khtver"])];
                    this.BkpOwnerList.Add(new KhatOwnerListViewItem(
                        _rsnum: dro1["rsnum"].ToString(),
                        _unitcod: dro1["unitcod"].ToString(),
                        _khtnum: dro1["khtnum"].ToString(),
                        _ownrgrp: CustomFunctions.UnicodeNumEng2Ban(dro1["ownrgrp"].ToString()),
                        _ownrnum: CustomFunctions.UnicodeNumEng2Ban(dro1["ownrnum"].ToString()),
                        _ownver: Convert.ToInt32(dro1["khtver"]),
                        _ownname: dro1["ownname"].ToString(),
                        _gender: dro1["gender"].ToString(),
                        _nidnum: dro1["nidnum"].ToString(),
                        _bregnum: dro1["bregnum"].ToString(),
                        _fathernam: dro1["fathernam"].ToString(),
                        _mothernam: dro1["mothernam"].ToString(),
                        _spousenam: dro1["spousenam"].ToString(),
                        _phone01: dro1["phone01"].ToString(),
                        _email01: dro1["email01"].ToString(),
                        _address01: dro1["address01"].ToString(),
                        _ownrarea: CustomFunctions.UnicodeNumEng2Ban(string.Format("{0:#,##0.000}", dro1["ownrarea"])),
                        _khtstatus: dro1["khtstatus"].ToString(),
                        _common_color: color1o,
                        _common_sthru: "Collapsed"
                    ));
                }
                #endregion
                this.RefreshOwnerStatus(1);
                this.RefreshOwnerStatus(2);
                this.RefreshOwnerStatus(3);
                this.RefreshOwnerStatus(4);
            }

            public void RefreshPlotStatus(int level1 = 1)
            {
                var listp1 = this.BkpPlotList.FindAll(x => x.pltver == level1).OrderBy(y => y.slnum).ToList();
                foreach (var itmp1 in listp1)
                {
                    var listp0 = this.BkpPlotList.FindAll(x => x.pltver == (level1 - 1) && x.slnum == itmp1.slnum).OrderBy(y => y.slnum).ToList();
                    if (listp0.Count > 0)
                    {
                        this.ExchangePlotColor(itmp1, listp0[0]);
                        this.SetPlotStricThtue(itmp1, listp0[0]);
                    }
                }
            }

            public void ExchangePlotColor(KhatPlotListViewItem itmp1, KhatPlotListViewItem itmp0)
            {
                itmp1.pltnum_color = (itmp1.pltnum.Trim() == itmp0.pltnum.Trim() ? itmp0.pltnum_color : itmp1.pltnum_color);
                itmp1.kriuse_color = (itmp1.kriuse.Trim() == itmp0.kriuse.Trim() ? itmp0.kriuse_color : itmp1.kriuse_color);
                itmp1.nkriuse_color = (itmp1.nkriuse.Trim() == itmp0.nkriuse.Trim() ? itmp0.nkriuse_color : itmp1.nkriuse_color);
                itmp1.lutype_color = (itmp1.lutype.Trim() == itmp0.lutype.Trim() ? itmp0.lutype_color : itmp1.lutype_color);
                itmp1.luname_color = (itmp1.luname.Trim() == itmp0.luname.Trim() ? itmp0.luname_color : itmp1.luname_color);
                itmp1.tpltarea_color = (itmp1.tpltarea.Trim() == itmp0.tpltarea.Trim() ? itmp0.tpltarea_color : itmp1.tpltarea_color);
                itmp1.khtshare_color = (itmp1.khtshare.Trim() == itmp0.khtshare.Trim() ? itmp0.khtshare_color : itmp1.khtshare_color);
                itmp1.kpltarea_color = (itmp1.kpltarea.Trim() == itmp0.kpltarea.Trim() ? itmp0.kpltarea_color : itmp1.kpltarea_color);
                itmp1.kpltrmrk_color = (itmp1.kpltrmrk.Trim() == itmp0.kpltrmrk.Trim() ? itmp0.kpltrmrk_color : itmp1.kpltrmrk_color);
                itmp1.skhtnum_color = (itmp1.skhtnum.Trim() == itmp0.skhtnum.Trim() ? itmp0.skhtnum_color : itmp1.skhtnum_color);
                itmp1.spltnum_color = (itmp1.spltnum.Trim() == itmp0.spltnum.Trim() ? itmp0.spltnum_color : itmp1.spltnum_color);
                itmp1.cpltnum_color = (itmp1.cpltnum.Trim() == itmp0.cpltnum.Trim() ? itmp0.cpltnum_color : itmp1.cpltnum_color);
            }

            public void SetPlotStricThtue(KhatPlotListViewItem itmp1, KhatPlotListViewItem itmp0)
            {
                itmp0.pltnum = (itmp1.pltnum.Trim() == itmp0.pltnum.Trim() ? "" : itmp0.pltnum);
                itmp0.kriuse = (itmp1.kriuse.Trim() == itmp0.kriuse.Trim() ? "" : itmp0.kriuse);
                itmp0.nkriuse = (itmp1.nkriuse.Trim() == itmp0.nkriuse.Trim() ? "" : itmp0.nkriuse);
                itmp0.lutype = (itmp1.lutype.Trim() == itmp0.lutype.Trim() ? "" : itmp0.lutype);
                itmp0.lucode = (itmp1.lucode.Trim() == itmp0.lucode.Trim() ? "" : itmp0.lucode);
                itmp0.luname = (itmp1.luname.Trim() == itmp0.luname.Trim() ? "" : itmp0.luname);
                itmp0.tpltarea = (itmp1.tpltarea.Trim() == itmp0.tpltarea.Trim() ? "" : itmp0.tpltarea);
                itmp0.khtshare = (itmp1.khtshare.Trim() == itmp0.khtshare.Trim() ? "" : itmp0.khtshare);
                itmp0.kpltarea = (itmp1.kpltarea.Trim() == itmp0.kpltarea.Trim() ? "" : itmp0.kpltarea);
                itmp0.kpltrmrk = (itmp1.kpltrmrk.Trim() == itmp0.kpltrmrk.Trim() ? "" : itmp0.kpltrmrk);
                itmp0.skhtnum = (itmp1.skhtnum.Trim() == itmp0.skhtnum.Trim() ? "" : itmp0.skhtnum);
                itmp0.spltnum = (itmp1.spltnum.Trim() == itmp0.spltnum.Trim() ? "" : itmp0.spltnum);
                itmp0.cpltnum = (itmp1.cpltnum.Trim() == itmp0.cpltnum.Trim() ? "" : itmp0.cpltnum);

                itmp0.pltnum_sthru = (itmp0.pltnum.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmp0.kriuse_sthru = (itmp0.kriuse.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmp0.nkriuse_sthru = (itmp0.nkriuse.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmp0.lutype_sthru = (itmp0.lutype.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmp0.luname_sthru = (itmp0.luname.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmp0.tpltarea_sthru = (itmp0.tpltarea.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmp0.khtshare_sthru = (itmp0.khtshare.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmp0.kpltarea_sthru = (itmp0.kpltarea.Trim().Trim().Length > 0 ? "Visible" : "Collapsed");
                itmp0.kpltrmrk_sthru = (itmp0.kpltrmrk.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmp0.skhtnum_sthru = (itmp0.skhtnum.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmp0.spltnum_sthru = (itmp0.spltnum.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmp0.cpltnum_sthru = (itmp0.cpltnum.Trim().Length > 0 ? "Visible" : "Collapsed");
            }

            public void RefreshOwnerStatus(int level1 = 1)
            {
                var listo1 = this.BkpOwnerList.FindAll(x => x.ownver == level1).OrderBy(y => y.ownrgrp).ThenBy(z => z.ownrnum).ToList();
                foreach (var itmo1 in listo1)
                {
                    var listo0 = this.BkpOwnerList.FindAll(x => x.ownver == (level1 - 1) && x.ownrgrp == itmo1.ownrgrp && x.ownrnum == itmo1.ownrnum).OrderBy(y => y.ownrgrp).ThenBy(z => z.ownrnum).ToList();
                    if (listo0.Count > 0)
                    {
                        this.ExchangeOwnerColor(itmo1, listo0[0]);
                        this.SetOwnerStricThtue(itmo1, listo0[0]);
                    }
                }
            }
            public void ExchangeOwnerColor(KhatOwnerListViewItem itmo1, KhatOwnerListViewItem itmo0)
            {
                itmo1.ownname_color = (itmo1.ownname.Trim() == itmo0.ownname.Trim() ? itmo0.ownname_color : itmo1.ownname_color);
                itmo1.gender_color = (itmo1.gender.Trim() == itmo0.gender.Trim() ? itmo0.gender_color : itmo1.gender_color);
                itmo1.nidnum_color = (itmo1.nidnum.Trim() == itmo0.nidnum.Trim() ? itmo0.nidnum_color : itmo1.nidnum_color);
                itmo1.bregnum_color = (itmo1.bregnum.Trim() == itmo0.bregnum.Trim() ? itmo0.bregnum_color : itmo1.bregnum_color);
                itmo1.fathernam_color = (itmo1.fathernam.Trim() == itmo0.fathernam.Trim() ? itmo0.fathernam_color : itmo1.fathernam_color);
                itmo1.mothernam_color = (itmo1.mothernam.Trim() == itmo0.mothernam.Trim() ? itmo0.mothernam_color : itmo1.mothernam_color);
                itmo1.spousenam_color = (itmo1.spousenam.Trim() == itmo0.spousenam.Trim() ? itmo0.spousenam_color : itmo1.spousenam_color);
                itmo1.phone01_color = (itmo1.phone01.Trim() == itmo0.phone01.Trim() ? itmo0.phone01_color : itmo1.phone01_color);
                itmo1.email01_color = (itmo1.email01.Trim() == itmo0.email01.Trim() ? itmo0.email01_color : itmo1.email01_color);
                itmo1.address01_color = (itmo1.address01.Trim() == itmo0.address01.Trim() ? itmo0.address01_color : itmo1.address01_color);
                itmo1.ownrarea_color = (itmo1.ownrarea.Trim() == itmo0.ownrarea.Trim() ? itmo0.ownrarea_color : itmo1.ownrarea_color);
            }
            public void SetOwnerStricThtue(KhatOwnerListViewItem itmo1, KhatOwnerListViewItem itmo0)
            {
                itmo0.ownname = (itmo1.ownname.Trim() == itmo0.ownname.Trim() ? "" : itmo0.ownname);
                itmo0.gender = (itmo1.gender.Trim() == itmo0.gender.Trim() ? "" : itmo0.gender);
                itmo0.nidnum = (itmo1.nidnum.Trim() == itmo0.nidnum.Trim() ? "" : itmo0.nidnum);
                itmo0.bregnum = (itmo1.bregnum.Trim() == itmo0.bregnum.Trim() ? "" : itmo0.bregnum);
                itmo0.fathernam = (itmo1.fathernam.Trim() == itmo0.fathernam.Trim() ? "" : itmo0.fathernam);
                itmo0.mothernam = (itmo1.mothernam.Trim() == itmo0.mothernam.Trim() ? "" : itmo0.mothernam);
                itmo0.spousenam = (itmo1.spousenam.Trim() == itmo0.spousenam.Trim() ? "" : itmo0.spousenam);
                itmo0.phone01 = (itmo1.phone01.Trim() == itmo0.phone01.Trim() ? "" : itmo0.phone01);
                itmo0.email01 = (itmo1.email01.Trim() == itmo0.email01.Trim() ? "" : itmo0.email01);
                itmo0.address01 = (itmo1.address01.Trim() == itmo0.address01.Trim() ? "" : itmo0.address01);
                itmo0.ownrarea = (itmo1.ownrarea.Trim() == itmo0.ownrarea.Trim() ? "" : itmo0.ownrarea);

                itmo0.ownname_sthru = (itmo0.ownname.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmo0.gender_sthru = (itmo0.gender.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmo0.nidnum_sthru = (itmo0.nidnum.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmo0.bregnum_sthru = (itmo0.bregnum.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmo0.fathernam_sthru = (itmo0.fathernam.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmo0.mothernam_sthru = (itmo0.mothernam.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmo0.spousenam_sthru = (itmo0.spousenam.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmo0.phone01_sthru = (itmo0.phone01.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmo0.email01_sthru = (itmo0.email01.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmo0.address01_sthru = (itmo0.address01.Trim().Length > 0 ? "Visible" : "Collapsed");
                itmo0.ownrarea_sthru = (itmo0.ownrarea.Trim().Length > 0 ? "Visible" : "Collapsed");
            }
        }
        #endregion Khatian Related Information 

        #region Mouza Map Related Information


        [Serializable]
        public class MapjsonListViewItem
        {
            public string slnum { get; set; }
            public string Ccod { get; set; }
            public string Ucod { get; set; }
            public string RsNum { get; set; }
            public string ShtNum { get; set; }
            public string fds { get; set; }
        }

        public class MapSheetInfoList
        {
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string shetnum { get; set; }
            public string mapref { get; set; }
            public string mapurl { get; set; }
            public string rsnumb { get; set; }
            public string shetnumb { get; set; }
            public string shetdesc { get; set; }
        }

        [Serializable]
        public class PlotDataListViewItem
        {
            public string slnum { get; set; }
            public string pltnum { get; set; }
            public string pltnum2 { get; set; }
            public string pltarea { get; set; }
            public string lutype { get; set; }
            public string lucode { get; set; }
            public string luname { get; set; }
        }

        [Serializable]
        public class MapFileListViewItem
        {
            public string slnum { get; set; }
            public string mapfilenum { get; set; }
            public string mapfilename { get; set; }
            public string mapfiletype { get; set; }
            public string maptypecode { get; set; }
            public string maptypedesc { get; set; }
            public string mapfiledesc { get; set; }
            public string mapfiletime { get; set; }
        }

        [Serializable]
        public class MapDataListViewItem
        {
            public string slnum { get; set; }
            public string idnum { get; set; }
            public string xindex { get; set; }
            public string yindex { get; set; }
            public string zindex { get; set; }
            public string ecode { get; set; }
        }


        [Serializable]
        public class TPlotAreaListViewItem
        {
            // slnum, unitcod, pltnum, tpltarea
            public string slnum { get; set; }
            public string unitcod { get; set; }
            public string pltnum { get; set; }
            public decimal tpltarea { get; set; }
        }

        #endregion Mouza Map Related Information
        [Serializable]
        public class UserKhatListViewItem
        {
            // 	select rsnum, unitcod, khtstatus, slnum, khtnume, khtnumes, khtnumb, useride, useridb, usernam, khtrmrks, signinnam
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string khtstatus { get; set; }
            public string slnum { get; set; }
            public string khtnume { get; set; }
            public decimal khtnumes { get; set; }
            public string khtnumb { get; set; }
            public string useride { get; set; }
            public string useridb { get; set; }
            public string usernam { get; set; }
            public string khtrmrks { get; set; }
            public string signinnam { get; set; }
        }

        [Serializable]
        public class UserCaseListViewItem
        {
            // 	select rsnum, unitcod,  slnum,  useride, useridb, usernam, signinnam
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string slnum { get; set; }
            public string useride { get; set; }
            public string aid { get; set; }
            public string bid { get; set; }
            public string useridb { get; set; }
            public string usernam { get; set; }
            public string signinnam { get; set; }
            public string bidAidConcat { get; set; }
        }

        [Serializable]
        public class MouzaCaseListViewItem
        {
            public int slnum { get; set; }
            public string COMCOD { get; set; }
            public string RSNUM { get; set; }
            public string UNITCOD { get; set; }
            public string A2USRID { get; set; }
            public string USERAPPID { get; set; }
            public string PlotRange { get; set; }
            public string activestatus { get; set; }
            public bool IsEntryLocked { get; set; }
            public string ApplicationIDs { get; set; }
            public string ApplicationIDssubstr { get; set; }
            public string BaseID { get; set; }
            public string USRID { get; set; }
            public string USRSES { get; set; }
            public string RESDESC { get; set; }
            public string TERMID { get; set; }
            public string ROWID { get; set; }
            public DateTime ROWTIME { get; set; }
            public void ParseUserAppId()
            {
                try
                {
                    if (!string.IsNullOrEmpty(USERAPPID) && USERAPPID.Contains("<"))
                    {
                        var xmlDoc = XDocument.Parse(USERAPPID);
                        var aidElement = xmlDoc.Root.Element("t")?.Element("aid");
                        var bidElement = xmlDoc.Root.Element("t")?.Element("bid");
                        ApplicationIDs = aidElement?.Value;
                        BaseID = bidElement?.Value;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error parsing USERAPPID: {ex.Message}");
                }
            }
        }

        [Serializable]
        public class UserKhatListViewSum
        {
            public string slnum { get; set; }
            public string useride { get; set; }
            public string useridb { get; set; }
            public string usernam { get; set; }
            public string khtrang { get; set; }
            public string totkhtb { get; set; }
            public string entrykhtb { get; set; }
            public string dueskhtb { get; set; }
            public string shetnums { get; set; }
            public int entrylock { get; set; }
        }
        public class MyallDataTogether
        {
            public List<CustomReportClasses.RptKhatDraftOwner1> dlist1 { get; set; }
            public List<CustomReportClasses.RptKhatDraftPlot1> dlist2 { get; set; }
            public List<CustomReportClasses.RptKhatDraftMain1b> dlist3 { get; set; }


            public MyallDataTogether() { }
            public MyallDataTogether(List<CustomReportClasses.RptKhatDraftOwner1> dlist1, List<CustomReportClasses.RptKhatDraftPlot1> dlist2, List<CustomReportClasses.RptKhatDraftMain1b> dlist3)
            {
                this.dlist1 = dlist1;
                this.dlist2 = dlist2;
                this.dlist3 = dlist3;

            }
        }

    }
}
