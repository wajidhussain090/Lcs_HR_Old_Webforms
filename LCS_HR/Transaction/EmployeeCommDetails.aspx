<%@ Page Title="Employee Commission Details" Language="C#" AutoEventWireup="true" CodeFile="EmployeeCommDetails.aspx.cs" Inherits="EmployeeCommDetails" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=dg1.ClientID %>').Scrollable({
                ScrollHeight: $(document).height() / 2,
                IsInUpdatePanel: true
            });
        });


        function pageLoad() {
            $('#<%=txtQuantity.ClientID%>').numeric({ decimalPlaces: 2 });
            $('#<%=txtrate.ClientID%>').numeric({ decimalPlaces: 2 });

            var txtRouteDescription = $('#<%=txtRouteDescription.ClientID%>');
            var txtRouteCode = $('#<%=txtRouteCode.ClientID%>');


            txtRouteDescription.blur(function () {

                var result = txtRouteDescription.val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {
                        $.ajax({
                            url: "../WebServices/GLService.asmx/RouteExists",
                            data: "{ 'description': '" + result[0] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    txtRouteCode.val('');
                                    txtRouteDescription.val('');
                                } else {
                                    txtRouteDescription.val(result[0]);
                                    txtRouteCode.val(result[1]);
                                }
                            }
                        });




                    }
                    else {
                        var description = txtRouteDescription.val();
                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/RouteExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + txtRouteCode.val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        txtRouteCode.val('');
                                        txtRouteDescription.val('');
                                    }
                                }
                            });

                        } else {
                            txtRouteCode.val('');
                            txtRouteDescription.val('');
                        }

                    }

                }
                else {

                    txtRouteCode.val('');
                    txtRouteDescription.val('');

                }
            });

            txtRouteDescription.change(function () {

                var result = txtRouteDescription.val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {
                        $.ajax({
                            url: "../WebServices/GLService.asmx/RouteExists",
                            data: "{ 'description': '" + result[0] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    txtRouteCode.val('');
                                    txtRouteDescription.val('');
                                } else {
                                    txtRouteDescription.val(result[0]);
                                    txtRouteCode.val(result[1]);
                                }
                            }
                        });




                    }
                    else {
                        var description = txtRouteDescription.val();
                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/RouteExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + txtRouteCode.val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        txtRouteCode.val('');
                                        txtRouteDescription.val('');
                                    }
                                }
                            });

                        } else {
                            txtRouteCode.val('');
                            txtRouteDescription.val('');
                        }

                    }

                }
                else {
                    txtRouteCode.val('');
                    txtRouteDescription.val('');

                }
            });
            $(<%=dropDownCity.ClientID%>).change(function () {
                $(<%=txtRouteCode.ClientID%>).val('');
                $(<%=txtRouteDescription.ClientID%>).val('');
            });
        }

    </script>
    <script type="text/javascript">
        function SetContextKey() {
            $find('<%=acetxttxtRouteDescription.ClientID%>').set_contextKey($get("<%=dropDownCity.ClientID %>").value);
        }
    </script>
</asp:Content>
<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <%--        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnShowMsg" EventName="Click" />
        </Triggers>--%>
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
                                        <table width="650" border="0" cellpadding="0" cellspacing="0">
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
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" Enabled="true" OnClick="btnSearch_click" />
                                                    <asp:Button ID="btnClearSearch" runat="server" Text="Clear Search" Enabled="true" OnClick="btnClearSearch_Click" /></td>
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
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Code" SortExpression="code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkgbrid" runat="server" Text='<%#Eval("code") %>' OnClick="bid_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Route" SortExpression="cour_id" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblcourid" runat="server" Text='<%#Eval("cour_id") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee" SortExpression="Name" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("Name") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Date" SortExpression="CommDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCommDate" runat="server" Text='<%#Eval("CommDate") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Type" SortExpression="CommType" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReason" runat="server" Text='<%#Eval("CommType") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Quantity" SortExpression="Quantity" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblQuantity" runat="server" Text='<%#Eval("Quantity") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Rate" SortExpression="rate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrate" runat="server" Text='<%#Eval("rate") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Amount" SortExpression="Amount" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAmount" runat="server" Text='<%#Eval("Amount") %>'></asp:Label>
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
                                                    <span id="ctl00_cphMainContent_lblTown" class="heading_black_thin">Code</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtCode" runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanFromDate" class="heading_black_thin">City</span>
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
                                                    <span id="spanRouteCode" class="heading_black_thin" title="Route Code">Route</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ClientIDMode="Static" ID="txtRouteDescription" runat="server" CssClass="req" Width="270px" MaxLength="45" AutoPostBack="false" onkeyup="SetContextKey()"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="acetxttxtRouteDescription" TargetControlID="txtRouteDescription" ServiceMethod="GetAllRoutes" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false" UseContextKey="true"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="txtwetxttxtRouteDescription" runat="server"
                                                        TargetControlID="txtRouteDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ClientIDMode="Static" ID="txtRouteCode" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvtxtAdCode" ControlToValidate="txtRouteCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" /></td>

                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanDate" class="heading_black_thin">Date</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="ddl req" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl req">
                                                    </asp:DropDownList>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanCommissionDetail" class="heading_black_thin" title="Route Code">Commission Type</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlcommtype" runat="server" CssClass="ddl req">
                                                        <asp:ListItem Value="00">Please Select</asp:ListItem>
                                                        <asp:ListItem Value="L">Local</asp:ListItem>
                                                        <asp:ListItem Value="D">Domestic</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvctype" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="ddlcommtype" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="00">
                                                    </asp:RequiredFieldValidator>

                                                </td>

                                            </tr>



                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanQuantity" class="heading_black_thin">Quantity</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtQuantity" runat="server" Width="270px" MaxLength="20" CssClass="req" AutoPostBack="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="txtQuantity" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanAmount" class="heading_black_thin">Rate</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtrate" runat="server" Width="270px" MaxLength="20" CssClass="req" AutoPostBack="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvtxtAmount" ControlToValidate="txtrate" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanReason" class="heading_black_thin">Reason</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtReason" runat="server" Width="270px" MaxLength="45" AutoPostBack="false"></asp:TextBox>

                                                </td>
                                            </tr>

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="Editmode" Value="0" runat="server" />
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
