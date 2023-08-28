<%@ Page Title="Company Assets" Language="C#" AutoEventWireup="true" CodeFile="CompanyAssets.aspx.cs" Inherits="CompanyAssets"
    MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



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
                                                        <strong><span id="ctl00_lblST" class="heading_black_thin">Search</span></strong>
                                                    </td>
                                                    <td>&nbsp;
                                                    </td>
                                                    <td colspan="0">
                                                        <asp:TextBox ID="txtsearch" runat="server" ValidationGroup="Search" Width="200px"></asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="TxtWatermarkExtender" runat="server"
                                                            TargetControlID="txtsearch"
                                                            WatermarkText="Enter keyword to search"
                                                            WatermarkCssClass="watermarked" />
                                                        <asp:DropDownList ID="ddlsearch" runat="server" CssClass="ddl" AppendDataBoundItems="true"
                                                            ValidationGroup="Search">
                                                            <asp:ListItem>All</asp:ListItem>
                                                        </asp:DropDownList>


                                                    </td>

                                                    <td>
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" Enabled="true" OnClick="btnSearch_click" />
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


                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="dg1_PageIndexChanging" AllowPaging="true" PageSize="12"
                                    Width="100%" ShowHeader="true" ShowFooter="true" CssClass="tablesorter" ShowHeaderWhenEmpty="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Asset Code" SortExpression="Code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkCode" runat="server" Text='<%#Eval("Code") %>' OnClick="lnkCode_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Name" SortExpression="Name" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblName" runat="server" Text='<%#Eval("Name") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Description" SortExpression="Description" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblType" runat="server" Text='<%#Eval("Description") %>' Visible="TRUE"></asp:Label>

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
                                                    <span id="spanAssetCode" class="heading_black_thin">Asset Code</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAssetCode" runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>


                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanFullName" class="heading_black_thin">Name</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAssetName" runat="server" CssClass="req" Width="190px" AutoPostBack="false" MaxLength="45"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="txtAssetName" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />


                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanShortName" class="heading_black_thin">Type</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="dropDownType" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="dropDownType_SelectedIndexChanged">                                                       

                                                    </asp:DropDownList>

                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="dropDownType" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                    
                                    <asp:Button ID="btnadd" runat="server" Text="Add New" Enabled="true" OnClick="btnadd_Click" />
                                    
                                
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">                                                    
                                                    <asp:Label ID="lblProp1" Text="Property1" runat="server"  Visible="false"/>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp1" runat="server" Width="190px" Visible="false" AutoPostBack="false" MaxLength="50"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">                                                    
                                                    <asp:Label ID="lblProp2" Text="Property2" runat="server"  Visible="false"/>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp2" runat="server" Width="190px" Visible="false" AutoPostBack="false" MaxLength="50"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">                                                    
                                                    <asp:Label ID="lblProp3" Text="Property3" runat="server"  Visible="false"/>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp3" runat="server" Width="190px" Visible="false" AutoPostBack="false" MaxLength="50"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">                                                    
                                                    <asp:Label ID="lblProp4" Text="Property4" runat="server"  Visible="false"/>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp4" runat="server" Width="190px" Visible="false" AutoPostBack="false" MaxLength="50"></asp:TextBox>

                                                </td>
                                            </tr>
            
                                            <tr>
                                                <td class="fCaption">                                                    
                                                    <asp:Label ID="lblProp5" Text="Property5" runat="server"  Visible="false"/>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp5" runat="server" Width="190px" Visible="false" AutoPostBack="false" MaxLength="50"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">                                                    
                                                    <asp:Label ID="lblProp6" Text="Property6" runat="server"  Visible="false"/>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp6" runat="server" Width="190px" Visible="false" AutoPostBack="false" MaxLength="50"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">                                                    
                                                    <asp:Label ID="lblProp7" Text="Property7" runat="server"  Visible="false"/>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp7" runat="server" Width="190px" Visible="false" AutoPostBack="false" MaxLength="50"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">                                                    
                                                    <asp:Label ID="lblProp8" Text="Property8" runat="server"  Visible="false"/>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp8" runat="server" Width="190px" Visible="false" AutoPostBack="false" MaxLength="50"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">                                                    
                                                    <asp:Label ID="lblProp9" Text="Property9" runat="server"  Visible="false"/>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp9" runat="server" Width="190px" Visible="false" AutoPostBack="false" MaxLength="50"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">                                                    
                                                    <asp:Label ID="lblProp10" Text="Property10" runat="server"  Visible="false"/>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtProp10" runat="server" Width="190px" Visible="false" AutoPostBack="false" MaxLength="50"></asp:TextBox>

                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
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
