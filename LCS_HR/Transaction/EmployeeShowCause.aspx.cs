using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class EmployeeShowCause : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Show Cause / Warning";
        DataRow dr = LCS.checkrights("003", "001", "003");page_id = "003001003";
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
                    if (txtReplyDate.Enabled)
                        if (Request[txtReplyDate.UniqueID].Length > 0)
                        {
                            txtReplyDate.Text = Request[txtReplyDate.UniqueID];
                            _replyDate.SelectedDate = DateTime.Parse(Request[txtReplyDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    if (txtIssueDate.Enabled)
                        if (Request[txtIssueDate.UniqueID].Length > 0)
                        {
                            txtIssueDate.Text = Request[txtIssueDate.UniqueID];
                            _issueDate.SelectedDate = DateTime.Parse(Request[txtIssueDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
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
            haveImage.Value = "0";
            txtCode.Text = "Auto Generated";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            txtReason.Text = "";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";

            txtShowCauseReply.Text = "";
            txtComments.Text = "";

            ddlShowCauseType.SelectedIndex = 0;

            _issueDate.SelectedDate = StateHelper.workingdate;
            _replyDate.SelectedDate = StateHelper.workingdate;
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
  hr.Code,
  hr.Emp_No,
  empDet.NAME,
  hr.Type,  
  hr.IssueDate,  
  hr.ReplyDate,
  hr.Comments,
(ifnull((SELECT count(*) FROM hr_docs where emp_no=hr.emp_no and SNo=hr.code and DocFlag='SC'),0))hasFile    
FROM
  hr_employeeshowcause hr INNER JOIN hr_employeepersonaldetail empDet ON hr.Emp_No=empDet.EMP_NO
INNER JOIN lcs_user_location lul ON empDet.P_CITY_CODE=lul.city_code WHERE lul.userid='" + StateHelper.userid + "' ORDER BY hr.Code desc  ");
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
            LinkButton _showCauseCodee = sender as LinkButton;

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
  hr.Code,
  hr.Emp_No,
  empDet.NAME,
hr.`Reason`,
hr.`Reply`,
  hr.Type,  
  hr.IssueDate,  
  hr.ReplyDate,
  hr.Comments,
(ifnull((SELECT count(*) FROM hr_docs where emp_no=hr.emp_no and SNo=hr.code and DocFlag='SC'),0))hasFile    
FROM
  hr_employeeshowcause hr INNER JOIN hr_employeepersonaldetail empDet ON hr.Emp_No=empDet.EMP_NO
where hr.Code=@Code",new MySqlParameter("@Code",_showCauseCodee.Text.Trim()));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = _showCauseCodee.Text.Trim();
                        txtEmployeeDescription.Text = dt.Rows[0]["name"] == DBNull.Value ? "" : dt.Rows[0]["name"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["emp_no"].ToString();
                        ddlShowCauseType.SelectedValue = dt.Rows[0]["Type"] == DBNull.Value ? "00" : dt.Rows[0]["Type"].ToString();
                        txtReason.Text = dt.Rows[0]["Reason"] == DBNull.Value ? "" : dt.Rows[0]["Reason"].ToString();
                        txtComments.Text = dt.Rows[0]["Comments"] == DBNull.Value ? "" : dt.Rows[0]["Comments"].ToString();
                        txtShowCauseReply.Text = dt.Rows[0]["Reply"] == DBNull.Value ? "" : dt.Rows[0]["Reply"].ToString();
                        _issueDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["IssueDate"]);
                        _replyDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["ReplyDate"]);
                        if (Convert.ToInt32(dt.Rows[0]["hasFile"]) > 0)
                        {
                            haveImage.Value = "1";
                        }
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
    private void ValidateInuptsForInsert(MySqlConnection con)
    {

        if (_replyDate.SelectedDate < _issueDate.SelectedDate)
        {
            txtReplyDate.Focus();
            throw new ArgumentException("Reply Date cannot be smaller than Issue Date.");
        }

        /* Checking if employee exists*/
        var isEmployeeExists = LCS.Exists(new List<Tuple<string, string>>(){       
            Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No and name=@name")
            }, con, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()), new MySqlParameter("@name", txtEmployeeDescription.Text.Trim()) });

        if (isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
        {

            txtEmployeeDescription.Focus();
            throw new ArgumentException("Employee does not exists in database!");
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

                ValidateInuptsForInsert(con);

                string _showCauseID = LCS.GetID("hr_employeeshowcause", "Code");
                string _sqlQuery = @"INSERT INTO hr_employeeshowcause
VALUES
  (
    @Code,
    @Emp_No,
    @Type,
    @Reason,
    @IssueDate,
    @Reply,
    @ReplyDate,
    @Comments,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date) ;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                    
                            new MySqlParameter("@Code",_showCauseID),
                            new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                            new MySqlParameter("@Type",ddlShowCauseType.SelectedValue=="00"?DBNull.Value:(object)ddlShowCauseType.SelectedValue),
                            new MySqlParameter("@Reason",txtReason.Text.Trim()),
                            new MySqlParameter("@IssueDate",_issueDate.SelectedDate.Value),
                            new MySqlParameter("@Reply",txtReason.Text.Trim()),
                            new MySqlParameter("@ReplyDate",_replyDate.SelectedDate.Value),
                            new MySqlParameter("@Comments",txtComments.Text.Trim()),
                            new MySqlParameter("@createdby",StateHelper.userid),
                            new MySqlParameter("@Created_Date",DateTime.Now),
                            new MySqlParameter("@updatedby",StateHelper.userid),
                            new MySqlParameter("@Updated_Date",DateTime.Now),
                        };
                if (docUploader.UploadedFiles.Count > 0)
                {

                    _sqlQuery += @"INSERT INTO hr_docs VALUES (@Emp_no,  @DocFlag,  @SNo,  @Doc, @Ext ) ;";
                    paramaters.Add(new MySqlParameter("@DocFlag", "SC"));
                    paramaters.Add(new MySqlParameter("@SNo", _showCauseID));
                    paramaters.Add(new MySqlParameter("@Doc", docUploader.UploadedFiles[0].InputStream.ReadAllBytes()));
                    paramaters.Add(new MySqlParameter("@Ext", docUploader.UploadedFiles[0].GetExtension()));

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


    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

                _transaction = con.BeginTransaction();
                ValidateInuptsForInsert(con);
                /* Getting latest Contract ID for Update */

                string _sqlQuery = @"UPDATE 
  hr_employeeshowcause 
SET  
  Emp_No = @Emp_No,
  Type = @Type,
  Reason = @Reason,
  IssueDate = @IssueDate,
  Reply = @Reply,
  ReplyDate = @ReplyDate,
  Comments = @Comments,  
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE Code = @Code ;


";
                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {                          
                         new MySqlParameter("@Code",txtCode.Text.Trim()),
                            new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                            new MySqlParameter("@Type",ddlShowCauseType.SelectedValue=="00"?DBNull.Value:(object)ddlShowCauseType.SelectedValue),
                            new MySqlParameter("@Reason",txtReason.Text.Trim()),
                            new MySqlParameter("@IssueDate",_issueDate.SelectedDate.Value),
                            new MySqlParameter("@Reply",txtReason.Text.Trim()),
                            new MySqlParameter("@ReplyDate",_replyDate.SelectedDate.Value),
                            new MySqlParameter("@Comments",txtComments.Text.Trim()),                            
                            new MySqlParameter("@updatedby",StateHelper.userid),
                            new MySqlParameter("@Updated_Date",DateTime.Now),
                        };
                if (docUploader.UploadedFiles.Count > 0)
                {

                    if (haveImage.Value == "1")
                        _sqlQuery += @"UPDATE  hr_docs  SET 
    Doc = @Doc,Ext = @Ext  
WHERE Emp_no = @Emp_no  
  AND DocFlag = @DocFlag  
  AND SNo = @SNo ;";
                    else
                    {
                        _sqlQuery += @"INSERT INTO hr_docs VALUES (@Emp_no,  @DocFlag,  @SNo,  @Doc, @Ext ) ;";
                    }
                    paramaters.Add(new MySqlParameter("@DocFlag", "SC"));
                    paramaters.Add(new MySqlParameter("@SNo", txtCode.Text.Trim()));
                    paramaters.Add(new MySqlParameter("@Doc", docUploader.UploadedFiles[0].InputStream.ReadAllBytes()));
                    paramaters.Add(new MySqlParameter("@Ext", docUploader.UploadedFiles[0].GetExtension()));

                }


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
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                if(LCS.CheckReferences("hr_employeeshowcause", new Dictionary<string, object> { { "Code", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = "DELETE FROM hr_docs WHERE trim(Emp_no)=@emp_no AND trim(SNo)=@sno AND DocFlag='SC';";
                qry += @"delete from hr_employeeshowcause where Code = @Code;";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@Code",txtCode.Text.Trim()),
                          new MySqlParameter("@emp_no",txtEmployeeCode.Text.Trim()),
                          new MySqlParameter("@sno",txtCode.Text.Trim())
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



    protected void txtEmployeeDescription_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtEmployeeDescription.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {
                    

                    if(result[0].Split('~').Count() == 2)
                    {
                        if(LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
                    {
                            txtEmployeeDescription.Text = result[0].Split('~')[1];
                        txtEmployeeCode.Text = result[1];
                        ddlShowCauseType.Focus();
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
            //do nothing.
        }
    }
    protected void dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label _issueDate = (Label)e.Row.FindControl("lblIssueDate");
            Label _replyDate = (Label)e.Row.FindControl("lblReplyDate");


            if (_issueDate != null && _replyDate != null)
            {
                if (!string.IsNullOrEmpty(_issueDate.Text) && !string.IsNullOrEmpty(_replyDate.Text))
                {
                    _issueDate.Text = DateTime.Parse(_issueDate.Text.Trim()).ToString("dd/MM/yyyy");
                    _replyDate.Text = DateTime.Parse(_replyDate.Text.Trim()).ToString("dd/MM/yyyy");
                }
            }
        }
    }
    protected void lnkDownload_Click(object sender, EventArgs e)
    {
        try
        {
            ImageButton lnk = (ImageButton)sender;
            string _showCauseID = ((LinkButton)lnk.FindControl("lnkgbrid")).Text.Trim();
            string _empNo = ((Label)lnk.FindControl("lblEmployeeNo")).Text.Trim();

            string redirectPath = string.Format("../DownloadHandler.ashx?Emp_no={0}&DocFlag={1}&Sno={2}&fileName={3}", _empNo, "SC", _showCauseID, "_ShowCause");
            Response.Redirect(redirectPath, false);
            Context.ApplicationInstance.CompleteRequest();

        }
        catch (Exception ex)
        {

            message(ex.Message, true);
        }
    }
}