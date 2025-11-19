<%@ Application Language="C#" %>
<script runat="server">
    void Application_Start(object sender, EventArgs e) 
    {
        //--Initialise App. variable for Telerik DLL
        Application["Telerik.Web.UI.Key.Yellowstone"] = "Yellowstone";
        Application["Themes"] = "Green,Orange,Outlook,Pink,Glow,Yellowstone,Black,Transparent";
    }
    void Application_End(object sender, EventArgs e)
    {
    }
    void Application_Error(object sender, EventArgs e)
    {
    }
    void Session_Start(object sender, EventArgs e)
    {
        Session["Session_id"] = "0";
    }
    void Session_End(object sender, EventArgs e) 
    {
        if (Session["Session_ID"] != null && !string.IsNullOrEmpty(Session["Session_ID"].ToString()))
        {
            FrameworkWS objFrameworkWS = new FrameworkWS();
            int SessionID = Convert.ToInt32(Session["Session_ID"]);
            int UserID = Convert.ToInt32(Session["contact_id"]);
            objFrameworkWS.DisposeSession(SessionID, UserID);
        }
    }
</script>
