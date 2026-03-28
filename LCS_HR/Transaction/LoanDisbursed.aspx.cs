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

public partial class LoanDisbursed : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Loan  Disbursed";
        DataRow dr = LCS.checkrights("003", "004", "003"); page_id = "003004003";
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
                    if (txtDeductionStartDate.Enabled)
                        if (Request[txtDeductionStartDate.UniqueID].Length > 0)
                        {
                            DateTime _t;
                            if (DateTime.TryParse(Request[txtDeductionStartDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out _t))
                            {

                                txtDeductionStartDate.Text = Request[txtDeductionStartDate.UniqueID];
                                _DeductionStartDate.SelectedDate = _t;
                            }
                        }

                    if (txtDisbursedDate.Enabled)
                        if (Request[txtDisbursedDate.UniqueID].Length > 0)
                        {
                            txtDisbursedDate.Text = Request[txtDisbursedDate.UniqueID];
                            _DisbursedDate.SelectedDate = DateTime.Parse(Request[txtDisbursedDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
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
  hr.LD_No,
  hr.Emp_No,
  empDet.Name,
  lntype.FullName LoanName,
  hr.DisbursedDate,
  hr.reason,
  hr.DisbursedAmount,
  hr.DeductionStartDate
FROM hr_employeeloandisbursed hr
  INNER JOIN hr_employeepersonaldetail empDet
    ON hr.emp_no = empDet.emp_no
  INNER JOIN hr_employeeloanrequest lnReq
    ON hr.LR_No = lnReq.LR_No
  INNER JOIN hr_loantypes lntype
    ON hr.LoanCode = lntype.Code
  INNER JOIN lcs_user_location lul
    ON lul.city_code = empDet.P_CITY_CODE
                                     WHERE lul.userid='" + StateHelper.userid + "' ORDER BY hr.LD_No Desc");
    }
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            txtCode.Text = "Auto Generated";
            txtLoanReqDescription.Text = "";
            txtLoanReqCode.Text = "";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            txtLoanCode.Text = "";
            txtLoanDescription.Text = "";
            txtReason.Text = "";
            txtInstallments.Text = "";
            txtAmount.Text = "";
            txtRequestedAmount.Text = "";
            txtDeductionStartDate.Text = "";
            _DeductionStartDate.SelectedDate = StateHelper.workingdate;
            _DisbursedDate.SelectedDate = StateHelper.workingdate;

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
            bool canupdate = true;
            LinkButton _loanDisbursedCode = sender as LinkButton;

            using (var con = DAL.GetConnection())
            {
                DataTable dt = new DataTable();
                List<MySqlParameter> paramaters = new List<MySqlParameter>() { new MySqlParameter("@LD_No", _loanDisbursedCode.Text.Trim()) };
                dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT 1 FROM hr_employeeloandeduction WHERE LD_No =@LD_No", paramaters.ToArray());
                if (dt != null && dt.Rows.Count > 0)
                {
                    canupdate = false;
                }

                dt = DAL.ExecuteDataTable(con, CommandType.Text, @"
SELECT 
  hr.LD_No,
hr.`LR_No`,
  empDet.`EMP_NO`,
  empdet.NAME empName,
  lntype.`Code` loanCode,
  lntype.FullName LoanName,
  hr.DisbursedDate,
  hr.Reason,
  hr.`DeductionInstallments`,
  hr.DisbursedAmount,
  lnReq.RequestAmount,
  hr.DeductionStartDate 
FROM
  hr_employeeloandisbursed hr 
  INNER JOIN hr_employeepersonaldetail empDet 
    ON hr.Emp_No = empdet.EMP_NO 
  INNER JOIN hr_employeeloanrequest lnReq 
    ON hr.LR_No = lnReq.LR_No 
  INNER JOIN hr_loantypes lntype 
    ON hr.LoanCode = lntype.Code 
WHERE    hr.LD_No =@LD_No

", paramaters.ToArray());
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = _loanDisbursedCode.Text.Trim();
                        txtLoanReqDescription.Text = dt.Rows[0]["empName"].ToString();
                        txtLoanReqCode.Text = dt.Rows[0]["LR_No"].ToString();
                        txtEmployeeDescription.Text = dt.Rows[0]["empName"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["EMP_NO"].ToString();
                        txtLoanCode.Text = dt.Rows[0]["loanCode"].ToString();
                        txtLoanDescription.Text = dt.Rows[0]["LoanName"].ToString();
                        _DisbursedDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["DisbursedDate"]);
                        txtReason.Text = dt.Rows[0]["Reason"].ToString();
                        txtAmount.Text = dt.Rows[0]["DisbursedAmount"].ToString();
                        txtRequestedAmount.Text = dt.Rows[0]["RequestAmount"].ToString();
                        txtInstallments.Text = dt.Rows[0]["DeductionInstallments"].ToString();
                        if (Convert.IsDBNull(dt.Rows[0]["DeductionStartDate"]))
                        {
                            txtDeductionStartDate.Text = "";
                            _DeductionStartDate.SelectedDate = null;
                        }
                        else
                        {

                            _DeductionStartDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["DeductionStartDate"]);


                        }

                    }

                }
            }
            if (canupdate)
            {
                buttonscheck();
            }
            else
            {
                btnsave.Enabled = false;
                btnupdate.Enabled = false;
                btndelete.Enabled = false;
            }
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
    private void TimeValidation()
    {
        if (!string.IsNullOrEmpty(txtDeductionStartDate.Text))
        {
            DateTime t;
            if (DateTime.TryParse(txtDeductionStartDate.Text.Trim(), new CultureInfo("en-GB"), DateTimeStyles.AssumeLocal, out t))
            {
                if (_DisbursedDate.SelectedDate.Value > t)
                {
                    txtDisbursedDate.Focus();
                    throw new ArgumentException("Disbursed date should be greater than Start date.");
                }
            }
        }
    }
    private void ValidateInuptsInsert(MySqlConnection con)
    {

        TimeValidation();
        var result = LCS.Exists(
            new List<Tuple<string, string>>()
            {
                Tuple.Create<string,string>("hr_employeeloandisbursed","LR_No=@LR_No")
            }
            , con, new MySqlParameter[] { new MySqlParameter("@LR_No", txtLoanReqCode.Text.Trim()) });

        if (result != null)
        {
            if (result.Tables.Count > 0)
            {
                if (result.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
                {
                    txtLoanDescription.Focus();
                    throw new ArgumentException("Selected Request Loan has been disbursed already.");
                }
            }
        }

        if (decimal.Parse(txtRequestedAmount.Text.Trim()) < decimal.Parse(txtAmount.Text.Trim()))
        {
            txtAmount.Focus();
            throw new ArgumentException("Disbursed amount cannot be greater than request amount.");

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
                ValidateInuptsInsert(con);



                string _loanDisbursedCode = LCS.GetID("hr_employeeloandisbursed", "LD_No");
                string _sqlQuery = @"INSERT INTO hr_employeeloandisbursed   
VALUES
  (
    @LD_No,
    @LR_No,
    @Emp_No,
    @LoanCode,
    @DisbursedDate,
    @Reason,
    @DisbursedAmount,
    @DeductionInstallments,
    @DeductionStartDate,
    @AppAuth_PersonName,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) ;

";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                       new MySqlParameter("@LD_No",_loanDisbursedCode),
    new MySqlParameter("@LR_No",Request[txtLoanReqCode.UniqueID].Trim()),
    new MySqlParameter("@Emp_No",Request[txtEmployeeCode.UniqueID].Trim()),
    new MySqlParameter("@LoanCode",Request[txtLoanCode.UniqueID].Trim()),
    new MySqlParameter("@DisbursedDate",_DisbursedDate.SelectedDate.Value),
    new MySqlParameter("@Reason",string.IsNullOrEmpty(Request[txtReason.UniqueID])?DBNull.Value:(object)Request[txtReason.UniqueID].Trim()),
    new MySqlParameter("@DisbursedAmount",string.IsNullOrEmpty(Request[txtAmount.UniqueID])?DBNull.Value:(object)Request[txtAmount.UniqueID].Trim()),
    new MySqlParameter("@DeductionInstallments",string.IsNullOrEmpty(Request[txtInstallments.UniqueID])?DBNull.Value:(object)Request[txtInstallments.UniqueID].Trim()),
    new MySqlParameter("@AppAuth_PersonName",DBNull.Value),
                        new MySqlParameter("@createdby",StateHelper.userid),
                          new MySqlParameter("@Created_Date",DateTime.Now),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                //toDate Validation

                if (!string.IsNullOrEmpty(txtDeductionStartDate.Text))
                {
                    DateTime t;
                    if (DateTime.TryParse(txtDeductionStartDate.Text, new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out t))
                    {

                        paramaters.Add(new MySqlParameter("@DeductionStartDate", t));
                    }
                    else
                    {
                        txtDeductionStartDate.Focus();
                        throw new ArgumentException("Enter a valid date.");
                    }
                }
                else
                {
                    paramaters.Add(new MySqlParameter("@DeductionStartDate", DBNull.Value));

                }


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
        TimeValidation();

        var result = LCS.Exists(
            new List<Tuple<string, string>>()
            {
                Tuple.Create<string,string>("hr_employeeloandisbursed","LR_No=@LR_No and LD_No<>@LD_No")
            }
            , con, new MySqlParameter[] { new MySqlParameter("@LR_No", txtLoanReqCode.Text.Trim()), new MySqlParameter("@LD_No", txtCode.Text.Trim()) });
        if (result != null)
        {
            if (result.Tables.Count > 0)
            {
                if (result.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
                {
                    txtLoanDescription.Focus();
                    throw new ArgumentException("Selected Request Loan has been disbursed already.");
                }
            }
        }
        if (decimal.Parse(txtRequestedAmount.Text.Trim()) < decimal.Parse(txtAmount.Text.Trim()))
        {
            txtAmount.Focus();
            throw new ArgumentException("Disbursed amount cannot be greater than request amount.");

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
  hr_employeeloandisbursed 
SET  
  LR_No = @LR_No,
  Emp_No = @Emp_No,
  LoanCode = @LoanCode,
  DisbursedDate = @DisbursedDate,
  Reason = @Reason,
  DisbursedAmount = @DisbursedAmount,
  DeductionInstallments = @DeductionInstallments,
  DeductionStartDate = @DeductionStartDate,
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE LD_No = @LD_No ;";


                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                        new MySqlParameter("@LD_No",txtCode.Text.Trim()),
    new MySqlParameter("@LR_No",txtLoanReqCode.Text.Trim()),
    new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
    new MySqlParameter("@LoanCode",txtLoanCode.Text.Trim()),
    new MySqlParameter("@DisbursedDate",_DisbursedDate.SelectedDate.Value),
    new MySqlParameter("@Reason",string.IsNullOrEmpty(txtReason.Text)?DBNull.Value:(object)txtReason.Text.Trim()),
    new MySqlParameter("@DisbursedAmount",string.IsNullOrEmpty(txtAmount.Text)?DBNull.Value:(object)txtAmount.Text.Trim()),
    new MySqlParameter("@DeductionInstallments",string.IsNullOrEmpty(txtInstallments.Text)?DBNull.Value:(object)txtInstallments.Text.Trim()),
    new MySqlParameter("@AppAuth_PersonName",DBNull.Value),
                        new MySqlParameter("@createdby",StateHelper.userid),
                          new MySqlParameter("@Created_Date",DateTime.Now),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };
                //toDate Validation

                if (!string.IsNullOrEmpty(txtDeductionStartDate.Text))
                {
                    DateTime t;
                    if (DateTime.TryParse(txtDeductionStartDate.Text, new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out t))
                    {

                        paramaters.Add(new MySqlParameter("@DeductionStartDate", t));
                    }
                    else
                    {
                        txtDeductionStartDate.Focus();
                        throw new ArgumentException("Enter a valid date.");
                    }
                }
                else
                {
                    paramaters.Add(new MySqlParameter("@DeductionStartDate", DBNull.Value));

                }
                /* Recording Changes before update */

                var _params = new MySqlParameter[] { new MySqlParameter("@LD_No", txtCode.Text.Trim()) };

                LCS.AuditChanges(con, "hr_employeeloandisbursed", "U", _params);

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

    [WebMethod]
    public static Dictionary<string, object> GetEmployeeDisbursedData(string id)
    {
        Dictionary<string, object> loanRequest = new Dictionary<string, object>();
        try
        {
            using (var con = DAL.GetConnection())
            {

                if (StateHelper.userid == null)
                {
                    throw new ArgumentException("Authentication Problem.");
                }

                var result = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
  hr.Emp_No,
  empdet.`NAME` empName,
  hr.LoanCode,
  lntype.`FullName` loanName,
  hr.RequestAmount,
  hr.RequestInstallments ,
  hr.`Reason`
FROM
  `hr_employeeloanrequest` hr 
  INNER JOIN hr_employeepersonaldetail empDet ON hr.`Emp_No`=empDet.`Emp_No`
  INNER JOIN hr_loantypes lnType ON hr.`LoanCode`=lnType.`Code`
WHERE hr.`LR_No`=@LR_No
 ", new MySqlParameter("@LR_No", id));
                if (result != null)
                {
                    if (result.Rows.Count > 0)
                    {

                        loanRequest.Add("EmpCode", result.Rows[0]["Emp_No"].ToString());
                        loanRequest.Add("EmpName", result.Rows[0]["empName"].ToString());
                        loanRequest.Add("LoanCode", result.Rows[0]["LoanCode"].ToString());
                        loanRequest.Add("LoanName", result.Rows[0]["loanName"].ToString());

                        if (!Convert.IsDBNull(result.Rows[0]["RequestAmount"]))
                        {
                            loanRequest.Add("Amount", result.Rows[0]["RequestAmount"].ToString());

                        }
                        else
                        {
                            loanRequest.Add("Amount", "");

                        }
                        if (!Convert.IsDBNull(result.Rows[0]["RequestInstallments"]))
                        {
                            loanRequest.Add("Installments", result.Rows[0]["RequestInstallments"].ToString());
                        }
                        else
                        {
                            loanRequest.Add("Installments", "");
                        }
                        if (!Convert.IsDBNull(result.Rows[0]["Reason"]))
                        {
                            loanRequest.Add("Reason", result.Rows[0]["Reason"].ToString());
                        }
                        else
                        {
                            loanRequest.Add("Reason", "");
                        }
                    }
                }
            }


        }
        catch (Exception)
        {
            loanRequest.Add("ErrorMsg", " Error during fetching data.");


        }
        return loanRequest;

    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

                ValidateInputsForUpdate(con);
                _transaction = con.BeginTransaction();
                if (LCS.CheckReferences("hr_employeeloandisbursed", new Dictionary<string, object> { { "LD_No", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_employeeloandisbursed where LD_No = @LD_No";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@LD_No",txtCode.Text.Trim()),
                        };
                /* Recording Changes before Delete */

                var _params = new MySqlParameter[] { new MySqlParameter("@LD_No", txtCode.Text.Trim()) };

                LCS.AuditChanges(con, "hr_employeeloandisbursed", "D", _params);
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
            Label _disbursedDate = (Label)e.Row.FindControl("lblDisbursedDate");
            Label _deductionStartDate = (Label)e.Row.FindControl("lblDeductionStartDate");



            if (_disbursedDate != null)
            {
                if (!string.IsNullOrEmpty(_disbursedDate.Text))
                {
                    _disbursedDate.Text = DateTime.Parse(_disbursedDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
            if (_deductionStartDate != null)
            {
                if (!string.IsNullOrEmpty(_deductionStartDate.Text))
                {
                    _deductionStartDate.Text = DateTime.Parse(_deductionStartDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
        }
    }
    protected void txtLoanReqDescription_TextChanged(object sender, EventArgs e)
    {
        try
        {
            var id = LCS.SplitString(((TextBox)sender).Text);
            if (id.Count() == 2)
            {
                using (var con = DAL.GetConnection())
                {
                    var loanrequestExists = LCS.Exists(
                        new List<Tuple<string, string>>() {
                        Tuple.Create<string,string>("hr_employeeloanrequest","LR_No=@LR_No")
                        }
                        , con,
                        new MySqlParameter[] { new MySqlParameter("@LR_No", id[1]) }
                        );
                    if (loanrequestExists.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
                    {
                        var result = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
  hr.Emp_No,
  empdet.`NAME` empName,
  hr.LoanCode,
  lntype.`FullName` loanName,
  hr.RequestAmount,
  hr.RequestInstallments ,
  hr.`Reason`
FROM
  `hr_employeeloanrequest` hr 
  INNER JOIN hr_employeepersonaldetail empDet ON hr.`Emp_No`=empDet.`Emp_No`
  INNER JOIN hr_loantypes lnType ON hr.`LoanCode`=lnType.`Code`
WHERE hr.`LR_No`=@LR_No
 ", new MySqlParameter("@LR_No", id[1]));
                        if (result != null)
                        {
                            if (result.Rows.Count > 0)
                            {
                                txtLoanReqCode.Text = id[1];
                                txtLoanReqDescription.Text = "";
                                txtEmployeeCode.Text = result.Rows[0]["Emp_No"].ToString();
                                txtEmployeeDescription.Text = result.Rows[0]["empName"].ToString();
                                txtLoanCode.Text = result.Rows[0]["LoanCode"].ToString();
                                txtLoanDescription.Text = result.Rows[0]["loanName"].ToString();

                                if (!Convert.IsDBNull(result.Rows[0]["RequestAmount"]))
                                {
                                    txtRequestedAmount.Text = result.Rows[0]["RequestAmount"].ToString();
                                    //txtAmount.Text = result.Rows[0]["RequestAmount"].ToString();

                                }
                                else
                                {
                                    txtRequestedAmount.Text = "";
                                    //txtAmount.Text = "";

                                }
                                if (!Convert.IsDBNull(result.Rows[0]["RequestInstallments"]))
                                {
                                    txtInstallments.Text = result.Rows[0]["RequestInstallments"].ToString();
                                }
                                else
                                {
                                    txtInstallments.Text = "";
                                }
                                if (!Convert.IsDBNull(result.Rows[0]["Reason"]))
                                {
                                    txtReason.Text = result.Rows[0]["Reason"].ToString();
                                }
                                else
                                {
                                    txtReason.Text = "";
                                }
                                txtLoanReqDescription.Text = id[0];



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

                        throw new ArgumentException("Loan request does not exists.");
                    }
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
        txtLoanReqCode.Text = "";
        txtLoanReqDescription.Text = "";
        txtEmployeeCode.Text = "";
        txtEmployeeDescription.Text = "";
        txtLoanCode.Text = "";
        txtLoanDescription.Text = "";
        txtAmount.Text = "";
        txtInstallments.Text = "";
        txtReason.Text = "";
        txtRequestedAmount.Text = "";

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

    protected void txtDeductionStartDate_TextChanged(object sender, EventArgs e)
    {

    }

    protected void btnBulkUpload_Click(object sender, EventArgs e)
    {
        string status = "P";

        if (!bulkEmployeeloanDisbursed.HasFile)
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

                using (var package = new ExcelPackage(bulkEmployeeloanDisbursed.FileContent))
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
                        string loanrequestnumber = row["LoanRequest_Number"].ToString().Trim();
                        string Loantype = row["LoanType"].ToString().Trim();
                        DateTime DisbursedDate = DateTime.Parse(row["LoanDisbursedDate"].ToString());
                        string Installments = row["Installments"].ToString().Trim();
                        string Comments = row["Comments"].ToString().Trim();
                        decimal DisbursedAmount = row["Amount"] != DBNull.Value ? Convert.ToDecimal(row["Amount"]) : 0;
                        DateTime LoanStartDate = DateTime.Parse(row["LoanStartDate"].ToString());

                        if (!string.IsNullOrEmpty(empCode))
                        {
                            if (empCode.Length <= 5)
                            {
                                empCode = empCode.PadLeft(14, '0');
                            }
                        }
                        if (Loantype == "Claim")
                        {
                            status = "A";
                        }

                        string LoancodeQuery = "SELECT t.Code FROM hr_loantypes t WHERE t.FullName LIKE @LoanType LIMIT 1";
                        MySqlParameter LoantypeParam = new MySqlParameter("@LoanType", row["LoanType"].ToString().Trim());
                        object LoanTypeCodeobj = DAL.ExecuteScalar(_transaction, CommandType.Text, LoancodeQuery, LoantypeParam);
                        if (LoanTypeCodeobj == null || LoanTypeCodeobj == DBNull.Value)
                        {
                            throw new Exception($"Loan Type '{row["LoanType"]}' not found.");
                        }



                        string _loanDisbursedCode = LCS.BulkUploadGetID("hr_employeeloandisbursed", "LD_No");
                        string insertquery = @"INSERT INTO hr_employeeloandisbursed   
VALUES
  (
    @LD_No,
    @LR_No,
    @Emp_No,
    @LoanCode,
    @DisbursedDate,
    @Reason,
    @DisbursedAmount,
    @DeductionInstallments,
    @DeductionStartDate,
    @AppAuth_PersonName,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) ;
";
                        List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
     new MySqlParameter("@LD_No",_loanDisbursedCode),
    new MySqlParameter("@LR_No",loanrequestnumber),
    new MySqlParameter("@Emp_No",empCode),
    new MySqlParameter("@LoanCode",LoanTypeCodeobj),
    new MySqlParameter("@DisbursedDate",DisbursedDate),
    new MySqlParameter("@Reason",Comments),
    new MySqlParameter("@DisbursedAmount",DisbursedAmount),
    new MySqlParameter("@DeductionInstallments",Installments),
       new MySqlParameter("@DeductionStartDate",LoanStartDate),
    new MySqlParameter("@AppAuth_PersonName",DBNull.Value),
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