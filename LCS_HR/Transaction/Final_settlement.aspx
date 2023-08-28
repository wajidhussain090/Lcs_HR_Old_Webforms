<%@ Page Title="Employee Final Settlement" Language="C#" AutoEventWireup="true" CodeFile="Final_settlement.aspx.cs" Inherits="Final_Settlement" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .site_wrapper {
            width: 2050px !important;
        }

        .wrapper_boxed {
            width: auto !important;
        }

        table th {
            padding: 5px;
        }


        table td {
            padding-left: 5px;
            padding-right: 5px;
        }
    </style>

    <%-- <script type="text/javascript">

        function pageLoad() {


            $('#txtEmployeeDescription').blur(function () {
                var result = $('#txtEmployeeDescription').val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {

                        $.ajax({
                            url: "../WebServices/GLService.asmx/EmployeeExistsInactive",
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
                                }
                            }
                        });

                    }
                    else {
                        var description = $('#txtEmployeeDescription').val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/EmployeeExistsInactive",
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
                            url: "../WebServices/GLService.asmx/EmployeeExistsInactive",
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
                                }
                            }
                        });


                    }
                    else {
                        var description = $('#txtEmployeeDescription').val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/EmployeeExistsInactive",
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
        }
    </script>--%>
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
                                <table class="formTable" width="2000px" border="0" cellpadding="0" cellspacing="5">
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
                                                            <asp:TextBox ClientIDMode="Static" ID="txtEmployeeDescription" runat="server" CssClass="req" Width="150px" AutoPostBack="true" OnTextChanged="txtEmployeeDescription_TextChanged"></asp:TextBox>
                                                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescription" ServiceMethod="getSettlementemployees" CompletionSetCount="100"
                                                                runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                                ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                                CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                            </cc1:AutoCompleteExtender>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                                TargetControlID="txtEmployeeDescription"
                                                                WatermarkText="Use wildcard '%'"
                                                                WatermarkCssClass="watermarked req" />

                                                            <asp:TextBox ID="txtEmployeeCode" ClientIDMode="Static" runat="server" Width="110px" EnableViewState="true" ReadOnly="true" BackColor="ButtonFace"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtEmployeeCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" /></td>
                                        </td>
                                        <td>
                                            <span id="spanEmployee" class="heading_black_thin">Resign Date</span>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtresign" runat="server" Width="150px" Enabled="false"></asp:TextBox>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">&nbsp;</td>
                                    </tr>
                                    <tr runat="server" id="months" visible="false">
                                        <td>
                                            <span id="lblmonth1" runat="server" class="heading_black_thin">Working Days</span>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtmonth1" runat="server" Width="150px" Text="0" ></asp:TextBox>
                                            <asp:HiddenField ID="hdnmonth1" runat="server" Value="0" />

                                        </td>
                                        <td>
                                            <span id="lblmonth2" runat="server" class="heading_black_thin">Working Days</span>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtmonth2" runat="server" Width="150px" Text="0"></asp:TextBox>
                                            <asp:HiddenField ID="hdnmonth2" runat="server" Value="0" />

                                        </td>
                                    </tr>
                                </table>
                                </fieldset>
                                <table>
                                    <tr>
                                        <td colspan="2">&nbsp;</td>
                                    </tr>
                                    <div id="data" runat="server" visible="false">
                                        <tr>
                                            <td>Personal</td>
                                            <td>
                                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="False" Width="600px" CssClass="tablesorter">
                                                    <Columns>
                                                        <asp:BoundField DataField="EMP_NO" HeaderText="Employee No" ReadOnly="True" SortExpression="EMP_NO" ItemStyle-Width="50px" />
                                                        <asp:BoundField DataField="NAME" HeaderText="Name" SortExpression="NAME" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="F_NAME" HeaderText="Father-Name" SortExpression="F_NAME" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="EMP_STATUS" HeaderText="Status" SortExpression="EMP_STATUS" ItemStyle-Width="50px" />
                                                        <asp:BoundField DataField="dual_job_approve" HeaderText="DualJobApp" SortExpression="dual_job_approve" ItemStyle-Width="50px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="generate_salary" HeaderText="Generate-Salary" SortExpression="Generate Salary" ItemStyle-Width="150px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="listerheader" />
                                                    <RowStyle CssClass="gridRow" />
                                                    <AlternatingRowStyle CssClass="altrow" />
                                                    <PagerStyle CssClass="gridfooter" />
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">&nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td>Department</td>
                                            <td>
                                                <asp:GridView ID="dg2" runat="server" AutoGenerateColumns="False" CssClass="tablesorter">
                                                    <Columns>
                                                        <asp:BoundField DataField="Department" HeaderText="Department" ReadOnly="True" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="fromdate" HeaderText="From" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="todate" HeaderText="To" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="listerheader" />
                                                    <RowStyle CssClass="gridRow" />
                                                    <AlternatingRowStyle CssClass="altrow" />
                                                    <PagerStyle CssClass="gridfooter" />
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">&nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td>Shift</td>
                                            <td>
                                                <asp:GridView ID="dg3" runat="server" AutoGenerateColumns="False" CssClass="tablesorter">
                                                    <Columns>
                                                        <asp:BoundField DataField="shift" HeaderText="Shift" ReadOnly="True" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="fromdate" HeaderText="From" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="todate" HeaderText="To" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="listerheader" />
                                                    <RowStyle CssClass="gridRow" />
                                                    <AlternatingRowStyle CssClass="altrow" />
                                                    <PagerStyle CssClass="gridfooter" />
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">&nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td>Salary</td>
                                            <td>
                                                <asp:GridView ID="dg4" runat="server" AutoGenerateColumns="False" CssClass="tablesorter">
                                                    <Columns>
                                                        <asp:BoundField DataField="SalaryAmount" HeaderText="SalaryAmount" ReadOnly="True" ItemStyle-Width="100px" />
                                                        <asp:BoundField DataField="EffectiveFrom" HeaderText="From" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="EffectiveTo" HeaderText="To" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="IncrementAmount" HeaderText="Inc-Amount" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="Current_Flag" HeaderText="Flag" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="AmtCash" HeaderText="AmtCash" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="listerheader" />
                                                    <RowStyle CssClass="gridRow" />
                                                    <AlternatingRowStyle CssClass="altrow" />
                                                    <PagerStyle CssClass="gridfooter" />
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">&nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td>Attendance</td>
                                            <td>
                                                <asp:GridView ID="dg5" runat="server" AutoGenerateColumns="False" CssClass="tablesorter">
                                                    <Columns>
                                                        <asp:BoundField DataField="Year" HeaderText="Year" ReadOnly="True" ItemStyle-Width="50px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="Month" HeaderText="Month" ItemStyle-Width="50px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="Absents" HeaderText="Absents" ItemStyle-Width="50px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="ruleAbsents" HeaderText="Rule-Abs" ItemStyle-Width="50px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="adjustmentAbsent" HeaderText="Adj-Abs" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                        <asp:BoundField DataField="adjustmentRAbsent" HeaderText="Adj-RAbs" ItemStyle-Width="100px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="listerheader" />
                                                    <RowStyle CssClass="gridRow" />
                                                    <AlternatingRowStyle CssClass="altrow" />
                                                    <PagerStyle CssClass="gridfooter" />
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">&nbsp;</td>
                                        </tr>
                                        <tr>
                                            <td>Salary</td>
                                            <td>
                                                <asp:GridView ID="dg6" runat="server" AutoGenerateColumns="false" Width="100%" CssClass="tablesorter">
                                                    <Columns>
                                                        <asp:BoundField DataField="Year" HeaderText="Year" ReadOnly="True" SortExpression="Year" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="Month" HeaderText="Month" ReadOnly="True" SortExpression="Month" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="Dept" HeaderText="Dept" SortExpression="Dept" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="SalaryProcessedDate" HeaderText="date" SortExpression="SalaryProcessedDate" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="WorkedDays" HeaderText="days" SortExpression="WorkedDays" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="currentsalary" HeaderText="salary" SortExpression="currentsalary" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="AbsentDays" HeaderText="Abs" SortExpression="AbsentDays" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="RAbsentDays" HeaderText="RAbs" SortExpression="RAbsentDays" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="Absent_amt" HeaderText="Abs_amt" SortExpression="Absent_amt" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="OT_Amount" HeaderText="OT" SortExpression="OT_Amount" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="PT_Amount" HeaderText="PT" SortExpression="PT_Amount" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="extra_hours" HeaderText="ex_hrs" SortExpression="extra_hours" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="extra_hours_amt" HeaderText="eh_amt" SortExpression="extra_hours_amt" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="extra_days" HeaderText="ex_days" SortExpression="extra_days" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="extra_days_amt" HeaderText="exd_amt" SortExpression="extra_days_amt" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="extra_fuel" HeaderText="ex_fuel" SortExpression="extra_fuel" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="extra_fuel_amt" HeaderText="exf_amt" SortExpression="extra_fuel_amt" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="Extra_amount" HeaderText="Ex_amt" SortExpression="Extra_amount" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="Fuel_pday" HeaderText="F_pday" SortExpression="Fuel_pday" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="Fuel_days" HeaderText="F_days" SortExpression="Fuel_days" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="Fuel_Amount" HeaderText="F_Amt" SortExpression="Fuel_Amount" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="CommAmount" HeaderText="Comm" SortExpression="CommAmount" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="Allowances" HeaderText="Allw" SortExpression="Allowances" ItemStyle-Width="200px" />
                                                        <%--<asp:BoundField DataField="deductions" HeaderText="ded" SortExpression="deductions" ItemStyle-Width="200px" />--%>
                                                        <asp:BoundField DataField="Loan" HeaderText="Loan" SortExpression="Loan" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="Advance" HeaderText="Adv" SortExpression="Advance" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="Tax" HeaderText="Tax" SortExpression="Tax" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="GrossPay" HeaderText="GPay" SortExpression="GrossPay" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="Total_Deduction" HeaderText="Tot_Ded" SortExpression="Total_Deduction" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="NetPay" HeaderText="Net" SortExpression="Net" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="CashPayment" HeaderText="Cash" SortExpression="CashPayment" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="amount_bank" HeaderText="bank" SortExpression="amount_bank" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="amount_cash" HeaderText="a_cash" SortExpression="amount_cash" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="Payment_Mode" HeaderText="Mode" SortExpression="Payment_Mode" ItemStyle-Width="200px" />
                                                        <asp:BoundField DataField="payslip" HeaderText="Payslip" SortExpression="Payslip" ItemStyle-Width="200px" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="listerheader" />
                                                    <RowStyle CssClass="gridRow" />
                                                    <AlternatingRowStyle CssClass="altrow" />
                                                    <PagerStyle CssClass="gridfooter" />
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                        <%--<tr>
                                                        <td colspan="2">&nbsp;</td>
                                                    </tr>
                                                    <tr>
                                                        <td>Department</td>
                                                        <td>
                                                            <asp:GridView ID="dg7" runat="server" AutoGenerateColumns="False" Width="100%" CssClass="tablesorter">
                                                                <Columns>
                                                                    <asp:BoundField DataField="Department" HeaderText="Department" ReadOnly="True" ItemStyle-Width="200px" />
                                                                    <asp:BoundField DataField="fromdate" HeaderText="fromdate" ItemStyle-Width="200px" />
                                                                    <asp:BoundField DataField="todate" HeaderText="todate" ItemStyle-Width="200px" />
                                                                </Columns>
                                                                <HeaderStyle CssClass="listerheader" />
                                                                <RowStyle CssClass="gridRow" />
                                                                <AlternatingRowStyle CssClass="altrow" />
                                                                <PagerStyle CssClass="gridfooter" />
                                                            </asp:GridView>
                                                        </td>
                                                    </tr>--%>
                                    </div>
                                </table>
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
                                    <asp:Button ID="btnView" runat="server" Text="Apply Filters" ValidationGroup="vg" Visible="false" />
                                    <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" Text="Generate" ValidationGroup="vg" />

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
