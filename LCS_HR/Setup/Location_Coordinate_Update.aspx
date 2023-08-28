<%@ Page Title="Coordinate Update" Language="C#" AutoEventWireup="true" CodeFile="Location_Coordinate_Update.aspx.cs" Inherits="Location_Coordinate_Update"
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
                                    Width="100%" ShowHeader="true" CssClass="tablesorter">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Location ID" SortExpression="LocationID" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lblLocationID" runat="server" Text='<%#Eval("LocationID") %>' Visible="TRUE" OnClick="lnkCode_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Location Name" SortExpression="LocationName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLocationName" runat="server" Text='<%#Eval("LocationName") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Zone Name" SortExpression="ZoneName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lnkZoneName" runat="server" Text='<%#Eval("ZoneName") %>' Visible="TRUE"></asp:Label>
                                                <asp:Label ID="lblZCode" runat="server" Text='<%#Eval("ZCode") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="City Name" SortExpression="CityName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCityName" runat="server" Text='<%#Eval("CityName") %>' Visible="TRUE"></asp:Label>
                                                <asp:Label ID="lblCityCode" runat="server" Text='<%#Eval("CityCode") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Longitude" SortExpression="LONGITUDE" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLONGITUDE" runat="server" Text='<%#Eval("Longitude") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Latitude" SortExpression="LATITUDE" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblLATITUDE" runat="server" Text='<%#Eval("Latitude") %>' Visible="TRUE"></asp:Label>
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
                                                <td class="fCaption">
                                                    <span id="lblZone" class="heading_black_thin">Zone</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="dropDownZone" runat="server" CssClass="ddl req" >
                                                        <asp:ListItem Text="Please select a zone" Selected="True" Value="00" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="dropDownZone" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">City</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req" AutoPostBack="false" >
                                                    </asp:DropDownList>
                                                    <cc1:CascadingDropDown ID="CascadingDropDown1" runat="server" Category="City" EmptyText="Select City" LoadingText="Loading Cities" ParentControlID="dropDownZone" PromptText="Select City" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlCity" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanLocation" class="heading_black_thin">Location</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddl_location" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                    <cc1:CascadingDropDown ID="CascadingDropDown2" runat="server" Category="Location" EmptyText="Select Location" LoadingText="Loading Locations" ParentControlID="ddlCity" PromptText="Select Location" SelectedValue="00" ServiceMethod="GetLocations" TargetControlID="ddl_location" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddl_location" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lbl_longitude" class="heading_black_thin">Logitude :</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txt_Logitude" runat="server" CssClass="req" Width="190px" AutoPostBack="false" MaxLength="15"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="txt_Logitude" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" FilterMode="ValidChars" TargetControlID="txt_Logitude" FilterType="Numbers, Custom" ValidChars="." runat="server"></cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lbl_latitude" class="heading_black_thin">Latitude :</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txt_latitude" runat="server" CssClass="req" Width="190px" AutoPostBack="false" MaxLength="15"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="txt_latitude" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" FilterMode="ValidChars" TargetControlID="txt_latitude" FilterType="Numbers, Custom" ValidChars="." runat="server"></cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <%--<asp:Button ID="btnsave" runat="server" Text="Save" OnClick="btnsave_Click" ValidationGroup="vg" />--%>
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
