<%@ Page Title="LCS - HR" Language="C#" AutoEventWireup="true" CodeFile="Transaction_home.aspx.cs" Inherits="transaction_home" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">


    <link rel="stylesheet" type="text/css" href="css/homecss/cubeportfolio.min.css">
    <!-- carousel -->
    <link rel="stylesheet" href="css/homecss/flexslider.css" type="text/css" media="screen" />
    <link rel="stylesheet" type="text/css" href="css/homecss/skin.css" />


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




                    <div id="grid-container" class="cbp-l-grid-projects four">

                        <ul id="dynamicmenu" runat="server">
                            
                        </ul>
                    </div>
                    <div class="cbp-l-loadMore-text">
                        <div data-href="#" class="cbp-l-loadMore-text-link"></div>
                    </div>

                    <!-- end content area -->


                    <!-- end copyright info -->







                    <script type="text/javascript" src="css/homecss/jquery.js"></script>
                    <script type="text/javascript" src="css/homecss/jquery.cubeportfolio.min.js"></script>
                    <script type="text/javascript" src="css/homecss/main.js"></script>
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
