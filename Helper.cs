using IIITS.JUNCTIONDB.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IIITS.WORKFLOW.BL
{
    public static class ConnectionString
    {
        static string startupPath = System.IO.Directory.GetCurrentDirectory() + "/";

        public static CustOledbConnection GetWFConnectionString()
        {
            return new CustOledbConnection("", startupPath + "WFConString.json");
        }
        public static CustOledbConnection GetConnectionString()
        {
            return new CustOledbConnection("", startupPath + "constring.json");
        }
    }
}
