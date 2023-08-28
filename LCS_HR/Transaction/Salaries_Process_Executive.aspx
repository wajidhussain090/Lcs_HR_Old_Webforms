<%@ Page Title="Salaries Process" Language="C#" AutoEventWireup="true" CodeFile="Salaries_Process_Executive.aspx.cs" Inherits="Salaries_Process_Executive" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>
<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">

    </style>
    <script type="text/javascript">

        function confirmation() {
            debugger;
            if ($("#ContentPlaceHolder1_chkBillingStatus").prop("checked") == true && $("#ContentPlaceHolder1_chkAttendanceStatus").prop("checked") == true && $("#ContentPlaceHolder1_chkAll").prop("checked") == true && $("#ContentPlaceHolder1_chkOneTimeActivity").prop("checked") == true) {
                return true;
            }
            else {
                alert("Acknowledgment Failed!");
                return false;
            }




        }




      <%--  function pageLoad() {


            var totalCheckboxes = $("#<%=pnlDepartments.ClientID%> input[id*='cbldepartments']:checkbox").size();
            var checkedCheckboxes = $("#<%=pnlDepartments.ClientID%> input[id*='cbldepartments']:checkbox:checked").size();
            if (totalCheckboxes == checkedCheckboxes && totalCheckboxes > 0 && checkedCheckboxes > 0) {

                $('#chkHeaderAll').prop('checked', totalCheckboxes == checkedCheckboxes);
            }
            $("#<%=pnlDepartments.ClientID%> input[id*='cbldepartments']:checkbox").click(function () {

                var totalCheckboxes = $("#<%=pnlDepartments.ClientID%> input[id*='cbldepartments']:checkbox").size();
                var checkedCheckboxes = $("#<%=pnlDepartments.ClientID%> input[id*='cbldepartments']:checkbox:checked").size();
                $('#chkHeaderAll').prop('checked', totalCheckboxes == checkedCheckboxes);
            });
            $('#chkHeaderAll').click(function () {
                $("#<%=pnlDepartments.ClientID%> input[id*='cbldepartments']:checkbox").prop('checked', $(this).is(':checked'));
            });

        }--%>
    </script>

</asp:Content>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style type="text/css">
        .PnlDesign {
            height: 170px;
            min-width: 300px !important;
            overflow-y: scroll;
        }
    </style>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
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
                                    <table class="formTable" width="50%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>

                                            <tr style="height: 50px;">
                                                <td class="fCaption">
                                                    <span id="lblYear" class="heading_black_thin">Year</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="ddl req" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                             <%--   <td rowspan="3" runat="server" visible="false" id="rowDept" style="padding-left: 10px;">
                                                    <asp:CheckBox ID="chkHeaderAll" ClientIDMode="Static" Text="Select All Departments" runat="server" />
                                                    <asp:Panel ID="pnlDepartments" runat="server" CssClass="PnlDesign shadow backimage Maintabel  ">
                                                        <asp:CheckBoxList ID="cbldepartments" runat="server" ClientIDMode="Static">
                                                        </asp:CheckBoxList>
                                                    </asp:Panel>
                                                </td>
                                                 <td rowspan="3" runat="server" visible="false" id="rowcommission" style="padding-left: 10px;">
                                                    <span id="lblYear" class="" style="font-weight: bold;font-size: 13px;">Commission</span>
                                                   <asp:Panel ID="Panel1" runat="server" CssClass="PnlDesign shadow backimage Maintabel">
                                                  <asp:RadioButtonList ID="rdcomm" runat="server" RepeatLayout="Flow">
                                                    <asp:ListItem Value="0" Selected="True">All</asp:ListItem>
                                                    <asp:ListItem Value="1">Commission</asp:ListItem>
                                                    <asp:ListItem Value="2">Non-Commission</asp:ListItem>
                                                 </asp:RadioButtonList>
                                                   </asp:Panel>
                                                </td>--%>

                                            </tr>
                                            <tr style="height: 50px;">
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">Month</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl req">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                          <%--  <tr style="height: 50px;">
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">City</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="dropDownCity" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="dropDownCity_SelectedIndexChanged">
                                                        <asp:ListItem Text="Please select a city" Selected="True" Value="00" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="dropDownCity" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />
                                                </td>
                                            </tr>--%>
                                        </tbody>
                                    </table>
                                </fieldset>
                                   <br />
                                     <asp:CheckBox ID="chkBillingStatus" runat="server" Text="I have been Confirmed, Billing is UpToDate."  ToolTip="Acknowledgment" /> <br />
                                     <asp:CheckBox ID="chkAttendanceStatus" runat="server" Text="I have been Execute Employee Attendance Process."  ToolTip="Acknowledgment" /><br />
                                     <asp:CheckBox ID="chkAll" runat="server" Text="I have been Execute Employee Commission Process."  ToolTip="Acknowledgment" /> <br />
                                     <asp:CheckBox ID="chkOneTimeActivity" runat="server" Text="I have been Perform One Time Activity."  ToolTip="Acknowledgment" />
                                 

                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Process Data" OnClick="btnsave_Click" OnClientClick="return confirmation();" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                </div>
                            </td>
                        </tr>
                    </table>

                  

                    <asp:UpdateProgress runat="server" ID="PageUpdateProgress" DisplayAfter="0" DynamicLayout="true"
                        AssociatedUpdatePanelID="UpdatePanel1">
                        <ProgressTemplate>
                            <div class="bgTran"></div>
                            <div class="Loading">Please Wait...  <i class="fa fa-cog fa-spin fa-2x"></i>
                            </div>
                        </ProgressTemplate>

                    </asp:UpdateProgress>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
