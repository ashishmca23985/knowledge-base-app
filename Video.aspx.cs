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

    #region Page Load
    protected void Page_Load(object sender, EventArgs e)
    {
        lblMessage.Text = "";

        if (IsPostBack)
            return;
        BindGrid("");
        
        if (Session["role_id"]!="")
        {
            nRoleId = Session["role_id"].ToString();
        }
        if(nRoleId !="1")
        {
            //btnSave.Visible = false;
        }
    }
    #endregion

    
    protected void OnAjaxUpdate(object sender, ToolTipUpdateEventArgs args)
    {
       
    }
    private void BindGrid(string strContent)
    {
        string CS = ConfigurationManager.ConnectionStrings["CRM"].ConnectionString;
        using (SqlConnection con = new SqlConnection(CS))
        {
            SqlCommand cmd = new SqlCommand("spGetAllVideos", con);
            cmd.Parameters.AddWithValue("@Content", strContent);
            cmd.Parameters.AddWithValue("@Process", strContent);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            GridView1.DataSource = cmd.ExecuteReader();
            GridView1.DataBind();
        }
    }

    #region Log Message
    void LogMessage(string errorMessage, Int32 param)
    {
        lblMessage.Text = errorMessage;
        if (param == 1)
            lblMessage.CssClass = "error";
        else
            lblMessage.CssClass = "success";
    }
    #endregion

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        if (FileUpload1.PostedFile != null)
        {
            try
            {
                string FileName = Path.GetFileName(FileUpload1.PostedFile.FileName);
                FileUpload1.PostedFile.SaveAs(Server.MapPath("UploadVideos/" + FileName));

                string CS = ConfigurationManager.ConnectionStrings["CRM"].ConnectionString;
                using (SqlConnection con = new SqlConnection(CS))
                {
                    SqlCommand cmd = new SqlCommand("spInsertVideo", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    cmd.Parameters.AddWithValue("@Name", FileName);
                    cmd.Parameters.AddWithValue("@Video_Path", "UploadVideos/" + FileName);
                    cmd.ExecuteNonQuery();
                    BindGrid("");
                    lblMessage.Text = "Your file uploaded successfully";
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Your file not uploaded : - "+ ex.Message +"";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    protected void txtContent_TextChanged(object sender, EventArgs e)
    {
        BindGrid(txtContent.Text.Trim());
       
    }
}

