<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HomePage.aspx.cs" EnableEventValidation="false"
    ValidateRequest="false" Inherits="HomePage" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title runat="server" id="pagetitle">Home</title>
    <link rel="shortcut icon" href="Images/yellow.png" type="image/x-icon" />
    <link href="CommonStyleSheet/Common.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .HideControl
        {
            display: none;
        }
        html, body, form
        {
            height: 100%;
            margin: 0px;
            padding: 0px;
            overflow: auto;
        }
        .RadTabStrip .rtsLink img
        {
            border: 0;
            position: relative;
            right: -2px;
            margin-top: 3px;
        }
        .RadToolBar .rtbInner {
            padding: 1px !important;
            background: #0D21A1 !important;
            border: none !important;
        }
    .RadToolBar_WebBlue .rtbMiddle {
    border-radius: 0px !important; 
    border: 0px !important;
    background: none !important;
}
.RadMenu ul.rmRootGroup {
    display: block ;
    background: yellow !important;
    border: none !important;
}
.RadMenu .rmHorizontal .rmText {
    font-weight: 700 !important;
    padding: 0 12px 1px 0 !important;
    color: #000 !important;
}
a{
    color: #000;
}
.RadSplitter_WebBlue .rspPane{
        background: yellow !important;
}
th {
    color: #fff;
}
        .tdSubHeader {
    text-align: left;
    font: bold 13px/11px "Calibri" ,Calibri;
    color: #fff !important;
}
    </style>

</head>
<telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">

    <script type="text/javascript" language="javascript">
        function pageLoad(sender, args) {
            try {
                if (args._isPartialLoad == false) {
                    var height = getDocHeight();
                    var control = $find("<%= radSplitter.ClientID %>");
                    control.set_height(height - 100);
                }
            }
            catch (e) {
                window.status = "Exception in PageLoad[Homepage.aspx]-" + e.description;
                return;
            }
        }

        //--Close Session (Call Logout.aspx) on the basis of bLogout
        function TerminateSession() {
            try {
                document.location.href = "Logout.aspx";
            }
            catch (e) {
                window.status = "Exception in TerminateSession[Homepage.aspx]-" + e.description;
                return;
            }
        }

        function EnableDisable(code, flag, data, control) {
            try {
                if (code == 1)
                    $get("tdMessage").className = "error";
                else
                    $get("tdMessage").className = "success";

                if (flag == true) {
                    $get("tdMessage").innerHTML = strTemp;
                }
                else {
                    if (data != undefined)
                        $get("tdMessage").innerHTML = data;
                    else
                        $get("tdMessage").innerHTML = "";
                }
            }
            catch (e) {
                alert("File - HomePage.aspx\r\nMethod - EnableDisable\n" + e.description);
            }
        }

        function rdMenu_ItemClick(sender, args) {
            var item = args.get_item();
            if (item.get_text() == "Logout")
                TerminateSession();
            else if (args.get_item().get_value() != null && args.get_item().get_value() != "")
                OpenItem(args.get_item().get_value(), args._item.get_text());
        }

        function toolbarMain_ButtonClick(sender, args) {
            OpenItem(args.get_item().get_value(), args._item.get_text());
        }

        function OpenItem(URL, Name) {
            try {
                AddTab(URL, Name);
            }
            catch (e) {
                alert("File - HomePage.aspx\r\nMethod - OpenItem\n" + e.description);
            }
        }

        function DeleteSelectedTab(name, newname) {
            var tabStrip = $find("<%= rdMainTabStrip.ClientID %>");
            var multiPage = $find("<%= rdMainPageView.ClientID %>");
            var newtab = tabStrip.findTabByText(newname);
            var tab = tabStrip.findTabByText(name);
            if (tab) {
                var pageView = tab.get_pageView();
                multiPage.get_pageViews().remove(pageView);
                tabStrip.get_tabs().remove(tab);
            }
            if (newtab) {
                if (newtab) {
                    pageView = newtab.get_pageView();
                    pageView.set_selected(true);
                    pageView.show();
                    newtab.set_selected(true);
                }
            }
        }

        var tabcount = 1;
        function AddTab(url, name) {
            var tabStrip = $find("<%= rdMainTabStrip.ClientID %>");

            var tab = tabStrip.findTabByText(name);
            if (tab) {
                tab.set_selected(true);
                return;
            }
            tab = new Telerik.Web.UI.RadTab();
            tab.set_text(name);

            var multiPage = $find("<%= rdMainPageView.ClientID %>");
            var pageView = new Telerik.Web.UI.RadPageView();
            pageView.set_id(tabcount);
            multiPage.get_pageViews().add(pageView);
            tab.set_pageViewID(tabcount);
            tabStrip.get_tabs().add(tab);
            pageView.set_contentUrl(url);
            pageView.get_element().style.height = "690px";
            pageView.set_selected(true);
            tab.set_selected(true);
            tabcount += 1;
            AttachCloseImage(tab, "images/close.gif");
            return;
        }

        function getDocHeight() {
            var D = document;
            return Math.max(
            Math.max(D.body.scrollHeight, D.documentElement.scrollHeight),
            Math.max(D.body.offsetHeight, D.documentElement.offsetHeight),
            Math.max(D.body.clientHeight, D.documentElement.clientHeight)
        );
        }

        function CreateCloseImage(closeImageUrl) {
            var closeImage = document.createElement("img");
            closeImage.src = closeImageUrl;
            closeImage.alt = "Close this tab";
            return closeImage;
        }

        function AttachCloseImage(tab, closeImageUrl) {
            var closeImage = CreateCloseImage(closeImageUrl);
            closeImage.AssociatedTab = tab;
            closeImage.onclick = function(e) {
                if (!e) e = event;
                if (!e.target) e = e.srcElement;

                DeleteTab(tab);

                e.cancelBubble = true;
                if (e.stopPropagation) {
                    e.stopPropagation();
                }

                return false;
            }
            tab.get_innerWrapElement().appendChild(closeImage);
        }

        function DeleteTab(tab) {
            var tabStrip = $find("<%= rdMainTabStrip.ClientID %>");
            var multiPage = $find("<%= rdMainPageView.ClientID %>");

            var tabToSelect = tab.get_nextTab();
            if (!tabToSelect)
                tabToSelect = tab.get_previousTab();

            var pageView = tab.get_pageView();
            multiPage.get_pageViews().remove(pageView);

            var pageViews = multiPage.get_pageViews();
            for (var i = 0; i < pageViews.get_count(); i++) {
                pageViews.getPageView(i).hide();
            }

            tabStrip.get_tabs().remove(tab);

            if (tabToSelect) {
                pageView = tabToSelect.get_pageView();
                pageView.set_selected(true);
                pageView.show();
                tabToSelect.set_selected(true);
            }
        }

        //function OpenItemHotels() {
        //    try {
        //        window.parent.OpenItem('Campaign.aspx', '');
        //        return false;
        //    }
        //    catch (e) {
        //        alert("File - HomePage.aspx\r\nMethod - OpenItem\n" + e.description);
        //    }
        //}
        function CampaignOpen(Id, name) {
            try {
                window.parent.OpenItem('ShowObject.aspx?ID=' + Id + '&ObjectType=&Source=&SourceType=', 'Briefing[' + name + ']');
                return false;
            }
            catch (e) {
                alert("Error:- Page -> Campaigns.aspx -> Method -> 'CampaignOpen' \n Description:- \n" + e.description);
                return false;
            }
        }
        function Campaign() {
            try {
                window.parent.OpenItem('General/Campaign.aspx?ID=0', 'New Briefing');
                return false;
            }
            catch (e) {
                alert("Error:- Page -> Campaigns.aspx -> Method -> 'Briefing' \n Description:- \n" + e.description);
                return false;
            }
        }
    </script>

</telerik:RadCodeBlock>
<body id="test" runat="server" class="bodyColor"  >
    <form id="form1" runat="server">
    <asp:ScriptManager ID="sm" runat="server">
    </asp:ScriptManager>
    <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server">
        <AjaxSettings>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table width="100%">
        <tr id="trMainMenu">
            <td valign="top">
                <img id="imgLogo" runat="server" style="vertical-align: top;display:none" alt="Logo" src=""  />
                  <img id="img1" runat="server" style="vertical-align: top;margin-top: 5px " alt="Logo" src="Images/yellow.png"  />
            </td>
            <td id="tdMessage" valign="top" align="center" >
                <div style="margin-top: 7px; margin-left: 160px;padding-top: 42px;font-size: 18px;font-weight: 700;">
                    <div id="divAlertImage" style="float: left;">
                    </div>
                    <div style="float: left; margin-left: 7px;">
                        <asp:Label ID="lblUserInfo" runat="server" CssClass="HeaderUserLoginInfo"></asp:Label>
                        <asp:Label ID="lblUserLoginDate" runat="server" CssClass="HeaderUserLoginInfo"></asp:Label>
                        <asp:Label ID="lblMessage" runat="server"></asp:Label>
                    </div>
                </div>
            </td>
            <td valign="top" style="float: right;">

            <%--    <img src="Images/YelloStoneLogo.png" align="right" />--%>

                 <img style="vertical-align: top;margin-top: 10px;margin-bottom: 10px;" align="right" alt="Logo" src="Images/logo 1.png" width="130px" height="30px"  />
                <telerik:RadMenu ID="rdMenu" Width="100%" EnableOverlay="true" EnableShadows="true"
                    runat="server" OnClientItemClicked="rdMenu_ItemClick">
                </telerik:RadMenu>
                
                   
            </td>
        </tr>
        
        <tr id="trToolbarMain" runat="server">
            <td valign="top" colspan="3">
                <telerik:RadToolBar ID="toolbarMain" runat="server" Width="100%" OnClientButtonClicked="toolbarMain_ButtonClick">
                </telerik:RadToolBar>
            </td>
        </tr>
        
        <tr >
             <td valign="top" colspan="3" style="background-color: white; font-family: Calibri;">               
           <marquee direction="left" onmouseover="this.stop()" onmouseout="this.start() "
                            scrolldelay="100" style="height: 60px; width: 1000px; font-size:medium; font:bold ; color:#6699FF">
                        <asp:Literal ID="lt2" runat="server">
                        </asp:Literal ></marquee>

            
            </td>
        </tr>

        </table>
    <telerik:RadSplitter ID="radSplitter" SplitBarsSize="1px" BackColor="#6699FF" Orientation="Horizontal"
        runat="server" Width="100%" VisibleDuringInit="false">
        <telerik:RadPane ID="Radpane1" runat="server" Scrolling="None">
            <telerik:RadSplitter ID="Radsplitter1" runat="server" Height="100%">
                <telerik:RadPane ID="rdpRightPane" runat="server" >
                    <table width="100%">
                        <tr>
                            <td>
                                <telerik:RadTabStrip ID="rdMainTabStrip" runat="server" MultiPageID="rdMainPageView"
                                    SelectedIndex="0" Align="Left">
                                </telerik:RadTabStrip>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <telerik:RadMultiPage ID="rdMainPageView" runat="server">
                                </telerik:RadMultiPage>
                            </td>
                        </tr>

                        <tr>
                            <td>
                                  <%--<img src="Images/digiknow.png" style="margin-left: 0px;" class="auto-style3" />--%>
                            </td>
                        </tr>
                    </table>
                </telerik:RadPane>
            </telerik:RadSplitter>
        </telerik:RadPane>
    </telerik:RadSplitter>
    </form>
</body>
</html>
