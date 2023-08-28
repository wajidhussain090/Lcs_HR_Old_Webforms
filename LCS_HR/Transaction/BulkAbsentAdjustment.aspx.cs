using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Globalization;

public partial class BulkAbsentAdjustment: Page
{
    private int __year;
    string page_id = "";
    int rowsdeleted = 0;
    private int __month;
    protected void Page_PreInit(object sender,EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Bulk Absent Adjustment";
        DataRow dr = LCS.checkrights("003","006","009");
        page_id = "003006009";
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
        btnDeleteLogs.Enabled = false;

        if(Editmode.Value == "0")
        {
            if(StateHelper.Insert == "1")
            {
                btnDeleteLogs.Enabled = true;
            }
        }
    }

    #endregion
    protected void Page_Load(object sender,EventArgs e)
    {

        if(Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {

                if(!IsPostBack)
                {
                    reset();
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
    protected void reset()
    {
        Session[page_id] = null;
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth,StateHelper.workingdate.Month);
        Editmode.Value = "0";
        txtEmployeeDescription.Text = "";
        txtEmployeeCode.Text = "";
        SetInitialRow();
        buttonscheck();
    }

    protected void SetInitialRow()
    {
        DataTable empLogs = new DataTable();
        empLogs.Columns.Add("Date");
        empLogs.Columns.Add("chkdate");
        empLogs.Columns.Add("weekDayName");
        empLogs.Columns.Add("Type");


        DataRow dr = empLogs.NewRow();
        dr["Date"] = "";
        dr["chkdate"] = "0";
        dr["weekDayName"] = "";
        dr["Type"] = "";
        empLogs.Rows.Add(dr);

        Session[page_id] = empLogs;
        dg1.DataSource = empLogs;
        dg1.DataBind();
        dg1.Rows[0].Visible = false;
    }
    protected void btnreset_Click(object sender,EventArgs e)
    {
        Session[page_id] = null;
        Response.Redirect(Request.RawUrl,false);
        Context.ApplicationInstance.CompleteRequest();
    }
    private void LogData(MySqlConnection con)
    {
        /* 04-Aug-2016 (B/C Status Column)
          var sqlQuery = @"SELECT 1 FROM hr_employeeattendance he
WHERE attDta.Status<>'D' AND he.emp_no=@emp_no AND he.year=@year and he.month=@month"; */
        var from = __month - 1 == 0 ? new DateTime(__year - 1, 12, 26) : new DateTime(__year, __month - 1, 26);
        var to = new DateTime(__year, __month, 25);


        var sqlQuery = $@"
SELECT
  1
FROM hr_employeeattendance attDta
WHERE attDta.Status<>'D' AND  attDta.emp_no = @emp_no AND DATE(attDta.`CHECKTIME`) BETWEEN '{from}' AND '{to}'
";
        List<MySqlParameter> _mySqlparams = new List<MySqlParameter>()
                { 
                new MySqlParameter("@from",from.ToString("yyyy-MM-dd")),
                new MySqlParameter("@to",to.ToString("yyyy-MM-dd")),
                new MySqlParameter("@emp_no",txtEmployeeCode.Text.Trim())
                };
        var resultSet = DAL.ExecuteScalar(con,CommandType.Text,sqlQuery,_mySqlparams.ToArray());
        if(resultSet != null && resultSet != DBNull.Value)
        {
            /* Recording Changes before delete */

         //   LCS.AuditChanges(con,"hr_employeeattendance","U",_mySqlparams.ToArray());
        }
    }
    protected void btnsave_Click(object sender,EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {

            using(var con = DAL.GetConnection())
            {
                __year = int.Parse(ddlYear.SelectedValue);
                __month = int.Parse(ddlMonth.SelectedValue);

               // ValidatePage(con);
                _transaction = con.BeginTransaction();

                LogData(con);
                InsertDetailData(con);
                _transaction.Commit();
                message(string.Format("{0} log(s) deleted successfully",rowsdeleted.ToString().ToDQuote()),false);
                reset();
                buttonscheck();


            }
        }
        catch(ArgumentException ex)
        {

            try
            {
                if(_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch(Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error in Inserting Data.",true);
            }

            message(ex.Message,true);
        }
        catch(MySqlException ex)
        {
            try
            {
                if(_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch(Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error in Inserting Data.",true);
            }
            ErrorLogger.LogError(ex);
            message("Database Error",true);

        }
        catch(Exception ex)
        {
            try
            {
                if(_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch(Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error in Inserting Data.",true);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error",true);

        }
    }
    private void InsertDetailData(MySqlConnection connection)
    {
        var from = __month - 1 == 0 ? new DateTime(__year - 1, 12, 26) : new DateTime(__year, __month - 1, 26);
        var to = new DateTime(__year, __month, 25);

        List<MySqlParameter> _mySqlparams = new List<MySqlParameter>()
                { 
                new MySqlParameter("@from",from.ToString("yyyy-MM-dd")),
                new MySqlParameter("@to",to.ToString("yyyy-MM-dd")),
                new MySqlParameter("@EMP_NO",txtEmployeeCode.Text.Trim())
                };

        string sqlQuery = "";



        /*04-Aug-2016 (B/C Status Column)
         * sqlQuery = @"DELETE from hr_employeeattendance
WHERE YEAR(CHECKTIME)=@year and MONTH(CHECKTIME)=@Month and emp_no=@EMP_NO
AND DAY(CHECKTIME) IN ({0}) "; */


        sqlQuery = @"
UPDATE hr_employeeattendance attDta
SET attDta.Status='N'
WHERE DATE(attDta.`CHECKTIME`) BETWEEN @from AND @to AND attDta.emp_no=@EMP_NO AND DAY NOT IN ({0});
UPDATE hr_employeeattendance attDta
SET attDta.Status='D'
WHERE DATE(attDta.`CHECKTIME`) BETWEEN @from AND @to and attDta.emp_no=@EMP_NO AND Day IN ({0});
DELETE FROM `hr_employeeattandenceadjust`  WHERE  emp_no = @EMP_NO 
AND DATE(adjustmentDate) BETWEEN @from AND @to AND DAY(adjustmentDate) IN ({0});
DELETE FROM `hr_employeeattendance` WHERE emp_no=@EMP_NO AND 
DATE(`CHECKTIME`) BETWEEN @from AND @to AND DAY(CHECKTIME) IN ({0});
DELETE FROM `hr_mobileappattendence` WHERE EmpNo=@EMP_NO AND
DATE(CreationDate) BETWEEN @from AND @to AND DAY(CreationDate) IN ({0});
";
        List<int> days = new List<int>();
        foreach(GridViewRow dataRow in dg1.Rows)
        {
            CheckBox cbDate = (CheckBox)dataRow.FindControl("chkdate");
            if(cbDate != null)
            {
                if(cbDate.Checked == true)
                {
                    if(dataRow.RowType == DataControlRowType.DataRow)
                    {
                        Label lbldate = (Label)dataRow.FindControl("lbldate");
                        DateTime parsedDate;
                        if(DateTime.TryParse(lbldate.Text.Trim(),new CultureInfo("EN-GB"),DateTimeStyles.AssumeLocal,out parsedDate))
                        {
                            days.Add(parsedDate.Day);
                        }
                    }
                }
            }
        }
        if(days.Count==0)
        {
            days.Add(0);
        }

        sqlQuery = string.Format(sqlQuery,string.Join(",",days.ToArray()));

        rowsdeleted = DAL.ExecuteNonQuery(connection,CommandType.Text,sqlQuery,_mySqlparams.ToArray());


    }
    private void ValidatePage(MySqlConnection _connection)
    {
        int totalRows = 0;
        int totalChecked = 0;
        foreach(GridViewRow dataRow in dg1.Rows)
        {
            if(dataRow.RowType == DataControlRowType.DataRow)
            {

                Label _lbldate = (Label)dataRow.FindControl("lbldate");
                CheckBox _chkdate = (CheckBox)dataRow.FindControl("chkdate");

                if(_lbldate != null)
                {
                    if(!string.IsNullOrEmpty(_lbldate.Text.Trim()))
                    {
                        totalRows++;
                    }
                }

                if(_chkdate != null)
                {
                    if(_chkdate.Checked == true)
                    {
                        totalChecked++;
                    }
                }

            }

        }

        if(totalRows == 0)
        {
            throw new ArgumentException("Grid is empty. No records found for adjustment.");
        }
        if(totalChecked == 0)
        {
            throw new ArgumentException("Select at least one record for adjustment.");

        }


        /* Validation for Checking Closing Process ! */

        string empCityCode = LCS.GetEmployeeCityCode(_connection,txtEmployeeCode.Text.Trim());
        if(LCS.IsProcessesClosed(_connection,__year,__month,empCityCode))
        {
            throw new ArgumentException("You cannot delete attendance logs for the selected month. All processes for selected month have been locked!");
        }
    }


    protected void ddlYear_SelectedIndexChanged(object sender,EventArgs e)
    {
        try
        {
            if(int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
            {
                LCS.BindMonthDropDown(ddlMonth);
            }
            else
            {
                LCS.BindMonthDropDown(ddlMonth,StateHelper.workingdate.Month);
            }

            SetInitialRow();
        }
        catch(ArgumentException ex)
        {

            message(ex.Message,true);
        }
        catch(Exception ex)
        {

            ErrorLogger.LogError(ex);
            message("Unknown error occurred.",true);
        }
    }


    protected void chkheader_CheckedChanged(object sender,EventArgs e)
    {
        try
        {
            CheckBox chkhead = (CheckBox)sender;
            bool res = chkhead.Checked;

            CheckBox cb = new CheckBox();
            foreach(GridViewRow gr in dg1.Rows)
            {
                cb = (CheckBox)gr.FindControl("chkdate");
                cb.Checked = res;
            }

        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error.",true);
        }

    }

    protected void ddlMonth_SelectedIndexChanged(object sender,EventArgs e)
    {
        try
        {
            // BindEmpLogsWithGrid();
            SetInitialRow();
        }
        catch(ArgumentException ex)
        {

            message(ex.Message,true);
        }
        catch(Exception ex)
        {

            ErrorLogger.LogError(ex);
            message("Unknown error occurred.",true);
        }
    }
    private DataTable GetEmployeesLogs()
    {
        using(var _connection = DAL.GetConnection())
        {
            var from = __month - 1 == 0 ? new DateTime(__year - 1, 12, 26) : new DateTime(__year, __month - 1, 26);
            var to = new DateTime(__year, __month, 25);

            /* 1)Getting Employee Location */
            string sqlQuery = "";

            if(string.IsNullOrEmpty(txtEmployeeCode.Text))
            {
                txtEmployeeDescription.Focus();
                throw new ArgumentException("Employee No. cannot be left empty.");
            }

            List<MySqlParameter> _params = new List<MySqlParameter>();

            _params.Add(new MySqlParameter("@from",from.ToString("yyyy-MM-dd")));
            _params.Add(new MySqlParameter("@to", to.ToString("yyyy-MM-dd")));
            _params.Add(new MySqlParameter("@EMP_NO",txtEmployeeCode.Text.Trim()));

            string empLoc = LCS.GetEmployeeCityCode(_connection,txtEmployeeCode.Text.Trim());


            _params.Add(new MySqlParameter("@City",empLoc));


            /* 3) Getting Employee Logs Entries */
            sqlQuery = @"SELECT DISTINCT DATE_FORMAT(CONCAT(logz.Year,'/',logz.Month,'/',logz.Day),'%d/%m/%Y')DATE
,IF(logz.Status='D','1','0')chkdate,DAYNAME(STR_TO_DATE(CONCAT(logz.Year,'/',logz.Month,'/',logz.Day),'%Y/%m/%d'))weekDayName 
,'' AS `Type`
FROM hr_employeeattendance logz
WHERE logz.emp_no=@EMP_NO
 AND DATE(logz.`CHECKTIME`) BETWEEN @from AND @to
-- and logz.Year=2022 and logz.Month=6

UNION 

SELECT DISTINCT DATE_FORMAT(adj.adjustmentDate,'%d/%m/%Y') AS DATE
,0 AS chkdate,DAYNAME(STR_TO_DATE(adj.adjustmentDate,'%Y-%m-%d'))weekDayName 
,'Adjustment' AS `Type`
FROM `hr_employeeattandenceadjust` adj
WHERE adj.emp_no=@EMP_NO
AND DATE(adj.adjustmentDate) BETWEEN @from AND @to ";

            DataTable EmployeeLogs = DAL.ExecuteDataTable(_connection,CommandType.Text,sqlQuery,_params.ToArray());
            if(EmployeeLogs == null || (EmployeeLogs.Rows.Count == 0))
            {
                throw new ArgumentException("No logs found in selected month");
            }

            return EmployeeLogs;
        }
    }


    void BindEmpLogsWithGrid()
    {

        try
        {

            __year = int.Parse(ddlYear.SelectedValue);
            __month = int.Parse(ddlMonth.SelectedValue);
            var empLogs = GetEmployeesLogs();
            if(empLogs != null && empLogs.Rows.Count > 0)
            {
                dg1.DataSource = empLogs;
                dg1.DataBind();
            }
            else
            {
                SetInitialRow();
            }
        }
        catch(Exception ex)
        {

            SetInitialRow();
            throw ex;
        }


    }


    protected void btnshow_Click(object sender,EventArgs e)
    {
        try
        {
            BindEmpLogsWithGrid();
        }
        catch(ArgumentException ex)
        {

            message(ex.Message,true);
        }
        catch(Exception ex)
        {

            ErrorLogger.LogError(ex);
            message("Unknown error occurred.",true);
        }

    }
    protected void txtEmployeeDescription_TextChanged(object sender,EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtEmployeeDescription.Text.Trim());
            if(result != null)
            {
                if(result.Length == 2)
                {


                    if(result[0].Split('~').Count() == 2)
                    {
                        if(LCS.CheckEmployeeExistence(result[0].Split('~')[1],result[1]))
                        {
                            txtEmployeeDescription.Text = result[0].Split('~')[1];
                            txtEmployeeCode.Text = result[1];

                        }
                        else
                        {
                            txtEmployeeDescription.Clear();
                            txtEmployeeCode.Clear();
                            txtEmployeeDescription.Focus();
                        }
                    }
                    else
                    {
                        txtEmployeeDescription.Clear();
                        txtEmployeeCode.Clear();
                        txtEmployeeDescription.Focus();
                    }
                }
                else
                {
                    txtEmployeeDescription.Clear();
                    txtEmployeeCode.Clear();
                    txtEmployeeDescription.Focus();
                }
            }
            else
            {
                txtEmployeeDescription.Clear();
                txtEmployeeCode.Clear();
                txtEmployeeDescription.Focus();
            }
        }
        catch
        {
            txtEmployeeDescription.Clear();
            txtEmployeeCode.Clear();
            txtEmployeeDescription.Focus();
        }
        finally
        {
            SetInitialRow();
        }

    }
}