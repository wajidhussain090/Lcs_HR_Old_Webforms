<%@ Page Title="Commission Process" Language="C#" AutoEventWireup="true" CodeFile="CommissionProcess.aspx.cs" Inherits="ComissionProcess" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <script>
        function confirmation()
        {
            debugger;
            if ($("#ContentPlaceHolder1_chkBillingStatus").prop("checked") == true && $("#ContentPlaceHolder1_chkAttendanceStatus").prop("checked") == true && $("#ContentPlaceHolder1_chkAll").prop("checked") == true)
            {
                return true;
            }
            else 
            {
                alert("Acknowledgment Failed!");
                return false;
            }


    
           
        }
    </script>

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
                                    <table class="formTable" width="100%" border="0" cellpadding="0" cellspacing="5">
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
                                                    <span runat="server" class="heading_black_thin">Zone</span>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlZone" ClientIDMode="Static" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="ddlZone_SelectedIndexChanged" >
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlZone" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                </td>
                                            </tr>
                                            <tr>

                                            <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">City</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="dropDownCity" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                        
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="dropDownCity" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />

                                                </td>
                                             </tr>
                                        </tbody>
                                    </table>
                                     <br />
                                     <asp:CheckBox ID="chkBillingStatus" runat="server" Text="I have been Confirmed, Billing is UpToDate."  ToolTip="Acknowledment" /> <br />
                                     <asp:CheckBox ID="chkAttendanceStatus" runat="server" Text="I have been Execute Employee Attendance Process."  ToolTip="Acknowledment" /><br />
                                     <asp:CheckBox ID="chkAll" runat="server" Text="I have been Execute All Types of  Commission (e.g COD,CASH,OLE etc)."  ToolTip="Acknowledment" />
                                 

                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnUpload" runat="server" Width="180px" Text="Process Data" OnClick="btnsave_Click" OnClientClick="return confirmation();" ValidationGroup="vg" />
                                    <%--<asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />--%>
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                                </div>
                            </td>
                        </tr>
                    </table>
                    <table>
                                    <tr>
                                        <td>
                                            <label>Note: </label>
                                            <br />
                                            <label>
                                                * Please make sure you must run COD and Cash Commission before Commission Process.
                                            </label>
                                            <br />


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
