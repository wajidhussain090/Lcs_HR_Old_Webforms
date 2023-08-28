<%@ Page Title="Re-Salaries Process Employee Wise" Language="C#" AutoEventWireup="true" CodeFile="BulkAttendance.aspx.cs" Inherits="BulkAttendance" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>
<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">

    </style>
    <script type="text/javascript">
        function pageLoad() {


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
            $('#chkHeaderAll').click(function (e) {
               
                var checkboxes = $('#cblemps').find('input[type="checkbox"]');
                var headerCheckbox = $('#chkHeaderAll');
                if (headerCheckbox[0].checked == true)
                {
                    checkboxes.prop('checked', true);
                }
                else
                {
                    checkboxes.prop('checked', false);
                }
               
                
            });

        }
    </script>

</asp:Content>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style type="text/css">
        .PnlDesign {
            height: 170px;
            min-width: 355px !important;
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
                                                <td rowspan="4" runat="server" visible="false" id="rowEmp" style="padding-left: 20px;">
                                                    <asp:CheckBox ID="chkHeaderAll" Visible="true" ClientIDMode="Static" Text="Select All Employees" runat="server" />
                                                    <asp:Panel ID="pnlDepartments" runat="server" CssClass="PnlDesign shadow backimage Maintabel  ">
                                                        <asp:CheckBoxList ID="cblemps" runat="server" ClientIDMode="Static">
                                                        </asp:CheckBoxList>
                                                    </asp:Panel>
                                                </td>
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
                                            <tr style="height: 50px;">
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">City</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="dropDownCity" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="dropDownCity_SelectedIndexChanged">
                                                        <asp:ListItem Text="Please select a city" Selected="True" Value="00" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="dropDownCity" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />
                                                </td>
                                            </tr>

                                                
                                                <tr style="height: 50px;padding-left: 10px;" runat="server" visible="false" id="rowpDept" >
                                                <td class="fCaption">
                                                    <span id="Span1" runat="server" class="heading_black_thin">Department</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlPdept" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="ddlPdept_SelectedIndexChanged" >
                                                        <asp:ListItem Text="Please select Department" Selected="True" Value="0" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlPdept" InitialValue="0" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />
                                                </td>
                                            </tr>

                                               <tr style="height: 50px;padding-left: 10px;" runat="server" visible="false" id="rowDept" >
                                                <td class="fCaption">
                                                    <span id="lblDept" runat="server" class="heading_black_thin">Sub Department</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged">
                                                        <asp:ListItem Text="Please select Sub Depart" Selected="True" Value="0" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlDepartment" InitialValue="0" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />
                                                </td>
                                            </tr>

                                        </tbody>
                                    </table>
                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Adjust Absents" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" Visible="false" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" Visible="false" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />
                                    <asp:Button ID="btnreset" Visible="false"  runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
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
