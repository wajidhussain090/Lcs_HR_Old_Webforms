<%@ Page Title="Pay Slips View" Language="C#" AutoEventWireup="true" CodeFile="Pay_Slips_view.aspx.cs" Inherits="SalaryTracking2"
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
                                    <legend>Entry</legend>
                                    <table width="40%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="50%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblYear" class=".boldLabl ">Year</span>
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
                                                    <span id="CityLabel" runat="server" class="heading_black_thin">City</span>
                                                </td>
                                                <td>
                                                    
                        
                            <asp:DropDownList ID="ddlCity" ClientIDMode="Static" runat="server" CssClass="ddl  req" AutoPostBack="false"> </asp:DropDownList>
                            <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="-- Select City --" LoadingText="Loading Cities"  PromptText="-- Select City --" SelectedValue="0" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="0" EmptyValue="0" ></cc1:CascadingDropDown>
                                                </td>
                                            </tr>
                                            
 <tr>
                                               <td class="fCaption">
                                                    <span  id="DivLabel" runat="server" class="heading_black_thin">Division</span>
                                                </td>
                                                <td>
                                                      <asp:DropDownList ID="ddlBU" runat="server" ClientIDMode="Static" CssClass="ddl req" AutoPostBack="false">
                        </asp:DropDownList>
                            <cc1:CascadingDropDown ID="cdddlBU" runat="server" Category="BUnit" EmptyText="No Division Found" LoadingText="Loading Division" PromptText="Select Division" SelectedValue="0" ServiceMethod="GetBU" TargetControlID="ddlBU" PromptValue="0" EmptyValue="0" UseContextKey="True"></cc1:CascadingDropDown>
                                   
                                                </td>
                                            </tr>



                                        <tr>
													<td class="fCaption">
														<span id="pDeparLabel" runat="server" class="heading_black_thin">Department</span>
													</td>

													<td>
														<asp:DropDownList ID="ddlpdept" ClientIDMode="Static" runat="server" CssClass="ddl"></asp:DropDownList>
								<cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" ParentControlID="ddlBU" EmptyText="Select Department" LoadingText="Loading Departments" SelectedValue="0" PromptText="Select Department" TargetControlID="ddlpdept" ServiceMethod="GetDepartments" PromptValue="0" EmptyValue="0"></cc1:CascadingDropDown>
								   
													</td>
												</tr>



                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblvouchertype" runat="server" class="heading_black_thin">Sub Department</span>
                                                </td>

                                                <td>

                                                  <asp:DropDownList ID="ddldept" ClientIDMode="Static" runat="server" CssClass="ddl"></asp:DropDownList>
                                <cc1:CascadingDropDown ID="cddDdlSubDepartments" runat="server" Category="SubDepartment" EmptyText="All Sub-Departments" LoadingText="Loading Sub_Departments" ParentControlID="ddlpdept" SelectedValue="0" PromptText="All Sub-Departments" TargetControlID="ddldept" ServiceMethod="GetSubDepartments" PromptValue="0" EmptyValue="0"></cc1:CascadingDropDown>



                                                    <asp:TextBox ID="txtempdesc" Visible="false" runat="server" CssClass="req" Width="270px" AutoPostBack="true" OnTextChanged="txtempdesc_TextChanged"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtempdesc" ServiceMethod="getemployeecitywisewithInactives" CompletionSetCount="100"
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
                                            

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Text="View Pay Slip" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <%-- <asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />--%>
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                </div>
                            </td>
                        </tr>
                    </table>
                    <div id="departDiv" runat="server" width="90%" visible="false" style="overflow: auto; height: 300px;">

                        <asp:GridView runat="server" ID="grdDepart" Width="50%"
                            ShowHeaderWhenEmpty="True"
                            ShowFooter="True" CellPadding="4" CellSpacing="2"
                            CssClass="Grid"
                            AlternatingRowStyle-CssClass="alt"
                            PagerStyle-CssClass="pgr" AutoGenerateColumns="False">
                            <Columns>
                                <asp:TemplateField HeaderText="Empolyee No">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lblEmpNo" Text='<%#Eval("EMP_NO") %>' runat="server" OnClick="lblEmpNo_Click" ForeColor="#3333FF" />
                                    </ItemTemplate>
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
                                <span class="boldLabl">Bank / Cheque</span>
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
                                <span class="boldLabl">Cash</span>
                            </td>

                            <td>

                                <asp:Label ID="lblCashAmount" runat="server" CssClass="boldLabl">
                                </asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="width: 50%; vertical-align: top">
                                <asp:GridView runat="server"
                                    Width="100%"
                                    ID="grdAllownceDeductioin"
                                    ShowHeaderWhenEmpty="True"
                                    ShowFooter="True" CellPadding="4" CellSpacing="2"
                                    CssClass="Grid"
                                    AlternatingRowStyle-CssClass="alt"
                                    PagerStyle-CssClass="pgr" AutoGenerateColumns="False">
                                    <Columns>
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
                                    </Columns>
                                </asp:GridView>
                            </td>
                            <td colspan="2" style="width: 50%; vertical-align: top">

                                <asp:GridView runat="server" Width="100%"
                                    ID="grdCommissions"
                                    ShowHeaderWhenEmpty="True"
                                    ShowFooter="True" CellPadding="4" CellSpacing="2"
                                    CssClass="Grid"
                                    AlternatingRowStyle-CssClass="alt"
                                    PagerStyle-CssClass="pgr" AutoGenerateColumns="False">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Commissions">
                                            <ItemTemplate>
                                                <asp:Label Text='<%#Eval("Name") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Amount">
                                            <ItemTemplate>
                                                <asp:Label Text='<%#Eval("Value") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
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
