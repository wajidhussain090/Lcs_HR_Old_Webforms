using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class advsalaryapprove : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Advance Salary Approve";
        DataRow dr = LCS.checkrights("003", "006", "008");page_id = "003006008";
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
                    getdata();
                    SetColumns();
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
    private DataTable GetGridData(MySqlConnection con)
    {
        string qry = string.Format(@"SELECT 
  hr.code,
empdet.`emp_no`,  
  empdet.`NAME`,  
  hr.year,
  hr.month,
  hr.amount,
(CASE  hr.`status` 
WHEN 'P' THEN 'Pending'
WHEN 'R' THEN 'Reject'
WHEN 'A' THEN 'Approve' END)AS STATUS,
 IFNULL(hr.approvedby,'N/A') approvedby
FROM
  hr_advance_salary hr 
  INNER JOIN `hr_employeepersonaldetail` empDet 
    ON hr.`Emp_No` = empdet.`EMP_NO` 
    INNER JOIN lcs_user_location lul ON lul.city_code= empDet.P_CITY_CODE
  WHERE lul.userid='" + StateHelper.userid + "' ORDER BY  {0} limit 1000", rdbcode.Checked ? " hr.code desc" : " FIELD(hr.status, 'P', 'R','A')");
        DataTable dt = DAL.ExecuteDataTable(con,CommandType.Text,qry);
        return dt;
    }
    protected void getdata()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = GetGridData(con);

                if (dt != null)
                {
                    if (dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                        dg1.DataSource = dt;
                        dg1.DataBind();
                        dg1.Rows[0].Visible = false;
                    }
                    else
                    {
                        dg1.DataSource = dt;
                        dg1.DataBind();
                    }
                }

                Session[page_id] = dt;
            }
        }
        catch (Exception ex)
        {
            throw new ArgumentException("Error while fetching data.", ex);
        }

    }
    
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl,false);
Context.ApplicationInstance.CompleteRequest();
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
            message("Error Occurred", true);
        }

    }

    
    private bool isGridSelected()
    {
        foreach (GridViewRow item in dg1.Rows)
        {
            if (item.RowType == DataControlRowType.DataRow)
            {
                CheckBox checkbox = (CheckBox)item.FindControl("checkBox");
                if (checkbox != null)
                {
                    if (checkbox.Checked)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }
    private int CountRequest()
    {
        int count = 0;
        foreach (GridViewRow item in dg1.Rows)
        {
            if (item.RowType == DataControlRowType.DataRow)
            {
                CheckBox checkbox = (CheckBox)item.FindControl("checkBox");
                if (checkbox != null)
                {
                    if (checkbox.Checked)
                    {
                        count++;
                    }
                }
            }
        }

        return count;
    }
    protected void btnApprove_Click(object sender, EventArgs e)
    {

        try
        {
            bool isEmpty = isGridSelected();
            int checkedRequests = CountRequest();
            int updatedRecords = 0;
            if (isEmpty)
            {
                message("Grid is Empty", true);
            }
            else
            {
                using (var con = DAL.GetConnection())
                {
                    foreach (GridViewRow datarow in dg1.Rows)
                    {
                        if (datarow.RowType == DataControlRowType.DataRow)
                        {
                            CheckBox checkboxRequest = (CheckBox)datarow.FindControl("checkBox");
                            Label requestNo = (Label)datarow.FindControl("lblLR_No");
                            if (checkboxRequest != null)
                            {
                                if (checkboxRequest.Checked)
                                {

                                    var _requestStatus = DAL.ExecuteScalar(con, CommandType.Text, @"SELECT status FROM hr_advance_salary WHERE Code=@LR_No", new MySqlParameter("@LR_No", requestNo.Text.Trim()));
                                    if (!Convert.IsDBNull(_requestStatus))
                                    {
                                        string __status = _requestStatus.ToString();
                                        if (__status != ddlApprove.SelectedValue)
                                        {
                                            var recordsUpdated = DAL.ExecuteNonQuery(con, CommandType.Text, "update hr_advance_salary set status =@status,approvedby=@AppAuth_PersonName,approveddate=@updateddate  WHERE code=@LR_No", new MySqlParameter("@LR_No", requestNo.Text.Trim()), new MySqlParameter("@status", ddlApprove.SelectedValue), new MySqlParameter("@AppAuth_PersonName", StateHelper.userid), new MySqlParameter("@updateddate", DateTime.Now));
                                            if (recordsUpdated > 0)
                                                updatedRecords++;
                                        }
                                        //else if (__status.Equals("A", StringComparison.InvariantCultureIgnoreCase))
                                        //{
                                        //    var requestDisbursed = LCS.Exists(
                                        //        new List<Tuple<string, string>>() { Tuple.Create<string, string>("hr_employeeloandisbursed", "LR_No=@LR_No") }, con, new MySqlParameter[] { new MySqlParameter("@LR_No", requestNo.Text.Trim()) }
                                        //        );

                                        //    if (requestDisbursed.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
                                        //    {
                                        //        throw new ArgumentException("Loan Request No " + requestNo.Text.Trim() + " has been Disbursed.");
                                        //    }
                                        //    var recordsUpdated = DAL.ExecuteNonQuery(con, CommandType.Text, "update hr_employeeloanrequest set status =@status ,AppAuth_PersonName=@AppAuth_PersonName WHERE LR_No=@LR_No", new MySqlParameter("@LR_No", requestNo.Text.Trim()), new MySqlParameter("@status", ddlApprove.SelectedValue), new MySqlParameter("@AppAuth_PersonName", StateHelper.username));
                                        //    if (recordsUpdated > 0)
                                        //        updatedRecords++;
                                        //}
                                    }
                                }
                            }

                        }
                    }
                }
                if (checkedRequests > 0)
                {
                    if (updatedRecords > 0)
                    {
                        if (checkedRequests == updatedRecords)
                        {
                            message("All selected records have been updated successfully.", false);
                        }
                        else
                        {
                            message(updatedRecords + " record(s) out of " + checkedRequests + " selected record(s) have been updated successfully.", false);

                        }
                    }
                    else
                    {
                        message("No records updated.", true);
                    }
                }
                getdata();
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
    protected void btnReset_Click(object sender,EventArgs e)
    {
        try
        {
            getdata();
            //if (rdbcode.Checked)
            //{
            //    txtAmountCash.Enabled = false;
            //    RFVTPA.Enabled = false;
            //    txtAmountCash.Text = "0";
            //    rdbBank.Checked = false;
            //    rdbchk.Checked = false;
            //    rdbCash.Checked = true;
            //    banktax.Visible = false;
            txtsearch.Clear();
            //}
            //else
            //{
            //    if (rdbBank.Checked)
            //    {
            //        rdbBank.Checked = true;
            //        rdbchk.Checked = false;
            //    }
            //    else
            //    {
            //        rdbchk.Checked = true;
            //        rdbBank.Checked = false;
            //    }
            //    txtAmountCash.Enabled = true;
            //    RFVTPA.Enabled = true;
            //    txtAmountCash.Text = "0";
            //    rdbCash.Checked = false;
            //    banktax.Visible = true;
            //}
            ddlsearch.SelectedIndex = 0;           

        }
        catch (Exception ex)
        {

            ErrorLogger.LogError(ex);

        }

    }
    protected void rdbCash_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            getdata();
        }
        catch (Exception ex)
        {

            ErrorLogger.LogError(ex);
            message("Unknown Error", true);
        }
    }
    
}