<%@ Page Title="Employee Leave Request Approval" Language="C#" AutoEventWireup="true" CodeFile="EmployeeLeaveRequestApproval.aspx.cs" Inherits="EmployeeLeaveRequestApproval" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=dg1.ClientID %>').Scrollable({
                ScrollHeight: $(document).height() / 2,
                IsInUpdatePanel: true
            });
        });
    </script>


    <script type="text/javascript">


        function pageLoad() {

            var totalCheckboxes = $("#<%=dg1.ClientID%> input[id*='chkvid']:checkbox").size();

            var checkedCheckboxes = $("#<%=dg1.ClientID%> input[id*='chkvid']:checkbox:checked").size();
            if (totalCheckboxes == checkedCheckboxes && totalCheckboxes > 0 && checkedCheckboxes > 0) {

                $('#chkheader').prop('checked', totalCheckboxes == checkedCheckboxes);
            }


            $("#<%=dg1.ClientID%> input[id*='chkvid']:checkbox").click(function () {

                var totalCheckboxes = $("#<%=dg1.ClientID%> input[id*='chkvid']:checkbox").size();
                var checkedCheckboxes = $("#<%=dg1.ClientID%> input[id*='chkvid']:checkbox:checked").size();
                $('#chkheader').prop('checked', totalCheckboxes == checkedCheckboxes);
            });
            $('#chkheader').click(function () {
                $("#<%=dg1.ClientID%> input[id*='chkvid']:checkbox").prop('checked', $(this).is(':checked'));
            });

        }
    </script>
</asp:Content>
<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="content_fullwidth">
                <div id="pnlmessage" runat="server">
                </div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container">
                    <table id="Table1" runat="server" class="shadow backimage Maintabel">


                        <tr>
                            <td colspan="2">
                                <div id="ctl00_sgpane" class="searchDIV">

                                    <div style="border-bottom: 0px solid #d5d5d5; width: 100%">
                                        <table width="550" border="0" cellpadding="0" cellspacing="0">
                                            <tbody>
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                    <td>
                                                        <span id="ctl00_lblST" class="heading_black_thin">Search</span>
                                                    </td>
                                                    <td>&nbsp;
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtsearch" runat="server" ValidationGroup="Search" Width="200px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TxtWatermarkExtender" runat="server"
                                                            TargetControlID="txtsearch"
                                                            WatermarkText="Enter keyword to search"
                                                            WatermarkCssClass="watermarked" />
                                                    </td>
                                                    <td>

                                                        <asp:DropDownList ID="ddlsearch" runat="server" CssClass="ddl" AppendDataBoundItems="true"
                                                            ValidationGroup="Search">
                                                            <asp:ListItem>All</asp:ListItem>
                                                        </asp:DropDownList>
                                                        
                                                    </td>
                                                    <td><asp:Button ID="btnSearch" runat="server" Text="Search" Enabled="true" OnClick="btnSearch_click" /></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="5" height="8px"></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>

                                </div>
                            </td>
                        </tr>


                        <tr>
                            <td style="vertical-align: baseline; padding-right: 10px;">
                                <fieldset>
                                    <legend>Request Date Range</legend>
                                    <table class="formTable" width="100%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanFromDate" class="heading_black_thin">From Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtFromDate" CssClass="req" Width="100px" runat="server" ReadOnly="true" />
                                                    <cc1:CalendarExtender ID="_fromDate" runat="server" Format="dd/MM/yyyy"
                                                        TargetControlID="txtFromDate" CssClass="Calendar" Animated="true">
                                                    </cc1:CalendarExtender>
                                                    <asp:RequiredFieldValidator ID="rfvtxtFromDate" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtFromDate" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanToDate" class="heading_black_thin">To Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtToDate" CssClass="req" Width="100px" runat="server" ReadOnly="true" />
                                                    <cc1:CalendarExtender ID="_ToDate" runat="server" Format="dd/MM/yyyy"
                                                        TargetControlID="txtToDate" CssClass="Calendar" Animated="true">
                                                    </cc1:CalendarExtender>
                                                    <asp:RequiredFieldValidator ID="rfvtxtToDate" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtToDate" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>



                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:Button ID="btnsave" runat="server" Text="Show" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Approve" OnClick="btnupdate_Click" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Reject" OnClick="btndelete_Click" OnClientClick="return confirm('Do you want to Reject current leave request?')" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                </div>



                            </td>
                            <td valign="top" width="70%">


                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="dg1_PageIndexChanging" OnRowDataBound="dg1_RowDataBound" AllowPaging="false" PageSize="12"
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Code" SortExpression="ELReq_No" HeaderStyle-HorizontalAlign="left"
                                            FooterStyle-HorizontalAlign="left">
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkheader" runat="server" ClientIDMode="Static" AutoPostBack="false" Text=" " OnCheckedChanged="chkheader_CheckedChanged" ToolTip="Select All" />
                                                <asp:Label ID="lblLeaveRequestCode_HT" runat="server" Text="Code"></asp:Label>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkvid" runat="server" Text=" " />
                                                <asp:Label ID="lblLeaveRequestCode_IT" runat="server" Text='<%#Eval("ELReq_No") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee" SortExpression="NAME" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmpName" runat="server" Text='<%#Eval("NAME") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Request Date" SortExpression="RequestDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRequestDate" runat="server" Text='<%#Eval("RequestDate") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="From" SortExpression="LeaveFromDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLeaveFromDate" runat="server" Text='<%#Eval("LeaveFromDate") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="To" SortExpression="LeaveToDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLeaveToDate" runat="server" Text='<%#Eval("LeaveToDate") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Reason" SortExpression="Reason" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReason" runat="server" Text='<%#Eval("Reason") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Authenticator" SortExpression="AppAuth_PersonName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAppAuth_PersonName" runat="server" Text='<%#Eval("AppAuth_PersonName") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Status" SortExpression="Status" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%#Eval("Status") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>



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
