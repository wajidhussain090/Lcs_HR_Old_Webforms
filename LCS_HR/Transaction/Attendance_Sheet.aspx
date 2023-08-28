<%@ Page Title="Attendance Sheet Sample Download" Language="C#" AutoEventWireup="true" CodeFile="Attendance_Sheet.aspx.cs" Inherits="Attendance_Sheet" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
      
    </script>


</asp:Content>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnUpload" />
        </Triggers>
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
                                    <table width="40%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="50%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblYear" class="heading_black_thin">Year</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="ddl" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">Month</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblcity" class="heading_black_thin">City</span>
                                                </td>

                                                <td>
                                                    <asp:DropDownList ID="ddlcity" runat="server" CssClass="ddl"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlcity" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />

                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblExport" class="heading_black_thin">Export Format</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlExport" runat="server" CssClass="ddl">
                                                        <asp:ListItem Text="Excel" Selected="True" Value="0" />
                                                    </asp:DropDownList>

                                                </td>

                                            </tr>

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Download Sample" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label>Note:</label>
                                <br />
                                <label>* Sundays and public holidays will be excluded.</label>
                                <br />
                                <label>* Shift must be defined and employee must be ACTIVE.</label>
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
