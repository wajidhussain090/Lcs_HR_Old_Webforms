<%@ Page Title="Advance Salary Voucher" Language="C#" AutoEventWireup="true" CodeFile="AdvanceSalaryVoucher.aspx.cs" Inherits="AdvanceSalaryVouchers" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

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
            $('#<%=cbEmpID.ClientID%>').change(function () {

                $('#<%=txtEmployeeDescription.ClientID%>')
                            .attr("disabled", !this.checked);
                $('#<%=ddlDepartments.ClientID%>')
                .prop("disabled", this.checked ? true : false);


            });
            $('#<%=cbJoiningDate.ClientID%>').change(function () {

                $('#<%=ddlYear.ClientID%>').attr("disabled", !this.checked);
                $('#<%=ddlMonth.ClientID%>').attr("disabled", !this.checked);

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
                                                <legend>Filters</legend>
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

                                                            <asp:TextBox ID="txtEmployeeCode" ClientIDMode="Static" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>


                                                        </td>
                                                        <td>
                                                            <asp:CheckBox Text=" " runat="server" ID="cbEmpID" CssClass="checkbox" />
                                                        </td>


                                                    </tr>
                                          <tr>
                                       <td class="fCaption">
                                           <span id="lbltemperorymode" class="heading_black_thin">Temporary</span>
                                       </td>
                                       <td>
                                           <asp:CheckBox 
                                               ID="temp" 
                                               runat="server" 
                                               AutoPostBack="true" 
                                               Text="Temporary Employee" 
                                               OnCheckedChanged="temp_CheckedChange" 
                                            
                                               Checked="false" />
                                       </td>
                                   </tr>    


                                               <tr>
                                                <td class="fCaption" width="100">
                                                   <span id="spanCity" class="heading_black_thin">City</span>
                                                    </td>
                                                   <td colspan="2">
                                                   <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req" AutoPostBack="true" Width="180px">
                                                      </asp:DropDownList>
                                                          </td>
                                                           </tr>
                                            <%--        <asp:RequiredFieldValidator ID="rfvCity" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="ddlCity" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="00">
                                                    </asp:RequiredFieldValidator>--
                                                </td>

                                            </tr>--%>
                                                    <tr>
                                                        <td class="fCaption">
                                                             <span id="span1" runat="server" class="heading_black_thin">Department</span>
                                                        </td>
                                                         <td colspan="2">
                                                              <asp:DropDownList ID="ddlPDept" runat="server" CssClass="ddl" Width="180px" AutoPostBack="true" OnSelectedIndexChanged="ddlPDept_SelectedIndexChanged"></asp:DropDownList>
                                          
                                                             </td>
                                                    </tr>


                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanDepartment" runat="server" class="heading_black_thin">Sub Department</span>
                                                </td>
                                                <td colspan="2">

                                                    <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl" Width="180px" OnSelectedIndexChanged="ddlDepartments_SelectedIndexChanged"></asp:DropDownList>
                                                   
                                                    <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="No Cities Found" LoadingText="Loading Cities" PromptText="All Cities" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>
                                                  <%--  <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="ddlCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown> --%>
                                                </td>
                                            </tr>

                                                    <tr runat="server" id="rowLocation">
                                                  <td class="fCaption">
                                                    <span id="Span3" runat="server" class="heading_black_thin">Location</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlLocation" runat="server" CssClass="ddl" Width="180px"></asp:DropDownList>
                                                    <cc1:CascadingDropDown ID="cdddLocation" runat="server" Category="Location"  ParentControlID="ddlCity" EmptyText="No Location Found" LoadingText="Loading Location" PromptText="All Location " SelectedValue="0" ServiceMethod="GetLocations" TargetControlID="ddlLocation" PromptValue="0" EmptyValue="0" UseContextKey="True"></cc1:CascadingDropDown> 
                                                    </td>
                                                     </tr>



                                                    <tr>
                                                        <td class="fCaption">
                                                            <span id="lblJoinDateFromDate" class="heading_black_thin">Year</span>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlYear" runat="server" CssClass="ddl" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true" Width="100px">
                                                            </asp:DropDownList>
                                                        </td>

                                                        <td class="fCaption">
                                                            <span id="lblJoinDateToDate" class="heading_black_thin">Month</span>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl" Width="100px">
                                                    </asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            <asp:CheckBox Text=" " ID="cbJoiningDate"  runat="server" Checked="true" OnCheckedChanged="checkBoxDate_CheckedChanged" />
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
                                                <asp:Label ID="hdrLblEmp_No" runat="server" Text="Record #"></asp:Label>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkEmp_N" runat="server" Text=" " />
                                                <asp:Label ID="lblcode" runat="server" Text='<%#Eval("code") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Emp No" SortExpression="emp_no" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" ItemStyle-Width="100px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblempno" runat="server" Text='<%#Eval("emp_no") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee" SortExpression="NAME" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmpName" runat="server" Text='<%#Eval("NAME") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Year" SortExpression="year" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" ItemStyle-Width="80px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAppointDate" runat="server" Text='<%#Eval("year") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Month" SortExpression="month" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" ItemStyle-Width="110px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNIC_NO" runat="server" Text='<%#Eval("month") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Amount" SortExpression="amount" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" ItemStyle-Width="180px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDesignation" runat="server" Text='<%#Eval("amount") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                         <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Last Print Date" SortExpression="lPrintDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" ItemStyle-Width="180px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLastPrintDate" runat="server" Text='<%#Eval("lPrintDate") %>'></asp:Label>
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
                                        <asp:Button ID="BtnTempView" runat="server" Enabled="false" OnClick="btn_temp_View_Click" Text="Temparory Employee Apply Filters" ValidationGroup="vg" />
                                        <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" Text="Export Vouchers" ValidationGroup="vg" />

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
