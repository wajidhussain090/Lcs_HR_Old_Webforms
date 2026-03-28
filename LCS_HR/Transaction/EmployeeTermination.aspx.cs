using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using OfficeOpenXml;

public partial class EmployeeTermination : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Termination";
        DataRow dr = LCS.checkrights("003", "001", "001"); page_id = "003001001";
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
                string currentUserId = StateHelper.userid;


                if (!IsPostBack)
                {
                    //if (currentUserId == "163" || currentUserId == "135" || currentUserId == "191")
                    //{
                    //    btndelete.Enabled = true;

                    //}
                    //else
                    //{
                    //    btndelete.Enabled = false;
                    //    btndelete.Attributes["disabled"] = "true";

                    //}

                    if (Session["UploadSuccessMessage"] != null)
                    {
                        lblMessage.Text = Session["UploadSuccessMessage"].ToString();
                        lblMessage.Visible = true;

                        Session.Remove("UploadSuccessMessage");
                    }
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();

                }
                else
                {

                    if (currentUserId == "163" || currentUserId == "135" || currentUserId == "191")
                    {
                        btndelete.Enabled = true;

                    }
                    else
                    {
                        btndelete.Enabled = false;
                        btndelete.Attributes["disabled"] = "true";

                    }
                    if (txtTerminationDate.Enabled)
                        if (Request[txtTerminationDate.UniqueID].Length > 0)
                        {
                            txtTerminationDate.Text = Request[txtTerminationDate.UniqueID];
                            _TerminationDate.SelectedDate = DateTime.Parse(Request[txtTerminationDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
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
                                     empDet.Name,
                                     hr.`LeavingReason`,
                                     hr.`Comments`,
                                     DATE_FORMAT(hr.`TerminationDate`, '%d/%m/%Y') TerminationDate
                               
                                   FROM
                                     `hr_employeeterminationdetails` hr inner join `hr_employeepersonaldetail` empDet on hr.`Emp_No`=empdet.`Emp_No`
                                   INNER JOIN lcs_user_location lul ON empDet.P_CITY_CODE=lul.city_code
                                     WHERE lul.userid='" + StateHelper.userid + "' ORDER BY CODE desc  ");
    }
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            txtCode.Text = "Auto Generated";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            txtEmployeeDescription.Enabled = true;
            ddlLeavingReason.SelectedValue = "00";
            txtComments.Text = "";
            _TerminationDate.SelectedDate = StateHelper.workingdate;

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
            Editmode.Value = "1";
            LinkButton _terminationID = sender as LinkButton;



            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
  hr.Code,
  hr.Emp_No,
  empDet.NAME,
  hr.TerminationDate,
  hr.LeavingReason,
  hr.Settlement,
  hr.Comments
  
FROM
  hr_employeeterminationdetails hr INNER JOIN hr_employeepersonaldetail empDet ON hr.Emp_No =empDet.EMP_NO
where hr.Code=@Code 
", new MySqlParameter("@Code", _terminationID.Text.Trim()));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = _terminationID.Text.Trim();
                        txtEmployeeDescription.Text = dt.Rows[0]["name"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["emp_no"].ToString();
                        ddlsattlement.SelectedValue = dt.Rows[0]["Settlement"].ToString();
                        ddlLeavingReason.SelectedIndex = ddlLeavingReason.Items.IndexOf(ddlLeavingReason.Items.FindByText(dt.Rows[0]["LeavingReason"].ToString()));
                        _TerminationDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["TerminationDate"]);
                        txtComments.Text = dt.Rows[0]["Comments"].ToString();
                    }

                }
            }
            buttonscheck();
            txtEmployeeDescription.Enabled = false;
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
    private void ValidateInuptsInsert(MySqlConnection con)
    {


        var isEmployeeExists = LCS.Exists(new List<Tuple<string, string>>(){
            Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No"),
            Tuple.Create<string,string>("hr_employeeterminationdetails","Emp_No=@Emp_No")

        }, con, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()) });

        if (isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
        {

            txtEmployeeDescription.Focus();
            throw new ArgumentException("Employee does not exists in database!");
        }
        if (Editmode.Value != "1")
            if (isEmployeeExists.Tables[1].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
            {

                txtEmployeeDescription.Focus();
                throw new ArgumentException("Employee has been terminated before.");
            }


        DateTime? empAppointDate = null;
        var __empAppointDate = DAL.ExecuteScalar(con, CommandType.Text, @"SELECT APPOINT_DATE FROM  hr_employeepersonaldetail WHERE Emp_No=@Emp_No LIMIT 0,1", new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()) });

        if (__empAppointDate != null)
        {
            empAppointDate = Convert.ToDateTime(__empAppointDate);
        }

        if (empAppointDate != null)
        {

            if (_TerminationDate.SelectedDate.Value <= empAppointDate.Value)
            {
                txtTerminationDate.Focus();
                throw new ArgumentException(string.Format("Termination cannot be equal and smaller than employee's appoint date. i-e {0}", empAppointDate.Value.ToString("dd/MM/yyyy").ToDQuote()));
            }

        }



    }
    private void ValidateInuptsDelete(MySqlConnection con)
    {

        /* Checking if employee in any replacement*/
        var isEmployeeExists = LCS.Exists(new List<Tuple<string, string>>(){
            Tuple.Create<string,string>("hr_employeepersonaldetail","emp_replace=@Emp_No"),

        }, con, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()) });

        if (isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Employee used in replacement.");
        }

        // *** Check Department Strength ***//
        DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT s.`ParentID`,he.DeptCode,p.`P_CITY_CODE`  FROM hr_employeedepartmentdetails he INNER JOIN hr_subdepartment s ON s.`SDID`=he.`DeptCode` INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=he.`Emp_No` WHERE he.Emp_No='" + txtEmployeeCode.Text.Trim() + "' ORDER BY he.`Code` DESC LIMIT 1");

        if (dt.Rows.Count > 0 && dt != null)
        {
            dt = LCS.GetDepartmentStrength(con, dt.Rows[0][0].ToString(), dt.Rows[0][1].ToString(), dt.Rows[0][2].ToString());
            if (Convert.ToInt32(dt.Rows[0][0]) >= Convert.ToInt32(dt.Rows[0][1]))
            {
                throw new ArgumentException("Department Strength is exceed, Department strength set to " + Convert.ToInt16(dt.Rows[0][1]));
            }
        }
        else
        {
            throw new ArgumentException("Employee Department not found.");
        }

    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {


                /* Validation checking */
                ValidateInuptsInsert(con);

                string _terminationCode = LCS.GetID("hr_employeeterminationdetails", "Code");
                string _sqlQuery = @"INSERT INTO hr_employeeterminationdetails  
VALUES
  (
    @Code,
    @Emp_No,
    @TerminationDate,
    @LeavingReason,
    @Settlement,
    @Comments,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @UpdatedDate
  ) ;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {

                          new MySqlParameter("@Code",_terminationCode),
                          new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                          new MySqlParameter("@TerminationDate",_TerminationDate.SelectedDate),
                          new MySqlParameter("@LeavingReason",ddlLeavingReason.SelectedItem.Text.Trim()),
                          new MySqlParameter("@Settlement",ddlsattlement.SelectedValue),
                          new MySqlParameter("@Comments",txtComments.Text.Trim()),
                          new MySqlParameter("@createdby",StateHelper.userid),
                          new MySqlParameter("@Created_Date",DateTime.Now)
                        };

                _sqlQuery = string.Concat(_sqlQuery, @"UPDATE hr_employeepersonaldetail SET LEFT_DATE = @LEFT_DATE, EMP_STATUS = @EMP_STATUS, generate_salary = @salary,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy WHERE EMP_NO= @EMP_NO;
                  Update hr_employeedepartmentdetails Set ToDate = @LEFT_DATE, Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy Where  EMP_NO = @EMP_NO  And ToDate is null;
                  Update hr_employeejobdetails Set EffectiveTo = @LEFT_DATE, Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy Where   EMP_NO= @EMP_NO   And EffectiveTo is null;
                  Update hr_employeelocationdetails Set ToDate = @LEFT_DATE, Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy Where    EMP_NO= @EMP_NO  And ToDate is null;
                  Update hr_employeedivisiondetails Set ToDate = @LEFT_DATE, Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy Where   EMP_NO= @EMP_NO   And ToDate is null;
                  Update hr_employeeroutecode Set ToDate = @LEFT_DATE, Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy Where  EMP_NO = @EMP_NO  And ToDate is null;
                  ");
                paramaters.Add(new MySqlParameter("@LEFT_DATE", _TerminationDate.SelectedDate));
                paramaters.Add(new MySqlParameter("@EMP_STATUS", ddlsattlement.SelectedValue == "Y" ? "S" : "I"));
                paramaters.Add(new MySqlParameter("@salary", "N"));
                paramaters.Add(new MySqlParameter("@UpdatedDate", DateTime.Now));
                paramaters.Add(new MySqlParameter("@UpdatedBy", StateHelper.userid));


                _sqlQuery = string.Concat(_sqlQuery, @"UPDATE lcs_user.user_users  SET IsActive = b'0' WHERE RelationalId = @EMP_NO;");

                //_transaction = con.BeginTransaction();
                int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());
                //_transaction.Commit();
                if (noOfRowsInserted == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }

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
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                ValidateInuptsInsert(con);
                string _sqlQuery = @"UPDATE hr_employeeterminationdetails 
SET  
  TerminationDate = @TerminationDate,
  LeavingReason = @LeavingReason,
  Settlement=@Settlement,
  Comments = @Comments,  
  UpdatedBy = @UpdatedBy,
  Updated_Date = @UpdatedDate 
WHERE Code = @Code ;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                          new MySqlParameter("@Code",txtCode.Text.Trim()),
                          new MySqlParameter("@TerminationDate",_TerminationDate.SelectedDate),
                          new MySqlParameter("@LeavingReason",ddlLeavingReason.SelectedItem.Text.Trim()),
                          new MySqlParameter("@Settlement",ddlsattlement.SelectedValue),
                          new MySqlParameter("@Comments",txtComments.Text.Trim()),
                          //new MySqlParameter("@updatedby",StateHelper.userid),
                          //new MySqlParameter("@Updated_Date",DateTime.Now),
                        };
                /* Updating employee Personal Detail */
                _sqlQuery = string.Concat(_sqlQuery, @"UPDATE hr_employeepersonaldetail SET LEFT_DATE = @LEFT_DATE, EMP_STATUS = @EMP_STATUS, generate_salary = @salary,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy  WHERE EMP_NO = @EMP_NO;
                                                 Update hr_employeedepartmentdetails Set ToDate = @LEFT_DATE Where  EMP_NO  = @EMP_NO And ToDate is null;
                                                 Update hr_employeejobdetails Set EffectiveTo = @LEFT_DATE ,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy Where  EMP_NO  = @EMP_NO  And EffectiveTo is null;
                                                 Update hr_employeelocationdetails Set ToDate = @LEFT_DATE ,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy Where  EMP_NO  = @EMP_NO And ToDate is null;
                                                 Update hr_employeedivisiondetails Set ToDate = @LEFT_DATE,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy Where  EMP_NO  = @EMP_NO  And ToDate is null;
                                                 Update hr_employeeroutecode Set ToDate = @LEFT_DATE, Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy Where  EMP_NO = @EMP_NO  And ToDate is null;
");
                paramaters.Add(new MySqlParameter("@LEFT_DATE", _TerminationDate.SelectedDate));
                paramaters.Add(new MySqlParameter("@EMP_STATUS", ddlsattlement.SelectedValue == "Y" ? "S" : "I"));
                paramaters.Add(new MySqlParameter("@salary", ddlsattlement.SelectedValue == "Y" ? "Y" : "N"));
                paramaters.Add(new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()));
                paramaters.Add(new MySqlParameter("@UpdatedDate", DateTime.Now));
                paramaters.Add(new MySqlParameter("@UpdatedBy", StateHelper.userid));

                //int updatedRecords = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                //if (updatedRecords == -1)
                //{
                //    throw new ArgumentException("Error while updating data in the database");
                //}
                int updatedRecords = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                if (updatedRecords <= 0)
                {
                    throw new ArgumentException("No records were updated. Please verify the input data.");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record updated Successfully", false);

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
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            if (StateHelper.userid == "135" || StateHelper.userid == "163" || StateHelper.userid == "191")
            {
                using (var con = DAL.GetConnection())
                {
                    _transaction = con.BeginTransaction();
                    //  ValidateInuptsDelete(con);



                    if (LCS.CheckReferences("hr_employeeterminationdetails", new Dictionary<string, object> { { "Code", txtCode.Text.Trim() } }))
                    {
                        throw new ArgumentException("This Record has been referenced in another table");
                    }
                    string qry = @"delete from hr_employeeterminationdetails where Code = @Code;";
                    List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                          new MySqlParameter("@Code",txtCode.Text.Trim()),
                        };
                    /* Updating employee Personal Detail */
                    qry = string.Concat(qry, @"UPDATE hr_employeepersonaldetail SET LEFT_DATE = @LEFT_DATE, EMP_STATUS = @EMP_STATUS, generate_salary = @salary,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy WHERE EMP_NO = @EMP_NO;
                                           UPDATE hr_employeedepartmentdetails  SET ToDate = NULL,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy WHERE  EMP_NO  = @EMP_NO ORDER BY Created_Date DESC LIMIT 1;
                                           UPDATE hr_employeejobdetails SET EffectiveTo = NULL ,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy WHERE  EMP_NO  = @EMP_NO ORDER BY Created_Date DESC LIMIT 1;
                                           UPDATE hr_employeelocationdetails SET ToDate = NULL ,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy WHERE  EMP_NO  = @EMP_NO ORDER BY `Created_Date` DESC LIMIT 1;
                                           UPDATE hr_employeedivisiondetails  SET ToDate = NULL ,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy   WHERE  EMP_NO  = @EMP_NO ORDER BY Created_Date DESC LIMIT 1;
                                           UPDATE hr_employeeroutecode  SET ToDate = NULL,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy WHERE  EMP_NO  = @EMP_NO ORDER BY Created_Date DESC LIMIT 1;
");
                    paramaters.Add(new MySqlParameter("@LEFT_DATE", DBNull.Value));
                    paramaters.Add(new MySqlParameter("@EMP_STATUS", "A"));
                    paramaters.Add(new MySqlParameter("@salary", "Y"));
                    paramaters.Add(new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()));
                    paramaters.Add(new MySqlParameter("@UpdatedDate", DateTime.Now));
                    paramaters.Add(new MySqlParameter("@UpdatedBy", StateHelper.userid));
                    int noOfDeletedRecords = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters.ToArray());

                    if (noOfDeletedRecords == -1)
                    {
                        throw new ArgumentException("Error while deleting data in the database");
                    }
                    _transaction.Commit();
                    getdata();
                    buttonscheck();
                    message("Record deleted Successfully", false);
                }
            }
            else
            {
                throw new Exception("You are not Authrized person to delete the Record ");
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
                        txtEmployeeDescription.Text = result[0].Split('~')[1];
                        txtEmployeeCode.Text = result[1];
                        ddlLeavingReason.Focus();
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
    protected void btnBulkUpload_Click(object sender, EventArgs e)
    {

        if (!bulkEmployeeTermination.HasFile)
        {
            message("Please select an Excel file to upload.", true);
            return;
        }

        MySqlTransaction _transaction = null;

        try
        {
            using (var con = DAL.GetConnection())
            {

                _transaction = con.BeginTransaction();
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage(bulkEmployeeTermination.FileContent))
                {
                    if (package.Workbook.Worksheets.Count == 0)
                        throw new Exception("The uploaded Excel file does not contain any worksheets.");

                    ExcelWorksheet worksheet = package.Workbook.Worksheets.First();
                    DataTable dt = new DataTable();
                    // new code 
                    for (int col = 1; col <= worksheet.Dimension.Columns; col++)
                        dt.Columns.Add(worksheet.Cells[1, col].Text.Trim());
                    for (int row = 2; row <= worksheet.Dimension.Rows; row++)
                    {
                        DataRow dataRow = dt.NewRow();
                        bool hasData = false;


                        for (int col = 1; col <= dt.Columns.Count; col++)
                        {
                            string cellValue = worksheet.Cells[row, col].Text.Trim();
                            dataRow[col - 1] = cellValue;


                            if (!string.IsNullOrEmpty(cellValue))
                            {
                                hasData = true;
                            }
                        }


                        if (hasData)
                        {
                            dt.Rows.Add(dataRow);
                        }
                        else
                        {
                            // Optionally, you can log or output that this row was skipped
                            // Example: Console.WriteLine($"Skipping empty row {row}");
                        }
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        string empCode = row["EmpCode"].ToString().Trim();
                        DateTime TerminationDate = DateTime.Parse(row["TerminationDate"].ToString());
                        string LeavingReason = row["LeavingReason"].ToString().Trim();
                        string IsFinalSettalment = row["IsFinalSettlement"].ToString().ToUpper();
                        string comments = row["Comments"].ToString().Trim();

                        if (IsFinalSettalment == "YES" || IsFinalSettalment == "Y")
                        {
                            IsFinalSettalment = "Y";
                        }
                        else
                        {
                            IsFinalSettalment = "N";
                        }

                        if (!string.IsNullOrEmpty(empCode))
                        {
                            if (empCode.Length <= 5)
                            {
                                empCode = empCode.PadLeft(14, '0');
                            }
                        }


                        string checkQuery = "SELECT COUNT(*) FROM hr_employeeterminationdetails WHERE Emp_No = @Emp_No";
                        var checkParams = new List<MySqlParameter>
    {
        new MySqlParameter("@Emp_No", empCode)
    };

                        object result = DAL.ExecuteScalar(con, CommandType.Text, checkQuery, checkParams.ToArray());
                        int existingCount = Convert.ToInt32(result);

                        if (existingCount > 0)
                        {

                            continue;
                        }


                        string _terminationCode = LCS.BulkUploadGetID("hr_employeeterminationdetails", "Code");
                        string _sqlQuery = @"INSERT INTO hr_employeeterminationdetails  
VALUES
  (
    @Code,
    @Emp_No,
    @TerminationDate,
    @LeavingReason,
    @Settlement,
    @Comments,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @UpdatedDate
  ) ;";
                        List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {

                          new MySqlParameter("@Code",_terminationCode),
                          new MySqlParameter("@Emp_No",empCode),
                          new MySqlParameter("@TerminationDate",TerminationDate),
                          new MySqlParameter("@LeavingReason",LeavingReason),
                          new MySqlParameter("@Settlement",IsFinalSettalment),
                          new MySqlParameter("@Comments",comments),
                          new MySqlParameter("@createdby",StateHelper.userid),
                          new MySqlParameter("@Created_Date",DateTime.Now),
                          //new MySqlParameter("@updatedby",StateHelper.userid),
                          //new MySqlParameter("@Updated_Date",DateTime.Now),
                        };


                        _sqlQuery = string.Concat(_sqlQuery, @"UPDATE hr_employeepersonaldetail SET LEFT_DATE = @LEFT_DATE, EMP_STATUS = @EMP_STATUS, generate_salary = @salary,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy WHERE EMP_NO = @EMP_NO;
                                                       Update hr_employeedepartmentdetails Set ToDate = @LEFT_DATE,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy Where  EMP_NO  = @EMP_NO And ToDate is null;
                                                       Update hr_employeejobdetails Set EffectiveTo = @LEFT_DATE,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy Where  EMP_NO  = @EMP_NO And EffectiveTo is null;
                                                       Update hr_employeelocationdetails Set ToDate = @LEFT_DATE,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy Where  EMP_NO  = @EMP_NO And ToDate is null;
                                                       Update hr_employeedivisiondetails Set ToDate = @LEFT_DATE,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy Where  EMP_NO  = @EMP_NO And ToDate is null;
                                                       Update hr_employeeroutecode Set ToDate = @LEFT_DATE,Updated_Date=@UpdatedDate,UpdatedBy=@UpdatedBy Where  EMP_NO  = @EMP_NO And ToDate is null;
                                                       ");
                        paramaters.Add(new MySqlParameter("@LEFT_DATE", TerminationDate));
                        paramaters.Add(new MySqlParameter("@EMP_STATUS", IsFinalSettalment == "Y" ? "S" : "I"));
                        paramaters.Add(new MySqlParameter("@salary", "N"));
                        paramaters.Add(new MySqlParameter("@UpdatedDate", DateTime.Now));
                        paramaters.Add(new MySqlParameter("@UpdatedBy", StateHelper.userid));

                        _sqlQuery = string.Concat(_sqlQuery, @"UPDATE lcs_user.user_users  SET IsActive = b'0' WHERE RelationalId = @EMP_NO;");


                        try
                        {
                            int insertResult = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());




                            if (insertResult <= 0)
                                throw new Exception($"Insert failed for EmpCode: {empCode}");

                        }
                        catch (MySqlException ex)
                        {
                            ErrorLogger.LogError(ex);
                            message("Database Error", true);
                        }


                    }
                }

                _transaction.Commit();

                Session["UploadSuccessMessage"] = "Bulk Upload Complated Sucessfully";
                Response.Redirect(Request.RawUrl);
                //message("Bulk upload completed successfully.", false);
                getdata();
                buttonscheck();
            }
        }
        catch (Exception ex)
        {
            if (_transaction != null && _transaction.Connection?.State == ConnectionState.Open)
                _transaction.Rollback();

            ErrorLogger.LogError(ex);
            message("Bulk upload failed: " + ex.Message, true);
        }
    }
}
