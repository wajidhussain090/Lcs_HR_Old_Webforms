using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;
using System.IO;
using Dapper;

public partial class EmployeeExtra : Page
{

    string page_id = "";
    private List<BulkInsertionEmpExtraRecords> EmpExtraList = new List<BulkInsertionEmpExtraRecords>();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        //if (new List<string> { "126", "112", "119",  "135", "125" }.Contains(StateHelper.userid))
        //{

        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Extra Detail";
        DataRow dr = LCS.checkrights("003", "006", "003"); page_id = "003006003";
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
        //}
        //else
        //{
        //    Response.Redirect("~/home.aspx", false); Context.ApplicationInstance.CompleteRequest();
        //}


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
    private bool IsEmpLeft(string emp_No)
    {

        bool ifExists = false;
        string sqlQuery = @"SELECT 1 FROM hr_employeepersonaldetail emp
  WHERE emp.EMP_NO=@emp_no ";
        List<MySqlParameter> _params = new List<MySqlParameter>()
        {
        new MySqlParameter("@emp_no",emp_No)
        };
        using (var con = DAL.GetConnection())
        {
            var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, _params.ToArray());
            if (queryResult != DBNull.Value)
            {
                if (queryResult != null)
                {
                    int testInt;
                    if (int.TryParse(queryResult.ToString(), out testInt))
                    {
                        ifExists = true;
                    }
                }
            }

        }

        return ifExists;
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
                    trUploader.Visible = (StateHelper.isAdmin != null && StateHelper.isAdmin == "1") || StateHelper.userid == "135" || StateHelper.userid == "044" || StateHelper.userid == "127" || StateHelper.userid == "137" ? true : false;
                    btnBulkUpload.Visible = (StateHelper.isAdmin != null && StateHelper.isAdmin == "1") || StateHelper.userid == "135" || StateHelper.userid == "044" || StateHelper.userid == "127" || StateHelper.userid == "137" ? true : false;
                    btnBulkDelete.Visible = StateHelper.userid == "135" || StateHelper.userid == "163" ? true : false;
                    btnProcessValues.Visible = StateHelper.userid == "135" || StateHelper.userid == "163" ? true : false;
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
        return DAL.ExecuteDataTable(con, CommandType.Text, @"
                                    SELECT
                                    e.Code,
                                    e.emp_no,
                                    emp.name emp_Name,
                                    e.month,
                                    e.year,
                                    et.Extratype,
                                    e.value,
                                    e.comments
,u.UserName
                                    FROM
                                     hr_employeeextras e
                                     INNER JOIN hr_employeepersonaldetail emp ON e.emp_no = emp.emp_no
INNER JOIN `hr_extratype` et ON et.`ETId` = e.`Extra_type`
INNER JOIN lcs_user_location lul ON lul.city_code= emp.P_CITY_CODE 
INNER JOIN `lcs_users` u ON u.UserID = e.CreatedBy
WHERE lul.userid='" + StateHelper.userid + "' ORDER BY CAST(e.Code AS UNSIGNED) DESC");
    }
    protected void getdata()
    {
        try
        {

            LCS.BindYearDropDown(ddlYear);
            LCS.BindMonthDropDown(ddlMonth, 12);
            Editmode.Value = "0";
            txtcode.Text = "Auto Generated";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Enabled = true;
            txtEmployeeDescription.Text = "";
            txtReason.Clear();
            txtcomments.Clear();
            BindExtraTypeDDL();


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
    protected void BindExtraTypeDDL()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT `ETId`,`ExtraType` FROM `hr_extratype`  WHERE ParentId = 0 AND `IsDeleted` = 0 ORDER BY `OrderBy` ASC;");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    ddlExtraType.DataSource = dt;
                    ddlExtraType.DataTextField = "ExtraType";
                    ddlExtraType.DataValueField = "ETId";
                    ddlExtraType.DataBind();
                }

            }


        }
    }
    protected void BindExtraSubTypeDDL(int pId)
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, $@"SELECT `ETId`,`ExtraType` FROM `hr_extratype`  WHERE ParentId = {pId} AND `IsDeleted` = 0 ORDER BY `OrderBy` ASC;");
            if (dt != null)
            {

                ddlExtraSubType.DataSource = dt;
                ddlExtraSubType.DataTextField = "ExtraType";
                ddlExtraSubType.DataValueField = "ETId";
                ddlExtraSubType.DataBind();


            }


        }
    }
    private void RegisterPostBackControl()
    {
        foreach (RepeaterItem row in BDExtraRepeater.Items)
        {
            Button download = row.FindControl("btnDownload") as Button;
            ScriptManager.GetCurrent(this).RegisterPostBackControl(download);
        }


    }
    protected void bid_Click(object sender, EventArgs e)
    {
        try
        {
            Editmode.Value = "1";
            LinkButton _code = sender as LinkButton;

            using (var _connection = DAL.GetConnection())
            {
                string sqlQuery = @"SELECT he.emp_no,he1.NAME,he.Year,he.Month,et.`ParentId`,he.Extra_type,he.Value,he.Comments FROM hr_employeeextras he 
INNER JOIN hr_employeepersonaldetail he1 ON he.emp_no = he1.EMP_NO 
INNER JOIN `hr_extratype` et ON et.`ETId` = he.`Extra_type`
where he.Code=@Code";

                var sqlReader = DAL.ExecuteReader(_connection, CommandType.Text, sqlQuery, new MySqlParameter("@Code", _code.Text));
                if (sqlReader != null)
                {
                    while (sqlReader.Read())
                    {
                        txtcode.Text = _code.Text.Trim();
                        txtEmployeeCode.Text = sqlReader.GetString("emp_no");
                        txtEmployeeDescription.Text = sqlReader.GetString("NAME");
                        ddlYear.SelectedValue = sqlReader.GetString("Year");
                        ddlYear_SelectedIndexChanged(null, null);
                        ddlMonth.SelectedValue = sqlReader.GetString("Month");
                        int pId = sqlReader.GetInt32("ParentId");
                        ddlExtraType.SelectedValue = pId == 0 ? sqlReader.GetString("Extra_type") : pId.ToString();
                        if (pId != 0)
                        {
                            BindExtraSubTypeDDL(pId);
                            ddlExtraSubType.SelectedValue = sqlReader.GetString("Extra_type");
                            ddlExtraSubType.Enabled = true;

                        }
                        else
                        {
                            BindExtraSubTypeDDL(1);
                            ddlExtraSubType.Enabled = false;
                        }
                        txtReason.Text = sqlReader.GetString("Value");
                        txtcomments.Text = sqlReader.GetString("Comments");
                    }
                }

            }
            buttonscheck();
            // txtEmployeeDescription.Enabled = false;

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
    DataTable extraHrs;
    private DataTable ValidateExtraHours(MySqlConnection con, string Emp, int year, int month)
    {

        try
        {
            extraHrs = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT Ext_Hrs,(Sundays + Holidays) AS extraDay FROM hr_employeeattendanceprocess WHERE emp_no ='" + Emp + "' and YEAR=" + year + " and month=" + month + " ;");
            // extraHrs = ExtraHour.Rows.Count > 0 ? decimal.Parse(ExtraHour.Rows[0]["Ext_Hrs"].ToString()) : 0 ;

        }
        catch (Exception ex)
        {


        }
        return extraHrs;
    }

    private void ValidateInuptsForInsertion(MySqlConnection con)
    {

        decimal testDecimal;
        if (!decimal.TryParse(txtReason.Text, out testDecimal))
        {
            txtReason.Focus();
            throw new ArgumentException("Enter a valid decimal value");
        }
        if (testDecimal <= 0)
        {
            txtReason.Focus();
            throw new ArgumentException("Value should be greater than 0");
        }

        /* Checking Whether employee exists or not */
        var employeeExistence = LCS.Exists(
                                               new List<Tuple<string, string>>() {
                                                   Tuple.Create<string, string>("hr_employeepersonaldetail", "EMP_NO=@EMP_NO and NAME=@NAME and EMP_STATUS <> 'I'")
                                               }, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()), new MySqlParameter("@NAME", txtEmployeeDescription.Text.Trim())
                                               }
                                               );

        if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Employee does not exists.");
        }
        employeeExistence = LCS.Exists(
                                               new List<Tuple<string, string>>() {
                                                   Tuple.Create<string, string>("hr_employeeextras", "EMP_NO=@EMP_NO and year=@year and month=@month and Extra_type=@extra_type")
                                               }, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()), new MySqlParameter("@year", ddlYear.SelectedValue.Trim()), new MySqlParameter("@month", ddlMonth.SelectedValue.Trim()), new MySqlParameter("@extra_type", ddlExtraType.SelectedValue.Trim())
                                               }
                                               );
        if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Record Already Exists.");
        }
        string IsEligibleQuery = $@"SELECT ej.`Emp_No`,j.`IsEligible` FROM `hr_employeejobdetails` ej 
                                    INNER JOIN hr_jobs j ON j.`Code`= ej.`JobCode` AND ej.`EffectiveTo` IS NULL
                                    WHERE ej.`Emp_No`='{txtEmployeeCode.Text}'";

        DataTable IsEligible = DAL.ExecuteDataTable(con, CommandType.Text, IsEligibleQuery);
        if (!string.IsNullOrEmpty(ddlExtraSubType.SelectedValue))
        {
            if (Convert.ToInt32(ddlExtraSubType.SelectedValue) == (int)LCS.EExtraType.ExtraHoursAmount || Convert.ToInt32(ddlExtraSubType.SelectedValue) == (int)LCS.EExtraType.ExtraDayAmount)
            {
                if (Convert.ToInt16(IsEligible.Rows[0][1]) == 0)
                {
                    // throw new ArgumentException("This employee is not eligible for extras");
                }
            }
        }



    }

    private bool isEligibleForExtra(MySqlConnection con, string empNo)
    {
        bool istru = false;
        string IsEligibleQuery = $@"SELECT ej.`Emp_No`,j.`IsEligible` FROM `hr_employeejobdetails` ej 
                                    INNER JOIN hr_jobs j ON j.`Code`= ej.`JobCode` AND ej.`EffectiveTo` IS NULL
                                    WHERE ej.`Emp_No`='{empNo}'";

        DataTable IsEligible = DAL.ExecuteDataTable(con, CommandType.Text, IsEligibleQuery);
        if (IsEligible.Rows.Count > 0)
        {
            if (Convert.ToInt16(IsEligible.Rows[0][1]) == 0)
            {
                istru = false;
            }
            else
            {
                istru = true;
            }
        }
        return istru;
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
                int status = 1;
                if (Convert.ToInt32(ddlExtraType.SelectedValue) == (int)LCS.EExtraType.Hour || Convert.ToInt32(ddlExtraType.SelectedValue) == (int)LCS.EExtraType.Day)
                {
                    if (isEligibleForExtra(con, txtEmployeeCode.Text.Trim()))
                    {

                        var dt = ValidateExtraHours(con, txtEmployeeCode.Text.Trim(), int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));

                        if (dt.Rows.Count > 0)
                        {
                            if (Convert.ToInt32(ddlExtraType.SelectedValue) == (int)LCS.EExtraType.Hour)
                            {
                                status = decimal.Parse(dt.Rows[0]["Ext_Hrs"].ToString()) >= decimal.Parse(txtReason.Text) ? 2 : 1;
                            }
                            else if (Convert.ToInt32(ddlExtraType.SelectedValue) == (int)LCS.EExtraType.Day)
                            {
                                status = decimal.Parse(dt.Rows[0]["extraDay"].ToString()) >= decimal.Parse(txtReason.Text) ? 2 : 1;
                            }
                        }

                    }
                    else
                    {
                        status = 1;
                    }
                }
                else if (!string.IsNullOrEmpty(ddlExtraSubType.SelectedValue))
                {
                    if (Convert.ToInt32(ddlExtraSubType.SelectedValue) == (int)LCS.EExtraType.ExtraHoursAmount || Convert.ToInt32(ddlExtraSubType.SelectedValue) == (int)LCS.EExtraType.ExtraDayAmount)
                    {
                        if (isEligibleForExtra(con, txtEmployeeCode.Text.Trim()))
                        {
                            status = 2;
                        }
                        else
                        {
                            status = 1;
                        }
                    }
                }
                else
                {
                    status = 2;
                }
                string ID = LCS.GetID("hr_employeeextras", "Code");
                string _sqlQuery = @"
INSERT INTO hr_employeeextras
VALUES
  (
    @Code,
    @emp_no,
    @year,
    @month,
    @Extra_type,
    @Value,
    0,
    0,
    0,
    @comments,
    @Status,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) ;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@Code",ID),
                      new MySqlParameter("@emp_no",txtEmployeeCode.Text.Trim()),
     new MySqlParameter("@year",ddlYear.SelectedValue),
     new MySqlParameter("@month",ddlMonth.SelectedValue),
     new MySqlParameter("@Extra_type",Convert.ToInt32(ddlExtraType.SelectedValue) !=(int)LCS.EExtraType.Amount ? Convert.ToInt32(ddlExtraType.SelectedValue):Convert.ToInt32(ddlExtraSubType.SelectedValue)),
     new MySqlParameter("@Value",txtReason.Text.Trim()),
     new MySqlParameter("@comments",txtcomments.Text.Trim()),
     new MySqlParameter("@Status",status),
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

        ValidateInuptsForUpdation(con);
    }
    private void ValidateInuptsForUpdation(MySqlConnection con)
    {
        decimal testDecimal;
        if (!decimal.TryParse(txtReason.Text, out testDecimal))
        {
            txtReason.Focus();
            throw new ArgumentException("Enter a valid decimal value");
        }
        if (testDecimal <= 0)
        {
            txtReason.Focus();
            throw new ArgumentException("Value should be greater than 0");
        }
        /* Checking Whether employee exists or not */
        var employeeExistence = LCS.Exists(
                                               new List<Tuple<string, string>>() {
                                                   Tuple.Create<string, string>("hr_employeepersonaldetail", "EMP_NO=@EMP_NO and NAME=@NAME and EMP_STATUS <> 'I'")
                                               }, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()), new MySqlParameter("@NAME", txtEmployeeDescription.Text.Trim())
                                               }
                                               );

        if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Employee does not exists.");
        }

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
hr_employeeextras 
SET  
  month = @month,
year = @year,
  Extra_type = @Extra_type,
  value = @value,
comments = @comments 

WHERE code = @code";
                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                            new MySqlParameter("@code", txtcode.Text.Trim()),
                             new MySqlParameter("@Extra_type",Convert.ToInt32(ddlExtraType.SelectedValue) !=(int)LCS.EExtraType.Amount ? Convert.ToInt32(ddlExtraType.SelectedValue):Convert.ToInt32(ddlExtraSubType.SelectedValue)),
                            new MySqlParameter("@year",ddlYear.SelectedValue),
                            new MySqlParameter("@month",ddlMonth.SelectedValue),
                            new MySqlParameter("@value",txtReason.Text.Trim()),
                            new MySqlParameter("@comments",txtcomments.Text.Trim()),
                            new MySqlParameter("@updatedby",StateHelper.userid),
                            new MySqlParameter("@Updated_Date",DateTime.Now)
                        };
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
    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

                _transaction = con.BeginTransaction();
                if (LCS.CheckReferences("hr_employeeextras", new Dictionary<string, object> { { "emp_no", txtEmployeeCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_employeeextras where Code=@code   ";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@code", txtcode.Text.Trim()),

                        };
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


    //Label _requestDate = (Label)e.Row.FindControl("lblAdjustmentDate");



    //if (_requestDate != null)
    //{
    //    if (!string.IsNullOrEmpty(_requestDate.Text))
    //    {
    //        _requestDate.Text = DateTime.Parse(_requestDate.Text.Trim()).ToString("dd/MM/yyyy");
    //    }

    //}
    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
        {
            LCS.BindMonthDropDown(ddlMonth);
        }
        else
        {
            LCS.BindMonthDropDown(ddlMonth, 12);
        }
        ddlMonth.Focus();
    }
    protected void btnClearSearch_Click(object sender, EventArgs e)
    {
        try
        {
            getdata();
            txtsearch.Clear();
            ddlsearch.SelectedIndex = 0;
            Editmode.Value = "0";
            buttonscheck();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
        }
    }
    protected void bulkExtraFile_UploadComplete(object sender, AjaxControlToolkit.AjaxFileUploadEventArgs e)
    {
        try
        {
            StateHelper.SignatureFilePath = Server.MapPath("ExcelFiles\\" + e.FileName);
            if (!Directory.Exists(Server.MapPath(@"ExcelFiles")))
            {
                Directory.CreateDirectory(Server.MapPath(@"ExcelFiles"));
            }

            if (!Path.GetExtension(StateHelper.SignatureFilePath).Equals(".csv", StringComparison.InvariantCultureIgnoreCase))
            {
                File.Delete(StateHelper.SignatureFilePath);
                StateHelper.SignatureFilePath = null;
                throw new ArgumentException("File should have  .csv extension.");
            }
            if (e.FileSize > (10000000))
            {
                File.Delete(StateHelper.SignatureFilePath);
                StateHelper.SignatureFilePath = null;

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Wolla", "alert('File Size should be less than 10 MB.');", true);
            }

            if (File.Exists(StateHelper.SignatureFilePath))
            {
                File.Delete(StateHelper.SignatureFilePath);
            }
            bulkExtraFile.SaveAs(StateHelper.SignatureFilePath);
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
    protected void btnBulkUpload_Click(object sender, EventArgs e)
    {

        if (StateHelper.SignatureFilePath != null)
        {
            int row = 0;
            int status = 1;
            bool isFormatCorrect = true;
            using (var reader = new StreamReader(StateHelper.SignatureFilePath))
            {

                while (!reader.EndOfStream)
                {
                    BulkInsertionEmpExtraRecords objModel = new BulkInsertionEmpExtraRecords();
                    var line = reader.ReadLine();
                    var values = line.Split(',');
                    if (values.Length != 6)
                    {
                        isFormatCorrect = false;
                        break;
                    }

                    if (row == 0)
                    {
                        row++;
                        continue;
                    }

                    row++;
                    try
                    {

                        objModel.RowNumber = row;
                        objModel.EmpNO = (values[0] == string.Empty) ? null : values[0].ToString().PadLeft(14, '0');
                        objModel.Year = (string.IsNullOrEmpty(values[1])) ? 0 : Convert.ToInt32(values[1]);
                        objModel.Month = (string.IsNullOrEmpty(values[2])) ? 0 : Convert.ToInt32(values[2]);
                        objModel.ExtraType = (values[3] == string.Empty) ? null : values[3].Trim();
                        objModel.value = (string.IsNullOrEmpty(values[4])) ? 0 : Convert.ToDouble(values[4]);
                        objModel.Comments = (values[5] == string.Empty) ? null : values[5];

                        EmpExtraList.Add(objModel);
                    }
                    catch (Exception exc)
                    {
                        isFormatCorrect = false;
                        break;
                    }



                }
            }
            //Working Condition
            if (isFormatCorrect)
            {
                MySqlTransaction _transaction = null;
                try
                {
                    using (var con = DAL.GetConnection())
                    {

                        _transaction = con.BeginTransaction();

                        StringBuilder sb = new StringBuilder();
                        string tranDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");


                        string getMaxCodeSql = @"SELECT MAX(CAST(CODE AS UNSIGNED)) AS MaxCode FROM hr_employeeextras; ";
                        int currentMaxCode = Convert.ToInt32(DAL.ExecuteScalar(con, CommandType.Text, getMaxCodeSql));

                        for (int i = 0; i < EmpExtraList.Count; i++)
                        {
                            // 🔹 Check if employee exists
                            string sqlQuery = @"SELECT LEFT_DATE 
                                                FROM hr_employeepersonaldetail emp 
                                                WHERE emp.EMP_NO= '" + EmpExtraList[i].EmpNO + "';";
                            var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery);

                            // 🔹 Eligibility check
                            string IsEligibleQuery = $@"
                                SELECT ej.`Emp_No`, j.`IsEligible`
                                FROM `hr_employeejobdetails` ej
                                INNER JOIN hr_jobs j ON j.`Code` = ej.`JobCode`
                                AND ej.`EffectiveTo` IS NULL
                                WHERE ej.`Emp_No`='{EmpExtraList[i].EmpNO}'";
                            var IsEligibleTbl = DAL.ExecuteDataTable(con, CommandType.Text, IsEligibleQuery);

                            bool IsEligible = true;

                            if (Convert.ToInt32(EmpExtraList[i].ExtraType) == (int)LCS.EExtraType.ExtraHoursAmount ||
                                Convert.ToInt32(EmpExtraList[i].ExtraType) == (int)LCS.EExtraType.ExtraDayAmount)
                            {
                                if (IsEligibleTbl.Rows.Count > 0)
                                    IsEligible = Convert.ToInt16(IsEligibleTbl.Rows[0][1]) == 0 ? false : true;
                                else
                                    IsEligible = false;
                            }

                            // 🔹 Status calculation
                            if (Convert.ToInt32(EmpExtraList[i].ExtraType) == (int)LCS.EExtraType.Hour ||
                                Convert.ToInt32(EmpExtraList[i].ExtraType) == (int)LCS.EExtraType.Day ||
                                Convert.ToInt32(EmpExtraList[i].ExtraType) == (int)LCS.EExtraType.ExtraDayAmount)
                            {
                                if (isEligibleForExtra(con, EmpExtraList[i].EmpNO))
                                {
                                    var dt = ValidateExtraHours(con, EmpExtraList[i].EmpNO, EmpExtraList[i].Year, EmpExtraList[i].Month);
                                    if (dt.Rows.Count > 0)
                                    {
                                        if (Convert.ToInt32(EmpExtraList[i].ExtraType) == (int)LCS.EExtraType.Hour)
                                            status = decimal.Parse(dt.Rows[0]["Ext_Hrs"].ToString()) >= decimal.Parse(EmpExtraList[i].value.ToString()) ? 2 : 1;
                                        else if (Convert.ToInt32(EmpExtraList[i].ExtraType) == (int)LCS.EExtraType.Day)
                                            status = decimal.Parse(dt.Rows[0]["extraDay"].ToString()) >= decimal.Parse(EmpExtraList[i].value.ToString()) ? 2 : 1;
                                    }
                                }
                                else
                                {
                                    status = 1;
                                }
                            }
                            else
                            {
                                status = 2;
                            }

                            // 🔹 Insert SQL only if employee exists & eligible
                            bool ISEmpExist = queryResult == DBNull.Value ? true : false;
                            if (ISEmpExist && IsEligible)
                            {
                                // ✅ Generate unique code per row in C#
                                currentMaxCode++;
                                string newCode = currentMaxCode.ToString("D6"); // format as 6-digit string

                                string _sqlQuery = $@"
            INSERT INTO hr_employeeextras
            VALUES(
                '{newCode}',
                '{EmpExtraList[i].EmpNO}',
                {EmpExtraList[i].Year},
                '{EmpExtraList[i].Month}',
                '{EmpExtraList[i].ExtraType}',
                {EmpExtraList[i].value},
                0,0,0,
                '{EmpExtraList[i].Comments}',
                {status},
                '{StateHelper.userid}',
                '{tranDateTime}',
                '{StateHelper.userid}',
                '{tranDateTime}'
            );";

                                sb.AppendLine(_sqlQuery);
                            }
                        }

                        if (sb.Length == 0)
                        {
                            throw new ArgumentException("No valid records found for insertion.");
                        }

                        // ✅ Execute using SAME connection + transaction
                        int noOfRowsInserted;
                        using (var cmd = new MySqlCommand(sb.ToString(), con, _transaction))
                        {
                            noOfRowsInserted = cmd.ExecuteNonQuery();
                        }

                        if (noOfRowsInserted <= 0)
                        {
                            throw new ArgumentException("Error while inserting data in the database.");
                        }

                        _transaction.Commit();
                        getdata();
                        buttonscheck();
                        message("Record Saved Successfully", false);
                    }
                }
                catch (Exception ex)
                {
                    try
                    {
                        if (_transaction != null &&
                            _transaction.Connection != null &&
                            _transaction.Connection.State == ConnectionState.Open)
                        {
                            _transaction.Rollback();
                        }
                    }
                    catch (Exception exx)
                    {
                        ErrorLogger.LogError(exx);
                    }

                    ErrorLogger.LogError(ex);
                    message(ex.Message, true);
                }
            }







            //Not Working Condition
            //                if (isFormatCorrect)
            //    {
            //        MySqlTransaction _transaction = null;
            //        try
            //        {
            //            using (var con = DAL.GetConnection())
            //            {
            //                _transaction = con.BeginTransaction();
            //                StringBuilder sb = new StringBuilder();
            //                string tranDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss");
            //                // ValidateInuptsForInsertion(con);
            //                for (int i = 0; i < EmpExtraList.Count; i++)
            //                {
            //                    string sqlQuery = @"SELECT LEFT_DATE FROM hr_employeepersonaldetail emp WHERE emp.EMP_NO= '" + EmpExtraList[i].EmpNO + "'; ";
            //                    var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery);

            //                    string IsEligibleQuery = $@"SELECT ej.`Emp_No`,j.`IsEligible` FROM `hr_employeejobdetails` ej 
            //                                        INNER JOIN hr_jobs j ON j.`Code`= ej.`JobCode` AND ej.`EffectiveTo` IS NULL
            //                                        WHERE ej.`Emp_No`='{EmpExtraList[i].EmpNO}' ";
            //                    var IsEligibleTbl = DAL.ExecuteDataTable(con, CommandType.Text, IsEligibleQuery);
            //                    bool IsEligible = true;

            //                    if (Convert.ToInt32(EmpExtraList[i].ExtraType) == (int)LCS.EExtraType.ExtraHoursAmount || Convert.ToInt32(EmpExtraList[i].ExtraType) == (int)LCS.EExtraType.ExtraDayAmount)
            //                    {
            //                        if (IsEligibleTbl.Rows.Count > 0)
            //                        {
            //                            IsEligible = Convert.ToInt16(IsEligibleTbl.Rows[0][1]) == 0 ? false : true;


            //                        }
            //                        else
            //                        {
            //                            IsEligible = false;
            //                        }
            //                    }

            //                    else
            //                    {
            //                        IsEligible = true;

            //                    }

            //                    if (Convert.ToInt32(EmpExtraList[i].ExtraType) == (int)LCS.EExtraType.Hour || Convert.ToInt32(EmpExtraList[i].ExtraType) == (int)LCS.EExtraType.Day || Convert.ToInt32(EmpExtraList[i].ExtraType) == (int)LCS.EExtraType.ExtraDayAmount)
            //                    {
            //                        if (isEligibleForExtra(con, EmpExtraList[i].EmpNO))
            //                        {

            //                            var dt = ValidateExtraHours(con, EmpExtraList[i].EmpNO, EmpExtraList[i].Year, EmpExtraList[i].Month);

            //                            if (dt.Rows.Count > 0)
            //                            {
            //                                if (Convert.ToInt32(EmpExtraList[i].ExtraType) == (int)LCS.EExtraType.Hour)
            //                                {
            //                                    status = decimal.Parse(dt.Rows[0]["Ext_Hrs"].ToString()) >= decimal.Parse(EmpExtraList[i].value.ToString()) ? 2 : 1;
            //                                }
            //                                else if (Convert.ToInt32(EmpExtraList[i].ExtraType) == (int)LCS.EExtraType.Day)
            //                                {
            //                                    status = decimal.Parse(dt.Rows[0]["extraDay"].ToString()) >= decimal.Parse(EmpExtraList[i].value.ToString()) ? 2 : 1;
            //                                }
            //                            }

            //                        }
            //                        else
            //                        {
            //                            status = 1;
            //                        }
            //                    }
            //                    else
            //                    {
            //                        status = 2;
            //                    }
            //                    bool ISEmpExist = queryResult == DBNull.Value ? true : false;
            //                    if (ISEmpExist)
            //                    {
            //                        if (IsEligible)
            //                        {
            //                            string _sqlQuery = $@"

            //    SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeeextras`);
            //    INSERT INTO hr_employeeextras " +
            //" VALUES(@CID,'" + EmpExtraList[i].EmpNO + "'," + EmpExtraList[i].Year + ",'" + EmpExtraList[i].Month + "','" + EmpExtraList[i].ExtraType + "'," + EmpExtraList[i].value + ",0,0,0,'" + EmpExtraList[i].Comments + "', " + status + "  ," +
            // "'" + StateHelper.userid + "','" + tranDateTime + "', '" + StateHelper.userid + "','" + tranDateTime + "') ;";


            //                            sb.Append(_sqlQuery);

            //                        }
            //                    }

            //                }

            //                int noOfRowsInserted = DAL.ExecuteNonQuery(_transaction, CommandType.Text, sb.ToString());

            //                if (noOfRowsInserted == -1)
            //                {
            //                    throw new ArgumentException("Error while inserting data in the database.");
            //                }
            //                _transaction.Commit();
            //                getdata();
            //                buttonscheck();
            //                message("Record Saved Successfully", false);

            //            }
            //        }
            //        catch (ArgumentException ex)
            //        {

            //            try
            //            {
            //                if (_transaction != null)
            //                    if (_transaction.Connection != null)
            //                        if (_transaction.Connection.State == ConnectionState.Open)
            //                            _transaction.Rollback();
            //            }
            //            catch (Exception exx)
            //            {
            //                ErrorLogger.LogError(exx);
            //            }

            //            message(ex.Message, true);
            //        }
            //        catch (MySqlException ex)
            //        {
            //            try
            //            {
            //                if (_transaction != null)
            //                    if (_transaction.Connection != null)
            //                        if (_transaction.Connection.State == ConnectionState.Open)
            //                            _transaction.Rollback();
            //            }
            //            catch (Exception exx)
            //            {
            //                ErrorLogger.LogError(exx);
            //            }
            //            ErrorLogger.LogError(ex);
            //            message("Database Error", true);

            //        }
            //        catch (Exception ex)
            //        {
            //            try
            //            {
            //                if (_transaction != null)
            //                    if (_transaction.Connection != null)
            //                        if (_transaction.Connection.State == ConnectionState.Open)
            //                            _transaction.Rollback();
            //            }
            //            catch (Exception exx)
            //            {
            //                ErrorLogger.LogError(exx);
            //            }
            //            ErrorLogger.LogError(ex);
            //            message("Unknown Error", true);

            //        }
            //    }
            else
            {
                message("File is not in correct format! Please review sample file.", true);
                // throw new ArgumentException("File is not in correct format! Please review sample file.");
            }
        }
        else
        {
            message("Please Upload File In CSV Formate.", true);
            // throw new ArgumentException("File is not in correct format! Please review sample file.");
        }
    }
    protected void btnBulkDelete_Click(object sender, EventArgs e)
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT * FROM (
SELECT COUNT(ex.`code`) AS Records,u.`userID`, u.username AS `CreatedBy`,Created_Date
FROM  `hr_employeeextras` ex 
INNER JOIN `lcs_users` u ON u.`userID` = ex.`CreatedBy`
WHERE  DATE(`Created_Date`) >= DATE_FORMAT(CURDATE(), '%Y-%m-01') - INTERVAL 2 MONTH
GROUP BY  Created_Date ,ex.`CreatedBy`) AS xb WHERE xb.Records >1 
ORDER BY xb.Created_Date DESC;");
            if (dt != null)
            {

                BDExtraRepeater.DataSource = dt;
                BDExtraRepeater.DataBind();
                RegisterPostBackControl();

            }


        }
    }
    protected void BDExtraRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Download")
        {
            using (var con = DAL.GetConnection())
            {
                string queryFileDownlaod = $@"SELECT p.`Code`,p.`emp_no`,p.`Year`,p.`Month`,p.`Extra_type`
                                            ,p.`Value`,p.`Comments`,p.`CreatedBy`,p.`Created_Date`
                                            FROM `hr_employeeextras` p 
                                            WHERE Created_Date = '{e.CommandArgument.ToString().Split(',')[1]}' 
                                          AND CreatedBy = '{e.CommandArgument.ToString().Split(',')[0]}'; ";

                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, queryFileDownlaod);
                if (dt != null && dt.Rows.Count > 0)
                {

                    LCS.ExportToExcel(dt, Response, $"Extra Records({e.CommandArgument.ToString().Split(',')[1]})", Context, "", "");

                }


            }
        }
        else if (e.CommandName == "Delete")
        {
            using (var con = DAL.GetConnection())
            {
                string queryFileDel = $@"Delete  FROM `hr_employeeextras`   WHERE Created_Date = '{e.CommandArgument.ToString().Split(',')[1]}' AND CreatedBy = '{e.CommandArgument.ToString().Split(',')[0]}' ; ";
                int rowsAffected = DAL.ExecuteNonQuery(con, CommandType.Text, queryFileDel);
                btnBulkDelete_Click(null, null);
                message(rowsAffected + " Record Delete Successfully", false);
            }
        }
    }

    protected void ddlExtraType_SelectedIndexChanged(object sender, EventArgs e)
    {


        BindExtraSubTypeDDL(Convert.ToInt32(ddlExtraType.SelectedValue));
        ddlExtraSubType.Enabled = Convert.ToInt32(ddlExtraType.SelectedValue) == (int)LCS.EExtraType.Amount ? true : false;

    }

    protected void btnProcessValues_Click(object sender, EventArgs e)
    {
        ddlMonth.SelectedValue = "6";
        ddlYear.SelectedValue = "2025";

        DateTime from;
        DateTime to;


        if (int.Parse(ddlMonth.SelectedValue) - 1 == 0)
        {
            from = new DateTime(int.Parse(ddlYear.SelectedValue) - 1, 12, 26);
        }
        else
        {
            from = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue) - 1, 26);

        }
        to = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), 25);
        //to = new DateTime(int.Parse("2025"), int.Parse("6"), 25);



        try
        {
            string qryEV = $@"SELECT e.`Code`,e.`emp_no`,e.`Extra_type`,e.`Value` 
FROM `hr_employeeextras` e 
WHERE e.`Month` = {ddlMonth.SelectedValue} AND e.`Year` = {ddlYear.SelectedValue} AND e.`Extra_type` IN (1,2,3) ;";
            string qryEAV = $@"SELECT e.`Code`,e.`emp_no`,e.`Extra_type`,e.`Value` 
FROM `hr_employeeextras` e 
WHERE e.`Month` = {ddlMonth.SelectedValue} AND e.`Year` = {ddlYear.SelectedValue} AND e.`Extra_type` IN (8,9,10) ;";
            using (var con = DAL.GetConnection())
            {
                decimal tax_deduct_on = 0;
                string paymentmode = "";
                decimal perday = 0;
                decimal perhour = 0;
                decimal fPrice = 0;

                DateTime salarydate = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue)));

                DataTable dtExtraValues = DAL.ExecuteDataTable(con, CommandType.Text, qryEV);
                DataTable dtExtraAmountValues = DAL.ExecuteDataTable(con, CommandType.Text, qryEAV);
                List<MySqlParameter> _params = new List<MySqlParameter>() { new MySqlParameter("@salarydate", salarydate.ToString("yyyy/MM/dd")), new MySqlParameter("@emp_no", string.Empty) };

                /*string fuelPriceQry = $@"SELECT TYPE, Price FROM hr_fuelprices WHERE @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') order by code";

                DataTable fuel_prices = DAL.ExecuteDataTable(con, CommandType.Text, fuelPriceQry, _params.ToArray());
                DataRow[] _dr = fuel_prices.Select("type='002'");
                fPrice = _dr != null && _dr.Count() > 0 ? Convert.ToDecimal(_dr[0]["Price"]) : 0;*/

                fPrice = LCS.GetFuelAvrfPrice(con, from, to, Convert.ToInt32(ddlYear.SelectedValue), Convert.ToInt32(ddlMonth.SelectedValue));




                List<ProcessEmpExtraRecords> objProcess = new List<ProcessEmpExtraRecords>();

                if (dtExtraValues != null && dtExtraValues.Rows.Count > 0)
                {
                    for (int i = 0; i < dtExtraValues.Rows.Count; i++)
                    {
                        string EX_Code = dtExtraValues.Rows[i]["Code"].ToString();
                        string EX_EmpNO = dtExtraValues.Rows[i]["emp_no"].ToString();
                        int EX_Extra_type = Convert.ToInt32(dtExtraValues.Rows[i]["Extra_type"]);
                        decimal EX_Value = Convert.ToDecimal(dtExtraValues.Rows[i]["Value"]);
                        decimal BasicSalary = LCS.GetCurrentSalary(con, EX_EmpNO, salarydate, out tax_deduct_on, out paymentmode);
                        var shiftHours = con.QueryAsync<decimal>(@"SELECT TotalHours FROM `hr_shiftdetails` s WHERE s.`Code`  = 
(SELECT ShiftCode FROM   `hr_employeeshifttimings`   WHERE  `Emp_No` = @emp  AND ToDate IS NULL LIMIT 1); ",
                                                   new { @emp = EX_EmpNO }, commandTimeout: int.MaxValue).Result.FirstOrDefault();
                        //decimal newBasicSalry = NewBasicSalary(EX_EmpNO);
                        decimal newBasicSalry = 0;
                        string NewBasicSalary = @"Select NewBasicSalary from  hr_employeepersonaldetail Where Emp_No=@EmpNo Limit 1;";
                        List<MySqlParameter> parameters = new List<MySqlParameter> {
                                 new MySqlParameter("@EmpNo",EX_EmpNO),

                                };
                        DataTable dta = DAL.ExecuteDataTable(con, CommandType.Text, NewBasicSalary, parameters.ToArray());

                        if (dta.Rows.Count > 0)
                        {

                            newBasicSalry = Math.Round(Convert.ToDecimal(dta.Rows[0]["NewBasicSalary"]), 0);

                        }
                        var daysInMonth = DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
                        //var daysInMonth = 31;
                       // var daysInMonth = LCS.PayrollDaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));

                        perday = newBasicSalry / daysInMonth;

                        if (perday < 500)
                        {
                            perday = 500;
                        }
                        decimal extra_hours_amt = 0;
                        decimal extra_days_amt = 0;
                        decimal extra_days_fuel_amt = 0;
                        decimal extra_fuel_amt = 0;
                        decimal extra_amt = 0;
                        if (EX_Extra_type == (int)LCS.EExtraType.Hour)
                        {

                            if (shiftHours > 0)
                            {

                                perhour = perday / Convert.ToDecimal(shiftHours == 0 || shiftHours > 8 || (shiftHours > 4 && shiftHours < 8) ? 8 : shiftHours);
                                extra_hours_amt = perhour * EX_Value;
                                extra_amt = extra_hours_amt;
                            }


                        }
                        else if (EX_Extra_type == (int)LCS.EExtraType.Day)
                        {
                            extra_days_amt = perday * EX_Value;
                            extra_amt = extra_days_amt;

                            string empFuelDetailQry = "SELECT Fcode, Emp_No, Fuel_Pday, Fuel_mode,FromDate FROM hr_employeefueldetails  WHERE @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') AND emp_no=@emp_no ORDER BY CODE DESC LIMIT 1 ";
                            _params[1].Value = EX_EmpNO;


                            DataTable dtEmpFuelDetail = DAL.ExecuteDataTable(con, CommandType.Text, empFuelDetailQry, _params.ToArray());

                            if (dtEmpFuelDetail != null && dtEmpFuelDetail.Rows.Count > 0)
                            {
                                DataRow[] _drow = dtEmpFuelDetail.Select($"Emp_No = '{EX_EmpNO}'");

                                decimal fperday = Convert.ToDecimal(_drow[0]["Fuel_Pday"].ToString());
                                string fuelMode = _drow[0]["Fuel_mode"].ToString();

                                //if (fuelMode == "FA")
                                //{

                                //    extra_days_fuel_amt = (EX_Value * (fperday / daysInMonth));
                                //}
                                if (fuelMode == "PD")
                                {

                                    extra_days_fuel_amt = (EX_Value * fperday) * fPrice;
                                }
                                //else if (fuelMode == "FL")
                                //{

                                //    extra_days_fuel_amt = ((fperday / daysInMonth) * fPrice) * EX_Value;
                                //}

                            }


                        }
                        else if (EX_Extra_type == (int)LCS.EExtraType.Fuel)
                        {

                            extra_fuel_amt = fPrice * EX_Value;
                            extra_amt = extra_fuel_amt;

                        }
                        objProcess.Add(new ProcessEmpExtraRecords { Code = EX_Code, EmpNO = EX_EmpNO, Amount = extra_amt, ExtraDaysFuelAmount = extra_days_fuel_amt });

                    }

                    #region ExecuteProcess
                    if (objProcess.Count > 0)
                    {

                        foreach (var item in objProcess)
                        {
                            string processQuery = "UPDATE hr_employeeextras e SET e.Amount = @amt,ExtraDaysFuelAmount = @EDFAmt WHERE e.Code = @tranID AND e.emp_no = @emp;";


                            var affectedrows2 = con.ExecuteAsync(processQuery, new
                            {
                                @tranID = item.Code,
                                @emp = item.EmpNO,
                                @amt = item.Amount,
                                @EDFAmt = item.ExtraDaysFuelAmount

                            }
                               );
                        }
                        // message("Extras Processed Successfully", false);
                    }



                    #endregion

                }
                List<ProcessEmpExtraRecords> objProcessEAV = new List<ProcessEmpExtraRecords>();
                if (dtExtraAmountValues != null && dtExtraAmountValues.Rows.Count > 0)
                {
                    for (int i = 0; i < dtExtraAmountValues.Rows.Count; i++)
                    {
                        string EX_Code = dtExtraAmountValues.Rows[i]["Code"].ToString();
                        string EX_EmpNO = dtExtraAmountValues.Rows[i]["emp_no"].ToString();
                        int EX_Extra_type = Convert.ToInt32(dtExtraAmountValues.Rows[i]["Extra_type"]);
                        decimal EX_Value = Convert.ToDecimal(dtExtraAmountValues.Rows[i]["Value"]);
                        //decimal BasicSalary = LCS.GetCurrentSalary(con, EX_EmpNO, salarydate, out tax_deduct_on, out paymentmode);
                        var shiftHours = con.QueryAsync<decimal>(@"SELECT TotalHours FROM `hr_shiftdetails` s WHERE s.`Code`  = 
(SELECT ShiftCode FROM   `hr_employeeshifttimings`   WHERE  `Emp_No` = @emp  AND ToDate IS NULL LIMIT 1); ",
                                                   new { @emp = EX_EmpNO }, commandTimeout: int.MaxValue).Result.FirstOrDefault();

                        decimal extra_hours = 0;
                        decimal extra_days = 0;
                        decimal extra_fuel = 0;
                        decimal extra_Amt_Value = 0;

                        decimal newBasicSalry = 0;
                        string NewBasicSalary = @"Select NewBasicSalary from  hr_employeepersonaldetail Where Emp_No=@EmpNo Limit 1;";
                        List<MySqlParameter> parameters = new List<MySqlParameter> {
                                 new MySqlParameter("@EmpNo",EX_EmpNO),

                                };
                        DataTable dta = DAL.ExecuteDataTable(con, CommandType.Text, NewBasicSalary, parameters.ToArray());

                        if (dta.Rows.Count > 0)
                        {

                            newBasicSalry = Math.Round(Convert.ToDecimal(dta.Rows[0]["NewBasicSalary"]), 0);

                        }
                        var daysInMonth = DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
                      //  var daysInMonth = LCS.PayrollDaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
                        // var daysInMonth = 31;

                        perday = newBasicSalry / daysInMonth;
                        if (perday < 500)
                        {
                            perday = 500;
                        }

                        if (EX_Extra_type == (int)LCS.EExtraType.ExtraDayAmount)
                        {

                            extra_days = EX_Value / perday;
                            extra_Amt_Value = extra_days;
                        }
                        else if (EX_Extra_type == (int)LCS.EExtraType.ExtraHoursAmount)
                        {
                            if (shiftHours > 0)
                            {

                                perhour = perday / Convert.ToDecimal(shiftHours == 0 || shiftHours > 8 || (shiftHours > 4 && shiftHours < 8) ? 8 : shiftHours);
                                extra_hours = EX_Value / perhour;
                                extra_Amt_Value = extra_hours;
                            }
                        }
                        else if (EX_Extra_type == (int)LCS.EExtraType.ExtraFuelAmount)
                        {
                            extra_fuel = EX_Value / fPrice;

                            extra_Amt_Value = extra_fuel;
                        }
                        objProcessEAV.Add(new ProcessEmpExtraRecords { Code = EX_Code, EmpNO = EX_EmpNO, ExtraAmountValue = extra_Amt_Value });
                    }

                    if (objProcessEAV.Count > 0)
                    {

                        foreach (var item in objProcessEAV)
                        {
                            string processQuery = "UPDATE hr_employeeextras e SET e.ExtraAmountValue = @EamtV WHERE e.Code = @tranID AND e.emp_no = @emp;";


                            var affectedrows2 = con.ExecuteAsync(processQuery, new
                            {
                                @tranID = item.Code,
                                @emp = item.EmpNO,
                                @EamtV = item.ExtraAmountValue,


                            }
                               );
                        }

                    }
                }

                message("Extras Processed Successfully", false);


            }
        }
        catch (Exception ex)
        {
            message(ex.Message, true);
        }
    }


    public decimal NewBasicSalary(string empno)
    {
        // Validate the employee number length
        if (empno.Length != 14)
            throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

        // Call the methods to get the current basic salary and the salary adjustments
        decimal basicSalary = CurrentBasicSalary(Convert.ToInt32(empno));
        decimal adjustment = SalaryAdjustmentExtraFixed(empno);

        decimal totalSalary;
        decimal totalFixedGross = TotalFixedGross(empno);

        // Calculate total salary based on total fixed gross
        if (totalFixedGross >= 40000)
        {
            //totalSalary = basicSalary + (adjustment * 65 / 100);
            totalSalary = totalFixedGross * 65 / 100;
        }
        else
        {
            //totalSalary = basicSalary + (adjustment * 80 / 100);
            totalSalary = basicSalary;
        }

        // Return the combined total
        return totalSalary;
    }

    public decimal CurrentBasicSalary(int empno)
    {
        GLService service = new GLService();
        var serviceResult = service.EmployeeBasicAndNetSalary(empno.ToString("00000000000000"), Convert.ToInt32(empno).ToString("00000000000000"), DateTime.Now.ToString());

        if (serviceResult != "0")
        {
            var splitedValue = serviceResult.Split('~');
            decimal NewbSal = Convert.ToDecimal(splitedValue[0]);
            return NewbSal;
        }

        // Return 0 if serviceResult is "0" or if any issues occur
        return 0m;
    }
    public decimal SalaryAdjustmentExtraFixed(string empno)
    {
        // Validate the employee number length
        if (empno.Length != 14)
            throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

        decimal station = 0m;

        using (var _connection = DAL.GetConnection())
        {
            // Define the query with a parameter placeholder
            string query = @"
            SELECT COALESCE(SUM(a.Amount), 0) 
            FROM hr_employee_extras_fixed a
            WHERE a.Emp_no = @EmpNo
              AND a.Extra_TypeID = 33 
              AND a.ToDate IS NULL";

            // Define the parameter and its value
            var parameters = new[]
            {
            new MySqlParameter("@EmpNo", MySqlDbType.VarChar) { Value = empno }
        };

            // Execute the query and convert the result to decimal
            var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
            if (result != null)
            {
                station = Convert.ToDecimal(result);
            }
        }

        return station;
    }
    public decimal TotalFixedGross(string empno)
    {
        // Validate the employee number length
        if (empno.Length != 14)
            throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

        decimal totalFixedGross = 0m;

        using (var _connection = DAL.GetConnection())
        {
            // Define the query with parameter placeholders
            string query = @"
            SELECT 
                (
                    COALESCE(
                        (SELECT SUM(a.Amount) 
                         FROM hr_employee_extras_fixed a 
                         WHERE a.Emp_no = hr.Emp_No AND a.Extra_TypeID = 33 AND a.ToDate IS NULL
                        ), 0
                    ) 
                    + 
                    COALESCE(
                        (SELECT FixGrossSalary(hr.Emp_No)
                        ), 0
                    )
                ) AS TotalAmount
            FROM 
                hr_employeepersonaldetail hr
            WHERE 
                hr.Emp_No = @EmpNo;";

            // Define parameters
            var parameters = new[]
            {
            new MySqlParameter("@EmpNo", MySqlDbType.VarChar) { Value = empno }
        };

            // Execute the query and convert the result to decimal
            var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
            if (result != null)
            {
                totalFixedGross = Convert.ToDecimal(result);
            }

            return totalFixedGross;
        }
    }

    public decimal FixGrossSalary(string empno)
    {
        // Validate the employee number length
        if (empno.Length != 14)
            throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

        decimal FixedGross = 0m;

        using (var _connection = DAL.GetConnection())
        {
            // Define the query with parameter placeholders
            string query = @"
        SELECT GetCurrentSalary(@EmployeeNo, NOW()) 
        + IFNULL(
            (SELECT SUM(Fix_Amount) 
             FROM hr_allow_ded_details ad
             INNER JOIN hr_employeead_details ead 
             ON ead.AD_Code = ad.Code
             WHERE ead.Emp_no = @EmployeeNo 
               AND ead.EffectiveTo IS NULL  
               AND ad.Type = 'A'  
               AND ead.AD_Code NOT IN ('000061','007234','008083','008143','009177','009178','009421','011934')
            ), 0.00) 
        + IFNULL(
            (SELECT Amount 
             FROM hr_employee_parttime 
             WHERE Emp_no = @EmployeeNo 
               AND TODate IS NULL 
             LIMIT 1
            ), 0.00) 
        AS FGrossSalary";

            // Define parameters
            var parameters = new[]
            {
            new MySqlParameter("@EmployeeNo", MySqlDbType.VarChar) { Value = empno }
        };

            // Execute the query and convert the result to decimal
            var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
            if (result != null)
            {
                FixedGross = Convert.ToDecimal(result);
            }

            return FixedGross;
        }
    }
    public decimal OtherFixedExtras(string empno)
    {
        // Validate the employee number length
        if (empno.Length != 14)
            throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

        decimal OtherExtraFixed = 0m;

        using (var _connection = DAL.GetConnection())
        {
            // Define the query with parameter placeholders
            string query = @"Select GetOtherFixedExtras(@EmpNo)";


            // Define parameters
            var parameters = new[]
            {
            new MySqlParameter("@EmpNo", MySqlDbType.VarChar) { Value = empno }
        };

            // Execute the query and convert the result to decimal
            var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
            if (result != null)
            {
                OtherExtraFixed = Convert.ToDecimal(result);
            }

            return OtherExtraFixed;
        }
    }
}


class BulkInsertionEmpExtraRecords
{
    public int RowNumber { get; set; }
    public string EmpNO { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public string ExtraType { get; set; }
    public double value { get; set; }
    public string Comments { get; set; }
}

class ProcessEmpExtraRecords
{
    public string Code { get; set; }
    public string EmpNO { get; set; }

    public decimal Amount { get; set; }
    public decimal ExtraDaysFuelAmount { get; set; }
    public decimal ExtraAmountValue { get; set; }

}