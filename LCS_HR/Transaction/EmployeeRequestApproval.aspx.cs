using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class EmployeeRequestApproval : Page
{
    int requestResolved;
    private int requestClosed;
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Voice of Employee Approval";
        DataRow dr = LCS.checkrights("003", "005", "004");page_id = "003005004";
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

        if (StateHelper.Insert == "1")
        {
            btnsave.Enabled = true;
        }

        if (StateHelper.Update == "1")
        {
            btnupdate.Enabled = true;
        }
        if (StateHelper.Delete == "1")
        {
            btndelete.Enabled = true;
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
                    _fromDate.SelectedDate = StateHelper.workingdate;
                    _ToDate.SelectedDate = StateHelper.workingdate;
                    Session[page_id] = null;
                    getdata(null, null);
                    SetColumns();
                    buttonscheck();

                }
                else
                {
                    if (Request[txtFromDate.UniqueID].Length > 0)
                    {
                        txtFromDate.Text = Request[txtFromDate.UniqueID];
                        _fromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                    }
                    if (Request[txtToDate.UniqueID].Length > 0)
                    {
                        txtToDate.Text = Request[txtToDate.UniqueID];
                        _ToDate.SelectedDate = DateTime.Parse(Request[txtToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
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
    protected int getdata(string fromdate, string todate)
    {
        int rowsCount = 0;
        List<MySqlParameter> _params = new List<MySqlParameter>();
        _params.Add(new MySqlParameter("@FromDate", DBNull.Value));
        _params.Add(new MySqlParameter("@ToDate", DBNull.Value));
        string sqlQuery = @"SELECT 
    empReq.`Request_No`,
    empDet.`NAME`,
    empReq.`Request_Date`,
    (CASE empReq.`IssueType`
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
        INNER JOIN
    `hr_employeepersonaldetail` empDet ON empReq.Emp_No = empDet.EMP_NO
  INNER JOIN lcs_user_location lul ON lul.city_code= empDet.P_CITY_CODE
where empReq.`Status`='I' AND  lul.userid='" + StateHelper.userid + "'";


        if (!string.IsNullOrEmpty(todate) && !string.IsNullOrEmpty(fromdate))
        {
            _params.ElementAt(0).MySqlDbType = MySqlDbType.DateTime;
            _params.ElementAt(1).MySqlDbType = MySqlDbType.DateTime;
            _params.ElementAt(0).Value = _fromDate.SelectedDate.Value;
            _params.ElementAt(1).Value = _ToDate.SelectedDate.Value;
            sqlQuery = string.Concat(sqlQuery, " and empReq.`Request_Date` between @FromDate and @ToDate");



        }
        sqlQuery = string.Concat(sqlQuery, " ORDER BY empReq.`Request_No` DESC");
        requestResolved = 0;
        using (var con = DAL.GetConnection())
        {

            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());
            if (dt != null)
            {
                rowsCount = dt.Rows.Count;
            }
            if (dt.Rows.Count <= 0 || dt == null)
            {
                dt.Rows.Add(dt.NewRow());
                dg1.DataSource = dt;
                dg1.DataBind();
                dg1.Rows[0].Visible = false;
                CheckBox chk = (CheckBox)dg1.HeaderRow.FindControl("chkheader");
                chk.Enabled = false;
            }
            else
            {
                dg1.DataSource = dt;
                dg1.DataBind();
                btnupdate.Enabled = true;
            }
            Session[page_id] = dt;
        }
        return rowsCount;

    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            var rowsCount = getdata(txtFromDate.Text, txtToDate.Text);
            if (rowsCount == 0)
            {
                throw new ArgumentException("No records found.");
            }
        }
        catch (ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error while fetching data from database.", true);
        }
    }

    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            int result = 0;
            CheckBox cb = new CheckBox();
            foreach (GridViewRow gr in dg1.Rows)
            {
                cb = (CheckBox)gr.FindControl("chkvid");
                if (cb.Checked == true)
                {
                    result = 1;
                    break;
                }
            }
            if (result == 1)
            {

                using (var con = DAL.GetConnection())
                {
                    _transaction = con.BeginTransaction();
                    ResolveRequests(con);
                    _transaction.Commit();
                    if (requestResolved == 0)
                    {
                        message("No Request(s) Approved.", true);
                    }
                    else
                    {
                        message("Total " + requestResolved + " Request(s) Approved Successfully.", false);

                    }
                    getdata(null, null);
                    buttonscheck();

                }

            }
            else
            {
                throw new ArgumentException("Please select Request(s) for approval!");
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
            int result = 0;
            CheckBox cb = new CheckBox();
            foreach (GridViewRow gr in dg1.Rows)
            {
                cb = (CheckBox)gr.FindControl("chkvid");
                if (cb.Checked == true)
                {
                    result = 1;
                    break;
                }
            }
            if (result == 1)
            {

                using (var con = DAL.GetConnection())
                {
                    _transaction = con.BeginTransaction();
                    CloseRequests(con);
                    _transaction.Commit();
                    if (requestClosed == 0)
                    {
                        message("No Request(s) Closed.", true);
                    }
                    else
                    {
                        message("Total " + requestClosed + " Request(s) Closed Successfully.", false);

                    }
                    getdata(null, null);
                    buttonscheck();

                }

            }
            else
            {
                throw new ArgumentException("Please select Request(s) for closing!");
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
        catch (Exception)
        {
            message("Unknown Error.", true);
        }

    }


    protected void chkheader_CheckedChanged(object sender, EventArgs e)
    {
        //try
        //{
        //    CheckBox chkhead = (CheckBox)sender;
        //    bool res = chkhead.Checked;

        //    CheckBox cb = new CheckBox();
        //    foreach (GridViewRow gr in dg1.Rows)
        //    {
        //        cb = (CheckBox)gr.FindControl("chkvid");
        //        cb.Checked = res;


        //    }

        //}
        //catch (Exception)
        //{
        //    message("Unknown Error.", true);
        //}
    }
    private void ResolveRequests(MySqlConnection connection)
    {
        requestResolved = 0;
        int rowCounter = 0;
        CheckBox cb = new CheckBox();
        List<MySqlParameter> _params = new List<MySqlParameter>();

        StringBuilder sqlQuery = new StringBuilder();
        foreach (GridViewRow gr in dg1.Rows)
        {
            cb = (CheckBox)gr.FindControl("chkvid");
            Label _requestCode = (Label)gr.FindControl("lblRequestCode_IT");
            TextBox txtFeedBack = (TextBox)gr.FindControl("txtFeedBack");
            if(cb.Checked)
            {
                //** Update approve information in Table
                sqlQuery.Append("update hr_employeerequest set STATUS=@Status_" + +(rowCounter + 1) + ",Feedback=@Feedback_" + (rowCounter + 1) + ",Updated_Date=@Updated_Date_" + (rowCounter + 1) + ",UpdatedBy=@UpdatedBy_" + (rowCounter + 1) + ",ConcernAuth_PersonName=@ConcernAuth_PersonName" + (rowCounter + 1) + " where Request_No=@Request_No" + (rowCounter + 1) + ";");

                _params.Add(new MySqlParameter("@Status_" + (rowCounter + 1), "R"));
                _params.Add(new MySqlParameter("@Feedback_" + (rowCounter + 1), txtFeedBack.Text.Trim()));
                _params.Add(new MySqlParameter("@Updated_Date_" + (rowCounter + 1), StateHelper.workingdate));
                _params.Add(new MySqlParameter("@UpdatedBy_" + (rowCounter + 1), StateHelper.userid));
                _params.Add(new MySqlParameter("@Request_No" + (rowCounter + 1), _requestCode.Text.Trim()));
                _params.Add(new MySqlParameter("@ConcernAuth_PersonName" + (rowCounter + 1), StateHelper.username));
                rowCounter++;

            }
        }
        if (sqlQuery.Length > 0)
        {


            requestResolved = DAL.ExecuteNonQuery(connection, CommandType.Text, sqlQuery.ToString(), _params.ToArray());
        }

    }
    private void CloseRequests(MySqlConnection connection)
    {
        requestClosed = 0;
        int rowCounter = 0;
        CheckBox cb = new CheckBox();
        List<MySqlParameter> _params = new List<MySqlParameter>();

        StringBuilder sqlQuery = new StringBuilder();
        foreach (GridViewRow gr in dg1.Rows)
        {
            cb = (CheckBox)gr.FindControl("chkvid");
            Label requestCode = (Label)gr.FindControl("lblRequestCode_IT");
            TextBox txtFeedBack = (TextBox)gr.FindControl("txtFeedBack");
            if(cb.Checked)
            {
                //** Update approve information in Table
                sqlQuery.Append("update hr_employeerequest set STATUS=@Status_" + (rowCounter + 1) + ",Feedback=@Feedback_" + (rowCounter + 1) + ",Updated_Date=@Updated_Date_" + (rowCounter + 1) + ",UpdatedBy=@UpdatedBy_" + (rowCounter + 1) + ",ConcernAuth_PersonName=@ConcernAuth_PersonName" + (rowCounter + 1) + " where Request_No=@Request_No" + (rowCounter + 1) + ";");

                _params.Add(new MySqlParameter("@Status_" + (rowCounter + 1), "C"));
                _params.Add(new MySqlParameter("@Feedback_" + (rowCounter + 1), txtFeedBack.Text.Trim()));
                _params.Add(new MySqlParameter("@Updated_Date_" + (rowCounter + 1), StateHelper.workingdate));
                _params.Add(new MySqlParameter("@UpdatedBy_" + (rowCounter + 1), StateHelper.userid));
                _params.Add(new MySqlParameter("@Request_No" + (rowCounter + 1), requestCode.Text.Trim()));
                _params.Add(new MySqlParameter("@ConcernAuth_PersonName" + (rowCounter + 1), StateHelper.username));
                rowCounter++;

            }
        }
        if (sqlQuery.Length > 0)
        {


            requestClosed = DAL.ExecuteNonQuery(connection, CommandType.Text, sqlQuery.ToString(), _params.ToArray());
        }

    }

    protected void dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label _requestDate = (Label)e.Row.FindControl("lblRequest_Date");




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