<%@ Page Title="Employee Show Cause / Warning" Language="C#" AutoEventWireup="true" CodeFile="EmployeeShowCause.aspx.cs" Inherits="EmployeeShowCause" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>


<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="../js/script.js"></script>
    <style type="text/css">
        .ruError {
            padding: 5px 5px 5px 20px;
            border: 1px solid #ef0000;
            background: #f9e8e8;
        }

        .ruErrorMessage {
            color: #ef0000;
            font-variant: small-caps;
            text-transform: lowercase;
            padding-bottom: 0;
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
                                                    <td>
                                                        <asp:Button ID="btnSearch" runat="server" Text="Search" Enabled="true" OnClick="btnSearch_click" /></td>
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
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true" OnRowDataBound="dg1_RowDataBound">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Code" SortExpression="code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkgbrid" runat="server" Text='<%#Eval("code") %>' OnClick="bid_Click"></asp:LinkButton>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee" SortExpression="Name" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("Name") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee No" SortExpression="Emp_No" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeNo" runat="server" Text='<%#Eval("Emp_No") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Type" SortExpression="ShowCause Type" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblShowCauseType" runat="server" Text='<%#Eval("Type") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Issue Date" SortExpression="IssueDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left" Visible="true">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIssueDate" runat="server" Text='<%#Eval("IssueDate") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Reply Date" SortExpression="ReplyDate" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReplyDate" runat="server" Text='<%#Eval("ReplyDate") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Comments" SortExpression="Comments" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblComments" runat="server" Text='<%#Eval("Comments") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Download" SortExpression="Download" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>

                                                <asp:ImageButton ID="lnkDownload" runat="server" Text="Download" OnClick="lnkDownload_Click" ImageUrl="~/images/downloads.png" Visible='<%#Convert.ToInt16(Eval("hasFile")==DBNull.Value?0:Eval("hasFile"))==1 %>' />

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
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTown" class="heading_black_thin">Code</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtCode" runat="server" CssClass="req" Width="270px" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <span id="spanEmployee" class="heading_black_thin">Employee</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEmployeeDescription" runat="server" CssClass="req" Width="270px" AutoPostBack="true" OnTextChanged="txtEmployeeDescription_TextChanged"></asp:TextBox>
                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescription" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                        TargetControlID="txtEmployeeDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ID="txtEmployeeCode" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtEmployeeCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" /></td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanShowCauseType" class="heading_black_thin">Show Cause / Warning </span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlShowCauseType" runat="server" AutoPostBack="false" CssClass="ddl" Width="270px">
                                                        <asp:ListItem Text="Please select a type" Value="00" />
                                                        <asp:ListItem Text="Warning" Value="Warning" />
                                                        <asp:ListItem Text="Type1" Value="T1" />
                                                        <asp:ListItem Text="Type2" Value="T2" />
                                                        <asp:ListItem Text="Type3" Value="T3" />
                                                    </asp:DropDownList></td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanReason" class="heading_black_thin">Reason</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox TextMode="MultiLine" ID="txtReason" runat="server" Width="400px" MaxLength="400" Height="70px"></asp:TextBox>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanFromDate" class="heading_black_thin">Issue Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtIssueDate" Width="100px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_issueDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtIssueDate">
                                                    </cc1:CalendarExtender>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanShowCauseReply" class="heading_black_thin">Show Cause Reply</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtShowCauseReply" runat="server" Width="400px" MaxLength="400" Height="70px" TextMode="MultiLine"></asp:TextBox>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanReplyDate" class="heading_black_thin">Reply Date</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtReplyDate" Width="100px" runat="server" ReadOnly="true" CssClass="req" AutoPostBack="false" />
                                                    <cc1:CalendarExtender ID="_replyDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                                        TargetControlID="txtReplyDate">
                                                    </cc1:CalendarExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanComments" class="heading_black_thin">Brief Detail</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtComments" runat="server" Width="400px" MaxLength="400" Height="70px" TextMode="MultiLine"></asp:TextBox>


                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblFileUpload" class="heading_black_thin">Document Upload</span>
                                                </td>

                                                <td>
                                                    <telerik:RadAsyncUpload ID="docUploader" runat="server" AllowedFileExtensions=".doc,.docx,.pdf,.jpeg,.bmp,.jpg,.gif" EnableViewState="true"
                                                        MaxFileInputsCount="<%$  AppSettings:PaDocsCount %>" MaxFileSize="<%$  AppSettings:PaDocsSize %>" PostbackTriggers="btnsave,btnupdate" TemporaryFileExpiration="00:04:00" ToolTip="File extension Supported are  (.doc,.docx,.pdf,jpeg,bmp,jpg,gif)" PersistConfiguration="True" UploadedFilesRendering="BelowFileInput"
                                                        OnClientValidationFailed="validationFailed" InputSize="30">
                                                        <FileFilters>

                                                            <telerik:FileFilter Description="Images(jpeg;jpg;gif)" Extensions="jpeg,jpg,gif" />
                                                            <telerik:FileFilter Description="Office Docs(doc,docx)" Extensions="doc,docx" />
                                                            <telerik:FileFilter Description="PDF(pdf)" Extensions="pdf" />


                                                        </FileFilters>
                                                    </telerik:RadAsyncUpload>
                                                </td>
                                            </tr>


                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="Editmode" Value="0" runat="server" />
                                    <asp:HiddenField ID="haveImage" Value="0" runat="server" />
                                    <asp:Button ID="btnsave" runat="server" Text="Save" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" runat="server" Text="Update" OnClick="btnupdate_Click" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClick="btndelete_Click" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                </div>



                            </td>
                        </tr>
                    </table>

                    <script type="text/javascript">
                        //<![CDATA[
                        Sys.Application.add_load(function () {
                            demo.initialize();
                        });
                        //]]>
                    </script>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
