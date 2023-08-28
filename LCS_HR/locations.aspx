<%@ Page Title="Locations" Language="C#" AutoEventWireup="true" CodeFile="locations.aspx.cs" Inherits="locations" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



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
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Location ID" SortExpression="loc_code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkglid" runat="server" Text='<%#Eval("loc_code") %>' OnClick="lid_Click"></asp:LinkButton>


                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Description" SortExpression="DESCR" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="txtgldesc" runat="server" Text='<%#Eval("DESCR") %>' Visible="TRUE"></asp:Label>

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
                                                    <span id="ctl00_cphMainContent_lblTown" class="heading_black_thin">Location ID</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtSubTotal" runat="server" CssClass="req" Text="Auto Generated" Enabled="true"></asp:TextBox>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDesc" class="heading_black_thin">Description</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtTotal" runat="server" CssClass="req" Width="190px" MaxLength="30"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtTotal" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="txtGrandTotal" runat="server" CssClass="req" Width="190px" MaxLength="30"></asp:TextBox>
                                                    <asp:TextBox ID="totalResult" runat="server" CssClass="req" Width="190px" MaxLength="30" AutoPostBack="true" OnTextChanged="tot_TextChanged"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td id="faheem" runat="server" colspan="2" enableviewstate="true"></td>
                                                <asp:TextBox ID="TextBox1" runat="server" CssClass="req" Width="190px" MaxLength="4000" TextMode="MultiLine" Height="300"></asp:TextBox>
                                                <%-- <div id="faheem" runat="server" enableviewstate="true"></div>--%>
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
                        <tr>
                            <td>
                                <telerik:RadHtmlChart runat="server" ID="RadHtmlChart1" Width="897px" Height="491px" Transitions="true">
                                    <ClientEvents OnLoad="OnLoad" OnSeriesClick="OnSeriesClick" 
                OnSeriesHover="OnSeriesHover" OnLegendItemClick="OnLegendItemClick"
                OnLegendItemHover="OnLegendItemHover" />
                                    <PlotArea>
                                        <Series>
                                            <%--<telerik:BarSeries Name="Products" DataFieldY="year1">
                                                <TooltipsAppearance DataFormatString="${0}" />
                                                <LabelsAppearance Visible="false" />
                                            </telerik:BarSeries>
                                            <telerik:BarSeries Name="Products2" DataFieldY="year2">
                                                <TooltipsAppearance DataFormatString="${0}" />
                                                <LabelsAppearance Visible="false" />
                                            </telerik:BarSeries>--%>
                                        </Series>
                                        <XAxis DataLabelsField="FullName">
                                        </XAxis>
                                        <YAxis>
                                            <LabelsAppearance DataFormatString="${0}" />
                                        </YAxis>
                                    </PlotArea>
                                     <ChartTitle Text="Employee Salary Overview">
                                                    <Appearance Align="Center" BackgroundColor="Transparent" Position="Top"></Appearance>
                                                </ChartTitle>
                                                <Legend>
                                                    <Appearance BackgroundColor="Transparent" Position="Bottom" Visible="True"></Appearance>
                                                </Legend>

                                </telerik:RadHtmlChart>
                                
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
                    <script type="text/javascript">
                        (function (global, undefined) {

                            global.OnSeriesClick = function OnSeriesClick(args) {
                                //logEvent("SeriesClick event: A " + args.series.type + " with value <strong>" + args.value + "</strong> has been clicked.");
                                alert("Faheem");
                            }


                        });

                    </script>
                    <script type="text/javascript">

                        function pageLoad() {
                            var searchDiv = $('#<%=faheem.ClientID%>');
                            var sumCol0 = 0;
                            var sumCol1 = 0;
                            var sumRow = 0;
                            var txtBoxesCol0 = searchDiv.find("input[type='text'][id$='Col_0']");
                            var txtBoxesCol1 = searchDiv.find("input[type='text'][id$='Col_1']");
                            var txtBoxesRow = searchDiv.find("input[type='text'][id*='TextBoxRow_0']");

                            txtBoxesRow.each(function (e) {
                                sumRow += TryParseInt($(this).val(), 0);
                                $(this).numeric({ decimalPlaces: 2 });
                                $(this).keyup(DoSumRow);
                            });



                            txtBoxesCol0.each(function (e) {
                                sumCol0 += TryParseInt($(this).val(), 0);
                                $(this).numeric({ decimalPlaces: 2 });
                                $(this).keyup(DoSumCol0);
                            });

                            txtBoxesCol1.each(function (e) {
                                sumCol1 += TryParseInt($(this).val(), 0);
                                $(this).numeric({ decimalPlaces: 2 });
                                $(this).keyup(DoSumCol1);
                                //this.style.visibility = 'hidden';
                            });
                            $('#<%=txtTotal.ClientID%>').val(sumCol0);
                            $('#<%=txtSubTotal.ClientID%>').val(sumCol1);

                            var grandTotal = TryParseInt($('#<%=txtTotal.ClientID%>').val(), 0) + TryParseInt($('#<%=txtSubTotal.ClientID%>').val(), 0);
                            $('#<%=txtGrandTotal.ClientID%>').val(grandTotal)






                        }



                        function DoSumRow() {
                            var searchDiv = $('#<%=faheem.ClientID%>');
                            var textBox1 = searchDiv.find("input[type='text'][id^='TextBoxRow_0']");
                            //var textBox2 = searchDiv.find("input[type='text'][id^='TextBoxRow_02']");
                            var textboxes = searchDiv.find("input[type='text'][id*='TextBoxRow_0']");


                            var sum = 0;

                            textBox1.each(function (e) {
                                sum += TryParseInt($(this).val(), 0);
                                $(this).next('[type=text]').val('faheem');

                                //sum += TryParseInt($(this).val(), 0);


                            });
                            //textBox2.each(function (e) {
                            //    sum += TryParseInt($(this).val(), 0) + TryParseInt($(this).next('[type=text]').val(), 0);
                            //    $(this).next().val('abc');
                            //    //sum += TryParseInt($(this).val(), 0);


                            //});

                            alert(sum);
                            textboxes.last().val(sum);



                        }

                        function DoSumCol0() {
                            var searchDiv = $('#<%=faheem.ClientID%>');
                            var textBoxs = searchDiv.find("input[type='text'][id$='Col_0']");

                            var sum = 0;

                            textBoxs.each(function (e) {
                                sum += TryParseInt($(this).val(), 0);

                            });
                            $('#<%=txtTotal.ClientID%>').val(sum);

                            var grandTotal = TryParseInt($('#<%=txtTotal.ClientID%>').val(), 0) + TryParseInt($('#<%=txtSubTotal.ClientID%>').val(), 0);
                            $('#<%=txtGrandTotal.ClientID%>').val(grandTotal)

                        }
                        function DoSumCol1() {
                            var searchDiv = $('#<%=faheem.ClientID%>');
                            var textBoxs = searchDiv.find("input[type='text'][id$='Col_1']");

                            var sum = 0;
                            textBoxs.each(function (e) {


                                sum += TryParseInt($(this).val(), 0);



                            });
                            $('#<%=txtSubTotal.ClientID%>').val(sum);



                            var grandTotal = TryParseInt($('#<%=txtTotal.ClientID%>').val(), 0) + TryParseInt($('#<%=txtSubTotal.ClientID%>').val(), 0);
                            $('#<%=txtGrandTotal.ClientID%>').val(grandTotal)
                        }

                        function TryParseInt(str, defaultValue) {
                            var retValue = defaultValue;
                            if (str !== null) {
                                //if (str.length > 0) {
                                if (!isNaN(str)) {
                                    retValue = parseFloat(str);
                                }
                                //}
                            }
                            return retValue;
                        }
                    </script>
        </ContentTemplate>

    </asp:UpdatePanel>

</asp:Content>
