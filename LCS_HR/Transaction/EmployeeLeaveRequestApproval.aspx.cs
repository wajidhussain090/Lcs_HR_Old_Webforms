using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class EmployeeLeaveRequestApproval : Page
{
    int requestApproved;
    private int requestRejected;
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Leave Request Approval";
        DataRow dr = LCS.checkrights("003", "005", "002");page_id = "003005002";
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
    protected void getdata(string fromdate, string todate)
    {
        List<MySqlParameter> _params = new List<MySqlParameter>();
        _params.Add(new MySqlParameter("@FromDate", DBNull.Value));
        _params.Add(new MySqlParameter("@ToDate", DBNull.Value));
        string sqlQuery = @"SELECT 
    elr.ELReq_No,
    epd.NAME,
    elr.RequestDate,
    elr.LeaveFromDate,
    elr.LeaveToDate,
    elr.Reason,
    elr.AppAuth_PersonName,
    (CASE elr.Status
        WHEN 'UP' THEN 'Under Process'
        WHEN 'A' THEN 'Approved'
        ELSE 'Rejected'
    END) AS STATUS
FROM
    hr_employeeleaverequest elr
        INNER JOIN
    hr_employeepersonaldetail epd ON elr.emp_NO = epd.EMP_NO
  INNER JOIN lcs_user_location lul ON lul.city_code= epd.P_CITY_CODE
WHERE
    elr.status ='UP'  AND lul.userid='" + StateHelper.userid + "'";


        if (!string.IsNullOrEmpty(todate) && !string.IsNullOrEmpty(fromdate))
        {
            _params.ElementAt(0).MySqlDbType = MySqlDbType.DateTime;
            _params.ElementAt(1).MySqlDbType = MySqlDbType.DateTime;
            _params.ElementAt(0).Value = _fromDate.SelectedDate.Value;
            _params.ElementAt(1).Value = _ToDate.SelectedDate.Value;
            sqlQuery = string.Concat(sqlQuery, " and elr.RequestDate between @FromDate and @ToDate");



        }
        sqlQuery = string.Concat(sqlQuery, " ORDER BY elr.ELReq_No DESC");
        requestApproved = 0;
        using (var con = DAL.GetConnection())
        {
            
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());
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

    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl,false);
Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            getdata(txtFromDate.Text, txtToDate.Text);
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
                    ApproveRequests(con);
                    _transaction.Commit();
                    if (requestApproved == 0)
                    {
                        message("No Request(s) Approved.", true);
                    }
                    else
                    {
                        message("Total " + requestApproved + " Request(s) Approved Successfully.", false);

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
                    RejectRequests(con);
                    _transaction.Commit();
                    if (requestRejected == 0)
                    {
                        message("No Request(s) Rejected.", true);
                    }
                    else
                    {
                        message("Total " + requestRejected + " Request(s) Rejected Successfully.", false);

                    }
                    getdata(null, null);
                    buttonscheck();

                }

            }
            else
            {
                throw new ArgumentException("Please select Request(s) for rejection!");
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
    private void ApproveRequests(MySqlConnection connection)
    {
        requestApproved = 0;
        int rowCounter = 0;
        CheckBox cb = new CheckBox();
        List<MySqlParameter> _params = new List<MySqlParameter>();

        StringBuilder sqlQuery = new StringBuilder();
        foreach (GridViewRow gr in dg1.Rows)
        {
            cb = (CheckBox)gr.FindControl("chkvid");
            Label _leaveRequestCode = (Label)gr.FindControl("lblLeaveRequestCode_IT");
            if (cb.Checked)
            {
                //** Update approve information in Table
                sqlQuery.Append("update hr_employeeleaverequest set STATUS=@Status_" + (rowCounter + 1) + ",Updated_Date=@Updated_Date_" + (rowCounter + 1) + ",UpdatedBy=@UpdatedBy_" + (rowCounter + 1) + ",AppAuth_PersonName=@AppAuth_PersonName" + (rowCounter + 1) + " where ELReq_No=@ELReq_No_" + (rowCounter + 1) + ";");

                _params.Add(new MySqlParameter("@Status_" + (rowCounter + 1), "A"));
                _params.Add(new MySqlParameter("@Updated_Date_" + (rowCounter + 1), StateHelper.workingdate));
                _params.Add(new MySqlParameter("@UpdatedBy_" + (rowCounter + 1), StateHelper.userid));
                _params.Add(new MySqlParameter("@ELReq_No_" + (rowCounter + 1), _leaveRequestCode.Text.Trim()));
                _params.Add(new MySqlParameter("@AppAuth_PersonName" + (rowCounter + 1), StateHelper.username));
                rowCounter++;

            }
        }
        if (sqlQuery.Length > 0)
        {


            requestApproved = DAL.ExecuteNonQuery(connection, CommandType.Text, sqlQuery.ToString(), _params.ToArray());
        }

    }
    private void RejectRequests(MySqlConnection connection)
    {
        requestRejected = 0;
        int rowCounter = 0;
        CheckBox cb = new CheckBox();
        List<MySqlParameter> _params = new List<MySqlParameter>();

        StringBuilder sqlQuery = new StringBuilder();
        foreach (GridViewRow gr in dg1.Rows)
        {
            cb = (CheckBox)gr.FindControl("chkvid");
            Label _leaveRequestCode = (Label)gr.FindControl("lblLeaveRequestCode_IT");
            if (cb.Checked)
            {
                //** Update approve information in Table
                sqlQuery.Append("update hr_employeeleaverequest set STATUS=@Status_" + (rowCounter + 1) + ",Updated_Date=@Updated_Date_" + (rowCounter + 1) + ",UpdatedBy=@UpdatedBy_" + (rowCounter + 1) + ",AppAuth_PersonName=@AppAuth_PersonName" + (rowCounter + 1) + " where ELReq_No=@ELReq_No_" + (rowCounter + 1) + ";");

                _params.Add(new MySqlParameter("@Status_" + (rowCounter + 1), "R"));
                _params.Add(new MySqlParameter("@Updated_Date_" + (rowCounter + 1), StateHelper.workingdate));
                _params.Add(new MySqlParameter("@UpdatedBy_" + (rowCounter + 1), StateHelper.userid));
                _params.Add(new MySqlParameter("@ELReq_No_" + (rowCounter + 1), _leaveRequestCode.Text.Trim()));
                _params.Add(new MySqlParameter("@AppAuth_PersonName" + (rowCounter + 1), StateHelper.username));
                rowCounter++;

            }
        }
        if (sqlQuery.Length > 0)
        {


            requestRejected = DAL.ExecuteNonQuery(connection, CommandType.Text, sqlQuery.ToString(), _params.ToArray());
        }

    }

    protected void dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label _requestDate = (Label)e.Row.FindControl("lblRequestDate");
            Label _fromDate = (Label)e.Row.FindControl("lblLeaveFromDate");
            Label _toDate = (Label)e.Row.FindControl("lblLeaveToDate");



            if (_requestDate != null)
            {
                if (!string.IsNullOrEmpty(_requestDate.Text))
                {
                    _requestDate.Text = DateTime.Parse(_requestDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
            if (_fromDate != null)
            {
                if (!string.IsNullOrEmpty(_fromDate.Text))
                {
                    _fromDate.Text = DateTime.Parse(_fromDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
            if (_toDate != null)
            {
                if (!string.IsNullOrEmpty(_toDate.Text))
                {
                    _toDate.Text = DateTime.Parse(_toDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
        }
    }

}