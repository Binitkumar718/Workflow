using IIITS.JUNCTIONDB.DAL;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace IIITS.WORKFLOW.BL
{
    public class KeyValue
    {
        public string Value { set; get; }
        public string Key { set; get; }
        public int SequenceExecution { set; get; }
    }
    public class ClsApprovalStages
    {
        public int WorkFlowObjectId { set; get; }
        public int LocationCode { set; get; }
        public List<String> ColumnNames { set; get; } = new List<string>();
        public List<String> ColumnValues { set; get; } = new List<string>();
        public List<String> TableNames { set; get; } = new List<string>();
        public int ActionId { set; get; }
        public string WorkflowActionType { get; set; }
        public string ParameterValues { set; get; } = "";
        public string FormCode { set; get; } = "";
        public int FromWorkFlowId { set; get; }
        public int ToWorkFlowId { set; get; }
        public int WorkFlowXml { set; get; }

        public int CurrRoleId { set; get; }
        public string CurrRoleType { set; get; } = "";
        public string CurrRoleLocationType { set; get; } = "";

        public int CurrStageId { set; get; }
        public string StageType { set; get; }
        public int NextStageId { set; get; }
        public int RecordId { set; get; }
        public int PrevRecordId { set; get; }
        public int BusinessObjectId { set; get; }
        public string BusinessObjectName { set; get; } = "";
        public string QueryValues { set; get; } = "";
        public int XmlKeyParameterId { set; get; }
        public string WorkflowDescription { set; get; }
        public int ConditionBuilderId { set; get; }
        public string ConditionBuilderParaemterValues { set; get; } = "";
        public string ConditionBuilderParaemterNames { set; get; } = "";
        public int Status { set; get; }
        public string WorkFlowData { set; get; } = "";
        public string ConditionXML { set; get; } = "";
        public int CreatedBy { set; get; }
        public int MonthId { set; get; }
        public string UserComments { set; get; } = "";
        public string KeyParamName { set; get; } = "";
        public string KeyParamValues { set; get; } = "";

        public List<KeyValue> QueryValue = new List<KeyValue>();

        public List<KeyValue> QueryParam = new List<KeyValue>();
        public string Message { set; get; } = "";
        public bool IsFinalStage { set; get; } = false;
        public int PrevWorkFlowId { set; get; }
        public int IsMultipleRole { set; get; }

        public string TransactionDate { set; get; }
        public int ResLocCode { set; get; }
        public int ApprovedBy { set; get; }
        public List<string> NextStageRoleDetails { set; get; } = new List<string>();
        public DataTable dtLocationDetails { set; get; } = new DataTable();


        //FetchWorkFlowDetails

        //SaveOrUpdateWorkFlowDetails

        //SaveOrUpdateFinalStage
        public ClsApprovalStages FetchWorkFlowDetails(ClsApprovalStages objApprovalParam)
        {
            try
            {
                if (objApprovalParam.CurrRoleLocationType == null)
                {
                    objApprovalParam.CurrRoleLocationType = "";
                }
                if (objApprovalParam.StageType == null)
                {
                    objApprovalParam.StageType = "";
                }
                if (objApprovalParam.LocationCode == 0 || objApprovalParam.CurrRoleLocationType.Trim() == "")
                {
                    objApprovalParam.Status = 0;
                    objApprovalParam.Message = "Please provide a Location Code/Location Type";
                    return objApprovalParam;
                }
                if (objApprovalParam.CurrRoleId == 0)
                {
                    objApprovalParam.Status = 0;
                    objApprovalParam.Message = "Please provide a Role Id";
                    return objApprovalParam;
                }
                if (objApprovalParam.ActionId == 0)
                {
                    objApprovalParam.Status = 0;
                    objApprovalParam.Message = "Please provide a Action Id";
                    return objApprovalParam;
                }
                if (objApprovalParam.FormCode.Trim() == "")
                {
                    objApprovalParam.Status = 0;
                    objApprovalParam.Message = "Please provide a Form Code";
                    return objApprovalParam;
                }
                if (objApprovalParam.WorkFlowObjectId == 0 && objApprovalParam.StageType == "")
                {
                    objApprovalParam.Status = 0;
                    objApprovalParam.Message = "Please provide a Stage Type";
                    return objApprovalParam;
                }

                if (objApprovalParam.CurrStageId != 0)
                {
                    if (objApprovalParam.WorkFlowObjectId == 0)
                    {
                        objApprovalParam.Status = 0;
                        objApprovalParam.Message = "Please provide a WorkFlowObject ID";
                        return objApprovalParam;
                    }
                }
                if (objApprovalParam.QueryValue.Count > 0)
                {
                    if (objApprovalParam.QueryValue.Any(x => x.SequenceExecution == 0))
                    {
                        objApprovalParam.Status = 0;
                        objApprovalParam.Message = "Please provide a Sequence of execution";
                        return objApprovalParam;
                    }
                }
                if (objApprovalParam.ApprovedBy == 0)
                {
                    objApprovalParam.Status = 0;
                    objApprovalParam.Message = "Please provide a Created By";
                    return objApprovalParam;
                }
                DataTable ConditionBuilderDetails = GetWorkflowObjectDetails();
                if (ConditionBuilderDetails.Rows.Count > 0)
                {

                    bool blCheckCondParam = true;
                    if (ConditionBuilderDetails.AsEnumerable().Any(row => row.Field<Int16>("condition_builder_id") != 0))
                    {

                        // need to check no of active counts of parametres in table and sent & parameter names are same or not 
                        if (objApprovalParam.ConditionBuilderParaemterNames.ToString() == "" && ConditionBuilderParaemterValues.ToString() == "")
                        {
                            objApprovalParam.Status = 0;
                            objApprovalParam.Message = "Please provide a Conditional Parameters";
                            return objApprovalParam;
                        }
                        if (ConditionBuilderParaemterNames != "")
                        {
                            CustOledbConnection objCon = ConnectionString.GetWFConnectionString();

                            //hard coded ..need to check 
                            string DBConditionalParam = objCon.get_value("SELECT lower(STRING_AGG(prop_control_name, '~')) from gen.wf_bo_property inner join gen.mas_bussinessobjects on bo_id = prop_bo_id where UPPER(bo_code) = '" + objApprovalParam.FormCode + "'");

                            string[] DBConditionalParamArr = DBConditionalParam.Split('~');
                            for (int i = 0; i < DBConditionalParamArr.Count(); i++)
                            {
                                if (!ConditionBuilderParaemterNames.Contains(DBConditionalParamArr[i]))
                                {
                                    blCheckCondParam = false;
                                    break;
                                }
                            }
                            if (blCheckCondParam == false)
                            {
                                objApprovalParam.Status = 0;
                                objApprovalParam.Message = "Conditional Parameters provided in property & passed are mismatched";
                                return objApprovalParam;
                            }
                        }

                    }
                    // if data has been pushed to main table & then workflow starts need a record id

                    int k = 0;
                    if (ConditionBuilderDetails.Rows.Count > 0)
                    {
                        foreach (DataRow ConditionBuilder in ConditionBuilderDetails.Rows)
                        {
                            objApprovalParam.CurrStageId = Convert.ToInt32(ConditionBuilder["from_stage_id"]);
                            objApprovalParam.BusinessObjectId = Convert.ToInt32(ConditionBuilder["bobj_id"]);
                            objApprovalParam.FromWorkFlowId = Convert.ToInt32(ConditionBuilder["from_workflow_id"]);
                            objApprovalParam.ToWorkFlowId = Convert.ToInt32(ConditionBuilder["to_workflow_id"]);
                            objApprovalParam.ConditionBuilderId = Convert.ToInt32(ConditionBuilder["condition_builder_id"]);
                            objApprovalParam.NextStageId = Convert.ToInt32(ConditionBuilder["to_stage_id"]);
                            objApprovalParam.ActionId = Convert.ToInt32(ConditionBuilder["from_action_id"]);
                            objApprovalParam.WorkFlowXml = Convert.ToInt32(ConditionBuilder["xml_normal_workflow"]);
                            objApprovalParam.BusinessObjectName = Convert.ToString(ConditionBuilder["bobj_name"]);
                            if (objApprovalParam.ConditionBuilderParaemterNames.ToString() != "" && ConditionBuilderParaemterValues.ToString() != "" && objApprovalParam.ConditionBuilderId != 0)
                            {
                                if (CheckConditionalParam(objApprovalParam))
                                {
                                    objApprovalParam.WorkFlowData = GenerateWorkFlowXMLData(objApprovalParam);
                                    objApprovalParam = AssignWorkFlowPrevParam(objApprovalParam);
                                    if (objApprovalParam.NextStageId == 0 && objApprovalParam.NextStageRoleDetails.Count == 0)
                                    {
                                        objApprovalParam.IsFinalStage = true;
                                        objApprovalParam.PrevRecordId = objApprovalParam.RecordId;
                                    }
                                    else
                                    {
                                        objApprovalParam.IsFinalStage = false;
                                    }
                                    objApprovalParam.Status = 1;
                                    k = 1;
                                    break;
                                }
                            }
                            else
                            {
                                objApprovalParam.WorkFlowData = GenerateWorkFlowXMLData(objApprovalParam);
                                objApprovalParam = AssignWorkFlowPrevParam(objApprovalParam);
                                if (objApprovalParam.Status == 1)
                                {
                                    if (objApprovalParam.NextStageId == 0 && objApprovalParam.NextStageRoleDetails.Count == 0)
                                    {
                                        objApprovalParam.IsFinalStage = true;
                                        objApprovalParam.PrevRecordId = objApprovalParam.RecordId;
                                    }
                                    else
                                    {
                                        objApprovalParam.IsFinalStage = false;
                                    }
                                    objApprovalParam.Status = 1;
                                    k = 1;
                                }
                                else
                                {
                                    k = 1;
                                }

                                break;
                            }

                        }

                    }
                    else
                    {
                        objApprovalParam.Status = 0;
                        objApprovalParam.Message = "Provided Workflow doesnot match";
                        return objApprovalParam;
                    }
                    if (k == 0)
                    {
                        objApprovalParam.Status = 0;
                        objApprovalParam.Message = "Approval Conditions are not matched,to send for approval";
                        return objApprovalParam;
                    }



                }
                else
                {
                    objApprovalParam.Status = 0;
                    objApprovalParam.Message = "Workflow not found,to send for approval";
                    return objApprovalParam;
                }
                return objApprovalParam;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }




        public ClsApprovalStages AssignWorkFlowPrevParam(ClsApprovalStages objApprovalParam)
        {
            try
            {
                CustOledbConnection objCon = ConnectionString.GetWFConnectionString();
                DataTable dtWorkFlowDetails = new DataTable();
                string strQry = "";
                string ResLocType = "";
                int NextRoleId = 0;
                if (objApprovalParam.WorkFlowObjectId != 0)
                {
                    strQry = "select wfo_trans_id,wfo_mas_loccode, wfo_desc,wfo_prev_wfo_id,wfo_ismultiple_role,wfo_next_role_id,wfo_next_user_type,to_char(wfo_trans_date,'yyyy-MM-dd') as trans_date from wf_workflow_objects where wfo_id = " + objApprovalParam.WorkFlowObjectId + "";
                    dtWorkFlowDetails = objCon.getDataTable(strQry);
                    if (dtWorkFlowDetails.Rows.Count > 0)
                    {
                        objApprovalParam.RecordId = Convert.ToInt32(dtWorkFlowDetails.Rows[0]["wfo_trans_id"]);
                        objApprovalParam.ResLocCode = Convert.ToInt32(dtWorkFlowDetails.Rows[0]["wfo_mas_loccode"]);
                        objApprovalParam.WorkflowDescription = Convert.ToString(dtWorkFlowDetails.Rows[0]["wfo_desc"]);
                        objApprovalParam.PrevWorkFlowId = Convert.ToInt32(dtWorkFlowDetails.Rows[0]["wfo_prev_wfo_id"]);
                        objApprovalParam.IsMultipleRole = Convert.ToInt32(dtWorkFlowDetails.Rows[0]["wfo_ismultiple_role"]);
                        objApprovalParam.CurrRoleId = Convert.ToInt32(dtWorkFlowDetails.Rows[0]["wfo_next_role_id"]);
                        objApprovalParam.CurrRoleType = Convert.ToString(dtWorkFlowDetails.Rows[0]["wfo_next_user_type"]);
                        objApprovalParam.TransactionDate = Convert.ToString(dtWorkFlowDetails.Rows[0]["trans_date"]);
                        objApprovalParam.PrevRecordId = Convert.ToInt32(dtWorkFlowDetails.Rows[0]["wfo_trans_id"]);

                    }
                }
                if (objApprovalParam.ResLocCode == 0)
                {
                    strQry = "SELECT * FROM view_location_details where " + objApprovalParam.CurrRoleLocationType.ToLower() + " = " + objApprovalParam.LocationCode + "and ROWNUM<=1";
                    objApprovalParam.dtLocationDetails = objCon.getDataTable(strQry);
                }
                else
                {
                    ResLocType = Convert.ToString(objCon.get_value("SELECT lm_type from mas_location_master where lm_loccode = " + objApprovalParam.ResLocCode + ""));
                    strQry = "SELECT * FROM view_location_details where " + ResLocType + " = " + objApprovalParam.ResLocCode + " and ROWNUM<=1";
                    objApprovalParam.dtLocationDetails = objCon.getDataTable(strQry);
                }

                if (objApprovalParam.NextStageId != 0)
                {
                    objApprovalParam.NextStageRoleDetails = GetStage_roleWiseDetails(objApprovalParam.NextStageId, ResLocType.Trim());
                }
                if (objApprovalParam.NextStageId != 0)
                {
                    if (objApprovalParam.NextStageRoleDetails.Count > 0)
                    {
                        if (objApprovalParam.NextStageRoleDetails[0].Split('~')[3].ToString().ToUpper() == "S")
                        {
                            // IF STAGE TYPE IS START - THEN TAKE THE FROM ROLE ID FROM WHERE IT HAS INTIATED.
                            strQry = "SELECT wfo_from_role_id FROM wf_workflow_objects where wfo_trans_id=" + objApprovalParam.RecordId + " and wfo_bo_id=" + objApprovalParam.BusinessObjectId + " and wfo_from_stage_id=" + objApprovalParam.NextStageId + " AND wfo_mas_loccode=" + objApprovalParam.ResLocCode + " and ROWNUM <= 1";
                            var roleidisnull = objCon.get_value(strQry);
                            if (roleidisnull != "")
                            {
                                NextRoleId = Convert.ToInt32(roleidisnull);
                            }
                            objApprovalParam.NextStageRoleDetails = NextStageRoleDetails.Where(x => x.Contains(NextRoleId.ToString())).ToList();
                        }

                    }
                    else
                    {
                        objApprovalParam.Status = 0;
                        objApprovalParam.Message = "Please verify the Next Stage Details";
                        return objApprovalParam;

                    }
                }

                if (objApprovalParam.NextStageRoleDetails.Count > 0 && objApprovalParam.dtLocationDetails.Rows.Count == 0)  //Need to rework on locations
                {
                    objApprovalParam.Status = 0;
                    objApprovalParam.Message = "Please verify the Location of Current Approval";
                    return objApprovalParam;
                }


                for (int i = 0; i < objApprovalParam.NextStageRoleDetails.Count; i++)
                {

                    String NextLocationType = Convert.ToString(objApprovalParam.NextStageRoleDetails[i].Split('~')[2]).Trim().ToLower();

                    //int nextLocCodeSelected = Convert.ToInt32(objApprovalParam.NextStageRoleDetails[i].Split('~')[4]);     //Need to rework on locations
                    int nextLocCodeSelected = 0;
                    int NextLocCode = 0;
                    if (nextLocCodeSelected != 0)
                    {
                        NextLocCode = nextLocCodeSelected;
                    }
                    else
                    {
                        NextLocCode = (from DataRow dr in objApprovalParam.dtLocationDetails.Rows
                                       select decimal.ToInt32((decimal)dr[NextLocationType])).FirstOrDefault();
                    }
                    if (NextLocCode == 0)
                    {
                        objApprovalParam.Status = 0;
                        objApprovalParam.Message = "For the workflow defined the Location is not available";
                        return objApprovalParam;
                    }
                }
                objApprovalParam.Status = 1;
            }
            catch (Exception ex)
            {
            }
            return objApprovalParam;

        }

        private List<String> GetStage_roleWiseDetails(int currStageId, string LocationType)
        {
            List<string> RoleDetails = new List<string>();
            try
            {
                CustOledbConnection objCon = ConnectionString.GetWFConnectionString();
                objCon.proc_name = "fetch_workflowstage_role_details";  //new sp
                objCon.dtInputParameter.Rows.Add("stage_id", currStageId, "INPUT");
                objCon.dtInputParameter.Rows.Add("LocationType", LocationType.Trim(), "INPUT");
                objCon.dtInputParameter.Rows.Add("PROC_OUTPUT", "", "OUTPUT");

                objCon.ArrInputType[0] = OracleDbType.Int32;
                objCon.ArrInputType[1] = OracleDbType.Varchar2;
                objCon.ArrInputType[2] = OracleDbType.RefCursor;

                DataTable CurrentStageRoleDetails = objCon.FetchDataTable(objCon);
                if (CurrentStageRoleDetails.Rows.Count > 0)
                {
                    RoleDetails = CurrentStageRoleDetails.AsEnumerable()
                            .Select(r => r.Field<Int16>("role_id").ToString() + "~" + r.Field<string>("role_type") + "~" + r.Field<string>("loc_type") + "~" + r.Field<string>("stage_type"))
                            .ToList();
                }


            }
            catch (Exception ex)
            {
            }
            return RoleDetails;
        }


        private DataTable GetWorkflowObjectDetails()
        {
            try
            {
                DataTable ConditionBuilderDetails = new DataTable();

                CustOledbConnection objCon = ConnectionString.GetWFConnectionString();
                objCon.proc_name = "sp_fetch_stage_conditionbuilder";                               //new sp
                objCon.dtInputParameter.Rows.Add("form_code", FormCode, "INPUT");
                objCon.dtInputParameter.Rows.Add("stage_id", CurrStageId, "INPUT");               //need to refactor to CurrStageId
                objCon.dtInputParameter.Rows.Add("action_id", ActionId, "INPUT");
                if (Convert.ToString(StageType) == null)
                {
                    StageType = "";
                }
                objCon.dtInputParameter.Rows.Add("stage_type", StageType, "INPUT");
                objCon.dtInputParameter.Rows.Add("loccode", LocationCode, "INPUT");
                objCon.dtInputParameter.Rows.Add("rl_id", CurrRoleId, "INPUT");
                objCon.dtInputParameter.Rows.Add("RESULT_CURSOR", "", "OUTPUT");
                objCon.ArrInputType[0] = OracleDbType.Varchar2;
                objCon.ArrInputType[1] = OracleDbType.Int32;
                objCon.ArrInputType[2] = OracleDbType.Int32;
                objCon.ArrInputType[3] = OracleDbType.Varchar2;
                objCon.ArrInputType[4] = OracleDbType.Int32;
                objCon.ArrInputType[5] = OracleDbType.Int32;
                objCon.ArrInputType[6] = OracleDbType.RefCursor;

                ConditionBuilderDetails = objCon.FetchDataTable(objCon);
                return ConditionBuilderDetails;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private string GenerateWorkFlowXMLData(ClsApprovalStages objWorkFlowData)
        {
            try
            {
                string GenXML = "";
                if (TableNames.Count > 0 && ColumnNames.Count > 0 && ColumnValues.Count > 0)
                {
                    DataSet datasetWorkFlowXmlData = new DataSet(objWorkFlowData.BusinessObjectName);
                    for (int i = 0; i < TableNames.Count(); i++)
                    {
                        DataTable datatableWorkFlowXMLData = objWorkFlowData.GenerateTabletoXML(TableNames[i].ToString(), ColumnNames[i].ToString(), ColumnValues[i].ToString());
                        datasetWorkFlowXmlData.Tables.Add(datatableWorkFlowXMLData);
                    }
                    GenXML = datasetWorkFlowXmlData.GetXml();
                    GenXML = GenXML.Replace("'", "");
                }
                return GenXML;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        private DataTable GenerateTabletoXML(string TableName, string ColumnNames, string ColumnVlaues)
        {
            try
            {
                DataTable TableDetails = new DataTable(TableName);
                string[] ArrColumnNames = ColumnNames.Split('~');

                string[] ArrColumnValues = ColumnVlaues.Split(';');
                if (ArrColumnNames.Length > 0)
                {
                    foreach (string ColumnName in ArrColumnNames)
                    {
                        TableDetails.Columns.Add(ColumnName);
                    }
                    foreach (string ColumnValue in ArrColumnValues)
                    {
                        if (ColumnValue.Contains("~"))
                        {
                            string[] ArrRowValues = ColumnValue.Split('~');
                            DataRow RowDetails = TableDetails.NewRow();
                            for (int i = 0; i < ArrRowValues.Length; i++)
                            {
                                RowDetails[i] = ArrRowValues[i];
                            }
                            TableDetails.Rows.Add(RowDetails);
                        }
                    }
                }

                return TableDetails;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private bool CheckConditionalParam(ClsApprovalStages objConditionalBuilder)
        {
            try
            {
                bool blCheckCondition = false;
                DataSet dsConditionalParam = new DataSet();
                DataTable ConditionalParam = GenerateTabletoXML(objConditionalBuilder.BusinessObjectName, objConditionalBuilder.ConditionBuilderParaemterNames.ToString(), ConditionBuilderParaemterValues.ToString());
                string jsonConditionalParam = GetJSONString(ConditionalParam).Replace("\r\n", "").Trim();
                // jsonConditionalParam = JsonConvert.SerializeObject(ConditionalParam, Newtonsoft.Json.Formatting.Indented).Replace("\r\n", "").Trim();
                blCheckCondition = CheckConditionalParam(jsonConditionalParam, objConditionalBuilder.ConditionBuilderId, objConditionalBuilder.BusinessObjectId, objConditionalBuilder.BusinessObjectName);
                dsConditionalParam.Tables.Add(ConditionalParam);
                objConditionalBuilder.ConditionXML = dsConditionalParam.GetXml();
                return blCheckCondition;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private bool CheckConditionalParam(string jsonConditionalParam, int conditionBuilderId, int BusinessObjectId, string BusinessObjectName)
        {
            try
            {
                ///	SELECT * from sp_checkconditional_param('[{"item_amount":"120","item_id":"56","item_charges":"50.555566"}]',36,1,'item_master')
                CustOledbConnection objCon = ConnectionString.GetWFConnectionString();
                string Query = "SELECT * from  sp_checkconditional_param('" + jsonConditionalParam + "'," + BusinessObjectId + "," + conditionBuilderId + ",'" + BusinessObjectName + "')";
                string Status = objCon.get_value(Query);
                if (Status == "")
                {
                    return false;
                }
                if (Status == "0")
                {
                    return false;
                }
                if (Status == "1")
                {
                    return true;
                }
                return false;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GetJSONString(DataTable table)
        {
            StringBuilder headStrBuilder = new StringBuilder(table.Columns.Count * 5); //pre-allocate some space, default is 16 bytes
            for (int i = 0; i < table.Columns.Count; i++)
            {
                headStrBuilder.AppendFormat("\"{0}\" : \"{0}{1}¾\",", table.Columns[i].Caption.ToLower(), i);
            }
            headStrBuilder.Remove(headStrBuilder.Length - 1, 1); // trim away last ,

            StringBuilder sb = new StringBuilder(table.Rows.Count * 5); //pre-allocate some space
                                                                        // sb.Append("{\"");
                                                                        //  sb.Append(table.TableName);
            sb.Append("[");
            for (int i = 0; i < table.Rows.Count; i++)
            {
                string tempStr = headStrBuilder.ToString();
                sb.Append("{");
                for (int j = 0; j < table.Columns.Count; j++)
                {
                    table.Rows[i][j] = table.Rows[i][j].ToString().Replace("'", "");
                    tempStr = tempStr.Replace(table.Columns[j] + j.ToString() + "¾", table.Rows[i][j].ToString());
                }
                sb.Append(tempStr + "},");
            }
            sb.Remove(sb.Length - 1, 1); // trim last ,
            sb.Append("]");
            return sb.ToString();
        }

        public ClsApprovalStages SaveOrUpdateWorkFlowDetails(ClsApprovalStages objApprovalParam, CustOledbConnection objCon)
        {

            string strQry = "";
            //try
            //{

            string XmlDataId = "";
            string NextRoleType = "";
            int NextRoleId = 0;
            string NextLocationType = "";
            DataTable dtLocationDetails = new DataTable();
            int NextLocCode = 0;
            int nextLocCodeSelected = 0;
            string UserAvailable = "";
            bool blCheckUserAvailable = false;
            int lWorkFlowObjectId = 0;
            if (objApprovalParam.WorkFlowObjectId == 0)
            {
                objApprovalParam.CurrRoleId = objApprovalParam.CurrRoleId;
                objApprovalParam.CurrRoleType = "R";
            }
            if (objApprovalParam.WorkFlowXml == 0)
            {
                if (objApprovalParam.RecordId == 0)
                {
                    objApprovalParam.Status = 0;
                    objApprovalParam.Message = "Please provide a Record Id";
                    return objApprovalParam;
                }
            }
            objApprovalParam.QueryValues = String.Concat(objApprovalParam.QueryValue.Select(o => o.Key + "##" + o.Value));
            objApprovalParam.ParameterValues = String.Concat(objApprovalParam.QueryParam.Select(o => o.Key + "##" + o.Value));

            if (objApprovalParam.ResLocCode == 0)
            {
                objApprovalParam.ResLocCode = objApprovalParam.LocationCode;
            }
            if (objApprovalParam.TransactionDate == null)
            {
                objApprovalParam.TransactionDate = DateTime.Now.ToString("dd-MMM-yyyy");
            }
            if (Convert.ToString(objApprovalParam.TransactionDate) == "")
            {
                objApprovalParam.TransactionDate = DateTime.Now.ToString("dd-MMM-yyyy");
            }


            if (objApprovalParam.RecordId == 0)
            {
                objApprovalParam.RecordId = Convert.ToInt32(objCon.get_value("SELECT COALESCE(min(wfo_trans_id), 0)-1 from wf_workflow_objects where wfo_bo_id=" + objApprovalParam.BusinessObjectId + ""));
                if (objApprovalParam.RecordId >= 0)
                {
                    objApprovalParam.RecordId = -1;
                }
            }

            XmlDataId = "0";
            if (objApprovalParam.WorkFlowData.Length > 0)
            {

                strQry = "INSERT INTO wf_xml_data (wfxml_data,wfxml_condn_parameter_data,wfxml_record_id,wfxml_bo_id)VALUES ('" + objApprovalParam.WorkFlowData + "','" + objApprovalParam.ConditionXML + "'," + objApprovalParam.RecordId + "," + objApprovalParam.BusinessObjectId + ")";
                objCon.Execute(strQry);
                XmlDataId = objCon.get_value("SELECT WF_XML_DATA_WFXML_ID_SEQ.CURRVAL FROM DUAL");
            }

            if (objApprovalParam.WorkFlowObjectId != 0)
            {
                strQry = "UPDATE wf_workflow_objects SET wfo_app_date =SYSDATE, wfo_app_by =" + objApprovalParam.ApprovedBy + ", wfo_status = 1  where wfo_id = " + objApprovalParam.WorkFlowObjectId + "";
                objCon.Execute(strQry);
                if (objApprovalParam.IsMultipleRole == 1)
                {
                    strQry = "UPDATE wf_workflow_objects SET wfo_app_date =SYSDATE,wfo_status=1, wfo_app_by =" + objApprovalParam.ApprovedBy + ", wfo_user_comment='" + objApprovalParam.UserComments + "',wfo_auto_app_flag= 1 where wfo_prev_wfo_id = " + objApprovalParam.PrevWorkFlowId + " AND wfo_trans_id=" + objApprovalParam.RecordId + " and wfo_bo_id=" + objApprovalParam.BusinessObjectId + " AND wfo_next_stage_id=" + objApprovalParam.CurrStageId + " AND wfo_next_role_id !=" + objApprovalParam.CurrRoleId + " ";
                    objCon.Execute(strQry);
                }
            }
            if (objApprovalParam.NextStageRoleDetails.Count > 1)
            {
                objApprovalParam.IsMultipleRole = 1;
            }
            else
            {
                objApprovalParam.IsMultipleRole = 0;
            }

            for (int i = 0; i < objApprovalParam.NextStageRoleDetails.Count; i++)
            {

                NextRoleId = Convert.ToInt32(objApprovalParam.NextStageRoleDetails[i].Split('~')[0]);
                NextRoleType = Convert.ToString(objApprovalParam.NextStageRoleDetails[i].Split('~')[1]).Trim();
                NextLocationType = Convert.ToString(objApprovalParam.NextStageRoleDetails[i].Split('~')[2]).Trim().ToLower();
                //nextLocCodeSelected = Convert.ToInt32(objApprovalParam.NextStageRoleDetails[i].Split('~')[4]);

                if (nextLocCodeSelected != 0)
                {
                    NextLocCode = nextLocCodeSelected;
                }
                else
                {
                    NextLocCode = (from DataRow dr in objApprovalParam.dtLocationDetails.Rows
                                   select decimal.ToInt32((decimal)dr[NextLocationType])).FirstOrDefault();
                }
                //strQry = "SELECT 1 FROM mas_user  where us_loc_code=" + NextLocCode + " and us_rl_id=" + NextRoleId + " AND us_status=1"; //commented by pranjan
                //If user is not available for the particular role, it will take from incharge or role link up 
                //////////strQry = "SELECT  1 FROM mas_user  where us_loc_code=" + NextLocCode + " and us_rl_id=" + NextRoleId + " AND us_status=1 union all select 1 from hrms.tbl_incharge_om_linkup where ioml_inc_loc_code=" + NextLocCode + " AND ioml_role_id=" + NextRoleId + " and CURRENT_DATE BETWEEN ioml_charge_from_date and COALESCE( ioml_charge_to_date,CURRENT_DATE) union all select 1 from gen.mas_role_link_up join gen.mas_user on mrl_emp_id=us_emp_id where mrl_status=1 and mrl_role_id=" + NextRoleId + " and us_loc_code=" + NextLocCode + " and CURRENT_DATE BETWEEN mrl_effective_from_date and COALESCE(mrl_effetive_to_date,CURRENT_DATE)";
                ///
                strQry = "SELECT 1 FROM IEMS.MST_USER_ROLE where ROLE_ID = " + NextRoleId + "";
                UserAvailable = Convert.ToString(objCon.get_value(strQry));
                if (UserAvailable == "" || UserAvailable == "0")
                {
                    UserAvailable = "0";
                }
                if (UserAvailable == "1")
                {
                    blCheckUserAvailable = true;
                }
                //strQry = "INSERT INTO wf_workflow_objects(wfo_bo_id, wfo_trans_id, wfo_prev_wfo_id, wfo_month_id, wfo_mas_loccode,wfo_from_wfm_id,wfo_from_stage_id,wfo_from_user_type,wfo_from_role_id,wfo_from_action_id, ";
                //strQry += " wfo_ismultiple_role,wfo_next_wfm_id,wfo_next_stage_id,wfo_next_user_type,wfo_next_role_id,wfo_next_loccode,wfo_desc,wfo_cr_by,wfo_wfxml_id,wfo_trans_date,wfo_user_comment) Values ";
                //strQry += "(" + objApprovalParam.BusinessObjectId + "," + objApprovalParam.RecordId + "," + objApprovalParam.WorkFlowObjectId + "," + objApprovalParam.MonthId + "," + objApprovalParam.ResLocCode + "," + objApprovalParam.FromWorkFlowId + "," + objApprovalParam.CurrStageId + ",'" + objApprovalParam.CurrRoleType + "','" + objApprovalParam.CurrRoleId + "'," + objApprovalParam.ActionId + ",";
                //strQry += "" + objApprovalParam.IsMultipleRole + "," + objApprovalParam.ToWorkFlowId + "," + objApprovalParam.NextStageId + ",'" + NextRoleType + "'," + NextRoleId + "," + NextLocCode + ",'" + objApprovalParam.WorkflowDescription + "'," + objApprovalParam.ApprovedBy + "," + XmlDataId + ",CONVERT_TEXT_TO_DATE('" + objApprovalParam.TransactionDate + "'),'" + objApprovalParam.UserComments + "')";
                //objCon.Execute(strQry);
                //objCon=new CustOledbConnection()
                objCon.ArrInputType = new OracleDbType[23];
                objCon.proc_name = "SAVE_WF_OBJECT_DATA";
                objCon.dtInputParameter.Rows.Add("BusinessObjectId", objApprovalParam.BusinessObjectId, "INPUT");
                objCon.dtInputParameter.Rows.Add("RecordId", objApprovalParam.RecordId, "INPUT");
                objCon.dtInputParameter.Rows.Add("WorkFlowObjectId", objApprovalParam.WorkFlowObjectId, "INPUT");
                objCon.dtInputParameter.Rows.Add("MonthId", objApprovalParam.MonthId, "INPUT");
                objCon.dtInputParameter.Rows.Add("ResLocCode", objApprovalParam.ResLocCode, "INPUT");
                objCon.dtInputParameter.Rows.Add("FromWorkFlowId", objApprovalParam.FromWorkFlowId, "INPUT");
                objCon.dtInputParameter.Rows.Add("CurrStageId", objApprovalParam.CurrStageId, "INPUT");
                objCon.dtInputParameter.Rows.Add("CurrRoleType", objApprovalParam.CurrRoleType, "INPUT");
                objCon.dtInputParameter.Rows.Add("CurrRoleId", objApprovalParam.CurrRoleId, "INPUT");
                objCon.dtInputParameter.Rows.Add("ActionId", objApprovalParam.ActionId, "INPUT");
                objCon.dtInputParameter.Rows.Add("IsMultipleRole", objApprovalParam.IsMultipleRole, "INPUT");
                objCon.dtInputParameter.Rows.Add("ToWorkFlowId", objApprovalParam.ToWorkFlowId, "INPUT");
                objCon.dtInputParameter.Rows.Add("NextStageId", objApprovalParam.NextStageId, "INPUT");
                objCon.dtInputParameter.Rows.Add("NextRoleType", NextRoleType, "INPUT");
                objCon.dtInputParameter.Rows.Add("NextRoleId", NextRoleId, "INPUT");
                objCon.dtInputParameter.Rows.Add("NextLocCode", NextLocCode, "INPUT");
                objCon.dtInputParameter.Rows.Add("WorkflowDescription", objApprovalParam.WorkflowDescription, "INPUT");
                objCon.dtInputParameter.Rows.Add("ApprovedBy", objApprovalParam.ApprovedBy, "INPUT");
                objCon.dtInputParameter.Rows.Add("XmlDataId", XmlDataId, "INPUT");
                objCon.dtInputParameter.Rows.Add("TransactionDate", objApprovalParam.TransactionDate, "INPUT");
                objCon.dtInputParameter.Rows.Add("UserComments", objApprovalParam.UserComments, "INPUT");
                objCon.dtInputParameter.Rows.Add("approval", "NO", "INPUT");
                objCon.dtInputParameter.Rows.Add("outid", "", "OUTPUT");

                objCon.ArrInputType[0] = OracleDbType.Varchar2;
                objCon.ArrInputType[1] = OracleDbType.Varchar2;
                objCon.ArrInputType[2] = OracleDbType.Varchar2;
                objCon.ArrInputType[3] = OracleDbType.Varchar2;
                objCon.ArrInputType[4] = OracleDbType.Varchar2;
                objCon.ArrInputType[5] = OracleDbType.Varchar2;
                objCon.ArrInputType[6] = OracleDbType.Varchar2;
                objCon.ArrInputType[7] = OracleDbType.Varchar2;
                objCon.ArrInputType[8] = OracleDbType.Varchar2;
                objCon.ArrInputType[9] = OracleDbType.Varchar2;
                objCon.ArrInputType[10] = OracleDbType.Varchar2;
                objCon.ArrInputType[11] = OracleDbType.Varchar2;
                objCon.ArrInputType[12] = OracleDbType.Varchar2;
                objCon.ArrInputType[13] = OracleDbType.Varchar2;
                objCon.ArrInputType[14] = OracleDbType.Varchar2;
                objCon.ArrInputType[15] = OracleDbType.Varchar2;
                objCon.ArrInputType[16] = OracleDbType.Varchar2;
                objCon.ArrInputType[17] = OracleDbType.Varchar2;
                objCon.ArrInputType[18] = OracleDbType.Varchar2;
                objCon.ArrInputType[19] = OracleDbType.Varchar2;
                objCon.ArrInputType[20] = OracleDbType.Varchar2;
                objCon.ArrInputType[21] = OracleDbType.Varchar2;
                objCon.ArrInputType[22] = OracleDbType.Int32;
                string[] Arr = new string[2];

                Arr = objCon.Execute(objCon);

                lWorkFlowObjectId = Convert.ToInt32(Arr[0]);
                //lWorkFlowObjectId = Convert.ToInt32(objCon.get_value("SELECT WF_WORKFLOW_OBJECTS_SEQ.CURRVAL FROM DUAL"));
            }

            if (lWorkFlowObjectId != 0)
            {
                objApprovalParam.WorkFlowObjectId = lWorkFlowObjectId;
            }

            if (objApprovalParam.KeyParamName.Length > 0 && objApprovalParam.KeyParamValues.Length > 0)
            {

                string[] ArrKeyParamNames = KeyParamName.Split('~');
                string[] ArrKeyParamValues = KeyParamValues.Split('~');
                for (int j = 0; j < ArrKeyParamNames.Length; j++)
                {
                    strQry = "INSERT INTO wf_xml_parameters(xmlp_wfo_id, xmlp_key, xmlp_value,xmlp_record_id,xmlp_bo_id) values(" + objApprovalParam.WorkFlowObjectId + ",'" + ArrKeyParamNames[j] + "','" + ArrKeyParamValues[j] + "'," + objApprovalParam.RecordId + "," + objApprovalParam.BusinessObjectId + ")";
                    objCon.Execute(strQry);
                }

            }
            if (blCheckUserAvailable == false)
            {
                //objCon.CommitTransaction();    //commented by Pranjan 
                objApprovalParam.CurrRoleId = NextRoleId;
                objApprovalParam.WorkFlowObjectId = WorkFlowObjectId;
                objApprovalParam.CurrRoleType = NextRoleType;
                objApprovalParam.CurrStageId = NextStageId;
                objApprovalParam.NextStageRoleDetails = new List<string>();
                objApprovalParam.CurrRoleLocationType = NextLocationType;
                objApprovalParam.LocationCode = NextLocCode;
                objApprovalParam.StageType = "I";
                objApprovalParam.ActionId = objApprovalParam.ActionDetails(objApprovalParam);
                if (objApprovalParam.ActionId > 0)
                {
                    objApprovalParam = FetchWorkFlowDetails(objApprovalParam);
                    if (objApprovalParam.Status == 1)
                    {
                        //objCon.BeginTransaction();                    //commented by Pranjan 
                        if (objApprovalParam.IsFinalStage == true)
                        {
                            SaveOrUpdateFinalStage(objApprovalParam, objCon);
                        }
                        else
                        {
                            SaveOrUpdateWorkFlowDetails(objApprovalParam, objCon);
                        }
                    }
                    else
                    {
                        objApprovalParam.Status = 0;
                        objApprovalParam.Message = "For the workflow defined the Location is not available";
                        return objApprovalParam;
                    }
                }
            }

            //if (objApprovalParam.WorkFlowObjectId != 0)
            //{

            //    Notify_with_workflowdata(objApprovalParam.WorkFlowObjectId, objApprovalParam.CreatedBy, objCon);

            //}


            objApprovalParam.Status = 1;
            //}
            //catch (Exception ex)
            //{
            //}
            return objApprovalParam;

        }
        public int ActionDetails(ClsApprovalStages objApprovalParam)
        {
            try
            {

                CustOledbConnection objCon = ConnectionString.GetWFConnectionString();
                objCon.proc_name = "fetch_actiondetails";
                DataTable dtActionDetails = new DataTable();
                objCon.dtInputParameter.Rows.Add("role_id", objApprovalParam.CurrRoleId, "INPUT");
                objCon.dtInputParameter.Rows.Add("stage_id", objApprovalParam.NextStageId, "INPUT");
                objCon.dtInputParameter.Rows.Add("stage_type", "I", "INPUT");
                objCon.dtInputParameter.Rows.Add("form_code", objApprovalParam.FormCode, "INPUT");
                objCon.dtInputParameter.Rows.Add("role_user_type", objApprovalParam.CurrRoleType, "INPUT");
                objCon.dtInputParameter.Rows.Add("proc_output", "", "OUTPUT");
                objCon.ArrInputType[0] = OracleDbType.Int32;
                objCon.ArrInputType[1] = OracleDbType.Int32;
                objCon.ArrInputType[2] = OracleDbType.Varchar2;
                objCon.ArrInputType[3] = OracleDbType.Varchar2;
                objCon.ArrInputType[5] = OracleDbType.Varchar2;
                objCon.ArrInputType[4] = OracleDbType.Char;
                dtActionDetails = objCon.FetchDataTable(objCon);
                DataView dv = dtActionDetails.DefaultView;
                dv.RowFilter = "out_action_name LIKE  '%APPROVE%'";
                dtActionDetails = dv.ToTable();
                if (dtActionDetails.Rows.Count > 0)
                {
                    return Convert.ToInt32(dtActionDetails.Rows[0]["out_action_id"]);
                }
                else
                {
                    return 0;
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public string[] Notify_with_workflowdata(
          int wf_object_id,
          int CreatedBy,
          CustOledbConnection objCon)
        {
            string[] strArray = new string[3];
            try
            {
                objCon.proc_name = "proc_notify";
                objCon.dtInputParameter.Rows.Add("p_wf_object_id", wf_object_id, "INPUT");
                objCon.dtInputParameter.Rows.Add("p_crby", CreatedBy, "INPUT");
                objCon.dtInputParameter.Rows.Add("p_rettableid", "", "OUTPUT");
                objCon.dtInputParameter.Rows.Add("p_retoperation", "", "OUTPUT");
                objCon.dtInputParameter.Rows.Add("p_retmsg", "", "OUTPUT");
                strArray = objCon.Execute(objCon);
            }
            catch (Exception ex)
            {

            }
            return strArray;
        }


        public ClsApprovalStages SaveOrUpdateFinalStage(ClsApprovalStages objApprovalParam, CustOledbConnection objCon)
        {
            string strQry = "";

            try
            {
                string XmlDataId = "0";
                if (objApprovalParam.WorkFlowData.Length > 0)
                {
                    strQry = "INSERT INTO wf_xml_data (wfxml_data,wfxml_condn_parameter_data,wfxml_record_id,wfxml_bo_id)VALUES ('" + objApprovalParam.WorkFlowData + "','" + objApprovalParam.ConditionXML + "'," + objApprovalParam.PrevRecordId + "," + objApprovalParam.BusinessObjectId + ")";
                    objCon.Execute(strQry);
                    XmlDataId = objCon.get_value("SELECT WF_XML_DATA_WFXML_ID_SEQ.CURRVAL FROM DUAL");
                }

                if (objApprovalParam.WorkFlowObjectId != 0)
                {
                    //strQry = "UPDATE wf_workflow_objects SET wfo_app_date =now(), wfo_app_by =" + objApprovalParam.ApprovedBy + ", wfo_status = 1,wfo_user_comment='" + objApprovalParam.UserComments + "' where wfo_id = " + objApprovalParam.WorkFlowObjectId + ""
                    strQry = "UPDATE wf_workflow_objects SET wfo_app_date =SYSDATE, wfo_app_by =" + objApprovalParam.ApprovedBy + ", wfo_status = 1 where wfo_id = " + objApprovalParam.WorkFlowObjectId + "";
                    objCon.Execute(strQry);
                    if (objApprovalParam.IsMultipleRole == 1)
                    {
                        strQry = "UPDATE wf_workflow_objects SET wfo_app_date =SYSDATE,wfo_status=1, wfo_app_by =" + objApprovalParam.ApprovedBy + ", wfo_user_comment='" + objApprovalParam.UserComments + "',wfo_auto_app_flag= 1 where wfo_prev_wfo_id = " + objApprovalParam.WorkFlowObjectId + "AND wfo_from_stage_id=" + objApprovalParam.CurrStageId + " AND wfo_from_role_id !=" + objApprovalParam.CurrRoleId + "";
                        objCon.Execute(strQry);
                    }
                }

                // if there is no next stage & final stage is a create stage .
                if (Convert.ToString(objApprovalParam.TransactionDate) == null || Convert.ToString(objApprovalParam.TransactionDate) == "")
                {
                    objApprovalParam.TransactionDate = DateTime.Now.ToString("yyyy-MM-dd");
                }
                if (objApprovalParam.ResLocCode == 0)
                {
                    objApprovalParam.ResLocCode = objApprovalParam.LocationCode;
                }
                if (objApprovalParam.PrevRecordId == 0)
                {
                    objApprovalParam.PrevRecordId = objApprovalParam.RecordId;
                }
                //CONVERT_TEXT_TO_DATE('" + objApprovalParam.TransactionDate + "')

                //strQry = "INSERT INTO wf_workflow_objects(wfo_bo_id, wfo_trans_id, wfo_prev_wfo_id, wfo_month_id, wfo_mas_loccode,wfo_from_wfm_id,wfo_from_stage_id,wfo_from_user_type,wfo_from_role_id,wfo_from_action_id, ";
                //strQry += " wfo_ismultiple_role,wfo_next_wfm_id,wfo_next_stage_id,wfo_next_user_type,wfo_next_role_id,wfo_next_loccode,wfo_desc,wfo_cr_by,wfo_wfxml_id,wfo_trans_date,wfo_status,wfo_app_by,wfo_user_comment) Values ";
                //strQry += "(" + objApprovalParam.BusinessObjectId + "," + objApprovalParam.PrevRecordId + "," + objApprovalParam.WorkFlowObjectId + "," + objApprovalParam.MonthId + "," + objApprovalParam.ResLocCode + "," + objApprovalParam.FromWorkFlowId + "," + objApprovalParam.CurrStageId + ",'" + objApprovalParam.CurrRoleType + "','" + objApprovalParam.CurrRoleId + "'," + objApprovalParam.ActionId + ",";
                //strQry += "0," + objApprovalParam.ToWorkFlowId + ",0,'R',0,0,'" + objApprovalParam.WorkflowDescription + "'," + objApprovalParam.ApprovedBy + "," + XmlDataId + ",CONVERT_TEXT_TO_DATE('" + objApprovalParam.TransactionDate + "'),1," + objApprovalParam.ApprovedBy + ",'" + objApprovalParam.UserComments + "')";
                //objCon.Execute(strQry);

                objCon.ArrInputType = new OracleDbType[23];
                objCon.proc_name = "SAVE_WF_OBJECT_DATA";
                objCon.dtInputParameter.Rows.Add("BusinessObjectId", objApprovalParam.BusinessObjectId, "INPUT");
                objCon.dtInputParameter.Rows.Add("RecordId", objApprovalParam.PrevRecordId, "INPUT");
                objCon.dtInputParameter.Rows.Add("WorkFlowObjectId", objApprovalParam.WorkFlowObjectId, "INPUT");
                objCon.dtInputParameter.Rows.Add("MonthId", objApprovalParam.MonthId, "INPUT");
                objCon.dtInputParameter.Rows.Add("ResLocCode", objApprovalParam.ResLocCode, "INPUT");
                objCon.dtInputParameter.Rows.Add("FromWorkFlowId", objApprovalParam.FromWorkFlowId, "INPUT");
                objCon.dtInputParameter.Rows.Add("CurrStageId", objApprovalParam.CurrStageId, "INPUT");
                objCon.dtInputParameter.Rows.Add("CurrRoleType", objApprovalParam.CurrRoleType, "INPUT");
                objCon.dtInputParameter.Rows.Add("CurrRoleId", objApprovalParam.CurrRoleId, "INPUT");
                objCon.dtInputParameter.Rows.Add("ActionId", objApprovalParam.ActionId, "INPUT");
                objCon.dtInputParameter.Rows.Add("IsMultipleRole", "0", "INPUT");
                objCon.dtInputParameter.Rows.Add("ToWorkFlowId", objApprovalParam.ToWorkFlowId, "INPUT");
                objCon.dtInputParameter.Rows.Add("NextStageId", "0", "INPUT");
                objCon.dtInputParameter.Rows.Add("NextRoleType", "R", "INPUT");
                objCon.dtInputParameter.Rows.Add("NextRoleId", "0", "INPUT");
                objCon.dtInputParameter.Rows.Add("NextLocCode", "0", "INPUT");
                objCon.dtInputParameter.Rows.Add("WorkflowDescription", objApprovalParam.WorkflowDescription, "INPUT");
                objCon.dtInputParameter.Rows.Add("ApprovedBy", objApprovalParam.ApprovedBy, "INPUT");
                objCon.dtInputParameter.Rows.Add("XmlDataId", XmlDataId, "INPUT");
                objCon.dtInputParameter.Rows.Add("TransactionDate", objApprovalParam.TransactionDate, "INPUT");
                objCon.dtInputParameter.Rows.Add("UserComments", "1", "INPUT");
                objCon.dtInputParameter.Rows.Add("approval", "YES", "INPUT");
                objCon.dtInputParameter.Rows.Add("outid", "", "OUTPUT");

                objCon.ArrInputType[0] = OracleDbType.Varchar2;
                objCon.ArrInputType[1] = OracleDbType.Varchar2;
                objCon.ArrInputType[2] = OracleDbType.Varchar2;
                objCon.ArrInputType[3] = OracleDbType.Varchar2;
                objCon.ArrInputType[4] = OracleDbType.Varchar2;
                objCon.ArrInputType[5] = OracleDbType.Varchar2;
                objCon.ArrInputType[6] = OracleDbType.Varchar2;
                objCon.ArrInputType[7] = OracleDbType.Varchar2;
                objCon.ArrInputType[8] = OracleDbType.Varchar2;
                objCon.ArrInputType[9] = OracleDbType.Varchar2;
                objCon.ArrInputType[10] = OracleDbType.Varchar2;
                objCon.ArrInputType[11] = OracleDbType.Varchar2;
                objCon.ArrInputType[12] = OracleDbType.Varchar2;
                objCon.ArrInputType[13] = OracleDbType.Varchar2;
                objCon.ArrInputType[14] = OracleDbType.Varchar2;
                objCon.ArrInputType[15] = OracleDbType.Varchar2;
                objCon.ArrInputType[16] = OracleDbType.Varchar2;
                objCon.ArrInputType[17] = OracleDbType.Varchar2;
                objCon.ArrInputType[18] = OracleDbType.Varchar2;
                objCon.ArrInputType[19] = OracleDbType.Varchar2;
                objCon.ArrInputType[20] = OracleDbType.Varchar2;
                objCon.ArrInputType[21] = OracleDbType.Varchar2;
                objCon.ArrInputType[22] = OracleDbType.Int32;
                string[] Arr = new string[2];

                Arr = objCon.Execute(objCon);

                objApprovalParam.WorkFlowObjectId = Convert.ToInt32(Arr[0]);

                //objApprovalParam.WorkFlowObjectId = Convert.ToInt32(objCon.get_value("SELECT WF_WORKFLOW_OBJECTS_SEQ.CURRVAL FROM DUAL"));

                if (objApprovalParam.KeyParamName.Length > 0 && objApprovalParam.KeyParamValues.Length > 0)
                {
                    string[] ArrKeyParamNames = KeyParamName.Split('~');
                    string[] ArrKeyParamValues = KeyParamValues.Split('~');
                    for (int j = 0; j < ArrKeyParamNames.Length; j++)
                    {
                        strQry = "INSERT INTO wf_xml_parameters(xmlp_wfo_id, xmlp_key, xmlp_value,xmlp_record_id,xmlp_bo_id) values(" + objApprovalParam.WorkFlowObjectId + ",'" + ArrKeyParamNames[j] + "','" + ArrKeyParamValues[j] + "'," + objApprovalParam.PrevRecordId + "," + objApprovalParam.BusinessObjectId + ")";
                        objCon.Execute(strQry);
                    }

                }

                if (objApprovalParam.RecordId > 0 && objApprovalParam.PrevRecordId != 0)
                {
                    strQry = "UPDATE wf_workflow_objects SET wfo_trans_id=" + objApprovalParam.RecordId + " where wfo_bo_id= " + objApprovalParam.BusinessObjectId + " and wfo_trans_id=" + objApprovalParam.PrevRecordId + "";
                    objCon.Execute(strQry);

                    strQry = "UPDATE wf_xml_parameters set xmlp_record_id=" + objApprovalParam.RecordId + " where xmlp_record_id=" + objApprovalParam.PrevRecordId + " and  xmlp_bo_id=" + objApprovalParam.BusinessObjectId + "";
                    objCon.Execute(strQry);

                    strQry = "UPDATE wf_xml_data set wfxml_record_id=" + objApprovalParam.RecordId + " where wfxml_record_id=" + objApprovalParam.PrevRecordId + " and  wfxml_bo_id=" + objApprovalParam.BusinessObjectId + "";
                    objCon.Execute(strQry);

                    //strQry = "update trans_partial_view_template set tpv_record_id =" + objApprovalParam.RecordId + " where tpv_record_id =" +   objApprovalParam.PrevRecordId + " and tpv_bo_id =" + objApprovalParam.BusinessObjectId + " ";        //Need To Check And Refactor
                    //objCon.Execute(strQry);
                }

                if (objApprovalParam.WorkFlowObjectId != 0)
                {

                    //Notify_with_workflowdata(objApprovalParam.WorkFlowObjectId, objApprovalParam.CreatedBy, objCon);      ////Need To Check And Refactor

                }

                objApprovalParam.Status = 1;
            }
            catch (Exception ex)
            {
            }
            return objApprovalParam;

        }

        public ClsApprovalStages RejectWorkflow(ClsApprovalStages objApprovalPram)
        {
            try
            {
                CustOledbConnection objCon = ConnectionString.GetWFConnectionString();
                objCon.proc_name = "fetch_workflow_rejectdetails";                               //new sp
                objCon.dtInputParameter.Rows.Add("P_WORKFLOWOBJ_ID", objApprovalPram.WorkFlowObjectId, "INPUT");
                objCon.dtInputParameter.Rows.Add("PROC_OUTPUT", "", "OUTPUT");
                objCon.ArrInputType[0] = OracleDbType.Varchar2;
                objCon.ArrInputType[1] = OracleDbType.RefCursor;
                DataTable dtWorkflowDetails = objCon.FetchDataTable(objCon);
                if (dtWorkflowDetails.Rows.Count > 0)
                {
                    objApprovalPram.RecordId = Convert.ToInt32(dtWorkflowDetails.Rows[0]["t_trans_id"]);
                    objApprovalPram.ResLocCode = Convert.ToInt32(dtWorkflowDetails.Rows[0]["t_loc_code"]);
                    objApprovalPram.WorkflowDescription = Convert.ToString(dtWorkflowDetails.Rows[0]["t_desc"]);
                    objApprovalPram.PrevWorkFlowId = 0;
                    objApprovalPram.IsMultipleRole = Convert.ToInt32(dtWorkflowDetails.Rows[0]["t_is_multiple_role"]);
                    objApprovalPram.CurrRoleId = objApprovalPram.CurrRoleId;
                    objApprovalPram.CurrRoleType = objApprovalPram.CurrRoleType;
                    objApprovalPram.TransactionDate = Convert.ToString(dtWorkflowDetails.Rows[0]["t_trans_date"]);
                    objApprovalPram.PrevRecordId = Convert.ToInt32(dtWorkflowDetails.Rows[0]["t_trans_id"]);
                    objApprovalPram.BusinessObjectName = Convert.ToString(dtWorkflowDetails.Rows[0]["t_bo_name"]);

                    objApprovalPram.FromWorkFlowId = Convert.ToInt32(dtWorkflowDetails.Rows[0]["t_wf_from_workflow_id"]);


                    objApprovalPram.BusinessObjectId = Convert.ToInt32(dtWorkflowDetails.Rows[0]["t_bo_obj_id"]);

                    int NextRoleId = Convert.ToInt16(dtWorkflowDetails.Rows[0]["t_next_role_id"]);
                    string NextRoleType = Convert.ToString(dtWorkflowDetails.Rows[0]["t_next_role_user_type"]);
                    string NextLocType = Convert.ToString(dtWorkflowDetails.Rows[0]["t_next_loc_type"]);
                    objApprovalPram.NextStageId = Convert.ToInt32(dtWorkflowDetails.Rows[0]["t_next_stage_id"]);
                    objApprovalPram.ToWorkFlowId = Convert.ToInt32(dtWorkflowDetails.Rows[0]["t_next_workflow_id"]);
                    objApprovalPram.NextStageRoleDetails.Add(NextRoleId + "~" + NextRoleType + "~" + NextLocType + "~" + "I");

                    string strQry = "SELECT * FROM view_location_details where " + NextLocType + " = " + objApprovalPram.ResLocCode + "AND ROWNUM<=1";
                    objApprovalPram.dtLocationDetails = objCon.getDataTable(strQry);
                    objApprovalPram.WorkFlowData = GenerateWorkFlowXMLData(objApprovalPram);


                    objApprovalPram.Status = 1;
                    objApprovalPram.Message = "Success";
                }
                else
                {
                    objApprovalPram.Status = 0;
                    objApprovalPram.Message = "No Records found to Reject";
                    return objApprovalPram;

                }


            }
            catch (Exception ex)
            {
            }
            return objApprovalPram;
        }

        public ClsApprovalStages UpdateCancelDetails(ClsApprovalStages objApprovalPram)
        {
            try
            {
                if (objApprovalPram.WorkFlowObjectId > 0)
                {
                    CustOledbConnection objCon = ConnectionString.GetWFConnectionString();

                    string strQry_get_bo_id = "SELECT wfo_bo_id FROM wf_workflow_objects where wfo_id=" + objApprovalPram.WorkFlowObjectId;
                    string bo_id = Convert.ToString(objCon.get_value(strQry_get_bo_id));

                    string strQry_get_trans_id = "SELECT wfo_trans_id FROM wf_workflow_objects where wfo_id=" + objApprovalPram.WorkFlowObjectId;
                    string trans_id = Convert.ToString(objCon.get_value(strQry_get_trans_id));




                    string sQry_update_prev_wfo_id = " UPDATE wf_workflow_objects set wfo_status = " + (objApprovalPram.WorkflowActionType == "C" ? -1 : 2) + ", wfo_app_by =" + objApprovalPram.ApprovedBy + ", wfo_app_date = SYSDATE where wfo_trans_id ='" + trans_id + "' and wfo_bo_id ='" + bo_id + "' and wfo_prev_wfo_id = '" + 0 + "'";
                    objCon.Execute(sQry_update_prev_wfo_id);




                    string sQry = " UPDATE wf_workflow_objects set wfo_status =" + (objApprovalPram.WorkflowActionType == "C" ? -1 : 2) + ", wfo_app_by =" + objApprovalPram.ApprovedBy + ", wfo_app_date = SYSDATE where wfo_id ='" + objApprovalPram.WorkFlowObjectId + "'";
                    objCon.Execute(sQry);
                    objApprovalPram.Status = 1;
                    objApprovalPram.Message = "Canceled Successfully";
                    CustOledbConnection ObjConForIEMS = ConnectionString.GetConnectionString();
                    ObjConForIEMS.proc_name = "UPDATE_REJECT_STATUS";                               //new sp
                    ObjConForIEMS.dtInputParameter.Rows.Add("TRANS_ID", objApprovalPram.RecordId, "INPUT");
                    ObjConForIEMS.dtInputParameter.Rows.Add("FORMCODE", objApprovalPram.FormCode, "INPUT");
                    ObjConForIEMS.ArrInputType[0] = OracleDbType.Int32;
                    ObjConForIEMS.ArrInputType[1] = OracleDbType.Varchar2;
                    ObjConForIEMS.Execute(ObjConForIEMS);
                    objApprovalPram.Status = 1;
                    objApprovalPram.Message = "Transaction Sucessfully Rejected.";

                }
                else
                {
                    objApprovalPram.Status = 0;
                    objApprovalPram.Message = "Please provide the workflow object id";
                }
                return objApprovalPram;

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public int UpdateToMainTable(ClsApprovalStages objApprovalParam, CustOledbConnection objCon)
        {
            try
            {
                int RecordIdVal = 0;
                int TransactionId = 0;

                objApprovalParam.QueryParam = objApprovalParam.QueryParam.OrderBy(m => m.SequenceExecution).ToList();
                objApprovalParam.QueryValue = objApprovalParam.QueryValue.OrderBy(m => m.SequenceExecution).ToList();

                if (objApprovalParam.QueryParam.Count > 0)
                {
                    for (int i = 0; i < objApprovalParam.QueryParam.Count; i++)
                    {

                        RecordIdVal = Convert.ToInt32(objCon.get_value(objApprovalParam.QueryParam[i].Value));
                        string ParamKey = objApprovalParam.QueryParam[i].Key;

                        foreach (KeyValue objKeyValue in objApprovalParam.QueryValue)
                        {
                            objKeyValue.Value = objKeyValue.Value.Replace("{" + i + "}", RecordIdVal.ToString());
                        }

                        List<KeyValue> lstQueryValues = new List<KeyValue>();
                        lstQueryValues = objApprovalParam.QueryValue.Where(x => x.Key == ParamKey).ToList();
                        for (int j = 0; j < lstQueryValues.Count(); j++)
                        {
                            objCon.Execute(lstQueryValues[j].Value.Replace("''", "'"));
                        }
                        if (TransactionId == 0)
                        {
                            TransactionId = RecordIdVal;
                        }
                    }

                }
                else
                {
                    // direct query execute
                    // return the same record id that has been passed
                }
                return TransactionId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}








////////////woRKING WITH LOCCODE