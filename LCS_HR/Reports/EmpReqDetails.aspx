<%@ Page Title="Voice of Employee Report" Language="C#" AutoEventWireup="true" CodeFile="EmpReqDetails.aspx.cs" Inherits="EmpReqDetails" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" EnableViewState="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">

        function pageLoad() {
            
                   var txtEmpDescription = $('#<%=txtEmployeeDescription.ClientID%>');
            var txtEmpCode = $('#<%=txtEmployeeCode.ClientID%>');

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
                                    txtEmpCode.val('');
                                    txtEmpDescription.val('');

                                } else {
                                    txtEmpDescription.val(result[0].split('~')[1]);
                                    txtEmpCode.val(result[1]);
                                    $('#<%=ddlStatus.ClientID%>').focus();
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
                                    "', 'id': '" + txtEmpCode.val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        txtEmpCode.val('');
                                        txtEmpDescription.val('');

                                    }
                                }
                            });
                        } else {
                            txtEmpCode.val('');
                            txtEmpDescription.val('');

                        }
                    }

                }
                else {
                    txtEmpCode.val('');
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
                                    txtEmpCode.val('');
                                    txtEmpDescription.val('');

                                } else {
                                    txtEmpDescription.val(result[0].split('~')[1]);
                                    txtEmpCode.val(result[1]);
                                    $('#<%=ddlStatus.ClientID%>').focus();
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
                                    "', 'id': '" + txtEmpCode.val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        txtEmpCode.val('');
                                        txtEmpDescription.val('');

                                    }
                                }
                            });
                        } else {
                            txtEmpCode.val('');
                            txtEmpDescription.val('');

                        }
                    }

                }
                else {
                    txtEmpCode.val('');
                    txtEmpDescription.val('');
                }
            });



            $('#<%=cbEmpID.ClientID%>').change(function () {

                $('#<%=txtEmployeeDescription.ClientID%>')
                     .attr("disabled", !this.checked);
            });

            $('#<%=cbRequestDate.ClientID%>').change(function () {

                $('#<%=txtRequestDateFrom.ClientID%>')
                      .attr("disabled", !this.checked);
                $('#<%=txtRequestDateTo.ClientID%>')
                     .attr("disabled", !this.checked);

            });

        }


    </script>
</asp:Content>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnUpload" />
        </Triggers>
        <ContentTemplate>



            <div class="content_fullwidth">
                <div id="pnlmessage" runat="server">
                </div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container">
                    <table id="Table1" runat="server" class="shadow backimage Maintabel">
                        <tr>

                            <td style="vertical-align: baseline;">
                                <fieldset>
                                    <legend>Entry</legend>
                                    <table width="40%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="40%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <span id="spanEmployee" class="heading_black_thin" title="14 digit Employee No">Employee</span>
                                                </td>
                                                <td >
                                                    <asp:TextBox ID="txtEmployeeDescription" Width="150px" runat="server" CssClass="req" AutoPostBack="false"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescription" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                        TargetControlID="txtEmployeeDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />



                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtEmployeeCode" runat="server" ReadOnly="true" Enabled="false" CssClass="req" Width="170px"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:CheckBox Text=" " runat="server" ID="cbEmpID" CssClass="checkbox" Checked="True" />
                                                </td>


                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblRequestDateFrom" class="heading_black_thin" title="Request Date From">From</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtRequestDateFrom" runat="server" ReadOnly="true" AutoPostBack="false" Width="150" />
                                                    <cc1:CalendarExtender ID="_requestDateFrom" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtRequestDateFrom">
                                                    </cc1:CalendarExtender>
                                                </td>
                                                <td class="fCaption">
                                                    <span id="lblRequestDateTo" class="heading_black_thin" title="Request Date To">To</span>
                                                </td>

                                                <td>
                                                    <asp:TextBox ID="txtRequestDateTo" runat="server" ReadOnly="true" AutoPostBack="false" Width="150" />

                                                    <cc1:CalendarExtender ID="_requestDateTo" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                                        TargetControlID="txtRequestDateTo">
                                                    </cc1:CalendarExtender>

                                                </td>
                                                <td>
                                                    <asp:CheckBox Text=" " ID="cbRequestDate" runat="server" Checked="true" CssClass="checkbox" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblStatus" class="heading_black_thin">Status</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="ddl req" Width="150">
                                                        <asp:ListItem Text="All" Selected="True" Value="0" />
                                                        <asp:ListItem Value="I" Text="Issued" />
                                                        <asp:ListItem Value="R" Text="Resolved" />
                                                        <asp:ListItem Value="C" Text="Closed" />
                                                    </asp:DropDownList>

                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblReportType" class="heading_black_thin">Report Type</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlReportType" runat="server" CssClass="ddl req" Width="150" OnSelectedIndexChanged="ddlReportType_SelectedIndexChanged" AutoPostBack="true">
                                                        <asp:ListItem Text="Detail" Selected="True" Value="0" />
                                                        <asp:ListItem Text="Summary" Value="1" />

                                                    </asp:DropDownList>

                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblExport" class="heading_black_thin">Format</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlExport" runat="server" CssClass="ddl req" Width="150">
                                                        <asp:ListItem Text="PDF" Selected="True" Value="0" />
                                                        <asp:ListItem Text="Excel" Value="1" />
                                                        <asp:ListItem Text="MsWord" Value="2" />
                                                        <asp:ListItem Text="HTML" Value="3" />
                                                    </asp:DropDownList>

                                                </td>

                                            </tr>
                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:Button ID="btnUpload" runat="server" Text="Export Report" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" Visible="false" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" Visible="false" />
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
