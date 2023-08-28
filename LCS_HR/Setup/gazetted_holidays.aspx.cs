using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class gazetted_holidays
 : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Gazetted Holidays";
        DataRow dr = LCS.checkrights("002", "003", "009");page_id = "002003009";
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
                else
                {
                    if (txtToDate.Enabled)
                        if (Request[txtToDate.UniqueID].Length > 0)
                        {
                            txtToDate.Text = Request[txtToDate.UniqueID];
                            _ToDate.SelectedDate = DateTime.Parse(Request[txtToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                        }
                    if (txtFromDate.Enabled)
                        if (Request[txtFromDate.UniqueID].Length > 0)
                        {
                            txtFromDate.Text = Request[txtFromDate.UniqueID];
                            _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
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

    private void BindGridData(MySqlConnection con)
    {
        var sqlQuery = @"SELECT CODE, DATE_FORMAT(FromDate,'%e/%m/%Y')FromDate,DATE_FORMAT(ToDate,'%e/%m/%Y')ToDate, days, Reason, CASE holiday_flag WHEN 'All' THEN 'All' ELSE (SELECT fullname FROM hr_city h WHERE h.code=g.holiday_flag LIMIT 1) END location, holiday_flag FROM hr_gazetted_holidays g ORDER BY g.CODE desc";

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

        txtLeaveCode.Text = "Auto Generated";
        txtreason.Text = "";
        rdball.Checked = true;
        txtLocationDescription.Text = "";
        txtLocationID.Text = "";
        loctr.Visible = false;
        _FromDate.SelectedDate = StateHelper.workingdate;
        _ToDate.SelectedDate = StateHelper.workingdate;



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

            LinkButton lnkcode = (LinkButton)sender;
            Label fromdate = (Label)lnkcode.FindControl("lblFromDate");
            Label todate = (Label)lnkcode.FindControl("lblToDate");
            Label reason = (Label)lnkcode.FindControl("lblreason");
            Label location = (Label)lnkcode.FindControl("lbllocation");
            Label locationid = (Label)lnkcode.FindControl("lbllocationid");

            ModeUpdate.Value = "1";
            txtLeaveCode.Text = lnkcode.Text.Trim();
            _FromDate.SelectedDate = Convert.ToDateTime(DateTime.Parse(fromdate.Text.Trim(), new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal));
            _ToDate.SelectedDate = Convert.ToDateTime(DateTime.Parse(todate.Text.Trim(), new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal));
            txtreason.Text = reason.Text.Trim();
            if (location.Text == "All")
            {
                rdball.Checked = true;
                rdbcity.Checked = false;
                loctr.Visible = false;
                txtLocationDescription.Text = "";
                txtLocationID.Text = "";
            }
            else
            {
                rdbcity.Checked = true;
                loctr.Visible = true;
                txtLocationDescription.Text = location.Text;
                txtLocationID.Text = locationid.Text;
            }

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
        Response.Redirect(Request.RawUrl, false);
 Context.ApplicationInstance.CompleteRequest();
    }

    private int holidays(DateTime FromDate, DateTime ToDate)
    {
        int holidays = 0;
        int noOfDays = (ToDate - FromDate).Days + 1;
        for (int i = 0; i < noOfDays; i++)
        {
            if (FromDate.AddDays(i).DayOfWeek != DayOfWeek.Sunday)
            {
                holidays++;
            }
        }


        return holidays;
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {

                ValidateInuptsInsert();
                int offdays = holidays(_FromDate.SelectedDate.Value, _ToDate.SelectedDate.Value);

                string Code = LCS.GetID("hr_gazetted_holidays", "Code");
                string flag = "";
                if (rdball.Checked)
                {
                    flag = "All";
                }
                else
                {
                    flag = txtLocationID.Text.Trim();
                }
                string _insertQuery = @"INSERT INTO hr_gazetted_holidays
VALUES
  (
    @Code,
    @Year,
    @Month,
    @FromDate,
    @ToDate,
    @days,
    @reason,
    @flag,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  )
                ";



                List<MySqlParameter> paramaters = new List<MySqlParameter>()
										{
											 new MySqlParameter("@Code",Code),
											 new MySqlParameter("@Year",_FromDate.SelectedDate.Value.Year),
											 new MySqlParameter("@Month",_FromDate.SelectedDate.Value.Month),
											 new MySqlParameter("@FromDate",_FromDate.SelectedDate),
											 new MySqlParameter("@ToDate",_ToDate.SelectedDate),
											 new MySqlParameter("@days",offdays),
											 new MySqlParameter("@reason",txtreason.Text.Trim()),
                                             new MySqlParameter("@flag",flag),
											 new MySqlParameter("@CreatedBy",StateHelper.userid),
											 new MySqlParameter("@Created_Date",DateTime.Now),
											 new MySqlParameter("@UpdatedBy",StateHelper.userid),
											 new MySqlParameter("@Updated_Date",DateTime.Now)
										};


                int NoOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery, paramaters.ToArray());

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

    private void ValidateInuptsInsert()
    {



        if (_ToDate.SelectedDate < _FromDate.SelectedDate)
        {
            txtToDate.Focus();
            throw new ArgumentException("To date cannot be smaller than From date.");
        }
        if (_FromDate.SelectedDate.Value.Month != _ToDate.SelectedDate.Value.Month)
        {
            throw new ArgumentException("Date range must be with in same month.");
        }


    }
    private void ValidateInputsForUpdate()
    {



        if (_ToDate.SelectedDate < _FromDate.SelectedDate)
        {
            txtToDate.Focus();
            throw new ArgumentException("To date cannot be smaller than From date.");
        }


    }
    #endregion
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {
            string flag = "";
            if (rdball.Checked)
            {
                flag = "All";
            }
            else
            {
                flag = txtLocationID.Text.Trim();
            }

            string _sqlQuery = @" UPDATE 
  hr_gazetted_holidays 
SET
  Year = @year,
  Month = @month,
  FromDate = @FromDate,
  ToDate = @ToDate,
  days = @days,
  Reason = @Reason,
  Holiday_flag=@flag,    
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE Code = @Code 


 ";


            using (var _connection = DAL.GetConnection())
            {

                ValidateInputsForUpdate();
                int offdays = holidays(_FromDate.SelectedDate.Value, _ToDate.SelectedDate.Value);
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
							 new MySqlParameter("@Code",txtLeaveCode.Text.Trim()),
							 new MySqlParameter("@Year",_FromDate.SelectedDate.Value.Year),						     
							 new MySqlParameter("@Month",_FromDate.SelectedDate.Value.Month),						     
							 new MySqlParameter("@FromDate",_FromDate.SelectedDate),
							 new MySqlParameter("@ToDate",_ToDate.SelectedDate),
							 new MySqlParameter("@days",offdays),
							 new MySqlParameter("@Reason",txtreason.Text.Trim()),
                             new MySqlParameter("@flag",flag), 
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
                string deleteQuery = @"DELETE FROM hr_gazetted_holidays WHERE Code = @Code";
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						  new MySqlParameter("@Code",txtLeaveCode.Text.Trim())
						};

                if (LCS.CheckReferences("hr_gazetted_holidays", new Dictionary<string, object> { { "Code", txtLeaveCode.Text.Trim() } }))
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




    protected void rdball_CheckedChanged(object sender, EventArgs e)
    {
        loctr.Visible = false;
    }
    protected void rdbcity_CheckedChanged(object sender, EventArgs e)
    {
        loctr.Visible = true;
    }
    protected void txtLocationDescription_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtLocationDescription.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {
                    txtLocationDescription.Text = result[0];
                    txtLocationID.Text = result[1];
                    txtFromDate.Focus();
                }
                else
                {
                    txtLocationDescription.Clear();
                    txtLocationID.Clear();
                    txtLocationDescription.Focus();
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