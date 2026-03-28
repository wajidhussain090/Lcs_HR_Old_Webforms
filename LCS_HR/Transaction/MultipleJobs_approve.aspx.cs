using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class EmployeeActivation : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Multiple Jobs Approve";
        DataRow dr = LCS.checkrights("003", "001", "011"); page_id = "003001011";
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
                if (!IsPostBack)
                {
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();

                }
                else
                {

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
        return DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT j.code,he.NAME,j.emp_no,j.date entrydate,j.comments FROM hr_multiplejobs j INNER JOIN hr_employeepersonaldetail he ON he.EMP_NO=j.emp_no INNER JOIN lcs_user_location lul ON he.P_CITY_CODE=lul.city_code WHERE lul.userid='" + StateHelper.userid + "' ORDER BY j.CODE DESC");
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
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT j.code,he.NAME,j.emp_no,j.date entrydate,j.comments FROM hr_multiplejobs j INNER JOIN hr_employeepersonaldetail he ON he.EMP_NO=j.emp_no where j.Code=@Code 
", new MySqlParameter("@Code", _terminationID.Text.Trim()));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = _terminationID.Text.Trim();
                        txtEmployeeDescription.Text = dt.Rows[0]["name"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["emp_no"].ToString();
                        txtComments.Text = dt.Rows[0]["comments"].ToString();
                        _TerminationDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["entrydate"]);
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

        /* Checking if employee exists*/
        var isEmployeeExists = LCS.Exists(new List<Tuple<string, string>>(){
            Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No"),
            Tuple.Create<string,string>("hr_multiplejobs","Emp_No=@Emp_No")

        }, con, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()) });

        if (isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
        {

            txtEmployeeDescription.Focus();
            throw new ArgumentException("Employee does not exists in database!");
        }
        if (Editmode.Value != "1")
            if (isEmployeeExists.Tables[1].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
            {

                // txtEmployeeDescription.Focus();
                //  throw new ArgumentException("Employee has been Approved already.");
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
                throw new ArgumentException(string.Format("Approve date cannot be equal and smaller than employee's appoint date. i-e {0}", empAppointDate.Value.ToString("dd/MM/yyyy").ToDQuote()));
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


                /* Validation checking */
                ValidateInuptsInsert(con);

                string _terminationCode = LCS.GetID("hr_multiplejobs", "Code");
                string _sqlQuery = @"INSERT INTO hr_multiplejobs  
VALUES
  (
    @Code,
    @Emp_No,
    @Date,
    @Comments,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) ;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {

                          new MySqlParameter("@Code",_terminationCode),
                          new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                          new MySqlParameter("@Date",_TerminationDate.SelectedDate),
                          new MySqlParameter("@Comments",txtComments.Text.Trim()),
                          new MySqlParameter("@createdby",StateHelper.userid),
                          new MySqlParameter("@Created_Date",DateTime.Now),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now),
                        };

                _sqlQuery = string.Concat(_sqlQuery, @"UPDATE hr_employeepersonaldetail SET dual_job_approve = 'Y' WHERE EMP_NO = @EMP_NO;");
                paramaters.Add(new MySqlParameter("@EMP_STATUS", "I"));


                _transaction = con.BeginTransaction();
                int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());
                _transaction.Commit();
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
                string _sqlQuery = @"UPDATE hr_multiplejobs 
SET  
  date = @date,
  Comments = @Comments,  
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE Code = @Code ;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                          new MySqlParameter("@Code",txtCode.Text.Trim()),
                          new MySqlParameter("@date",_TerminationDate.SelectedDate),
                          new MySqlParameter("@Comments",txtComments.Text.Trim()),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now),
                        };
                /* Updating employee Personal Detail */
                _sqlQuery = string.Concat(_sqlQuery, @"UPDATE hr_employeepersonaldetail SET dual_job_approve = 'Y' WHERE EMP_NO = @EMP_NO;");
                paramaters.Add(new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()));


                /* Recording Changes before update */

                LCS.AuditChanges(con, "hr_multiplejobs", "U", new MySqlParameter("@Code", txtCode.Text.Trim()), new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()));
                LCS.AuditChanges(con, "hr_employeepersonaldetail", "U", new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()));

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
            using (var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                if (LCS.CheckReferences("hr_multiplejobs", new Dictionary<string, object> { { "Code", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_multiplejobs where Code = @Code;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                          new MySqlParameter("@Code",txtCode.Text.Trim()),
                        };
                /* Updating employee Personal Detail */
                qry = string.Concat(qry, @"UPDATE hr_employeepersonaldetail SET dual_job_approve = 'N' WHERE EMP_NO = @EMP_NO;");
                paramaters.Add(new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()));
                /* Recording Changes before Delete */

                LCS.AuditChanges(con, "hr_multiplejobs", "D", new MySqlParameter("@Code", txtCode.Text.Trim()), new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()));
                LCS.AuditChanges(con, "hr_employeepersonaldetail", "U", new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()));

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
                        if (CheckInactiveEmployeeCityWise(result[0].Split('~')[1], result[1]))
                        {
                            txtEmployeeDescription.Text = result[0].Split('~')[1];
                            txtEmployeeCode.Text = result[1];
                            txtComments.Focus();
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



    private static bool CheckInactiveEmployeeCityWise(string empName, string emp_No)
    {
        bool ifExists = false;
        //        string sqlQuery = @"SELECT
        //  1
        //FROM hr_employeepersonaldetail e
        //  INNER JOIN hr_employeedepartmentdetails deptDet
        //    ON e.emp_no = deptDet.emp_no
        //  INNER JOIN hr_department dept
        //    ON deptDet.DeptCode = dept.Code
        //WHERE deptDet.ToDate IS NULL AND e.LEFT_DATE IS NULL AND e.EMP_STATUS = 'I'
        // AND e.P_CITY_CODE IN (" + StateHelper.usercities + ")";


        string sqlQuery = @"SELECT 1
FROM hr_employeepersonaldetail e INNER JOIN hr_employeedepartmentdetails deptDet ON e.EMP_NO = deptDet.Emp_No 
INNER JOIN hr_department dept ON deptDet.DeptCode = dept.Code where deptDet.ToDate IS NULL and e.LEFT_DATE IS NULL AND e.dual_job_approve='N' AND e.emp_no=@emp_no AND e.P_CITY_CODE IN (" + StateHelper.usercities + ")";
        List<MySqlParameter> _params = new List<MySqlParameter>() {
        new MySqlParameter("@Name",empName),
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
        ifExists = true;
        return ifExists;
    }





}