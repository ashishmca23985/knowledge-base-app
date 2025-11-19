<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ShowObject.aspx.cs" Inherits="ShowObject" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    
     <meta http-equiv="Pragma" content="no-cache" />
    <meta http-equiv="Cache-Control" content="no-cache, must-revalidate" />
    <meta http-equiv="Expires" content="-1" />
</head>
<telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">

    <script type="text/javascript">
        function RefreshRecentItems() {
            if (window.parent != null) {
                window.parent.RefreshRecentItems();
            }
        }

        // this is function is called from Tabs like CaseGeneral/ TaskGeneral etc
        function OnObjectSave(CreateNewObject) {
            RefreshRecentItems();
            if (CreateNewObject == 'Y') {
                window.parent.OpenItem("ShowObject.aspx?ID=0&ObjectType=<%=objectType%>&Source=<%=sourceId %>&SourceType=<%=sourceType %>");
            }
            else {
                var objectType = "<%=objectType%>";
                var objectId = "<%=objectId%>";
                //  FrameworkWS.GetCustomTab(objectType, objectId, GetCustomTabSuccess, OnError, onServerRequestTimeOut);
            }
        }

        function GetCustomTabSuccess(result) {
            try {
                var responseCode = result.Response.rows[0].ResultCode;
                var responseString = result.Response.rows[0].ResultString;
                if (responseCode < 0) {
                    alert(responseString);
                    return;
                }
                var tabStrip = $find("<%= rdTabCommon.ClientID %>");
                if (tabStrip) {
                    var tab = tabStrip.findTabByValue('Custom');
                    if (tab) {
                        var prevTitle = tab.get_text();
                        var newTitle = result.Data.rows[0].TabName;
                        if (newTitle == "" || newTitle == null)
                            newTitle = "Custom";
                        if (prevTitle != newTitle) {
                            tab.set_text(newTitle);
                            var customFrame = document.getElementById("ifcustom");
                            var url = result.Data.rows[0].TabUrl;
                            if (url != "" && url != null) {
                                url = url.replace("#ID#", "<%=objectId%>");
                                customFrame.src = url;
                            }
                        }
                    }
                }
            }
            catch (e) {
                alert("File - ShowObject.aspx\r\nMethod - GetCustomTabSuccess\n" + e.description);
            }
        }
        function onServerRequestTimeOut() {
            alert('Server request timeout');
        }
        function OnError(args) {
            alert(args._message);
        }
        function OpenAlertWindow() {
            try {

                var objectID = '<%=objectId %>';
                var objectType = '<%=objectType %>';

                var url = 'SendAlerts.aspx?ObjectType=' + objectType + '&ObjectID=' + objectID;

                var v = radopen(url);
                v.set_modal(true);
                v.moveTo(250, 60)
                //v.center();
                v.setSize(900, 500); //height, width
                //v.add_close(onWindowClose);
            }
            catch (e) {
                alert("Error:- Page -> CaseGeneral.aspx -> Method -> 'OpenAlertWindow' \n Description:- \n" + e.description);
                return false;
            }
        }
    </script>

</telerik:RadCodeBlock>
<body>
    <form id="frmCommon" runat="server">
    <asp:ScriptManager ID="sm" runat="server">
        <Services>
            <asp:ServiceReference Path="~/Services/FrameworkWS.asmx" />
        </Services>
    </asp:ScriptManager>
    <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="rdgCampaigns">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdgCampaigns" LoadingPanelID="RadAjaxLoadingPanel1" />
                    <telerik:AjaxUpdatedControl ControlID="RadToolTipManager1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch" EventName="Click">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="lblMessage" />
                    <telerik:AjaxUpdatedControl ControlID="lblHeader" />
                    <telerik:AjaxUpdatedControl ControlID="rdgCampaigns" LoadingPanelID="RadAjaxLoadingPanel1" />
                    <telerik:AjaxUpdatedControl ControlID="RadToolTipManager1" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server">
        <img id="imgProgress" alt="Loading..." src="Images/loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <table width="100%" cellspacing="0">
        <tr class="trHeader">
            <th class="tdSubHeader">
                Campaign Details
            </th>
        </tr>
    </table>
    <table width="100%" cellpadding="1" cellspacing="0">
        <tr>
            <th id="thCaption" runat="server" class="tdMainHeader1">
                <asp:Label ID="lblCaption" runat="server"></asp:Label>
            </th>
            <th style="text-align: right; width: 50%;" class="tdMainHeader1">
            </th>
        </tr>
        <tr>
            <td colspan="2">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <telerik:RadTabStrip ID="rdTabCommon" runat="server" ReorderTabsOnSelect="false"
                    MultiPageID="rdMPCommon" SelectedIndex="0" Height="100%" Align="Justify">
                    <Tabs>
                        <telerik:RadTab Text="General" >
                        </telerik:RadTab>
                    
                    </Tabs>
                    
                </telerik:RadTabStrip>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <telerik:RadMultiPage ID="rdMPCommon" runat="server" Height="100%" SelectedIndex="0">
                <telerik:RadPageView ID="RadPageView1" runat="server" Height="700px" ></telerik:RadPageView>
                </telerik:RadMultiPage>
            </td>
        </tr>
    </table>
    <telerik:RadWindowManager VisibleStatusbar="false" Width="450" Height="400" DestroyOnClose="true"
        ID="RadWindowManager1" runat="server" Modal="true" Animation="None">
    </telerik:RadWindowManager>
    </form>
</body>
</html>
