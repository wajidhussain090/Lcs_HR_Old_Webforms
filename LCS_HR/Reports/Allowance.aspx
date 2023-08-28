<%@ Page Title="AllowanceAndDeduction Report" Language="C#" AutoEventWireup="true" CodeFile="Allowance.aspx.cs" Inherits="Allowance" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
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
                                             <tr id="rowZone" runat="server">
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Zone</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlZone" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                     <cc1:CascadingDropDown ID="cddDdlZone" runat="server" Category="Zone" EmptyText="No Zone Found" LoadingText="Loading Zones" PromptText="All Zones" SelectedValue="00" ServiceMethod="GetZones" TargetControlID="ddlZone" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">City</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req" AutoPostBack="false"> </asp:DropDownList>
                                                    <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="All Cities" LoadingText="Loading Cities" ParentControlID="ddlZone" PromptText="All Cities" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" ></cc1:CascadingDropDown>
                                                </td>
                                            </tr>
                                            <tr>
                                                 <td class="fCaption">
                                                    <span id="span4" runat="server" class="heading_black_thin">Division</span>
                                                </td>
                                                <td>
                                                     <asp:DropDownList ID="ddlDivision" runat="server" CssClass="ddl" AutoPostBack="true" OnSelectedIndexChanged="ddlDivision_SelectedIndexChanged"></asp:DropDownList>
                                                </td>
                                            </tr>

                                             <tr>
                                                 <td class="fCaption">
                                                    <span id="span3" runat="server" class="heading_black_thin">Department</span>
                                                </td>
                                                <td>
                                                     <asp:DropDownList ID="ddlPDept" runat="server" CssClass="ddl" AutoPostBack="true" OnSelectedIndexChanged="ddlPDept_SelectedIndexChanged"></asp:DropDownList>
                                                </td>
                                            </tr>

                                             <tr id="rowDept" runat="server">
                                                <td class="fCaption">
                                                    <span id="span2" runat="server" class="heading_black_thin">Sub Department</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl"></asp:DropDownList>
                                                   
                                                 <%--   <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="ddlCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>  --%>
                                                </td>
                                            </tr>
                                    
                                              <tr>    

                                                 <td class="fCaption">
                                                    <span id="lblreportDetail" class="heading_black_thin">Report Type</span>
                                                </td>
                                                <td style="width: 266px">    
                                                    <asp:RadioButton ID="Extra" runat="server" AutoPostBack="true" GroupName="b" Text="Extra" checked="true" OnCheckedChanged="Extra_CheckedChanged" />
                                                    <asp:RadioButton ID="ExtraDayHours" runat="server" AutoPostBack="true" Text="Extra Hours & Day"  GroupName="b" OnCheckedChanged="ExtraDayHours_CheckedChanged"  />
                                               
                                                   </td>
                                             

                                            </tr>
                                             <tr >
                                                <td class="fCaption">
                                                    <span id="span1" runat="server" class="heading_black_thin">Extra Type</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlExtraType" runat="server" CssClass="ddl req">
                                                       <%-- <asp:ListItem Text="All" Value="0" Selected="True" />
                                                        <asp:ListItem Text="Day" Value="D"  />
                                                        <asp:ListItem Text="Hour" Value="H" />
                                                        <asp:ListItem Text="Fuel" Value="F" />
                                                        <asp:ListItem Text="Amount" Value="A" />--%>

                                                    </asp:DropDownList>
                                                   
                                                </td>
                                            </tr>
                                              <tr>
                                                <td class="fCaption">
                                                    <span id="lblYear" class="heading_black_thin">Year</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlYear" Width="180px" runat="server" CssClass="ddl" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">Month</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl" Width="180px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblExport" class="heading_black_thin">Export Format</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlExport" runat="server" CssClass="ddl">
                                                      
                                                        <asp:ListItem Text="Excel" Selected="True"  Value="1" />
                                                          <asp:ListItem Text="PDF" Value="0" />
                                                        
                                                    </asp:DropDownList>

                                                </td>

                                            </tr>

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Export Report" OnClick="btnsave_Click" ValidationGroup="vg" />
                                   <%-- <asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />--%>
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
