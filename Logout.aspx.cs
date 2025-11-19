using System;
using System.Data;

public partial class Logout : System.Web.UI.Page
{    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            FrameworkWS objFrameworkWS = new FrameworkWS();
            int SessionID = Convert.ToInt32(Session["Session_ID"]);
            int UserID = Convert.ToInt32(Session["contact_id"]);
            objFrameworkWS.DisposeSession(SessionID, UserID); 
            Response.Buffer = true;
            Response.Expires = -1000;
            Response.CacheControl = "no-cache";
            Session.Clear();
            Session.RemoveAll();
            Session.Abandon();
            divMessage.InnerText = "You have been successfully logged out.";
        }
    }
}
