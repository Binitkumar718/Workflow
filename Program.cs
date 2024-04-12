using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IIITS.WORKFLOW.BL
{
    internal class Program
    {
        public static void main(string[] args)
        {
            ClsApprovalStages obj = new ClsApprovalStages();
            obj.FormCode = "";
            obj.CurrRoleType = "";
            obj.NextStageId = 1;
            int i = obj.ActionDetails(obj);
        }
    }
}
