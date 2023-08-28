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
using System.Globalization;
using System.Web;
using System.Net;

public partial class AttendanceTimeSpan: Page
{
    private List<int> daysToInclude;
    private int year;
    private int month;
    IEnumerable<int> daysToExclude;
    private bool _partialSelection = false;

    string page_id = "";
    protected void Page_PreInit(object sender,EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Attendance TimeSpan Report";
        DataRow dr = LCS.checkrights("004","001","006");
        page_id = "004001006";
        if(dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
        }
        else
        {
            Response.Redirect("~/home.aspx",false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
    #region Common Function


    protected void message(string msg,bool error)
    {
        string color = "";
        if(error)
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
        if(ModeUpdate.Value == "0")
        {
            btnUpload.Enabled = true;
        }
        else
        {
            btnupdate.Enabled = true;
            btndelete.Enabled = true;
        }
    }

    #endregion
    protected void Page_Load(object sender,EventArgs e)
    {
        if(Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if(!IsPostBack)
                {

                    BindDropDowns();
                    buttonscheck();
                    dept_CheckedChanged(null,null);
                }
                else
                {

                    if(Request[txtToDate.UniqueID].Length > 0)
                    {
                        DateTime __toDate;
                        if(!string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
                        {
                            if(DateTime.TryParse(Request[txtToDate.UniqueID],new CultureInfo("EN-GB"),DateTimeStyles.AssumeLocal,out __toDate))
                            {
                                txtToDate.Text = Request[txtToDate.UniqueID];
                                _ToDate.SelectedDate = __toDate;
                            }
                        }

                    }
                    else if(string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
                    {
                        txtToDate.Text = "";
                        _ToDate.SelectedDate = null;
                    }
                    if(txtFromDate.Enabled)
                        if(Request[txtFromDate.UniqueID].Length > 0)
                        {
                            txtFromDate.Text = Request[txtFromDate.UniqueID];
                            _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID],new CultureInfo("EN-GB"),DateTimeStyles.AssumeLocal);
                        }

                }

            }
            catch(ArgumentException ex)
            {

                message(ex.Message,true);
            }
            catch(MySqlException ex)
            {
                ErrorLogger.LogError(ex);
                message("Database Error",true);
            }
            catch(Exception ex)
            {
                ErrorLogger.LogError(ex);
                message("Unknown Error",true);
            }
        }
        else
        {
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx",Request);
            Session.Abandon();
            Response.Redirect(redirectPath,true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }


    private void BindDropDowns()
    {
        //LCS.BindYearDropDown(ddlYear);
        //LCS.BindMonthDropDown(ddlMonth,StateHelper.workingdate.Month);
        _FromDate.SelectedDate = _ToDate.SelectedDate = StateHelper.workingdate;
        BindParentDept();

    }

    protected void btnsave_Click(object sender,EventArgs e)
    {

        try
        {

            using (var _connection = DAL.GetConnection())
            {

                year = _FromDate.SelectedDate.Value.Year;
                month = _FromDate.SelectedDate.Value.Month;
                ValidationCheck();



                int startDay = _FromDate.SelectedDate.Value.Day;
                int endDay = _ToDate.SelectedDate.Value.Day;


                AttendanceCalculator _attendanceCalc = null;


                /* DepartmenWise */
                if (rbCityWise.Checked)
                {
                    if (ddlDepartment.SelectedValue.Trim() != "0" || ddlPdept.SelectedValue !="0")
                    {
                        _attendanceCalc =
                         new AttendanceCalculator(year, month,
                             LogsDataMode.DepartmentWise, ddlDepartment.SelectedValue,
                             true, _connection,"" ,false, -1, -1, int.Parse(ddlCity.SelectedValue), int.Parse(ddlPdept.SelectedValue));
                    }
                    else
                    {
                        _attendanceCalc =
                        new AttendanceCalculator(
                           year,
                           month,
                           LogsDataMode.CityWise,
                           ddlCity.SelectedValue.Trim(),
                           true,
                           _connection,"",
                                      _partialSelection,
                                      startDay,
                                      endDay
                                      );
                    }
                }
                /* EmployeeWise*/
                else
                {

                    _attendanceCalc =
                 new AttendanceCalculator(
                     year,
                     month,
                     LogsDataMode.EmployeeWise,
                     txtEmpCode.Text.Trim(),
                     true,
                     _connection,"",
                                      _partialSelection,
                                      startDay,
                                      endDay
                                      );
                }


                _attendanceCalc.ProcessAttendance();


                DataTable resultSet = _attendanceCalc.GetAttendanceFlags().Copy();

                if(ddlSort.SelectedValue == "D")//Sort By Designation
                {
                    resultSet.Columns.Add("Designation",typeof(string));
                    for(int i = 0;i < resultSet.Rows.Count;i++)
                    {
                        try
                        {
                            var str = resultSet.Rows[i]["Name"].ToString();
                            int start = str.LastIndexOf("(");
                            if(start > -1)
                            {
                                resultSet.Rows[i]["Designation"] = str.Substring(start + 1,str.Length - (start + 2));
                            }
                        }
                        catch
                        {
                        }
                    }
                    resultSet.DefaultView.Sort = "Designation asc";
                /* Removing Columns according to filters*/

                    resultSet = resultSet.DefaultView.ToTable();
                }

                ApplyDateRange(resultSet);


                Transform(resultSet,_attendanceCalc);


            }


        }
        catch(ArgumentException ex)
        {


            message(ex.Message,true);
        }
        catch(MySqlException ex)
        {
            ErrorLogger.LogError(ex);
            message("Database Error",true);

        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error",true);

        }
        finally
        {
            if(StateHelper.SignatureFilePath != null)
            {
                if(File.Exists(StateHelper.SignatureFilePath))
                {
                    File.Delete(StateHelper.SignatureFilePath);
                }
                StateHelper.SignatureFilePath = null;
            }
        }

    }

    private void ApplyDateRange(DataTable resultSet)
    {

        var daysDiff = _ToDate.SelectedDate.Value.Day - _FromDate.SelectedDate.Value.Day;
        int start = _FromDate.SelectedDate.Value.Day;

        var daysInMonth = Enumerable.Range(1,DateTime.DaysInMonth(year,month)).ToList();
        daysToInclude = Enumerable.Range(start,daysDiff + 1).ToList();
        daysToExclude = daysInMonth.Except(daysToInclude);
        for(int i = 0;i < daysInMonth.Count();i++)
        {
            if(daysToInclude.Contains(daysInMonth.ElementAt(i)))
            {
                daysInMonth.Remove(daysInMonth.ElementAt(i));
            }
        }

        for(int i = 0;i < daysToExclude.Count();i++)
        {


            resultSet.Columns.Remove(string.Format("{0}_1",daysToExclude.ElementAt(i)));
            resultSet.Columns.Remove(string.Format("{0}_2",daysToExclude.ElementAt(i)));
            resultSet.Columns.Remove(string.Format("{0}_3",daysToExclude.ElementAt(i)));
            resultSet.Columns.Remove(string.Format("{0}_4",daysToExclude.ElementAt(i)));

        }
    }

    private void ValidationCheck()
    {
        /*Date Check*/

        if(_FromDate.SelectedDate.Value > _ToDate.SelectedDate)
        {
            txtFromDate.Focus();
            throw new ArgumentException("From date should be less than To date");
        }


        int yearFrom = _FromDate.SelectedDate.Value.Year;
        int yearTo = _ToDate.SelectedDate.Value.Year;

        int monthFrom = _FromDate.SelectedDate.Value.Month;
        int monthTo = _ToDate.SelectedDate.Value.Month;


        if(yearFrom != yearTo)
        {
            txtFromDate.Focus();
            throw new ArgumentException("Year in date range should be same");
        }

        if(monthFrom != monthTo)
        {
            txtFromDate.Focus();
            throw new ArgumentException("Month in date range should be same");
        }

        var __fromDate = new DateTime(year,month,1);
        var __endDate = new DateTime(year,month,DateTime.DaysInMonth(year,month));

        if(__fromDate == _FromDate.SelectedDate.Value && __endDate == _ToDate.SelectedDate.Value)
        {
            _partialSelection = false;
        }
        else
        {
            _partialSelection = true;
            
        }
    }
    /// <summary>
    /// Transforms The Input DataSource Flags in to full and final excel file Exportable
    /// </summary>
    /// <param name="resultSet">DataTable containing thumb flags</param>
    /// <param name="_AttendanceCalc">Attendance calculator class object</param>
    private void Transform(DataTable resultSet,AttendanceCalculator _AttendanceCalc)
    {
        try
        {
            /*Creating custom datatable for Current Report*/
            DataTable TimeSpanDt = GetTimeSpanDt();

            //int monthTotalWorkingDays = DateTime.DaysInMonth(year,month) - _AttendanceCalc.Holidays.Count - _AttendanceCalc.Sundays.Count;
            int monthTotalWorkingDays = _AttendanceCalc._DaysInMonth.Count() - _AttendanceCalc.Holidays.Count - _AttendanceCalc.Sundays.Count;

            foreach(DataRow emp in resultSet.Rows)
            {
                DataRow newRow1 = TimeSpanDt.NewRow();
                DataRow newRow2 = TimeSpanDt.NewRow();

                Employee_Shift_Detail sD = null;

                DataRow shiftDetailRow = _AttendanceCalc.ShiftDetails.AsEnumerable()
                                    .Where(a => a.Field<string>("emp_no") == emp["emp_no"].ToString())
                                    .SingleOrDefault();
                if(shiftDetailRow != null)
                {
                    sD = new Employee_Shift_Detail(shiftDetailRow);
                }
                /* Department */
                newRow1["emp_no"] = emp["emp_no"];
                newRow1["emp_no"] = emp["emp_no"];

                newRow2["Department"] = emp["Department"];
                newRow1["Department"] = emp["Department"];

                newRow1["Name"] = emp["Name"];
                newRow2["Name"] = emp["Name"];


                newRow1["Shift"] = string.Format("{0}-{1}",emp["startin"],emp["endin"]);
                newRow2["Shift"] = string.Format("{0}-{1}",emp["startin"],emp["endin"]);


                /* Fetching Current month Thumbs data  for selected employee*/
                var empLogsCurrentMonth = _AttendanceCalc
                    .AttendanceLogs
                    .AsEnumerable()
                    .Where(a => a.Field<string>("emp_no") == emp["emp_no"].ToString());

                /* Fetching Current month adjustments data  for selected employee*/
                var empAdjustments = _AttendanceCalc.AttendanceAdjustments
                    .AsEnumerable()
                    .Where(a => a.Field<string>("emp_no") == emp["emp_no"].ToString()
                        && a.Field<int>("year") == year
                        && a.Field<int>("month") == month);

                List<int> adjustmentDays = new List<int>();
                int totalAdjustments = 0;

                TimeSpan empWorkingHours = new TimeSpan();
                TimeSpan empOfficialWorkingHours = new TimeSpan();
                TimeSpan ShifTotalHourse = new TimeSpan();
                TimeSpan monthTotalWorkingHourse = new TimeSpan();

                if(empAdjustments != null)
                {
                    if(empAdjustments.IsAny())
                    {
                        totalAdjustments = empAdjustments.Count();
                        adjustmentDays = empAdjustments
                                .Where(a =>
                                    a.Field<int>("Year") == year &&
                                    a.Field<int>("Month") == month)
                                    .Select(a => a.Field<DateTime>("adjustmentDate").Day).ToList();

                    }
                }


                if(!sD.NightShift)
                {
                    ShifTotalHourse = sD.End_Time.Value - sD.Start_Time.Value;
                }
                else
                {
                    

                    
                    if(sD.End_Time >= TimeSpan.Zero && sD.End_Time <= TimeSpan.FromHours(12))
                    {
                        if(sD.Start_Time > TimeSpan.FromHours(12) && sD.Start_Time < TimeSpan.FromHours(24))
                        {
                            ShifTotalHourse = sD.End_Time.Value.Add(new TimeSpan(24,0,0)) - sD.Start_Time.Value;
                        }
                        else
                        {
                            ShifTotalHourse = sD.End_Time.Value - sD.Start_Time.Value;
                        }
                    }
                    else
                    {
                        ShifTotalHourse = sD.End_Time.Value - sD.Start_Time.Value;
                    }
                }

                monthTotalWorkingHourse = TimeSpan.FromTicks(ShifTotalHourse.Ticks * monthTotalWorkingDays);

                //var diffDays = Enumerable.Range(1,DateTime.DaysInMonth(year,month)).Except(diff);

                bool detailRpt = ddlRptType.SelectedValue.Trim() == "D";

                for(int day = 0;day < daysToInclude.Count();day++)
                //for(int day = 1;day <= DateTime.DaysInMonth(year,month);day++)
                {
                    DateTime toDay = new DateTime(year,month,daysToInclude.ElementAt(day));

                    string inFlag = emp[daysToInclude.ElementAt(day) + "_" + 1].ToString();
                    string outFlag = emp[daysToInclude.ElementAt(day) + "_" + 2].ToString();

                    string row1Val = "";
                    string row2Val = "";


                    if(_AttendanceCalc.Holidays.Contains(daysToInclude.ElementAt(day)))
                    {
                        //if(detailRpt)
                        //{
                        //    row1Val = emp[diffDays.ElementAt(day) + "_" + 3].ToString();
                        //    row2Val = emp[diffDays.ElementAt(day) + "_" + 4].ToString();
                        //}
                        //else
                        //{
                        row1Val = "H";
                        row2Val = "H";
                        //}
                        goto EndPoint;
                    }

                    if(toDay.DayOfWeek == DayOfWeek.Sunday)
                    {
                        //if(detailRpt)
                        //{
                        //    row1Val = emp[diffDays.ElementAt(day) + "_" + 3].ToString();
                        //    row2Val = emp[diffDays.ElementAt(day) + "_" + 4].ToString();
                        //}
                        //                        else
                        //                      {
                        row1Val = "S";
                        row2Val = "S";
                        //                    }
                        goto EndPoint;
                    }

                    if(adjustmentDays.Count > 0)
                    {
                        if(adjustmentDays.Contains(daysToInclude.ElementAt(day)))
                        {
                            if(detailRpt)
                            {

                                //row1Val = "Adj";
                                row1Val = string.Format("{0} - {1} (Adj)",inFlag.Trim(),outFlag.Trim());
                                row2Val = string.Format("{0} - {1}",emp[daysToInclude.ElementAt(day) + "_" + 3],emp[daysToInclude.ElementAt(day) + "_" + 4]);
                            }
                            else
                            {
                                empWorkingHours += ShifTotalHourse;
                                empOfficialWorkingHours+=ShifTotalHourse;

                                //row1Val = "(Adj)";
                                row1Val = string.Format("{0} - {1} (Adj)",inFlag.Trim(),outFlag.Trim());
                                row2Val = string.Format("A - {0}:{1}",((int)ShifTotalHourse.Duration().TotalHours).ToStringWithPadding("00"),ShifTotalHourse.Minutes.ToStringWithPadding("00"));

                            }
                            goto EndPoint;
                        }

                    }
                    var thumbsWithDateTime = empLogsCurrentMonth
                        .Where(a => a.Field<int>("day") == day + 1);


                    if(!detailRpt)
                    {
                        /* If Both IN and OUT Thumbs exist */

                        if(!string.IsNullOrEmpty(inFlag) && !string.IsNullOrEmpty(outFlag))
                        {
                            empOfficialWorkingHours += ShifTotalHourse;
                            row1Val = string.Format("{0} - {1}",inFlag,outFlag);

                            DateTime? outThumb = GetOutThumb(empLogsCurrentMonth,daysToInclude.ElementAt(day));

                            DateTime? inThumb = GetInThumb(empLogsCurrentMonth,daysToInclude.ElementAt(day));

                            if(outThumb != null && outThumb.HasValue && inThumb != null && inThumb.HasValue)
                            {
                                var diffLoc = (outThumb - inThumb);
                                empWorkingHours += diffLoc.Value;
                                if(!sD.NightShift)
                                {

                                    row2Val = string.Format("P - {0}:{1}",((int)diffLoc.Value.Duration().TotalHours).ToStringWithPadding("00"),diffLoc.Value.Minutes.ToStringWithPadding("00"));
                                }
                                else
                                {
                                    if(thumbsWithDateTime != null)
                                    {
                                        if(thumbsWithDateTime.Count() > 0)
                                        {
                                            var inT = thumbsWithDateTime.Where(a => a.Field<string>("checktype") == "I").FirstOrDefault();
                                            var outT = thumbsWithDateTime.Where(a => a.Field<string>("checktype") == "O").FirstOrDefault();
                                            if(inT != null && outT != null)
                                            {
                                                TimeSpan duration = outT.Field<DateTime>("CHECKTIME") - inT.Field<DateTime>("CHECKTIME");
                                                row2Val = string.Format("P - {0}:{1}",((int)duration.Duration().TotalHours).ToStringWithPadding("00"),duration.Minutes.ToStringWithPadding("00"));
                                            }
                                        }
                                    }
                                }

                            }

                        }
                        else if(!string.IsNullOrEmpty(inFlag) && string.IsNullOrEmpty(outFlag))
                        {
                            /*Only  IN flag exits */
                            row1Val = string.Format("{0} - {1}",inFlag.Trim(),outFlag.Trim());
                            row2Val = "A - 00:00";


                        }
                        else if(!string.IsNullOrEmpty(outFlag) && string.IsNullOrEmpty(inFlag))
                        {
                            /*Only  OUT flag exits */
                            row1Val = string.Format("{0} - {1}",inFlag.Trim(),outFlag.Trim());
                            row2Val = "A - 00:00";
                        }
                        /* Either one or both , In and Out flags missing */
                        else
                        {
                            row1Val = "-";
                            row2Val = "A - 00:00";

                        }
                    }
                    else
                    {
                        row1Val = string.Format("{0}-{1}",inFlag.Trim(),outFlag.Trim());
                        row2Val = string.Format("{0}-{1}",emp[daysToInclude.ElementAt(day) + "_" + 3].ToString().Trim(),emp[daysToInclude.ElementAt(day) + "_" + 4].ToString().Trim());
                    }

                    EndPoint:

                    string firCol = string.Concat(CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedDayName(toDay.DayOfWeek),"-",daysToInclude.ElementAt(day).ToStringWithPadding("00"));
                    //string sndCol="";
                    //newRow1[diffDays.ElementAt(day).ToString()] = row1Val;
                    //newRow2[diffDays.ElementAt(day).ToString()] = row2Val;

                    newRow1[firCol] = row1Val;
                    newRow2[firCol] = row2Val;





                }

                newRow1["OfficialTotalHourse"] = string.Format("{0}:{1}",((int)monthTotalWorkingHourse.TotalHours).ToStringWithPadding("00"),monthTotalWorkingHourse.Minutes.ToStringWithPadding("00"));
                newRow2["OfficialTotalHourse"] = string.Format("{0}:{1}",((int)monthTotalWorkingHourse.TotalHours).ToStringWithPadding("00"),monthTotalWorkingHourse.Minutes.ToStringWithPadding("00"));

                newRow1["OfficialWorkedHourse"] = string.Format("{0}:{1}",((int)empOfficialWorkingHours.TotalHours).ToStringWithPadding("00"),empOfficialWorkingHours.Minutes.ToStringWithPadding("00"));
                newRow2["OfficialWorkedHourse"] = string.Format("{0}:{1}",((int)empOfficialWorkingHours.TotalHours).ToStringWithPadding("00"),empOfficialWorkingHours.Minutes.ToStringWithPadding("00"));

                newRow1["EmpTotalWorkingHourse"] = string.Format("{0}:{1}",((int)empWorkingHours.TotalHours).ToStringWithPadding("00"),empWorkingHours.Minutes.ToStringWithPadding("00"));
                newRow2["EmpTotalWorkingHourse"] = string.Format("{0}:{1}",((int)empWorkingHours.TotalHours).ToStringWithPadding("00"),empWorkingHours.Minutes.ToStringWithPadding("00"));

                TimeSpanDt.Rows.Add(newRow1);
                TimeSpanDt.Rows.Add(newRow2);
            }

            ReformatEmployeeNo(TimeSpanDt);

            /* Class for exporting final datatable to excel sheet */

            ExcelExport exExport = null;
            float contentSize = 7.5f;
            float headingSize = 8.5f;


            if(rbEmployeeWise.Checked)
            {
                exExport = new ExcelExport(true,
                        string.Format(ddlRptType.SelectedItem.Text + " for ({0}-{1})",CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(_FromDate.SelectedDate.Value.Month),_FromDate.SelectedDate.Value.Year),
                        100,
                        contentSize,
                        headingSize,
                        false,
                        "",
                        "",
                        false
                        );

                exExport.MainSheetName = "EmployeeTimeSpanRpt";
            }
            else if(ddlDepartment.SelectedValue.Trim() != "00" &&
                       !string.IsNullOrEmpty(ddlDepartment.SelectedValue.Trim()))
            {
                exExport = new ExcelExport(true,
                       string.Format(ddlRptType.SelectedItem.Text + " for ({0}-{1}) , {2} Department", CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(_FromDate.SelectedDate.Value.Month), _FromDate.SelectedDate.Value.Year, ddlDepartment.SelectedItem.Text.Trim().ToUpper()),
                       100,
                       contentSize,
                        headingSize,
                       false,
                       "",
                       "",
                       false
                       );

                exExport.MainSheetName = string.Format("{0}",new string(string.Format("{0}-{1}-MainSheet",CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(_FromDate.SelectedDate.Value.Month),_FromDate.SelectedDate.Value.Year).Take(30).ToArray()));
            }
            else
            {

                exExport = new ExcelExport(true,
                               string.Format(ddlRptType.SelectedItem.Text +  " for ({0}-{1}) , {2} City", CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(_FromDate.SelectedDate.Value.Month), _FromDate.SelectedDate.Value.Year, ddlCity.SelectedItem.Text.Trim().ToUpper()),
                               100,
                               contentSize,
                                headingSize,
                               true,
                               "Department",
                               "Department : ",
                               false
                               );


                exExport.MainSheetName = string.Format("{0}",new string(string.Format("{0}-{1}-MainSheet",CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(_FromDate.SelectedDate.Value.Month),_FromDate.SelectedDate.Value.Year).Take(30).ToArray()));
            }

            exExport.FreezingColumnIndex = 4;

            exExport.EnableFilter = true;

            /* Fetching Excel package for further edition (i.e. Merging cells and formatting) */
            ExcelPackage excelPackage = exExport.GetExcelPackageFromDataTable(TimeSpanDt);
            ReformatExcelSheet(excelPackage);

            string fileName = "";
            if(_partialSelection)
            {
                fileName = string.Format("{0} for {3}{4} ({1} to {2})",ddlRptType.SelectedItem.Text,
                    _FromDate.SelectedDate.Value.ToString("MMM-dd-yyyy"),
                    _ToDate.SelectedDate.Value.ToString("MMM-dd-yyyy"),ddlCity.SelectedItem.Text
                    ,string.IsNullOrEmpty(ddlCity.SelectedValue) ? "" : (string.Format(" {0} Department",ddlDepartment.SelectedItem.Text))
                    ).GetCustomFileName();
            }
            else
            {
                fileName = string.Format("{0} for {3}{4} {1},{2}",ddlRptType.SelectedItem.Text,CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(_FromDate.SelectedDate.Value.Month),_FromDate.SelectedDate.Value.Year,ddlCity.SelectedItem.Text
                    ,string.IsNullOrEmpty(ddlCity.SelectedValue) ? "" : (string.Format(" {0} Department",ddlDepartment.SelectedItem.Text))
                    ).GetCustomFileName();
            }

            exExport.ExportToHttpResponse(excelPackage,Response,Context,fileName);
            //exExport.ExportToHttpResponse(TimeSpanDt,Response,Context);

        }
        catch(Exception ex)
        {

            message(ex.Message,true);
        }
    }

    private void ReformatEmployeeNo(DataTable TimeSpanDt)
    {
        if(TimeSpanDt != null)
        {
            if(TimeSpanDt.Rows.Count > 0)
            {
                for(int i = 0;i < TimeSpanDt.Rows.Count;i++)
                {
                    TimeSpanDt.Rows[i]["emp_no"] = TimeSpanDt.Rows[i]["emp_no"].ToString().SubStringFromRight(6);
                }

            }
        }
        if(ddlRptType.SelectedValue.Trim() == "D")
        {
            //TimeSpanDt.Columns.Remove("Department");
            TimeSpanDt.Columns.Remove("OfficialTotalHourse");
            TimeSpanDt.Columns.Remove("EmpTotalWorkingHourse");
            TimeSpanDt.Columns.Remove("OfficialWorkedHourse");

        }
    }

    private DateTime? GetOutThumb(EnumerableRowCollection<DataRow> empLogsCurrentMonth,int day)
    {
        return empLogsCurrentMonth
                                    .Where(a => a.Field<int>("Year") == year && a.Field<int>("Month") == month
                                        && a.Field<int>("Day") == day && a.Field<string>("CHECKTYPE") == "O"
                                        ).Select(a => a.Field<DateTime?>("CHECKTIME"))
                                        .SingleOrDefault();
    }
    private DateTime? GetInThumb(EnumerableRowCollection<DataRow> empLogsCurrentMonth,int day)
    {
        return empLogsCurrentMonth
                                    .Where(a => a.Field<int>("Year") == year && a.Field<int>("Month") == month
                                        && a.Field<int>("Day") == day && a.Field<string>("CHECKTYPE") == "I"
                                        ).Select(a => a.Field<DateTime?>("CHECKTIME"))
                                        .SingleOrDefault();
    }
    private void ReformatExcelSheet(ExcelPackage excelPackage)
    {
        if(excelPackage != null)
        {
            foreach(ExcelWorksheet workSheet in excelPackage.Workbook.Worksheets)
            {
                //var workSheet = excelPackage.Workbook.Worksheets[1];
                var columns = workSheet.Dimension.Columns;
                var rows = workSheet.Dimension.Rows;

                /* Formatting first and end columns*/
                for(int row = 3;row <= rows;row += 2)
                {
                    var empnoRange = workSheet.Cells[row,1,row + 1,1];
                    ApplyCustomStyle(empnoRange);

                    var empNameRange = workSheet.Cells[row,2,row + 1,2];
                    ApplyCustomStyle(empNameRange);

                    var shiftRange = workSheet.Cells[row,3,row + 1,3];
                    ApplyCustomStyle(shiftRange);

                    var empDepartmentRange = workSheet.Cells[row,4,row + 1,4];
                    ApplyCustomStyle(empDepartmentRange);

                    if(ddlRptType.SelectedValue.Trim() != "D")
                    {


                        var totlOfficialRange = workSheet.Cells[row,columns - 1,row + 1,columns - 1];
                        ApplyCustomStyle(totlOfficialRange);

                        var totlOfficialWorkedRange = workSheet.Cells[row,columns - 2,row + 1,columns - 2];
                        ApplyCustomStyle(totlOfficialWorkedRange);

                        var totalWoringRange = workSheet.Cells[row,columns,row + 1,columns];
                        ApplyCustomStyle(totalWoringRange);
                    }

                    //workSheet.Row(row + 1).Style.Border.Bottom.Style = ExcelBorderStyle.Thick;
                    workSheet.Cells[row + 1,1,row + 1,workSheet.Dimension.Columns].Style.Border.Bottom.Style = ExcelBorderStyle.Thick;

                }


                /* Centralizing center cells*/
                ExcelRange centersCellsRange = null;

                if(ddlRptType.SelectedValue.Trim() == "D")
                {
                    centersCellsRange = workSheet.Cells[3,3,workSheet.Dimension.Rows,columns];
                }
                else
                {
                    centersCellsRange = workSheet.Cells[3,3,workSheet.Dimension.Rows,columns - 3];
                }


                centersCellsRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center; // Alignment is center
                centersCellsRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                GetHighlightNegatives(workSheet);
                workSheet.Cells.AutoFitColumns();
            }




        }
    }

    private void GetHighlightNegatives(ExcelWorksheet subSheet)
    {
        var formulaAddress = new ExcelAddress(subSheet.Dimension.Address);

        var _absentCond = subSheet.ConditionalFormatting.AddEqual(formulaAddress);

        _absentCond.Formula = @"-".ToDQuote();
        _absentCond.Style.Fill.PatternType = ExcelFillStyle.Solid;
        _absentCond.Style.Fill.BackgroundColor.Color = Color.Pink;



        //var _adjustmentCond = subSheet.ConditionalFormatting.AddEqual(formulaAddress);

        //_adjustmentCond.Formula = @"Adj".ToDQuote();
        //_adjustmentCond.Style.Fill.PatternType = ExcelFillStyle.Solid;
        //_adjustmentCond.Style.Fill.BackgroundColor.Color = ColorTranslator.FromHtml("#FDE9D9");




        var _sundayCond = subSheet.ConditionalFormatting.AddEqual(formulaAddress);
        _sundayCond.Style.Fill.PatternType = ExcelFillStyle.Solid;
        _sundayCond.Style.Fill.BackgroundColor.Color = Color.LightGray;
        _sundayCond.Formula = "S".ToDQuote();





        var _holidayCond = subSheet.ConditionalFormatting.AddEqual(formulaAddress);
        _holidayCond.Style.Fill.PatternType = ExcelFillStyle.Solid;

        _holidayCond.Style.Fill.BackgroundColor.Color = ColorTranslator.FromHtml("#7CFC00");
        _holidayCond.Formula = "H".ToDQuote();

        var _adjustCond2 = subSheet.ConditionalFormatting.AddContainsText(formulaAddress);
        _adjustCond2.Text = @"(Adj)";
        _adjustCond2.StopIfTrue = true;
        _adjustCond2.Style.Fill.PatternType = ExcelFillStyle.Solid;
        _adjustCond2.Style.Fill.BackgroundColor.Color = ColorTranslator.FromHtml("#FDE9D9");



        _absentCond.Priority = 1;
        //_adjustmentCond.Priority=2;
        _sundayCond.Priority = 3;
        _holidayCond.Priority = 4;
        _adjustCond2.Priority = 5;
    }

    /// <summary>
    /// For Applying Custom Style (e.g. Horizontal Alignment etc) to the selected Cells Range
    /// </summary>
    /// <param name="empnoRange">Selected Cells Range</param>
    private void ApplyCustomStyle(ExcelRange empnoRange)
    {
        empnoRange.Merge = true;
        empnoRange.Style.Font.Size = 7.5f;
        empnoRange.Style.Font.Bold = true; //Font should be bold
        empnoRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center; // Alignment is center
        empnoRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
    }

    private DataTable GetTimeSpanDt()
    {
        DataTable _tsDt = new DataTable();
        DataColumn _col = new DataColumn("emp_no",typeof(string));
        _col.AllowDBNull = true;
        _col.DefaultValue = null;
        _tsDt.Columns.Add(_col);

        _col = new DataColumn("Name",typeof(string));
        _col.AllowDBNull = true;
        _col.DefaultValue = null;
        _tsDt.Columns.Add(_col);

        _col = new DataColumn("Department",typeof(string));
        _col.AllowDBNull = true;
        _col.DefaultValue = null;
        _tsDt.Columns.Add(_col);


        _col = new DataColumn("Shift",typeof(string));
        _col.AllowDBNull = true;
        _col.DefaultValue = null;
        _tsDt.Columns.Add(_col);


        //var diffDays = Enumerable.Range(1,DateTime.DaysInMonth(year,month)).Except(diff);


        for(int i = 0;i < daysToInclude.Count();i++)
        {
            //_col = new DataColumn(diffDays.ElementAt(i).ToString(),typeof(string));
            var _dt = new DateTime(year,month,daysToInclude.ElementAt(i));
            string colName = string.Concat(CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedDayName(_dt.DayOfWeek),"-",daysToInclude.ElementAt(i).ToStringWithPadding("00"));
            //_col = new DataColumn(diffDays.ElementAt(i).ToString(),typeof(string));
            _col = new DataColumn(colName,typeof(string));
            _col.AllowDBNull = true;
            _col.DefaultValue = null;
            _tsDt.Columns.Add(_col);
        }
        //}
        //else
        //{
        //    for(int day = 1;day <= DateTime.DaysInMonth(year,month);day++)
        //    {

        //        _col = new DataColumn(day.ToString(),typeof(string));
        //        _col.AllowDBNull = true;
        //        _col.DefaultValue = null;
        //        _tsDt.Columns.Add(_col);
        //    }
        //}



        _col = new DataColumn("OfficialTotalHourse",typeof(string));
        _col.AllowDBNull = true;
        _tsDt.Columns.Add(_col);

        _col = new DataColumn("OfficialWorkedHourse",typeof(string));
        _col.AllowDBNull = true;
        _tsDt.Columns.Add(_col);

        _col = new DataColumn("EmpTotalWorkingHourse",typeof(string));
        _col.AllowDBNull = true;
        _tsDt.Columns.Add(_col);



        return _tsDt;
    }
    protected void btnreset_Click(object sender,EventArgs e)
    {
        Response.Redirect(Request.RawUrl,false);
        Context.ApplicationInstance.CompleteRequest();

    }


    protected void dept_CheckedChanged(object sender,EventArgs e)
    {
        ResetControlsCityWise();
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtEmpDescription.Enabled = StateHelper.user_role == "021" ? false : true;
    }
    protected void emp_CheckedChanged(object sender,EventArgs e)
    {
        ResettControlEmpWise();
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtEmpDescription.Enabled = StateHelper.user_role == "021" ? false : true;
    }
    private void ResettControlEmpWise()
    {
        lblCity.InnerText = "Employee";
        lblCity.Visible = true;
        ddlCity.Visible = false;

        spanCity.Visible = false;
        txtEmpDescription.Text = "";
        txtEmpCode.Text = "";
        ddlDepartment.Visible = false;
        txtEmpDescription.Visible = true;
        txtEmpCode.Visible = true;
        rfvddlCity.Enabled = false;
        rfvEmp.Enabled = true;

        spanDepartment.Visible = false;
    }
    private void ResetControlsCityWise()
    {
        lblCity.InnerText = "City";
        lblCity.Visible = false;
        spanCity.Visible = true;
        //ddlDepartment.SelectedValue = "00";
       // cddDdlDepartments.SelectedValue = "00";
        cddDdlCity.SelectedValue = "00";
        ddlDepartment.Visible = true;

        ddlCity.Visible = true;
        spanDepartment.Visible = true;

        txtEmpDescription.Visible = false;
        txtEmpCode.Visible = false;
        rfvddlCity.Enabled = true;
        rfvEmp.Enabled = false;
    }
    protected void txtempdesc_TextChanged(object sender,EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtEmpDescription.Text.Trim());
            if(result != null)
            {
                if(result.Length == 2)
                {


                    if(result[0].Split('~').Count() == 2)
                    {
                        if(LCS.CheckEmployeeExistence(result[0].Split('~')[1],result[1]))
                        {
                            txtEmpDescription.Text = result[0].Split('~')[1];
                            txtEmpCode.Text = result[1];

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
        txtEmpDescription.Clear();
        txtEmpCode.Clear();
        txtEmpDescription.Focus();
    }
    //protected void ddlYear_SelectedIndexChanged(object sender,EventArgs e)
    //{
    //    if(int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
    //    {
    //        LCS.BindMonthDropDown(ddlMonth);
    //    }
    //    else
    //    {
    //        LCS.BindMonthDropDown(ddlMonth,StateHelper.workingdate.Month);
    //    }
    //}
    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = DAL.ExecuteDataTable(con, CommandType.Text, " SELECT PDID, PDName FROM hr_parentdepartment ");

            DataRow row = ParentDeptList.NewRow();

            row[1] = "Please Select";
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


            ddlDepartment.DataTextField = "FullName";
            ddlDepartment.DataValueField = "SDID";
            ddlDepartment.DataSource = SubDeptList;
            ddlDepartment.DataBind();


        }
    }
    protected void ddlPdept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}