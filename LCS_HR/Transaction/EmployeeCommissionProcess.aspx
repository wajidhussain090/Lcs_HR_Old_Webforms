<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="EmployeeCommissionProcess.aspx.cs" Inherits="Transaction_EmployeeCommissionProcess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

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
                                    <table width="40%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="100%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                            
                                             <tr>
                                                <td class="fCaption">
                                                    <span id="lblYear" class="heading_black_thin">Year</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlYear" Width="180px" runat="server" CssClass="ddl" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">Month</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl" Width="180px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>

                                           <tr>
                                                <td width="10%">
                                                    <span id="spanEmployee" class="heading_black_thin" title="14 digit Employee No">Employee</span>
                                                </td>
                                                <td width="15%">
                                                    <asp:TextBox ID="txtEmployeeDescription" Width="182px" runat="server" CssClass="req" AutoPostBack="true" OnTextChanged="txtEmployeeDescription_TextChanged"></asp:TextBox>
                                                         <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescription" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                        TargetControlID="txtEmployeeDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtEmployeeCode" runat="server" Enabled="false" CssClass="req" Width="170px" AutoPostBack="false"></asp:TextBox>
                                                </td>
                                           


                                            </tr>

                                        </tbody>
                                    </table>
                                     <br />
                                     <asp:CheckBox ID="chkBillingStatus" runat="server" Text="I have been Confirmed, Billing is UpToDate."  ToolTip="Acknowledment" /> <br />
                                     <asp:CheckBox ID="chkAttendanceStatus" runat="server" Text="I have been Execute Employee Attendance Process."  ToolTip="Acknowledment" /><br />
                                     <asp:CheckBox ID="chkAll" runat="server" Text="I have been Execute All Types of  Commission (e.g COD,CASH,OLE etc)."  ToolTip="Acknowledment" />
                                 

                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnProcess" runat="server" Width="180px" Text="Process Data" OnClick="btnsave_Click" OnClientClick="return confirmation();" ValidationGroup="vg" />
                                    <%--<asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />--%>
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                </div>
                            </td>
                        </tr>
                    </table>
                    <table>
                                    <tr>
                                        <td>
                                            <label>Note: </label>
                                            <br />
                                            <label>
                                                * Please make sure you must run COD and Cash Commission before Commission Process.
                                            </label>
                                            <br />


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

