<%@ Page Title="Employee Attendance Re-Process" Language="C#" AutoEventWireup="true" CodeFile="EmployeeAttendanceRe_Proccess.aspx.cs" Inherits="EmployeeAttendanceRe_Proccess" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
         <script type="text/javascript">
             function confirmation() {
                 debugger;
               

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
                 if (SubDept == 0) {
                     $('#pnlmessage1').removeAttr('hidden');
                     $("html, body").animate({ scrollTop: 0 }, "slow");
                     $("#msgType").addClass("error");
                     $('#lblMSG').html("Please Select Sub-Department!");
                     $('#msgTitle').html("Error! ");
                     return false;
                 }
                 $("#pnlmessage1").attr("hidden", "true");
             }
        function pageLoad() {


            var totalCheckboxes = $("#<%=pnlDepartments.ClientID%> input[id*='cblemps']:checkbox").size();
            var checkedCheckboxes = $("#<%=pnlDepartments.ClientID%> input[id*='cblemps']:checkbox:checked").size();
            if (totalCheckboxes == checkedCheckboxes && totalCheckboxes > 0 && checkedCheckboxes > 0)
            {
                $('#chkHeaderAll').prop('checked', totalCheckboxes == checkedCheckboxes);
            }
            $("#<%=pnlDepartments.ClientID%> input[id*='cblemps']:checkbox").click(function () {

                var totalCheckboxes = $("#<%=pnlDepartments.ClientID%> input[id*='cblemps']:checkbox").size();
                var checkedCheckboxes = $("#<%=pnlDepartments.ClientID%> input[id*='cblemps']:checkbox:checked").size();
                $('#chkHeaderAll').prop('checked', totalCheckboxes == checkedCheckboxes);
            });
            $('#chkHeaderAll').click(function () {
                $("#<%=pnlDepartments.ClientID%> input[id*='cblemps']:checkbox").prop('checked', $(this).is(':checked'));
            });

        }
         </script>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="content_fullwidth">
                <div id="pnlmessage" runat="server"></div>
                 <div id="pnlmessage1" hidden> <div id="msgType" class="error"><div class='message-box-wrap'><strong id="msgTitle">Error!</strong><span id="lblMSG">Please Select Report</span></div></div></div>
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
                                    <table class="formTable" width="80%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblYear" class="heading_black_thin">Year</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="ddl req" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                                <td rowspan="4" runat="server" visible="false" id="rowEmp" style="padding-left: 20px;">
                                                    <asp:CheckBox ID="chkHeaderAll"  ClientIDMode="Static" Text="Select All Employees" runat="server" />
                                                    <asp:Panel ID="pnlDepartments" ScrollBars="Vertical" Height="350px" runat="server" CssClass="PnlDesign shadow backimage Maintabel  ">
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
                                          <%--  <tr>
                                                <td class="fCaption">
                                                    <span id="lblcity" class="heading_black_thin">City</span>
                                                </td>

                                                <td>
                                                    <asp:DropDownList ID="ddlcity" runat="server" CssClass="ddl req" OnSelectedIndexChanged="ddlcity_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlcity" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />

                                                </td>
                                            </tr>--%>

                                              <div id="divDept" runat="server">

                                          

                                            <tr>
                                               <td class="fCaption">
                                                    <span  runat="server" class="heading_black_thin">Zone</span>
                                                </td>
                                                <td>
                                                     <asp:DropDownList ID="ddlZone" ClientIDMode="Static" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="ddlZone_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                  <%--    <cc1:CascadingDropDown ID="cddDdlZone" runat="server" Category="Zone" EmptyText="No Zone Found" LoadingText="Loading Zones" PromptText="-- Select Zone --" SelectedValue="0" ServiceMethod="GetZones" TargetControlID="ddlZone" PromptValue="0" EmptyValue="0" UseContextKey="True"></cc1:CascadingDropDown>--%>
                                                </td>
                                            </tr>

                                            <tr>
                                               <td class="fCaption">
                                                    <span  runat="server" class="heading_black_thin">City</span>
                                                </td>
                                                <td>
                                                    
                        
                            <asp:DropDownList ID="ddlcity" ClientIDMode="Static" runat="server" CssClass="ddl  req" AutoPostBack="true" OnSelectedIndexChanged="ddlcity_SelectedIndexChanged1"> </asp:DropDownList>
                            <%--  <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="-- Select City --" LoadingText="Loading Cities" ParentControlID="ddlZone" PromptText="-- Select City --" SelectedValue="0" ServiceMethod="GetCities" TargetControlID="ddlcity" PromptValue="0" EmptyValue="0" ></cc1:CascadingDropDown> --%>
                                                </td>
                                            </tr>



                                              <%--  <tr>
                                               <td class="fCaption">
                                                    <span  runat="server" class="heading_black_thin">Division</span>
                                                </td>
                                                <td>
                                                      <asp:DropDownList ID="ddlBU" runat="server" ClientIDMode="Static" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="ddlBU_SelectedIndexChanged"></asp:DropDownList>
                            <cc1:CascadingDropDown ID="cdddlBU" runat="server" Category="BUnit" EmptyText="No Division Found" LoadingText="Loading Division" PromptText="Select Division" SelectedValue="0" ServiceMethod="GetBU" TargetControlID="ddlBU" PromptValue="0" EmptyValue="0" UseContextKey="True" ></cc1:CascadingDropDown>
                                   
                                                </td>
                                            </tr> --%>

                                        <%--     <tr>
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
                                                    <span  runat="server" class="heading_black_thin">Sub-Department</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlSubDepartments" ClientIDMode="Static" runat="server" CssClass="ddl" AutoPostBack="true" OnSelectedIndexChanged="ddlSubDepartments_SelectedIndexChanged"></asp:DropDownList>
                               <%-- <cc1:CascadingDropDown ID="cddDdlSubDepartments" runat="server" Category="SubDepartment" EmptyText="Select Sub-Departments" LoadingText="Loading Sub_Departments" ParentControlID="ddldept" SelectedValue="0" PromptText="Select Sub-Departments" TargetControlID="ddlSubDepartments" ServiceMethod="GetSubDepartments" PromptValue="0" EmptyValue="0"></cc1:CascadingDropDown>--%>

                                                </td>
                                            </tr>


                                            </div>

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnProcessLeaves" runat="server" Text="Process Leaves" Width="180px" OnClick="btnProcessLeaves_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Process Data" Width="180px" OnClick="btnsave_Click" OnClientClick="return confirmation();" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" Visible="false" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" Visible="false" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <label>Note:</label>
                                <br />
                                <label>* If "Success" message doesn't appear after running process, it means that there are some problems with attendance adjustments.</label>
                                <br />
                                <label>* In that case an excel file will be downloaded with list of employees and adjustments errors marked in "Red Colour".</label>
                                <br />
                                <label>* Rerun the process after amendments in adjustments.</label>
                                <br />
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
