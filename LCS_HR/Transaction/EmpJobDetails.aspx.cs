using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;



public partial class EmpJobDetails : Page
{
    private string lastDepartmentDetailCode = "";
    private string lastJobCode = "";
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (new List<string> { "126", "159", "135", "125", "147","163", "166", "124","171" }.Contains(StateHelper.userid))
        {
            Label title = (Label)Master.FindControl("_pageTitle");
            title.Text = "Employee Designation Details";
            DataRow dr = LCS.checkrights("003", "002", "001"); page_id = "003002001";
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
        }
        else
        {
            Response.Redirect("~/home.aspx", false); Context.ApplicationInstance.CompleteRequest();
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
                foreach (DataColumn col in dv.Table.Columns)
                {
                    if (counter > 1)
                    {
                        sb.Append(" or ");
                    }
                    sb.Append(string.Concat(" CONVERT(", col.ColumnName, ", System.String)"));
                    sb.Append(string.Concat(" LIKE '%", txtsearch.Text.Trim(), "%'"));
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
        if (ModeUpdate.Value == "0")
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
                    if (txtToDate.Enabled)
                        if (Request[txtToDate.UniqueID].Length > 0)
                        {
                            if (!string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
                            {
                                DateTime t;

                                if (DateTime.TryParse(Request[txtToDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out t))
                                {
                                    txtToDate.Text = Request[txtToDate.UniqueID];
                                    _ToDate.SelectedDate = t;
                                }

                            }
                        }
                    if (txtFromDate.Enabled)
                        if (Request[txtFromDate.UniqueID].Length > 0)
                        {
                            txtFromDate.Text = Request[txtFromDate.UniqueID];
                            _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
                        }

                    if (txt_Job_toDate.Enabled)
                        if (Request[txt_Job_toDate.UniqueID].Length > 0)
                        {
                            if (!string.IsNullOrEmpty(Request[txt_Job_toDate.UniqueID]))
                            {
                                DateTime t;

                                if (DateTime.TryParse(Request[txt_Job_toDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out t))
                                {
                                    txt_Job_toDate.Text = Request[txt_Job_toDate.UniqueID];
                                    _Job_toDate.SelectedDate = t;
                                }

                            }
                        }
                    if (txt_Job_from_Date.Enabled)
                        if (Request[txt_Job_from_Date.UniqueID].Length > 0)
                        {
                            txtFromDate.Text = Request[txt_Job_from_Date.UniqueID];
                            _Job_from_Date.SelectedDate = DateTime.Parse(Request[txt_Job_from_Date.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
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
    private static DataTable GetGridData(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT
  hr.Code,
  hr.Emp_No,
  empDet.`Name`,
  jobDet.`FullName` jobName,
  hr.`EffectiveFrom`,
  hr.`EffectiveTo`,
  hr.`Comments`
FROM `hr_employeejobdetails` hr
  INNER JOIN `hr_employeepersonaldetail` empDet
    ON hr.`emp_no` = empDet.`emp_no`
  INNER JOIN `hr_jobs` jobDet
    ON hr.`JobCode` = jobDet.`Code`
  INNER JOIN lcs_user_location lul
    ON empDet.P_CITY_CODE = lul.city_code
WHERE lul.userid='" + StateHelper.userid + "' ORDER BY hr.`Code` desc");
    }
    protected void getdata()
    {
        try
        {
            ModeUpdate.Value = "0";
            txtCode.Text = "Auto Generated";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            //txtJobDescription.Text = "";
            //txtJobCode.Text = "";
            txtComments.Text = "";
            txtComments.Text = "";
            _FromDate.SelectedDate = StateHelper.workingdate;
            _Job_from_Date.SelectedDate = StateHelper.workingdate;
            _ToDate.SelectedDate = null;
            _Job_toDate.SelectedDate = null;
            BindBussinessUnitCombo();
            ddlBU_SelectedIndexChanged(null, null);
            ddldept_SelectedIndexChanged(null, null);
            ddlSubDepartments_SelectedIndexChanged(null, null);
            using (var con = DAL.GetConnection())
            {
                DataTable dt = GetGridData(con);
                if (dt != null)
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
            ModeUpdate.Value = "1";
            LinkButton _empJobDetail = (LinkButton)sender;
            Label _Effective_to = (Label)_empJobDetail.FindControl("lblEffectiveTo");
            if (!string.IsNullOrEmpty(_Effective_to.Text))
            { throw new Exception("Selected Record Can Not Update...!!!"); }
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
	                                                                        hr.code,
	                                                                        hr.`Emp_No`,  
	                                                                        empdet.`NAME`,
	                                                                        hr.`JobCode`,  
	                                                                        jobdet.`FullName` jobName,
	                                                                        hr.`EffectiveFrom`,
	                                                                        hr.`EffectiveTo`,  
	                                                                        hr.`Comments` ,
	                                                                        B.`BUID`, B.`Name` AS BusinessName,
	                                                                        pd.`PDID`, pd.`PDName`,
	                                                                        sd.`SDID`,sd.`FullName` AS SubDepart,
	                                                                        ed.`FromDate`,
	                                                                        ed.`ToDate`
	                                                                        FROM	`hr_employeejobdetails` hr 
	                                                                        INNER JOIN `hr_employeepersonaldetail` empDet  ON hr.`Emp_No` = empdet.`EMP_NO` 
	                                                                        INNER JOIN `hr_jobs` jobDet  ON hr.`JobCode` = jobDet.`Code`
                                                                                INNER JOIN hr_employeedepartmentdetails ed ON ed.`Emp_No` = hr.`EMP_NO` AND ed.`ToDate` IS NULL
                                                                                INNER JOIN hr_subdepartment sd ON sd.`SDID` = ed.`DeptCode`
                                                                                INNER JOIN hr_parentdepartment pd ON pd.`PDID` = sd.`ParentID` 
                                                                                INNER JOIN lcs_setup.`businessunit` B ON B.`BUID` = pd.`BUID`
                                                                            where hr.`Code`=@Code
                                                                            ", new MySqlParameter("@Code", _empJobDetail.Text.Trim()));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = _empJobDetail.Text.Trim();
                        txtEmployeeDescription.Text = dt.Rows[0]["NAME"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["emp_no"].ToString();
                        //txtJobCode.Text = dt.Rows[0]["JobCode"].ToString();
                        //txtJobDescription.Text = dt.Rows[0]["jobName"].ToString();
                        _FromDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["FromDate"]);
                        _Job_from_Date.SelectedDate = Convert.ToDateTime(dt.Rows[0]["EffectiveFrom"]);
                        ddlBU.SelectedValue = dt.Rows[0]["BUID"].ToString();
                        ddlBU_SelectedIndexChanged(null, null);
                        ddldept.SelectedValue = dt.Rows[0]["PDID"].ToString();
                        ddldept_SelectedIndexChanged(null, null);
                        ddlSubDepartments.SelectedValue = dt.Rows[0]["SDID"].ToString();
                        ddlSubDepartments_SelectedIndexChanged(null, null);
                        tab1DropDowndesignation.SelectedValue = dt.Rows[0]["JobCode"].ToString();
                        if (!Convert.IsDBNull(dt.Rows[0]["EffectiveTo"]))
                        {
                            _ToDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["EffectiveTo"]);
                        }
                        else
                        {
                            _ToDate.SelectedDate = null;
                            txtToDate.Text = "";
                        }

                        if (!Convert.IsDBNull(dt.Rows[0]["ToDate"]))
                        {
                            _Job_toDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["ToDate"]);
                        }
                        else
                        {
                            _Job_toDate.SelectedDate = null;
                            txt_Job_toDate.Text = "";
                        }

                        txtComments.Text = dt.Rows[0]["Comments"].ToString();
                    }

                }
            }
            buttonscheck();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message(ex.Message, true);
        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    private void ValidateInuptsInsert(MySqlConnection con)
    {
        //if (StateHelper.roleDesc != "Developers")
        if (StateHelper.isAdmin != "1")
        {
            if (Convert.ToDateTime(StateHelper.workingdate.ToString("MM/dd/yyyy")) != Convert.ToDateTime(LCS.GetEmpCreatedate(txtEmployeeCode.Text.Trim()).ToString("MM/dd/yyyy")))
            {
                throw new ArgumentException("Employee Entry Date is not matched.");
            }
        }

        //if (lastJobCode.Equals(txtJobCode.Text.Trim(), StringComparison.InvariantCultureIgnoreCase))
        //{
        //    throw new ArgumentException("Employee already have current designation you have selected.");
        //}

        var sqlQuery = @"SELECT EffectiveFrom FROM hr_employeejobdetails WHERE Emp_No=@Emp_No
ORDER BY CODE DESC 
LIMIT 0,1

";
        DateTime? latestTime = null;
        var lastTimeDateFetched = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()) });

        if (lastTimeDateFetched != null)
        {
            latestTime = Convert.ToDateTime(lastTimeDateFetched);
        }

        if (latestTime.HasValue)
        {
            if (_Job_from_Date.SelectedDate <= latestTime.Value)
            {
                txt_Job_from_Date.Focus();
                throw new ArgumentException(string.Format("Date from should be greater than \"{0}\"", latestTime.Value.AddDays(1).ToString("dd/MM/yyyy")));
            }
            if (_FromDate.SelectedDate.Value.AddDays(-1) == latestTime.Value)
            {
                txtFromDate.Focus();
                throw new ArgumentException(string.Format("There should be at least 2 days difference between \"{0}\" and the date you have selected.", latestTime.Value.ToString("dd/MM/yyyy")));
            }
        }



    }
    private DataTable GetLatestEmpJobId(MySqlConnection con, string emp_id)
    {

        string sqlQuery = "";
        List<MySqlParameter> _params = new List<MySqlParameter>();
        _params.Add(new MySqlParameter("@Emp_No", emp_id));

        if (ModeUpdate.Value == "0")
        {
            sqlQuery = @" SELECT  Code,JobCode FROM   hr_employeejobdetails where Emp_No=@Emp_No and ToDate is null  
 limit 0,1";
        }
        else
        {
            sqlQuery = @" SELECT  Code,JobCode FROM   hr_employeejobdetails where Emp_No=@Emp_No and code<>@code and ToDate is null  
 limit 0,1";
            _params.Add(new MySqlParameter("@code", txtCode.Text.Trim()));
        }

        var latestEmpoyeeDetails = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());

        return latestEmpoyeeDetails;


    }
    private string GetLastJobID(MySqlConnection _connection, string employeeNo)
    {

        string returnResult = "";
        string sqlQuery = "";
        List<MySqlParameter> _params = new List<MySqlParameter>();

        _params.Add(new MySqlParameter("@Type", employeeNo));

        if (ModeUpdate.Value == "1")
        {
            sqlQuery = @"SELECT CODE FROM  hr_employeejobdetails fp
WHERE fp.`Type`=@Type  and code<>@code
ORDER BY fp.`Code` DESC
LIMIT 0,1

";

            _params.Add(new MySqlParameter("@code", txtCode.Text.Trim()));
        }
        else
        {
            sqlQuery = @"SELECT CODE FROM  hr_employeejobdetails fp
WHERE fp.`Type`=@Type 
ORDER BY fp.`Code` DESC
LIMIT 0,1

";
        }

        var latestCode = DAL.ExecuteScalar(_connection, CommandType.Text, sqlQuery, _params.ToArray());
        if (latestCode != null)
        {
            returnResult = latestCode.ToString();
        }
        return returnResult;
    }
    private void GetLastJobID(MySqlConnection con, string empID, out string departmentDetailCode, out string jobCode)
    {
        departmentDetailCode = "";
        jobCode = "";
        string sqlQuery = "";
        List<MySqlParameter> _params = new List<MySqlParameter>();

        _params.Add(new MySqlParameter("@Emp_No", empID));

        if (ModeUpdate.Value == "0")
        {
            sqlQuery = @"SELECT CODE departDetCode,JobCode FROM  hr_employeejobdetails 
                            WHERE Emp_No=@Emp_No and EffectiveTo is null
                            LIMIT 0,1";
        }
        else
        {
            sqlQuery = @"SELECT CODE departDetCode,JobCode FROM  hr_employeejobdetails
                        WHERE code<>@code and Emp_No=@Emp_No
                        ORDER BY code desc
                        LIMIT 0,1;
                        ";
            _params.Add(new MySqlParameter("@code", txtCode.Text.Trim()));

        }

        var latestCode = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());
        if (latestCode != null)
        {
            if (latestCode.Rows.Count > 0)
            {
                if (!latestCode.Rows[0][0].ToString().Equals(string.Empty, StringComparison.InvariantCultureIgnoreCase))
                {
                    departmentDetailCode = latestCode.Rows[0][0].ToString();
                }
                if (!latestCode.Rows[0][1].ToString().Equals(string.Empty, StringComparison.InvariantCultureIgnoreCase))
                {
                    jobCode = latestCode.Rows[0][1].ToString();
                }
            }

        }

    }


    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            if (ddlBU.SelectedValue == "00")
                throw new ArgumentException("Please Select Division...!!!");
            if (ddldept.SelectedValue == "00" || ddldept.SelectedValue == "0")
                throw new ArgumentException("Please Select Department...!!!");
            if (ddlSubDepartments.SelectedValue == "00" || ddlSubDepartments.SelectedValue == "00")
                throw new ArgumentException("Please Select Sub Department...!!!");
            if (tab1DropDowndesignation.SelectedValue == "00")
                throw new ArgumentException("Please Select Designation...!!!");

            using (var con = DAL.GetConnection())
            {
                string _adCode = LCS.GetID("hr_employeejobdetails", "Code");
                string _deptDetailCode = LCS.GetID("hr_employeedepartmentdetails", "Code");
                string _EmpDepDetailCode = "0";
                string _sqlQuery = "";
                /* Fetching lastEmployeeDepartment code and jobTypeCode */
                GetLastJobID(con, txtEmployeeCode.Text.Trim(), out lastDepartmentDetailCode, out lastJobCode);

                /* Validation checking */
                ValidateInuptsInsert(con);

                DataTable dt_Emp_Job_Detail = LCS.GetEmployee_Dep_Job_DetailByCode(txtEmployeeCode.Text.Trim());
                if (dt_Emp_Job_Detail != null && dt_Emp_Job_Detail.Rows.Count > 0)
                {
                    if (ddlSubDepartments.SelectedValue.ToString() == dt_Emp_Job_Detail.Rows[0]["SDID"].ToString())
                    {
                        _sqlQuery = @"INSERT INTO hr_employeejobdetails 
                                    VALUES
                                      (
                                        @Code,
                                        @Emp_No,
                                        @JobCode,
                                        @EffectiveFrom,
                                        @EffectiveTo,
                                        @ChangeType,
                                        @Current_Flag,
                                        @Comments,
                                        @CreatedBy,
                                        @Created_Date,
                                        @UpdatedBy,
                                        @Updated_Date
                                      );";
                    }
                    else
                    {
                        _EmpDepDetailCode = dt_Emp_Job_Detail.Rows[0]["EMP_Dep_Code"].ToString();
                        _sqlQuery = @"INSERT INTO hr_employeedepartmentdetails 
                                        VALUES
                                          (
                                            @DepCode,
                                            @Emp_No,
                                            @DeptCode,
                                            @FromDate,
                                            @ToDate,
                                            @Comments,
                                            @CreatedBy,
                                            @Created_Date,
                                            @UpdatedBy,
                                            @Updated_Date
                                          ); 
                                    INSERT INTO hr_employeejobdetails 
                                    VALUES
                                      (
                                        @Code,
                                        @Emp_No,
                                        @JobCode,
                                        @EffectiveFrom,
                                        @EffectiveTo,
                                        @ChangeType,
                                        @Current_Flag,
                                        @Comments,
                                        @CreatedBy,
                                        @Created_Date,
                                        @UpdatedBy,
                                        @Updated_Date
                                      ) ;";
                    }
                }



                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@Code",_adCode),
                            new MySqlParameter("@DepCode",_deptDetailCode),
                            new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                            new MySqlParameter("@JobCode",tab1DropDowndesignation.SelectedValue.Trim()),
                            new MySqlParameter("@EffectiveFrom",_Job_from_Date.SelectedDate),
                            new MySqlParameter("@EffectiveTo",DBNull.Value),
                            new MySqlParameter("@FromDate",_FromDate.SelectedDate),
                            new MySqlParameter("@ToDate",DBNull.Value),
                            new MySqlParameter("@ChangeType",tab1DropDowndesignation.SelectedValue.Trim()),
                            new MySqlParameter("@DeptCode",ddlSubDepartments.SelectedValue.Trim()),
                            new MySqlParameter("@Current_Flag",DBNull.Value),
                            new MySqlParameter("@Comments",txtComments.Text.Trim()),
                            new MySqlParameter("@createdby",StateHelper.userid),
                            new MySqlParameter("@Created_Date",DateTime.Now),
                            new MySqlParameter("@updatedby",StateHelper.userid),
                            new MySqlParameter("@Updated_Date",DateTime.Now)
                        };


                if (!string.IsNullOrEmpty(lastDepartmentDetailCode))
                {
                    _sqlQuery += "Update hr_employeejobdetails set EffectiveTo=@toDateLast where code=@lastDepartmentDetailCode;";
                    paramaters.Add(new MySqlParameter("@lastDepartmentDetailCode", lastDepartmentDetailCode));
                    paramaters.Add(new MySqlParameter("@toDateLast", _Job_from_Date.SelectedDate.Value.AddDays(-1)));
                }

                if (!string.IsNullOrEmpty(_EmpDepDetailCode) && _EmpDepDetailCode != "0")
                {
                    _sqlQuery += "Update hr_employeedepartmentdetails set ToDate=@DeptoDateLast where code=@latestDeptDetailCode;";
                    paramaters.Add(new MySqlParameter("@latestDeptDetailCode", _EmpDepDetailCode));
                    paramaters.Add(new MySqlParameter("@DeptoDateLast", _FromDate.SelectedDate.Value.AddDays(-1)));
                }
               // string[] bulkstring_query = new string[] { };
               //bulkstring_query = _sqlQuery.Split(';');

                _transaction = con.BeginTransaction();
                if (DAL.ExecuteNonQuery(_transaction, CommandType.Text, _sqlQuery, paramaters.ToArray()) > 0)
                {
                    _transaction.Commit();
                    getdata();
                    buttonscheck();
                    message("Record Saved Successfully", false);
                    //message("Employee has been Saved Successfully... Emp No :(" + _empNo + ")", false);
                }
                else { throw new ArgumentException("Error while inserting data in the System."); }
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
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }
    }

    private void ValidateInputsForUpdate(MySqlConnection con)
    {

        var validations = LCS.Exists(new List<Tuple<string, string>>(){
                Tuple.Create<string,string>("hr_employeejobdetails","code=@code and EffectiveTo IS NOT NULL")

        }, con, new MySqlParameter[] {new MySqlParameter("@code",txtCode.Text.Trim())

        });

        if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
        {

            txtComments.Focus();
            throw new ArgumentException("You cannot delete this record.You have to update or delete Employee's current Job Detail record.");
        }

        GetLastJobID(con, txtEmployeeCode.Text.Trim(), out lastDepartmentDetailCode, out lastJobCode);
        if (!string.IsNullOrEmpty(lastJobCode))
        {
            //if (lastJobCode.Equals(txtJobCode.Text.Trim()))
            //{
            //    //throw new ArgumentException("You cannot set current designation to \"" + txtJobDescription.Text.Trim() + "\"");
            //}
        }



        var sqlQuery = @"SELECT EffectiveFrom FROM hr_employeejobdetails WHERE code<>@code
AND Emp_No=@Emp_No
ORDER BY CODE DESC 
LIMIT 0,1

";
        DateTime? latestTime = null;
        var lastCategoryDate = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery,
            new MySqlParameter[] { new MySqlParameter("@code",txtCode.Text.Trim()),
            new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())
            });

        if (lastCategoryDate != null)
        {
            latestTime = Convert.ToDateTime(lastCategoryDate);
        }

        if (latestTime.HasValue)
        {
            if (_FromDate.SelectedDate <= latestTime.Value)
            {
                txtFromDate.Focus();
                throw new ArgumentException(string.Format("Date from should be greater than \"{0}\"", latestTime.Value.AddDays(1).ToString("dd/MM/yyyy")));
            }
            if (_FromDate.SelectedDate.Value.AddDays(-1) == latestTime.Value)
            {
                txtFromDate.Focus();
                throw new ArgumentException(string.Format("There should be at least 2 days difference between \"{0}\" and the date you have selected.", latestTime.Value.ToString("dd/MM/yyyy")));
            }
        }


    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

                if (ddlBU.SelectedValue == "00")
                    throw new ArgumentException("Please Select Division...!!!");
                if (ddldept.SelectedValue == "00" || ddldept.SelectedValue == "0")
                    throw new ArgumentException("Please Select Department...!!!");
                if (ddlSubDepartments.SelectedValue == "00" || ddlSubDepartments.SelectedValue == "00")
                    throw new ArgumentException("Please Select Sub Department...!!!");
                if (tab1DropDowndesignation.SelectedValue == "00")
                    throw new ArgumentException("Please Select Designation...!!!");
                string latestEmployeeDepartmentCode = string.Empty;
                string _EmpDepDetailCode = string.Empty;
                string _sqlQuery = string.Empty;
                ValidateInputsForUpdate(con);
                DataTable dt_Emp_Job_Detail = LCS.GetEmployee_Dep_Job_DetailByCode(txtEmployeeCode.Text.Trim());
                if (dt_Emp_Job_Detail != null && dt_Emp_Job_Detail.Rows.Count > 0)
                {
                    _EmpDepDetailCode = dt_Emp_Job_Detail.Rows[0]["EMP_Dep_Code"].ToString();
                    _sqlQuery = @"UPDATE 
                                          hr_employeedepartmentdetails 
                                        SET  
                                          Emp_No = @Emp_No,
                                          DeptCode = @DeptCode,
                                          FromDate = @Dep_FromDate,
                                          ToDate = @Dep_ToDate,
                                          Comments = @Comments,  
                                          UpdatedBy = @UpdatedBy,
                                          Updated_Date = @Updated_Date 
                                        where CODE = @DepCode ; ";
                }
                latestEmployeeDepartmentCode = GetEmployeeDeptDetailID(con, txtEmployeeCode.Text.Trim(), false, _EmpDepDetailCode);
                _sqlQuery += @"UPDATE 
                                          hr_employeejobdetails 
                                        SET  
                                          Emp_No = @Emp_No,
                                          JobCode = @JobCode,
                                          EffectiveFrom = @EffectiveFrom,
                                          EffectiveTo = @EffectiveTo,
                                          ChangeType = @ChangeType,
                                          Current_Flag = @Current_Flag,
                                          Comments = @Comments,  
                                          UpdatedBy = @UpdatedBy,
                                          Updated_Date = @Updated_Date 
                                        WHERE Code = @Code ;";

                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                        new MySqlParameter("@Code",txtCode.Text.Trim()),
                        new MySqlParameter("@DepCode",_EmpDepDetailCode.Trim()),
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                        new MySqlParameter("@JobCode",tab1DropDowndesignation.SelectedValue.ToString().Trim()),
                        new MySqlParameter("@Dep_FromDate",_FromDate.SelectedDate),
                        new MySqlParameter("@Dep_ToDate",DBNull.Value),
                        new MySqlParameter("@EffectiveFrom",_Job_from_Date.SelectedDate),
                        new MySqlParameter("@EffectiveTo",DBNull.Value),
                        new MySqlParameter("@ChangeType",tab1DropDowndesignation.SelectedValue.Trim()),
                        new MySqlParameter("@DeptCode",ddlSubDepartments.SelectedValue.Trim()),
                        new MySqlParameter("@Current_Flag",DBNull.Value),
                        new MySqlParameter("@Comments",txtComments.Text.Trim()),
                        new MySqlParameter("@updatedby",StateHelper.userid),
                        new MySqlParameter("@Updated_Date",DateTime.Now)
                        };
                lastDepartmentDetailCode = GetEmployeeJobCode(con, txtEmployeeCode.Text.ToString(), false);

                if (!string.IsNullOrEmpty(lastDepartmentDetailCode))
                {
                    _sqlQuery += "Update hr_employeejobdetails set EffectiveTo=@toDateLast where code=@lastDepartmentDetailCode;";
                    paramaters.Add(new MySqlParameter("@lastDepartmentDetailCode", lastDepartmentDetailCode));
                    paramaters.Add(new MySqlParameter("@JobtoDateLast", _Job_from_Date.SelectedDate.Value.AddDays(-1)));
                }

                if (!string.IsNullOrEmpty(latestEmployeeDepartmentCode))
                {
                    _sqlQuery += "Update hr_employeedepartmentdetails set ToDate = @toDateLast where code=@latestEmployeeDepartmentCode;";
                    paramaters.Add(new MySqlParameter("@latestEmployeeDepartmentCode", latestEmployeeDepartmentCode));
                    paramaters.Add(new MySqlParameter("@toDateLast", _FromDate.SelectedDate.Value.AddDays(-1)));
                }

                string[] bulkstring_query = new string[] { "" };
                bulkstring_query = _sqlQuery.Split(';');
                
                /* Recording Changes before update */

                var _params = new MySqlParameter[] {
                    new MySqlParameter("@Code",txtCode.Text.Trim()),
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())
                };

                _transaction = con.BeginTransaction();
                if (DAL.ExecuteNonQuery(_transaction, CommandType.Text, bulkstring_query, paramaters.ToArray()) > 0)
                {
                    getdata();
                    buttonscheck();
                    message("Record updated Successfully", false);
                    //message("Employee has been Saved Successfully... Emp No :(" + _empNo + ")", false);
                }
                else { throw new ArgumentException("Error while updating data in the database"); }

                LCS.AuditChanges(con, "hr_employeejobdetails", "U", _params);
                //int updatedRecords = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                //if (updatedRecords == -1)
                //{
                //    throw new ArgumentException("Error while updating data in the database");
                //}
                //_transaction.Commit();
                //getdata();
                //buttonscheck();
                //message("Record updated Successfully", false);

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
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }

    }
    private void ValidationForDelete(MySqlConnection con)
    {

        var validations = LCS.Exists(new List<Tuple<string, string>>(){
                Tuple.Create<string,string>("hr_employeejobdetails","code=@code and EffectiveTo IS NOT NULL")

        }, con, new MySqlParameter[] {new MySqlParameter("@code",txtCode.Text.Trim())

        });

        if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
        {

            txtComments.Focus();
            throw new ArgumentException("You cannot delete this record.You have to update or delete Employee's current Job Detail record.");
        }

    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                if (LCS.CheckReferences("hr_employeejobdetails", new Dictionary<string, object> { { "Code", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }


                ValidationForDelete(con);
                /* Fetching latest JobDetailCode for Updation i-e Setting to Date to NULL */
                GetLastJobID(con, txtEmployeeCode.Text.Trim(), out lastDepartmentDetailCode, out lastJobCode);

                List<MySqlParameter> _params = new List<MySqlParameter>();

                string deleteQuery = "";

                if (!string.IsNullOrEmpty(lastDepartmentDetailCode))
                {
                    deleteQuery += "Update hr_employeejobdetails set EffectiveTo=@ToDateLatest where code=@lastDepartmentDetailCode;";


                    _params.Add(new MySqlParameter("@ToDateLatest", DBNull.Value));
                    _params.Add(new MySqlParameter("@lastDepartmentDetailCode", lastDepartmentDetailCode));

                }

                deleteQuery += @"delete from hr_employeejobdetails where Code = @Code";

                _params.Add(new MySqlParameter("@Code", txtCode.Text.Trim()));

                _transaction = con.BeginTransaction();

                /* Recording Changes before Delete */

                var _params2 = new MySqlParameter[] {
                    new MySqlParameter("@Code",txtCode.Text.Trim()),
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())
                };

                LCS.AuditChanges(con, "hr_employeejobdetails", "D", _params2);
                int noOfRecordsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, deleteQuery, _params.ToArray());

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
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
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
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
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
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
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
            if (Session[page_id] != null)
            {
                DataTable _dataTable = (DataTable)Session[page_id];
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
            Label fromDate = (Label)e.Row.FindControl("lblEffetiveFrom");
            Label toDate = (Label)e.Row.FindControl("lblEffectiveTo");


            if (fromDate != null)
            {
                if (!string.IsNullOrEmpty(fromDate.Text))
                {
                    fromDate.Text = DateTime.Parse(fromDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
            if (toDate != null)
            {
                if (!string.IsNullOrEmpty(toDate.Text))
                {

                    toDate.Text = DateTime.Parse(toDate.Text.Trim()).ToString("dd/MM/yyyy");
                }
            }
        }
    }
    protected void btnClearSearch_Click(object sender, EventArgs e)
    {
        try
        {
            getdata();
            txtsearch.Clear();
            ddlsearch.SelectedIndex = 0;
            ModeUpdate.Value = "0";
            buttonscheck();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
        }
    }

    //protected void ddlParentDept_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (ddlParentDept.SelectedValue.Trim() != "0")
    //    {
    //        using (var con = DAL.GetConnection())
    //        {

    //            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlParentDept.SelectedValue.Trim()), true);


    //            tab1DropDownDepartment.DataTextField = "FullName";
    //            tab1DropDownDepartment.DataValueField = "SDID";
    //            tab1DropDownDepartment.DataSource = SubDeptList;
    //            tab1DropDownDepartment.DataBind();

    //            var designationlist = LCS.GetDesignations(con, Convert.ToInt32(ddlParentDept.SelectedValue.Trim()), true);
    //            tab1DropDowndesignation.DataTextField = "FullName";
    //            tab1DropDowndesignation.DataValueField = "Code";
    //            tab1DropDowndesignation.DataSource = designationlist.Copy();
    //            tab1DropDowndesignation.DataBind();


    //        }
    //    }
    //}
    protected void BindParentDepartment(string Company, string Businessunit)
    {
        using (var con = DAL.GetConnection())
        {
            DataTable ParentDeptList = LCS.GetParentDepartmentsByID(con, Convert.ToInt32(Company.ToString().Trim()), Convert.ToInt32(Businessunit.ToString().Trim()), true);
            if (ParentDeptList != null && ParentDeptList.Rows.Count > 0)
            {
                ddldept.DataTextField = "PDName";
                ddldept.DataValueField = "PDID";
                ddldept.DataSource = ParentDeptList;
                ddldept.DataBind();
            }
        }
    }
    protected void txtEmployeeDescription_TextChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dt_Emp = null;
            if (!string.IsNullOrEmpty(txtEmployeeDescription.Text.Trim()))
            {
                string UserName = txtEmployeeDescription.Text.Substring((txtEmployeeDescription.Text.IndexOf("~") + 1));
                //string[] User_detail = UserName.Split("|");
                txtEmployeeCode.Text = UserName.Substring(UserName.IndexOf("|") + 1);
                txtEmployeeDescription.Text = UserName.Substring(0, UserName.IndexOf("|"));

                dt_Emp = LCS.GetEmployeeDetailByCode(txtEmployeeCode.Text);
                if (dt_Emp != null && dt_Emp.Rows.Count > 0)
                {
                    string Company = dt_Emp.Rows[0]["P_COUNTRY_CODE"].ToString();
                    string BUnit = dt_Emp.Rows[0]["BusinessUnitID"].ToString();
                    ddlBU.SelectedValue = BUnit.ToString();
                    //BindParentDepartment(Company, BUnit);
                    BindParentDept();
                }
            }
        }
        catch (Exception ex)
        { }
    }
    protected void ddlBU_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindParentDept();
    }

    protected void ddldept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
    private void BindBussinessUnitCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            DataTable bussinessUnit = LCS.GetBussinessUnit(_connection);
            DataRow row = bussinessUnit.NewRow();
            row[1] = "Please Select";
            row[0] = "0";
            bussinessUnit.Rows.InsertAt(row, 0);
            if (bussinessUnit != null)
            {
                ddlBU.DataTextField = "Name";
                ddlBU.DataValueField = "BUID";
                ddlBU.DataSource = bussinessUnit;
                ddlBU.DataBind();
            }
        }
    }

    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = LCS.GetParentDepartmentsByID(con, 1, Convert.ToInt32(ddlBU.SelectedValue.Trim()), true);


            ddldept.DataTextField = "PDName";
            ddldept.DataValueField = "PDID";
            ddldept.DataSource = ParentDeptList;
            ddldept.DataBind();


        }
    }

    private void BindSubDept()
    {
        using (var con = DAL.GetConnection())
        {

            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddldept.SelectedValue.Trim()), true);


            ddlSubDepartments.DataTextField = "FullName";
            ddlSubDepartments.DataValueField = "SDID";
            ddlSubDepartments.DataSource = SubDeptList;
            ddlSubDepartments.DataBind();


        }
    }

    protected void ddlSubDepartments_SelectedIndexChanged(object sender, EventArgs e)
    {
        using (var con = DAL.GetConnection())
        {
            var designationlist = LCS.GetDesignations(con, Convert.ToInt32(ddldept.SelectedValue.Trim()), true);
            tab1DropDowndesignation.DataTextField = "FullName";
            tab1DropDowndesignation.DataValueField = "Code";
            tab1DropDowndesignation.DataSource = designationlist.Copy();
            tab1DropDowndesignation.DataBind();
        }
    }

    private string GetEmployeeDeptDetailID(MySqlConnection con, string emloyeeNo, bool insert = true, string DepCode = "")
    {
        string returnResult = "";
        var sqlQuery = "";
        if (insert)
            sqlQuery = @"SELECT CODE FROM  `hr_employeedepartmentdetails`
WHERE `EMP_NO`=@EMP_NO
ORDER BY `CODE` DESC
LIMIT 0,1";
        else
        {
            sqlQuery = @"SELECT CODE FROM  `hr_employeedepartmentdetails`
WHERE `EMP_NO`=@EMP_NO and code<>@code
ORDER BY `CODE` DESC
LIMIT 0,1";
        }
        var latestCode = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, new MySqlParameter("@EMP_NO", emloyeeNo), new MySqlParameter("@Code", DepCode.ToString()));
        if (latestCode != null)
        {
            returnResult = latestCode.ToString();
        }
        return returnResult;
    }

    private string GetEmployeeJobCode(MySqlConnection con, string emloyeeNo, bool insert = true)
    {
        string returnResult = "";
        var sqlQuery = "";
        if (insert)
            sqlQuery = @"SELECT CODE FROM  `hr_employeejobdetails`
WHERE `EMP_NO`=@EMP_NO
ORDER BY `CODE` DESC
LIMIT 0,1";
        else
        {
            sqlQuery = @"SELECT CODE FROM  `hr_employeejobdetails`
WHERE `EMP_NO`=@EMP_NO and code<>@code
ORDER BY `CODE` DESC
LIMIT 0,1";
        }
        var latestCode = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, new MySqlParameter("@EMP_NO", emloyeeNo), new MySqlParameter("@Code", txtCode.Text.Trim()));
        if (latestCode != null)
        {
            returnResult = latestCode.ToString();
        }
        return returnResult;
    }
}