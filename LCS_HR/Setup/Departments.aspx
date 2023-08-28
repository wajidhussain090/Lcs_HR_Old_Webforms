<%@ Page Title="Department" Language="C#" AutoEventWireup="true" CodeFile="Departments.aspx.cs" Inherits="Departments" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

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
                                                    <td>
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" Enabled="true" OnClick="btnSearch_click" /></td>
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
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="SD ID" SortExpression="SDID" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkgbid" runat="server" Text='<%#Eval("SDID") %>' OnClick="bid_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="P Department" SortExpression="PdeptName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_PDID" runat="server" Text='<%#Eval("PDID") %>' Visible="false"></asp:Label>
                                                <asp:Label ID="lblPDepName" runat="server" Text='<%#Eval("PdeptName") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Sub Department Name" SortExpression="SdeptName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSDname" runat="server" Text='<%#Eval("SdeptName") %>' Visible="TRUE"></asp:Label>
                                                <asp:Label ID="lbl_Courier_dep" runat="server" Text='<%#Eval("CourierDept") %>' Visible="false"></asp:Label>
                                                <asp:Label ID="lbl_ShortSDname" runat="server" Text='<%#Eval("ShortSDname") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Company" SortExpression="Company" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_CID" runat="server" Text='<%#Eval("CID") %>' Visible="false"></asp:Label>
                                                <asp:Label ID="lbl_Company" runat="server" Text='<%#Eval("Company") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Business Unit" SortExpression="Bunit" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_BUID" runat="server" Text='<%#Eval("BUID") %>' Visible="false"></asp:Label>
                                                <asp:Label ID="lbl_Bunit" runat="server" Text='<%#Eval("Bunit") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>



                            </td>
                            <td style="vertical-align: baseline;">
                                <fieldset>
                                    <asp:HiddenField id="hf_PDID" runat="server"/>
                                    <legend>Entry</legend>
                                    <table width="100%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="98%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="ctl00_cphMainContent_lblTown" class="heading_black_thin">Department ID</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtbid" runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="130px">
                                                    <span class="heading_black_thin">Company</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="tab1DropDownpPCompany" Width="190px" runat="server" OnSelectedIndexChanged="tab1DropDownpPCompany_SelectedIndexChanged" AutoPostBack="True" CssClass="ddl">
                                                        <asp:ListItem Text="Please Select" Value="0" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator12" InitialValue="0" ErrorMessage="*" ControlToValidate="tab1DropDownpPCompany" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="130px">
                                                    <span class="heading_black_thin">Businness Unit</span>
                                                </td>

                                                <td>
                                                    <asp:DropDownList ID="tab1DropDownDivision" runat="server" CssClass="ddl req" Width="190px">
                                                        <asp:ListItem Text="Please Select" Value="00" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator9" InitialValue="0" ErrorMessage="*" ControlToValidate="tab1DropDownDivision" runat="server" SetFocusOnError="True" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />
                                                </td>
                                            </tr>
                                            <%--<tr>
                                                <td class="fCaption">
                                                    <span id="lblLocation" class="heading_black_thin">Location</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtLocationDescription" runat="server" CssClass="req" Width="190px" AutoPostBack="true" OnTextChanged="txtLocationDescription_TextChanged"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="acetxtLocationDescription" TargetControlID="txtLocationDescription" ServiceMethod="Getcityuserwise" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server"
                                                        TargetControlID="txtLocationDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />
                                                    <asp:TextBox ID="txtLocationID" runat="server" CssClass="req" Width="90px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="txtLocationDescription" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
</td>
                                            </tr>--%>
                                            <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Parent Department</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlParentDept" runat="server" CssClass="ddl req" Width="190px">
                                                        <%--<asp:ListItem Value="00">Select Department</asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                    <asp:CheckBox Text="Is Parent" runat="server" ID="ckb_IsPDept" CssClass="checkbox" Width="190px" OnCheckedChanged="ckb_IsPDept_CheckedChanged" AutoPostBack="true" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanFullName" class="heading_black_thin">Full Name</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtcfname" runat="server" CssClass="req" Width="190px" MaxLength="99"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtcfname" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanShortName" class="heading_black_thin">Short Name</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtcsname" runat="server" CssClass="req" Width="190px" MaxLength="10"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtcsname" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDesc" class="heading_black_thin">Courier Dept</span>
                                                </td>
                                                <td>
                                                    <asp:CheckBox Text="Courier Pay slip is changed." runat="server" ID="chkcourdept" CssClass="checkbox" />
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
