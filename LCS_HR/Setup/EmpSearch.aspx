<%@ Page Title="Employee Advanced Search" Language="C#" AutoEventWireup="true" CodeFile="EmpSearch.aspx.cs" Inherits="EmpSearch" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>


<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="<%#ResolveUrl("../js/jquery.maskedinput.min.js")%>"></script>
    <script type="text/javascript">
        function pageLoad() {
            $('#<%=txtCNIC.ClientID%>').mask('99999-9999999-9');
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

                            <td>
                                <table id="tableMedical" runat="server" class="shadow backimage Maintabel">
                                    <tr>
                                        <td>
                                            <fieldset>
                                                <table class="formTable" width="98%" border="0" cellpadding="0" cellspacing="5">
                                                    <tbody>

                                                        <tr>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanEmployeeName" class="heading_black_thin">Name</span>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox Width="200px" ID="txtEmpName" runat="server" MaxLength="100"></asp:TextBox>

                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanFatherName" class="heading_black_thin">Father Name</span>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtFatherName" Width="200px" runat="server" MaxLength="45" />
                                                            </td>

                                                              <td class="fCaption" width="130px">
                                                                <span id="spanPDepartment" class="heading_black_thin">Department</span>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="PdepartDD" runat="server" CssClass="ddl" OnSelectedIndexChanged="PdepartDD_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                                            </td>

                                                            <td class="fCaption" width="130px">
                                                                <span id="spanDepartment" class="heading_black_thin">Sub Depart</span>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddldept" runat="server" CssClass="ddl"></asp:DropDownList>
                                                            </td>

                                                        </tr>

                                                        <tr>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanAddress" class="heading_black_thin">Address</span>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtAddress" Width="200px" runat="server" MaxLength="250"/>
                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanCNIC" class="heading_black_thin">CNIC</span>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtCNIC" Width="200px" runat="server" />
                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanCellNo" class="heading_black_thin">Cell No</span>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtCellNo" runat="server" Width="200px" MaxLength="20"> </asp:TextBox>

                                                            </td>

                                                        </tr>
                                                        <tr>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanKhannNo" class="heading_black_thin">Khandan No</span>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtkhandan" Width="200px" runat="server"  MaxLength="45"/>
                                                            </td>

                                                            <td class="fCaption" width="130px">
                                                                <span id="spanReplacement" class="heading_black_thin">Replacement Emp No</span>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtReplacementNo" Width="200px" runat="server" MaxLength="14" />

                                                            </td>
                                                            <td class="fCaption" width="130px">
                                                                <span id="spanRoutecode" class="heading_black_thin">Route Code</span>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtroute" Width="200px" runat="server" MaxLength="5" />

                                                            </td>

                                                        </tr>


                                                    </tbody>
                                                </table>
                                                <div class="buttonWrapper">

                                                    <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
                                                    <asp:Button ID="btnReset" runat="server" Text="Reset" Enabled="true" OnClick="btnReset_Click" />
                                                </div>

                                                <table runat="server" class="shadow backimage Maintabel">
                                                    <tr>
                                                        <td valign="top" width="100%" style="padding-right: 10px;">


                                                            <asp:GridView ID="gridViewSearch" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="tab4MedicalGrid_PageIndexChanging" Width="99%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true" CellPadding="5" CellSpacing="5" AllowPaging="true" PageSize="15">

                                                                <HeaderStyle CssClass="listerheader" />
                                                                <RowStyle CssClass="gridRow" />
                                                                <AlternatingRowStyle CssClass="altrow" />
                                                                <FooterStyle CssClass="grfooter" />
                                                                <PagerStyle CssClass="gridfooter" />
                                                                <Columns>

                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Emp No" SortExpression="emp_no" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="lnkEmpNo" Text='<%#Eval("emp_no") %>' runat="server" OnClick="lnkEmpNo_Click" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Name" SortExpression="Name" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblName" runat="server" Text='<%#Eval("Name") %>' Visible="TRUE"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Father Name" SortExpression="FatherName" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblFatherName" runat="server" Text='<%#Eval("FatherName") %>' Visible="TRUE"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Department" SortExpression="Department" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblDepartment" runat="server" Text='<%#Eval("Department") %>'></asp:Label>
                                                                        </ItemTemplate>

                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Address" SortExpression="Address" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblAddress" runat="server" Text='<%#Eval("Address") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="CNIC" SortExpression="CNIC" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCNIC" runat="server" Text='<%#Eval("CNIC") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="CellNo" SortExpression="CellNo" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblCellNo" runat="server" Text='<%#Eval("CellNo") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="Status" SortExpression="Status" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblstatus" runat="server" Text='<%#Eval("status") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="Salary" SortExpression="Salary" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblsalary" runat="server" Text='<%#Eval("Salary") %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>



                                                                </Columns>
                                                            </asp:GridView>
                                                        </td>

                                                    </tr>
                                                </table>



                                            </fieldset>
                                        </td>

                                    </tr>
                                </table>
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
