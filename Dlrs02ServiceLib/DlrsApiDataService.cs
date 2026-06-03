using Dlrs00EntityLib;
using Dlrs01DataLib;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Dlrs02ServiceLib
{
    public class DlrsApiDataService
    {
        private DlrsProcAccess APIDataService1;// = new ApiProcAccess("MSSQLConnStrDLRS", "API");
      
        public DlrsApiDataService(CustomClasses.DlrsApiAccParms pap1a)
        {
            this.APIDataService1 = new DlrsProcAccess("MSSQLConnStrDLRS", "API", pap1a);
        }

        public DataSet GetDataSet()
        {
            DataSet ds1 = new DataSet();
            try
            {
                ds1 = this.APIDataService1.GetDataSetResult();
            }
            catch (Exception exp)
            {

            }
            return ds1;
        }
      
    }
}
