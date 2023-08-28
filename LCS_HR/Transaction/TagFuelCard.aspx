<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="TagFuelCard.aspx.cs" Inherits="Transaction_TagFuelCard" %>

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
                                        <table width="650" border="0" cellpadding="0" cellspacing="0">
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
                            <td valign="top" width="56%" style="padding-right: 10px;">


                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false" OnPageIndexChanging="dg1_PageIndexChanging" AllowPaging="true" PageSize="12"
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Code" SortExpression="code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkgbrid" runat="server" Text='<%#Eval("Code") %>' OnClick="bid_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee" SortExpression="Name" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("Name") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee No" SortExpression="emp_no" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text='<%#Eval("emp_no") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Fuel_Card_Number" SortExpression="FuelCardNo"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFuelCard" runat="server" Text='<%#Eval("FuelCardNo") %>'  Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="FuelCardName" SortExpression="FuelCardName"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text='<%#Eval("FuelCardName") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                          <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Card_Limit" SortExpression="CardLimit"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label runat="server" Text='<%#Eval("CardLimit") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        
                                        
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="From" SortExpression="FromDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblFromDate" runat="server" Text='<%#Eval("FromDate") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="To" SortExpression="ToDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblToDate" runat="server" Text='<%#Eval("ToDate") %>'></asp:Label>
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
                                                    <asp:TextBox ID="txtCode"      runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <span id="spanEmployee" class="heading_black_thin">Employee</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ClientIDMode="Static" ID="txtEmployeeDescription" runat="server" CssClass="req"      AutoPostBack="false"></asp:TextBox>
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
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtEmployeeCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" /></td>

                                            </tr>
                                          
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblfromdate" class="heading_black_thin">From Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtFromDate"  runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_FromDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtFromDate">
                                                    </cc1:CalendarExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanToDate" class="heading_black_thin">To Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtToDate"  runat="server" AutoPostBack="false" Enabled="false" />
                                                    <%--<asp:CheckBox ID="checkBxEndDate" Text="PT End" runat="server" Checked="false" Enabled="false" CssClass="checkbox" Width="100px" OnCheckedChanged="checkBxEndDate_CheckedChanged" AutoPostBack="true" />--%>
                                                    <cc1:CalendarExtender ID="_ToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtToDate">
                                                    </cc1:CalendarExtender>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanFuelDays" class="heading_black_thin">Fuel Mode</span>
                                                </td>
                                                <td>
                                                     <asp:DropDownList ID="ddlFuelMode"  Width="270px" runat="server" CssClass="ddl" ></asp:DropDownList>
                                                 
                                                </td>
                                            </tr>
                                            
                                             <tr>
                                                <td class="fCaption">
                                                    <span   class="heading_black_thin" runat="server">Litre</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtLitreValue" runat="server" CssClass="req" Width="270px" MaxLength="5" AutoPostBack="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvtxtLitreValue" ControlToValidate="txtLitreValue" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />

                                                </td>
                                             </tr>


                                             <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Fuel Company</span>
                                                </td>
                                                <td>
                                                     <asp:DropDownList ID="ddlFuelCompany"  Width="270px" runat="server" CssClass="ddl" ></asp:DropDownList>
                                                 
                                                </td>
                                            </tr>





                      

                          <tr>
                            <td class="fCaption">
                                <span  class="heading_black_thin">Card No</span>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCardNo"  runat="server" Width="270px" MaxLength="25"></asp:TextBox>

                            </td>
                        </tr>

                         <tr>
                            <td class="fCaption">
                                <span  class="heading_black_thin">Card Name</span>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCardName" runat="server"  Width="270px" MaxLength="35"></asp:TextBox>

                            </td>
                        </tr>
  <tr>
                            <td class="fCaption">
                                <span id="spanComments" class="heading_black_thin">Comments</span>
                            </td>
                            <td>
                                <asp:TextBox ID="txtComments" runat="server" Width="270px" MaxLength="45" AutoPostBack="false"></asp:TextBox>

                            </td>
                        </tr>
                        <tr id="trUploader" runat="server" visible="false">
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Excel File In CSV</span>
                                                </td>
                                                <td>
                                                
                                                     <cc1:AjaxFileUpload ID="bulkFuelTransactionFile" runat="server" 
                                                        MaximumNumberOfFiles="1" OnUploadComplete="bulkFuelTransactionFile_UploadComplete" />
                                                   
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
                    <table>
                        <tr>
                            <td>
                                <label>Note: </label>
                                <br />
                                <label>
                                    * While entering a new Fuel Detail for an employee :                                    
                                    <br />1)Update ToDate for the last record.Don't change any other field.
                                    <br />2)Enter a new record.
                                </label>
                                <label>
                                    * Record with empty ToDate will be considered as employee's current Fuel Card record.
                                </label>
                                <br />
                            </td>
                        </tr>
                    </table>

                   

                    </td>
                        </tr>
                    </table>
                     <br />
                    <div id="RPTDiv" style="max-height: 800px;overflow-y: scroll;">
                     <asp:Repeater ID="BDFuelTransactionRepeater" runat="server"  OnItemCommand="BDFuelTransactionRepeater_ItemCommand">  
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

