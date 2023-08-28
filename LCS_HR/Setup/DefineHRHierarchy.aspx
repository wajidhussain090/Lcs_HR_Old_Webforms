<%@ Page Title="" Language="C#"  MasterPageFile="~/MasterPage.master" AutoEventWireup="true"  CodeFile="DefineHRHierarchy.aspx.cs" Inherits="Setup_DefineHRHierarchy" EnableEventValidation="false" %>


<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
        <script type="text/javascript" src="<%#ResolveUrl("../js/jquery.maskedinput.min.js")%>"></script>
    <script type="text/javascript" src="<%#ResolveUrl("../js/script.js")%>"></script>
    <script type="text/javascript">

    
        var delEmpIDS = '';
        function pageLoad() {

           
            $('#chkHeaderAll').click(function (e) {
                
                var checkboxes = $('#cblemps').find('input[type="checkbox"]');
                var headerCheckbox = $('#chkHeaderAll');
                if (headerCheckbox[0].checked == true)
                {
                    checkboxes.prop('checked', true);
                    $('#tblReportTo tbody').empty();
                    delEmpIDS = "";
                    for (var i = 0; i < checkboxes.length; i++)
                    {
                       
                         var tblRecordsCount = $('#tblReportTo>tbody>tr').length>0?$('#tblReportTo>tbody>tr').length+1:0;
                        var empInfo = checkboxes[i].nextSibling.innerText.split('-'); // $(this).closest('tr').find('label').text().split('-');
                        var empExtraInfo = checkboxes[i].nextSibling.nextSibling.innerText.split('|'); //$(this).closest('tr').find('span').text().split('|');
                                    var empExtraInfoEmail = empExtraInfo[0] == 'null' ? '' : empExtraInfo[0];
                                    var empExtraInfoCell = empExtraInfo[1] == 'null' ? '' : empExtraInfo[1];
                                    
                                    var parentRow1 = $("<tr class='gridRow' id='row" + tblRecordsCount + "'><td> <span id='lblEmpNo" + tblRecordsCount + "'  class='empNO' style='width:100%'>" + empInfo[0] + "-" + empInfo[1] + "</span></td>" +
                                        "<td><input type='text' id='txtemail" + tblRecordsCount + "' name='EmpyInfo[" + tblRecordsCount + "].Email' value='"+empExtraInfoEmail+"' maxlength='50' class='form-control empEmail' /></td>" +
                                        "<td><input type='text' id='txtCellNo" + tblRecordsCount + "' name='EmpInfo[" + tblRecordsCount + "].Cell' value='"+empExtraInfoCell+"' maxlength='12' placeholder='xxxx-xxxxxxx' class='form-control cell' /></td>" +
                                        "<td style = 'width: 45px;' > <button type='button' style='background:url(../images/deleteicon.png);background-repeat: no-repeat;background-position: center;height:25px;' class='btn  RemoveMSRecord' id='btnremoveMS' href='' value='Delete' title='Delete'></button></td ></tr > ");
                    $("#tblReportTo").append(parentRow1);
                    }
                }
                else
                {
                    delEmpIDS = "";
                    //$(this).closest('tr').find('label').text();
                    for (var i = 0; i < checkboxes.length; i++)
                    {
                        var empInfo = checkboxes[i].nextSibling.innerText;
                         $('#tblReportTo').find('tbody>tr>td').each(function ()
                       {
                         
                         
                        // $(this).context.innerText;
                         if ($(this).context.innerText == empInfo)
                         {
                             var trID = $(this).parent().attr("id");
                             $("#" + trID).remove();
                             delEmpIDS += empInfo.split('-')[1] + ",";
                             // return false;
                         }

                                        

                     });
                    }
                    
                    checkboxes.prop('checked', false);
                }

               
                
            });

            $("#ContentPlaceHolder1_txtCellNo").keypress(function (e) {
                //if the letter is not digit then display error and don't type anything
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57))
                {
                    //display error message
                   // $("#errmsg").html("Digits Only").show().fadeOut("slow");
                    return false;
                }
            });


            $('#txtHODEmployeeDescription').change(function () {
                

                var result = $('#txtHODEmployeeDescription').val().split('|');
                var deptID = $("#ddlDepartment").val();
                var SubdeptID = $("#ddlSubDepartments").val();
                if (deptID!='0')
                {
                   $("#ContentPlaceHolder1_ddlDepartment").css({ "border": "" });
               
                if (result != undefined) {
                    if (result.length == 2)
                    {

                        $.ajax({
                            url: "../WebServices/GLService.asmx/EmployeeExists",
                            data: "{ 'description': '" + result[0].split('~')[1] + "', 'id': '" + result[1] + "' }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                            success: function (data)
                            {
                               
                                if (data.d == '0')
                                {
                                    $('#txtHODEmployeeCode').val('');
                                    $('#txtHODEmployeeDescription').val('');

                                } else {
                                    $('#txtHODEmployeeDescription').val(result[0].split('~')[1]);
                                    $('#txtHODEmployeeCode').val(result[1]);
                                  <%--  $('#<%=ddlYear.ClientID%>').focus();----%>
                                }
                            }
                        });
                        
                      
                          $.ajax({
                            url: "../WebServices/GLService.asmx/ReportedToEmployee",
                              data: "{  'id':'" + result[1] + "','deptId':" + deptID + ",'subDeptID':" + SubdeptID+" }",
                            dataType: "json",
                            type: "POST",
                            contentType: "application/json; charset=utf-8",
                              success: function (data)
                              {
                                  
                                  var resultant = JSON.parse(data.d.Result);
                                  $("#tblReportTo").find("tr:gt(0)").remove();
                                 //  $("#cblemps > tbody > tr").remove();
                                  $("#cblemps").remove();
                                   $("#rowEmp").css("display", "none");
                                 printCheckBoxList(resultant.obj2);
                                  //  for (var i = 0; i < resultant.obj2.length; i++)
                                 // {
                                      //  var parentRow2 = $("<tr><td> <input id='cblemps_" + i + "' type='checkbox' name='ctl00$ContentPlaceHolder1$cblemps$cblemps_"+i+"'  value='"+resultant.obj2[i].EmpNo + "'/> <label id='lblEmpNo2" + i + "'  class='empNO2'>"+resultant.obj2[i].empName+" "+resultant.obj2[i].EmpNo + "</label></td ></tr>");
                                      //$("#cblemps").append(parentRow2);
                                       

                                 // }
                                  for (var i = 0; i < resultant.obj1.length; i++)
                                  {
                                      
                                      var parentRow1 = $("<tr class='gridRow' id='row" + i + "'><td> <span id='lblEmpNo" + i + "'  class='empNO' style='width:100%'>" + resultant.obj1[i].empName + "-" + resultant.obj1[i].EmpNo + "</span></td>" +
                                          "<td><input type='text' id='txtemail" + i + "' name='EmpyInfo[" + i + "].Email' maxlength='50' class='form-control empEmail' value='" + resultant.obj1[i].Email + "' /></td>" +
                                          "<td><input type='text' id='txtCellNo" + i + "' name='EmpInfo[" + i + "].Cell' maxlength='12' placeholder='xxxx-xxxxxxx' class='form-control cell' value='" + resultant.obj1[i].Cell + "'/></td>" +
                                          "<td style = 'width: 45px;' > <button type='button' style='background:url(../images/deleteicon.png);height:25px;background-repeat: no-repeat;background-position: center;' class='btn  RemoveMSRecord' id='btnremoveMS' href='' value='Delete' title='Delete'></button></td ></tr > ");
                                      $("#tblReportTo").append(parentRow1);

                                  }

                                  
                                    $('#ContentPlaceHolder1_pnlDepartments').find('input[type="checkbox"]').each(function ()
                                      {
                                        
                                        if (resultant.obj1.find(x => x.EmpNo == $(this).val()))
                                        {
                                            $(this).prop('checked', true);
                                        }

                                         

                                    });
                                     
                                    if ( $('.chkbx:checked').length == $('.chkbx').length)
                                    {
                                       $('#chkHeaderAll').prop('checked', true);
                                    }

                            }
                        });

                    }
                    else {
                        var description = $('#txtHODEmployeeDescription').val();

                        if (description.indexOf('Use wildcard') == -1) {
                            $.ajax({
                                url: "../WebServices/GLService.asmx/EmployeeExists",
                                data: "{ 'description': '" + description +
                                    "', 'id': '" + $('#txtHODEmployeeCode').val() + "' }",
                                dataType: "json",
                                type: "POST",
                                contentType: "application/json; charset=utf-8",
                                success: function (data) {
                                    if (data.d == '0') {
                                        $('#txtHODEmployeeCode').val('');
                                        $('#txtHODEmployeeDescription').val('');

                                    }
                                }
                            });
                        } else {
                            $('#txtHODEmployeeCode').val('');
                            $('#txtHODEmployeeDescription').val('');

                        }
                    }

                }


 }


                else
                {
                    $('#txtHODEmployeeCode').val('');
                    $('#txtHODEmployeeDescription').val('');
                    if (deptID == '00') {
                        $("#ContentPlaceHolder1_ddlDepartment").css({ "border": "1px solid red" });
                    }
                  
                }
            });

           
            $("#tblReportTo").on('click', '.RemoveMSRecord', function (e) {
                debugger;
               //  var rowsCount = $('#tblReportTo tbody tr').length;
              //  if (rowsCount > 1)
               // {
                $(this).closest("tr").remove();
                
                var empNo = $(this).closest("tr").find('.empNO')[0].innerHTML.split('-')[1];
                delEmpIDS += empNo + ",";
                $("#DeleteEmpIds").val(delEmpIDS);
                    $('#ContentPlaceHolder1_pnlDepartments').find('input[type="checkbox"]').each(function (){
                        
                        if (empNo == $(this).val())
                        {
                          $(this).prop('checked', false);
                        }
                     });



                // }

            });

//            document.getElementById('phone').addEventListener('input', function (e) {
//  var x = e.target.value.replace(/\D/g, '').match(/(\d{0,4})(\d{0,7})/);
//  e.target.value = !x[2] ? x[1] : '' + x[1] + '-' + x[2] + (x[3] ? '-' + x[3] : '');
//});

        }


        function printCheckBoxList(data) {


            
           
        var table = $('<table id="cblemps" class="chkEmp"></table>');
            var counter = 0;
            $(data).each(function ()
            {
               
                table.append($('<tr></tr>').append($('<td></td>').append($('<input>').attr({
                    type: 'checkbox', class:'chkbx', name: 'ctl00$ContentPlaceHolder1$cblemps$cblemps_'+ counter, value: this.EmpNo, id: 'cblemps_' + counter
                })).append(
                $('<label>').attr({
                    for: 'cblemps_' + counter++
                }).text(this.empName + '-' + this.EmpNo),

                    $('<span style="display:none">').attr({
                        for: 'cblempsInfo_' + counter++
                    }).text(this.Email + '|' + this.Cell)
                )));
            });
 
            $('#ContentPlaceHolder1_pnlDepartments').append(table);
  
            $("#rowEmp").css("display", "block");
           
           

          

            $('.chkbx').unbind('click').bind('click', function (e)
            {
                debugger;
                                if ($(this).is(":checked"))
                {
                    
                    var tblRecordsCount = $('#tblReportTo>tbody>tr').length>0?$('#tblReportTo>tbody>tr').length+1:0;
                                    var empInfo = $(this).closest('tr').find('label').text().split('-');
                                    delEmpIDS= delEmpIDS.replace(empInfo[1]+',', '');
                                    var empExtraInfo = $(this).closest('tr').find('span').text().split('|');
                                    var empExtraInfoEmail = empExtraInfo[0] == 'null' ? '' : empExtraInfo[0];
                                    var empExtraInfoCell = empExtraInfo[1] == 'null' ? '' : empExtraInfo[1];
                                    
                                    var parentRow1 = $("<tr class='gridRow' id='row" + tblRecordsCount + "'><td> <span id='lblEmpNo" + tblRecordsCount + "'  class='empNO' style='width:100%'>" + empInfo[0] + "-" + empInfo[1] + "</span></td>" +
                                        "<td><input type='text' id='txtemail" + tblRecordsCount + "' name='EmpyInfo[" + tblRecordsCount + "].Email' value='"+empExtraInfoEmail+"' maxlength='50' class='form-control empEmail' /></td>" +
                                        "<td><input type='text' id='txtCellNo" + tblRecordsCount + "' name='EmpInfo[" + tblRecordsCount + "].Cell' value='"+empExtraInfoCell+"' maxlength='12' placeholder='xxxx-xxxxxxx' class='form-control cell' /></td>" +
                                        "<td style = 'width: 45px;' > <button type='button' style='background:url(../images/deleteicon.png);background-repeat: no-repeat;background-position: center;height:25px;' class='btn  RemoveMSRecord' id='btnremoveMS' href='' value='Delete' title='Delete'></button></td ></tr > ");
                    $("#tblReportTo").append(parentRow1);
                    


                }
                else
                {
                                    debugger;
                                    var empInfo = $(this).closest('tr').find('label').text();
                                    delEmpIDS += empInfo.split('-')[1] + ",";
                                    $("#DeleteEmpIds").val(delEmpIDS);
                                    $('#chkHeaderAll').prop('checked', false);
                     $('#tblReportTo').find('tbody>tr>td').each(function ()
                       {
                         
                         
                         $(this).context.innerText;
                         if ($(this).context.innerText == empInfo)
                         {
                             $(this).parent().remove();
                              return false;
                         }

                                        

                     });
      
                  }
            });

            $("body").on("keyup", ".cell",   function (e) {

  var x = e.target.value.replace(/\D/g, '').match(/(\d{0,4})(\d{0,7})/);
  e.target.value = !x[2] ? x[1] : '' + x[1] + '-' + x[2] + (x[3] ? '-' + x[3] : '');
});

          
        }

        function SaveDefineHierarchy()
        {
            
            var IsValidate = validateEmpInfo();
            if (IsValidate)
            {

           




            var EmpDetail = [];
            var reportTo = $("#txtHODEmployeeCode").val();
            $('#tblReportTo > tbody  > tr').each(function (i, row)
            {
                var row = $(row);
                var empId = row.find(".empNO").text().split('-')[1];
                    var email = row.find(".empEmail").val();
                    var cell   = row.find(".cell").val();
               
                EmpDetail.push({
                    EmpNo: empId,
                    Email: email,
                    CellNo: cell,
                    ReportTo: reportTo,
                    DeleteHirerchyEmpIDS: delEmpIDS,
                });
            });

            var data = { empHierarchyInfo: EmpDetail, };

             $("#ContentPlaceHolder1_PageUpdateProgress").css("display", "block");
            
                    $.ajax({
                    url: "DefineHRHierarchy.aspx/InsertEmpHierarchy",
                    type: "POST",
                    async: true,
                    data: JSON.stringify(data),
                    contentType: "application/json; charset=utf-8",
                    dataType:'json',
                    success: function (ReturnMsg)
                    {
                        
                        $("#ContentPlaceHolder1_PageUpdateProgress").css("display", "none");
                      //  location.reload();
                          $("#tblReportTo").find("tr:gt(0)").remove();
                                 //  $("#cblemps > tbody > tr").remove();
                                  $("#cblemps").remove();
                        $("#rowEmp").css("display", "none");
                          $('#txtHODEmployeeCode').val('');
                        $('#txtHODEmployeeDescription').val('');
                        $("#ContentPlaceHolder1_ddlDepartment").val('00').trigger('change');
                        $("#ContentPlaceHolder1_pnlmessage")[0].innerHTML = "<div class='success'><div class='message-box-wrap'><strong>Success! </strong>Record Save Successfully!</div></div>";
                        delEmpIDS = "";
                    },
                    error: function (xhr, error, status)
                    {
                       
                        $("#ContentPlaceHolder1_PageUpdateProgress").css("display", "none");
                        $("#ContentPlaceHolder1_pnlmessage")[0].innerHTML = "<div class='error'><div class='message-box-wrap'><strong>Error! </strong>Record Save Not Successfully!</div></div>";
                    }
                });


           }





















              
        }
        function validateEmpInfo()
    {
       var flag = true;
            var cityId = $("#ContentPlaceHolder1_dropDownCity").val();
            var deptId = $("#ContentPlaceHolder1_ddlDepartment").val();
            var reportToId = $("#txtHODEmployeeCode").val();
            var tblCount = $('#tblReportTo>tbody>tr').length;
            if (cityId == '00')
            {
                $("#ContentPlaceHolder1_dropDownCity").css({ "border": "1px solid red" });
                flag = false;
            }
             if (deptId == '00')
            {
                $("#ContentPlaceHolder1_ddlDepartment").css({ "border": "1px solid red" });
                flag = false;
            }
            if (reportToId=='')
            {
                $("#txtHODEmployeeCode").css({ "border": "1px solid red" });
                flag = false;
            }
            if (tblCount==0)
            {
                $("#ContentPlaceHolder1_pnlmessage")[0].innerHTML = "<div class='error'><div class='message-box-wrap'><strong>Error! </strong>must be at least one record!</div></div>";
             flag = false;
            }
         return flag;
    }
    </script>
    <style>
        .fixed_header{
    width: 400px;
    table-layout: fixed;
    border-collapse: collapse;
}

.fixed_header tbody{
  display:block;
  width: 100%;
  overflow: auto;
  height: 100px;
}

.fixed_header thead tr {
   display: block;
}

.fixed_header thead {
  background: black;
  color:#fff;
}

.fixed_header th, .fixed_header td {
  padding: 5px;
  text-align: left;
  width: 200px;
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
                    <fieldset>
                        <legend>Employee</legend>
                    <div class="row">
                        <div class="col-md-8">

                            <div class="row">


                                 <div class="col-md-4">
                            
                        <label  class="heading_black_thin">Division</label>
                        <asp:DropDownList ID="ddlBU" runat="server" ClientIDMode="Static" CssClass="form-control req" AutoPostBack="false">
                        </asp:DropDownList>
                            <cc1:CascadingDropDown ID="cdddlBU" runat="server" Category="BUnit" EmptyText="No Division Found" LoadingText="Loading Division" PromptText="Select Division" SelectedValue="0" ServiceMethod="GetBU" TargetControlID="ddlBU" PromptValue="0" EmptyValue="0" UseContextKey="True"></cc1:CascadingDropDown>
                                             
                    </div>
                                 <div class="col-md-4">
                             
                            <label class="heading_black_thin">Department</label>

                            <asp:DropDownList ID="ddlDepartment" ClientIDMode="Static" runat="server" CssClass="form-control"></asp:DropDownList>
                            <cc1:CascadingDropDown ID="cddDdlDepartment" runat="server" Category="Department" ParentControlID="ddlBU" EmptyText="Select Departments" LoadingText="Loading Departments" SelectedValue="0" PromptText="Select Department" TargetControlID="ddlDepartment" ServiceMethod="GetDepartments" PromptValue="0" EmptyValue="0"></cc1:CascadingDropDown>
                                             
                               </div>

                                  <div class="col-md-4">
                                <label id="label3" runat="server" class="heading_black_thin">Sub-Department</label>
                                              

                                <asp:DropDownList ID="ddlSubDepartments" ClientIDMode="Static" runat="server" CssClass="form-control"></asp:DropDownList>
                                <cc1:CascadingDropDown ID="cddDdlSubDepartments" runat="server" Category="SubDepartment" EmptyText="All Department" LoadingText="Loading Sub_Departments" ParentControlID="ddlDepartment" SelectedValue="0" PromptText="All Departments" TargetControlID="ddlSubDepartments" ServiceMethod="GetSubDepartments" PromptValue="0" EmptyValue="0"></cc1:CascadingDropDown>

                                  </div>


                        <%--    <div class="col-lg-5">

                                <span id="lblDept" runat="server" class="heading_black_thin">Department</span>
                                 <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="ddl req">
                                                        <asp:ListItem Text="Please select Department" Selected="True" Value="00" />
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ErrorMessage="Required" ControlToValidate="ddlDepartment" InitialValue="00" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" />

                            </div>--%>


                            </div>
                            <br />
                              <div class="row">
                                  <div class="col-md-7">
                                       <fieldset style="min-height: 200px;">
                                    <legend>Employee's Manager</legend>
                                   
                                    <table class="formTable" >
                                        <tbody>

                                         <tr>
                                                <td>
                                                    <span  class="heading_black_thin">Employee</span>
                                                </td>
                                                <td>
                                                    <asp:TextBox ClientIDMode="Static" ID="txtHODEmployeeDescription" runat="server" CssClass="req" Width="190px" AutoPostBack="false"></asp:TextBox>

                                                    <cc1:AutoCompleteExtender ID="AutoCompleteExtender1" TargetControlID="txtHODEmployeeDescription" ServiceMethod="getemployeecitywise" CompletionSetCount="100" 
                                                        runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                                        ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                                    </cc1:AutoCompleteExtender>

                                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server"
                                                        TargetControlID="txtHODEmployeeDescription"
                                                        WatermarkText="Use wildcard '%'"
                                                        WatermarkCssClass="watermarked req" />

                                                    <asp:TextBox ID="txtHODEmployeeCode" ClientIDMode="Static" runat="server" CssClass="req" Width="110px" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtHODEmployeeCode" ErrorMessage="Required" runat="server" SetFocusOnError="true" CssClass="rfv" ValidationGroup="vg" Display="Dynamic" /></td>

                                            </tr>
                                         

                                        </tbody>
                                    </table>


                                </fieldset>
                                  </div>
                                
                            </div>

                            <div class="row" style="    max-height: 300px;overflow-y: scroll;">
                                <table id="tblReportTo" class="fixed_header" style="margin: 12px;">
                            <thead>
                                <tr class="listerheader">
                                    <th>Emp</th>
                                    <th>Email</th>
                                    <th>Cell</th>
                                    <th></th>
                                 
                                </tr>
                            </thead>
                        </table>
                            </div>
                          
                           

                        </div>
                         <div class="col-md-4"   id="rowEmp" style="max-height: 340px;overflow: scroll;display:none">
                              <asp:CheckBox ID="chkHeaderAll"  ClientIDMode="Static" Text="Select All Employees" runat="server" />
                                                    <asp:Panel ID="pnlDepartments" runat="server" CssClass="PnlDesign shadow backimage Maintabel  ">





                                                    </asp:Panel>
                             <input type="hidden" value="0" id="DeleteEmpIds" name="DeleteEmpIds" />
                        </div>
                    </div>

                        </fieldset>

                    </div>

                                <div class="buttonWrapper">
                                    <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />
                                    <button type="button" ID="btnSave"  onclick="SaveDefineHierarchy();" ValidationGroup="vg">Save</button>
                                   <%-- <asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />--%>
                                    <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" />
                                </div>
                           <%-- </td>
                        </tr>
                    </table>--%>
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

