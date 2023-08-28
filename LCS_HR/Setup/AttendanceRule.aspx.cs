using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class AttendanceRule
 : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Attendance Rule";
        DataRow dr = LCS.checkrights("002", "002", "006");page_id = "002002006";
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
        catch(Exception ex)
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
        if (ModeUpdate.Value == "0")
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

    private void BindGridData(MySqlConnection con)
    {
        var sqlQuery = @"SELECT   `RuleCode`,  `LeaveName`,  `MinUnit`,  `Unit`,Comments FROM  `hr_attendancerules`   order by RuleCode desc";

        /* Binding Grid */
        DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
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


    protected void getdata()
    {

        txtRuleCode.Text = "Auto Generated";
        txtLeaveName.Text = "";
        txtMinUnit.Text = "";
        txtUnit.Text = "";
        txtComments.Text = "";
        ModeUpdate.Value = "0";

        try
        {
            using (var con = DAL.GetConnection())
            {
                BindGridData(con);
            }
        }
        catch (Exception)
        {
            throw new ArgumentException("Error while fetching data from database.");
        }

    }

    protected void lnkCode_Click(object sender, EventArgs e)
    {
        try
        {

            LinkButton lnkRulecode = (LinkButton)sender;

            string _employeeTypeCode = lnkRulecode.Text.Trim();
            Label _leaveName = (Label)lnkRulecode.FindControl("lblLeaveName");
            Label _minUnit = (Label)lnkRulecode.FindControl("lblMinUnit");
            Label _unit = (Label)lnkRulecode.FindControl("lblUnit");
            Label _Comments = (Label)lnkRulecode.FindControl("lblComments");

            ModeUpdate.Value = "1";

            txtRuleCode.Text = _employeeTypeCode;
            txtLeaveName.Text = _leaveName.Text.Trim();
            txtMinUnit.Text = _unit.Text.Trim();
            txtUnit.Text = _minUnit.Text.Trim();
            txtComments.Text = _Comments.Text.Trim();

            buttonscheck();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error while fetching data from database.", true);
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
            using (var con = DAL.GetConnection())
            {

                ValidateInuptsInsert(con);
                string __ruleCode = LCS.GetID("hr_attendancerules", "RuleCode");
                string _insertQuery = @"INSERT INTO hr_attendancerules 
VALUES
  (
    @RuleCode,
    @LeaveName,
    @MinUnit,
    @Unit,
    @Comments,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) ;";

                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						    new MySqlParameter("@RuleCode",__ruleCode),
                            new MySqlParameter("@LeaveName",txtLeaveName.Text.Trim()),
                            new MySqlParameter("@MinUnit",txtMinUnit.Text.Trim()),
                            new MySqlParameter("@Unit",txtUnit.Text.Trim()),
                            new MySqlParameter("@Comments",txtComments.Text.Trim()),
                             new MySqlParameter("@CreatedBy",StateHelper.userid),                             
                             new MySqlParameter("@Updated_Date",DateTime.Now),
                             new MySqlParameter("@UpdatedBy",StateHelper.userid),
                             new MySqlParameter("@Created_Date",DateTime.Now)
						 
						};
                int NoOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery, paramaters);

                if (NoOfRowsInserted == -1)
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
    #region Custom Functions

    private void ValidateInuptsInsert(MySqlConnection con)
    {
        

        var _isLeaveNameExists = LCS.Exists("hr_attendancerules", (new Dictionary<string, object>() { 
                {"LeaveName",txtLeaveName.Text.Trim()}}).ToArray());

        if (_isLeaveNameExists)
        {
            txtLeaveName.Focus();
            throw new ArgumentException("Leave Name already exists in database.");
        }
        
    }
    private void ValidateInputsForUpdate(MySqlConnection _connection)
    {

        MySqlParameter[] _parameters ={
        new MySqlParameter("@RuleCode",txtRuleCode.Text.Trim()),
        new MySqlParameter("@LeaveName",txtLeaveName.Text.Trim())       

        };


        var _dataSetResults = LCS.Exists(
            new List<Tuple<string, string>>{
                Tuple.Create("hr_attendancerules","LeaveName=@LeaveName and RuleCode<>@RuleCode"),                
            }
        , _connection, _parameters);

        if (_dataSetResults != null)
        {

            if (_dataSetResults.Tables[0].Rows[0][0].ToString() == "1")
            {
                txtLeaveName.Focus();
                throw new ArgumentException("Leave Name already exists in database.");
            }           
        }
    }
    #endregion
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {
            using (var _connection = DAL.GetConnection())
            {

                ValidateInputsForUpdate(_connection);
                string _sqlQuery = @" UPDATE 
  hr_attendancerules 
SET  
  LeaveName = @LeaveName,
  MinUnit = @MinUnit,
  Unit = @Unit,
  Comments = @Comments,  
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE RuleCode = @RuleCode ;
 ";
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						    new MySqlParameter("@RuleCode",txtRuleCode.Text.Trim()),
                            new MySqlParameter("@LeaveName",txtLeaveName.Text.Trim()),
                            new MySqlParameter("@MinUnit",txtMinUnit.Text.Trim()),
                            new MySqlParameter("@Unit",txtUnit.Text.Trim()),
                            new MySqlParameter("@Comments",txtComments.Text.Trim()),                             
                            new MySqlParameter("@UpdatedBy",StateHelper.userid),
                            new MySqlParameter("@Updated_Date",DateTime.Now)
                             
						};

                int noOfRowsUpdated = DAL.ExecuteNonQuery(_connection, CommandType.Text, _sqlQuery, paramaters);

                if (noOfRowsUpdated == -1)
                {
                    throw new ArgumentException("Error while updating data in the database");
                }
                getdata();
                buttonscheck();
                message("Record updated Successfully", false);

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


    protected void btndelete_Click(object sender, EventArgs e)
    {
        try
        {
            using (var _connection = DAL.GetConnection())
            {
                string deleteQuery = @"DELETE FROM hr_attendancerules WHERE RuleCode = @RuleCode";
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						  new MySqlParameter("@RuleCode",txtRuleCode.Text.Trim())
						};

                if (LCS.CheckReferences("hr_attendancerules", new Dictionary<string, object> { { "RuleCode", txtRuleCode.Text.Trim() } }))
                {
                    throw new ArgumentException("Cannot delete selected record.");
                }

                int noOfRowsDeleted = DAL.ExecuteNonQuery(_connection, CommandType.Text, deleteQuery, paramaters);

                if (noOfRowsDeleted == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                getdata();
                buttonscheck();
                message("Record deleted successfully", false);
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
            message("Unknown Error", true);
        }

    }


}