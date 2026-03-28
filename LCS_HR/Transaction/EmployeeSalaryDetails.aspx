<%@ Page Title="Employee Salary Details" Language="C#" AutoEventWireup="true" CodeFile="EmployeeSalaryDetails.aspx.cs" Inherits="EmployeeSalaryDetails"
    MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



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

                                } else {
                                    $('#txtEmployeeDescription').val(result[0].split('~')[1]);
                                    $('#txtEmployeeCode').val(result[1]);
                                    $('#<%=txtSalaryAmount.ClientID%>').focus();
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
                                    $('#<%=txtSalaryAmount.ClientID%>').focus();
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

            $('#<%=txtAmountCash.ClientID%>').numeric({ decimalPlaces: 2 });
            $('#<%=txtIncrementAmount.ClientID%>').numeric({ decimalPlaces: 2 });
            $('#<%=txtSalaryAmount.ClientID%>').numeric({ decimalPlaces: 2 });


            $('#ContentPlaceHolder1_txtSalaryAmount').change(function () {
                debugger;

                var amt = $(this).val();
                if (amt != "" && amt != "0") {

                    amt = parseInt(amt);
                    $("#ContentPlaceHolder1_txtIncrementAmount").val(amt);
                    if (amt >= 40000) {
                        // var otherAllo = $("#txtOtherAllownces").val() == "" ? 0 : parseFloat($("#txtOtherAllownces").val());
                        // var fuel = $("#txtFuel").val() == "" ? 0 : parseFloat($("#txtFuel").val());
                        //  amt = amt - (otherAllo + fuel);
                        var basicSalary = Math.round((amt * 65) / 100);
                        var allowncesAmt = Math.round(amt - basicSalary);
                        var houseRent = Math.round((basicSalary * 30) / 100);
                        var medical = Math.round((basicSalary * 10) / 100);
                        var utility = Math.round(allowncesAmt - (houseRent + medical));
                        // var entertainment = Math.round((allowncesAmt * 5) / 100);
                        // var conveyance = Math.round((allowncesAmt * 5) / 100);
                        // var cola = Math.round((allowncesAmt - (houseRent + medical + utility + entertainment + conveyance)));


                        $("#txtFixBasicSalary").val('');
                        $("#txtbasicsalary").val(basicSalary);
                        $("#txtHouseRent").val(houseRent);
                        $("#txtMedical").val(medical);
                        $("#txtUtility").val(utility);
                        //  $("#txtEntertainment").val(entertainment);
                        //  $("#txtConveyance").val(conveyance);
                        //  $("#txtCOLA").val(cola);
                        //  $("#txtGrossSalary").val(basicSalary + allowncesAmt + otherAllo + fuel);
                    }
                    else if (amt < 40000) {
                        // var otherAllo = $("#txtOtherAllownces").val() == "" ? 0 : parseFloat($("#txtOtherAllownces").val());
                        // var fuel = $("#txtFuel").val() == "" ? 0 : parseFloat($("#txtFuel").val());
                        //  amt = amt - (otherAllo + fuel);
                        var basicSalary = Math.round((amt * 80) / 100);
                        var allowncesAmt = Math.round(amt - basicSalary);
                        var houseRent = Math.round((basicSalary * 13.93) / 100);
                        var medical = Math.round((basicSalary * 2.59) / 100);
                        var utility = Math.round(allowncesAmt - (houseRent + medical));
                        // var entertainment = Math.round((allowncesAmt * 5) / 100);
                        // var conveyance = Math.round((allowncesAmt * 5) / 100);
                        // var cola = Math.round((allowncesAmt - (houseRent + medical + utility + entertainment + conveyance)));


                        $("#txtFixBasicSalary").val('');
                        $("#txtbasicsalary").val(basicSalary);
                        $("#txtHouseRent").val(houseRent);
                        $("#txtMedical").val(medical);
                        $("#txtUtility").val(utility);
                        //  $("#txtEntertainment").val(entertainment);
                        //  $("#txtConveyance").val(conveyance);
                        //  $("#txtCOLA").val(cola);
                        //  $("#txtGrossSalary").val(basicSalary + allowncesAmt + otherAllo + fuel);
                    }

                    else {
                        $("#txtFixBasicSalary").val(amt);

                        $(this).val('');
                        $("#txtFixBasicSalary").trigger('change');


                    }


                }

            });


            $('#txtFixBasicSalary').change(function () {

                debugger;
                var amt = $(this).val();
                if (amt != "" && amt != "0") {
                    amt = parseInt(amt);

                    if (amt >= 40000) {
                        $(this).val('')
                        $("#ContentPlaceHolder1_txtSalaryAmount").val(amt);
                        $("#ContentPlaceHolder1_txtIncrementAmount").val(amt);
                        $("#ContentPlaceHolder1_txtSalaryAmount").trigger('change')
                    }

                    else if (amt < 40000) {
                        $(this).val('')
                        $("#ContentPlaceHolder1_txtSalaryAmount").val(amt);
                        $("#ContentPlaceHolder1_txtIncrementAmount").val(amt);
                        $("#ContentPlaceHolder1_txtSalaryAmount").trigger('change')
                    }
                    else {
                        debugger;
                        $('#ContentPlaceHolder1_txtSalaryAmount').val('')
                        $('#ContentPlaceHolder1_txtIncrementAmount').val('')
                        $("#txtbasicsalary").val('');
                        $("#txtHouseRent").val('');
                        $("#txtMedical").val('');
                        $("#txtUtility").val('');
                        $("#txtEntertainment").val('');
                        $("#txtConveyance").val('');
                        $("#txtCOLA").val('');
                        var otherAllo = $("#txtOtherAllownces").val() == "" ? 0 : parseFloat($("#txtOtherAllownces").val());
                        var fuel = $("#txtFuel").val() == "" ? 0 : parseFloat($("#txtFuel").val());
                        // $("#txtGrossSalary").val(amt  + otherAllo + fuel);
                    }
                }




            });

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
                                                        <asp:Button ID="btnClearSearch" runat="server" Text="Clear Search" Enabled="true" OnClick="btnClearSearch_Click" /></td>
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


                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="dg1_PageIndexChanging" AllowPaging="true" PageSize="12" OnRowDataBound="dg1_RowDataBound"
                                    Width="100%" ShowHeader="true" ShowFooter="true" CssClass="tablesorter">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Code" SortExpression="Code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkCode" runat="server" Text='<%#Eval("Code") %>' OnClick="lnkCode_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>



                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee" SortExpression="NAME" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblName" runat="server" Text='<%#Eval("NAME") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee No" SortExpression="emp_no" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text='<%#Eval("emp_no") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Salary" SortExpression="ReasonSalaryAmount" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSalaryAmount" runat="server" Text='<%#Eval("SalaryAmount") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <%--                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="From" SortExpression="EffectiveFrom" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%#Eval("EffectiveFrom")%>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Increased Salary" SortExpression="IncrementAmount" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("IncrementAmount") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Taxable Amount" SortExpression="AmtCash" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAmtCash" runat="server" Text='<%#Eval("AmtCash") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Mode" SortExpression="Mode" HeaderStyle-HorizontalAlign="left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIncrementAmount" runat="server" Text='<%#Eval("Mode") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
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
                                                    <span id="spanCode" class="heading_black_thin">Code</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtSalaryDetailCode" runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <span id="spanEmployee" class="heading_black_thin">Employee</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEmployeeDescription" ClientIDMode="Static" runat="server" CssClass="req" Width="270px" AutoPostBack="false" OnTextChanged="txtEmployeeDescription_TextChanged"></asp:TextBox>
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


                                                </td>

                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Basic Salary</span>
                                                </td>

                                                 <td>
                                                    <asp:TextBox ID ="txtFixBasicSalary" runat="server" ClientIDMode="Static" Width="190px" MaxLength="45" CssClass="req"></asp:TextBox>
                                                   

                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanSalaryAmount" class="heading_black_thin">Fixed Gross Salary</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtSalaryAmount" runat="server" Width="190px" MaxLength="45" CssClass="req"></asp:TextBox>
                                                    <%--<asp:RequiredFieldValidator ID="rfvtxtSalaryAmount" ControlToValidate="txtSalaryAmount" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />--%>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanFromDate" class="heading_black_thin">Appointment Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEffectiveFrom" Width="100px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_effectiveFrom" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtEffectiveFrom">
                                                    </cc1:CalendarExtender>

                                                </td>
                                            </tr>

                                            <%--<tr>
                                                <td class="fCaption">
                                                    <span id="spanPctAmount" class="heading_black_thin">To</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEffectiveTo" Width="100px" runat="server" AutoPostBack="false" Enabled="False" />
                                                    <cc1:CalendarExtender ID="_effectiveTo" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtEffectiveTo">
                                                    </cc1:CalendarExtender>


                                                </td>
                                            </tr>--%>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanIncrementAmount" class="heading_black_thin">After Probation</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtIncrementAmount" runat="server" Width="190px" MaxLength="45" CssClass="req"></asp:TextBox>
                                                    [Salary + Increment]
                                                   <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtIncrementAmount" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />--%>


                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanpaymode" class="heading_black_thin">Pay Mode</span>
                                                </td>
                                                <td>
                                                    <asp:RadioButton ID="rdbCash" runat="server" GroupName="mode" Text="Cash" Checked="true" OnCheckedChanged="rdbCash_CheckedChanged" AutoPostBack="true" />
                                                    <asp:RadioButton ID="rdbBank" runat="server" Text="Bank" GroupName="mode" Checked="false" OnCheckedChanged="rdbCash_CheckedChanged" AutoPostBack="true" />
                                                    <asp:RadioButton ID="rdbchk" runat="server" Text="Cheque" GroupName="mode" Checked="false" OnCheckedChanged="rdbCash_CheckedChanged" AutoPostBack="true" />

                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                     
                                                </td>
                                               <td>
                                                   <asp:CheckBox ID="chkPaymentMode" runat="server" Text="Change Only Payment Mode"  Checked="true"  ToolTip="Acknowledment" />
                                               </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spantax" class="heading_black_thin">Tax Payable Amt</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAmountCash" runat="server" Width="190px" CssClass="req" MaxLength="45" Enabled="false"></asp:TextBox><span runat="server" id="banktax" visible="false">If Tax on complete salary enter "0"</span>
                                                    <asp:RequiredFieldValidator ID="RFVTPA" ControlToValidate="txtAmountCash" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />

                                                </td>
                                            </tr>


                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanComments" class="heading_black_thin">Comments</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtComments" MaxLength="45" runat="server" Width="190px" AutoPostBack="false"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Basic Salary</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtbasicsalary" runat="server" Text="0" CssClass="req" Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Total Fixed Allowences</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txttotalfixedallownce" runat="server" Text="0" CssClass="req" Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>

                                          <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">House Rent</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtHouseRent" runat="server"  Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Medical</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtMedical" runat="server"  Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Utility</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtUtility" runat="server"  Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>
                                           <%--  <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Entertainment</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtEntertainment" runat="server"  Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr> --%>
                                          <%--   <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Conveyance</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtConveyance" runat="server"   Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr> --%>
                                        <%--    <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Cola</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtCOLA" runat="server"   Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr> --%>
                                           
                                             <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Other Allownces</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtOtherAllownces" runat="server"   Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>

                                            
                                             
                                             <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin" >Salary Adjustment Fixed</span>
                                                </td>
                                                 <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtsalaryadj" runat="server" Text="0" CssClass="req" Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                <%-- <caption>
                                                     &nbsp;&nbsp;&nbsp;&nbsp;
                                                     <tr>
                                                         <td>
                                                             <asp:TextBox ID="txtsalaryadj" runat="server" ClientIDMode="Static" CssClass="req" Enabled="false" Text="0" Width="150px"></asp:TextBox>
                                                         </td>
                                                     </tr>
                                                 </caption>--%>
                                                
                                            </tr>

                                            
                                            

                                            <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Total Fixed Gross</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txttotalgross" runat="server" Text="0" CssClass="req" Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">New Basic Salary</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtnewbasicsalary" runat="server" Text="0" CssClass="req" Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Fuel Amount</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtFuel" runat="server"   Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Other Extras Fixed</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtotherfixed" runat="server" Text="0" CssClass="req" Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Total Gross Salary</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtGrossSalary" runat="server" Text="0" CssClass="req" Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>

                                              <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Health Insurance Deduction</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtmedicalded" runat="server" Text="0" CssClass="req" Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>

                                             <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Claim Deduction</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtclaimded" runat="server" Text="0" CssClass="req" Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>

                                             <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">EOBI Deduction</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txteobided" runat="server" Text="0" CssClass="req" Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>

                                             <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">SESSI Deduction</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtsessided" runat="server" Text="0" CssClass="req" Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>

                                             <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Internet Deduction</span>
                                                </td>
                                                <td>
                                                     <asp:TextBox ClientIDMode="Static" ID="txtinternet" runat="server" Text="0" CssClass="req" Width="150px" Enabled="false" ></asp:TextBox>
                                                </td>
                                                
                                            </tr>
                                        <tr>
    <td class="fCaption">
        <span class="heading_black_thin">Upload Emp_No Excel File</span>
    </td>
    <td>
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>
                <asp:FileUpload ID="FileUpload1" runat="server" />
                <br />
                <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" />
            </ContentTemplate>
            
            <Triggers>
                <asp:PostBackTrigger ControlID="btnUpload" />
            </Triggers>
        </asp:UpdatePanel>
    </td>
</tr>


                                        <%--  <tr>
            <td class="fCaption">
                <span class="heading_black_thin">Upload Emp_No For Update Salary Breakups </span>
            </td>
            <td>
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <asp:FileUpload ID="SalaryBreakups" runat="server" />
                
                        <%--<asp:Button ID="btnupdatesalarybreakups" runat="server" Text="Update Salary Breakups" OnClick="btnupdatesalarybreakups_Click" />--%>
<%--                    </ContentTemplate>
 <Triggers>
                <asp:PostBackTrigger ControlID="BtnUpdateBreakup" />
            </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr>--%>--%>


                                            <tr>
    <td class="fCaption">
        <span class="heading_black_thin">Upload Emp_No For Update Salary Breakups</span>
    </td>
    <td>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlUploader" runat="server" Visible="false">
                    <asp:FileUpload ID="SalaryBreakups" runat="server" />
                    <%--<asp:Button ID="btnupdatesalarybreakups" runat="server" Text="Update Salary Breakups" OnClick="btnupdatesalarybreakups_Click" />--%>
                </asp:Panel>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="BtnUpdateBreakup" />
            </Triggers>
        </asp:UpdatePanel>
    </td>
</tr>


                                            <tr>
    <td class="fCaption">
        <span class="heading_black_thin">Upload Emp_No For Bulk Insertion </span>
    </td>
    <td>
        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
            <ContentTemplate>
                <asp:Panel ID="Panel1" runat="server" Visible="true">
                    <asp:FileUpload ID="BulkInerstion" runat="server" />
                    <%--<asp:Button ID="btnupdatesalarybreakups" runat="server" Text="Update Salary Breakups" OnClick="btnupdatesalarybreakups_Click" />--%>
                </asp:Panel>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnUploadinsertion" />
            </Triggers>
        </asp:UpdatePanel>
        <asp:Label ID="lblMessages" runat="server" ForeColor="Green" Visible="false" />
    </td>
</tr>



                                             <tr>
        <td colspan="2">
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" />
        </td>
                                                 </tr>

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnsave" runat="server" Text="Save" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Update" OnClick="btnupdate_Click" Enabled="false" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClick="btndelete_Click" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                    <asp:Button ID="btncalculate" runat="server" Text="Calculate" Enabled="false" OnClick="btncalculate_Click" />
                                    <asp:Button ID="BtnUpdateBreakup" runat="server" Text="Update Salary Break " Enabled="true" OnClick="btnupdatesalarybreakups_Click" />
                                      <asp:Button ID="btnUploadinsertion" runat="server" Text="Bulk Upload Employee Salary Detail" OnClick="btnBulkUpload_Click" />
                                </div>



                            </td>
                        </tr>
                    </table>
                    <asp:UpdateProgress runat="server" ID="PageUpdateProgress" DisplayAfter="0" DynamicLayout="true"
                        AssociatedUpdatePanelID="UpdatePanel1">
                        <ProgressTemplate>
                            <div class="bgTran"></div>
                            <div class="Loading">
                                <span>Please Wait...  <i class="fa fa-cog fa-spin fa-2x"></i></span></div>
                        </ProgressTemplate>

                    </asp:UpdateProgress>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
