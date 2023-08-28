<%@ Page Title="Error Logs" Language="C#" AutoEventWireup="true" CodeFile="ErrorLogs.aspx.cs" Inherits="ErrorLogs" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">


    <script type="text/javascript">

        (function (global, undefined) {
            var demo = {};

            function setCustomPosition(sender, args) {
                sender.moveTo(sender.get_left(), 280);
            }

            function showDialogInitially() {
                var wnd = getModalWindow();
            }


            function getModalWindow() { return $find(demo.modalWindowID); }

            global.$modalWindowDemo = demo;
            //global.togglePopupModality = togglePopupModality;
            global.setCustomPosition = setCustomPosition;
        })(window);
    </script>
    <script type="text/javascript">

        function openWinContentTemplate(e) {
            $find("<%=modalPopup.ClientID %>").show();
        }
        function HidePopUp() {

            var window = $find("<%=modalPopup.ClientID %>");
            window.close();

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
                            <td>
                                <div id="ctl00_sgpane" class="searchDIV">

                                    <div style="border-bottom: 0px solid #d5d5d5; width: 100%">
                                        <table width="750" border="0" cellpadding="0" cellspacing="0">
                                            <tbody>
                                                <tr>

                                                    <td>
                                                        <span id="ctl00_lblST" class="heading_black_thin">Search</span>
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
                                                <tr>
                                                    <td>
                                                        <span class="heading_black_thin">User</span>
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlUsers" runat="server" CssClass="ddl" OnSelectedIndexChanged="ddlUsers_SelectedIndexChanged" AutoPostBack="true">
                                                        </asp:DropDownList>
                                                        <asp:Button Text="Reset Page" runat="server" ID="btnReset" OnClick="btnReset_Click" />
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>

                                </div>
                            </td>
                        </tr>


                        <tr>
                            <td valign="top" width="100" style="padding-right: 10px;">


                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="dg1_PageIndexChanging" AllowPaging="true" PageSize="16"
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Log ID" SortExpression="ErrorID" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <%--<asp:LinkButton ID="lnkglid" runat="server" Text='<%#Eval("ErrorID") %>' OnClick="lid_Click" OnClientClick="openWinContentTemplate" ></asp:LinkButton>--%>

                                                <telerik:RadButton ID="btnShowPopUp" runat="server" ButtonType="SkinnedButton" Text='<%#Eval("ErrorID") %>' AutoPostBack="true" OnClick="btnShowPopUp_Click">
                                                    <%--rbAdd,.rbRemove,.rbOk,.rbCancel,.rbPrevious,.rbNext,.rbSave,.rbConfig,.rbRefresh,.rbEdit --%>
                                                    <Icon PrimaryIconCssClass="rbRefresh" PrimaryIconLeft="2" PrimaryIconTop="2" PrimaryIconBottom="2" PrimaryIconRight="2"></Icon>
                                                </telerik:RadButton>


                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="LogDateTime" SortExpression="LogDateTime" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="txtLogDateTime" runat="server" Text='<%#Eval("LogDateTime") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Message" SortExpression="Message" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="txtMessage" runat="server" Text='<%#Eval("Message") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="UserIP" SortExpression="UserIP" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="txtUserIP" runat="server" Text='<%#Eval("UserIP") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="UserName" SortExpression="UserName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="txtUserName" runat="server" Text='<%#Eval("UserName") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>

                            </td>

                        </tr>
                    </table>

                    <telerik:RadWindow RenderMode="Lightweight" ID="modalPopup" runat="server" Width="800px" Height="600px" Modal="true" OffsetElementID="main"
                        Style="z-index: 100;" DestroyOnClose="True" MinWidth="200px">
                        <ContentTemplate>

                            <p style="text-align: center;">

                                <table runat="server">
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtCategoryID" ClientIDMode="Static" Enabled="false" runat="server" CssClass="req" Width="800px" Height="600px" TextMode="MultiLine"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                                <div class="buttonWrapper">
                                    <telerik:RadButton ID="btnClose" runat="server" Text="Close"
                                        ButtonType="StandardButton" OnClientClicked="HidePopUp" AutoPostBack="false">
                                    </telerik:RadButton>
                                </div>
                                <p>
                                </p>
                            </p>
                        </ContentTemplate>
                        <Shortcuts>
                            <telerik:WindowShortcut CommandName="Close" Shortcut="Esc" />
                        </Shortcuts>
                    </telerik:RadWindow>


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
