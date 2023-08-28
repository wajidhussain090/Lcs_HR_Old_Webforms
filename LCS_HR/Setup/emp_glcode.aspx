<%@ Page Title="GL Code Generation" Language="C#" AutoEventWireup="true" CodeFile="emp_glcode.aspx.cs" Inherits="closing" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        
        <ContentTemplate>
            <div class="content_fullwidth">
                <div id="pnlmessage" runat="server">
                </div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container">
                    <div class="error_pagenotfound">


                        <b>Employee GL Code Generation</b>

                        <div class="clearfix margin_top3"></div>

                        <asp:Button ID="btnclosing" runat="server" Text="Process" OnClick="btnclosing_Click" Enabled="true" Visible="true" />

                    </div>
                    <div class="buttonWrapper">
                    </div>
                    <asp:UpdateProgress runat="server" ID="PageUpdateProgress" DisplayAfter="0" DynamicLayout="true"
                        AssociatedUpdatePanelID="UpdatePanel1">
                        <ProgressTemplate>
                            <div class="bgTran"></div>
                            <div class="Loading">Please Wait...  <i class="fa fa-cog fa-spin fa-2x"></i></div>
                        </ProgressTemplate>

                    </asp:UpdateProgress>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
