<%@ Page Title="Taxes" Language="C#" AutoEventWireup="true" CodeFile="TaxHead.aspx.cs" Inherits="Tax" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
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
                            <td valign="top" width="100%" style="padding-right: 10px;">
                                <div class="buttonWrapper">
                                    <asp:Button ID="btnCreateTax" runat="server" Text="Create Tax" Enabled="true" OnClick="btnCreateTax_Click" />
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
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Code" SortExpression="Code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lblTaxCode" runat="server" Text='<%#Eval("Code") %>' OnClick="bid_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="TaxYear" SortExpression="TaxYear" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTaxYear" runat="server" Text='<%#Eval("TaxYear") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Date From" SortExpression="DateFrom" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDateFrom" runat="server" Text='<%#Eval("DateFrom") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Date To" SortExpression="DateTo" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblvnature" runat="server" Text='<%#Eval("DateTo") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Comments" SortExpression="Comments" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblComments" runat="server" Text='<%#Eval("Comments") %>'></asp:Label>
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
