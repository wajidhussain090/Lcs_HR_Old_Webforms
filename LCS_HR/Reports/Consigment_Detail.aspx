<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Consigment_Detail.aspx.cs" Inherits="Reports_Consigment_Detail" EnableEventValidation="false" %>


<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnUpload" />
        </Triggers>
        <ContentTemplate>
            <div class="content_fullwidth">
                <div id="pnlmessage" runat="server">
                </div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container">
                    <table id="Table1" runat="server" class="shadow backimage Maintabel">

                        <tr>

                            <td style="vertical-align: baseline;">
                                <fieldset>
                                    <legend>Filters</legend>
                                    <table width="40%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="50%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                           <%-- <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Zone</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlZone" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                     <cc1:CascadingDropDown ID="cddDdlZone" runat="server" Category="Zone" EmptyText="No Zone Found" LoadingText="Loading Zones" PromptText="All Zones" SelectedValue="00" ServiceMethod="GetZones" TargetControlID="ddlZone" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>
                                                </td>
                                            </tr>--%>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">City</span>
                                                </td>
                                                <td colspan="2">

                                                  <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                     <cc1:CascadingDropDown ID="CascadingDropDown1" runat="server" Category="City" EmptyText="Please Select" LoadingText="Loading Cities"  PromptText="Please Select" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" ></cc1:CascadingDropDown>
                                                </td>

                                            </tr>
                                          
                                                 <tr id="rowRoute" runat="server" visible="false">
                                              <td class="fCaption">
                                                    <span id="lblRoute" runat="server" class="heading_black_thin">Route Code</span>
                                                </td>
                                                <td colspan="2">
                                                     <asp:TextBox  ID="txtRouteCode" MaxLength="5"  Width="260px" runat="server" CssClass="req" OnTextChanged="txtRouteCode_TextChanged" ></asp:TextBox>
                                                  
                                                </td>
                                          </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblYear" class="heading_black_thin">Year</span>
                                                </td>

                                                <td colspan="2">

                                                   <asp:DropDownList ID="ddlYear" runat="server" CssClass="ddl req" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true">
                                                     </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">Month</span>
                                                </td>

                                                <td colspan="2">

                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl" Width="180px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                         
                                            <div runat="server" id="detailonly" visible="false">
                                         
                                         
                                            </div>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblExport" class="heading_black_thin">Export Format</span>
                                                </td>
                                                <td colspan="2">
                                                    <asp:DropDownList ID="ddlExport" runat="server" CssClass="ddl" Width="180px">
                                                        <asp:ListItem Text="Excel" Value="1" />
                                            
                                                    </asp:DropDownList>

                                                </td>

                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <label id="note" runat="server">NOTE: This report is print on Legal Page</label>
                                                </td>

                                            </tr>

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Export Report"  ValidationGroup="vg" OnClick="btnUpload_Click" />
                                    <%--<asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />--%>
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" />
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

