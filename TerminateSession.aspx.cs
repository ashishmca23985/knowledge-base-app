using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using Telerik.Web.UI;
using System.Configuration;

public partial class TerminateSession : ThemeBase
{
    DataBase_New m_Connection = new DataBase_New();
    string strSQL="";
    SqlDataAdapter m_DataAdapterOdbc;
    DataTable dtTable;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!(Page.IsPostBack))
        {
            lblErrorMessage.Visible = false;
            fillgrid();
        }
    }
    public void fillgrid()
    {
        try
        {
            m_Connection.OpenDB("CRM");
            strSQL ="Exec spGetActiveUser " + TB_nContactID.ToString();
            m_DataAdapterOdbc = new SqlDataAdapter(strSQL, m_Connection.oConSQL);
            dtTable = new DataTable("ActiveUser");
            m_DataAdapterOdbc.Fill(dtTable);
            grdActiveUser.DataSource = dtTable;
            grdActiveUser.DataBind();
        }
        catch (Exception ex)
        {
            lblErrorMessage.Visible = true;
            lblErrorMessage.Text = "Error:-" + ex.Message.ToString();
        }
    }
    protected void grdActiveUser_ItemCommand(object sender, GridCommandEventArgs e)
    {
        int nid;
        if (int.TryParse((grdActiveUser.MasterTableView.DataKeyValues[e.Item.ItemIndex]["id"].ToString()),out nid))
        {
            m_Connection.OpenDB("CRM");
            strSQL = "EXEC SPDeactiveUser " +nid.ToString()+"";
            m_DataAdapterOdbc = new SqlDataAdapter(strSQL, m_Connection.oConSQL);
            dtTable = new DataTable("ActiveUser");
            m_DataAdapterOdbc.Fill(dtTable);
            grdActiveUser.DataSource = dtTable;
            grdActiveUser.DataBind();
        }
        fillgrid();
    }
    protected void Timer1_Tick(object sender, EventArgs e)
    {
        fillgrid();
    }
}
