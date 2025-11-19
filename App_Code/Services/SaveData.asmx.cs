using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.Services;
using System.Web.Script.Services;

using System.Data.SqlClient;

namespace WebApplication2
{
    /// <summary>
    /// Summary description for SaveData
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    public class SaveData : System.Web.Services.WebService
    {
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string Save(List<DataField> crmfields)
        {
            string result = "Fail";
            try
            {
                SqlConnection con = new SqlConnection();

                string actiontype = crmfields[0].Value;
                string tablename = crmfields[1].Value;
                string dbkey = crmfields[2].Value;

                con.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings[dbkey].ConnectionString;
                con.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.Text;
                cmd.Connection = con;
                if (actiontype == "insert")
                {
                    string strfield = "(callid,clientid,dialedphone,callstarttime,callendtime,callbackdatetime,agentid,disposition,comment";
                    string strval = ") values(@CallId,@ClientID,@DialedPhone,@CallStartTime,@CallEndTime,@CallBackDateTime,@AgentID,@Disposition,@Comment";

                    cmd.Parameters.AddWithValue("@CallId", crmfields[3].Value);
                    cmd.Parameters.AddWithValue("@ClientID", crmfields[4].Value);
                    cmd.Parameters.AddWithValue("@DialedPhone", crmfields[5].Value);
                    cmd.Parameters.AddWithValue("@CallStartTime", crmfields[6].Value);
                    cmd.Parameters.AddWithValue("@CallEndTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@CallBackDateTime", crmfields[7].Value);
                    cmd.Parameters.AddWithValue("@AgentID", crmfields[8].Value);
                    cmd.Parameters.AddWithValue("@Disposition", crmfields[9].Value);
                    cmd.Parameters.AddWithValue("@Comment", crmfields[10].Value);
                    //cmd.Parameters.AddWithValue("@CallNumber", crmfields[11].Value);

                    for (int i = 11; i < crmfields.Count; i++)
                    {
                        DataField field = crmfields[i];
                        strfield += "," + field.Name;
                        strval += ",@"+field.Name;
                        cmd.Parameters.AddWithValue("@" + field.Name, field.Value);
                    }

                    cmd.CommandText = "INSERT INTO " + tablename + strfield + strval + ")";
                }
                else
                {
                    cmd.CommandText = "UPDATE TOP(1) " + tablename + " SET clientid=" + crmfields[3].Value;
                    for (int i = 4; i < crmfields.Count; i++)
                    {
                        DataField field = crmfields[i];
                        cmd.CommandText += "," + field.Name + "=@" + field.Name;
                        cmd.Parameters.AddWithValue("@" + field.Name, field.Value);
                    }
                    cmd.CommandText += " WHERE clientid=" + crmfields[3].Value;

                }

                int count = cmd.ExecuteNonQuery();
                if (count == 1)
                    result = "Success";
                con.Close();
            }
            catch (SqlException ex)
            {
                result = ex.Message;
            }
            return result;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public List<DataField> Lookup(List<DataField> filters)
        {
            System.Collections.Generic.List<DataField> data = new List<DataField>();
            try
            {
                SqlConnection con = new SqlConnection();
                con.ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["CRM"].ConnectionString;
                con.Open();
                DataTable dtLookup = new DataTable("Lookup");
                string strsql = "";
                if (filters[0].Value == "DISPOSITIONS")
                {
                    strsql = "SELECT servdisp_disp_desc as lookup_value,servdisp_disp_code+'|'+servdisp_is_callback as lookup_code " +
                                  "FROM crm_service_dispositions " +
                                  "WHERE servdisp_enabled='Y' AND servdisp_service_id=" + filters[2].Value + " ";
                    if (filters[1].Value.Length > 0)
                        strsql += "AND servdisp_group_name='" + filters[1].Value + "' ";
                    strsql += "ORDER BY servdisp_disp_desc";
                }
                else
                {
                    strsql = "SELECT lookup_value,lookup_code " +
                                  "FROM crm_lookups " +
                                  "WHERE lookup_name='" + filters[0].Value + "' " +
                                  "AND isnull(lookup_value2,'')='" + filters[1].Value + "' " +
                                  "ORDER BY lookup_value";
                }
                SqlDataAdapter ad = new SqlDataAdapter(strsql, con);
                ad.Fill(dtLookup);
                foreach (DataRow row in dtLookup.Rows)
                {
                    data.Add(new DataField() { Name = row["lookup_value"].ToString(), Value = row["lookup_code"].ToString() });
                }
                con.Close();
            }
            catch (SqlException ex)
            {
                string aa = ex.Message;
            }
            return data;
        }


    }
    public class DataField
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
