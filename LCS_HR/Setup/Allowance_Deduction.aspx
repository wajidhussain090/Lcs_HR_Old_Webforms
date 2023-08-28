<%@ Page Title="Allowance & Deduction" Language="C#" AutoEventWireup="true" CodeFile="Allowance_Deduction.aspx.cs" Inherits="allowance_deduction" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=dg1.ClientID %>').Scrollable({
                ScrollHeight: $(document).height() / 2,
                IsInUpdatePanel: true
            });
        });
        function pageLoad() {
            $('#txtDepartmentDescription').blur(function () {

                var result = $('#txtDepartmentDescription').val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {
                        $('#txtDepartmentDescription').val(result[0]);
                        $('#txtDepartmentCode').val(result[1]);

                    }
                    else {
                        var description = $('#txtDepartmentDescription').val();
                        if (description.indexOf('Use wildcard') == -1) {

                        } else {
                            description = "";
                        }
                        $.ajax({
                            url: "../WebServices/GLService.asmx/DepartmentExists",
                            data: "{ 'description': '" + description +
                                "', 'id': '" + $('#txtDepartmentCode').val() + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    $('#txtDepartmentCode').val('');
                                    $('#txtDepartmentDescription').val('');
                                }
                            }
                        });
                    }

                }
                else {
                    $('#txtDepartmentCode').val('');

                }
            });
        }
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
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="ID" SortExpression="CODE" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkgbrid" runat="server" Text='<%#Eval("CODE") %>' OnClick="bid_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Full Name" SortExpression="FullName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblfname" runat="server" Text='<%#Eval("FullName") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Short Name" SortExpression="ShortName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblsname" runat="server" Text='<%#Eval("ShortName") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Type" SortExpression="TYPE" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lbltype" runat="server" Text='<%#Eval("TYPE") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Percent" SortExpression="Pct_Amount" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblpercent" runat="server" Text='<%#Eval("Pct_Amount") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Fixed" SortExpression="Fix_Amount" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblfixed" runat="server" Text='<%#Eval("Fix_Amount") %>'></asp:Label>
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
                                                    <span id="ctl00_cphMainContent_lblTown" class="heading_black_thin">ID</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtbranchid" runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblbranchcode" class="heading_black_thin">Full Name</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtfname" runat="server" CssClass="req" Width="190px" MaxLength="45"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtfname" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>


                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDesc" class="heading_black_thin">Short Name</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtsname" runat="server"  Width="190px" MaxLength="10" OnTextChanged="txtsname_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDes11c" class="heading_black_thin">Type</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddltype" runat="server" CssClass="ddl">
                                                        <asp:ListItem Selected="True" Value="00">Please Select</asp:ListItem>
                                                        <asp:ListItem Value="A">Allowance</asp:ListItem>
                                                        <asp:ListItem Value="D">Deduction</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="ddltype" InitialValue="00" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                              <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDes11c" class="heading_black_thin">GLCODE</span>
                                                </td>
                                                <td>
                                                   <asp:TextBox ID="txtglcode" runat="server" CssClass="req" Width="190px" MaxLength="5"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtglcode" InitialValue="00" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                   <asp:RegularExpressionValidator ID="RegularExpressionValidator1"
                                                        ControlToValidate="txtglcode" runat="server"
                                                        ErrorMessage="Only Numbers allowed" ForeColor="Red"
                                                        ValidationExpression="\d+">
                                                    </asp:RegularExpressionValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDesc" class="heading_black_thin">Percentage</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtpercent" runat="server" CssClass="req" Width="190px" MaxLength="9" Text="0"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtpercent" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDesc" class="heading_black_thin">Fixed Amount</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtfixed" runat="server" CssClass="req" Width="190px" MaxLength="9" Text="0"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtfixed" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDesc22" class="heading_black_thin">Exclude on Absent</span>
                                                </td>
                                                <td>
                                                     <asp:RadioButton ID="chkQuarter" Text="Quaterly" runat="server" GroupName="deduction" />
                                                    <asp:RadioButton ID="chkMonth" Text="Monthly" runat="server" GroupName="deduction" Checked="true" />
                                                    <asp:RadioButton ID="chkNone" Text="None" runat="server" GroupName="deduction" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDesc" class="heading_black_thin">Apply to</span>
                                                </td>
                                                <td>
                                                    <asp:RadioButton ID="chkapply" Text="All" AutoPostBack="true" runat="server" GroupName="apply" OnCheckedChanged="chkdept_CheckedChanged" />
                                                    <asp:RadioButton ID="chkdept" Text="Department" AutoPostBack="true" runat="server" OnCheckedChanged="chkdept_CheckedChanged" GroupName="apply" />
                                                    <asp:RadioButton ID="chkind" Text="Individual" AutoPostBack="true" runat="server" OnCheckedChanged="chkdept_CheckedChanged" GroupName="apply" Checked="true" />
                                                    
                                                </td>
                                            </tr>
                                            <tr id="depttr" runat="server" visible="false">
                                                <td class="fCaption">
                                                    <span id="spanDepartment" class="heading_black_thin">Department</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ClientIDMode="Static" ID="txtDepartmentDescription" runat="server" CssClass="req" Width="270px" MaxLength="45" OnTextChanged="txtDepartmentDescription_TextChanged" AutoPostBack="false"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="acetxtDepartmentDescription" TargetControlID="txtDepartmentDescription" ServiceMethod="GetDepartments" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="txtwetxtDepartmentDescription" runat="server"
                                                        TargetControlID="txtDepartmentDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ClientIDMode="Static" ID="txtDepartmentCode" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvtxtDepartmentCode" ControlToValidate="txtDepartmentCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" /></td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDesc" class="heading_black_thin">Comments</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtcomments" runat="server"  Width="190px" MaxLength="45"></asp:TextBox>
                                                    
                                                </td>
                                            </tr>
                                            


                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="Editmode" Value="0" runat="server" />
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
