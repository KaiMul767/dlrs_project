using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dlrs01DataLib
{
    [Serializable]
    public class DlrsDataAccParms
    {
        public string comCod { get; set; } = "";
        public string ProcName { get; set; } = "";
        public string ProcID { get; set; } = "";
        public DataSet? parmXml01 { get; set; } = null;
        public DataSet? parmXml02 { get; set; } = null;
        public byte[]? parmBin01 { get; set; } = null;
        public string parm01 { get; set; }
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
        public DlrsDataAccParms()
        {

        }
        public DlrsDataAccParms(string _comCod = "XXXX", string _ProcName = "XXXXXX", string _ProcID = "XXXXXX",
                DataSet? _parmXml01 = null, DataSet? _parmXml02 = null, byte[]? _parmBin01 = null, string _parm01 = "",
                string _parm02 = "", string _parm03 = "", string _parm04 = "", string _parm05 = "", string _parm06 = "",
                string _parm07 = "", string _parm08 = "", string _parm09 = "", string _parm10 = "", string _parm11 = "",
                string _parm12 = "", string _parm13 = "", string _parm14 = "", string _parm15 = "", string _parm16 = "",
                string _parm17 = "", string _parm18 = "", string _parm19 = "", string _parm20 = "")
        {
            this.comCod = _comCod;
            this.ProcName = _ProcName;
            this.ProcID = _ProcID;

            this.parmXml01 = _parmXml01;
            this.parmXml02 = _parmXml02;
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
        }
    }
}
