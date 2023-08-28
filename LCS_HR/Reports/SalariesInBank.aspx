<%@ Page Title="Salaries in bank Report " Language="C#" AutoEventWireup="true" CodeFile="SalariesInBank.aspx.cs" Inherits="SalariesInBank" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <script type="text/javascript">
        function pageLoad() {


            var totalCheckboxes = $("#<%=pnlDepartments.ClientID%> input[id*='cbldepartments']:checkbox").size();
            var checkedCheckboxes = $("#<%=pnlDepartments.ClientID%> input[id*='cbldepartments']:checkbox:checked").size();
            if (totalCheckboxes == checkedCheckboxes && totalCheckboxes > 0 && checkedCheckboxes > 0) {

                $('#chkHeaderAll').prop('checked', totalCheckboxes == checkedCheckboxes);
            }
            $("#<%=pnlDepartments.ClientID%> input[id*='cbldepartments']:checkbox").click(function () {

                var totalCheckboxes = $("#<%=pnlDepartments.ClientID%> input[id*='cbldepartments']:checkbox").size();
                var checkedCheckboxes = $("#<%=pnlDepartments.ClientID%> input[id*='cbldepartments']:checkbox:checked").size();
                $('#chkHeaderAll').prop('checked', totalCheckboxes == checkedCheckboxes);
            });
            $('#chkHeaderAll').click(function () {
                $("#<%=pnlDepartments.ClientID%> input[id*='cbldepartments']:checkbox").prop('checked', $(this).is(':checked'));
            });

        }
    </script>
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
                                             <tr id="rowZone" runat="server">
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Zone</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlZone" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="ddlZone_SelectedIndexChanged"></asp:DropDownList>
                                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="ddlZone" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="">
                                                    </asp:RequiredFieldValidator>
                                                    <%-- <cc1:CascadingDropDown ID="cddDdlZone" runat="server" Category="Zone" EmptyText="No Zone Found" LoadingText="Loading Zones" PromptText="All Zones" SelectedValue="00" ServiceMethod="GetZones" TargetControlID="ddlZone" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>--%>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">City</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req" AutoPostBack="true" Width="180px" OnSelectedIndexChanged="ddlCity_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                    <%--<asp:RequiredFieldValidator ID="rfvCity" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="ddlCity" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="00">
                                                    </asp:RequiredFieldValidator>
                                               --%> </td>
                                                 <td rowspan="8"  runat="server" visible="false" id="rowDept" style="padding-left: 10px;">
                                                    <asp:CheckBox ID="chkHeaderAll" ClientIDMode="Static" Text="Select All Departments" runat="server" />
                                                    <asp:Panel ID="pnlDepartments" Height="350px"  ScrollBars="Vertical" runat="server" CssClass="PnlDesign shadow backimage Maintabel  ">
                                                        <asp:CheckBoxList ID="cbldepartments" runat="server" ClientIDMode="Static">
                                                        </asp:CheckBoxList>
                                                    </asp:Panel>
                                                </td>
                                            </tr>





                                              <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Employee Mode</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlempmode" runat="server" CssClass="ddl" Width="180px">
                                                        <asp:ListItem Value="00">All</asp:ListItem>
                                                        <asp:ListItem Value="01">Without commission</asp:ListItem>
                                                        <asp:ListItem Value="02">With commission</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                              <%--  <td class="fCaption">
                                                    <span id="spanDepartment" runat="server" class="heading_black_thin">Department</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl" Width="180px"></asp:DropDownList>
                                                    <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="No Cities Found" LoadingText="Loading Cities" PromptText="Select a city" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>
                                                    <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="ddlCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>
                                                </td>--%>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanBank" class="heading_black_thin">Bank</span>
                                                </td>
                                                <td>

                                                   <asp:DropDownList ID="ddlBank" runat="server" CssClass="ddl req" AutoPostBack="false" Width="180px"></asp:DropDownList>
                                                <%--     <asp:RequiredFieldValidator ID="rfvBank" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="ddlBank" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="0">
                                                    </asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="txtbank" runat="server" CssClass="req" MaxLength="20" Width="180px" Enabled="false" />--%>
                                                  <%--  <asp:RequiredFieldValidator ID="rfvtxtbank" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtbank" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>--%>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanChequeNo" class="heading_black_thin">Cheque No</span>
                                                </td>
                                                <td>

                                                    <asp:TextBox ID="txtChequeNo" runat="server" CssClass="req" MaxLength="20" Width="180px" />
                                                    <asp:RequiredFieldValidator ID="rfvTxtChequeNo" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtChequeNo" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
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
                                                <td class="fCaption">
                                                    <span id="lblExport" class="heading_black_thin">Export Format</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlExport" runat="server" CssClass="ddl" Width="180px">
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
