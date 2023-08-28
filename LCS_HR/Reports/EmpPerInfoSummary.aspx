<%@ Page Title="Employee Personal Information Summary Report" Language="C#" AutoEventWireup="true" CodeFile="EmpPerInfoSummary.aspx.cs" Inherits="EmpPerInfoSummary" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript">

        function pageLoad() {


            $('#txtEmployeeDescription').blur(function () {
                var result = $('#txtEmployeeDescription').val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {

                        $.ajax({
                            url: "../WebServices/GLService.asmx/EmployeeExists",
                            data: "{ 'description': '" + result[0].split('~')[1] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    $('#txtEmployeeCode').val('');
                                    $('#txtEmployeeDescription').val('');

                                } else {
                                    $('#txtEmployeeDescription').val(result[0].split('~')[1]);
                                    $('#txtEmployeeCode').val(result[1]);
                                    $('#<%=ddlDepartments.ClientID%>').focus();
                                }
                            }
                        });

                    }
                    else {
                        var description = $('#txtEmployeeDescription').val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/EmployeeExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + $('#txtEmployeeCode').val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        $('#txtEmployeeCode').val('');
                                        $('#txtEmployeeDescription').val('');

                                    }
                                }
                            });
                        } else {
                            $('#txtEmployeeCode').val('');
                            $('#txtEmployeeDescription').val('');

                        }
                    }

                }
                else {
                    $('#txtEmployeeCode').val('');
                    $('#txtEmployeeDescription').val('');
                }
            });



            $('#txtEmployeeDescription').change(function () {
                var result = $('#txtEmployeeDescription').val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {

                        $.ajax({
                            url: "../WebServices/GLService.asmx/EmployeeExists",
                            data: "{ 'description': '" + result[0].split('~')[1] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    $('#txtEmployeeCode').val('');
                                    $('#txtEmployeeDescription').val('');

                                } else {
                                    $('#txtEmployeeDescription').val(result[0].split('~')[1]);
                                    $('#txtEmployeeCode').val(result[1]);
                                    $('#<%=ddlDepartments.ClientID%>').focus();
                                }
                            }
                        });


                    }
                    else {
                        var description = $('#txtEmployeeDescription').val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/EmployeeExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + $('#txtEmployeeCode').val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        $('#txtEmployeeCode').val('');
                                        $('#txtEmployeeDescription').val('');

                                    }
                                }
                            });
                        } else {
                            $('#txtEmployeeCode').val('');
                            $('#txtEmployeeDescription').val('');

                        }
                    }

                }
                else {
                    $('#txtEmployeeCode').val('');
                    $('#txtEmployeeDescription').val('');
                }
            });



            $('#<%=cbJoiningDate.ClientID%>').change(function () {

                $('#<%=txtJoiningFromDate.ClientID%>')
                     .attr("disabled", !this.checked);
                $('#<%=txtJoiningToDate.ClientID%>')
                     .attr("disabled", !this.checked);

            });

            $('#<%=cbRetirement.ClientID%>').change(function () {

                $('#<%=txtRetirementFromDate.ClientID%>')
                      .attr("disabled", !this.checked);
                $('#<%=txtRetirementDateToDate.ClientID%>')
                     .attr("disabled", !this.checked);

            });


        }
    </script>

</asp:Content>
<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="IsDataSourceEmpty" runat="server" Value="1" ClientIDMode="Static" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSave" />
        </Triggers>
        <ContentTemplate>
            <div class="content_fullwidth">
                <div id="pnlmessage" runat="server">
                </div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container">
                    <table id="Table1" runat="server" class="shadow backimage Maintabel">
                        <tr>
                            <td align="center" valign="top">
                                <table class="formTable" width="60%" border="0" cellpadding="0" cellspacing="5">
                                    <tr>
                                        <td>
                                            <fieldset>
                                                <legend>Entry</legend>
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <span id="spanEmployee" class="heading_black_thin">Employee</span>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ClientIDMode="Static" ID="txtEmployeeDescription" runat="server" CssClass="req" Width="150px" AutoPostBack="false"></asp:TextBox>
                                                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescription" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                                                runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                                ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                                CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                            </cc1:AutoCompleteExtender>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                                TargetControlID="txtEmployeeDescription"
                                                                WatermarkText="Use wildcard '%'"
                                                                WatermarkCssClass="watermarked req" />

                                                            <asp:TextBox ID="txtEmployeeCode" ClientIDMode="Static" runat="server" Width="110px" EnableViewState="true" ReadOnly="true" BackColor="ButtonFace"></asp:TextBox>


                                                        </td>



                                                    </tr>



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

                                                  <asp:DropDownList ID="dropDownCity" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                     <cc1:CascadingDropDown ID="CascadingDropDown1" runat="server" Category="City" EmptyText="All Cities" LoadingText="Loading Cities" ParentControlID="ddlZone" PromptText="All Cities" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="dropDownCity" PromptValue="00" EmptyValue="00" ></cc1:CascadingDropDown>
                                                </td>

                                            </tr>

                                            <tr>
                                                <td>
                                                     <span id="span1" runat="server" class="heading_black_thin">Department</span>
                                                </td>
                                                <td>
                                                       <asp:DropDownList ID="ddlPDept" runat="server" CssClass="ddl" Width="180px" AutoPostBack="true" OnSelectedIndexChanged="ddlPDept_SelectedIndexChanged"></asp:DropDownList>
                                                 
                                                </td>
                                            </tr>

                                             <tr>
                                                <td class="fCaption">
                                                    <span id="spanDepartment" runat="server" class="heading_black_thin">Sub Department</span>
                                                </td>
                                                <td colspan="2">

                                                    <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl" Width="180px"></asp:DropDownList>
                                                 
                                                    <%-- <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="No Cities Found" LoadingText="Loading Cities" PromptText="All Cities" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>--%>
                                                    
                                                </td>
                                            </tr>







                                                  <%--  <tr>
                                                        <td class="fCaption" width="100">
                                                            <span id="spanCity" class="heading_black_thin">City</span>
                                                        </td>
                                                        <td>

                                                            <asp:DropDownList ID="dropDownCity" runat="server" CssClass="ddl" Width="150px" AutoPostBack="false">
                                                            </asp:DropDownList>
                                                            <%--<asp:RequiredFieldValidator ID="rfvCity" runat="server" CssClass="rfv" ValidationGroup="vg"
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
                                                            <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl" Width="150px" AutoPostBack="false">
                                                            </asp:DropDownList>
                                                            <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" LoadingText="Loading Cities" PromptText="All Cities" SelectedValue="00" ServicePath="~/WebServices/GLService.asmx" ServiceMethod="CDDgetCities" TargetControlID="dropDownCity" PromptValue="00" EmptyValue="00" EmptyText="All Cities"></cc1:CascadingDropDown>
                                                            <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="dropDownCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServicePath="~/WebServices/GLService.asmx" ServiceMethod="CDDgetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>
                                                        </td>
                                                    </tr>--%>







                                                    <%--<tr>
                                                    <tr>
                                                        <td class="fCaption">
                                                            <span id="lblDepartments" class="heading_black_thin">Departments</span>
                                                        </td>
                                                        <td>

                                                            <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl" Width="150px">
                                                            </asp:DropDownList>
                                                        </td>

                                                    </tr>--%>

                                                    <tr>
                                                        <td class="fCaption">
                                                            <span id="lblJoinDateFromDate" class="heading_black_thin">Joining From Date</span>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtJoiningFromDate" Width="150px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                            <cc1:CalendarExtender ID="_JoiningFromDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                                TargetControlID="txtJoiningFromDate">
                                                            </cc1:CalendarExtender>
                                                        </td>

                                                        <td class="fCaption">
                                                            <span id="lblJoinDateToDate" class="heading_black_thin">Joining To Date</span>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtJoiningToDate" Width="150px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                            <cc1:CalendarExtender ID="_JoiningToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                                                TargetControlID="txtJoiningToDate">
                                                            </cc1:CalendarExtender>
                                                        </td>
                                                        <td>
                                                            <asp:CheckBox Text=" " ID="cbJoiningDate" runat="server" Checked="false" OnCheckedChanged="checkBoxDate_CheckedChanged" />
                                                        </td>

                                                    </tr>
                                                    <tr>
                                                        <td class="fCaption">
                                                            <span id="lblRetirementDateFromDate" class="heading_black_thin">Retirement From Date</span>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtRetirementFromDate" Width="150px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                            <cc1:CalendarExtender ID="_RetirementFromDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                                TargetControlID="txtRetirementFromDate">
                                                            </cc1:CalendarExtender>
                                                        </td>

                                                        <td class="fCaption">
                                                            <span id="lblRetirementDateToDate" class="heading_black_thin">Retirement To Date</span>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtRetirementDateToDate" Width="150px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                            <cc1:CalendarExtender ID="_RetirementDateToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                                                TargetControlID="txtRetirementDateToDate">
                                                            </cc1:CalendarExtender>
                                                        </td>
                                                        <td>
                                                            <asp:CheckBox Text=" " ID="cbRetirement" runat="server" Checked="false" OnCheckedChanged="cbRetirement_CheckedChanged" />
                                                        </td>

                                                    </tr>
                                                    <tr>
                                                        <td class="fCaption">
                                                            <span id="lblExport" class="heading_black_thin">Export Format</span>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlExport" runat="server" CssClass="ddl req" Width="150px">
                                                                <asp:ListItem Text="PDF"  Value="0" />
                                                                <asp:ListItem Text="Excel" Selected="True" Value="1" />
                                                                <asp:ListItem Text="MsWord" Value="2" />
                                                                <asp:ListItem Text="HTML" Value="3" />
                                                            </asp:DropDownList>

                                                        </td>

                                                    </tr>
                                                </table>
                                            </fieldset>
                                        </td>
                                    </tr>
                                </table>
                            </td>

                        </tr>
                        <tr>
                            <td>&nbsp;</td>

                        </tr>
                        <caption>
                            <br />
                            <br />
                            <tr>
                                <td align="center">
                                    <div class="buttonWrapper" style="text-align: center;">
                                        <asp:Button ID="btnView" runat="server" Text="Apply Filters" ValidationGroup="vg" Visible="false" OnClick="btnView_Click" />
                                        <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" Text="Export Report" ValidationGroup="vg" />

                                        <asp:Button ID="btnReset" runat="server" Enabled="true" Text="Reset" OnClick="btnReset_Click" />
                                    </div>
                                </td>
                            </tr>
                        </caption>

                    </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress runat="server" ID="PageUpdateProgress" DisplayAfter="0" DynamicLayout="true"
        AssociatedUpdatePanelID="UpdatePanel1">
        <ProgressTemplate>
            <div class="bgTran"></div>
            <div class="Loading">Please Wait...  <i class="fa fa-cog fa-spin fa-2x"></i></div>
        </ProgressTemplate>

    </asp:UpdateProgress>

</asp:Content>
