using Dlrs00EntityLib;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dlrs01DataLib
{

    [Serializable]
    public class DlrsProcAccess
    {
        private DlrsDataAccess _dataAccess;
        private Hashtable _errObj;
        private DlrsDataAccParms _pap1 = new DlrsDataAccParms();
        public DlrsProcAccess(string ConnStr, string ConnType, CustomClasses.DlrsApiAccParms pap1a) // ConnType="Web", ConnType="WPF", ConnType="Fixed", ConnType = "API"
        {
            this._pap1 = this.ConvertApiAccParams2DataAccParms(pap1a);
            this._dataAccess = new DlrsDataAccess(ConnStr, ConnType, pap1a);
            this._errObj = new Hashtable();
        }



        //public ApiProcAccess()
        //{
        //    this._dataAccess = new ApiDataAccess();
        //    this._errObj = new Hashtable();
        //}
        public Hashtable ErrorObject
        {
            get
            {
                return this._errObj;
            }
        }
        private void SetError(Exception exp)
        {
            this._errObj["Src"] = exp.Source;
            this._errObj["Msg"] = exp.Message;
            this._errObj["Location"] = exp.StackTrace;
        }

        private void SetError(Hashtable errObject)
        {
            this._errObj["Src"] = errObject["Src"];
            this._errObj["Msg"] = errObject["Msg"];
            this._errObj["Location"] = errObject["Location"];
        }

        private void ClearErrors()
        {
            this._errObj["Src"] = string.Empty;
            this._errObj["Msg"] = string.Empty;
            this._errObj["Location"] = string.Empty;
        }
        public DataSet GetDataSetResult()
        {
            DlrsDataAccParms pap1 = this._pap1;
            DataSet result = new DataSet();
            try
            {
                this.ClearErrors();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = pap1.ProcName;  // "e.g. SP_ENTRY_PROJECT_CODEBOOK";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ComCod", pap1.comCod));
                cmd.Parameters.Add(new SqlParameter("@ProcID", pap1.ProcID));
                cmd.Parameters.Add("@Dxml01", SqlDbType.Xml).Value = (pap1.parmXml01 == null ? null : pap1.parmXml01.GetXml());
                cmd.Parameters.Add("@Dxml02", SqlDbType.Xml).Value = (pap1.parmXml02 == null ? null : pap1.parmXml02.GetXml());
                cmd.Parameters.Add(new SqlParameter("@Dbin01", pap1.parmBin01));
                cmd.Parameters.Add(new SqlParameter("@Desc01", pap1.parm01));
                cmd.Parameters.Add(new SqlParameter("@Desc02", pap1.parm02));
                cmd.Parameters.Add(new SqlParameter("@Desc03", pap1.parm03));
                cmd.Parameters.Add(new SqlParameter("@Desc04", pap1.parm04));
                cmd.Parameters.Add(new SqlParameter("@Desc05", pap1.parm05));
                cmd.Parameters.Add(new SqlParameter("@Desc06", pap1.parm06));
                cmd.Parameters.Add(new SqlParameter("@Desc07", pap1.parm07));
                cmd.Parameters.Add(new SqlParameter("@Desc08", pap1.parm08));
                cmd.Parameters.Add(new SqlParameter("@Desc09", pap1.parm09));
                cmd.Parameters.Add(new SqlParameter("@Desc10", pap1.parm10));
                cmd.Parameters.Add(new SqlParameter("@Desc11", pap1.parm11));
                cmd.Parameters.Add(new SqlParameter("@Desc12", pap1.parm12));
                cmd.Parameters.Add(new SqlParameter("@Desc13", pap1.parm13));
                cmd.Parameters.Add(new SqlParameter("@Desc14", pap1.parm14));
                cmd.Parameters.Add(new SqlParameter("@Desc15", pap1.parm15));
                cmd.Parameters.Add(new SqlParameter("@Desc16", pap1.parm16));
                cmd.Parameters.Add(new SqlParameter("@Desc17", pap1.parm17));
                cmd.Parameters.Add(new SqlParameter("@Desc18", pap1.parm18));
                cmd.Parameters.Add(new SqlParameter("@Desc19", pap1.parm19));
                cmd.Parameters.Add(new SqlParameter("@Desc20", pap1.parm20));
                result = this._dataAccess.GetDataSet(cmd);
                if (result == null)//_result==false
                {
                    this.SetError(_dataAccess.ErrorObject);
                    result = new DataSet();
                    result.Tables.Add(CustomFunctions.GetErrorTable(this.ErrorObject["Location"].ToString(), this.ErrorObject["Src"].ToString(), this.ErrorObject["Msg"].ToString()));
                }
           

            }
            catch (Exception exp)
            {
                this.SetError(exp);
                result.Tables.Add(CustomFunctions.GetErrorTable(this.ErrorObject["Location"].ToString(), this.ErrorObject["Src"].ToString(), this.ErrorObject["Msg"].ToString()));
            }
            return result;
        }

        

        private DlrsDataAccParms ConvertApiAccParams2DataAccParms(CustomClasses.DlrsApiAccParms pap1a)
        {
            DataSet? ds1 = JsonConvert.DeserializeObject<DataSet>(pap1a.parmJson1);
            if (ds1 != null) ds1.DataSetName = pap1a.ds1nam;

            DataSet? ds2 = JsonConvert.DeserializeObject<DataSet>(pap1a.parmJson2);
            if (ds2 != null) ds2.DataSetName = pap1a.ds2nam;
            var papd1 = new DlrsDataAccParms(pap1a.ComCod, pap1a.ProcName, pap1a.ProcID,
            ds1, ds2, pap1a.parmBin01, pap1a.parm01, pap1a.parm02, pap1a.parm03, pap1a.parm04, pap1a.parm05, pap1a.parm06,
            pap1a.parm07, pap1a.parm08, pap1a.parm09, pap1a.parm10, pap1a.parm11, pap1a.parm12, pap1a.parm13, pap1a.parm14,
            pap1a.parm15, pap1a.parm16, pap1a.parm17, pap1a.parm18, pap1a.parm19, pap1a.parm20);

            return papd1;
        }






    }
}
