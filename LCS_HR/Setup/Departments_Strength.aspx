<%@ Page Title="Departments Strength" Language="C#" AutoEventWireup="true" CodeFile="Departments_Strength.aspx.cs" Inherits="Departments_Strength" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function IsNumeric(e) {
            var keyCode = e.which ? e.which : e.keyCode
            var ret = ((keyCode >= 48 && keyCode <= 57));
            return ret;
        }
    </script>
    <style>
        .hiddencol { display: none; }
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
                            <td colspan="2"></td>
                        </tr>


                        <tr>
                            <td valign="top" width="50%" style="padding-right: 10px;">




                                <fieldset>
                                    <legend>Entry</legend>
                                    <table width="100%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="98%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>
                                           <%-- <tr>
                                                <td class="fCaption">
                                                    <span id="lblCountry" class="heading_black_thin">City</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="dropDownCity" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="dropDownCity_SelectedIndexChanged">
                                                        <asp:ListItem Text="Please select a city" Selected="True" Value="00" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="dropDownCity" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />
                                                </td>
                                            </tr>--%>

                                            <tr>

                                                 <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">City</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="dropDownCity" runat="server" CssClass="ddl req" AutoPostBack="true" OnSelectedIndexChanged="dropDownCity_SelectedIndexChanged">
                                                        <asp:ListItem Text="Please select a city" Selected="True" Value="00" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="dropDownCity" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" />

                                                </td>
                                            </tr>



                                            <tr>
                                                <td class="fCaption">&nbsp;&nbsp;&nbsp; &nbsp;</td>
                                            </tr>
                                            <tr>
                                               <%-- <td class="fCaption" id="DepartmentData" runat="server" colspan="2" enableviewstate="true"></td>--%>

                                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnRowEditing="OnRowEditing" OnRowDataBound="OnRowDataBound" >
    <Columns>
                 
                 <asp:BoundField DataField="CityID" HeaderText="CityID"  ItemStyle-Width="150" />    
                 <asp:BoundField DataField="PDID" HeaderText="PDID"  ItemStyle-Width="150" />    
                 <asp:BoundField DataField="PDept" HeaderText="PDept" ItemStyle-Width="150" />    
                 <asp:BoundField DataField="SDID" HeaderText="SDID"  ItemStyle-Width="150" />    
                 <asp:BoundField DataField="SubDept" HeaderText="SubDept" ItemStyle-Width="150" /> 
                     <asp:TemplateField>
                           
                
                          <ItemTemplate>
                            <asp:TextBox ID="txtStrength" runat="server" Text='<%# Eval("Strength") %>'></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
    <%--    <asp:TemplateField HeaderText="Strength">
            <ItemTemplate>
                <asp:Label ID="lblStrength" runat="server" Text='<%# Bind("Strength") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtStrength" runat="server" Text='<%# Bind("Strength") %>' Enabled="true"></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>--%>
        <asp:TemplateField>
            <ItemTemplate>
                <asp:LinkButton runat="server" OnClick="OnUpdate" Text="Update" />
               
            </ItemTemplate>
            <EditItemTemplate>
                
             
            </EditItemTemplate>
        </asp:TemplateField>
    </Columns>
                                                      <HeaderStyle CssClass="listerheader" />
                                                    <RowStyle CssClass="gridRow" />
                                                    <AlternatingRowStyle CssClass="altrow" />
                                                    <PagerStyle CssClass="gridfooter" />
</asp:GridView>


 
                                            </tr>









                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <asp:Button ID="btnsave" Visible="false" runat="server" Text="Save" OnClick="btnsave_Click" ValidationGroup="vg" />
                                    <asp:Button ID="btnupdate" Visible="false" runat="server" Text="Update" OnClick="btnupdate_Click" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" Visible="false" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />
                                    <asp:Button ID="btnreset" Visible="false" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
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
