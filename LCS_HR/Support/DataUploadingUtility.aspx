<%@ Page Title="Uploading Utility" Language="C#" AutoEventWireup="true" CodeFile="DataUploadingUtility.aspx.cs" Inherits="DataUploadingUtility" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="../js/script.js"></script>
    <style type="text/css">
        .ruError {
            padding: 5px 5px 5px 20px;
            border: 1px solid #ef0000;
            background: #f9e8e8;
        }

        .ruErrorMessage {
            color: #ef0000;
            font-variant: small-caps;
            text-transform: lowercase;
            padding-bottom: 0;
        }
    </style>


</asp:Content>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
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

                                    <table class="formTable" width="40%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblConnectionMode" class="heading_black_thin">Connection</span>
                                                </td>
                                                <td colspan="3">
                                                    <asp:RadioButton ID="rbCurrentConnection" runat="server" AutoPostBack="true" GroupName="mode" Text="Default" Checked="true" OnCheckedChanged="rbCurrentConnection_CheckedChanged" />
                                                    <asp:RadioButton ID="rbCustomConnection" runat="server" AutoPostBack="true" Text="Custom" OnCheckedChanged="rbCustomConnection_CheckedChanged" GroupName="mode" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblConnectionString" visible="false" runat="server" class="heading_black_thin">Connection String</span>
                                                </td>
                                                <td colspan="3">
                                                    <asp:TextBox ID="txtConnectionString" runat="server" TextMode="MultiLine" Height="111px" Width="280px" CssClass="req" Visible="false" Text="Data Source=host;
Initial Catalog=defaultDb;
User Id=demo;
Password=demo" />
                                                    <asp:Button ID="btnValidateConnectionString" Text="Check Connection" runat="server" OnClick="btnValidateConnectionString_Click" Visible="false" />
                                                    <asp:RequiredFieldValidator ID="rfvConnnectionString" ControlToValidate="txtConnectionString" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="mode" Display="Dynamic" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblUploadingMode" class="heading_black_thin">Mode</span>
                                                </td>

                                                <td>
                                                    <asp:DropDownList ID="ddlUploadingMode" runat="server" CssClass="ddl">
                                                        <asp:ListItem Text="Automatic" Value="A" Selected="True" />
                                                        <asp:ListItem Text="Manual" Value="M" />
                                                    </asp:DropDownList>


                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblFileUpload" class="heading_black_thin">Document Upload</span>
                                                </td>

                                                <td>
                                                    <telerik:RadAsyncUpload ID="docUploader" runat="server" AllowedFileExtensions=".xlsx,.xls" EnableViewState="true"
                                                        MaxFileInputsCount="<%$ AppSettings:PaDocsCount %>" MaxFileSize="<%#Int32.MaxValue%>" PostbackTriggers="btnUpload" TemporaryFileExpiration="00:04:00" ToolTip="File extension Supported are  (.xls,.xlsx)" PersistConfiguration="True" UploadedFilesRendering="BelowFileInput"
                                                        OnClientValidationFailed="validationFailed" InputSize="30">
                                                        <FileFilters>

                                                            <telerik:FileFilter Description="ExcelFiles(xls;xlsx)" Extensions="xls,xlsx" />



                                                        </FileFilters>
                                                    </telerik:RadAsyncUpload>
                                                </td>
                                            </tr>

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Upload Data" Width="140px" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <%--<asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />--%>
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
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
                    <script type="text/javascript">
                        //<![CDATA[
                        Sys.Application.add_load(function () {
                            demo.initialize();
                        });
                        //]]>
                    </script>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
