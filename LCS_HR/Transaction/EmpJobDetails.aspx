<%@ Page Title="Employee Designation Details" Language="C#" AutoEventWireup="true" CodeFile="EmpJobDetails.aspx.cs" Inherits="EmpJobDetails" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=dg1.ClientID %>').Scrollable({
                ScrollHeight: $(document).height() / 2,
                IsInUpdatePanel: true
            });
        });


        function pageLoad() {

            debugger;
            $('#txtEmployeeDescription').blur(function () {
                debugger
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
                                    <%--$('#<%=txtJobDescription.ClientID%>').focus();--%>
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
                                    <%--$('#<%=txtJobDescription.ClientID%>').focus();--%>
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




<%--            $('#<%=txtJobDescription.ClientID%>').blur(function () {

                var result = $('#<%=txtJobDescription.ClientID%>').val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {

                        $.ajax({
                            url: "../WebServices/GLService.asmx/JobExists",
                            data: "{ 'description': '" + result[0] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    $('#<%=txtJobCode.ClientID%>').val('');
                                    $('#<%=txtJobDescription.ClientID%>').val('');
                                    $('#<%=txtJobDescription.ClientID%>').focus();
                                } else {
                                    $('#<%=txtJobDescription.ClientID%>').val(result[0]);
                                    $('#<%=txtJobCode.ClientID%>').val(result[1]);
                                    $('#<%=txtFromDate.ClientID%>').focus();
                                }
                            }
                        });





                    }
                    else {
                        var description = $('#<%=txtJobDescription.ClientID%>').val();
                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/JobExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + $('#<%=txtJobCode.ClientID%>').val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        $('#<%=txtJobCode.ClientID%>').val('');
                                        $('#<%=txtJobDescription.ClientID%>').val('');
                                    }
                                }
                            });
                        } else {
                            $('#<%=txtJobCode.ClientID%>').val('');
                            $('#<%=txtJobDescription.ClientID%>').val('');


                        }

                    }

                }
                else {
                    $('#<%=txtJobCode.ClientID%>').val('');
                    $('#<%=txtJobDescription.ClientID%>').val('');

                }
            });
            $('#<%=txtJobDescription.ClientID%>').change(function () {

                var result = $('#<%=txtJobDescription.ClientID%>').val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {

                        $.ajax({
                            url: "../WebServices/GLService.asmx/JobExists",
                            data: "{ 'description': '" + result[0] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    $('#<%=txtJobCode.ClientID%>').val('');
                                    $('#<%=txtJobDescription.ClientID%>').val('');
                                    $('#<%=txtJobDescription.ClientID%>').focus();
                                } else {
                                    $('#<%=txtJobDescription.ClientID%>').val(result[0]);
                                    $('#<%=txtJobCode.ClientID%>').val(result[1]);
                                    $('#<%=txtFromDate.ClientID%>').focus();
                                }
                            }
                        });





                    }
                    else {
                        var description = $('#<%=txtJobDescription.ClientID%>').val();
                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/JobExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + $('#<%=txtJobCode.ClientID%>').val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        $('#<%=txtJobCode.ClientID%>').val('');
                                        $('#<%=txtJobDescription.ClientID%>').val('');
                                    }
                                }
                            });
                        } else {
                            $('#<%=txtJobCode.ClientID%>').val('');
                            $('#<%=txtJobDescription.ClientID%>').val('');


                        }

                    }

                }
                else {
                    $('#<%=txtJobCode.ClientID%>').val('');
                    $('#<%=txtJobDescription.ClientID%>').val('');

                }
            });--%>
        }

    </script>

</asp:Content>
<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="content_fullwidth">
                <div id="pnlmessage" runat="server">
                </div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container">
                    <table id="Table1" runat="server" class="shadow backimage Maintabel">


                        <tr>
                            <td colspan="2">
                                <div id="ctl00_sgpane" class="searchDIV">

                                    <div style="border-bottom: 0px solid #d5d5d5; width: 100%">
                                        <table width="750px" border="0" cellpadding="0" cellspacing="0">
                                            <tbody>
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                    <td>
                                                        <span id="ctl00_lblST" class="heading_black_thin">Search</span>
                                                    </td>
                                                    <td>&nbsp;
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtsearch" runat="server" ValidationGroup="Search" Width="200px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TxtWatermarkExtender" runat="server"
                                                            TargetControlID="txtsearch"
                                                            WatermarkText="Enter keyword to search"
                                                            WatermarkCssClass="watermarked" />
                                                    </td>
                                                    <td>

                                                        <asp:DropDownList ID="ddlsearch" runat="server" CssClass="ddl" AppendDataBoundItems="true"
                                                            ValidationGroup="Search">
                                                            <asp:ListItem>All</asp:ListItem>
                                                        </asp:DropDownList>

                                                    </td>
                                                    <td>
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" Enabled="true" OnClick="btnSearch_click" />
                                                        <asp:Button ID="btnClearSearch" runat="server" Text="Clear Search" Enabled="true" OnClick="btnClearSearch_Click" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="5" height="8px"></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>

                                </div>
                            </td>
                        </tr>


                        <tr>
                            <td valign="top" width="50%" style="padding-right: 10px;">


                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="dg1_PageIndexChanging" AllowPaging="true" PageSize="12"
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true" OnRowDataBound="dg1_RowDataBound">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Code" SortExpression="code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkgbrid" runat="server" Text='<%#Eval("code") %>' OnClick="bid_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee No" SortExpression="Emp_No" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmpNo" runat="server" Text='<%#Eval("Emp_No") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee" SortExpression="Name" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("Name") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Job Type" SortExpression="jobName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lbljobName" runat="server" Text='<%#Eval("jobName") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Effective From" SortExpression="EffectiveFrom" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEffetiveFrom" runat="server" Text='<%#Eval("EffectiveFrom") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Effective To" SortExpression="EffectiveTo" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEffectiveTo" runat="server" Text='<%#Eval("EffectiveTo") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>



                            </td>
                            <td style="vertical-align: baseline;">
                                <fieldset>
                                    <asp:HiddenField ID="hf_EmployeeCode" runat="server" />
                                    <legend>Entry</legend>
                                    <table width="100%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="98%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="ctl00_cphMainContent_lblTown" class="heading_black_thin">Code</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtCode" Width="270px" runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <span id="spanEmployee" class="heading_black_thin">Employee</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ClientIDMode="Static" ID="txtEmployeeDescription" runat="server" CssClass="req" Width="270px" AutoPostBack="true" OnTextChanged="txtEmployeeDescription_TextChanged"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescription" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                        TargetControlID="txtEmployeeDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ID="txtEmployeeCode" ClientIDMode="Static" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtEmployeeCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" /></td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span runat="server" class="heading_black_thin">Division</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlBU" runat="server" ClientIDMode="Static" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="ddlBU_SelectedIndexChanged"></asp:DropDownList>
                                                    <%-- <cc1:CascadingDropDown ID="cdddlBU" runat="server" Category="BUnit" EmptyText="No Division Found" LoadingText="Loading Division" PromptText="Select Division" SelectedValue="0" ServiceMethod="GetBU" TargetControlID="ddlBU" PromptValue="0" EmptyValue="0" UseContextKey="True" ></cc1:CascadingDropDown>--%>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" InitialValue="00" ErrorMessage="*" ControlToValidate="ddlBU" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblvouchertype" runat="server" class="heading_black_thin">Parent Department</span>
                                                </td>

                                                <td>
                                                    <asp:DropDownList ID="ddldept" ClientIDMode="Static" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddldept_SelectedIndexChanged" CssClass="ddl">
                                                        <asp:ListItem Text="Please Select" Value="00" />
                                                    </asp:DropDownList>
                                                    <%-- <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" ParentControlID="ddlBU" EmptyText="Select Department" LoadingText="Loading Departments" SelectedValue="0" PromptText="Select Department" TargetControlID="ddldept" ServiceMethod="GetDepartments" PromptValue="0" EmptyValue="0"></cc1:CascadingDropDown>--%>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" InitialValue="00" ErrorMessage="*" ControlToValidate="ddldept" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />
                                                    <asp:Label ID="lbl_fromdate" runat="server" Text="From Date" Width="100px"></asp:Label>
                                                    <span id="spanToDate" class="heading_black_thin">To Date </span>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span runat="server" class="heading_black_thin">Sub-Department</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlSubDepartments" ClientIDMode="Static" runat="server" CssClass="ddl" AutoPostBack="true" OnSelectedIndexChanged="ddlSubDepartments_SelectedIndexChanged">
                                                        <asp:ListItem Text="Please Select" Value="00" />
                                                    </asp:DropDownList>
                                                    <%-- <cc1:CascadingDropDown ID="cddDdlSubDepartments" runat="server" Category="SubDepartment" EmptyText="Select Sub-Departments" LoadingText="Loading Sub_Departments" ParentControlID="ddldept" SelectedValue="0" PromptText="Select Sub-Departments" TargetControlID="ddlSubDepartments" ServiceMethod="GetSubDepartments" PromptValue="0" EmptyValue="0"></cc1:CascadingDropDown>--%>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" InitialValue="00" ErrorMessage="*" ControlToValidate="ddlSubDepartments" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />

                                                    <asp:TextBox ID="txtFromDate" Width="100px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_FromDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtFromDate">
                                                    </cc1:CalendarExtender>
                                                    <asp:TextBox ID="txtToDate" Width="100px" runat="server" AutoPostBack="false" Enabled="False" />
                                                    <cc1:CalendarExtender ID="_ToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtToDate">
                                                    </cc1:CalendarExtender>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <span id="spanpPhone" class="heading_black_thin">Designation</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="tab1DropDowndesignation" runat="server" CssClass="ddl req" Width="190px">
                                                        <asp:ListItem Text="Please Select Designation" Value="00" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator8" InitialValue="00" ErrorMessage="*" ControlToValidate="tab1DropDowndesignation" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="tab1" Display="Dynamic" />
                                                    <%--<asp:TextBox ClientIDMode="Static" ID="txtJobCode" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtJobCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />--%>
                                                    <asp:TextBox ID="txt_Job_from_Date" Width="100px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_Job_from_Date" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txt_Job_from_Date">
                                                    </cc1:CalendarExtender>
                                                    <asp:TextBox ID="txt_Job_toDate" Width="100px" runat="server" AutoPostBack="false" Enabled="False" />
                                                    <cc1:CalendarExtender ID="_Job_toDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txt_Job_toDate">
                                                    </cc1:CalendarExtender>
                                                </td>
                            </td>
                        </tr>
                        <%--                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanJobDetails" class="heading_black_thin" title="Job Type">Job Type</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ClientIDMode="Static" ID="txtJobDescription" runat="server" CssClass="req" Width="270px" MaxLength="45" AutoPostBack="false"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="acetxtJobDescription" TargetControlID="txtJobDescription" ServiceMethod="GetJobs" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass" >
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="txtwetxtJobDescription" runat="server"
                                                        TargetControlID="txtJobDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ClientIDMode="Static" ID="txtJobCode" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvtxtJobCode" ControlToValidate="txtJobCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" /></td>

                                            </tr>--%>

                        <tr>
                            <td class="fCaption">
                                <span id="spanComments" class="heading_black_thin">Comments</span>
                            </td>
                            <td>
                                <asp:TextBox ID="txtComments" runat="server" Width="270px" MaxLength="45" AutoPostBack="false"></asp:TextBox>

                            </td>
                        </tr>


                        </tbody>
                    </table>


                    </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />

                                    <asp:Button ID="btnsave" runat="server" Text="Save" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Update" OnClick="btnupdate_Click" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClick="btndelete_Click" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />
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
