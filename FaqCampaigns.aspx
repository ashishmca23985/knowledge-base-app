<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FaqCampaigns.aspx.cs" Inherits="Campaigns" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">

    <title>FAQs</title>


    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.7.2/jquery.min.js"></script>
    <script src="http://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.9/jquery-ui.js" type="text/javascript"></script>
    <link href="http://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.9/themes/start/jquery-ui.css"
        rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(function () {
            $("#dvAccordian").accordion();
        });
    </script>

</head>


<body>
    <form id="Form1" runat="server">
         <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="rdgLookup">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lblMessage" />
                 
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>

        <table width="100%">
            <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" Font-Bold="True">&nbsp;</asp:Label>
                        </td>
                    </tr>

            <tr>
                <td>
                    <div id="dvAccordian" style="width: 100% ;font-family:Calibri " >
                        <asp:Repeater ID="rptAccordian" runat="server">
                            <ItemTemplate>
                                <h4>
                                    <%# Eval("lookup_code") %></h4>
                                <div style="width: 100% ;font-family:Calibri ">
                                    <p>
                                        <%# Eval("lookup_value") %>
                                    </p>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </td>
            </tr>

        </table>
        <%-- <table width="100%">
            <tr>
                <td align="center">
                    <img src="Images/UNDERDEVEOPMENT.jpg"  />

                </td>
            </tr>

        </table>--%>
    </form>
</body>
</html>
