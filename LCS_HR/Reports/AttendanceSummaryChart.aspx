<%@ Page Title="Attendance Summary Chart Report" Language="C#" AutoEventWireup="true" CodeFile="AttendanceSummaryChart.aspx.cs" Inherits="AttendanceSummaryChart" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" EnableViewState="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .wrapper_boxed {
            margin: auto;
            width: 1540px !important;
        }
        .site_wrapper {
            width: 1520px !important;
        }

    </style>
</asp:Content>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <Triggers>
      <asp:PostBackTrigger  ControlID="btnUpload"/>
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
                                    <table class="formTable" width="40%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>

                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">City</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="dropDownCity" runat="server" CssClass="ddl req" Width="160px" AutoPostBack="false">                                                        
                                                    </asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:RequiredFieldValidator ID="rfvDdlCity" runat="server" ControlToValidate="dropDownCity" InitialValue="00" Display="Dynamic" ValidationGroup="vg" ErrorMessage="Required" SetFocusOnError="true" CssClass="rfv"> </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanRoutes" class="heading_black_thin">Department</span>
                                                </td>

                                                <td>
                                                    <asp:DropDownList ID="ddlPDept" runat="server" CssClass="ddl" Width="160px" AutoPostBack="true" OnSelectedIndexChanged="ddlPDept_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </td>

                                            </tr>



                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanRoutes" class="heading_black_thin">Sub Department</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl" Width="160px" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                    <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="Select a city" LoadingText="Loading Cities" PromptText="Select a city" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="dropDownCity" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>
                                           <%-- <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="dropDownCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown> --%>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblYear" class="heading_black_thin">Year</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="ddl" Width="160px" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">Month</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl" Width="160px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>



                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblExport" class="heading_black_thin">Format</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlExport" runat="server" CssClass="ddl" Width="160px">
                                                        <asp:ListItem Text="PDF" Selected="True" Value="0" />
                                                        <asp:ListItem Text="Excel" Value="1" />
                                                        <asp:ListItem Text="MsWord" Value="2" />
                                                        <asp:ListItem Text="HTML" Value="3" />
                                                    </asp:DropDownList>

                                                </td>

                                            </tr>
                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:Button ID="btnupdate" runat="server" Text="View Data" Enabled="true" ValidationGroup="vg" Visible="true" OnClick="btnupdate_Click"/>
                                    <asp:Button ID="btnUpload" runat="server" Text="Export Data" OnClick="btnsave_Click" ValidationGroup="vg"/>
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" Visible="false" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                </div>
                            </td>
                        </tr>


                        <tr>
                            <td>
                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" AllowPaging="false" PageSize="12"
                                    Width="1500px" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true" CellPadding="5" CellSpacing="5">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <FooterStyle CssClass="grfooter" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Department" SortExpression="EMP_NO" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" ItemStyle-Width="150px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDepartment" runat="server" Text='<%#Eval("DepartmentName") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>


                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="01" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_01" runat="server" Text='<%#Eval("01")+"/"+Eval("TE_01") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="02" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_02" runat="server" Text='<%#Eval("02")+"/"+Eval("TE_02") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="03" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_03" runat="server" Text='<%#Eval("03")+"/"+Eval("TE_03") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="04" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_04" runat="server" Text='<%#Eval("04")+"/"+Eval("TE_04") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="05" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_05" runat="server" Text='<%#Eval("05")+"/"+Eval("TE_05") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="06" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_06" runat="server" Text='<%#Eval("06")+"/"+Eval("TE_06") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="07" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_07" runat="server" Text='<%#Eval("07")+"/"+Eval("TE_07") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="08" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_08" runat="server" Text='<%#Eval("08")+"/"+Eval("TE_08") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="09" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_09" runat="server" Text='<%#Eval("09")+"/"+Eval("TE_09") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="10" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_10" runat="server" Text='<%#Eval("10")+"/"+Eval("TE_10") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="11" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_11" runat="server" Text='<%#Eval("11")+"/"+Eval("TE_11") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="12" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_12" runat="server" Text='<%#Eval("12")+"/"+Eval("TE_12") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="13" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_13" runat="server" Text='<%#Eval("13")+"/"+Eval("TE_13") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="14" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_14" runat="server" Text='<%#Eval("14")+"/"+Eval("TE_14") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="15" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_15" runat="server" Text='<%#Eval("15")+"/"+Eval("TE_15") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="16" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_16" runat="server" Text='<%#Eval("16")+"/"+Eval("TE_16") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="17" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_17" runat="server" Text='<%#Eval("17")+"/"+Eval("TE_17") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="18" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_18" runat="server" Text='<%#Eval("18")+"/"+Eval("TE_18") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="19" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_19" runat="server" Text='<%#Eval("19")+"/"+Eval("TE_19") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="20" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_20" runat="server" Text='<%#Eval("20")+"/"+Eval("TE_14") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="21" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_21" runat="server" Text='<%#Eval("21")+"/"+Eval("TE_21") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="22" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_22" runat="server" Text='<%#Eval("22")+"/"+Eval("TE_22") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="23" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_23" runat="server" Text='<%#Eval("23")+"/"+Eval("TE_23") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="24" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_24" runat="server" Text='<%#Eval("24")+"/"+Eval("TE_24") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="25" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_25" runat="server" Text='<%#Eval("25")+"/"+Eval("TE_25") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="26" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_26" runat="server" Text='<%#Eval("26")+"/"+Eval("TE_26") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="27" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_27" runat="server" Text='<%#Eval("27")+"/"+Eval("TE_27") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="28" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_28" runat="server" Text='<%#Eval("28")+"/"+Eval("TE_28") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="29" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_29" runat="server" Text='<%#Eval("29")+"/"+Eval("TE_29") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="30" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_30" runat="server" Text='<%#Eval("30")+"/"+Eval("TE_30") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" HeaderText="31" HeaderStyle-HorizontalAlign="Center"
                                            FooterStyle-HorizontalAlign="Center" ItemStyle-Width="20px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbl_31" runat="server" Text='<%#Eval("31")+"/"+Eval("TE_31") %>' Visible="TRUE" CommandArgument='<%#Eval("DeptID")%>' OnCommand="Command_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:Label runat="server" Visible="TRUE"></asp:Label>
                                            </FooterTemplate>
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
