<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="EmpIncrementApprovedUnApproved.aspx.cs" Inherits="Transaction_EmpIncrementApprovedUnApproved" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=dg1.ClientID %>').Scrollable({
                 ScrollHeight: $(document).height() / 2,
                 IsInUpdatePanel: true
             });



         });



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
                                        <table width="100%" border="0" cellpadding="0" cellspacing="0">
                                            <tbody>
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                    <td>
                                                        <span id="ctl00_lblST" class="heading_black_thin">Department</span>
                                                    </td>
                                                    <td>&nbsp;
                                                    </td>
                                                    <td>

                                                        <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td class="fCaption">
                                                        <span id="spanDepartment" runat="server" class="heading_black_thin">Sub Department</span>
                                                    </td>
                                                    <td>

                                                        <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl"></asp:DropDownList>
                                                        <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="No Department Found" LoadingText="Loading Cities" PromptText="All" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>
                                                        <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All" LoadingText="Loading Departments" ParentControlID="ddlCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>
                                                    </td>
                                                    <td>
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" Enabled="true" OnClick="btnSearch_Click" />
                                                        <asp:Button ID="btnClearSearch" runat="server" Text="Clear Search" Enabled="true" OnClick="btnClearSearch_Click" />
                                                    </td>
                                                    <td>
                                                       <asp:DropDownList ID="StatusDD" runat="server" CssClass="ddl" OnSelectedIndexChanged="StatusDD_SelectedIndexChanged" AutoPostBack="true" >
                                                           <asp:ListItem Value="1">Pending</asp:ListItem>
                                                           <asp:ListItem Value="2">Aproved</asp:ListItem>
                                                           <asp:ListItem Value="3">Reject</asp:ListItem>
                                                       </asp:DropDownList>
                                                        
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
                            <td valign="top" width="50%" style="padding-right: 10px;">


                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="dg1_PageIndexChanging" AllowPaging="true" PageSize="10"
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true" OnRowDataBound="dg1_RowDataBound">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Code" SortExpression="Code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkgbrid" runat="server" Text='<%#Eval("Code") %>'></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee No" SortExpression="ID" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmp_No" runat="server" Text='<%#Eval("ID") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee" SortExpression="Emp" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("Emp") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Mode" SortExpression="Type" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblType" runat="server" Text='<%#Eval("flag") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Type" SortExpression="Mode" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblmode" runat="server" Text='<%#Eval("mode") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Date" SortExpression="FromDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFromDate" runat="server" Text='<%#Eval("FromDate") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Amount" SortExpression="Amount" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAmount" runat="server" Text='<%#Eval("Amount") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Comments" SortExpression="Comments" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblComments" runat="server" Text='<%#Eval("Comments") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Status" SortExpression="Status" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" Text='<%#Eval("StatusName") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="Approved/Reject">
                                            <ItemTemplate>
                                              <%--  <asp:RadioButton ID="rbApproved" CssClass="rbApproved" runat="server" GroupName="mode" Text="Approved" />
                                                <asp:RadioButton ID="rbReject" Checked="true" CssClass="rbReject" runat="server" GroupName="mode" Text="Reject" />--%>
                                                <asp:DropDownList ID="ddlIncrementStatus" runat="server" CssClass="form-control">

                                                </asp:DropDownList>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>



                            </td>

                        </tr>
                    </table>

                    <div class="buttonWrapper">
                        <asp:HiddenField ID="Editmode" Value="0" runat="server" />
                        <asp:Button ID="btnsave" runat="server" Text="Save" OnClientClick="MakeAList();" OnClick="btnsave_Click" ValidationGroup="vg" />

                        <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />

                    </div>
                </div>
            </div>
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

