<%@ Page Title="Pay Slips" Language="C#" AutoEventWireup="true" CodeFile="Pay_Slips - Copy (2).aspx.cs" Inherits="pay_slips" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" >
        <Triggers>
            <asp:PostBackTrigger ControlID="btnUpload"  />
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
                                    <legend>Entry</legend>
                                    <table width="40%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="50%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                            
                                             <tr>
                                                 <td class="fCaption">
                                                     <span id="lblYear" class="heading_black_thin">Year</span>
                                                 </td>

                                                 <td>

                                                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="ddl" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">Month</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl">
                                                        <asp:ListItem Text="January" Value="1" />
                                                        <asp:ListItem Text="February" Value="2" />
                                                        <asp:ListItem Text="March" Value="3" />
                                                        <asp:ListItem Text="April" Value="4" />
                                                        <asp:ListItem Text="May" Value="5" />
                                                        <asp:ListItem Text="June" Value="6" />
                                                        <asp:ListItem Text="July" Value="7" />
                                                        <asp:ListItem Text="August" Value="8" />
                                                        <asp:ListItem Text="September" Value="9" />
                                                        <asp:ListItem Text="October" Value="10" />
                                                        <asp:ListItem Text="November" Value="11" />
                                                        <asp:ListItem Text="December" Value="12" />
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblvouchermode" class="heading_black_thin">Voucher Mode</span>
                                                </td>
                                                <td>
                                                    <asp:RadioButton ID="dept" runat="server" AutoPostBack="true" GroupName="mode" Text="Department Wise" Checked="true" OnCheckedChanged="dept_CheckedChanged" />
                                                    <asp:RadioButton ID="emp" runat="server" AutoPostBack="true" Text="Employee Wise" OnCheckedChanged="emp_CheckedChanged" GroupName="mode" />
                                                </td>
                                                </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblvouchertype"  runat="server" class="heading_black_thin">Department</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddldept" runat="server" CssClass="ddl"></asp:DropDownList>
                                                    

                                                    <asp:TextBox ID="txtempdesc" Visible="false" runat="server" CssClass="req" Width="270px" AutoPostBack="true" OnTextChanged="txtempdesc_TextChanged"></asp:TextBox>
                                                            <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtempdesc" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                                                runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                                ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                                CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                            </cc1:AutoCompleteExtender>
                                                            <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                                TargetControlID="txtempdesc"
                                                                WatermarkText="Use wildcard '%'"
                                                                WatermarkCssClass="watermarked req" />

                                                            <asp:TextBox ID="txtempcode" Visible="false" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="rfvemp" ControlToValidate="txtempcode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />
                                                    <asp:RequiredFieldValidator ID="rfvdept" ErrorMessage="Required" ControlToValidate="ddldept" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">Employee Mode</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlempmode" runat="server" CssClass="ddl" >
                                                        <asp:ListItem Value="00">Without commission</asp:ListItem>
                                                        <asp:ListItem Value="01">With commission</asp:ListItem>
                                                    </asp:DropDownList>
                                                       <a href="#" title="Salaries with or without Commission income." class="tooltip">
                                                    <span title="">
                                                        <asp:Image runat="server" ImageUrl="~/images/red-help.png" Height="20px" Width="20px" />
                                                    </span>
                                                </a>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblReceipt" class="heading_black_thin">Include Receipt</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlReceipt" runat="server" CssClass="ddl">
                                                        <asp:ListItem Text="Yes" Selected="True" Value="0" />
                                                        <asp:ListItem Text="No" Value="1" />
                                                    </asp:DropDownList>

                                                </td>

                                            </tr>
                                            <tr>
                                                        <td class="fCaption">
                                                            <span id="lblExport" class="heading_black_thin">Export Format</span>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlExport" runat="server" CssClass="ddl">
                                                                <asp:ListItem Text="PDF" Selected="True" Value="0" />
                                                                <asp:ListItem Text="Excel" Value="1" />
                                                                <asp:ListItem Text="MsWord" Value="2" />
                                                                <asp:ListItem Text="HTML" Value="3" />
                                                            </asp:DropDownList>

                                                        </td>

                                                    </tr>

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Export Pay Slip" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />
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
