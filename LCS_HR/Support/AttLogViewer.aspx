<%@ Page Title="Attendance Log Viewer (For Karachi)" Language="C#" AutoEventWireup="true" CodeFile="AttLogViewer.aspx.cs" Inherits="AttLogViewer" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" EnableViewState="true" %>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExport" />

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
                                    <legend>Inputs</legend>
                                    <table width="40%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="80%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>


                                            <tr>
                                                <td>
                                                    <span id="spanEmployee" class="heading_black_thin">Employee</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEmployeeDescription" runat="server" CssClass="req" Width="270px" AutoPostBack="true" OnTextChanged="txtEmployeeDescription_TextChanged"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescription" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                        TargetControlID="txtEmployeeDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ID="txtEmployeeCode" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtEmployeeCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" /></td>

                                            </tr>
                                            <tr>

                                                <td class="fCaption"><span id="lblYear" class="heading_black_thin">Year</span> </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlYear" runat="server" AutoPostBack="true" CssClass="ddl" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption"><span id="lblMonth" class="heading_black_thin">Month</span> </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>


                                </fieldset>
                            </td>
                        </tr>
                        </tbody>
                    </table>

                    </fieldset>
                    <div class="buttonWrapper">
                        <asp:Button ID="btnExport" runat="server" CausesValidation="true" OnClick="btnsave_Click" Text="Export Report" ValidationGroup="vg" />
                        <asp:Button ID="btnReset" runat="server" Enabled="true" Text="Reset" />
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
    <script type="text/javascript">

        (function (global, undefined) {
            global.OnSeriesClick = function OnSeriesClick(args) {
                var ajaxManager = global.getAjaxManager();
                if (args.dataItem.Department != null || !isNaN(args.dataItem.Department)) {
                    ajaxManager.ajaxRequest('DepartmentWise' + '|' + args.category);
                }
                else if (args.dataItem.CityWise != null || !isNaN(args.dataItem.CityWise)) {
                    ajaxManager.ajaxRequest('CityWise' + '|' + args.category);
                }
            }
        })(window);

    </script>

</asp:Content>
