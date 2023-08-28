<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Hrms_Allownces_Deduction_Detail.aspx.cs" Inherits="Setup_Hrms_Allownces_Deduction_Detail" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>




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
                                                    <td><asp:Button ID="btnSearch" runat="server" Text="Search" Enabled="true" OnClick="btnSearch_Click"  /></td>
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


                                <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false"  AllowPaging="true" PageSize="12"
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="ID" SortExpression="ID" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkgbrid" runat="server" Text='<%#Eval("ID") %>' OnClick="bid_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                         <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Type" SortExpression="Type" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" >
                                            <ItemTemplate>
                                                <asp:label ID="lblCodeID" runat="server" Text='<%#Eval("Type") %>'  ></asp:label>
                                            </ItemTemplate>

                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="AD Code" SortExpression="ADCode" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCodeType" runat="server" Text='<%#Eval("ADCode") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Full Name" SortExpression="FullName" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescription" runat="server" Text='<%#Eval("FullName") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="User" SortExpression="Created_By" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUser" runat="server" Text='<%#Eval("Created_By") %>' Visible="TRUE"></asp:Label>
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
                                                    <asp:TextBox ID="txtID" runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>
                                          
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDes11c" class="heading_black_thin">Allownces Type</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="AdCodesTypeDD" runat="server" CssClass="ddl" OnSelectedIndexChanged="AdCodesTypeDD_SelectedIndexChanged" AutoPostBack="true" >
                                                        <asp:ListItem Selected="True" Value="00">Please Select</asp:ListItem>
                                                        <asp:ListItem Value="A">Allowance</asp:ListItem>
                                                        <asp:ListItem Value="D">Deduction</asp:ListItem>
                                                        <asp:ListItem Value="R">Reburment</asp:ListItem>
                                                        <asp:ListItem Value="FIx">Reburment</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="AdCodesTypeDD" InitialValue="00" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="AdCode" class="heading_black_thin">AD Code</span>
                                                </td>
                                                <td>
                                                       <asp:TextBox ID="TxtAdCode" runat="server" CssClass="req" Width="190px" MaxLength="10"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="TxtAdCode" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                    
                                                </td>
                                            </tr>

                                             <tr>
                                                <td class="fCaption">
                                                    <span id="Name" class="heading_black_thin">Full Name</span>
                                                </td>
                                                <td>
                                                       <asp:TextBox ID="TxtName" runat="server" CssClass="req" Width="190px" MaxLength="10"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="TxtName" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                    
                                                </td>
                                            </tr>

                                             <tr>
                                              
                                                <td class="fCaption">
                                                
                                                </td>

                                                 <td>
                                                     <asp:CheckBox ID="IsTaxFlag" runat="server"  Text="Tax Flag"/>
                                                </td>
                                                 <td>
                                                     <asp:CheckBox ID="OverTimeFlag" runat="server"  Text="Overtime Flag"/>
                                                </td>
                                                  
                                                 
                                            </tr>
                                            
                                             <tr>
                                                <td class="fCaption">
                                                
                                                </td>

                                                  <td>
                                                     <asp:CheckBox ID="IsExcludeAbsent" runat="server"  Text="Is Exclude Absent"/>
                                                </td>
                                                 <td>
                                                     <asp:CheckBox ID="IsPayslipView" runat="server"  Text="Pay Slip Visible"/>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                
                                                </td>

                                                 
                                                 <td>
                                                     <asp:CheckBox ID="IsActive" runat="server"  Text="Is Active"/>
                                                </td>
                                            </tr>


                                             <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Payment Mode</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="Payment_Mode" runat="server" CssClass="ddl">
                                                        <asp:ListItem Selected="True" Value="00">Please Select</asp:ListItem>
                                                        <asp:ListItem Value="C">C</asp:ListItem>
                                                        <asp:ListItem Value="F">F</asp:ListItem>
                                                        <asp:ListItem Value="B">B</asp:ListItem>
                                                       
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="Payment_Mode" InitialValue="00" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                            </tr>

                                              <tr id="comtr">
                                                <td class="fCaption" id="comID">
                                                    <span runat="server" ID="commissionRate" class="heading_black_thin">Commisions Rate</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="CommissionRateDD" runat="server" CssClass="ddl">
                                                        <asp:ListItem Selected="True" Value="00">Please Select</asp:ListItem>
                                                        <asp:ListItem Value="A">Allowance</asp:ListItem>
                                                        <asp:ListItem Value="D">Deduction</asp:ListItem>
                                                        <asp:ListItem Value="R">Reburment</asp:ListItem>
                                                        <asp:ListItem Value="FIx">Reburment</asp:ListItem>
                                                    </asp:DropDownList>
                                                    
                                                </td>
                                            </tr>
                                             <tr>
                                                <td class="fCaption">
                                                    <span id="Comments" class="heading_black_thin">Comments</span>
                                                </td>
                                                <td>
                                                       <asp:TextBox ID="TxtComments" runat="server"  Width="190px" MaxLength="1000" ></asp:TextBox>
                                                  
                                                    
                                                </td>
                                            </tr>
                                       
                                           

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="Editmode" Value="0" runat="server" />
                                    <asp:Button ID="btnsave" runat="server" Text="Save"  ValidationGroup="vg" OnClick="btnsave_Click" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Update"  Enabled="true" ValidationGroup="vg" OnClick="btnupdate_Click" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete"  OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click"  />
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