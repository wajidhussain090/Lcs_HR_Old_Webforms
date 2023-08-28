<%@ Page Title="Error" Language="C#" AutoEventWireup="true" CodeFile="error.aspx.cs" Inherits="error" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script src="jscript/jquery-1.4.2.min.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <%--        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnShowMsg" EventName="Click" />
        </Triggers>--%>
        <ContentTemplate>
            <div class="content_fullwidth">
                <div id="pnlmessage" runat="server">
                </div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container">

                    <div class="error_pagenotfound">

                        <strong>404</strong>
                        <br />
                        <b>Oops... Page Not Found!</b>

                        <em>Sorry the Page Could not be Found here.</em>

                        <p>Try using the button below to go to main page of the site</p>

                        <div class="clearfix margin_top3"></div>

                        <a href="login.aspx" class="but_goback"><i class="fa fa-arrow-circle-left fa-lg"></i>&nbsp; Go to Back</a>

                    </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress runat="server" ID="PageUpdateProgress" DisplayAfter="0" DynamicLayout="true"
        AssociatedUpdatePanelID="UpdatePanel1">
        <ProgressTemplate>
            <div class="bgTran"></div>
            <div class="Loading">Please Wait...  <i class="fa fa-cog fa-spin fa-2x"></i></div>
        </ProgressTemplate>

    </asp:UpdateProgress>
</asp:Content>
