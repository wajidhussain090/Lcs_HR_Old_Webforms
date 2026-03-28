using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;

public partial class bulkattendenceadjustment : Page
{
    string page_id = "";
    int __year;
    int __month;
 //   string txtEmployeeCode.Text.Trim();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Bulk Attendence Adjustment";
        DataRow dr = LCS.checkrights("003", "006", "007");
        page_id = "003006007";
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
        btnsave.Enabled = false;
        //btnupdate.Enabled = false;
        //btndelete.Enabled = false;
        if (Editmode.Value == "0")
        {
            if (StateHelper.Insert == "1")
            {
                btnsave.Enabled = true;
            }
        }
        //else
        //{
        //    if (StateHelper.Update == "1")
        //    {
        //        btnupdate.Enabled = true;
        //    }
        //    if (StateHelper.Delete == "1")
        //    {
        //        btndelete.Enabled = true;
        //    }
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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ddd", "$('#txtRouteCode').numeric({ decimal: false });", true);

                if (!IsPostBack)
                {

                    reset();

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
    protected void reset()
    {
        Session[page_id] = null;
        StateHelper.QueryCondition = null;
        if (!IsPostBack)
        {
            LCS.BindYearDropDown(ddlYear);
            LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        }

        Editmode.Value = "0";
        cbAutoAdjustment.Checked = false;
        txtEmployeeDescription.Text = "";
        txtEmployeeCode.Text = "";
        btnshow.Visible = true;
        SetInitialRow();
        buttonscheck();
    }

    protected void SetInitialRow()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("date", typeof(string)));
        dt.Columns.Add(new DataColumn("adjabsent", typeof(string)));
        dt.Columns.Add(new DataColumn("adjruleabsent", typeof(string)));
        dt.Columns.Add(new DataColumn("chkdate", typeof(string)));

        DataRow dr = dt.NewRow();
        dr["date"] = "";
        dr["adjabsent"] = rdbAB.Checked ? "1" : "0";
        dr["adjruleabsent"] = rdbAB.Checked ? "0" : "1";
        dr["chkdate"] = "0";

        dt.Rows.Add(dr);

        Session[page_id] = dt;
        dg1.DataSource = dt;
        dg1.DataBind();
        dg1.Rows[0].Visible = false;



    }

    void BindGrid()
    {

        int year = int.Parse(ddlYear.SelectedValue.Trim());
        int month = int.Parse(ddlMonth.SelectedValue.Trim());
        var dates = LCS.GetListOfDaysExcludingWeekDay(year, month, DayOfWeek.Sunday);
        var holidays = LCS.GetListOfHolidaysEmployeeWise(DAL.GetConnection(), year, month, txtEmployeeCode.Text.Trim());
        var leaves = LCS.GetListOfLeavesEmployeeWise(DAL.GetConnection(), year, month, txtEmployeeCode.Text.Trim());
        if (holidays != null)
        {
            for (int i = 0; i < dates.Count; i++)
            {
                for (int j = 0; j < holidays.Count; j++)
                {
                    if (holidays[j] == dates[i].Day)
                        dates.RemoveAt(i);
                }

            }
        }
        if (leaves != null)
        {
            for (int i = 0; i < dates.Count; i++)
            {
                for (int j = 0; j < leaves.Count; j++)
                {
                    if (leaves[j] == dates[i].Day)
                        dates.RemoveAt(i);
                }

            }
        }
        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("date", typeof(DateTime)));
        dt.Columns.Add(new DataColumn("adjabsent", typeof(string)));
        dt.Columns.Add(new DataColumn("adjruleabsent", typeof(string)));
        dt.Columns.Add(new DataColumn("chkdate", typeof(string)));
        foreach (var item in dates)
        {
            DataRow dr = dt.NewRow();
            dr[0] = item;
            dr[1] = rdbAB.Checked ? "1" : "0";
            dr[2] = rdbAB.Checked ? "0" : "1";
            dr[3] = "0";

            dt.Rows.Add(dr);
        }
        Session[page_id] = dt;
        dg1.DataSource = dt;
        dg1.DataBind();
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        StateHelper.QueryCondition = null;
        Session[page_id] = null;
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {

            using (var con = DAL.GetConnection())
            {
                __year = int.Parse(ddlYear.SelectedValue);
                __month = int.Parse(ddlMonth.SelectedValue);
                ValidatePage(con);
                _transaction = con.BeginTransaction();

                LogData(con);
                InsertDetailData(con);
                _transaction.Commit();
                message("Logs Adjusted Successfully", false);
                reset();
                buttonscheck();


            }
        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error in Inserting Data.", true);
            }

            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error in Inserting Data.", true);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error in Inserting Data.", true);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }
    }

    private void LogData(MySqlConnection con)
    {
        var sqlQuery = @"SELECT 1 FROM hr_employeeattandenceadjust he
WHERE he.emp_no=@emp_no AND he.year=@year and he.month=@month";
        List<MySqlParameter> _mySqlparams = new List<MySqlParameter>()
                { 
                new MySqlParameter("@year",__year),
                new MySqlParameter("@month",__month),
                new MySqlParameter("@emp_no",txtEmployeeCode.Text.Trim())
                };
        var resultSet = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, _mySqlparams.ToArray());
        if (resultSet != null && resultSet != DBNull.Value)
        {
            /* Recording Changes before update */

            LCS.AuditChanges(con, "hr_employeeattandenceadjust", "D", _mySqlparams.ToArray());
        }
    }
    private void InsertDetailData(MySqlConnection connection)
    { var tempMonth = 0;
        var tempYear = 0;
        List<MySqlParameter> _mySqlparams = new List<MySqlParameter>()
                { 
                new MySqlParameter("@year",__year),
                new MySqlParameter("@month",__month),
                new MySqlParameter("@emp_no",txtEmployeeCode.Text.Trim())
                };
        var from = __month - 1 == 0 ? new DateTime(__year - 1, 12, 26) : new DateTime(__year, __month - 1, 26);
        var to = new DateTime(__year, __month, 25);

        var status = GetEmployeeAttendanceStatus(connection);

        DataTable dtAppDate = DAL.ExecuteDataTable(connection, CommandType.Text, $"SELECT DATE(p.`APPOINT_DATE`) AS APPOINT_DATE FROM `hr_employeepersonaldetail` p WHERE p.`EMP_NO` = '{txtEmployeeCode.Text.Trim()}';");

        if (dtAppDate!=null&& dtAppDate.Rows.Count>0)
        {
            DateTime appDate = Convert.ToDateTime(dtAppDate.Rows[0]["APPOINT_DATE"]);
            int DayNo = appDate.Day;
            if (appDate.ToString("yyyy-MM") == (Convert.ToDateTime(__year + "-" + __month)).ToString("yyyy-MM"))
            {
                for (int i = 1; i < DayNo; i++)
                {
                    status.Remove(i);
                }
            }

        }



        StringBuilder sqlQuery = new StringBuilder();
        List<MySqlParameter> _params = new List<MySqlParameter>();
        if (status != null && status.Count == 0)
        {
            throw new ArgumentException("No shift has been defined for employee no " + txtEmployeeCode.Text.Trim());
        }
        Dictionary<int, string> filteredStatus = new Dictionary<int, string>();
        if (cbAutoAdjustment.Checked)
        {
            if (status != null && status.Count > 0)
            {



                foreach (var dic in status)
                {

                    if ((dic.Value.Split('-').Contains("RA") || dic.Value.Split('-').Contains("A")) && !(dic.Value.Split('-').Contains("H")))
                    {
                        filteredStatus.Add(dic.Key, dic.Value);
                    }
                }

                if (filteredStatus.Count > 0)
                {
                    sqlQuery.Append($@"DELETE FROM hr_employeeattandenceadjust WHERE emp_no=@emp_no AND  DATE(`adjustmentDate`) BETWEEN '{from.ToString("yyyy-MM-dd")}' AND '{to.ToString("yyyy-MM-dd")}' ;");
                    sqlQuery.Append(@"INSERT INTO hr_employeeattandenceadjust VALUES ");
                    foreach (var stat in filteredStatus)
                    {

                        var type = "";
                        if (stat.Value.Split('-').Contains("A"))
                        {
                            type = "A";
                        }
                        else
                        {
                            type = "RA";
                        }
                        if (stat.Key == 26 || stat.Key == 27 || stat.Key == 28 || stat.Key == 29 || stat.Key == 30 || stat.Key == 31)
                        {
                            if (ddlMonth.SelectedValue.Trim().Equals("1"))
                            {
                                tempMonth = 12;
                                tempYear = int.Parse(ddlYear.SelectedValue.Trim()) - 1;
                            }
                            else
                            {
                                tempMonth = int.Parse(ddlMonth.SelectedValue.Trim()) - 1;
                                tempYear = int.Parse(ddlYear.SelectedValue.Trim());
                            }
                            
                        }
                        else { tempMonth = int.Parse(ddlMonth.SelectedValue.Trim()); tempYear = int.Parse(ddlYear.SelectedValue.Trim()); }
                        sqlQuery.Append("(");
                        int paramCount = _params.Count;
                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, txtEmployeeCode.Text.Trim()));
                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, new DateTime(tempYear, tempMonth, stat.Key)));
                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, type));
                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, ddlYear.SelectedValue));
                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, ddlMonth.SelectedValue));
                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, "Bulk Adjustment"));
                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));
                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));
                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));
                        sqlQuery.Append("@" + ++paramCount);
                        _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));
                        sqlQuery.Append("),");
                    }
                    if (sqlQuery.Length > 1)
                    {
                        sqlQuery.Remove(sqlQuery.Length - 1, 1);
                        sqlQuery.Append(";");
                        DAL.ExecuteNonQuery(connection, CommandType.Text, sqlQuery.ToString(), (_params.Union(_mySqlparams)).ToArray());
                    }
                }
                else
                {
                    sqlQuery.Clear();
                    sqlQuery.Append($@"DELETE FROM hr_employeeattandenceadjust WHERE emp_no=@emp_no AND  DATE(`adjustmentDate`) BETWEEN '{from.ToString("yyyy-MM-dd")}' AND '{to.ToString("yyyy-MM-dd")}' ;");
                    DAL.ExecuteNonQuery(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _mySqlparams.ToArray());
                    throw new ArgumentException("Attedance log is already cleared.");
                }
            }
            else
            {
                throw new ArgumentException("No shift has been defined for employee no" + txtEmployeeCode.Text.Trim());
            }
        }
        else
        {
            DataTable savedrecords = DAL.ExecuteDataTable(connection, CommandType.Text, $@"SELECT he.adjustmentDate FROM hr_employeeattandenceadjust he WHERE he.emp_no = @emp_no AND DATE(he.`adjustmentDate`) BETWEEN '{from.ToString("yyyy-MM-dd")}' AND '{to.ToString("yyyy-MM-dd")}' ; ", _mySqlparams.ToArray());
            sqlQuery.Append(@"INSERT INTO hr_employeeattandenceadjust VALUES ");
            foreach (GridViewRow dataRow in dg1.Rows)
            {
                CheckBox cb = (CheckBox)dataRow.FindControl("chkdate");
                if (cb.Checked == true)
                {
                    if (dataRow.RowType == DataControlRowType.DataRow)
                    {
                        Label lbldate = (Label)dataRow.FindControl("lbldate");
                        RadioButton absent = (RadioButton)dataRow.FindControl("rbabsent");
                        var type = "";
                        if (absent.Checked)
                        {
                            type = "A";
                        }
                        else
                        {
                            type = "RA";
                        }

                        DateTime testTime;
                        if (DateTime.TryParse(lbldate.Text.Trim(), new CultureInfo("EN-US"), DateTimeStyles.AssumeLocal, out testTime))
                        {
                            var drdate = savedrecords.Select("adjustmentDate = #" + testTime.ToString("MM/dd/yyyy") + "#");
                            if (drdate != null && drdate.Count() > 0)
                            {
                                throw new ArgumentException("Adjustment Already Passed on " + testTime.ToString("dd/MM/yyyy").ToDQuote());
                            }
                            string currentDayStatus = "";
                            if (status.TryGetValue(testTime.Day, out currentDayStatus))
                            {
                                if (type == "RA")
                                {
                                    if (!currentDayStatus.Split('-').Contains("RA"))
                                    {
                                        throw new ArgumentException(string.Format("You cannot pass and Rule Absent entry, Attendance flag of {0} is {1}", testTime.ToString("dd/MM/yyyy").ToDQuote(), currentDayStatus.ToDQuote()));
                                    }
                                }
                                if (type == "A")
                                {
                                    if (!currentDayStatus.Split('-').Contains("A"))
                                    {
                                        throw new ArgumentException(string.Format("You cannot pass and Absent entry, Attendance flag of {0} is {1}", testTime.ToString("dd/MM/yyyy").ToDQuote(), currentDayStatus.ToDQuote()));
                                    }
                                }
                            }
                        }
                        sqlQuery.Append("(");
                        int paramCount = _params.Count;

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, txtEmployeeCode.Text.Trim()));

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, Convert.ToDateTime(lbldate.Text.Trim())));

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, type));

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, ddlYear.SelectedValue));

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, ddlMonth.SelectedValue));

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, "Bulk Adjustment"));

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));

                        sqlQuery.Append("@" + ++paramCount);
                        _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));

                        sqlQuery.Append("),");
                    }
                }
            }
            if (sqlQuery.Length > 1)
            {
                sqlQuery.Remove(sqlQuery.Length - 1, 1);
                sqlQuery.Append(";");

                DAL.ExecuteNonQuery(connection, CommandType.Text, sqlQuery.ToString(), _params.ToArray());
            }
        }
    }
    private Dictionary<int, string> GetEmployeeAttendanceStatus(MySqlConnection connection)
    {
        //LCS.GetAdujustmentStatusMonthWise(txtEmployeeCode.Text.Trim(),int.Parse(ddlYear.SelectedValue.Trim()),int.Parse(ddlMonth.SelectedValue.Trim()),connection);
        AttendanceCalculator attCalculator = new AttendanceCalculator(
            __year,
            __month,
             LogsDataMode.EmployeeWise,
             txtEmployeeCode.Text.Trim(),
             false,
             connection
            );
        attCalculator.ProcessAttendance();
        Dictionary<int, string> adjustmentStatus = attCalculator.GetAdujustmentStatusMonthWise();
        return adjustmentStatus;
    }
    private void ValidatePage(MySqlConnection con)
    {



        int totalRows = 0;
        int totalChecked = 0;
        foreach (GridViewRow dataRow in dg1.Rows)
        {
            if (dataRow.RowType == DataControlRowType.DataRow)
            {

                Label _lbldate = (Label)dataRow.FindControl("lbldate");
                CheckBox _chkdate = (CheckBox)dataRow.FindControl("chkdate");

                if (_lbldate != null)
                {
                    if (!string.IsNullOrEmpty(_lbldate.Text.Trim()))
                    {
                        totalRows++;
                    }
                }

                if (_chkdate != null)
                {
                    if (_chkdate.Checked == true)
                    {
                        totalChecked++;
                    }
                }

            }

        }

        /* Incase of manual adjustment*/
        if (!cbAutoAdjustment.Checked)
        {
            if (totalRows == 0)
            {
                throw new ArgumentException("Grid is empty.No records found for deletion process.");
            }
            if (totalChecked == 0)
            {
                throw new ArgumentException("Select at least one record for deletion.");

            }
        }



        /* Validation for Checking Closing Process ! */

        string empCityCode = LCS.GetEmployeeCityCode(con, txtEmployeeCode.Text.Trim());
        if (LCS.IsProcessesClosed(con, __year, __month, empCityCode))
        {
            throw new ArgumentException("You cannot adjust attendance logs for the selected month. All processes for selected month have been locked!");
        }
    }

    protected void btndeletrow_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btn = (ImageButton)sender;
            int rowIndex = Convert.ToInt32(btn.Attributes["RowIndex"]);
            if (Session[page_id] != null)
            {
                DataTable dtCurrentTable = (DataTable)Session[page_id];
                if (dtCurrentTable.Rows.Count > 0)
                {
                    dtCurrentTable.Rows.RemoveAt(rowIndex);
                    if (dtCurrentTable.Rows.Count == 0)
                    {
                        dtCurrentTable.Rows.Add(dtCurrentTable.NewRow());
                    }
                    Session[page_id] = dtCurrentTable;
                    dg1.DataSource = dtCurrentTable;
                    dg1.DataBind();
                }
            }
            else
            {
                message("Unknown error occurred.", true);


            }


        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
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
        SetInitialRow();
    }

    protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetInitialRow();
    }
    protected void rbabsent_CheckedChanged(object sender, EventArgs e)
    {
        if (Session[page_id] != null)
        {
            DataTable dtCurrentTable = (DataTable)Session[page_id];
            if (dtCurrentTable.Rows.Count > 0)
            {
                dtCurrentTable.Clear();
                foreach (GridViewRow dataRow in dg1.Rows)
                {
                    Label lbldate = (Label)dataRow.FindControl("lbldate");
                    RadioButton absent = (RadioButton)dataRow.FindControl("rbabsent");
                    RadioButton ruleabsent = (RadioButton)dataRow.FindControl("rbruleabsent");
                    CheckBox cb = (CheckBox)dataRow.FindControl("chkdate");
                    DataRow dr = dtCurrentTable.NewRow();
                    dr[0] = lbldate.Text.Trim();
                    dr[1] = absent.Checked ? 1 : 0;
                    dr[2] = ruleabsent.Checked ? 1 : 0;
                    dr[3] = cb.Checked ? 1 : 0;
                    dtCurrentTable.Rows.Add(dr);

                }
                Session[page_id] = dtCurrentTable;
                dg1.DataSource = dtCurrentTable;
                dg1.DataBind();
            }

        }

    }
    protected void cbAutoAdjustment_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (cbAutoAdjustment.Checked)
            {
                btnshow.Visible = false;
                SetInitialRow();
            }
            else
            {
                btnshow.Visible = true;
                SetInitialRow();
            }
        }
        catch (Exception)
        {

        }
    }
    protected void chkheader_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            CheckBox chkhead = (CheckBox)sender;
            bool res = chkhead.Checked;

            CheckBox cb = new CheckBox();
            foreach (GridViewRow gr in dg1.Rows)
            {
                cb = (CheckBox)gr.FindControl("chkdate");
                cb.Checked = res;
            }

        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error.", true);
        }

    }
    protected void btnshow_Click(object sender, EventArgs e)
    {
        try
        {
         
            BindGrid();
        }
        catch (ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch (Exception ex)
        {

            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }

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

    protected void btnbulkattendence_Click(object sender, EventArgs e)
    {

        string query = string.Empty;

        query = "SELECT P_CITY_CODE FROM lcs_hr.hr_employeepersonaldetail where EMP_NO = " + Session["userid"];

        using (var con = DAL.GetConnection())
        {
            var cityid = (string)DAL.ExecuteScalar(con, CommandType.Text, query);

            List<MySqlParameter> _mySqlparams1 = new List<MySqlParameter>()
                { 
                new MySqlParameter("pYear",ddlYear.SelectedValue),
                new MySqlParameter("pMonth",ddlMonth.SelectedValue),
                new MySqlParameter("pCityCode",cityid)
                };

            query = "call sp_BulkRAAdjustment(@cityid ,@year ,@month)";
            
            try
            {
               var records = DAL.ExecuteNonQuery(DAL.GetConnection(), CommandType.StoredProcedure, "sp_BulkRAAdjustment", _mySqlparams1.ToArray());
               message(records + " Record Inserted.", false);
            }
            catch (Exception ex)
            {
                ErrorLogger.LogError(ex);
                message("Error in Inserting Data.", true);
            }
            
            /*using (var cmd = con.CreateCommand())
            {
                cmd.Connection = con;
                cmd.CommandTimeout = 500;
                cmd.CommandText = query.ToString();
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable _dbTables = null;
                
            }*/
        }
    }
}