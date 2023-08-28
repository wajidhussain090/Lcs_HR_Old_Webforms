<%@ Page Title="Advance Salary Approve" Language="C#" AutoEventWireup="true" CodeFile="Advance_Salary_Approve.aspx.cs" Inherits="advsalaryapprove" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=dg1.ClientID %>').Scrollable({
                ScrollHeight: $(document).height() / 2,
                IsInUpdatePanel: true
            });
        });
        function pageLoad() {
            $('#<%=btnApprove.ClientID%>').click(function () {

                var message = "Do you want to change the status of selected request(s) to  ";

                message = message.concat($('#<%=ddlApprove.ClientID%>').find(":selected").text().toUpperCase());

                return confirm(message);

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
                                        <table width="650px" border="0" cellpadding="0" cellspacing="0">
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
                                                    <td>
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" Enabled="true" OnClick="btnSearch_click" />
                                                        <asp:Button ID="btnReset" runat="server" Text="Clear Search" Enabled="true" OnClick="btnReset_Click" />
                                                    </td>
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
                            <td valign="top" width="100%" style="padding-right: 10px;">
                                <div class="buttonWrapper">
                                    <asp:DropDownList ID="ddlApprove" runat="server" CssClass="ddl">
                                        <asp:ListItem Text="Approve" Value="A" />
                                        <asp:ListItem Text="Pending" Value="P" Selected="True" />
                                        <asp:ListItem Text="Reject" Value="R" />
                                    </asp:DropDownList>
                                    <asp:Button ID="btnApprove" runat="server" Text="=>" Enabled="true" OnClick="btnApprove_Click" />
                                    <label>Sort By :</label>
                                    <asp:RadioButton ID="rdbcode" runat="server" GroupName="mode" Text="Code" Checked="true" OnCheckedChanged="rdbCash_CheckedChanged" AutoPostBack="true" />
                                <asp:RadioButton ID="rdbstatus" runat="server" Text="Status" GroupName="mode" Checked="false" OnCheckedChanged="rdbCash_CheckedChanged" AutoPostBack="true" />
                                </div>
                            </td>
                            
                        </tr>

                        <tr>
                            <td valign="top" width="100%" style="padding-right: 10px;">
                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="dg1_PageIndexChanging" AllowPaging="true" PageSize="16"
                                    Width="100%" ShowHeader="true" ShowFooter="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Code" SortExpression="code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <HeaderTemplate>
                                                <asp:Label ID="chkheader" runat="server" AutoPostBack="false" Text=" " />
                                                <asp:Label ID="hdrLblEmp_No" runat="server" Text="Code"></asp:Label>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkBox" runat="server" Text=" " />
                                                <asp:Label ID="lblLR_No" runat="server" Text='<%#Eval("code") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee" SortExpression="NAME" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblNAME" runat="server" Text='<%#Eval("NAME") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee No" SortExpression="emp_no" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmpNo" runat="server" Text='<%#Eval("emp_no") %>'></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Month" SortExpression="month" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLoanName" runat="server" Text='<%#Eval("month") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="year" SortExpression="year" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRequestDate" runat="server" Text='<%#Eval("year") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Amount" SortExpression="Amount" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRequestAmount" runat="server" Text='<%#Eval("amount") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Auth Person" SortExpression="approvedby" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblapprovedby" runat="server" Text='<%#Eval("approvedby") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Status" SortExpression="status" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%#Eval("status") %>'></asp:Label>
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
