<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="EmpGratuity.aspx.cs" Inherits="Reports_EmpGratuity" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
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
                                    <legend>Filters</legend>
                                    <table width="40%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="50%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>

                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">City</span>
                                                </td>
                                                <td colspan="2">

                                                    <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req" AutoPostBack="false" Width="180px">
                                                    </asp:DropDownList>
                                                <%--    <asp:RequiredFieldValidator ID="rfvCity" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="ddlCity" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="00">
                                                    </asp:RequiredFieldValidator>--%>
                                                </td>

                                            </tr>

                                               <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Employes Mode</span>
                                                </td>
                                                <td>
                                                    <asp:RadioButton ID="rdActive" runat="server"  GroupName="Empmode" Text="Active Employes" Checked="true"  />
                                                    <asp:RadioButton ID="rdLeft" runat="server" Text="Left Employes"  GroupName="Empmode" />
                                                </td>
                                            </tr>


                                              <tr>
                                                <td class="fCaption">
                                                    <span id="lblvouchermode" class="heading_black_thin">Report Mode</span>
                                                </td>
                                                <td>
                                                    <asp:RadioButton ID="dept" runat="server" AutoPostBack="true" GroupName="mode" Text="Department Wise" Checked="true" OnCheckedChanged="dept_CheckedChanged" />
                                                    <asp:RadioButton ID="emp" runat="server" AutoPostBack="true" Text="Employee Wise" OnCheckedChanged="emp_CheckedChanged" GroupName="mode" />
                                                </td>
                                            </tr>

                                            <tr runat="server" id="PdeptRow">
                                                 <td class="fCaption">
                                                  <span id="Span1" runat="server" class="heading_black_thin">Department</span>
                                                </td>
                                                <td colspan="2">

                                                    <asp:DropDownList ID="ddlPdept" runat="server" CssClass="ddl" Width="180px" AutoPostBack="true" OnSelectedIndexChanged="ddlPdept_SelectedIndexChanged"></asp:DropDownList>
                                                   </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                  <span id="lblReporttype" runat="server" class="heading_black_thin">Sub Department</span>
                                                </td>
                                                <td colspan="2">

                                                    <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl" Width="180px"></asp:DropDownList>
                                                   
                                                    <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="No Cities Found" LoadingText="Loading Cities" PromptText="All Cities" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>
                                                   
                                                  <%--   <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="ddlCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments"></cc1:CascadingDropDown>--%>

                                                      <asp:TextBox ID="txtempdesc" Visible="false" runat="server" CssClass="req" Width="270px" AutoPostBack="true" OnTextChanged="txtempdesc_TextChanged"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtempdesc" ServiceMethod="getemployeecitywisewithInactives" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                        TargetControlID="txtempdesc"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ID="txtempcode" Visible="false" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvemp" ControlToValidate="txtempcode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />
                                                   <%-- <asp:RequiredFieldValidator ID="rfvdept" ErrorMessage="Required" ControlToValidate="ddlDepartments" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />--%>




                                                </td>
                                            </tr>


                                

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblExport" class="heading_black_thin">Export Format</span>
                                                </td>
                                                <td colspan="2">
                                                    <asp:DropDownList ID="ddlExport" runat="server" CssClass="ddl" Width="180px">
                                                        <asp:ListItem Text="PDF" Selected="True" Value="0" />
                                                        <asp:ListItem Text="Excel" Value="1" />
                                                        <asp:ListItem Text="MsWord" Value="2" />
                                                   
                                                    </asp:DropDownList>

                                                </td>

                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <label id="note" runat="server">NOTE: This report is print on Legal Page</label>
                                                </td>

                                            </tr>

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Export Report" OnClick="btnsave_Click" ValidationGroup="vg" />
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
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>

