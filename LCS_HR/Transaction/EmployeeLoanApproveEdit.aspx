

<%@ Page Title="Loan Approve Edit" Language="C#" AutoEventWireup="true" CodeFile="EmployeeLoanApproveEdit.aspx.cs" Inherits="EmployeeLoanApproveEdit" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Loan Approve Edit</title>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:Label ID="lblLRNo" runat="server" Text=""></asp:Label>

   <asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        <div style="max-width: 800px; margin: 0 auto; padding: 20px;">
            <fieldset style="width: 100%;">
                <legend>Entry</legend>
                <table class="formTable" style="width: 100%;" border="0" cellpadding="0" cellspacing="5">
                    <tr>
                        <td class="fCaption">Code</td>
                        <td><asp:TextBox ID="txtCode" runat="server" Width="100%" Enabled="false" /></td>
                    </tr>
                    <tr>
                        <td class="fCaption">Employee</td>
                        <td>
                            <asp:TextBox ID="txtEmployeeDescription" runat="server" Width="70%" CssClass="req" Enabled="false" />
                            <asp:TextBox ID="txtEmployeeCode" runat="server" Width="28%" Enabled="false" />
                        </td>
                    </tr>
                    <tr>
                        <td class="fCaption">Loan Type</td>
                        <td>
                            <asp:TextBox ID="txtLoanDescription" runat="server" Width="70%" Enabled="false" />
                            <asp:TextBox ID="txtLoanCode" runat="server" Width="28%" Enabled="false" />
                        </td>
                    </tr>
                    <tr>
                        <td class="fCaption">Loan Request Date</td>
                        <td><asp:TextBox ID="txtRequestDate" runat="server" Width="100px" ReadOnly="true"  Enabled="false"/></td>
                    </tr>
                    <tr>
                        <td class="fCaption">Loan Start Date</td>
                        <td><asp:TextBox ID="txtStartDate" runat="server" Width="100px" ReadOnly="true" Enabled="false" /></td>
                    </tr>
                    <tr>
                        <td class="fCaption">Reason</td>
                        <td><asp:TextBox ID="txtReason" runat="server" Width="100%"  Enabled="false"/></td>
                    </tr>
                    <tr>
                        <td class="fCaption">Installments</td>
                        <td><asp:TextBox ID="txtInstallments" runat="server" Width="100%"  Enabled="false"/></td>
                    </tr>
                    <tr>
                        <td class="fCaption">Amount</td>
                        <td><asp:TextBox ID="txtAmount" runat="server" Width="100%" Enabled="false" /></td>
                    </tr>
                    <tr visible="false">
                        <td class="fCaption">Authenticator</td>
                        <td><asp:TextBox ID="txtAuthoriazor" runat="server" Width="100%" Enabled="false" /></td>
                    </tr>
                </table>
            </fieldset>

            <!-- HR Panel -->
            <asp:Panel ID="HRPanel" runat="server" Visible="false" style="margin-top: 20px;">
                <fieldset style="width: 100%;">
                    <legend>HR Section</legend>
                    <table class="formTable" style="width: 100%;" border="0" cellpadding="0" cellspacing="5">
                       <tr>
                            <td class="fCaption">HR Amount</td>
                            <td>
                                <asp:TextBox ID="txtHRAmount" runat="server" Width="270px" />
                                <asp:RequiredFieldValidator ID="rfvHRAmount" runat="server"
                                    ControlToValidate="txtHRAmount"
                                    ErrorMessage="Amount is required."
                                    ForeColor="Red"
                                    Display="Dynamic" />
                                <asp:RegularExpressionValidator ID="revHRAmount" runat="server"
                                    ControlToValidate="txtHRAmount"
                                    ErrorMessage="Enter a valid numeric Amount."
                                    ValidationExpression="^\d+(\.\d{1,2})?$"
                                    ForeColor="Red"
                                    Display="Dynamic" />
                            </td>
                        </tr>

                        <tr>
                            <td class="fCaption">HR Installments</td>
                            <td>
                                <asp:TextBox ID="txtHRInstallments" runat="server" Width="270px" />
                                <asp:RequiredFieldValidator ID="rfvHRInstallments" runat="server"
                                    ControlToValidate="txtHRInstallments"
                                    ErrorMessage="Installments are required."
                                    ForeColor="Red"
                                    Display="Dynamic" />
                                <asp:RegularExpressionValidator ID="revHRInstallments" runat="server"
                                    ControlToValidate="txtHRInstallments"
                                    ErrorMessage="Enter a valid numeric Installments value."
                                    ValidationExpression="^\d+$"
                                    ForeColor="Red"
                                    Display="Dynamic" />
                            </td>
                        </tr>


                        <tr>
                            <td class="fCaption">HR Recommendation</td>
                            <td>
                                <asp:DropDownList ID="ddlHRRecom" runat="server" Width="270px">
                                    <asp:ListItem Text="-- Select --" Value="" />
                                    <asp:ListItem Text="Recommended" Value="Recommended" />
                                    <asp:ListItem Text="Not Recommended" Value="Not Recommended" />
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvHRRecom" runat="server"
                                    ControlToValidate="ddlHRRecom"
                                    InitialValue=""
                                    ErrorMessage="Please select a recommendation."
                                    ForeColor="Red"
                                    Display="Dynamic">
                                </asp:RequiredFieldValidator>
                            </td>
                        </tr>

                        <tr>
                            <td class="fCaption">HR Comments</td>
                            <td>
                                <asp:TextBox ID="txtHRComments" runat="server" Width="270px" TextMode="MultiLine" Rows="3" Height="100px" />
                               <%-- <asp:RequiredFieldValidator ID="rfvHRComments" runat="server"
                                    ControlToValidate="txtHRComments"
                                    ErrorMessage="HR Comments are required."
                                    ForeColor="Red"
                                    Display="Dynamic" />--%>
                            </td>
                        </tr>




                    </table>
                </fieldset>
            </asp:Panel>

            <!-- CEO Panel -->
            <asp:Panel ID="CEOPanel" runat="server" Visible="false" style="margin-top: 20px;">
                <fieldset style="width: 100%;">
                    <legend>CEO Section</legend>
                    <table class="formTable" style="width: 100%;" border="0" cellpadding="0" cellspacing="5">
                        <tr>
                            <td class="fCaption">CEO Amount</td>
                            <td><asp:TextBox ID="txtCEOAmount" runat="server" Width="100%" /></td>
                             <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                                    ControlToValidate="txtCEOAmount"
                                    ErrorMessage="Amount is required."
                                    ForeColor="Red"
                                    Display="Dynamic" />
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                                    ControlToValidate="txtCEOAmount"
                                    ErrorMessage="Enter a valid numeric Amount."
                                    ValidationExpression="^\d+(\.\d{1,2})?$"
                                    ForeColor="Red"
                                    Display="Dynamic" />
                        </tr>
                        <tr>
                            <td class="fCaption">CEO Installments</td>
                            <td><asp:TextBox ID="txtCEOInstallments" runat="server" Width="100%" /></td>
                               <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                                    ControlToValidate="txtCEOInstallments"
                                    ErrorMessage="Installments are required."
                                    ForeColor="Red"
                                    Display="Dynamic" />
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server"
                                    ControlToValidate="txtCEOInstallments"
                                    ErrorMessage="Enter a valid numeric Installments value."
                                    ValidationExpression="^\d+$"
                                    ForeColor="Red"
                                    Display="Dynamic" />
                        </tr>
                        <tr>
                            <td class="fCaption">CEO Approval</td>
                            <td>
                                <asp:DropDownList ID="ddlCEOApproval" runat="server" Width="270px">
                                    <asp:ListItem Text="Approve" Value="A" />
                                    <asp:ListItem Text="Pending" Value="P"/>
                                    <asp:ListItem Text="Reject" Value="R" />
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvCEOApproval" runat="server"
                                    ControlToValidate="ddlCEOApproval"
                                    InitialValue="P"
                                    ErrorMessage="Please select CEO Approval"
                                    ForeColor="Red"
                                    Display="Dynamic" />
                            </td>
                        </tr>

                    </table>
                </fieldset>
            </asp:Panel>

            <div class="buttonWrapper" style="margin-top: 20px; text-align: right;">
                <asp:HiddenField ID="Editmode" runat="server" Value="0" />
                <asp:Button ID="btnupdate" runat="server" Text="Update" CssClass="btn btn-primary" OnClick="btnupdate_Click" />
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>


    <asp:UpdateProgress runat="server" ID="PageUpdateProgress" DisplayAfter="0" DynamicLayout="true" AssociatedUpdatePanelID="UpdatePanel1">
        <ProgressTemplate>
            <div class="bgTran"></div>
            <div class="Loading">Please Wait... <i class="fa fa-cog fa-spin fa-2x"></i></div>
        </ProgressTemplate>
    </asp:UpdateProgress>

</asp:Content>


