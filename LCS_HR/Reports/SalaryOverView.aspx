<%@ Page Title="Salary Overview Report" Language="C#" AutoEventWireup="true" CodeFile="SalaryOverView.aspx.cs" Inherits="SalaryOverView" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" EnableViewState="true" %>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnUpload" />
            <asp:PostBackTrigger ControlID="RadAjaxManager1" />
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


                                                </td>
                                                <td>
                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanRoutes" class="heading_black_thin">Department</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl" Width="160px" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                    <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="All Cities" LoadingText="Loading Cities" PromptText="All cities" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="dropDownCity" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>
                                                    <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="dropDownCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanYear" class="heading_black_thin">Year</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlYears" runat="server" CssClass="ddl" Width="160px" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanLastNthYear" class="heading_black_thin">Last N years</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlLastNthYear" runat="server" CssClass="ddl" Width="160px" AutoPostBack="false">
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
                                    <asp:Button ID="btnupdate" runat="server" Text="View Report" Enabled="true" ValidationGroup="vg" Visible="true" OnClick="btnupdate_Click" CausesValidation="false" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Export Report" OnClick="btnsave_Click" ValidationGroup="vg" CausesValidation="false" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" Visible="false" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset Chart" Enabled="true" OnClick="btnreset_Click" />
                                    <asp:Button ID="Button1" runat="server" Text="Level Up" Enabled="true" OnClick="Button1_Click" />
                                </div>
                            </td>
                        </tr>
                    </table>
                    <div>
                        <telerik:RadHtmlChart runat="server" EnableViewState="true" ID="chart" Width="1000px" Height="800px" Transitions="False" RenderMode="Auto" Visible="False" OnCreatingModelDataSource="chart_CreatingModelDataSource" OnCallingDataMethods="chart_CallingDataMethods" >

                            <ClientEvents OnSeriesClick="OnSeriesClick" />
                            <ChartTitle Text="Employee Salary Overview">
                                <Appearance Align="Center" BackgroundColor="Transparent" Position="Top"></Appearance>
                            </ChartTitle>
                            <Legend>
                                <Appearance BackgroundColor="Transparent" Position="Bottom" Visible="True"></Appearance>
                            </Legend>

                        </telerik:RadHtmlChart>
                    </div>
                    <telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
                        <script type="text/javascript">
                            function getAjaxManager() {
                                return $find("<%=RadAjaxManager1.ClientID%>");
                            }
                        </script>
                    </telerik:RadCodeBlock>
                    <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server" OnAjaxRequest="manager_AjaxRequest">
                        <AjaxSettings>                           

                        </AjaxSettings>
                    </telerik:RadAjaxManager>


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
                    ajaxManager.ajaxRequest('DepartmentWise' + '|' + args.category);}                
                else if (args.dataItem.CityWise != null || !isNaN(args.dataItem.CityWise)) {
                    ajaxManager.ajaxRequest('CityWise' + '|' + args.category);
                }

                
            }
        })(window);

    </script>

</asp:Content>
