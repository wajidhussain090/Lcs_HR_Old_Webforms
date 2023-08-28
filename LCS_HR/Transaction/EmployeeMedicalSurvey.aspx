<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EmployeeMedicalSurvey.aspx.cs" Inherits="Transaction_EmployeeMedicalSurvey" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

   <meta charset="utf-8"/>
  <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no"/>
  <meta name="description" content=""/>
  <meta name="author" content=""/>

  <title>LCS HR</title>

  <!-- Bootstrap core CSS -->
   <%-- <link href="../Css/bootstrap/css/bootstrap.css" rel="stylesheet" />--%>
    <link href="../Css/bootstrap/css/bootstrap.min.css" rel="stylesheet" />
  <link href="../Css/bootstrap/css/modern-business.css" rel="stylesheet" />
        <script src="../Css/bootstrap/js/jquery.min.js"></script>
    <link href="../Css/bootstrap/css/bootstrap-datetimepicker.min.css" rel="stylesheet" />
    <script src="../Css/bootstrap/js/moment.min.js"></script>
    <script src="../Css/bootstrap/js/bootstrap-datetimepicker.min.js"></script>
    <script>
         var FamilyMembersInfo = [];
        $(function () {
           
            $("#txtEmpCode").keyup(function (e)
            {
             if(e.keyCode == 13)
             {
                 getEmployeesInfo();
             }
            });

            $("#ddlPolicy").change(function ()
            {
               
                var val = this.value;
                if (val == "F")
                {
                    $("#divInfo").removeAttr("hidden")
                }
                else
                {
                    $("#divInfo").attr("hidden", "hidden");
                }
       
            });


             $("#ddlMartialStatus").change(function ()
            {
          
                var val = this.value;
                 if (val == "S")
                 {
                     $("#ddlPolicy").val("S");
                     $("#ddlPolicy").attr("disabled", "disabled");
                      $("#divInfo").attr("hidden", "hidden");

                 }
                 else
                 {
                    $("#ddlPolicy").removeAttr("disabled")
                }
       
         });


             // Add row Start
             var rowCounter = 0;
             $("#tblFamilyDetail").on('click', '.RemoveMSRecord', function (e) {
                 var rowsCount = $('#tblFamilyDetail tbody tr').length;
                 if (rowsCount > 1) {
                     $(this).closest("tr").remove();

                 }

             });
             $("#AddOrder").on('click',  function () {
             
                 var rowsCount = $('#tblFamilyDetail tbody tr').length;
                 if (rowsCount == 0) { rowCounter = 0; }

                     var parentRow = $("<tr id='row" + rowCounter + "'>"+
                         "<td><input type='text' id='txtFamilyMemberName" + rowCounter + "' name='EmpFamilyInfo[" + rowCounter + "].FamilyMemberName' class='form-control familyMemberName' /></td>" +
                         "<td> <select id='cmbFamilyMemberRelation" + rowCounter + "' name='EmpFamilyInfo[" + rowCounter + "].FMRelation' class='form-control relation'  style='width:100%'> <option value='Wife'>Wife</option> <option value='Husband'>Husband</option><option value='Son'>Son</option><option value='Daughter'>Daughter</option> </select></td >" +
                          "<td><input type='text' id='txtFamilyMemberNIC" + rowCounter + "' name='EmpFamilyInfo[" + rowCounter + "].FamilyMemberNIC' maxlength='13' class='form-control familyMemberNIC' /></td>" +
                         "<td> <select id='cmbFMGender" + rowCounter + "' name='EmpFamilyInfo[" + rowCounter + "].FMGender' class='form-control fmg'  style='width:100%'>  <option value='F'>Female</option> <option value='M'>Male</option> </select></td >" +
                        "<td><input type='text' id='txtFamilyMembeDOB" + rowCounter + "' name='EmpFamilyInfo[" + rowCounter + "].FMDOB' class='form-control mydatepicker FMDOB' /></td>" +
                         "<td style='width: 45px;'><button type='button' style='background:url(../images/deleteicon.png),no-repeat,center,fixed;height:25px;' class='btn  RemoveMSRecord' id='btnremoveMS' href='' value='Delete' title='Delete'></button></td>" +
                         "</tr>");
                     $("#tblFamilyDetail").append(parentRow);
                     
                    var $relationddl = $('#cmbFamilyMemberRelation' + rowCounter);
                     $relationddl.on("change", function (e) { ChangeRelation(e) });
               

                     rowCounter += 1;

                  $('.mydatepicker').datetimepicker({ date: new Date(), format: 'DD/MM/YYYY' });

             });
    
            $("#AddOrder").click();
           

            // For Save
           

            $("#btnSave").click(function () {
                debugger;
                var IsValidate = ValidateForm();
                if (IsValidate) {
                    ReindexTable();
                    var data = {
                        EMP_NO: $('#txtEmpCode').val().trim(),
                        MartialStatus: $('#ddlMartialStatus').val().trim(),
                        RequiredPolicyFor: $('#ddlPolicy').val().trim(),
                        objEmpFamilyInfoList: FamilyMembersInfo,
                    };
                    $.ajax({
                        type: "POST",
                        url: "EmployeeMedicalSurvey.aspx/InsertEmployeeAndFamilyInfo",
                        data: JSON.stringify({ empAndFamilyInfo: data }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",

                        success: function (insertedRows) {
                            debugger;

                             $("#txtEmpCode").val('');
                             ResetFields();
                            FamilyMembersInfo = [];
                            $("#tblFamilyDetail > tbody").empty();
                             $("#AddOrder").click();
                            $("#divMsgSuccess").show();
                            $("#divMsgError").hide();

                        },
                        error: function (response) {
                            $("#divMsgError").show();
                            $("#divMsgSuccess").hide();


                        }
                    });
                }
                else {
                    return false;
                }
            });

        });

      // 
 function getEmployeesInfo() {
    
     var empCode = $("#txtEmpCode").val();
     if (empCode!='')
     {
          $.ajax({  
            url: 'EmployeeMedicalSurvey.aspx/GetEmployeeInfo',  
            //data:"{'empCode':'7842'",
            method: 'POST',  
            data: JSON.stringify({ empCode : empCode }),
            dataType: "json",  
              contentType: 'application/json; charset=utf-8',
          
            success: function (data) {
                debugger;
                var info = data.d.Result
                if (info != null)
                {
                    $("#txtEmpCode").val(info.EMP_NO);
                     $("#txtEmpCode").css('border', '');
                    $("#txtEmpName").val(info.EmpName);
                    $("#txtEmpDept").val(info.DeptName);
                    $("#txtCNIC").val(info.NIC_NO);
                    $("#txtDesignation").val(info.Designation);
                    $("#txtCity").val(info.City);
                    $("#txtAppointmentDate").val(info.AppointDate);
                    $("#txtCell").val(info.Cell);
                    $("#ddlMartialStatus").val(info.MartialStatus);
                    $("#ddlMartialStatus").trigger('change');
                    if (info.objEmpFamilyInfoList.length > 0)
                    {
                        $("#ddlPolicy").val(info.objEmpFamilyInfoList[0].RequiredPolicyFor);
                         $("#ddlPolicy").trigger('change');
                    }


                    if (info.objEmpFamilyInfoList.length > 0 && info.objEmpFamilyInfoList[0].Name !='' && info.objEmpFamilyInfoList[0].Relation) {
                        debugger;
                        $("#divInfo").removeAttr("hidden");
                        $("#tblFamilyDetail > tbody").empty();
                        for (var i = 0; i < info.objEmpFamilyInfoList.length; i++) {
                            $("#AddOrder").click();
                            $("#txtFamilyMemberName" + i).val(info.objEmpFamilyInfoList[i].Name);
                            $("#cmbFamilyMemberRelation" + i).val(info.objEmpFamilyInfoList[i].Relation);
                            $("#txtFamilyMemberNIC" + i).val(info.objEmpFamilyInfoList[i].NIC);
                            $("#cmbFMGender" + i).val(info.objEmpFamilyInfoList[i].Gender);
                            $("#txtFamilyMembeDOB" + i).val(info.objEmpFamilyInfoList[i].DOB);

                        }
                    }
                    else {
                        $("#tblFamilyDetail > tbody").empty();
                         $("#AddOrder").click();
                    }
                }
                else
                {
                    ResetFields();
                }
            },  
            error: function (err) {  
                console.log(err);  
            }  
        });  
     }
       


    
        }  

        function ResetFields() {

             $("#txtEmpName").val('');
                    $("#txtEmpDept").val('');
                    $("#txtCNIC").val('');
                    $("#txtDesignation").val('');
                    $("#txtCity").val('');
                    $("#txtAppointmentDate").val('');
                    $("#txtCell").val('');
                    $("#ddlMartialStatus").val('S');
                   $("#ddlMartialStatus").trigger('change');
        }
 function ReindexTable()
        {
             /* ReIndex List Before Save Start*/
                var recordsCount = $('#tblFamilyDetail>tbody>tr').length;
                $('#tblFamilyDetail > tbody > tr').each(function (key) {

                    var name = $(this).find('.familyMemberName');
                    var relation = $(this).find('.relation');
                    var nic = $(this).find('.familyMemberNIC');
                    var gender = $(this).find('.fmg');
                    var dob = $(this).find('.FMDOB');
                  

                    $(name).attr('name', 'EmpFamilyInfo[' + key + '].Name');
                    $(relation).attr('name', 'EmpFamilyInfo[' + key + '].Relation');
                    $(nic).attr('name', 'EmpFamilyInfo[' + key + '].NIC');
                    $(gender).attr('name', 'EmpFamilyInfo[' + key + '].Gender');
                    $(dob).attr('name', 'EmpFamilyInfo[' + key + '].DOB');

                     FamilyMembersInfo.push({
                     Name: $(name).val().trim(),
                     Relation:$(relation).val().trim(),
                     NIC: $(nic).val().trim(),
                     Gender:$(gender).val(),
                     DOB:  $(dob).val().trim(),
                  

                     });
                     });
                /* ReIndex List Before Save End*/
        }

 function ChangeRelation(e)
        {
            debugger;
            var rid = e.target.id != undefined ? parseInt(e.target.id.match(/[0-9]+/)[0], 10) : 0;;
            var selectedValue = e.currentTarget.value;
            if (selectedValue == "Wife" || selectedValue == "Daughter") {
                $("#cmbFMGender" + rid).val('F');
            }
            else
            {
                 $("#cmbFMGender" + rid).val('M');
            }
        }

 function ValidateForm()
    {
       
                var flag = true;
             //   ProductsArray = [];
                /* ReIndex List Before Save Start*/
                  var empno = $("#txtEmpCode").val();
              
     if (empno == "")
     {
                    $("#txtEmpCode").css('border', '1px solid red');
                   
                    flag = false;
                }
               
                $('#tblFamilyDetail> tbody > tr').each(function (key) {

                  
                   // var idNo = $(this).attr('id').match(/[0-9]+/)[0];
                    var name = $(this).find('.familyMemberName');
                    if ($(name).val()=='' && $("#divInfo").is(":visible"))
                    {
                        $(name).css("border","1px solid red")
                        flag = false;
                    }
                

                });

                /*Validate Header*/

         
                return flag;
    }





    </script>
</head>
<body>

 
  <!-- Navigation -->
  <nav class="navbar fixed-top navbar-expand-lg navbar-dark bg-dark fixed-top">
    <div class="container">
      <a class="navbar-brand" href="#">
          <img src="../images/leopardslogo_footer.png" style="width: 150px;"/>
      </a>
      <button class="navbar-toggler navbar-toggler-right" type="button" data-toggle="collapse" data-target="#navbarResponsive" aria-controls="navbarResponsive" aria-expanded="false" aria-label="Toggle navigation">
        <span class="navbar-toggler-icon"></span>
      </button>
      <div class="collapse navbar-collapse" id="navbarResponsive">
        <ul class="navbar-nav ml-auto">
          <li class="nav-item">
            <a class="nav-link" href="about.html">HOME</a>
          </li>
          <li class="nav-item">
            <a class="nav-link" href="services.html">SETUP</a>
          </li>
          <li class="nav-item">
            <a class="nav-link" href="contact.html">TRANSACTION</a>
          </li>
             <li class="nav-item">
            <a class="nav-link" href="../images/leopardslogo_footer.png" download>TUTORIAL</a>
          </li>
         
       <%--   <li class="nav-item dropdown">
            <a class="nav-link dropdown-toggle" href="#" id="navbarDropdownBlog" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
              Blog
            </a>
            <div class="dropdown-menu dropdown-menu-right" aria-labelledby="navbarDropdownBlog">
              <a class="dropdown-item" href="blog-home-1.html">Blog Home 1</a>
              <a class="dropdown-item" href="blog-home-2.html">Blog Home 2</a>
              <a class="dropdown-item" href="blog-post.html">Blog Post</a>
            </div>
          </li>--%>
          <li class="nav-item dropdown">
            <a class="nav-link dropdown-toggle" href="#" id="navbarDropdownBlog" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
              REPORTS
            </a>
            <div class="dropdown-menu dropdown-menu-right" aria-labelledby="navbarDropdownBlog">
              <a class="dropdown-item" href="#">Emp Member List</a>
            <%--  <a class="dropdown-item" href="sidebar.html">Sidebar Page</a>
              <a class="dropdown-item" href="faq.html">FAQ</a>
              <a class="dropdown-item" href="404.html">404</a>
              <a class="dropdown-item" href="pricing.html">Pricing Table</a>--%>
            </div>
          </li>
        </ul>
      </div>
    </div>
  </nav>

  <header>
    <div id="carouselExampleIndicators" class="carousel slide" data-ride="carousel">
      <ol class="carousel-indicators">
        <li data-target="#carouselExampleIndicators" data-slide-to="0" class="active"></li>
        <li data-target="#carouselExampleIndicators" data-slide-to="1"></li>
        <li data-target="#carouselExampleIndicators" data-slide-to="2"></li>
      </ol>
      <div class="carousel-inner" role="listbox">
        <!-- Slide One - Set the background image for this slide in the line below -->
        <div class="carousel-item active" style="background-image: url('../images/M1.jpg')">
        <%--  <div class="carousel-caption d-none d-md-block">

            <h3>First Slide</h3>
            <p>This is a description for the first slide.</p>
          </div>--%>
        </div>
        <!-- Slide Two - Set the background image for this slide in the line below -->
        <div class="carousel-item" style="background-image: url('../images/M2.jpg')">
        <%--  <div class="carousel-caption d-none d-md-block">
            <h3>Second Slide</h3>
            <p>This is a description for the second slide.</p>
          </div>--%>
        </div>
        <!-- Slide Three - Set the background image for this slide in the line below -->
        <div class="carousel-item" style="background-image: url('../images/M3.jpg')">
         <%-- <div class="carousel-caption d-none d-md-block">
            <h3>Third Slide</h3>
            <p>This is a description for the third slide.</p>
          </div>--%>
        </div>
      </div>
      <a class="carousel-control-prev" href="#carouselExampleIndicators" role="button" data-slide="prev">
        <span class="carousel-control-prev-icon" aria-hidden="true"></span>
        <span class="sr-only">Previous</span>
      </a>
      <a class="carousel-control-next" href="#carouselExampleIndicators" role="button" data-slide="next">
        <span class="carousel-control-next-icon" aria-hidden="true"></span>
        <span class="sr-only">Next</span>
      </a>
    </div>
  </header>

  <!-- Page Content -->
  <div class="container">

    <h1 class="my-4">Leopards Courier Service</h1>

      

    <!-- Marketing Icons Section -->
    <div class="row mb-3">
      <div class="col-lg-12 mb-12">
        <div class="card h-100">
          <h4 class="card-header">MEDICAL POLICY SURVEY</h4>
          <div class="card-body">
            <p class="card-text">For the welfare of the employees of the company,Leopard's Courier Service is planning to onboard medical policy to facilitate everyone.<br />
                Insurance Premium will be paid by either parties i.e employee & employer.<br />You are requested to fill the required details honestly.
            </p>
          </div>
         <%-- <div class="card-footer">
            <a href="#" class="btn btn-primary">Learn More</a>
          </div>--%>
        </div>
      </div>


    
    </div>

    
       
    <div class="row mb-3">
      <div class="col-lg-12 mb-12">
        <div class="card h-100">
          <h4 class="card-header">Employee Details</h4>
          <div class="card-body">
              <div class="row">
                         <div class="col-md-3">
                <span>Code</span>
                   <input type="text" id="txtEmpCode" class="form-control" runat="server"/>
              </div>
             <div class="col-md-3">
                <span>Name</span>
                   <input type="text" id="txtEmpName" disabled="disabled" class="form-control" runat="server"/>
              </div>
                  <div class="col-md-3">
                <span>Department</span>
                   <input type="text" id="txtEmpDept" disabled="disabled" class="form-control" runat="server"/>
              </div>
                       <div class="col-md-3">
                <span>CNIC</span>
                   <input type="text" id="txtCNIC" disabled="disabled" class="form-control" runat="server"/>
              </div>
                       <div class="col-md-3">
                <span>Designation</span>
                   <input type="text" id="txtDesignation" disabled="disabled" class="form-control" runat="server"/>
              </div>
                       <div class="col-md-3">
                <span>City</span>
                   <input type="text" id="txtCity" disabled="disabled" class="form-control" runat="server"/>
              </div>
                       <div class="col-md-3">
                <span>Appointment_Date</span>
                   <input type="text" id="txtAppointmentDate" disabled="disabled" class="form-control" runat="server"/>
              </div>
                       <div class="col-md-3">
                <span>Cell#</span>
                   <input type="text" id="txtCell" disabled="disabled" class="form-control" runat="server"/>
              </div>
                       <div class="col-md-3">
                <span>Martial Status</span>
                   <select id="ddlMartialStatus" runat="server" class="form-control">
                         <option value="S">Single</option>
                     <option value="M">Married</option>
                   </select>
              </div>

                   <div class="col-md-3">
                <span>Policy Required For</span>
                   <select id="ddlPolicy" runat="server" class="form-control" disabled="disabled">
                         <option value="S">Self</option>
                     <option value="F">Family</option>
                   </select>
              </div>

              </div>
       
          </div>
     
        </div>
      </div>


    
    </div>
     
       <div id="divMsgSuccess" style="display:none" class="alert alert-success">
  <strong>Success!</strong> <span id="msg"> Records Save Successfully.</span>
</div>
      <div id="divMsgError" class="alert alert-danger" style="display:none">
  <strong>Danger!</strong> Error Occured.
</div>

          <div id="divInfo" class="row mb-3" hidden="hidden">
      <div class="col-lg-12 mb-12">
        <div class="card h-100">
           
          <h4 class="card-header">ADD INFO</h4>
              <button type="button" class="btn-primary btn offset-md-11  mt-3 mr-3" id="AddOrder">Add</button>
          <div class="card-body">
                    <table id="tblFamilyDetail" class="table table-bordered">
                        <thead>
                            <tr>
                                <th>Name</th>
                                <th>Relation</th>
                                <th>NIC</th>
                                <th>Gender</th>
                                <th>D.O.B</th>
                                <th></th>
                            </tr>
                        </thead>
                        <tbody></tbody>
                    </table>

          </div>
        
        </div>
      </div>
  

    </div>

       <button class="btn btn-primary float-lg-right" type="submit" id="btnSave" title="Click to Save"> Save </button>
        <br />
      <br />


  </div>
  <!-- /.container -->

  <!-- Footer -->
  <footer class="py-3 bg-dark">
    <div class="container">
      <p class="m-0 text-center text-white">Copyright &copy; LCSHR 2019</p>
    </div>
    <!-- /.container -->
  </footer>

  <!-- Bootstrap core JavaScript -->



 <script src="../Css/bootstrap/js/bootstrap.bundle.min.js"></script>

</body>
</html>
