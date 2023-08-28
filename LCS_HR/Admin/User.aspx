<%@ Page Title="User" Language="C#" AutoEventWireup="true" CodeFile="User.aspx.cs" Inherits="User" MasterPageFile="~/Admin/adminMaster.master" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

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
                                                    <td><asp:Button ID="btnSearch" runat="server" Text="Search" Enabled="true" OnClick="btnSearch_click" /></td>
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
                                    Width="100%" ShowHeader="true" CssClass="tablesorter">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="User ID" SortExpression="userID" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkCode" runat="server" Text='<%#Eval("userID") %>' OnClick="lnkCode_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="User Name" SortExpression="username" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUserName" runat="server" Text='<%#Eval("username") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Full Name" SortExpression="Name" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFullName" runat="server" Text='<%#Eval("Name") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Role" SortExpression="roleDescription" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRoleDescription" runat="server" Text='<%#Eval("roleDescription") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Job Description" SortExpression="job_desc" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblJobDescription" runat="server" Text='<%#Eval("job_desc") %>' Visible="TRUE"></asp:Label>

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
                                                    <span id="lblUserID" class="heading_black_thin">User ID</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtUserID" runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblLocation" class="heading_black_thin">User Location</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtLocationDescription" runat="server" CssClass="req" Width="190px" AutoPostBack="true" OnTextChanged="txtLocationDescription_TextChanged"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtLocationDescription" ServiceMethod="Getcity" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server"
                                                        TargetControlID="txtLocationDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />
                                                    <asp:TextBox ID="txtLocationID" runat="server" CssClass="req" Width="90px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="txtLocationDescription" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                    


                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblUserRole" class="heading_black_thin">User Role</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlUserRole" runat="server" CssClass="ddl req" Width="190px">
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ControlToValidate="ddlUserRole" ErrorMessage="Required" runat="server" InitialValue="00" ValidationGroup="vg" SetFocusOnError="true" CssClass="rfv" />


                                                </td>
                                            </tr>


                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblExpirayDate" class="heading_black_thin">Expiry Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtVoucherDate" runat="server" CssClass="req" Width="190px" AutoPostBack="false" ReadOnly="True"></asp:TextBox>
                                                    <cc1:CalendarExtender ID="_expiryDate" runat="server" Format="dd/MM/yyyy"
                                                        TargetControlID="txtVoucherDate" CssClass="Calendar">
                                                    </cc1:CalendarExtender>

                                                </td>
                                            </tr>



                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblUserName" class="heading_black_thin">User Name</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtUserName" runat="server" CssClass="req" Width="190px" AutoPostBack="false" MaxLength="20"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="ftbTxtuserName" TargetControlID="txtUserName" ValidChars=" '.," FilterMode="ValidChars" FilterType="LowercaseLetters,UppercaseLetters,Numbers,Custom" runat="server"></cc1:FilteredTextBoxExtender>

                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="txtUserName" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />

                                                </td>
                                            </tr>


                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblUserFullName" class="heading_black_thin">Full Name</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtFullName" runat="server" CssClass="req" Width="190px" MaxLength="50"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" FilterMode="ValidChars" TargetControlID="txtFullName" ValidChars=" ',." FilterType="LowercaseLetters,UppercaseLetters,Custom" runat="server"></cc1:FilteredTextBoxExtender>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtFullName" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblJobDescription" class="heading_black_thin">Job Description</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtJobDescription" runat="server" CssClass="req" Width="190px" MaxLength="30"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" FilterMode="ValidChars" TargetControlID="txtJobDescription" ValidChars=" ',." FilterType="LowercaseLetters,UppercaseLetters,Custom" runat="server"></cc1:FilteredTextBoxExtender>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtJobDescription" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                    <asp:CheckBox ID="checkBoxActive" Text="Active" runat="server" Checked="true" AutoPostBack="True" OnCheckedChanged="checkBoxActive_CheckedChanged" />
                                                </td>

                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblPassword" class="heading_black_thin">Password</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtPassword" runat="server" CssClass="req" Width="190px" MaxLength="10" type="password" ViewStateMode="Enabled"></asp:TextBox>
                                                    <cc1:PasswordStrength ID="passwordExt" TargetControlID="txtPassword" runat="server" MinimumLowerCaseCharacters="2" MinimumSymbolCharacters="4" MinimumUpperCaseCharacters="4" PreferredPasswordLength="10"></cc1:PasswordStrength>

                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtPassword" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>

                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblamtlimit" class="heading_black_thin">Amount Limit</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtamtlimit" runat="server" CssClass="req" Width="190px" MaxLength="9" Text="0" ViewStateMode="Enabled"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtamtlimit" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>

                                                </td>

                                            </tr>



                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblSignature" class="heading_black_thin">Signature</span>
                                                </td>

                                                <td>

                                                    <cc1:AjaxFileUpload ID="imgUploadSignature" runat="server" AllowedFileTypes="jpg,jpeg,png,gif"
                                                        MaximumNumberOfFiles="1" OnUploadComplete="imgUploadSignature_UploadComplete" />


                                                </td>
                                            </tr>
                                            <tr>
                                                <td></td>
                                                <td colspan="2">
                                                    <img runat="server" id="imgSignature" width="200" height="100" enableviewstate="true" />
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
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
