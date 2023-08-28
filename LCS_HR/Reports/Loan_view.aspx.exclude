<%@ Page Title="Loan View" Language="C#" AutoEventWireup="true" CodeFile="Loan_view.aspx.cs" Inherits="LoanView"
    MasterPageFile="~/MasterPage.master" EnableEventValidation="false"
    MaintainScrollPositionOnPostback="True" %>

<asp:Content runat="server" ContentPlaceHolderID="head">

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

    <style type="text/css">
        .boldLabl {
            font-family: 'Lucida Sans', 'Lucida Sans Regular', 'Lucida Grande', 'Lucida Sans Unicode', Geneva, Verdana, sans-serif;
            color: #000000;
            font-weight: bold;
        }
    </style>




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

                            <td style="vertical-align: baseline;">
                                <fieldset>
                                    <table class="formTable" width="100%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblvouchertype" runat="server" class="heading_black_thin">City</span>
                                                </td>
                                                <td style="width:250px">
                                                    <asp:DropDownList ID="ddlcity" runat="server" CssClass="ddl"></asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rfvdept" ErrorMessage="Required" ControlToValidate="ddlcity" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="btnUpload" runat="server" Text="View Loan Detail" OnClick="btnsave_Click" ValidationGroup="vg" />
                                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                                </td>
                                                <td>
                                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                                </td>
                                            </tr>
                                            

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper" id="departDiv" runat="server" width="auto" visible="false" style="overflow: auto; max-height: 500px;">
                                    <asp:GridView runat="server" ID="grdDepart" Width="100%"
                            ShowHeaderWhenEmpty="True"
                            ShowFooter="True" CellPadding="4" CellSpacing="2"
                            CssClass="Grid"
                            AlternatingRowStyle-CssClass="alt"
                            PagerStyle-CssClass="pgr" AutoGenerateColumns="False">
                            <Columns>
                                <asp:TemplateField HeaderText="Empolyee No">
                                    <ItemTemplate>
                                        <asp:LinkButton  Width="80px" ID="lblEmpNo" Text='<%#Eval("EMP_NO") %>' runat="server" OnClick="lblEmpNo_Click" ForeColor="#3333FF" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Appointment Date">
                                    <ItemTemplate>
                                        <asp:Label Width="100px" Text='<%#Eval("appoint_date") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Empolyee Name">
                                    <ItemTemplate>
                                        <asp:Label Width="200px" Text='<%#Eval("NAME") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="NIC">
                                    <ItemTemplate>
                                        <asp:Label  Width="90px" Text='<%#Eval("NIC_No") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Department">
                                    <ItemTemplate>
                                        <asp:Label  Width="200px" Text='<%#Eval("Dept") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Designation">
                                    <ItemTemplate>
                                        <asp:Label  Width="200px" Text='<%#Eval("Desg") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Loan">
                                    <ItemTemplate>
                                        <asp:Label  Width="70px" Text='<%#Eval("Loan") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>   
                                <asp:TemplateField HeaderText="System Deduction">
                                    <ItemTemplate>
                                        <asp:Label  Width="90px" Text='<%#Eval("SysDed") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Salary Deduction">
                                    <ItemTemplate>
                                        <asp:Label  Width="90px" Text='<%#Eval("SalDed") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField> 
                            </Columns>

                        </asp:GridView>
                                </div>
                            </td>
                        </tr>
                    </table>
                    &nbsp;
                    <table width="100%" runat="server" id="tblSalary" visible="false">
                        <tr>
                            <td colspan="4" style="width: 100%; vertical-align: top">
                                <span class="boldLabl">Loan Disbursment Detail</span>
                                <asp:GridView runat="server" ID="grdEarnings" Width="100%"
                                    ShowHeaderWhenEmpty="True"
                                    ShowFooter="True" CellPadding="4" CellSpacing="2"
                                    CssClass="Grid"
                                    AlternatingRowStyle-CssClass="alt"
                                    PagerStyle-CssClass="pgr" AutoGenerateColumns="true">
                                    <%--<Columns>
                                        <asp:TemplateField HeaderText="Earnings">
                                            <ItemTemplate>
                                                <asp:Label Text='<%#Eval("Name") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:Label Text='<%#Eval("Value") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>--%>
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="width: 50%; vertical-align: top">
                                <span class="boldLabl">System wise Deduction Details</span>
                                <asp:GridView runat="server"
                                    Width="100%"
                                    ID="grdAllownceDeductioin"
                                    ShowHeaderWhenEmpty="True"
                                    ShowFooter="True" CellPadding="4" CellSpacing="2"
                                    CssClass="Grid"
                                    AlternatingRowStyle-CssClass="alt"
                                    PagerStyle-CssClass="pgr" AutoGenerateColumns="true">
                                    <%--<Columns>
                                        <asp:TemplateField HeaderText="Allownces/Deduction">
                                            <ItemTemplate>
                                                <asp:Label Text='<%#Eval("Name") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Allownces">
                                            <ItemTemplate>
                                                <asp:Label Text='<%#Eval("Earning") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Deductions">
                                            <ItemTemplate>
                                                <asp:Label Text='<%#Eval("Deduction") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>--%>
                                </asp:GridView>
                            </td>
                            <td colspan="2" style="width: 50%; vertical-align: top">
                                <span class="boldLabl">Salary Deduction Details</span>
                                <asp:GridView runat="server" ID="grdDeductions" Width="100%"
                                    ShowHeaderWhenEmpty="True"
                                    ShowFooter="True" CellPadding="4" CellSpacing="2"
                                    CssClass="Grid"
                                    AlternatingRowStyle-CssClass="alt"
                                    PagerStyle-CssClass="pgr" AutoGenerateColumns="true">
                                    <%--<Columns>
                                        <asp:TemplateField HeaderText="Deductions">
                                            <ItemTemplate>
                                                <asp:Label Text='<%#Eval("Name") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:Label Text='<%#Eval("Value") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>--%>
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                    
                    <asp:UpdateProgress runat="server" ID="PageUpdateProgress" DisplayAfter="0" DynamicLayout="true"
                        AssociatedUpdatePanelID="UpdatePanel1">
                        <ProgressTemplate>
                            <div class="bgTran"></div>
                            <div class="Loading">
                                <span>Please Wait...  <i class="fa fa-cog fa-spin fa-2x"></i></span>
                            </div>
                        </ProgressTemplate>

                    </asp:UpdateProgress>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
