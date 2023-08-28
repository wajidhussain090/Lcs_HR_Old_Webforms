using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.IO;
using System.Web.Services;
using AjaxControlToolkit;

public partial class Attendance: Page
{
    private int year;
    private int month;

    string page_id = "";
    protected void Page_PreInit(object sender,EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Attendance Report";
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
                    BindParentDept();
                  //  bindCombo(ddldept);
                    dept_CheckedChanged(null,null);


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
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth,StateHelper.workingdate.Month);
    } 

    protected void btnsave_Click(object sender,EventArgs e)
    {
        try
        {
           
                using (var _connection = DAL.GetConnection())
            {
                year = int.Parse(ddlYear.SelectedValue);
                month = int.Parse(ddlMonth.SelectedValue);
                AttendanceCalculator _attendanceCalc = null;
                if ((Export)ddlExport.SelectedIndex == Export.PDF)
                {
                    if (rbDepartmetWise.Checked)
                {
                    if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                    {
                        //  _attendanceCalc =
                        //new AttendanceCalculator(year,month,
                        //    LogsDataMode.DepartmentWise,ddldept.SelectedValue.Trim(),
                        //    true,_connection);

                        if ( ddlPdept.SelectedValue != "0")
                        {
                            _attendanceCalc =
                          new AttendanceCalculator(year, month,
                              LogsDataMode.DepartmentWise, ddldept.SelectedValue,
                              true, _connection, ddlCity.SelectedValue, false, -1, -1, int.Parse(ddlCity.SelectedValue), int.Parse(ddlPdept.SelectedValue));
                        }

                        else if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                        {
                            _attendanceCalc =
                          new AttendanceCalculator(year, month,
                              LogsDataMode.CityWise, ddlCity.SelectedValue,
                              true, _connection, ddlCity.SelectedValue);
                        }
                    }
                    else
                    {
                        throw new ArgumentException("Select City");
                    }

                }
                else
                {
                    _attendanceCalc =
                 new AttendanceCalculator(year,month,
                     LogsDataMode.EmployeeWise,txtempcode.Text.Trim(),
                     true,_connection);
                }

                _attendanceCalc.ProcessAttendance();
                
                    ReportsClass rptClass = new ReportsClass(
                           null,
                           @"Rpts\attendance.rpt",
                           string.Format("Employee Attendance Report ({0},{1})", ddlMonth.SelectedItem.Text, ddlYear.SelectedItem.Text),
                           "Leopards Courier Service Pvt. Ltd",
                           (Export)ddlExport.SelectedIndex,
                           Response);
                    int days = 0;
                rptClass.CrystallParameters.Add("year",year);
                rptClass.CrystallParameters.Add("month",month);
                if(month-1==0)
                {
                        days = DateTime.DaysInMonth(year - 1, 12);
                        rptClass.CrystallParameters.Add("MonthDiff",12);
                        rptClass.CrystallParameters.Add("yearDiff",year-1);
                        
                }
                else
                {
                        days = DateTime.DaysInMonth(year, month - 1);
                        rptClass.CrystallParameters.Add("MonthDiff",month-1);
                        rptClass.CrystallParameters.Add("yearDiff",year);
                 }

                    //rptClass.CrystallParameters.Add("InTime","");
                    //rptClass.CrystallParameters.Add("OutTime","");
                    //rptClass.CrystallParameters.Add("Shift Name","");
                rptClass.CrystallParameters.Add("tempHolidays", _attendanceCalc.TempHoliday);
                rptClass.CrystallParameters.Add("tempSunday", _attendanceCalc.ReportPerameterSubday);
                rptClass.CrystallParameters.Add("mondays", days);
                rptClass.CrystallParameters.Add("Holidays",_attendanceCalc.GetHolidaysJointStr());
                rptClass.CrystallParameters.Add("Leaves",_attendanceCalc.GetLeavesJointStr());
                _attendanceCalc.ProcessAjustmentsForReporting();
                
                var resultSet = _attendanceCalc.GetAttendanceFlags().Copy();
                TransformResultSet(resultSet,_connection);

                rptClass.Data = resultSet;
                rptClass.PrintReport();
                }

                else
                {
                    string sqlQuery = $@"SELECT ap.`emp_no` AS EmpNo,p.`NAME`,CONCAT(MONTHNAME(STR_TO_DATE(ap.`Month`, '%m')),'-',ap.`Year`) AS MonthYear 
,ap.`Absents`,ap.`Sundays`,ap.`Holidays`,ap.`Leaves`,ap.`Late`,ap.`HalfDay`,ap.`AvgHrs`,ap.`ruleAbsents`
,ap.`Notout`,ap.`Early`,ap.`adjustmentLate`,ap.`adjustmentAbsent`,ap.`adjustmentRAbsent`
FROM `hr_employeedepartmentdetails` dp
INNER JOIN hr_subdepartment sd ON sd.`SDID`=dp.`DeptCode`
INNER JOIN `hr_employeeattendanceprocess` ap ON ap.`emp_no` = dp.`Emp_No`  AND dp.`ToDate` IS NULL
INNER JOIN `hr_employeepersonaldetail` p ON p.`EMP_NO` = dp.`Emp_No` 
WHERE ap.`Month` = {month} AND ap.`Year` = {year} AND p.`P_CITY_CODE`='{ddlCity.SelectedValue}'";

                    if (rbDepartmetWise.Checked)
                    {   


                        if(!string.IsNullOrEmpty(ddlPdept.SelectedValue) && ddlPdept.SelectedValue!="0")
                        {
                            sqlQuery += $" AND sd.`ParentID`={ddlPdept.SelectedValue} ";
                        }

                        if (!string.IsNullOrEmpty(ddldept.SelectedValue))
                        {
                            if (ddldept.SelectedValue.Trim() != "0")
                            {
                                sqlQuery += $" AND sd.`SDID`  =  {ddldept.SelectedValue.Trim()} ";
                                
                            }
                        }
                    }
                    else if (rbEmployeeWise.Checked)
                    {
                        if (!string.IsNullOrEmpty(txtempdesc.Text.ToString()))
                        {
                            sqlQuery += $" And ap.`emp_no` = '{txtempcode.Text.ToString()}'  ";
                          
                        }
                    }

                    using (var con = DAL.GetConnection())
                    {
                      string fileName =   string.Format("Employee Attendance Report ({0}-{1})", ddlMonth.SelectedItem.Text, ddlYear.SelectedItem.Text);
                        var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
                        if (resultSet.Rows.Count > 0)
                        {
                            LCS.ExportToExcel(resultSet, Response, fileName, Context, "", "");
                        }
                        else
                        {
                            throw new ArgumentException("No record found process attendance first");
                        }
                    }
                  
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
    private void TransformResultSet(DataTable resultSet,MySqlConnection _connection)
    {
        /* Adding new column for Highlighting Deleted Logs by HR */
        resultSet.Columns.Add("AbsentDel", typeof(string));
        resultSet.Columns["AbsentDel"].DefaultValue = "";

        List<string> empsNos = new List<string>();
        string sqlqQuery = @"SELECT att.emp_no,GROUP_CONCAT(CONVERT(DATE_FORMAT(STR_TO_DATE(CONCAT(att.Year,'/',att.Month,'/',att.Day),'%Y/%m/%d'),'%Y/%m/%d'),CHAR) SEPARATOR '|')delDays  FROM hr_employeeattendance att
WHERE att.Status='D' AND  att.Year=2017 AND att.Month=06 AND att.emp_no IN ({0})
GROUP BY att.emp_no;";
        foreach(DataRow row in resultSet.Rows)
        {
            empsNos.Add(row["emp_no"].ToString());
        }

        sqlqQuery = string.Format(sqlqQuery,string.Join(",",empsNos.ToArray()));
        
        //DataTable delDays_dt = DAL.ExecuteDataTable(_connection,CommandType.Text,sqlqQuery);
        // new MySqlParameter("@pEmpNo",string.Join(",",empsNos.ToArray()))


        //List<MySqlParameter> paramaters = new List<MySqlParameter>
        //                                {
        //            new MySqlParameter("@pYear","2017"),
        //            new MySqlParameter("@pMonth","06"),
        //            new MySqlParameter("@pEmpNo","00000000000286")

        //                                };
        DataTable delDays_dt = new DataTable();
        /*try
        {
            MySqlCommand MySqlCommand = new MySqlCommand();
            if (_connection.State != ConnectionState.Open)
                _connection.Open();
            MySqlCommand.Connection = _connection;
            MySqlCommand.CommandText = "sp_getEmp_Dates";
            MySqlCommand.CommandType = CommandType.StoredProcedure;
            MySqlCommand.CommandTimeout = 6000000;
            MySqlCommand.Parameters.AddWithValue("@pYear", "2017");
            MySqlCommand.Parameters.AddWithValue("@pMonth", "05");
            MySqlCommand.Parameters.AddWithValue("@pEmpNo", "00000000000286");
            MySqlDataAdapter MySqlDataAdapter = new MySqlDataAdapter(MySqlCommand);
            
            MySqlDataAdapter.Fill(delDays_dt);
            MySqlCommand.Parameters.Clear();
        }
        catch (Exception ex)
        {
            string a = "";
            a = ex.Message;
        }*/

        try
        {
            MySqlDataAdapter MySqlDataAdapter = new MySqlDataAdapter();
            MySqlDataAdapter.SelectCommand = new MySqlCommand("", new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString));
            MySqlDataAdapter.SelectCommand.CommandType = CommandType.Text;
            MySqlDataAdapter.SelectCommand.CommandText = @"SELECT att.emp_no,GROUP_CONCAT(CONVERT(DATE_FORMAT(STR_TO_DATE(CONCAT(att.Year,'/',att.Month,'/',att.Day),'%Y/%m/%d'),'%Y/%m/%d'),CHAR) SEPARATOR '|')delDays  FROM hr_employeeattendance att
WHERE att.Status='D' AND  att.Year=2017 AND att.Month=05 AND att.emp_no IN (" + string.Join(",", empsNos.ToArray()) + ") GROUP BY att.emp_no;";

            /*MySqlCommand MySqlCommand = new MySqlCommand();
            if (_connection.State != ConnectionState.Open)
                _connection.Open();
            MySqlCommand.Connection = _connection;
            MySqlCommand.CommandText = "sp_getEmp_Dates";
            MySqlCommand.CommandType = CommandType.StoredProcedure;
            MySqlCommand.CommandTimeout = 6000000;
            MySqlCommand.Parameters.AddWithValue("@pYear", "2017");
            MySqlCommand.Parameters.AddWithValue("@pMonth", "05");
            MySqlCommand.Parameters.AddWithValue("@pEmpNo", "00000000000286");*/
            
            MySqlDataAdapter.Fill(delDays_dt);
            //MySqlCommand.Parameters.Clear();
        }
        catch (Exception ex)
        {
            string a = "";
            a = ex.Message;
        }

        //DataTable delDays_dt = DAL.ExecuteDataTable(_connection,CommandType.StoredProcedure, "sp_getEmp_Dates", paramaters.ToArray());
        
        delDays_dt.PrimaryKey = new DataColumn[] { delDays_dt.Columns["emp_no"] };
        
        if(delDays_dt != null)
        {
            if(delDays_dt.Rows.Count > 0)
            {
                for(int rowCount = 0;rowCount < resultSet.Rows.Count;rowCount++)
                {
                    var row = delDays_dt.Rows.Find(resultSet.Rows[rowCount]["emp_no"].ToString());
                    if(row != null)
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
        /*sqlqQuery = @"SELECT distinct perDet.EMP_NO emp_no,GetDateFormatted(perDet.APPOINT_DATE)appDt,perDet.generate_salary G_Sal ,
IF((YEAR(perDet.APPOINT_DATE)= @year and MONTH(perDet.APPOINT_DATE)=@month),'Y','N')hightAppDate
FROM hr_employeepersonaldetail perDet INNER JOIN hr_employeeshifttimings empShifts ON perDet.EMP_NO = empShifts.Emp_No
WHERE empShifts.FromDate<=@date ";*/

        string date = year.ToString() + "-" + month.ToString() + "-25";// +DateTime.DaysInMonth(year, month);
        sqlqQuery = @"SELECT distinct perDet.EMP_NO emp_no,GetDateFormatted(perDet.APPOINT_DATE)appDt,perDet.generate_salary G_Sal ,
IF((YEAR(perDet.APPOINT_DATE)= " + year + " and MONTH(perDet.APPOINT_DATE)=" + month + @"),'Y','N')hightAppDate
FROM hr_employeepersonaldetail perDet INNER JOIN hr_employeeshifttimings empShifts ON perDet.EMP_NO = empShifts.Emp_No
inner join hr_employeedepartmentdetails dd on dd.Emp_No = perDet.EMP_NO and dd.Todate is null
WHERE empShifts.FromDate<='" + date + "' and dd.FromDate <='" + date + "' and perDet.EMP_STATUS = 'A' AND perDet.APPOINT_DATE <= '" + date + "' ";

        /*List<MySqlParameter> _params = new List<MySqlParameter>();
        _params.Add(new MySqlParameter("@date", year.ToString() + "-" + month.ToString() + "-" + DateTime.DaysInMonth(year, month)));//year.ToString() + "-" + month.ToString() + "-" + (DateTime.DaysInMonth(year, month)).ToString));
        _params.Add(new MySqlParameter("@year",year));
        _params.Add(new MySqlParameter("@month",month));*/


        if (rbDepartmetWise.Checked)
        {
            //_params.Add(new MySqlParameter("@deptID",ddldept.SelectedValue.Trim()));
            sqlqQuery += " and dd.DeptCode =" + ddldept.SelectedValue.Trim();
        }
        else
        {
            //_params.Add(new MySqlParameter("@empNo",txtempcode.Text.Trim()));
            sqlqQuery += " and perDet.EMP_NO=" + txtempcode.Text.Trim();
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

        //empAppDate_dt = DAL.ExecuteDataTable(_connection, CommandType.Text, query);
        //empAppDate_dt = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlqQuery, _params.ToArray());
        //empAppDate_dt = DAL.ExecuteDataTable(_connection,CommandType.Text,sqlqQuery);
        
        empAppDate_dt.PrimaryKey = new DataColumn[] { empAppDate_dt.Columns["emp_no"] };
        resultSet.Merge(empAppDate_dt,false,MissingSchemaAction.AddWithKey);

    }
    protected void btnreset_Click(object sender,EventArgs e)
    {
        Response.Redirect(Request.RawUrl,false);
        Context.ApplicationInstance.CompleteRequest();

    }
    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if(ddl.ID == ddldept.ID)
        {
            dt = LCS.GetDepartments(DAL.GetConnection(),true);
        }

        ddl.DataSource = dt;
        ddl.DataTextField = dt.Columns[1].ToString();
        ddl.DataValueField = dt.Columns[0].ToString();
        ddl.DataBind();
    }

    protected void dept_CheckedChanged(object sender,EventArgs e)
    {
        lblvouchertype.InnerText = "Department";
      //  ddldept.SelectedValue = "00";
        ddldept.Visible = true;
        txtempdesc.Visible = false;
        txtempcode.Visible = false;
        rfvdept.Enabled = true;
        rfvemp.Enabled = false;
        rowciyt.Visible = true;
        rowPdept.Visible = true;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
    }
    protected void emp_CheckedChanged(object sender,EventArgs e)
    {
        lblvouchertype.InnerText = "Employee";
        txtempdesc.Text = "";
        txtempcode.Text = "";
        ddldept.Visible = false;
        txtempdesc.Visible = true;
        txtempcode.Visible = true;
        rfvdept.Enabled = false;
        rfvemp.Enabled = true;
        rowciyt.Visible = false;
        rowPdept.Visible = false;
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
        txtempdesc.Enabled = StateHelper.user_role == "021" ? false : true;
    }
    protected void txtempdesc_TextChanged(object sender,EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtempdesc.Text.Trim());
            if(result != null)
            {
                if(result.Length == 2)
                {


                    if(result[0].Split('~').Count() == 2)
                    {
                        if(LCS.CheckEmployeeExistenceInactive(result[0].Split('~')[1],result[1]))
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

    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList =DAL.ExecuteDataTable(con,CommandType.Text, " SELECT PDID, PDName FROM hr_parentdepartment ");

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
            

            ddldept.DataTextField = "FullName";
            ddldept.DataValueField = "SDID";
            ddldept.DataSource = SubDeptList;
            ddldept.DataBind();


        }
    }
    protected void ddlYear_SelectedIndexChanged(object sender,EventArgs e)
    {
        if(int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
        {
            LCS.BindMonthDropDown(ddlMonth);
        }
        else
        {
            LCS.BindMonthDropDown(ddlMonth,StateHelper.workingdate.Month);
        }
    }



    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city where Code in ({0})", StateHelper.usercities));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();
    }

    protected void ddlPdept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}