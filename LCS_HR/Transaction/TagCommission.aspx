<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="TagCommission.aspx.cs" Inherits="Transaction_TagCommission" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script>
    function ValidateForm() {
        debugger;
        var flag = true;
  

        var cityFrom = $("#ContentPlaceHolder1_ddlCityFrom").val();
        var cityTo = $("#ContentPlaceHolder1_ddlToCity").val();
        var routeIDs = $("#ContentPlaceHolder1_txtRouteCodes").val();

        if (cityFrom == '00') {
            $("#ContentPlaceHolder1_ddlCityFrom").css('border', '1px solid red');
            flag = false;
        }
        else {
            $("#ContentPlaceHolder1_ddlCityFrom").css('border', '');
        }


        if (cityTo == '00') {
            $("#ContentPlaceHolder1_ddlToCity").css('border', '1px solid red');
            flag = false;
        }
        else {
            $("#ContentPlaceHolder1_ddlToCity").css('border', '');
        }


        if (routeIDs=='') {
            $("#ContentPlaceHolder1_txtRouteCodes").css('border', '1px solid red');
            flag = false;
        }
        else {
            $("#ContentPlaceHolder1_txtRouteCodes").css('border', '');
        }



        return flag;
    }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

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
                                    <legend>Filters</legend>
                                    <table width="40%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="50%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>

                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">From City</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlCityFrom" runat="server" CssClass="ddl req"  Width="180px">
                                                    </asp:DropDownList>
                                                  
                                                </td>
                                             
                                            </tr>
                             <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">To City</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlToCity" runat="server" CssClass="ddl req"  Width="180px">
                                                    </asp:DropDownList>
                                                 
                                                </td>
                                             
                                            </tr>
                                     
                                 
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblYear" class="heading_black_thin">Year</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlYear" Width="180px" runat="server" CssClass="ddl" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">Month</span>
                                                </td>

                                                <td>

                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl" Width="180px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                          
                                            <tr>
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Route Codes</span>
                                                </td>

                                                <td>

                                                     <asp:TextBox ID="txtRouteCodes" TextMode="MultiLine" Height="100" Width="100%" runat="server"></asp:TextBox>
                                                </td>



                                              
                                            </tr>

                                          

                                        </tbody>
                                    </table>


                                </fieldset>
                                <div class="buttonWrapper">
                           
                                    <asp:Button ID="btnProcess" runat="server" OnClientClick="return ValidateForm();" Text="Process" OnClick="btnProcess_Click" ValidationGroup="vg" />
                                   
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

