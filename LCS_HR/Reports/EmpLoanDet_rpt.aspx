<%@ Page Title="Employee Loan Details" Language="C#" AutoEventWireup="true" CodeFile="EmpLoanDet_rpt.aspx.cs" Inherits="EmpLoanDet_rpt" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" EnableViewState="true" %>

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
                                    <table class="formTable" width="40%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span class="heading_black_thin">Zone</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlZone" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                    <cc1:CascadingDropDown ID="cddDdlZone" runat="server" Category="Zone" EmptyText="No Zone Found" LoadingText="Loading Zones" PromptText="All Zones" SelectedValue="00" ServiceMethod="GetZones" TargetControlID="ddlZone" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">City</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                    <cc1:CascadingDropDown ID="CascadingDropDown1" runat="server" Category="City" EmptyText="All Cities" LoadingText="Loading Cities" ParentControlID="ddlZone" PromptText="All Cities" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <span id="spanEmployee" class="heading_black_thin" title="14 digit Employee No">Employee</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEmployeeDescription" Width="190px" runat="server" CssClass="req" AutoPostBack="true" OnTextChanged="txtEmployeeDescription_TextChanged"></asp:TextBox>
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
                                                    <asp:TextBox ID="txtEmployeeCode" runat="server" CssClass="req" Width="170px" Enabled="False"></asp:TextBox>

                                                </td>
                                                <td>
                                                    <asp:RequiredFieldValidator ID="rfvTxtEmployeeCode" ControlToValidate="txtEmployeeCode" ErrorMessage="Required" runat="server" ValidationGroup="vg" SetFocusOnError="true" CssClass="rfv" Enabled="false" Display="Dynamic" />
                                                    <asp:CheckBox Text=" " runat="server" ID="cbEmpID" CssClass="checkbox" AutoPostBack="true" OnCheckedChanged="cbEmpID_CheckedChanged" />
                                                </td>


                                            </tr>
                                            <tr>
                                                <td>
                                                    <span id="spanRequest" class="heading_black_thin" title="Loan Request ID">Loan Request</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtLoanDescription" Width="190px" runat="server" CssClass="req" AutoPostBack="true" OnTextChanged="txtLoanDescription_TextChanged"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="acetxtLoanDescription" TargetControlID="txtLoanDescription" ServiceMethod="GetLoanRequests" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="tbwetxtLoanDescription" runat="server"
                                                        TargetControlID="txtLoanDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtLoanRequestID" runat="server" CssClass="req" Width="170px" Enabled="False"></asp:TextBox>

                                                </td>
                                                <td>
                                                    <asp:RequiredFieldValidator ID="rfvLoanRequest" ControlToValidate="txtLoanRequestID" ErrorMessage="Required" runat="server" ValidationGroup="vg" SetFocusOnError="true" CssClass="rfv" Enabled="false" Display="Dynamic" />
                                                    <asp:CheckBox Text=" " runat="server" ID="cbLoanRequest" CssClass="checkbox" AutoPostBack="true" OnCheckedChanged="cbLoanRequest_CheckedChanged" />
                                                </td>


                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblRequestDateFrom" class="heading_black_thin" title="Request Date From">From</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtRequestDateFrom" runat="server" ReadOnly="true" AutoPostBack="false" Width="190px" />
                                                    <cc1:CalendarExtender ID="_requestDateFrom" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtRequestDateFrom">
                                                    </cc1:CalendarExtender>
                                                    <asp:RequiredFieldValidator ID="rfvDateFrom" ControlToValidate="txtLoanRequestID" ErrorMessage="Required" runat="server" ValidationGroup="vg" SetFocusOnError="true" CssClass="rfv" Enabled="false" Display="Dynamic" />

                                                </td>
                                                <td class="fCaption">
                                                    <span id="lblRequestDateTo" class="heading_black_thin" title="Request Date To">To</span>
                                                </td>

                                                <td>
                                                    <asp:TextBox ID="txtRequestDateTo" runat="server" ReadOnly="true" AutoPostBack="false" Width="150" />

                                                    <cc1:CalendarExtender ID="_requestDateTo" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                                        TargetControlID="txtRequestDateTo">
                                                    </cc1:CalendarExtender>

                                                    <asp:RequiredFieldValidator ID="rfvToDate" ControlToValidate="txtLoanRequestID" ErrorMessage="Required" runat="server" ValidationGroup="vg" SetFocusOnError="true" CssClass="rfv" Enabled="false" Display="Dynamic" />
                                                </td>
                                                <td>
                                                    <asp:CheckBox Text=" " ID="cbRequestDate" runat="server" CssClass="checkbox" AutoPostBack="true" OnCheckedChanged="cbRequestDate_CheckedChanged" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblReportType" class="heading_black_thin">Report Type</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlReportType" runat="server" CssClass="ddl req" Width="190px" OnSelectedIndexChanged="ddlReportType_SelectedIndexChanged" AutoPostBack="true">
                                                        <asp:ListItem Text="Detail" Selected="True" Value="0" />
                                                        <asp:ListItem Text="Summary" Value="1" />

                                                    </asp:DropDownList>

                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblExport" class="heading_black_thin">Format</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlExport" runat="server" CssClass="ddl req" Width="190px">
                                                        <asp:ListItem Text="PDF" Selected="True" Value="0" />
                                                        <asp:ListItem Text="Excel" Value="1" />
                                                        <asp:ListItem Text="MsWord" Value="2" />
                                                        <asp:ListItem Text="HTML" Value="3" />
                                                    </asp:DropDownList>

                                                </td>

                                            </tr>
                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:Button ID="btnUpload" runat="server" Text="Export Report" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" Visible="false" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" Visible="false" />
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
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
