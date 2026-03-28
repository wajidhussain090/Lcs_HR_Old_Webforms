using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;
using System.Globalization;


public partial class Allowance : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Extras Report";
        DataRow dr = LCS.checkrights("004", "001", "026"); page_id = "004001014";
        if (dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
        }
        else
        {
            Response.Redirect("~/home.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
    #region Common Function


    protected void message(string msg, bool error)
    {
        string color = "";
        if (error)
        {
            color = "error";
            pnlmessage.InnerHtml = "<div class='" + color + "'><div class='message-box-wrap'><strong>Error! </strong>" + msg + "</div></div>";
        }
        else
        {
            color = "success";
            pnlmessage.InnerHtml = "<div class='" + color + "'><div class='message-box-wrap'><strong>Success! </strong>" + msg + "</div></div>";
        }
        pnlmessage.Visible = true;
    }
    protected void buttonscheck()
    {
        btnUpload.Enabled = false;
        //btnupdate.Enabled = false;
        //btndelete.Enabled = false;
        if (ModeUpdate.Value == "0")
        {
            btnUpload.Enabled = true;
        }
        //else
        //{
        //    btnupdate.Enabled = true;
        //    btndelete.Enabled = true;
        //}
    }

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {

                    GetData();
                    buttonscheck();
                }

            }
            catch (ArgumentException ex)
            {

                message(ex.Message, true);
            }
            catch (MySqlException ex)
            {
                ErrorLogger.LogError(ex);
                message("Database Error", true);
            }
            catch (Exception ex)
            {
                ErrorLogger.LogError(ex);
                message("Unknown Error", true);
            }
        }
        else
        {
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx", Request);
            Session.Abandon();
            Response.Redirect(redirectPath, true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }
    private void GetData()
    {
        //BindExtraTypeDDL();
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        BindExtraTypeDDL();
        BindBussinessUnitCombo();
    }
    private void BindBussinessUnitCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            DataTable bussinessUnit = LCS.GetBussinessUnit(_connection);
            DataRow row = bussinessUnit.NewRow();
            row[1] = "All";
            row[0] = "0";
            bussinessUnit.Rows.InsertAt(row, 0);
            if (bussinessUnit != null)
            {
                ddlDivision.DataTextField = "Name";
                ddlDivision.DataValueField = "BUID";
                ddlDivision.DataSource = bussinessUnit;
                ddlDivision.DataBind();
            }
        }
    }

    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = LCS.GetParentDepartmentsByID(con, 1, Convert.ToInt32(ddlDivision.SelectedValue.Trim()), true);


            ddlPDept.DataTextField = "PDName";
            ddlPDept.DataValueField = "PDID";
            ddlPDept.DataSource = ParentDeptList;
            ddlPDept.DataBind();


        }
    }

    private void BindSubDept()
    {
        using (var con = DAL.GetConnection())
        {

            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlPDept.SelectedValue.Trim()), true);


            ddlDepartments.DataTextField = "FullName";
            ddlDepartments.DataValueField = "SDID";
            ddlDepartments.DataSource = SubDeptList;
            ddlDepartments.DataBind();


        }
    }

    protected void BindExtraTypeDDL()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT `ETId`,`ExtraType` FROM `hr_extratype`  WHERE ETId <> 4 AND `IsDeleted` = 0 ORDER BY `OrderBy` ASC;");
            if (dt != null)
            {
                DataRow row = dt.NewRow();
                row[1] = "All";
                row[0] = "0";
                dt.Rows.InsertAt(row, 0);
                ddlExtraType.DataSource = dt;
                ddlExtraType.DataTextField = "ExtraType";
                ddlExtraType.DataValueField = "ETId";
                ddlExtraType.DataBind();

            }


        }
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {

        try
        {

            string criteria = "''";
            string sqlQuery = "";

            var tempyear = int.Parse(ddlYear.SelectedValue);
            var tempmonth = int.Parse(ddlMonth.SelectedValue) - 1;

            if (int.Parse(ddlMonth.SelectedValue) - 1 == 0)
            {
                tempmonth = 12;
                tempyear = int.Parse(ddlYear.SelectedValue) - 1;
            }


            DateTime Sdate = new DateTime(tempyear, tempmonth, 26);
            DateTime Edate = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), 25);


            int days = Convert.ToInt32((Edate.Date - Sdate.Date).TotalDays) + 1;

            using (var con = DAL.GetConnection())
            {

                if (Extra.Checked)
                {
                    string unionQuery = @"
    SELECT 
        e.Code,
        rz.`FullName` AS Zone,
        City.`FullName` AS CityName,
        e.Emp_No,
        emp.name AS Emp_Name,
        bu.Name AS Division,
        pd.`PDName` AS Department,
        Dept.`FullName` AS Sub_DeptName,
        j.FullName AS Desigination,
        e.Month,
        e.Year,
        ROUND(emp.TotalFixedGross, 0) AS TotalFixGross,
        ROUND(emp.NewBasicSalary, 0) AS NewBasicSalary,
        et.Extratype,
        e.value AS `Value/Amount`,
        e.Amount,
        e.ExtraDaysFuelAmount,
        e.ExtraAmountValue,
        CASE 
            WHEN e.Extra_type = 1 THEN e.Amount + IFNULL(e.ExtraDaysFuelAmount, 0)
            WHEN e.Extra_type IN (2, 3) THEN e.Amount
            ELSE e.value
        END AS Payable_Amount,
        e.Comments
    FROM hr_employeeextras e
    INNER JOIN hr_employeepersonaldetail emp ON e.emp_no = emp.emp_no
    INNER JOIN lcs_user_location lul ON lul.city_code = emp.P_CITY_CODE
    INNER JOIN (
        SELECT * FROM hr_employeedepartmentdetails dept1
        WHERE NOT EXISTS (
            SELECT 1 FROM hr_employeedepartmentdetails dept2
            WHERE dept2.emp_no = dept1.emp_no
              AND (dept2.ToDate > dept1.ToDate OR (dept2.ToDate IS NOT NULL AND dept1.ToDate IS NULL))
        )
    ) deptDet ON deptDet.emp_no = emp.emp_no
    INNER JOIN hr_subdepartment Dept ON deptDet.DeptCode = Dept.SDID
    INNER JOIN hr_parentdepartment pd ON pd.PDID = Dept.ParentID
    INNER JOIN lcs_setup.businessunit bu ON bu.BUID = pd.BUID
    INNER JOIN hr_city City ON emp.P_CITY_CODE = City.Code
    INNER JOIN hr_extratype et ON et.ETId = e.Extra_type
    INNER JOIN hr_regionalzones rz ON rz.Code = City.RZoneCode
    INNER JOIN (
        SELECT * FROM hr_employeejobdetails ej1
        WHERE NOT EXISTS (
            SELECT 1 FROM hr_employeejobdetails ej2
            WHERE ej2.Emp_No = ej1.Emp_No AND ej2.EffectiveFrom > ej1.EffectiveFrom
        )
    ) empj ON empj.Emp_No = emp.emp_no
    INNER JOIN hr_jobs j ON j.Code = empj.JobCode
    WHERE lul.userid = '" + StateHelper.userid + @"' AND e.Year = " + ddlYear.SelectedValue + @" AND e.Month = " + ddlMonth.SelectedValue;

                    if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                        unionQuery += " AND rz.Code = '" + ddlZone.SelectedValue + "'";

                    if (!string.IsNullOrEmpty(ddlCity.SelectedValue))
                        unionQuery += " AND emp.P_CITY_CODE = '" + ddlCity.SelectedValue + "'";
                    else
                        unionQuery += " AND emp.P_CITY_CODE IN (SELECT city_code FROM lcs_user_location WHERE Userid = '" + StateHelper.userid + "')";

                    if (!string.IsNullOrEmpty(ddlDivision.SelectedValue) && ddlDivision.SelectedValue != "0")
                        unionQuery += " AND pd.BUID = " + ddlDivision.SelectedValue;

                    if (!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue != "0")
                        unionQuery += " AND pd.PDID = " + ddlPDept.SelectedValue;

                    if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue != "0")
                        unionQuery += " AND Dept.SDID = '" + ddlDepartments.SelectedValue + "'";

                    if (ddlExtraType.SelectedValue != "0")
                        unionQuery += " AND e.Extra_type = '" + ddlExtraType.SelectedValue + "'";

                    unionQuery += @" 
    UNION 
    SELECT 
        ed.Code,
        rz.FullName AS Zone,
        City.FullName AS CityName,
        ed.emp_no,
        emp.name AS Emp_Name,
        bu.Name AS Division,
        pd.PDName AS Department,
        Dept.FullName AS Sub_DeptName,
        j.FullName AS Desigination,
        " + ddlMonth.SelectedValue + @" AS Month,
        " + ddlYear.SelectedValue + @" AS Year,
        ROUND(emp.TotalFixedGross, 0) AS TotalFixGross,
        ROUND(emp.NewBasicSalary, 0) AS NewBasicSalary,
        et.Extratype,
        ed.Amount AS `Value/Amount`,
        ed.Amount,
        0,
        0,
        CASE 
            WHEN et.Extratype = 1 THEN ed.Amount
            WHEN et.Extratype IN (2, 3) THEN ed.Amount
            ELSE ed.Amount
        END AS Payable_Amount,
        ed.comments
    FROM hr_employee_extras_fixed ed
    INNER JOIN hr_employeepersonaldetail emp ON ed.emp_no = emp.emp_no
    INNER JOIN lcs_user_location lul ON lul.city_code = emp.P_CITY_CODE
    INNER JOIN (
        SELECT * FROM hr_employeedepartmentdetails dept1
        WHERE NOT EXISTS (
            SELECT 1 FROM hr_employeedepartmentdetails dept2
            WHERE dept2.emp_no = dept1.emp_no
              AND (dept2.ToDate > dept1.ToDate OR (dept2.ToDate IS NOT NULL AND dept1.ToDate IS NULL))
        )
    ) deptDet ON deptDet.emp_no = emp.emp_no
    INNER JOIN hr_subdepartment Dept ON deptDet.DeptCode = Dept.SDID
    INNER JOIN hr_parentdepartment pd ON pd.PDID = Dept.ParentID
    INNER JOIN lcs_setup.businessunit bu ON bu.BUID = pd.BUID
    INNER JOIN hr_city City ON emp.P_CITY_CODE = City.Code
    INNER JOIN hr_extratype et ON et.ETId = ed.Extra_TypeID
    INNER JOIN (
        SELECT * FROM hr_employeejobdetails ej1
        WHERE NOT EXISTS (
            SELECT 1 FROM hr_employeejobdetails ej2
            WHERE ej2.Emp_No = ej1.Emp_No AND ej2.EffectiveFrom > ej1.EffectiveFrom
        )
    ) empj ON empj.Emp_No = emp.emp_no
    INNER JOIN hr_jobs j ON j.Code = empj.JobCode
    INNER JOIN hr_regionalzones rz ON rz.Code = City.RZoneCode
    WHERE ed.ToDate IS NULL AND lul.userid = '" + StateHelper.userid + "'";

                    if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                        unionQuery += " AND rz.Code = '" + ddlZone.SelectedValue + "'";

                    if (!string.IsNullOrEmpty(ddlCity.SelectedValue))
                        unionQuery += " AND emp.P_CITY_CODE = '" + ddlCity.SelectedValue + "'";
                    else
                        unionQuery += " AND emp.P_CITY_CODE IN (SELECT city_code FROM lcs_user_location WHERE Userid = '" + StateHelper.userid + "')";

                    if (!string.IsNullOrEmpty(ddlDivision.SelectedValue) && ddlDivision.SelectedValue != "0")
                        unionQuery += " AND pd.BUID = " + ddlDivision.SelectedValue;

                    if (!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue != "0")
                        unionQuery += " AND pd.PDID = " + ddlPDept.SelectedValue;

                    if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue != "0")
                        unionQuery += " AND Dept.SDID = '" + ddlDepartments.SelectedValue + "'";

                    if (ddlExtraType.SelectedValue != "0")
                        unionQuery += " AND ed.Extra_typeID = '" + ddlExtraType.SelectedValue + "'";


                    //                sqlQuery = @"
                    //SELECT *
                    //FROM (
                    //    SELECT *,
                    //           ROW_NUMBER() OVER (PARTITION BY Code ORDER BY Year DESC, Month DESC) AS rn
                    //    FROM (
                    //        " + unionQuery + @"
                    //    ) AS RawData
                    //) AS FinalData
                    //WHERE rn = 1
                    //ORDER BY Emp_No ASC;";
                    //            }
                    sqlQuery = @"
    SELECT 
        Code,
        Zone,
        CityName,
        Emp_No,
        Emp_Name,
        Division,
        Department,
        Sub_DeptName,
        Desigination,
        Month,
        Year,
        TotalFixGross,
        NewBasicSalary,
        Extratype,
        `Value/Amount`,
        Amount,
        ExtraDaysFuelAmount,
        ExtraAmountValue,
        Payable_Amount,
        Comments
    FROM (
        SELECT *,
               ROW_NUMBER() OVER (PARTITION BY Code ORDER BY Year DESC, Month DESC) AS rn
        FROM (
            " + unionQuery + @"
        ) AS RawData
    ) AS FinalData
    WHERE rn = 1
    ORDER BY Emp_No ASC;";
                }




                else
                {
                    sqlQuery = $@"
 SELECT  z.FullName AS Zone,
c.FullName AS cityName,
p.EMP_NO,
p.NAME AS Employee_Name,
p.F_NAME AS Father_Name,
DATE_FORMAT(p.APPOINT_DATE,'%m/%d/%Y') AS Appoint_Date,
p.NIC_NO, 
b.Name AS Division ,
pd.PDName AS Department,
sd.FullName AS Sub_Department,
j.FullName AS Designation,
p.CELL_CONTACT_1,
s.Name AS Shift,
s.TotalHours AS Shift_Hours,
a.Total_Ex_Hrs AS Total_Actual_Extra_Hrs,
a.Ext_Hrs AS Total_Extra_Hrs_as_Per_Policy,
a.Ext_Days AS Extra_Days,
a.Missing_TimeIN ,
a.Notout AS Missing_TimeOut,
a.Late AS Late_Comming,
a.Early AS Early_Go,
a.Sundays AS Total_Sunday,
a.Holidays AS Total_Holiday,
(a.Sundays + a.Holidays) AS Sum_Of_Sunday_Holiday,
({days} - (a.Absents+a.Sundays+a.Holidays+a.Leaves)) AS Total_Attendance_Mark,
a.adjustmentAbsent AS Total_Adjustment,
a.Leaves AS Total_Leaves,
(a.Absents - a.adjustmentAbsent) AS Total_Absents ,
a.ruleAbsents AS Rule_Absents,
a.Consective_Late
FROM hr_employeeattendanceprocess a
INNER JOIN hr_employeepersonaldetail p ON p.EMP_NO = a.emp_no
INNER JOIN hr_city c ON c.Code = p.P_CITY_CODE
INNER JOIN hr_regionalzones z ON z.Code = c.RZoneCode
INNER JOIN hr_employeedepartmentdetails dept ON dept.Emp_No = p.EMP_NO AND dept.ToDate IS NULL 
INNER JOIN hr_subdepartment sd ON sd.SDID = dept.DeptCode 
INNER JOIN hr_parentdepartment pd ON pd.PDID = sd.ParentID
INNER JOIN lcs_setup.businessunit b ON b.BUID = pd.BUID 
INNER JOIN hr_employeejobdetails ej ON ej.Emp_No = p.EMP_NO AND ej.EffectiveTo IS NULL
INNER JOIN hr_jobs j ON j.Code = ej.JobCode
INNER JOIN hr_employeeshifttimings es ON es.Emp_No= a.emp_no AND es.ToDate IS NULL
INNER JOIN hr_shiftdetails s ON s.Code=es.ShiftCode 
WHERE a.Month={ddlMonth.SelectedValue} AND a.Year={ddlYear.SelectedValue} 
";
                    if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                    {

                        sqlQuery += " AND z.`Code`  = '" + ddlZone.SelectedValue + "' ";
                    }

                    if (!string.IsNullOrEmpty(ddlCity.SelectedValue))
                    {

                        sqlQuery += " AND p.`P_CITY_CODE` = '" + ddlCity.SelectedValue + "' ";
                    }
                    else
                    {
                        sqlQuery += " AND p.`P_CITY_CODE` in ( SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "' ) ";
                    }

                    if (!string.IsNullOrEmpty(ddlDivision.SelectedValue) && ddlDivision.SelectedValue != "0")
                    {
                        sqlQuery += " AND pd.`BUID`= " + ddlDivision.SelectedValue + " ";
                    }

                    if (!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue != "0")
                    {
                        sqlQuery += " AND pd.`PDID`=" + ddlPDept.SelectedValue + " ";
                    }

                    if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue != "0")
                    {
                        sqlQuery += " AND sd.`SDID`='" + ddlDepartments.SelectedValue + "'";
                    }


                }

                var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);

                if (ddlExport.SelectedValue != "1")
                {

                    ReportsClass rptClass = new ReportsClass(
                            resultSet,
                            @"Rpts\Allowance.rpt",
                            "Extras Report",
                            "Leopards Courier Service Pvt. Ltd",
                            (Export)0,
                            Response
                            );


                    if (Request[ddlCity.UniqueID] == "00")
                    {
                        criteria += string.Format("City : {0}", "All Cities".ToDQuote()).ToNewLine();
                    }
                    else
                    {
                        criteria += string.Format("City : {0}", ddlCity.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
                    }

                    if (Request[ddlDepartments.UniqueID] == "0")
                    {
                        criteria += string.Format("Department : {0}", "All Departments".ToDQuote()).ToNewLine();

                    }
                    else
                    {
                        criteria += string.Format("Department : {0}", ddlDepartments.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
                    }


                    rptClass.Criteria = criteria;
                    rptClass.PrintReport();
                }
                else
                {
                    //Exporting to excel format
                    //  LCS.ExportToExcel(resultSet, Response, "List_Of_Employees_Report", Context);
                    ExcelExport exExport = null;
                    // LCS.ExportToExcel(resultSet,Response,"List_Of_Employees_Report",Context,"deptName","");
                    float contentSize = 12f;
                    float headingSize = 14f;

                    string _mainSheetHeading = Extra.Checked ? "Extras Report" : "Extra Hours And Day Report";


                    if (string.IsNullOrEmpty(ddlCity.SelectedValue))//All Cities
                    {


                        exExport = new ExcelExport(
                                                        true,
                                                        _mainSheetHeading,
                                                        100,
                                                        contentSize,
                                                        headingSize,
                                                        true,
                                                        "cityName",
                                                        "City :",
                                                        false
                                                        );
                        exExport.MainSheetName = "Extras Report";
                    }
                    else //Specific City
                    {
                        if (string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue != "0")// All Departs
                        {
                            exExport = new ExcelExport(
                                true,
                                                            _mainSheetHeading,
                                                            100,
                                                            contentSize,
                                                            headingSize,
                                                            true,
                                                            "Department",
                                                            "Department:",
                                                            false
                                                            );
                            exExport.MainSheetName = "Extras Report";
                        }
                        else
                        {
                            exExport = new ExcelExport(
                                                            true,
                                                            _mainSheetHeading,
                                                            100,
                                                            contentSize,
                                                            headingSize,
                                                            false,
                                                            "",
                                                            "",
                                                            false
                                                            );
                            exExport.MainSheetName = "Extras Report";
                        }
                    }

                    exExport.ExportToHttpResponse(resultSet, Response, Context, "Extras Report");

                }


            }


        }
        catch (ArgumentException ex)
        {


            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }


    }

    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();

    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetZones()
    {

        List<CascadingDropDownNameValue> _Zones = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT CODE, FullName  FROM `hr_regionalzones` WHERE CODE IN (SELECT `RZoneCode` FROM `hr_city` WHERE CODE IN  ({0}))", StateHelper.usercities));
            while (reader.Read())
            {
                _Zones.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _Zones.ToArray();

    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var zoneCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city c
INNER JOIN `lcs_user_location` ul ON ul.`city_code`=c.`Code`
                       where `RZoneCode`  =  {0} AND ul.`userid` = '{1}' ;", zoneCode["Zone"], StateHelper.userid));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();

    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"SELECT d.Code,d.FullName DeptName FROM hr_department d INNER JOIN hr_city c ON d.city_id = c.Code where d.city_id in (" + StateHelper.usercities + ") and d.city_id=@cityID ORDER BY d.FullName ";
        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@cityID", cityCode["city"]));
            while (reader.Read())
            {
                _departmentsList.Add(new CascadingDropDownNameValue(reader["DeptName"].ToString(), reader["Code"].ToString()));

            }
        }


        return _departmentsList.ToArray();

    }
    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
        {
            LCS.BindMonthDropDown(ddlMonth);
        }
        else
        {
            LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        }
    }


    protected void ddlDivision_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindParentDept();
    }

    protected void ddlPDept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }

    protected void Extra_CheckedChanged(object sender, EventArgs e)
    {

        span1.Visible = true;
        ddlExtraType.Visible = true;
    }

    protected void ExtraDayHours_CheckedChanged(object sender, EventArgs e)
    {
        span1.Visible = false;
        ddlExtraType.Visible = false;
    }
}