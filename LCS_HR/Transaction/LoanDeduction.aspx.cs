using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;
using System.Web.Services;
using OfficeOpenXml;

public partial class LoanDeduction : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Loan Deduction";
        DataRow dr = LCS.checkrights("003", "004", "004"); page_id = "003004004";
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

                    if (txtDeductionDate.Enabled)
                        if (Request[txtDeductionDate.UniqueID].Length > 0)
                        {
                            txtDeductionDate.Text = Request[txtDeductionDate.UniqueID];
                            _decutionDate.SelectedDate = DateTime.Parse(Request[txtDeductionDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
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
  hr.`LDed_No`,
  hr.Emp_No,
  empDet.Name,
  lntype.FullName LoanName,
  hr.`DeductionDate`,
  hr.`DeductionAmount`,
  hr.`Balance`
FROM hr_employeeloandeduction hr
  INNER JOIN hr_employeepersonaldetail empDet
    ON hr.emp_no = empDet.emp_no
  INNER JOIN `hr_employeeloandisbursed` lnDis
    ON hr.`LD_No` = lnDis.`LD_No`
  INNER JOIN hr_loantypes lntype
    ON hr.LoanCode = lntype.Code
  INNER JOIN lcs_user_location lul
    ON lul.city_code = empDet.P_CITY_CODE
                                     WHERE lul.userid='" + StateHelper.userid + "' ORDER BY hr.LDed_No Desc");
    }
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            txtCode.Text = "Auto Generated";
            txtLoanDisbursedDescription.Text = "";
            txtLoanDisbursedCode.Text = "";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            txtLoanCode.Text = "";
            txtLoanDescription.Text = "";
            txtComments.Text = "";
            txtBalance.Text = "";
            txtAmount.Text = "";
            txtDisbursedAmount.Text = "";

            _decutionDate.SelectedDate = StateHelper.workingdate;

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
            LinkButton _loanDeducationCode = sender as LinkButton;

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"
SELECT 
  hr.`LDed_No`,
hr.`Emp_No`,  
hr.`LD_No`,
  empdet.NAME,
hr.`LoanCode`,  
  lntype.FullName LoanName,
  hr.`DeductionDate`,
  hr.`DeductionAmount`,
  lnDis.DisbursedAmount,
  hr.`Balance` ,
hr.comments
FROM
  hr_employeeloandeduction hr 
  INNER JOIN hr_employeepersonaldetail empDet 
    ON hr.Emp_No = empdet.EMP_NO 
  INNER JOIN `hr_employeeloandisbursed` lnDis 
    ON hr.`LD_No` = lnDis.`LD_No` 
  INNER JOIN hr_loantypes lntype 
    ON hr.LoanCode = lntype.Code 

WHERE    hr.`LDed_No`=@LDed_No
", new MySqlParameter("@LDed_No", _loanDeducationCode.Text.Trim()));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = _loanDeducationCode.Text.Trim();
                        txtLoanDisbursedDescription.Text = dt.Rows[0]["NAME"].ToString();
                        txtLoanDisbursedCode.Text = dt.Rows[0]["LD_No"].ToString();
                        txtEmployeeDescription.Text = dt.Rows[0]["NAME"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["EMP_NO"].ToString();
                        txtLoanCode.Text = dt.Rows[0]["LoanCode"].ToString();
                        txtLoanDescription.Text = dt.Rows[0]["LoanName"].ToString();
                        _decutionDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["DeductionDate"]);
                        txtAmount.Text = dt.Rows[0]["DeductionAmount"].ToString();
                        txtDisbursedAmount.Text = dt.Rows[0]["DisbursedAmount"].ToString();
                        txtBalance.Text = dt.Rows[0]["Balance"].ToString();
                        txtComments.Text = dt.Rows[0]["comments"].ToString();

                    }

                }
            }
            buttonscheck();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred", true);
        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false); Context.ApplicationInstance.CompleteRequest();
    }

    private void ValidateBalance()
    {
        if (!string.IsNullOrEmpty(txtAmount.Text))
        {
            if (!string.IsNullOrEmpty(txtBalance.Text))
            {
                decimal _balance;
                decimal _amount;
                if (decimal.TryParse(txtBalance.Text.Trim(), out _balance) && decimal.TryParse(txtAmount.Text.Trim(), out _amount))
                {
                    if (_balance < _amount)
                    {
                        throw new ArgumentException("Deduction amount cannot be greater Balance amount.");
                    }
                }
            }
        }
    }
    private void ValidateInuptsInsert(MySqlConnection con)
    {


        ValidateBalance();

        //var result = LCS.Exists(
        //    new List<Tuple<string, string>>()
        //    {
        //        Tuple.Create<string,string>("hr_employeeloandeduction","LD_No=@LD_No")
        //    }
        //    , con, new MySqlParameter[] { new MySqlParameter("@LD_No", txtLoanDisbursedCode.Text.Trim()) });
        //if (result != null)
        //{
        //    if (result.Tables.Count > 0)
        //    {
        //        if (result.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
        //        {
        //            txtLoanDescription.Focus();
        //            throw new ArgumentException("Selected Loan Disbursed has been deducted already.");
        //        }
        //    }
        //}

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
                ValidateInuptsInsert(con);



                string _loanDeductionCode = LCS.GetID("hr_employeeloandeduction", "LDed_No");
                string _sqlQuery = @"INSERT INTO hr_employeeloandeduction
VALUES
  (
    @LDed_No,
    @LD_No,
    @Emp_No,
    @LoanCode,
    @DeductionDate,
    @DeductionAmount,
    @Balance,    
    @Comments,
-- added new column in table IsManual 
  
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) ;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                        new MySqlParameter("@LDed_No",_loanDeductionCode),
                        new MySqlParameter("@LD_No",txtLoanDisbursedCode.Text.Trim()),
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                        new MySqlParameter("@LoanCode",txtLoanCode.Text.Trim()),
                        new MySqlParameter("@DeductionDate",_decutionDate.SelectedDate.Value),
                        new MySqlParameter("@DeductionAmount",string.IsNullOrEmpty(txtAmount.Text)?DBNull.Value:(object)txtAmount.Text.Trim()),
                        new MySqlParameter("@Balance",decimal.Parse(txtBalance.Text.Trim())-decimal.Parse(txtAmount.Text.Trim())),
                        new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),
                        new MySqlParameter("@createdby",StateHelper.userid),
                        new MySqlParameter("@Created_Date",DateTime.Now),
                        new MySqlParameter("@updatedby",StateHelper.userid),
                        new MySqlParameter("@Updated_Date",DateTime.Now)
                        };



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
        ValidateBalance();
        var result = LCS.Exists(
            new List<Tuple<string, string>>()
            {
                Tuple.Create<string,string>("hr_employeeloandeduction","LD_No=@LD_No and LDed_No<>@LDed_No")
            }
            , con, new MySqlParameter[] { new MySqlParameter("@LD_No", txtLoanDisbursedCode.Text.Trim()), new MySqlParameter("@LDed_No", txtCode.Text.Trim()) });
        if (result != null)
        {
            if (result.Tables.Count > 0)
            {
                if (result.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
                {
                    txtLoanDescription.Focus();
                    throw new ArgumentException("Selected Loan Disbursed has been deducted already.");
                }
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
                _transaction = con.BeginTransaction();
                ValidateInputsForUpdate(con);


                string _sqlQuery = @"UPDATE 
  hr_employeeloandeduction 
SET 
  LD_No = @LD_No,
  Emp_No = @Emp_No,
  LoanCode = @LoanCode,
  DeductionDate = @DeductionDate,
  DeductionAmount = @DeductionAmount,
  Balance = @Balance,
  Comments = @Comments,  
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE LDed_No = @LDed_No ;
";
                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                       new MySqlParameter("@LDed_No",txtCode.Text.Trim()),
                        new MySqlParameter("@LD_No",txtLoanDisbursedCode.Text.Trim()),
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                        new MySqlParameter("@LoanCode",txtLoanCode.Text.Trim()),
                        new MySqlParameter("@DeductionDate",_decutionDate.SelectedDate.Value),
                        new MySqlParameter("@DeductionAmount",string.IsNullOrEmpty(txtAmount.Text)?DBNull.Value:(object)txtAmount.Text.Trim()),
                        new MySqlParameter("@Balance",string.IsNullOrEmpty(txtBalance.Text)?DBNull.Value:(object)txtBalance.Text.Trim()),
                        new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),
                        new MySqlParameter("@updatedby",StateHelper.userid),
                        new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                /* Recording Changes before update */

                var _params = new MySqlParameter[] { new MySqlParameter("@LDed_No", txtCode.Text.Trim()) };

                LCS.AuditChanges(con, "hr_employeeloandeduction", "U", _params);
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

                //ValidateInputsForUpdate(con);
                _transaction = con.BeginTransaction();
                if (LCS.CheckReferences("hr_employeeloandeduction", new Dictionary<string, object> { { "LDed_No", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_employeeloandeduction where LDed_No = @LDed_No";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@LDed_No",txtCode.Text.Trim()),
                        };
                /* Recording Changes before delete */

                LCS.AuditChanges(con, "hr_employeeloandeduction", "D", paramaters);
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


    protected void dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label _DeductionDate = (Label)e.Row.FindControl("lblDeductionDate");

            if (_DeductionDate != null)
            {
                if (!string.IsNullOrEmpty(_DeductionDate.Text))
                {
                    _DeductionDate.Text = DateTime.Parse(_DeductionDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }

        }
    }
    protected void txtLoanReqDescription_TextChanged(object sender, EventArgs e)
    {
        try
        {
            var id = LCS.SplitString(((TextBox)sender).Text);
            if (id != null)
            {
                if (id.Count() == 2)
                {
                    using (var con = DAL.GetConnection())
                    {
                        var loanrequestExists = LCS.Exists(
                            new List<Tuple<string, string>>() {
                        Tuple.Create<string,string>("hr_employeeloandisbursed","LD_No=@LD_No")
                        }
                            , con,
                            new MySqlParameter[] { new MySqlParameter("@LD_No", id[1]) }
                            );
                        if (loanrequestExists.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
                        {
                            var result = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
  hr.Emp_No,
  empdet.`NAME` empName,
  hr.LoanCode,
  lntype.`FullName` loanName,
  hr.`DisbursedAmount`,
  (select ifnull(sum(DeductionAmount),0) from hr_employeeloandeduction where LD_No=hr.LD_No) abc,
  (hr.`DisbursedAmount`-(select ifnull(sum(DeductionAmount),0) from hr_employeeloandeduction where LD_No=hr.LD_No) )Balance
FROM
  `hr_employeeloandisbursed` hr 
  INNER JOIN hr_employeepersonaldetail empDet ON hr.`Emp_No`=empDet.`Emp_No`
  INNER JOIN hr_loantypes lnType ON hr.`LoanCode`=lnType.`Code`
  where (hr.`DisbursedAmount`-(select ifnull(sum(DeductionAmount),0) from hr_employeeloandeduction where LD_No=hr.LD_No))>0
and hr.`LD_No`=@LD_No  
 ", new MySqlParameter("@LD_No", id[1]));
                            if (result != null)
                            {
                                if (result.Rows.Count > 0)
                                {
                                    txtLoanDisbursedCode.Text = id[1];
                                    txtLoanDisbursedDescription.Text = "";
                                    txtEmployeeCode.Text = result.Rows[0]["Emp_No"].ToString();
                                    txtEmployeeDescription.Text = result.Rows[0]["empName"].ToString();
                                    txtLoanCode.Text = result.Rows[0]["LoanCode"].ToString();
                                    txtLoanDescription.Text = result.Rows[0]["loanName"].ToString();
                                    txtBalance.Text = result.Rows[0]["Balance"].ToString();

                                    if (!Convert.IsDBNull(result.Rows[0]["DisbursedAmount"]))
                                    {
                                        //txtAmount.Text = result.Rows[0]["DisbursedAmount"].ToString();
                                        txtDisbursedAmount.Text = result.Rows[0]["DisbursedAmount"].ToString();

                                    }
                                    else
                                    {
                                        //txtAmount.Text = "";
                                        txtDisbursedAmount.Text = "";

                                    }

                                    txtLoanDisbursedDescription.Text = id[0];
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

                            throw new ArgumentException("Loan disbursed does not exists.");
                        }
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
        catch (ArgumentException ex)
        {
            CleanUp();
            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            CleanUp();
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);
        }
    }
    private void CleanUp()
    {
        txtLoanDisbursedCode.Text = "";
        txtLoanDisbursedDescription.Text = "";
        txtEmployeeCode.Text = "";
        txtEmployeeDescription.Text = "";
        txtLoanCode.Text = "";
        txtLoanDescription.Text = "";
        txtAmount.Text = "";
        txtBalance.Text = "";
        txtComments.Text = "";
        txtDisbursedAmount.Text = "";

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

        if (!bulkEmployeeloanDeduction.HasFile)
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

                using (var package = new ExcelPackage(bulkEmployeeloanDeduction.FileContent))
                {
                    if (package.Workbook.Worksheets.Count == 0)
                        throw new Exception("The uploaded Excel file does not contain any worksheets.");

                    ExcelWorksheet worksheet = package.Workbook.Worksheets.First();
                    DataTable dt = new DataTable();

                    for (int col = 1; col <= worksheet.Dimension.Columns; col++)
                        dt.Columns.Add(worksheet.Cells[1, col].Text.Trim());

                    for (int row = 2; row <= worksheet.Dimension.Rows; row++)
                    {
                        DataRow dataRow = dt.NewRow();
                        for (int col = 1; col <= dt.Columns.Count; col++)
                            dataRow[col - 1] = worksheet.Cells[row, col].Text.Trim();
                        dt.Rows.Add(dataRow);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        string empCode = row["EmpCode"].ToString().Trim();
                        string disbursedcode = row["LoanDisbursedCode"].ToString().Trim();
                        // decimal deductionamount = Convert.ToDecimal(row["DeductionAmount"]);
                        DateTime deductiondate = DateTime.Parse(row["DeductionDate"].ToString());
                        string comments = row["Comments"].ToString().Trim();
                        //decimal Balance = Convert.ToDecimal(row["Balance"]);
                        string Loantype = row["Loan_Type"].ToString().Trim();
                        decimal balance = row["Balance"] != DBNull.Value ? Convert.ToDecimal(row["Balance"]) : 0;
                        decimal deductionamount = row["DeductionAmount"] != DBNull.Value ? Convert.ToDecimal(row["DeductionAmount"]) : 0;
                        decimal newBalance = balance - deductionamount;

                        if(empCode.Length == 13)
                        {
                            empCode = empCode.PadLeft(14, '0');
                        }
                        if (!string.IsNullOrEmpty(empCode))
                        {
                            if (empCode.Length <= 5)
                            {
                                empCode = empCode.PadLeft(14, '0');
                            }
                        }

                        string LoancodeQuery = "SELECT t.Code FROM hr_loantypes t WHERE t.FullName LIKE @LoanType LIMIT 1";
                        MySqlParameter LoantypeParam = new MySqlParameter("@LoanType", row["Loan_Type"].ToString().Trim());
                        object LoanTypeCodeobj = DAL.ExecuteScalar(_transaction, CommandType.Text, LoancodeQuery, LoantypeParam);
                        if (LoanTypeCodeobj == null || LoanTypeCodeobj == DBNull.Value)
                        {
                            throw new Exception($"Loan Type '{row["Loan_Type"]}' not found.");
                        }


                        string _loanDeductionCode = LCS.BulkUploadGetID("hr_employeeloandeduction", "LDed_No");
                        string insertquery = @"INSERT INTO hr_employeeloandeduction
VALUES
  (
    @LDed_No,
    @LD_No,
    @Emp_No,
    @LoanCode,
    @DeductionDate,
    @DeductionAmount,
    @Balance,    
    @Comments,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) ;";
                        List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                        new MySqlParameter("@LDed_No",_loanDeductionCode),
                        new MySqlParameter("@LD_No",disbursedcode),
                        new MySqlParameter("@Emp_No",empCode),
                        new MySqlParameter("@LoanCode",LoanTypeCodeobj),
                        new MySqlParameter("@DeductionDate",deductiondate),
                        new MySqlParameter("@DeductionAmount",deductionamount),
                        new MySqlParameter("@Balance",newBalance),
                        new MySqlParameter("@Comments",comments),
                        new MySqlParameter("@createdby",StateHelper.userid),
                        new MySqlParameter("@Created_Date",DateTime.Now),
                        new MySqlParameter("@updatedby",StateHelper.userid),
                        new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                        try
                        {
                            int insertResult = DAL.ExecuteNonQuery(con, CommandType.Text, insertquery, paramaters.ToArray());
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
                message("Bulk upload completed successfully.", false);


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