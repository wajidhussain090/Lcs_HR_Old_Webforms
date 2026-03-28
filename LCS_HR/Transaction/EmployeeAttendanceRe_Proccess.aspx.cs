using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.Web.Services;
using AjaxControlToolkit;

public partial class EmployeeAttendanceRe_Proccess : Page
{

    string page_id = "";
    private int _year;
    private int _month;
    private string _city;
    private DataTable wrongAtt_Dt = new DataTable();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Attendance Re-Process";
        DataRow dr = LCS.checkrights("003", "003", "001");
        page_id = "003003001";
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
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        if (ModeUpdate.Value == "0")
        {
            if (StateHelper.Insert == "1")
            {
                btnUpload.Enabled = true;
            }
       
        }
        else
        {
            btnupdate.Enabled = true;
            btndelete.Enabled = true;
        }
    }

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

        ScriptManager scriptManager = ScriptManager.GetCurrent(this.Page);
        scriptManager.RegisterPostBackControl(btnUpload);
        if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {
                   // bindCombo(ddlcity);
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
        
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
       // BindBussinessUnitCombo()
        getZone();
    }
    //private void BindBussinessUnitCombo()
    //{

    //    using (var _connection = DAL.GetConnection())
    //    {
    //        DataTable bussinessUnit = LCS.GetBussinessUnit(_connection);
    //        DataRow row = bussinessUnit.NewRow();
    //        row[1] = "Please Select";
    //        row[0] = "0";
    //        bussinessUnit.Rows.InsertAt(row, 0);
    //        if (bussinessUnit != null)
    //        {
    //            ddlBU.DataTextField = "Name";
    //            ddlBU.DataValueField = "BUID";
    //            ddlBU.DataSource = bussinessUnit;
    //            ddlBU.DataBind();
    //        }
    //    }
    //}
    //private void BindParentDept()
    //{
    //    using (var con = DAL.GetConnection())
    //    {

    //        var ParentDeptList = LCS.GetParentDepartmentsByID(con, 1, Convert.ToInt32(ddlBU.SelectedValue.Trim()), true);


    //        ddlDepartment.DataTextField = "PDName";
    //        ddlDepartment.DataValueField = "PDID";
    //        ddlDepartment.DataSource = ParentDeptList;
    //        ddlDepartment.DataBind();


    //    }
    //}

    //private void BindSubDept()
    //{
    //    using (var con = DAL.GetConnection())
    //    {

    //        var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlDepartment.SelectedValue.Trim()), true);


    //        ddlSubDepartments.DataTextField = "FullName";
    //        ddlSubDepartments.DataValueField = "SDID";
    //        ddlSubDepartments.DataSource = SubDeptList;
    //        ddlSubDepartments.DataBind();


    //    }
    //}
    private void DeleteRecords(MySqlConnection con, string Emp_no)
    {

        string query = @"delete from hr_employeeattendanceprocess where month=@month and year=@year and emp_no=@emp_no";


        DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", _month), new MySqlParameter("@year", _year), new MySqlParameter("@emp_no", Emp_no));

    }

    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            int noOfRecordsInserted = 0;

            using (var _connection = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString))
            {

                _year = int.Parse(ddlYear.SelectedValue);
                _month = int.Parse(ddlMonth.SelectedValue);
                _city = ddlcity.SelectedValue.ToString();
                DataSet Ds = LCS.GetDataTableSchema(_connection, "hr_employeeattendanceprocess");
                //ValidatePage(_connection);
                //DeleteRecords(_connection);
                foreach (ListItem item in cblemps.Items)
                {

                    if (item.Selected)
                    {
                        string empcode = item.Value;
                        AttendanceCalculator _attendanceCalc =
                                               new AttendanceCalculator(
                                                   _year,
                                                   _month,
                                                   LogsDataMode.EmployeeWise,
                                                   empcode,
                                                   _city,
                                                   false,
                                                   _connection
                                                   );
                        DataTable resultSet = _attendanceCalc.ProcessAttendance();
                        Ds.Tables[0].Merge(resultSet);
                    }
                }
                var isValid = ValidateAdjustments(Ds.Tables[0]);
                if (isValid)
                {
                    noOfRecordsInserted = MasterDetailEntry(Ds.Tables[0]);
                    message(noOfRecordsInserted/2 + " record(s) processed successfully. ", false);
                }
                else
                {
                    string errorMessage = @"Attendance Process failed.There are some wrong adjustments passed. \n
Check exported excel file for errors.";
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "script",
                       string.Format("alert('{0}')", errorMessage), true);
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    ExcelExport export = new ExcelExport(true,
                        "Wrong Attendance Adjustments",
                        100,
                        10f,
                        14f,
                        false,
                        "",
                        "",
                        false
                        );
                    export.DataSource = wrongAtt_Dt;
                    ExcelPackage excelPackage = export.GetExcelPackageFromDataTable(wrongAtt_Dt);
                    ReformatExcelSheet(excelPackage);
                    message(errorMessage, true);
                    export.ExportToHttpResponse(excelPackage, Response, Context, "Wrong_Attendance_Adjustments".GetCustomFileName());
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
            message("Unknown Error", true);
        }
        finally
        {
            if (StateHelper.SignatureFilePath != null)
            {
                if (File.Exists(StateHelper.SignatureFilePath))
                {
                    File.Delete(StateHelper.SignatureFilePath);
                }
                StateHelper.SignatureFilePath = null;
            }
        }
    }

    public static int MasterDetailEntry(DataTable _dataTable)
    {
        MySqlConnection myCon = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
        int NumberOfRecordsInserted = 0;
        try
        {
            for (int i = 0; i < _dataTable.Rows.Count; i++)
            {
                if (myCon.State != ConnectionState.Open)
                    myCon.Open();
                string _sqlQuery = @"Delete From hr_employeeattendanceprocess WHERE YEAR = '" + _dataTable.Rows[i]["year"] + "' AND MONTH  = '" + _dataTable.Rows[i]["Month"] + "'  AND emp_no = '" + _dataTable.Rows[i]["emp_no"] + "'; "+
 " INSERT INTO hr_employeeattendanceprocess (Year, Month, emp_no, city, Absents, Sundays, Holidays,Leaves, Late,HalfDay,AvgHrs, ruleAbsents, Notout, Early, adjustmentLate, " +
                    "    adjustmentAbsent, adjustmentRAbsent, Total_Ex_Hrs,Ext_Hrs,Ext_Days,Missing_TimeIN,Consective_Late,CreatedBy, Created_Date)  VALUES " +
                          "  ('" + _dataTable.Rows[i]["year"] + "', '" + _dataTable.Rows[i]["Month"] + "', '" + _dataTable.Rows[i]["emp_no"] + "', '" + _dataTable.Rows[i]["city"] + "', '" + _dataTable.Rows[i]["Absents"] + "', '" + _dataTable.Rows[i]["Sundays"] + "', '" + _dataTable.Rows[i]["Holidays"] + "', '" + _dataTable.Rows[i]["Leaves"] + "','" + _dataTable.Rows[i]["Late"] + "','" + _dataTable.Rows[i]["HalfDay"] + "', '" + _dataTable.Rows[i]["AvgHrs"] + "', '" + _dataTable.Rows[i]["ruleAbsents"] + "', '" + _dataTable.Rows[i]["Notout"] + "', '" + _dataTable.Rows[i]["Early"] + "', '" + _dataTable.Rows[i]["adjustmentLate"] + "', '" + _dataTable.Rows[i]["adjustmentAbsent"] + "', '" + _dataTable.Rows[i]["adjustmentRAbsent"] + "','"+_dataTable.Rows[i]["Total_Ex_Hrs"] +"','"+_dataTable.Rows[i]["Ext_Hrs"] +"','"+_dataTable.Rows[i]["Ext_Days"] +"','"+_dataTable.Rows[i]["Missing_TimeIN"] +"' ,"+_dataTable.Rows[i]["Consective_Late"] +",'" + _dataTable.Rows[i]["CreatedBy"] + "', sysdate()) ;";
              
                int noOfRowsInserted = DAL.ExecuteNonQuery(myCon, CommandType.Text, _sqlQuery);
                NumberOfRecordsInserted += noOfRowsInserted;
                if (myCon.State != ConnectionState.Closed)
                    myCon.Close();
                if (noOfRowsInserted == -1)
                    throw new ArgumentException("Error while inserting data in the database.");
            }
        }
        catch (ArgumentException ex)
        {

            ErrorLogger.LogError(ex);
            throw;
        }
        catch (MySqlException ex)
        {
            ErrorLogger.LogError(ex);
            throw;
        }
        catch (Exception ex)
        {

            ErrorLogger.LogError(ex);
            throw;
        }
        return NumberOfRecordsInserted;

    }


    private void ReformatExcelSheet(ExcelPackage excelPackage)
    {
        if (excelPackage != null)
        {
            foreach (ExcelWorksheet workSheet in excelPackage.Workbook.Worksheets)
            {
                string extraAbsAdju_add = workSheet.Cells[3, 6, workSheet.Dimension.Rows, 6].Address;
                string extraRaAdju_add = workSheet.Cells[3, 9, workSheet.Dimension.Rows, 9].Address;

                var _extraAbsAdjuCond = workSheet.ConditionalFormatting.AddGreaterThan(new ExcelAddress(extraAbsAdju_add));
                _extraAbsAdjuCond.Formula = @"0".ToDQuote();
                _extraAbsAdjuCond.Style.Fill.PatternType = ExcelFillStyle.Solid;
                _extraAbsAdjuCond.Style.Fill.BackgroundColor.Color = Color.Red;
                var extraRaAdjuCond = workSheet.ConditionalFormatting.AddGreaterThan(new ExcelAddress(extraRaAdju_add));
                extraRaAdjuCond.Formula = @"0".ToDQuote();
                extraRaAdjuCond.Style.Fill.PatternType = ExcelFillStyle.Solid;
                extraRaAdjuCond.Style.Fill.BackgroundColor.Color = Color.Red;
            }
        }
    }
    private bool ValidateAdjustments(DataTable resultSet)
    {
        bool result = false;
        wrongAtt_Dt = resultSet.Clone();
        wrongAtt_Dt.Rows.Clear();
        for (int i = 0; i < resultSet.Rows.Count; i++)
        {
            int absetns = Convert.ToInt32(resultSet.Rows[i]["Absents"]);
            int adjAbsent = Convert.ToInt32(resultSet.Rows[i]["adjustmentAbsent"]);
            int ruleAbsents = Convert.ToInt32(resultSet.Rows[i]["ruleAbsents"]);
            int adjRAbsent = Convert.ToInt32(resultSet.Rows[i]["adjustmentRAbsent"]);
            if ((adjAbsent > absetns) || (adjRAbsent > ruleAbsents))
            {
                wrongAtt_Dt.ImportRow(resultSet.Rows[i]);
            }
        }
        wrongAtt_Dt.Columns.Remove("city");
        wrongAtt_Dt.Columns.Remove("Sundays");
        wrongAtt_Dt.Columns.Remove("Holidays");
        wrongAtt_Dt.Columns.Remove("Late");
        wrongAtt_Dt.Columns.Remove("Notout");
        wrongAtt_Dt.Columns.Remove("Early");
        wrongAtt_Dt.Columns.Remove("adjustmentLate");
        wrongAtt_Dt.Columns.Remove("CreatedBy");
        wrongAtt_Dt.Columns.Remove("Created_Date");
        if (wrongAtt_Dt.Rows.Count == 0)
        {
            result = true;
        }
        else
        {
            DataColumn col = new DataColumn();
            col.ColumnName = "ExtraAbsAdjPassed";
            col.AllowDBNull = true;
            wrongAtt_Dt.Columns.Add(col);
            col = new DataColumn();
            col.ColumnName = "ExtraRA_AdjPassed";
            col.AllowDBNull = true;
            wrongAtt_Dt.Columns.Add(col);
            for (int i = 0; i < wrongAtt_Dt.Rows.Count; i++)
            {
                int extraAbsAdj = 0;
                var convertedextraAbsAdj = Convert.ToInt32(wrongAtt_Dt.Rows[i]["adjustmentAbsent"])
                    - Convert.ToInt32(wrongAtt_Dt.Rows[i]["Absents"]);
                if (convertedextraAbsAdj > 0)
                {
                    extraAbsAdj = convertedextraAbsAdj;
                }
                int extraRaAdj = 0;
                var convertedExtraRaAdj = Convert.ToInt32(wrongAtt_Dt.Rows[i]["adjustmentRAbsent"])
                    - Convert.ToInt32(wrongAtt_Dt.Rows[i]["ruleAbsents"]);
                if (convertedExtraRaAdj > 0)
                {
                    extraRaAdj = convertedExtraRaAdj;
                }
                wrongAtt_Dt.Rows[i]["ExtraAbsAdjPassed"] = extraAbsAdj;
                wrongAtt_Dt.Rows[i]["ExtraRA_AdjPassed"] = extraRaAdj;
            }
            wrongAtt_Dt.Columns["Year"].SetOrdinal(0);
            wrongAtt_Dt.Columns["Month"].SetOrdinal(1);
            wrongAtt_Dt.Columns["emp_no"].SetOrdinal(2);
            wrongAtt_Dt.Columns["Absents"].SetOrdinal(3);
            wrongAtt_Dt.Columns["adjustmentAbsent"].SetOrdinal(4);
            wrongAtt_Dt.Columns["ExtraAbsAdjPassed"].SetOrdinal(5);
            wrongAtt_Dt.Columns["ruleAbsents"].SetOrdinal(6);
            wrongAtt_Dt.Columns["adjustmentRAbsent"].SetOrdinal(7);
            wrongAtt_Dt.Columns["ExtraRA_AdjPassed"].SetOrdinal(8);
        }
        return result;
    }
    private void ValidatePage(MySqlConnection _Connection)
    {
        /* Validation for Checking Closing Process ! */
        if (LCS.IsProcessesClosed(_Connection, _year, _month, ddlcity.SelectedValue.Trim()))
        {
            throw new ArgumentException("You cannot run Attendance Process for the selected month. All processes for selected month have been locked!");
        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void ddlBU_SelectedIndexChanged(object sender, EventArgs e)
    {
      //  BindParentDept();


    }
    protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
    {
     //   BindSubDept();
    }
    protected void ddlSubDepartments_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlSubDepartments.SelectedValue == "0")
        {
            rowEmp.Visible = false;
        }
        else
        {
            chkHeaderAll.Checked = false;
            cblemps.Items.Clear();

            string _query = $@"select empDetail.EMP_NO,concat(empDetail.NAME,'-',empDetail.EMP_NO) from hr_employeepersonaldetail empDetail
                             inner join hr_employeedepartmentdetails empDept on empDept.Emp_No = empDetail.emp_no
                             where  empDept.DeptCode = { ddlSubDepartments.SelectedValue  } and empDetail.left_date is null and empDept.ToDate is null
AND empDetail.`P_CITY_CODE` = '{ddlcity.SelectedValue}' order by empDetail.EMP_NO";
            DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, _query);
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    cblemps.Items.Add(new ListItem(dr[1].ToString(), dr[0].ToString()));

                }
                cblemps.DataBind();
                rowEmp.Visible = true;
            }
            else
            {
                rowEmp.Visible = false;
            }
        }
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
    //public void bindCombo(DropDownList ddl)
    //{
    //    ddl.Items.Clear();
    //    DataTable dt = null;
    //    if (ddl.ID == ddlcity.ID)
    //    {
    //        dt = LCS.GetCities(DAL.GetConnection(), "001", StateHelper.userid, true);
    //    }
    //    ddl.DataSource = dt;
    //    ddl.DataTextField = dt.Columns[1].ToString();
    //    ddl.DataValueField = dt.Columns[0].ToString();
    //    ddl.DataBind();
    //}


    protected void ddlcity_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (ddlcity.SelectedValue == "00")
        //{
        //    rowDept.Visible = false;
        //}
        //else
        //{
        //    BindDepartmentCombo(ddlcity.SelectedValue);


        //}
    }
    //private void BindDepartmentCombo(string cityId)
    //{

    //    using (var _connection = DAL.GetConnection())
    //    {
    //        DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, "SELECT CODE, FullName FROM hr_department where city_id = '" + cityId + "' order by FullName asc");
    //        if (dt != null && dt.Rows.Count > 0)
    //        {
    //            DataRow dr = dt.NewRow();
    //            dr["FullName"] = "Please Select Department";
    //            dr["CODE"] = "00";
    //            dt.Rows.InsertAt(dr, 0);
    //            ddlDepartment.DataTextField = "FullName";
    //            ddlDepartment.DataValueField = "CODE";
    //            ddlDepartment.DataSource = dt;
    //            ddlDepartment.DataBind();

    //            rowDept.Visible = true;
    //        }
    //        else
    //        {
    //            rowDept.Visible = false;
    //        }
    //    }
    //}

 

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
    protected void btnProcessLeaves_Click(object sender, EventArgs e)
    {

        try
        {
            int noOfRecordsAffected = 0;
            _year = int.Parse(ddlYear.SelectedValue);
            _month = int.Parse(ddlMonth.SelectedValue);

            foreach (ListItem item in cblemps.Items)
            {

                if (item.Selected)
                {
                    string empcode = item.Value;
                    using (var _connection = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString))
                    {
                        string Getquery = @"SELECT p.EMP_NO,DATE(lr.LeaveFromDate) AS LeaveFromDate,DATE(lr.LeaveToDate) AS LeaveToDate
 FROM hr_employeepersonaldetail p
INNER JOIN hr_employeeleaverequest lr ON p.EMP_NO = lr.Emp_No
WHERE MONTH(lr.LeaveFromDate) = @month AND YEAR(lr.LeaveFromDate) = @year -- '2022-03-31' Between lr.LeaveFromDate And lr.LeaveToDate
AND p.LEFT_DATE IS NULL AND p.P_CITY_CODE = @city AND p.EMP_NO = @empNO;";
                        DataTable dtLeavesData = DAL.ExecuteDataTable(_connection, CommandType.Text, Getquery, new MySqlParameter("@month", _month), new MySqlParameter("@year", _year), new MySqlParameter("@city", ddlcity.SelectedValue), new MySqlParameter("@empNO", empcode));
                        if (dtLeavesData != null && dtLeavesData.Rows.Count > 0)
                        {
                            for (int i = 0; i < dtLeavesData.Rows.Count; i++)
                            {
                                string empNO = dtLeavesData.Rows[i]["EMP_NO"].ToString();
                                DateTime LFD = Convert.ToDateTime(dtLeavesData.Rows[i]["LeaveFromDate"]);
                                DateTime LTD = Convert.ToDateTime(dtLeavesData.Rows[i]["LeaveToDate"]);

                                string Deletequery = $@"
DELETE FROM  hr_employeeattendance        WHERE emp_no = '{empNO}' AND DATE(CHECKTIME) BETWEEN '{LFD.ToString("yyyy-MM-dd")}' AND '{LTD.ToString("yyyy-MM-dd")}';
DELETE FROM  hr_employeeattandenceadjust  WHERE emp_no = '{empNO}' AND DATE(adjustmentDate) BETWEEN '{LFD.ToString("yyyy-MM-dd")}' AND '{LTD.ToString("yyyy-MM-dd")}';";


                                noOfRecordsAffected += DAL.ExecuteNonQuery(_connection, CommandType.Text, Deletequery);

                            }
                            message(noOfRecordsAffected + " Records Process Successfully!", false);
                        }
                        else
                        {
                            message("No Record Found for Process", true);
                        }
                    }
                }
            }

        }

        catch (Exception ex)
        {

        }

    }
    protected void getZone()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT CODE, FullName  FROM `hr_regionalzones` WHERE CODE IN (SELECT `RZoneCode` FROM `hr_city` WHERE CODE IN  ({0}))", StateHelper.usercities));
            DataRow row = dt.NewRow();
            row[1] = "Please Select";
            row[0] = "00";
            dt.Rows.InsertAt(row, 0);
            ddlZone.DataTextField = "FullName";
            ddlZone.DataValueField = "CODE";
            ddlZone.DataSource = dt;
            ddlZone.DataBind();
        }
    }

    protected void getCity()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city c
                        INNER JOIN `lcs_user_location` ul ON ul.`city_code`=c.`Code`
                       where `RZoneCode`  =  {0} AND ul.`userid` = '{1}' ;", ddlZone.SelectedValue, StateHelper.userid));
            DataRow row = dt.NewRow();
            row[1] = "Please Select";
            row[0] = "0";
            dt.Rows.InsertAt(row, 0);
            ddlcity.DataTextField = "FullName";
            ddlcity.DataValueField = "Code";
            ddlcity.DataSource = dt;
            ddlcity.DataBind();
        }
    }
    protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        getCity();
    }

    protected void ddlcity_SelectedIndexChanged1(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(ddlcity.SelectedValue) || ddlcity.SelectedValue == "0")
        {
            //rowDept.Visible = false;
            //rowcommission.Visible = false;
        }
        else
        {
            int isExecutive = StateHelper.user_role == "023" ? 1 : 0;
            chkHeaderAll.Checked = false;
            //  cbldepartments.Items.Clear();
            DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, $@"SELECT  sd.`SDID`, sd.`FullName` AS  FullName ,COUNT(dd.`Emp_No`)
FROM hr_subdepartment sd
INNER JOIN `hr_employeedepartmentdetails` dd ON dd.`DeptCode` = sd.`SDID`  AND dd.`ToDate` IS NULL
INNER JOIN `hr_employeepersonaldetail` p ON p.`EMP_NO` = dd.`Emp_No`
WHERE p.`LEFT_DATE` IS NULL  AND  p.`P_CITY_CODE` = '" + ddlcity.SelectedValue + "' GROUP BY sd.`SDID` ORDER BY sd.`FullName` ASC ;");

            DataRow row = dt.NewRow();
            row[1] = "Please Select";
            row[0] = "0";
            dt.Rows.InsertAt(row, 0);
            //  SubDeptList.Rows[0]["FullName"] = "All";

            ddlSubDepartments.DataTextField = "FullName";
            ddlSubDepartments.DataValueField = "SDID";
            ddlSubDepartments.DataSource = dt;
            ddlSubDepartments.DataBind();


        }
    }
}