<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="HumLeopardAttendance.aspx.cs" Inherits="Reports_HumLeopardAttendance" %>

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

                                             <tr id="rowZone" runat="server">
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Zone</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlZone" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                     <cc1:CascadingDropDown ID="cddDdlZone" runat="server" Category="Zone" EmptyText="No Zone Found" LoadingText="Loading Zones" PromptText="All Zones" SelectedValue="00" ServiceMethod="GetZones" TargetControlID="ddlZone" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>
                                                </td>
                                            </tr>

                                            <tr id="rowCity" runat="server">
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">City</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                     <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="All Cities" LoadingText="Loading Cities" ParentControlID="ddlZone" PromptText="All Cities" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" ></cc1:CascadingDropDown>
                                                </td>
                                            </tr>

                                         <tr >
                                                <td class="fCaption">
                                                    <span id="lblvouchermode" class="heading_black_thin">Mode</span>
                                                </td>
                                                <td>
                                                    <asp:RadioButton ID="dept" runat="server" AutoPostBack="true" GroupName="mode" Text="Department Wise" Checked="true" OnCheckedChanged="dept_CheckedChanged" />
                                                    <asp:RadioButton ID="emp" runat="server" AutoPostBack="true" Text="Employee Wise" OnCheckedChanged="emp_CheckedChanged" GroupName="mode" />
                                                </td>
                                            </tr>

                                             <tr id="DivRow" runat="server">
                                                <td class="fCaption">
                                                    <span id="spanDivison" runat="server" class="heading_black_thin">Divison</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlDivision" runat="server" CssClass="ddl" AutoPostBack="true" OnSelectedIndexChanged="ddlDivision_SelectedIndexChanged"></asp:DropDownList>
                                                </td>
                                            </tr>
                                              <tr id="PDeptrow" runat="server">
                                                <td class="fCaption">
                                                    <span id="spanPdepart" runat="server" class="heading_black_thin">Department</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlPDept" runat="server" CssClass="ddl" AutoPostBack="true" OnSelectedIndexChanged="ddlPDept_SelectedIndexChanged"></asp:DropDownList>
                                                </td>
                                            </tr>

                                            <tr id="rowDept" runat="server">
                                                <td class="fCaption">
                                                    <span id="spanDepartment" runat="server" class="heading_black_thin">Sub Department</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl"></asp:DropDownList>
                                                   
                                                  <%--  <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="ddlCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown> --%>
                                                </td>
                                            </tr>
                                              
                                   

                                         <tr id="rowEmp" runat="server" visible="false">
                                                <td>
                                                    <span id="spanEmployee" class="heading_black_thin" title="14 digit Employee No">Employee</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEmployeeDescription" Width="150px" runat="server" CssClass="req" AutoPostBack="true" OnTextChanged="txtEmployeeDescription_TextChanged"></asp:TextBox>
                                                         <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescription" ServiceMethod="getemployeecitywiseactiveandleft" CompletionSetCount="100"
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
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanFromDate" class="heading_black_thin">From</span>
                                                </td>
                            
                                                  <td>
                                                    <asp:TextBox ID="txtFromDate" Width="100px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_FromDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtFromDate">
                                                    </cc1:CalendarExtender>

                                                </td>
                                             
                                          
                                            </tr>
                                        <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">TO</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtToDate" runat="server" AutoPostBack="false" CssClass="req" ReadOnly="true" Width="100px" />
                                                    <cc1:CalendarExtender ID="_ToDate" runat="server" Animated="true" CssClass="Calendar" Format="dd/MM/yyyy" TargetControlID="txtToDate">
                                                    </cc1:CalendarExtender>

                                                </td>
                                       

                                                <tr>
                                                    <td class="fCaption"><span class="heading_black_thin">Employee Type</span> </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlEmployeeType" runat="server" CssClass="ddl">
                                                            <asp:ListItem Text="Registered" Value="1" />
                                                            <asp:ListItem Text="Un-Registered" Value="2" />
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="fCaption"><span class="heading_black_thin">Via Procedure</span> </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlViaProcedure" runat="server" CssClass="ddl">
                                                            <asp:ListItem Text="All" Value="0" />
                                                            <asp:ListItem Text="Mobile" Value="1" />
                                                            <asp:ListItem Text="Web" Value="2" />
                                                            <asp:ListItem Text="Proxy" Value="3" />
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="fCaption"><span id="lblExport" class="heading_black_thin">Export Format</span> </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlExport" runat="server" CssClass="ddl">
                                                            <asp:ListItem Text="Excel" Value="1" />
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                       

                                            </tr>

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Export Report" OnClick="btnsave_Click" ValidationGroup="vg" />
                                   <%-- <asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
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

