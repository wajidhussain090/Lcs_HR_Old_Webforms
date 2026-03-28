<%@ Page Title="Re-Salaries Process Employee Wise" Language="C#" AutoEventWireup="true" CodeFile="Salaries_Process_Emp_Wise.aspx.cs" Inherits="Salaries_Process_Emp_Wise" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
    </style>
    <script type="text/javascript">
        function confirmation() {
            debugger;
            if ($("#ContentPlaceHolder1_chkBillingStatus").prop("checked") == true && $("#ContentPlaceHolder1_chkAttendanceStatus").prop("checked") == true && $("#ContentPlaceHolder1_chkAll").prop("checked") == true && $("#ContentPlaceHolder1_chkOneTimeActivity").prop("checked") == true) {
                $("#pnlmessage1").attr("hidden", "true");
                // return true;
            }
            else {
                $('#pnlmessage1').removeAttr('hidden');
                $("html, body").animate({ scrollTop: 0 }, "slow");
                $("#msgType").addClass("error");
                $('#lblMSG').html("Acknowledgment Failed!");
                $('#msgTitle').html("Error! ");

                return false;
            }

            var zoneId = $("#ddlZone").val();
            var cityId = $("#dropDownCity").val();
            var buId = $("#ddlBU").val();
            var pDept = $("#ddlDepartment").val();

            if (cityId == '0') {
                $('#pnlmessage1').removeAttr('hidden');
                $("html, body").animate({ scrollTop: 0 }, "slow");
                $("#msgType").addClass("error");
                $('#lblMSG').html("Please Select City!");
                $('#msgTitle').html("Error! ");
                return false;
            }

            if (buId == 0) {
                $('#pnlmessage1').removeAttr('hidden');
                $("html, body").animate({ scrollTop: 0 }, "slow");
                $("#msgType").addClass("error");
                $('#lblMSG').html("Please Select Division!");
                $('#msgTitle').html("Error! ");
                return false;
            }
            if (pDept == 0) {
                $('#pnlmessage1').removeAttr('hidden');
                $("html, body").animate({ scrollTop: 0 }, "slow");
                $("#msgType").addClass("error");
                $('#lblMSG').html("Please Select Department!");
                $('#msgTitle').html("Error! ");
                return false;
            }
            $("#pnlmessage1").attr("hidden", "true");
        }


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
                if (headerCheckbox[0].checked == true) {
                    checkboxes.prop('checked', true);
                }
                else {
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
                <div id="pnlmessage" runat="server"></div>
                <div id="pnlmessage1" hidden>
                    <div id="msgType" class="error">
                        <div class='message-box-wrap'><strong id="msgTitle">Error!</strong><span id="lblMSG">Please Select Report</span></div>
                    </div>
                </div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container">

                    <table id="Table1" runat="server" class="shadow backimage Maintabel">




                        <tr>

                            <td style="vertical-align: baseline;">
                                <fieldset>
                                    <legend>Entry</legend>
                                    <table class="formTable" width="70%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>

                                            <%--<tr style="height: 50px;">--%>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblYear" class="heading_black_thin">Year</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="ddl req" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                                <td rowspan="4" runat="server" visible="false" id="rowEmp" style="padding-left: 20px;">
                                                    <asp:CheckBox ID="chkHeaderAll" ClientIDMode="Static" Text="Select All Employees" runat="server" />
                                                    <asp:Panel ID="pnlDepartments" runat="server" CssClass="PnlDesign shadow backimage Maintabel  ">
                                                        <asp:CheckBoxList ID="cblemps" runat="server" ClientIDMode="Static">
                                                        </asp:CheckBoxList>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
<%--                                            <tr style="height: 50px;">--%>
                                            <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Month</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl req">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>


                                            <tr>
                                                <td class="fCaption">
                                                    <span runat="server" class="heading_black_thin">Zone</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlZone" ClientIDMode="Static" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="ddlZone_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                  <%--   <cc1:CascadingDropDown ID="cddDdlZone" runat="server" Category="Zone" EmptyText="No Zone Found" LoadingText="Loading Zones" PromptText="-- Select Zone --" SelectedValue="0" ServiceMethod="GetZones" TargetControlID="ddlZone" PromptValue="0" EmptyValue="0" UseContextKey="True"></cc1:CascadingDropDown>--%>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span runat="server" class="heading_black_thin">City</span>
                                                </td>
                                                <td>


                                                    <asp:DropDownList ID="dropDownCity" ClientIDMode="Static" runat="server" CssClass="ddl  req" OnSelectedIndexChanged="dropDownCity_SelectedIndexChanged1" AutoPostBack="true"></asp:DropDownList>
                                                   <%--  <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="-- Select City --" LoadingText="Loading Cities" ParentControlID="ddlZone" PromptText="-- Select City --" SelectedValue="0" ServiceMethod="GetCities" TargetControlID="dropDownCity" PromptValue="0" EmptyValue="0"></cc1:CascadingDropDown>--%>
                                                </td>
                                            </tr>




                                            <%--                                            <tr style="height: 50px;">
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">City</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="dropDownCity" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="dropDownCity_SelectedIndexChanged">
                                                        <asp:ListItem Text="Please select a city" Selected="True" Value="00" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="dropDownCity" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />
                                                </td>
                                            </tr>--%>



                                            <%-- <tr style="height: 50px;padding-left: 10px;" runat="server" visible="false" id="rowDept" >
                                                <td class="fCaption">
                                                    <span id="lblDept" runat="server" class="heading_black_thin">Department</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged">
                                                        <asp:ListItem Text="Please select Department" Selected="True" Value="00" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlDepartment" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />
                                                </td>
                                            </tr>--%>

                                          <%--   <tr>
                                                <td class="fCaption">
                                                    <span runat="server" class="heading_black_thin">Division</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlBU" runat="server" ClientIDMode="Static" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="ddlBU_SelectedIndexChanged"></asp:DropDownList>
                                                     <cc1:CascadingDropDown ID="cdddlBU" runat="server" Category="BUnit" EmptyText="No Division Found" LoadingText="Loading Division" PromptText="Select Division" SelectedValue="0" ServiceMethod="GetBU" TargetControlID="ddlBU" PromptValue="0" EmptyValue="0" UseContextKey="True" ></cc1:CascadingDropDown> 
                                   
                                                </td>
                                            </tr> --%>

                                         <%--    <tr>
                                                <td class="fCaption">
                                                    <span id="lblvouchertype" runat="server" class="heading_black_thin">Department</span>
                                                </td>

                                                <td>
                                                    <asp:DropDownList ID="ddlDepartment" ClientIDMode="Static" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged">
                                                        <asp:ListItem Text="Please select Department" Selected="True" Value="0" />
                                                    </asp:DropDownList>
                                                </td>
                                            </tr> --%>


                                            <tr>
                                                <td class="fCaption">
                                                    <span runat="server" class="heading_black_thin">Sub-Department</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlSubDepartments" ClientIDMode="Static" runat="server" CssClass="ddl" AutoPostBack="true" OnSelectedIndexChanged="ddlSubDepartments_SelectedIndexChanged"></asp:DropDownList>
                                                    <%-- <cc1:CascadingDropDown ID="cddDdlSubDepartments" runat="server" Category="SubDepartment" EmptyText="Select Sub-Departments" LoadingText="Loading Sub_Departments" ParentControlID="ddldept" SelectedValue="0" PromptText="Select Sub-Departments" TargetControlID="ddlSubDepartments" ServiceMethod="GetSubDepartments" PromptValue="0" EmptyValue="0"></cc1:CascadingDropDown>--%>

                                                </td>
                                            </tr>


                                        </tbody>
                                    </table>
                                </fieldset>
                                <br />
                                <asp:CheckBox ID="chkBillingStatus" runat="server" Text="I have been Confirmed, Billing is UpToDate." ToolTip="Acknowledgment" />
                                <br />
                                <asp:CheckBox ID="chkAttendanceStatus" runat="server" Text="I have been Execute Employee Attendance Process." ToolTip="Acknowledgment" /><br />
                                <asp:CheckBox ID="chkAll" runat="server" Text="I have been Execute Employee Commission Process." ToolTip="Acknowledgment" />
                                <br />
                                <asp:CheckBox ID="chkOneTimeActivity" runat="server" Text="I have been Perform One Time Activity." ToolTip="Acknowledgment" />

                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Process Data" OnClick="btnsave_Click" OnClientClick="return confirmation();" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" Visible="false" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" Visible="false" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />
                                    <asp:Button ID="btnreset" Visible="false" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                </div>
                            </td>
                        </tr>
                    </table>



                </div>
            </div>






            <asp:UpdateProgress runat="server" ID="PageUpdateProgress" DisplayAfter="0" DynamicLayout="true"
                AssociatedUpdatePanelID="UpdatePanel1">
                <ProgressTemplate>
                    <div class="bgTran"></div>
                    <div class="Loading">
                        Please Wait...  <i class="fa fa-cog fa-spin fa-2x"></i>
                    </div>
                </ProgressTemplate>

            </asp:UpdateProgress>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>

