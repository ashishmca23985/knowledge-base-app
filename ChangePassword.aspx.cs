using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Xml;

public partial class ChangePassword : ThemeBase
{
    string strResult = string.Empty;
    ReportWS reportws = new ReportWS();

    protected void Page_Load(object sender, System.EventArgs e)
    {
    }   

    #region Log Message
    void LogMessage(string Message, Int32 param)
    {
        lblMessage.Text = Message;
        if (param == 1)
            lblMessage.CssClass = "error";
        else
            lblMessage.CssClass = "success";
    }
    #endregion

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtNewPwd.Text != txtConfirmPwd.Text)
            {
                LogMessage("Confirm Password is not same !", 2);
                return;
            }
            DataSet ds = reportws.UpdatePassword(txtNewPwd.Text.Trim() ,Session["login_id"].ToString());

            if (Convert.ToInt32(ds.Tables["Response"].Rows[0]["ResultCode"].ToString()) > 0)
            {
                lblMessage.Text = "Password Reset Successfully !! ";
                //LogMessage(ds.Tables["Response"].Rows[0]["ResultString"].ToString(), 1);
               
            }

            //LogMessage(ds.Tables["Response"].Rows[0]["ResultString"].ToString(), Convert.ToInt32(ds.Tables["Response"].Rows[0]["ResultCode"]));
            //lblMessage.Text = "Password Reset Successfully !! ";

        }
        catch (Exception ex)
        {
            LogMessage(ex.Message, 1);
        }
    }
}
