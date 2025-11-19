<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="ChangePassword" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Change Password</title>
    <meta http-equiv="Pragma" content="no-cache">
    <meta http-equiv="Cache-Control" content="no-cache, must-revalidate">
    <meta http-equiv="Expires" content="Mon, 4 Feb 2008 05:00:00 GMT">

    <script type="text/javascript" src="../Scripts/Vb.js"></script>
</head>
<script type="text/javascript">
      
		//---------Change Password
        function ChangePwd() 
        {
            try
            {
                 var szOldPwd = $find("<%=txtOldPwd.ClientID %>").get_value();
			    var szNewPwd = $find("<%=txtNewPwd.ClientID %>").get_value();
			    var szCnfPwd = $find("<%=txtConfirmPwd.ClientID %>").get_value();
    		    if (szOldPwd == "")
			    {
				    alert("Please enter old password!");
				    return false;
			    }		    
			    else if (szNewPwd == "")
			    {
				    alert("Please enter new password!");
				    return false;
			    }
			    else if (szCnfPwd == "")
			    {
				    alert("Please confirm the new password!");
				    return false;
			    }
			    else if(szNewPwd != szCnfPwd)
			    {
				    alert("Passwords do not match!");
				    return false;
			    }
			    __doPostBack("<%=btnChangePwd.ClientID %>","");
            }
            catch(e)
            {
                alert("File - ChangePassword.aspx\r\nMethod - ChangePwd\n" + e);
                return;
            }
        }
    </script>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnChangePwd">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lblMessage" />
                    <telerik:AjaxUpdatedControl ControlID="txtOldPwd" LoadingPanelID="RadPanel" />
                    <telerik:AjaxUpdatedControl ControlID="txtNewPwd" />
                    <telerik:AjaxUpdatedControl ControlID="txtConfirmPwd" />
                </UpdatedControls>
            </telerik:AjaxSetting>             
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadAjaxLoadingPanel ID="RadPanel" runat="server" Height="75px" Width="75px"
        Transparency="50">
        <img alt="Loading..." src='../Images/LoadingProgressBar.gif' style="border: 0;" />
    </telerik:RadAjaxLoadingPanel>
    <table class="aspxMainTable">
        <tr>
            <th class="tdMainHeader1">
                <img src="../Images/pwd.gif" align="Password" />
                Change Password
            </th>
        </tr>
        <tr>
            <td>
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table>
                    <tr>
                        <td class="tdHeader">
                            Old Password 
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOldPwd" onpaste="return false;" TextMode="Password"
                                Skin="Office2007" Width="150px" runat="server" MaxLength="15">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdHeader">
                            New Password 
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtNewPwd" onpaste="return false;" TextMode="Password"
                                Skin="Office2007" Width="150px" runat="server" MaxLength="15">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdHeader">
                            Confirm Password 
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtConfirmPwd" onpaste="return false;" TextMode="Password"
                                Skin="Office2007" Width="150px" runat="server" MaxLength="15">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="left">                            
                        </td>
                        <td>
                            <asp:Button ID="btnChangePwd" runat="server" onclick="Button1_Click" 
                            Text="Change Password" OnClientClick="return ChangePwd();"  />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
