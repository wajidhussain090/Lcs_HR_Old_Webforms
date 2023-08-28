<%@ Page Title="Report Manager" Language="C#" AutoEventWireup="true" CodeFile="ReportManager.aspx.cs" Inherits="ReportManager" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>


<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script>
        var getUrl = window.location;
        var baseUrl = getUrl.protocol + "//" + getUrl.host + "/" + getUrl.pathname.split('/')[1];
        const EReportName = {

            "EmployeeInformation": 411,
            "EmployeePayDetails": 412,
            "EmployeeLoanDetails": 414,
            "EmployeeAttendance": 416,
            "EmployeeAttendenceSummary": 418,
            "EmployeeRouteDetail": 419,
            "EmployeeSalaryOverview": 4111,
            "EmployeesList": 4114,
            "EmployeeInformationSummary": 4115,
            "NewJoiningMonthWise": 4120,
            "LoanView": 4121,
            "EmployeeListRoutecode": 4124,
            "LateDeduction": 4125,
            "AllowanceReport": 4126,
            "DeductionReport": 4127,
            "EmployeeLeavesStatusReport": 4128,
            "HUMLeopAttendanceReport": 4129,
            "HUMLeopAttendanceRatio": 4130,
            "PaySlipsPrint": 421,
            "AdvanceSalaryVouchers": 422,
            "SalarySummary": 423,
            "SalariesInBanks": 424,
            "SalaryTracking": 425,
            "SalariesDetail": 426,
            "SalariesSummaryAccounts": 427,
            "CommissionDetail": 428,
            "PaySlipView": 429,
            "LoanDetail": 4210,
            "AdvanceSalaryDetail": 4211,
            "DeductionDetail": 4212,
            "GratuityReport": 4213,
            "Basic_Salary_Comparison": 4214,
            "Commission_Comparison_Report": 4215,
            "Salary_Comparison_Report": 4216,
            "Salary_In_Wallet": 4217,
            "EmployeeCommissionDetail": 4218,
            "FuelCardDetail": 4132,
            "FuelDetail": 4131,
            "CodDetail": 4220,
            "ConsignmentDetail":4219

            
        }
        Object.freeze(EReportName)
        var reportID = 0;
        $(function () {
            
            //  ("#ddlReports").on("change", function (e) { ChangeReportType(e) });
            var currentYear = new Date().getFullYear()
            $("#ddlReports").change(function () {
                debugger;
                reportID = $(this).val();
                DisplayFilter(reportID);
                if ($.fn.DataTable.isDataTable('#tblReport')) {
                    var table = $('#tblReport').dataTable();
                    table.fnDestroy();
                    $('#tblReport').empty();

                    
                }
                var month = (new Date()).getMonth();
                $('#ddlMonth').val(month+1).trigger('change');
                // var table = $('#tblReport').DataTable();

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

            $("#btnUpload").click(function () {
                $("#hidAdvanceSalaryCode").val('');
                return LoadReport();

            });


        });
        function OnSuccess(response) {
            debugger
            if (response.d.Result != null && response.d.Result.length > 0) {
                if (EReportName.EmployeeAttendance == reportID) {
                    window.open(response.d.Result[0][0].Value, 'Download');
                }
                else if (EReportName.PaySlipsPrint == reportID) {
                    window.open(response.d.Result[0][0].Value, 'Download');
                }
                else if (EReportName.Salary_In_Wallet == reportID) {
                    window.open(response.d.Result[0][0].Value, 'Download');
                }
                else if (EReportName.AdvanceSalaryVouchers == reportID && $("#hidAdvanceSalaryCode").val() != '') {
                    window.open(response.d.Result[0][0].Value, 'Download');
                }
               /* else if (EReportName.EmployeesList == reportID)
                {
                    window.open(response.d.Result[0][0].Value, 'Download');
                }*/
                else if (EReportName.EmployeeAttendenceSummary == reportID)
                {
                    window.open(response.d.Result[0][0].Value, 'Download');
                }
                else {


                    $("#tblReport").empty();
                    $("#pnlmessage1").attr("hidden", "true");
                    var zoneName = $("#ddlZone option:selected").text();
                    var cityName = $("#ddlCity option:selected").text();
                    var divisionName = $("#ddlDivision option:selected").text();
                    var ddlLocation = $("#ddlLocation option:selected").text();
                    var buName = $("#ddlBU option:selected").text();
                    var deptName = $("#ddlDepartments option:selected").text();
                    var subDeptName = $("#ddlSubDepartments option:selected").text();
                    var extraTypeName = $("#ddlExtraType option:selected").text();
                    var year = $("#ddlYear option:selected").text();
                    var month = $("#ddlMonth option:selected").text();
                    var datetimeNow = new Date();

                    var reportHeader = "Report Processed on: " + datetimeNow.toDateString() + " \n Zone: " + zoneName + " \n City:" + cityName + "  \n  Division: " + buName + " \n Bussiness Unit: " + divisionName + " \n Dept: " + deptName + " \n Sub Dept Name: " + subDeptName + " \n Type:" + extraTypeName + "\n Month:" + month + "\n Year:" + year + "\n\n\n";
                    var reportTittle = $("#ddlReports option:selected").text();


                    var columns = "<thead><tr style='background-color: #a48a1b; color: #fff;'>";
                    var tblRows = "<tbody>";

                    for (var i = 0; i < response.d.Result[0].length; i++) {
                        columns += "<th>" + response.d.Result[0][i].Key + "</th>";
                    }

                    var headerRow = $(columns + "</tr></thead>");

                    $("#tblReport").append(headerRow);

                    for (var j = 0; j < response.d.Result.length; j++) {
                        tblRows += "<tr>";
                        for (var k = 0; k < response.d.Result[0].length; k++) {
                            tblRows += "<td>" + response.d.Result[j][k].Value + "</td>";
                        }
                        tblRows += "</tr>";
                    }

                    var bodyRow = $(tblRows + "</tbody>");
                    $("#tblReport").append(bodyRow);



                    $('#tblReport').DataTable({


                        destroy: true,
                        fnClearTable: true,
                        // data: response.d.Result,
                        "ordering": false,
                        "paging": true,
                        "scrollX": true,
                        dom: 'Bfrtip',
                        buttons: [
                            {
                                extend: 'excelHtml5',
                                footer: false,
                                title: reportTittle,
                            },
                            /*{
        
        
                                extend: 'pdfHtml5',
                                footer: true,
                                messageTop: reportHeader,
                                pageSize: 'A4',
                                //messageBottom: function () {
                                //    var paybleAmt = $("#hidPaybleAmtForView").val();
                                //    var amountInWords = $("#txtRupees").val();
                                //    
                                //    return "\n\n Payble Amounts:     " + paybleAmt + "\n\n Amounts In Words:  " + amountInWords + "\n\n\n\n\n\n ___________________\n Approved By \n Finance / Accounts \n\n\n\n\n\n   ___________________\n Received By \n Franchisee ";
                                //},
                                customize: function (doc) {
        
                                    doc.content.splice(1, 0,
                                        {
                                            margin: [0, 0, 0, 12],
                                            alignment: 'left',
                                            image: 'data:image/png;base64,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'
                                        });
        
        
                                    doc['footer'] = (function (page, pages) {
        
                                        return {
        
                                            columns: [
        
                                                {
                                                    alignment: 'right',
                                                    text: [
                                                        { text: page.toString(), italics: true },
                                                        ' of ',
                                                        { text: pages.toString(), italics: true }
                                                    ]
                                                }
                                            ],
                                            margin: [10, 0]
                                        }
                                    });
        
                                    doc.styles = {
        
                                        tableHeader: {
                                            bold: !0,
                                            fontSize: 9,
                                            color: '#000',
                                            fillColor: '#fff',
                                            'max-width': '100px'
                                        },
                                        title: {
                                            bold: 3,
                                            alignment: 'center',
                                            fontSize: 15
                                        },
                                        tableFooter: {
                                            bold: !0,
                                            fontSize: 9,
        
                                        },
                                        tableBodyOdd: {
        
                                            fontSize: 8,
        
                                        },
                                        tableBodyEven: {
        
                                            fontSize: 8,
                                        },
                                    };
                                    //doc.styles['td:nth-child(8)'] = {
                                    //    alignment: 'right',
                                    //}
        
                                    for (var i = 0; i < $(doc.content).length; i++) {
                                        doc.content[i].layout = "Borders";
                                    }
                                    var tblObject = $.grep(doc.content, function (e) { return e.hasOwnProperty('table'); });
                                    var rowCount = tblObject[0].table.body.length;
                                    for (i = 1; i < rowCount; i++) {
                                        tblObject[0].table.body[i][9].alignment = 'right';
        
                                    };
        
                                }
        
                            }*/

                        ],
                        columnDefs: [

                            //{ className: "text-right", "targets": [9] }
                        ],






                    });

                }
            }

            else {
                debugger;
                if ($.fn.DataTable.isDataTable('#tblReport')) {
                    var table = $('#tblReport').dataTable();
                    table.fnDestroy();
                    $('#tblReport').empty();
                }
                $('#pnlmessage1').removeAttr('hidden');
                $("html, body").animate({ scrollTop: 0 }, "slow");
                $("#msgType").addClass("info");
                $('#lblMSG').html("No Record Found");
                $('#msgTitle').html("Info! ");
            }
            $(".clsVP").on('click', function (event) {

                var employeeNo = $(this).closest("tr")
                    .find("td")[4].innerHTML;

                var param = {
                    ReportID: reportID,
                    empNO: employeeNo,

                };

                var data = { reportParams: param };


                $.ajax({
                    type: "POST",
                    url: "ReportManager.aspx/GetEmployeeProfileUrl",
                    data: JSON.stringify(data),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {

                        if (EReportName.EmployeeInformation == reportID) {
                            window.open(response.d, 'Download');
                        }
                    },
                    complete: function () {
                        $('#PageUpdateProgress').hide();
                    },
                    failure: function (response) {
                        alert(response.d);
                    },
                    error: function (response) {

                        alert(response.d);
                    }
                });


            });
            $(".clsGR").on('click', function (event) {

                var employeeNo = $(this).closest("tr")
                    .find("td")[5].innerHTML;
                var empInfoMode = $('input[name="ctl00$ContentPlaceHolder1$mode"]:checked').val();
                var param = {
                    ReportID: reportID,
                    empNO: employeeNo,
                    EmpInfoMode: empInfoMode,

                };

                var data = { reportParams: param };


                $.ajax({
                    type: "POST",
                    url: "ReportManager.aspx/GetEmployeeProfileUrl",
                    data: JSON.stringify(data),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {

                        if (EReportName.GratuityReport == reportID) {
                            window.open(response.d, 'Download');
                        }
                    },
                    complete: function () {
                        $('#PageUpdateProgress').hide();
                    },
                    failure: function (response) {
                        alert(response.d);
                    },
                    error: function (response) {

                        alert(response.d);
                    }
                });


            });
            //$('.clscheckbox').on('click', function (event) {

            //    debugger;
            //    var checkedBoxes = $('#tblReport :input[type="checkbox"]:checked').length;
            //    var currentRow = $(this).closest("tr");
            //    if (currentRow.find(".chkADV").is(':checked')) {
            //        currentRow.find(".chkADV").prop("checked", false);
            //    } else {
            //        currentRow.find(".chkADV").prop("checked", true);
            //    }

            //});

            //$('#tblReport').on('page.dt', function () {
            //    debugger;




            //    $(".checkbox").on('click', function (event) {

            //        debugger;
            //        var currentRow = $(this).closest("tr");
            //        if (currentRow.find(".chkADV").is(':checked')) {
            //            currentRow.find(".chkADV").prop("checked", false);
            //        } else {
            //            currentRow.find(".chkADV").prop("checked", true);
            //        }

            //    });
            //});


        };
        function LoadReport() {

            if (reportID != 0) {


                var zoneId = $("#ddlZone").val();
                var cityId = $("#ddlCity").val();
                var divisionId = $("#ddlDivision").val();
                var buId = $("#ddlBU").val();
                var ddlLocationid = $("#ddlLocation").val();
                var deptId = $("#ddlDepartments").val();
                var subDeptId = $("#ddlSubDepartments").val();
                var extraTypeId = $("#ddlExtraType").val();
                var FineType = $("#ddlFineType").val();
                var year = $("#ddlYear").val();
                var month = $("#ddlMonth").val();
                var routecode = $('#RouteCodeTxt').val();
                var fDate = $("#txtJoiningFromDate").val();
                var toDate = $("#txtJoiningToDate").val();
                var EmpNo = $("#txtEmployeeCode").val();
                var empInfoMode = $('input[name="ctl00$ContentPlaceHolder1$mode"]:checked').val();
                var empMode = $("#ddlempmode").val();
                var via = $("#ddlViaProcedure").val();
                var reportType = $("#ddlreporttype").val();
                var payMode = $("#ddlpaymentmode").val();
                var Hid_ADVCodes = $("#hidAdvanceSalaryCode").val();
                if (EReportName.PaySlipsPrint == reportID) {
                    if (EmpNo == '' && deptId == 0) {
                        $('#pnlmessage1').removeAttr('hidden');
                        $("html, body").animate({ scrollTop: 0 }, "slow");
                        $("#msgType").addClass("error");
                        $('#lblMSG').html("Please Select Dept and  location!");
                        $('#msgTitle').html("Error! ");
                        return false;
                    }
                    if (subDeptId == 0 || subDeptId == "0") {
                        $('#pnlmessage1').removeAttr('hidden');
                        $("html, body").animate({ scrollTop: 0 }, "slow");
                        $("#msgType").addClass("error");
                        $('#lblMSG').html("Please Select Sub Dept and  location!!");
                        $('#msgTitle').html("Error! ");
                        return false;
                    }
                    
                 


                }
                if (EReportName.HUMLeopAttendanceReport == reportID) {
                    var msg = "";
                   
                    if (cityId == "0" && EmpNo == '') {
                        msg = "Please Select City";
                    }
                    if (fDate == "" || toDate == "") {
                        msg = "Please Select Date Range!";
                    }
                    if (msg != "") {
                        $('#pnlmessage1').removeAttr('hidden');
                        $("html, body").animate({ scrollTop: 0 }, "slow");
                        $("#msgType").addClass("error");
                        $('#lblMSG').html(msg);
                        $('#msgTitle').html("Error! ");
                        return false;
                    }

                }
                if (EReportName.PaySlipsPrint == reportID) {

                    if (subDeptId == 0 || subDeptId == "0") {
                        msg = "Please select Sub department";
                        return false;
                    }
                }


                debugger;

                var param = {
                    ReportID: reportID,
                    Month: month,
                    Year: year,
                    ExtraTypeId: extraTypeId,
                    ZoneID: zoneId,
                    CityID: cityId,
                    DivisionID: divisionId,
                    BUID: buId,
                    DeptID: deptId,
                    SubDeptID: subDeptId,
                    fromDate: fDate,
                    ToDate: toDate,
                    empNO: EmpNo,
                    EmpInfoMode: empInfoMode,
                    EmpMode: empMode,
                    ViaProcedure: via,
                    ReportType: reportType,
                    PaymentMode: payMode,
                    hidAdvanceSalaryCode: Hid_ADVCodes,
                    fineType: FineType,
                    RouteCode: routecode,
                    locationID: ddlLocationid
                };

                var data = { reportParams: param };
                $('#PageUpdateProgress').show();
                $.ajax({
                    type: "POST",
                    url: "ReportManager.aspx/GetReportData",
                    data: JSON.stringify(data),
                    //data: "{ 'zoneId': '" + zoneId + "', 'cityId': '" + cityId + "', 'divisionId': " + divisionId + ", 'buId': " + buId + ""+
                    //    ", 'deptId': " + deptId + ", 'subDeptId': " + subDeptId + ", 'extraType': " + extraTypeId + ", 'year': " + year + ", 'month': " + month + "}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: OnSuccess,
                    complete: function () {
                        $('#PageUpdateProgress').hide();
                    },
                    failure: function (response) {
                        alert(response.d);
                    },
                    error: function (response) {

                        alert(response.d);
                    }
                });

            }

            else {
                $('#pnlmessage1').removeAttr('hidden');
                $("html, body").animate({ scrollTop: 0 }, "slow");

            }

            return false;
        }
        function DisplayFilter(reportId) {

            reportId = reportId == undefined || reportId == "" ? 0 : parseInt(reportId);
            $(".filt").attr("hidden", "true");
            $("#pnlmessage1").attr("hidden", "true");
            $('#btnASV').css('display', 'none');

            switch (reportId) {
                case EReportName.EmployeeInformation:
                case EReportName.EmployeeInformationSummary:
                    $('#divfromDate').removeAttr('hidden');
                    $('#divToDate').removeAttr('hidden');
                    $('#divEmpInfoMode').removeAttr('hidden');
                    $('#divEmployee').removeAttr('hidden');
                    $('#divEmployeeCode').removeAttr('hidden');
                    $('label[for=ContentPlaceHolder1_rdActive]').html('Active');
                    $('label[for=ContentPlaceHolder1_rdLeft]').html('Left');
                    break;

                case EReportName.EmployeeAttendance:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    $('#divEmployee').removeAttr('hidden');
                    $('#divEmployeeCode').removeAttr('hidden');
                    break;

                case EReportName.EmployeePayDetails:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    $('#divEmployee').removeAttr('hidden');
                    $('#divEmployeeCode').removeAttr('hidden');

                    break;
                case EReportName.AllowanceReport:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    $('#divExtraType').removeAttr('hidden');
                    $('#divEmployee').removeAttr('hidden');
                    $('#divEmployeeCode').removeAttr('hidden');

                    break;
                case EReportName.DeductionReport:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    $('#divDeductionType').removeAttr('hidden');
                    $('#divEmployee').removeAttr('hidden');
                    $('#divEmployeeCode').removeAttr('hidden');

                    break;
                case EReportName.DeductionDetail:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    $('#divDeductionType').removeAttr('hidden');
                    break;
                case EReportName.CommissionDetail:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');

                    break;
                case EReportName.AdvanceSalaryDetail:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    $('#divEmployeeCode').removeAttr('hidden');
                    $('#divEmployee').removeAttr('hidden');

                    break;
                case EReportName.Salary_Comparison_Report:
                case EReportName.Commission_Comparison_Report:
                    $('#divfromDate').removeAttr('hidden');
                    $('#divToDate').removeAttr('hidden');
                    break;
                case EReportName.EmployeeAttendenceSummary:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    break;
                case EReportName.EmployeePayDetails:
                    $('#divEmployeeCode').removeAttr('hidden');
                    $('#divEmployee').removeAttr('hidden');
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    break;

                case EReportName.EmployeeCommissionDetail:
                    window.location.href = baseUrl + '/Reports/EmployeeCommissionDetail.aspx';
                    break;
                case EReportName.EmployeeLeavesStatusReport:

                    window.location.href = baseUrl + '/Reports/EmpLeaveStatusReport.aspx';
                    break;

                case EReportName.GratuityReport:
                    $('#divEmployeeCode').removeAttr('hidden');
                    $('#divEmployee').removeAttr('hidden');
                    $('#divEmpInfoMode').removeAttr('hidden');
                    break;
                case EReportName.PaySlipView:
                    window.location.href = baseUrl + '/Reports/pay_slips_view.aspx';
                    break;
                case EReportName.PaySlipsPrint:
                    $('#divEmployeeCode').removeAttr('hidden');
                    $('#divEmployee').removeAttr('hidden');
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    $('#divEmployeeMode').removeAttr('hidden');
                    $('#divlocation').removeAttr('hidden');
                    break;

                case EReportName.HUMLeopAttendanceReport:
                    $('#divEmployeeCode').removeAttr('hidden');
                    $('#divEmployee').removeAttr('hidden');
                    $('#divfromDate').removeAttr('hidden');
                    $('#divToDate').removeAttr('hidden');
                    $('#divViaProcedure').removeAttr('hidden');


                    $('label[for=ContentPlaceHolder1_rdActive]').html('Registered');
                    $('label[for=ContentPlaceHolder1_rdLeft]').html('Un-Reg');
                    $('#divEmpInfoMode').removeAttr('hidden');

                    break;

                case EReportName.HUMLeopAttendanceRatio:

                    $('#divfromDate').removeAttr('hidden');
                    break;
                case EReportName.NewJoiningMonthWise:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    break;
                case EReportName.SalariesDetail:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    $('#divReportType').removeAttr('hidden');
                    $('#divPaymentMode').removeAttr('hidden');
                    
                    $("#ddlreporttype").children('option:gt(1)').hide();
                    break;
                case EReportName.SalariesInBanks:
                    window.location.href = baseUrl + '/Reports/SalariesInBank.aspx';
                    break;
                case EReportName.SalariesSummaryAccounts:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    $('#divReportType').removeAttr('hidden');
                    break;
                case EReportName.SalaryTracking:
                    window.location.href = baseUrl + '/Reports/salary_check.aspx';
                    break;
                case EReportName.EmployeeRouteDetail:
                    window.location.href = baseUrl + '/Reports/EmpRouteDetail.aspx';
                    break;
                case EReportName.LoanView:
                    window.location.href = baseUrl + '/Reports/loan_view.aspx';
                    break;
                
                case EReportName.Salary_In_Wallet:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    $('label[for=ContentPlaceHolder1_rdActive]').html('Cheque');
                    $('label[for=ContentPlaceHolder1_rdLeft]').html('Wallet');
                    $('#divEmpInfoMode').removeAttr('hidden');
                    break;
                case EReportName.AdvanceSalaryVouchers:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    $('#divEmployeeCode').removeAttr('hidden');
                    $('#divEmployee').removeAttr('hidden');
                    $('#btnASV').css('display', 'block');
                    break;
                case EReportName.FuelCardDetail:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    $('#divEmployeeCode').removeAttr('hidden');
                    $('#divEmployee').removeAttr('hidden');
                    $('#divReportType').removeAttr('hidden');
                    break;
                case EReportName.CodDetail:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    $("#divBU").attr("hidden", "true");
                    $("#divDivision").attr("hidden", "true");
                    $("#divDept").attr("hidden", "true");
                    $("#divSubDept").attr("hidden", "true");
                    break;
                case EReportName.ConsignmentDetail:
                    $('#divMonth').removeAttr('hidden');
                    $('#divYear').removeAttr('hidden');
                    $('#divRouteCode').removeAttr('hidden');
                    $("#divBU").attr("hidden", "true");
                    $("#divDivision").attr("hidden", "true");
                    $("#divDept").attr("hidden", "true");
                    $("#divSubDept").attr("hidden", "true");
                    break;
                case EReportName.FuelDetail:
                    debugger
                    
                    break;
            }
        }
        function PrintAdvanceSalaryVouchers() {
            debugger;
            if (reportID != 0) {
                var empIDs = '';
                var myTable = $('#tblReport').DataTable();
                // var data = myTable.rows().data();


                myTable.rows().every(function (index, element) {

                    var row = $(this.node());
                    var IsCheck = row.find('td input[type=checkbox]').is(":checked")
                     if (IsCheck) {

                        var empID = row.find("td")[0].innerHTML;
                        empIDs += empID + ",";
                        $("#hidAdvanceSalaryCode").val(empIDs);
                    }

                });
                debugger;
                var msg = "";
                if (empIDs == '') {
                    msg = "Please select atleast one Employee";
                    if (msg != "") {
                        $('#pnlmessage1').removeAttr('hidden');
                        $("html, body").animate({ scrollTop: 0 }, "slow");
                        $("#msgType").addClass("error");
                        $('#lblMSG').html(msg);
                        $('#msgTitle').html("Error! ");
                        return false;
                    }
                }
                else if (empIDs != '') {
                    return LoadReport();
                }

            }


        }

    </script>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">

        <ContentTemplate>
            <div class="content_fullwidth">
                <div id="pnlmessage" runat="server"></div>
                <div id="pnlmessage1" hidden>
                    <div id="msgType" class="error">
                        <div class='message-box-wrap'><strong id="msgTitle">Error!</strong><span id="lblMSG">Please Select Report</span></div>
                    </div>
                </div>

                <div style="margin-bottom: 20px;"></div>
                <div class="container">

                    <fieldset>
                        <legend>Report</legend>
                        <div class="row">
                            <div class="col-md-4">
                                <label class="heading_black_thin">Select Report</label>
                                <asp:DropDownList ID="ddlReports" ClientIDMode="Static" runat="server" CssClass="form-control req" AutoPostBack="false"></asp:DropDownList>
                                <cc1:CascadingDropDown ID="csddlReports" runat="server" Category="Reports" EmptyText="No Report Found" LoadingText="Loading Reports" PromptText="Please Select Report" SelectedValue="0" ServiceMethod="GetReports" TargetControlID="ddlReports" PromptValue="0" EmptyValue="0" UseContextKey="True"></cc1:CascadingDropDown>
                            </div>
                        </div>
                    </fieldset>

                    <fieldset id="FS_CommonFilter">
                        <legend>Filters</legend>
                        <div class="row" style="min-height: 370px">

                            <div id="divZone" class="col-md-3" class="zoneDiv">
                                <label class="heading_black_thin">Zone</label>
                                <asp:DropDownList ID="ddlZone" ClientIDMode="Static" runat="server" CssClass="form-control req" AutoPostBack="false">
                                </asp:DropDownList>
                                <cc1:CascadingDropDown ID="cddDdlZone" runat="server" Category="Zone" EmptyText="No Zone Found" LoadingText="Loading Zones" PromptText="All Zones" SelectedValue="0" ServiceMethod="GetZones" TargetControlID="ddlZone" PromptValue="0" EmptyValue="0" UseContextKey="True"></cc1:CascadingDropDown>
                            </div>

                            <div id="divCity" class="col-md-3">

                                <label id="labelCity" class="heading_black_thin">City</label>
                                <asp:DropDownList ID="ddlCity" ClientIDMode="Static" runat="server" CssClass="form-control  req" AutoPostBack="false"></asp:DropDownList>
                                <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="All Cities" LoadingText="Loading Cities" ParentControlID="ddlZone" PromptText="All Cities" SelectedValue="0" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="0" EmptyValue="0"></cc1:CascadingDropDown>

                            </div>

                              <div id="divlocation" class="col-md-3 filt">

                                <label class="heading_black_thin">Location</label>
                                <asp:DropDownList ID="ddlLocation" runat="server" ClientIDMode="Static" CssClass="form-control req" AutoPostBack="false">
                                </asp:DropDownList> 
                                <cc1:CascadingDropDown ID="cdddLocation" runat="server" Category="Location"  ParentControlID="ddlCity" EmptyText="No Location Found" LoadingText="Loading Location" PromptText="All Location " SelectedValue="0" ServiceMethod="GetLocations" TargetControlID="ddlLocation" PromptValue="0" EmptyValue="0" UseContextKey="True"></cc1:CascadingDropDown> 


                            </div>

                            <div type="hidden" id="divBU" class="col-md-3 filt">

                                <label class="heading_black_thin">Bussiness Unit</label>
                                <asp:DropDownList ID="ddlDivision" runat="server" ClientIDMode="Static" CssClass="form-control req" AutoPostBack="false">
                                </asp:DropDownList>
                                <cc1:CascadingDropDown ID="cdddlDivision" runat="server" Category="Division" EmptyText="No Division Found" LoadingText="Loading Division" PromptText="All Bussiness Unit" SelectedValue="0" ServiceMethod="GetDivision" TargetControlID="ddlDivision" PromptValue="0" EmptyValue="0" UseContextKey="True"></cc1:CascadingDropDown>


                            </div>

                            <div type="hidden"  id="divDivision"  class="col-md-3 filt">

                                <label class="heading_black_thin">Division</label>
                                <asp:DropDownList ID="ddlBU" runat="server" ClientIDMode="Static" CssClass="form-control req" AutoPostBack="false" OnSelectedIndexChanged="ddlBU_SelectedIndexChanged"></asp:DropDownList>
                                <cc1:CascadingDropDown ID="cdddlBU" runat="server" Category="BUnit" EmptyText="No B.U Found" LoadingText="Loading B.U" PromptText="All Division" SelectedValue="0" ServiceMethod="GetBU" TargetControlID="ddlBU" PromptValue="0" EmptyValue="0" UseContextKey="True"></cc1:CascadingDropDown>

                            </div>

                            <div id="divDept" class="col-md-3">

                                <label class="heading_black_thin">Department</label>

                                <asp:DropDownList ID="ddlDepartments" ClientIDMode="Static" runat="server" CssClass="form-control"></asp:DropDownList>
                                <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" ParentControlID="ddlBU" EmptyText="All Departments" LoadingText="Loading Departments" SelectedValue="0" PromptText="All Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments" PromptValue="0" EmptyValue="0"></cc1:CascadingDropDown>

                            </div>

                            <div id="divSubDept" class="col-md-3">
                                <label id="label3" runat="server" class="heading_black_thin">Sub-Department</label>


                                <asp:DropDownList ID="ddlSubDepartments" ClientIDMode="Static" runat="server" CssClass="form-control"></asp:DropDownList>
                                <cc1:CascadingDropDown ID="cddDdlSubDepartments" runat="server" Category="SubDepartment" EmptyText="All Departments" LoadingText="Loading Sub_Departments" ParentControlID="ddlDepartments" SelectedValue="0" PromptText="All Departments" TargetControlID="ddlSubDepartments" ServiceMethod="GetSubDepartments" PromptValue="0" EmptyValue="0"></cc1:CascadingDropDown>

                            </div>

                            <div id="divEmployee" class="col-md-3 filt">


                                <label id="spanEmployee" class="heading_black_thin" title="14 digit Employee No">Employee</label>





                                <asp:TextBox ClientIDMode="Static" ID="txtEmployeeDescription" runat="server" CssClass="form-control" AutoPostBack="false"></asp:TextBox>
                                <cc1:AutoCompleteExtender ID="AutoCompleteExtender2" TargetControlID="txtEmployeeDescription" ServiceMethod="getemployeecitywise" CompletionSetCount="100"
                                    runat="server" MinimumPrefixLength="1" CompletionInterval="100" EnableCaching="false"
                                    ServicePath="~/WebServices/GLService.asmx" CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                    CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                                </cc1:AutoCompleteExtender>
                                <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                    TargetControlID="txtEmployeeDescription"
                                    WatermarkText="Use wildcard '%'"
                                    WatermarkCssClass="watermarked form-control" />

                            </div>

                            <div id="divEmployeeCode" class="col-md-3 filt">
                                <label class="heading_black_thin" title="14 digit Employee No">Employee Code</label>
                                <asp:TextBox ID="txtEmployeeCode" ClientIDMode="Static" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>

                                <input type="hidden" id="hidAdvanceSalaryCode" name="hidAdvanceSalaryCode" />

                            </div>
                            <div id="divRouteCode" class="col-md-3 filt">
                                <label class="heading_black_thin" >Route Code</label>
                                <asp:TextBox ID="RouteCodeTxt" ClientIDMode="Static" runat="server" CssClass="form-control" ></asp:TextBox>

                              
                            </div>
                            <div id="divfromDate" class="col-md-3 filt" hidden>
                                <label id="lblFromDate" class="heading_black_thin">From Date</label>
                                <asp:TextBox ID="txtJoiningFromDate" ClientIDMode="Static" runat="server" CssClass="form-control" AutoPostBack="false" />
                                <cc1:CalendarExtender BehaviorID="_JoiningFromDate" ClientIDMode="Static" runat="server" Format="dd/MM/yyyy" CssClass="Calendar" Animated="true"
                                    TargetControlID="txtJoiningFromDate">
                                </cc1:CalendarExtender>

                            </div>

                            <div id="divToDate" class="col-md-3 filt" hidden>
                                <label id="lblToDate" class="heading_black_thin">To Date</label>
                                <asp:TextBox ID="txtJoiningToDate" ClientIDMode="Static" runat="server" CssClass="form-control" AutoPostBack="false" />
                                <cc1:CalendarExtender ID="_JoiningToDate" runat="server" Format="dd/MM/yyyy" CssClass="Calendar"
                                    TargetControlID="txtJoiningToDate">
                                </cc1:CalendarExtender>

                            </div>

                            <div id="divMonth" class="col-md-3 filt" hidden>
                                <label class="heading_black_thin">Month</label>
                                <asp:DropDownList ID="ddlMonth" ClientIDMode="Static" runat="server" CssClass="form-control" AutoPostBack="false"></asp:DropDownList>
                                <cc1:CascadingDropDown ID="CascadingDropDown2" runat="server" Category="Month" EmptyText="Error" LoadingText="Loading Month" ServiceMethod="GetMonth" TargetControlID="ddlMonth" PromptValue="0" EmptyValue="0" UseContextKey="True"></cc1:CascadingDropDown>

                            </div>

                            <div id="divYear" class="col-md-3 filt" hidden>
                                <label id="lblYear" class="heading_black_thin">Year</label>
                                <asp:DropDownList ID="ddlYear" runat="server" ClientIDMode="Static" CssClass="form-control" AutoPostBack="false"></asp:DropDownList>
                                <cc1:CascadingDropDown ID="CascadingDropDown1" runat="server" Category="year" EmptyText="Error" LoadingText="Loading Year" ServiceMethod="GetYear" TargetControlID="ddlYear" PromptValue="0" EmptyValue="0" UseContextKey="True"></cc1:CascadingDropDown>


                            </div>

                            <div id="divExtraType" class="col-md-3 filt" hidden>
                                <label class="heading_black_thin">Extra Type</label>
                                <asp:DropDownList ID="ddlExtraType" ClientIDMode="Static" runat="server" CssClass="form-control req"></asp:DropDownList>
                            </div>
                            <div id="divDeductionType" class="col-md-3 filt" hidden>
                                <label class="heading_black_thin">Deduction Type</label>
                                <asp:DropDownList ID="ddlFineType" ClientIDMode="Static" runat="server" CssClass="form-control"></asp:DropDownList>

                            </div>

                            <div id="divViaProcedure" class="col-md-3 filt" hidden>
                                <label class="heading_black_thin">Via Procedure</label>
                                <asp:DropDownList ID="ddlViaProcedure" ClientIDMode="Static" runat="server" CssClass="form-control">

                                    <asp:ListItem Text="All" Value="0" />
                                    <asp:ListItem Text="Mobile" Value="1" />
                                    <asp:ListItem Text="Web" Value="2" />
                                    <asp:ListItem Text="Proxy" Value="3" />

                                </asp:DropDownList>
                            </div>



                            <div id="divEmployeeMode" class="col-md-3 filt" hidden>
                                <label class="heading_black_thin">Employee Mode</label>
                                <asp:DropDownList ClientIDMode="Static" ID="ddlempmode" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">All</asp:ListItem>
                                    <asp:ListItem Value="1">Without commission</asp:ListItem>
                                    <asp:ListItem Value="2">With commission</asp:ListItem>
                                </asp:DropDownList>
                            </div>



                            <div id="divPaymentMode" class="col-md-3 filt" hidden>
                                <label class="heading_black_thin">Payment Mode</label>

                                <asp:DropDownList ID="ddlpaymentmode" ClientIDMode="Static" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="All" Selected="True" Value="0" />
                                    <asp:ListItem Text="Bank" Value="1" />
                                    <asp:ListItem Text="Cash" Value="2" />
                                </asp:DropDownList>

                            </div>


                            <div id="divReportType" class="col-md-3 filt" hidden>
                                <label id="lblreport" class="heading_black_thin">Report Type</label>

                                <asp:DropDownList ID="ddlreporttype" ClientIDMode="Static" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="Summary" Selected="True" Value="1" />
                                    <asp:ListItem Text="Detail" Value="2" />
                                    <asp:ListItem Text="Not Enrolled" Value="3" />
                                     <asp:ListItem Text="Enrolled" Value="4" />
                                </asp:DropDownList>


                            </div>


                            <div id="divEmpInfoMode" class="col-md-3 margin_top3 filt" hidden>


                                <label id="lblMode" class="heading_black_thin">Mode</label>

                                <asp:RadioButton ID="rdActive" runat="server" value="A" GroupName="mode" Text="Active" Checked="true" />
                                <asp:RadioButton ID="rdLeft" runat="server" value="L" Text="Left" GroupName="mode" />

                            </div>






                        </div>




                    </fieldset>


                    <div class="buttonWrapper">
                        <asp:HiddenField ID="ModeUpdate" Value="0" runat="server" />

                        <asp:Button ID="btnUpload" ClientIDMode="Static" runat="server" Text="View Report"  OnClick="btnUpload_Click" />
                        <asp:Button ID="btnASV" ClientIDMode="Static" runat="server" Style="display: none" OnClientClick="return PrintAdvanceSalaryVouchers();" Text="Export Vouchers" ValidationGroup="vg" />
                        <%-- <asp:Button ID="btnupdate" runat="server" Text="Update" Enabled="true" ValidationGroup="vg" />
                                    <asp:Button ID="btndelete" runat="server" Text="Delete" OnClientClick="return confirm('Do you want to delete?')" Enabled="true" />OnClick="btnsave_Click"   --%>
                        <asp:Button ID="btnreset" runat="server" Text="Reset" Enabled="true" OnClick="btnreset_Click" />
                    </div>

                    <%--     <fieldset>--%>
                    <legend>View Report</legend>
                    <br />
                    <div class="row">
                        <div id="divTableRpt" class="col-md-12">
                            <table style="width:100%;" id="tblReport" class="table table-bordered"></table>
                        </div>


                    </div>
                    <%--  </fieldset>--%>
                </div>
            </div>






            <asp:UpdateProgress runat="server" ClientIDMode="Static" ID="PageUpdateProgress" DisplayAfter="0" DynamicLayout="true"
                AssociatedUpdatePanelID="UpdatePanel1">
                <ProgressTemplate>
                    <div class="bgTran"></div>
                    <div class="Loading">Please Wait...  <i class="fa fa-cog fa-spin fa-2x"></i></div>
                </ProgressTemplate>

            </asp:UpdateProgress>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
