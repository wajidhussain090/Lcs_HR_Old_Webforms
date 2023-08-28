<%@ Page Title="Penalty/Fine" Language="C#" AutoEventWireup="true" CodeFile="Penalty_Fine.aspx.cs" Inherits="Penalty_Fine" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=dg1.ClientID %>').Scrollable({
                ScrollHeight: $(document).height() / 2,
                IsInUpdatePanel: true
            });
        });
        function pageLoad() {

            $('#<%=txtAmount.ClientID%>').numeric({ decimalPlaces: 2 });
        }



    </script>
    <style>
        .link-container  {
   
    border:2px solid #800;min-width:24%;max-width:24%;float:left ;margin:5px;
  }
        .link-container:hover {
    background: #f3ecec;
  }
        .circle { 
   width: 40px;
   height: 40px;
   background: #cd6e1f; 
   -moz-border-radius: 70px; 
   -webkit-border-radius: 70px; 
   border-radius: 70px;
   color:#fff;
   line-height:40px;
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
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" Enabled="true" OnClick="btnSearch_click" />
                                                        <asp:Button ID="btnClearSearch" runat="server" Text="Clear Search" Enabled="true" OnClick="btnClearSearch_Click" />
                                                    </td>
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
                            <td valign="top" width="55%" style="padding-right: 10px;">


                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false"  OnPageIndexChanging="dg1_PageIndexChanging" AllowPaging="true" PageSize="12"
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true" OnRowDataBound="dg1_RowDataBound" >
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Code" SortExpression="ID" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkgbrid" runat="server" Text='<%#Eval("ID") %>' OnClick="bid_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee No" SortExpression="Code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmp_no" runat="server" Text='<%#Eval("Code") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee" SortExpression="Employee" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("Employee") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Mode" SortExpression="flag" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblType" runat="server" Text='<%#Eval("flag") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Type" SortExpression="Type" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblttype" runat="server" Text='<%#Eval("type") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Amount" SortExpression="amount" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAmount" runat="server" Text='<%#Eval("amount") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Fine Date" SortExpression="FineDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFineDate" runat="server" Text='<%#Eval("FineDate") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                          <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Creator"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCreator" runat="server" Text='<%#Eval("UserName") %>' Visible="TRUE"></asp:Label>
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
                                                    <span id="ctl00_cphMainContent_lblTown" class="heading_black_thin">Code</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtCode" Width="270px" runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblvouchermode" class="heading_black_thin">Mode</span>
                                                </td>
                                                <td>
                                                    <asp:RadioButton ID="rbEmployeeWise" runat="server" AutoPostBack="true" Text="Employee Wise" OnCheckedChanged="emp_CheckedChanged" GroupName="mode2" Checked="true" />
                                                    <asp:RadioButton ID="rbDepartmetWise" runat="server" AutoPostBack="true" GroupName="mode2" Text="Department Wise" OnCheckedChanged="dept_CheckedChanged" />
                                                </td>
                                            </tr>
                                            <div id="divDeptDDLS" runat="server">
                                            
                                                <tr>
                                               <td class="fCaption">
                                                    <span  runat="server" class="heading_black_thin">Division</span>
                                                </td>
                                                <td>
                                                      <asp:DropDownList ID="ddlBU" runat="server" ClientIDMode="Static" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="ddlBU_SelectedIndexChanged"></asp:DropDownList>
                           <%-- <cc1:CascadingDropDown ID="cdddlBU" runat="server" Category="BUnit" EmptyText="No Division Found" LoadingText="Loading Division" PromptText="Select Division" SelectedValue="0" ServiceMethod="GetBU" TargetControlID="ddlBU" PromptValue="0" EmptyValue="0" UseContextKey="True" ></cc1:CascadingDropDown>--%>
                                   
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblvouchertype" runat="server" class="heading_black_thin">Department</span>
                                                </td>

                                                <td>
                                                    <asp:DropDownList ID="ddldept" ClientIDMode="Static" runat="server"  AutoPostBack="true" OnSelectedIndexChanged="ddldept_SelectedIndexChanged" CssClass="ddl"></asp:DropDownList>
                           <%-- <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" ParentControlID="ddlBU" EmptyText="Select Department" LoadingText="Loading Departments" SelectedValue="0" PromptText="Select Department" TargetControlID="ddldept" ServiceMethod="GetDepartments" PromptValue="0" EmptyValue="0"></cc1:CascadingDropDown>--%>
                               
                                                </td>
                                            </tr>
                                            
                                            <tr>
                                               <td class="fCaption">
                                                    <span  runat="server" class="heading_black_thin">Sub-Department</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlSubDepartments" ClientIDMode="Static" runat="server" CssClass="ddl"></asp:DropDownList>
                               <%-- <cc1:CascadingDropDown ID="cddDdlSubDepartments" runat="server" Category="SubDepartment" EmptyText="Select Sub-Departments" LoadingText="Loading Sub_Departments" ParentControlID="ddldept" SelectedValue="0" PromptText="Select Sub-Departments" TargetControlID="ddlSubDepartments" ServiceMethod="GetSubDepartments" PromptValue="0" EmptyValue="0"></cc1:CascadingDropDown>--%>

                                                </td>
                                            </tr>

                                            </div>


                                            <tr id="divEmployee" runat="server">
                                                <td class="fCaption">
                                                    <span id="lblEntryType" runat="server" class="heading_black_thin">Employee</span>
                                                </td>

                                                <td>

                                                  


                                                    <asp:TextBox ID="txtempdesc" runat="server" CssClass="req" Width="230px" AutoPostBack="true" OnTextChanged="txtempdesc_TextChanged" />
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtempdesc" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                        TargetControlID="txtempdesc"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ID="txtempcode"  runat="server" CssClass="req" Width="100px" Enabled="false"></asp:TextBox>
                                                   <%-- <asp:RequiredFieldValidator ID="rfvemp" ControlToValidate="txtempcode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />
                                                    <asp:RequiredFieldValidator ID="rfvdept" ErrorMessage="Required" ControlToValidate="ddldept" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />--%>
                                                </td>
                                            </tr>










                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanpaymode" class="heading_black_thin">Type</span>
                                                </td>
                                                <td>
                                                     <asp:DropDownList ID="ddlType" runat="server" CssClass="ddl req">
                                              <%--          <asp:ListItem Text="Please Select" Value="00" Selected="True" />
                                                        <asp:ListItem Text="Penalty" Value="PF" />
                                                        <asp:ListItem Text="Late" Value="LT" />
                                                        <asp:ListItem Text="Short Payment" Value="SP" />
                                                         <asp:ListItem Text="Mishandling" Value="MH" />
                                                         <asp:ListItem Text="Dresscode" Value="DC" />
                                                         <asp:ListItem Text="Misconduct" Value="MC" />--%>
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlType" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                    <%--<asp:RadioButton ID="rdbPenalty" runat="server"  GroupName="mode" Text="Penalty" Checked="true"/>
                                                    <asp:RadioButton ID="rdbCOD" runat="server"  Text="COD" GroupName="mode" Checked="false" />
                                                    <asp:RadioButton ID="rdbLate" runat="server"  Text="Late" GroupName="mode" Checked="false" />--%>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanFineDate" class="heading_black_thin">Fine Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtRequestDate" Width="100px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_requestDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtRequestDate">
                                                    </cc1:CalendarExtender>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanAmount" class="heading_black_thin">Fine Amount</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAmount" runat="server" Width="270px" MaxLength="12" AutoPostBack="false" CssClass="req"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvtxtAmount" ControlToValidate="txtAmount" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />

                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanReason" class="heading_black_thin">Reason</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtReason" runat="server" Width="270px" MaxLength="45" AutoPostBack="false" CssClass="req"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtReason" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />

                                                </td>
                                            </tr>

                                              <tr id="trUploader" runat="server" >
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Excel File In CSV</span>
                                                </td>
                                                <td>
                                                
                                                     <cc1:AjaxFileUpload ID="bulkExtraFile" runat="server" 
                                                        MaximumNumberOfFiles="1" OnUploadComplete="bulkExtraFile_UploadComplete" />
                                                   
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
                                     <asp:Button ID="btnBulkUpload" runat="server" Text="Bulk Insert" Enabled="true" OnClick="btnBulkUpload_Click" />
                                     <asp:Button ID="btnBulkDelete" runat="server" Text="Bulk Delete" Enabled="true" OnClick="btnBulkDelete_Click" />
                                </div>



                            </td>
                        </tr>

                 


                    </table>
                    <br />
                    <div id="RPTDiv" style="max-height: 800px;overflow-y: scroll;">
                     <asp:Repeater ID="BDRepeater" runat="server"  OnItemCommand="BDRepeater_ItemCommand">  
            <ItemTemplate>  
   
                <div >  
                    <table class="link-container">  
                        <tr>  
                            <th> <h3 class="circle"> <asp:Label ID="lblRowNumber" Text='<%# Container.ItemIndex + 1 %>' runat="server" /></h3></th>  
                        </tr>  
                        <tr style="font-size: 15px;">  
                            <td style="padding-left: 5px;">Records</td>  
                            <td><%#Eval("Records")%></td>  
                        </tr>  
                        <tr style="font-size: 15px;">  
                            <td style="padding-left: 5px;">CreatedBy</td>  
                            <td><%#Eval("CreatedBy")%></td>  
                        </tr>  
                        <tr style="font-size: 15px;">  
                            <td style="padding-left: 5px;">Created_Date</td>  
                            <td><%#Eval("Created_Date", "{0:yyyy-MM-dd HH:MM:ss}")%></td>  
                        </tr>  
                      
                        <tr>  
                     
                            <td> <asp:Button ID="btnDownload" runat="server" style="background:green;"  Text="Download" CommandName="Download" CommandArgument='<%# Eval("userID") + "," + Eval("Created_Date", "{0:yyyy-MM-dd HH:MM:ss}")%>' /></td> 
                            <td> <asp:Button ID="btnDel" runat="server" style="background:red;" Text="Delete" CommandName="Delete" CommandArgument='<%# Eval("userID") + "," + Eval("Created_Date", "{0:yyyy-MM-dd HH:MM:ss}")%>' /></td> 
                        </tr>  
                    </table>  
                </div>  
            </ItemTemplate>  
                       </asp:Repeater>
                    </div>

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
