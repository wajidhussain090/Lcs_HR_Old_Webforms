using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;
using System.Text;

public partial class Leave_Encashment : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Leave_Encashment";
        //DataRow dr = LCS.checkrights("004", "002", "021"); page_id = "004002021";
        //if (dr != null)
        //{
        //    StateHelper.Insert = dr[0].ToString();
        //    StateHelper.Update = dr[1].ToString();
        //    StateHelper.Delete = dr[2].ToString();
        //}
        //else
        //{
        //    Response.Redirect("~/home.aspx", false);
        //    Context.ApplicationInstance.CompleteRequest();
        //}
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
        //  btnupdate.Enabled = false;
        //  btndelete.Enabled = false;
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
        if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {

                    GetData();
                    buttonscheck();
                    // bindCombo(ddldept);
                    dept_CheckedChanged(null, null);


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
        LCS.BindYearDropDown(ddlYear);
        //  LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        BindParentDept();
    }

    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            string criteria = "''";
            string sqlQueryExcel = "";
            string sqlQueryReport = "";

            string baseSelectQuery = @"SELECT 
            rz.`FullName` AS Zone, 
            c.`FullName` AS City,
            loc.LocationName, 
            hb.Emp_No, 
            NAME, 
            FatherName,
            hb.Appoint_Date,
            pd.PDName,
            Department AS Department, 
            Designation, 
            NIC_NO, 
            IF(MODE='C','CASH','') AS Payment_Mood,
            GetRoutCode(hb.Emp_No) route,
            hb.LEMonth AS MONTH,
            hb.LEYear AS YEAR,
            BasicSalary, 
            hb.Leaves, 
            Leave_Encashment, 
            Total_Amount
        FROM hr_leave_Encashment hb
        INNER JOIN hr_employeedepartmentdetails t ON t.Emp_No = hb.Emp_No AND t.ToDate IS NULL
        INNER JOIN hr_employeelocationdetails tt ON tt.Emp_No = hb.Emp_No AND tt.ToDate IS NULL
        INNER JOIN lcs_setup.locations loc ON loc.LocationID = tt.LocationId
        INNER JOIN lcs_hr.hr_city c ON c.Code = hb.City
        INNER JOIN lcs_hr.hr_regionalzones rz ON rz.Code = c.RZoneCode
        INNER JOIN hr_subdepartment d ON d.SDID = t.DeptCode
        INNER JOIN hr_parentdepartment pd ON pd.PDID = d.ParentID
        WHERE MODE = 'C' AND hb.Total_Amount > 0 AND hb.LEYear = {0}";

            string baseSelectQuery1 = @"
SELECT 
            rz.`FullName` AS Zone, 
            c.`FullName` AS City,
            loc.LocationName, 
            hb.Emp_No, 
            NAME, 
            FatherName,
            hb.Appoint_Date,
            pd.PDName,
            Department AS Department, 
            Designation, 
            NIC_NO, 
            IF(MODE='C','CASH','') AS Payment_Mood,
            GetRoutCode(hb.Emp_No) route,
            hb.LEMonth AS MONTH,
            hb.LEYear AS YEAR,
            BasicSalary, 
            hb.Leaves, 
            Leave_Encashment, 
            Total_Amount
        FROM hr_leave_Encashment hb
        INNER JOIN hr_employeedepartmentdetails t ON t.Emp_No = hb.Emp_No AND t.ToDate IS NULL
        INNER JOIN hr_employeelocationdetails tt ON tt.Emp_No = hb.Emp_No AND tt.ToDate IS NULL
        INNER JOIN lcs_setup.locations loc ON loc.LocationID = tt.LocationId
        INNER JOIN lcs_hr.hr_city c ON c.Code = hb.City
        INNER JOIN lcs_hr.hr_regionalzones rz ON rz.Code = c.RZoneCode
        INNER JOIN hr_subdepartment d ON d.SDID = t.DeptCode
        INNER JOIN hr_parentdepartment pd ON pd.PDID = d.ParentID
        WHERE MODE = 'C' AND hb.Total_Amount > 0 AND hb.LEYear = {0}";



            sqlQueryExcel = string.Format(baseSelectQuery1, ddlYear.SelectedValue);
            sqlQueryReport = string.Format(baseSelectQuery, ddlYear.SelectedValue);

            AppendFilters(ref sqlQueryExcel);
            AppendFilters(ref sqlQueryReport);

            sqlQueryExcel += " ORDER BY hb.Emp_No;";
            sqlQueryReport += " ORDER BY hb.Emp_No;";

            using (var con = DAL.GetConnection())
            {
                string finalQuery = ddlExport.SelectedValue == "1" ? sqlQueryExcel : sqlQueryReport;
                var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, finalQuery);

                if (resultSet == null || resultSet.Rows.Count == 0)
                    throw new ArgumentException("No records found");

                if (ddlExport.SelectedValue == "1")
                {
                    ExcelExport _excelExport = new ExcelExport
                    {
                        DataSource = resultSet,
                        AddSummary = true,
                        HighlightNegatives = true,
                        IncludeHeader = true,
                        EnableGrouping = true,
                        GroupingColumnName = "Department",
                        GroupingColumnPrefix = "Department :",
                        MainSheetHeaderText = "Leave Encashment",
                        MainSheetName = "Leave Encashment Detail"
                    };

                    _excelExport.ExportToHttpResponse(resultSet, Response, Context);
                }
                else
                {
                    ReportsClass rptClass = new ReportsClass(
                        resultSet,
                        @"Rpts\Leave_Encashment.rpt",
                        "Leave_Encashment Voucher",
                        "Leopards Courier Service Pvt. Ltd",
                        (Export)ddlExport.SelectedIndex,
                        Response
                    );

                    criteria += ddlCity.SelectedItem.Text.Trim().ToNewLine();
                    rptClass.Criteria = criteria;
                    rptClass.PrintReport();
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

    // 🔻 Move this OUTSIDE btnsave_Click, but inside the class
    private void AppendFilters(ref string query)
    {
        if (emp.Checked)
        {
            query += $" AND hb.Emp_no = '{txtempcode.Text}'";
        }
        else
        {
            if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
            {
                query += " AND rz.Code = '" + ddlZone.SelectedValue.Trim() + "'";
            }

            if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
            {
                query += " AND hb.City = '" + ddlCity.SelectedValue.Trim() + "'";
            }
            else
            {
                query += " AND hb.City IN (SELECT city_code FROM lcs_user_location WHERE Userid = '" + StateHelper.userid + "')";
            }

            if (!string.IsNullOrEmpty(ddlLocation.SelectedValue) && ddlLocation.SelectedValue != "0")
            {
                query += " AND loc.LocationId = " + ddlLocation.SelectedValue;
            }

            if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue != "0")
            {
                query += " AND d.SDID = " + ddlDepartments.SelectedValue.Trim();
            }

            if (ddlPdept.SelectedValue != "0")
            {
                query += " AND pd.PDID = " + ddlPdept.SelectedValue.Trim();
            }
        }
    }


    //    protected void btnsave_Click(object sender, EventArgs e)
    //    {
    //        try
    //        {

    //            string criteria = "''";

    //            string sqlQuery = "";
    //            //GetRouteCodeWithName(s.emp_no) Name,
    //            sqlQuery = $@"SELECT 
    //rz.`FullName` AS Zone, 
    //c.`FullName` AS City,
    //loc.LocationName, 
    //hb.Emp_No, NAME, 
    //FatherName,
    //hb.Appoint_Date ,
    //pd.PDName ,
    //Department AS Department, 
    //Designation, 
    //NIC_NO, 
    //IF(MODE='C','CASH','') AS Payment_Mood,
    //GetRoutCode(hb.Emp_No) route,
    //hb.LEMonth AS MONTH,
    //hb.LEYear AS YEAR ,
    //BasicSalary, 
    //-- newbasicsalary as BasicSalary,

    //hb.Leaves, 
    //Leave_Encashment, 
    //Total_Amount
    //FROM `hr_leave_Encashment` hb 
    //INNER JOIN hr_employeedepartmentdetails t ON t.Emp_No = hb.Emp_No AND t.ToDate IS NULL
    ///* INNER JOIN 
    //(
    //SELECT empd.Emp_No,empd.DeptCode,MAX(empd.Created_Date) AS fromdate FROM hr_employeedepartmentdetails empd GROUP BY empd.Emp_No

    //) t ON t.Emp_No=hb.Emp_No 
    //INNER JOIN 
    //(
    //SELECT l.Emp_No,l.LocationId,MAX(l.Created_Date) AS fromadate FROM hr_employeelocationdetails l GROUP BY l.Emp_No
    //) tt ON tt.Emp_No=hb.Emp_No */
    // INNER JOIN hr_employeelocationdetails tt ON tt.Emp_No = hb.Emp_No AND tt.ToDate IS NULL
    //INNER JOIN lcs_setup.locations loc ON loc.LocationID = tt.LocationId
    //INNER JOIN `lcs_hr`.`hr_city` c ON c.`Code` = hb.`City`
    //INNER JOIN lcs_hr.`hr_regionalzones` rz ON rz.`Code` =c.`RZoneCode`
    //INNER JOIN hr_subdepartment d ON d.`SDID`=t.DeptCode
    //INNER JOIN hr_parentdepartment pd ON pd.`PDID`=d.`ParentID`
    //WHERE MODE='C' AND hb.Total_Amount >0  AND hb.LEYear = {ddlYear.SelectedValue}";


    //            List<MySqlParameter> _params = new List<MySqlParameter>();
    //            using (var con = DAL.GetConnection())
    //            {
    //                if (emp.Checked)
    //                {
    //                    sqlQuery += $" AND hb.Emp_no = '{txtempcode.Text}' ";

    //                }
    //                else
    //                {
    //                    if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
    //                    {
    //                        sqlQuery += "  AND rz.`Code`= '" + ddlZone.SelectedValue.Trim() + "'";
    //                      //  _params.Add(new MySqlParameter("@cityID", ddlCity.SelectedValue.Trim()));
    //                    }


    //                    if(!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue!="00")
    //                    {
    //                        sqlQuery += " AND hb.`City`='" + ddlCity.SelectedValue.Trim() + "'";
    //                    }
    //                    else
    //                    {
    //                        sqlQuery += " AND hb.`City` IN (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "') ";
    //                    }


    //                    if (!string.IsNullOrEmpty(ddlLocation.SelectedValue) && ddlLocation.SelectedValue != "0")
    //                    {
    //                        sqlQuery += " AND loc.`LocationId`= " + ddlLocation.SelectedValue + " ";
    //                    }


    //                    if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue != "0")
    //                    {
    //                        sqlQuery += " AND d.SDID = " + ddlDepartments.SelectedValue.Trim() + "";
    //                    }
    //                    if (ddlPdept.SelectedValue != "0")
    //                    {
    //                        sqlQuery += " AND pd.PDID = " + ddlPdept.SelectedValue.Trim() + " ";
    //                    }

    //                    sqlQuery += " ORDER BY hb.Emp_No; ";

    //                }


    ///*
    //                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
    //                {
    //                    if (ddlDepartments.SelectedValue.Trim() != "00")
    //                    {
    //                        sqlQuery += " and hb.Department = '" + ddlDepartments.SelectedItem.Text + "' ";
    //                        //  _params.Add(new MySqlParameter("@deptCode", ddlDepartments.SelectedItem.Text));
    //                    }
    //                }


    //                sqlQuery += ddlDepartments.SelectedItem.Text.Trim() == "HEAD OFFICE LEOPARDS" || ddlDepartments.SelectedItem.Text.Trim() == "KMT FLEET OPS" ? " ORDER BY route" : " ORDER BY hb.Emp_NO";
    //                //sqlQuery += " ORDER BY hb.Department ASC, route ASC, hb.Emp_No ASC";
    //*/
    //                var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);


    //                if (resultSet != null)
    //                {
    //                    if (resultSet.Rows.Count == 0)
    //                    {
    //                        throw new ArgumentException("No records found");
    //                    }
    //                }
    //                else
    //                {
    //                    throw new ArgumentException("No records found");
    //                }

    //                if (ddlExport.SelectedValue == "1") // excel
    //                {
    //                    ExcelExport _excelExport = new ExcelExport();
    //                    _excelExport.DataSource = resultSet;
    //                    _excelExport.AddSummary = true;
    //                    _excelExport.HighlightNegatives = true;
    //                    _excelExport.IncludeHeader = true;



    //                    _excelExport.EnableGrouping = true;
    //                    _excelExport.GroupingColumnName = "Department";
    //                    _excelExport.GroupingColumnPrefix = "Department :";
    //                    _excelExport.MainSheetHeaderText = "Leave Encashment ";
    //                    _excelExport.MainSheetName = "Leave Encashmenth Detail";


    //                    _excelExport.ExportToHttpResponse(resultSet, Response, Context);
    //                }
    //                else
    //                {

    //                    ReportsClass rptClass = new ReportsClass(
    //                    resultSet,
    //                     //@"Rpts\Bonus_Vouchers.rpt",
    //                     //"Bonus Voucher",
    //                     //"Leopards Courier Service Pvt. Ltd",
    //                     @"Rpts\Leave_Encashment.rpt",
    //                    "Leave_Encashment Voucher",
    //                    "Leopards Courier Service Pvt. Ltd",
    //                    (Export)ddlExport.SelectedIndex,
    //                    Response
    //                    );
    //                    criteria += (ddlCity.SelectedItem.Text.Trim()).ToNewLine();
    //                    rptClass.Criteria = criteria;
    //                    rptClass.PrintReport();


    //                    //rptClass.FormulaParameters.Add("salaryDate", new DateTime(Year, Month, 1).ToString("MMMM,yyyy"));
    //                    //rptClass.CrystallParameters.Add("chequeNo", txtChequeNo.Text.Trim());
    //                    //rptClass.FormulaParameters.Add("BankName", ddlBank.SelectedItem.Text.Trim());

    //                }


    //            }


    //        }
    //        catch (ArgumentException ex)
    //        {


    //            message(ex.Message, true);
    //        }
    //        catch (MySqlException ex)
    //        {
    //            ErrorLogger.LogError(ex);
    //            message("Database Error", true);

    //        }
    //        catch (Exception ex)
    //        {
    //            ErrorLogger.LogError(ex);
    //            message("Unknown Error", true);

    //        }


    //    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl);

    }
    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if (ddl.ID == ddlDepartments.ID)
        {

            dt = LCS.GetDepartments(DAL.GetConnection(), true);
        }

        ddl.DataSource = dt;
        ddl.DataTextField = dt.Columns[1].ToString();
        ddl.DataValueField = dt.Columns[0].ToString();
        ddl.DataBind();
    }

    protected void dept_CheckedChanged(object sender, EventArgs e)
    {
        lblvouchertype.InnerText = "City";
        btnUpload.Text = "Export Pay Slips";
        //ddldept.SelectedValue = "00";
        ddlDepartments.Visible = true;
        ddlCity.Visible = true;
        txtempdesc.Visible = false;
        txtempcode.Visible = false;
        //    rfvdept.Enabled = true;
        rowLocation.Visible = true;
        rowPdept.Visible = true;
        //    rfvCity.Enabled = true;
        rfvemp.Enabled = false;
        rowdept.Visible = true;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
    }
    protected void emp_CheckedChanged(object sender, EventArgs e)
    {
        btnUpload.Text = "Export Pay Slip";
        lblvouchertype.InnerText = "Employee";
        txtempdesc.Text = "";
        txtempcode.Text = "";
        ddlDepartments.Visible = false;
        ddlCity.Visible = false;
        txtempdesc.Visible = true;
        txtempcode.Visible = true;
        rowPdept.Visible = false;
        rowLocation.Visible = false;
        //   rfvdept.Enabled = false;
        // rfvCity.Enabled = false;
        rfvemp.Enabled = true;
        rowdept.Visible = false;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
    }
    protected void txtempdesc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtempdesc.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {


                    if (result[0].Split('~').Count() == 2)
                    {
                        if (LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
                        {
                            txtempdesc.Text = result[0].Split('~')[1];
                            txtempcode.Text = result[1];
                            ddlExport.Focus();
                        }
                        else
                        {
                            CleanUp();
                        }
                    }
                    else
                    {
                        CleanUp();
                    }
                }
                else
                {
                    CleanUp();
                }
            }
            else
            {
                CleanUp();
            }
        }
        catch
        {
            CleanUp();
        }
    }
    private void CleanUp()
    {
        txtempdesc.Clear();
        txtempcode.Clear();
        txtempdesc.Focus();
    }
    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
        //{
        //    LCS.BindMonthDropDown(ddlMonth);
        //}
        //else
        //{
        //    LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        //}
    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetZones(string knownCategoryValues, string category)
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
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            if (knownCategoryValues != "")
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
        }


        return _cities.ToArray();

    }
    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = DAL.ExecuteDataTable(con, CommandType.Text, " SELECT PDID, PDName FROM hr_parentdepartment ");

            DataRow row = ParentDeptList.NewRow();

            row[1] = "All";
            row[0] = "0";
            ParentDeptList.Rows.InsertAt(row, 0);

            ddlPdept.DataTextField = "PDName";
            ddlPdept.DataValueField = "PDID";
            ddlPdept.DataSource = ParentDeptList;
            ddlPdept.DataBind();


        }
    }
    private void BindSubDept()
    {
        using (var con = DAL.GetConnection())
        {

            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlPdept.SelectedValue.Trim()), true);


            ddlDepartments.DataTextField = "FullName";
            ddlDepartments.DataValueField = "SDID";
            ddlDepartments.DataSource = SubDeptList;
            ddlDepartments.DataBind();


        }
    }

    //[WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    //public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues, string category)
    //{

    //    List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
    //    string sqlQuery = @"SELECT d.Code,d.fullname DeptName FROM hr_department d INNER JOIN hr_city c ON d.city_id=c.code where d.city_id in (" + StateHelper.usercities + ") and d.city_id=@cityID order by d.fullname asc ";
    //    var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
    //    using (var con = DAL.GetConnection())
    //    {
    //        var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@cityID", cityCode["city"]));
    //        while (reader.Read())
    //        {
    //            _departmentsList.Add(new CascadingDropDownNameValue(reader["DeptName"].ToString(), reader["Code"].ToString()));

    //        }
    //    }


    //    return _departmentsList.ToArray();

    //}

    protected void ddlPdept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetLocations(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _LocationList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"
SELECT loc.`LocationID`,loc.`LocationName` FROM lcs_setup.`opsfacilityhub` HubL
INNER JOIN lcs_setup.`locations` Loc ON loc.`LocationID` = HubL.`ErpLocationId`
WHERE loc.`IsDeleted` = 0 AND loc.`CityID` = (SELECT ct.`station_id` FROM lcs_hr.`hr_city` ct WHERE ct.`Code` = @cityID );";
        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@cityID", cityCode["city"]));
            while (reader.Read())
            {
                _LocationList.Add(new CascadingDropDownNameValue(reader["LocationName"].ToString(), reader["LocationID"].ToString()));

            }
        }


        return _LocationList.ToArray();

    }


    protected void ddlCity_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

}