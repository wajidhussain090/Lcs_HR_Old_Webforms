<%@ Page Title="Employee Fuel Details" Language="C#" AutoEventWireup="true" CodeFile="EmployeeFuelDetails.aspx.cs" Inherits="EmployeeFuelDetails" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=dg1.ClientID %>').Scrollable({
                ScrollHeight: $(document).height() / 2,
                IsInUpdatePanel: true
            });
        });


        function pageLoad() {

            $('#<%=txtFuelPerDay.ClientID%>').numeric({ decimalPlaces: 2 });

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
                                    $('#<%=txtFuelTypeDescription.ClientID%>').focus();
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
                                    $('#<%=txtFuelTypeDescription.ClientID%>').focus();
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



            $('#<%=txtFuelTypeDescription.ClientID%>').blur(function () {

                var result = $('#<%=txtFuelTypeDescription.ClientID%>').val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {


                        $.ajax({
                            url: "../WebServices/GLService.asmx/FuelTypeExists",
                            data: "{ 'description': '" + result[0] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    $('#<%=txtFuelTypeCode.ClientID%>').val('');
                                    $('#<%=txtFuelTypeDescription.ClientID%>').val('');
                                } else {
                                    $('#<%=txtFuelTypeDescription.ClientID%>').val(result[0]);
                                    $('#<%=txtFuelTypeCode.ClientID%>').val(result[1]);
                                    $('#<%=txtFuelPerDay.ClientID%>').focus();
                                }
                            }
                        });



                    }
                    else {
                        var description = $('#<%=txtFuelTypeDescription.ClientID%>').val();
                        if (description.indexOf('Use wildcard') == -1) {

                        } else {
                            description = "";
                        }
                        $.ajax({
                            url: "../WebServices/GLService.asmx/FuelTypeExists",
                            data: "{ 'description': '" + description +
                                "', 'id': '" + $('#<%=txtFuelTypeCode.ClientID%>').val() + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    $('#<%=txtFuelTypeCode.ClientID%>').val('');
                                    $('#<%=txtFuelTypeDescription.ClientID%>').val('');
                                }
                            }
                        });
                    }

                }
                else {
                    $('#<%=txtFuelTypeCode.ClientID%>').val('');
                    $('#<%=txtFuelTypeDescription.ClientID%>').val('');

                }
            });


            $('#<%=txtFuelTypeDescription.ClientID%>').change(function () {

                var result = $('#<%=txtFuelTypeDescription.ClientID%>').val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {


                        $.ajax({
                            url: "../WebServices/GLService.asmx/FuelTypeExists",
                            data: "{ 'description': '" + result[0] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    $('#<%=txtFuelTypeCode.ClientID%>').val('');
                                    $('#<%=txtFuelTypeDescription.ClientID%>').val('');
                                } else {
                                    $('#<%=txtFuelTypeDescription.ClientID%>').val(result[0]);
                                    $('#<%=txtFuelTypeCode.ClientID%>').val(result[1]);
                                    $('#<%=txtFuelPerDay.ClientID%>').focus();
                                }
                            }
                        });



                    }
                    else {
                        var description = $('#<%=txtFuelTypeDescription.ClientID%>').val();
                        if (description.indexOf('Use wildcard') == -1) {

                        } else {
                            description = "";
                        }
                        $.ajax({
                            url: "../WebServices/GLService.asmx/FuelTypeExists",
                            data: "{ 'description': '" + description +
                                "', 'id': '" + $('#<%=txtFuelTypeCode.ClientID%>').val() + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    $('#<%=txtFuelTypeCode.ClientID%>').val('');
                                    $('#<%=txtFuelTypeDescription.ClientID%>').val('');
                                }
                            }
                        });
                    }

                }
                else {
                    $('#<%=txtFuelTypeCode.ClientID%>').val('');
                    $('#<%=txtFuelTypeDescription.ClientID%>').val('');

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
                              
              <div id="Div1" runat="server"  visible="false">
    <div id="msgBox" runat="server"></div>

    <asp:Button ID="Button1" runat="server" Text="Download Excel File to see the Correct Fueltype and Fuel mode "
        OnClick="btn_OnErrorProcess"
       />
</div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container">
                    <table id="Table1" runat="server" class="shadow backimage Maintabel">


                        <tr>
                            <td colspan="2">
                                <div id="ctl00_sgpane" class="searchDIV">

                                    <div style="border-bottom: 0px solid #d5d5d5; width: 100%">
                                        <table width="650" border="0" cellpadding="0" cellspacing="0">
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
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true">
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

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee" SortExpression="Name" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("Name") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee No" SortExpression="emp_no" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text='<%#Eval("emp_no") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Fuel Type" SortExpression="Type" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFuelType" runat="server" Text='<%#Eval("Type") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Fuel/Day" SortExpression="Fuel_Pday" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFuelPerDay" runat="server" Text='<%#Eval("Fuel_Pday") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="From" SortExpression="FromDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFromDate" runat="server" Text='<%#Eval("FromDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="To" SortExpression="ToDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblToDate" runat="server" Text='<%#Eval("ToDate") %>'></asp:Label>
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
                                                <td class="fCaption">
                                                    <span id="spanFuelType" class="heading_black_thin">Fuel Type</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ClientIDMode="Static" ID="txtFuelTypeDescription" runat="server" CssClass="req" Width="270px" MaxLength="45" AutoPostBack="false"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="acetxttxtFuelTypeDescription" TargetControlID="txtFuelTypeDescription" ServiceMethod="GetFuelTypes" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="txtwetxttxtFuelTypeDescription" runat="server"
                                                        TargetControlID="txtFuelTypeDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ClientIDMode="Static" ID="txtFuelTypeCode" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvtxtFuelCode" ControlToValidate="txtFuelTypeCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" /></td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblfromdate" class="heading_black_thin">From Date</span>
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
                                                    <span id="spanToDate" class="heading_black_thin">To Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtToDate" Width="100px" runat="server" AutoPostBack="false" Enabled="false" />
                                                    <%--<asp:CheckBox ID="checkBxEndDate" Text="PT End" runat="server" Checked="false" Enabled="false" CssClass="checkbox" Width="100px" OnCheckedChanged="checkBxEndDate_CheckedChanged" AutoPostBack="true" />--%>
                                                    <cc1:CalendarExtender ID="_ToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtToDate">
                                                    </cc1:CalendarExtender>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanFuelDays" class="heading_black_thin">Fuel Mode</span>
                                                </td>
                                                <td>
                                                     <asp:RadioButton ID="rdbPD" runat="server"  GroupName="mode" Text="Per Day" Checked="true" OnCheckedChanged="rdbPD_CheckedChanged" AutoPostBack="true" />
                                                    <asp:RadioButton ID="rdbFL" runat="server"  Text="Fix Liters" GroupName="mode" Checked="false" OnCheckedChanged="rdbPD_CheckedChanged" AutoPostBack="true" />
                                                    <asp:RadioButton ID="rdbFA" runat="server"  Text="Fix Amount" GroupName="mode" Checked="false" OnCheckedChanged="rdbPD_CheckedChanged" AutoPostBack="true" />

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanFuelPerDay" class="heading_black_thin" runat="server">Value</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtFuelPerDay" runat="server" CssClass="req" Width="270px" MaxLength="5" AutoPostBack="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvtxtFuelPerDay" ControlToValidate="txtFuelPerDay" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" /></td>

                            </td>
                        </tr>

                        <tr>
                            <td class="fCaption">
                                <span id="spanComments" class="heading_black_thin">Comments</span>
                            </td>
                            <td>
                                <asp:TextBox ID="txtComments" runat="server" Width="270px" MaxLength="45" AutoPostBack="false"></asp:TextBox>

                            </td>
                        </tr>
                           <tr>
                            <td class="fCaption">
                                <span  class="heading_black_thin">Card No</span>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCardNo" Enabled="false" runat="server" Width="270px" MaxLength="25"></asp:TextBox>

                            </td>
                        </tr>

                         <tr>
                            <td class="fCaption">
                                <span  class="heading_black_thin">Card Name</span>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCardName" runat="server" Enabled="false" Width="270px" MaxLength="35"></asp:TextBox>

                            </td>
                        </tr>
         <tr>
           <td class="fCaption">
        <span class="heading_black_thin">Upload Bulk Fuel Detail </span>
    </td>
    <td>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                <asp:Panel ID="pnlUploader" runat="server" Visible="true">
                    <asp:FileUpload ID="bulkshiftdetailFile" runat="server" />
                    <%--<asp:Button ID="btnupdatesalarybreakups" runat="server" Text="Update Salary Breakups" OnClick="btnupdatesalarybreakups_Click" />--%>
                </asp:Panel>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnUpload" />
                <asp:PostBackTrigger ControlID="Button1" />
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
                                     <asp:Button ID="btnUpload" runat="server" Text="Bulk Insertion Fuel Detail " Enabled="true" OnClick="btnBulkUpload_Click" />
                                </div>
                    <table>
                        <tr>
                            <td>
                                <label>Note: </label>
                                <br />
                                <label>
                                    * While entering a new Fuel Detail for an employee :                                    
                                    <br />1)Update ToDate for the last record.Don't change any other field.
                                    <br />2)Enter a new record.
                                </label>
                                <label>
                                    * Record with empty ToDate will be considered as employee's current part time record.
                                </label>
                                <br />
                            </td>
                        </tr>
                    </table>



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
