<%@ Page Title="Cities" Language="C#" AutoEventWireup="true" CodeFile="City.aspx.cs" Inherits="City
"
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
                                    Width="100%" ShowHeader="true" CssClass="tablesorter">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="City Code" SortExpression="Code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkCode" runat="server" Text='<%#Eval("Code") %>' OnClick="lnkCode_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Full Name" SortExpression="FullName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFullName" runat="server" Text='<%#Eval("FullName") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Short Name" SortExpression="ShortName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblShortName" runat="server" Text='<%#Eval("ShortName") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Country" SortExpression="Country" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCountry" runat="server" Text='<%#Eval("Country") %>' Visible="TRUE"></asp:Label>
                                                <asp:Label ID="lblCountryCode" Text='<%#Eval("CountryCode") %>' runat="server" Visible="false" />

                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Province" SortExpression="Province" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblProvince" runat="server" Text='<%#Eval("Province") %>' Visible="TRUE"></asp:Label>
                                                <asp:Label ID="lblProvinceCode" Text='<%#Eval("ProvinceCode") %>' runat="server" Visible="false" />

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Zone" SortExpression="Zone" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblZone" runat="server" Text='<%#Eval("Zone") %>' Visible="TRUE"></asp:Label>
                                                <asp:Label ID="lblZoneCode" Text='<%#Eval("ZoneCode") %>' runat="server" Visible="false" />

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Station ID" SortExpression="station_id" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblstation" runat="server" Text='<%#Eval("station_id") %>' Visible="TRUE"></asp:Label>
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
                                                    <span id="lblCityCode" class="heading_black_thin">City Code</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtCityCode" runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>



                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblCountry" class="heading_black_thin">Country</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="dropDownCountry" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="dropDownCountry_SelectedIndexChanged">
                                                        <asp:ListItem Text="Please select a country" Selected="True" Value="00" />
                                                    </asp:DropDownList>

                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="dropDownCountry" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />




                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblProvince" class="heading_black_thin">Province</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="dropDownProvince" runat="server" CssClass="ddl req">
                                                        <asp:ListItem Text="Please select a province" Selected="True" Value="00" />
                                                    </asp:DropDownList>

                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="dropDownProvince" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />

                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblZone" class="heading_black_thin">Zone</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="dropDownZone" runat="server" CssClass="ddl req">
                                                        <asp:ListItem Text="Please select a zone" Selected="True" Value="00" />
                                                    </asp:DropDownList>

                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="dropDownZone" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />


                                                </td>
                                            </tr>


                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblFullName" class="heading_black_thin">Full Name</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtFullName" runat="server" CssClass="req" Width="190px" AutoPostBack="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="txtFullName" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" FilterMode="ValidChars" TargetControlID="txtFullName" ValidChars=" ',." FilterType="LowercaseLetters,UppercaseLetters,Custom" runat="server"></cc1:FilteredTextBoxExtender>


                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblShortName" class="heading_black_thin">Short Name</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtShortName" runat="server" CssClass="req" Width="190px" AutoPostBack="false" MaxLength="2"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="txtShortName" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" FilterMode="ValidChars" TargetControlID="txtShortName" ValidChars=" ',." FilterType="LowercaseLetters,UppercaseLetters,Custom" runat="server"></cc1:FilteredTextBoxExtender>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblStation" class="heading_black_thin">Station ID</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtstation" runat="server" CssClass="req" Width="190px" AutoPostBack="false" MaxLength="5"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="txtstation" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" FilterMode="ValidChars" TargetControlID="txtstation" FilterType="Numbers" runat="server"></cc1:FilteredTextBoxExtender>

                                                </td>
                                            </tr>
                                              <tr>
                                                <td class="fCaption">
                                                    <span id="lblBranchID" class="heading_black_thin">Branch ID</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtBranch" runat="server" CssClass="req" Width="190px" AutoPostBack="false" MaxLength="5"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="txtBranch" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" FilterMode="ValidChars" TargetControlID="txtBranch" FilterType="Numbers" runat="server"></cc1:FilteredTextBoxExtender>

                                                </td>
                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Extra Fixed Days</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtExtraFixedDays" Enabled="false" runat="server" CssClass="req" Width="190px" AutoPostBack="false" MaxLength="5"></asp:TextBox>
                                                    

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
