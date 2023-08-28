<%@ Page Title="Password Change" Language="C#" AutoEventWireup="true" CodeFile="PasswordChange.aspx.cs" Inherits="PasswordChange" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="IsDataSourceEmpty" runat="server" Value="1" ClientIDMode="Static" />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSave" />
        </Triggers>
        <ContentTemplate>
            <div class="content_fullwidth">
                <div id="pnlmessage" runat="server">
                </div>
                <div style="margin-bottom: 20px;"></div>
                <div class="container">
                    <table id="Table1" runat="server" class="shadow backimage Maintabel">
                        <tr>
                            <td align="center" valign="top">
                                <table class="formTable" width="auto" border="0" cellpadding="0" cellspacing="5">
                                    <tr>
                                        <td>
                                            <fieldset>
                                                <legend>Password Change</legend>
                                                <table>
                                                    <tr>
                                                        <td width="150px">
                                                            <span id="spanEmployee" class="heading_black_thin">Username</span>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtusername" runat="server" CssClass="req" Width="200px" AutoPostBack="false" Enabled="false"></asp:TextBox>
                                                        </td>



                                                    </tr>


                                                    <tr>
                                                        <td class="fCaption">
                                                            <span id="lblJoinDateFromDate" class="heading_black_thin">Existing Password</span>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtoldpassword" Width="200px" runat="server" CssClass="req" type="password" ViewStateMode="Enabled" AutoPostBack="false" />
                                                            <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="txtoldpassword" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                        </td>




                                                    </tr>
                                                    <tr>
                                                        <td class="fCaption">
                                                            <span id="lblRetirementDateFromDate" class="heading_black_thin">New Password</span>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtnewpassword" Width="200px" runat="server" CssClass="req" AutoPostBack="false" type="password" ViewStateMode="Enabled" />
                                                            <%--<cc1:PasswordStrength ID="passwordExt" TargetControlID="txtnewpassword" runat="server" MinimumLowerCaseCharacters="2" MinimumSymbolCharacters="4" MinimumUpperCaseCharacters="4" PreferredPasswordLength="10"></cc1:PasswordStrength>--%>
                                                            <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="txtnewpassword" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />

                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td class="fCaption">
                                                            <span id="lblcpassword" class="heading_black_thin">Confirm New Password</span>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtcnewpassword" Width="200px" runat="server" CssClass="req" AutoPostBack="false" type="password" ViewStateMode="Enabled" />
                                                            <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="txtcnewpassword" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                            <asp:CompareValidator ID="comparePasswords"
                                                                runat="server"
                                                                ControlToCompare="txtnewpassword"
                                                                ControlToValidate="txtcnewpassword"
                                                                ErrorMessage="Your passwords do not match!"
                                                                CssClass="rfv"
                                                                Display="Dynamic" ValidationGroup="vg" />
                                                        </td>
                                                    </tr>

                                                </table>
                                            </fieldset>
                                        </td>
                                    </tr>
                                </table>
                            </td>

                        </tr>

                        <caption>
                            <br />
                            <br />
                            <tr>
                                <td align="center">
                                    <div class="buttonWrapper" style="text-align: center;">
                                        <asp:Button ID="btnView" runat="server" Text="Apply Filters" ValidationGroup="vg" Visible="false" />
                                        <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" Text="Change" ValidationGroup="vg" />

                                        <asp:Button ID="btnReset" runat="server" Enabled="true" Text="Reset" OnClick="btnReset_Click" />
                                    </div>
                                </td>
                            </tr>
                        </caption>

                    </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress runat="server" ID="PageUpdateProgress" DisplayAfter="0" DynamicLayout="true"
        AssociatedUpdatePanelID="UpdatePanel1">
        <ProgressTemplate>
            <div class="bgTran"></div>
            <div class="Loading">Please Wait...  <i class="fa fa-cog fa-spin fa-2x"></i></div>
        </ProgressTemplate>

    </asp:UpdateProgress>
</asp:Content>
