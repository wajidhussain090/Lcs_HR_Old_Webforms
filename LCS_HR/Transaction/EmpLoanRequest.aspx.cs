using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;
using OfficeOpenXml;

public partial class EmpLoanRequest : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Loan  Request";
        DataRow dr = LCS.checkrights("003", "004", "001"); page_id = "003004001";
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
        btnupdate.Enabled = true;
        btndelete.Enabled = true;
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
                        message(Session["UploadSuccessMessage"].ToString(), false);
                        Session.Remove("UploadSuccessMessage");
                    }
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();

                }
                else
                {

                    if (txtRequestDate.Enabled)
                        if (Request[txtRequestDate.UniqueID].Length > 0)
                        {
                            txtRequestDate.Text = Request[txtRequestDate.UniqueID];
                            _requestDate.SelectedDate = DateTime.Parse(Request[txtRequestDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
                        }
                    if (txtStartDate.Enabled)
                        if (Request[txtStartDate.UniqueID].Length > 0)
                        {
                            txtStartDate.Text = Request[txtStartDate.UniqueID];
                            calStartDate.SelectedDate = DateTime.Parse(Request[txtStartDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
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
    //    private static DataTable GetGridData(MySqlConnection con)
    //    {
    //        return DAL.ExecuteDataTable(con,CommandType.Text,@"SELECT
    //  hr.`LR_No`,
    //  hr.Emp_No,
    //  empDet.`Name`,
    //  lnDet.`FullName` LoanName,
    //  hr.`RequestDate`,
    //  hr.`reason`,
    //  hr.`RequestAmount`,
    //hr.`StartDate`
    //FROM `hr_employeeloanrequest` hr
    //  INNER JOIN `hr_employeepersonaldetail` empDet
    //    ON hr.`emp_no` = empDet.`emp_no`
    //  INNER JOIN `hr_loantypes` lnDet
    //    ON hr.`LoanCode` = lnDet.`Code`
    //  INNER JOIN lcs_user_location lul
    //    ON lul.city_code = empDet.P_CITY_CODE
    //                                     WHERE lul.userid='" + StateHelper.userid + "' ORDER BY hr.`LR_No` Desc");


    //    }

    private static DataTable GetGridData(MySqlConnection con)
    {
        string query = @"SELECT hr.`LR_No`, hr.Emp_No, empDet.`Name`, lnDet.`FullName` AS LoanName,
                            hr.`RequestDate`, hr.`reason`, hr.`RequestAmount`, 
                            COALESCE(DATE(hr.`StartDate`), '0001-01-01') AS StartDate
                     FROM `hr_employeeloanrequest` hr
                     INNER JOIN `hr_employeepersonaldetail` empDet ON hr.`emp_no` = empDet.`emp_no`
                     INNER JOIN `hr_loantypes` lnDet ON hr.`LoanCode` = lnDet.`Code`
                     INNER JOIN lcs_user_location lul ON lul.city_code = empDet.P_CITY_CODE
                     WHERE lul.userid = @UserId 
                     ORDER BY hr.`LR_No` DESC";

        MySqlParameter[] parameters = { new MySqlParameter("@UserId", StateHelper.userid) };
        return DAL.ExecuteDataTable(con, CommandType.Text, query, parameters);
    }





    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            txtCode.Text = "Auto Generated";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            txtLoanDescription.Text = "";
            txtLoanCode.Text = "";
            txtReason.Text = "";
            txtInstallments.Text = "";
            txtAmount.Text = "";
            txtAuthoriazor.Text = "";
            // txtStartDate.Text = "";


            _requestDate.SelectedDate = StateHelper.workingdate;
            //calStartDate.SelectedDate = StateHelper.workingdate;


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
            LinkButton _loanRequestCode = sender as LinkButton;

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"
SELECT 
  hr.`LR_No`,
  empdet.`NAME`,
  hr.`Emp_No`,  
  lndet.`FullName` LoanName,
  hr.`LoanCode`,
  hr.`RequestDate`,
  hr.`Reason`,
  hr.`RequestAmount`,
  hr.`RequestInstallments`,
  hr.`AppAuth_PersonName`,
hr.`StartDate`
  
FROM
  `hr_employeeloanrequest` hr 
  INNER JOIN `hr_employeepersonaldetail` empDet 
    ON hr.`Emp_No` = empdet.`EMP_NO` 
  INNER JOIN `hr_loantypes` lnDet 
    ON hr.`LoanCode` = lnDet.`Code`
where hr.`LR_No`=@LR_No
", new MySqlParameter("@LR_No", _loanRequestCode.Text.Trim()));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = _loanRequestCode.Text.Trim();
                        txtEmployeeDescription.Text = dt.Rows[0]["NAME"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["Emp_No"].ToString();
                        txtLoanCode.Text = dt.Rows[0]["LoanCode"].ToString();
                        txtLoanDescription.Text = dt.Rows[0]["LoanName"].ToString();
                        _requestDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["RequestDate"]);
                        txtReason.Text = dt.Rows[0]["Reason"].ToString();
                        txtAmount.Text = dt.Rows[0]["RequestAmount"].ToString();
                        txtInstallments.Text = dt.Rows[0]["RequestInstallments"].ToString();
                        txtAuthoriazor.Text = dt.Rows[0]["AppAuth_PersonName"].ToString();
                        calStartDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["StartDate"]);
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
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    private void ValidateInuptsInsert(MySqlConnection con)
    {




    }
    //    protected void btnsave_Click(object sender, EventArgs e)
    //    {
    //        MySqlTransaction _transaction = null;
    //        try
    //        {
    //            string status = "P";
    //            using (var con = DAL.GetConnection())
    //            {
    //                _transaction = con.BeginTransaction();
    //                /* Validation checking */
    //                ValidateInuptsInsert(con);
    //                if (txtLoanDescription.Text.Contains("Claim"))
    //                {
    //                    status = "A";
    //                }


    //                string _loanRequestCode = LCS.GetID("hr_employeeloanrequest", "LR_No");
    //                string _sqlQuery = @"INSERT INTO hr_employeeloanrequest 
    //VALUES
    //  (
    //    @LR_No,
    //    @Emp_No,
    //    @LoanCode,
    //    @RequestDate,
    //    @Reason,
    //    @RequestAmount,
    //    @RequestInstallments,
    //    @AppAuth_PersonName,
    //@StartDate,
    //@Status,    
    //@CreatedBy,
    //    @Created_Date,
    //    @UpdatedBy,
    //    @Updated_Date


    //  )";
    //                List<MySqlParameter> paramaters = new List<MySqlParameter>()
    //                        {
    //                        new MySqlParameter("@LR_No",_loanRequestCode),
    //                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
    //                        new MySqlParameter("@LoanCode",txtLoanCode.Text.Trim()),
    //                        new MySqlParameter("@RequestDate",_requestDate.SelectedDate),
    //                        new MySqlParameter("@Reason",string.IsNullOrEmpty(txtReason.Text)?DBNull.Value:(object)txtReason.Text.Trim()),
    //                        new MySqlParameter("@RequestAmount",decimal.Parse(txtAmount.Text.Trim())),
    //                        new MySqlParameter("@RequestInstallments",string.IsNullOrEmpty(txtInstallments.Text)?DBNull.Value:(object)txtInstallments.Text.Trim()),
    //                        new MySqlParameter("@AppAuth_PersonName",string.IsNullOrEmpty(txtAuthoriazor.Text)?DBNull.Value:(object)txtAuthoriazor.Text.Trim()),
    //                        new MySqlParameter("@Status",status),
    //                        new MySqlParameter("@createdby",StateHelper.userid),
    //                        new MySqlParameter("@Created_Date",DateTime.Now),
    //                        new MySqlParameter("@updatedby",StateHelper.userid),
    //                        new MySqlParameter("@Updated_Date",DateTime.Now),
    //                        new MySqlParameter("@StartDate",calStartDate.SelectedDate)
    //                        };

    //                //toDate Validation



    //                int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

    //                if (noOfRowsInserted == -1)
    //                {
    //                    throw new ArgumentException("Error while inserting data in the database.");
    //                }
    //                if (status == "A")
    //                {
    //                    insertinloandisburse(con, _loanRequestCode);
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

    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            string status = "P";
            using (var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                /* Validation checking */
                ValidateInuptsInsert(con);
                if (txtLoanDescription.Text.Contains("Claim"))
                {
                    status = "A";
                }


                string _loanRequestCode = LCS.GetID("hr_employeeloanrequest", "LR_No");
                string _sqlQuery = @"INSERT INTO hr_employeeloanrequest 
(
 LR_No,
    Emp_No,
    LoanCode,
    RequestDate,
    Reason,
    RequestAmount,
    RequestInstallments,
    AppAuth_PersonName,
    StartDate,
    Status,
    CreatedBy,
    Created_Date,
    UpdatedBy,
    Updated_Date
)
VALUES
  (
    @LR_No,
    @Emp_No,
    @LoanCode,
    @RequestDate,
    @Reason,
    @RequestAmount,
    @RequestInstallments,
    @AppAuth_PersonName,
    @StartDate,
    @Status,    
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  )";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                        new MySqlParameter("@LR_No",_loanRequestCode),
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                        new MySqlParameter("@LoanCode",txtLoanCode.Text.Trim()),
                        new MySqlParameter("@RequestDate",_requestDate.SelectedDate),
                        new MySqlParameter("@Reason",string.IsNullOrEmpty(txtReason.Text)?DBNull.Value:(object)txtReason.Text.Trim()),
                        new MySqlParameter("@RequestAmount",decimal.Parse(txtAmount.Text.Trim())),
                        new MySqlParameter("@RequestInstallments",string.IsNullOrEmpty(txtInstallments.Text)?DBNull.Value:(object)txtInstallments.Text.Trim()),
                        new MySqlParameter("@AppAuth_PersonName",string.IsNullOrEmpty(txtAuthoriazor.Text)?DBNull.Value:(object)txtAuthoriazor.Text.Trim()),
                        new MySqlParameter("@StartDate",calStartDate.SelectedDate),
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
                if (status == "A")
                {
                    insertinloandisburse(con, _loanRequestCode);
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
        /* ToDo 
         status checking , whether request has been appr or not ??
         */
        var status = DAL.ExecuteScalar(con, CommandType.Text, "SELECT Status FROM hr_employeeloanrequest where LR_No=@LR_No", new MySqlParameter("LR_No", txtCode.Text.Trim()));


        if (!Convert.IsDBNull(status))
        {
            string __status = status.ToString();
            if (__status.Equals("R", StringComparison.InvariantCultureIgnoreCase))
            {
                throw new ArgumentException("Your request has been rejected.You cannot update this records.");
            }
            else if (__status.Equals("A", StringComparison.InvariantCultureIgnoreCase))
            {
                throw new ArgumentException("Your request has been approved.You cannot update this records.");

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
                string status = "P";
                if (txtLoanDescription.Text.Contains("Claim"))
                {
                    status = "A";
                }

                string _sqlQuery = @"UPDATE 
  hr_employeeloanrequest 
SET
  Emp_No = @Emp_No,
  LoanCode = @LoanCode,
  RequestDate = @RequestDate,
  Reason = @Reason,
  RequestAmount = @RequestAmount,
  RequestInstallments = @RequestInstallments,
  AppAuth_PersonName = @AppAuth_PersonName,  
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date ,
StartDate=@StartDate
WHERE LR_No = @LR_No ;


;
";
                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                        new MySqlParameter("@LR_No",txtCode.Text.Trim()),
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                        new MySqlParameter("@LoanCode",txtLoanCode.Text.Trim()),
                        new MySqlParameter("@RequestDate",_requestDate.SelectedDate),
                        new MySqlParameter("@Reason",string.IsNullOrEmpty(txtReason.Text)?DBNull.Value:(object)txtReason.Text.Trim()),
                        new MySqlParameter("@RequestAmount",decimal.Parse(txtAmount.Text.Trim())),
                        new MySqlParameter("@RequestInstallments",string.IsNullOrEmpty(txtInstallments.Text)?DBNull.Value:(object)txtInstallments.Text.Trim()),
                        new MySqlParameter("@AppAuth_PersonName",string.IsNullOrEmpty(txtAuthoriazor.Text)?DBNull.Value:(object)txtAuthoriazor.Text.Trim()),
                    new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now),
                          new MySqlParameter("@StartDate",calStartDate.SelectedDate)

                        };

                int updatedRecords = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                if (updatedRecords == -1)
                {
                    throw new ArgumentException("Error while updating data in the database");
                }
                if (status == "A")
                {
                    insertinloandisburse(con, txtCode.Text.Trim());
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

                ValidateInputsForUpdate(con);
                _transaction = con.BeginTransaction();
                if (LCS.CheckReferences("hr_employeeloanrequest", new Dictionary<string, object> { { "LR_No", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_employeeloanrequest where LR_No = @LR_No";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@LR_No",txtCode.Text.Trim()),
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


    protected void dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label _requestDate = (Label)e.Row.FindControl("lblRequestDate");
            Label calStartDate = (Label)e.Row.FindControl("lblStartDate");



            if (_requestDate != null)
            {
                if (!string.IsNullOrEmpty(_requestDate.Text))
                {
                    _requestDate.Text = DateTime.Parse(_requestDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
            //if (calStartDate != null)
            //{
            //    if (!string.IsNullOrEmpty(calStartDate.Text))
            //    {
            //        calStartDate.Text = DateTime.Parse(calStartDate.Text.Trim()).ToString("dd/MM/yyyy");
            //    }

            //}
        }
    }
    protected void insertinloandisburse(MySqlConnection con, string LR_NO)
    {
        string _loanDisbursedCode = LCS.GetID("hr_employeeloandisbursed", "LD_No", con);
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
    new MySqlParameter("@LR_No",LR_NO),
    new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
    new MySqlParameter("@LoanCode",txtLoanCode.Text.Trim()),
    new MySqlParameter("@DisbursedDate",_requestDate.SelectedDate),
    new MySqlParameter("@DeductionStartDate",_requestDate.SelectedDate),
    new MySqlParameter("@Reason",string.IsNullOrEmpty(txtReason.Text)?DBNull.Value:(object)txtReason.Text.Trim()),
    new MySqlParameter("@DisbursedAmount",decimal.Parse(txtAmount.Text.Trim())),
    new MySqlParameter("@DeductionInstallments",string.IsNullOrEmpty(txtInstallments.Text)?DBNull.Value:(object)txtInstallments.Text.Trim()),
    new MySqlParameter("@AppAuth_PersonName",string.IsNullOrEmpty(txtAuthoriazor.Text)?StateHelper.username:(object)txtAuthoriazor.Text.Trim()),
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
        string status = "A";

        if (!bulkEmployeeloanRequest.HasFile)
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

                using (var package = new ExcelPackage(bulkEmployeeloanRequest.FileContent))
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
                        string Loantype = row["LoanType"].ToString().Trim();
                        DateTime LoanRequestedDate = DateTime.Parse(row["LoanRequestDate"].ToString());
                        string Installments = row["Installments"].ToString().Trim();
                        string Comments = row["Comments"].ToString().Trim();
                        decimal RequestAmount = row["Amount"] != DBNull.Value ? Convert.ToDecimal(row["Amount"]) : 0;
                        DateTime LoanStartDate = DateTime.Parse(row["LoanStartDate"].ToString());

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

                        string _loanRequestCode = LCS.BulkUploadGetID("hr_employeeloanrequest", "LR_No");
                        string insertquery = @"INSERT INTO hr_employeeloanrequest 
VALUES
  (
    @LR_No,
    @Emp_No,
    @LoanCode,
    @RequestDate,
    @Reason,
    @RequestAmount,
    @RequestInstallments,
    @AppAuth_PersonName,
@StartDate,
@Status,    
@CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date


  )";
                        List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                        new MySqlParameter("@LR_No",_loanRequestCode),
                        new MySqlParameter("@Emp_No",empCode),
                        new MySqlParameter("@LoanCode",LoanTypeCodeobj),
                        new MySqlParameter("@RequestDate",LoanRequestedDate),
                        new MySqlParameter("@Reason",Comments),
                        new MySqlParameter("@RequestAmount",RequestAmount),
                        new MySqlParameter("@RequestInstallments",Installments),
                        new MySqlParameter("@AppAuth_PersonName",DBNull.Value),
                        new MySqlParameter("@StartDate",LoanStartDate),
                        new MySqlParameter("@Status",status),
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