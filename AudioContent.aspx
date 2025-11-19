<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AudioContent.aspx.cs" Inherits="Campaigns" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Audio Files </title>
   <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">  
<link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0/css/bootstrap.min.css">  
<script src="https://ajax.googleapis.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>  
<script src="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0/js/bootstrap.min.js"></script>  
<link rel="stylesheet" href="https://cdn.datatables.net/1.10.16/css/dataTables.bootstrap4.min.css" />  
<script src="https://cdn.datatables.net/1.10.16/js/jquery.dataTables.min.js" type="text/javascript"></script>  
<script src="https://cdn.datatables.net/1.10.16/js/dataTables.bootstrap4.min.js" type="text/javascript"></script> 
</head>
<telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">

    <script type="text/javascript" language="javascript">

     
    $(document).ready(function () {  
        $("#GridView1").prepend($("<thead></thead>").append($(this).find("tr:first"))).dataTable();  
    });  

        
    </script>



</telerik:RadCodeBlock>
<body>
    <form id="Form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        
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
                    &nbsp;</td>
            </tr>
           
            
            <tr>
                <td valign="middle">
                    &nbsp;</td>
            </tr>
            <tr>

                             <td width="100%" class="auto-style1">
                  &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                           
                                  <telerik:RadTextBox ID="txtContent"  OnTextChanged="txtContent_TextChanged" AutoPostBack="true" EmptyMessage="How can we help ?"
                                Skin="Office2007" Width="800px" runat="server" CssClass="auto-style2">
                            </telerik:RadTextBox>
                                 <img src="Images/search1.gif" />

                             </td>
                        </tr>
           
           
                <tr>
                <td>
                    <table id="Table1" runat="server" cellpadding="4" cellspacing="0">
              
                  
              
                       
                    </table>
                </td>
            </tr>
        </table>

           <div class="container py-3">  
              
            <div class="card" style="margin-bottom: 10px;">  
                <div class="card-header bg-primary text-white">  
                    <h6>Upload Audio</h6>  
                </div>  
                <div class="card-body">  
                    <button type="button" class="btn btn-primary btn-sm rounded-0" data-toggle="modal" data-target="#myAudio">  
                        <i class="fa fa-plus-circle"></i> Add New  
                    </button>  
                    <div class="modal fade" id="myAudio">  
                        <div class="modal-dialog">  
                            <div class="modal-content">  
                                <div class="modal-header">  
                                    <h5 class="modal-title">Add New Audio ( * Only Ogg Format)</h5>  
                                    <button type="button" class="close" data-dismiss="modal">×</button>  
                                </div>  
                                <div class="modal-body">  
                                    <div class="row">  
                                        <div class="col-md-12">  
                                            <div class="form-group">  
                                                <label>Choose Audio:</label>  
                                                <div class="input-group">  
                                                    <div class="custom-file">  
                                                        <asp:FileUpload ID="FileUpload1" CssClass="custom-file-input" runat="server" />  
                                                        <label class="custom-file-label"></label>  
                                                    </div>  
                                                    <div class="input-group-append">  
                                                        <asp:Button ID="Button1" CssClass="btn btn-outline-secondary" runat="server" Text="Upload" OnClick="btnUpload_Click" />  
                                                    </div>  
                                                </div>  
                                                <asp:Label ID="Label1" runat="server"></asp:Label>  
                                            </div>  
                                        </div>  
                                    </div>  
                                </div>  
                                <div class="modal-footer">  
                                    <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>  
                                </div>  
                            </div>  
                        </div>  
                    </div>  
                </div>  
                <asp:GridView ID="GridView1" ShowHeaderWhenEmpty="true" HeaderStyle-CssClass="bg-primary text-white" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">  
                    <EmptyDataTemplate>  
                        <div class="text-center">No Data Found <strong>Upload New Audio</strong></div>  
                    </EmptyDataTemplate>  
                    <Columns>  
                        <asp:BoundField HeaderText="ID" DataField="ID" />  
                        <asp:BoundField HeaderText="Name" DataField="Name" />  
                        <asp:BoundField HeaderText="Audio" DataField="Audio_Path" />  
                        <asp:TemplateField HeaderText="Play">  
                            <ItemTemplate>  
                                <audio controls>  
                                    <source src='<%#Eval("Audio_Path")%>' type="audio/ogg">  
                                </audio>  
                            </ItemTemplate>  
                        </asp:TemplateField>  
                    </Columns>  
                </asp:GridView>  
            </div>  
        </div>  

    </form>
</body>
</html>
