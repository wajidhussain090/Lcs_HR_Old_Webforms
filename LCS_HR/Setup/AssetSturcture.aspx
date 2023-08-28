<%@ Page Title="Asset Properties" Language="C#" AutoEventWireup="true" CodeFile="AssetSturcture.aspx.cs" Inherits="AssetSturcture" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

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
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnsave" EventName="Click" />
        </Triggers>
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
                            <td valign="top" width="50%" style="padding-right: 10px;">


                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="dg1_PageIndexChanging" AllowPaging="true" PageSize="12"
                                    Width="100%" ShowFooter="true" ShowHeader="true" ShowHeaderWhenEmpty="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Code" SortExpression="Code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkgbid" runat="server" Text='<%#Eval("CODE") %>' OnClick="bid_Click"></asp:LinkButton>


                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Description" SortExpression="Description" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescription" runat="server" Text='<%#Eval("Description") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    

                                    </Columns>
                                </asp:GridView>



                            </td>
                            <td style="vertical-align: baseline;">
                                <fieldset>
                                    <legend>Entry</legend>
                                    <table width="100%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="98%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="ctl00_cphMainContent_lblTown" class="heading_black_thin">Code</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtCode" runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblAssetDescription" class="heading_black_thin">Description</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAssetDescription" runat="server" CssClass="req" Width="190px" MaxLength="99"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvAssetDesc" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtAssetDescription" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblProp1" class="heading_black_thin">Property 1</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp1" runat="server" CssClass="req" Width="190px" MaxLength="50"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvTxtProp1" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtProp1" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblProp2" class="heading_black_thin">Property 2</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp2" runat="server"  Width="190px" MaxLength="50"></asp:TextBox>                                                    
                                                </td>
                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span id="lblProp3" class="heading_black_thin">Property 3</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp3" runat="server"  Width="190px" MaxLength="50"></asp:TextBox>                                                    
                                                </td>
                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span id="lblProp4" class="heading_black_thin">Property 4</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp4" runat="server"  Width="190px" MaxLength="50"></asp:TextBox>                                                    
                                                </td>
                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span id="lblProp5" class="heading_black_thin">Property 5</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp5" runat="server"  Width="190px" MaxLength="50"></asp:TextBox>                                                    
                                                </td>
                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span id="lblProp6" class="heading_black_thin">Property 6</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp6" runat="server"  Width="190px" MaxLength="50"></asp:TextBox>                                                    
                                                </td>
                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span id="lblProp7" class="heading_black_thin">Property 7</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp7" runat="server"  Width="190px" MaxLength="50"></asp:TextBox>                                                    
                                                </td>
                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span id="lblProp8" class="heading_black_thin">Property 8</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp8" runat="server"  Width="190px" MaxLength="50"></asp:TextBox>                                                    
                                                </td>
                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span id="lblProp9" class="heading_black_thin">Property 9</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp9" runat="server"  Width="190px" MaxLength="50"></asp:TextBox>                                                    
                                                </td>
                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span id="lblProp10" class="heading_black_thin">Property 10</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp10" runat="server"  Width="190px" MaxLength="50"></asp:TextBox>                                                    
                                                </td>
                                            </tr>


                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="Editmode" Value="0" runat="server" />
                                    <asp:Button ID="btnsave" runat="server" Text="Save" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Update" OnClick="btnupdate_Click" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClick="btndelete_Click" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />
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
