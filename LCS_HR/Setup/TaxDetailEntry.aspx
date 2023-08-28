<%@ Page Title="Tax Detail Entry" Language="C#" AutoEventWireup="true" CodeFile="TaxDetailEntry.aspx.cs" Inherits="TaxDetailEntry" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>


<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="<%#ResolveUrl("../js/jquery.maskedinput.min.js")%>"></script>
    <script type="text/javascript">
        function pageLoad() {
            $('#txtLimitFrom').numeric({ decimalPlaces: 3 });
            $('#txtPctAmount').numeric({ decimalPlaces: 3 });
            $('#txtLimitTo').numeric({ decimalPlaces: 3 });
            $('#txtFixAmount').numeric({ decimalPlaces: 3 });
            $('#<%=txtTaxYear.ClientID%>').mask('9999');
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
                                <fieldset>
                                    <legend>Entry</legend>

                                    <table class="formTable" width="98%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanTaxHeaderCode" class="heading_black_thin">Tax Code</span>
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtTaxCode" runat="server" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                                <td class="fCaption" width="100">
                                                    <span id="vdate" class="heading_black_thin">Tax Year</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtTaxYear" CssClass="req" Width="100px" MaxLength="4" runat="server" OnTextChanged="txtTaxYear_TextChanged" AutoPostBack="True" />
                                                    <asp:RequiredFieldValidator ID="rfvTxtTaxYear" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtTaxYear" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanFromDate" class="heading_black_thin">From Date</span>
                                                </td>
                                                <td colspan="2">

                                                    <asp:TextBox ID="txtFromDate" Width="100px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" Enabled="False" />
                                                    <cc1:CalendarExtender ID="_FromDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtFromDate">
                                                    </cc1:CalendarExtender>

                                                </td>
                                                <td class="fCaption">
                                                    <span id="spanToDate" class="heading_black_thin">To Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtToDate" Width="100px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" Enabled="False" />
                                                    <cc1:CalendarExtender ID="_ToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtToDate">
                                                    </cc1:CalendarExtender>
                                                </td>
                                            </tr>



                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanComments" class="heading_black_thin">Comments</span>
                                                </td>
                                                <td colspan="4">

                                                    <asp:TextBox ID="txtComments" Width="80%" runat="server" CssClass="req" MaxLength="45" />
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtComments" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>

                                        </tbody>
                                    </table>
                                </fieldset>
                            </td>
                        </tr>

                        <tr>
                            <td valign="top" width="100%" style="padding-right: 10px;">


                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="dg1_PageIndexChanging" Width="99%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true" CellPadding="5" CellSpacing="5">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <FooterStyle CssClass="grfooter" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="btndeletrow" runat="server" ToolTip="Delete" ImageUrl="~/images/delete.png" OnClick="btndeletrow_Click" RowIndex='<%# Container.DisplayIndex %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Limit From" SortExpression="LimitFrom" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLimitFrom" runat="server" Text='<%#Eval("LimitFrom") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtLimitFrom" runat="server" Width="100px" ClientIDMode="Static"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Limit To" SortExpression="LimitTo" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLimitTo" runat="server" Text='<%#Eval("LimitTo") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtLimitTo" runat="server" Width="100px" ClientIDMode="Static"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Percent Amount" SortExpression="Pct_Amount" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPctAmount" runat="server" Text='<%#Eval("Pct_Amount") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtPctAmount" runat="server" Width="100px" Text="0" ClientIDMode="Static"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Fix Amount" SortExpression="Fix_Amount" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFixAmount" runat="server" Text='<%#Eval("Fix_Amount") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtFixAmount" runat="server" Width="100px" Text="0" AutoPostBack="false" ClientIDMode="Static"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Comments" SortExpression="Comments" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGridComments" runat="server" Text='<%#Eval("Comments") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtGridComments" runat="server" MaxLength="45" Width="190px" ClientIDMode="Static" AutoPostBack="true" onblur="javascript:setTimeout('__doPostBack(\'ctl00$ContentPlaceHolder1$dg1$ctl03$txtGridComments\',\'\')', 30)"></asp:TextBox>

                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>



                            </td>

                        </tr>

                        <tr>
                            <td>

                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="Editmode" Value="0" runat="server" />
                                    <asp:Button ID="btnsave" runat="server" Text="Save" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Update" OnClick="btnupdate_Click" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClick="btndelete_Click" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                    <asp:Button ID="btnback" runat="server" Text="Back" Enabled="true" OnClick="btnback_Click" />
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
