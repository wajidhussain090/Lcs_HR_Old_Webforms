


using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;
using System.Globalization;
using System.IO;
using System.Web;
using ClosedXML.Excel;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

public partial class Reports_HumLeopardAttendance : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Hum Leopard Attendance Report";
        DataRow dr = LCS.checkrights("004", "001", "029"); page_id = "004001029";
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
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {

                    BindBussinessUnitCombo();
                    buttonscheck();
                    _FromDate.SelectedDate = StateHelper.workingdate;
                    _ToDate.SelectedDate = StateHelper.workingdate;
                }
                else
                {

                    if (Request[txtFromDate.UniqueID].Length > 0)
                    {
                        txtFromDate.Text = Request[txtFromDate.UniqueID];
                        _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                    }

                    if (Request[txtToDate.UniqueID].Length > 0)
                    {
                        txtToDate.Text = Request[txtToDate.UniqueID];
                        _ToDate.SelectedDate = DateTime.Parse(Request[txtToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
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
        else
        {
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx", Request);
            Session.Abandon();
            Response.Redirect(redirectPath, true);
            Context.ApplicationInstance.CompleteRequest();
        }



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

    private void ApplyHeaderStyle(ExcelRange range)
    {
        range.Style.Font.Bold = true;
        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
        range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
    }

    private void ApplyBorders(ExcelRange range)
    {
        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
    }

    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            int pdept = 0;
            int subdept = 0;
            string criteria = "''";

            pdept = string.IsNullOrEmpty(ddlPDept.SelectedValue) ? 0 : Convert.ToInt32(ddlPDept.SelectedValue);
            subdept = string.IsNullOrEmpty(ddlDepartments.SelectedValue) ? 0 : Convert.ToInt32(ddlDepartments.SelectedValue);

            using (var con = DAL.GetConnection())
            {
                string sqlQuery = string.Empty;
                string sqlQuery1 = string.Empty;
                DataTable resultSet1 = new DataTable();
                if (ddlEmployeeType.SelectedValue == "1")
                {
                    //if (rowEmp.Visible && ddlExport.SelectedValue == "1")
                    //{
                    //    // Call the AttNew procedure with the necessary parameters
                    //    //sqlQuery = @"Call AttNew('', '', 0, 0, '" + txtEmployeeCode.Text + "', '" + _FromDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', '" + _ToDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', " + ddlViaProcedure.SelectedValue + ", '" + StateHelper.userid + "')";

                    //    // For left
                    //    sqlQuery = @"Call AttNewForLeftEmployee('', '', 0, 0, '" + txtEmployeeCode.Text + "', '" + _FromDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', '" + _ToDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', " + ddlViaProcedure.SelectedValue + ", '" + StateHelper.userid + "')";
                    //}

                    if (rowEmp.Visible && ddlExport.SelectedValue == "1")
                    {
                        bool isLeftEmployee = false;

                        using (var cmd = con.CreateCommand())
                        {
                            cmd.CommandText = @"SELECT 1
                        FROM lcs_hr.hr_EmployeePersonalDetail p
                        WHERE p.left_date IS NOT NULL
                          AND p.Emp_No = @EmployeeCode
                        LIMIT 1";

                            cmd.Parameters.AddWithValue("@EmployeeCode", txtEmployeeCode.Text);

                            var result = cmd.ExecuteScalar();
                            isLeftEmployee = (result != null);
                        }



                        if (isLeftEmployee)
                        {

                            sqlQuery = @"Call AttNewForLeftEmployee('', '', 0, 0, '" + txtEmployeeCode.Text + "', '" + _FromDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', '" + _ToDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', " + ddlViaProcedure.SelectedValue + ", '" + StateHelper.userid + "')";
                        }
                        else
                        {
                            sqlQuery = @"Call AttNew('', '', 0, 0, '" + txtEmployeeCode.Text + "', '" + _FromDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', '" + _ToDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', " + ddlViaProcedure.SelectedValue + ", '" + StateHelper.userid + "')";
                        }
                    }
                    else if (rowEmp.Visible == false)
                    {
                        sqlQuery = @"Call attendanceRecord('" + ddlZone.SelectedValue + "', '" + ddlCity.SelectedValue + "', " + pdept + ", " + subdept + ", '" + txtEmployeeCode.Text + "', '" + _FromDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', '" + _ToDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', " + ddlViaProcedure.SelectedValue + ", '" + StateHelper.userid + "')";
                        sqlQuery1 = @"Call AttNew('" + ddlZone.SelectedValue + "', '" + ddlCity.SelectedValue + "', " + pdept + ", " + subdept + ", '" + txtEmployeeCode.Text + "', '" + _FromDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', '" + _ToDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', " + ddlViaProcedure.SelectedValue + ", '" + StateHelper.userid + "')";
                    }

                }
                else
                {
                    sqlQuery = @"SELECT DISTINCT 
                            rz.`FullName` AS Zone, c.`FullName` AS City,
                            p.`EMP_NO`, p.`NAME`,
                            pd.`PDName` AS Department,
                            d.`FullName` AS sub_Dept
                            FROM lcs_hr.`hr_employeepersonaldetail` p
                            INNER JOIN `lcs_hr`.`hr_city` c ON c.`Code` = p.`P_CITY_CODE` 
                            INNER JOIN lcs_hr.`hr_regionalzones` rz ON rz.`Code` = c.`RZoneCode`
                            INNER JOIN lcs_hr.hr_employeedepartmentdetails ed ON p.EMP_NO = ed.Emp_No AND ed.ToDate IS NULL
                            INNER JOIN lcs_hr.`hr_subdepartment` d ON ed.DeptCode = d.`SDID`
                            INNER JOIN lcs_hr.`hr_parentdepartment` pd ON pd.`PDID` = d.`ParentID`
                            WHERE  p.`LEFT_DATE` IS NULL ";

                    // Filter conditions based on selections
                    if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                    {
                        sqlQuery += " AND rz.`Code` = '" + ddlZone.SelectedValue + "' ";
                    }

                    if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                    {
                        sqlQuery += " AND c.`Code` = '" + ddlCity.SelectedValue.Trim() + "'";
                    }
                    else
                    {
                        sqlQuery += " AND c.`Code` IN (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                    }

                    if (!string.IsNullOrEmpty(ddlDivision.SelectedValue) && ddlDivision.SelectedValue != "0")
                    {
                        sqlQuery += " AND pd.`BUID` = " + ddlDivision.SelectedValue + " ";
                    }

                    if (!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue != "0")
                    {
                        sqlQuery += " AND pd.`PDID` = " + ddlPDept.SelectedValue + " ";
                    }

                    if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                    {
                        if (ddlDepartments.SelectedValue.Trim() != "0")
                        {
                            sqlQuery += " AND d.`sdid` = '" + ddlDepartments.SelectedValue.Trim() + "' ";
                        }
                    }

                    if (rowEmp.Visible)
                    {
                        if (!string.IsNullOrEmpty(txtEmployeeCode.Text))
                        {
                            sqlQuery += " AND p.`EMP_NO` = '" + txtEmployeeCode.Text + "' ";
                        }
                    }

                    sqlQuery += " AND NOT EXISTS (SELECT * FROM `hr_mobileappattendence` ma WHERE ma.`EmpNo` = p.`EMP_NO`); ";
                }

                // Execute the query and fetch results
                DataTable resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
                if (rowEmp.Visible == false && ddlEmployeeType.SelectedValue == "1")
                {
                    resultSet1 = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery1);
                }
                else if (ddlEmployeeType.SelectedValue == "2")
                {
                    resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
                }
                if (resultSet != null && resultSet.Rows.Count > 0)
                {
                    if (ddlEmployeeType.SelectedValue == "1")
                    {
                        resultSet.Columns.Add("MarkAttendanceCount", typeof(System.Int32));
                        resultSet.Columns.Add("UnMarkAttendanceCount", typeof(System.Int32));

                        // Logic to count marked and unmarked attendance
                        for (int i = 0; i < resultSet.Rows.Count; i++)
                        {
                            int markedAttendanceCount = 0;
                            int UnmarkedAttendanceCount = 0;
                            for (int j = 5; j < resultSet.Columns.Count - 2; j++)
                            {
                                if (resultSet.Rows[i][j].ToString() != "|")
                                {
                                    markedAttendanceCount++;
                                }
                                else
                                {
                                    UnmarkedAttendanceCount++;
                                }
                            }
                            resultSet.Rows[i]["MarkAttendanceCount"] = markedAttendanceCount;
                            resultSet.Rows[i]["UnMarkAttendanceCount"] = UnmarkedAttendanceCount;
                        }

                        resultSet.AcceptChanges();
                    }

                    if (rowEmp.Visible && ddlExport.SelectedValue == "1" && ddlEmployeeType.SelectedValue == "1")
                    {
                        string fileName = "Attendance.xlsx";
                        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("AttendanceReport");

                            // 👉 Employee Details
                            worksheet.Cell("A1").Value = "Employee_Attendance_Details";
                            worksheet.Range("A1:G1").Merge().Style.Font.Bold = true;
                            worksheet.Range("A1:G1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                            worksheet.Cell("A2").Value = "Employee_Name";
                            worksheet.Cell("B2").Value = resultSet.Rows[0]["NAME"].ToString();
                            worksheet.Cell("A3").Value = "Employee_Code";
                            worksheet.Cell("B3").Value = resultSet.Rows[0]["ID"].ToString();
                            worksheet.Cell("A4").Value = "Zone";
                            worksheet.Cell("B4").Value = resultSet.Rows[0]["Zone"].ToString();
                            worksheet.Cell("A5").Value = "Department";
                            worksheet.Cell("B5").Value = resultSet.Rows[0]["Department"].ToString();
                            worksheet.Cell("A6").Value = "Sub_Department";
                            worksheet.Cell("B6").Value = resultSet.Rows[0]["SubDepartment"].ToString();
                            worksheet.Cell("A7").Value = "City";
                            worksheet.Cell("B7").Value = resultSet.Rows[0]["Location"].ToString();
                            worksheet.Cell("A8").Value = "Appointment_Date";
                            worksheet.Cell("B8").Value = Convert.ToDateTime(resultSet.Rows[0]["Joining_Date"]).ToString("dd/MM/yyyy");
                            worksheet.Cell("A9").Value = "Shift";
                            worksheet.Cell("B9").Value = resultSet.Rows[0]["Shift_Timing"].ToString();
                            worksheet.Range("A2:B9").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                            // 👉 Attendance Data Table
                            int startRow = 12;
                            worksheet.Cell(startRow, 1).Value = "SNo";
                            worksheet.Cell(startRow, 2).Value = "Date";
                            worksheet.Cell(startRow, 3).Value = "Time_In";
                            worksheet.Cell(startRow, 4).Value = "Time_Out";
                            worksheet.Range(startRow, 1, startRow, 4).Style.Font.Bold = true;
                            worksheet.Range(startRow, 1, startRow, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                            int dataRow = startRow + 1;
                            int sno = 1;
                            foreach (DataRow dr in resultSet.Rows)
                            {
                                worksheet.Cell(dataRow, 1).Value = sno++;
                                worksheet.Cell(dataRow, 2).Value = string.IsNullOrEmpty(dr["Date"].ToString())
                                    ? "Off"
                                    : Convert.ToDateTime(dr["Date"]).ToString("dd/MM/yyyy");
                                worksheet.Cell(dataRow, 3).Value = string.IsNullOrEmpty(dr["Time_In"].ToString())
                                    ? "Off"
                                    : dr["Time_In"].ToString();
                                worksheet.Cell(dataRow, 4).Value = string.IsNullOrEmpty(dr["Time_Out"].ToString())
                                    ? "Off"
                                    : dr["Time_Out"].ToString();

                                worksheet.Range(dataRow, 1, dataRow, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                                dataRow++;
                            }

                            worksheet.Column(3).Style.NumberFormat.SetFormat("hh:mm");
                            worksheet.Column(4).Style.NumberFormat.SetFormat("hh:mm");

                            // 👉 Summary Table
                            int summaryStartRow = dataRow + 3;
                            worksheet.Cell(summaryStartRow, 1).Value = "Month_Days";
                            worksheet.Cell(summaryStartRow + 1, 1).Value = "Work_Days";
                            worksheet.Cell(summaryStartRow + 2, 1).Value = "Sundays";
                            worksheet.Cell(summaryStartRow + 3, 1).Value = "Holidays";
                            worksheet.Cell(summaryStartRow + 4, 1).Value = "Total_Actual_Extra_Hours";
                            worksheet.Cell(summaryStartRow + 5, 1).Value = "Extra_Hours(As_per_Policy)";
                            worksheet.Cell(summaryStartRow + 6, 1).Value = "Absents";
                            worksheet.Cell(summaryStartRow + 7, 1).Value = "Late Coming";
                            worksheet.Cell(summaryStartRow + 8, 1).Value = "Early Going";
                            worksheet.Cell(summaryStartRow + 9, 1).Value = "Half Day";
                            worksheet.Cell(summaryStartRow + 10, 1).Value = "Missing_Time_In";
                            worksheet.Cell(summaryStartRow + 11, 1).Value = "Missing_Time_Out";

                            worksheet.Cell(summaryStartRow, 2).Value = resultSet.Rows[0]["Days_In_Month"].ToString();
                            worksheet.Cell(summaryStartRow + 1, 2).Value = resultSet.AsEnumerable().Count(row => row["Present"].ToString() == "1");
                            worksheet.Cell(summaryStartRow + 2, 2).Value = resultSet.AsEnumerable().Count(row => row["Is_Sunday"].ToString() == "1");
                            worksheet.Cell(summaryStartRow + 3, 2).Value = "0"; // Placeholder for Holidays
                            worksheet.Cell(summaryStartRow + 4, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["ExtraHrsInHours"]));
                            worksheet.Cell(summaryStartRow + 5, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["ExtraHrsInHours"]));
                            worksheet.Cell(summaryStartRow + 6, 2).Value = resultSet.AsEnumerable().Count(row => row["Absent"].ToString() == "1");
                            worksheet.Cell(summaryStartRow + 7, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Late_comming"]));
                            worksheet.Cell(summaryStartRow + 8, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Early_Go"]));
                            worksheet.Cell(summaryStartRow + 9, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Half_day"]));
                            worksheet.Cell(summaryStartRow + 10, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Missing_timeIn"]));
                            worksheet.Cell(summaryStartRow + 11, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Missing_TimeOut"]));

                            worksheet.Range(summaryStartRow, 1, summaryStartRow + 11, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            worksheet.Columns().AdjustToContents();
                            string tempFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".xlsx");

                            // 👉 Export with Temp File
                            //string tempFile = Path.GetTempFileName();
                            try
                            {
                                workbook.SaveAs(tempFile);

                                Response.ClearHeaders();
                                Response.ClearContent();
                                Response.Clear();
                                Response.AddHeader("content-disposition", $"attachment; filename={fileName}");
                                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                Response.WriteFile(tempFile);
                                Response.Flush();
                                Response.SuppressContent = true;
                                Context.ApplicationInstance.CompleteRequest();
                            }
                            finally { try { File.Delete(tempFile); } catch { } }
                        }
                    }
                    else if (!rowEmp.Visible && ddlEmployeeType.SelectedValue == "1")
                    {
                        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                        using (var package = new OfficeOpenXml.ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("AttendanceReport");
                            worksheet.Cells["A1"].LoadFromDataTable(resultSet, true);

                            // Format header
                            var headerRange = worksheet.Cells[1, 1, 1, resultSet.Columns.Count];
                            headerRange.Style.Font.Bold = true;
                            headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gold);
                            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                            if (resultSet1 != null && resultSet1.Rows.Count > 0)
                            {
                                var summarySheet = package.Workbook.Worksheets.Add("Summary");
                                int summaryStartRow = 1;
                                string[] headers = {
                "ID","Name","CNIC","Cell_No","Zone","Department","Sub Department",
                "Location","Shift Timing","Shift Hours","Joining Date","Month Days","Work Days",
                "Sundays (S)","Present Days","Absents","Total Actual Extra Hours","Late Coming (LC)",
                "Early Going (EG)","Half Day (HD)","Missing Time-In","Missing Time-Out"
            };

                                for (int i = 0; i < headers.Length; i++)
                                    summarySheet.Cells[summaryStartRow, i + 1].Value = headers[i];

                                summaryStartRow++;

                                var groupedData = resultSet1.AsEnumerable()
                                    .GroupBy(row => row["ID"].ToString())
                                    .Select(group => new
                                    {
                                        ID = group.Key,
                                        Name = group.First()["Name"],
                                        CNIC = group.First()["CNIC"],
                                        CellNo = group.First()["Cell_No"],
                                        Zone = group.First()["Zone"],
                                        Department = group.First()["Department"],
                                        SubDepartment = group.First()["SubDepartment"],
                                        Location = group.First()["Location"],
                                        ShiftTiming = group.First()["Shift_Timing"],
                                        ShiftHours = group.First()["Shift_Hours"],
                                        JoiningDate = group.First()["Joining_Date"],
                                        DaysInMonth = group.First()["Days_In_Month"],
                                        WorkDays = group.Count(row => row["Present"].ToString() == "1"),
                                        Sundays = group.Count(row => row["Is_Sunday"].ToString() == "1"),
                                        PresentDays = group.Count(row => row["Present"].ToString() == "1"),
                                        Absents = group.Count(row => row["Absent"].ToString() == "1"),
                                        ExtraHours = group.Sum(row => Convert.ToDouble(row["ExtraHrsInHours"])),
                                        LateComing = group.Sum(row => Convert.ToDouble(row["Late_comming"])),
                                        EarlyGoing = group.Sum(row => Convert.ToDouble(row["Early_Go"])),
                                        HalfDay = group.Sum(row => Convert.ToDouble(row["Half_day"])),
                                        MissingTimeIn = group.Sum(row => Convert.ToDouble(row["Missing_timeIn"])),
                                        MissingTimeOut = group.Sum(row => Convert.ToDouble(row["Missing_TimeOut"]))
                                    });

                                foreach (var item in groupedData)
                                {
                                    summarySheet.Cells[summaryStartRow, 1].Value = item.ID;
                                    summarySheet.Cells[summaryStartRow, 2].Value = item.Name;
                                    summarySheet.Cells[summaryStartRow, 3].Value = item.CNIC;
                                    summarySheet.Cells[summaryStartRow, 4].Value = item.CellNo;
                                    summarySheet.Cells[summaryStartRow, 5].Value = item.Zone;
                                    summarySheet.Cells[summaryStartRow, 6].Value = item.Department;
                                    summarySheet.Cells[summaryStartRow, 7].Value = item.SubDepartment;
                                    summarySheet.Cells[summaryStartRow, 8].Value = item.Location;
                                    summarySheet.Cells[summaryStartRow, 9].Value = item.ShiftTiming;
                                    summarySheet.Cells[summaryStartRow, 10].Value = item.ShiftHours;
                                    summarySheet.Cells[summaryStartRow, 11].Value = item.JoiningDate;
                                    summarySheet.Cells[summaryStartRow, 12].Value = item.DaysInMonth;
                                    summarySheet.Cells[summaryStartRow, 13].Value = item.WorkDays;
                                    summarySheet.Cells[summaryStartRow, 14].Value = item.Sundays;
                                    summarySheet.Cells[summaryStartRow, 15].Value = item.PresentDays;
                                    summarySheet.Cells[summaryStartRow, 16].Value = item.Absents;
                                    summarySheet.Cells[summaryStartRow, 17].Value = item.ExtraHours;
                                    summarySheet.Cells[summaryStartRow, 18].Value = item.LateComing;
                                    summarySheet.Cells[summaryStartRow, 19].Value = item.EarlyGoing;
                                    summarySheet.Cells[summaryStartRow, 20].Value = item.HalfDay;
                                    summarySheet.Cells[summaryStartRow, 21].Value = item.MissingTimeIn;
                                    summarySheet.Cells[summaryStartRow, 22].Value = item.MissingTimeOut;
                                    summaryStartRow++;
                                }

                                summarySheet.Cells[1, 1, summaryStartRow - 1, headers.Length].AutoFitColumns();
                                var headerRange1 = summarySheet.Cells[1, 1, 1, headers.Length];
                                headerRange1.Style.Font.Bold = true;
                                headerRange1.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                headerRange1.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                                headerRange1.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                headerRange1.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                headerRange1.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                headerRange1.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                            }

                            // 👉 Export with Temp File
                            //string tempFile = Path.GetTempFileName();
                            string tempFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".xlsx");

                            try
                            {
                                package.SaveAs(new FileInfo(tempFile));

                                Response.ClearHeaders();
                                Response.ClearContent();
                                Response.Clear();
                                Response.AddHeader("content-disposition", "attachment; filename=Attendance.xlsx");
                                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                Response.WriteFile(tempFile);
                                Response.Flush();
                                Response.SuppressContent = true;
                                Context.ApplicationInstance.CompleteRequest();
                            }
                            finally { try { File.Delete(tempFile); } catch { } }
                        }
                    }


                    //if (rowEmp.Visible && ddlExport.SelectedValue == "1" && ddlEmployeeType.SelectedValue == "1")
                    //{
                    //    string fileName = $"AttendanceReport_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                    //    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                    //    using (var workbook = new XLWorkbook())
                    //    {
                    //        var worksheet = workbook.Worksheets.Add("Attendance Report");

                    //        // Add Employee Details Table
                    //        worksheet.Cell("A1").Value = "Employee Attendance Details";
                    //        worksheet.Range("A1:G1").Merge().Style.Font.Bold = true;
                    //        worksheet.Range("A1:G1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    //        worksheet.Cell("A2").Value = "Employee Name";
                    //        worksheet.Cell("B2").Value = resultSet.Rows[0]["NAME"].ToString();
                    //        worksheet.Cell("A3").Value = "Employee Code";
                    //        worksheet.Cell("B3").Value = resultSet.Rows[0]["ID"].ToString();
                    //        worksheet.Cell("A4").Value = "Zone";
                    //        worksheet.Cell("B4").Value = resultSet.Rows[0]["Zone"].ToString();
                    //        worksheet.Cell("A5").Value = "Department";
                    //        worksheet.Cell("B5").Value = resultSet.Rows[0]["Department"].ToString();
                    //        worksheet.Cell("A6").Value = "Sub-Department";
                    //        worksheet.Cell("B6").Value = resultSet.Rows[0]["SubDepartment"].ToString();
                    //        worksheet.Cell("A7").Value = "City";
                    //        worksheet.Cell("B7").Value = resultSet.Rows[0]["Location"].ToString();
                    //        worksheet.Cell("A8").Value = "Appointment Date";
                    //        worksheet.Cell("B8").Value = Convert.ToDateTime(resultSet.Rows[0]["Joining_Date"]).ToString("dd/MM/yyyy");
                    //        worksheet.Cell("A9").Value = "Shift";
                    //        worksheet.Cell("B9").Value = resultSet.Rows[0]["Shift_Timing"].ToString();

                    //        worksheet.Range("A2:B9").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    //        // Add Attendance Data Table
                    //        int startRow = 12;
                    //        worksheet.Cell(startRow, 1).Value = "SNo";
                    //        worksheet.Cell(startRow, 2).Value = "Date";
                    //        worksheet.Cell(startRow, 3).Value = "Time In";
                    //        worksheet.Cell(startRow, 4).Value = "Time Out";

                    //        worksheet.Range(startRow, 1, startRow, 4).Style.Font.Bold = true;
                    //        worksheet.Range(startRow, 1, startRow, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    //        int dataRow = startRow + 1;
                    //        int sno = 1;

                    //        foreach (DataRow dr in resultSet.Rows)
                    //        {
                    //            worksheet.Cell(dataRow, 1).Value = sno++;
                    //            worksheet.Cell(dataRow, 2).Value = string.IsNullOrEmpty(dr["Date"].ToString())
                    //                ? "Off"
                    //                : Convert.ToDateTime(dr["Date"]).ToString("dd/MM/yyyy");
                    //            worksheet.Cell(dataRow, 3).Value = string.IsNullOrEmpty(dr["Time_In"].ToString())
                    //                ? "Off"
                    //                : dr["Time_In"].ToString();
                    //            worksheet.Cell(dataRow, 4).Value = string.IsNullOrEmpty(dr["Time_Out"].ToString())
                    //                ? "Off"
                    //                : dr["Time_Out"].ToString();

                    //            worksheet.Range(dataRow, 1, dataRow, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    //            dataRow++;
                    //        }

                    //        // Format numeric columns explicitly
                    //        worksheet.Column(3).Style.NumberFormat.SetFormat("hh:mm");
                    //        worksheet.Column(4).Style.NumberFormat.SetFormat("hh:mm");

                    //        // Add Summary Table
                    //        int summaryStartRow = dataRow + 3;
                    //        worksheet.Cell(summaryStartRow, 1).Value = "Month Days";
                    //        worksheet.Cell(summaryStartRow + 1, 1).Value = "Work Days";
                    //        worksheet.Cell(summaryStartRow + 2, 1).Value = "Sundays (S)";
                    //        worksheet.Cell(summaryStartRow + 3, 1).Value = "Holidays (H)";
                    //        worksheet.Cell(summaryStartRow + 4, 1).Value = "Total Actual Extra Hours";
                    //        worksheet.Cell(summaryStartRow + 5, 1).Value = "Extra Hours (As per Policy)";
                    //        worksheet.Cell(summaryStartRow + 6, 1).Value = "Absents (A)";
                    //        worksheet.Cell(summaryStartRow + 7, 1).Value = "Late Coming (LC)";
                    //        worksheet.Cell(summaryStartRow + 8, 1).Value = "Early Going (EG)";
                    //        worksheet.Cell(summaryStartRow + 9, 1).Value = "Half Day (HD)";
                    //        worksheet.Cell(summaryStartRow + 10, 1).Value = "Missing Time-In";
                    //        worksheet.Cell(summaryStartRow + 11, 1).Value = "Missing Time-Out";

                    //        worksheet.Cell(summaryStartRow, 2).Value = resultSet.Rows[0]["Days_In_Month"].ToString();
                    //        worksheet.Cell(summaryStartRow + 1, 2).Value = resultSet.AsEnumerable().Count(row => row["Present"].ToString() == "1");
                    //        worksheet.Cell(summaryStartRow + 2, 2).Value = resultSet.AsEnumerable().Count(row => row["Is_Sunday"].ToString() == "1");
                    //        worksheet.Cell(summaryStartRow + 3, 2).Value = "0"; // Placeholder for Holidays
                    //        worksheet.Cell(summaryStartRow + 4, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["ExtraHrsInHours"]));
                    //        worksheet.Cell(summaryStartRow + 5, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["ExtraHrsInHours"]));
                    //        worksheet.Cell(summaryStartRow + 6, 2).Value = resultSet.AsEnumerable().Count(row => row["Absent"].ToString() == "1");
                    //        worksheet.Cell(summaryStartRow + 7, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Late_comming"]));
                    //        worksheet.Cell(summaryStartRow + 8, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Early_Go"]));
                    //        worksheet.Cell(summaryStartRow + 9, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Half_day"]));
                    //        worksheet.Cell(summaryStartRow + 10, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Missing_timeIn"]));
                    //        worksheet.Cell(summaryStartRow + 11, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Missing_TimeOut"]));

                    //        worksheet.Range(summaryStartRow, 1, summaryStartRow + 11, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    //        // Auto-fit columns
                    //        worksheet.Columns().AdjustToContents();

                    //        // Save workbook to response
                    //        using (var stream = new MemoryStream())
                    //        {
                    //            workbook.SaveAs(stream);
                    //            stream.Seek(0, SeekOrigin.Begin);

                    //            Response.Clear();
                    //            Response.Buffer = true;
                    //            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //            Response.AddHeader("Content-Disposition", $"attachment; filename={fileName}");
                    //            Response.BinaryWrite(stream.ToArray());
                    //            Response.Flush();
                    //            Response.End();
                    //        }
                    //    }
                    //}





                    // Exporting to Excel format
                    //if (rowEmp.Visible && ddlExport.SelectedValue == "1")
                    //{
                    //    using (var workbook = new ClosedXML.Excel.XLWorkbook())
                    //    {
                    //        var worksheet = workbook.Worksheets.Add("Attendance Report");

                    //        // Employee Details Table
                    //        worksheet.Cell("A1").Value = "Employee Attendance Details";
                    //        worksheet.Range("A1:G1").Merge().Style
                    //            .Font.SetBold()
                    //            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    //        worksheet.Cell("A2").Value = "Employee Name";
                    //        worksheet.Cell("B2").Value = resultSet.Rows[0]["NAME"].ToString();
                    //        worksheet.Cell("A3").Value = "Employee Code";
                    //        worksheet.Cell("B3").Value = resultSet.Rows[0]["ID"].ToString();
                    //        worksheet.Cell("A4").Value = "Zone";
                    //        worksheet.Cell("B4").Value = resultSet.Rows[0]["Zone"].ToString();
                    //        worksheet.Cell("A5").Value = "Department";
                    //        worksheet.Cell("B5").Value = resultSet.Rows[0]["Department"].ToString();
                    //        worksheet.Cell("A6").Value = "Sub-Department";
                    //        worksheet.Cell("B6").Value = resultSet.Rows[0]["SubDepartment"].ToString();
                    //        worksheet.Cell("A7").Value = "City";
                    //        worksheet.Cell("B7").Value = resultSet.Rows[0]["Location"].ToString();
                    //        worksheet.Cell("A8").Value = "Appointment Date";
                    //        worksheet.Cell("B8").Value = resultSet.Rows[0]["Joining_Date"].ToString();
                    //        worksheet.Cell("A9").Value = "Shift";
                    //        worksheet.Cell("B9").Value = resultSet.Rows[0]["Shift_Timing"].ToString();

                    //        // Add border to the Employee Details Table
                    //        worksheet.Range("A2:B9").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    //        // Attendance Data Table Header
                    //        int startRow = 12;
                    //        worksheet.Cell(startRow, 1).Value = "SNo";
                    //        worksheet.Cell(startRow, 2).Value = "Date";
                    //        worksheet.Cell(startRow, 3).Value = "Time In";
                    //        worksheet.Cell(startRow, 4).Value = "Time Out";

                    //        // Style Attendance Data Table Header
                    //        var headerRange = worksheet.Range(startRow, 1, startRow, 4);
                    //        headerRange.Style.Font.SetBold()
                    //            .Fill.SetBackgroundColor(XLColor.LightGray)
                    //            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    //        headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    //        // Fill Attendance Data
                    //        int dataRow = startRow + 1;
                    //        int sno = 1;
                    //        foreach (DataRow dr in resultSet.Rows)
                    //        {
                    //            worksheet.Cell(dataRow, 1).Value = sno++;
                    //            worksheet.Cell(dataRow, 2).Value = string.IsNullOrEmpty(dr["Date"].ToString()) ? "Off" : Convert.ToDateTime(dr["Date"]).ToString("dd/MM/yyyy");
                    //            worksheet.Cell(dataRow, 3).Value = string.IsNullOrEmpty(dr["Time_In"].ToString()) ? "Off" : dr["Time_In"].ToString();
                    //            worksheet.Cell(dataRow, 4).Value = string.IsNullOrEmpty(dr["Time_Out"].ToString()) ? "Off" : dr["Time_Out"].ToString();

                    //            worksheet.Range(dataRow, 1, dataRow, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    //            dataRow++;
                    //        }

                    //        // Add Summary Table
                    //        int summaryStartRow = dataRow + 3;
                    //        worksheet.Cell(summaryStartRow, 1).Value = "Month Days";
                    //        worksheet.Cell(summaryStartRow + 1, 1).Value = "Work Days";
                    //        worksheet.Cell(summaryStartRow + 2, 1).Value = "Sundays (S)";
                    //        worksheet.Cell(summaryStartRow + 3, 1).Value = "Holidays (H)";
                    //        worksheet.Cell(summaryStartRow + 4, 1).Value = "Total Actual Extra Hours";
                    //        worksheet.Cell(summaryStartRow + 5, 1).Value = "Extra Hours (As per Policy)";
                    //        worksheet.Cell(summaryStartRow + 6, 1).Value = "Absents (A)";
                    //        worksheet.Cell(summaryStartRow + 7, 1).Value = "Late Coming (LC)";
                    //        worksheet.Cell(summaryStartRow + 8, 1).Value = "Early Going (EG)";
                    //        worksheet.Cell(summaryStartRow + 9, 1).Value = "Half Day (HD)";
                    //        worksheet.Cell(summaryStartRow + 10, 1).Value = "Missing Time-In";
                    //        worksheet.Cell(summaryStartRow + 11, 1).Value = "Missing Time-Out";

                    //        // Fill Summary Table
                    //        worksheet.Cell(summaryStartRow, 2).Value = resultSet.Rows[0]["Days_In_Month"].ToString();
                    //        worksheet.Cell(summaryStartRow + 1, 2).Value = resultSet.AsEnumerable().Count(row => row["Present"].ToString() == "1");
                    //        worksheet.Cell(summaryStartRow + 2, 2).Value = resultSet.AsEnumerable().Count(row => row["Is_Sunday"].ToString() == "1");
                    //        worksheet.Cell(summaryStartRow + 3, 2).Value = resultSet.AsEnumerable().Count(row => row["Is_Sunday"].ToString() == "1");
                    //        worksheet.Cell(summaryStartRow + 4, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["ExtraHrsInHours"]));
                    //        worksheet.Cell(summaryStartRow + 5, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["ExtraHrsInHours"]));
                    //        worksheet.Cell(summaryStartRow + 6, 2).Value = resultSet.AsEnumerable().Count(row => row["Absent"].ToString() == "1");
                    //        worksheet.Cell(summaryStartRow + 7, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Late_comming"]));
                    //        worksheet.Cell(summaryStartRow + 8, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Early_Go"]));
                    //        worksheet.Cell(summaryStartRow + 9, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Half_day"]));
                    //        worksheet.Cell(summaryStartRow + 10, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Missing_timeIn"]));
                    //        worksheet.Cell(summaryStartRow + 11, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Missing_TimeOut"]));

                    //        // Style Summary Table
                    //        worksheet.Range(summaryStartRow, 1, summaryStartRow + 11, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    //        worksheet.Range(summaryStartRow, 1, summaryStartRow + 11, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    //        // Auto-fit all columns
                    //        worksheet.Columns().AdjustToContents();

                    //        // Return the file for download
                    //        using (var memoryStream = new MemoryStream())
                    //        {
                    //            workbook.SaveAs(memoryStream);
                    //            memoryStream.Position = 0;
                    //            Response.Clear();
                    //            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //            Response.AddHeader("Content-Disposition", "attachment; filename=AttendanceReport.xlsx");
                    //            Response.BinaryWrite(memoryStream.ToArray());
                    //            Response.Flush();
                    //            Response.End();
                    //        }
                    //    }
                    //}



                    //                else if (rowEmp.Visible == false && ddlEmployeeType.SelectedValue == "1")
                    //                {
                    //                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    //                    using (var package = new OfficeOpenXml.ExcelPackage())
                    //                    {
                    //                        // Create worksheet for the main data
                    //                        var worksheet = package.Workbook.Worksheets.Add("Attendance Report");
                    //                        worksheet.Cells["A1"].LoadFromDataTable(resultSet, true);

                    //                        // Format header
                    //                        var headerRange = worksheet.Cells[1, 1, 1, resultSet.Columns.Count];
                    //                        headerRange.Style.Font.Bold = true;
                    //                        headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    //                        headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gold);
                    //                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    //                        if (resultSet1 != null && resultSet1.Rows.Count > 0)
                    //                        {
                    //                            // Create a second worksheet for the summary
                    //                            var summarySheet = package.Workbook.Worksheets.Add("Summary");
                    //                            int summaryStartRow = 1;

                    //                            // Summary headers
                    //                            string[] headers = {
                    //    "ID", "Name", "CNIC", "Cell_No", "Zone", "Department",
                    //    "Sub Department", "Location", "Shift Timing", "Shift Hours",
                    //    "Joining Date", "Month Days", "Work Days", "Sundays (S)", "Present Days", "Absents", "Total Actual Extra Hours",
                    //    "Late Coming (LC)", "Early Going (EG)", "Half Day (HD)",
                    //    "Missing Time-In", "Missing Time-Out"
                    //};

                    //                            for (int i = 0; i < headers.Length; i++)
                    //                            {
                    //                                summarySheet.Cells[summaryStartRow, i + 1].Value = headers[i];
                    //                            }

                    //                            summaryStartRow++; // Move to data rows

                    //                            // Group data by ID
                    //                            var groupedData = resultSet1.AsEnumerable()
                    //                                .GroupBy(row => row["ID"].ToString()) // Group by ID column
                    //                                .Select(group => new
                    //                                {
                    //                                    ID = group.Key,
                    //                                    Name = group.First()["Name"],
                    //                                    CNIC = group.First()["CNIC"],
                    //                                    CellNo = group.First()["Cell_No"],
                    //                                    Zone = group.First()["Zone"],
                    //                                    Department = group.First()["Department"],
                    //                                    SubDepartment = group.First()["SubDepartment"],
                    //                                    Location = group.First()["Location"],
                    //                                    ShiftTiming = group.First()["Shift_Timing"],
                    //                                    ShiftHours = group.First()["Shift_Hours"],
                    //                                    JoiningDate = group.First()["Joining_Date"],
                    //                                    DaysInMonth = group.First()["Days_In_Month"],
                    //                                    WorkDays = group.Count(row => row["Present"].ToString() == "1"),
                    //                                    Sundays = group.Count(row => row["Is_Sunday"].ToString() == "1"),
                    //                                    // Holidays = "",
                    //                                    //group.Count(row => row["Is_Holiday"].ToString() == "1"),
                    //                                    PresentDays = group.Count(row => row["Present"].ToString() == "1"),
                    //                                    Absents = group.Count(row => row["Absent"].ToString() == "1"),
                    //                                    ExtraHours = group.Sum(row => Convert.ToDouble(row["ExtraHrsInHours"])),
                    //                                    LateComing = group.Sum(row => Convert.ToDouble(row["Late_comming"])),
                    //                                    EarlyGoing = group.Sum(row => Convert.ToDouble(row["Early_Go"])),
                    //                                    HalfDay = group.Sum(row => Convert.ToDouble(row["Half_day"])),
                    //                                    MissingTimeIn = group.Sum(row => Convert.ToDouble(row["Missing_timeIn"])),
                    //                                    MissingTimeOut = group.Sum(row => Convert.ToDouble(row["Missing_TimeOut"]))
                    //                                }); ;

                    //                            // Populate the summary sheet
                    //                            foreach (var item in groupedData)
                    //                            {
                    //                                summarySheet.Cells[summaryStartRow, 1].Value = item.ID;
                    //                                summarySheet.Cells[summaryStartRow, 2].Value = item.Name;
                    //                                summarySheet.Cells[summaryStartRow, 3].Value = item.CNIC;
                    //                                summarySheet.Cells[summaryStartRow, 4].Value = item.CellNo;
                    //                                summarySheet.Cells[summaryStartRow, 5].Value = item.Zone;
                    //                                summarySheet.Cells[summaryStartRow, 6].Value = item.Department;
                    //                                summarySheet.Cells[summaryStartRow, 7].Value = item.SubDepartment;
                    //                                summarySheet.Cells[summaryStartRow, 8].Value = item.Location;
                    //                                summarySheet.Cells[summaryStartRow, 9].Value = item.ShiftTiming;
                    //                                summarySheet.Cells[summaryStartRow, 10].Value = item.ShiftHours;
                    //                                summarySheet.Cells[summaryStartRow, 11].Value = item.JoiningDate;
                    //                                summarySheet.Cells[summaryStartRow, 12].Value = item.DaysInMonth;
                    //                                summarySheet.Cells[summaryStartRow, 13].Value = item.WorkDays;
                    //                                summarySheet.Cells[summaryStartRow, 14].Value = item.Sundays;
                    //                                // summarySheet.Cells[summaryStartRow, 15].Value = item.Holidays;
                    //                                summarySheet.Cells[summaryStartRow, 15].Value = item.PresentDays;
                    //                                summarySheet.Cells[summaryStartRow, 16].Value = item.Absents;
                    //                                summarySheet.Cells[summaryStartRow, 17].Value = item.ExtraHours;
                    //                                summarySheet.Cells[summaryStartRow, 18].Value = item.LateComing;
                    //                                summarySheet.Cells[summaryStartRow, 19].Value = item.EarlyGoing;
                    //                                summarySheet.Cells[summaryStartRow, 20].Value = item.HalfDay;
                    //                                summarySheet.Cells[summaryStartRow, 21].Value = item.MissingTimeIn;
                    //                                summarySheet.Cells[summaryStartRow, 22].Value = item.MissingTimeOut;

                    //                                summaryStartRow++; // Move to the next row
                    //                            }

                    //                            // Apply formatting
                    //                            summarySheet.Cells[1, 1, summaryStartRow - 1, headers.Length].AutoFitColumns();
                    //                            var headerRange1 = summarySheet.Cells[1, 1, 1, headers.Length];
                    //                            headerRange1.Style.Font.Bold = true;
                    //                            headerRange1.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    //                            headerRange1.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    //                            headerRange1.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    //                            headerRange1.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    //                            headerRange1.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    //                            headerRange1.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;



                    //                        }
                    //                        using (var stream = new MemoryStream())
                    //                        {
                    //                            package.SaveAs(stream);
                    //                            stream.Seek(0, SeekOrigin.Begin);

                    //                            Response.Clear();
                    //                            Response.Buffer = true;
                    //                            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    //                            Response.AddHeader("Content-Disposition", "attachment; filename=Attendance.xlsx");
                    //                            Response.BinaryWrite(stream.ToArray());
                    //                            //Response.Flush();
                    //                            //Response.End();
                    //                        }




                    //                        // Prepare response for download





                    //                    }
                    //                }
                    else
                    {
                        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                        using (var package = new OfficeOpenXml.ExcelPackage())
                        {
                            var worksheet = package.Workbook.Worksheets.Add("Attendance Report");
                            worksheet.Cells["A1"].LoadFromDataTable(resultSet, true);

                            // Create temp file path
                            string tempFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".xlsx");

                            try
                            {
                                // Save package to temp file
                                package.SaveAs(new FileInfo(tempFile));

                                // Clear response and set headers
                                Response.ClearHeaders();
                                Response.ClearContent();
                                Response.Clear();
                                Response.AddHeader("content-disposition", "attachment; filename=AttendanceReport.xlsx");
                                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                                // Write the file to response
                                Response.WriteFile(tempFile);
                                Response.Flush();

                                // Prevent further response processing
                                Response.SuppressContent = true;
                                Context.ApplicationInstance.CompleteRequest();
                            }
                            finally
                            {
                                // Delete temp file after serving
                                try { File.Delete(tempFile); } catch { }
                            }
                        }
                    }

                }



            }
        }
        catch (Exception ex)
        {
            // Handle exceptions
            Response.Write("Error: " + ex.Message);
        }
    }

    // Commented By Hammad
    //protected void btnsave_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        int pdept = 0;
    //        int subdept = 0;
    //        string criteria = "''";

    //        pdept = string.IsNullOrEmpty(ddlPDept.SelectedValue) ? 0 : Convert.ToInt32(ddlPDept.SelectedValue);
    //        subdept = string.IsNullOrEmpty(ddlDepartments.SelectedValue) ? 0 : Convert.ToInt32(ddlDepartments.SelectedValue);

    //        using (var con = DAL.GetConnection())
    //        {
    //            string sqlQuery = string.Empty;
    //            string sqlQuery1 = string.Empty;
    //            DataTable resultSet1 = new DataTable();
    //            if (ddlEmployeeType.SelectedValue == "1")
    //            {
    //                if (rowEmp.Visible && ddlExport.SelectedValue == "1")
    //                {
    //                    // Call the AttNew procedure with the necessary parameters
    //                    //sqlQuery = @"Call AttNew('', '', 0, 0, '" + txtEmployeeCode.Text + "', '" + _FromDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', '" + _ToDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', " + ddlViaProcedure.SelectedValue + ", '" + StateHelper.userid + "')";
    //                    sqlQuery = @" Call AttNew('', '', 0, 0, '00000000044643', '09/01/2025', '09/30/2025', 0, '163')";

    //                }
    //                else if (rowEmp.Visible == false)
    //                {
    //                    sqlQuery = @"Call attendanceRecord('" + ddlZone.SelectedValue + "', '" + ddlCity.SelectedValue + "', " + pdept + ", " + subdept + ", '" + txtEmployeeCode.Text + "', '" + _FromDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', '" + _ToDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', " + ddlViaProcedure.SelectedValue + ", '" + StateHelper.userid + "')";
    //                    sqlQuery1 = @"Call AttNew('" + ddlZone.SelectedValue + "', '" + ddlCity.SelectedValue + "', " + pdept + ", " + subdept + ", '" + txtEmployeeCode.Text + "', '" + _FromDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', '" + _ToDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "', " + ddlViaProcedure.SelectedValue + ", '" + StateHelper.userid + "')";
    //                }

    //            }
    //            else
    //            {
    //                sqlQuery = @"SELECT DISTINCT 
    //                        rz.`FullName` AS Zone, c.`FullName` AS City,
    //                        p.`EMP_NO`, p.`NAME`,
    //                        pd.`PDName` AS Department,
    //                        d.`FullName` AS sub_Dept
    //                        FROM lcs_hr.`hr_employeepersonaldetail` p
    //                        INNER JOIN `lcs_hr`.`hr_city` c ON c.`Code` = p.`P_CITY_CODE` 
    //                        INNER JOIN lcs_hr.`hr_regionalzones` rz ON rz.`Code` = c.`RZoneCode`
    //                        INNER JOIN lcs_hr.hr_employeedepartmentdetails ed ON p.EMP_NO = ed.Emp_No AND ed.ToDate IS NULL
    //                        INNER JOIN lcs_hr.`hr_subdepartment` d ON ed.DeptCode = d.`SDID`
    //                        INNER JOIN lcs_hr.`hr_parentdepartment` pd ON pd.`PDID` = d.`ParentID`
    //                        WHERE  p.`LEFT_DATE` IS NULL ";

    //                // Filter conditions based on selections
    //                if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
    //                {
    //                    sqlQuery += " AND rz.`Code` = '" + ddlZone.SelectedValue + "' ";
    //                }

    //                if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
    //                {
    //                    sqlQuery += " AND c.`Code` = '" + ddlCity.SelectedValue.Trim() + "'";
    //                }
    //                else
    //                {
    //                    sqlQuery += " AND c.`Code` IN (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
    //                }

    //                if (!string.IsNullOrEmpty(ddlDivision.SelectedValue) && ddlDivision.SelectedValue != "0")
    //                {
    //                    sqlQuery += " AND pd.`BUID` = " + ddlDivision.SelectedValue + " ";
    //                }

    //                if (!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue != "0")
    //                {
    //                    sqlQuery += " AND pd.`PDID` = " + ddlPDept.SelectedValue + " ";
    //                }

    //                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
    //                {
    //                    if (ddlDepartments.SelectedValue.Trim() != "0")
    //                    {
    //                        sqlQuery += " AND d.`sdid` = '" + ddlDepartments.SelectedValue.Trim() + "' ";
    //                    }
    //                }

    //                if (rowEmp.Visible)
    //                {
    //                    if (!string.IsNullOrEmpty(txtEmployeeCode.Text))
    //                    {
    //                        sqlQuery += " AND p.`EMP_NO` = '" + txtEmployeeCode.Text + "' ";
    //                    }
    //                }

    //                sqlQuery += " AND NOT EXISTS (SELECT * FROM `hr_mobileappattendence` ma WHERE ma.`EmpNo` = p.`EMP_NO`); ";
    //            }

    //            // Execute the query and fetch results
    //            DataTable resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
    //            if (rowEmp.Visible == false && ddlEmployeeType.SelectedValue == "1")
    //            {
    //                resultSet1 = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery1);
    //            }
    //            else if (ddlEmployeeType.SelectedValue == "2")
    //            {
    //                resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
    //            }
    //            if (resultSet != null && resultSet.Rows.Count > 0)
    //            {
    //                if (ddlEmployeeType.SelectedValue == "1")
    //                {
    //                    resultSet.Columns.Add("MarkAttendanceCount", typeof(System.Int32));
    //                    resultSet.Columns.Add("UnMarkAttendanceCount", typeof(System.Int32));

    //                    // Logic to count marked and unmarked attendance
    //                    for (int i = 0; i < resultSet.Rows.Count; i++)
    //                    {
    //                        int markedAttendanceCount = 0;
    //                        int UnmarkedAttendanceCount = 0;
    //                        for (int j = 5; j < resultSet.Columns.Count - 2; j++)
    //                        {
    //                            if (resultSet.Rows[i][j].ToString() != "|")
    //                            {
    //                                markedAttendanceCount++;
    //                            }
    //                            else
    //                            {
    //                                UnmarkedAttendanceCount++;
    //                            }
    //                        }
    //                        resultSet.Rows[i]["MarkAttendanceCount"] = markedAttendanceCount;
    //                        resultSet.Rows[i]["UnMarkAttendanceCount"] = UnmarkedAttendanceCount;
    //                    }

    //                    resultSet.AcceptChanges();
    //                }





    //                //Anas comment
    //                if (rowEmp.Visible && ddlExport.SelectedValue == "1" && ddlEmployeeType.SelectedValue == "1")
    //                {
    //                    string fileName = "Attendance.xlsx";
    //                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    //                    using (var workbook = new XLWorkbook())
    //                    {
    //                        var worksheet = workbook.Worksheets.Add("AttendanceReport");

    //                        // 👉 Employee Details
    //                        worksheet.Cell("A1").Value = "Employee_Attendance_Details";
    //                        worksheet.Range("A1:G1").Merge().Style.Font.Bold = true;
    //                        worksheet.Range("A1:G1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

    //                        worksheet.Cell("A2").Value = "Employee_Name";
    //                        worksheet.Cell("B2").Value = resultSet.Rows[0]["NAME"].ToString();
    //                        worksheet.Cell("A3").Value = "Employee_Code";
    //                        worksheet.Cell("B3").Value = resultSet.Rows[0]["ID"].ToString();
    //                        worksheet.Cell("A4").Value = "Zone";
    //                        worksheet.Cell("B4").Value = resultSet.Rows[0]["Zone"].ToString();
    //                        worksheet.Cell("A5").Value = "Department";
    //                        worksheet.Cell("B5").Value = resultSet.Rows[0]["Department"].ToString();
    //                        worksheet.Cell("A6").Value = "Sub_Department";
    //                        worksheet.Cell("B6").Value = resultSet.Rows[0]["SubDepartment"].ToString();
    //                        worksheet.Cell("A7").Value = "City";
    //                        worksheet.Cell("B7").Value = resultSet.Rows[0]["Location"].ToString();
    //                        worksheet.Cell("A8").Value = "Appointment_Date";
    //                        worksheet.Cell("B8").Value = Convert.ToDateTime(resultSet.Rows[0]["Joining_Date"]).ToString("dd/MM/yyyy");
    //                        worksheet.Cell("A9").Value = "Shift";
    //                        worksheet.Cell("B9").Value = resultSet.Rows[0]["Shift_Timing"].ToString();
    //                        worksheet.Range("A2:B9").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

    //                        // 👉 Attendance Data Table
    //                        int startRow = 12;
    //                        worksheet.Cell(startRow, 1).Value = "SNo";
    //                        worksheet.Cell(startRow, 2).Value = "Date";
    //                        worksheet.Cell(startRow, 3).Value = "Time_In";
    //                        worksheet.Cell(startRow, 4).Value = "Time_Out";
    //                        worksheet.Range(startRow, 1, startRow, 4).Style.Font.Bold = true;
    //                        worksheet.Range(startRow, 1, startRow, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

    //                        int dataRow = startRow + 1;
    //                        int sno = 1;
    //                        foreach (DataRow dr in resultSet.Rows)
    //                        {
    //                            worksheet.Cell(dataRow, 1).Value = sno++;
    //                            worksheet.Cell(dataRow, 2).Value = string.IsNullOrEmpty(dr["Date"].ToString())
    //                                ? "Off"
    //                                : Convert.ToDateTime(dr["Date"]).ToString("dd/MM/yyyy");
    //                            worksheet.Cell(dataRow, 3).Value = string.IsNullOrEmpty(dr["Time_In"].ToString())
    //                                ? "Off"
    //                                : dr["Time_In"].ToString();
    //                            worksheet.Cell(dataRow, 4).Value = string.IsNullOrEmpty(dr["Time_Out"].ToString())
    //                                ? "Off"
    //                                : dr["Time_Out"].ToString();

    //                            worksheet.Range(dataRow, 1, dataRow, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
    //                            dataRow++;
    //                        }

    //                        worksheet.Column(3).Style.NumberFormat.SetFormat("hh:mm");
    //                        worksheet.Column(4).Style.NumberFormat.SetFormat("hh:mm");

    //                        // 👉 Summary Table
    //                        int summaryStartRow = dataRow + 3;
    //                        worksheet.Cell(summaryStartRow, 1).Value = "Month_Days";
    //                        worksheet.Cell(summaryStartRow + 1, 1).Value = "Work_Days";
    //                        worksheet.Cell(summaryStartRow + 2, 1).Value = "Sundays";
    //                        worksheet.Cell(summaryStartRow + 3, 1).Value = "Holidays";
    //                        worksheet.Cell(summaryStartRow + 4, 1).Value = "Total_Actual_Extra_Hours";
    //                        worksheet.Cell(summaryStartRow + 5, 1).Value = "Extra_Hours(As_per_Policy)";
    //                        worksheet.Cell(summaryStartRow + 6, 1).Value = "Absents";
    //                        worksheet.Cell(summaryStartRow + 7, 1).Value = "Late Coming";
    //                        worksheet.Cell(summaryStartRow + 8, 1).Value = "Early Going";
    //                        worksheet.Cell(summaryStartRow + 9, 1).Value = "Half Day";
    //                        worksheet.Cell(summaryStartRow + 10, 1).Value = "Missing_Time_In";
    //                        worksheet.Cell(summaryStartRow + 11, 1).Value = "Missing_Time_Out";

    //                        worksheet.Cell(summaryStartRow, 2).Value = resultSet.Rows[0]["Days_In_Month"].ToString();
    //                        worksheet.Cell(summaryStartRow + 1, 2).Value = resultSet.AsEnumerable().Count(row => row["Present"].ToString() == "1");
    //                        worksheet.Cell(summaryStartRow + 2, 2).Value = resultSet.AsEnumerable().Count(row => row["Is_Sunday"].ToString() == "1");
    //                        worksheet.Cell(summaryStartRow + 3, 2).Value = "0"; // Placeholder for Holidays
    //                        worksheet.Cell(summaryStartRow + 4, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["ExtraHrsInHours"]));
    //                        worksheet.Cell(summaryStartRow + 5, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["ExtraHrsInHours"]));
    //                        worksheet.Cell(summaryStartRow + 6, 2).Value = resultSet.AsEnumerable().Count(row => row["Absent"].ToString() == "1");
    //                        worksheet.Cell(summaryStartRow + 7, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Late_comming"]));
    //                        worksheet.Cell(summaryStartRow + 8, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Early_Go"]));
    //                        worksheet.Cell(summaryStartRow + 9, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Half_day"]));
    //                        worksheet.Cell(summaryStartRow + 10, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Missing_timeIn"]));
    //                        worksheet.Cell(summaryStartRow + 11, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Missing_TimeOut"]));

    //                        worksheet.Range(summaryStartRow, 1, summaryStartRow + 11, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
    //                        worksheet.Columns().AdjustToContents();
    //                        string tempFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".xlsx");

    //                        // 👉 Export with Temp File
    //                        //string tempFile = Path.GetTempFileName();
    //                        try
    //                        {
    //                            workbook.SaveAs(tempFile);

    //                            Response.ClearHeaders();
    //                            Response.ClearContent();
    //                            Response.Clear();
    //                            Response.AddHeader("content-disposition", $"attachment; filename={fileName}");
    //                            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    //                            Response.WriteFile(tempFile);
    //                            Response.Flush();
    //                            Response.SuppressContent = true;
    //                            Context.ApplicationInstance.CompleteRequest();
    //                        }
    //                        finally { try { File.Delete(tempFile); } catch { } }
    //                    }
    //                }


    //                //yaha tkk call hoo raha 
    //                else if (!rowEmp.Visible && ddlEmployeeType.SelectedValue == "1")
    //                {
    //                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    //                    using (var package = new OfficeOpenXml.ExcelPackage())
    //                    {
    //                        var worksheet = package.Workbook.Worksheets.Add("AttendanceReport");
    //                        worksheet.Cells["A1"].LoadFromDataTable(resultSet, true);

    //                        // Format header
    //                        var headerRange = worksheet.Cells[1, 1, 1, resultSet.Columns.Count];
    //                        headerRange.Style.Font.Bold = true;
    //                        headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
    //                        headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gold);
    //                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

    //                        if (resultSet1 != null && resultSet1.Rows.Count > 0)
    //                        {
    //                            var summarySheet = package.Workbook.Worksheets.Add("Summary");
    //                            int summaryStartRow = 1;
    //                            string[] headers = {
    //            "ID","Name","CNIC","Cell_No","Zone","Department","Sub Department",
    //            "Location","Shift Timing","Shift Hours","Joining Date","Month Days","Work Days",
    //            "Sundays (S)","Present Days","Absents","Total Actual Extra Hours","Late Coming (LC)",
    //            "Early Going (EG)","Half Day (HD)","Missing Time-In","Missing Time-Out"
    //        };

    //                            for (int i = 0; i < headers.Length; i++)
    //                                summarySheet.Cells[summaryStartRow, i + 1].Value = headers[i];

    //                            summaryStartRow++;

    //                            var groupedData = resultSet1.AsEnumerable()
    //                                .GroupBy(row => row["ID"].ToString())
    //                                .Select(group => new
    //                                {
    //                                    ID = group.Key,
    //                                    Name = group.First()["Name"],
    //                                    CNIC = group.First()["CNIC"],
    //                                    CellNo = group.First()["Cell_No"],
    //                                    Zone = group.First()["Zone"],
    //                                    Department = group.First()["Department"],
    //                                    SubDepartment = group.First()["SubDepartment"],
    //                                    Location = group.First()["Location"],
    //                                    ShiftTiming = group.First()["Shift_Timing"],
    //                                    ShiftHours = group.First()["Shift_Hours"],
    //                                    JoiningDate = group.First()["Joining_Date"],
    //                                    DaysInMonth = group.First()["Days_In_Month"],
    //                                    WorkDays = group.Count(row => row["Present"].ToString() == "1"),
    //                                    Sundays = group.Count(row => row["Is_Sunday"].ToString() == "1"),
    //                                    PresentDays = group.Count(row => row["Present"].ToString() == "1"),
    //                                    Absents = group.Count(row => row["Absent"].ToString() == "1"),
    //                                    ExtraHours = group.Sum(row => Convert.ToDouble(row["ExtraHrsInHours"])),
    //                                    LateComing = group.Sum(row => Convert.ToDouble(row["Late_comming"])),
    //                                    EarlyGoing = group.Sum(row => Convert.ToDouble(row["Early_Go"])),
    //                                    HalfDay = group.Sum(row => Convert.ToDouble(row["Half_day"])),
    //                                    MissingTimeIn = group.Sum(row => Convert.ToDouble(row["Missing_timeIn"])),
    //                                    MissingTimeOut = group.Sum(row => Convert.ToDouble(row["Missing_TimeOut"]))
    //                                });

    //                            foreach (var item in groupedData)
    //                            {
    //                                summarySheet.Cells[summaryStartRow, 1].Value = item.ID;
    //                                summarySheet.Cells[summaryStartRow, 2].Value = item.Name;
    //                                summarySheet.Cells[summaryStartRow, 3].Value = item.CNIC;
    //                                summarySheet.Cells[summaryStartRow, 4].Value = item.CellNo;
    //                                summarySheet.Cells[summaryStartRow, 5].Value = item.Zone;
    //                                summarySheet.Cells[summaryStartRow, 6].Value = item.Department;
    //                                summarySheet.Cells[summaryStartRow, 7].Value = item.SubDepartment;
    //                                summarySheet.Cells[summaryStartRow, 8].Value = item.Location;
    //                                summarySheet.Cells[summaryStartRow, 9].Value = item.ShiftTiming;
    //                                summarySheet.Cells[summaryStartRow, 10].Value = item.ShiftHours;
    //                                summarySheet.Cells[summaryStartRow, 11].Value = item.JoiningDate;
    //                                summarySheet.Cells[summaryStartRow, 12].Value = item.DaysInMonth;
    //                                summarySheet.Cells[summaryStartRow, 13].Value = item.WorkDays;
    //                                summarySheet.Cells[summaryStartRow, 14].Value = item.Sundays;
    //                                summarySheet.Cells[summaryStartRow, 15].Value = item.PresentDays;
    //                                summarySheet.Cells[summaryStartRow, 16].Value = item.Absents;
    //                                summarySheet.Cells[summaryStartRow, 17].Value = item.ExtraHours;
    //                                summarySheet.Cells[summaryStartRow, 18].Value = item.LateComing;
    //                                summarySheet.Cells[summaryStartRow, 19].Value = item.EarlyGoing;
    //                                summarySheet.Cells[summaryStartRow, 20].Value = item.HalfDay;
    //                                summarySheet.Cells[summaryStartRow, 21].Value = item.MissingTimeIn;
    //                                summarySheet.Cells[summaryStartRow, 22].Value = item.MissingTimeOut;
    //                                summaryStartRow++;
    //                            }

    //                            summarySheet.Cells[1, 1, summaryStartRow - 1, headers.Length].AutoFitColumns();
    //                            var headerRange1 = summarySheet.Cells[1, 1, 1, headers.Length];
    //                            headerRange1.Style.Font.Bold = true;
    //                            headerRange1.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
    //                            headerRange1.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
    //                            headerRange1.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
    //                            headerRange1.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
    //                            headerRange1.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
    //                            headerRange1.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
    //                        }

    //                        // 👉 Export with Temp File
    //                        //string tempFile = Path.GetTempFileName();
    //                        string tempFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".xlsx");

    //                        try
    //                        {
    //                            package.SaveAs(new FileInfo(tempFile));

    //                            Response.ClearHeaders();
    //                            Response.ClearContent();
    //                            Response.Clear();
    //                            Response.AddHeader("content-disposition", "attachment; filename=Attendance.xlsx");
    //                            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    //                            Response.WriteFile(tempFile);
    //                            Response.Flush();
    //                            Response.SuppressContent = true;
    //                            Context.ApplicationInstance.CompleteRequest();
    //                        }
    //                        finally { try { File.Delete(tempFile); } catch { } }
    //                    }
    //                }


    //                //if (rowEmp.Visible && ddlExport.SelectedValue == "1" && ddlEmployeeType.SelectedValue == "1")
    //                //{
    //                //    string fileName = $"AttendanceReport_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
    //                //    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    //                //    using (var workbook = new XLWorkbook())
    //                //    {
    //                //        var worksheet = workbook.Worksheets.Add("Attendance Report");

    //                //        // Add Employee Details Table
    //                //        worksheet.Cell("A1").Value = "Employee Attendance Details";
    //                //        worksheet.Range("A1:G1").Merge().Style.Font.Bold = true;
    //                //        worksheet.Range("A1:G1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

    //                //        worksheet.Cell("A2").Value = "Employee Name";
    //                //        worksheet.Cell("B2").Value = resultSet.Rows[0]["NAME"].ToString();
    //                //        worksheet.Cell("A3").Value = "Employee Code";
    //                //        worksheet.Cell("B3").Value = resultSet.Rows[0]["ID"].ToString();
    //                //        worksheet.Cell("A4").Value = "Zone";
    //                //        worksheet.Cell("B4").Value = resultSet.Rows[0]["Zone"].ToString();
    //                //        worksheet.Cell("A5").Value = "Department";
    //                //        worksheet.Cell("B5").Value = resultSet.Rows[0]["Department"].ToString();
    //                //        worksheet.Cell("A6").Value = "Sub-Department";
    //                //        worksheet.Cell("B6").Value = resultSet.Rows[0]["SubDepartment"].ToString();
    //                //        worksheet.Cell("A7").Value = "City";
    //                //        worksheet.Cell("B7").Value = resultSet.Rows[0]["Location"].ToString();
    //                //        worksheet.Cell("A8").Value = "Appointment Date";
    //                //        worksheet.Cell("B8").Value = Convert.ToDateTime(resultSet.Rows[0]["Joining_Date"]).ToString("dd/MM/yyyy");
    //                //        worksheet.Cell("A9").Value = "Shift";
    //                //        worksheet.Cell("B9").Value = resultSet.Rows[0]["Shift_Timing"].ToString();

    //                //        worksheet.Range("A2:B9").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

    //                //        // Add Attendance Data Table
    //                //        int startRow = 12;
    //                //        worksheet.Cell(startRow, 1).Value = "SNo";
    //                //        worksheet.Cell(startRow, 2).Value = "Date";
    //                //        worksheet.Cell(startRow, 3).Value = "Time In";
    //                //        worksheet.Cell(startRow, 4).Value = "Time Out";

    //                //        worksheet.Range(startRow, 1, startRow, 4).Style.Font.Bold = true;
    //                //        worksheet.Range(startRow, 1, startRow, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

    //                //        int dataRow = startRow + 1;
    //                //        int sno = 1;

    //                //        foreach (DataRow dr in resultSet.Rows)
    //                //        {
    //                //            worksheet.Cell(dataRow, 1).Value = sno++;
    //                //            worksheet.Cell(dataRow, 2).Value = string.IsNullOrEmpty(dr["Date"].ToString())
    //                //                ? "Off"
    //                //                : Convert.ToDateTime(dr["Date"]).ToString("dd/MM/yyyy");
    //                //            worksheet.Cell(dataRow, 3).Value = string.IsNullOrEmpty(dr["Time_In"].ToString())
    //                //                ? "Off"
    //                //                : dr["Time_In"].ToString();
    //                //            worksheet.Cell(dataRow, 4).Value = string.IsNullOrEmpty(dr["Time_Out"].ToString())
    //                //                ? "Off"
    //                //                : dr["Time_Out"].ToString();

    //                //            worksheet.Range(dataRow, 1, dataRow, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
    //                //            dataRow++;
    //                //        }

    //                //        // Format numeric columns explicitly
    //                //        worksheet.Column(3).Style.NumberFormat.SetFormat("hh:mm");
    //                //        worksheet.Column(4).Style.NumberFormat.SetFormat("hh:mm");

    //                //        // Add Summary Table
    //                //        int summaryStartRow = dataRow + 3;
    //                //        worksheet.Cell(summaryStartRow, 1).Value = "Month Days";
    //                //        worksheet.Cell(summaryStartRow + 1, 1).Value = "Work Days";
    //                //        worksheet.Cell(summaryStartRow + 2, 1).Value = "Sundays (S)";
    //                //        worksheet.Cell(summaryStartRow + 3, 1).Value = "Holidays (H)";
    //                //        worksheet.Cell(summaryStartRow + 4, 1).Value = "Total Actual Extra Hours";
    //                //        worksheet.Cell(summaryStartRow + 5, 1).Value = "Extra Hours (As per Policy)";
    //                //        worksheet.Cell(summaryStartRow + 6, 1).Value = "Absents (A)";
    //                //        worksheet.Cell(summaryStartRow + 7, 1).Value = "Late Coming (LC)";
    //                //        worksheet.Cell(summaryStartRow + 8, 1).Value = "Early Going (EG)";
    //                //        worksheet.Cell(summaryStartRow + 9, 1).Value = "Half Day (HD)";
    //                //        worksheet.Cell(summaryStartRow + 10, 1).Value = "Missing Time-In";
    //                //        worksheet.Cell(summaryStartRow + 11, 1).Value = "Missing Time-Out";

    //                //        worksheet.Cell(summaryStartRow, 2).Value = resultSet.Rows[0]["Days_In_Month"].ToString();
    //                //        worksheet.Cell(summaryStartRow + 1, 2).Value = resultSet.AsEnumerable().Count(row => row["Present"].ToString() == "1");
    //                //        worksheet.Cell(summaryStartRow + 2, 2).Value = resultSet.AsEnumerable().Count(row => row["Is_Sunday"].ToString() == "1");
    //                //        worksheet.Cell(summaryStartRow + 3, 2).Value = "0"; // Placeholder for Holidays
    //                //        worksheet.Cell(summaryStartRow + 4, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["ExtraHrsInHours"]));
    //                //        worksheet.Cell(summaryStartRow + 5, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["ExtraHrsInHours"]));
    //                //        worksheet.Cell(summaryStartRow + 6, 2).Value = resultSet.AsEnumerable().Count(row => row["Absent"].ToString() == "1");
    //                //        worksheet.Cell(summaryStartRow + 7, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Late_comming"]));
    //                //        worksheet.Cell(summaryStartRow + 8, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Early_Go"]));
    //                //        worksheet.Cell(summaryStartRow + 9, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Half_day"]));
    //                //        worksheet.Cell(summaryStartRow + 10, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Missing_timeIn"]));
    //                //        worksheet.Cell(summaryStartRow + 11, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Missing_TimeOut"]));

    //                //        worksheet.Range(summaryStartRow, 1, summaryStartRow + 11, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

    //                //        // Auto-fit columns
    //                //        worksheet.Columns().AdjustToContents();

    //                //        // Save workbook to response
    //                //        using (var stream = new MemoryStream())
    //                //        {
    //                //            workbook.SaveAs(stream);
    //                //            stream.Seek(0, SeekOrigin.Begin);

    //                //            Response.Clear();
    //                //            Response.Buffer = true;
    //                //            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    //                //            Response.AddHeader("Content-Disposition", $"attachment; filename={fileName}");
    //                //            Response.BinaryWrite(stream.ToArray());
    //                //            Response.Flush();
    //                //            Response.End();
    //                //        }
    //                //    }
    //                //}





    //                // Exporting to Excel format
    //                //if (rowEmp.Visible && ddlExport.SelectedValue == "1")
    //                //{
    //                //    using (var workbook = new ClosedXML.Excel.XLWorkbook())
    //                //    {
    //                //        var worksheet = workbook.Worksheets.Add("Attendance Report");

    //                //        // Employee Details Table
    //                //        worksheet.Cell("A1").Value = "Employee Attendance Details";
    //                //        worksheet.Range("A1:G1").Merge().Style
    //                //            .Font.SetBold()
    //                //            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

    //                //        worksheet.Cell("A2").Value = "Employee Name";
    //                //        worksheet.Cell("B2").Value = resultSet.Rows[0]["NAME"].ToString();
    //                //        worksheet.Cell("A3").Value = "Employee Code";
    //                //        worksheet.Cell("B3").Value = resultSet.Rows[0]["ID"].ToString();
    //                //        worksheet.Cell("A4").Value = "Zone";
    //                //        worksheet.Cell("B4").Value = resultSet.Rows[0]["Zone"].ToString();
    //                //        worksheet.Cell("A5").Value = "Department";
    //                //        worksheet.Cell("B5").Value = resultSet.Rows[0]["Department"].ToString();
    //                //        worksheet.Cell("A6").Value = "Sub-Department";
    //                //        worksheet.Cell("B6").Value = resultSet.Rows[0]["SubDepartment"].ToString();
    //                //        worksheet.Cell("A7").Value = "City";
    //                //        worksheet.Cell("B7").Value = resultSet.Rows[0]["Location"].ToString();
    //                //        worksheet.Cell("A8").Value = "Appointment Date";
    //                //        worksheet.Cell("B8").Value = resultSet.Rows[0]["Joining_Date"].ToString();
    //                //        worksheet.Cell("A9").Value = "Shift";
    //                //        worksheet.Cell("B9").Value = resultSet.Rows[0]["Shift_Timing"].ToString();

    //                //        // Add border to the Employee Details Table
    //                //        worksheet.Range("A2:B9").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

    //                //        // Attendance Data Table Header
    //                //        int startRow = 12;
    //                //        worksheet.Cell(startRow, 1).Value = "SNo";
    //                //        worksheet.Cell(startRow, 2).Value = "Date";
    //                //        worksheet.Cell(startRow, 3).Value = "Time In";
    //                //        worksheet.Cell(startRow, 4).Value = "Time Out";

    //                //        // Style Attendance Data Table Header
    //                //        var headerRange = worksheet.Range(startRow, 1, startRow, 4);
    //                //        headerRange.Style.Font.SetBold()
    //                //            .Fill.SetBackgroundColor(XLColor.LightGray)
    //                //            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
    //                //        headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

    //                //        // Fill Attendance Data
    //                //        int dataRow = startRow + 1;
    //                //        int sno = 1;
    //                //        foreach (DataRow dr in resultSet.Rows)
    //                //        {
    //                //            worksheet.Cell(dataRow, 1).Value = sno++;
    //                //            worksheet.Cell(dataRow, 2).Value = string.IsNullOrEmpty(dr["Date"].ToString()) ? "Off" : Convert.ToDateTime(dr["Date"]).ToString("dd/MM/yyyy");
    //                //            worksheet.Cell(dataRow, 3).Value = string.IsNullOrEmpty(dr["Time_In"].ToString()) ? "Off" : dr["Time_In"].ToString();
    //                //            worksheet.Cell(dataRow, 4).Value = string.IsNullOrEmpty(dr["Time_Out"].ToString()) ? "Off" : dr["Time_Out"].ToString();

    //                //            worksheet.Range(dataRow, 1, dataRow, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
    //                //            dataRow++;
    //                //        }

    //                //        // Add Summary Table
    //                //        int summaryStartRow = dataRow + 3;
    //                //        worksheet.Cell(summaryStartRow, 1).Value = "Month Days";
    //                //        worksheet.Cell(summaryStartRow + 1, 1).Value = "Work Days";
    //                //        worksheet.Cell(summaryStartRow + 2, 1).Value = "Sundays (S)";
    //                //        worksheet.Cell(summaryStartRow + 3, 1).Value = "Holidays (H)";
    //                //        worksheet.Cell(summaryStartRow + 4, 1).Value = "Total Actual Extra Hours";
    //                //        worksheet.Cell(summaryStartRow + 5, 1).Value = "Extra Hours (As per Policy)";
    //                //        worksheet.Cell(summaryStartRow + 6, 1).Value = "Absents (A)";
    //                //        worksheet.Cell(summaryStartRow + 7, 1).Value = "Late Coming (LC)";
    //                //        worksheet.Cell(summaryStartRow + 8, 1).Value = "Early Going (EG)";
    //                //        worksheet.Cell(summaryStartRow + 9, 1).Value = "Half Day (HD)";
    //                //        worksheet.Cell(summaryStartRow + 10, 1).Value = "Missing Time-In";
    //                //        worksheet.Cell(summaryStartRow + 11, 1).Value = "Missing Time-Out";

    //                //        // Fill Summary Table
    //                //        worksheet.Cell(summaryStartRow, 2).Value = resultSet.Rows[0]["Days_In_Month"].ToString();
    //                //        worksheet.Cell(summaryStartRow + 1, 2).Value = resultSet.AsEnumerable().Count(row => row["Present"].ToString() == "1");
    //                //        worksheet.Cell(summaryStartRow + 2, 2).Value = resultSet.AsEnumerable().Count(row => row["Is_Sunday"].ToString() == "1");
    //                //        worksheet.Cell(summaryStartRow + 3, 2).Value = resultSet.AsEnumerable().Count(row => row["Is_Sunday"].ToString() == "1");
    //                //        worksheet.Cell(summaryStartRow + 4, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["ExtraHrsInHours"]));
    //                //        worksheet.Cell(summaryStartRow + 5, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["ExtraHrsInHours"]));
    //                //        worksheet.Cell(summaryStartRow + 6, 2).Value = resultSet.AsEnumerable().Count(row => row["Absent"].ToString() == "1");
    //                //        worksheet.Cell(summaryStartRow + 7, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Late_comming"]));
    //                //        worksheet.Cell(summaryStartRow + 8, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Early_Go"]));
    //                //        worksheet.Cell(summaryStartRow + 9, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Half_day"]));
    //                //        worksheet.Cell(summaryStartRow + 10, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Missing_timeIn"]));
    //                //        worksheet.Cell(summaryStartRow + 11, 2).Value = resultSet.AsEnumerable().Sum(row => Convert.ToDouble(row["Missing_TimeOut"]));

    //                //        // Style Summary Table
    //                //        worksheet.Range(summaryStartRow, 1, summaryStartRow + 11, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
    //                //        worksheet.Range(summaryStartRow, 1, summaryStartRow + 11, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

    //                //        // Auto-fit all columns
    //                //        worksheet.Columns().AdjustToContents();

    //                //        // Return the file for download
    //                //        using (var memoryStream = new MemoryStream())
    //                //        {
    //                //            workbook.SaveAs(memoryStream);
    //                //            memoryStream.Position = 0;
    //                //            Response.Clear();
    //                //            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    //                //            Response.AddHeader("Content-Disposition", "attachment; filename=AttendanceReport.xlsx");
    //                //            Response.BinaryWrite(memoryStream.ToArray());
    //                //            Response.Flush();
    //                //            Response.End();
    //                //        }
    //                //    }
    //                //}



    //                //                else if (rowEmp.Visible == false && ddlEmployeeType.SelectedValue == "1")
    //                //                {
    //                //                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    //                //                    using (var package = new OfficeOpenXml.ExcelPackage())
    //                //                    {
    //                //                        // Create worksheet for the main data
    //                //                        var worksheet = package.Workbook.Worksheets.Add("Attendance Report");
    //                //                        worksheet.Cells["A1"].LoadFromDataTable(resultSet, true);

    //                //                        // Format header
    //                //                        var headerRange = worksheet.Cells[1, 1, 1, resultSet.Columns.Count];
    //                //                        headerRange.Style.Font.Bold = true;
    //                //                        headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
    //                //                        headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gold);
    //                //                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

    //                //                        if (resultSet1 != null && resultSet1.Rows.Count > 0)
    //                //                        {
    //                //                            // Create a second worksheet for the summary
    //                //                            var summarySheet = package.Workbook.Worksheets.Add("Summary");
    //                //                            int summaryStartRow = 1;

    //                //                            // Summary headers
    //                //                            string[] headers = {
    //                //    "ID", "Name", "CNIC", "Cell_No", "Zone", "Department",
    //                //    "Sub Department", "Location", "Shift Timing", "Shift Hours",
    //                //    "Joining Date", "Month Days", "Work Days", "Sundays (S)", "Present Days", "Absents", "Total Actual Extra Hours",
    //                //    "Late Coming (LC)", "Early Going (EG)", "Half Day (HD)",
    //                //    "Missing Time-In", "Missing Time-Out"
    //                //};

    //                //                            for (int i = 0; i < headers.Length; i++)
    //                //                            {
    //                //                                summarySheet.Cells[summaryStartRow, i + 1].Value = headers[i];
    //                //                            }

    //                //                            summaryStartRow++; // Move to data rows

    //                //                            // Group data by ID
    //                //                            var groupedData = resultSet1.AsEnumerable()
    //                //                                .GroupBy(row => row["ID"].ToString()) // Group by ID column
    //                //                                .Select(group => new
    //                //                                {
    //                //                                    ID = group.Key,
    //                //                                    Name = group.First()["Name"],
    //                //                                    CNIC = group.First()["CNIC"],
    //                //                                    CellNo = group.First()["Cell_No"],
    //                //                                    Zone = group.First()["Zone"],
    //                //                                    Department = group.First()["Department"],
    //                //                                    SubDepartment = group.First()["SubDepartment"],
    //                //                                    Location = group.First()["Location"],
    //                //                                    ShiftTiming = group.First()["Shift_Timing"],
    //                //                                    ShiftHours = group.First()["Shift_Hours"],
    //                //                                    JoiningDate = group.First()["Joining_Date"],
    //                //                                    DaysInMonth = group.First()["Days_In_Month"],
    //                //                                    WorkDays = group.Count(row => row["Present"].ToString() == "1"),
    //                //                                    Sundays = group.Count(row => row["Is_Sunday"].ToString() == "1"),
    //                //                                    // Holidays = "",
    //                //                                    //group.Count(row => row["Is_Holiday"].ToString() == "1"),
    //                //                                    PresentDays = group.Count(row => row["Present"].ToString() == "1"),
    //                //                                    Absents = group.Count(row => row["Absent"].ToString() == "1"),
    //                //                                    ExtraHours = group.Sum(row => Convert.ToDouble(row["ExtraHrsInHours"])),
    //                //                                    LateComing = group.Sum(row => Convert.ToDouble(row["Late_comming"])),
    //                //                                    EarlyGoing = group.Sum(row => Convert.ToDouble(row["Early_Go"])),
    //                //                                    HalfDay = group.Sum(row => Convert.ToDouble(row["Half_day"])),
    //                //                                    MissingTimeIn = group.Sum(row => Convert.ToDouble(row["Missing_timeIn"])),
    //                //                                    MissingTimeOut = group.Sum(row => Convert.ToDouble(row["Missing_TimeOut"]))
    //                //                                }); ;

    //                //                            // Populate the summary sheet
    //                //                            foreach (var item in groupedData)
    //                //                            {
    //                //                                summarySheet.Cells[summaryStartRow, 1].Value = item.ID;
    //                //                                summarySheet.Cells[summaryStartRow, 2].Value = item.Name;
    //                //                                summarySheet.Cells[summaryStartRow, 3].Value = item.CNIC;
    //                //                                summarySheet.Cells[summaryStartRow, 4].Value = item.CellNo;
    //                //                                summarySheet.Cells[summaryStartRow, 5].Value = item.Zone;
    //                //                                summarySheet.Cells[summaryStartRow, 6].Value = item.Department;
    //                //                                summarySheet.Cells[summaryStartRow, 7].Value = item.SubDepartment;
    //                //                                summarySheet.Cells[summaryStartRow, 8].Value = item.Location;
    //                //                                summarySheet.Cells[summaryStartRow, 9].Value = item.ShiftTiming;
    //                //                                summarySheet.Cells[summaryStartRow, 10].Value = item.ShiftHours;
    //                //                                summarySheet.Cells[summaryStartRow, 11].Value = item.JoiningDate;
    //                //                                summarySheet.Cells[summaryStartRow, 12].Value = item.DaysInMonth;
    //                //                                summarySheet.Cells[summaryStartRow, 13].Value = item.WorkDays;
    //                //                                summarySheet.Cells[summaryStartRow, 14].Value = item.Sundays;
    //                //                                // summarySheet.Cells[summaryStartRow, 15].Value = item.Holidays;
    //                //                                summarySheet.Cells[summaryStartRow, 15].Value = item.PresentDays;
    //                //                                summarySheet.Cells[summaryStartRow, 16].Value = item.Absents;
    //                //                                summarySheet.Cells[summaryStartRow, 17].Value = item.ExtraHours;
    //                //                                summarySheet.Cells[summaryStartRow, 18].Value = item.LateComing;
    //                //                                summarySheet.Cells[summaryStartRow, 19].Value = item.EarlyGoing;
    //                //                                summarySheet.Cells[summaryStartRow, 20].Value = item.HalfDay;
    //                //                                summarySheet.Cells[summaryStartRow, 21].Value = item.MissingTimeIn;
    //                //                                summarySheet.Cells[summaryStartRow, 22].Value = item.MissingTimeOut;

    //                //                                summaryStartRow++; // Move to the next row
    //                //                            }

    //                //                            // Apply formatting
    //                //                            summarySheet.Cells[1, 1, summaryStartRow - 1, headers.Length].AutoFitColumns();
    //                //                            var headerRange1 = summarySheet.Cells[1, 1, 1, headers.Length];
    //                //                            headerRange1.Style.Font.Bold = true;
    //                //                            headerRange1.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
    //                //                            headerRange1.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
    //                //                            headerRange1.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
    //                //                            headerRange1.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
    //                //                            headerRange1.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
    //                //                            headerRange1.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;



    //                //                        }
    //                //                        using (var stream = new MemoryStream())
    //                //                        {
    //                //                            package.SaveAs(stream);
    //                //                            stream.Seek(0, SeekOrigin.Begin);

    //                //                            Response.Clear();
    //                //                            Response.Buffer = true;
    //                //                            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    //                //                            Response.AddHeader("Content-Disposition", "attachment; filename=Attendance.xlsx");
    //                //                            Response.BinaryWrite(stream.ToArray());
    //                //                            //Response.Flush();
    //                //                            //Response.End();
    //                //                        }




    //                //                        // Prepare response for download





    //                //                    }
    //                //                }
    //                else
    //                {
    //                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    //                    using (var package = new OfficeOpenXml.ExcelPackage())
    //                    {
    //                        var worksheet = package.Workbook.Worksheets.Add("Attendance Report");
    //                        worksheet.Cells["A1"].LoadFromDataTable(resultSet, true);

    //                        // Create temp file path
    //                        string tempFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".xlsx");

    //                        try
    //                        {
    //                            // Save package to temp file
    //                            package.SaveAs(new FileInfo(tempFile));

    //                            // Clear response and set headers
    //                            Response.ClearHeaders();
    //                            Response.ClearContent();
    //                            Response.Clear();
    //                            Response.AddHeader("content-disposition", "attachment; filename=AttendanceReport.xlsx");
    //                            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    //                            // Write the file to response
    //                            Response.WriteFile(tempFile);
    //                            Response.Flush();

    //                            // Prevent further response processing
    //                            Response.SuppressContent = true;
    //                            Context.ApplicationInstance.CompleteRequest();
    //                        }
    //                        finally
    //                        {
    //                            // Delete temp file after serving
    //                            try { File.Delete(tempFile); } catch { }
    //                        }
    //                    }
    //                }

    //            }



    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        // Handle exceptions
    //        Response.Write("Error: " + ex.Message);
    //    }
    //}




    //   protected void btnsave_Click(object sender, EventArgs e)
    //   {

    //       try
    //       {
    //           int pdept = 0;
    //           int subdept = 0;
    //           string criteria = "''";

    //           pdept = string.IsNullOrEmpty(ddlPDept.SelectedValue) ? 0 : Convert.ToInt32(ddlPDept.SelectedValue);
    //           subdept = string.IsNullOrEmpty(ddlDepartments.SelectedValue) ? 0 : Convert.ToInt32(ddlDepartments.SelectedValue);




    //           using (var con = DAL.GetConnection())
    //           {

    //               string sqlQuery = string.Empty;

    //               if (ddlEmployeeType.SelectedValue == "1")
    //               {

    //                   if (rowEmp.Visible)
    //                   {
    //                       sqlQuery = @"Call attendanceRecord('','',0,0,'" + txtEmployeeCode.Text + "','" + _FromDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "','" + _ToDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "'," + ddlViaProcedure.SelectedValue + ",'" + StateHelper.userid + "') ";
    //                   }
    //                   else
    //                   {
    //                       sqlQuery = @"Call attendanceRecord('" + ddlZone.SelectedValue + "','" + ddlCity.SelectedValue + "'," + pdept + "," + subdept + ",'" + txtEmployeeCode.Text + "','" + _FromDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "','" + _ToDate.SelectedDate.Value.Date.ToString("dd/MM/yyyy") + "'," + ddlViaProcedure.SelectedValue + ",'" + StateHelper.userid + "')";
    //                   }

    //               }
    //               else
    //               {
    //                   sqlQuery = @"SELECT DISTINCT 
    //rz.`FullName` AS Zone,c.`FullName` AS City,
    //p.`EMP_NO`,p.`NAME`
    //,pd.`PDName` AS Department
    //,d.`FullName` AS sub_Dept
    //FROM lcs_hr.`hr_employeepersonaldetail` p
    //INNER JOIN `lcs_hr`.`hr_city` c ON c.`Code` = p.`P_CITY_CODE` 
    //INNER JOIN lcs_hr.`hr_regionalzones` rz ON rz.`Code` =c.`RZoneCode`
    //INNER JOIN lcs_hr.hr_employeedepartmentdetails ed ON p.EMP_NO = ed.Emp_No AND ed.ToDate IS NULL
    //INNER JOIN lcs_hr.`hr_subdepartment` d ON ed.DeptCode = d.`SDID`
    //INNER JOIN lcs_hr.`hr_parentdepartment` pd ON pd.`PDID`=d.`ParentID`
    //WHERE  p.`LEFT_DATE` IS NULL ";

    //                   if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
    //                   {

    //                       sqlQuery += " AND rz.`Code`  = '" + ddlZone.SelectedValue + "' ";
    //                   }

    //                   if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
    //                   {
    //                       sqlQuery += "  AND c.`Code`= '" + ddlCity.SelectedValue.Trim() + "'";

    //                   }
    //                   else
    //                   {
    //                       sqlQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
    //                   }

    //                   if (!string.IsNullOrEmpty(ddlDivision.SelectedValue) && ddlDivision.SelectedValue != "0")
    //                   {
    //                       sqlQuery += " AND pd.`BUID`=" + ddlDivision.SelectedValue + " ";
    //                   }
    //                   if (!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue != "0")
    //                   {
    //                       sqlQuery += " AND pd.`PDID`=" + ddlPDept.SelectedValue + " ";
    //                   }

    //                   if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
    //                   {
    //                       if (ddlDepartments.SelectedValue.Trim() != "0")
    //                       {
    //                           sqlQuery += " and d.`sdid` = '" + ddlDepartments.SelectedValue.Trim() + "'";

    //                       }
    //                   }

    //                   if (rowEmp.Visible)
    //                   {
    //                       if (!string.IsNullOrEmpty(txtEmployeeCode.Text))
    //                       {
    //                           sqlQuery += " and  p.`EMP_NO` = '" + txtEmployeeCode.Text + "'";

    //                       }
    //                   }

    //                   sqlQuery += " AND NOT EXISTS (SELECT * FROM `hr_mobileappattendence` ma WHERE ma.`EmpNo` = p.`EMP_NO` ); ";
    //               }


    //               DataTable resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
    //               if (resultSet != null && resultSet.Rows.Count > 0)
    //               {

    //                   if (ddlEmployeeType.SelectedValue == "1")
    //                   {
    //                       resultSet.Columns.Add("MarkAttendanceCount", typeof(System.Int32));
    //                       resultSet.Columns.Add("UnMarkAttendanceCount", typeof(System.Int32));

    //                       for (int i = 0; i < resultSet.Rows.Count; i++)
    //                       {
    //                           int markedAttendanceCount = 0;
    //                           int UnmarkedAttendanceCount = 0;
    //                           for (int j = 5; j < resultSet.Columns.Count - 2; j++)
    //                           {
    //                               if (resultSet.Rows[i][j].ToString() != "|")
    //                               {
    //                                   markedAttendanceCount++;

    //                               }
    //                               else
    //                               {
    //                                   UnmarkedAttendanceCount++;

    //                               }
    //                           }
    //                           resultSet.Rows[i]["MarkAttendanceCount"] = markedAttendanceCount;
    //                           resultSet.Rows[i]["UnMarkAttendanceCount"] = UnmarkedAttendanceCount;
    //                       }

    //                       resultSet.AcceptChanges();

    //                   }

    //                   if (ddlExport.SelectedValue == "1")
    //                   {
    //                       // Exporting to Excel format and prompting for download
    //                               using (var package = new OfficeOpenXml.ExcelPackage())
    //{
    //    var worksheet = package.Workbook.Worksheets.Add("Attendance Report");
    //    worksheet.Cells["A1"].LoadFromDataTable(resultSet, true);

    //    Response.Clear();
    //    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    //    Response.AddHeader("Content-Disposition", "attachment; filename=AttendanceReport.xlsx");

    //    using (var memoryStream = new MemoryStream())
    //    {
    //        package.SaveAs(memoryStream);
    //        memoryStream.WriteTo(Response.OutputStream);
    //        Response.Flush();
    //        Response.End();
    //    }
    //}
    //                   }
    //               }


    //           }
    //       }
    //       catch (ArgumentException ex)
    //       {


    //           message(ex.Message, true);
    //       }
    //       catch (MySqlException ex)
    //       {
    //           ErrorLogger.LogError(ex);
    //           message("Database Error", true);

    //       }
    //       catch (Exception ex)
    //       {
    //           ErrorLogger.LogError(ex);
    //           message("Unknown Error", true);

    //       }


    //   }

    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();

    }

    protected void dept_CheckedChanged(object sender, EventArgs e)
    {
        rowZone.Visible = true;
        rowCity.Visible = true;
        rowDept.Visible = true;
        DivRow.Visible = true;
        rowEmp.Visible = false;
        PDeptrow.Visible = true;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtEmployeeDescription.Enabled = StateHelper.user_role == "021" ? false : true;
        /*  lblvouchertype.InnerText = "Department";
          btnUpload.Text = "Export Pay Slips";
          //ddldept.SelectedValue = "00";
          ddlDepartments.Visible = true;
          ddlCity.Visible = true;
          txtempdesc.Visible = false;
          txtempcode.Visible = false;
          rfvdept.Enabled = true;
          rfvCity.Enabled = true;
          rfvemp.Enabled = false;
          rowdept.Visible = true;*/
    }
    protected void emp_CheckedChanged(object sender, EventArgs e)
    {

        rowZone.Visible = false;
        rowCity.Visible = false;
        rowDept.Visible = false;
        DivRow.Visible = false;
        PDeptrow.Visible = false;


        rowEmp.Visible = true;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtEmployeeDescription.Enabled = StateHelper.user_role == "021" ? false : true;
        /* btnUpload.Text = "Export Pay Slip";
         lblvouchertype.InnerText = "Employee";
         txtempdesc.Text = "";
         txtempcode.Text = "";

         txtempdesc.Visible = true;
         txtempcode.Visible = true;
         rfvdept.Enabled = false;
         rfvCity.Enabled = false;
         rfvemp.Enabled = true;
         rowdept.Visible = false;*/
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

    protected void txtEmployeeDescription_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtEmployeeDescription.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {


                    if (result[0].Split('~').Count() == 2)
                    {
                        if (LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
                        {
                            txtEmployeeDescription.Text = result[0].Split('~')[1];
                            txtEmployeeCode.Text = result[1];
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
        txtEmployeeDescription.Clear();
        txtEmployeeCode.Clear();
        txtEmployeeDescription.Focus();
    }




    protected void ddlDivision_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindParentDept();
    }

    protected void ddlPDept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}
#endregion