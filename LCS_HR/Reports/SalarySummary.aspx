<%@ Page Title="Salary Summary Report" Language="C#" AutoEventWireup="true" CodeFile="SalarySummary.aspx.cs" Inherits="SalarySummary" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" EnableViewState="true" %>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExport" />
            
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
                                    <table class="formTable" width="40%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>

                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">City</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="dropDownCity" runat="server" CssClass="ddl req" Width="160px" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                     <asp:RequiredFieldValidator ID="rfvCity" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="dropDownCity" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="00">
                                                    </asp:RequiredFieldValidator>


                                                </td>
                                                <td></td>
                                            </tr>
                                            <tr>
                                                 <td class="fCaption" width="100">
                                                    <span id="spanRoutes" class="heading_black_thin">Department</span>
                                                </td>
                                                <td>
                                                     <asp:DropDownList ID="ddlPDept" runat="server" CssClass="ddl" Width="160px" AutoPostBack="true" OnSelectedIndexChanged="ddlPDept_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                   
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanRoutes" class="heading_black_thin">Sub Department</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl" Width="160px" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                   
                                                    <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="Select a city" LoadingText="Loading Cities" PromptText="Select a city" SelectedValue="00" ServicePath="~/WebServices/GLService.asmx" ServiceMethod="CDDgetCities" TargetControlID="dropDownCity" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>
                                               <%--      <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="dropDownCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServicePath="~/WebServices/GLService.asmx" ServiceMethod="CDDgetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>--%>
                                                </td>
                                            </tr>
                                                 <tr>
                                                <td class="fCaption">
                                                    <span id="lblYear" class="heading_black_thin">Year</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="ddl req" Width="160px" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">Month</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl req" Width="160px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblPaymentMode" class="heading_black_thin">Payment Mode</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlPaymentMode" runat="server" CssClass="ddl" Width="160px">
                                                        <asp:ListItem Text="All" Selected="True" Value="00" />
                                                        <asp:ListItem Text="Cash" Value="Cash" />
                                                        <asp:ListItem Text="Bank" Value="Bank" />                                                        
                                                    </asp:DropDownList>

                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblExport" class="heading_black_thin">Format</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlExport" runat="server" CssClass="ddl" Width="160px">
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
                                    <asp:Button ID="btnExport" runat="server" Text="Export Report" OnClick="btnsave_Click" ValidationGroup="vg" CausesValidation="true" />
                                    <asp:Button ID="btnReset" runat="server" Text="Reset" Enabled="true" OnClick="btnReset_Click" />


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
    <script type="text/javascript">

        (function (global, undefined) {
            global.OnSeriesClick = function OnSeriesClick(args) {
                var ajaxManager = global.getAjaxManager();
                if (args.dataItem.Department != null || !isNaN(args.dataItem.Department)) {
                    ajaxManager.ajaxRequest('DepartmentWise' + '|' + args.category);
                }
                else if (args.dataItem.CityWise != null || !isNaN(args.dataItem.CityWise)) {
                    ajaxManager.ajaxRequest('CityWise' + '|' + args.category);
                }
            }
        })(window);

    </script>

</asp:Content>
