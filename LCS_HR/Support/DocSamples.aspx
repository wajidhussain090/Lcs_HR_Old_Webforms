<%@ Page Title="Document Samples" Language="C#" AutoEventWireup="true" CodeFile="DocSamples.aspx.cs" Inherits="DocSamples" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">

        <ContentTemplate>

            <style type="text/css">
                a:link {
                    color: black;
                    font-weight:bolder;
                }

                /* visited link */
                a:visited {
                    color: black;
                    font-weight:bolder;
                }

                /* mouse over link */
                a:hover {
                    color: black;
                    text-decoration:underline;
                    font-weight:bolder;
                }

                /* selected link */
                a:active {
                    color: black;
                    font-weight:bolder;
                }
            </style>

            <div class="content_fullwidth">
                <div id="pnlmessage" runat="server">
                </div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container" >
                    <table id="Table1" runat="server" class="shadow backimage Maintabel" width="200px">

                        <tr>

                            <td style="vertical-align: baseline;">
                                <%--<fieldset>
                                    <legend>Documents</legend>
                                    <table class="formTable" width="100%" style="font-size:larger;" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <a href="../Docs/Employee_Personal_detail.xls" title="Employee Personal Detail">Employee Personal Detail</a>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <a href="../Docs/Employee_Department_Details.xls" title="Employee Department Detail">Employee Department Detail</a>
                                                </td>
                                            </tr>
                                            <tr><td><a href="../Docs/Employee_Shift_Timings.xls" title="Employee Shift Timmings">Employee Shift Timmings</a></td></tr>
                                            <tr><td><a href="../Docs/Employee_Salary_Details.xls" title="Employee Salary Detail">Employee Salary Detail</a></td></tr>
                                            <tr><td><a href="../Docs/Employee_Parttime.xls" title="Employee Part Time">Employee Part Time</a></td></tr>
                                            <tr><td><a href="../Docs/Employee_Loan_Disbursed.xls" title="Employee Loan Disbursed">Employee Loan Disbursed</a></td></tr>
                                            <tr><td><a href="../Docs/Employee_Fuel_Details.xls" title="Employee Fuel Detail">Employee Fuel Detail</a></td></tr>
                                            <tr><td><a href="../Docs/Employee_allowance_deduction_details.xls" title="Employee Allowance and Deduction Detail">Employee Allowance and Deduction Detail</a></td></tr>
                                            <tr><td><a href="../Docs/Advance_Salary.xls" title="Employee Advance Salary">Employee Advance Salary</a></td></tr>

                                        </tbody>
                                    </table>


                                </fieldset>--%>
                                <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server">
                                    <AjaxSettings>
                                        <telerik:AjaxSetting AjaxControlID="Configuratorpanel1">
                                            <UpdatedControls>
                                                <telerik:AjaxUpdatedControl ControlID="FileExplorer1" />
                                            </UpdatedControls>
                                        </telerik:AjaxSetting>
                                    </AjaxSettings>
                                </telerik:RadAjaxManager>
                                <div class="demo-container size-custom">
                                    <div class="leftPane">
                                        <telerik:RadFileExplorer RenderMode="Lightweight" runat="server" ID="FileExplorer1" Width="520px" Height="500px"
                                             AvailableFileListControls="Grid" EnableTheming="True" ExplorerMode="FileTree" VisibleControls="Grid" EnableFilteringOnEnterPressed="True" EnableAsyncUpload="False" EnableCreateNewFolder="False">
                                            <Configuration ViewPaths="~/!DO_NOT_DELETE/Docs" EnableAsyncUpload="False"></Configuration>
                                        </telerik:RadFileExplorer>
                                    </div>
                                    
                                </div>

                            </td>
                        </tr>
                    </table>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
