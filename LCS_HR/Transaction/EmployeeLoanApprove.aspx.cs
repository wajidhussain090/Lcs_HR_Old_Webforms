using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class EmployeeLoanApprove : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)

    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Loan Approve";
        DataRow dr = LCS.checkrights("003", "004", "002");page_id = "003004002";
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
                foreach(DataColumn col in dv.Table.Columns)
                {
                    if(counter > 1)
                    {
                        sb.Append(" or ");
                    }
                    sb.Append(string.Concat(" CONVERT(",col.ColumnName,", System.String)"));
                    sb.Append(string.Concat(" LIKE '%",txtsearch.Text.Trim(),"%'"));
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
                    StateHelper.QueryCondition = null;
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
    private static DataTable GetGridData(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con,CommandType.Text,@"SELECT
  hr.`LR_No`,
  hr.Emp_No,
  empDet.`Name`,
  lnDet.`FullName` LoanName,
  hr.`RequestDate`,
  hr.`reason`,
  hr.`RequestAmount`,
  hr.`RequestInstallments`,
  hr.`AppAuth_PersonName`,
  (CASE hr.`STATUS`
    WHEN 'P' THEN 'Pending'
    WHEN 'R' THEN 'Reject'
    WHEN 'A' THEN 'Approve'
  END) AS STATUS
FROM `hr_employeeloanrequest` hr
  INNER JOIN `hr_employeepersonaldetail` empDet
    ON hr.`emp_no` = empDet.`emp_no`
  INNER JOIN `hr_loantypes` lnDet
    ON hr.`LoanCode` = lnDet.`Code`
  INNER JOIN lcs_user_location lul
    ON lul.city_code = empDet.P_CITY_CODE
                                     WHERE lul.userid='" + StateHelper.userid + "' ORDER BY  hr.`LR_No` Desc");
    }
    protected void getdata()
    {
        try
        {
            using(var con = DAL.GetConnection())
            {
                DataTable dt = GetGridData(con);

                if (dt != null)
                {
                    if (dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                        dg1.PageIndex = 0;
                        dg1.DataSource = dt;
                        dg1.DataBind();
                        dg1.Rows[0].Visible = false;
                    }
                    else
                    {
                        dg1.PageIndex = 0;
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
    protected void bid_Click(object sender, EventArgs e)
    {
        LinkButton _taxCode = sender as LinkButton;
        StateHelper.QueryCondition = _taxCode.Text.Trim();
        Response.Redirect("TaxDetailEntry.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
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

    protected void btnCreateTax_Click(object sender, EventArgs e)
    {
        Response.Redirect("TaxDetailEntry.aspx");
    }
    private bool isGridEmpty()
    {
        foreach (GridViewRow item in dg1.Rows)
        {
            if (item.RowType == DataControlRowType.DataRow)
            {
                CheckBox checkbox = (CheckBox)item.FindControl("checkBox");
                if (checkbox != null)
                {

                    return false;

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
            bool isEmpty = isGridEmpty();
            int checkedRequests = CountRequest();
            int updatedRecords = 0;
            if (isEmpty)
            {
                message("Grid is Empty", true);
                return;
            }
            if(checkedRequests==0)
            {
                message("You have to select at least one record for appropriate action.", true);
                return;
            }
            
                using(var con = DAL.GetConnection())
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

                                var _requestStatus = DAL.ExecuteScalar(con,CommandType.Text,@"SELECT status FROM `hr_employeeloanrequest` WHERE LR_No=@LR_No",new MySqlParameter("@LR_No",requestNo.Text.Trim()));
                                    if (!Convert.IsDBNull(_requestStatus))
                                    {
                                        string __status = _requestStatus.ToString();
                                        if (__status.Equals("R", StringComparison.InvariantCultureIgnoreCase) || __status.Equals("P", StringComparison.InvariantCultureIgnoreCase))
                                        {
                                            var recordsUpdated = DAL.ExecuteNonQuery(con, CommandType.Text, "update hr_employeeloanrequest set status =@status,AppAuth_PersonName=@AppAuth_PersonName  WHERE LR_No=@LR_No", new MySqlParameter("@LR_No", requestNo.Text.Trim()), new MySqlParameter("@status", ddlApprove.SelectedValue),new MySqlParameter("@AppAuth_PersonName",StateHelper.username));
                                            if (recordsUpdated > 0)
                                                updatedRecords++;
                                        }
                                        else if (__status.Equals("A", StringComparison.InvariantCultureIgnoreCase))
                                        {
                                            var requestDisbursed = LCS.Exists(
                                                new List<Tuple<string, string>>() { Tuple.Create<string, string>("hr_employeeloandisbursed", "LR_No=@LR_No") }, con, new MySqlParameter[] { new MySqlParameter("@LR_No", requestNo.Text.Trim()) }
                                                );

                                            if (requestDisbursed.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
                                            {
                                                throw new ArgumentException("Loan Request No " + requestNo.Text.Trim() + " is already Disbursed.");
                                            }
                                            var recordsUpdated = DAL.ExecuteNonQuery(con, CommandType.Text, "update hr_employeeloanrequest set status =@status ,AppAuth_PersonName=@AppAuth_PersonName WHERE LR_No=@LR_No", new MySqlParameter("@LR_No", requestNo.Text.Trim()), new MySqlParameter("@status", ddlApprove.SelectedValue), new MySqlParameter("@AppAuth_PersonName", StateHelper.username));
                                            if (recordsUpdated > 0)
                                                updatedRecords++;
                                        }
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
    protected void btnClearSearch_Click(object sender,EventArgs e)
    {
        try
        {
            getdata();
            txtsearch.Clear();
            ddlsearch.SelectedIndex = 0;           
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
        }
    }
}