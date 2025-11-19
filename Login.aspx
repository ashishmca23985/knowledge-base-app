<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="LoginPage" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Login</title>
    <link rel="shortcut icon" href="Images/YelloStoneLogo.png" type="image/x-icon" />
    <link href="CommonStyleSheet/Common.css" rel="stylesheet" type="text/css" />
        <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-EVSTQN3/azprG1Anm3QDgpJLIm9Nao0Yz1ztcQTwFspd3yD65VohhpuuCOmLASjC" crossorigin="anonymous" />
    <script type="text/javascript" src="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-MrcW6ZMFYlzcLA8Nl+NtUVF0sA7MsXsP1UyJoMp4YLEuNSfAP+JcXn/tWtIaxVXM" crossorigin="anonymous"></script>
    <script type="text/javascript" language="javascript">
        window.history.forward(1);

    </script>
    <noscript>
        <center><b><span style="color: red;">Sorry, your browser does not support JavaScript!</span></center>
        </b></noscript>
    <style type="text/css">
        .auto-style1 {
            height: 143px;
        }

        .auto-style2 {
            width: 200px;
            height: 143px;
        }

        .auto-style3 {
            height: 66px;
            width: 358px;
        }

        .auto-style4 {
            width: 148px;
            height: 64px;
        }
        html body .riSingle .riTextBox, html body .riSingle .riTextBox[type="text"] {
                width: 300px !important;
    height: 48px;
    border-radius: 10px;
    margin: 5px !important;
    padding: 15px 15px 15px 15px !important;
    font-size: 20px;
    font-family: sans-serif;
    font-weight: 500;
        }


        .pad-bg {
  background: #f8f8f8;
  padding: 40px 20px;
  border-radius: 5px;
  margin-top: 50px;
  margin-bottom: 50px;
  border: 1px solid #e5e5e5;
}
.pad-bg h1 {
  padding-bottom: 30px;
  margin-top: 0;
  margin-bottom: 30px;
  border-bottom: 1px dashed #ccc;
}
.myButtonClass {
 width: 100%;
    height: 48px;
    border-radius: 10px;
    border: none;
    margin-left:10px;
    background: yellow;
    font-size: larger;
    font-weight: 500;
}

html body .riSingle .riTextBox, html body .riSingle .riTextBox[type="text"] {
    outline: none;
}
.header {
  overflow: hidden;
  background-color: #fff;
      padding: 20px;

}

.header1 {
  overflow: hidden;
  background-color: #fff;
  padding: 20px 10px;
}
.header2 {
  overflow: hidden;
  background-color: #f1f1f1;
  padding: 20px 10px;
}

.header-right {
 float: left;
}

@media screen and (max-width: 500px) {
  .header a {
    float: none;
    display: block;
    text-align: left;
  }
  
  .header-right {
    float: none;
  }
}


    </style>
</head>

<script type="text/javascript">
    function OnSaveSuccess(CreateNewObject, message) {
        try {
            if (message != '')
                alert(message);
            if (window.parent != null && window.parent.OnObjectSave != null)
                window.parent.OnObjectSave(CreateNewObject);
        }
        catch (e) {
            alert("File - Login.aspx\r\nMethod -OnSaveSuccess()\n" + e.description);
        }
    }
</script>
<body style="overflow-x: hidden;">


<%-- <div class="container" style="display: flex; justify-content: center; margin-top: 100px;margin-bottom: 121px; background: linear-gradient(#0D21A1," >--%>
<div class="row">
               <div class="header" style="display:flex;justify-content:center">
  <img class="logo" src="Images/logo 1.png"/>
  </div>

  <div class="col-sm-12 col-sm-offset-2">
   <form id="form1" runat="server">

        <asp:ScriptManager ID="RetrievalScriptManager" runat="server">
        </asp:ScriptManager>
        <div>

            <div >
            <table width="100%">
                <tr>
                    <td width="38%" align="left">
                        <table width="100%" class="LoginTextBackground" style="margin-top: 0px;"> 

                            <tr style="display: flex;justify-content: center;background-image: linear-gradient(#0D21A1, #00C8FF);">    
                                 
                            <th lass="auto-style2" valign="top" style="background: #31D5E8;border-radius: 25px; padding: 54px;padding-left: 166px;padding-right: 166px;margin: 100px;">
                                <table>
                                    <tr>
                                        <th>
                                             <img src="Images/digiknow.png"  class="auto-style3" />
                                        </th>
                                    </tr>
                                </table>
                               
                                <div >
                                  
                                    <asp:Login ID="ctlLogin" runat="server" DisplayRememberMe="false"
                                        OnAuthenticate="ctlLogin_Authenticate" Height="300px" BorderStyle="Outset" >
                                        <TextBoxStyle Width="400px" />
                                        <LabelStyle CssClass="tdLoginLabel" />
                                        <LayoutTemplate>
                                          
                                                    
                                                        <table >
                                                            <tr >
                                                              
                                                                <td>
                                                                    <telerik:RadTextBox Width="170px" ID="UserName"  runat="server">
                                                                    </telerik:RadTextBox>
                                                                    <asp:RequiredFieldValidator ID="requsername" runat="server" ErrorMessage="Please enter user name" ControlToValidate="UserName" Display="None">
                                                                    </asp:RequiredFieldValidator>
                                                                    <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="server" TargetControlID="requsername"></ajaxToolkit:ValidatorCalloutExtender>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                            
                                                                <td>
                                                                    <telerik:RadTextBox Width="170px" ID="Password" runat="server" TextMode="Password" >
                                                                    </telerik:RadTextBox>
                                                                    <asp:RequiredFieldValidator ID="reqpwd" runat="server" ErrorMessage="Please enter password" ControlToValidate="Password" Display="None"> </asp:RequiredFieldValidator>
                                                                    <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" TargetControlID="reqpwd" runat="server"></ajaxToolkit:ValidatorCalloutExtender>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td  >
                                                            <%--<asp:Button ID="Login" runat="server" CommandName="Login" Height="50px" Width="100%" />--%>
                                                                    <asp:Button ID="Login" runat="server" Text="Submit" CommandName="Login" CssClass="myButtonClass" Width="295px"/>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right">&nbsp;&nbsp;&nbsp;                                                                                    
                                                                </td>
                                                             <td align="right">&nbsp;&nbsp;&nbsp;  &nbsp;&nbsp;&nbsp;  &nbsp;&nbsp;&nbsp;
                                                                </td>
                                                            </tr>
                                                        </table>
                                                 
                                                 
                                        </LayoutTemplate>
                                    </asp:Login>
                                    </div>
                               </th>
                            </tr>

                            <tr>
                                <td align="center" style="padding-left: 100px;">
                                    <asp:Label ID="lblMessage" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>

              
            </table>
                </div>
        </div>
    </form>

    
        </div>

                 <div class="header1" style="display:flex;justify-content:center">
            <span style="font-size: 20px; font-weight: 500; padding-top: 10px;padding-right: 10px;">Powered by   </span>
                     <img class="logo" src="Images/yellow.png"/> </span> 
                </div>
      </div>
    <div class="header2" style="display:flex;justify-content:center">
   <p>© 2024 Copyright YellowStone. All Rights Reserved.</p>
  </div>
</body>
</html>


