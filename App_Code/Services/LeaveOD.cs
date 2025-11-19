using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.Odbc;
using System.Web.Services;
using SharedVO;
public partial class MasterWS
{
    #region Get monthly Roaster if exists then get else inser and get by employee wise
    [WebMethod]
    public DataSet GetRoasterInsertAndGet(int EmployeeID, DateTime startDate, DateTime EndDate)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC usp_Insertroaster ?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nEmployeeID", OdbcType.Int).Value = EmployeeID;
            m_CommandODBC.Parameters.Add("@dtStartDate", OdbcType.DateTime).Value = startDate;
            m_CommandODBC.Parameters.Add("@dtEndDate", OdbcType.DateTime).Value = EndDate;
            //m_CommandODBC.Parameters.Add("@nResultCode", OdbcType.Int).Direction = ParameterDirection.Output;
            //m_CommandODBC.Parameters.Add("@szResultString", OdbcType.VarChar, 100).Direction = ParameterDirection.Output;
            //m_CommandODBC.ExecuteNonQuery();

            //nResultCode = (int)m_CommandODBC.Parameters["@nResultCode"].Value;
            //strResult = (string)m_CommandODBC.Parameters["@szResultString"].Value;
            DataSet ds = new DataSet();
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }
            if (nResultCode >= 0)
            {
                m_CommandODBC = new OdbcCommand("EXEC usp_Getroaster ?,?,?", m_Connection.oCon);
                m_CommandODBC.CommandType = CommandType.StoredProcedure;
                m_CommandODBC.Parameters.Add("@nEmployeeID", OdbcType.Int).Value = EmployeeID;
                m_CommandODBC.Parameters.Add("@dtStartDate", OdbcType.DateTime).Value = startDate;
                m_CommandODBC.Parameters.Add("@dtEndDate", OdbcType.DateTime).Value = EndDate;

                m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
                m_DataAdapter.Fill(m_DataSet);
                nResultCode = 0;
                strResult = "Pass";
            }
        }
        catch (OdbcException ex)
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

    //JP 27-8-2013
    #region  employee day chart Update only one recard Intime and Outtime
    /// <summary>
    /// employee day chart Update only one recard multiple row Intime and Outtime 
    /// </summary>
    /// <param name="sChartIDs">chart id</param>
    /// <param name="nIntime"> in Time</param>
    /// <param name="nOutTime">Out Time</param>
    /// <returns></returns>
    [WebMethod]
    public DataSet UpdateEmployeeChartInOutTime(int nChartID, int nIntime, int nOutTime, string sIP, int nUserID)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_chart_inout_time_update ?,?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nChartId", OdbcType.Int).Value = nChartID;
            m_CommandODBC.Parameters.Add("@nInTime", OdbcType.Int).Value = nIntime;
            m_CommandODBC.Parameters.Add("@nOutTime", OdbcType.Int).Value = nOutTime;
            m_CommandODBC.Parameters.Add("@szIP", OdbcType.VarChar).Value = sIP;
            m_CommandODBC.Parameters.Add("@nCreatedBy", OdbcType.VarChar).Value = nUserID;
            //m_CommandODBC.Parameters.Add("@nResultCode", OdbcType.Int).Direction = ParameterDirection.Output;
            //m_CommandODBC.Parameters.Add("@szResultString", OdbcType.VarChar, 100).Direction = ParameterDirection.Output;
            //m_CommandODBC.ExecuteNonQuery();

            //nResultCode = (int)m_CommandODBC.Parameters["@nResultCode"].Value;
            //strResult = (string)m_CommandODBC.Parameters["@szResultString"].Value;
            DataSet ds = new DataSet();
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }
        }
        catch (OdbcException ex)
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

    #region Get monthly Roaster employee wise
    [WebMethod]
    public DataSet GetRoaster(int EmployeeID, DateTime startDate, DateTime EndDate)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_roaster_details ?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nEmployeeID", OdbcType.Int).Value = EmployeeID;
            m_CommandODBC.Parameters.Add("@dtStartDate", OdbcType.DateTime).Value = startDate;
            m_CommandODBC.Parameters.Add("@dtEndDate", OdbcType.DateTime).Value = EndDate;

            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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

    #region Get Insert Roaster Entry
    [WebMethod]
    public DataSet GetRoasterInsert(int EmployeeID, DateTime startDate, DateTime EndDate)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_roaster_insert ?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nEmployeeID", OdbcType.Int).Value = EmployeeID;
            m_CommandODBC.Parameters.Add("@dtStartDate", OdbcType.DateTime).Value = startDate;
            m_CommandODBC.Parameters.Add("@dtEndDate", OdbcType.DateTime).Value = EndDate;
            //m_CommandODBC.Parameters.Add("@nResultCode", OdbcType.Int).Direction = ParameterDirection.Output;
            //m_CommandODBC.Parameters.Add("@szResultString", OdbcType.VarChar, 100).Direction = ParameterDirection.Output;
            //m_CommandODBC.ExecuteNonQuery();

            //nResultCode = (int)m_CommandODBC.Parameters["@nResultCode"].Value;
            //strResult = (string)m_CommandODBC.Parameters["@szResultString"].Value;
            DataSet ds = new DataSet();
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }
        }
        catch (OdbcException ex)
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

    #region Get Update Roaster Entry and Day Employee Day chart
    [WebMethod]
    public DataSet UpdateRoasterChart(string xRoaster)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_roaster_update ?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@tRoaster", OdbcType.NVarChar).Value = xRoaster;
            //m_CommandODBC.Parameters.Add("@szResultString", OdbcType.VarChar, 500).Direction = ParameterDirection.Output;
            //m_CommandODBC.Parameters.Add("@nResultCode", OdbcType.Int).Direction = ParameterDirection.Output;

            //m_CommandODBC.ExecuteNonQuery();

            //nResultCode = (int)m_CommandODBC.Parameters["@nResultCode"].Value;
            //strResult = (string)m_CommandODBC.Parameters["@szResultString"].Value;
            DataSet ds = new DataSet();
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }
        }
        catch (OdbcException ex)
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

    #region Validate Case and task number
    public DataSet ValidateCaseNumber(string caseNo, string empid)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            strTemp = "SELECT top 1 id FROM crm_cases WHERE transaction_number='" + caseNo + "' AND Useable='Y' AND owner_id=" + empid;

            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(strTemp, m_Connection.oCon);
            m_DataAdapter.Fill(m_DataSet);

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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
    public DataSet ValidateTaskNumber(string taskNo, string empid)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            strTemp = "SELECT top 1 id FROM crm_tasks WHERE transaction_number='" + taskNo + "' AND Useable='Y' AND owner_id=" + empid;

            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(strTemp, m_Connection.oCon);
            m_DataAdapter.Fill(m_DataSet);

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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
    //jp 31-8-2013
    #region TimeSheet OD
    #region Detail TimeSheet OD
    public DataSet TimesheetODDetails(int nempId, DateTime dtfromDate, DateTime dtTodate, string sType)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_od_timesheet_details ?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nEmployeeId", OdbcType.Int).Value = nempId;
            m_CommandODBC.Parameters.Add("@dtFromDate", OdbcType.DateTime).Value = dtfromDate;
            m_CommandODBC.Parameters.Add("@dtTODate", OdbcType.DateTime).Value = dtTodate;
            m_CommandODBC.Parameters.Add("@szType", OdbcType.VarChar).Value = sType;
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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

    #region Insert Update Timesheet OD
    public DataSet TimesheetODInsertUpdate(ODTimeSheetVO ob)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_od_timesheet_insert_update ?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nId", OdbcType.Int).Value = ob.nId;
            m_CommandODBC.Parameters.Add("@szType", OdbcType.VarChar).Value = ob.sType;
            m_CommandODBC.Parameters.Add("@nEmpId", OdbcType.Int).Value = ob.nEmpid;
            m_CommandODBC.Parameters.Add("@dtFromDateTime", OdbcType.DateTime).Value = ob.fromDate;
            m_CommandODBC.Parameters.Add("@dtToDateTime", OdbcType.DateTime).Value = ob.toDate;
            m_CommandODBC.Parameters.Add("@nFromLocId", OdbcType.Int).Value = ob.nFromLoc;
            m_CommandODBC.Parameters.Add("@szFromLoc", OdbcType.VarChar).Value = ob.sFromLoc;
            m_CommandODBC.Parameters.Add("@nToLocId", OdbcType.Int).Value = ob.nToLoc;
            m_CommandODBC.Parameters.Add("@szToLoc", OdbcType.VarChar).Value = ob.sToLoc;
            m_CommandODBC.Parameters.Add("@szStatus", OdbcType.VarChar).Value = ob.sStatus;
            m_CommandODBC.Parameters.Add("@szActionType", OdbcType.VarChar).Value = ob.sActionType;
            m_CommandODBC.Parameters.Add("@nCaseId", OdbcType.Int).Value = ob.nCaseId;
            m_CommandODBC.Parameters.Add("@szCaseNumber", OdbcType.VarChar).Value = ob.sCaseNumber;
            m_CommandODBC.Parameters.Add("@nTaskId", OdbcType.Int).Value = ob.nTaskId;
            m_CommandODBC.Parameters.Add("@szTaskNumber", OdbcType.VarChar).Value = ob.sTaskNumber;
            m_CommandODBC.Parameters.Add("@szRemark", OdbcType.VarChar).Value = ob.sRemarks;
            m_CommandODBC.Parameters.Add("@szIP", OdbcType.VarChar).Value = ob.sIP;
            m_CommandODBC.Parameters.Add("@nCreatedBy", OdbcType.Int).Value = ob.nContactId;
            //m_CommandODBC.Parameters.Add("@nResultCode", OdbcType.Int).Direction = ParameterDirection.Output;
            //m_CommandODBC.Parameters.Add("@szResultString", OdbcType.VarChar, 100).Direction = ParameterDirection.Output;
            //m_CommandODBC.ExecuteNonQuery();

            //nResultCode = (int)m_CommandODBC.Parameters["@nResultCode"].Value;
            //strResult = (string)m_CommandODBC.Parameters["@szResultString"].Value;
            DataSet ds = new DataSet();
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }

        }
        catch (OdbcException ex)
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
    #region Delete TimeSheet
    public DataSet TimesheetODDelete(int timesheetId)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_od_timesheet_delete ?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nId", OdbcType.Int).Value = timesheetId;
            //m_CommandODBC.Parameters.Add("@nResultCode", OdbcType.Int).Direction = ParameterDirection.Output;
            //m_CommandODBC.Parameters.Add("@szResultString", OdbcType.VarChar, 100).Direction = ParameterDirection.Output;
            // m_CommandODBC.ExecuteNonQuery();
            //nResultCode = (int)m_CommandODBC.Parameters["@nResultCode"].Value;
            // strResult = (string)m_CommandODBC.Parameters["@szResultString"].Value;
            DataSet ds = new DataSet();
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }
        }
        catch (OdbcException ex)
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
    #endregion


    #region OutStation
    #region GetOutstationaails User Wise
    [WebMethod]
    public DataSet GetOutstationDetails(int nempId, DateTime dtfromDate, DateTime dtTodate)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        DataTable m_DataTable = new DataTable("OutstationDetails");
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_Outstation_details ?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nEmployeeId", OdbcType.Int).Value = nempId;
            m_CommandODBC.Parameters.Add("@dtFromDate", OdbcType.DateTime).Value = dtfromDate;
            m_CommandODBC.Parameters.Add("@dtTODate", OdbcType.DateTime).Value = dtTodate;
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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

    public DataSet InsertUpdateOutStaion(OutstationVO ob)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");
            m_CommandODBC = new OdbcCommand("EXEC TS_outstation_insert_update ?,?,?,?,?,?,?,?,?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nOutstationId", OdbcType.Int).Value = ob.nId;
            m_CommandODBC.Parameters.Add("@nEmpId", OdbcType.Int).Value = ob.nEmpid;
            m_CommandODBC.Parameters.Add("@nFromLocId", OdbcType.Int).Value = ob.nFromLoc;
            m_CommandODBC.Parameters.Add("@szFromLocName", OdbcType.VarChar).Value = ob.sFromLoc;
            m_CommandODBC.Parameters.Add("@nToLocId", OdbcType.Int).Value = ob.nToLoc;
            m_CommandODBC.Parameters.Add("@szToLocName", OdbcType.VarChar).Value = ob.sToLoc;
            m_CommandODBC.Parameters.Add("@dtFromDateTime", OdbcType.DateTime).Value = ob.fromDate;
            m_CommandODBC.Parameters.Add("@dtToDateTime", OdbcType.DateTime).Value = ob.toDate;
            m_CommandODBC.Parameters.Add("@szRemark", OdbcType.VarChar).Value = ob.sRemarks;
            m_CommandODBC.Parameters.Add("@nAmountRequired", OdbcType.Numeric).Value = ob.dAdvance;
            m_CommandODBC.Parameters.Add("@szIP", OdbcType.VarChar).Value = ob.sIP;
            m_CommandODBC.Parameters.Add("@nCreatedBy", OdbcType.VarChar).Value = ob.nContactId;
            //m_CommandODBC.Parameters.Add("@nResultCode", OdbcType.Int).Direction = ParameterDirection.Output;
            //m_CommandODBC.Parameters.Add("@szResultString", OdbcType.VarChar, 100).Direction = ParameterDirection.Output;
            //m_CommandODBC.ExecuteNonQuery();

            //nResultCode = (int)m_CommandODBC.Parameters["@nResultCode"].Value;
            //strResult = (string)m_CommandODBC.Parameters["@szResultString"].Value;
            DataSet ds = new DataSet();
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }

        }
        catch (OdbcException ex)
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


    #region Delete OutStation
    public DataSet OutStationDelete(int OutStationID)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_outstation_delete ?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nId", OdbcType.Int).Value = OutStationID;
            //m_CommandODBC.Parameters.Add("@nResultCode", OdbcType.Int).Direction = ParameterDirection.Output;
            // m_CommandODBC.Parameters.Add("@szResultString", OdbcType.VarChar, 100).Direction = ParameterDirection.Output;
            //nResultCode=  m_CommandODBC.ExecuteNonQuery();
            //nResultCode = (int)m_CommandODBC.Parameters["@nResultCode"].Value;
            //strResult = (string)m_CommandODBC.Parameters["@szResultString"].Value;
            DataSet ds = new DataSet();
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }
        }
        catch (OdbcException ex)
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

    #endregion

    #region Leave
    public DataSet InsertUpdateUserLeave(LeaveVO ob)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();

        // string strTemp = "";
        try
        {
            m_Connection.OpenDB("Galaxy");
            m_CommandODBC = new OdbcCommand("EXEC TS_leave_insert_update ?,?,?,?,?,?,?,?,?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nId", OdbcType.Int).Value = ob.nId;
            m_CommandODBC.Parameters.Add("@nEmpId", OdbcType.Int).Value = ob.nEmpid;
            m_CommandODBC.Parameters.Add("@szLocType", OdbcType.VarChar).Value = ob.sLocType;
            m_CommandODBC.Parameters.Add("@szRequestType", OdbcType.VarChar).Value = ob.sRequestType;
            m_CommandODBC.Parameters.Add("@dtFrom", OdbcType.DateTime).Value = ob.fromDate;
            m_CommandODBC.Parameters.Add("@dtTo", OdbcType.DateTime).Value = ob.toDate;
            m_CommandODBC.Parameters.Add("@szRemark", OdbcType.VarChar).Value = ob.sRemarks;
            m_CommandODBC.Parameters.Add("@szEmergencyNo", OdbcType.VarChar).Value = ob.EmergencyNo;
            m_CommandODBC.Parameters.Add("@szStatus", OdbcType.VarChar).Value = ob.sStatus;
            m_CommandODBC.Parameters.Add("@szIP", OdbcType.VarChar).Value = ob.sIP;
            m_CommandODBC.Parameters.Add("@nCreatedBy", OdbcType.Int).Value = ob.nContactId;
            m_CommandODBC.Parameters.Add("@szHalfLeave", OdbcType.VarChar).Value = ob.HalfLeave;
            //m_CommandODBC.Parameters.Add("@nResultCode", OdbcType.Int).Direction = ParameterDirection.Output;
            //m_CommandODBC.Parameters.Add("@szResultString", OdbcType.VarChar, 100).Direction = ParameterDirection.Output;
            //m_CommandODBC.ExecuteNonQuery();

            //nResultCode = (int)m_CommandODBC.Parameters["@nResultCode"].Value;
            //strResult = (string)m_CommandODBC.Parameters["@szResultString"].Value;
            DataSet ds = new DataSet();
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }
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
    //JP 26-8-2013
    #region  employee leave details
    /// <summary>
    /// get employee leave details
    /// </summary>
    /// <param name="nEmployeeId">Employee Id</param>
    /// <param name="dtStart">Month start time</param>
    /// <param name="dtEnd">Month End Time</param>
    /// <returns></returns>
    [WebMethod]
    public DataSet GetEmployeeLeave(int nEmployeeId, DateTime dtStart, DateTime dtEnd)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_leave_details ?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nEmployeeID", OdbcType.Int).Value = nEmployeeId;
            m_CommandODBC.Parameters.Add("@dtStartDate", OdbcType.DateTime).Value = dtStart;
            m_CommandODBC.Parameters.Add("@dtEndDate", OdbcType.DateTime).Value = dtEnd;
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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

    #region Delete Leave Entry Based on their ID
    [WebMethod]
    public DataSet DeleteLeaveEntry(int id)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        DataTable m_DataTable = new DataTable("LeaveEntry");

        try
        {
            m_Connection.OpenDB("Galaxy");
            m_CommandODBC = new OdbcCommand("EXEC TS_leave_delete ?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nId", OdbcType.Int).Value = id;
            //m_CommandODBC.Parameters.Add("@nResultCode", OdbcType.Int).Direction = ParameterDirection.Output;
            //m_CommandODBC.Parameters.Add("@szResultString", OdbcType.VarChar, 100).Direction = ParameterDirection.Output;
            //nResultCode = m_CommandODBC.ExecuteNonQuery();
            //nResultCode = (int)m_CommandODBC.Parameters["@nResultCode"].Value;
            //strResult = (string)m_CommandODBC.Parameters["@szResultString"].Value;
            DataSet ds = new DataSet();
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }
        }
        catch (OdbcException ex)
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
    #endregion

    #region Expanse


    [WebMethod]
    public DataSet GetExpenseMaster()
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC ts_mst_expense_Details", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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
    [WebMethod]
    public DataSet GetTSGeneral(string type)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC ts_mst_general_Details ?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@szName", OdbcType.VarChar).Value = type;
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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

    [WebMethod]
    public DataSet ExpanseInsertUpdate(string xRoaster, int nCreatedBy, string sIP)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_expenses_insert_update ?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@xExpense", OdbcType.NVarChar).Value = xRoaster;
            m_CommandODBC.Parameters.Add("@szIP", OdbcType.VarChar).Value = sIP;
            m_CommandODBC.Parameters.Add("@nCreatedBy", OdbcType.VarChar).Value = nCreatedBy;
            //m_CommandODBC.Parameters.Add("@szResultString", OdbcType.VarChar, 500).Direction = ParameterDirection.Output;
            //m_CommandODBC.Parameters.Add("@nResultCode", OdbcType.Int).Direction = ParameterDirection.Output;

            //m_CommandODBC.ExecuteNonQuery();

            //nResultCode = (int)m_CommandODBC.Parameters["@nResultCode"].Value;
            //strResult = (string)m_CommandODBC.Parameters["@szResultString"].Value;
            DataSet ds = new DataSet();
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }
        }
        catch (OdbcException ex)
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

    public DataSet ExpenseDelete(int OutStationID)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_expense_delete ?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nId", OdbcType.Int).Value = OutStationID;
            //m_CommandODBC.Parameters.Add("@nResultCode", OdbcType.Int).Direction = ParameterDirection.Output;
            //m_CommandODBC.Parameters.Add("@szResultString", OdbcType.VarChar, 100).Direction = ParameterDirection.Output;
            //nResultCode = m_CommandODBC.ExecuteNonQuery();
            //nResultCode = (int)m_CommandODBC.Parameters["@nResultCode"].Value;
            //strResult = (string)m_CommandODBC.Parameters["@szResultString"].Value;
            DataSet ds = new DataSet();
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }
        }
        catch (OdbcException ex)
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

    #region  employee leave details

    public DataSet GetEmployeeExpense(int nEmployeeId, DateTime dtStart, DateTime dtEnd,string type)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_expense_details ?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nEmployeeID", OdbcType.Int).Value = nEmployeeId;
            m_CommandODBC.Parameters.Add("@dtStartDate", OdbcType.DateTime).Value = dtStart;
            m_CommandODBC.Parameters.Add("@dtEndDate", OdbcType.DateTime).Value = dtEnd;
            m_CommandODBC.Parameters.Add("@type", OdbcType.VarChar).Value = type;
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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

    #endregion

    #region Machine Attandance
    [WebMethod]
    public DataSet MachinInOutInsertUpdate(string xRoaster,string type,int userid)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_in_out_insert_update ?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@xInOutTime", OdbcType.NVarChar).Value = xRoaster;
            m_CommandODBC.Parameters.Add("@szSyncType", OdbcType.VarChar).Value = type;
            m_CommandODBC.Parameters.Add("@szIP", OdbcType.VarChar).Value = strIPAddress;
            m_CommandODBC.Parameters.Add("@nCreatedBy", OdbcType.Int).Value = userid;
            //m_CommandODBC.Parameters.Add("@szResultString", OdbcType.VarChar, 500).Direction = ParameterDirection.Output;
            //m_CommandODBC.Parameters.Add("@nResultCode", OdbcType.Int).Direction = ParameterDirection.Output;

            //m_CommandODBC.ExecuteNonQuery();

            //nResultCode = (int)m_CommandODBC.Parameters["@nResultCode"].Value;
            //strResult = (string)m_CommandODBC.Parameters["@szResultString"].Value;
            DataSet ds = new DataSet();
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }
        }
        catch (OdbcException ex)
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

    #region Approval TS/OD/OutStation/Expense/Leave
    #region Get monthly Approval Details
    [WebMethod]
    public DataSet GetApproval(int EmployeeID, DateTime startDate, DateTime EndDate,string strStatus,int nUserId,string type)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_trn_approval ?,?,?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nEmployeeID", OdbcType.Int).Value = EmployeeID;
            m_CommandODBC.Parameters.Add("@dtFromDate", OdbcType.DateTime).Value = startDate;
            m_CommandODBC.Parameters.Add("@dtTODate", OdbcType.DateTime).Value = EndDate;
            m_CommandODBC.Parameters.Add("@szStatus", OdbcType.VarChar).Value = strStatus;
            m_CommandODBC.Parameters.Add("@nReportingToId", OdbcType.Int).Value = nUserId;
            m_CommandODBC.Parameters.Add("@szType", OdbcType.VarChar).Value = type;
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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
    #region Get monthly Approval Details
    [WebMethod]
    public DataSet GetApprovalDetails(string searchtype, int EmployeeID, DateTime startDate, DateTime EndDate,string strStatus,int userId,string type)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_trn_approval_details ?,?,?,?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nEmployeeID", OdbcType.Int).Value = EmployeeID;
            m_CommandODBC.Parameters.Add("@dtFromDate", OdbcType.DateTime).Value = startDate;
            m_CommandODBC.Parameters.Add("@dtTODate", OdbcType.DateTime).Value = EndDate;
            m_CommandODBC.Parameters.Add("@szType", OdbcType.VarChar).Value = searchtype;
            m_CommandODBC.Parameters.Add("@szStatus", OdbcType.VarChar).Value = strStatus;
            m_CommandODBC.Parameters.Add("@nReportingToId", OdbcType.Int).Value = userId;
            m_CommandODBC.Parameters.Add("@szPending", OdbcType.VarChar).Value = type;
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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

    #region Get Update Roaster Entry and Day Employee Day chart
    [WebMethod]
    public DataSet UpdateApprovalByReportedBy(string xApprove, string status, int empid, string empname, string type)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC ts_trn_approval_update ?,?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@xApproval", OdbcType.VarChar).Value = xApprove;
            m_CommandODBC.Parameters.Add("@nEmployeeId", OdbcType.Int).Value = empid;
            m_CommandODBC.Parameters.Add("@szEmployeeName", OdbcType.VarChar).Value = empname;
            m_CommandODBC.Parameters.Add("@szStatus", OdbcType.VarChar).Value = status;
            m_CommandODBC.Parameters.Add("@szType", OdbcType.VarChar).Value = type;
            //m_CommandODBC.Parameters.Add("@szResultString", OdbcType.VarChar, 100).Direction = ParameterDirection.Output;
            //m_CommandODBC.Parameters.Add("@nResultCode", OdbcType.Int).Direction = ParameterDirection.Output;

            //m_CommandODBC.ExecuteNonQuery();

            //nResultCode = (int)m_CommandODBC.Parameters["@nResultCode"].Value;
            //strResult = (string)m_CommandODBC.Parameters["@szResultString"].Value;
            DataSet ds = new DataSet();
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }
        }
        catch (OdbcException ex)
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


    #region Get monthly Approval Details HR
    [WebMethod]
    public DataSet GetApprovalHR(int EmployeeID, DateTime startDate, DateTime EndDate,string strStatus)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_trn_approval_hr ?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nEmployeeID", OdbcType.Int).Value = EmployeeID;
            m_CommandODBC.Parameters.Add("@dtFromDate", OdbcType.DateTime).Value = startDate;
            m_CommandODBC.Parameters.Add("@dtTODate", OdbcType.DateTime).Value = EndDate;
            m_CommandODBC.Parameters.Add("@szStatus", OdbcType.VarChar).Value = strStatus;

            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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

    #region Get monthly Approval Details HR
    [WebMethod]
    public DataSet GetApprovalDetailsHR(string type, int EmployeeID, DateTime startDate, DateTime EndDate,string strStatus)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_trn_approval_hr_details ?,?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nEmployeeID", OdbcType.Int).Value = EmployeeID;
            m_CommandODBC.Parameters.Add("@dtFromDate", OdbcType.DateTime).Value = startDate;
            m_CommandODBC.Parameters.Add("@dtTODate", OdbcType.DateTime).Value = EndDate;
            m_CommandODBC.Parameters.Add("@szType", OdbcType.VarChar).Value = type;
            m_CommandODBC.Parameters.Add("@szStatus", OdbcType.VarChar).Value = strStatus;
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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

    #region Get Update Roaster Entry and Day Employee Day chart
    [WebMethod]
    public DataSet UpdateApprovalByHR(string xApprove, string status, int empid, string empname, string type)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC ts_trn_approval_hr_update ?,?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@xApproval", OdbcType.VarChar).Value = xApprove;
            m_CommandODBC.Parameters.Add("@nEmployeeId", OdbcType.Int).Value = empid;
            m_CommandODBC.Parameters.Add("@szEmployeeName", OdbcType.VarChar).Value = empname;
            m_CommandODBC.Parameters.Add("@szStatus", OdbcType.VarChar).Value = status;
            m_CommandODBC.Parameters.Add("@szType", OdbcType.VarChar).Value = type;
            //m_CommandODBC.Parameters.Add("@szResultString", OdbcType.VarChar, 100).Direction = ParameterDirection.Output;
            //m_CommandODBC.Parameters.Add("@nResultCode", OdbcType.Int).Direction = ParameterDirection.Output;

            //m_CommandODBC.ExecuteNonQuery();

            //nResultCode = (int)m_CommandODBC.Parameters["@nResultCode"].Value;
            //strResult = (string)m_CommandODBC.Parameters["@szResultString"].Value;
            DataSet ds = new DataSet();
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }
        }
        catch (OdbcException ex)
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

    #region Get All HR Approval Details
    [WebMethod]
    public DataSet GetAllApproval(int EmployeeID, DateTime startDate, DateTime EndDate,string strType,string strStatus)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");
            m_CommandODBC = new OdbcCommand("EXEC TS_trn_approval_hr_details_All ?,?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nEmployeeID", OdbcType.Int).Value = EmployeeID;
            m_CommandODBC.Parameters.Add("@dtFromDate", OdbcType.DateTime).Value = startDate;
            m_CommandODBC.Parameters.Add("@dtTODate", OdbcType.DateTime).Value = EndDate;
            m_CommandODBC.Parameters.Add("@szType", OdbcType.VarChar).Value = strType;
            m_CommandODBC.Parameters.Add("@szStatus", OdbcType.VarChar).Value = strStatus;
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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

    #endregion

    #region Leave Type
    [WebMethod]
    public DataSet GetLeaveType(int leaveID, string type)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_leave_type_details ?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@szType", OdbcType.VarChar).Value = type;
            m_CommandODBC.Parameters.Add("@nLeaveId", OdbcType.Int).Value = leaveID;
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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
    [WebMethod]
    public DataSet GetTSForDay(string type)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_parameter_day ?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@szType", OdbcType.VarChar).Value = type;
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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


    [WebMethod]
    public DataSet CreateCalender(int locationId,int year)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_calender_insert ?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nYear", OdbcType.Int).Value = year;
            m_CommandODBC.Parameters.Add("@nLocationId", OdbcType.Int).Value = locationId;
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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
    [WebMethod]
    public DataSet CalenderHoliday(int locationId, int year)
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_calender_HolidayList ?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nYear", OdbcType.Int).Value = year;
            m_CommandODBC.Parameters.Add("@nLocationId", OdbcType.Int).Value = locationId;
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(m_DataSet);

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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

    [WebMethod]
    public List<dailyActivity> GetDailyActivity(int locationid, DateTime dt, string type)
    {
        List<dailyActivity> dailyactivity = new List<dailyActivity>();
        DateTime fromdate;
        DateTime todate;
        if (type == "M")
        {
            fromdate = new DateTime(dt.Year, dt.Month, 1, 0, 0, 0);
            todate = new DateTime(dt.Year, dt.Month, DateTime.DaysInMonth(dt.Year, dt.Month), 23, 59, 59);
        }
        else
        {
            fromdate = dt;
            todate = dt.AddHours(23).AddMinutes(59).AddSeconds(59);
        }
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_daily_activity ?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@dtFrom", OdbcType.DateTime).Value = fromdate;
            m_CommandODBC.Parameters.Add("@dtTo", OdbcType.DateTime).Value = todate;
            m_CommandODBC.Parameters.Add("@nAccountId", OdbcType.Int).Value = locationid;
            OdbcDataReader obj_result = m_CommandODBC.ExecuteReader();
            while (obj_result.Read())
            {
                dailyActivity obj = new dailyActivity();
                obj.contactId = Convert.ToInt32(obj_result["id"]);
                obj.coluntexpense = Convert.ToInt32(obj_result["countexpense"]);
                obj.contactName = obj_result["contact_full_name"].ToString();
                obj.countinout = Convert.ToInt32(obj_result["countinout"]);
                obj.countleave = Convert.ToInt32(obj_result["countLeave"]);
                obj.countod = Convert.ToInt32(obj_result["countOD"]);
                obj.countOutstation = Convert.ToInt32(obj_result["countOutstation"]);
                obj.counttimesheet = Convert.ToInt32(obj_result["counttimesheet"]);

                dailyactivity.Add(obj);
            }


            //OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            //m_DataAdapter.Fill(m_DataSet);

            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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
        return dailyactivity;
    }

    #region  Getting All Reporting with Id to column
    [WebMethod]
    public List<Contactslist> ContactList()
    {
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        List<Contactslist> contactlist = new List<Contactslist>();
        try
        {
            m_Connection.OpenDB("Galaxy");


            strTemp = "SELECT " + m_Connection.DB_NULL + "(crm_contacts.id,0) as id," +
                      m_Connection.DB_NULL + "(crm_contacts.contact_full_name,'')+'('+ RIGHT('0000'+CAST(crm_contacts.id as varchar(4)),4)+')' as name" +
                      " from crm_contacts inner join crm_accounts on crm_contacts.related_to_id=crm_accounts.id where  crm_contacts. Useable ='Y' and crm_contacts.contact_enabled='Y'" +
                      " and crm_accounts.cust_short_name='ison' order by ltrim(crm_contacts.contact_full_name)";

            m_CommandODBC = new OdbcCommand(strTemp, m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.Text;
            OdbcDataReader obj_result = m_CommandODBC.ExecuteReader();
            while (obj_result.Read())
            {
                Contactslist obj = new Contactslist();
                obj.Id = Convert.ToInt32(obj_result["id"]);
                obj.contact = obj_result["name"].ToString();
                contactlist.Add(obj);
            }
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
            LogMessage(strTemp + strResult, "ReportingToColumn", strParameters);
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
            LogMessage(strTemp + strResult, "ReportingToColumn", strParameters);
        }
        finally
        {
            m_Connection.CloseDB();
        }
        m_DataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return contactlist;
    }
    #endregion

    #region GetAllaccount filter by short name
    [WebMethod]
    public List<Account> isonAccount()
    {
        List<Account> accounts = new List<Account>();
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {

            m_Connection.OpenDB("Galaxy");
            strTemp = "Select id,cust_name from crm_accounts where cust_enabled='Y' and Useable ='Y' and cust_name !='' and cust_short_name='ison' order by cust_name";
            m_CommandODBC = new OdbcCommand(strTemp, m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.Text;
            OdbcDataReader obj_result = m_CommandODBC.ExecuteReader();
            while (obj_result.Read())
            {
                Account obj = new Account();
                obj.Id = Convert.ToInt32(obj_result["id"]);
                obj.sAccount = obj_result["cust_name"].ToString();
                accounts.Add(obj);
            }
            //  m_DataSet.Tables[0].TableName = "crm_accounts";
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
        {
            nResultCode = ex.ErrorCode;
            strResult = ex.Message;
            LogMessage(strTemp + strResult, "crm_accounts", strParameters);
        }
        catch (Exception ex)
        {
            nResultCode = -1;
            strResult = ex.Message;
            LogMessage(strTemp + strResult, "crm_accounts", strParameters);
        }
        finally
        {
            m_Connection.CloseDB();
        }
        m_DataSet.Tables.Add(m_Connection.GetResponseTable(nResultCode, strResult));
        return accounts;

    }
    #endregion

    #region Get Daily Activity  Details
    [WebMethod]
    public List<TarnsactionDetails> GetActivityDetails(string type, int EmployeeID, DateTime dt, string datetype)
    {
        List<TarnsactionDetails> trnDetails = new List<TarnsactionDetails>();
        DateTime fromdate;
        DateTime todate;
        if (datetype == "M")
        {
            fromdate = new DateTime(dt.Year, dt.Month, 1, 0, 0, 0);
            todate = new DateTime(dt.Year, dt.Month, DateTime.DaysInMonth(dt.Year, dt.Month), 23, 59, 59);
        }
        else
        {
            fromdate = dt;
            todate = dt.AddHours(23).AddMinutes(59).AddSeconds(59);
        }
        // DateTime EndDate = startDate.AddHours(23).AddMinutes(59).AddSeconds(59);
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        try
        {
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_trn_approval_details ?,?,?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nEmployeeID", OdbcType.Int).Value = EmployeeID;
            m_CommandODBC.Parameters.Add("@dtFromDate", OdbcType.DateTime).Value = fromdate;
            m_CommandODBC.Parameters.Add("@dtTODate", OdbcType.DateTime).Value = todate;
            m_CommandODBC.Parameters.Add("@szType", OdbcType.VarChar).Value = type;
            m_CommandODBC.Parameters.Add("@szStatus", OdbcType.VarChar).Value = "All";
            m_CommandODBC.Parameters.Add("@nReportingToId", OdbcType.Int).Value = 0;
         //   m_CommandODBC.Parameters.Add("@szPending", OdbcType.VarChar).Value = "";
            OdbcDataReader obj_result = m_CommandODBC.ExecuteReader();
            while (obj_result.Read())
            {
                TarnsactionDetails obj = new TarnsactionDetails();
                obj.Id = Convert.ToInt32(obj_result["id"]);
                obj.FromDt = Convert.ToDateTime(obj_result["FromDate"]);
                obj.Todt = Convert.ToDateTime(obj_result["ToDate"]);
                obj.Status = obj_result["Status"].ToString();
                obj.Remark = obj_result["Remarks"].ToString();
                obj.Approvalremark = obj_result["ApprovedRemark"].ToString();
                obj.Duration = Convert.ToDecimal(obj_result["Duration"]);
                obj.ToLocation = obj_result["ToLocation"].ToString();
                obj.Actiontype = obj_result["ApprovalType"].ToString();
                obj.Amount = Convert.ToDecimal(obj_result["claimed_amt"]);
                obj.ApproveAmt = Convert.ToDecimal(obj_result["approved_amt"] == DBNull.Value ?0 :obj_result["approved_amt"]);
                obj.HrRemark = obj_result["HRRemark"].ToString();
                obj.FromLocation = obj_result["FromLocation"].ToString();
                obj.Statuschange = Convert.ToBoolean(obj_result["statuschange"]);
                trnDetails.Add(obj);
            }
            //OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            //  m_DataAdapter.Fill(m_DataSet);
            nResultCode = 0;
            strResult = "Pass";
        }
        catch (OdbcException ex)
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
        return trnDetails;
    }
    #endregion

    #region For Client side

    #region Get Search TimeSheet/OD Working Details Emloyee Wise
    [WebMethod(EnableSession = true)]
    public List<Chart> GetMonthlyChart(int viewtype, int EmployeeID, DateTime dt)
    {
        List<Chart> chart = new List<Chart>();
        int nResultCode = -1;
        string strResult = "Fail - ";
        DataSet m_DataSet = new DataSet();
        DateTime fromdate = new DateTime(dt.Year, dt.Month, 1, 0, 0, 0);
        DateTime todate = new DateTime(dt.Year, dt.Month, DateTime.DaysInMonth(dt.Year, dt.Month), 23, 59, 59);

        int nUserID = Convert.ToInt32(HttpContext.Current.Session["contact_id"].ToString());
        try
        {
            DataSet ds = new DataSet();
            m_Connection.OpenDB("Galaxy");

            m_CommandODBC = new OdbcCommand("EXEC TS_chart_insert ?,?,?,?,?", m_Connection.oCon);
            m_CommandODBC.CommandType = CommandType.StoredProcedure;
            m_CommandODBC.Parameters.Add("@nEmployeeID", OdbcType.Int).Value = EmployeeID;
            m_CommandODBC.Parameters.Add("@dtStartDate", OdbcType.DateTime).Value = fromdate;
            m_CommandODBC.Parameters.Add("@dtEndDate", OdbcType.DateTime).Value = todate;
            m_CommandODBC.Parameters.Add("@szIP", OdbcType.VarChar).Value = strIPAddress;
            m_CommandODBC.Parameters.Add("@nCreatedBy", OdbcType.VarChar).Value = nUserID;
            OdbcDataAdapter m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
            m_DataAdapter.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                nResultCode = Convert.ToInt32(ds.Tables[0].Rows[0]["ResultCode"].ToString());// 0;// (int)m_CommandODBC.Parameters["@nResultCode"].Value;
                strResult = ds.Tables[0].Rows[0]["ResultString"].ToString();// (string)m_CommandODBC.Parameters["@szResultString"].Value;
            }
            if (nResultCode >= 0)
            {
                m_CommandODBC = new OdbcCommand("EXEC TS_chart_details ?,?,?,?", m_Connection.oCon);
                m_CommandODBC.CommandType = CommandType.StoredProcedure;
                m_CommandODBC.Parameters.Add("@nChartType", OdbcType.Int).Value = viewtype;
                m_CommandODBC.Parameters.Add("@nEmployeeID", OdbcType.Int).Value = EmployeeID;
                m_CommandODBC.Parameters.Add("@dtStartDate", OdbcType.DateTime).Value = fromdate;
                m_CommandODBC.Parameters.Add("@dtEndDate", OdbcType.DateTime).Value = todate;
                OdbcDataReader obj_result = m_CommandODBC.ExecuteReader();
                while (obj_result.Read())
                {
                    Chart obj = new Chart();
                    obj.Id = Convert.ToInt32(obj_result["id"]);
                    obj.WorkingDate = Convert.ToDateTime(obj_result["Working_Date"]);
                    obj.DayType = obj_result["chart_date_type"].ToString();
                    obj.Location = obj_result["chart_location_name"].ToString();
                    obj.Outstation = obj_result["outstation"].ToString();
                    obj.InTime = Convert.ToInt32(obj_result["in_time"]);
                    obj.OutTime = Convert.ToInt32(obj_result["out_time"]);
                    obj.DayRemark = obj_result["chart_date_remarks"].ToString();
                    obj.ModifyFlage = obj_result["chart_modify_flag"].ToString();
                    obj.OdCount = Convert.ToInt32(obj_result["ODCount"]);
                    obj.OdDuration = Convert.ToInt32(obj_result["ODDur"]);
                    obj.TSCount = Convert.ToInt32(obj_result["TSCount"]);
                    obj.TSDuration = Convert.ToInt32(obj_result["TSDur"]);
                    obj.ExtraDuration = Convert.ToInt32(obj_result["ExtraDuration"]);
                    obj.ExpClaimed = Convert.ToDecimal(obj_result["ExpClaimed"]);
                    obj.ExpApproved = Convert.ToDecimal(obj_result["ExpApproved"]);
                    chart.Add(obj);
                }


                m_DataAdapter = new OdbcDataAdapter(m_CommandODBC);
                m_DataAdapter.Fill(m_DataSet);
                nResultCode = 0;
                strResult = "Pass";
            }
        }
        catch (OdbcException ex)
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
        return chart;
    }
    #endregion


    #endregion


    [WebMethod(EnableSession = true)]
    public object GetMonthlychartDetail(int viewtype, int EmployeeID, DateTime dt)
    {
        List<Chart> ob = GetMonthlyChart(viewtype, EmployeeID, dt);
        var items = ob.Select(t => new
        {
            Date = t.WorkingDate.ToString("dd MMM yyyy"),
            Id = t.Id,
            DayRemark = t.DayRemark,
            DayType = t.DayType,
            ExpApproved = t.ExpApproved,
            ExpClaimed = t.ExpClaimed,
            Location=t.Location,
            InTime = t.InTime,
            OutTime = t.OutTime,
            OdCount = t.OdCount,
            OdDuration = t.OdDuration,
            TSCount = t.TSCount,
            TSDuration = t.TSDuration,
            ExtraDuration = t.ExtraDuration,
            Outstation = t.Outstation,
            ModifyFlage = t.ModifyFlage
        }).ToList();
        return items;

    }
}