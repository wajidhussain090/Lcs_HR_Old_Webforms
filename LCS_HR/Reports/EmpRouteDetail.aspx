<%@ Page Title="Employee Route Detail Report" Language="C#" AutoEventWireup="true" CodeFile="EmpRouteDetail.aspx.cs" Inherits="EmpRouteDetail" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" EnableViewState="true" %>


<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">

        function pageLoad() {
                     


            $('#<%=cbEmpID.ClientID%>').change(function () {

                $('#<%=txtEmployeeDescription.ClientID%>')
                     .attr("disabled", !this.checked);
            });

            $('#<%=cbRequestDate.ClientID%>').change(function () {

                $('#<%=txtFromDate.ClientID%>')
                      .attr("disabled", !this.checked);
                $('#<%=txtToDate.ClientID%>')
                     .attr("disabled", !this.checked);

            });

        }


    </script>
</asp:Content>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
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
                                    <table class="formTable" width="40%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>

                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">City</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="dropDownCity" runat="server" CssClass="ddl req"  Width="150" AutoPostBack="false">
                                                    </asp:DropDownList>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanRoutes" class="heading_black_thin">Route</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlRoutes" runat="server" CssClass="ddl req"  Width="150" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                    <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="No Cities Found" LoadingText="Loading Cities" PromptText="All Cities" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="dropDownCity" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>
                                                    <cc1:CascadingDropDown ID="cddDdlRoutes" runat="server" Category="Routes" EmptyText="All Routes" LoadingText="Loading Routes" ParentControlID="dropDownCity" SelectedValue="00" PromptText="All Routes" TargetControlID="ddlRoutes" ServiceMethod="GetRoutes" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>
                                                    <%-- <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="ddlCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>--%>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <span id="spanEmployee" class="heading_black_thin" title="14 digit Employee No">Employee</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEmployeeDescription" Width="150px" runat="server" CssClass="req" AutoPostBack="true" OnTextChanged="txtEmployeeDescription_TextChanged"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescription" ServiceMethod="GetRouteEmployees" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                        TargetControlID="txtEmployeeDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtEmployeeCode" runat="server" Enabled="false" CssClass="req" Width="170px" AutoPostBack="false"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:CheckBox Text=" " runat="server" ID="cbEmpID" CssClass="checkbox" Checked="True" />
                                                </td>


                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblFromDate" class="heading_black_thin" title="Date From Route has been assigned">From</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtFromDate" runat="server" ReadOnly="true" AutoPostBack="false" Width="150" />
                                                    <cc1:CalendarExtender ID="_fromDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtFromDate">
                                                    </cc1:CalendarExtender>
                                                </td>
                                                <td class="fCaption">
                                                    <span id="lblToDate" class="heading_black_thin" title="Date To Route has been assigned">To</span>
                                                </td>

                                                <td>
                                                    <asp:TextBox ID="txtToDate" runat="server" ReadOnly="true" AutoPostBack="false" Width="150" />

                                                    <cc1:CalendarExtender ID="_toDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                                        TargetControlID="txtToDate">
                                                    </cc1:CalendarExtender>

                                                </td>
                                                <td>
                                                    <asp:CheckBox Text=" " ID="cbRequestDate" runat="server" Checked="true" CssClass="checkbox" />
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
                                    <asp:Button ID="btnUpload" runat="server" Text="Export Report" OnClick="btnsave_Click" ValidationGroup="vg"  CausesValidation="false"/>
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
