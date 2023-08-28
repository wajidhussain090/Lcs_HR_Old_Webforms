<%@ Page Title="Employee Bank Detail" Language="C#" AutoEventWireup="true" CodeFile="emp_bank.aspx.cs" Inherits="emp_bank" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=dg1.ClientID %>').Scrollable({
                ScrollHeight: $(document).height() / 2,
                IsInUpdatePanel: true
            });
        });

        function pageLoad() {
            var txtEmpDescription = $('#<%=txtempdesc.ClientID%>');
            var txtEmpID = $('#<%=txtempcode.ClientID%>');

            txtEmpDescription.blur(function () {
                var result = txtEmpDescription.val().split('|');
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
                                    txtEmpID.val('');
                                    txtEmpDescription.val('');

                                } else {
                                    txtEmpDescription.val(result[0].split('~')[1]);
                                    txtEmpID.val(result[1]);
                                    $('#<%=txtaccno.ClientID%>').focus();
                                }
                            }
                        });

                    }
                    else {
                        var description = txtEmpDescription.val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/EmployeeExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + txtEmpID.val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        txtEmpID.val('');
                                        txtEmpDescription.val('');

                                    }
                                }
                            });
                        } else {
                            txtEmpID.val('');
                            txtEmpDescription.val('');

                        }
                    }

                }
                else {
                    txtEmpID.val('');
                    txtEmpDescription.val('');
                }
            });

            txtEmpDescription.change(function () {
                var result = txtEmpDescription.val().split('|');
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
                                    txtEmpID.val('');
                                    txtEmpDescription.val('');

                                } else {
                                    txtEmpDescription.val(result[0].split('~')[1]);
                                    txtEmpID.val(result[1]);
                                    $('#<%=txtaccno.ClientID%>').focus();
                                }
                            }
                        });


                    }
                    else {
                        var description = txtEmpDescription.val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/EmployeeExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + txtEmpID.val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        txtEmpID.val('');
                                        txtEmpDescription.val('');

                                    }
                                }
                            });
                        } else {
                            txtEmpID.val('');
                            txtEmpDescription.val('');

                        }
                    }

                }
                else {
                    txtEmpID.val('');
                    txtEmpDescription.val('');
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
                                    Width="100%" ShowHeader="true" ShowFooter="true" ShowHeaderWhenEmpty="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="CODE" SortExpression="CODE" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkgbrid" runat="server" Text='<%#Eval("CODE") %>' OnClick="bid_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Account No" SortExpression="AccountNo" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblaccountno" runat="server" Text='<%#Eval("AccountNo") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee No" SortExpression="emp_no" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmp_No" runat="server" Text='<%#Eval("emp_no") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee Name" SortExpression="name" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblfname" runat="server" Text='<%#Eval("name") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Bank Name" SortExpression="BankName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lbltype" runat="server" Text='<%#Eval("BankName") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Bank Location" SortExpression="BankLocation" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblreason" runat="server" Text='<%#Eval("BankLocation") %>' Visible="TRUE"></asp:Label>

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
                                                    <span id="ctl00_cphMainContent_lblTown" class="heading_black_thin">ID</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtbranchid" runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <span id="ctl00_cphMainContent_lblTownemp" class="heading_black_thin">Employee</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtempdesc" runat="server" CssClass="req" Width="270px" AutoPostBack="false" OnTextChanged="txtempdesc_TextChanged"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtempdesc" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                        TargetControlID="txtempdesc"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ID="txtempcode" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtempcode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />

                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="ctl00_cphMainContent_lblTown" class="heading_black_thin">Account No.</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtaccno" runat="server" CssClass="req" Width="190px" MaxLength="30"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="txtaccno" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />


                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDes11c" class="heading_black_thin">Bank Name</span>
                                                </td>
                                                <td>
                                                    <%--<asp:TextBox ID="txtbank" runat="server" CssClass="req" Width="190px" MaxLength="45"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtbank" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />--%>
                                                    <asp:DropDownList ID="ddlbank" runat="server" CssClass="ddl req" Width="200px">
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvtab1DropDownDepartment" InitialValue="0" ErrorMessage="Required" ControlToValidate="ddlbank" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDesc" class="heading_black_thin">Branch Code</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtbranch" runat="server" Width="190px" MaxLength="10"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDesc" class="heading_black_thin">Bank Location</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtbanklocation" Width="190px" runat="server" MaxLength="45" />

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblbranchcode" class="heading_black_thin">From Date</span>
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
                                                    <span id="ctl00_cphMainContent_lblTownSDesc" class="heading_black_thin">To Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtToDate" Width="100px" runat="server" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_ToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtToDate">
                                                    </cc1:CalendarExtender>
                                                </td>
                                            </tr>



                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDesc" class="heading_black_thin">Comments</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtcomments" runat="server" Width="190px" MaxLength="45"></asp:TextBox>

                                                </td>
                                            </tr>

                                                  <tr id="trUploader" runat="server" visible="false">
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Excel File In CSV</span>
                                                </td>
                                                <td>
                                                
                                                     <cc1:AjaxFileUpload ID="bulkEmpBankDetailFile" runat="server" 
                                                        MaximumNumberOfFiles="1" OnUploadComplete="bulkEmpBankDetailFile_UploadComplete" />
                                                   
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
                                     <asp:Button ID="btnBulkUpload" runat="server" Text="Bulk Insert" Enabled="true" OnClick="btnBulkUpload_Click" />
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
