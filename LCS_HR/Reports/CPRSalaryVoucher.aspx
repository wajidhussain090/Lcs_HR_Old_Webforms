
<%@ Page Title="CPR Salary Voucher" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="CPRSalaryVoucher.aspx.cs" Inherits="Reports_CPRSalaryVoucher" %>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnUpload" />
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

                                                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="ddl"  AutoPostBack="true" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged">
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
                                                    <asp:RadioButton ID="emp" runat="server" AutoPostBack="true" Text="Employee Wise"  GroupName="mode" OnCheckedChanged="emp_CheckedChanged" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblvouchertype" runat="server" class="heading_black_thin">City</span>
                                                </td>

                                                <td>
                                                    <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl " AutoPostBack="false" Width="180px"></asp:DropDownList>
                                                   
                                                   
                                                    


                                                    <asp:TextBox ID="txtempdesc" Visible="false" runat="server" CssClass="req" Width="270px" AutoPostBack="true" OnTextChanged="txtempdesc_TextChanged" ></asp:TextBox>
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
                                                   
                                                </td>
                                            </tr>



                                            <tr runat="server" id="rowPdept">
                                               <td class="fCaption">
                                                    <span id="Span2" runat="server" class="heading_black_thin">Department</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlPdept" runat="server" CssClass="ddl req" Width="180px" AutoPostBack="true" OnSelectedIndexChanged="ddlPdept_SelectedIndexChanged"></asp:DropDownList>
                                                  
                                                    
                                                </td>

                                            </tr>


                                            <tr runat="server" id="rowdept">
                                                <td class="fCaption">
                                                    <span id="Span1" runat="server" class="heading_black_thin">Sub Department</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl req" Width="180px"></asp:DropDownList>
                                                   
                                                    <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="No Cities Found" LoadingText="Loading Cities" PromptText="Select All" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>
                                                  <%--   <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="No Departments Found" LoadingText="Loading Departments" ParentControlID="ddlCity" SelectedValue="00" PromptText="Select a Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>--%>
                                                  <%--   <asp:RequiredFieldValidator ID="rfvdept" ErrorMessage="Required" ControlToValidate="ddlDepartments" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />--%>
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
                                                      
                                                    </asp:DropDownList>

                                                </td>

                                            </tr>

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Text="Export Pay Slip"  ValidationGroup="vg" OnClick="btnUpload_Click" />
                                    <%--<asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />--%>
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