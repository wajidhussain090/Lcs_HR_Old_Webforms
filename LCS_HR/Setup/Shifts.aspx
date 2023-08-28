<%@ Page Title="Shifts" Language="C#" AutoEventWireup="true" CodeFile="Shifts.aspx.cs" Inherits="Shifts" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=dg1.ClientID %>').Scrollable({
                ScrollHeight: $(document).height() / 2,
                IsInUpdatePanel: true
            });
        });
    </script>
</asp:Content>
<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnsave" EventName="Click" />
        </Triggers>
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
                                    Width="100%" ShowFooter="true" ShowHeader="true" ShowHeaderWhenEmpty="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Shift ID" SortExpression="Code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkgbid" runat="server" Text='<%#Eval("CODE") %>' OnClick="bid_Click"></asp:LinkButton>


                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Name" SortExpression="name" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblname" runat="server" Text='<%#Eval("Name") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Start Time" SortExpression="Start_Time" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblstime" runat="server" Text='<%#Eval("Start_Time") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="End Time" SortExpression="End_Time" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lbletime" runat="server" Text='<%#Eval("End_Time") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Grace In" SortExpression="Grace_Time_IN" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblgtime" runat="server" Text='<%#Eval("Grace_Time_IN") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Grace Out" SortExpression="Grace_Time_OUT" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblatime" runat="server" Text='<%#Eval("Grace_Time_OUT") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="NightShift" SortExpression="NightShift" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblotime" runat="server" Text='<%#Eval("NightShift") %>' Visible="TRUE"></asp:Label>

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
                                                    <span id="ctl00_cphMainContent_lblTown" class="heading_black_thin">Shift ID</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtbid" runat="server" CssClass="req" Text="Auto Generated" Enabled="false"></asp:TextBox>

                                                </td>
                                            </tr>

                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDesc" class="heading_black_thin">Name</span>
                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtcfname" runat="server" CssClass="req" Width="190px" MaxLength="99"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="rfv" ValidationGroup="vg"
                                                        ControlToValidate="txtcfname" ErrorMessage="Required!" Display="Dynamic" SetFocusOnError="True">
                                                    </asp:RequiredFieldValidator>
                                                </td>
                                                <td>
                                                    <asp:CheckBox Text="Night Shift" runat="server" ID="chknightshift" CssClass="checkbox" Checked="false" AutoPostBack="false"/>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDesc" class="heading_black_thin">Start Time</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtStartTime" runat="server" Text='<%# Bind("StartTime", "{0:t}") %>'
                                                        Width="60px" CssClass="req"></asp:TextBox>

                                                    <cc1:MaskedEditExtender ID="meeStartTime" runat="server" AcceptAMPM="false" MaskType="Time"
                                                        Mask="99:99" MessageValidatorTip="true" OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError"
                                                        ErrorTooltipEnabled="true" UserTimeFormat="None" TargetControlID="txtStartTime"
                                                        InputDirection="LeftToRight" AcceptNegative="Left">
                                                    </cc1:MaskedEditExtender>
                                                    <cc1:MaskedEditValidator ID="mevStartTime" runat="server" ControlExtender="meeStartTime" CssClass="rfv"
                                                        ControlToValidate="txtStartTime" IsValidEmpty="False" EmptyValueMessage="Time is required "
                                                        InvalidValueMessage="Time is invalid" Display="Dynamic" EmptyValueBlurredText="Time is required "
                                                        InvalidValueBlurredMessage="Invalid Time" ValidationGroup="vg" />

                                                </td>

                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDesc" class="heading_black_thin">End Time</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtendtime" runat="server" Text='<%# Bind("StartTime", "{0:t}") %>'
                                                        Width="60px" CssClass="req"></asp:TextBox>

                                                    <cc1:MaskedEditExtender ID="MaskedEditExtender1" runat="server" AcceptAMPM="false" MaskType="Time"
                                                        Mask="99:99" MessageValidatorTip="true" OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError"
                                                        ErrorTooltipEnabled="true" UserTimeFormat="None" TargetControlID="txtendtime"
                                                        InputDirection="LeftToRight" AcceptNegative="Left">
                                                    </cc1:MaskedEditExtender>
                                                    <cc1:MaskedEditValidator ID="MaskedEditValidator1" runat="server" ControlExtender="meeStartTime" CssClass="rfv"
                                                        ControlToValidate="txtendtime" IsValidEmpty="False" EmptyValueMessage="Time is required "
                                                        InvalidValueMessage="Time is invalid" Display="Dynamic" EmptyValueBlurredText="Time is required "
                                                        InvalidValueBlurredMessage="Invalid Time" ValidationGroup="vg" />

                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanGraceTimeIn" class="heading_black_thin">Grace Time In</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtGraceTimeIn" runat="server" Text='<%# Bind("StartTime", "{0:t}") %>'
                                                        Width="60px" CssClass="req"></asp:TextBox>

                                                    <cc1:MaskedEditExtender ID="metxtGraceTimeIn" runat="server" AcceptAMPM="false" MaskType="Time"
                                                        Mask="99:99" MessageValidatorTip="true" OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError"
                                                        ErrorTooltipEnabled="true" UserTimeFormat="None" TargetControlID="txtGraceTimeIn"
                                                        InputDirection="LeftToRight" AcceptNegative="Left">
                                                    </cc1:MaskedEditExtender>
                                                    <cc1:MaskedEditValidator ID="mevtxtGraceTimeIn" runat="server" ControlExtender="metxtGraceTimeIn" CssClass="rfv"
                                                        ControlToValidate="txtGraceTimeIn" IsValidEmpty="False" EmptyValueMessage="Time is required "
                                                        InvalidValueMessage="Time is invalid" Display="Dynamic" EmptyValueBlurredText="Time is required "
                                                        InvalidValueBlurredMessage="Invalid Time" ValidationGroup="vg" />

                                                </td>

                                                <td class="fCaption">
                                                    <span id="spanGraceTimeOut" class="heading_black_thin">Grace Time Out</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtGraceTimeOut" runat="server" Text='<%# Bind("StartTime", "{0:t}") %>'
                                                        Width="60px" CssClass="req"></asp:TextBox>

                                                    <cc1:MaskedEditExtender ID="metxtGraceTimeOut" runat="server" AcceptAMPM="false" MaskType="Time"
                                                        Mask="99:99" MessageValidatorTip="true" OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError"
                                                        ErrorTooltipEnabled="true" UserTimeFormat="None" TargetControlID="txtGraceTimeOut"
                                                        InputDirection="LeftToRight" AcceptNegative="Left">
                                                    </cc1:MaskedEditExtender>
                                                    <cc1:MaskedEditValidator ID="mevtxtGraceTimeOut" runat="server" ControlExtender="metxtGraceTimeOut" CssClass="rfv"
                                                        ControlToValidate="txtGraceTimeOut" IsValidEmpty="False" EmptyValueMessage="Time is required "
                                                        InvalidValueMessage="Time is invalid" Display="Dynamic" EmptyValueBlurredText="Time is required "
                                                        InvalidValueBlurredMessage="Invalid Time" ValidationGroup="vg" />

                                                </td>
                                            </tr>




                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanBeginIn" class="heading_black_thin">Begin In </span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtBeginIn" runat="server" Text='<%# Bind("StartTime", "{0:t}") %>'
                                                        Width="60px" CssClass="req"></asp:TextBox>

                                                    <cc1:MaskedEditExtender ID="metxtBeginIn" runat="server" AcceptAMPM="false" MaskType="Time"
                                                        Mask="99:99" MessageValidatorTip="true" OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError"
                                                        ErrorTooltipEnabled="true" UserTimeFormat="None" TargetControlID="txtBeginIn"
                                                        InputDirection="LeftToRight" AcceptNegative="Left">
                                                    </cc1:MaskedEditExtender>
                                                    <cc1:MaskedEditValidator ID="mevMetxtBeginIn" runat="server" ControlExtender="metxtBeginIn" CssClass="rfv"
                                                        ControlToValidate="txtBeginIn" IsValidEmpty="False" EmptyValueMessage="Time is required "
                                                        InvalidValueMessage="Time is invalid" Display="Dynamic" EmptyValueBlurredText="Time is required "
                                                        InvalidValueBlurredMessage="Invalid Time" ValidationGroup="vg" />

                                                </td>

                                                <td class="fCaption">
                                                    <span id="spanEndIn" class="heading_black_thin">End In </span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEndIn" runat="server" Text='<%# Bind("StartTime", "{0:t}") %>'
                                                        Width="60px" CssClass="req"></asp:TextBox>

                                                    <cc1:MaskedEditExtender ID="metxtEndIn" runat="server" AcceptAMPM="false" MaskType="Time"
                                                        Mask="99:99" MessageValidatorTip="true" OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError"
                                                        ErrorTooltipEnabled="true" UserTimeFormat="None" TargetControlID="txtEndIn"
                                                        InputDirection="LeftToRight" AcceptNegative="Left">
                                                    </cc1:MaskedEditExtender>
                                                    <cc1:MaskedEditValidator ID="mevtxtEndIn" runat="server" ControlExtender="metxtEndIn" CssClass="rfv"
                                                        ControlToValidate="txtEndIn" IsValidEmpty="False" EmptyValueMessage="Time is required "
                                                        InvalidValueMessage="Time is invalid" Display="Dynamic" EmptyValueBlurredText="Time is required "
                                                        InvalidValueBlurredMessage="Invalid Time" ValidationGroup="vg" />

                                                </td>
                                            </tr>


                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanBeginOut" class="heading_black_thin">Begin Out</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtBeginOut" runat="server" Text='<%# Bind("StartTime", "{0:t}") %>'
                                                        Width="60px" CssClass="req"></asp:TextBox>

                                                    <cc1:MaskedEditExtender ID="metxtBeginOut" runat="server" AcceptAMPM="false" MaskType="Time"
                                                        Mask="99:99" MessageValidatorTip="true" OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError"
                                                        ErrorTooltipEnabled="true" UserTimeFormat="None" TargetControlID="txtBeginOut"
                                                        InputDirection="LeftToRight" AcceptNegative="Left">
                                                    </cc1:MaskedEditExtender>
                                                    <cc1:MaskedEditValidator ID="mevtxtBeginOut" runat="server" ControlExtender="metxtBeginOut" CssClass="rfv"
                                                        ControlToValidate="txtBeginOut" IsValidEmpty="False" EmptyValueMessage="Time is required "
                                                        InvalidValueMessage="Time is invalid" Display="Dynamic" EmptyValueBlurredText="Time is required "
                                                        InvalidValueBlurredMessage="Invalid Time" ValidationGroup="vg" />

                                                </td>

                                                <td class="fCaption">
                                                    <span id="spanEndOut" class="heading_black_thin">End Out</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEndOut" runat="server" Text='<%# Bind("StartTime", "{0:t}") %>'
                                                        Width="60px" CssClass="req"></asp:TextBox>

                                                    <cc1:MaskedEditExtender ID="metxtEndOut" runat="server" AcceptAMPM="false" MaskType="Time"
                                                        Mask="99:99" MessageValidatorTip="true" OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError"
                                                        ErrorTooltipEnabled="true" UserTimeFormat="None" TargetControlID="txtEndOut"
                                                        InputDirection="LeftToRight" AcceptNegative="Left">
                                                    </cc1:MaskedEditExtender>
                                                    <cc1:MaskedEditValidator ID="mevtxtEndOut" runat="server" ControlExtender="metxtEndOut" CssClass="rfv"
                                                        ControlToValidate="txtEndOut" IsValidEmpty="False" EmptyValueMessage="Time is required "
                                                        InvalidValueMessage="Time is invalid" Display="Dynamic" EmptyValueBlurredText="Time is required "
                                                        InvalidValueBlurredMessage="Invalid Time" ValidationGroup="vg" />

                                                </td>
                                            </tr>



                                            




                                            <tr id ="overtime" runat="server" visible="false">
                                                <td class="fCaption">
                                                    <span id="ctl00_cphMainContent_lblTownSDesc" class="heading_black_thin">OverTime</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtovertime" runat="server" Text='<%# Bind("StartTime", "{0:t}") %>'
                                                        Width="60px" CssClass="req"></asp:TextBox>

                                                    <cc1:MaskedEditExtender ID="MaskedEditExtender4" runat="server" AcceptAMPM="false" MaskType="Time"
                                                        Mask="99:99" MessageValidatorTip="true" OnFocusCssClass="MaskedEditFocus" OnInvalidCssClass="MaskedEditError"
                                                        ErrorTooltipEnabled="true" UserTimeFormat="None" TargetControlID="txtovertime"
                                                        InputDirection="LeftToRight" AcceptNegative="Left">
                                                    </cc1:MaskedEditExtender>
                                                    <cc1:MaskedEditValidator ID="MaskedEditValidator4" runat="server" ControlExtender="meeStartTime" CssClass="rfv"
                                                        ControlToValidate="txtovertime" IsValidEmpty="False" EmptyValueMessage="Time is required "
                                                        InvalidValueMessage="Time is invalid" Display="Dynamic" EmptyValueBlurredText="Time is required "
                                                        InvalidValueBlurredMessage="Invalid Time" ValidationGroup="vg" />

                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="4">
                                                    <asp:Label Text="Note : Please enter values in (HH:mm)(24 Hours) format" runat="server" />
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
