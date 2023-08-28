<%@ Page Title="Result Set Exporter" Language="C#" AutoEventWireup="true" CodeFile="ResultSetExporter.aspx.cs" Inherits="ResultSetExporter" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" EnableViewState="true" %>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExport" />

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
                                    <table class="formTable" width="80%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>

                                            <tr>

                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">Query</span>

                                                </td>
                                                <td>
                                                    <asp:TextBox runat="server" TextMode="MultiLine" ID="txtQuery" Width="100%" Height="150px" />
                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanOptions" class="heading_black_thin">Options</span>

                                                </td>
                                                <td>
                                                    <asp:CheckBox ID="cbIncludeHeader" Text="Include Header" runat="server" Checked="true" />
                                                    <asp:CheckBox ID="cbIncludeSummary" Text="Include Summary" runat="server" Checked="true" />
                                                    <asp:CheckBox ID="cbHightlightNegatives" Text="Hightlight Negatives" runat="server" Checked="true" />
                                                    <asp:CheckBox ID="cbFiltering" Text="Filter" runat="server" Checked="false" />

                                                    <asp:CheckBox ID="cbEnableGrouping" Text="Enable Grouping" runat="server" Checked="true" />

                                                    <br />
                                                    <asp:Label Text="Grouping Column Name" runat="server" Width="130px" />
                                                    <asp:TextBox ID="txtGroupingColumnName" Text="" runat="server" Width="150px" />

                                                    <asp:Label Text="Grouping Column Prefix" runat="server" Width="130px" />
                                                    <asp:TextBox ID="txtGroupingColumnPrefix" Text="" runat="server" Width="150px" />
                                                    <br />
                                                    <asp:Label Text="Zoom Level" runat="server" Width="130px" />
                                                    <asp:TextBox ID="txtZoom" Text="100" runat="server" Width="150px" />

                                                    <asp:Label Text="Heading Font Size" runat="server" Width="130px" />
                                                    <asp:TextBox ID="txtHeadingFontSize" Text="16" runat="server" Width="150px" />
                                                    <br />
                                                    <asp:Label Text="Content Font Size" runat="server" Width="130px" />
                                                    <asp:TextBox ID="txtContentFontSize" Text="12" runat="server" Width="150px" />

                                                    <asp:Label Text="DateTime Format" runat="server" Width="130px" />
                                                    <asp:TextBox ID="txtDateTimeFormate" Text="dd-MMM-yyyy HH:mm:ss" runat="server" Width="150px" />

                                                    <br />

                                                    <asp:Label Text="Main Sheet Heading Text" runat="server" Width="130px" />
                                                    <asp:TextBox ID="txtMainSheetHeadingText" runat="server" Width="150px" />

                                                    <asp:Label Text="Main Sheet Name" runat="server" Width="130px" />
                                                    <asp:TextBox ID="txtMainSheetName" runat="server" Width="150px" />
                                                     <br />
                                                    <asp:Label Text="Column Freeze Index" runat="server" Width="130px" />
                                                    <asp:TextBox ID="txtFilterIndex" runat="server" Width="150px" />

                                                    <asp:Label Text="Exporting File Name" runat="server" Width="130px" />
                                                    <asp:TextBox ID="txtExportFileName" runat="server" Width="150px" />
                                                    <br />
                                                    <asp:Label Text="Connection Time" runat="server" Width="130px" />
                                                    <asp:TextBox ID="txtconnectiontime" Text="300" runat="server" Width="150px" />








                                                </td>
                                            </tr>
                                            <tr>

                                                <td class="fCaption" width="100">
                                                    <span id="spanQstr" class="heading_black_thin">ConnectionString</span>

                                                </td>
                                                <td>
                                                    <asp:CheckBox ID="cbConnectionString" Text="Use Following Connection String" runat="server" Checked="false" OnCheckedChanged="cbConnectionString_CheckedChanged" AutoPostBack="true" />

                                                    <asp:TextBox runat="server" TextMode="MultiLine" ID="txtConnectionString"
                                                        Text="Data Source=192.168.0.253;Initial Catalog=lcs_hr;User Id=root;Password=###;convert zero datetime=True"
                                                        Width="100%" Height="150px" Enabled="false" />
                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblExport" class="heading_black_thin">Format</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlExport" runat="server" CssClass="ddl" Width="160px">
                                                        <asp:ListItem Text="Excel" Selected="True" Value="0" />
                                                        <asp:ListItem Text="Zip" Value="1" />

                                                    </asp:DropDownList>

                                                </td>

                                            </tr>
                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:Button ID="btnExport" runat="server" Text="Export Report" OnClick="btnsave_Click" ValidationGroup="vg" CausesValidation="true" />
                                    <asp:Button ID="btnReset" runat="server" Text="Reset" Enabled="true" />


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
    <script type="text/javascript">

        (function (global, undefined) {
            global.OnSeriesClick = function OnSeriesClick(args) {
                var ajaxManager = global.getAjaxManager();
                if (args.dataItem.Department != null || !isNaN(args.dataItem.Department)) {
                    ajaxManager.ajaxRequest('DepartmentWise' + '|' + args.category);
                }
                else if (args.dataItem.CityWise != null || !isNaN(args.dataItem.CityWise)) {
                    ajaxManager.ajaxRequest('CityWise' + '|' + args.category);
                }
            }
        })(window);

    </script>

</asp:Content>
