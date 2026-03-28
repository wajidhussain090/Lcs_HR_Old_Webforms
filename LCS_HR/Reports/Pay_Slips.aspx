<%@ Page Title="Pay Slips" Language="C#" AutoEventWireup="true" CodeFile="Pay_Slips.aspx.cs" Inherits="pay_slips" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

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
                                    <table class="formTable" border="0" cellpadding="0" cellspacing="5" style="width: 157%">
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
                                                     <%--<asp:RadioButton ID="Cash" runat="server" AutoPostBack="true" Text="Cash Wise" OnCheckedChanged="Cash_CheckedChanged" />
                                                     <asp:RadioButton ID="Bank" runat="server" AutoPostBack="true" Text="Bank Wise" OnCheckedChanged="Bank_CheckedChanged"  />--%>
                                                </td>
                                            </tr>


                                          <tr>
                                       <td class="fCaption">
                                           <span id="lbltemperorymode" class="heading_black_thin">Temporary</span>
                                       </td>
                                       <td>
                                           <asp:CheckBox 
                                               ID="temp" 
                                               runat="server" 
                                               AutoPostBack="true" 
                                               Text="Temporary Employee" 
                                               OnCheckedChanged="temp_CheckedChange" 
                                               Checked="false" />
                                       </td>
                                   </tr>
                                   





<%--                                                   <tr>
                                                <td class="fCaption">
                                                    <span runat="server" class="heading_black_thin">Zone</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlZone" ClientIDMode="Static" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="ddlZone_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                
                                                </td>
                                            </tr>--%>

          <%--                                   <tr>
    <td class="fCaption">
        <span runat="server" class="heading_black_thin">Zone</span>
    </td>
    <td>
        <asp:DropDownList ID="ddlZone" runat="server" CssClass="ddl req"
            AutoPostBack="true" ClientIDMode="Static"
            OnSelectedIndexChanged="ddlZone_SelectedIndexChanged">
        </asp:DropDownList>
    </td>
</tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblvouchertype" runat="server" class="heading_black_thin">City</span>
                                                </td>

                                                <td>
                                                    <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req" AutoPostBack="false" Width="180px" OnSelectedIndexChanged="ddlCity_SelectedIndexChanged"></asp:DropDownList>
                                                   
                                                    <asp:RequiredFieldValidator ID="rfvCity" runat="server" CssClass="rfv" ValidationGroup="vg" ControlToValidate="ddlCity" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="00"></asp:RequiredFieldValidator>
                                                    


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
                                                </td>
                                            </tr>

    




                                            <tr runat="server" id="rowPdept">
                                               <td class="fCaption">
                                                    <span id="Span2" runat="server" class="heading_black_thin">Department</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlPdept" runat="server" CssClass="ddl req" Width="180px" OnSelectedIndexChanged="ddlPdept_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                                   <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="rfv" ValidationGroup="vg" ControlToValidate="ddlPdept" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="0"></asp:RequiredFieldValidator>
                                                    
                                                </td>

                                            </tr>


                                            <tr runat="server" id="rowdept">
                                                <td class="fCaption">
                                                    <span id="Span1" runat="server" class="heading_black_thin">Sub Department</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl req" Width="180px"></asp:DropDownList>
                                                   
                                                    <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="No Cities Found" LoadingText="Loading Cities" PromptText="Select a city" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>
                                                  <%--   <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="No Departments Found" LoadingText="Loading Departments" ParentControlID="ddlCity" SelectedValue="00" PromptText="Select a Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>--%>
                                                  <%--   <asp:RequiredFieldValidator ID="rfvdept" ErrorMessage="Required" ControlToValidate="ddlDepartments" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />--%>
                                            <%--    </td>
                                            </tr>--%>

                                            <!-- Zone Dropdown -->
<tr>
    <td class="fCaption">
        <span id="lblzone" runat="server" class="heading_black_thin">Zone</span>
    </td>
    <td>
        <asp:DropDownList ID="ddlZone" runat="server" CssClass="ddl req"
            AutoPostBack="true" ClientIDMode="Static"
            OnSelectedIndexChanged="ddlZone_SelectedIndexChanged">
        </asp:DropDownList>
    </td>
</tr>

  

<!-- City Dropdown -->
<tr>
    <td class="fCaption">
        <span id="lblvouchertype" runat="server" class="heading_black_thin">City</span>
    </td>

    <td>
        
        <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req"
            Width="180px" AutoPostBack="true"
            OnSelectedIndexChanged="ddlCity_SelectedIndexChanged">
        </asp:DropDownList>

        <asp:RequiredFieldValidator ID="rfvCity" runat="server" CssClass="rfv"
            ValidationGroup="vg" ControlToValidate="ddlCity"
            ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="0" />

        <!-- 🔄 Employee Search Controls -->
        <asp:TextBox ID="txtempdesc" Visible="false" runat="server" CssClass="req"
            Width="270px" AutoPostBack="true" OnTextChanged="txtempdesc_TextChanged"></asp:TextBox>

        <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" runat="server"
            TargetControlID="txtempdesc"
            ServiceMethod="getemployeecitywise"
            CompletionSetCount="100"
            MinimumPrefixLength="1"
            CompletionInterval="100"
            EnableCaching="false"
            ServicePath="~/WebServices/GLService.asmx"
            CompletionListCssClass="CompletionListCssClass"
            CompletionListItemCssClass="CompletionListItemCssClass"
            CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
        </cc1:AutoCompleteExtender>

        <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
            TargetControlID="txtempdesc"
            WatermarkText="Use wildcard '%'"
            WatermarkCssClass="watermarked req" />

        <asp:TextBox ID="txtempcode" Visible="false" runat="server"
            CssClass="req" Width="110px" Enabled="false"></asp:TextBox>

        <asp:RequiredFieldValidator ID="rfvemp" runat="server"
            ControlToValidate="txtempcode"
            ErrorMessage="Required"
            SetFocusOnError="true" CssClass="rfv"
            ValidationGroup="vg" Display="Dynamic" />
    </td>
</tr>


<!-- Department Dropdown -->
<tr runat="server" id="rowPdept">
    <td class="fCaption">
        <span runat="server" class="heading_black_thin">Department</span>
    </td>
    <td>
        <asp:DropDownList ID="ddlPdept" runat="server" CssClass="ddl req"
            Width="180px" AutoPostBack="true"
            OnSelectedIndexChanged="ddlPdept_SelectedIndexChanged">
        </asp:DropDownList>
        <asp:RequiredFieldValidator ID="rfvDept" runat="server" CssClass="rfv"
            ValidationGroup="vg" ControlToValidate="ddlPdept"
            ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="0" />
    </td>
</tr>

<!-- Sub Department Dropdown -->
<tr runat="server" id="rowdept">
    <td class="fCaption">
        <span runat="server" class="heading_black_thin">Sub Department</span>
    </td>
    <td>
        <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl req" Width="180px"></asp:DropDownList>
    </td>
</tr>

                                              <%--  <tr runat="server" id="rowLocation">
                                                  <td class="fCaption">
                                                    <span id="Span3" runat="server" class="heading_black_thin">Location</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlLocation" runat="server" CssClass="ddl" Width="180px"  AutoPostBack="false"></asp:DropDownList>
                                                    <cc1:CascadingDropDown ID="cdddLocation" runat="server" Category="Location"  ParentControlID="ddlCity" EmptyText="No Location Found" LoadingText="Loading Location" PromptText="All Location " SelectedValue="0" ServiceMethod="GetLocations" TargetControlID="ddlLocation" PromptValue="0" EmptyValue="0" UseContextKey="True"></cc1:CascadingDropDown> 
                                                    </td>
                                            </tr>--%>

                                     <tr runat="server" id="rowLocation">
    <td class="fCaption">
        <span id="Span3" runat="server" class="heading_black_thin">Location</span>
    </td>
    <td>
        <asp:DropDownList ID="ddlLocation" runat="server" CssClass="ddl" Width="180px">
        </asp:DropDownList>

        <asp:RequiredFieldValidator ID="rfvLocation" runat="server" CssClass="rfv"
            ValidationGroup="vg" ControlToValidate="ddlLocation"
            ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True" InitialValue="0" />
    </td>
</tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">Employee Mode</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlempmode" runat="server" CssClass="ddl">
                                                        <asp:ListItem Value="00">All</asp:ListItem>
                                                        <asp:ListItem Value="01">Without commission</asp:ListItem>
                                                        <asp:ListItem Value="02">With commission</asp:ListItem>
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
                                    <%--<asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />--%>
                                     <asp:Button ID="Btnprint" runat="server" Text="print Pay Slip" OnClick="btnprint_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                </div>
                            </td>
                        </tr>
                    </table>

<%--                    paysliplogic --%>
                     <div id="departDiv" runat="server" width="90%" visible="false" style="overflow: auto; height: 300px;">

                        <asp:GridView runat="server" ID="grdDepart" Width="50%"
                            ShowHeaderWhenEmpty="True"
                            ShowFooter="True" CellPadding="4" CellSpacing="2"
                            CssClass="Grid"
                            AlternatingRowStyle-CssClass="alt"
                            PagerStyle-CssClass="pgr" AutoGenerateColumns="False">
                            <Columns>
                                <asp:TemplateField HeaderText="Empolyee No">
                                    <%--<ItemTemplate>
                                        <asp:LinkButton ID="lblEmpNo" Text='<%#Eval("EMP_NO") %>' runat="server" OnClick="lblEmpNo_Click" ForeColor="#3333FF" />
                                    </ItemTemplate>--%>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Empolyee Name">
                                    <ItemTemplate>
                                        <asp:Label Text='<%#Eval("NAME") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Father Name">
                                    <ItemTemplate>
                                        <asp:Label Text='<%#Eval("F_NAME") %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>

                        </asp:GridView>

                    </div>



                     <table width="100%" runat="server" id="tblSalary" visible="false">
                        <tr>
                            <td class="fCaption">
                                <span class="boldLabl">Name</span>
                            </td>

                            <td>

                                <asp:Label ID="lblName" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                            <td class="fCaption">
                                <span class="boldLabl">Emp No</span>
                            </td>

                            <td>

                                <asp:Label ID="lblEmpNo" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="fCaption">
                                <span class="boldLabl">Department</span>
                            </td>

                            <td>

                                <asp:Label ID="lblDepartment" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                            <td class="fCaption">
                                <span id="lblCharges" class="boldLabl" runat="server">Charges Of</span>
                            </td>

                            <td>

                                <asp:Label ID="lblChargesOF" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                        </tr>

                        <tr>
                            <td class="fCaption">
                                <span class="boldLabl">Appointment Date</span>
                            </td>

                            <td>

                                <asp:Label ID="lblAppointDate" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                            <td class="fCaption">
                                <span class="boldLabl">Voucher # | Wallet Number</span>
                            </td>
                            <td>

                                <asp:Label ID="lblVoucherNo" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                        </tr>
                       <%-- <tr>
                             <td class="fCaption">
                                <span class="boldLabl">Wallet Number</span>
                            </td>

                            <td>
                                <asp:Label ID="lblWalletNumber" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                            <td class="fCaption">
                                <span class="boldLabl"></span>
                            </td>

                            <td>

                               
                            </td>
                        </tr>--%>
                       <%-- i think grid View Mai Data Load hoo raha  Earning wala --%>
                        <tr>
                            <td colspan="2" style="width: 50%; vertical-align: top">
                                <asp:GridView runat="server" ID="grdEarnings" Width="100%"
                                    ShowHeaderWhenEmpty="True"
                                    ShowFooter="True" CellPadding="4" CellSpacing="2"
                                    CssClass="Grid"
                                    AlternatingRowStyle-CssClass="alt"
                                    PagerStyle-CssClass="pgr" AutoGenerateColumns="False">
                                    <Columns>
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
                                    </Columns>
                                </asp:GridView>

                            </td>
                            <td colspan="2" style="width: 50%; vertical-align: top">
                                <asp:GridView runat="server" ID="grdDeductions" Width="100%"
                                    ShowHeaderWhenEmpty="True"
                                    ShowFooter="True" CellPadding="4" CellSpacing="2"
                                    CssClass="Grid"
                                    AlternatingRowStyle-CssClass="alt"
                                    PagerStyle-CssClass="pgr" AutoGenerateColumns="False">
                                    <Columns>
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
                                    </Columns>

                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td class="fCaption">
                                <span class="boldLabl">Net Payable</span>
                            </td>

                            <td>

                                <asp:Label ID="lblNetPayable" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                            <td class="fCaption">
                                
                               <asp:Label ID="BankCheck" runat="server"   Text="Bank / Cheque" style="font-weight: bold; color: black;" />


                                <%--<span class="boldLabl" id="foo">Bank / Cheque</span>--%>
                                </asp:Label>
                            </td>

                            <td>

                                <asp:Label ID="lblBankCheque" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                        </tr>

                        <tr>
                            <td class="fCaption">
                                <span class="boldLabl">Net Payable (In Words)</span>
                            </td>

                            <td>

                                <asp:Label ID="lblNetPayableInWords" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                            <td class="fCaption">
                               <%-- <span class="boldLabl">Cash</span>--%>
                                <asp:Label ID="cashlabel" runat="server"   Text="Cash" style="font-weight: bold; color: black;" />
                                </asp:Label>
                            </td>

                            <td>

                                <asp:Label ID="lblCashAmount" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                           
                           
                        </tr>
                        
                        </td>
                        <tr>
                      <td colspan="2" class="signature-row">
                        <div class="signature-container">
                          <asp:Label ID="Authorized" runat="server" Text="Authorized Signature" CssClass="boldLabel" />
                             <div class="signature-line"></div>
                                    </div>
                                         </td>
                        </tr>
                        <tr>
                   <td>
                    <div id="line"></div>
                        </td>
                        </tr>
                <tr>
          <td class="fCaption">
              <span class="boldLabl" id="Recipt" style="display: block; text-align: center;">Recipt</span>
             </td>
                </tr>

                        <tr>
                            <td class="fCaption">
                                <span class="boldLabl">Name</span>
                            </td>

                            <td>

                                <asp:Label ID="Name" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                            <td class="fCaption">
                                <span class="boldLabl">Emp No</span>
                            </td>

                            <td>

                                <asp:Label ID="EmpNo" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="fCaption">
                                <span class="boldLabl">Department</span>
                            </td>

                            <td>

                                <asp:Label ID="department" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                            <td class="fCaption">
                                <span id="Span4" class="boldLabl" runat="server">Salary Of</span>
                            </td>

                            <td>

                                <asp:Label ID="Salary" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                        </tr>

                        <tr>
                            <td class="fCaption">
                                <span class="boldLabl">Appointment Date</span>
                            </td>

                            <td>

                                <asp:Label ID="AppointmentDate" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                            <td class="fCaption">
                                <span class="boldLabl">Voucher # | Wallet Number</span>
                            </td>
                            <td>

                                <asp:Label ID="Voucher" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                        </tr>

        <tr class="header">
            <td class="fCaption">
                <span class="label">Gross Earning</span>
            </td>
            <td>
                <asp:Label ID="GrossEarningLabel" runat="server" CssClass="label"></asp:Label>
            </td>
            <td class="fCaption">
                <span class="label">Gross Deduction</span>
            </td>
            <td>
                <asp:Label ID="GrossDeductionLabel" runat="server" CssClass="label"></asp:Label>
            </td>
        </tr>

        <!-- Second Part -->
        <tr class="middle">
            <td class="fCaption">
                <span class="label">Net Salary</span>
            </td>
            <td>
                <asp:Label ID="NetSalaryLabel" runat="server" CssClass="label"></asp:Label>
            </td>
        </tr>

        <!-- Third Part -->
        <tr class="footer">
            <td class="fCaption">
                <span class="label">Net Salry in Words</span>
            </td>
            <td>
                <asp:Label ID="ThirdLabel" runat="server" CssClass="label"></asp:Label>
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
