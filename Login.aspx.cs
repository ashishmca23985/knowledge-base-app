using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using Telerik.Web.UI;
using System.Configuration;
using System.Net.NetworkInformation;
using System.IO;
using System.Data.SqlClient;

public partial class LoginPage : System.Web.UI.Page
{
    string macAddresses = "";
    protected void Page_Load(object sender, EventArgs e)
    {
      
            Page.Form.DefaultFocus = ctlLogin.FindControl("UserName").UniqueID;
            Page.Form.DefaultButton = ctlLogin.FindControl("Login").UniqueID;
            ctlLogin.Focus();
            //GetMAC();
    }

    protected void ctlLogin_Authenticate(object sender, AuthenticateEventArgs e)
    {
         Login();
        //if (macAddresses == "‎005056A35697")   // my 5435309B8C69
        //{
        //    Login();
        //}
        //else
        //{
        //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "SaveSuccess", "javascript:OnSaveSuccess('" + "', 'Sorry..Your Server can not Authenticate Licence !!');", true);
        //}
    }
    private void Login()
    {
        DataBase_New m_Connection = new DataBase_New();
        ctlLogin.Focus();
        try
        {
            string strUser = ((RadTextBox)ctlLogin.FindControl("UserName")).Text;
            string strPwd = ((RadTextBox)ctlLogin.FindControl("Password")).Text;

            string strSQL = "";

            SqlDataAdapter m_DataAdapterOdbc = null;
            DataTable dtTable = null;

            m_Connection.OpenDB("CRM");
            strSQL = "SELECT TOP 1 " +
                          "ISNULL(contact_role_id,0) As contact_role ," +  //MYSQL                           
                          "id as contact_id," +
                          "contact_login_id," +
                           "process," +
                          "contact_current_theme," +
                          "contact_full_name, " +
                           "contact_timezone_id as TimeZoneID," +
                          " contact_timezone_timespan as TimeZoneTimeSpan " +
                          " FROM CRM_contacts " +
                          "WHERE contact_login_id='" + strUser + "' " +
                          "AND contact_password='" + strPwd + "' " +
                          "AND ISNULL(contact_role_id,0) > 0 " +
                          "AND contact_enabled='Y' ";

            m_DataAdapterOdbc = new SqlDataAdapter(strSQL, m_Connection.oConSQL);
            dtTable = new DataTable("Login");
            m_DataAdapterOdbc.Fill(dtTable);
            if (dtTable.Rows.Count == 0)
            {
                ctlLogin.FailureText = "Invalid user or password";
                return;
            }
            else if (dtTable.Rows[0]["contact_role"].ToString() == "")
            {
                ctlLogin.FailureText = "No role assigned to user";
                return;
            }

            m_Connection.BeginTransaction();
            //	Expire existing sessions for the same user
            strSQL = "UPDATE CRM_User_Sessions " +
                "SET session_end_time = getdate()," +
                "session_active = 'N' " +
                "WHERE session_contact_id = " + dtTable.Rows[0]["contact_id"].ToString() + " " +
                "AND session_active <> 'N'";

            SqlCommand m_CommandODBC = new SqlCommand(strSQL, m_Connection.oConSQL, m_Connection.m_TransactionODBC);
            int nRows = m_CommandODBC.ExecuteNonQuery();
            m_CommandODBC.Dispose();

            //	Create new session 
            strSQL = "INSERT INTO CRM_User_Sessions (" +
                "session_start_time, " +
                "session_host, session_active,session_login_id," +
                "session_theme,session_role_id,session_contact_id,session_display_name,session_user_mode) " +
                "VALUES (getdate(),'" +
                Request.UserHostAddress + "','Y','" + strUser + "'," +
                "'" + dtTable.Rows[0]["contact_current_theme"].ToString() + "','" + dtTable.Rows[0]["contact_role"].ToString() + "'," +
                dtTable.Rows[0]["contact_id"].ToString() + ",'" + dtTable.Rows[0]["contact_full_name"].ToString() + "', 'Invisible')";

            m_CommandODBC = new SqlCommand(strSQL, m_Connection.oConSQL, m_Connection.m_TransactionODBC);
            nRows = m_CommandODBC.ExecuteNonQuery();
            m_CommandODBC.Dispose();

            if (nRows != 1)
            {
                ctlLogin.FailureText = "Fail - Unable to create sessions";
                return;
            }

            //  Get Identity Column
            nRows = 0;
            strSQL = "SELECT @@identity AS idty";

            m_CommandODBC = new SqlCommand(strSQL, m_Connection.oConSQL, m_Connection.m_TransactionODBC);
            int nSessionId = Convert.ToInt32(m_CommandODBC.ExecuteScalar());
            m_CommandODBC.Dispose();

            if (nSessionId <= 0)
            {
                ctlLogin.FailureText = "Fail - Unable to get identity column";
                m_Connection.Rollback();
                return;
            }

            m_CommandODBC.Dispose();
            m_Connection.Commit();

            Session["contact_id"] = dtTable.Rows[0]["contact_id"].ToString();
            Session["login_id"] = dtTable.Rows[0]["contact_login_id"].ToString();
            Session["login_name"] = dtTable.Rows[0]["contact_full_name"].ToString();
            Session["login_pwd"] = strPwd;
            Session["role_id"] = dtTable.Rows[0]["contact_role"].ToString();
            Session["theme"] = dtTable.Rows[0]["contact_current_theme"].ToString();
            Session["host_ip"] = Request.UserHostAddress;

            Session["LoggedIn"] = true;
            Session["Session_ID"] = nSessionId;
            Session["FAQsProcess"] = dtTable.Rows[0]["process"].ToString(); ;

            Response.Redirect("HomePage.aspx", false);
        }
        catch (SqlException ex)
        {
            m_Connection.Rollback();
            ctlLogin.FailureText = ex.Message;
        }
        catch (Exception ex)
        {
            m_Connection.Rollback();
            ctlLogin.FailureText = ex.Message;
        }
        finally
        {
            m_Connection.CloseDB();
        }
    }

    private string GetMAC()
    {
        foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (nic.OperationalStatus == OperationalStatus.Up)
            {
                macAddresses += nic.GetPhysicalAddress().ToString();
                break;
            }
        }
        return macAddresses;
    }
}

