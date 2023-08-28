using MySql.Data.MySqlClient;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Dapper;
using System.Configuration;
using System.Data;

public partial class CompleteAttendenceAdjustment : System.Web.UI.Page
{
    string page_id = "";
    private int _Holidays;
    private int NoOfSundays;
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "BUlk Present Mark";
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        for (int i = DateTime.Now.Year; i >= 2019; i--)
        {
            ListItem item = new ListItem(i.ToString(), i.ToString());
            ddlYear.Items.Add(item);
            ddlYearAbsent.Items.Add(item);
        }
        System.Data.DataRow dr = LCS.checkrights("003", "006", "012"); page_id = "003006012";
        if (dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
            StateHelper.isAdmin = dr[3].ToString();
        }
        else
        {
            Response.Redirect("~/home.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
        divBulkAbsent.Visible = (StateHelper.isAdmin != null && StateHelper.isAdmin == "1") ||  StateHelper.userid == "044" || StateHelper.userid == "127" ? true : false;
        if (StateHelper.Insert == "1")
        {
            btnupload.Enabled = true;
        }
        else
        {
            btnupload.Enabled = false;
        }

        if (!IsPostBack)
        {


           
            _FromDate.SelectedDate = StateHelper.workingdate;
            _ToDate.SelectedDate = StateHelper.workingdate;
        }
        else
        {

            if (Request[txtFromDate.UniqueID]!=null && Request[txtFromDate.UniqueID].Length > 0)
            {
                txtFromDate.Text = Request[txtFromDate.UniqueID];
                _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
            }

            if (Request[txtToDate.UniqueID] != null && Request[txtToDate.UniqueID].Length > 0)
            {
                txtToDate.Text = Request[txtToDate.UniqueID];
                _ToDate.SelectedDate = DateTime.Parse(Request[txtToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
            }
        }



     
    }
    int[] _DaysInMonth;
    protected  void btnupload_Click(object sender, EventArgs e)
    {
        
        try
        {

            var year = int.Parse(ddlYear.SelectedValue);
            var month = int.Parse(ddlMonth.SelectedValue);

            var tempYear = year;
            var tempMonth = month - 1;

            var from = month-1 == 0 ? new DateTime(year-1,12,26) : new DateTime(year, month - 1, 26) ; 
            var to = new DateTime(year, month, 25);

           


            var uid = StateHelper.userid;
            var loc = StateHelper.LocationID;

          
            string ext = Path.GetExtension(file.FileName);

            if (new List<string> { ".xls", ".xlsx" }.Contains(ext))
            {
                List<MarkPresentData> empNos = new List<MarkPresentData>();
                var BugyempNos = new List<MarkAbsentData>();
                using (var package = new ExcelPackage(file.FileContent))
                {
                    var currentSheet = package.Workbook.Worksheets;
                    var workSheet = currentSheet.First();
                    var noOfCol = workSheet.Dimension.End.Column;
                    var noOfRow = workSheet.Dimension.End.Row;
                    //if (noOfRow>50)
                    //{
                    //    message("File Exist more then 50 Records!", true);
                    //   return;
                    //}
                  
                    for (int i = 1; i <= noOfRow; i++)
                    {

                        string ENo = workSheet.Cells[i, 1].Value == null ? string.Empty : workSheet.Cells[i, 1].Value.ToString();
                      //  int wd = workSheet.Cells[i, 2].Value == null ? 0 : Convert.ToInt32( workSheet.Cells[i, 2].Value);
                        int n;
                        bool isNumeric = int.TryParse(ENo, out n);
                        if (ENo != null && isNumeric)
                        {
                            ENo = ENo.PadLeft(14, '0');
                          
                            empNos.Add(new MarkPresentData {EmpNo= ENo });
                        }
                        else
                        {
                            MarkAbsentData objBEmp = new MarkAbsentData();
                            objBEmp.EmpNo = ENo;
                            BugyempNos.Add(objBEmp);

                        }
                    }
                    if (BugyempNos.Count > 0)
                    {
                        hNote.Visible = true;
                        hNote.InnerHtml = "These Employess Present not marked Please Review File or Contact With IT Department!";
                        dgvBugyEmp.DataSource = BugyempNos;
                        dgvBugyEmp.DataBind();
                    }
                }

                using (MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString))
                {
                    con.Open();

                  /*  int noofdays = DateTime.DaysInMonth(year, month);
                    _Holidays = (LCS.GetHolidaysCityWise(con, int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), loc, true)).Count;
                    NoOfSundays = LCS.NumberOfParticularDaysInMonth(year, month, DayOfWeek.Sunday);
                  */
                    int rs = 0;
                    for (int i = 0; i < empNos.Count(); i++)
                    {
                        tempYear = year;
                        tempMonth = month - 1;
                        if (month - 1 == 0)
                        {
                            tempYear = year - 1;
                            tempMonth = 12;
                        }
                        string query = string.Empty;
                           
                            query = $@"DELETE FROM hr_employeeattandenceadjust WHERE DATE(adjustmentDate) Between @from and @to AND adjustmentType = 'A'  AND emp_no = @empnos;
                              
                                INSERT INTO hr_employeeattandenceadjust
                                SELECT xc.emp_no, ddt AS adjusmentdate, 'A' AS adjustmentType, @pYear AS YEAR, @pMonth AS MONTH , CONCAT('Bulk Adjustment ',{month-1},'-',@pMonth,'-',@pYear) AS reason, 
                                @pUser AS createdby, NOW() AS createddate, @pUser AS updatedby, NOW() AS updateddate
                                FROM 
                                (
                                SELECT emp_no, APPOINT_DATE, ddt FROM 
                                (
                                SELECT emp_no, APPOINT_DATE, 1 AS aa FROM hr_employeepersonaldetail WHERE left_date IS NULL  AND emp_no = @empnos -- AND P_CITY_CODE = @pCityCode
                                ) AS xb
                                INNER JOIN 
                                (
                                SELECT a, ddt FROM(";

                            int loopEnd = 0;
                            int loopStartFrom = 0;
                           
                            if (rdMonthWise.Checked)
                            {
                            //loopEnd = DateTime.DaysInMonth(year, month);
                            _DaysInMonth = LCS.GetListOfDayss(to, from);
                            loopEnd = _DaysInMonth.Count();
                            }
                            if (rdDateWise.Checked)
                            {
                          //  loopEnd = Convert.ToDateTime(_ToDate.SelectedDate.Value.Date).Day; //(Convert.ToDateTime(_ToDate.SelectedDate.Value.Date) - Convert.ToDateTime(_FromDate.SelectedDate.Value.Date)).TotalDays;
                          //  loopStartFrom = Convert.ToDateTime(_FromDate.SelectedDate.Value.Date).Day;
                           
                            _DaysInMonth = LCS.GetListOfDayss(Convert.ToDateTime(_ToDate.SelectedDate.Value.Date), Convert.ToDateTime(_FromDate.SelectedDate.Value.Date));
                            loopEnd = _DaysInMonth.Count();
                            from = Convert.ToDateTime(_FromDate.SelectedDate.Value.Date);
                            to = Convert.ToDateTime(_ToDate.SelectedDate.Value.Date);
                            tempMonth = Convert.ToDateTime(_FromDate.SelectedDate.Value.Date).Month;
                            tempYear = Convert.ToDateTime(_FromDate.SelectedDate.Value.Date).Year;

                            
                        }


                           var day = 0;
                            for (int j = loopStartFrom; j < loopEnd; j++)
                            {
                                day=new DateTime(tempYear, tempMonth, ((int[])_DaysInMonth)[j]).Day;
                                
                                query += $@"SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT({tempYear},'-',{tempMonth},'-0{day}'))) AS b,
                                (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = {tempYear} AND MONTH = {tempMonth} AND DATE(CONCAT({tempYear},'-',{tempMonth},'-0{day}'))
                                BETWEEN fromdate AND todate AND Holiday_flag = 'ALL') AS c, DATE(CONCAT({tempYear},'-',{tempMonth},'-0{day}')) AS ddt UNION ";

                                if(day >= DateTime.DaysInMonth(tempYear, tempMonth))
                                {
                                tempMonth=month;
                                tempYear = year;
                                }
                                
                            }
                            query = query.Remove(query.LastIndexOf('U')).TrimEnd();

                            /*   SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-01'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-01')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-01')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-02'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-02')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-02')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-03'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-03')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-03')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-04'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-04')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-04')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-05'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-05')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-05')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-06'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-06')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-06')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-07'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-07')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-07')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-08'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-08')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-08')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-09'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-09')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-09')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-10'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-10')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-10')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-11'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-11')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-11')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-12'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-12')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-12')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-13'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-13')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-13')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-14'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-14')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-14')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-15'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-15')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-15')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-16'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-16')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-16')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-17'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-17')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-17')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-18'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-18')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-18')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-19'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-19')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-19')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-20'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-20')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-20')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-21'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-21')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-21')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-22'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-22')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-22')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-23'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-23')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-23')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-24'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-24')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-24')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-25'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-25')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-25')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-26'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-26')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-26')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-27'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-27')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-27')) AS ddt UNION 
                               SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-28'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-28')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-28')) AS ddt";
                           if (DateTime.DaysInMonth(year, month) >= 29)
                               query += @"  UNION SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-29'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-29')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-29')) AS ddt ";
                           if (DateTime.DaysInMonth(year, month) >= 30)
                               query += @"  UNION SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-30'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-30')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-30')) AS ddt ";
                           if (DateTime.DaysInMonth(year, month) == 31)
                               query += @"  UNION SELECT 1 AS a, DAYOFWEEK(DATE(CONCAT(@pYear,'-',@pMonth,'-31'))) AS b, (SELECT 1 FROM hr_gazetted_holidays WHERE YEAR = @pYear AND MONTH = @pMonth AND DATE(CONCAT(@pYear,'-',@pMonth,'-31')) BETWEEN fromdate AND todate) AS c, DATE(CONCAT(@pYear,'-',@pMonth,'-31')) AS ddt ";
                           */
                            query += $@"  ) AS xd WHERE b <> 1 AND c IS NULL
                                ) AS xbb ON xb.aa = xbb.a AND xbb.ddt IS NOT NULL WHERE ddt >= APPOINT_DATE
                                ) AS xc 
                                LEFT JOIN 
                                (
                                SELECT DISTINCT emp_no, DATE(CONCAT(YEAR,'-',MONTH,'-',DAY)) AS dt FROM hr_employeeattendance WHERE Date(`CHECKTIME`) Between '{from.ToString("yyyy-MM-dd")}'  AND '{to.ToString("yyyy-MM-dd")}' AND Emp_no =@empnos
                                ) ax ON ax.emp_no = xc.emp_no AND xc.ddt = ax.dt 
                                WHERE ax.dt IS NULL 
                               -- ORDER BY ddt ASC Limit @limitDays
                                ; 

                                SELECT Count(*) FROM `hr_employeeattandenceadjust` WHERE DATE(adjustmentDate) between '{from.ToString("yyyy-MM-dd")}' and '{to.ToString("yyyy-MM-dd")}' AND adjustmentType = 'A' And emp_no = @empnos;";

                        rs +=  con.Execute(query, new { @pYear = year, @pMonth = month, @pUser = uid,@from=from.ToString("yyyy-MM-dd"),@to=to.ToString("yyyy-MM-dd"), @pCityCode = loc, @empnos = empNos[i].EmpNo }, commandTimeout: int.MaxValue);
                    }
                    con.Close();
                    rs = rs > 0 ? rs / 2 : rs;
                    message(rs.ToString() + " Records Entered Successfully for Attendance Adjusted of Given Employees", false);

                }
            }
            else
            {

            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Something Went wrong Contact IT Department", true);
        }
    }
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
    protected void btnUploadAbsent_Click(object sender, EventArgs e)
    {
        try
        {

            var year = int.Parse(ddlYearAbsent.SelectedValue);
            var month = int.Parse(ddlMonthAbsent.SelectedValue);


            var from = month - 1 == 0 ? new DateTime(year - 1, 12, 26) : new DateTime(year, month - 1, 26);
            var to = new DateTime(year, month, 25);

            var uid = StateHelper.userid;
            var loc = StateHelper.LocationID;

            string ext = Path.GetExtension(FileUploadAbsent.FileName);

            if (new List<string> { ".xls", ".xlsx" }.Contains(ext))
            {
                List<MarkAbsentData> dict = new List<MarkAbsentData>();
                List<MarkAbsentData> BugyEmployess = new List<MarkAbsentData>();
                // var empNos = new List<string>();

                using (var package = new ExcelPackage(FileUploadAbsent.FileContent))
                {
                    var currentSheet = package.Workbook.Worksheets;
                    var workSheet = currentSheet.First();
                    var noOfCol = workSheet.Dimension.End.Column;
                    var noOfRow = workSheet.Dimension.End.Row;
                    for (int i = 1; i <= noOfRow; i++)
                    {
                        int n;
                        string empNo = workSheet.Cells[i, 1].Value==null?string.Empty: workSheet.Cells[i, 1].Value.ToString();
                        string Date = workSheet.Cells[i, 2].Value==null?string.Empty: workSheet.Cells[i, 2].Value.ToString();
                        DateTime dt = DateTime.Now;
                        bool isDateCorrect = DateTime.TryParse(Date, out dt);
                        isDateCorrect = dt.Month == month && dt.Year == year ? true : false;
                        //bool isDateCorrect = Convert.ToDateTime(Date).Month == month && Convert.ToDateTime(Date).Year == year ? true : false;
                        bool isNumeric = int.TryParse(empNo, out n);
                        if (isNumeric)
                        {

                            if (!string.IsNullOrEmpty(empNo))
                            {
                                MarkAbsentData objAbs = new MarkAbsentData();
                                objAbs.EmpNo = empNo.PadLeft(14, '0'); ;
                                objAbs.AdjDate = Date;
                                dict.Add(objAbs);
                            }
                        }
                        else
                        {
                            MarkAbsentData objBEmp = new MarkAbsentData();
                            objBEmp.EmpNo = !string.IsNullOrEmpty(empNo)  ? empNo: string.Empty;
                            objBEmp.AdjDate = !string.IsNullOrEmpty(Date) ? Date : string.Empty;
                            BugyEmployess.Add(objBEmp);
                        }
                    }
                    if (BugyEmployess.Count > 0)
                    {
                        hNote.Visible = true;
                        dgvBugyEmp.DataSource = BugyEmployess;
                        dgvBugyEmp.DataBind();
                    }

                }

                using (MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString))
                {
                    try
                    {

                    
                    var query = $@"DELETE FROM hr_employeeattandenceadjust  WHERE DATE(adjustmentDate) BETWEEN '{from.ToString("yyyy-MM-dd")}' AND '{to.ToString("yyyy-MM-dd")}'  AND emp_no = @empnos AND DATE(`adjustmentDate`) = @adjDate;
                                   DELETE FROM hr_employeeattendance        where Date(CHECKTIME)      BETWEEN '{from.ToString("yyyy-MM-dd")}' AND '{to.ToString("yyyy-MM-dd")}'  and emp_no=@empnos   AND Date(CHECKTIME)= @adjDate;
                                   DELETE FROM hr_mobileappattendence       WHERE DATE(CreationDate)   BETWEEN '{from.ToString("yyyy-MM-dd")}' AND '{to.ToString("yyyy-MM-dd")}'  AND EmpNo=@empnos    AND DATE(CreationDate)=@adjDate; ";
                    
                    con.Open();
                    int rs = 0;
                    for (int i = 0; i < dict.Count; i++)
                    {
                        rs += con.Execute(query, new { @pYear = year, @pMonth = month, @empnos = dict[i].EmpNo, @adjDate = dict[i].AdjDate }, commandTimeout: int.MaxValue);
                    }

                    con.Close();
                    message(rs.ToString() + " Records Entered Successfully for Attendance Adjusted of Given Employees", false);
                    }
                    catch (Exception ex)
                    {

                    }

                }
            }
            else
            {

            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Something Went wrong Contact IT Department", true);
        }
    }
    protected void monthWise_CheckedChanged(object sender, EventArgs e)
    {
        divDateWise.Visible = false;
        divMonthWise.Visible = true;

    }
    protected void dateWise_CheckedChanged(object sender, EventArgs e)
    {
        divDateWise.Visible = true;
        divMonthWise.Visible = false;
    }
}

class MarkAbsentData
{
    public string EmpNo { get; set; }
    public string AdjDate { get; set; }
}

class MarkPresentData
{
    public string EmpNo { get; set; }
    public int WD { get; set; }
}