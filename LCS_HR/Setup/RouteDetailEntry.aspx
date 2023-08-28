<%@ Page Title="Routes Detail" Language="C#" AutoEventWireup="true" CodeFile="RouteDetailEntry.aspx.cs" Inherits="RouteDetailEntry" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>


<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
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
                            <td>
                                <fieldset>
                                    <legend>Entry</legend>

                                    <table class="formTable" width="98%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanRouteCode" class="heading_black_thin">Route Code</span>
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtRouteCode" runat="server" Text="" Enabled="true" MaxLength="5" ClientIDMode="Static"></asp:TextBox>[5 digit Courier Code]
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="txtRouteCode" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />

                                                </td>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">City</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="dropDownCity" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                        <asp:ListItem Text="Please select a city" Selected="True" Value="00" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="dropDownCity" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanFromDate" class="heading_black_thin">From Date</span>
                                                </td>
                                                <td colspan="2">

                                                    <asp:TextBox ID="txtFromDate" Width="100px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_FromDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtFromDate">
                                                    </cc1:CalendarExtender>

                                                </td>
                                                <td class="fCaption">
                                                    <span id="spanToDate" class="heading_black_thin">Porter Commission</span>
                                                </td>
                                                <td>
                                                    <asp:CheckBox Text=" " runat="server" ID="chkporter" CssClass="checkbox" Checked="false" AutoPostBack="false"/>
                                                    <%--<asp:TextBox ID="txtToDate" Width="100px" runat="server" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_ToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtToDate">
                                                    </cc1:CalendarExtender>--%>
                                                </td>
                                            </tr>



                                            <tr>

                                                <td class="fCaption">
                                                    <span id="spanDescription" class="heading_black_thin">Description</span>
                                                </td>
                                                <td colspan="2">

                                                    <asp:TextBox ID="txtDescription"  Width="300px" runat="server" CssClass="req" MaxLength="45" />
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtDescription" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>

                                                <td class="fCaption">
                                                    <span id="spanComments" class="heading_black_thin">Comments</span>
                                                </td>
                                                <td>

                                                    <asp:TextBox ID="txtComments" Width="300px" runat="server"  MaxLength="45" />
                                                  
                                                </td>

                                            </tr>

                                        </tbody>
                                    </table>
                                </fieldset>
                            </td>
                        </tr>

                        <tr>
                            <td valign="top" width="100%" style="padding-right: 10px;">


                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="dg1_PageIndexChanging" Width="99%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true" CellPadding="5" CellSpacing="5">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <FooterStyle CssClass="grfooter" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="btndeletrow" runat="server" ToolTip="Delete" ImageUrl="~/images/delete.png" OnClick="btndeletrow_Click" RowIndex='<%# Container.DisplayIndex %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Area Name" SortExpression="AreaName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAreaName" runat="server" Text='<%#Eval("AreaName") %>' Visible="TRUE" Width="150px"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtAreaName" MaxLength="45" runat="server" Width="150px" ClientIDMode="Static"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Address Type" SortExpression="address_type" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lbladdresstype" runat="server" Text='<%#Eval("address_type") %>' Visible="TRUE" Width="150px"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <%--<asp:TextBox ID="txtFromBlock" MaxLength="45" runat="server" Width="100px" ClientIDMode="Static"></asp:TextBox>--%>
                                                <asp:DropDownList ID="ddladdresstype" runat="server" Width="150px" ClientIDMode="Static" CssClass="ddl req">
                                                    <asp:ListItem Text="Block" Value="Block" />
                                                    <asp:ListItem Text="Street" Value="Street" />
                                                    <asp:ListItem Text="Mohalla" Value="Mohalla" />
                                                </asp:DropDownList>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Description" SortExpression="description" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lbldescription" runat="server" Text='<%#Eval("description") %>' Width="500px"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtdescription" MaxLength="100" runat="server" Width="500px"  AutoPostBack="false" ClientIDMode="Static"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Postal Code" SortExpression="PostalCode" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPostalCode" runat="server" Text='<%#Eval("PostalCode") %>' Visible="TRUE" Width="100px"></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtPostalCode" MaxLength="20" runat ="server" Width="100px" ClientIDMode="Static"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Comments" SortExpression="Comments" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGridComments" runat="server" Text='<%#Eval("Comments") %>' Width="190px" ></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtGridComments" runat="server" MaxLength="45" Width="190px" ClientIDMode="Static" AutoPostBack="true" onblur="javascript:setTimeout('__doPostBack(\'txtGridComments\',\'\')', 30)"></asp:TextBox>

                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>



                            </td>

                        </tr>

                        <tr>
                            <td>

                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="Editmode" Value="0" runat="server" />
                                    <asp:Button ID="btnsave" runat="server" Text="Save" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Update" OnClick="btnupdate_Click" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClick="btndelete_Click" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                    <asp:Button ID="btnback" runat="server" Text="Back" Enabled="true" OnClick="btnback_Click" />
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
