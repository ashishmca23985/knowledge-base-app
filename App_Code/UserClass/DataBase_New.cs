using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using System.Xml;

using Telerik.Web.UI;

public class DataBase_New
{
    public SqlConnection oConSQL = null;
    public SqlTransaction m_TransactionODBC = null;
    private string strConnectedDataBase = null;        

    public void BeginTransaction()
    {
        if (m_TransactionODBC == null)
            m_TransactionODBC = oConSQL.BeginTransaction();
    }

    public void Rollback()
    {
        if (m_TransactionODBC != null)
        {
            m_TransactionODBC.Rollback();
            m_TransactionODBC = null;
        }
    }

    public void Commit()
    {
        if (m_TransactionODBC != null)
        {
            m_TransactionODBC.Commit();
            m_TransactionODBC = null;
        }
    }
 
    public void OpenDB(string strDatabaseName)
    {
        if (oConSQL != null && strConnectedDataBase == strDatabaseName)
            return;
        
        if (oConSQL != null)
        {
            CloseDB();
        }
        string strConnection = System.Configuration.ConfigurationManager.ConnectionStrings[strDatabaseName].ConnectionString;
        oConSQL = new SqlConnection(strConnection);
        oConSQL.Open();
        strConnectedDataBase = strDatabaseName;        
      
    }
   
    public void CloseDB()
    {
        if (oConSQL != null)
        {
            if(m_TransactionODBC != null)
                m_TransactionODBC.Rollback();
            if(oConSQL.State == ConnectionState.Open)
                oConSQL.Close();
            oConSQL.Dispose();
            oConSQL = null;
        }
    }

    #region Get User's Local Time (Time Zone)
    public DateTime GetLocalZoneTime(DateTime dtDate, int nMinutes)
    {
        TimeSpan tSpan = new TimeSpan(0, nMinutes, 0);
        dtDate = dtDate.Add(tSpan);
        return dtDate;
    }
    #endregion

    #region Replace Special Charaters
    public string ReplaceCharacters(string szStr)
    {
        szStr = szStr.Replace("%26", "&");
        return szStr;
    }
    #endregion

    #region Round Off Minutes in DateTime
    public DateTime RoundOffMinutes(DateTime dtTime)
    {
        int nRemainder = 0;
        int nMinute = dtTime.Minute;

        nRemainder = nMinute % 5;
        if (nRemainder != 0)
        {
            dtTime = dtTime.AddMinutes(5 - nRemainder);
        }
        return dtTime;
    }
    #endregion

    #region Check if date is valid or not
    public bool IsValidDate(string strDate)
    {
        DateTime tempDateTime;
        if (DateTime.TryParse(strDate, out tempDateTime))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    #endregion

    #region Check for valid numeric
    public bool IsValidNumeric(string strNumber)
    {
        int tempInt;
        double tempFloat;
        if (int.TryParse(strNumber, out tempInt))
            return true;
        else
        {
            if (Double.TryParse(strNumber, out tempFloat))
                return true;

            return false;
        }
    }
    #endregion

    #region Check for valid Int
    public int CheckIntValue(string szValue)
    {
        try
        {
            return Convert.ToInt32(szValue);
        }
        catch (Exception)
        {
            return 0;
        }
    }
    #endregion

    #region Response Table
    public DataTable GetResponseTable(long nResultCode, string strResult)
    {
        DataTable dtTable = new DataTable("Response");

        DataColumn dc;
        dc = new DataColumn();
        dc.DataType = System.Type.GetType("System.Int32");
        dc.ColumnName = "ResultCode";
        dtTable.Columns.Add(dc);

        dc = new DataColumn();
        dc.DataType = System.Type.GetType("System.String");
        dc.ColumnName = "ResultString";
        dtTable.Columns.Add(dc);

        DataRow dr = dtTable.NewRow();
        dr[0] = nResultCode;
        dr[1] = strResult;
        dtTable.Rows.Add(dr);

        return dtTable;
    }
    #endregion    

    #region FetchTransactionData
    public DataSet FetchTransactionData(string ObjectType, string ObjectTarget, string strColumns, int ObjectId, int nUserTimeZoneSpan)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();

        try
        {
            SqlDataAdapter m_DataAdapterOdbc;
            string strTemp = "";
            if (ObjectTarget.Length <= 0)
            {
                strTemp = "SELECT TOP 1 object_table_name FROM crm_tables where object_code = '" + ObjectType + "' " ;
                SqlCommand m_OdbcCommand = new SqlCommand(strTemp, oConSQL, m_TransactionODBC);
                ObjectTarget = m_OdbcCommand.ExecuteScalar().ToString();
            }
            string strQuery = "SELECT TOP 1 ISNULL(Useable,'') as Useable";
            //--get column details from view_columns
            strTemp = "SELECT ISNULL(tabledef_column_name, '') as table_column_name," +
                      "tabledef_column_header " +
                      "FROM crm_table_columns " +
                      "WHERE tabledef_for = '" + ObjectType + "' " +
                      "AND ISNULL(tabledef_column_name,'') <> '' ";

            if (strColumns.Length > 0)
            {
                strTemp += "AND tabledef_column_header in (" + strColumns + ")";
            }

            m_DataAdapterOdbc = new SqlDataAdapter(strTemp, oConSQL);
            DataTable dtTableDefinition = new DataTable("TableDefinition");
            m_DataAdapterOdbc.Fill(dtTableDefinition);
            if (dtTableDefinition.Rows.Count == 0)
            {
                nResultCode = -1;
                strResult = "No columns defined in the crm_table_columns";
                m_DataSet.Tables.Add(GetResponseTable(nResultCode, strResult));
                return m_DataSet;
            }
            foreach (DataRow row in dtTableDefinition.Rows)
            {
                strQuery += "," + row["table_column_name"] + " as " + row["tabledef_column_header"];
            }

            strQuery += " FROM " + ObjectTarget + " WHERE id = " + ObjectId + " ";
            strQuery = strQuery.Replace("#TIMESPAN#", nUserTimeZoneSpan.ToString());

            m_DataAdapterOdbc = new SqlDataAdapter(strQuery, oConSQL);
            DataTable dtTableData = new DataTable("Data");
            m_DataAdapterOdbc.Fill(dtTableData);
            if (dtTableData.Rows.Count > 0)
            {
                nResultCode = 0;
                strResult = "Pass";
                m_DataSet.Tables.Add(dtTableData);
                //strTemp = "UPDATE " + ObjectTarget + " SET last_activity_date=" + DB_UTC_DATE + " WHERE id=" + ObjectId;
                //SqlCommand m_OdbcCommand = new SqlCommand(strTemp, oConSQL, m_TransactionODBC);
                //m_OdbcCommand.ExecuteNonQuery();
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
        }

        m_DataSet.Tables.Add(GetResponseTable(nResultCode, strResult));
        return m_DataSet;
    }
    #endregion
}

public class Parameters
{
    public string Name  { get; set; }
    public string Values { get; set; }
    public string Type { get; set; }
}
