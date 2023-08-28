<%@ Page Title="Salaries Detail " Language="C#" AutoEventWireup="true" CodeFile="Salaries_details.aspx.cs" Inherits="Salariesdetails" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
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
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Zone</span>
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
                                                <td colspan="2">

                                                  <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                     <cc1:CascadingDropDown ID="CascadingDropDown1" runat="server" Category="City" EmptyText="All Cities" LoadingText="Loading Cities" ParentControlID="ddlZone" PromptText="All Cities" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" ></cc1:CascadingDropDown>
                                                </td>

                                            </tr>

                                        </tbody>
                                        <caption>
                                            &lt;<tr>
                                                <td class="fCaption"><span id="span1" runat="server" class="heading_black_thin">Department</span> </td>
                                                <td colspan="2">
                                                    <asp:DropDownList ID="ddlPDept" runat="server" AutoPostBack="true" CssClass="ddl" OnSelectedIndexChanged="ddlPDept_SelectedIndexChanged" Width="180px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption"><span id="spanDepartment" runat="server" class="heading_black_thin">Sub Department</span> </td>
                                                <td colspan="2">
                                                    <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl" Width="180px">
                                                    </asp:DropDownList>
                                                    <%-- <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="No Cities Found" LoadingText="Loading Cities" PromptText="All Cities" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>--%><%--  <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="ddlCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>--%></td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption"><span id="lblYear" class="heading_black_thin">Year</span> </td>
                                                <td colspan="2">
                                                    <asp:DropDownList ID="ddlYear" runat="server" AutoPostBack="true" CssClass="ddl" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" Width="180px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption"><span id="lblMonth" class="heading_black_thin">Month</span> </td>
                                                <td colspan="2">
                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl" Width="180px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption"><span id="lblreport" class="heading_black_thin">Report Type</span> </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlreporttype" runat="server" AutoPostBack="true" CssClass="ddl" OnSelectedIndexChanged="ddlreporttype_SelectedIndexChanged" Width="180px">
                                                        <asp:ListItem Selected="True" Text="Summary" Value="Summary" />
                                                        <asp:ListItem Text="Detail" Value="Detail" />
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <div id="detailonly" runat="server" visible="false">
                                                <tr>
                                                    <td class="fCaption"><span id="lblreceipt" class="heading_black_thin">Include Receipt</span> </td>
                                                    <td colspan="2">
                                                        <asp:DropDownList ID="ddlreceipt" runat="server" CssClass="ddl" Width="180px">
                                                            <asp:ListItem Selected="True" Text="Yes" Value="Yes" />
                                                            <asp:ListItem Text="No" Value="No" />
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="fCaption"><span id="lblreport" class="heading_black_thin">Payment Mode</span> </td>
                                                    <td colspan="2">
                                                        <asp:DropDownList ID="ddlpaymentmode" runat="server" CssClass="ddl" Width="180px">
                                                            <asp:ListItem Selected="True" Text="All" Value="All" />
                                                            <asp:ListItem Text="Bank" Value="Bank" />
                                                            <asp:ListItem Text="Cash" Value="Cash" />
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                            </div>
                                            <tr>
                                                <td class="fCaption"><span id="lblExport" class="heading_black_thin">Export Format</span> </td>
                                                <td colspan="2">
                                                    <asp:DropDownList ID="ddlExport" runat="server" CssClass="ddl" Width="180px">
                                                        <asp:ListItem Selected="True" Text="PDF" Value="0" />
                                                        <asp:ListItem Text="Bar Graph" Value="4" />
                                                        <asp:ListItem Text="Excel" Value="1" />
                                                        <asp:ListItem Text="MsWord" Value="2" />
                                                        <asp:ListItem Text="HTML" Value="3" />
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <label id="note" runat="server">
                                                    NOTE: This report is print on Legal Page</label> </td>
                                            </tr>
                                            </tbody>
                                        </caption>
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
