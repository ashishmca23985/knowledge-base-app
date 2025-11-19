using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using System.Data.Odbc;

/// <summary>
/// Summary description for ReportWS
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class ReportWS : System.Web.Services.WebService
{
    string strTemp = string.Empty;
    SqlCommand m_CommandODBC;
    public ReportWS()
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    #region Loading Lookup
    [WebMethod]
    public DataSet LoadLookupValueType(string process)
    {
        //DataBase_New m_Connection = new DataBase_New();
        DataBase_New m_Connection = new DataBase_New();
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();

        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = "SELECT DISTINCT lookup_name,process from crm_lookups where process = '"+ process + "'";

            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapter.Fill(m_DataSet);
            m_DataSet.Tables[0].TableName = "LookupType";

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }
        finally
        {
            m_Connection.CloseDB();
        }
        m_DataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return m_DataSet;
    }
    #endregion


    #region Service DB Key
    [WebMethod]
    public string ServiceDBKey(int nServiceId)
    {
        DataBase_New m_Connection = new DataBase_New();
        string servicedbkey = "CRMDB";
        DataSet m_DataSet = new DataSet();

        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = "select service_db_key from crm_services where service_id=" + nServiceId;

            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapter.Fill(m_DataSet);

            if (m_DataSet.Tables[0].Rows.Count > 0)
            {
                if (m_DataSet.Tables[0].Rows[0]["service_db_key"].ToString().Length > 0)
                    servicedbkey = m_DataSet.Tables[0].Rows[0]["service_db_key"].ToString();
            }
        }
        catch (Exception ex)
        {

        }
        finally
        {
            m_Connection.CloseDB();
        }

        return servicedbkey;
    }
    #endregion

    #region Write DataBase_New Key
    [WebMethod]
    public string ServiceWriteDBKey(int nServiceId)
    {
        DataBase_New m_Connection = new DataBase_New();
        string writeservicedbkey = "CRMDB";
        DataSet m_DataSet = new DataSet();

        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = "select service_write_db_key from crm_services where service_id=" + nServiceId;

            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapter.Fill(m_DataSet);

            if (m_DataSet.Tables[0].Rows.Count > 0)
            {
                if (m_DataSet.Tables[0].Rows[0]["service_write_db_key"].ToString().Length > 0)
                    writeservicedbkey = m_DataSet.Tables[0].Rows[0]["service_write_db_key"].ToString();
            }
        }
        catch (Exception ex)
        {

        }
        finally
        {
            m_Connection.CloseDB();
        }

        return writeservicedbkey;
    }
    #endregion

    #region Service Table Name
    [WebMethod]
    public DataSet ServiceTableName(int nServiceId)
    {
        DataBase_New m_Connection = new DataBase_New();
        DataSet m_DataSet = new DataSet();

        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = "select service_datatable_name,service_writetable_name from crm_services where service_id=" + nServiceId;

            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapter.Fill(m_DataSet);
        }
        catch (Exception ex)
        {

        }
        finally
        {
            m_Connection.CloseDB();
        }


        return m_DataSet;
    }
    #endregion

    #region Load Lookup Values
    [WebMethod]
    public DataSet LoadLookupValues(string FAQsProcess, string Type)
    {
        DataBase_New m_Connection = new DataBase_New();
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        DataTable m_DataTable = new DataTable("GeneralType");

        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = "select lookup_id, lookup_name, lookup_value,lookup_value2,lookup_code,process from crm_lookups where lookup_name='" + Type + "' and process= '"+ FAQsProcess + "'";
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapter.Fill(m_DataTable);
            m_DataSet.Tables.Add(m_DataTable);

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }
        finally
        {
            m_Connection.CloseDB();
        }
        m_DataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return m_DataSet;
    }
    #endregion

    #region Update or Insert the Lookup values
    [WebMethod]
    public DataSet InsertUpdateForLookup(int id, string strName, string strHeading, string strGrpName, string strHeadingDis, string strUser, string strMode,string strProcess)


    {
        DataBase_New m_Connection = new DataBase_New();
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        SqlDataAdapter m_DataAdapterODBC;
        m_Connection.OpenDB("CRM");
        try
        {
            string strTemp = "";
            if (strMode == "Insert")
                strTemp = "Select Count(*) as count from crm_lookups " +
                                   " where lookup_name = '" + strName + "'" +
                                   " AND lookup_code = '" + strHeading + "'" +
                                   " And lookup_value='" + strHeadingDis + "'" +
                                    " And process='" + strProcess + "'";

            else
                
            {
                strTemp = "Select Count(*) as count from crm_lookups " +
                    " where lookup_id <> " + id +
                    " AND lookup_name = '" + strName + "'" +
                    " AND lookup_code = '" + strHeading + "'" +
                    " AND process = '" + strProcess + "'" +
                    " And lookup_value='" + strHeadingDis + "'";
            }
            m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
            m_DataAdapterODBC = new SqlDataAdapter(m_CommandODBC);
            DataTable dtTable = new DataTable("Count");
            m_DataAdapterODBC.Fill(dtTable);
            int nName = Convert.ToInt32(dtTable.Rows[0][0]);


            if (nName > 0) // checking the existence the record
            {
                nResultCode = -1;
                strResult = "FAQs Value already exist in this type!";
                m_DataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
                return m_DataSet;
            }
            if (strMode == "Insert") // for inserting the record
            {

                strTemp = "INSERT into crm_lookups(lookup_value, lookup_value2, lookup_code,lookup_name,created_by,process)" +
                          " Values (@value,@value2,@code,@name,@user,@process)";

                m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
                m_CommandODBC.Parameters.AddWithValue("@value", strHeadingDis); 
                m_CommandODBC.Parameters.AddWithValue("@value2",strName);
                m_CommandODBC.Parameters.AddWithValue("@code",strHeading);
                m_CommandODBC.Parameters.AddWithValue("@name",strName);
                m_CommandODBC.Parameters.AddWithValue("@user",strUser);
                m_CommandODBC.Parameters.AddWithValue("@process", strProcess);
                //m_CommandODBC.Parameters.AddWithValue("@value", SqlDbType.VarChar).Value = strHeadingDis;
                //m_CommandODBC.Parameters.Add("@value2", SqlDbType.VarChar).Value = strName;
                //m_CommandODBC.Parameters.Add("@code", SqlDbType.VarChar).Value = strHeading;
                //m_CommandODBC.Parameters.Add("@name", SqlDbType.VarChar).Value = strName;
                //m_CommandODBC.Parameters.Add("@user", SqlDbType.VarChar).Value = strUser;
            }

            else  // for updating the record
            {
                strTemp = " Update crm_lookups set " +
                    " lookup_value=@value," +
                    " lookup_value2=@value2," +
                    " lookup_code=@code," +
                      "process=@process," +
                    " modified_by=@user," +
                    " modified_date=getdate()" +
                    " where lookup_id=@Id";


                m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
                m_CommandODBC.Parameters.AddWithValue("@value",strHeadingDis);
                m_CommandODBC.Parameters.AddWithValue("@value2", strName);
                m_CommandODBC.Parameters.AddWithValue("@code",strHeading);
                m_CommandODBC.Parameters.AddWithValue("@name",strName);
                m_CommandODBC.Parameters.AddWithValue("@user",strUser);
                m_CommandODBC.Parameters.AddWithValue("@Id",id);
                m_CommandODBC.Parameters.AddWithValue("@process", strProcess);

                //m_CommandODBC.Parameters.Add("@value", SqlDbType.VarChar).Value = strHeadingDis;
                //m_CommandODBC.Parameters.Add("@value2", SqlDbType.VarChar).Value = strName;
                //m_CommandODBC.Parameters.Add("@code", SqlDbType.VarChar).Value = strHeading;
                //m_CommandODBC.Parameters.Add("@name", SqlDbType.VarChar).Value = strName;
                //m_CommandODBC.Parameters.Add("@user", SqlDbType.VarChar).Value = strUser;
                //m_CommandODBC.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            }
            m_CommandODBC.ExecuteNonQuery();

            if (strMode == "Insert")
            {
                nResultCode = 0;
                strResult = "FAQs Added successfully!";
                m_DataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
                return m_DataSet;
            }
            nResultCode = 0;
            strResult = "FAQs Updated successfully!";
            m_DataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
            return m_DataSet;
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }
        finally
        {
            m_Connection.CloseDB();
        }
        m_DataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return m_DataSet;
    }
    #endregion

    #region Update or Insert Lookupgroup
    [WebMethod]
    public DataSet InsertUpdateForLookupgroup(string strName, string strOld, string strValue, string strValue2, string strCode, string strUser, string strMode,string strProcess)
    {
        DataBase_New m_Connection = new DataBase_New();
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        SqlDataAdapter m_DataAdapterODBC;
        m_Connection.OpenDB("CRM");
        try
        {

            string strTemp = "Select Count(*) as count from crm_lookups ";
            if (strMode == "Insert")
            {
                strTemp += " where lookup_name = '" + strName + "' and process='" + strProcess + "'";

            }
            else
            {
                strTemp += " where lookup_name = '" + strName + "'" +
                    " AND lookup_name <> '" + strOld + "'and process='" + strProcess + "'";
            }

            m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
            m_DataAdapterODBC = new SqlDataAdapter(m_CommandODBC);
            DataTable dtTable = new DataTable("Count");
            m_DataAdapterODBC.Fill(dtTable);
            int nName = Convert.ToInt32(dtTable.Rows[0][0]);

            if (nName > 0) // checking the existence the record
            {
                nResultCode = -1;
                strResult = "Lookup Value already exist in this type!";
                m_DataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
                return m_DataSet;
            }
            else if (strMode == "Insert") // for inserting the record
            {

                strTemp = "INSERT into crm_lookups(lookup_value, lookup_value2, lookup_code,lookup_name,created_by,creation_date,process)" +
                          " Values (@value,@value2,@code,@name,@user,getdate(),@process)";
                
                m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
                m_CommandODBC.Parameters.AddWithValue("@value", strName);
                m_CommandODBC.Parameters.AddWithValue("@value2",strValue2);
                m_CommandODBC.Parameters.AddWithValue("@code", strCode);
                m_CommandODBC.Parameters.AddWithValue("@name", strName);
                m_CommandODBC.Parameters.AddWithValue("@user", strUser);
                m_CommandODBC.Parameters.AddWithValue("@process", strProcess);
                //m_CommandODBC.Parameters.Add("@value", SqlDbType.VarChar).Value = strName;
                //m_CommandODBC.Parameters.Add("@value2", SqlDbType.VarChar).Value = strValue2;
                //m_CommandODBC.Parameters.Add("@code", SqlDbType.VarChar).Value = strCode;
                //m_CommandODBC.Parameters.Add("@name", SqlDbType.VarChar).Value = strName;
                //m_CommandODBC.Parameters.Add("@user", SqlDbType.VarChar).Value = strUser;
            }

            else  // for updating the record
            {
                strTemp = "Update crm_lookups set lookup_name=@name,modified_by=@user,modified_date=getdate()" +
                    " where lookup_name=@Old and process = @process";
                m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
                m_CommandODBC.Parameters.AddWithValue("@name",strName);
                m_CommandODBC.Parameters.AddWithValue("@Old", strOld);
                m_CommandODBC.Parameters.AddWithValue("@user", strUser);
                m_CommandODBC.Parameters.AddWithValue("@process", strProcess);

                //m_CommandODBC.Parameters.Add("@name", SqlDbType.VarChar).Value = strName;
                //m_CommandODBC.Parameters.Add("@Old", SqlDbType.VarChar).Value = strOld;
                //m_CommandODBC.Parameters.Add("@user", SqlDbType.VarChar).Value = strUser;

            }

            m_CommandODBC.ExecuteNonQuery();

            if (strMode == "Insert")
            {
                nResultCode = 0;
                strResult = "Value Added successfully!";
                m_DataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
                return m_DataSet;
            }
            nResultCode = 0;
            strResult = "Value Updated successfully!";
            m_DataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
            return m_DataSet;
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }
        finally
        {
            m_Connection.CloseDB();
        }
        m_DataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return m_DataSet;
    }
    #endregion


    #region FAQs delete 
    [WebMethod]
    public DataSet FAQsDelete(int nId)
    {
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";
        try
        {
            m_Connection.OpenDB("CRM");
            m_CommandODBC = new SqlCommand("DELETE FROM crm_lookups WHERE lookup_id = "+ nId + "", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.Text;
            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            if (dsDataSet.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[0].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[0].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }

    #endregion


    #region Get All Campains
    [WebMethod]
    public DataSet GetCampaigns()
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        SqlDataAdapter m_DataAdapterOdbc;
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = @"select service_id,service_crm_mannual_enabled,service_name,convert(varchar,service_id)+'|'+convert(varchar,service_aspect_id) as serviceAspectId from crm_services where service_enabled='Y'";

            m_DataAdapterOdbc = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapterOdbc.Fill(dsDataSet);

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get All Campaign status
    [WebMethod]
    public DataSet GetCampaignstatus(string nCampaignId)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        SqlDataAdapter m_DataAdapterOdbc;
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = @"select service_crm_mannual_enabled,service_name,convert(varchar,service_id)+'|'+convert(varchar,service_aspect_id) as serviceAspectId from crm_services where service_enabled='Y' and service_id = '" + nCampaignId + "'";

            m_DataAdapterOdbc = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapterOdbc.Fill(dsDataSet);

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get All Campains by Compains
    [WebMethod]
    public DataSet GetReportNmaeByCampains(string serviceId)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        SqlDataAdapter m_DataAdapterOdbc;
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = @"select report_id,report_name,CONVERT(varchar, report_id)+'|'+report_stored_procedure_name+'|'+isnull(report_parameter,'') as report_stored_procedure_name from crm_report_master where report_enabled='Y' and report_service_id=" + serviceId;
            m_DataAdapterOdbc = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapterOdbc.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get All Images
    [WebMethod]
    public DataSet GetAllLogos()
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        SqlDataAdapter m_DataAdapterOdbc;
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = @"select image_name,image_path from crm_image_master";
            m_DataAdapterOdbc = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapterOdbc.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get Report Data
    [WebMethod]
    public DataSet GetReportData(int nServiceId, string strReportName, string strServiceName, String strStoreProcedure, DateTime dtFrom, DateTime dtTo)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";
        string servicedbkey = ServiceDBKey(nServiceId);
        try
        {
            m_Connection.OpenDB(servicedbkey);

            m_CommandODBC = new SqlCommand(strStoreProcedure, m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            m_CommandODBC.Parameters.Add("@dtFrom", SqlDbType.DateTime).Value = dtFrom;
            m_CommandODBC.Parameters.Add("@dtTo", SqlDbType.DateTime).Value = dtTo;
            m_CommandODBC.Parameters.Add("@szReportName", SqlDbType.VarChar).Value = strReportName;
            m_CommandODBC.Parameters.Add("@szServiceName", SqlDbType.VarChar).Value = strServiceName;
            m_CommandODBC.CommandTimeout = 0;
            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get Report 
    [WebMethod]
    public DataSet GetBriefReports(DateTime strfromDate, DateTime strToDate, string strReportName, string strHeading)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("USP_Report_DataReport_Briefing", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = strfromDate;
            m_CommandODBC.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = strToDate;
            m_CommandODBC.Parameters.Add("@ReportId", SqlDbType.VarChar).Value = strReportName;
            m_CommandODBC.Parameters.Add("@Heading", SqlDbType.VarChar).Value = strHeading;


            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get From General
    [WebMethod]
    public DataSet FetchGeneralValues(string szType)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        SqlDataAdapter m_DataAdapterOdbc;
        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = "SELECT name, code FROM crm_general " +
                      "WHERE type='" + szType + "' ";
            //"ORDER BY name";

            m_DataAdapterOdbc = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapterOdbc.Fill(m_DataSet);
            m_DataSet.Tables[0].TableName = "General";

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }
        finally
        {
            m_Connection.CloseDB();
        }
        m_DataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return m_DataSet;
    }
    #endregion

    #region Get Services Data
    [WebMethod]
    public DataSet GetServiceData(string strName, string strEnabled, int nAspectId)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("sp_getService", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@szName", SqlDbType.VarChar).Value = strName;
            m_CommandODBC.Parameters.Add("@szEnabled", SqlDbType.VarChar).Value = strEnabled;
            m_CommandODBC.Parameters.Add("@nAspectId", SqlDbType.Int).Value = nAspectId;
            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get Brief Details by Id
    [WebMethod]
    public DataSet GetBriefDeatilsID(int nServiceId)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("sp_getBriefingDeatils_Id", m_Connection.oConSQL); //document_path
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nBriefId", SqlDbType.Int).Value = nServiceId;
            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion


    #region Create Temp Table
    [WebMethod]
    public DataSet createTempTable(int nServiceId)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("usp_create_temp ", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nServiceId", SqlDbType.Int).Value = nServiceId;
            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion


    #region Get Disposition by Services Id
    [WebMethod]
    public DataSet GetDispositionServiceID(int nServiceId)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("sp_getdisposition", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nServiceID", SqlDbType.Int).Value = nServiceId;
            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get Services Field Data
    [WebMethod]
    public DataSet GetFildDataServiceID(int nServiceId)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("sp_get_servicefield", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nServiceID", SqlDbType.Int).Value = nServiceId;
            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get Lookup Data Type
    [WebMethod]
    public DataSet GetLookupType(string strtype)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("sp_get_lookup ", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@szType", SqlDbType.VarChar).Value = strtype;
            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get Services Field Data
    [WebMethod]
    public DataSet GetReportByServiceID(int nServiceId)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("sp_get_ReportsDetails", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nServiceID", SqlDbType.Int).Value = nServiceId;
            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get Services Field Data
    [WebMethod]
    public DataSet GetHistoryByServiceID(int nServiceId)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("sp_get_History", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nServiceID", SqlDbType.Int).Value = nServiceId;
            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get Disposition
    [WebMethod]
    public DataSet GetDisposition()
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("sp_disposition_details", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get Users
    [WebMethod]
    public DataSet GetUser()
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("sp_getcontact", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get Roles
    [WebMethod]
    public DataSet GetRole()
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("sp_getRole", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Insert Update Service
    [WebMethod]
    public DataSet InsertUpdateService(int nServiceId, string strName, int nAspectId, string strTable, string strEnable, string strLogo,
                                string strUser, string strWritable, string strUrl, string strDbKey, string strHeader, string strGroup, string strRedial,
                                string strsaveScript, string strLoadScript, string strWritedbkey, int nCallbackday,string strMannualSerive)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("usp_service_insert_update", m_Connection.oConSQL);
            m_CommandODBC.Parameters.Add("@nId", SqlDbType.Int).Value = nServiceId;
            m_CommandODBC.Parameters.Add("@szName", SqlDbType.VarChar).Value = strName;
            m_CommandODBC.Parameters.Add("@nAspectId", SqlDbType.Int).Value = nAspectId;
            m_CommandODBC.Parameters.Add("@szTable", SqlDbType.VarChar).Value = strTable;
            m_CommandODBC.Parameters.Add("@szLogo", SqlDbType.VarChar).Value = strLogo;
            m_CommandODBC.Parameters.Add("@szEnable", SqlDbType.VarChar).Value = strEnable;
            m_CommandODBC.Parameters.Add("@szUser", SqlDbType.VarChar).Value = strUser;
            m_CommandODBC.Parameters.Add("@szWritable", SqlDbType.VarChar).Value = strWritable;
            m_CommandODBC.Parameters.Add("@szUrl", SqlDbType.VarChar).Value = strUrl;
            m_CommandODBC.Parameters.Add("@szDbKey", SqlDbType.VarChar).Value = strDbKey;
            m_CommandODBC.Parameters.Add("@szHeader", SqlDbType.VarChar).Value = strHeader;
            m_CommandODBC.Parameters.Add("@szGroup", SqlDbType.VarChar).Value = strGroup;
            m_CommandODBC.Parameters.Add("@szRedial", SqlDbType.VarChar).Value = strRedial;
            m_CommandODBC.Parameters.Add("@szSaveScript", SqlDbType.VarChar).Value = strsaveScript;
            m_CommandODBC.Parameters.Add("@szLoadScript", SqlDbType.VarChar).Value = strLoadScript;
            m_CommandODBC.Parameters.Add("@szwriteDbKey", SqlDbType.VarChar).Value = strWritedbkey;
            m_CommandODBC.Parameters.Add("@nMaxDay", SqlDbType.Int).Value = nCallbackday;
            m_CommandODBC.Parameters.Add("@szMannualSerice", SqlDbType.VarChar).Value = strMannualSerive;

            


            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            if (dsDataSet.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[0].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[0].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Insert Update Report
    [WebMethod]
    public DataSet InsertUpdateReport(int nReportId, int nServiceId, string strName, string strStoredProcedure, string strEnable, string strUser, string strParameter)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("usp_Reports_insert_update", m_Connection.oConSQL);
            m_CommandODBC.Parameters.Add("@nId", SqlDbType.Int).Value = nReportId;
            m_CommandODBC.Parameters.Add("@nServiceID", SqlDbType.Int).Value = nServiceId;
            m_CommandODBC.Parameters.Add("@szName", SqlDbType.VarChar).Value = strName;
            m_CommandODBC.Parameters.Add("@szStored", SqlDbType.VarChar).Value = strStoredProcedure;
            m_CommandODBC.Parameters.Add("@szEnable", SqlDbType.VarChar).Value = strEnable;
            m_CommandODBC.Parameters.Add("@szUser", SqlDbType.VarChar).Value = strUser;
            m_CommandODBC.Parameters.Add("@szParameter", SqlDbType.VarChar).Value = strParameter;
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            if (dsDataSet.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[0].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[0].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Attech Disposition
    [WebMethod]
    public DataSet InsertServiceDisposition(int nserviceId, string strDisCodes, string strUser)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("usp_service_dispositions_attach", m_Connection.oConSQL);

            m_CommandODBC.Parameters.Add("@szCodes", SqlDbType.VarChar).Value = strDisCodes;
            m_CommandODBC.Parameters.Add("@nServiceId", SqlDbType.Int).Value = nserviceId;
            m_CommandODBC.Parameters.Add("@szUser", SqlDbType.VarChar).Value = strUser;
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            if (dsDataSet.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[0].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[0].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Service Disposition Remove  Or Disable
    [WebMethod]
    public DataSet RemoveServiceDisposition(int nserviceId, string strDisservIds, string strStatus, string strUser)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("usp_service_dispositions_remove_disable", m_Connection.oConSQL);

            m_CommandODBC.Parameters.Add("@szIds", SqlDbType.VarChar).Value = strDisservIds;
            m_CommandODBC.Parameters.Add("@szStatus", SqlDbType.VarChar).Value = strStatus;
            m_CommandODBC.Parameters.Add("@nServiceId", SqlDbType.Int).Value = nserviceId;
            m_CommandODBC.Parameters.Add("@szUser", SqlDbType.VarChar).Value = strUser;
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            if (dsDataSet.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[0].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[0].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Service Disposition Update
    [WebMethod]
    public DataSet UpdateServiceDisposition(int nServiceDispID, string strConnect, string strCallback, string strSale, string strComplete, string strUser, string strEnabled, string strName, string strDesc)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("usp_service_dispositions_update", m_Connection.oConSQL);

            m_CommandODBC.Parameters.Add("@nServiceDispID", SqlDbType.VarChar).Value = nServiceDispID;
            m_CommandODBC.Parameters.Add("@szConnect", SqlDbType.VarChar).Value = strConnect;
            m_CommandODBC.Parameters.Add("@szCallBACK", SqlDbType.VarChar).Value = strCallback;
            m_CommandODBC.Parameters.Add("@szSale", SqlDbType.VarChar).Value = strSale;
            m_CommandODBC.Parameters.Add("@szComplete", SqlDbType.VarChar).Value = strComplete;
            m_CommandODBC.Parameters.Add("@szUser", SqlDbType.VarChar).Value = strUser;
            m_CommandODBC.Parameters.Add("@szEnabled", SqlDbType.VarChar).Value = strEnabled;
            m_CommandODBC.Parameters.Add("@szName", SqlDbType.VarChar).Value = strName;
            m_CommandODBC.Parameters.Add("@szDesc", SqlDbType.VarChar).Value = strDesc;
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            if (dsDataSet.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[0].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[0].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Disposition Master Insert And Update
    [WebMethod]
    public DataSet InsertUpdateDisposition(string strMode, string strCode, string strGroup, string strDes, string strConnect, string strCallback, string strEnable, string strUser)
    {
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";
        try
        {
            m_Connection.OpenDB("CRM");
            m_CommandODBC = new SqlCommand("usp_disposition_insert_update", m_Connection.oConSQL);
            m_CommandODBC.Parameters.Add("@szMode", SqlDbType.VarChar).Value = strMode;
            m_CommandODBC.Parameters.Add("@szCode", SqlDbType.VarChar).Value = strCode;
            m_CommandODBC.Parameters.Add("@szGroup", SqlDbType.VarChar).Value = strGroup;
            m_CommandODBC.Parameters.Add("@szDescription", SqlDbType.VarChar).Value = strDes;
            m_CommandODBC.Parameters.Add("@szConnect", SqlDbType.VarChar).Value = strConnect;
            m_CommandODBC.Parameters.Add("@szCallBACK", SqlDbType.VarChar).Value = strCallback;
            m_CommandODBC.Parameters.Add("@szEnable", SqlDbType.VarChar).Value = strEnable;
            m_CommandODBC.Parameters.Add("@szUser", SqlDbType.VarChar).Value = strUser;
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            if (dsDataSet.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[0].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[0].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Contact Insert And Update
    [WebMethod]
    public DataSet InsertUpdateContact(int nId, string strFullName, string strLoginId, string strPassword, string strRole, int nRoleId, string strEnable, string strUser, string strProces)
    {
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";
        try
        {
            m_Connection.OpenDB("CRM");
            m_CommandODBC = new SqlCommand("usp_contact_insert_update", m_Connection.oConSQL);
            m_CommandODBC.Parameters.Add("@nId", SqlDbType.Int).Value = nId;
            m_CommandODBC.Parameters.Add("@szFullNmae", SqlDbType.VarChar).Value = strFullName;
            m_CommandODBC.Parameters.Add("@szLoginId", SqlDbType.VarChar).Value = strLoginId;
            m_CommandODBC.Parameters.Add("@szPassword", SqlDbType.VarChar).Value = strPassword;
            m_CommandODBC.Parameters.Add("@szRole", SqlDbType.VarChar).Value = strRole;
            m_CommandODBC.Parameters.Add("@nRoleId", SqlDbType.VarChar).Value = nRoleId;
            m_CommandODBC.Parameters.Add("@szEnable", SqlDbType.VarChar).Value = strEnable;
            m_CommandODBC.Parameters.Add("@szUser", SqlDbType.VarChar).Value = strUser;
            m_CommandODBC.Parameters.Add("@szProces", SqlDbType.VarChar).Value = strProces;
            
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            if (dsDataSet.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[0].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[0].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Contact Insert And Update
    [WebMethod]
    public DataSet InsertUpdateDataField(int nId, int nServiceId, string strName, string strDisplay, short snRow, short snCol, string strDataTaype, int nMin,
          int nMax, string strComplusary, string strReadonly, int nLookupId, string strLookup, string strScript, string strImport, string strCapture, string strUser)
    {
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";
        try
        {
            m_Connection.OpenDB("CRM");
            m_CommandODBC = new SqlCommand("usp_field_insert_update", m_Connection.oConSQL);
            m_CommandODBC.Parameters.Add("@nId", SqlDbType.Int).Value = nId;
            m_CommandODBC.Parameters.Add("@nServiceId", SqlDbType.Int).Value = nServiceId;
            m_CommandODBC.Parameters.Add("@szName", SqlDbType.VarChar).Value = strName;
            m_CommandODBC.Parameters.Add("@szDisplay", SqlDbType.VarChar).Value = strDisplay;
            m_CommandODBC.Parameters.Add("@snRow", SqlDbType.SmallInt).Value = snRow;
            m_CommandODBC.Parameters.Add("@snCol", SqlDbType.SmallInt).Value = snCol;
            m_CommandODBC.Parameters.Add("@szDataType", SqlDbType.VarChar).Value = strDataTaype;
            m_CommandODBC.Parameters.Add("@nMin", SqlDbType.Int).Value = nMin;
            m_CommandODBC.Parameters.Add("@nMax", SqlDbType.Int).Value = nMax;
            m_CommandODBC.Parameters.Add("@szCompuls", SqlDbType.VarChar).Value = strComplusary;
            m_CommandODBC.Parameters.Add("@szReadonly", SqlDbType.VarChar).Value = strReadonly;
            m_CommandODBC.Parameters.Add("@nlookupId", SqlDbType.Int).Value = nLookupId;
            m_CommandODBC.Parameters.Add("@szLookup", SqlDbType.VarChar).Value = strLookup;
            m_CommandODBC.Parameters.Add("@szScript", SqlDbType.Text).Value = strScript;
            m_CommandODBC.Parameters.Add("@szImport", SqlDbType.VarChar).Value = strImport;
            m_CommandODBC.Parameters.Add("@szCapture", SqlDbType.VarChar).Value = strCapture;
            m_CommandODBC.Parameters.Add("@szUser", SqlDbType.VarChar).Value = strUser;
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            if (dsDataSet.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[0].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[0].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }

    #endregion

    #region Data Field Delete
    [WebMethod]
    public DataSet DeleteDataField(int nId)
    {
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";
        try
        {
            m_Connection.OpenDB("CRM");
            m_CommandODBC = new SqlCommand("usp_field_delete", m_Connection.oConSQL);
            m_CommandODBC.Parameters.Add("@nId", SqlDbType.Int).Value = nId;
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            if (dsDataSet.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[0].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[0].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }

    #endregion


    #region Contact Insert And Update
    [WebMethod]
    public DataSet InsertImportedData(int nServiceId, string strImport, string strUser)
    {
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";
        try
        {
            m_Connection.OpenDB("CRM");
            m_CommandODBC = new SqlCommand("usp_import_Data", m_Connection.oConSQL);
            m_CommandODBC.Parameters.Add("@nServiceId", SqlDbType.Int).Value = nServiceId;
            m_CommandODBC.Parameters.Add("@xImport", SqlDbType.VarChar).Value = strImport;
            m_CommandODBC.Parameters.Add("@szUser", SqlDbType.VarChar).Value = strUser;
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            if (dsDataSet.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[0].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[0].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }

    #endregion

    //#region Get All Campains
    //[WebMethod]
    //public DataSet CreateAlterTable(string strTable, string strWritable, int serviceId)
    //{

    //    DataBase_New m_Connection = new DataBase_New();
    //    DataSet dsDataSet = new DataSet();
    //    SqlDataAdapter m_DataAdapterOdbc;
    //    int nResultCode = -1;
    //    string strResult = "-Fail";
    //    string strTemp = "";
    //    string strWriteTemp = "";
    //    try
    //    {
    //        m_Connection.OpenDB("CRM");
    //        strTemp = @"SELECT COUNT(*) count FROM sys.objects WHERE object_id = OBJECT_ID('" + strTable + "') AND type in (N'U')" +
    //        "select * from crm_service_fields where field_service_id=" + serviceId + " and not exists(select * from sys.columns where Name = field_name and Object_ID = Object_ID('" + strTable + "'))";

    //        m_DataAdapterOdbc = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
    //        m_DataAdapterOdbc.Fill(dsDataSet);

    //        if (dsDataSet.Tables[0].Rows.Count > 0)
    //        {
    //            if (dsDataSet.Tables[0].Rows[0]["count"].ToString() == "0")
    //            {
    //                strTemp = "create table " + strTable + "( Leade_Id int IDENTITY(1,1) not null ";
    //                if (strWritable != "" && strTable != strWritable)
    //                    strWriteTemp = "create table " + strTable + "( Leade_Id int IDENTITY(1,1) not null ";
    //                int count = dsDataSet.Tables[1].Rows.Count;
    //                if (count > 0)
    //                {
    //                    for (int i = 0; i < count - 1; i++)
    //                    {

    //                        if (strTable != strWritable)
    //                        {
    //                            if (dsDataSet.Tables[1].Rows[i]["field_data_capture"].ToString() == "Y")
    //                            {
    //                                strWriteTemp += dsDataSet.Tables[1].Rows[i]["field_name"].ToString() + " varchar(100) null";
    //                            }
    //                            if (dsDataSet.Tables[1].Rows[i]["field_import"] == "Y")
    //                            {
    //                                strTemp += dsDataSet.Tables[1].Rows[i]["field_name"].ToString() + " varchar(100) null";
    //                            }
    //                        }
    //                        else
    //                        {
    //                            if (dsDataSet.Tables[1].Rows[i]["field_import"].ToString() == "Y" || dsDataSet.Tables[1].Rows[i]["field_data_capture"].ToString() == "Y")
    //                            {
    //                                strTemp +=","+ dsDataSet.Tables[1].Rows[i]["field_name"].ToString() + " varchar(100) null";
    //                            }
    //                        }
    //                    }
    //                }
    //            }
    //            else
    //            {

    //            }
    //        }


    //        nResultCode = 0;
    //        strResult = "Pass";
    //    }
    //    catch (SqlException ex)
    //    {
    //        nResultCode = ex.ErrorCode;
    //        strResult = ex.Message;
    //    }
    //    catch (Exception ex)
    //    {
    //        nResultCode = -1;
    //        strResult = ex.Message;
    //    }

    //    finally
    //    {
    //        m_Connection.CloseDB();
    //    }
    //    dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
    //    return dsDataSet;
    //}
    //#endregion

    #region Get Excel Sample
    [WebMethod]
    public DataSet GetExcelSample(int nServiceId)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();

        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");
            m_CommandODBC = new SqlCommand("usp_import_excel_sample", m_Connection.oConSQL);
            m_CommandODBC.Parameters.Add("@nServiceId", SqlDbType.Int).Value = nServiceId;
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion


    #region create table
    public DataSet CreateAlterTable(string strTable, int serviceId)
    {
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        SqlDataAdapter m_DataAdapterOdbc;
        int nResultCode = -1;
        string strResult = "-Fail";
        string strTemp = "";
        string servicedbkey = ServiceDBKey(serviceId);

        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = @"select * from crm_service_fields where field_service_id=" + serviceId + " and field_import = 'Y'";
            m_DataAdapterOdbc = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapterOdbc.Fill(dsDataSet);

            m_Connection.OpenDB(servicedbkey);
            strTemp = @"SELECT COUNT(*) count FROM sys.objects WHERE object_id = OBJECT_ID('" + strTable + "') AND type in (N'U') ";
            SqlCommand cmd = new SqlCommand(strTemp, m_Connection.oConSQL);
            int nTableCount = Convert.ToInt32(cmd.ExecuteScalar());

            //  tblDataLoading
            if (nTableCount == 0)
            {
                strTemp = "create table " + strTable + "( clientid bigint , batchid  varchar(50), mobileno varchar(50), process varchar(50), tz varchar(1) ";
                int count = dsDataSet.Tables[0].Rows.Count;
                if (count > 0)
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (dsDataSet.Tables[0].Rows[i]["field_name"].ToString() == "mobileno")
                            continue;

                        strTemp += "," + dsDataSet.Tables[0].Rows[i]["field_name"].ToString() + " varchar(100) null";
                    }
                }
                strTemp += " )";

                SqlCommand m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
                int nRows = m_CommandODBC.ExecuteNonQuery();
            }
            else
            {
                strTemp = "";

                int count = dsDataSet.Tables[0].Rows.Count;
                if (count > 0)
                {
                    for (int i = 0; i < count; i++)
                    {
                        try
                        {
                            strTemp = "Alter Table " + strTable + " Add " + dsDataSet.Tables[0].Rows[i]["field_name"].ToString() + " varchar(100) null";
                            SqlCommand m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
                            int nRows = m_CommandODBC.ExecuteNonQuery();
                        }
                        catch (SqlException)
                        {
                        }
                    }
                }
            }

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }
        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }

    public DataSet CreateAlterWritableTable(string strTable, int serviceId)
    {
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        SqlDataAdapter m_DataAdapterOdbc;
        int nResultCode = -1;
        string strResult = "-Fail";
        string strTemp = "";
        string writeservicedbkey = ServiceWriteDBKey(serviceId);

        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = @"select * from crm_service_fields where field_service_id=" + serviceId + " and field_data_capture = 'Y'";
            m_DataAdapterOdbc = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapterOdbc.Fill(dsDataSet);

            m_Connection.OpenDB(writeservicedbkey);
            strTemp = @"SELECT COUNT(*) count FROM sys.objects WHERE object_id = OBJECT_ID('" + strTable + "') AND type in (N'U') ";
            SqlCommand cmd = new SqlCommand(strTemp, m_Connection.oConSQL);
            int nTableCount = Convert.ToInt32(cmd.ExecuteScalar());

            //  tblDataLoading
            if (nTableCount == 0)
            {
                strTemp = "create table " + strTable +
                                            @"( callid bigint , clientid bigint, dialedphone varchar(50), callstarttime datetime, 
                                                   callendtime datetime,callbackdatetime datetime,
                                                   agentid varchar(50), disposition varchar(100), 
                                                   comment varchar(500)";
                int count = dsDataSet.Tables[0].Rows.Count;
                if (count > 0)
                {
                    for (int i = 0; i < count; i++)
                    {
                        strTemp += "," + dsDataSet.Tables[0].Rows[i]["field_name"].ToString() + " varchar(100) null";
                    }
                }
                strTemp += " )";

                SqlCommand m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
                int nRows = m_CommandODBC.ExecuteNonQuery();
            }
            else
            {
                strTemp = "";

                int count = dsDataSet.Tables[0].Rows.Count;
                if (count > 0)
                {
                    for (int i = 0; i < count; i++)
                    {
                        try
                        {
                            strTemp = "Alter Table " + strTable + " Add " + dsDataSet.Tables[0].Rows[i]["field_name"].ToString() + " varchar(100) null";
                            SqlCommand m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
                            int nRows = m_CommandODBC.ExecuteNonQuery();
                        }
                        catch (SqlException)
                        {
                        }
                    }
                }
            }

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }
        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }

    public DataSet CheckTableExist(string strTable, string strWritable, int serviceId)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataBase_New m_wConnection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        SqlDataAdapter m_DataAdapterOdbc;
        int nResultCode = -1;
        string strResult = "-Fail";
        string strTemp = "";
        string servicedbkey = ServiceDBKey(serviceId);
        string writeservicedbkey = ServiceWriteDBKey(serviceId);
        try
        {
            m_Connection.OpenDB(servicedbkey);
            strTemp = @"SELECT COUNT(*) count FROM sys.objects WHERE object_id = OBJECT_ID('" + strTable + "') AND type in (N'U')";

            m_DataAdapterOdbc = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapterOdbc.Fill(dsDataSet);
            strResult = "";
            nResultCode = 1;
            if (dsDataSet.Tables[0].Rows[0][0].ToString() != "0")
            {
                strResult = strTable + " Table Already Exists.";
                nResultCode = -1;
            }
            else
            {
                m_wConnection.OpenDB(writeservicedbkey);
                strTemp = "SELECT COUNT(*) count FROM sys.objects WHERE object_id = OBJECT_ID('" + strWritable + "') AND type in (N'U')";

                m_DataAdapterOdbc = new SqlDataAdapter(strTemp, m_wConnection.oConSQL);
                m_DataAdapterOdbc.Fill(dsDataSet);
                strResult = "";
                nResultCode = 1;
                if (dsDataSet.Tables[0].Rows[0][0].ToString() != "0")
                {
                    strResult = strWritable + " Table Already Exists.";
                    nResultCode = -2;
                }
            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
            m_wConnection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    //public DataSet CheckColumnExist(string strColumn, string strType, int serviceId)
    //{

    //    DataBase_New m_Connection = new DataBase_New();
    //    DataBase_New m_wConnection = new DataBase_New();
    //    DataSet dsDataSet = new DataSet();
    //    SqlDataAdapter m_DataAdapterOdbc;
    //    int nResultCode = -1;
    //    string strResult = "-Fail";
    //    string strTemp = "";
    //    string strTable = "";
    //    string servicedbkey = ServiceDBKey(serviceId);
    //    string writeservicedbkey = ServiceWriteDBKey(serviceId);
    //    DataSet dsTable = new DataSet();
    //    try
    //    {
    //        dsTable = ServiceTableName(serviceId);
    //        if (dsTable.Tables[0].Rows.Count > 0)
    //        {

    //            if (strType == "I" || strType == "B")
    //            {
    //                m_Connection.OpenDB(servicedbkey);
    //                strTable = dsTable.Tables[0].Rows[0]["service_datatable_name"].ToString();

    //                strTemp = @"select COUNT(*) from sys.columns where Name = '" + strColumn + "' and Object_ID = Object_ID('" + strTable + "')";
    //                m_DataAdapterOdbc = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
    //                m_DataAdapterOdbc.Fill(dsDataSet);
    //                if (dsDataSet.Tables[0].Rows[0][0].ToString() != "0")
    //                {
    //                    strResult = strColumn + " Already Exists in " + dsTable.Tables[0].Rows[0]["service_datatable_name"].ToString() + " .";
    //                    nResultCode = -1;
    //                }
    //            }
    //            if (strType == "C" || strType == "B")
    //            {
    //                m_Connection.OpenDB(servicedbkey);
    //                strTable = dsTable.Tables[0].Rows[0]["service_writetable_name"].ToString();

    //                strTemp += " select COUNT(*) from sys.columns where Name = '" + strColumn + "' and Object_ID = Object_ID('" + strTable + "')";
    //            }
    //            strResult = "";
    //            nResultCode = 1;
    //            if (strTemp != "")
    //            {


    //                if (strType == "B")
    //                {

    //                    if (dsDataSet.Tables[1].Rows[0][0].ToString() != "0")
    //                    {
    //                        strResult += "," + strColumn + " Already Exists in " + dsTable.Tables[0].Rows[0]["service_writetable_name"].ToString() + " .";
    //                        nResultCode = -1;
    //                    }

    //                }
    //                else
    //                {
    //                    if (dsDataSet.Tables[0].Rows[0][0].ToString() != "0")
    //                    {
    //                        strResult = strColumn + " Already Exists in " + strTable + " .";
    //                        nResultCode = -1;
    //                    }
    //                }
    //            }
    //        }
    //    }
    //    catch (SqlException ex)
    //    {
    //        nResultCode = ex.ErrorCode;
    //        strResult = ex.Message;
    //    }
    //    catch (Exception ex)
    //    {
    //        nResultCode = -1;
    //        strResult = ex.Message;
    //    }

    //    finally
    //    {
    //        m_Connection.CloseDB();
    //    }
    //    dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
    //    return dsDataSet;
    //}

    public DataSet DropReadTableColumn(string strColumn, int serviceId)
    {
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";
        string strTemp = "";
        string strTable = "";
        string servicedbkey = ServiceDBKey(serviceId);
        DataSet dsTable = new DataSet();
        try
        {
            dsTable = ServiceTableName(serviceId);
            if (dsTable.Tables[0].Rows.Count > 0)
            {
                m_Connection.OpenDB(servicedbkey);
                strTable = dsTable.Tables[0].Rows[0]["service_datatable_name"].ToString();
                strTemp += @" ALTER TABLE " + strTable + " DROP COLUMN " + strColumn;
                try
                {
                    SqlCommand cmd = new SqlCommand(strTemp, m_Connection.oConSQL);
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException)
                {
                }
                nResultCode = 0;
                strResult = "Pass";
            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }

    public DataSet DropWriteTableColumn(string strColumn, int serviceId)
    {
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";
        string strTemp = "";
        string strTable = "";
        string servicedbkey = ServiceWriteDBKey(serviceId);
        DataSet dsTable = new DataSet();
        try
        {
            dsTable = ServiceTableName(serviceId);
            if (dsTable.Tables[0].Rows.Count > 0)
            {
                m_Connection.OpenDB(servicedbkey);
                strTable = dsTable.Tables[0].Rows[0]["service_writetable_name"].ToString();
                strTemp += @" ALTER TABLE " + strTable + " DROP COLUMN " + strColumn;
                try
                {
                    SqlCommand cmd = new SqlCommand(strTemp, m_Connection.oConSQL);
                    cmd.ExecuteNonQuery();

                }
                catch (SqlException)
                {
                }
                nResultCode = 0;
                strResult = "Pass";
            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }


    #endregion


    #region Contact Import data and Update History by Imported data
    [WebMethod]
    public DataSet ImportInsertDataproc(int nServiceId, string strTableName, int nType, string strExcelFile, string strBatchNo, string strUser)
    {
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";
        try
        {
            m_Connection.OpenDB("CRM");
            m_CommandODBC = new SqlCommand("usp_import_Data", m_Connection.oConSQL);
            m_CommandODBC.Parameters.Add("@nServiceId", SqlDbType.Int).Value = nServiceId;
            m_CommandODBC.Parameters.Add("@tmpTableName", SqlDbType.VarChar).Value = strTableName;
            m_CommandODBC.Parameters.Add("@nType", SqlDbType.Int).Value = nType;
            m_CommandODBC.Parameters.Add("@ExcelFileName", SqlDbType.VarChar).Value = strExcelFile;
            m_CommandODBC.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = strBatchNo;
            m_CommandODBC.Parameters.Add("@szUser", SqlDbType.VarChar).Value = strUser;
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            int count = 0;
            count = dsDataSet.Tables.Count;
            if (dsDataSet.Tables[count - 1].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[count - 1].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[count - 1].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

   
    public DataSet InsertRolesActivity(int ActivityID, int RoleID, int Permission)
    {
        DataBase_New m_Connection = new DataBase_New();
        int nResultCode = -1;
        string strResult = "-Fail";
        DataSet dsDataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = "UPDATE crm_role_activity SET roledet_permission_level=" + Permission.ToString() + " " +
                "WHERE roledet_activity_id=" + ActivityID.ToString() + " " +
                "AND roledet_role_id=" + RoleID.ToString();
            SqlCommand m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
            int nRowCount = m_CommandODBC.ExecuteNonQuery();
            if (nRowCount == 0)
            {
                strTemp = "INSERT INTO crm_role_activity (roledet_activity_id,roledet_role_id,roledet_permission_level) " +
                    "VALUES(" + ActivityID.ToString() + "," + RoleID.ToString() + "," + Permission.ToString() + ")";
                m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
                nRowCount = m_CommandODBC.ExecuteNonQuery();
            }
            if (nRowCount > 0)
            {
                nResultCode = 1;
                strResult = "Pass";
            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }


    public DataSet IncrementRowNumber(int nrow, int nServiceId)
    {
        DataBase_New m_Connection = new DataBase_New();
        int nResultCode = -1;
        string strResult = "-Fail";
        DataSet dsDataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = "update crm_service_fields set field_row=field_row+1 where field_row>=" + nrow + " and field_service_id=" + nServiceId;
            SqlCommand m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
            int nRowCount = m_CommandODBC.ExecuteNonQuery();
            if (nRowCount > 0)
            {
                nResultCode = 1;
                strResult = "Pass";
            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }

    #region Get import length check field
    [WebMethod]
    public DataSet Getimportlengthfield(int nServiceId)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = " SELECT field_name,field_data_type,ISNULL(field_data_min,0)field_data_min,ISNULL(field_data_max,0) field_data_max" +
                        " FROM crm_service_fields " +
                        " WHERE field_service_id=" + nServiceId +
                        " and field_import = 'Y'" +
                        " and (ISNULL(field_data_min,0)<>0" +
                        " or ISNULL(field_data_max,0)<>0)" +
                        " and field_data_type in ('edit','mobile','text','phone','email','url','number','decimal')";

            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    public DataSet TempTableData(string strTable, int serviceId)
    {
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        SqlDataAdapter m_DataAdapterOdbc;
        int nResultCode = -1;
        string strResult = "-Fail";
        string strTemp = "";
        string servicedbkey = ServiceDBKey(serviceId);
        DataSet dsTable = new DataSet();
        try
        {
            m_Connection.OpenDB(servicedbkey);
            strTemp = " SELECT * from " + strTable +
                    " SELECT count(*)Total,sum(case when isnull(Uploadable, 'Y') <> 'N' then 1 else 0 end)" +
                    " Uploaded,sum(case when isnull(Uploadable, 'Y') <> 'N' then 0 else 1 end) NotUploaded " +
                    " from " + strTable;
            strResult = "";
            nResultCode = 1;
            if (strTemp != "")
            {
                m_DataAdapterOdbc = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
                m_DataAdapterOdbc.Fill(dsDataSet);
                nResultCode = 1;
                strResult = "";

            }

        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message; 
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }

    #region Get Dialer Report
    [WebMethod]
    public DataSet GetReports_Dialer(string parameterlist, int nServiceId, string strStoreProcedure)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";
        string servicedbkey = ServiceDBKey(nServiceId);
        DataTable dtReport = new DataTable();
        dtReport.TableName = "Report";
        SqlDataAdapter m_DataAdapter = new SqlDataAdapter();
        try
        {
            m_Connection.OpenDB("ASPECT");
            m_CommandODBC = new SqlCommand(strStoreProcedure, m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.Text;
            string strTemp = "exec " + strStoreProcedure + " " + parameterlist;
            m_CommandODBC.CommandTimeout = 0;
            m_DataAdapter = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            //SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dtReport);
            dsDataSet.Tables.Add(dtReport);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    // GoIBIBBO

    #region Insert Update Briefing
    [WebMethod]
    public DataSet InsertUpdateBriefing(string strLOB,string strUser,string strKeyword,string strContent,string strRecivedDate,string strHeading,
                                        string strFilePath, long nFileSize, string strDocExtension, string strFileMimeType, string strFileName,int briefing_id, string strProcess)
    {
     
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("usp_briefing_insert_update", m_Connection.oConSQL);
            m_CommandODBC.Parameters.Add("@szLOB", SqlDbType.VarChar).Value = strLOB;
            m_CommandODBC.Parameters.Add("@szUser", SqlDbType.VarChar).Value = strUser;
            m_CommandODBC.Parameters.Add("@szKeyword", SqlDbType.NVarChar).Value = strKeyword;
            m_CommandODBC.Parameters.Add("@szContent", SqlDbType.NVarChar).Value = strContent;
            m_CommandODBC.Parameters.Add("@RecivedDate", SqlDbType.VarChar).Value = strRecivedDate;
            m_CommandODBC.Parameters.Add("@szHeading", SqlDbType.NVarChar).Value = strHeading;

            m_CommandODBC.Parameters.Add("@document_path", SqlDbType.VarChar).Value = strFilePath;
            m_CommandODBC.Parameters.Add("@document_size", SqlDbType.Int).Value = nFileSize;
            m_CommandODBC.Parameters.Add("@document_extension", SqlDbType.VarChar).Value = strDocExtension;
            m_CommandODBC.Parameters.Add("@document_mime_type", SqlDbType.VarChar).Value = strFileMimeType;
            m_CommandODBC.Parameters.Add("@document_file_name", SqlDbType.VarChar).Value = strFileName;
            m_CommandODBC.Parameters.Add("@briefing_id", SqlDbType.Int).Value = briefing_id;
            m_CommandODBC.Parameters.Add("@Process", SqlDbType.VarChar).Value = strProcess;

            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            if (dsDataSet.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[0].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[0].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get Services Data
    [WebMethod]
    public DataSet GetBriefingData(DateTime dtfrom, DateTime dtTo, string strHeading,string strLob, string strKeyword, string strContent, string strRicivedDate, string strProcess)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("sp_getBrief_details", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@szLOB", SqlDbType.VarChar).Value = strLob;
            m_CommandODBC.Parameters.Add("@Keyword", SqlDbType.VarChar).Value = strKeyword;
          
            m_CommandODBC.Parameters.Add("@szFrom", SqlDbType.DateTime).Value = dtfrom;
            m_CommandODBC.Parameters.Add("@szTo", SqlDbType.DateTime).Value = dtTo;
            m_CommandODBC.Parameters.Add("@szContent", SqlDbType.VarChar).Value = strContent;
            m_CommandODBC.Parameters.Add("@szHeading", SqlDbType.VarChar).Value = strHeading;
            m_CommandODBC.Parameters.Add("@szProcess", SqlDbType.VarChar).Value = strProcess;


            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    public DataSet UpdateStatus(string strLoginId,int nBriefId,string strStatus)
    {
        DataBase_New m_Connection = new DataBase_New();
        int nResultCode = -1;
        string strResult = "-Fail";
        int nRowCount = 0;
        DataSet dsDataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("CRM");
            //strTemp = "UPDATE crm_briefing_history SET open_date= GETDATE(),open_by ='" + strLoginId.ToString() + "' WHERE briefing_id=" + nBriefId + " " ;
            //SqlCommand m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
            //int nRowCount = m_CommandODBC.ExecuteNonQuery();
            //if (nRowCount == 0)
            //{
            strTemp = "INSERT INTO crm_briefing_history (briefing_id,open_date,open_by,compliance) " +
                    "VALUES(" + nBriefId.ToString() + " ,GETDATE(),'" + strLoginId + "','" + strStatus + "')";
                m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
                nRowCount = m_CommandODBC.ExecuteNonQuery();
            //}
            if (nRowCount > 0)
            {
                nResultCode = 1;
                strResult = "Pass";
            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }

    public DataSet BindRepeater(string FAQsProcess)
    {
        DataBase_New m_Connection = new DataBase_New();
        int nResultCode = -1;
        string strResult = "-Fail";
        int nRowCount = 0;
        DataSet dsDataSet = new DataSet();
        DataTable m_DataTable = new DataTable();
        try
        {
            m_Connection.OpenDB("CRM");        
            strTemp = "select lookup_code,lookup_value from crm_lookups where process ='"+ FAQsProcess + "'";
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapter.Fill(m_DataTable);
            dsDataSet.Tables.Add(m_DataTable);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }
        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }

    


    public DataSet GetMarqueDeatils(string strActivityId)
    {
        DataBase_New m_Connection = new DataBase_New();
        int nResultCode = -1;
        string strResult = "-Fail";
        DataSet dsDataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("CRM");
            if(strActivityId=="4001")
            {
                strTemp = "sp_getalert_details";
            }
            else if (strActivityId == "4017") // Hotel 
            {
                strTemp = "sp_getalert_details_hotel";
            }
            else if (strActivityId == "4018") // Flight
            {
                strTemp = "sp_getalert_details_flight";
            }
            else if (strActivityId == "4019") // cr
            {
                
            }
            else if (strActivityId == "4020") // back office
            {

            }
            else if (strActivityId == "4021") // fresh desk..
            {

            }
            else if (strActivityId == "4022") // Faq..
            {

            }
            else if (strActivityId == "4023") // quiz..
            {

            }
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapter.Fill(dsDataSet);
            dsDataSet.Tables[0].TableName = "Marque";
            nResultCode = 0;
            strResult = "Pass";

        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }

    #region Get Alert
    [WebMethod]
    public DataSet GetAlert()
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("sp_getalert", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion


    #region Alert Insert And Update
    [WebMethod]
    public DataSet InsertUpdateAlert(int nId, string stralerttype,string stralertName, string stralertDis, string strEnable, string strUser)
    {
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";
        try
        {
            m_Connection.OpenDB("CRM");
            m_CommandODBC = new SqlCommand("usp_alert_insert_update", m_Connection.oConSQL);
            m_CommandODBC.Parameters.Add("@nId", SqlDbType.Int).Value = nId;
            m_CommandODBC.Parameters.Add("@szAlertType", SqlDbType.VarChar).Value = stralerttype;
            m_CommandODBC.Parameters.Add("@szAlertNmae", SqlDbType.VarChar).Value = stralertName;
            m_CommandODBC.Parameters.Add("@szAlertDis", SqlDbType.VarChar).Value = stralertDis;
            m_CommandODBC.Parameters.Add("@szEnable", SqlDbType.VarChar).Value = strEnable;
            m_CommandODBC.Parameters.Add("@szUser", SqlDbType.VarChar).Value = strUser;
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            if (dsDataSet.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[0].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[0].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get FAQ
    [WebMethod]
    public DataSet GetFaq()
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("sp_getFaq", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region FAQs Insert And Update
    [WebMethod]
    public DataSet InsertUpdateFAQs(int nId, string strFaqHeading, string strFaqName, string strFaqDiscription, string strEnable, string strUser)
    {
        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";
        try
        {
            m_Connection.OpenDB("CRM");
            m_CommandODBC = new SqlCommand("usp_alert_insert_update", m_Connection.oConSQL);
            m_CommandODBC.Parameters.Add("@nId", SqlDbType.Int).Value = nId;
            m_CommandODBC.Parameters.Add("@szAlertNmae", SqlDbType.VarChar).Value = strFaqHeading;
            m_CommandODBC.Parameters.Add("@szAlertNmae", SqlDbType.VarChar).Value = strFaqName;
            m_CommandODBC.Parameters.Add("@szAlertDis", SqlDbType.VarChar).Value = strFaqDiscription;
            m_CommandODBC.Parameters.Add("@szEnable", SqlDbType.VarChar).Value = strEnable;
            m_CommandODBC.Parameters.Add("@szUser", SqlDbType.VarChar).Value = strUser;
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            if (dsDataSet.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[0].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[0].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion
    



    // update user password

    public DataSet UpdatePassword(string strPassword, string strLoginId)
    {
        DataBase_New m_Connection = new DataBase_New();
        int nResultCode = -1;
        string strResult = "-Fail";
        DataSet dsDataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = "UPDATE crm_contacts SET contact_password='" + strPassword.ToString() + "' " +
                "WHERE contact_login_id='" + strLoginId.ToString() + "' ";
            SqlCommand m_CommandODBC = new SqlCommand(strTemp, m_Connection.oConSQL);
            int nRowCount = m_CommandODBC.ExecuteNonQuery();
 
            if (nRowCount > 0)
            {
                nResultCode = 1;
                strResult = "Pass";
            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }

    // QUIZ

    #region Get Alert
    [WebMethod]
    public DataSet GetAllQuestion()
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("sp_quiz_getallquestion", m_Connection.oConSQL);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    // PKT EXAM

    #region Insert Update Briefing
    [WebMethod]
    public DataSet InsertUpdateQuiz(string strUser, string strQuiz, string strDesc, string strContent, string strStartDate, string strEndDate)
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");

            m_CommandODBC = new SqlCommand("usp_quiz_insert_update", m_Connection.oConSQL);

            m_CommandODBC.Parameters.Add("@szUser", SqlDbType.VarChar).Value = strUser;
            m_CommandODBC.Parameters.Add("@szQuiz", SqlDbType.VarChar).Value = strQuiz;
            m_CommandODBC.Parameters.Add("@szDesc", SqlDbType.VarChar).Value = strDesc;           
            m_CommandODBC.Parameters.Add("@szContent", SqlDbType.VarChar).Value = strContent;
            m_CommandODBC.Parameters.Add("@StartDateDate", SqlDbType.VarChar).Value = strStartDate;
            m_CommandODBC.Parameters.Add("@EndDate", SqlDbType.VarChar).Value = strEndDate;

            m_CommandODBC.CommandType = CommandType.StoredProcedure;

            DataSet ds = new DataSet();
            SqlDataAdapter m_DataAdapter = new SqlDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(dsDataSet);
            if (dsDataSet.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(dsDataSet.Tables[0].Rows[0]["ResultCode"].ToString());
                strResult = dsDataSet.Tables[0].Rows[0]["ResultString"].ToString();

            }
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion

    #region Get briefing Heading
    [WebMethod]
    public DataSet GetBriefingHeading()
    {

        DataBase_New m_Connection = new DataBase_New();
        DataSet dsDataSet = new DataSet();
        SqlDataAdapter m_DataAdapterOdbc;
        int nResultCode = -1;
        string strResult = "-Fail";

        try
        {
            m_Connection.OpenDB("CRM");
            strTemp = "SELECT briefing_id , briefing_heading  from crm_briefing where briefing_heading is not null order by briefing_heading ";
            m_DataAdapterOdbc = new SqlDataAdapter(strTemp, m_Connection.oConSQL);
            m_DataAdapterOdbc.Fill(dsDataSet);

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (SqlException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
        }

        finally
        {
            m_Connection.CloseDB();
        }
        dsDataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return dsDataSet;
    }
    #endregion


}

