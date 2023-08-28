<%@ Page Language="C#" AutoEventWireup="true" CodeFile="login.aspx.cs" Inherits="login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<!DOCTYPE HTML>
<html>
<head runat="server">
    <title>Leopards Courier Login</title>
    <link rel="stylesheet" type="text/css" href="Css/login/reset.css">
    <link rel="stylesheet" type="text/css" href="Css/login/style.css">
   
    
    <style type="text/css">
        .req {
            background: #fdf4b5 none repeat scroll 0 0;
            border-color: #cccccc #dddddd #ffffff;
            border-radius: 4px;
            border-style: solid;
            border-width: 1px;
            box-shadow: 0 1px 1px rgba(0, 0, 0, 0.1) inset;
            color: #555;
            font-size: 12px;
            height: 25px;
            padding: 3px;
        }

        .ddl {
            /*background: none repeat scroll 0 0 #fff;
    border-color: #d9d9d9 #eaeaea white;*/
            border-radius: 4px;
            border-style: solid;
            border-width: 1px;
            color: #555;
            font-size: 11px;
            width: 190px;
            height: 25px;
            display: inline-block;
            /* reset */
            margin: 0;
            -webkit-box-sizing: border-box;
            -moz-box-sizing: border-box;
            box-sizing: border-box;
            -webkit-appearance: none;
            -moz-appearance: none;
            background-image: linear-gradient(45deg, transparent 50%, #555), linear-gradient(135deg, #555, transparent 50%), linear-gradient(to right, #638101, #638101 );
            background-position: calc(100% - 15px) calc(1em + 0px), calc(100% - 10px) calc(1em + 0px), calc(100% - 2.5em) 0.5em;
            background-size: 5px 5px, 5px 5px, 2px 1.5em;
            background-repeat: no-repeat;
        }

            .ddl:focus {
                background: none repeat scroll 0 0 #ffe1c1;
                background-image: linear-gradient(45deg, #555, transparent 50%), linear-gradient(135deg, transparent 50%, #555), linear-gradient(to right, #555, #555);
                background-position: calc(100% - 10px) 1em, calc(100% - 15px) 1em, calc(100% - 2.5em) 0.5em;
                background-size: 5px 5px, 5px 5px, 2px 1.5em;
                background-repeat: no-repeat;
                outline: 0;
            }

            .ddl:-moz-focusring {
                color: transparent;
                text-shadow: 0 0 0 #000;
            }


            .ddl option:hover {
                box-shadow: 0 0 10px 10px #555 inset;
            }

            .uzairpk{
                position:absolute;
                top: 120px;
                left: 26%;
                width: 50%;
                height: 60%;
                opacity: 0.9;
                animation-name: afnan;
                animation-duration: 3s;
                animation-play-state: inherit;
                animation-timing-function: ease-in-out;
            }
            .uzairpk img{
                width: 100%;
                height: 100%;
            }

            @keyframes afnan{
                0%{ opacity: 0; width: 20%; }
                25%{ opacity: 0.2; }
                50%{ opacity: 0.7; }
                60%{ opacity: 1.0; }
                100%{ opacity: 1.0; width: 50%; }
            }
    </style>
</head>

<body>
    <div class='info'>
        <%--<img src="Css/login/lcs.png" width="10%" height="10%" />--%>
<%--        <h1><% =this.companyName() %></h1>
        <span>Human Resource Management System
    </span>--%>
    <%--<div class='spoilers'>
      (Swap Forms!) | (Very Cool!) | ( Alert Popup!)
    </div>--%>
        
    </div>
    <%--Left center logo comment--%>
    <%--<div class="centered"></div>--%>
    <div class='form aniamted bounceIn'>
        <img src="Css/login/250x179.png"  style="margin: 10px 0px 15px 30px;width:72%" />
        <div style="color: #FF0000; font-family: segoe ui,tahoma, geneva, verdana, sans-serif; font-size:10pt  ; font-weight: bold;" id="welcome" runat="server"></div><br />
        <div class='login'>
            <!--  <h2>Login To LCS-HR</h2> -->
            <form id="form1" runat="server">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <asp:UpdatePanel ID="imglogin" runat="server">
                    <ContentTemplate>
                        <input placeholder='Username' type='text' name="username" id="username" runat="server">
                        <input placeholder='Password' type='password' name="password" id="password">
                        <asp:DropDownList ID="ddlcity" runat="server" CssClass="ddl" Width="280px" Height="30px"></asp:DropDownList>
                        <br />
                        <br />
                        <p id="errmsg" runat="server" style="color: #FF0000; font-family: &quot; segoe ui&quot; , tahoma, geneva, verdana, sans-serif; font-size: x-small; font-weight: bold;"></p>
                        <br />
                        <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="button"
                            OnClick="btnLogin_Click1" />
                            
                    </ContentTemplate>
                </asp:UpdatePanel>
            </form>
        </div>
        <footer>
    <a href="http://www.Leopardscourier.com">© 2016 Leopards Courier Service (Pvt.) Ltd.</a>
  </footer>
    </div>
<%--<footer id="main">
  <a href="http://www.Leopardscourier.com">Copyright © 2015 Leopards Courier Service (Pvt.) Ltd.</a> 
</footer>--%>

    

<%--  <div class="uzairpk" id="uzair">
    <img src="images/1.gif" id="flagimg"/>
</div> --%>

    <script>
        var a =  Math.floor(Math.random()*4);
        console.log(a);
        if (a == 0 || a == 4) {
            a = 1;
        }
        document.getElementById('flagimg').src = "images/" + a + ".gif";

        setTimeout(function () {
            document.getElementById('uzair').style.display = "none";
        }, 5000);

    </script>

</body>
</html>

