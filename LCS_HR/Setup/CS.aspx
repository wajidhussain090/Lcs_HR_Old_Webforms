<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CS.aspx.cs" MasterPageFile="~/MasterPage.master" EnableEventValidation="false" Inherits="_Default" %>



<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        body {
            font-family: Arial;
            /*font-size: 10pt;*/
        }
        /*#chart
        {
            width: 900px;
            height: 500px;
        }*/
        #chart div {
            width: 100px;
        }

        #chart span {
            color: red;
            font-size: 7pt;
            font-style: italic;
        }

        #chart img {
            height: 60px;
            width: 60px;
        }
    </style>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript" src="https://www.google.com/jsapi"></script>
    <script type="text/javascript">
        google.setOnLoadCallback(init);
        google.load("visualization", "1", { packages: ["orgchart"] });

        function drawChart() {
            debugger;
            var c = $("#ContentPlaceHolder1_ddlCity").val();
            var d = $("#ContentPlaceHolder1_ddlDepartments").val();
            if (c != '00' || d != '00') {
                var obj = { Cityid: c, deptId: d };

                $.ajax({
                    type: "POST",
                    url: "CS.aspx/GetChartData",
                    data: JSON.stringify(obj),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (r) {
                        debugger;
                        var data = new google.visualization.DataTable();
                        data.addColumn('string', 'Entity');
                        data.addColumn('string', 'ParentEntity');
                        data.addColumn('string', 'ToolTip');

                        for (var i = 0; i < r.d.length; i++) {

                            var employeeId = r.d[i][0].toString();
                            var employeeName = r.d[i][1];
                            var designation = r.d[i][2];
                            var reportingManager = r.d[i][3] != null ? r.d[i][3].toString() : '';
                            var reportingManagerName = r.d[i][4] != null ? r.d[i][4].toString() : '';
                            var ReportToKey = reportingManager + reportingManagerName;
                            data.addRows([[{ v: employeeId, f: employeeName + '<div>(<span>' + designation + '</span>)</div><img src = "/images/Emp.png" />' + '<b style ="font-size:20px;">' + (i + 1) + '</b>' }, reportingManager, designation]]);
                        }




                       // data.addRows([[{ v: '00000000003188', f: 'Rizwan Saadat' + '<div>(<span>EXECUTIVE DIRECTOR</span>)</div><img src = "/images/Emp.png" />' + '<b style ="font-size:20px;"></b>' }, "", "EXECUTIVE DIRECTOR"]]);
                        debugger;
                        var chart = new google.visualization.OrgChart($("#chart")[0]);
                        chart.draw(data, { allowHtml: true });
                    },
                    failure: function (r) {
                        alert(r.d);
                    },
                    error: function (r) {
                        alert(r.d);
                    }
                });
            }

        }

        function init() {

            $('#btnView').click(function () {
                drawChart();
            });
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
                                    <legend>Filters</legend>
                                    <table width="40%" border="0" cellpadding="0" cellspacing="0">
                                        <tbody></tbody>
                                    </table>
                                    <table class="formTable" width="50%" border="0" cellpadding="0" cellspacing="5">
                                        <tbody>

                                            <tr>
                                                <td class="fCaption" width="100">
                                                    <span id="spanCity" class="heading_black_thin">City</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlCity" runat="server" CssClass="ddl req" AutoPostBack="false">
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="fCaption">
                                                    <span id="spanDepartment" runat="server" class="heading_black_thin">Department</span>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlDepartments" runat="server" CssClass="ddl"></asp:DropDownList>
                                                    <cc1:CascadingDropDown ID="cddDdlCity" runat="server" Category="City" EmptyText="No Cities Found" LoadingText="Loading Cities" PromptText="All Cities" SelectedValue="00" ServiceMethod="GetCities" TargetControlID="ddlCity" PromptValue="00" EmptyValue="00" UseContextKey="True"></cc1:CascadingDropDown>
                                                    <cc1:CascadingDropDown ID="cddDdlDepartments" runat="server" Category="Department" EmptyText="All Departments" LoadingText="Loading Departments" ParentControlID="ddlCity" SelectedValue="00" PromptText="All Departments" TargetControlID="ddlDepartments" ServiceMethod="GetDepartments" PromptValue="00" EmptyValue="00"></cc1:CascadingDropDown>
                                                </td>
                                            </tr>



                                        </tbody>
                                    </table>


                                </fieldset>

                                <div class="buttonWrapper">
                                    <button id="btnView" type="button">View</button>
                                </div>
                                <div id="chart"></div>
                            </td>
                        </tr>
                    </table>

                </div>

                <asp:UpdateProgress runat="server" ID="PageUpdateProgress" DisplayAfter="0" DynamicLayout="true"
                    AssociatedUpdatePanelID="UpdatePanel1">
                    <ProgressTemplate>
                        <div class="bgTran"></div>
                        <div class="Loading">Please Wait...  <i class="fa fa-cog fa-spin fa-2x"></i></div>
                    </ProgressTemplate>

                </asp:UpdateProgress>
            </div>
        </ContentTemplate>

    </asp:UpdatePanel>

</asp:Content>
