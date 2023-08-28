<%@ Page Title="Employee Information Report" Language="C#" AutoEventWireup="true" CodeFile="EmpPerDet_rpt.aspx.cs" Inherits="EmpPerDet_rpt" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=dg1.ClientID %>').Scrollable({
                ScrollHeight: $(document).height() / 3,
                IsInUpdatePanel: true
            });
        });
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


<%--            $('#<%=cbEmpID.ClientID%>').change(function () {

                $('#<%=txtEmployeeDescription.ClientID%>')
                    .attr("disabled", !this.checked);
                $('#<%=ddlDepartments.ClientID%>')
                .prop("disabled", this.checked ? true : false);
                $('#<%=dropDownCity.ClientID%>')
                .prop("disabled", this.checked ? true : false);


            });--%>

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

                                                            <asp:TextBox ID="txtEmployeeCode" ClientIDMode="Static" runat="server"  Width="110px" EnableViewState="true"  ReadOnly="true" BackColor="ButtonFace" ></asp:TextBox>


                                                        </td>
                                                        <td>
                                                            <asp:CheckBox Text=" " runat="server" ID="cbEmpID" CssClass="checkbox" AutoPostBack="true" OnCheckedChanged="cbEmpID_CheckedChanged" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="fCaption" width="100">
                                                            <span id="spanCity" class="heading_black_thin">City</span>
                                                        </td>
                                                        <td>

                                                            <asp:DropDownList ID="dropDownCity" runat="server" CssClass="ddl" Width="150px" AutoPostBack="false">
                                                            </asp:DropDownList>
                                                            <%--<asp:RequiredFieldValidator ID="rfvCity" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                                ControlToValidate="dropDownCity" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="00">
                                                            </asp:RequiredFieldValidator>--%>


                                                        </td>
                                                        <td></td>
                                                    </tr>

                                                    <tr id="rowdiv">
                                                        <td>
                                                           <span id="spanDivison" class="heading_black_thin">Division</span>
                                                        </td>
                                                        <td>
                                                             <asp:DropDownList ID="ddlDivision" runat="server" CssClass="ddl" Width="150px" AutoPostBack="true" OnSelectedIndexChanged="ddlDivision_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                        </td>
                                                    </tr>

                                                    <tr id="rowPdept">
                                                        <td>
                                                           <span id="spanPdepart" class="heading_black_thin">Department</span>
                                                        </td>
                                                        <td>
                                                             <asp:DropDownList ID="ddlPdept" runat="server" CssClass="ddl" Width="150px" AutoPostBack="true" OnSelectedIndexChanged="ddlPdept_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                        </td>
                                                    </tr>

                                                    <tr>
                                                        <td class="fCaption" width="100">
                                                            <span id="spanRoutes" class="heading_black_thin">Sub Department</span>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl" Width="150px" AutoPostBack="false">
                                                            </asp:DropDownList>
                                                            <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" LoadingText="Loading Cities" PromptText="All Cities" SelectedValue="00" ServicePath="~/WebServices/GLService.asmx" ServiceMethod="CDDgetCities" TargetControlID="dropDownCity" PromptValue="00" EmptyValue="00" EmptyText="All Cities"></cc1:CascadingDropDown>
                                                         <%--<cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="dropDownCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServicePath="~/WebServices/GLService.asmx" ServiceMethod="CDDgetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>--%>
                                                        </td>
                                                    </tr>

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
                                                                <asp:ListItem Text="PDF" Selected="True" Value="0" />
                                                                <asp:ListItem Text="Excel" Value="1" />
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
                            <td>

                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="dg1_PageIndexChanging" AllowPaging="true" PageSize="12"
                                    Width="99%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true" CellPadding="5" CellSpacing="5" OnRowDataBound="dg1_RowDataBound">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <FooterStyle CssClass="grfooter" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="VOUCHER NO" SortExpression="EMP_NO" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" ItemStyle-Width="150px">
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkheader" runat="server" AutoPostBack="true" Text=" " OnCheckedChanged="chkheader_CheckedChanged" ToolTip="Select All" />
                                                <asp:Label ID="hdrLblEmp_No" runat="server" Text="Emp No"></asp:Label>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkEmp_N" runat="server" Text=" " />
                                                <asp:LinkButton ID="lblEmp_No" runat="server" Text='<%#Eval("EMP_NO") %>' OnClick="lblEmp_No_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Attendance ID" SortExpression="attandanceid" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" ItemStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="_lblVoucherType" runat="server" Text='<%#Eval("attandanceid") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee" SortExpression="NAME" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmpName" runat="server" Text='<%#Eval("NAME") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Hire Date" SortExpression="APPOINT_DATE" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" ItemStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAppointDate" runat="server" Text='<%#Eval("APPOINT_DATE") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="NIC NO" SortExpression="NIC_NO" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" ItemStyle-Width="110px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNIC_NO" runat="server" Text='<%#Eval("NIC_NO") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Designation" SortExpression="Designation" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" ItemStyle-Width="180px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDesignation" runat="server" Text='<%#Eval("Designation") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Department" SortExpression="department" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDepartment" runat="server" Text='<%#Eval("department") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Status" SortExpression="EMP_STATUS" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmpStatus" runat="server" Text='<%#Eval("EMP_STATUS") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>



                                    </Columns>
                                </asp:GridView>
                            </td>

                        </tr>
                        <caption>
                            <br />
                            <br />
                            <tr>
                                <td align="center">
                                    <div class="buttonWrapper" style="text-align: center;">
                                        <asp:Button ID="btnView" runat="server" OnClick="btnView_Click" Text="Apply Filters" ValidationGroup="vg" />
                                        <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" Text="Export Report" ValidationGroup="vg" />

                                        <asp:Button ID="btnReset" runat="server" Enabled="true" Text="Reset"  OnClick="btnReset_Click"/>                                        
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
