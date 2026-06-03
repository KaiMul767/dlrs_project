using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Dlrs00EntityLib
{
    [Serializable]
    public class CustomReportClasses
    {
        #region General Reports Classes
        [Serializable]
        public class ReportGeneralInfo
        {
            public string RptCompName { get; set; } = "";
            public string RptCompAdd1 { get; set; } = "";
            public string RptCompAdd2 { get; set; } = "";
            public string RptCompAdd3 { get; set; } = "";
            public string RptCompAdd4 { get; set; } = "";
            public string RptHeader1 { get; set; } = "";
            public string RptHeader2 { get; set; } = "";
            public string RptFooter1 { get; set; } = "";
            public string RptFooter2 { get; set; } = "";
            public string RptParVal1 { get; set; } = "";
            public string RptParVal2 { get; set; } = "";
            public string RptParVal3 { get; set; } = "";
            public string RptParVal4 { get; set; } = "";
            public string RptParVal5 { get; set; } = "";
            public string RptParVal6 { get; set; } = "";
            public string RptParVal7 { get; set; } = "";
            public string RptParVal8 { get; set; } = "";
            public string RptParVal9 { get; set; } = "";
            public string RptParVal10 { get; set; } = "";
            public string RptParVal11 { get; set; } = "";
            public string RptParVal12 { get; set; } = "";
            public string RptParVal13 { get; set; } = "";
            public string RptParVal14 { get; set; } = "";
        }

        [Serializable]
        public class RptAreaCodeBook1
        {
            // slnum, comcod, unitcod, unitnam, unitrefs, unittype, rsnum, geocode, areatype, areatypedes, unitcod1, unitdesc1
            public string slnum { get; set; }
            public string comcod { get; set; }
            public string unitcod { get; set; }
            public string unitnam { get; set; }
            public string unitrefs { get; set; }
            public string unittype { get; set; }
            public string resanum { get; set; }
            public string geocode { get; set; }
            public string areatype { get; set; }
            public string areatypedes { get; set; }
            public string unitcod1 { get; set; }
            public string unitdesc1 { get; set; }
        }

        [Serializable]
        public class RptLandUseList1
        {
            // select mlucode, mluname, lucode, luname, lutype, ludesc
            public string slnum { get; set; }
            public string mlucode { get; set; }
            public string mluname { get; set; }
            public string lucode { get; set; }
            public string lucodeb { get; set; }
            public string luname { get; set; }
            public string lutype { get; set; }
            public string ludesc { get; set; }
        }


        [Serializable]
        public class RptLandUseMainGroupList1
        {
            // select mlucode, mluname
            public string mlucode { get; set; }
            public string mluname { get; set; }
        }


        [Serializable]
        public class RptSectCodeBook1
        {
            public string slnum { get; set; }
            public string comcod { get; set; }
            public string brncod { get; set; }
            public string brnsnam { get; set; }
            public string sectcod { get; set; }
            public string sectcod1 { get; set; }
            public string sectname { get; set; }
            public string sectdesc { get; set; }
        }

        #endregion

        #region Khatian Reports Classes

        [Serializable]
        public class SurveySumm01
        {
            // slnum, comcod, zilacod, upzilacod, unitcod, zilanam, upzilanam, mouzanam, nokht, status01, status02, status03, status04, status05, status06,
            // status07, status08, status09, moucnt, upzcnt, zilacnt
            public int slnum { get; set; }
            public string comcod { get; set; }
            public string zilacod { get; set; }
            public string upzilacod { get; set; }
            public string unitcod { get; set; }
            public string zilanam { get; set; }
            public string upzilanam { get; set; }
            public string mouzanam { get; set; }
            public int nokht { get; set; }
            public int status01 { get; set; }
            public int status02 { get; set; }
            public int status03 { get; set; }
            public int status04 { get; set; }
            public int status05 { get; set; }
            public int status06 { get; set; }
            public int status07 { get; set; }
            public int status08 { get; set; }
            public int status09 { get; set; }
            public int moucnt { get; set; }
            public int upzcnt { get; set; }
            public int zilacnt { get; set; }
            public int rdhorcnt { get; set; }
            public int hordcnt { get; set; }
        }

        [Serializable]
        public class SurveyUserSumm01
        {
            // 	select slnum, comcod, usrid, usrnam, zilacod, upzilacod, unitcod, zilanam, upzilanam, mouzanam, mouzakht, upzilakht, zilakht, zonekht, moucnt, upzcnt, zilacnt 
            public int slnum { get; set; }
            public string comcod { get; set; }
            public string usrid { get; set; }
            public string usrnam { get; set; }
            public string zilacod { get; set; }
            public string upzilacod { get; set; }
            public string unitcod { get; set; }
            public string zilanam { get; set; }
            public string upzilanam { get; set; }
            public string mouzanam { get; set; }
            public int mouzakht { get; set; }
            public int upzilakht { get; set; }
            public int zilakht { get; set; }
            public int zonekht { get; set; }
            public int moucnt { get; set; }
            public int upzcnt { get; set; }
            public int zilacnt { get; set; }
        }

        [Serializable]
        public class RptSurveyInfo01
        {
            // select slnum, rsnum, rsnumb, rsname, rsdesc, rsstatus from dbo_lis.lrsinf01;
            public string slnum { get; set; }
            public string rsnum { get; set; }
            public string rsnumb { get; set; }
            public string rsname { get; set; }
            public string rsdesc { get; set; }
            public string rsstatus { get; set; }
        }

        [Serializable]
        public class RptSurveyAreaList01
        {
            // slnum, comcod, unitcod, unitnam, unitrefs, resanum, unitcod1, unitdesc1
            public string slnum { get; set; }
            public string comcod { get; set; }
            public string unitcod { get; set; }
            public string unitnam { get; set; }
            public string unitrefs { get; set; }
            public string resanum { get; set; }
            public string unitcod1 { get; set; }
            public string unitdesc1 { get; set; }
        }

        [Serializable]
        public class UserKhatListViewSum01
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

        [Serializable]
        public class RptPlotInf01  // comcod, unitcod, versnum, pltnum, shetnum, tpltarea, usrid, usrses, termid, rowid, rowtime
        {
            //select comcod, unitcod, versnum, pltnum, shetnum, tpltarea, usrid, usrses, termid, rowid, rowtime from dbo_lis.plotinf01
            public string comcod { get; set; }
            public string unitcod { get; set; }
            public string versnum { get; set; }
            public string pltnum { get; set; }
            public string shetnum { get; set; }
            public decimal tpltarea { get; set; }
            public string usrid { get; set; }
            public string usrses { get; set; }
            public string termid { get; set; }
            public long rowid { get; set; }
            public DateTime rowtime { get; set; }
        }

        [Serializable]
        public class RptKhatian1b
        {
            // select comcod, rsnum, unitcod, divides, distdes, thanades, mouzades, jlnum, resanum, khtnum, ekhtnum, pkhtnum, rsname, shetnum, khtstatus, townrarea, 
            // tkpltarea, tkpltarea1, tkpltarea2, townrarea_color, tkpltarea_color
            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string divides { get; set; }
            public string distdes { get; set; }
            public string thanades { get; set; }
            public string mouzades { get; set; }
            public string jlnum { get; set; }
            public string resanum { get; set; }
            public string khtnum { get; set; }
            public string ekhtnum { get; set; }
            public string pkhtnum { get; set; }
            public string rsname { get; set; }
            public string shetnum { get; set; }
            public string khtstatus { get; set; }
            public string townrarea { get; set; }
            public string tkpltarea { get; set; }
            public string tkpltarea1 { get; set; }
            public string tkpltarea2 { get; set; }
            public string tkpltarea_color { get; set; }
            public string townrarea_color { get; set; }
        }

        [Serializable]
        public class LinkRptkhatian1b
        {
            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string divides { get; set; }
            public string distdes { get; set; }
            public string thanades { get; set; }
            public string mouzades { get; set; }
            public string jlnum { get; set; }
            public string resanum { get; set; }
            public string khtnum { get; set; }
            public string ekhtnum { get; set; }
            public string pkhtnum { get; set; }
            public string rsname { get; set; }
            public string shetnum { get; set; }
            public string khtstatus { get; set; }
            public string townrarea { get; set; }
            public string tkpltarea { get; set; }
            public string tkpltarea1 { get; set; }
            public string tkpltarea2 { get; set; }
        }

        [Serializable]
        public class RptKhatian1a
        {
            // select comcod, unitcod, khtnum, slnum, ownrgrp, ownrnum, ownname, gender, nidnum, bregnum, fathernam, mothernam, spousenam, phone01, email01, address01, ownrarea, 
            // pltnum, kriuse, nkriuse, luname, tpltarea, tpltarea1, tpltarea2, khtshare, kpltarea, kpltarea1, kpltarea2, kremark, khtnote, skhtnum, spltnum, cpltnum,
            // ownname_color, gender_color, nidnum_color, bregnum_color, fathernam_color, mothernam_color, spousenam_color, phone01_color, email01_color, address01_color, ownrarea_color, 
            // luname_color, pltnum_color, tpltarea_color, khtshare_color, kpltarea_color, kremark_color, ownname_sthru, gender_sthru, nidnum_sthru, 
            // bregnum_sthru, fathernam_sthru, mothernam_sthru, spousenam_sthru, phone01_sthru, email01_sthru, address01_sthru, ownrarea_sthru, 
            // luname_sthru, pltnum_sthru, tpltarea_sthru,	khtshare_sthru, kpltarea_sthru, kremark_sthru from @tblkhat1;	

            /*

                    comcod, unitcod, khtnum, slnum,  ownrgrp, ownrnum, ownname, gender, nidnum, bregnum, fathernam, mothernam, spousenam, phone01, email01, address01, ownrarea,
               pltnum, kriuse, nkriuse, luname, tpltarea, tpltarea1, tpltarea2, khtshare, kpltarea, kpltarea1, kpltarea2, kremark, khtnote, skhtnum, spltnum, cpltnum,
            ownname_color, gender_color, nidnum_color, bregnum_color, fathernam_color, mothernam_color, spousenam_color, phone01_color, email01_color, address01_color, ownrarea_color,
            luname_color, pltnum_color, tpltarea_color, khtshare_color, kpltarea_color, kremark_color, ownname_sthru, gender_sthru, nidnum_sthru, 
            bregnum_sthru, fathernam_sthru, mothernam_sthru, spousenam_sthru, phone01_sthru, email01_sthru, address01_sthru, ownrarea_sthru,
            luname_sthru, pltnum_sthru, tpltarea_sthru, khtshare_sthru, kpltarea_sthru, kremark_sthru

               select comcod, unitcod, khtnum, slnum, ownrgrp, ownrnum, ownname, gender, nidnum, bregnum, fathernam, mothernam, spousenam, phone01, email01, address01, ownrarea, 
			   pltnum, kriuse, nkriuse, luname, tpltarea, tpltarea1, tpltarea2, khtshare, kpltarea, kpltarea1, kpltarea2, kremark, skhtnum, spltnum, cpltnum,
			ownname_color, gender_color, nidnum_color, bregnum_color, fathernam_color, mothernam_color, spousenam_color,  phone01_color, email01_color, address01_color, ownrarea_color, 
			luname_color, pltnum_color, tpltarea_color, khtshare_color, kpltarea_color, kremark_color, ownname_sthru, gender_sthru, nidnum_sthru, 
			bregnum_sthru, fathernam_sthru, mothernam_sthru, spousenam_sthru, phone01_sthru, email01_sthru, address01_sthru, ownrarea_sthru, 
			luname_sthru, pltnum_sthru, tpltarea_sthru,	khtshare_sthru, kpltarea_sthru, kremark_sthru	
			from @tblkhat1 order by slnum;	
             */

            public string comcod { get; set; }
            public string unitcod { get; set; }
            public string khtnum { get; set; }
            public string slnum { get; set; }
            public string ownrgrp { get; set; }
            public string ownrnum { get; set; }
            public string ownname { get; set; } //  1
            public string gender { get; set; } //  1
            public string nidnum { get; set; } //  1
            public string bregnum { get; set; } //  1
            public string fathernam { get; set; } //  1
            public string mothernam { get; set; } //  1
            public string spousenam { get; set; } //  1
            public string phone01 { get; set; }
            public string email01 { get; set; }
            public string address01 { get; set; } //  1
            public string ownrarea { get; set; }    // 2
            public string luname { get; set; }    // 3            
            public string pltnum { get; set; }  //  4
            public string kriuse { get; set; }  //  5a
            public string nkriuse { get; set; } //  5b
            public decimal tpltarea { get; set; }
            public string tpltarea1 { get; set; } // 6a
            public string tpltarea2 { get; set; } // 6b
            public string khtshare { get; set; } // 7
            public decimal kpltarea { get; set; }
            public string kpltarea1 { get; set; }    // 8a
            public string kpltarea2 { get; set; }    // 8b
            public string kremark { get; set; }     // 9
            public string khtnote { get; set; }     //  
            public string skhtnum { get; set; }
            public string spltnum { get; set; }
            public string cpltnum { get; set; }
            public string ownname_color { get; set; } //  1
            public string gender_color { get; set; } //  1
            public string nidnum_color { get; set; } //  1
            public string bregnum_color { get; set; } //  1
            public string fathernam_color { get; set; } //  1
            public string mothernam_color { get; set; } //  1
            public string spousenam_color { get; set; } //  1
            public string phone01_color { get; set; }
            public string email01_color { get; set; }
            public string address01_color { get; set; } //  1C 
            public string ownrarea_color { get; set; } //  1
            public string luname_color { get; set; }    // 3            
            public string pltnum_color { get; set; }  //  4
            public string tpltarea_color { get; set; }
            public string khtshare_color { get; set; } // 7
            public string kpltarea_color { get; set; }
            public string kremark_color { get; set; }     // 9
            public string ownname_sthru { get; set; } //  1
            public string gender_sthru { get; set; } //  1
            public string nidnum_sthru { get; set; } //  1
            public string bregnum_sthru { get; set; } //  1
            public string fathernam_sthru { get; set; } //  1
            public string mothernam_sthru { get; set; } //  1
            public string spousenam_sthru { get; set; } //  1
            public string phone01_sthru { get; set; }
            public string email01_sthru { get; set; }
            public string address01_sthru { get; set; } //  1
            public string ownrarea_sthru { get; set; } //  1
            public string luname_sthru { get; set; }    // 3            
            public string pltnum_sthru { get; set; }  //  4
            public string tpltarea_sthru { get; set; }
            public string khtshare_sthru { get; set; } // 7
            public string kpltarea_sthru { get; set; }
            public string kremark_sthru { get; set; }     // 9
        }

        [Serializable]
        public class LinkRptkhatian1a
        {
            public string comcod { get; set; }
            public string unitcod { get; set; }
            public string pkhtnum { get; set; }
            public string shetnum { get; set; }
            public string khtnum { get; set; }
            public string slnum { get; set; }
            public string ownrgrp { get; set; }
            public string ownrnum { get; set; }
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
            public string pltnum { get; set; }
            public string kriuse { get; set; }
            public string nkriuse { get; set; }
            public string luname { get; set; }
            public decimal tpltarea { get; set; }
            public string tpltarea1 { get; set; }
            public string tpltarea2 { get; set; }
            public string khtshare { get; set; }
            public decimal kpltarea { get; set; }
            public string kpltarea1 { get; set; }
            public string kpltarea2 { get; set; }
            public string kremark { get; set; }
            public string khtnote { get; set; }
            public string skhtnum { get; set; }
            public string spltnum { get; set; }
            public string cpltnum { get; set; }
        }

        [Serializable]
        public class UserSealInfo
        {
            //comcod, usrid, sealid, sealdesc, usrname, usrses, termid, rowtime
            public string comcod { get; set; }
            public string usrid { get; set; }
            public string sealid { get; set; }
            public string sealdesc { get; set; }
            public string usrname { get; set; }
            public string usrses { get; set; }
            public string termid { get; set; }
            public DateTime rowtime { get; set; }
        }

        [Serializable]
        public class RptKhatianList1
        {
            // select mark1, slnum, comcod, rsnum, unitcod, shetnum, shetnumb, khtnum, khtnumb, ekhtnum, ekhtnumb, pkhtnum, ltcode, ltname, ownname, address01, 
            // tkpltarea, tkpltareab, tkpltareab1, tkpltareab2, khtstatus, khtstatusp, usrid, signinnam, usrses, termid, rowtime, khtstatus_color, khtstatusp_color  from #tblk1            

            /*
                     mark1, slnum, comcod, rsnum, unitcod, shetnum, shetnumb, khtnum, khtnumb, ekhtnum, ekhtnumb, pkhtnum, ltcode, ltname, ownname, address01,
               tkpltarea, tkpltareab, tkpltareab1, tkpltareab2, khtstatus, khtstatusp, usrid, signinnam, usrses, termid, rowtime, khtstatus_color, khtstatusp_color
             */
            public int mark1 { get; set; }
            public string slnum { get; set; }
            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string shetnum { get; set; }
            public string shetnumb { get; set; }
            public string khtnum { get; set; }
            public string khtnumb { get; set; }
            public string ekhtnum { get; set; }
            public string ekhtnumb { get; set; }
            public string pkhtnum { get; set; }
            public string khtstatus { get; set; }
            public string khtstatusp { get; set; }
            public string ltcode { get; set; }
            public string ltname { get; set; }
            public string ownname { get; set; }
            public string address01 { get; set; }
            public decimal tkpltarea { get; set; }
            public string tkpltareab { get; set; }
            public string tkpltareab1 { get; set; }
            public string tkpltareab2 { get; set; }
            public string usrid { get; set; }
            public string signinnam { get; set; }
            public string usrses { get; set; }
            public string termid { get; set; }
            public string rowtime { get; set; }
            public string khtstatus_color { get; set; }
            public string khtstatusp_color { get; set; }
        }

        [Serializable]
        public class RptKhatianNIDPhoneList
        {
            // select comcod, rsnum, unitcod, khtnum, phone01, email01, nidnum, bregnum

            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string khtnum { get; set; }
            public string phone01 { get; set; }
            public string email01 { get; set; }
            public string nidnum { get; set; }
            public string bregnum { get; set; }
        }

        [Serializable]
        public class RptKhatianSMSList
        {

            //select mark1 = 0, slnum = row_number() over (order by unitcod, khtnum1, slnum, pltnum1), comcod, rsnum, unitcod, unitnam, khtnum, ekhtnum, shetnumb, khtnumb,
            //ekhtnumb, ownname, phone01, email01, pltnum, pltnumb, tpltarea, khtshare, kpltarea, kpltareab, spltnum, khtstatus, smstxt = ' ', smsstatus = ' ' from #tblsms3;

            public int mark1 { get; set; }
            public string slnum { get; set; }
            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string unitnam { get; set; }
            public string khtnum { get; set; }
            public string ekhtnum { get; set; }
            public string khtnumb { get; set; }
            public string shetnumb { get; set; }
            public string ekhtnumb { get; set; }
            public string ownname { get; set; }
            public string phone01 { get; set; }
            public string email01 { get; set; }
            public string pltnum { get; set; }
            public string pltnumb { get; set; }
            public decimal tpltarea { get; set; }
            public decimal khtshare { get; set; }
            public decimal kpltarea { get; set; }
            public string kpltareab { get; set; }
            public string spltnum { get; set; }
            public string khtstatus { get; set; }
            public string smstxt { get; set; }
            public string smsstatus { get; set; }
        }

        [Serializable]
        public class RptEntPlotList1
        {
            // comcod, unitcod, slnum, pltnum, lucode, luname, khtnum, pkhtnum, tpltarea, khtshare, kpltarea, ownname, address01, kpltrmrk, skhtnum, spltnum, cpltnum
            public string comcod { get; set; }
            public string unitcod { get; set; }
            public string slnum { get; set; }
            public string pltnum { get; set; }
            public string lucode { get; set; }
            public string luname { get; set; }
            public string khtnum { get; set; }
            public string pkhtnum { get; set; }
            public decimal tpltarea { get; set; }
            public decimal khtshare { get; set; }
            public decimal kpltarea { get; set; }
            public string ownname { get; set; }
            public string address01 { get; set; }
            public string kpltrmrk { get; set; }
            public string skhtnum { get; set; }
            public string spltnum { get; set; }
            public string cpltnum { get; set; }
        }

        [Serializable]
        public class RptKhatDraftMain1b
        {
            // comcod, rsnum, unitcod, divides, distdes, thanades, mouzades, jlnum, resanum, khtnum, rsname, shetnum, ekhtnum, pkhtnum, townrarea, tkpltarea, tkpltarea1, tkpltarea2, ltcode, ltdesc, kremark, khtnote, khtstatus
            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string divides { get; set; }
            public string distdes { get; set; }
            public string thanades { get; set; }
            public string mouzades { get; set; }
            public string jlnum { get; set; }
            public string resanum { get; set; }
            public string khtnum { get; set; }
            public string rsname { get; set; }
            public string shetnum { get; set; }
            public string ekhtnum { get; set; }
            public string pkhtnum { get; set; }
            public string townrarea { get; set; }
            public string tkpltarea { get; set; }
            public string tkpltarea1 { get; set; }
            public string tkpltarea2 { get; set; }
            public string ltcode { get; set; }
            public string ltdesc { get; set; }
            public string kremark { get; set; }
            public string khtnote { get; set; }
            public string khtstatus { get; set; }
        }

        [Serializable]
        public class RptKhatDraftPlot1
        {
            // rsnum, unitcod, khtnum, slnum, pltnum, lutype, lucode, kriuse, nkriuse, luname, khtshare, khtshare1, tpltarea, tpltarea1, tpltarea2, kpltarea, kpltarea1, kpltarea2, 
            //  skhtnum, spltnum, cpltnum, kpltrmrk

            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string khtnum { get; set; }
            public string slnum { get; set; }
            public string pltnum { get; set; }
            public string lutype { get; set; }
            public string lucode { get; set; }
            public string kriuse { get; set; }
            public string nkriuse { get; set; }
            public string luname { get; set; }
            public decimal khtshare { get; set; }
            public string khtshare1 { get; set; }
            public decimal tpltarea { get; set; }
            public string tpltarea1 { get; set; }
            public string tpltarea2 { get; set; }
            public decimal kpltarea { get; set; }
            public string kpltarea1 { get; set; }
            public string kpltarea2 { get; set; }
            public string skhtnum { get; set; }
            public string spltnum { get; set; }
            public string cpltnum { get; set; }
            public string kpltrmrk { get; set; }
        }

        [Serializable]
        public class RptKhatDraftOwner1
        {
            // rsnum, unitcod, khtnum, ownrgrp, ownrnum, ownname, gender, nidnum, bregnum, fathernam, mothernam, spousenam, phone01, email01, address01, ownrarea, ownrarea1
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string khtnum { get; set; }
            public int ownrgrp { get; set; }
            public string ownrnum { get; set; }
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
            public decimal ownrarea { get; set; }
            public string ownrarea1 { get; set; }
        }

        [Serializable]
        public class RptKhtVarify01a
        {
            // select rsnum, unitcod, shetnum, khtcount, minkhtno, maxkhtno, pltcount, minpltno, maxpltno, tkpltarea 
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string shetnum { get; set; }
            public int khtcount { get; set; }
            public int minkhtno { get; set; }
            public int maxkhtno { get; set; }
            public int pltcount { get; set; }
            public int minpltno { get; set; }
            public int maxpltno { get; set; }
            public decimal tkpltarea { get; set; }
        }

        [Serializable]
        public class RptKhtVarify01b
        {
            // select group1 = 'A-TPLT-MISMATCH', rsnum, unitcod, shetnum, pltnum, tpltarea, khtshare, kpltarea, khtnum
            public string group1 { get; set; }
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string shetnum { get; set; }
            public string pltnum { get; set; }
            public decimal tpltarea { get; set; }
            public decimal khtshare { get; set; }
            public decimal kpltarea { get; set; }
            public string khtnum { get; set; }
        }

        [Serializable]
        public class RptKhtSearch01a
        {
            //slnum1, comcod, rsnum, unitcod, distdes, thanades, mouzades, khtnum, khtnumb, ekhtnum, pkhtnum, shetnum, ltcode, ptitle, kremark, khtnote, khtstatus, khtnum1
            public Int64 slnum1 { get; set; }
            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string distdes { get; set; }
            public string thanades { get; set; }
            public string mouzades { get; set; }
            public string khtnum { get; set; }
            public string khtnumb { get; set; }
            public string ekhtnum { get; set; }
            public string pkhtnum { get; set; }
            public string shetnum { get; set; }
            public string ltcode { get; set; }
            public string ptitle { get; set; }
            public string kremark { get; set; }
            public string khtnote { get; set; }
            public string khtstatus { get; set; }
            public decimal khtnum1 { get; set; }
        }

        [Serializable]
        public class RptKhtSearch01b
        {
            //slnum1, comcod, rsnum, unitcod, khtnum, ownrgrp, ownrnum, ownname, nidnum, bregnum, fathernam, mothernam, spousenam, phone01, email01, address01, ownrarea, khtnum1 
            public Int64 slnum1 { get; set; }
            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string khtnum { get; set; }
            public int ownrgrp { get; set; }
            public int ownrnum { get; set; }
            public string ownname { get; set; }
            public string nidnum { get; set; }
            public string bregnum { get; set; }
            public string fathernam { get; set; }
            public string mothernam { get; set; }
            public string spousenam { get; set; }
            public string phone01 { get; set; }
            public string email01 { get; set; }
            public string address01 { get; set; }
            public decimal ownrarea { get; set; }
            public decimal khtnum1 { get; set; }
        }

        [Serializable]
        public class RptKhtSearch01c
        {
            //slnum1, comcod, rsnum, unitcod, khtnum, slnum, pltnum, lucode, lutype, luname, tpltarea, khtshare, kpltarea, kpltrmrk, skhtnum, spltnum, cpltnum, khtnum1, pltnum1 

            public Int64 slnum1 { get; set; }
            public string comcod { get; set; }
            public string rsnum { get; set; }
            public string unitcod { get; set; }
            public string khtnum { get; set; }
            public string slnum { get; set; }
            public string pltnum { get; set; }
            public string lucode { get; set; }
            public string lutype { get; set; }
            public string luname { get; set; }
            public decimal tpltarea { get; set; }
            public decimal khtshare { get; set; }
            public decimal kpltarea { get; set; }
            public string kpltrmrk { get; set; }
            public string skhtnum { get; set; }
            public string spltnum { get; set; }
            public string cpltnum { get; set; }
            public decimal khtnum1 { get; set; }
            public decimal pltnum1 { get; set; }
        }

        [Serializable]
        public class UserLogInfo
        {
            // slnum, comcod, logsl, logtime, logbyid, logbyname, signinnam, logses, logtrm, trnnum, logref
            public string slnum { get; set; }
            public string comcod { get; set; }
            public UInt64 logsl { get; set; }
            public DateTime logtime { get; set; }
            public string logbyid { get; set; }
            public string logbyname { get; set; }
            public string signinnam { get; set; }
            public string logses { get; set; }
            public string logtrm { get; set; }
            public string trnnum { get; set; }
            public string logref { get; set; }
        }

        [Serializable]
        public class SMSLogInfo
        {
            //slnum, comcod, msgsl, msgtime, msgbyid, signinnam, msgbyname, msgses, msgtrm, msgsendto, msgref, msgbody, msgapires, msgstatus, msgqty 
            public int slnum { get; set; }
            public string comcod { get; set; }
            public UInt64 msgsl { get; set; }
            public DateTime msgtime { get; set; }
            public string msgbyid { get; set; }
            public string signinnam { get; set; }
            public string msgbyname { get; set; }
            public string msgses { get; set; }
            public string msgtrm { get; set; }
            public string msgsendto { get; set; }
            public string msgref { get; set; }
            public string msgbody { get; set; }
            public string msgapires { get; set; }
            public string msgstatus { get; set; }
            public int msgqty { get; set; }
        }
        #endregion

        #region Case Management Classes
        [Serializable]
        public class ReportCaseApplication : INotifyPropertyChanged
        {
            public int slnum { get; set; }
            public string applid1 { get; set; }
            public string lscapplid { get; set; }
            public string lscapplid_display { get; set; }
            public DateTime applydat { get; set; }
            public string applydat1 { get; set; }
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
            public string unitdes { get; set; }
            public string shetnum { get; set; }
            public string khtnum { get; set; }
            public string pltnum { get; set; }
            public string skhtnum { get; set; }
            public string rpltnum { get; set; }
            public string spltnum { get; set; }
            public string desirarea { get; set; }
            public string survarea { get; set; }
            public string claimarea { get; set; }
            public string ownrsurc { get; set; }
            public string ownrdref { get; set; }
            public string causeref { get; set; }
            public string aprvbyid { get; set; }
            public string aplystat { get; set; }
            public long rowid { get; set; }
            public DateTime rowtime { get; set; }
            public string sidetype1a { get; set; }
            public string reptsl1a { get; set; }
            public string prsname1a { get; set; }
            public string prsnidnum1a { get; set; }
            public string prsphone1a { get; set; }
            public string prsfather1a { get; set; }
            public string prsaddress1a { get; set; }
            public string sidetype2o { get; set; }
            public string reptsl2o { get; set; }
            public string prsname2o { get; set; }
            public string prsnidnum2o { get; set; }
            public string prsphone2o { get; set; }
            public string prsfather2o { get; set; }
            public string prsaddress2o { get; set; }
            public string status { get; set; }
            public string jlnum
            {
                get
                {
                    if (!string.IsNullOrEmpty(unitcod) && unitcod.Length >= 3)
                    {
                        // Extract the last 3 digits
                        return unitcod.Substring(unitcod.Length - 3, 3);
                    }
                    return null;
                }
            }

            private bool _isSelected;
            public bool IsSelected
            {
                get => _isSelected;
                set
                {
                    if (_isSelected != value)
                    {
                        _isSelected = value;
                        OnPropertyChanged(nameof(IsSelected));
                    }
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;

            protected virtual void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public class AreaDataModel
        {
            public string mouza { get; set; }
            public string dist { get; set; }
            public string thana { get; set; }
            public string sheetno { get; set; }
            public string dagno { get; set; }
        }

        public class MainTableModel
        {
            public string rsname { get; set; }
            public string khtnum { get; set; }
            public string shetnum { get; set; }
            public string pltnum { get; set; }
            public string spltnum { get; set; }
            public string usernid { get; set; }
            public string username { get; set; }
        }

        public class PlaintiffModel
        {
            public string caseside { get; set; }
            public string khtnum { get; set; }
            public string prsname { get; set; }
            public string prsfather { get; set; }
            public string prsmother { get; set; }
            public string prsspouse { get; set; }
            public string ownershare { get; set; }
            public string tpltarea { get; set; }
            public string khtshare { get; set; }
            public string srvland { get; set; }
            public string prsphone { get; set; }
            public string email { get; set; }
            public string prsnidnum { get; set; }
            public string prsbirth { get; set; }
            public string prsaddress { get; set; }
        }

        public class DefendantModel
        {
            public string caseside { get; set; }
            public string khtnum { get; set; }
            public string prsname { get; set; }
            public string prsfather { get; set; }
            public string prsmother { get; set; }
            public string prsspouse { get; set; }
            public string ownershare { get; set; }
            public string tpltarea { get; set; }
            public string khtshare { get; set; }
            public string srvland { get; set; }
            public string prsphone { get; set; }
            public string email { get; set; }
            public string prsnidnum { get; set; }
            public string prsbirth { get; set; }
            public string prsaddress { get; set; }
        }
        public class ExtraData
        {
            public string survarea { get; set; } // survarea
            public string desirarea { get; set; } // desirarea
            public string claimarea { get; set; } // claimarea
            public string ownrsurc { get; set; } // ownrsurc
            public string ownrdref { get; set; } // ownrdref
            public string causeref { get; set; } // causeref
        }

        public class ReportCaseDuplicatePayment
        {
            public string transactionId { get; set; } = "";
            public string lscapplid { get; set; } = "";
            public string totalBalance { get; set; } = "";
            public string joripid { get; set; } = "";
            public string mouza { get; set; } = "";
            public string dist { get; set; } = "";
            public string dagno { get; set; } = "";
            public string thana { get; set; } = "";
            public string sheetno { get; set; } = "";
            public string unitcod { get; set; } = "";
            public string name { get; set; } = "";
            public string mobile { get; set; } = "";
            public string nid { get; set; } = "";
        }

        public class CaseDataModel
        {
            public List<MainTableModel> MainTableData { get; set; }
            public List<PlaintiffModel> PlaintiffsData { get; set; }
            public List<ExtraData> ExtraData { get; set; }
            //public ExtraData ExtraData { get; set; }
            public List<DefendantModel> DefendantsData { get; set; }
            public List<AreaDataModel> AreaData { get; set; }
        }

        public class UserWiseCasepermInfo
        {
            public int ColId { get; set; } // Identity column
            public string ComCod { get; set; } // Company Code
            public string RsNum { get; set; } // RS Number
            public string UnitCod { get; set; } // Unit Code
            public string UserIde { get; set; } // User ID
            public string Aid { get; set; } // Aid
            public string Bid { get; set; } // Bid
            public string SlNum { get; set; } // Serial Number (calculated)
            public string UserName { get; set; } // Username (from RESINF)
            public string SignInName { get; set; } // Sign-in Name (from userinf)

            // Additional properties can be added as needed
        }

        public class ReportCaseApplicationfornotice
        {
            public bool IsSelected { get; set; }
            public int slnum { get; set; }
            public string applid1 { get; set; }
            public string lscapplid { get; set; }
            public DateTime applydat { get; set; }
            public string applydat1 { get; set; }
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
            public string shetnum { get; set; }
            public string khtnum { get; set; }
            public string pltnum { get; set; }
            public string rpltnum { get; set; }
            public string spltnum { get; set; }
            public string desirarea { get; set; }
            public string survarea { get; set; }
            public string claimarea { get; set; }
            public string ownrsurc { get; set; }
            public string ownrdref { get; set; }
            public string causeref { get; set; }
            public string aprvbyid { get; set; }
            public string aplystat { get; set; }
            public long rowid { get; set; }
            public DateTime rowtime { get; set; }
            public string sidetype1a { get; set; }
            public string reptsl1a { get; set; }
            public string prsname1a { get; set; }
            public string prsnidnum1a { get; set; }
            public string prsphone1a { get; set; }
            public string prsfather1a { get; set; }
            public string prsaddress1a { get; set; }
            public string sidetype2o { get; set; }
            public string reptsl2o { get; set; }
            public string prsname2o { get; set; }
            public string prsnidnum2o { get; set; }
            public string prsphone2o { get; set; }
            public string prsfather2o { get; set; }
            public string prsaddress2o { get; set; }
        }

        public class CaseDraftInfoModel
        {
            public string Dist { get; set; }
            public string Thana { get; set; }
            public string Mouza { get; set; }
            public string Sheet { get; set; }
            public string Dag { get; set; }
            public string DpKhatnum { get; set; }
            public string CaseSide { get; set; }
            public string SDag { get; set; }
            public string SurveyLand { get; set; }
            public string DesiredLand { get; set; }
            public string ClaimedArea { get; set; }
            public string OwnerDesc { get; set; }
            public string CseCause { get; set; }
        }

        public class Rpt_Hearing01
        {
            public string lscapplid { get; set; }
            public string lschearid { get; set; }
            public DateTime heardat { get; set; }
            public string refhearid { get; set; }
            public string hrefnote { get; set; }
            public string hearbyid { get; set; }
            public string hactbyid { get; set; }
            public string hearstat { get; set; }
            public string statnote { get; set; }
            public long rowid { get; set; }
            public DateTime rowtime { get; set; }
            public string aid { get; set; }
            public string hti { get; set; }
            public string dts { get; set; }
            public Rpt_Hearing01()
            {

            }
            public Rpt_Hearing01(string lscapplid_, string lschearid_, string heardat_ = "01-Jan-1900", string refhearid_ = "", string hrefnote_ = "", string aid_ = "", string hti_ = "", string dts_ = "")
            {
                this.lscapplid = lscapplid_;
                this.lschearid = lschearid_;
                this.heardat = DateTime.Parse(heardat_);
                this.refhearid = refhearid_;
                this.hrefnote = hrefnote_;
                this.aid = aid_;
                this.hti = hti_;
                this.dts = dts_;
            }
        }
        #endregion

        [Serializable]
        public class RptSalesToken1
        {
            //select slnum1, comcod, tokennum, unitcod = substring(tokennum, 8, 9), tokendat, rsnum, khtnum, tokenpcs, tdisam, tnetam, tvatam, taddam, trmrks,
            //tstatus, usrid, sealid, sealdesc, usrses, termid, rowid, rowtime, ServerTime = getdate()
            public Int64 slnum1 { get; set; }
            public string comcod { get; set; }
            public string tokennum { get; set; }
            public string unitcod { get; set; }
            public DateTime tokendat { get; set; }
            public string rsnum { get; set; }
            public string khtnum { get; set; }
            public int tokenpcs { get; set; }
            public decimal tdisam { get; set; }
            public decimal tnetam { get; set; }
            public decimal tvatam { get; set; }
            public decimal taddam { get; set; }
            public string trmrks { get; set; }
            public string tstatus { get; set; }
            public string usrid { get; set; }
            public string sealid { get; set; }
            public string sealdesc { get; set; }
            public string usrses { get; set; }
            public string termid { get; set; }
            public Int64 rowid { get; set; }
            public DateTime rowtime { get; set; }
            public DateTime ServerTime { get; set; }
        }



        public class RptsalesSum01
        {
            public int slnum { get; set; }
            public string comcod { get; set; }
            public string distcod { get; set; }
            public string upzcod { get; set; }
            public string unitcod { get; set; }

            public string comqty { get; set; }
            public string distqty { get; set; }
            public string upzqty { get; set; }
            public string mouzaqty { get; set; }
            public string khtqty { get; set; }
            public string amount { get; set; }

            public string forcolor { get; set; }
            public string zonenam { get; set; }
            public string distnam { get; set; }
            public string upznam { get; set; }
            public string mounam { get; set; }
        }

    }
}
