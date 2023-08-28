<%@ Page Title="Employee Leaves" Language="C#" AutoEventWireup="true" CodeFile="EmployeeLeaves.aspx.cs" Inherits="EmployeeLeaves" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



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
                                    search(result[1]);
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
                                    search(result[1]);
                                   <%-- $('#<%=txtLeaveCodeDescription.ClientID%>').focus();--%>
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



           <%-- var txtLeaveType = $('#<%=txtLeaveCodeDescription.ClientID%>');
            var txtLeaveCode = $('#<%=txtLeaveCode.ClientID%>');--%>
        <%--    txtLeaveType.blur(function () {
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
                                  <%--  $('#<%=txtRequestDate.ClientID%>').focus();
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
            });--%>

          <%--  txtLeaveType.change(function () {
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
                                  <%--  $('#<%=txtRequestDate.ClientID%>').focus();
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
            });--%>
            function search(code) {
                debugger;
                var year = parseInt($('#ContentPlaceHolder1_ddlYear').val());
                    $.ajax({
                        url: "../WebServices/GLService.asmx/IsOnProbation",
                        data: "{ 'empcode': '"+code+"', 'year': " + year + " }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                console.log(data);
                                debugger;
                                if(parseInt(data.d) === 0)
                                {
                                    $('#RowComments').hide();
                                    $('#RowFromDate').hide();
                                    $('#RowToDate').hide();
                                    $('#ContentPlaceHolder1_btnActive').attr("disabled", false);
                                    //$('#ContentPlaceHolder1_btnActive').show();
                                    $('#ContentPlaceHolder1_btnsave').attr("disabled", true);
                                    $('#lblnote').css("display", "block");
                                }
                                else
                                {
                                    $('#RowComments').show();
                                    $('#RowFromDate').show();
                                    $('#RowToDate').show();
                                    $('#lblnote').css("display", "none");
                                    $('#ContentPlaceHolder1_btnActive').attr("disabled", true);
                                    //$('#ContentPlaceHolder1_btnActive').hide();
                                    $('#ContentPlaceHolder1_btnsave').attr("disabled", false);
                                }
                            },
                            error: function(err)
                            {
                                alert(err);
                            }
                        });
        }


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
                                                    <td>&nbsp;
                                                    </td>
                                                    <td>

                                                        <asp:DropDownList ID="ddlsearch" runat="server" CssClass="ddl" AppendDataBoundItems="true"
                                                            ValidationGroup="Search">
                                                            <asp:ListItem>All</asp:ListItem>
                                                        </asp:DropDownList>

                                                    </td>
                                                       <td>&nbsp;
                                                    </td>
                                                    <td>
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" Enabled="true" OnClick="btnSearch_Click" />
                                                    </td>
                                                    <td><asp:Button ID="btnClearSearch" runat="server" Text="Clear Search" Enabled="true" OnClick="btnClearSearch_Click" /></td>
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
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Code" SortExpression="emp_no" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkgbrid" runat="server" Text='<%#Eval("emp_no") %>' OnClick="bid_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                         <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Year" SortExpression="year" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAppAuth_PersonName" runat="server" Text='<%#Eval("year") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee" SortExpression="Name" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("Name") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    
                                          <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Leave Date" SortExpression="LeaveDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRequestDate" runat="server" Text='<%#Eval("LeaveDate") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Leave Date" SortExpression="LeaveDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRequestDate1" runat="server" Text='<%#Eval("LeaveDate") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Comments" SortExpression="Comments" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReason" runat="server" Text='<%#Eval("Comments") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       

                                       <%-- <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Status" SortExpression="Status" HeaderStyle-HorizontalAlign="Left"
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
                                                 <td class="fCaption">
                                                     <span id="lblYear" class="heading_black_thin">Year</span>
                                                 </td>

                                                 <td>

                                                     <asp:DropDownList ID="ddlYear" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                     </asp:DropDownList>
                                                     <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlYear" 
                                                      InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                 </td>
                                             </tr>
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
                                                    <asp:TextBox ClientIDMode="Static" ID="txtEmployeeDescription" runat="server" CssClass="req" Width="270px" AutoPostBack="false"></asp:TextBox>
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
                                                <span id="lblnote" class="heading_black_thin" style="display:none;color: red;">Employee is on Probation</span>
                                            </tr>

                                       

                                           
                                            <tr id="RowFromDate">
                                                <td class="fCaption">
                                                    <span id="spanFromDate" class="heading_black_thin" runat="server">From Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtFromDate" Width="100px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_FromDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtFromDate">
                                                    </cc1:CalendarExtender>

                                                </td>
                                            </tr>

                                            <tr id="RowToDate">
                                                <td class="fCaption">
                                                    <span runat="server" id="spanToDate" class="heading_black_thin">To Date</span>
                                                </td>
                                                <td >
                                                    <asp:TextBox ID="txtToDate" Width="100px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_ToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtToDate">
                                                    </cc1:CalendarExtender>

                                                </td>
                                            </tr>


                                            <tr id="RowComments">
                                                <td class="fCaption">
                                                    <span id="spanReason" class="heading_black_thin">Comments</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtReason" runat="server" Width="270px" MaxLength="45" AutoPostBack="false"></asp:TextBox>

                                                </td>
                                            </tr>
                                          


                                           


                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="Editmode" Value="0" runat="server" />
                                    <asp:HiddenField ID="HProbationMode" Value="0" runat="server" />
                                    <asp:Button ID="btnsave" runat="server" Enabled="false" Text="Save" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Enabled="false"  Text="Update" OnClick="btnupdate_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Enabled="false" Text="Delete" OnClick="btndelete_Click" OnClientClick="return confirm('Do you want to delete?')" />
                                    <asp:Button ID="btnreset" runat="server"  Text="Reset" OnClick="btnreset_Click" />
                                    <asp:Button ID="btnActive" runat="server"  Enabled="true" Text="Active Probation Period" OnClick="btnActive_Click" />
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
