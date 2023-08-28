
<%@ Page Title="Exclude COD CN Numbers" Language="C#" AutoEventWireup="true" CodeFile="ExcludeCodCN.aspx.cs" Inherits="Transaction_ExcludeCodCN" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">

    <style>
        .link-container  {
   
    border:2px solid #800;min-width:24%;max-width:24%;float:left ;margin:5px;
  }
        .link-container:hover {
    background: #f3ecec;
  }
        .circle { 
   width: 40px;
   height: 40px;
   background: #cd6e1f; 
   -moz-border-radius: 70px; 
   -webkit-border-radius: 70px; 
   border-radius: 70px;
   color:#fff;
   line-height:40px;
}
    </style>
</asp:Content>



<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">

        <ContentTemplate>
            <div class="content_fullwidth">
               <div class="content_fullwidth">
                <div id="pnlmessage" runat="server">
                </div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container">
                    <table id="Table1" runat="server" class="shadow backimage Maintabel">


                       
                        <tr>
                            
                            <td style="vertical-align: baseline;">
                                <fieldset>
                                    <legend>Entry</legend>
                                   
                                    <table class="formTable" width="40%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody>
                                         
                                            

                                              <tr id="trUploader" runat="server" >
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin"><b>Excel File In CSV</b></span>
                                                </td>
                                                <td>
                                                
                                                     <cc1:AjaxFileUpload ID="bulkExtraFile" runat="server" 
                                                        MaximumNumberOfFiles="1" OnUploadComplete="bulkExtraFile_UploadComplete" />
                                                   
                                                </td>
                                            </tr>

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="Editmode" Value="0" runat="server" />
                                     
                                     <asp:Button ID="btnBulkUpload" runat="server" Text="Bulk Insert" Enabled="true" OnClick="btnBulkUpload_Click"  />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click"  />
                                </div>



                            </td>
                        </tr>

                 


                    </table>
                   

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

