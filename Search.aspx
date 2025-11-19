<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Search.aspx.cs" Inherits="Campaigns" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            text-align: center;
        }
        .auto-style2 {
            left: -547px;
            top: 0px;
            height: 40px;
        }
    </style>

</head>
<telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
       <script type="text/javascript" language="javascript">

        

        function CampaignOpen(Id, name) {
            try {
                window.parent.OpenItem('ShowObject.aspx?ID=' + Id + '&ObjectType=&Source=&SourceType=', 'Updates[' + name + ']');
                return false;
            }
            catch (e) {
                alert("Error:- Page -> Search.aspx -> Method -> 'CampaignOpen' \n Description:- \n" + e.description);
                return false;
            }
        }
        function Campaign() {
            try {
                window.parent.OpenItem('General/Campaign.aspx?ID=0', 'New Updates');
                return false;
            }
            catch (e) {
                alert("Error:- Page -> Search.aspx -> Method -> 'Updates' \n Description:- \n" + e.description);
                return false;
            }
        }
           
    </script>
   
</telerik:RadCodeBlock>
<body>
    <form id="Form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
      
        <table width="100%" cellspacing="0">
            <tr>
                <td>
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <table id="Table1" runat="server" cellpadding="4" cellspacing="00" width="100%">
                 <tr>
                        <td class="auto-style1">
                            <strong>How can we help ?
                        </strong>
                        </td>
                    </tr>
                        <tr>
                             <td width="100%" class="auto-style1">
                              

                           <%--  <telerik:RadComboBox ID="cmbHeading" MaxHeight="320px" runat="server" Width="650px" AutoPostBack="true"
                                Filter="Contains">
                                <CollapseAnimation Duration="200" Type="OutQuint" />
                            </telerik:RadComboBox>--%>

                                  <telerik:RadTextBox ID="txtContent"  OnTextChanged="txtContent_TextChanged" AutoPostBack="true" EmptyMessage="How can we help ?"
                                Skin="Office2007" Width="800px" runat="server" CssClass="auto-style2">
                            </telerik:RadTextBox>
                                 <img src="Images/search1.gif" />

                             </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <table width="100%" cellspacing="0">
            <tr class="trHeader">
                <th class="tdSubHeader" width="50%" style="padding-left:05px; padding-right: auto">
                        
                </th>
                <th width="20%" align="right">
                    &nbsp;</th>
                <th width="30%" align="right">&nbsp;</th>
            </tr>
        </table>
        <telerik:RadGrid ID="rdgCampaigns" EnableTheming="true" AutoGenerateColumns="false"
            runat="server" Width="99%" GridLines="None" 
            EditItemStyle-HorizontalAlign="Justify" HeaderStyle-Font-Bold="false" Skin="WebBlue"
            >

            <ClientSettings AllowDragToGroup="True">
                <Scrolling UseStaticHeaders="true" ScrollHeight="500px" />
                <Selecting AllowRowSelect="true" />
                <ClientEvents />
            </ClientSettings>

            <MasterTableView DataKeyNames="ID" CommandItemDisplay="None" CommandItemSettings-RefreshImageUrl="Images/refresh.gif"
                CommandItemSettings-AddNewRecordImageUrl="Images/AddRecord.gif"
                AllowAutomaticUpdates="true" AllowAutomaticInserts="true">
                <Columns>
                  
                    <telerik:GridTemplateColumn SortExpression="Category" HeaderText="Category">
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem, "Category")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="edit_aspectid" MaxLength="100" Width="150px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Category") %>'></asp:TextBox>
                        </EditItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn SortExpression="Keyword" HeaderText="Keyword">
                        <ItemTemplate>
                            <%# DataBinder.Eval(Container.DataItem, "Keyword")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="edit_table" MaxLength="100" Width="150px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Keyword") %>'></asp:TextBox>
                        </EditItemTemplate>
                    </telerik:GridTemplateColumn>

              
                    <telerik:GridTemplateColumn HeaderText="Heading" SortExpression="Heading">
                        <ItemTemplate>
                            <asp:Label ID="lblEnabled" MaxLength="500" Width="500px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Heading")%>'></asp:Label>
                        </ItemTemplate>

                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Attachment" SortExpression="Attachment">
                        <ItemTemplate>
                            <asp:Label ID="lblEnabled" MaxLength="100" Width="50px" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Attachment")%>'></asp:Label>
                        </ItemTemplate>

                    </telerik:GridTemplateColumn>
              
                     <telerik:GridTemplateColumn HeaderText="Briefing">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <a href="#" onclick='CampaignOpen(<%# DataBinder.Eval(Container.DataItem, "ID")%>,"<%# DataBinder.Eval(Container.DataItem, "ID").ToString()%>")'> Open </a>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                 
                </Columns>
                <EditFormSettings ColumnNumber="2" CaptionDataField="ID" CaptionFormatString="Editing properties of briefing_id: {0}">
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
        <asp:HiddenField ID="hfCustomerId" runat="server" />


    </form>
</body>
</html>

