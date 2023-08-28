<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Hrms_Employee_Salary.aspx.cs" Inherits="Transaction_Hrms_Employee_Salary"
    MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=dg1.ClientID %>').Scrollable({
                ScrollHeight: $(document).height() / 2,
                IsInUpdatePanel: true
            });
        });

        function pageLoad() {


            $('#txtEmployeeDescription').blur(function () {
                var result = $('#txtEmployeeDescription').val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {

                        $.ajax({
                            url: "../WebServices/GLService.asmx/EmployeeExists",
                            data: "{ 'description': '" + result[0].split('~')[1] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    $('#txtEmployeeCode').val('');
                                    $('#txtEmployeeDescription').val('');

                                } else {
                                    $('#txtEmployeeDescription').val(result[0].split('~')[1]);
                                    $('#txtEmployeeCode').val(result[1]);

                                }
                            }
                        });


                    }
                    else {
                        var description = $('#txtEmployeeDescription').val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/EmployeeExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + $('#txtEmployeeCode').val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        $('#txtEmployeeCode').val('');
                                        $('#txtEmployeeDescription').val('');

                                    }
                                }
                            });
                        } else {
                            $('#txtEmployeeCode').val('');
                            $('#txtEmployeeDescription').val('');

                        }
                    }

                }
                else {
                    $('#txtEmployeeCode').val('');
                    $('#txtEmployeeDescription').val('');
                }
            });



            $('#txtEmployeeDescription').change(function () {
                var result = $('#txtEmployeeDescription').val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {

                        $.ajax({
                            url: "../WebServices/GLService.asmx/EmployeeExists",
                            data: "{ 'description': '" + result[0].split('~')[1] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    $('#txtEmployeeCode').val('');
                                    $('#txtEmployeeDescription').val('');

                                } else {
                                    $('#txtEmployeeDescription').val(result[0].split('~')[1]);
                                    $('#txtEmployeeCode').val(result[1]);

                                }
                            }
                        });


                    }
                    else {
                        var description = $('#txtEmployeeDescription').val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/EmployeeExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + $('#txtEmployeeCode').val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        $('#txtEmployeeCode').val('');
                                        $('#txtEmployeeDescription').val('');

                                    }
                                }
                            });
                        } else {
                            $('#txtEmployeeCode').val('');
                            $('#txtEmployeeDescription').val('');

                        }
                    }

                }
                else {
                    $('#txtEmployeeCode').val('');
                    $('#txtEmployeeDescription').val('');
                }
            });


            $('#txtEmployeeDescriptionGrid').blur(function () {
                var result = $('#txtEmployeeDescriptionGrid').val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {

                        $.ajax({
                            url: "../WebServices/GLService.asmx/EmployeeExists",
                            data: "{ 'description': '" + result[0].split('~')[1] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    $('#txtEmployeeCodeGrid').val('');
                                    $('#txtEmployeeDescriptionGrid').val('');

                                } else {
                                    $('#txtEmployeeDescriptionGrid').val(result[0].split('~')[1]);
                                    $('#txtEmployeeCodeGrid').val(result[1]);

                                }
                            }
                        });


                    }
                    else {
                        var description = $('#txtEmployeeDescriptionGrid').val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/EmployeeExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + $('#txtEmployeeCodeGrid').val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        $('#txtEmployeeCodeGrid').val('');
                                        $('#txtEmployeeDescriptionGrid').val('');

                                    }
                                }
                            });
                        } else {
                            $('#txtEmployeeCodeGrid').val('');
                            $('#txtEmployeeDescriptionGrid').val('');

                        }
                    }

                }
                else {
                    $('#txtEmployeeCodeGrid').val('');
                    $('#txtEmployeeDescriptionGrid').val('');
                }
            });



            $('#txtEmployeeDescriptionGrid').change(function () {
                var result = $('#txtEmployeeDescriptionGrid').val().split('|');
                if (result != undefined) {
                    if (result.length == 2) {

                        $.ajax({
                            url: "../WebServices/GLService.asmx/EmployeeExists",
                            data: "{ 'description': '" + result[0].split('~')[1] +
                                "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data) {
                                if (data.d == '0') {
                                    $('#txtEmployeeCodeGrid').val('');
                                    $('#txtEmployeeDescriptionGrid').val('');

                                } else {
                                    $('#txtEmployeeDescriptionGrid').val(result[0].split('~')[1]);
                                    $('#txtEmployeeCodeGrid').val(result[1]);

                                }
                            }
                        });


                    }
                    else {
                        var description = $('#txtEmployeeDescriptionGrid').val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/EmployeeExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + $('#txtEmployeeCodeGrid').val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        $('#txtEmployeeCodeGrid').val('');
                                        $('#txtEmployeeDescriptionGrid').val('');

                                    }
                                }
                            });
                        } else {
                            $('#txtEmployeeCodeGrid').val('');
                            $('#txtEmployeeDescriptionGrid').val('');

                        }
                    }

                }
                else {
                    $('#txtEmployeeCodeGrid').val('');
                    $('#txtEmployeeDescriptionGrid').val('');
                }
            });


            $('#txtFixBasicSalary').keyup(function () {

                debugger;
                var amt = $('#txtFixBasicSalary').val();
                if (amt != "" && amt != "0") {
                    amt = parseInt(amt);

                    if (amt >= 40000) {
                        var basicsalary = ((amt * 65) / 100);
                        var allownceAmount = amt - basicsalary;
                        var houseRent = ((basicsalary * 30) / 100);
                        var medical = ((basicsalary * 10) / 100);
                        var utility = allownceAmount - (houseRent + medical);
                        var grossTotal = basicsalary + houseRent + medical + utility;

                        $('#txtbasicsalary').val(basicsalary);
                        $('#txtHouseRent').val(houseRent);
                        $('#txtMedical').val(medical);
                        $('#txtUtility').val(utility);
                        $('#txtGrossSalary').val(grossTotal);
                    }
                    else {

                        $('#txtbasicsalary').val(amt);
                        $('#txtHouseRent').val('0');
                        $('#txtMedical').val('0');
                        $('#txtUtility').val('0');
                        $('#txtGrossSalary').val(amt);
                    }
                }
                else {

                    $('#txtbasicsalary').val('0');
                    $('#txtHouseRent').val('0');
                    $('#txtMedical').val('0');
                    $('#txtUtility').val('0');
                    $('#txtGrossSalary').val('0');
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
                                        <table width="750px" border="0" cellpadding="0" cellspacing="0">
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
                                                    <td>
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" Enabled="true" OnClick="btnSearch_Click" />
                                                        <asp:Button ID="btnClearSearch" runat="server" Text="Clear Search" Enabled="true" /></td>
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
                            <td valign="top" width="70%" style="padding-right: 10px;">


                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="12"
                                    Width="100%" ShowHeader="true" ShowFooter="true" CssClass="tablesorter"  OnPageIndexChanging="dg1_PageIndexChanging" OnDataBound="dg1_DataBound" OnRowEditing="dg1_RowEditing"  
                                    OnRowCancelingEdit="dg1_RowCancelingEdit"
                                    >
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Code" SortExpression="ID" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblID" Visible="false" runat="server" Text='<%#Eval("ID") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>



                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee No" SortExpression="EMP_NO" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblName" runat="server" Text='<%#Eval("EMP_NO") %>'></asp:Label>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                               <!-- <asp:TextBox  ID="TxtEmpNo" runat="server" Text=''></asp:textbox> -->
                                                <asp:TextBox ID="txtEmployeeDescriptionGrid" ClientIDMode="Static" runat="server" CssClass="req" Width="100px" AutoPostBack="false"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescriptionGrid" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                        TargetControlID="txtEmployeeDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                   

                                                     <asp:TextBox Visible="true" ID="txtEmployeeCodeGrid" ClientIDMode="Static" runat="server" CssClass="req" Width="100px" Enabled="false"></asp:TextBox>
                                                  <!--  <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtEmployeeCodeGrid" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" /> -->
                                                     
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Allownce" SortExpression="Allownce" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text='<%#Eval("Allownce") %>'></asp:Label>
                                            </ItemTemplate>

                                             <EditItemTemplate>  
                                                           <asp:DropDownList ID="DDAllowncesEdit" runat="server" CssClass="ddl" Width="120px" AppendDataBoundItems="true"
                                                            ValidationGroup="Search">
                                                            <asp:ListItem>All</asp:ListItem>
                                                        </asp:DropDownList>
                                               </EditItemTemplate> 

                                             <FooterTemplate>
                                                 <asp:DropDownList ID="DDAllownces" runat="server" CssClass="ddl" Width="120px" AppendDataBoundItems="true"
                                                            ValidationGroup="Search">
                                                            <asp:ListItem>All</asp:ListItem>
                                                        </asp:DropDownList>
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Amount" SortExpression="Amount" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSalaryAmount" runat="server" Text='<%#Eval("Amount") %>'></asp:Label>
                                            </ItemTemplate>
                                                <EditItemTemplate>  
                                                           <asp:TextBox ID="TxtSalaryAmountEdit" runat="server" Text='<%#Eval("Amount") %>'></asp:TextBox>
                                               </EditItemTemplate> 


                                            <FooterTemplate>
                                                 <asp:TextBox  ID="TxtAmount" runat="server" ></asp:textbox>
                                            </FooterTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Comments" SortExpression="Comments" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("Comments") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>

                                            <EditItemTemplate>  
                                                           <asp:TextBox ID="TxtCommentsEdit" runat="server" Text='<%#Eval("Comments") %>'></asp:TextBox>
                                               </EditItemTemplate> 

                                             <FooterTemplate>
                                                 <asp:TextBox  ID="TxtComments" runat="server" ></asp:textbox>
                                            </FooterTemplate>
                                        </asp:TemplateField>



                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Is Active" SortExpression="IsActive" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAmtCash" runat="server" Text='<%#Eval("IsActive") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                            <EditItemTemplate>  
                                                           <asp:CheckBox Text="Is Active" ID="IsActiveCheckEdit" runat="server" />
                                               </EditItemTemplate> 


                                             <EditItemTemplate>  
                                                           <asp:CheckBox Text="Is Active" ID="IsActiveCheck" runat="server" />
                                               </EditItemTemplate> 

                                            <FooterTemplate>
                                                <asp:CheckBox Text="Is Active" ID="IsActiveCheck" runat="server" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="User" SortExpression="Created_By" HeaderStyle-HorizontalAlign="left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIncrementAmount" runat="server" Text='<%#Eval("Created_By") %>'></asp:Label>
                                            </ItemTemplate>
                                             <FooterTemplate>
                                                <asp:LinkButton ID="linkAdd" runat="server"  Text="ADD" onclick="bid_Click"/> 
                                            </FooterTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <ItemTemplate>  
                                            <asp:LinkButton ID="btn_Edit" runat="server" Text="EDIT" CommandName="Edit" />  
                                              </ItemTemplate> 
                                             <EditItemTemplate>  
                                        <asp:LinkButton ID="btn_Update" runat="server" Text="UPDATE" CommandName="Update"/>  
                                         <asp:LinkButton ID="btn_Cancel" runat="server" Text="CANCEL" CommandName="Cancel"/>  
                                        </EditItemTemplate>  
                                        </asp:TemplateField>


                                    </Columns>
                                </asp:GridView>

                            </td>
                            <td style="vertical-align: baseline;">
                                <fieldset>
                                    <legend>Entry</legend>

                                    <table class="formTable" width="100%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCode" class="heading_black_thin">Code</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtSalaryDetailCode" runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <span id="spanEmployee" class="heading_black_thin">Employee</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEmployeeDescription" ClientIDMode="Static" runat="server" CssClass="req" Width="270px" AutoPostBack="false"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescription" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                        TargetControlID="txtEmployeeDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ID="txtEmployeeCode" ClientIDMode="Static" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtEmployeeCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />


                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Employee Salary</span>
                                                </td>

                                                <td>
                                                    <asp:TextBox ID="txtFixBasicSalary" runat="server" ClientIDMode="Static" Width="190px" MaxLength="45" CssClass="req"></asp:TextBox>


                                                </td>

                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Basic Salary</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ClientIDMode="Static" ID="txtbasicsalary" runat="server" Text="0" CssClass="req" Width="150px" Enabled="false"></asp:TextBox>
                                                </td>

                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">House Rent</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ClientIDMode="Static" ID="txtHouseRent" runat="server" Width="150px" Enabled="false"></asp:TextBox>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Medical</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ClientIDMode="Static" ID="txtMedical" runat="server" Width="150px" Enabled="false"></asp:TextBox>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Utility</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ClientIDMode="Static" ID="txtUtility" runat="server" Width="150px" Enabled="false"></asp:TextBox>
                                                </td>

                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span class="heading_black_thin">Gross Salary</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ClientIDMode="Static" ID="txtGrossSalary" runat="server" Text="0" CssClass="req" Width="150px" Enabled="false"></asp:TextBox>
                                                </td>

                                            </tr>

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnsave" runat="server" Text="Save" ValidationGroup="vg" OnClick="btnsave_Click" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                </div>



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
