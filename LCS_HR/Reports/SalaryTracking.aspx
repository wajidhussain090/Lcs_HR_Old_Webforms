<%@ Page Title="Employee Salary Tracking" Language="C#" AutoEventWireup="true" CodeFile="SalaryTracking.aspx.cs" Inherits="SalaryTracking" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" %>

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

        .auto-style1 {
            height: 22px;
        }
    </style>

    <script type="text/javascript">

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
                                                            <asp:TextBox ClientIDMode="Static" ID="txtEmployeeDescription" runat="server" CssClass="req" Width="150px" AutoPostBack="false"></asp:TextBox>
                                                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescription" ServiceMethod="getemployeecitywisewithInactives" CompletionSetCount="100"
                                                                runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                                ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                                CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                            </cc1:AutoCompleteExtender>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                                TargetControlID="txtEmployeeDescription"
                                                                WatermarkText="Use wildcard '%'"
                                                                WatermarkCssClass="watermarked req" />

                                                            <asp:TextBox ID="txtEmployeeCode" ClientIDMode="Static" runat="server" Width="110px" EnableViewState="true" ReadOnly="true" BackColor="ButtonFace"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtEmployeeCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />
                                                            <asp:Button ID="btnView" runat="server" Text="Apply Filters" ValidationGroup="vg" Visible="false" />
                                                            <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" Text="Generate" ValidationGroup="vg" />
                                                            <asp:Button ID="btnReset" runat="server" Enabled="true" Text="Reset" OnClick="btnReset_Click" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2">&nbsp;</td>
                                                    </tr>

                                                </table>

                                            </fieldset>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:GridView runat="server"
                                                            ID="grdEarnings"
                                                            Width="400px">
                                                        </asp:GridView>
                                                    </td>
                                                    <td>
                                                        <asp:GridView runat="server"
                                                            Width="400px"
                                                            ID="grdDeductions">
                                                        </asp:GridView>
                                                    </td>
                                                </tr>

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
                            <%--<tr>
                                <td align="center">
                                    <div class="buttonWrapper" style="text-align: center;">

                                    </div>
                                </td>
                            </tr>--%>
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
