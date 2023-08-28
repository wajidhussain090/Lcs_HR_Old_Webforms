using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;



public partial class EmployeeAttendanceAdjust : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Attendance Adjustment";
        DataRow dr = LCS.checkrights("003","006","002"); 
        page_id = "003006002";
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
    public void SetColumns()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("text", typeof(string));
        dt.Columns.Add("value", typeof(string));

        int coulm = dg1.Columns.Count;
        for (int i = 0; i < coulm; i++)
        {
            if (dg1.Columns[i].HeaderText != "")
            {
                DataRow dr = dt.NewRow();
                dr[0] = dg1.Columns[i].HeaderText;
                dr[1] = dg1.Columns[i].SortExpression;
                dt.Rows.Add(dr);
            }
        }
        ddlsearch.DataSource = dt;
        ddlsearch.DataTextField = "text";
        ddlsearch.DataValueField = "value";
        ddlsearch.DataBind();

    }
    protected void btnSearch_click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = GetGridData(DAL.GetConnection());
            DataView dv = new DataView(dt);
            StringBuilder sb = new StringBuilder();
            if (ddlsearch.SelectedItem.Text != "All")
            {

                if (dv.Table.Columns[ddlsearch.SelectedValue].DataType != typeof(String))
                {
                    sb.Append(string.Concat("CONVERT(", dv.Table.Columns[ddlsearch.SelectedValue], ", System.String)"));
                    sb.Append(string.Concat(" LIKE '%", txtsearch.Text.Trim(), "%'"));
                    dv.RowFilter = sb.ToString();
                }
                else
                {
                    dv.RowFilter = ddlsearch.SelectedValue + "  like '%" + txtsearch.Text.Trim() + "%'";
                }
            }
            else
            {
                sb.Append(" 1=1 and( ");
                int counter = 1;
                foreach(DataColumn col in dv.Table.Columns)
                {
                    if(counter > 1)
                    {
                        sb.Append(" or ");
                    }
                    sb.Append(string.Concat(" CONVERT(",col.ColumnName,", System.String)"));
                    sb.Append(string.Concat(" LIKE '%",txtsearch.Text.Trim(),"%'"));
                    counter++;
                }
                sb.Append(" )");
                dv.RowFilter = sb.ToString();
            }
            if (dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.", true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            Session[page_id] = dv.ToTable();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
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
    protected void buttonscheck()
    {
        btnsave.Enabled = false;
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        if (Editmode.Value == "0")
        {
            if (StateHelper.Insert == "1")
            {
                btnsave.Enabled = true;
            }
        }
        else
        {
            if (StateHelper.Update == "1")
            {
                btnupdate.Enabled = true;
            }
            if (StateHelper.Delete == "1")
            {
                btndelete.Enabled = true;
            }
        }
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
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();

                }
                else
                {

                    if (txtDate.Enabled)
                        if (Request[txtDate.UniqueID].Length > 0)
                        {
                            txtDate.Text = Request[txtDate.UniqueID];
                            _Date.SelectedDate = DateTime.Parse(Request[txtDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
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
            Response.Redirect(redirectPath,true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }
    private static DataTable GetGridData(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con,CommandType.Text,@"
                                   SELECT
                                      CONCAT(empAdj.emp_no,
                                              ' ( ',
                                              DATE_FORMAT(empAdj.adjustmentDate, '%e/%m/%Y'),
                                              ' )') emp_no,
                                      empDet.name emp_Name,
                                      empAdj.adjustmentDate,
                                      (CASE empAdj.adjustmentType
                                          WHEN 'A' THEN 'Absent'
                                          WHEN 'L' THEN 'Late'
                                          WHEN 'E' THEN 'Early'
                                          WHEN 'RA' THEN 'Rule Absent'
                                          ELSE 'Not Out'
                                      END) adjustmentType,
                                      empAdj.year,
                                      empAdj.month,
                                      empAdj.reason
                                  FROM hr_employeeattandenceadjust empAdj
                                      INNER JOIN hr_employeepersonaldetail empDet ON empAdj.emp_no = empDet.emp_no
                                      INNER JOIN lcs_user_location lul ON lul.city_code= empDet.P_CITY_CODE WHERE lul.userid='" + StateHelper.userid + "' and date(empAdj.adjustmentDate) > date(SUBDATE(now(), INTERVAL 40 DAY)) ORDER BY empAdj.emp_no, empAdj.adjustmentDate desc;");
    }
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Enabled = true;
            txtDate.Enabled = true;
            txtEmployeeDescription.Text = "";
            ddlAdjustmentType.SelectedIndex = 0;
            _Date.SelectedDate = StateHelper.workingdate;
            txtReason.Clear();



            using (var con = DAL.GetConnection())
            {
                DataTable dt = GetGridData(con);
                if(dt != null)
                {
                    if (dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                    }
                    dg1.PageIndex = 0;
                    dg1.DataSource = dt;
                    dg1.DataBind();
                    if (dt.Rows[0][0].ToString() == "")
                    {
                        dg1.Rows[0].Visible = false;
                    }
                }
                Session[page_id] = dt;

            }
        }
        catch
        {
            throw new ArgumentException("Error while fetching data.");
        }

    }
    protected void bid_Click(object sender, EventArgs e)
    {
        try
        {
            Editmode.Value = "1";
            LinkButton _adjustmentCode = sender as LinkButton;
            string strAdjuCode = _adjustmentCode.Text.Trim();
            string empNo = strAdjuCode.Split('(')[0].Trim();
            DateTime adjustmentDate = DateTime.Parse(strAdjuCode.Substring(strAdjuCode.IndexOf('(') + 1, 11), new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"
 SELECT 
    empAdj.emp_no,
    empAdj.adjustmentDate,            
    empDet.name emp_Name,    
    empAdj.adjustmentType ,    
    empAdj.reason
FROM
    hr_employeeattandenceadjust empAdj
        INNER JOIN
    hr_employeepersonaldetail empDet ON empAdj.emp_no = empDet.emp_no
    where empAdj.emp_no=@emp_no and empAdj.adjustmentDate=@adjustmentDate
    ;   
",new MySqlParameter("@emp_no",empNo),new MySqlParameter("@adjustmentDate",adjustmentDate));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {

                        txtEmployeeDescription.Text = dt.Rows[0]["emp_Name"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["emp_no"].ToString();
                        txtReason.Text = dt.Rows[0]["reason"].ToString();
                        _Date.SelectedDate = Convert.ToDateTime(dt.Rows[0]["adjustmentDate"]);
                        ddlAdjustmentType.SelectedValue = dt.Rows[0]["adjustmentType"].ToString();
                        originalDate.Value = _Date.SelectedDate.Value.ToString("dd/MM/yyyy");


                    }
                }
            }
            buttonscheck();
            txtEmployeeDescription.Enabled = false;
            txtDate.Enabled = false;

        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred", true);
        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    private void ValidateInuptsForInsertion(MySqlConnection con)
    {
       // CloseProcessValidation(con);


        if (_Date.SelectedDate.Value.DayOfWeek == DayOfWeek.Sunday)
        {
            throw new ArgumentException("You cannot pass an adjustment for sunday.");
        }
        if (LCS.GetListOfHolidaysEmployeeWise(con, _Date.SelectedDate.Value.Year, _Date.SelectedDate.Value.Month, txtEmployeeCode.Text.Trim(), true)
            .Contains(_Date.SelectedDate.Value.Day))
        {
            throw new ArgumentException("You cannot pass an adjustment for a holiday.");
        }
        if (LCS.GetListOfLeavesEmployeeWise(con, _Date.SelectedDate.Value.Year, _Date.SelectedDate.Value.Month, txtEmployeeCode.Text.Trim()).Contains(_Date.SelectedDate.Value.Day))
        {
            throw new ArgumentException("You cannot pass an adjustment for a Leave.");
        }
        /* Checking Whether employee exists or not */
        var employeeExistence = LCS.Exists(
                                               new List<Tuple<string, string>>() { 
                                                   Tuple.Create<string, string>("hr_employeepersonaldetail", "EMP_NO=@EMP_NO and NAME=@NAME and EMP_STATUS <> 'I'") ,
                                                     Tuple.Create<string, string>("hr_employeeattandenceadjust", "EMP_NO=@EMP_NO and adjustmentDate=@adjustmentDate and EMP_NO=@EMP_NO")                                               
                                               }, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()), new MySqlParameter("@NAME", txtEmployeeDescription.Text.Trim()),
                                              new  MySqlParameter("@adjustmentDate", _Date.SelectedDate.Value)
                                               }
                                               );

        if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Employee does not exists.");
        }
        if (employeeExistence.Tables[1].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Adjustmenet already exists.");
        }

        AttendanceStatusValidation(con);
    }
    private void AttendanceStatusValidation(MySqlConnection _connection)
    {
       // string attendanceStatus = LCS.GetAttendanceStatus(txtEmployeeCode.Text.Trim(),_Date.SelectedDate.Value,_connection);
	    string attendanceStatus = "";

        int year = _Date.SelectedDate.Value.Year;  
        int month = _Date.SelectedDate.Value.Month; 
        int day = _Date.SelectedDate.Value.Day;

        if (_Date.SelectedDate.Value.Day >= 26)
        {
            if (_Date.SelectedDate.Value.Month + 1 == 13)
            {
                month = 1;
                year = _Date.SelectedDate.Value.Year + 1;
            }
            else
            {
                month = _Date.SelectedDate.Value.Month + 1;
            }
        }


        AttendanceCalculator atCalc = new AttendanceCalculator(
                year,
                month,
                LogsDataMode.EmployeeWise,
                txtEmployeeCode.Text.Trim(),
                false,
                _connection
            );
        atCalc.ProcessAttendance();
        attendanceStatus = atCalc[txtEmployeeCode.Text.Trim(),day];
        if(!string.IsNullOrEmpty(attendanceStatus))
        {
            if (attendanceStatus.Trim() == "-")
            {
                throw new ArgumentException("No shift has been defined for employee no " + txtEmployeeCode.Text.Trim());
            }
            if(!attendanceStatus.Split('-').Contains("A") && !attendanceStatus.Split('-').Contains("RA"))
            {
                throw new ArgumentException(string.Format("You cannot pass and Absent or Rule Absent entry, Attendance flag of {0} is {1}", _Date.SelectedDate.Value.ToString("dd/MM/yyyy").ToDQuote(), attendanceStatus.ToDQuote()));
            }
            if(ddlAdjustmentType.SelectedValue.Trim() == "RA")
            {
                if(!attendanceStatus.Split('-').Contains("RA"))
                {
                    throw new ArgumentException(string.Format("You cannot pass and Rule Absent entry, Attendance flag of {0} is {1}", _Date.SelectedDate.Value.ToString("dd/MM/yyyy").ToDQuote(), attendanceStatus.ToDQuote()));
                }
            }
            if(ddlAdjustmentType.SelectedValue.Trim() == "A")
            {
                if(!attendanceStatus.Split('-').Contains("A"))
                {
                    throw new ArgumentException(string.Format("You cannot pass and Absent entry, Attendance flag of {0} is {1}", _Date.SelectedDate.Value.ToString("dd/MM/yyyy").ToDQuote(), attendanceStatus.ToDQuote()));
                }
            }
        }
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                /* Validation checking */
                ValidateInuptsForInsertion(con);
                string _sqlQuery = @"
INSERT INTO hr_employeeattandenceadjust
VALUES
  (
    @emp_no,
    @adjustmentDate,
    @adjustmentType,
    @year,
    @month,
    @reason,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) ;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                      new MySqlParameter("@emp_no",txtEmployeeCode.Text.Trim()),
     new MySqlParameter("@adjustmentDate",_Date.SelectedDate.Value),
     new MySqlParameter("@adjustmentType",ddlAdjustmentType.SelectedValue.Trim()),
     new MySqlParameter("@year",_Date.SelectedDate.Value.Year),
     new MySqlParameter("@month",_Date.SelectedDate.Value.Month),
     new MySqlParameter("@reason",txtReason.Text.Trim()), 
                        new MySqlParameter("@createdby",StateHelper.userid),
                          new MySqlParameter("@Created_Date",DateTime.Now),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                //toDate Validation



                int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                if (noOfRowsInserted == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record Saved Successfully", false);

            }
        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }
    }

    private void ValidateInputsForUpdate(MySqlConnection con)
    {

        CloseProcessValidation(con);
        ValidateInuptsForUpdation(con);
        ValidateInputsForDeletion(con);
    }
    private void ValidateInuptsForUpdation(MySqlConnection con)
    {
        /* Checking Whether employee exists or not */
        var employeeExistence = LCS.Exists(
                                               new List<Tuple<string, string>>() { 
                                                   Tuple.Create<string, string>("hr_employeepersonaldetail", "EMP_NO=@EMP_NO and NAME=@NAME and EMP_STATUS <> 'I'") ,
                                                     Tuple.Create<string, string>("hr_employeeattandenceadjust", "EMP_NO=@EMP_NO and adjustmentDate=@adjustmentDate and adjustmentType=@adjusttype")                                               
                                               }, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()), new MySqlParameter("@NAME", txtEmployeeDescription.Text.Trim()),
                                              new  MySqlParameter("@adjustmentDate",_Date.SelectedDate.Value),new  MySqlParameter("@adjusttype",ddlAdjustmentType.SelectedValue)
                                               }
                                               );

        if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Employee does not exists.");
        }
        if (employeeExistence.Tables[1].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Adjustmenet already exists.");
        }
        AttendanceStatusValidation(con);
    }
    private void ValidateInputsForDeletion(MySqlConnection con)
    {

        ///* ToDo 
        // status checking , whether request has been appr or not ??
        // */
        //var status = DAL.ExecuteScalar(con, CommandType.Text, "SELECT Status FROM hr_employeerequest where Request_No=@Request_No", new MySqlParameter("@Request_No", );


        //if (!Convert.IsDBNull(status))
        //{
        //    string __status = status.ToString();
        //    if (__status.Equals("R", StringComparison.InvariantCultureIgnoreCase))
        //    {
        //        throw new ArgumentException("Your request has been Resolved.You cannot Update or Delete this records.");
        //    }
        //    else if (__status.Equals("C", StringComparison.InvariantCultureIgnoreCase))
        //    {
        //        throw new ArgumentException("Your request has been Closed.You cannot Update or Delete this records.");

        //    }
        //}


    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        using (var con = DAL.GetConnection())
        {
            try
            {

                _transaction = con.BeginTransaction();
                ValidateInputsForUpdate(con);


                string _sqlQuery = @"UPDATE 
hr_employeeattandenceadjust 
SET  
  adjustmentDate = @adjustmentDate,
  adjustmentType = @adjustmentType,
  year = @year,
  month = @month,
  reason = @reason
WHERE emp_no = @emp_no   AND adjustmentDate = @adjustmentDateOriginal 
";
                DateTime _adjustmentDate = DateTime.Parse(originalDate.Value, new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                            new MySqlParameter("@emp_no", txtEmployeeCode.Text.Trim()),
                            new MySqlParameter("@adjustmentDate",_Date.SelectedDate.Value),
                            new MySqlParameter("@adjustmentDateOriginal",_adjustmentDate),
     new MySqlParameter("@adjustmentType",ddlAdjustmentType.SelectedValue.Trim()),
     new MySqlParameter("@year",_Date.SelectedDate.Value.Year),
     new MySqlParameter("@month",_Date.SelectedDate.Value.Month),
     new MySqlParameter("@reason",txtReason.Text.Trim()),
                        
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };
                paramaters.ElementAt(2).MySqlDbType = MySqlDbType.DateTime;
                /* Recording Changes before update */

                var _params = new MySqlParameter[] {
                    new MySqlParameter("@emp_no", txtEmployeeCode.Text.Trim()),
                    new MySqlParameter("@adjustmentDate",_Date.SelectedDate.Value)
                };

                LCS.AuditChanges(con,"hr_employeeattandenceadjust","U",_params);
                int updatedRecords = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                if (updatedRecords == -1)
                {
                    throw new ArgumentException("Error while updating data in the database");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record updated Successfully", false);


            }
            catch (ArgumentException ex)
            {

                try
                {
                    if (_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                        _transaction.Rollback();
                }
                catch (Exception exx)
                {
                    ErrorLogger.LogError(exx);
                }
                message(ex.Message, true);
            }
            catch (MySqlException ex)
            {
                try
                {
                    if (_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                        _transaction.Rollback();
                }
                catch (Exception exx)
                {
                    ErrorLogger.LogError(exx);
                }
                ErrorLogger.LogError(ex);
                message("Database Error", true);

            }
            catch (Exception ex)
            {
                try
                {
                    if (_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                        _transaction.Rollback();
                }
                catch (Exception exx)
                {
                    ErrorLogger.LogError(exx);
                }
                ErrorLogger.LogError(ex);
                message("Unknown Error", true);

            }

        }
    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

                ValidateInputsForDeletion(con);
                _transaction = con.BeginTransaction();
                if (LCS.CheckReferences("hr_employeeattandenceadjust", new Dictionary<string, object> { { "emp_no", txtEmployeeCode.Text.Trim() }, { "adjustmentDate", _Date.SelectedDate.Value } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_employeeattandenceadjust where emp_no=@emp_no and  adjustmentDate = @adjustmentDate  ";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@emp_no",txtEmployeeCode.Text.Trim()),
                          new MySqlParameter("@adjustmentDate",_Date.SelectedDate.Value),
                        };

                /* Recording Changes before delete */

                var _params = new MySqlParameter[] {
                    new MySqlParameter("@emp_no", txtEmployeeCode.Text.Trim()),
                    new MySqlParameter("@adjustmentDate",_Date.SelectedDate.Value)
                };

                LCS.AuditChanges(con,"hr_employeeattandenceadjust","D",_params);
                int noOfRecordsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if (noOfRecordsDeleted == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record deleted Successfully", false);
            }
        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }

    }

    protected void dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if(Session[page_id] != null)
            {
                DataTable _dataTable = (DataTable) Session[page_id];
                if (_dataTable != null)
                {
                    if (_dataTable.Rows.Count > 0)
                    {
                        dg1.PageIndex = e.NewPageIndex;
                        dg1.DataSource = _dataTable;
                        dg1.DataBind();
                    }
                }
            }

        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error.", true);
        }
    }


    protected void dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label _requestDate = (Label)e.Row.FindControl("lblAdjustmentDate");



            if (_requestDate != null)
            {
                if (!string.IsNullOrEmpty(_requestDate.Text))
                {
                    _requestDate.Text = DateTime.Parse(_requestDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
        }
    }
    protected void btnbulk_Click(object sender, EventArgs e)
    {
        Response.Redirect("Bulk_Attendence_Adjustment.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnbulkAttAdj_Click(object sender, EventArgs e)
    {
        Response.Redirect("BulkAttendance.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
    private void CloseProcessValidation(MySqlConnection con)
    {
        string empCity = LCS.GetEmployeeCityCode(con,txtEmployeeCode.Text.Trim());
        if(LCS.IsProcessesClosed(con,_Date.SelectedDate.Value.Year,_Date.SelectedDate.Value.Month,empCity))
        {
            throw new ArgumentException(
                "You cannot adjust attendance for the selected month. All processes for selected month have been locked!");
        }
    }
    protected void btnClearSearch_Click(object sender,EventArgs e)
    {
        try
        {
            getdata();
            txtsearch.Clear();
            ddlsearch.SelectedIndex = 0;
            Editmode.Value="0";
            buttonscheck();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
        }
    }
}