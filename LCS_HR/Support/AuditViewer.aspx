<%@ Page Title="Audit Trail Viewer" Language="C#" AutoEventWireup="true" CodeFile="AuditViewer.aspx.cs" Inherits="AuditViewer" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">

    <style type="text/css">
        .Grid {
            background-color: #fff;
            margin: 5px 0 10px 0;
            border: solid 1px #525252;
            border-collapse: collapse;
            font-family: Calibri;
            color: #474747;
        }
            .Grid td {
                padding: 2px;
                border: solid 1px #c1c1c1;
            }
            .Grid th {
                padding: 4px 2px;
                color: #fff;
                background: #363670 url(Images/grid-header.png) repeat-x top;
                border-left: solid 1px #525252;
                font-size: 0.9em;
            }
            .Grid .alt {
                background: #fcfcfc url(Images/grid-alt.png) repeat-x top;
            }
            .Grid .pgr {
                background: #363670 url(Images/grid-pgr.png) repeat-x top;
            }
                .Grid .pgr table {
                    margin: 3px 0;
                }
                .Grid .pgr td {
                    border-width: 0;
                    padding: 0 6px;
                    border-left: solid 1px #666;
                    font-weight: bold;
                    color: #fff;
                    line-height: 12px;
                }
                .Grid .pgr a {
                    color: Gray;
                    text-decoration: none;
                }
                    .Grid .pgr a:hover {
                        color: #000;
                        text-decoration: none;
                    }
    </style>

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

<asp:Content ID="bodyContent" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="uPanelMain" runat="server">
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
                                        <table width="750px" border="0" cellpadding="0" cellspacing="0">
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
                                                            <asp:ListItem>Customer Query</asp:ListItem>
                                                        </asp:DropDownList>

                                                    </td>
                                                    <td>
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" Enabled="true" OnClick="btnSearch_click" />
                                                        <asp:Button ID="btnClearSearch" runat="server" Text="Clear Search" Enabled="true" OnClick="btnClearSearch_Click" />
                                                    </td>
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
                            <td valign="top" width="100%" style="padding-right: 10px;">

                                <fieldset>
                                    <legend>Audit Logs</legend>
                                    <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false"
                                        Width="99%" ShowHeader="true" ShowHeaderWhenEmpty="true"
                                        OnPageIndexChanging="dg1_PageIndexChanging"
                                        AllowPaging="true" PageSize="10"
                                        ShowFooter="true" CellPadding="5" CellSpacing="5">
                                        <HeaderStyle CssClass="listerheader" />
                                        <RowStyle CssClass="gridRow" />
                                        <AlternatingRowStyle CssClass="altrow" />
                                        <FooterStyle CssClass="grfooter" />
                                        <PagerStyle CssClass="gridfooter" />
                                        <Columns>

                                            <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="TableName" SortExpression="TableName" HeaderStyle-HorizontalAlign="Left"
                                                FooterStyle-HorizontalAlign="left">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lblTableName" runat="server" Text='<%#Eval("TableName") %>' Visible="TRUE" OnClick="lblTableName_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Date" SortExpression="Date" HeaderStyle-HorizontalAlign="Left"
                                                FooterStyle-HorizontalAlign="left">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDate" runat="server" Text='<%#Eval("Date") %>' Visible="TRUE"></asp:Label>
                                                </ItemTemplate>

                                            </asp:TemplateField>

                                            <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="OptType" SortExpression="OptType" HeaderStyle-HorizontalAlign="Left"
                                                FooterStyle-HorizontalAlign="left">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblOptType" runat="server" Text='<%#GetOpInfo(Eval("OptType")) %>' Visible="TRUE"></asp:Label>
                                                </ItemTemplate>

                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="TblPk" SortExpression="TblPk" HeaderStyle-HorizontalAlign="Left"
                                                FooterStyle-HorizontalAlign="left">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTblPk" runat="server" Text='<%#Eval("TblPk") %>' Visible="TRUE"></asp:Label>
                                                </ItemTemplate>

                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="UserID" SortExpression="UserID" HeaderStyle-HorizontalAlign="Left"
                                                FooterStyle-HorizontalAlign="left">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUserID" runat="server" Text='<%#Eval("UserID") %>' Visible="TRUE"></asp:Label>
                                                </ItemTemplate>

                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="UserName" SortExpression="UserName" HeaderStyle-HorizontalAlign="Left"
                                                FooterStyle-HorizontalAlign="left">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUserName" runat="server" Text='<%#Eval("UserName") %>'></asp:Label>
                                                </ItemTemplate>

                                            </asp:TemplateField>
                                            <%-- <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:Button ID="btnGetQuery" Text='<%#Eval("OptType").ToString()=="U"?"Update":"Insert" %>' OnClick="btnGetQuery_Click" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <%--<asp:LinkButton ID="lnkglid" runat="server" Text='<%#Eval("ErrorID") %>' OnClick="lid_Click" OnClientClick="openWinContentTemplate" ></asp:LinkButton>--%>

                                                    <telerik:RadButton ID="btnShowPopUp" runat="server" ButtonType="SkinnedButton" Text='<%#Eval("OptType").ToString()=="U"?"Get Update Query ":"Get Insert Query" %>' AutoPostBack="true" OnClick="btnShowPopUp_Click">
                                                        <%--rbAdd,.rbRemove,.rbOk,.rbCancel,.rbPrevious,.rbNext,.rbSave,.rbConfig,.rbRefresh,.rbEdit --%>
                                                        <Icon PrimaryIconCssClass="rbRefresh" PrimaryIconLeft="2" PrimaryIconTop="2" PrimaryIconBottom="2" PrimaryIconRight="2"></Icon>
                                                    </telerik:RadButton>


                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>

                                </fieldset>

                            </td>

                        </tr>



                        <tr>
                            <td valign="top" width="100%" style="padding-right: 10px;">

                                <fieldset>
                                    <legend>Logs Detail</legend>
                                    <asp:GridView ID="dgWareHouses" runat="server" Width="99%"
                                        ShowHeaderWhenEmpty="True"
                                        ShowFooter="True" CellPadding="4" CellSpacing="2"
                                        CssClass="Grid"
                                        AlternatingRowStyle-CssClass="alt"
                                        PagerStyle-CssClass="pgr" />




                                </fieldset>


                            </td>

                        </tr>



                        <tr>
                            <td>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="Editmode" Value="0" runat="server" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                </div>
                            </td>
                        </tr>
                    </table>

                    <telerik:RadWindow RenderMode="Lightweight" ID="modalPopup" runat="server" Width="800px" Height="600px" Modal="true" OffsetElementID="main"
                        Style="z-index: 100;" DestroyOnClose="True" MinWidth="200px" >
                        <ContentTemplate>

                            <p style="text-align: center;">

                                <table runat="server">
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtCategoryID" ClientIDMode="Static" ReadOnly="true" runat="server" CssClass="req" Width="800px" Height="600px" TextMode="MultiLine"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                                <div >
                                    <telerik:RadButton ID="btnClose" runat="server" Text="Close"
                                        ButtonType="StandardButton" OnClientClicked="HidePopUp" AutoPostBack="false">
                                    </telerik:RadButton>
                                </div>
                                
                            </p>
                        </ContentTemplate>
                        <Shortcuts>
                            <telerik:WindowShortcut CommandName="Close" Shortcut="Esc" />
                        </Shortcuts>
                        
                    </telerik:RadWindow>

                    <asp:UpdateProgress runat="server" ID="PageUpdateProgress" DisplayAfter="0" DynamicLayout="true"
                        AssociatedUpdatePanelID="uPanelMain">
                        <ProgressTemplate>
                            <div class="bgTran"></div>
                            <div class="Loading"></div>
                        </ProgressTemplate>

                    </asp:UpdateProgress>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
