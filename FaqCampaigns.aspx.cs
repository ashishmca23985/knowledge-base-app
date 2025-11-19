using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.IO;
using Telerik.Web.UI;
using System.Data.SqlClient;

public partial class Campaigns : ThemeBase
{
    private DataBase m_Connection = null;
    private DataTable dtReports = null;
    ReportWS reportws = new ReportWS();
    string nRoleId = "";
    string FAQsProcess = "";

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        //lblMessage.Text = "";
        if (Session["FAQsProcess"].ToString() != null)
        {
            FAQsProcess = Session["FAQsProcess"].ToString();
        }
        if (!this.IsPostBack)
        {
            this.BindRepeater();
        }
    }

    public void BindRepeater()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = reportws.BindRepeater(FAQsProcess);
            rptAccordian.DataSource = ds;
            rptAccordian.DataBind();

            if (Convert.ToInt64(ds.Tables["Response"].Rows[0]["ResultCode"]) != 0)
            {
                //LogMessage(ds.Tables["Response"].Rows[0]["ResultString"].ToString(), 1);
                //return;
            }
        }
        catch (Exception ex)
        {
            LogMessage(ex, 1);
        }
    }

    //private void ()
    //{
    //    string constr = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
    //    using (SqlConnection con = new SqlConnection(constr))
    //    {
    //        using (SqlCommand cmd = new SqlCommand())
    //        {
    //            cmd.CommandText = "select Title, Content from AccordianContent";
    //            cmd.Connection = con;
    //            con.Open();
    //            rptAccordian.DataSource = cmd.ExecuteReader();
    //            rptAccordian.DataBind();
    //            con.Close();
    //        }
    //    }
    //}
    #endregion
    #region Log Message
    void LogMessage(Exception e, Int32 param)
    {
        if (param == 1)
        {
            lblMessage.Text = e.Message;
            lblMessage.ForeColor = System.Drawing.Color.Red;
        }
        else
        {
            lblMessage.Text = e.Message;
            lblMessage.ForeColor = System.Drawing.Color.Green;
        }
    }
    #endregion
}
