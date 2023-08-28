<%@ Page Title="Attendance Summary" Language="C#" AutoEventWireup="true" CodeFile="AttendanceSummaryPopUp.aspx.cs" Inherits="AttendanceSummaryPopUp " EnableEventValidation="true" MasterPageFile="~/MasterPage.master" %>



<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function pageLoad() {

            $('.menu_main').hide();
            $('.logoarea').hide();

            $('#<%=tab1BtnUpdate.ClientID%>').click(function () {
                if (confirm("Are you sure you want to close?") == true)
                    window.close();
                else
                    return false;
            });

        };

    </script>

    <style type="text/css">
        .labelstyle {
        }
    </style>

</asp:Content>
<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="tab1BtnSave" />
        </Triggers>
        <ContentTemplate>
            <div class="content_fullwidth">
                <div id="pnlmessage" runat="server">
                </div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container">
                    <table id="tablMainTab" runat="server">
                        <tr>
                            <td>
                                <fieldset>
                                    <legend>Attendance Summary for <%=string.Format("{0}",(new DateTime(int.Parse(Request.QueryString["Date"].Substring(0,4)),int.Parse(Request.QueryString["Date"].Substring(4,2)),int.Parse(Request.QueryString["Date"].Substring(6,2))).ToString("dddd, dd/MM/yyyy"))).ToDQuote() %></legend>
                                    <table width="98%" border="0" cellpadding="0" cellspacing="5" class="shadow backimage Maintabel">
                                        <tbody>
                                            <tr>
                                                <td class="fCaption" width="130px">
                                                    <span id="spanLocation" class="heading_black_thin">Location</span>
                                                </td>
                                                <td colspan="2">

                                                    <asp:Label Width="200px" ID="lblLocation" runat="server" Enabled="False" CssClass="labelstyle"></asp:Label>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption" width="130px">
                                                    <span id="spanDepartment" class="heading_black_thin">Department</span>
                                                </td>
                                                <td colspan="2">
                                                    <asp:Label ID="lblDepartment" runat="server" Width="200px" CssClass="labelstyle"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>

                                                <td class="fCaption" width="130px">
                                                    <span id="spanPresentEmployees" class="heading_black_thin">Present Employees</span>
                                                </td>
                                                <td>

                                                    <asp:Label ID="lblPresentEmployees" Width="200px" runat="server" CssClass="labelstyle" />

                                                </td>
                                            </tr>
                                            <tr>

                                                <td class="fCaption" width="130px">
                                                    <span id="spanTotalEmloyees" class="heading_black_thin">Total Employees</span>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblTotalEmployees" Width="200px" runat="server" CssClass="labelstyle" />
                                                </td>

                                            </tr>


                                        </tbody>
                                    </table>

                                </fieldset>
                            </td>

                        </tr>
                    </table>

                    <table id="Table1" runat="server">
                        <tr>
                            <td>

                                <table id="Table3" runat="server" class="">
                                    <tr>
                                        <td>
                                            <fieldset>
                                                <legend>Employees Status List for <%=string.Format("{0}",(new DateTime(int.Parse(Request.QueryString["Date"].Substring(0,4)),int.Parse(Request.QueryString["Date"].Substring(4,2)),int.Parse(Request.QueryString["Date"].Substring(6,2))).ToString("dddd, dd/MM/yyyy"))).ToDQuote() %></legend>
                                                <table runat="server" class="shadow backimage Maintabel">
                                                    <tr>
                                                        <td valign="top" width="100%" style="padding-right: 10px;">


                                                            <asp:GridView ID="gridAttendanceSummary" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="gridAttendanceSummarys_PageIndexChanging" Width="99%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true" CellPadding="5" CellSpacing="5">
                                                                <HeaderStyle CssClass="listerheader" />
                                                                <RowStyle CssClass="gridRow" />
                                                                <AlternatingRowStyle CssClass="altrow" />
                                                                <FooterStyle CssClass="grfooter" />
                                                                <PagerStyle CssClass="gridfooter" />
                                                                <Columns>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Emp No" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblEmpNo" runat="server" Text='<%#Eval("Emp_no") %>' Visible="TRUE"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee Name" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblEmpName" runat="server" Text='<%#Eval("Name") %>' Visible="TRUE"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Status" HeaderStyle-HorizontalAlign="Left"
                                                                        FooterStyle-HorizontalAlign="left">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblStatus" runat="server" Text='<%#Eval("Status").ToString().Equals("1")?"Present":"Absent" %>' ForeColor='<%#Eval("Status").ToString().Equals("0")?System.Drawing.Color.Red:System.Drawing.Color.Black %>' Visible="TRUE"></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                </Columns>
                                                            </asp:GridView>
                                                        </td>

                                                    </tr>
                                                </table>

                                            </fieldset>
                                        </td>

                                    </tr>
                                </table>


                            </td>
                        </tr>
                    </table>
                    <div class="buttonWrapper">

                        <asp:Button ID="tab1BtnSave" runat="server" Text="Print Report" OnClick="tab1BtnSave_Click" Width="190px" Enabled="false" />
                        <asp:Button ID="tab1BtnUpdate" runat="server" Text="Close Window" Width="190px" />
                        <asp:Button ID="tab1BtnDelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Visible="false" />
                        <asp:Button ID="tab1BtnReset" runat="server" Text="Reset" OnClick="tab1BtnReset_Click" Visible="false" />
                        <asp:Button ID="tabBtnBAck" runat="server" Text="Back" OnClick="tabBtnBAck_Click" Visible="false" />
                    </div>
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
