using Dlrs00EntityLib;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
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
    public class DlrsDataAccess
    {
        // "MSSQLConnStrDLRS": "Server=TASDESK7\\SQL2K12ENT;Database=DLRSLSINFDB;User ID=sa;Password=1234;MultipleActiveResultSets=False;TrustServerCertificate=True;Connect Timeout=120;Max Pool Size=200"
        private SqlConnection m_Conn = new SqlConnection();
        private Hashtable m_Erroobj;
        public DlrsDataAccess(string ConnStr, string ConnType, CustomClasses.DlrsApiAccParms pap1a)
        // ConnType="Web", ConnType="WPF", ConnType="Fixed", ConnType = "API"
        {
            string MSSQLConnStrAPIa = "TASDESK7\\SQL2K12ENT;";
            string dbName = pap1a.DbName;
            //string dbAuth1 = "User ID=" + pap1a.UserID + ";Password=" + pap1a.UserPwd;
            string dbAuth1 = "User ID=pirthedlrs;Password=pirthe@32145"; // "User ID=sa;Password=~tas@#32145!"
            dbAuth1 = dbAuth1 + ";MultipleActiveResultSets=False;TrustServerCertificate=True;Connect Timeout=600;Max Pool Size=200";
            switch (ConnType)
            {
                case "Fixed":
                    MSSQLConnStrAPIa = ConnStr;
                    break;
                case "API":
                    MSSQLConnStrAPIa = this.MSSQLConnStrAPI(ConnStr);
                    break;
            }
            this.m_Conn = new SqlConnection(MSSQLConnStrAPIa + ";Database=" + dbName + ";" + dbAuth1);
            this.m_Erroobj = new Hashtable();
        }

    

        private string MSSQLConnStrAPI(string ConnStr1)
        {          
            //string projectPath = AppDomain.CurrentDomain.BaseDirectory.Split(new String[] { @"bin\" }, StringSplitOptions.None)[0];
            string projectPath = AppDomain.CurrentDomain.BaseDirectory;
            IConfigurationRoot configuration = new ConfigurationBuilder().SetBasePath(projectPath).AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).Build();
            string? ii = configuration.GetConnectionString(ConnStr1);
            SqlConnectionStringBuilder Builder1 = new SqlConnectionStringBuilder(ii);
            ii = Builder1.ConnectionString;
            return ii;
        }
        //public ApiDataAccess()
        //{
        //    this.m_Conn = new SqlConnection(this.MSSQLConnStrAPI("MSSQLConnStr"));
        //    this.m_Erroobj = new Hashtable();
        //}

        public Hashtable ErrorObject
        {
            get
            {
                return this.m_Erroobj;
            }
        }
        private void SetError(Exception ex)
        {
            this.m_Erroobj["Src"] = ex.Source;
            this.m_Erroobj["Msg"] = ex.Message;
            this.m_Erroobj["Location"] = ex.StackTrace;
        }
        public async Task<DataSet> GetDataSetAsync(SqlCommand Cmd)
        {
            DataSet ds1 = new DataSet();
            try
            {
                SqlDataAdapter adp = new SqlDataAdapter();
                adp.SelectCommand = Cmd;
                Cmd.Connection = this.m_Conn;
                Cmd.CommandTimeout = 0;// 120;
                adp.Fill(ds1);
            }
            catch (Exception ex)
            {
                this.SetError(ex);
                ds1.Tables.Add(CustomFunctions.GetErrorTable(this.ErrorObject["Location"].ToString(), this.ErrorObject["Src"].ToString(), this.ErrorObject["Msg"].ToString()));
            }
            return await Task.FromResult(ds1);
        }

        public DataSet GetDataSet(SqlCommand Cmd)
        {
            DataSet ds1 = new DataSet();
            try
            {
                SqlDataAdapter adp = new SqlDataAdapter();
                adp.SelectCommand = Cmd;
                Cmd.Connection = this.m_Conn;
                Cmd.CommandTimeout = 0;// 120;
                adp.Fill(ds1);
            }
            catch (Exception ex)
            {
                this.SetError(ex);
                ds1.Tables.Add(CustomFunctions.GetErrorTable(this.ErrorObject["Location"].ToString(), this.ErrorObject["Src"].ToString(), this.ErrorObject["Msg"].ToString()));
            }
            return ds1;
        }
    }
}
