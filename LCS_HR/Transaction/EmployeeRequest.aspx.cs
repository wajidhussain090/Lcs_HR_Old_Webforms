using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;



public partial class EmployeeRequest : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Voice of Employee";
        DataRow dr = LCS.checkrights("003", "005", "003");page_id = "003005003";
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
            DataTable dt = (DataTable)Session[page_id];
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
            if (dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.", true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            //Session[page_id] = dv.ToTable();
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

                    if (txtRequestDate.Enabled)
                        if (Request[txtRequestDate.UniqueID].Length > 0)
                        {
                            txtRequestDate.Text = Request[txtRequestDate.UniqueID];
                            _requestDate.SelectedDate = DateTime.Parse(Request[txtRequestDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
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
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            txtCode.Text = "Auto Generated";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            ddlIssueType.SelectedIndex = 0;
            _requestDate.SelectedDate = StateHelper.workingdate;
            txtIssueDescription.Text = "";
            txtFeedback.Clear();
            ddlStatus.SelectedIndex = 0;
            txtAuthoriazor.Text = "";



            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
  empReq.`Request_No`,
  empDet.`NAME`,
  empReq.`Request_Date`,
  ( CASE empReq.`IssueType`
WHEN 'A' THEN 'Administration'
WHEN 'C' THEN 'Commission'
WHEN 'S' THEN 'Salary'
WHEN 'OT' THEN 'Overtime'
WHEN 'RL' THEN 'Regarding Late'
WHEN 'M' THEN 'Management'
WHEN 'V' THEN 'Violence'
WHEN 'T' THEN 'Theft'
WHEN 'H' THEN 'Harassment'
WHEN 'D' THEN 'Discrimination'
WHEN 'O' THEN 'Other'
  END) AS IssueType,
  empReq.`ConcernAuth_PersonName`,
   (CASE empReq.`Status` 
   WHEN 'I' THEN 'Issued'
   WHEN 'R' THEN 'Resolved'
   WHEN 'C' THEN 'Closed'
   END) AS STATUS
FROM
  `hr_employeerequest` empReq 
  INNER JOIN `hr_employeepersonaldetail` empDet on empReq.Emp_No=empDet.EMP_NO
INNER JOIN lcs_user_location lul ON lul.city_code= empDet.P_CITY_CODE
  WHERE lul.userid='" + StateHelper.userid + "' ORDER BY empReq.`Request_No` DESC ");
                if (dt != null)
                {
                    if (dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                    }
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
            LinkButton _requestCode = sender as LinkButton;

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"
SELECT 
  empReq.`Request_No`,
  empDet.EMP_NO,
  empDet.`NAME`,
  empReq.`Request_Date`,
  empReq.`IssueType`,
  empReq.IssueDesc,
  empReq.Feedback,  
  empReq.`ConcernAuth_PersonName`,
   empReq.`Status`    
FROM
  `hr_employeerequest` empReq 
  INNER JOIN `hr_employeepersonaldetail` empDet on empReq.Emp_No=empDet.EMP_NO  
where Request_No=@Request_No
",new MySqlParameter("@Request_No",_requestCode.Text.Trim()));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = _requestCode.Text.Trim();
                        txtEmployeeDescription.Text = dt.Rows[0]["NAME"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["Emp_No"].ToString();

                        txtIssueDescription.Text = dt.Rows[0]["IssueDesc"].ToString();
                        txtFeedback.Text = dt.Rows[0]["Feedback"].ToString();
                        _requestDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["Request_Date"]);
                        ddlIssueType.SelectedValue = dt.Rows[0]["IssueType"].ToString();
                        txtAuthoriazor.Text = dt.Rows[0]["ConcernAuth_PersonName"].ToString();
                        ddlStatus.SelectedValue = dt.Rows[0]["Status"].ToString();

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
        Response.Redirect(Request.RawUrl,false);
Context.ApplicationInstance.CompleteRequest();
    }
    private void ValidateInuptsForInsertion(MySqlConnection con)
    {

        /* Checking Whether employee exists or not */
        var employeeExistence = LCS.Exists(
                                               new List<Tuple<string, string>>() { 
                                                   Tuple.Create<string, string>("hr_employeepersonaldetail", "EMP_NO=@EMP_NO and NAME=@NAME and EMP_STATUS <> 'I'")                                               
                                               }, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()), new MySqlParameter("@NAME", txtEmployeeDescription.Text.Trim()) }
                                               );

        if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Employee does not exists.");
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
                string requestCode = LCS.GetID("hr_employeerequest", "Request_No");
                string _sqlQuery = @"
INSERT INTO hr_employeerequest 
VALUES
  (
    @Request_No,
    @Emp_No,
    @Request_Date,
    @IssueType,
    @IssueDesc,
    @ConcernAuth_PersonName,
    @Feedback,
    @Status,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,    
    @Updated_Date
  ) ;  
";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                       new MySqlParameter("Request_No",requestCode),
    new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
    new MySqlParameter("@Request_Date",_requestDate.SelectedDate.Value),
    new MySqlParameter("@IssueType",ddlIssueType.SelectedValue),
    new MySqlParameter("@IssueDesc",txtIssueDescription.Text.Trim()),
    new MySqlParameter("@ConcernAuth_PersonName",DBNull.Value),
    new MySqlParameter("@Feedback",DBNull.Value),
    new MySqlParameter("@Status",ddlStatus.SelectedValue),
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
                if(_transaction!=null)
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
                if(_transaction!=null)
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
                if(_transaction!=null)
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

        ValidateInuptsForInsertion(con);
        ValidateInputsForDeletion(con);
    }
    private void ValidateInputsForDeletion(MySqlConnection con)
    {

        /* ToDo 
         status checking , whether request has been appr or not ??
         */
        var status = DAL.ExecuteScalar(con, CommandType.Text, "SELECT Status FROM hr_employeerequest where Request_No=@Request_No", new MySqlParameter("@Request_No", txtCode.Text.Trim()));


        if (!Convert.IsDBNull(status))
        {
            string __status = status.ToString();
            if (__status.Equals("R", StringComparison.InvariantCultureIgnoreCase))
            {
                throw new ArgumentException("Your request has been Resolved.You cannot Update or Delete this records.");
            }
            else if (__status.Equals("C", StringComparison.InvariantCultureIgnoreCase))
            {
                throw new ArgumentException("Your request has been Closed.You cannot Update or Delete this records.");

            }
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
hr_employeerequest 
SET  
  Emp_No = @Emp_No,
  Request_Date = @Request_Date,
  IssueType = @IssueType,
  IssueDesc = @IssueDesc,        
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE Request_No = @Request_No ;

;
";
                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {                         
                        new MySqlParameter("@Request_No",txtCode.Text.Trim()),
                        new MySqlParameter("@IssueType",ddlIssueType.SelectedValue.Trim()),
                        new MySqlParameter("@IssueDesc",txtIssueDescription.Text.Trim()),
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),                        new MySqlParameter("@Request_Date",_requestDate.SelectedDate.Value),                                                new MySqlParameter("@UpdatedBy",StateHelper.userid),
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
                    if(_transaction!=null)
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
                    if(_transaction!=null)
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
                    if(_transaction!=null)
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
                if (LCS.CheckReferences("hr_employeerequest", new Dictionary<string, object> { { "Request_No", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_employeerequest where Request_No = @Request_No";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@Request_No",txtCode.Text.Trim()),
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
                if(_transaction!=null)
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
                if(_transaction!=null)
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
                if(_transaction!=null)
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
            if (Session[page_id] != null)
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
            Label _requestDate = (Label)e.Row.FindControl("lblRequestDate");



            if (_requestDate != null)
            {
                if (!string.IsNullOrEmpty(_requestDate.Text))
                {
                    _requestDate.Text = DateTime.Parse(_requestDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
        }
    }
}