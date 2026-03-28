<%@ Page Title="Salary Vouchers Generation" Language="C#" AutoEventWireup="true" CodeFile="Salaries_Vouchers.aspx.cs" Inherits="salary_vouchers" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">

</script>

    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=dg1.ClientID %>').Scrollable({
                ScrollHeight: $(document).height() / 2,
                IsInUpdatePanel: true
            });
        });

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
            //$('#chkHeaderAll').click(function (e) {

            //    var checkboxes = $('#cblemps').find('input[type="checkbox"]');
            //    var headerCheckbox = $('#chkHeaderAll');
            //    if (headerCheckbox[0].checked == true) {
            //        checkboxes.prop('checked', true);
            //    }
            //    else {
            //        checkboxes.prop('checked', false);
            //    }
            //});
            $('#chkHeaderAll').click(function () {
                var isChecked = $(this).is(':checked');
                $('#cblemps input[type="checkbox"]').prop('checked', isChecked);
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
                                        </td>
                                    </tr>
                                </table>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <div class="buttonWrapper">
                                    <asp:Button ID="btnsave" runat="server" Text="Generate" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" Visible="false" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" Visible="false" />
                                <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />

                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td>

                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="12"
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>


                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Book ID" SortExpression="BookID" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Bank" SortExpression="BankName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Branch" SortExpression="BranchName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Cheque No From-To" SortExpression="From_cheque" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                            </ItemTemplate>

                                        </asp:TemplateField>



                                    </Columns>
                                </asp:GridView>
                            </td>

                        </tr>


                    </table>
            </td>
                        </tr>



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
