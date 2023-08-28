<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" CodeFile="CodDetails.aspx.cs" Inherits="Reports_CodDetails" %>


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
                                             <tr>
                                                <td class="fCaption" width="100">
                                                    <span ID="spanZone" runat="server" class="heading_black_thin">Zone</span>
                                                </td>
                                                <td>

                                                  <asp:DropDownList ID="ddlZone" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                     <cc1:CascadingDropDown ID="cddDdlZone" runat="server" Category="Zone" EmptyText="No Zone Found" LoadingText="Loading Zones" PromptText="All Zones" SelectedValue="00" ServiceMethod="GetZones" TargetControlID="ddlZone" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>

                                                </td>

                                                    
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" runat="server" class="heading_black_thin">City</span>
                                                </td>
                                                <td>

                                                      <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>

                                                     <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="All Cities" LoadingText="Loading Cities" ParentControlID="ddlZone" PromptText="All Cities" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" ></cc1:CascadingDropDown>
                                                  
                                                    <asp:RequiredFieldValidator ID="rfvCity" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="ddlCity" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="00">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                              

  
                                              
                                             

                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span id="lblYear" class="heading_black_thin">Year</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="ddl"  AutoPostBack="true" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                              <tr>
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">Month</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
<%--                                             <tr>
                                                <td class="fCaption">
                                                    <span id="lblvouchermode" class="heading_black_thin">Report Type</span>
                                                </td>
                                                <td>
                                                     <asp:RadioButton ID="rdOther" runat="server" AutoPostBack="true" Text="Other" OnCheckedChanged="rdOther_CheckedChanged" Checked="true" GroupName="type" />
                                                    <asp:RadioButton ID="rdMonthWise" runat="server" AutoPostBack="true" GroupName="type" Text="Month Wise"  OnCheckedChanged="rdMonthWise_CheckedChanged" />
                                                   
                                                </td>
                                            </tr>--%>

                                           

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Export Report"  ValidationGroup="vg" style="height: 26px" OnClick="btnUpload_Click" />
                                   <%-- <asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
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

