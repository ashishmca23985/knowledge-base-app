<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TerminateSession.aspx.cs" Inherits="TerminateSession" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Active User</title>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server">
    </telerik:RadAjaxManager>
        <table width="100%" cellspacing="0">
        <tr class="trHeader">
            <th class="tdSubHeader">
                Active Sessions
            </th>
            <th style="text-align: right; width: 15%">
            </th>
        </tr>
        <tr>
            <td>
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </td>
        </tr>
    </table>    
    <div>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <asp:Timer ID="Timer1" runat="server" OnTick="Timer1_Tick">
                </asp:Timer>
                
                <telerik:RadGrid ID="grdActiveUser" EnableTheming="true" AutoGenerateColumns="False"
                    runat="server" Width="100%" GridLines="Both" EditItemStyle-HorizontalAlign="Justify"
                    HeaderStyle-Font-Bold="false" Skin="Hay" AllowSorting="true" AllowPaging="false"
                    PageSize="20" Height="400px" OnItemCommand="grdActiveUser_ItemCommand">
                    <MasterTableView CommandItemDisplay="None" TableLayout="Auto" ClientDataKeyNames="id"
                        AutoGenerateColumns="false" DataKeyNames="id">
                        <PagerStyle Position="TopAndBottom" Wrap="false" Mode="NextPrevAndNumeric" PrevPageImageUrl="~/Images/PagingLeft.gif"
                            NextPageImageUrl="~/Images/PagingRight.gif" NextPageText="Next" PrevPageText="Prev"
                            AlwaysVisible="true" FirstPageImageUrl="~/Images/PagingFirst.gif" LastPageImageUrl="~/Images/PagingLast.gif"
                            FirstPageText="First" LastPageText="Last" />
                        <Columns>
                            <telerik:GridBoundColumn DataField="contact_full_name" HeaderText="Name" Groupable="false">
                                <HeaderStyle Width="60px" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="contact_login_id" HeaderText="Login Id" Groupable="false">
                                <HeaderStyle Width="60px" />
                            </telerik:GridBoundColumn>
                            <%--<telerik:GridTemplateColumn UniqueName="TemplateEditColumn" HeaderText="">
                        <HeaderStyle Width="60px" />
                        <ItemTemplate>
                            <a href="KillSession.aspx?id=<%# Eval("id") %>">
                                <asp:Image runat="server" ImageUrl="Images/Edit.gif" /></a>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>--%>
                            <telerik:GridTemplateColumn UniqueName="TemplateEditColumn" HeaderText="">
                                <HeaderStyle Width="60px" />
                                <ItemTemplate>
                                    <asp:Button ID="Button1" runat="server" Text="End Session" OnClientClick="return confirm('Are you sure you want to delete?');"/>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <%--<telerik:GridEditCommandColumn  ButtonType="ImageButton" HeaderText="Deactive User"
                        EditImageUrl="Images/Edit.gif">
                        <HeaderStyle Width="60px" />
                    </telerik:GridEditCommandColumn>--%>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:Label ID="lblErrorMessage" runat="server" Text="" Visible="false" Width="100%"></asp:Label>
    </div>
    </form>
</body>
</html>
