<%@ Page Title="LCS - Finance" Language="C#" AutoEventWireup="true" CodeFile="home.aspx.cs" Inherits="_Default" MasterPageFile="~/Admin/adminMaster.master" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">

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
                    <div style="text-align: center;width: 100%;" >
                        <asp:Image ID="Image1" runat="server" ImageUrl="~/images/lcs_trans.png" />
                        <b style="font-family:'Segoe UI';color: #262127;display: block;font-size: 40px;line-height: 50px;margin: 0;">Leopards Financial System</b>
                        <P>Financial Year 2015</P>
                        <b>Developed By : Leopards Courier Service Pvt Ltd.</b>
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
