<%@ Page Title="Employee Leave Request" Language="C#" AutoEventWireup="true" CodeFile="EmployeeLeaveRequest.aspx.cs" Inherits="EmployeeLeaveRequest" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=dg1.ClientID %>').Scrollable({
                ScrollHeight: $(document).height() / 2,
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
                                    $('#txtNIC').val('');

                                }
                                else {

                                    $.ajax({
                                        url: "../WebServices/GLService.asmx/GetEmpNIC",
                                        data: "{ 'empNo': '" + result[1] + "' }",
                                        dataType: "json",
                                        type: "POST",
                                        contentType: "application/json; charset=utf-8",
                                        success: function (data) {

                                            $('#txtNIC').val(data.d);

                                            // Check Dual job

                                            $.ajax({
                                                url: "../WebServices/GLService.asmx/IsDualJobEmpNIC",
                                                data: "{ 'nicNo': '" + data.d + "' }",
                                                dataType: "json",
                                                type: "POST",
                                                contentType: "application/json; charset=utf-8",
                                                success: function (data) {

                                                    debugger;

                                                }
                                            });


                                        }
                                    });



                                    $('#txtEmployeeDescription').val(result[0].split('~')[1]);
                                    $('#txtEmployeeCode').val(result[1]);
                                    $('#<%=txtLeaveCodeDescription.ClientID%>').focus();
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
                                        $('#txtNIC').val('');
                                    }
                                }
                            });
                        } else {
                            $('#txtEmployeeCode').val('');
                            $('#txtEmployeeDescription').val('');
                            $('#txtNIC').val('');
                        }
                    }

                }
                else {
                    $('#txtEmployeeCode').val('');
                    $('#txtEmployeeDescription').val('');
                    $('#txtNIC').val('');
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
                                    $('#txtNIC').val('');

                                } else {
                                    $.ajax({
                                        url: "../WebServices/GLService.asmx/GetEmpNIC",
                                        data: "{ 'empNo': '" + result[1] + "' }",
                                        dataType: "json",
                                        type: "POST",
                                        contentType: "application/json; charset=utf-8",
                                        success: function (data) {
                                            debugger;
                                            $('#txtNIC').val(data.d);
                                            // Check Dual job

                                            $.ajax({
                                                url: "../WebServices/GLService.asmx/IsDualJobEmpNIC",
                                                data: "{ 'nicNo': '" + data.d + "' }",
                                                dataType: "json",
                                                type: "POST",
                                                contentType: "application/json; charset=utf-8",
                                                success: function (data) {

                                                    debugger;
                                                    if (data.d) {
                                                        $("#msgDualJob").removeAttr('hidden');
                                                    }
                                                    else {
                                                        $("#msgDualJob").attr("hidden", true);
                                                    }

                                                }
                                            });

                                        }
                                    });
                                    $('#txtEmployeeDescription').val(result[0].split('~')[1]);
                                    $('#txtEmployeeCode').val(result[1]);
                                    $('#<%=txtLeaveCodeDescription.ClientID%>').focus();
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
                                        $('#txtNIC').val('');

                                    }
                                }
                            });
                        } else {
                            $('#txtEmployeeCode').val('');
                            $('#txtEmployeeDescription').val('');
                            $('#txtNIC').val('');

                        }
                    }

                }
                else {
                    $('#txtEmployeeCode').val('');
                    $('#txtEmployeeDescription').val('');
                    $('#txtNIC').val('');
                }

                $('#txtLeaveCodeDescription').val('');
                $('#txtLeaveCode').val('');
            });



            var txtLeaveType = $('#<%=txtLeaveCodeDescription.ClientID%>');
            var txtLeaveCode = $('#<%=txtLeaveCode.ClientID%>');

            txtLeaveType.blur(function () {
                debugger
                var result = txtLeaveType.val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {
                        debugger
                        $.ajax({
                            url: "../WebServices/GLService.asmx/LeaveCodeExists",
                            data: "{ 'description': '" + result[0] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    txtLeaveCode.val('');
                                    txtLeaveType.val('');

                                } else {
                                    txtLeaveType.val(result[0]);
                                    txtLeaveCode.val(result[1]);
                                    $('#<%=txtAttandanceRuleDescription.ClientID%>').focus();
                                }
                            }
                        });




                    }
                    else {
                        var description = txtLeaveType.val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/LeaveCodeExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + txtLeaveCode.val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        txtLeaveCode.val('');
                                        txtLeaveType.val('');

                                    }
                                }
                            });
                        } else {
                            txtLeaveCode.val('');
                            txtLeaveType.val('');

                        }
                    }

                }
                else {
                    txtLeaveCode.val('');
                    txtLeaveType.val('');
                }
            });

            txtLeaveType.change(function () {

                debugger

                var result = txtLeaveType.val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {

                        $.ajax({
                            url: "../WebServices/GLService.asmx/LeaveCodeExists",
                            data: "{ 'description': '" + result[0] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    txtLeaveCode.val('');
                                    txtLeaveType.val('');

                                } else {
                                    txtLeaveType.val(result[0]);
                                    txtLeaveCode.val(result[1]);
                                    $('#<%=txtAttandanceRuleDescription.ClientID%>').focus();
                                }
                            }
                        });




                    }
                    else {
                        var description = txtLeaveType.val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/LeaveCodeExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + txtLeaveCode.val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        txtLeaveCode.val('');
                                        txtLeaveType.val('');

                                    }
                                }
                            });
                        } else {
                            txtLeaveCode.val('');
                            txtLeaveType.val('');

                        }
                    }

                }
                else {
                    txtLeaveCode.val('');
                    txtLeaveType.val('');
                }
            });


















            var txtAttandanceRule = $('#<%=txtAttandanceRuleDescription.ClientID%>');
            var txtAttandanceRuleCode = $('#<%=txtAttandanceRuleCode.ClientID%>');
            txtAttandanceRule.blur(function () {


                debugger;
                var result = txtAttandanceRule.val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {

                        $.ajax({
                            url: "../WebServices/GLService.asmx/AttandanceRuleCodeExists",
                            data: "{ 'description': '" + result[0] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    txtAttandanceRuleCode.val('');
                                    txtAttandanceRule.val('');

                                } else {
                                    txtAttandanceRule.val(result[0]);
                                    txtAttandanceRuleCode.val(result[1]);
                                    $('#<%=txtRequestDate.ClientID%>').focus();
                                }
                            }
                        });




                    }
                    else {
                        var description = txtAttandanceRule.val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/AttandanceRuleCodeExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + txtAttandanceRuleCode.val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        txtAttandanceRuleCode.val('');
                                        txtAttandanceRule.val('');

                                    }
                                }
                            });
                        } else {
                            txtAttandanceRuleCode.val('');
                            txtAttandanceRule.val('');

                        }
                    }

                }
                else {
                    txtAttandanceRuleCode.val('');
                    txtAttandanceRule.val('');
                }
            });

            txtAttandanceRule.change(function () {


                var result = txtAttandanceRule.val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {

                        $.ajax({
                            url: "../WebServices/GLService.asmx/AttandanceRuleCodeExists",
                            data: "{ 'description': '" + result[0] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                debugger;
                                if (data.d == '0') {
                                    txtAttandanceRuleCode.val('');
                                    txtAttandanceRule.val('');

                                } else {
                                    txtAttandanceRule.val(result[0]);
                                    txtAttandanceRuleCode.val(result[1]);
                                    $('#<%=txtRequestDate.ClientID%>').focus();
                                }
                            }
                        });




                    }
                    else {
                        var description = txtAttandanceRule.val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/AttandanceRuleCodeExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + txtAttandanceRuleCode.val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {

                                    debugger;
                                    if (data.d == '0') {
                                        txtAttandanceRuleCode.val('');
                                        txtAttandanceRule.val('');

                                    }
                                }
                            });
                        } else {
                            txtAttandanceRuleCode.val('');
                            txtAttandanceRule.val('');

                        }
                    }

                }
                else {
                    txtAttandanceRuleCode.val('');
                    txtAttandanceRule.val('');
                }
            });


























        }

        function acetxtLeaveCodeDescription_OnClientPopulating(sender, args) {
            debugger;
            sender.set_contextKey(document.getElementById('txtEmployeeCode').value);
        }
    </script>

</asp:Content>
<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="content_fullwidth">
                <div id="pnlmessage" runat="server"></div>

                <div hidden id="msgDualJob">
                    <div class="info">
                        <div class='message-box-wrap'><strong>Info! </strong>This Employee has Dual Jobs.</div>
                    </div>
                </div>

                <div style="margin-bottom: 20px;"></div>
                <div class="container">
                    <table id="Table1" runat="server" class="shadow backimage Maintabel">


                        <tr>
                            <td colspan="2">
                                <div id="ctl00_sgpane" class="searchDIV">

                                    <div style="border-bottom: 0px solid #d5d5d5; width: 100%">
                                        <table width="550" border="0" cellpadding="0" cellspacing="0">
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
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" Enabled="true" OnClick="btnSearch_Click" /></td>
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
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Code" SortExpression="ELReq_No" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkgbrid" runat="server" Text='<%#Eval("ELReq_No") %>' OnClick="bid_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee" SortExpression="Name" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("Name") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee No" SortExpression="emp_no" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text='<%#Eval("emp_no") %>'></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Request Date" SortExpression="RequestDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRequestDate" runat="server" Text='<%#Eval("RequestDate") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Reason" SortExpression="Reason" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReason" runat="server" Text='<%#Eval("Reason") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--  <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Authenticator" SortExpression="AppAuth_PersonName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAppAuth_PersonName" runat="server" Text='<%#Eval("AppAuth_PersonName") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Status" SortExpression="Status" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%#Eval("Status") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                    </Columns>
                                </asp:GridView>



                            </td>
                            <td style="vertical-align: baseline;">
                                <fieldset>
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
                                                    <asp:TextBox ID="txtCode" runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <span id="spanEmployee" class="heading_black_thin">Employee</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ClientIDMode="Static" ID="txtEmployeeDescription" runat="server" CssClass="req" AutoPostBack="false" ></asp:TextBox>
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
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtEmployeeCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />

                                                    <asp:TextBox ID="txtNIC" ClientIDMode="Static" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>


                                                </td>


                                            </tr>


                                            <tr>
                                                <td>
                                                    <span id="spanLeaveType" class="heading_black_thin">Leave Category</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ClientIDMode="Static" ID="txtLeaveCodeDescription" runat="server" CssClass="req" AutoPostBack="false"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="acetxtLeaveCodeDescription"
                                                        TargetControlID="txtLeaveCodeDescription" ServiceMethod="GetLeaveTypes"
                                                        CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1"
                                                        CompletionInterval="100" EnableCaching="true"
                                                        ServicePath="~/WebServices/GLService.asmx"
                                                        UseContextKey="true"
                                                        OnClientPopulating="acetxtLeaveCodeDescription_OnClientPopulating"
                                                        FirstRowSelected="true"
                                                        CompletionListCssClass="CompletionListCssClass"
                                                        CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="txtwetxtLeaveCodeDescription" runat="server"
                                                        TargetControlID="txtLeaveCodeDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ID="txtLeaveCode" ClientIDMode="Static" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvtxtLeaveCode" ControlToValidate="txtLeaveCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" /></td>

                                            </tr>



                                            <tr>
                                                <td>
                                                    <span id="spanAttandanceRule" class="heading_black_thin">Leave Type</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ClientIDMode="Static" ID="txtAttandanceRuleDescription" runat="server" CssClass="req" AutoPostBack="false"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="acetxtAttandanceRuleDescription" TargetControlID="txtAttandanceRuleDescription" ServiceMethod="GetAttandanceRule" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="txtwetxtAttandanceRule" runat="server"
                                                        TargetControlID="txtAttandanceRuleDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ID="txtAttandanceRuleCode" ClientIDMode="Static" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rftxtAttandanceRuleCode" ControlToValidate="txtAttandanceRuleCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />

                                                </td>

                                            </tr>


                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanRequestDate" class="heading_black_thin">Request Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtRequestDate" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_requestDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtRequestDate">
                                                    </cc1:CalendarExtender>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanFromDate" class="heading_black_thin">From Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtFromDate" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_FromDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtFromDate">
                                                    </cc1:CalendarExtender>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanToDate" class="heading_black_thin">To Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtToDate" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_ToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtToDate">
                                                    </cc1:CalendarExtender>

                                                </td>
                                            </tr>


                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanReason" class="heading_black_thin">Reason</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtReason" runat="server" MaxLength="45" AutoPostBack="false"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr style="display: none">
                                                <td class="fCaption">
                                                    <span id="spanStatus" class="heading_black_thin">Status</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="ddl" Enabled="false">
                                                        <asp:ListItem Text="Under Process" Value="UP" Selected="True" />
                                                        <asp:ListItem Text="Approved" Value="A" />
                                                        <asp:ListItem Text="Rejected" Value="R" />
                                                    </asp:DropDownList>

                                                </td>
                                            </tr>


                                            <tr visible="false" style="display: none">
                                                <td class="fCaption">
                                                    <span id="spanAuthenticator" class="heading_black_thin" title="Person name who is authorizing leave request">Authenticator</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAuthoriazor" runat="server" Enabled="false" MaxLength="45" AutoPostBack="false"></asp:TextBox>

                                                </td>
                                            </tr>
                                             <tr>
           <td class="fCaption">
        <span class="heading_black_thin">Upload Bulk Employee Leave Request </span>
    </td>
    <td>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlUploader" runat="server" Visible="true">
                    <asp:FileUpload ID="LeaveRequestFile" runat="server" />
                    <%--<asp:Button ID="btnupdatesalarybreakups" runat="server" Text="Update Salary Breakups" OnClick="btnupdatesalarybreakups_Click" />--%>
                </asp:Panel>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnUpload" />
            </Triggers>
        </asp:UpdatePanel>
        <asp:Label ID="lblMessage" runat="server" ForeColor="Green" Visible="false" />


    </td>
</tr>

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="Editmode" Value="0" runat="server" />
                                    <asp:Button ID="btnsave" runat="server" Text="Save" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Update" OnClick="btnupdate_Click" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClick="btndelete_Click" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                     <asp:Button ID="btnUpload" runat="server" Text="Bulk Insertion Leave Request" Enabled="true" OnClick="btnBulkUpload_Click" />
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
