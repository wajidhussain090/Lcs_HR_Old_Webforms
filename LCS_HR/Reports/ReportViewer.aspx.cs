using CrystalDecisions.CrystalReports.Engine;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using static ReportManagerRepo;
using System.Text;

public partial class Reports_ReportViewer : System.Web.UI.Page
{
    private ReportDocument reportDocument = new ReportDocument();
    ReportParams rt;
    protected void Page_Init(object sender, EventArgs e)
    {
        HttpResponse.RemoveOutputCacheItem("/ReportViewer.aspx");
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        LoadReport();
    }

    private void LoadReport()
    {

        string reportParams = GetSessionValue("ReportsParams", "ReportType");
        if (!IsPostBack)
        {
            if (ViewState["ReportParameters"] == null)
            {
                ViewState["ReportParameters"] = reportParams;
            }
        }

        rt = JsonConvert.DeserializeObject<ReportParams>(ViewState["ReportParameters"].ToString());
        if (rt == null)
        {
            rt = new ReportParams();
            rt.ReportID = 0;
        }
        switch (rt.ReportID)
        {
            case (int)EReportName.EmployeeAttendance:


                using (var _connection = DAL.GetConnection())
                {

                    AttendanceCalculator _attendanceCalc = null;


                   if (!string.IsNullOrEmpty(rt.empNO) && rt.empNO != "0")
                    {
                        _attendanceCalc =
                     new AttendanceCalculator(rt.Year, rt.Month,
                         LogsDataMode.EmployeeWise, rt.empNO.Trim(),
                         true, _connection);
                    }

                    else if (rt.SubDeptID != 0 || rt.DeptID !=0 )
                    {
                        _attendanceCalc =
                      new AttendanceCalculator(rt.Year, rt.Month,
                          LogsDataMode.DepartmentWise, rt.SubDeptID.ToString(),
                          true, _connection,"",false,-1,-1,int.Parse(rt.CityID),rt.DeptID);
                    }
                  
                   
                    else if (!string.IsNullOrEmpty(rt.CityID) && rt.CityID != "0")
                    {
                        _attendanceCalc =
                      new AttendanceCalculator(rt.Year, rt.Month,
                          LogsDataMode.CityWise, rt.CityID.ToString(),
                          true, _connection);
                    }

                    _attendanceCalc.ProcessAttendance();
                    ReportsClass rptClass = new ReportsClass(
                                null,
                                @"Rpts\attendance.rpt",
                                string.Format("Employee Attendance Report ({0},{1})", rt.Month, rt.Year),
                                "Leopards Courier Service Pvt. Ltd",
                                0,
                                Response);

                    int days = 0;
                    rptClass.CrystallParameters.Add("year", rt.Year);
                    rptClass.CrystallParameters.Add("month", rt.Month);
                    if (rt.Month - 1 == 0)
                    {
                        days = DateTime.DaysInMonth(rt.Year - 1, 12);
                        rptClass.CrystallParameters.Add("MonthDiff", 12);
                        rptClass.CrystallParameters.Add("yearDiff", rt.Year - 1);

                    }
                    else
                    {
                        days = DateTime.DaysInMonth(rt.Year, rt.Month - 1);
                        rptClass.CrystallParameters.Add("MonthDiff", rt.Month - 1);
                        rptClass.CrystallParameters.Add("yearDiff", rt.Year);
                    }

                    //rptClass.CrystallParameters.Add("InTime","");
                    //rptClass.CrystallParameters.Add("OutTime","");
                    //rptClass.CrystallParameters.Add("Shift Name","");

                    rptClass.CrystallParameters.Add("mondays", days);
                    rptClass.CrystallParameters.Add("Holidays", _attendanceCalc.GetHolidaysJointStr());
                    rptClass.CrystallParameters.Add("Leaves", _attendanceCalc.GetLeavesJointStr());
                    _attendanceCalc.ProcessAjustmentsForReporting();

                    var resultSet = _attendanceCalc.GetAttendanceFlags().Copy();
                    TransformResultSet(resultSet, _connection);

                    rptClass.Data = resultSet;
                    rptClass.PrintReport();


                }

                break;

            case (int)EReportName.EmployeeInformation:
                EmployeeInfo(rt.empNO);

                break;
            case (int)EReportName.EmployeePayDetails:
              //  EmpPayDetail(); //To DO As For Need
               
                break;
            case (int)EReportName.GratuityReport:
                EmpGraduity();

                break;
            case (int)EReportName.PaySlipsPrint:
                EmpPaySlipPrint(Session["userid"].ToString());

                break;
            case (int)EReportName.Salary_In_Wallet:
                SalaryInChequeOrWallet();

                break;
            case (int)EReportName.AdvanceSalaryVouchers:
                AdvanceSalVoucherPrint();

                break;
            case (int)EReportName.EmployeeAttendenceSummary:

                AttendanceSummaryReort();
                break;
            case (int)EReportName.EmployeesList:
                EmpListReport();
                break;
        }
    }


    private void EmpListReport()
    {


        string criteria = "''";

        using (var con = DAL.GetConnection())
        {
            string sqlQuery = @"SELECT
City.Code CityCode,
City.FullName cityName,
Dept.`SDID` DeptCode,
Dept.FullName deptName,
deptDet.emp_no,
IFNULL(GetEmpCurrentDesignationName(perDet.EMP_NO,NOW()),'NILL')Designation,
-- GetEmpCode(deptDet.emp_no)EmpCode, 
perDet.name `Name`,
perDet.F_NAME,
perDet.NIC_NO,
perDet.`Emp_WalletNumber`,
bnk.`AccountNo` AS BankAccountNo,
IFNULL(GetRoutCode(deptDet.emp_no),'NILL') RouteCode

FROM hr_employeedepartmentdetails deptDet
INNER JOIN `hr_subdepartment` Dept
ON deptDet.DeptCode = Dept.`SDID`
INNER JOIN `hr_parentdepartment` pd ON pd.`PDID`=dept.`ParentID`
INNER JOIN hr_employeepersonaldetail perDet
ON deptDet.emp_no = perDet.emp_no
INNER JOIN hr_city City
ON perDet.`P_CITY_CODE` = City.Code
INNER JOIN `hr_regionalzones` z ON z.`Code`=city.`RZoneCode`
LEFT JOIN `hr_employeebankdetails`  bnk ON bnk.`Emp_No` = perDet.`EMP_NO` AND bnk.`ToDate` IS NULL
LEFT JOIN   `hr_employeedivisiondetails`emdiv ON emdiv.`Emp_No` = perDet.`EMP_NO` AND emdiv.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` di ON di.`DivisionID` = emdiv.`Divisionid`
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID`
WHERE deptDet.ToDate IS NULL AND perDet.EMP_STATUS = 'A' AND perDet.LEFT_DATE IS NULL  ";


            if(!string.IsNullOrEmpty(rt.ZoneID) && rt.ZoneID!="0")
            {
                sqlQuery += " AND z.`Code`='"+rt.ZoneID+"'";
            }
           if(!string.IsNullOrEmpty(rt.CityID) && rt.CityID!="0")
            {
                sqlQuery += " AND city.`Code`='" + rt.CityID + "'";
            }
           else
            {
                sqlQuery += " AND city.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }
           if(!string.IsNullOrEmpty(rt.DivisionID.ToString()) && rt.DivisionID!=0)
            {
                sqlQuery +=" AND di.`DivisionID`='" + rt.DivisionID + "'";
            }
           if(!string.IsNullOrEmpty(rt.BUID.ToString()) && rt.BUID!=0)
            {
                sqlQuery += " AND bu.`BUID`='" + rt.BUID + "'";
            }
            if (!string.IsNullOrEmpty(rt.DeptID.ToString()) && rt.DeptID!=0)
            {
                sqlQuery += " AND pd.`PDID`='"+rt.DeptID+"'";
            }
            if(!string.IsNullOrEmpty(rt.SubDeptID.ToString()) && rt.SubDeptID!=0)
            {
                sqlQuery += " AND  dept.`SDID`='" + rt.SubDeptID + "'";
            }

            var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);


            resultSet.Columns.Remove("RouteCode");
            ReportsClass rptClass = new ReportsClass(
                    resultSet,
                    @"Rpts\empsList.rpt",
                    "List Of Employees Report",
                    "Leopards Courier Service Pvt. Ltd",
                    (Export)0,
                    Response
                    );


            if (Request[rt.CityID] == "00")
            {
                criteria += string.Format("City : {0}", "All Cities".ToDQuote()).ToNewLine();
            }
            else
            {
                // criteria += string.Format("City : {0}", ddlCity.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
            }

            if (Request[rt.DeptID.ToString()] == "00")
            {
                criteria += string.Format("Department : {0}", "All Departments".ToDQuote()).ToNewLine();

            }
            else
            {
                // criteria += string.Format("Department : {0}", ddlDepartments.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
            }


            rptClass.Criteria = criteria;
            rptClass.PrintReport();
        
    
                //else
                //{
                //    //Exporting to excel format
                //    //  LCS.ExportToExcel(resultSet, Response, "List_Of_Employees_Report", Context);
                //    ExcelExport exExport = null;
                //    // LCS.ExportToExcel(resultSet,Response,"List_Of_Employees_Report",Context,"deptName","");
                //    float contentSize = 12f;
                //    float headingSize = 14f;
                //    string _mainSheetHeading = "List Of Employees";

                //    if (string.IsNullOrEmpty(ddlCity.SelectedValue))//All Cities
                //    {


                //        exExport = new ExcelExport(
                //                                        true,
                //                                        _mainSheetHeading,
                //                                        100,
                //                                        contentSize,
                //                                        headingSize,
                //                                        true,
                //                                        "cityName",
                //                                        "City :",
                //                                        false
                //                                        );
                //        exExport.MainSheetName = "ListOfEmployees";
                //    }
                //    else //Specific City
                //    {
                //        if (string.IsNullOrEmpty(ddlDepartments.SelectedValue))// All Departs
                //        {
                //            exExport = new ExcelExport(
                //                true,
                //                                            _mainSheetHeading,
                //                                            100,
                //                                            contentSize,
                //                                            headingSize,
                //                                            true,
                //                                            "deptName",
                //                                            "Department:",
                //                                            false
                //                                            );
                //            exExport.MainSheetName = "ListOfEmployees";
                //        }
                //        else
                //        {
                //            exExport = new ExcelExport(
                //                                            true,
                //                                            _mainSheetHeading,
                //                                            100,
                //                                            contentSize,
                //                                            headingSize,
                //                                            false,
                //                                            "",
                //                                            "",
                //                                            false
                //                                            );
                //            exExport.MainSheetName = "ListOfEmployees";
                //        }
                //    }

                //    exExport.ExportToHttpResponse(resultSet, Response, Context, "ListOfEmployees");

                //}


            }


      
    }


    private void AttendanceSummaryReort()
    {
       

            string criteria = "''";
            //Year = int.Parse(ddlYear.SelectedValue);
            //Month = int.Parse(ddlMonth.SelectedValue);
            using (var con = DAL.GetConnection())
            {

                /* -----------------------------Getting Attendance of selected Month-------------------------------------- */
                var _attendanceData = FetchAttandanceData(con);

                /* Creating Custom Data Table for Report */

                var _tableSchema = GetDataTableSchema();

                /* -----------------------------Getting Departments Details-------------------------------------- */
                var departmentDetailsDataSource = GetDeparmentDetails(con);

                /* -----------------------------Getting List of Departments-------------------------------------- */
                var departmentsDataSource = GetDepartments(con);
                _tableSchema.Tables.Add(departmentDetailsDataSource);
                _tableSchema.Tables.Add(departmentsDataSource);


                _tableSchema.Tables[0].TableName = "rptTable";
                _tableSchema.Tables[1].TableName = "DepartmentDetails";
                _tableSchema.Tables[2].TableName = "Departments";

                /* ***************************Doing Main Calculations********************************************** */
                ProcessRecords(_tableSchema, _attendanceData, con);
                _tableSchema.Tables.Remove("DepartmentDetails");
                _tableSchema.Tables.Remove("Departments");

                ReportsClass rptClass = new ReportsClass(
                null,
                @"Rpts\attendance -Summary.rpt",
                string.Format("Employee Attendance Summary Report ({0},{1})", rt.Month, rt.Year),
                "Leopards Courier Service Pvt. Ltd",
                (Export)0,
                Response
                );


                if (Request[rt.CityID] == "00")
                {
                    criteria += string.Format("City : {0}", "All Cities".ToDQuote()).ToNewLine();
                }
                else
                {
                    criteria += string.Format("City : {0}", rt.CityID.ToDQuote()).ToNewLine();
                }

                if (Request[rt.SubDeptID.ToString()] =="00")
                {
                    criteria += string.Format("Department : {0}", "All Departments".ToDQuote()).ToNewLine();

                }
                else
                {
                    //criteria += string.Format("Department : {0}", rt.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
                }


                rptClass.Criteria = criteria;


                rptClass.Data = _tableSchema.Tables["rptTable"].Copy();
                rptClass.PrintReport();


            }


      
    }

    private DataTable FetchAttandanceData(MySqlConnection con)
    {
        DataTable _attandanceData = new DataTable();

        string sqlQuery = "";
        List<MySqlParameter> _params = new List<MySqlParameter>(){

        new MySqlParameter("@year",rt.Year),
        new MySqlParameter("@month",rt.Month)

        };


        sqlQuery = @"
SELECT
  perDet.emp_no,
  attDta.CHECKTIME,
  attDta.Day AS `day`
FROM hr_employeeattendance attDta
  INNER JOIN hr_employeepersonaldetail perDet
    ON attDta.emp_no = perDet.emp_no
  INNER JOIN hr_employeedepartmentdetails deptDet
    ON perDet.emp_no = deptDet.emp_no
    INNER JOIN `hr_city` c ON c.`Code`=perdet.`P_CITY_CODE`
    INNER JOIN `hr_regionalzones` z ON z.`Code`=c.`RZoneCode`
  INNER JOIN `hr_subdepartment` dept
    ON deptDet.DeptCode = dept.`SDID`
INNER JOIN `hr_parentdepartment` pd ON pd.`PDID`=dept.`ParentID`
LEFT JOIN   `hr_employeedivisiondetails`emdiv ON emdiv.`Emp_No` = perDet.`EMP_NO` AND emdiv.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` di ON di.`DivisionID` = emdiv.`Divisionid`
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID`
WHERE attDta.status <> 'D' AND attDta.Month = @month AND attDta.Year = @year
AND deptDet.ToDate IS NULL   ";
        //AND  GetEmpCurrntLoc(perDet.Emp_No) IN ({0})",string.IsNullOrEmpty(ddlDepartments.SelectedValue)?StateHelper.usercities:"");
     

        if(!string.IsNullOrEmpty(rt.ZoneID) && rt.ZoneID!="00")
        {
            sqlQuery += " AND z.`Code`='"+rt.ZoneID+"'";
        }

        if(!string.IsNullOrEmpty(rt.CityID) && rt.CityID!="00")
        {
            sqlQuery += " AND c.`Code`='"+rt.CityID+"'";
        }
        else
        {
            sqlQuery += " AND  c.`Code` IN (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
        }

        if(!string.IsNullOrEmpty(rt.DivisionID.ToString()) && rt.DivisionID!=0)
        {
            sqlQuery += " AND di.`DivisionID`='"+rt.DivisionID+"'";
        }

        if(!string.IsNullOrEmpty(rt.BUID.ToString()) && rt.BUID!=0)
        {
            sqlQuery += " AND bu.`BUID`='" + rt.BUID + "'";
        }
        if(!string.IsNullOrEmpty(rt.DeptID.ToString()) && rt.DeptID!=0)
        {
            sqlQuery += " AND pd.`PDID`='"+rt.DeptID+"'";
        }
        if(!string.IsNullOrEmpty(rt.SubDeptID.ToString()) && rt.SubDeptID!=0)
        {
            sqlQuery += " AND dept.`SDID`='"+rt.SubDeptID+"'";
        }
        try
        {
            _attandanceData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());

            if (_attandanceData.Rows.Count == 0)
            {
                throw new ArgumentException("No data found in selected month.");
            }
            _attandanceData.PrimaryKey = new DataColumn[] { _attandanceData.Columns["Emp_No"] ,
            _attandanceData.Columns["CHECKTIME"]
            };
        }
        catch (MySqlException)
        {

            throw new ArgumentException("Make sure Shift timings have been defined for all employees.");
        }

        return _attandanceData;
    }

    private DataSet GetDataTableSchema()
    {
        DataSet _dataSet = new DataSet();
        _dataSet.Tables.Add(GetCustomDt());
        return _dataSet;
    }

    private DataTable GetCustomDt()
    {
        DataTable _customDt = new DataTable();

        DataColumn _col = new DataColumn();

        //_col = new DataColumn("CityID", typeof(string));
        //_col.AllowDBNull = true;
        //_col.DefaultValue = null;
        //_customDt.Columns.Add(_col);


        //_col = new DataColumn("City", typeof(string));
        //_col.AllowDBNull = true;
        //_col.DefaultValue = null;
        //_customDt.Columns.Add(_col);

        _col = new DataColumn("DeptID", typeof(string));
        _col.AllowDBNull = true;
        _col.DefaultValue = null;
        _customDt.Columns.Add(_col);


        _col = new DataColumn("DepartmentName", typeof(string));
        _col.AllowDBNull = true;
        _col.DefaultValue = null;
        _customDt.Columns.Add(_col);

        for (int day = 1; day <= 31; day++)
        {
            _col = new DataColumn(day.ToString("00"), typeof(string));
            _col.AllowDBNull = true;
            _col.DefaultValue = "0";
            _customDt.Columns.Add(_col);

            _col = new DataColumn("TE_" + day.ToString("00"), typeof(string));
            _col.AllowDBNull = true;
            _col.DefaultValue = "0";
            _customDt.Columns.Add(_col);

        }

        _customDt.PrimaryKey = new DataColumn[] { _customDt.Columns["DeptID"] };

        return _customDt;
    }

    private DataTable GetDeparmentDetails(MySqlConnection con)
    {
        string sqlQuery = @"SELECT  he.Emp_No,  he.DeptCode,  he.FromDate,  he.ToDate FROM hr_employeedepartmentdetails he";

        //        string sqlQuery = @"SELECT DISTINCT deptDet.Emp_No, deptDet.DeptCode,deptDet.FromDate,deptDet.ToDate
        //FROM hr_employeeattendance attDta
        //INNER JOIN hr_employeedepartmentdetails deptDet ON attDta.emp_no = deptDet.Emp_No
        //INNER JOIN hr_department dept ON deptDet.DeptCode = dept.Code
        //INNER JOIN hr_city City ON dept.city_id = City.Code
        //WHERE deptDet.ToDate IS NULL";


        return DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
    }
    private DataTable GetDepartments(MySqlConnection con)
    {
        //string sqlQuery = @"SELECT  Dept.Code,  Dept.FullName,  City.Code CityID,  City.FullName City FROM hr_department Dept  INNER JOIN hr_city City ON Dept.city_id = City.Code ";


        /* 04-Aug-2016 (B/C Status Column)
         * string sqlQuery = @"SELECT DISTINCT dept.Code, dept.FullName, City.Code CityID, City.FullName City
  FROM hr_employeeattendance attDta
  INNER JOIN hr_employeedepartmentdetails deptDet ON attDta.emp_no = deptDet.Emp_No
  INNER JOIN hr_department dept ON deptDet.DeptCode = dept.Code
  INNER JOIN hr_city City ON dept.city_id = City.Code
  WHERE deptDet.ToDate IS NULL  and MONTH(attDta.CHECKTIME) =@month AND YEAR(attDta.CHECKTIME) =@year "; */




        string sqlQuery = @"

SELECT DISTINCT
dept.`SDID` AS `Code`,
dept.FullName
-- City.Code CityID,
-- City.FullName City
FROM hr_employeeattendance attDta
INNER JOIN hr_employeedepartmentdetails deptDet
ON attDta.emp_no = deptDet.emp_no
INNER JOIN `hr_employeepersonaldetail` p ON p.`EMP_NO`=deptDet.`Emp_No`
INNER JOIN `hr_subdepartment` dept ON deptDet.DeptCode = dept.`SDID`
INNER JOIN `hr_parentdepartment` pd ON pd.`PDID` = dept.`ParentID`
INNER JOIN `hr_city` c ON c.`Code`=p.`P_CITY_CODE`
INNER JOIN `hr_regionalzones` z ON z.`Code`=c.`RZoneCode`
LEFT JOIN   `hr_employeedivisiondetails`emdiv ON emdiv.`Emp_No` = p.`EMP_NO` AND emdiv.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` di ON di.`DivisionID` = emdiv.`Divisionid`
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = pd.`BUID`
WHERE attDta.Status<>'D' AND  deptDet.ToDate IS NULL AND attDta.Month = @month AND attDta.Year =@year
 ";

        List<MySqlParameter> _params = new List<MySqlParameter>() {

        new MySqlParameter("@month",rt.Month),
        new MySqlParameter("@year",rt.Year)
        };

        if (!string.IsNullOrEmpty(rt.ZoneID) && rt.ZoneID!="00")
        {
            sqlQuery += " AND z.`Code`='" + rt.ZoneID + "'";
        }

        if(!string.IsNullOrEmpty(rt.CityID) && rt.CityID !="00")
        {
            sqlQuery += " AND c.`Code`='" + rt.CityID + "'";
        }
        else
        {
            sqlQuery += " AND  c.`Code` IN (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
        }
        if(!string.IsNullOrEmpty(rt.DivisionID.ToString()) && rt.DivisionID!=0)
        {
            sqlQuery += " AND di.`DivisionID`='"+rt.DivisionID+"'";
        }
       if(!string.IsNullOrEmpty(rt.BUID.ToString()) && rt.BUID!=0)
        {
            sqlQuery += " AND bu.`BUID`='" + rt.BUID + "'";
        }
       if(!string.IsNullOrEmpty(rt.DeptID.ToString()) && rt.DeptID!=0)
        { sqlQuery += " AND pd.`PDID`='" + rt.DeptID + "'";  }
       if(!string.IsNullOrEmpty(rt.SubDeptID.ToString())&& rt.SubDeptID!=0)
        { sqlQuery += " AND dept.`SDID`='" + rt.SubDeptID + "'"; }
        return DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());
    }

    private void ProcessRecords(DataSet customDataTables, DataTable __attendanceData, MySqlConnection con)
    {

        if (customDataTables.Tables["Departments"] != null)
        {
            if (customDataTables.Tables["Departments"].Rows.Count > 0)
            {
                if (customDataTables.Tables["DepartmentDetails"] != null)
                {
                    if (customDataTables.Tables["DepartmentDetails"].Rows.Count > 0)
                    {
                        int numberOfDays = DateTime.DaysInMonth(rt.Year, rt.Month);

                        var departmentDetaislEnum = customDataTables.Tables["DepartmentDetails"].AsEnumerable();
                        var attandanceEnum = __attendanceData.AsEnumerable().GroupBy(a => a.Field<int>("day"));

                        foreach (DataRow departmentRow in customDataTables.Tables["Departments"].Rows)
                        {
                            var Row = customDataTables.Tables["rptTable"].NewRow();
                            //Row["CityID"] = departmentRow.Field<string>("CityID");
                            //Row["City"] = departmentRow.Field<string>("City");
                            Row["DeptID"] = departmentRow.ItemArray[0].ToString();// departmentRow.Field<string>("Code");
                            Row["DepartmentName"] = departmentRow.Field<string>("FullName");

                            var empsIInDeparts = departmentDetaislEnum
                                    .Where(a => a.Field<int>("DeptCode").Equals(departmentRow.ItemArray[0]));
                            for (int day = 1; day <= numberOfDays; day++)
                            {
                                string colName = day.ToString("00");
                                var reEnumAttandance = attandanceEnum
                                                    .Where(a => a.Key == int.Parse(colName))
                                                     .SingleOrDefault();

                                IEnumerable<string> empsInDeparts = null;
                                //IEnumerable<string> empsInDeparts = null; empsIInDeparts
                                //                                    .Where(a => Range.DateTime(a.Field<DateTime>("FromDate"), a.Field<Nullable<DateTime>>("ToDate") ?? DateTime.Now).Contains(new DateTime(year, month, day)))
                                //                                    .Select(a => a.Field<string>("Emp_No"));
                                if (empsIInDeparts.FirstOrDefault() != null)
                                {

                                    string expression = string.Format("#{0}# >= FromDate and FromDate <= ISNULL(ToDate,#{1}#)", (new DateTime(rt.Year, rt.Month, day)).ToString("yyyy/MM/dd"), DateTime.Now.ToString("yyyy/MM/dd"));
                                    var colonDt = empsIInDeparts.CopyToDataTable();
                                    empsInDeparts = colonDt.Select(expression).AsEnumerable().Select(a => a.Field<string>("Emp_No"));

                                    if (empsInDeparts != null)
                                    {
                                        if (empsInDeparts.FirstOrDefault() != null)
                                        {
                                            empsInDeparts = empsInDeparts.Distinct();
                                        }
                                    }

                                }

                                if (empsInDeparts != null)
                                {
                                    if (reEnumAttandance != null)
                                    {
                                        var result = reEnumAttandance
                                                                      .Where(a => empsInDeparts.Contains(a.Field<string>("Emp_No"))).Select(a => a.Field<string>("Emp_No")).Distinct();
                                        if (result != null)
                                        {
                                            Row[colName] = result.Count();
                                            Row["TE_" + colName] = empsInDeparts.Count();
                                        }
                                        else
                                        {
                                            Row[colName] = result.Count();
                                            //Row["TE_" + colName] = "0";
                                            Row["TE_" + colName] = empsInDeparts.Count();
                                        }

                                    }
                                    else
                                    {
                                        Row[colName] = "0";
                                        //Row["TE_" + colName] = "0";
                                        Row["TE_" + colName] = empsInDeparts.Count();
                                    }

                                }
                                else
                                {
                                    Row[colName] = "0";
                                    //Row["TE_" + colName] = "0";
                                    Row["TE_" + colName] = empsInDeparts.Count();

                                }



                            }
                            customDataTables.Tables["rptTable"].Rows.Add(Row);
                        }
                    }
                    else
                    {
                        throw new ArgumentException("No departments details found.");

                    }
                }
                else
                {
                    throw new ArgumentException("No departments details found.");

                }
            }
            else
            {
                throw new ArgumentException("No departments found.");
            }
        }
        else
        {
            throw new ArgumentException("No departments found.");
        }

    }

    private string GetSessionValue(string sessionName, string itemName)
    {
        string sessionValue = string.Empty;
        if (Session[sessionName] != null)
        {
            sessionValue = Session[sessionName].ToString();

        }
        return sessionValue;
    }

    private void TransformResultSet(DataTable resultSet, MySqlConnection _connection)
    {
        /* Adding new column for Highlighting Deleted Logs by HR */
        resultSet.Columns.Add("AbsentDel", typeof(string));
        resultSet.Columns["AbsentDel"].DefaultValue = "";

        List<string> empsNos = new List<string>();
        string sqlqQuery = @"SELECT att.emp_no,GROUP_CONCAT(CONVERT(DATE_FORMAT(STR_TO_DATE(CONCAT(att.Year,'/',att.Month,'/',att.Day),'%Y/%m/%d'),'%Y/%m/%d'),CHAR) SEPARATOR '|')delDays  FROM hr_employeeattendance att
WHERE att.Status='D' AND  att.Year="+rt.Year+" AND att.Month="+rt.Month+" AND att.emp_no IN ({0}) GROUP BY att.emp_no;";
        foreach (DataRow row in resultSet.Rows)
        {
            empsNos.Add(row["emp_no"].ToString());
        }

        sqlqQuery = string.Format(sqlqQuery, string.Join(",", empsNos.ToArray()));


        DataTable delDays_dt = new DataTable();

        try
        {
            MySqlDataAdapter MySqlDataAdapter = new MySqlDataAdapter();
            MySqlDataAdapter.SelectCommand = new MySqlCommand("", new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString));
            MySqlDataAdapter.SelectCommand.CommandType = CommandType.Text;
            MySqlDataAdapter.SelectCommand.CommandText = @"SELECT att.emp_no,GROUP_CONCAT(CONVERT(DATE_FORMAT(STR_TO_DATE(CONCAT(att.Year,'/',att.Month,'/',att.Day),'%Y/%m/%d'),'%Y/%m/%d'),CHAR) SEPARATOR '|')delDays  FROM hr_employeeattendance att
WHERE att.Status='D' AND  att.Year="+rt.Year+" AND att.Month="+rt.Month+" AND att.emp_no IN (" + string.Join(",", empsNos.ToArray()) + ") GROUP BY att.emp_no;";

            MySqlDataAdapter.Fill(delDays_dt);
    
        }
        catch (Exception ex)
        {
            string a = "";
            a = ex.Message;
        }

      

        delDays_dt.PrimaryKey = new DataColumn[] { delDays_dt.Columns["emp_no"] };

        if (delDays_dt != null)
        {
            if (delDays_dt.Rows.Count > 0)
            {
                for (int rowCount = 0; rowCount < resultSet.Rows.Count; rowCount++)
                {
                    var row = delDays_dt.Rows.Find(resultSet.Rows[rowCount]["emp_no"].ToString());
                    if (row != null)
                    {
                        resultSet.Rows[rowCount]["AbsentDel"] = row["delDays"].ToString();
                    }
                    else
                    {
                        resultSet.Rows[rowCount]["AbsentDel"] = string.Empty;
                    }

                }
            }
            else
            {
                for (int rowCount = 0; rowCount < resultSet.Rows.Count; rowCount++)
                {
                    resultSet.Rows[rowCount]["AbsentDel"] = string.Empty;
                }



            }

        }



        DataTable empAppDate_dt = new DataTable();
       

        string date = rt.Year.ToString() + "-" + rt.Month.ToString() + "-30";// +DateTime.DaysInMonth(year, month);
        sqlqQuery = @"SELECT distinct perDet.EMP_NO emp_no,GetDateFormatted(perDet.APPOINT_DATE)appDt,perDet.generate_salary G_Sal ,
IF((YEAR(perDet.APPOINT_DATE)= " + rt.Year + " and MONTH(perDet.APPOINT_DATE)=" + rt.Month + @"),'Y','N')hightAppDate
FROM hr_employeepersonaldetail perDet INNER JOIN hr_employeeshifttimings empShifts ON perDet.EMP_NO = empShifts.Emp_No
inner join hr_employeedepartmentdetails dd on dd.Emp_No = perDet.EMP_NO and dd.Todate is null
INNER JOIN hr_subdepartment sd ON sd.`SDID` = dd.`DeptCode`
WHERE empShifts.FromDate<='" + date + "' and dd.FromDate <='" + date + "' and perDet.EMP_STATUS = 'A' AND perDet.APPOINT_DATE <= '" + date + "' ";

       


        if(rt.DeptID!=0)
        {
            sqlqQuery += "  and sd.`ParentID`=" + rt.DeptID + " ";
        }

        if (rt.SubDeptID!=0)
        {
            //_params.Add(new MySqlParameter("@deptID",ddldept.SelectedValue.Trim()));
            sqlqQuery += " and dd.DeptCode =" + rt.SubDeptID;
        }
      
        else if (!string.IsNullOrEmpty(rt.empNO) && rt.empNO!="0")
        {
            //_params.Add(new MySqlParameter("@empNo",txtempcode.Text.Trim()));
            sqlqQuery += " and perDet.EMP_NO=" + rt.empNO.Trim();
        }
        else if (!string.IsNullOrEmpty(rt.CityID) && rt.CityID != "0")
        {
            sqlqQuery += " and perdet.`P_CITY_CODE`=" + rt.CityID + " ";
        }

        //string query = @"SELECT distinct perDet.EMP_NO emp_no FROM hr_employeepersonaldetail";
        try
        {
            MySqlDataAdapter MySqlDataAdapter = new MySqlDataAdapter();
            //MySqlDataAdapter.SelectCommand = new MySqlCommand("", new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString));
            MySqlDataAdapter.SelectCommand = new MySqlCommand("", new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString));
            MySqlDataAdapter.SelectCommand.CommandType = CommandType.Text;
            MySqlDataAdapter.SelectCommand.CommandText = sqlqQuery;
            MySqlDataAdapter.SelectCommand.CommandTimeout = 5000;
            MySqlDataAdapter.Fill(empAppDate_dt);
            //MySqlCommand.Parameters.Clear();
        }
        catch (Exception ex)
        {
            throw;
        }


    
        empAppDate_dt.PrimaryKey = new DataColumn[] { empAppDate_dt.Columns["emp_no"] };

        resultSet.Merge(empAppDate_dt, false, MissingSchemaAction.AddWithKey);




    }

    private void EmployeeInfo(string empNo)
    {
        try
        {

           string sqlQuery = $@"

    SELECT 
    empDet.EMP_NO,
    empDet.APPOINT_DATE,
    empDet.LEFT_DATE,
    empDet.NAME,
    empDet.F_NAME,
    (CASE empDet.MARITAL_STATUS
        WHEN 'S' THEN 'Single'
        ELSE 'Married'
    END) MARITAL_STATUS,
    (CASE empDet.GENDER
        WHEN 'M' THEN 'Male'
        ELSE 'Female'
    END) GENDER,
    empDet.P_ADDRESS_1,
    (SELECT 
            c.FullName
        FROM
            hr_country c
        WHERE
            c.Code = empDet.P_COUNTRY_CODE
        LIMIT 0 , 1) P_COUNTRY_CODE,
    (SELECT 
            c.FullName
        FROM
            hr_city c
        WHERE
            c.Code = empDet.P_CITY_CODE
        LIMIT 0 , 1) P_CITY_CODE,
    (SELECT 
            dep.FullName
        FROM
            hr_employeedepartmentdetails depDet
                INNER JOIN
            hr_department dep ON depDet.DeptCode = dep.Code
        WHERE
            depDet.ToDate IS NULL
                AND emp_no = empDet.emp_no
        LIMIT 0 , 1) department,
    empDet.P_PHONE,
    empDet.T_ADDRESS_1,
    empDet.T_ADDRESS_2,
    (SELECT 
            c.FullName
        FROM
            hr_city c
        WHERE
            c.Code = empDet.T_CITY_CODE
        LIMIT 0 , 1) T_CITY_CODE,
    (SELECT 
            c.FullName
        FROM
            hr_country c
        WHERE
            c.Code = empDet.T_COUNTRY_CODE
        LIMIT 0 , 1) T_COUNTRY_CODE,
    empDet.T_PHONE,
    empDet.CELL_CONTACT_1,
    empDet.CELL_CONTACT_2,
    empDet.EMERG_CONTACT_1,
    empDet.EMERG_CONTACT_2,
    empDet.RELIGION,
    empDet.NATIONALITY,
    empDet.NIC_NO,
    empDet.BLOOD_GRP,
    empDet.NTN_NO,
    empDet.EOBI_NO,
    empDet.BIRTH_DATE,
    (SELECT 
            c.FullName
        FROM
            hr_country c
        WHERE
            c.Code = empDet.BIRTH_COUNTRY_CODE
        LIMIT 0 , 1) BIRTH_COUNTRY_CODE,
    (SELECT 
            c.FullName
        FROM
            hr_city c
        WHERE
            c.Code = empDet.BIRTH_CITY_CODE
        LIMIT 0 , 1) BIRTH_CITY_CODE,
    (CASE empDet.EMP_STATUS
        WHEN 'A' THEN 'Active'
        ELSE 'Inactive'
    END) EMP_STATUS,
    empDet.MOTHER_TONGUE,
    empDet.MARRIAGE_DATE,
    empDet.RETIREMENT_DATE,
    empDet.EMAIL_ADD,
    empDet.MARK_OF_ID,
    empDet.PASSPORT_NO,
    empDet.PAYROLL_START_DATE,
    (SELECT 
            empTyp.FullName
        FROM
            hr_employeetype empTyp
        WHERE
            empTyp.code = empDet.EMPLOYEE_TYPE) EMPLOYEE_TYPE,
    empDet.Comments,
    empDet.photo,
    empDet.attandanceid
FROM
    hr_employeepersonaldetail empDet where empDet.emp_no = '{empNo}';

SELECT 
    Emp_No,
    sno,
    DiseaseName,
    DiagnosticDetail,
    Checkup_HospitalName,
    FromDate,
    ToDate
FROM
    hr_employeemedical where emp_no = '{empNo}';

SELECT 
    Emp_No,
    sno, 
    DegreeTitle,
    Area,
    InstitutionName,
    InstitutionType,
    FromDate,
    ToDate,
    Grade,
    Status
FROM
    hr_employeeeducation where emp_no = '{empNo}';

SELECT 
    Emp_No, sno, OrganizationName, Designation, FromDate, ToDate
FROM
    hr_employeeexperience where emp_no = '{empNo}';";

     

           
            







            DataSet _fetchedData = DAL.ExecuteDataset(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString());

           


            ReportsClass rptClass = new ReportsClass(
                _fetchedData.Tables[0].Copy(),
                @"Rpts\empDet_rpt.rpt",
                "Employee Details",
                "Leopards Courier Service Pvt. Ltd",
                (Export)0,
                Response
                );
            _fetchedData.Tables.RemoveAt(0);
            _fetchedData.Tables[0].TableName = "empMedicals";
            _fetchedData.Tables[1].TableName = "empEducations";
            _fetchedData.Tables[2].TableName = "ExperienceSubReport";

            rptClass.SubReports = _fetchedData;
           

            rptClass.PrintReport();


        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
           
        }
    }

    private void EmpPayDetail()
    {
        

            string criteria = "''";
            string sqlQuery1 = string.Empty;
            sqlQuery1 = $@"
SELECT
  sph.emp_no,
  empDet.Name,
  sph.Dept,
   sdep.FullName departName,  
  sph.BasicSalary,  
  sph.currentsalary,  
  sph.OT_Amount,
  IFNULL(sph.PT_Amount,0)PT_Amount,
  sph.extra_hours_amt,
  sph.extra_days_amt,
  sph.extra_fuel_amt,
  sph.Fuel_Amount,
  sph.CommAmount,
  sph.Allowances,
  sph.GrossPay,
  sph.deductions,
  sph.Loan,
  sph.Advance,
  sph.Tax,
  sph.Total_Deduction,
  sph.NetPay,
  sph.CashPayment,
  sph.Absent_amt
FROM hr_salaryprocessed_hdr sph
INNER JOIN hr_employeepersonaldetail empDet ON sph.emp_no = empDet.emp_no
LEFT JOIN hr_employeedepartmentdetails he ON empDet.emp_no = he.Emp_No AND he.ToDate IS NULL
LEFT JOIN `hr_subdepartment` sdep ON he.DeptCode = sdep.SDID
LEFT JOIN hr_parentdepartment pd ON pd.PDID = sdep.ParentID
INNER JOIN hr_city c ON empDet.`P_CITY_CODE` = c.Code
INNER JOIN `hr_regionalzones` rz ON rz.`Code` = c.`RZoneCode`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = empDet.`emp_no` AND dd.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` d ON d.`DivisionID` = dd.`Divisionid`
LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` = empDet.`emp_no` AND bud.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = bud.`BusinessUnitId`


where sph.SalaryYear={rt.Year} and sph.SalaryMonth={rt.Month} ";


            if (!string.IsNullOrEmpty(rt.empNO))
            {

                sqlQuery1 += " AND empDet.`emp_no` =  '" + rt.empNO + "' ";
            }
            else
            {



                if (!string.IsNullOrEmpty(rt.ZoneID) && rt.ZoneID != "0")
                {

                    sqlQuery1 += " AND rz.`Code` = '" + rt.ZoneID + "' ";
                }
                if (!string.IsNullOrEmpty(rt.CityID) && rt.CityID != "0")
                {
                    sqlQuery1 += "  AND c.Code='" + rt.CityID + "'";

                }
                else
                {
                    sqlQuery1 += "  AND c.Code in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                }

                if (rt.DivisionID != 0)
                {

                    sqlQuery1 += " AND d.`DivisionID` =  " + rt.DivisionID + " ";
                }
                if (rt.BUID != 0)
                {

                    sqlQuery1 += " AND bu.`BUID` =  " + rt.BUID + " ";
                }
                if (rt.DeptID != 0)
                {

                    sqlQuery1 += " AND pd.`PDID` =  " + rt.DeptID + " ";
                }
                if (rt.SubDeptID != 0)
                {

                    sqlQuery1 += " AND sdep.`SDID` =  " + rt.SubDeptID + " ";
                }

              
            }


            sqlQuery1 += " ORDER BY sdep.`SDID` ASC;";

           
            DataTable _fetchedData = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery1.ToString());
            if (_fetchedData.Rows.Count == 0)
            {
                throw new ArgumentException("No data found.");
            }

            ReportsClass rptClass = new ReportsClass(
                _fetchedData,
                @"Rpts\empPayDet.rpt",
                string.Format("Employee Pay Details ({0},{1})", rt.Month, rt.Year),
                "Leopards Courier Service Pvt. Ltd",
                (Export)0,
                Response
                );
          //  criteria += string.Format("Department : {0}", ddlDepartments.SelectedItem.Text.Trim()).ToNewLine();
            rptClass.Criteria = criteria;
            rptClass.PrintReport();

       
     
    }

    private void EmpGraduity()
    {


        string criteria = "''";
       
        string sqlQuery1 = string.Empty;
        if (rt.EmpInfoMode == "A")
        {
            sqlQuery1 = $@"
SELECT 
Zone,City,B_Unit,Division,Dept

,`Emp_no`,`Name`,`NIC_NO`,DATE_FORMAT(APPOINT_DATE,'%Y-%m-%d') AS APPOINT_DATE, City
,GratuityApplicableDate,CONCAT(WYears,' Years, ',WMonths,' Months, ',WDays,' Days') AS WorkingYears
,BasicSalary
-- ,CAST(((BasicSalary*WYears) + ((BasicSalary/12)*WMonths) + ((BasicSalary/12)/30)*WDays) AS DECIMAL(18,2)) AS GratuityAmount
,CAST( (BasicSalary * IF(WMonths < 6, WYears, WYears + 1)) AS DECIMAL(18,2)) AS GratuityAmount
,'<a  class=""clsGR""><image id=""btnExpand"" src=""../images/pdfdownload.png""/></a>' AS 'View'
FROM (
SELECT 
p.`EMP_NO`,p.`NAME`,p.`NIC_NO`
,p.`APPOINT_DATE`,'2015-01-01' AS GratuityApplicableDate
,IF(p.`APPOINT_DATE`<='2015-01-01',TIMESTAMPDIFF(YEAR, '2015-01-01', NOW()),TIMESTAMPDIFF(YEAR, p.`APPOINT_DATE`, NOW())) AS WYears
,IF(p.`APPOINT_DATE`<='2015-01-01',MOD(TIMESTAMPDIFF(MONTH, '2015-01-01', NOW()), 12),MOD(TIMESTAMPDIFF(MONTH, p.`APPOINT_DATE`, NOW()), 12)) AS WMonths
,IF(p.`APPOINT_DATE`<='2015-01-01',FLOOR( TIMESTAMPDIFF( DAY, '2015-01-01', NOW() ) % 30.4 ),FLOOR( TIMESTAMPDIFF( DAY, p.`APPOINT_DATE`, NOW() ) % 30.4 )) AS WDays
,(SELECT `GetCurrentSalary`(p.`EMP_NO`,NOW())) AS `BasicSalary`
, sdep.`FullName` AS Dept
,cty.FullName AS City
,rz.`FullName` AS Zone,
d.`Description` AS B_Unit,
bu.`Name` AS Division
FROM `hr_employeepersonaldetail` p
LEFT JOIN hr_employeedepartmentdetails he ON p.emp_no = he.Emp_No AND he.ToDate IS NULL
LEFT JOIN `hr_subdepartment` sdep ON he.DeptCode = sdep.SDID
LEFT JOIN hr_parentdepartment pd ON pd.PDID = sdep.ParentID
INNER JOIN hr_city cty ON p.`P_CITY_CODE` = cty.Code
INNER JOIN `hr_regionalzones` rz ON rz.`Code` = cty.`RZoneCode`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = p.`emp_no` AND dd.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` d ON d.`DivisionID` = dd.`Divisionid`
LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` = p.`emp_no` AND bud.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = bud.`BusinessUnitId`
WHERE  p.`LEFT_DATE` IS NULL AND p.`EMP_STATUS`='A'  ";
        }
        else
        {
            sqlQuery1 = $@"
SELECT 
Zone,City,B_Unit,Division,Dept

,`Emp_no`,`Name`,`NIC_NO`,DATE_FORMAT(APPOINT_DATE,'%Y-%m-%d') AS APPOINT_DATE, City
,GratuityApplicableDate,CONCAT(WYears,' Years, ',WMonths,' Months, ',WDays,' Days') AS WorkingYears
,BasicSalary
-- ,CAST(((BasicSalary*WYears) + ((BasicSalary/12)*WMonths) + ((BasicSalary/12)/30)*WDays) AS DECIMAL(18,2)) AS GratuityAmount
,CAST( (BasicSalary * IF(WMonths < 6, WYears, WYears + 1)) AS DECIMAL(18,2)) AS GratuityAmount
,'<a  class=""clsGR""><image id=""btnExpand"" src=""../images/pdfdownload.png""/></a>' AS 'View'
FROM (
SELECT 
p.`EMP_NO`,p.`NAME`,p.`NIC_NO`
,p.`APPOINT_DATE`,'2015-01-01' AS GratuityApplicableDate
,IF(p.`APPOINT_DATE`<='2015-01-01',TIMESTAMPDIFF(YEAR, '2015-01-01', p.`LEFT_DATE`),TIMESTAMPDIFF(YEAR, p.`APPOINT_DATE`,  p.`LEFT_DATE`)) AS WYears
,IF(p.`APPOINT_DATE`<='2015-01-01',MOD(TIMESTAMPDIFF(MONTH, '2015-01-01',  p.`LEFT_DATE`), 12),MOD(TIMESTAMPDIFF(MONTH, p.`APPOINT_DATE`,  p.`LEFT_DATE`), 12)) AS WMonths
,IF(p.`APPOINT_DATE`<='2015-01-01',FLOOR( TIMESTAMPDIFF( DAY, '2015-01-01',  p.`LEFT_DATE` ) % 30.4 ),FLOOR( TIMESTAMPDIFF( DAY, p.`APPOINT_DATE`,  p.`LEFT_DATE` ) % 30.4 )) AS WDays
,(SELECT `GetCurrentSalary`(p.`EMP_NO`, p.`LEFT_DATE`)) AS `BasicSalary`
, sdep.`FullName` AS Dept
,cty.FullName AS City
,rz.`FullName` AS Zone,
d.`Description` AS B_Unit,
bu.`Name` AS Division
FROM `hr_employeepersonaldetail` p
LEFT JOIN hr_employeedepartmentdetails he ON p.emp_no = he.Emp_No -- AND he.ToDate IS NULL
LEFT JOIN `hr_subdepartment` sdep ON he.DeptCode = sdep.SDID
LEFT JOIN hr_parentdepartment pd ON pd.PDID = sdep.ParentID
INNER JOIN hr_city cty ON p.`P_CITY_CODE` = cty.Code
INNER JOIN `hr_regionalzones` rz ON rz.`Code` = cty.`RZoneCode`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = p.`emp_no` -- AND dd.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`divisions` d ON d.`DivisionID` = dd.`Divisionid`
LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` = p.`emp_no` -- AND bud.`ToDate` IS NULL
LEFT JOIN `lcs_setup`.`businessunit` bu ON bu.`BUID` = bud.`BusinessUnitId`
WHERE  p.`LEFT_DATE` IS NOT NULL AND p.`LEFT_DATE` >= '2019-11-15'  ";
        }


        if (!string.IsNullOrEmpty(rt.empNO))
        {

            sqlQuery1 += " AND p.Emp_no =  '" + rt.empNO + "' ";
        }
       


        sqlQuery1 += "  ) AS xb WHERE xb.WYears > 0 ORDER BY NIC_NO;";


        DataTable _fetchedData = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, sqlQuery1.ToString());
     
        ReportsClass rptClass = new ReportsClass(
                     _fetchedData,
                     @"Rpts\EmpGratuityReport.rpt",
                     "Gratuity Report",
                     "Leopards Courier Service Pvt. Ltd",
                     (Export)0,
                     Response
                     );
        //  criteria += string.Format("Department : {0}", ddlDepartments.SelectedItem.Text.Trim()).ToNewLine();
        rptClass.Criteria = criteria;
        rptClass.PrintReport();



    }

    private void EmpPaySlipPrint(string userId)
    {

        try
        {
        
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(@"SELECT    s.SalaryYear as YEAR,
  s.SalaryMonth as MONTH,
  s.Emp_No,
  GetEmpCode(s.emp_no) emp_code,
p.APPOINT_DATE,
  concat(CONCAT(CONVERT(s.SalaryYear,char),CONVERT(s.Salarymonth,char),right(s.Emp_No,5)),' | ',ifnull(p.Emp_WalletNumber,'N/A')) voucherno,
  GetRouteCodeWithName(s.emp_no) NAME,
  GetRoutCode(s.emp_no) route,
  Dept,
  CONCAT(sd.FullName,' (',hc.FullName,')') fullname,
  SalaryProcessedDate,
  BasicSalary,
  WorkedDays,
  currentsalary,
  AbsentDays,
RAbsentDays,
  Absent_amt,
  OT_Amount,
  PT_Amount,
  extra_hours,
  extra_hours_amt,
  extra_days,
  extra_days_amt,
  extra_fuel,
  extra_fuel_amt,
  extra_amount,
  Fuel_pday,
  Fuel_days,
  (SELECT Fuel_Mode FROM `hr_employeefueldetails` WHERE Emp_no = @Emp_No AND ToDate IS NULL) AS Fuel_Mode,
  Fuel_Amount,
  CommAmount,
  Allowances,
  deductions,
  Loan,
  loan_balance,
  Advance,
  Tax,
  GrossPay,
  Total_Deduction,
  NetPay,
  CashPayment,
  amount_bank,
  amount_cash,
payment_mode,
  s.Comments,IFNULL(hss.status,'ORIGINAL') status,
p.CELL_CONTACT_1 AS ContactNo
FROM hr_salaryprocessed_hdr s INNER JOIN hr_employeepersonaldetail p ON s.Emp_No=p.EMP_NO  and p.generate_salary = 'Y'
INNER JOIN `hr_employeedepartmentdetails` perd ON perd.`Emp_No`=p.`EMP_NO` and perd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID`=perd.`DeptCode` 
INNER JOIN hr_city hc ON p.`P_CITY_CODE` = hc.Code 
INNER JOIN `hr_employeelocationdetails` elul ON elul.`Emp_No`=p.`EMP_NO` and elul.`ToDate` IS NULL
LEFT JOIN hr_salaryvouchers_status hss ON s.Emp_No = hss.emp_no AND s.SalaryYear=hss.year AND s.SalaryMonth=hss.month  
where s.Salaryyear=@year and s.Salarymonth=@month and s.amount_cash <> 0 
-- AND p.Emp_WalletNumber IS NULL 
");
            //Change By Talha on 30 No 2017 as per Asif Sb, For Voucher Print of Bank Salaried Persons
            //INNER JOIN hr_department d ON d.Code=s.Dept INNER JOIN hr_city hc ON d.city_id = hc.Code LEFT JOIN hr_salaryvouchers_status hss ON s.Emp_No = hss.emp_no AND s.Year=hss.year AND s.Month=hss.month where s.year=@year and s.month=@month and s.amount_cash <> 0");

            if(rt.locationID!=0)
            {
                sqlQuery.Append("  AND elul.`LocationId`="+rt.locationID+" ");
            }

            if (!string.IsNullOrEmpty(userId) && userId != "")
            {
                if (userId == "151")
                { sqlQuery.Append(" AND p.IsExecutive = 1"); }
                else
                {
                    sqlQuery.Append(" AND p.IsExecutive = 0");
                }
            }

            if (rt.EmpMode != 0)
            {
                sqlQuery.Append(string.Format(@" AND {0} EXISTS(SELECT hrc.Emp_No FROM hr_employeeroutecode hrc WHERE hrc.Emp_No = s.EMP_NO AND hrc.ToDate is NULL ) ", rt.EmpMode == 1 ? " Not " : ""));

            }
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and s.Emp_No=@Emp_No");
               
            }
            else
            {
                if (rt.DeptID!=0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
     
            }

            sqlQuery.Append(@" order by Emp_No, route asc;
SELECT d.SalaryYear AS YEAR, d.SalaryMonth AS MONTH, d.emp_no, d.Description, d.Amount, d.Deduction_Type, d.type, d.Allow_Code, d.glcode 
FROM hr_salaryprocessed_dtl d 
INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=d.SalaryYear AND h.SalaryMonth=d.SalaryMonth AND h.Emp_No=d.emp_no
INNER JOIN `hr_employeedepartmentdetails` pd ON pd.`Emp_No`=h.`Emp_No`  and pd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pd.`DeptCode`
WHERE h.SalaryYear =@year AND h.SalaryMonth = @month AND  d.Description NOT IN ('Commission','COD','DLD','Domestic Cash','Domestic Credit','Local Cash','Local Credit','DomesticDelivery','INTL','Stickers-Domestic','Stickers-Local') AND d.`type` NOT IN ('E')");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
               
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }
            sqlQuery.Append(@" ORDER BY d.emp_no, d.Type DESC;");
            /*SELECT d.SalaryYear as year, d.SalaryMonth as month, d.emp_no, d.Description, d.Amount, d.Deduction_Type, d.type, d.Allow_Code, d.glcode FROM hr_salaryprocessed_dtl d INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=d.SalaryYear AND h.SalaryMonth=d.SalaryMonth AND h.Emp_No=d.emp_no WHERE h.SalaryYear =@year
AND h.SalaryMonth = @month AND d.type='A' AND LEFT(d.Description,9) <> 'Allowance' */

            // commission break-up
            sqlQuery.Append(@" SELECT * FROM ( 
 SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Domestic Credit' AS  Description , hc.DOM_CREDIT AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
              
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Local Credit' AS  Description , hc.LOCAL_CREDIT AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pddd ON pddd.`Emp_No`=hc.`emp_no` and pddd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pddd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
               
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Local DLD' AS  Description , hc.LOCAL_DLD AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pded ON pded.`Emp_No`=hc.`emp_no` and pded.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pded.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
               
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Domestic Delivery' AS  Description , hc.DomesticDelivery AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pedd ON pedd.`Emp_No`=hc.`emp_no` and pedd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pedd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
                
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'International Credit' AS  Description , hc.INTL_CREDIT AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` psdd ON psdd.`Emp_No`=hc.`emp_no` and psdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = psdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
                
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }
            /* sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Porter' AS  Description , hc.Porter AS Amount FROM hr_commissionprocess hc 
  INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
  WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
             if (!string.IsNullOrEmpty(rt.empNO))
             {
                 sqlQuery.Append(" and h.dept=@dept");
             }
             else
             {
                 sqlQuery.Append(" and h.Emp_No=@Emp_No");
             }*/
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'COD' AS  Description , hc.COD AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
                
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overnight' AS  Description , hc.OVERNIGHT AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
               
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Leopards Box' AS  Description , hc.YB1KG + hc.YB2KG + hc.YB5KG + hc.YB10KG + hc.YB15KG + hc.YB25KG AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");  
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Flayer' AS  Description , hc.FLAYER AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Economy' AS  Description , hc.DETAIN AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Cash Booking' AS  Description , hc.OVERLAND AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Prepaid' AS  Description , hc.PREPAID AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }

            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Giftwift' AS  Description , hc.LOVELINE AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'International Cash' AS  Description , hc.INTL_CASH AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }

            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Credit Booking' AS  Description , hc.OLE_Credit_Booking AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }

            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Proper Dispatch ' AS  Description , hc.OLE_Dispatch_Proper AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }
            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Transit Dispatch' AS  Description , hc.OLE_Transit_Dispatch AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }

            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Dest Arrival ' AS  Description , hc.OLE_Delivery_OPS AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }

            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Overland Delivery' AS  Description , hc.OLE_Delivery AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }

            sqlQuery.Append(@" UNION ALL SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Adjustment' AS  Description , IFNULL(adj.Amount,0) AS Amount 
FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
INNER JOIN `hr_employeedepartmentdetails` pdd ON pdd.`Emp_No`=hc.`emp_no` and pdd.ToDate is null
INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = pdd.`DeptCode`
 LEFT JOIN `hr_empcommadjdtl` adj ON adj.`Emp_No` = hc.`emp_no` AND adj.`Month` = @month AND adj.year = @year
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month ");
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
            }
            else
            {
                if (rt.DeptID != 0)
                {
                    sqlQuery.Append(" and sd.`ParentID`= @pdept");
                }
                if (rt.SubDeptID != 0)
                {
                    sqlQuery.Append(" and sd.SDID= @subdept");
                }
            }
            sqlQuery.Append(" GROUP BY h.`Emp_No`) AS xb WHERE Amount > 0 ORDER BY emp_no,Description   DESC;");

            List<MySqlParameter> _parameters = new List<MySqlParameter>();
            _parameters.Add(new MySqlParameter("@month", rt.Month));
            _parameters.Add(new MySqlParameter("@year", rt.Year));
            if (!string.IsNullOrEmpty(rt.empNO))
            {
                _parameters.Add(new MySqlParameter("@emp_no", rt.empNO.Trim()));
               
            }
             if(rt.SubDeptID!=0)
            {
                _parameters.Add(new MySqlParameter("@subdept", rt.SubDeptID));
            }

             if (rt.DeptID != 0)
            {
                _parameters.Add(new MySqlParameter("@pdept", rt.DeptID));
            }


            DataSet _fetchedData = DAL.ExecuteDataset(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

            if (_fetchedData != null)
            {
                if (_fetchedData.Tables[0].Rows.Count > 0)
                {
                    /* string cour_dept = "";
                     cour_dept = _fetchedData.Tables[0].Rows[0]["dept"].ToString();
                     DAL.ExecuteScalar(DAL.GetConnection(), CommandType.Text, "SELECT hd.Courier_dept  FROM `hr_subdepartment` hd WHERE hd.SDID=" + cour_dept + "").ToString();

                     if (!string.IsNullOrEmpty(rt.empNO))
                     {
                         _fetchedData.Tables[0].AsEnumerable().Where(r => r.Field<string>("status") == "DUPLICATE" && !(new List<string> { "112", "119", "125" }.Contains(StateHelper.userid))).ToList().ForEach(row => row.Delete());
                         _fetchedData.Tables[0].AcceptChanges();
                         if (_fetchedData.Tables[0].Rows.Count == 0)
                         {
                             throw new ArgumentException("you are not authorized  to print duplicate vouchers.");
                         }


                     }
                     else
                     {
                         bool isPrint = _fetchedData.Tables[0].Rows[0]["status"].ToString() == "DUPLICATE" ? true : false;

                         if (isPrint && !(new List<string> { "112", "119", "125" }.Contains(StateHelper.userid)))
                         {
                             throw new ArgumentException("you are not authorized  to print duplicate voucher.");
                         }
                     }
                    */
                    string cour_dept = "";
                    cour_dept = _fetchedData.Tables[0].Rows[0]["dept"].ToString();
                    cour_dept = DAL.ExecuteScalar(DAL.GetConnection(), CommandType.Text, "SELECT hd.Courier_dept  FROM `hr_subdepartment` hd WHERE hd.SDID='" + cour_dept + "'").ToString();





                    DataTable dt = _fetchedData.Tables[0].Copy();


                    if (cour_dept == "Y")
                    {
                        ReportsClass rptClass = new ReportsClass(
           _fetchedData.Tables[0].Copy(),
                                   @"Rpts\Salaryslip_courier.rpt",
           "Expense Voucher",
           "Leopards Courier Service Pvt. Ltd",
           (Export)0,

           Response

           );
                        _fetchedData.Tables.RemoveAt(0);
                        _fetchedData.Tables[0].TableName = "Allownces";
                        _fetchedData.Tables[1].TableName = "Commissions";
                        rptClass.SubReports = _fetchedData;
                      /* if (ddlReceipt.SelectedValue == "1")//Without receipt
                        {
                            rptClass.SuppressedSections.Add(16);
                            //rptClass.MainReport.ReportDefinition.Sections[1].SectionFormat.EnableNewPageAfter = false;
                        }
                        else
                        {
                            //rptClass.MainReport.ReportDefinition.Sections[1].SectionFormat.EnableNewPageAfter = true;
                        }*/
                        rptClass.PrintReport();
                    }
                    else
                    {
                        ReportsClass rptClass = new ReportsClass(
           _fetchedData.Tables[0].Copy(),
                                   @"Rpts\salaryslip.rpt",
           "Expense Voucher",
           "Leopards Courier Service Pvt. Ltd",
           (Export)0,
           Response
           );
                        _fetchedData.Tables.RemoveAt(0);
                        _fetchedData.Tables[0].TableName = "Allownces";
                        _fetchedData.Tables[1].TableName = "Commissions";
                        rptClass.SubReports = _fetchedData;
                       /* if (ddlReceipt.SelectedValue == "1")//Without receipt
                        {
                            rptClass.SuppressedSections.Add(16);
                            //rptClass.MainReport.ReportDefinition.Sections[1].SectionFormat.EnableNewPageAfter = false;
                        }
                        else
                        {
                            //rptClass.MainReport.ReportDefinition.Sections[1].SectionFormat.EnableNewPageAfter = true;
                        }*/
                        rptClass.PrintReport();

                    }

                    //rptClass.PrintReport();
                    // DataRow[] dr = dt.Select("status='ORIGINAL'");
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            using (var con = DAL.GetConnection())
                            {
                                foreach (DataRow drr in dt.Rows)
                                {
                                    if (drr["status"].ToString() == "ORIGINAL")
                                    {
                                        DAL.ExecuteNonQuery(con, CommandType.Text, "INSERT INTO hr_salaryvouchers_status VALUES ('" + rt.Year + "','" + rt.Month + "','" + drr["emp_no"].ToString() + "','DUPLICATE','" + StateHelper.userid + "',@date)", new MySqlParameter("@date", DateTime.Now));
                                    }
                                    else
                                    {
                                        DAL.ExecuteNonQuery(con, CommandType.Text, "update hr_salaryvouchers_status set Created_Date = CONCAT(Created_Date,'~',NOW()) where emp_no='" + drr["emp_no"].ToString() + "' and year='" + rt.Year + "' and month='" + rt.Month+ "'");
                                    }


                                }
                            }

                        }

                    }


                }
                else
                {
                    lblmsg.Text = "No Record Found";
                  
                }
            }
        }
        catch (ArgumentException ex)
        {
            lblmsg.Text = ex.Message;
        }
        catch (MySqlException ex)
        {
            lblmsg.Text = ex.Message;
            ErrorLogger.LogError(ex);
            
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.Message;
            ErrorLogger.LogError(ex);
           
        }


    }

    private void SalaryInChequeOrWallet()
    {
        try
        {

            string criteria = "''";

            string sqlQuery = string.Empty;
            if (rt.EmpInfoMode == "A")
            {
                sqlQuery = $@"SELECT
c.`FullName` AS City,
 hsh.emp_no AS EmpCode,
 he1.`NAME` AS EmpName,
  hd.FullName As Dept,
he1.`Emp_WalletNumber`,
 SUM(hsh.`amount_bank`) AS Amount
FROM hr_salaryprocessed_hdr hsh
  INNER JOIN `hr_subdepartment` hd ON hsh.Dept = hd.SDID
  INNER JOIN hr_employeepersonaldetail he1 ON hsh.emp_no = he1.emp_no AND he1.generate_salary = 'Y'
INNER JOIN `hr_city` c ON c.`Code` = he1.`P_CITY_CODE`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = he1.`EMP_NO` AND dd.`ToDate` IS NULL
WHERE hsh.amount_bank > 0 AND hsh.Payment_Mode='Cheuqe' AND he1.Left_date IS NULL AND hsh.SalaryYEAR = {rt.Year} AND hsh.SalaryMONTH ={rt.Month} and he1.`IsExecutive` = ";
sqlQuery += StateHelper.user_role == "023" ? "1" : "0";

            }
            else
            {
                sqlQuery = $@"SELECT
 hsh.emp_no AS EmpCode,
 he1.`NAME` AS EmpName,
  hd.FullName As Dept,
he1.`Emp_WalletNumber`,
 SUM(hsh.`amount_cash`) AS Amount
FROM hr_salaryprocessed_hdr hsh
INNER JOIN hr_department hd ON hsh.Dept = hd.Code
INNER JOIN hr_employeepersonaldetail he1 ON hsh.emp_no = he1.emp_no AND he1.generate_salary = 'Y'
INNER JOIN `hr_city` c ON c.`Code` = he1.`P_CITY_CODE`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = he1.`EMP_NO` AND dd.`ToDate` IS NULL
WHERE hsh.amount_cash > 0 AND hsh.Payment_Mode='CASH' AND he1.Left_date IS NULL AND hsh.SalaryYEAR = {rt.Year} AND hsh.SalaryMONTH  = {rt.Month}
AND he1.`Emp_WalletNumber` IS NOT NULL and he1.`IsExecutive` = ";
sqlQuery += StateHelper.user_role == "023" ? "1" : "0";

            }


            if (!string.IsNullOrEmpty(rt.ZoneID) && rt.ZoneID != "0")
            {

                sqlQuery += " AND c.`RZoneCode`  = '" + rt.ZoneID + "' ";
            }

            if (!string.IsNullOrEmpty(rt.CityID) && rt.CityID != "0")
            {
                sqlQuery += "  AND c.`Code`= '" + rt.CityID + "'";

            }
            else
            {
                sqlQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }

            //if (rt.DivisionID != 0)
            //{

            //    sqlQuery += " AND dd.`DivisionID` =  " + rt.DivisionID + " ";
            //}
            //if (rt.BUID != 0)
            //{

            //    sqlQuery += " AND bud.`BusinessUnitId` =  " + rt.BUID + " ";
            //}

            if (rt.SubDeptID != 0)
            {
                sqlQuery += " and hd.SDID = '" + rt.SubDeptID + "'";

            }
            if (rt.DeptID != 0)
            {
                sqlQuery += " and hd.ParentID = '" + rt.DeptID + "'";

            }


            sqlQuery += "  GROUP BY  hsh.emp_no  ORDER BY hd.FullName ASC; ";

            using (var con = DAL.GetConnection())
            {



                var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);


                if (rt.EmpInfoMode == "A")
                {
                    ReportsClass rptClass = new ReportsClass(
                  resultSet,
                  @"Rpts\EmpSalaryInCheque.rpt",
                  "Salaries_In_Cheque",
                  "Leopards Courier Service Pvt. Ltd",
                  0,
                  Response
                  );
                
                    rptClass.Criteria = criteria;
                    rptClass.PrintReport();
                }
                else
                {
                    ReportsClass rptClass = new ReportsClass(
               resultSet,
               @"Rpts\EmpSalaryInWallet.rpt",
               "Salaries_In_Wallet",
               "Leopards Courier Service Pvt. Ltd",
               0,
               Response
               );
                  
                    rptClass.Criteria = criteria;
                    rptClass.PrintReport();

                }


            }
        }
        catch (ArgumentException ex)
        {


            lblmsg.Text = ex.Message;
        }
        catch (MySqlException ex)
        {
            ErrorLogger.LogError(ex);
            lblmsg.Text = ex.Message;

        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            lblmsg.Text = ex.Message;

        }
    }

    private void AdvanceSalVoucherPrint()
    {
        

   
        try
        {
            int result = 0;
           
            List<string> listOfEmployees = new List<string>();
            listOfEmployees = rt.hidAdvanceSalaryCode.TrimEnd(',').Split(',').ToList();
            string criteria = "''";
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(@"
SELECT DISTINCT
  advSal.Code,
 concat(advSal.emp_no,' | ',ifnull(he.Emp_WalletNumber,'N/A')) as emp_no,
 -- GetEmpCode(advSal.emp_no) emp_code,
 -- ifnull(he.Emp_WalletNumber,'N/A') emp_code,
  he.Name,
  he.NIC_NO, 
  hd.FullName,
  advSal.Year,
  advSal.Month,
  advSal.Amount,
DATE_FORMAT(advSal.lPrintDate,'%d/%m/%Y %H:%i:%s' )lPrintDate
FROM hr_advance_salary advSal
  INNER JOIN hr_employeepersonaldetail he
    ON advSal.emp_no = he.emp_no
  INNER JOIN hr_employeedepartmentdetails dep
    ON advSal.emp_no = dep.emp_no
  INNER JOIN `hr_subdepartment` hd ON dep.DeptCode = hd.SDID
INNER JOIN lcs_user_location lul ON he.P_CITY_CODE=lul.city_code  where lul.userid='" + StateHelper.userid + @"' and
dep.ToDate IS NULL  AND advSal.Year=@Year AND advSal.Month=@Month");

            List<MySqlParameter> _parameters = new List<MySqlParameter>();
            _parameters.Add(new MySqlParameter("@Year", rt.Year));
            _parameters.Add(new MySqlParameter("@Month", rt.Month));

         


        
            string jointEmpIds = "";
            jointEmpIds = string.Join(",", listOfEmployees);

            sqlQuery.Append(string.Format(" AND advSal.Code IN ({0})", jointEmpIds));
            //if(!allrecords)
            //{

            //}
            sqlQuery.Append(" ORDER BY advSal.code asc ");

            DataSet _fetchedData = null;
            using (var con = DAL.GetConnection())
            {
                _fetchedData = DAL.ExecuteDataset(con, CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

                BulkUpdateTable(con, jointEmpIds);
            }


           

            
                ReportsClass rptClass = new ReportsClass(
                    _fetchedData.Tables[0].Copy(),
                    @"Rpts\Advance_salary.rpt",
                    "EmployeeAdvance Salary Voucher",
                    "Leopards Courier Service Pvt. Ltd",
                    0,
                    Response
                    );
                //_fetchedData.Tables.RemoveAt(0);





                if (!string.IsNullOrEmpty(rt.empNO))
                {
                    criteria += string.Format("Emp_No : {0}", rt.empNO).ToNewLine();

                }
                else
                {
                    criteria += string.Format("Emp_No : {0}", "Filtered Employees").ToNewLine();

                }
                if (rt.DeptID != 0)
                {
                    criteria += string.Format("Department : {0}", rt.DeptID).ToNewLine();
                }
                else
                {
                    criteria += string.Format("Department : {0}", "All").ToNewLine();
                }
            criteria += string.Format("Month : {0} To {1}", rt.Year, rt.Month).ToNewLine();


            rptClass.Criteria = criteria;

                rptClass.PrintReport();


          
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
          
        }







    }
    protected string ConvertToDBFormate(string date)
    {
        string[] dateSplit = date.Split('/');
        return dateSplit[2] + "-" + dateSplit[1] + "-" + dateSplit[0];
    }

    private void BulkUpdateTable(MySqlConnection con, string selectedAdvs)
    {
        var dt = new DataTable();

        using (var cmd = con.CreateCommand())
        {
            string sqlQuery = string.Format(@"SELECT advSal.Code,advSal.lPrintDate FROM hr_advance_salary advSal
WHERE advSal.Code IN ({0})", selectedAdvs);
            cmd.Connection = con;
            cmd.CommandText = sqlQuery;

            using (var adapter = new MySqlDataAdapter(cmd))
            {
                using (new MySqlCommandBuilder(adapter))
                {
                    adapter.Fill(dt);
                    foreach (DataRow _row in dt.Rows)
                    {
                        _row["lPrintDate"] = DateTime.Now;
                    }
                    var updatedRows = adapter.Update(dt.Select(null, null, DataViewRowState.ModifiedCurrent));

                }
            }
        }
    }
}