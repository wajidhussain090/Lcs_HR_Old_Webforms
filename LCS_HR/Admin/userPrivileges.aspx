<%@ Page Title="User Privileges" Language="C#" AutoEventWireup="true" CodeFile="userPrivileges.aspx.cs" Inherits="userPrivileges" MasterPageFile="~/Admin/adminMaster.master" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        label {
            color: #FFFFFF !important;
        }

    </style>
    <script type="text/javascript">
        function pageLoad() {

            var totalCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxView']:checkbox").size();
            var checkedCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxView']:checkbox:checked").size();
            if (totalCheckboxes == checkedCheckboxes && totalCheckboxes > 0 && checkedCheckboxes > 0) {

                $('#chkHeaderView').prop('checked', totalCheckboxes == checkedCheckboxes);
            }


            $("#<%=dg1.ClientID%> input[id*='checkBoxView']:checkbox").click(function () {

                var totalCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxView']:checkbox").size();
                var checkedCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxView']:checkbox:checked").size();
                $('#chkHeaderView').prop('checked', totalCheckboxes == checkedCheckboxes);
            });
            $('#chkHeaderView').click(function () {
                $("#<%=dg1.ClientID%> input[id*='checkBoxView']:checkbox").prop('checked', $(this).is(':checked'));
            });



            var totalCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxInsert']:checkbox").size();
            var checkedCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxInsert']:checkbox:checked").size();
            if (totalCheckboxes == checkedCheckboxes && totalCheckboxes > 0 && checkedCheckboxes > 0) {
                $('#chkHeaderInsert').prop('checked', totalCheckboxes == checkedCheckboxes);
            }

            $("#<%=dg1.ClientID%> input[id*='checkBoxInsert']:checkbox").click(function () {

                var totalCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxInsert']:checkbox").size();
                var checkedCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxInsert']:checkbox:checked").size();
                $('#chkHeaderInsert').prop('checked', totalCheckboxes == checkedCheckboxes);
            });
            $('#chkHeaderInsert').click(function () {
                $("#<%=dg1.ClientID%> input[id*='checkBoxInsert']:checkbox").prop('checked', $(this).is(':checked'));
            });


            var totalCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxUpdate']:checkbox").size();
            var checkedCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxUpdate']:checkbox:checked").size();
            if (totalCheckboxes == checkedCheckboxes && totalCheckboxes > 0 && checkedCheckboxes > 0) {
                $('#chkHeaderUpdate').prop('checked', totalCheckboxes == checkedCheckboxes);
            }

            $("#<%=dg1.ClientID%> input[id*='checkBoxUpdate']:checkbox").click(function () {

                var totalCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxUpdate']:checkbox").size();
                var checkedCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxUpdate']:checkbox:checked").size();
                $('#chkHeaderUpdate').prop('checked', totalCheckboxes == checkedCheckboxes);
            });
            $('#chkHeaderUpdate').click(function () {
                $("#<%=dg1.ClientID%> input[id*='checkBoxUpdate']:checkbox").prop('checked', $(this).is(':checked'));
            });


            var totalCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxDelete']:checkbox").size();
            var checkedCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxDelete']:checkbox:checked").size();
            if (totalCheckboxes == checkedCheckboxes && totalCheckboxes > 0 && checkedCheckboxes > 0) {

                $('#chkHeaderDelete').prop('checked', totalCheckboxes == checkedCheckboxes);
            }
            $("#<%=dg1.ClientID%> input[id*='checkBoxDelete']:checkbox").click(function () {

                var totalCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxDelete']:checkbox").size();
                var checkedCheckboxes = $("#<%=dg1.ClientID%> input[id*='checkBoxDelete']:checkbox:checked").size();
                $('#chkHeaderDelete').prop('checked', totalCheckboxes == checkedCheckboxes);
            });
            $('#chkHeaderDelete').click(function () {
                $("#<%=dg1.ClientID%> input[id*='checkBoxDelete']:checkbox").prop('checked', $(this).is(':checked'));
            });

        }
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
                            <td style="vertical-align: baseline; padding-right: 10px;">
                                <fieldset>
                                    <legend>Entry</legend>

                                    <table class="formTable" width="98%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblUserRole" class="heading_black_thin">User Role</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlUserRole" runat="server" CssClass="ddl" Width="190px" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ControlToValidate="ddlUserRole" ErrorMessage="Required" runat="server" InitialValue="00" ValidationGroup="vg" SetFocusOnError="true" CssClass="rfv" />


                                                </td>
                                            </tr>

                                        </tbody>
                                    </table>


                                </fieldset>

                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnShow" runat="server" Text="Show" Enabled="true" OnClick="btnShow_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnsave" runat="server" Text="Update" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" Enabled="false" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                </div>



                            </td>
                            <td valign="top" width="70%">
                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="hfPrivID" runat="server" Text='<%#Eval("privilegesID") %>' />
                                                <asp:Label ID="hfShouldInsert" runat="server" Text='<%#Eval("ShouldInsert") %>' />
                                                <asp:Label ID="hfMenuId" runat="server" Text='<%#Eval("menuid") %>' />
                                                <asp:Label ID="hfSubMenuID" runat="server" Text='<%#Eval("SubMenuID") %>' />
                                                <asp:Label ID="hfSubmenudetID" runat="server" Text='<%#Eval("SubmenudetID") %>' />
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Menu Location" SortExpression="menuLocation" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMenuLocation" runat="server" Text='<%#Eval("menuLocation") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Form Name" SortExpression="Description" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFormName" runat="server" Text='<%#Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="View" SortExpression="can_View" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkHeaderView" ClientIDMode="Static" Text="View" runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkBoxView" Text=" " runat="server" Checked='<%#Eval("can_View").Equals("1") %>' />

                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Insert" SortExpression="can_Insert" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkHeaderInsert" ClientIDMode="Static" Text="Insert" runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkBoxInsert" Text=" " runat="server" Checked='<%#Eval("can_Insert").Equals("1")  %>' />

                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Update" SortExpression="can_Update" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkHeaderUpdate" ClientIDMode="Static" Text="Update" runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkBoxUpdate" Text=" " runat="server" Checked='<%#Eval("can_Update").Equals("1")  %>' />

                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Delete" SortExpression="can_Delete" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkHeaderDelete" ClientIDMode="Static" Text="Delete" runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="checkBoxDelete" Text=" " AutoPostBack="false" runat="server" Checked='<%#Eval("can_Delete").Equals("1")  %>' />

                                            </ItemTemplate>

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

