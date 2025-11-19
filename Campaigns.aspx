<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Campaigns.aspx.cs" Inherits="Campaigns" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>


    <style type="text/css">
        .trHeader {
    background: #0D21A1 !important;
    /* background-image: url(../../Images/TileBackground.gif); */
    background-repeat: repeat-x;
    text-align: left;
    vertical-align: middle;
    color: #000 !important;
    height: 38px;
    background-color: white;
}
        .RadGrid_WebBlue .rgHeader, .RadGrid_WebBlue th.rgResizeCol {
    border: 1px solid;
    border-color: none !important;
    border-top-width: 0;
    color: #000 !important;
   background: #00C8FF !important;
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

         function ValidateSearch() {
            try {
             
               <%-- control = $find('<%=cmbHeading.ClientID %>');
                if (control.get_value()=="") {
                    alert('Please select heading !');
                    // control.focus();
                    return false;
                }--%>
                //control = $get('dtFrom');
                //if (control.value == '') {
                //    alert('Please select From date !');
                //    control.focus();
                //    return false;
                //}
                //control = $get('dtTo');
                //if (control.value == '') {
                //    alert('Please select To date !');
                //    control.focus();
                //    return false;
                //}
            }
            catch (e) {
                alert("File - Reports.aspx\r\nMethod - ValidateSearch()\n" + e.description);
                return false;
            }
        }

        function CampaignOpen(Id, name) {
            try {
                window.parent.OpenItem('ShowObject.aspx?ID=' + Id + '&ObjectType=&Source=&SourceType=', 'Updates[' + name + ']');
                return false;
            }
            catch (e) {
                alert("Error:- Page -> Campaigns.aspx -> Method -> 'CampaignOpen' \n Description:- \n" + e.description);
                return false;
            }
        }
        function Campaign() {
            try {
                window.parent.OpenItem('General/Campaign.aspx?ID=0', 'New Updates');
                return false;
            }
            catch (e) {
                alert("Error:- Page -> Campaigns.aspx -> Method -> 'Updates' \n Description:- \n" + e.description);
                return false;
            }
        }

       <%-- function OnDateSelected(sender, eventArgs) {
            var date1 = sender.get_selectedDate();
            date1.setDate(date1.getDate() + 31);
            var datepicker = $find("<%= RadDatePicker1.ClientID %>");
            datepicker.set_maxDate(date1);
        }--%>
   


       
      
    </script>



</telerik:RadCodeBlock>
<body>
    <form id="Form1" runat="server">
        <%--<div>
            <asp:Literal ID="litExcelContent" runat="server"></asp:Literal>
        </div>--%>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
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
        <telerik:RadToolTipManager ID="RadToolTipManager1" HideEvent="ManualClose" Width="350"
            Height="200" runat="server" EnableShadow="true" OnAjaxUpdate="OnAjaxUpdate" RelativeTo="Element"
            Position="MiddleRight">
        </telerik:RadToolTipManager>
        <table width="100%" cellspacing="0">
            <tr>
                <td>
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <table id="Table1" runat="server" cellpadding="4" cellspacing="0">
                 <tr>
                        <td class="">
                            From Date
                        </td>
                        <td>
                            <telerik:RadDateTimePicker ID="dtFrom" runat="server" Width="197px" DateInput-DateFormat="dd MMM yyyy hh:mm tt"  >
                            </telerik:RadDateTimePicker>
                        </td>
                        <td class="">
                            To Date
                        </td>
                        <td>
                            <telerik:RadDateTimePicker ID="dtTo" runat="server" Width="197px" DateInput-DateFormat="dd MMM yyyy hh:mm tt">
                            </telerik:RadDateTimePicker>
                        </td>
                     <td class="">
                         Heading:
                     </td>
                        <td>
                     <telerik:RadComboBox ID="cmbHeading" MaxHeight="320px" runat="server" Width="450px" AutoPostBack="true"
                                Filter="Contains">
                                <CollapseAnimation Duration="200" Type="OutQuint" />
                            </telerik:RadComboBox>
                        </td>
                        <td>
                           
                        </td>
                    </tr>
                        <tr>
                             <td class="">Process
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbProcess" MaxHeight="320px"  runat="server" Width="170px">
                                    <CollapseAnimation Duration="200" Type="OutQuint" />
                                </telerik:RadComboBox>

                            </td>

                             <td class="">Category
                            </td>
                            <td>
                                <telerik:RadComboBox ID="ddllob" MaxHeight="320px"  runat="server" Width="170px">
                                    <CollapseAnimation Duration="200" Type="OutQuint" />
                                </telerik:RadComboBox>

                            </td>
                            <td class="">Keyword
                            </td>
                            <td>
                                <telerik:RadComboBox ID="ddlKeyword" MaxHeight="320px"  runat="server" Width="170px">
                                    <CollapseAnimation Duration="200" Type="OutQuint" />
                                </telerik:RadComboBox>

                            </td>

                             <td class="">
                            </td>
                            <td>
                                 <asp:Button ID="btnSearch" runat="server" CssClass="Button" Width="65px" Text="Search"
                                OnClientClick="javascript:if(ValidateSearch() == false) return false;" OnClick="btnSearch_Click" />
                                <%-- <telerik:RadTextBox ID="txtSearchContent"  Skin="Office2007" InvalidStyleDuration="100"
                                LabelCssClass="radLabelCss_WebBlue" runat="server" Width="170px">
                            </telerik:RadTextBox>--%>

                            </td>


                            
                            <td></td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <table width="100%" cellspacing="0">
            <tr class="trHeader">
                <th class="tdSubHeader" width="50%" style="padding-left:05px; padding-right: auto">
                    <asp:Label ID="lblHeader" runat="server" Text="List of Updates : [0 Updates found]"></asp:Label>

                </th>
                <th width="20%" align="right">
                    <asp:Button ID="btnSave" runat="server" CssClass="Button" OnClientClick="Campaign()"
                        Text="New Briefing" />
                </th>
                <th width="30%" align="right" style="display:none">Export :
                <telerik:RadComboBox ID="cmbExport" runat="server" Width="145px" Skin="Office2007">
                    <CollapseAnimation Duration="200" Type="OutQuint" />
                </telerik:RadComboBox>
                    &nbsp;
             <%--<asp:ImageButton ID="imgExport"  AlternateText="Click to Export" runat="server" OnClick="imgExport_Click"
                    ImageUrl="~/Images/export.gif" />&nbsp;&nbsp
                 <asp:ImageButton ID="imgExport"  AlternateText="Click to Export" runat="server" OnClick="imgExport_Click"
                    ImageUrl="~/Images/export.gif" />&nbsp;&nbsp;--%>
               
                </th>
            </tr>
        </table>
        <telerik:RadGrid ID="rdgCampaigns" EnableTheming="true" AutoGenerateColumns="False"
            runat="server" Width="99%" GridLines="None" OnItemCommand="rdgCampaigns_ItemCommand"
            EditItemStyle-HorizontalAlign="Justify" HeaderStyle-Font-Bold="false" Skin="WebBlue"
            OnItemDataBound="rdgCampaigns_ItemDataBound">

            <ClientSettings AllowDragToGroup="True">
                <Scrolling UseStaticHeaders="true" ScrollHeight="500px" />
                <Selecting AllowRowSelect="true" />
                <ClientEvents />
            </ClientSettings>

            <MasterTableView DataKeyNames="briefing_id" CommandItemDisplay="None" CommandItemSettings-RefreshImageUrl="Images/refresh.gif"
                CommandItemSettings-AddNewRecordImageUrl="Images/AddRecord.gif"
                AllowAutomaticUpdates="true" AllowAutomaticInserts="true">
                <Columns>
                  
                    <telerik:GridTemplateColumn SortExpression="process" HeaderText="Process">
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem, "process")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="edit_aspectid" MaxLength="100" Width="150px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "process") %>'></asp:TextBox>
                        </EditItemTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn SortExpression="briefing_lob" HeaderText="Category">
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem, "briefing_lob")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="edit_aspectid" MaxLength="100" Width="150px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "briefing_lob") %>'></asp:TextBox>
                        </EditItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn SortExpression="briefing_keyword" HeaderText="Keyword">
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem, "briefing_keyword")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="edit_table" MaxLength="100" Width="150px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "briefing_keyword") %>'></asp:TextBox>
                        </EditItemTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn SortExpression="created_by" HeaderText="Upload By">
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem, "created_by")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="edit_url" Width="70px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "created_by") %>'></asp:TextBox>
                        </EditItemTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn SortExpression="Date" HeaderText="Upload Date">
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem, "Date")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="edit_url" Width="70px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Date") %>'></asp:TextBox>
                        </EditItemTemplate>
                    </telerik:GridTemplateColumn>

                     <telerik:GridTemplateColumn SortExpression="Update Received" HeaderText="Update Received Date">
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem, "Update Received")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="edit_url" Width="70px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Update Received") %>'></asp:TextBox>
                        </EditItemTemplate>
                    </telerik:GridTemplateColumn>


              
                    <telerik:GridTemplateColumn HeaderText="Heading" SortExpression="briefing_heading">
                        <ItemTemplate>
                            <asp:Label ID="lblEnabled" MaxLength="500" Width="500px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "briefing_heading")%>'></asp:Label>
                        </ItemTemplate>

                    </telerik:GridTemplateColumn>


                  <%--   <telerik:GridTemplateColumn HeaderText="View" SortExpression="document_path">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnView" runat="server" Text="View" OnClick="btnView_Click" />
                        </ItemTemplate>

                    </telerik:GridTemplateColumn>--%>
                    <%-- <telerik:GridTemplateColumn HeaderText="Download">
                        <ItemTemplate>
                            <asp:Button ID="btnDownload" runat="server" Text="Download" OnClick="btnDownload_Click" />
                        </ItemTemplate>

                    </telerik:GridTemplateColumn>--%>

                     <telerik:GridTemplateColumn HeaderText="Attachment" SortExpression="document_file_name">
                        <ItemTemplate>
                            <asp:Label ID="lblEnabled" MaxLength="100" Width="50px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "document_file_name")%>'></asp:Label>
                        </ItemTemplate>

                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Briefing">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <a href="#" onclick='CampaignOpen(<%# DataBinder.Eval(Container.DataItem, "briefing_id")%>,"<%# DataBinder.Eval(Container.DataItem, "briefing_lob").ToString()%>")'>Open </a>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                </Columns>
                <EditFormSettings ColumnNumber="2" CaptionDataField="briefing_id" CaptionFormatString="Editing properties of briefing_id: {0}">
                    <FormTableItemStyle Wrap="False"></FormTableItemStyle>
                    <FormCaptionStyle CssClass="EditFormHeader"></FormCaptionStyle>
                    <FormMainTableStyle GridLines="None" CellSpacing="0" CellPadding="1" CssClass="EditTableBack"
                        Width="100%" />
                    <FormTableStyle CellSpacing="0" CellPadding="1" CssClass="EditTableBack" />
                    <FormTableAlternatingItemStyle Wrap="False"></FormTableAlternatingItemStyle>
                    <EditColumn ButtonType="PushButton" InsertText="Insert" UpdateText="Update" UniqueName="EditCommandColumn1"
                        CancelText="Cancel">
                    </EditColumn>
                    <FormTableButtonRowStyle HorizontalAlign="Center" CssClass="EditFormButtonRow"></FormTableButtonRowStyle>
                </EditFormSettings>
                <FooterStyle CssClass="gridFooterItem" />
            </MasterTableView>
        </telerik:RadGrid>


        <telerik:RadWindowManager VisibleStatusbar="false" Width="450" Height="400" DestroyOnClose="true"
            ID="RadWindowManager1" runat="server" Modal="true" Animation="None">
        </telerik:RadWindowManager>
        <input type="hidden" id="hdnSelectedID" runat="server" value="0|" />




     

    </form>
      
    
</body>
</html>
