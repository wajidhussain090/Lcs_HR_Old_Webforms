<%@ Page Title="Attendance TimeSpan Report " Language="C#" AutoEventWireup="true" CodeFile="AttendanceTimeSpan.aspx.cs" Inherits="AttendanceTimeSpan" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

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
                                    <legend>Entry</legend>
                                    <table width="40%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="50%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>

                                            <%--<tr>
                                                <td class="fCaption">
                                                    <span id="lblYear" class="heading_black_thin">Year</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlYear" runat="server" Width="150px" CssClass="ddl" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">Month</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlMonth" Width="150px" runat="server" CssClass="ddl">
                                                    </asp:DropDownList>
                                                </td>

                                            </tr>--%>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblMode" class="heading_black_thin">Mode</span>
                                                </td>
                                                <td>
                                                    <asp:RadioButton ID="rbCityWise" runat="server" AutoPostBack="true" GroupName="mode" Text="City Wise" Checked="true" OnCheckedChanged="dept_CheckedChanged" />
                                                    <asp:RadioButton ID="rbEmployeeWise" runat="server" AutoPostBack="true" Text="Employee Wise" OnCheckedChanged="emp_CheckedChanged" GroupName="mode" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblCity" runat="server" class="heading_black_thin">Emp</span>
                                                </td>

                                                <td>                                                   


                                                    <asp:TextBox ID="txtEmpDescription" Visible="false" runat="server" CssClass="req" Width="270px" AutoPostBack="true" OnTextChanged="txtempdesc_TextChanged"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="acEtxtEmpDescription" TargetControlID="txtEmpDescription" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="tbwEtxtEmpDescription" runat="server"
                                                        TargetControlID="txtEmpDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ID="txtEmpCode" Visible="false" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvEmp" ControlToValidate="txtEmpCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />
                                                    
                                                </td>
                                            </tr>

                                          
                                          

                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" runat="server" class="heading_black_thin">City</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl" Width="150px" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvddlCity" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="ddlCity" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="00">
                                                    </asp:RequiredFieldValidator>


                                                </td>
                                                <td></td>
                                            </tr>


                                              <tr id="rowPDept">
                                                <td>
                                                    <span id="span2" runat="server" class="heading_black_thin">Department</span>
                                                </td>
                                                  <td>
                                                        <asp:DropDownList ID="ddlPdept" runat="server" CssClass="ddl req" Width="150px" AutoPostBack="true" OnSelectedIndexChanged="ddlPdept_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                       <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="ddlPdept" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="0">
                                                    </asp:RequiredFieldValidator>
                                                  </td>


                                            </tr>


                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanDepartment" runat="server" class="heading_black_thin">Sub Department</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="ddl" Width="150px" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                    <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" LoadingText="Loading Cities" PromptText="Select a City" SelectedValue="00" ServicePath="~/WebServices/GLService.asmx" ServiceMethod="CDDgetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" EmptyText="Select a City"></cc1:CascadingDropDown>
                                                <%--     <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="ddlCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartment" ServicePath="~/WebServices/GLService.asmx" ServiceMethod="CDDgetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>--%>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="span1" runat="server" class="heading_black_thin">Date Range</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtFromDate" Width="100px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_FromDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtFromDate">
                                                    </cc1:CalendarExtender>

                                                    <asp:TextBox ID="txtToDate" Width="100px" runat="server" ReadOnly="false" CssClass="req" AutoPostBack="false" Enabled="true" />
                                                    <cc1:CalendarExtender ID="_ToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtToDate">
                                                    </cc1:CalendarExtender>
                                                </td>


                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblRptType" class="heading_black_thin">Report Type</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlRptType" Width="150px" runat="server" CssClass="ddl req">
                                                        <asp:ListItem Text="Attendance Progress" Value="S" />
                                                        <asp:ListItem Text="Attendance Sheet" Value="D" Selected="True" />
                                                    </asp:DropDownList>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblSort" class="heading_black_thin">Sort By</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlSort" Width="150px" runat="server" CssClass="ddl req">
                                                        <asp:ListItem Text="Employee No" Value="E" Selected="True" />
                                                        <asp:ListItem Text="Designation" Value="D" />
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Width="150px" Text="Export Report" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" Visible="false" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" Visible="false" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                </div>
                            </td>
                        </tr>
                        <tr>

                            <td>
                                <label>Note: (In Attendance Progress Report Only)</label>
                                <br />
                                <label>* If any of "In" or "Out" thumb impression is missing, timespan for that day won't be calculated.</label>
                                <br />

                                <label>* Incase of adjustment ,timespan of adjusted day will be equal to total Shift timespan.              </label>
                                <br />
                                <label>* Date range should lie in the same month.</label>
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
