<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="EmpLeaveStatusReport.aspx.cs" Inherits="Reports_EmpLeaveStatusReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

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


            var zoneId = $("#ddlZone").val();
            var cityId = $("#ddlcity").val();
            var buId = $("#ddlBU").val();
            var pDept = $("#ddlDepartment").val();
            var SubDept = $("#ddlSubDepartments").val();

            if (cityId == '0') {
                $('#pnlmessage1').removeAttr('hidden');
                $("html, body").animate({ scrollTop: 0 }, "slow");
                $("#msgType").addClass("error");
                $('#lblMSG').html("Please Select City!");
                $('#msgTitle').html("Error! ");
                return false;
            }

         /*   if (buId == 0) {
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
            if (SubDept == 0) {
                $('#pnlmessage1').removeAttr('hidden');
                $("html, body").animate({ scrollTop: 0 }, "slow");
                $("#msgType").addClass("error");
                $('#lblMSG').html("Please Select Sub-Department!");
                $('#msgTitle').html("Error! ");
                return false;
            } */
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
                                    <legend>Filters</legend>
                                    <table width="40%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="50%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                             <tr>
                                                <td class="fCaption" width="100">
                                                    <span ID="spanZone" runat="server" class="heading_black_thin">Zone</span>
                                                </td>
                                                <td style="width: 266px">

                                                  <asp:DropDownList ID="ddlZone" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                     <cc1:CascadingDropDown ID="cddDdlZone" runat="server" Category="Zone" EmptyText="No Zone Found" LoadingText="Loading Zones" PromptText="All Zones" SelectedValue="00" ServiceMethod="GetZones" TargetControlID="ddlZone" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>

                                                </td>

                                                    <td rowspan="4" runat="server" visible="false" id="rowEmp" style="padding-left: 20px;">
                                                    <asp:CheckBox ID="chkHeaderAll"  ClientIDMode="Static" Text="Select All Leave Types" runat="server" />
                                                    <asp:Panel ID="pnlDepartments" runat="server" CssClass="PnlDesign shadow backimage Maintabel  ">
                                                        <asp:CheckBoxList ID="cblemps" runat="server" ClientIDMode="Static">
                                                        </asp:CheckBoxList>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" runat="server" class="heading_black_thin">City</span>
                                                </td>
                                                <td style="width: 266px">

                                                      <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                     <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="All Cities" LoadingText="Loading Cities" ParentControlID="ddlZone" PromptText="All Cities" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" ></cc1:CascadingDropDown>
                                              
                                                </td>
                                            </tr>

                                              <tr>
                                                <td class="fCaption">
                                                    <span id="lblvouchermode" class="heading_black_thin">Report Mode</span>
                                                </td>
                                                <td style="width: 266px">
                                                    <asp:RadioButton ID="dept" runat="server" AutoPostBack="true" GroupName="mode" Text="Department Wise" Checked="true" OnCheckedChanged="dept_CheckedChanged" />
                                                    <asp:RadioButton ID="emp" runat="server" AutoPostBack="true" Text="Employee Wise" OnCheckedChanged="emp_CheckedChanged" GroupName="mode" />
                                                </td>
                                            </tr>
                                            <tr>    

                                                 <td class="fCaption">
                                                    <span id="lblreportDetail" class="heading_black_thin">Report Detail</span>
                                                </td>
                                                <td style="width: 266px">    
                                                    <asp:RadioButton ID="simpleCheck" runat="server" AutoPostBack="true" GroupName="b" Text="Simple" checked="true"  OnCheckedChanged="simpleCheck_CheckedChanged"  />
                                                    <asp:RadioButton ID="balanceCheck" runat="server" AutoPostBack="true" Text="Balance Report"  GroupName="b" OnCheckedChanged="balanceCheck_CheckedChanged" />
                                               
                                                   </td>
                                             

                                            </tr>
<%--                                             <tr>
                                                <td class="fCaption">
                                                    <span id="lblvouchermode" class="heading_black_thin">Report Type</span>
                                                </td>
                                                <td>
                                                     <asp:RadioButton ID="rdOther" runat="server" AutoPostBack="true" Text="Other" OnCheckedChanged="rdOther_CheckedChanged" Checked="true" GroupName="type" />
                                                    <asp:RadioButton ID="rdMonthWise" runat="server" AutoPostBack="true" GroupName="type" Text="Month Wise"  OnCheckedChanged="rdMonthWise_CheckedChanged" />
                                                   
                                                </td>
                                            </tr>--%>

                                               <tr>
                                               <td class="fCaption">
                                                    <span id="diLbl"  runat="server" class="heading_black_thin">Division</span>
                                                </td>
                                                <td style="width: 266px">
                                                      <asp:DropDownList ID="ddlBU" runat="server" ClientIDMode="Static" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="ddlBU_SelectedIndexChanged" ></asp:DropDownList>
                           <%-- <cc1:CascadingDropDown ID="cdddlBU" runat="server" Category="BUnit" EmptyText="No Division Found" LoadingText="Loading Division" PromptText="Select Division" SelectedValue="0" ServiceMethod="GetBU" TargetControlID="ddlBU" PromptValue="0" EmptyValue="0" UseContextKey="True" ></cc1:CascadingDropDown>--%>
                                   
                                                </td>
                                            </tr>


                                            <tr>
                                                <td class="fCaption">
                                                          <span id="lblReportType" runat="server" class="heading_black_thin">Department</span>
                                                </td>
                                                <td style="width: 266px">

                                                         <asp:DropDownList ID="ddlDepartment" ClientIDMode="Static" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged" >
                                                        <asp:ListItem Text="Please select Department" Selected="True" Value="0" />
                                                    </asp:DropDownList>
                                                


                                                    
                                                    <asp:TextBox ID="txtempdesc" Visible="false" runat="server" CssClass="req" Width="270px" AutoPostBack="true" OnTextChanged="txtempdesc_TextChanged"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtempdesc" ServiceMethod="getemployeecitywisewithInactives" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                        TargetControlID="txtempdesc"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ID="txtempcode" Visible="false" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvemp" ControlToValidate="txtempcode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />
                                                   <%-- <asp:RequiredFieldValidator ID="rfvdept" ErrorMessage="Required" ControlToValidate="ddlDepartments" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />--%>


                                                </td>
                                            </tr>

                                                     <tr>
                                               <td class="fCaption">
                                                    <span id="subDept"  runat="server" class="heading_black_thin">Sub-Department</span>
                                                </td>
                                                <td style="width: 266px">
                                                    <asp:DropDownList ID="ddlSubDepartments" ClientIDMode="Static" runat="server" CssClass="ddl" AutoPostBack="true" OnSelectedIndexChanged="ddlSubDepartments_SelectedIndexChanged" ></asp:DropDownList>
                               <%-- <cc1:CascadingDropDown ID="cddDdlSubDepartments" runat="server" Category="SubDepartment" EmptyText="Select Sub-Departments" LoadingText="Loading Sub_Departments" ParentControlID="ddldept" SelectedValue="0" PromptText="Select Sub-Departments" TargetControlID="ddlSubDepartments" ServiceMethod="GetSubDepartments" PromptValue="0" EmptyValue="0"></cc1:CascadingDropDown>--%>

                                                </td>
                                            </tr>



                                 
                                              <tr ID="trYear" runat="server">
                                                <td class="fCaption">
                                                    <span id="lblYear" class="heading_black_thin">Fiscal Year</span>
                                                </td>

                                                <td style="width: 266px">

                                                    <asp:DropDownList ID="ddlYear" Width="180px" runat="server" CssClass="ddl"  AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            
                                                <tr ID="trReportType" runat="server">
                                                <td class="fCaption">
                                                          <span id="Span1" runat="server" class="heading_black_thin">Report Type</span>
                                                </td>

                                                <td style="width: 266px">

                                                    <asp:DropDownList ID="ddlReportType" runat="server" CssClass="ddl" Width="180px">
                                                        <asp:ListItem Selected="True">Detail</asp:ListItem>
                                                        <asp:ListItem>Summary</asp:ListItem>
                                                         <asp:ListItem>Month Wise</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                           
                                            
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblExport" class="heading_black_thin">Export Format</span>
                                                </td>
                                                <td style="width: 266px">
                                                    <asp:DropDownList ID="ddlExport" runat="server" CssClass="ddl">
                                                       <%-- <asp:ListItem Text="PDF" Selected="True" Value="0" />--%>
                                                        <asp:ListItem Text="Excel" Value="1" />
                                                      
                                                    </asp:DropDownList>

                                                </td>

                                            </tr>

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Export Report" OnClick="btnsave_Click" ValidationGroup="vg" style="height: 26px" />
                                   <%-- <asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />--%>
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

