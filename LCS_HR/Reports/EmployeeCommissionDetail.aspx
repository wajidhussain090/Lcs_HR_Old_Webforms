<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="EmployeeCommissionDetail.aspx.cs" EnableEventValidation="false" Inherits="Reports_EmployeeCommissionDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<%--    
<script src="https://code.jquery.com/jquery-3.3.1.slim.min.js"></script>

    <script src="../Css/bootstrap/js/bootstrap.min.js"></script>--%>
 <link href="../Css/bootstrap/css/modalCSS.css" rel="stylesheet" />
  <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.5.1/jquery.min.js"></script>
  <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>
<script type="text/javascript">
   
    //function ChangeImage(obj) {
    //    debugger;

       
    //    $("#ContentPlaceHolder1_dgvCashIncentive_btnExpand_0").attr("src", "/images/minus.png");


    //    //$("#ContentPlaceHolder1_dgvCashIncentive>tbody>tr>td .btnExpand").on("click", function () {
    //    //    debugger;
    //    //    $(this).closest("tr").after("<tr><td></td><td colspan = '999'>" + $(this).next().html() + "</td></tr>")
    //    //    $(this).attr("src", "/images/minus.png");
    //    //});
    //    //$("[src*=minus]").on("click", function () {
    //    //    $(this).attr("src", "/images/plus.png");
    //    //    $(this).closest("tr").next().remove();
    //    //});
    //}



    //function getID(a) {
    //    debugger;
    //    if (a.src.indexOf("plus") >= 0) {
    //        $(a).attr("src", "/images/minus.png");
       
    //      //  $("#myModal").modal('show');
        
    //    }
    //    else {
    //        $(a).attr("src", "/images/plus.png");
    //    }
    //}


    function Validate()
    {
        debugger;
        var flag = true;
        var rowDept = $("#ContentPlaceHolder1_rowDept").is(":visible");
        var rowCity = $("#ContentPlaceHolder1_rowCity").is(":visible");
        var rowRoute = $("#ContentPlaceHolder1_rowRoute").is(":visible");
        var rowEmp = $("#ContentPlaceHolder1_rowEmp").is(":visible");

        var routeCode = $("#ContentPlaceHolder1_txtRouteCode").val();
        var EmpCode = $("#ContentPlaceHolder1_txtEmployeeCode").val();
        var cityVal = $("#ContentPlaceHolder1_ddlCity").val();

        if (rowRoute && cityVal == '00') {
            $("#ContentPlaceHolder1_ddlCity").css('border', '1px solid red');
            flag = false;
        }
        else {
            $("#ContentPlaceHolder1_ddlCity").css('border', '');
        }
  
        if (rowRoute && (routeCode == '' || isNaN(routeCode)))
        {
            $("#ContentPlaceHolder1_txtRouteCode").css('border', '1px solid red');
            flag = false;
        }
        if (rowEmp && EmpCode == '') {
            $("#ContentPlaceHolder1_txtEmployeeCode").css('border', '1px solid red');
            flag = false;
        }
        else {
            $("#ContentPlaceHolder1_txtEmployeeCode").css('border', '');
        }


        if (rowDept && cityVal == '00') {
            $("#ContentPlaceHolder1_ddlCity").css('border', '1px solid red');
            flag = false;
        }
        else {
            $("#ContentPlaceHolder1_ddlCity").css('border', '');
        }

        return flag;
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

                            <td style="vertical-align: baseline;">
                                <fieldset>
                                    <legend>Entry</legend>
                                    <table width="40%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="56%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>


                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblYear" class="heading_black_thin">Year</span>
                                                </td>

                                                <td colspan="2">

                                                    <asp:DropDownList ID="ddlYear" Width="180px" runat="server" CssClass="ddl" OnSelectedIndexChanged="ddlYear_SelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="lblMonth" class="heading_black_thin">Month</span>
                                                </td>

                                                <td colspan="2">

                                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="ddl" Width="180px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                  
                                         <%--       <tr id="rowZone" runat="server">
                                                <td class="fCaption">
                                                    <span  class="heading_black_thin">Zone</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlZone" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                     <cc1:CascadingDropDown ID="cddDdlZone" runat="server" Category="Zone" EmptyText="No Zone Found" LoadingText="Loading Zones" PromptText="All Zones" SelectedValue="00" ServiceMethod="GetZones" TargetControlID="ddlZone" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>
                                                </td>
                                            </tr>--%>

                                                <tr >
                                                <td class="fCaption">
                                                    <span id="lblvouchermode" class="heading_black_thin">Mode</span>
                                                </td>
                                                <td>
                                                    <asp:RadioButton ID="dept" runat="server" AutoPostBack="true" GroupName="mode" Text="Department Wise" Checked="true" OnCheckedChanged="dept_CheckedChanged" />
                                                    <asp:RadioButton ID="emp" runat="server" AutoPostBack="true" Text="Employee Wise" OnCheckedChanged="emp_CheckedChanged" GroupName="mode" />
                                                    <asp:RadioButton ID="route" runat="server" AutoPostBack="true" Text="Route_Code Wise" OnCheckedChanged="route_CheckedChanged" GroupName="mode" />
                                                </td>
                                            </tr>

                                            <tr id="rowCity" runat="server">
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">City</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req" AutoPostBack="false" Width="180px">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                  
                                            <tr id="rowPDept" runat="server">
                                                <td class="fCaption">
                                                    <span id="Span1" runat="server" class="heading_black_thin">Department</span>
                                                </td>
                                                <td colspan="2">

                                                    <asp:DropDownList ID="ddlPDept" runat="server" CssClass="ddl" Width="180px" AutoPostBack="true" OnSelectedIndexChanged="ddlPDept_SelectedIndexChanged"></asp:DropDownList>
                                                  </td>

                                            </tr>


                                     <tr id="rowDept" runat="server">
                                                <td class="fCaption">
                                                    <span id="lblDept" runat="server" class="heading_black_thin">Sub Department</span>
                                                </td>
                                                <td colspan="2">

                                                    <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl" Width="180px"></asp:DropDownList>
                                                  
                                                    
                                                    <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="No Cities Found" LoadingText="Loading Cities" PromptText="-- Please Select --" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>

                                               <%--      <cc1:CascadingDropDown ID="CascadingDropDown1" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="ddlCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>--%>
                                                </td>
                                            </tr>


                                         <%--   <tr >
                                                <td class="fCaption">
                                                    <span id="spanDepartment" runat="server" class="heading_black_thin">Department</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl"></asp:DropDownList>
                                                   
                                                    <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="ddlCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>
                                                </td>
                                            </tr>--%>
                                              
                                   

                                         <tr id="rowEmp" runat="server" visible="false">
                                                <td>
                                                    <span id="spanEmployee" class="heading_black_thin" title="14 digit Employee No">Employee</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtEmployeeDescription" Width="260px" runat="server" CssClass="req" AutoPostBack="true" OnTextChanged="txtEmployeeDescription_TextChanged"></asp:TextBox>
                                                         <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescription" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>
                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                                        TargetControlID="txtEmployeeDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                </td>
                                                <td colspan="2">
                                                    <asp:TextBox ID="txtEmployeeCode" runat="server" Enabled="false" CssClass="req" Width="170px" AutoPostBack="false"></asp:TextBox>
                                                </td>
                                           


                                            </tr>
                                   

                                          <tr id="rowRoute" runat="server" visible="false">
                                              <td class="fCaption">
                                                    <span id="lblRoute" runat="server" class="heading_black_thin">Route Code</span>
                                                </td>
                                                <td colspan="2">
                                                     <asp:TextBox  ID="txtRouteCode" MaxLength="5"  Width="260px" runat="server" CssClass="req" ></asp:TextBox>
                                                  
                                                </td>
                                          </tr>

                                        </tbody>
                                    </table>
                                  <div class="buttonWrapper">
                        
                                    <asp:Button ID="btnView" runat="server" Text="View" OnClientClick="return Validate();" OnClick="btnView_Click" ValidationGroup="vg" />
                                    
                                 
                                </div>

                                    <br />
                                 <h3>Booking & Delivery Incentive</h3>
                                      <div style="max-height:600px;overflow-y:scroll">

                                    <asp:GridView ID="dg1" runat="server" AutoGenerateColumns="false"  
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                     <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Emp_No" SortExpression="code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                          <asp:Label ID="lblcourid" runat="server" Text='<%#Eval("Emp_No") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                                  <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee Name" SortExpression="Name" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("Name") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                               <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Department"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("Dept") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Location"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("LocationName") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                 <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Route" SortExpression="RuteCode" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblcourid" runat="server" Text='<%#Eval("RouteCode") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                              

      
                                      
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Type"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReason" runat="server" Text='<%#Eval("Type") %>' ></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                          <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="RateType" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label  runat="server" Text='<%#Eval("RateType") %>' ></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="No_Of_Shipment" SortExpression="No_Of_Shipment" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblQuantity" runat="server" Text='<%#Eval("No_Of_Shipment") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Total_Weight"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblQuantity" runat="server" Text='<%#Eval("Total_Weight") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Rate"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrate" runat="server" Text='<%#Eval("Rate") %>' ></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Amount"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAmount" runat="server" Text='<%#Eval("CommAmount","{0:F2}") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>



                                    </Columns>
                                           <EmptyDataTemplate>
        <div align="center">No records found.</div>
    </EmptyDataTemplate>
                                </asp:GridView>

                                                 </div>

                                  <br />
                                 <h3>Overland Incentive</h3>
                                      <div style="max-height:600px;overflow-y:scroll">

                                               
                                                <asp:GridView ID="dgvOverland" runat="server" AutoGenerateColumns="false"  
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                     <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Emp_No" SortExpression="code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                          <asp:Label ID="lblcourid" runat="server" Text='<%#Eval("Emp_No") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                                  <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee Name" SortExpression="Name" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("EmpName") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                               <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Department"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("Courier_Dept") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
    
                               <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Location" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblcourid" runat="server" Text='<%#Eval("LocationName") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                              

      
                                 
                                    <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Working Days"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReason" runat="server" Text='<%#Eval("WD") %>' ></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                           
                                         <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="OLE_Dispatch_Prope Amt"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblQuantity" runat="server" Text='<%#Eval("OLEDispatchProperAmount","{0:F2}") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                          <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="OLE_Transit_Dispatch Amt"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblQuantity" runat="server" Text='<%#Eval("OLETransitDispatchAmount","{0:F2}") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                         <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="OLE_Delivery Amt"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblQuantity" runat="server" Text='<%#Eval("OLEDeliveryOPSAmount","{0:F2}") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    



                                    </Columns>
     <EmptyDataTemplate>
        <div align="center">No records found.</div>
    </EmptyDataTemplate>
                                </asp:GridView>

                                                 </div>
                                          <br />
                                <h3>COD Incentive</h3>
                                     <div style="max-height:600px;overflow-y:scroll">

                                   <asp:GridView ID="dgvCOD" runat="server" AutoGenerateColumns="false"  
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />
                                    <Columns>
                                               <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="City" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label  runat="server" Text='<%#Eval("City") %>' ></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                     <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Emp_No" SortExpression="code" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">

                                            <ItemTemplate>
                                          <asp:Label ID="lblcourid" runat="server" Text='<%#Eval("Emp_No") %>' Visible="TRUE"></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                                  <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Employee Name" SortExpression="Name" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("Name") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                               <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Department"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("Dept") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                               <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Location"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%#Eval("LocationName") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                 <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Route" SortExpression="RuteCode" HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblcourid" runat="server" Text='<%#Eval("RouteCode") %>' Visible="TRUE"></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                              

      
                                      
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Type"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReason" runat="server" Text='<%#Eval("Type") %>' ></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                   
                                        <asp:TemplateField ItemStyle-HorizontalAlign="left" HeaderText="Amount"  HeaderStyle-HorizontalAlign="Left"
                                            FooterStyle-HorizontalAlign="left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAmount" runat="server" Text='<%#Eval("CommAmount") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>



                                    </Columns>
                                        <EmptyDataTemplate>
        <div align="center">No records found.</div>
    </EmptyDataTemplate>
                                </asp:GridView>
                                         </div>
                                    <br />

                                    <h3>Cash Incentive</h3>
                                     <div style="max-height:600px;overflow-y:scroll">

                                   <asp:GridView ID="dgvCashIncentive" runat="server" AutoGenerateColumns="false"  DataKeyNames="emp_no" OnRowDataBound="dgvCashIncentive_RowDataBound"
                                    Width="100%" ShowHeader="true" ShowHeaderWhenEmpty="true" ShowFooter="true">
                                    <HeaderStyle CssClass="listerheader" />
                                    <RowStyle CssClass="gridRow" />
                                    <AlternatingRowStyle CssClass="altrow" />
                                    <PagerStyle CssClass="gridfooter" />



 <Columns>
        <asp:TemplateField>
            <ItemTemplate>

             

                <asp:ImageButton ID="btnExpand"  runat="server" CommandArgument='<%#string.Format("{0}|{1}", Eval("emp_no"),Eval("RouteCode")) %>'
            ImageUrl="../images/View.png" onclick="btnExpand_Click" />

             <%-- <img class="btnExpand" onclick="getID(this);"   alt = "'<%#string.Format("{0}|{1}", Eval("emp_no"),Eval("RouteCode")) %>'" style="cursor: pointer" v src="/images/plus.png" />--%>
              
            </ItemTemplate>
        </asp:TemplateField>

                <asp:BoundField  DataField="emp_no" HeaderText="Emp_No" />
                <asp:BoundField  DataField="Name" HeaderText="Emp Name" />
                <asp:BoundField  DataField="Dept" HeaderText="Dept" />
                <asp:BoundField  DataField="LocationName" HeaderText="Location" />
                <asp:BoundField  DataField="RouteCode" HeaderText="RouteCode" />

    </Columns>




                                        <EmptyDataTemplate>
        <div align="center">No records found.</div>
    </EmptyDataTemplate>
                                </asp:GridView>











                                         </div>
                                    <br />
                                </fieldset>
                             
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

                      <div class="modal fade" id="myModal" role="dialog">
    <div class="modal-dialog">
    
      <!-- Modal content-->
      <div class="modal-content">
        <div class="modal-header">
         
          <h4 class="modal-title">Cash Incentive Detail</h4>
        </div>
        <div class="modal-body">
   <asp:Panel ClientIDMode="Static" ID="pnlcashComm" runat="server" Style="max-height:350px;overflow-y:scroll;">
               <asp:GridView ID="dgvCashIncentiveChild" runat="server" AutoGenerateColumns="false" ShowFooter="true" CssClass = "ChildGrid">
                        <Columns>
                             <asp:BoundField ItemStyle-Width="150px" DataField="cour_id" HeaderText="Cour_id" />
                            <asp:BoundField ItemStyle-Width="150px" DataField="Service" HeaderText="Service" />
                            <asp:BoundField ItemStyle-Width="150px" DataField="Zone" HeaderText="Zone" />
                            <asp:BoundField ItemStyle-Width="150px" DataField="amount" HeaderText="Amount" />
                            <asp:BoundField ItemStyle-Width="150px" DataField="CommName" HeaderText="CommName" />
                            <asp:BoundField ItemStyle-Width="150px" DataField="Rate" HeaderText="Rate" />
                            <asp:BoundField ItemStyle-Width="150px" DataField="CommAmt" DataFormatString="{0:n}" HeaderText="CommAmt" />

                        </Columns>
                    </asp:GridView>
                </asp:Panel>
        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
        </div>
      </div>
      
    </div>
  </div>




                      <div class="modal fade" id="InfoModal" role="dialog">
    <div class="modal-dialog">
    
      <!-- Modal content-->
      <div class="modal-content">
        <div class="modal-header">
          <button type="button" class="close" data-dismiss="modal">&times;</button>
          <h4 class="modal-title">Info</h4>
        </div>
        <div class="modal-body">
   <p>No Data Found</p>
        </div>
 
      </div>
      
    </div>
  </div>

                    </div>
                     
        </ContentTemplate>
       
    </asp:UpdatePanel>
    <!-- this is bootstrp modal popup -->  
      
</asp:Content>

