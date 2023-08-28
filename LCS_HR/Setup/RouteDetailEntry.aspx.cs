using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;

public partial class RouteDetailEntry : Page
{
    string _routeCodeSession = "";
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Routes Detail";
        DataRow dr = LCS.checkrights("002", "003", "008");page_id = "002003008";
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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ddd", "$('#txtRouteCode').numeric({ decimal: false });", true);

                if (!IsPostBack)
                {
                    if (StateHelper.QueryCondition != null)
                    {
                        Editmode.Value = "1";
                        getdata();
                    }
                    else
                    {
                        Editmode.Value = "0";
                        reset();
                    }
                }
                else
                {
                    string controlName = Page.Request.Params["__EVENTTARGET"];
                    if (!string.IsNullOrEmpty(controlName))
                    {
                        if (controlName.Trim() == "txtGridComments")
                        {
                            txtGridComments_TextChanged(dg1.FooterRow.FindControl("txtGridComments"), null);
                        }
                    }

                    if (Request[txtFromDate.UniqueID].Length > 0)
                    {
                        txtFromDate.Text = Request[txtFromDate.UniqueID];
                        _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
                    }
                    //if (Request[txtToDate.UniqueID].Length > 0)
                    //{
                    //    DateTime tempToDate;
                    //    if (DateTime.TryParse(Request[txtToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal, out tempToDate))
                    //    {
                    //        _ToDate.SelectedDate = tempToDate;
                    //        txtToDate.Text = Request[txtToDate.UniqueID];
                    //    }
                    //    else
                    //    {
                    //        _ToDate.SelectedDate = null;
                    //        txtToDate.Clear();
                    //    }

                    //}
                    //else
                    //{
                    //    _ToDate.SelectedDate = null;
                    //    txtToDate.Clear();
                    //}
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
    protected void reset()
    {
        ViewState["GridDataTable"] = null;
        StateHelper.QueryCondition = null;
        Editmode.Value = "0";
        BindCityCombo();
        SetInitialRow();
        buttonscheck();
        //_ToDate.SelectedDate = null;
        //txtToDate.Text = "";
        chkporter.Checked = false;
        txtRouteCode.Text = "";
        txtRouteCode.Enabled = true;

        _FromDate.SelectedDate = StateHelper.workingdate;

        txtDescription.Text = "";
        txtComments.Text = "";
        dropDownCity.SelectedIndex = 0;
        _routeCodeSession = "";
    }
    private void BindCityCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
           // string sqlQuery = @"SELECT Code, FullName  FROM hr_city";
           // var cities = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery);
            var cities = LCS.GetCities(_connection, "001",StateHelper.userid, true);
            if (cities != null)
            {
                

                dropDownCity.DataTextField = "FullName";
                dropDownCity.DataValueField = "Code";
                dropDownCity.DataSource = cities;
                dropDownCity.DataBind();

            }
        }
    }

    protected void getdata()
    {
        try
        {
            StateHelper.COALVL1 = null;
            DataTable routeHeadData = new DataTable();
            DataTable routeDetailData = new DataTable();

            string[] result = StateHelper.QueryCondition.Split('-');
            _routeCodeSession = result[0];
            // ** just use session for hold old city data
            StateHelper.COALVL1 = result[1];
            using (var con = DAL.GetConnection())
            {
                BindCityCombo();

                ///#### Set Head Values
                routeHeadData = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT `RouteCode`,`CityCode`,  `FromDate`,`ToDate`,`Description`,`Comments`,porter_comm FROM `hr_routecodes_hdr` 
                WHERE RouteCode='" + _routeCodeSession + "' and citycode='" + StateHelper.COALVL1 + "'");
                if (routeHeadData != null)
                {
                    if (routeHeadData.Rows.Count > 0)
                    {
                        txtRouteCode.Text = _routeCodeSession;
                        txtRouteCode.Enabled = false;
                        dropDownCity.SelectedValue = routeHeadData.Rows[0]["CityCode"].ToString();
                        _FromDate.SelectedDate = Convert.ToDateTime(routeHeadData.Rows[0]["FromDate"]);
                        if (routeHeadData.Rows[0]["porter_comm"].ToString() == "Y") chkporter.Checked = true; else chkporter.Checked = false;

                        //if (routeHeadData.Rows[0]["ToDate"] != DBNull.Value)
                        //{
                        //    _ToDate.SelectedDate = Convert.ToDateTime(routeHeadData.Rows[0]["ToDate"]);
                        //}
                        //else
                        //{
                        //    _ToDate.SelectedDate = null;
                        //    txtToDate.Text = "";
                        //}
                        txtDescription.Text = routeHeadData.Rows[0]["Description"].ToString();
                        txtComments.Text = routeHeadData.Rows[0]["Comments"].ToString();

                        //### Set Detail Values
                        string qry = @"SELECT AreaName,address_type,description,PostalCode,Comments  
FROM hr_routecodes_dtl
Where RouteCode='" + _routeCodeSession + "' and citycode = '" + dropDownCity.SelectedValue + "'";
                        routeDetailData = DAL.ExecuteDataTable(con, CommandType.Text, qry);
                        dg1.DataSource = routeDetailData;
                        dg1.DataBind();

                    }
                }
                ViewState["GridDataTable"] = routeDetailData;
                buttonscheck();
            }
        }
        catch (ArgumentException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ArgumentException("Error while fetching data.", ex);

        }

    }
    protected void SetInitialRow()
    {

        DataTable dt = new DataTable();
        dt.Columns.Add(new DataColumn("AreaName", typeof(string)));
        dt.Columns.Add(new DataColumn("Address_type", typeof(string)));
        dt.Columns.Add(new DataColumn("Description", typeof(string)));
        dt.Columns.Add(new DataColumn("PostalCode", typeof(string)));
        dt.Columns.Add(new DataColumn("Comments", typeof(string)));
        dt.Rows.Add(dt.NewRow());

        //Store the DataTable in ViewState
        ViewState["GridDataTable"] = dt;
        dg1.DataSource = dt;
        dg1.DataBind();
        dg1.Rows[0].Visible = false;
        dg1.Rows[0].Controls.Clear();

    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        StateHelper.QueryCondition = null;
        ViewState["GridDataTable"] = null;
        Response.Redirect(Request.RawUrl, false); 
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {

            using (var con = DAL.GetConnection())
            {
                if (DAL.checkexist("hr_routecodes_hdr", "RouteCode = '" + txtRouteCode.Text.Trim() + "' and CityCode='" + dropDownCity.SelectedValue + "'") == "no")
                {
                    ValidatePage(con);
                    _transaction = con.BeginTransaction();
                    InsertMasterData(con);
                    InsertDetailData(con);
                    _transaction.Commit();
                    message("Route No " + _routeCodeSession + " Saved Successfully", false);
                    _routeCodeSession = "";
                    reset();
                    buttonscheck(); 
                }
                else
                {
                    throw new ArgumentException("Route Code already defined.");
                }

            }
        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error in Inserting Data.", true);
            }

            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error in Inserting Data.", true);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error in Inserting Data.", true);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }
    }
    private void InsertMasterData(MySqlConnection connection)
    {

        //_routeCodeSession = LCS.GetID("hr_routecodes_hdr", "RouteCode");
        _routeCodeSession = txtRouteCode.Text.Trim();

        string sqlQuery = @"
INSERT INTO hr_routecodes_hdr 
VALUES
  (
    @RouteCode,
    @CityCode,
    @FromDate,
    @ToDate,
    @Description,
    @Comments,
    @porter,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) 
";

        List<MySqlParameter> paramaters = new List<MySqlParameter>
                {
                    new MySqlParameter("@RouteCode",_routeCodeSession),
                    new MySqlParameter("@CityCode",dropDownCity.SelectedValue.Trim()),
                    new MySqlParameter("@FromDate",_FromDate.SelectedDate),
                    new MySqlParameter("@ToDate",DBNull.Value),
                    new MySqlParameter("@Description",txtDescription.Text.Trim()),    
                    new MySqlParameter("@Comments",txtComments.Text.Trim()),
                    new MySqlParameter("@porter",chkporter.Checked?"Y":"N"),
                    new MySqlParameter("@CreatedBy",StateHelper.userid),
                    new MySqlParameter("@Created_Date",DateTime.Now),
                    new MySqlParameter("@UpdatedBy",StateHelper.userid),
                    new MySqlParameter("@Updated_Date",DateTime.Now)
				  
                };

        DAL.ExecuteNonQuery(connection, CommandType.Text, sqlQuery, paramaters.ToArray());
    }
    private void InsertDetailData(MySqlConnection connection)
    {
        StringBuilder sqlQuery = new StringBuilder();
        List<MySqlParameter> _params = new List<MySqlParameter>();
        int serialNo = 1;

        sqlQuery.Append(@"INSERT INTO hr_routecodes_dtl (
  RouteCode,
  citycode,
  sno,
  AreaName,
  Address_type,
  Description,
  PostalCode,
  Comments,
  CreatedBy,
  Created_Date,
  UpdatedBy,
  Updated_Date
) 
VALUES ");



        foreach (GridViewRow dataRow in dg1.Rows)
        {
            if (dataRow.RowType == DataControlRowType.DataRow)
            {
                Label lblAreaName = (Label)dataRow.FindControl("lblAreaName");
                Label _lblPostalCode = (Label)dataRow.FindControl("lblPostalCode");
                Label _lblFromBlock = (Label)dataRow.FindControl("lbladdresstype");
                Label _lblToBlock = (Label)dataRow.FindControl("lbldescription");
                Label _lblGridComments = (Label)dataRow.FindControl("lblGridComments");

                
                sqlQuery.Append("(");
                int paramCount = _params.Count;

                sqlQuery.Append("@" + ++paramCount + ",");
                _params.Add(new MySqlParameter("@" + paramCount, _routeCodeSession));

                sqlQuery.Append("@" + ++paramCount + ",");
                _params.Add(new MySqlParameter("@" + paramCount, dropDownCity.SelectedValue.Trim()));

                sqlQuery.Append("@" + ++paramCount + ",");
                _params.Add(new MySqlParameter("@" + paramCount, serialNo++));

                sqlQuery.Append("@" + ++paramCount + ",");
                _params.Add(new MySqlParameter("@" + paramCount, lblAreaName.Text.Trim()));

                sqlQuery.Append("@" + ++paramCount + ",");
                _params.Add(new MySqlParameter("@" + paramCount, _lblFromBlock.Text.Trim()));

                sqlQuery.Append("@" + ++paramCount + ",");
                _params.Add(new MySqlParameter("@" + paramCount, _lblToBlock.Text.Trim()));

                sqlQuery.Append("@" + ++paramCount + ",");
                _params.Add(new MySqlParameter("@" + paramCount, _lblPostalCode.Text.Trim()));

                sqlQuery.Append("@" + ++paramCount + ",");
                _params.Add(new MySqlParameter("@" + paramCount, _lblGridComments.Text.Trim()));

                sqlQuery.Append("@" + ++paramCount + ",");
                _params.Add(new MySqlParameter("@" + paramCount, StateHelper.user_role));

                sqlQuery.Append("@" + ++paramCount + ",");
                _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));

                sqlQuery.Append("@" + ++paramCount + ",");
                _params.Add(new MySqlParameter("@" + paramCount, StateHelper.user_role));

                sqlQuery.Append("@" + ++paramCount);
                _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));

                sqlQuery.Append("),");
            }
        }
        if (sqlQuery.Length > 201)
        {
            sqlQuery.Remove(sqlQuery.Length - 1, 1);
            sqlQuery.Append(";");
            DAL.ExecuteNonQuery(connection, CommandType.Text, sqlQuery.ToString(), _params.ToArray());
        }
    }
    private void ValidatePage(MySqlConnection con)
    {
        int totalRows = 0;
        foreach (GridViewRow dataRow in dg1.Rows)
        {
            if (dataRow.RowType == DataControlRowType.DataRow)
            {

                Label lblAreaName = (Label)dataRow.FindControl("lblAreaName");
                Label _lblPostalCode = (Label)dataRow.FindControl("lblPostalCode");
                Label _lblFromBlock = (Label)dataRow.FindControl("lbladdresstype");
                Label _lblToBlock = (Label)dataRow.FindControl("lbldescription");
                if (!string.IsNullOrEmpty(lblAreaName.Text.Trim()) && !string.IsNullOrEmpty(_lblPostalCode.Text.Trim()) && !string.IsNullOrEmpty(_lblFromBlock.Text.Trim()) && !string.IsNullOrEmpty(_lblToBlock.Text.Trim()))
                {
                    totalRows++;
                }

            }

        }

        if (totalRows == 0)
        {
            throw new ArgumentException("None of the fields in the grid can be left empty.");
        }

        DataSet validation_Ds = null;

        if (Editmode.Value == "0")
        {
            validation_Ds = LCS.Exists(
                       new List<Tuple<string, string>>(){
                            Tuple.Create<string,string>("hr_routecodes_hdr","Description=@Description and citycode=@city")                                
                        }, con, new MySqlParameter[] { new MySqlParameter("@Description", txtDescription.Text.Trim()), new MySqlParameter("@city", dropDownCity.SelectedValue) }
                       );
        }
        else
        {
            validation_Ds = LCS.Exists(
                      new List<Tuple<string, string>>(){
                            Tuple.Create<string,string>("hr_routecodes_hdr","Description=@Description and citycode=@city and RouteCode<>@RouteCode")                                
                        }, con, new MySqlParameter[] { new MySqlParameter("@Description", txtDescription.Text.Trim()), new MySqlParameter("@RouteCode", txtRouteCode.Text.Trim()), new MySqlParameter("@city", dropDownCity.SelectedValue) }
                      );
        }

        if (validation_Ds != null)
        {
            if (validation_Ds.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
            {
                txtDescription.Focus();
                throw new ArgumentException("Route Description already exists in database.");
            }

        }
        if (txtRouteCode.Text.Length != 5)
        {
            throw new ArgumentException("Route Code must be 5 digit long.");
        }

    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {

            using (var con = DAL.GetConnection())
            {
                _routeCodeSession = txtRouteCode.Text.Trim();
                ValidatePage(con);
                _transaction = con.BeginTransaction();



                /* Recording Changes before update */

                var _params = new MySqlParameter[] {
                    new MySqlParameter("@RouteCode",_routeCodeSession),
                new MySqlParameter("@citycode",StateHelper.COALVL1)
                };
                LCS.AuditChanges(con,"hr_routecodes_hdr","U",_params);
                LCS.AuditChanges(con,"hr_routecodes_dtl","U",_params);
                DeleteDetailData(con);
                UpdateMasterData(con);
                InsertDetailData(con);
                _transaction.Commit();
                message("Route No. " + _routeCodeSession + " updated Successfully", false);
                _routeCodeSession = "";
                reset();
                buttonscheck();

            }
        }
        catch (ArgumentException ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
 _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error while Updating Data.", true);
            }
            
            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
 _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error while Updating Data.", true);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
 _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error while Updating Data.", true);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }

    }
    private void UpdateMasterData(MySqlConnection connection)
    {

        string updateQuery = @"
UPDATE 
  hr_routecodes_hdr 
SET  
  CityCode = @CityCode,
  porter_comm=@porter,
  FromDate = @FromDate,
  ToDate = @ToDate,
  Description = @Description,
  Comments = @Comments,
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE RouteCode = @RouteCode and citycode =@oldcitycode

";

        List<MySqlParameter> paramaters = new List<MySqlParameter>
                {
                    new MySqlParameter("@RouteCode",_routeCodeSession),
                    new MySqlParameter("@oldcitycode",StateHelper.COALVL1),
                    new MySqlParameter("@CityCode",dropDownCity.SelectedValue.Trim()),
                    new MySqlParameter("@FromDate",_FromDate.SelectedDate),
                    new MySqlParameter("@ToDate",DBNull.Value),
                    new MySqlParameter("@porter",chkporter.Checked?"Y":"N"),
                    new MySqlParameter("@Description",txtDescription.Text.Trim()),                    
                    new MySqlParameter("@Comments",txtComments.Text.Trim()),                       
                    new MySqlParameter("@UpdatedBy",StateHelper.userid),
                    new MySqlParameter("@Updated_Date",StateHelper.workingdate)
				  
                };

        DAL.ExecuteNonQuery(connection, CommandType.Text, updateQuery, paramaters.ToArray());
    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                _routeCodeSession = txtRouteCode.Text.Trim();
                _transaction = con.BeginTransaction();
                

                try
                {
                    /* Recording Changes before Delete */

                    var _params = new MySqlParameter[] {
                    new MySqlParameter("@RouteCode",_routeCodeSession),
                new MySqlParameter("@citycode",StateHelper.COALVL1)
                };

                    LCS.AuditChanges(con,"hr_routecodes_hdr","D",_params);
                    LCS.AuditChanges(con,"hr_routecodes_dtl","D",_params);

                    DeleteDetailData(con);
                    DeleteMasterData(con);
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("Cannot delete or update a parent row"))
                    {
                        throw new ArgumentException("This Record has been referenced in another table");
                    }
                }
                _transaction.Commit();
                message("Route No. " + _routeCodeSession + "  deleted Successfully", false);
                _routeCodeSession = "";
                reset();
                buttonscheck();

            }
        }
        catch (ArgumentException ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
 _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error while Deleting Data.", true);
            }          
            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
 _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error while Deleting Data.", true);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
 _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
                message("Error while Deleting Data.", true);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }

    }
    private void DeleteMasterData(MySqlConnection connection)
    {
        string sqlQuery = @"DELETE FROM `hr_routecodes_hdr` WHERE `RouteCode` = @RouteCode and citycode=@city";

        List<MySqlParameter> paramaters = new List<MySqlParameter>
				{
					new MySqlParameter("@RouteCode",_routeCodeSession),	
		            new MySqlParameter("@city",StateHelper.COALVL1)
				};

        DAL.ExecuteNonQuery(connection, CommandType.Text, sqlQuery, paramaters.ToArray());
    }
    private void DeleteDetailData(MySqlConnection connection)
    {
        string sqlQuery = @"DELETE FROM `hr_routecodes_dtl` WHERE `RouteCode` = @RouteCode and citycode=@city ";

        List<MySqlParameter> paramaters = new List<MySqlParameter>
				{
					new MySqlParameter("@RouteCode",_routeCodeSession),
		            new MySqlParameter("@city",StateHelper.COALVL1)	
				};

        DAL.ExecuteNonQuery(connection, CommandType.Text, sqlQuery, paramaters.ToArray());
    }
    protected void dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if (ViewState["GridDataTable"] != null)
            {
                DataTable _dataTable = (DataTable)ViewState["GridDataTable"];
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

    protected void txtGridComments_TextChanged(object sender, EventArgs e)
    {
        try
        {
            TextBox _txtAreaName = new TextBox();
            TextBox _txtPostalCode = new TextBox();
            DropDownList _Addresstype = new DropDownList();
            TextBox _txtToBlock = new TextBox();
            TextBox _txtGridComments = new TextBox();


            if (ViewState["GridDataTable"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["GridDataTable"];
                if (dtCurrentTable.Rows.Count > 0)
                {


                    _txtAreaName = (TextBox)dg1.FooterRow.FindControl("txtAreaName");
                    _Addresstype = (DropDownList)dg1.FooterRow.FindControl("ddladdresstype");
                    _txtToBlock = (TextBox)dg1.FooterRow.FindControl("txtdescription");
                    _txtPostalCode = (TextBox)dg1.FooterRow.FindControl("txtPostalCode");
                    _txtGridComments = (TextBox)dg1.FooterRow.FindControl("txtGridComments");

                    if (dtCurrentTable.Rows[0][0].ToString() == "")
                    {
                        dtCurrentTable.Rows.RemoveAt(0);
                    }
                    if (_txtAreaName != null)
                    {

                        if (string.IsNullOrEmpty(_txtAreaName.Text))
                        {
                            if (dtCurrentTable.Rows.Count == 0)
                            {
                                dtCurrentTable.Rows.Add(dtCurrentTable.NewRow());
                            }
                            _txtAreaName.Focus();
                            throw new ArgumentException("Area name cannot be left blank.");
                        }
                        else
                        {
                            var resultQuery = dtCurrentTable.AsEnumerable().Where(a => a.Field<string>("AreaName").Equals(_txtAreaName.Text.Trim(), StringComparison.InvariantCultureIgnoreCase));

                            if (resultQuery.IsAny())
                            {

                                if (resultQuery.Count() > 0)
                                {
                                    _txtAreaName.Focus();
                                    throw new ArgumentException("Area name already added to the list.");
                                }


                            }
                        }
                    }


                    DataRow dr = dtCurrentTable.NewRow();
                    dr[0] = _txtAreaName.Text.Trim();
                    dr[1] = _Addresstype.SelectedItem.Text.Trim();
                    dr[2] = _txtToBlock.Text.Trim();
                    dr[3] = string.IsNullOrEmpty(_txtPostalCode.Text)?"0":(object)_txtPostalCode.Text.Trim();
                    dr[4] = _txtGridComments.Text.Trim();
                    dtCurrentTable.Rows.Add(dr);
                    ViewState["GridDataTable"] = dtCurrentTable;

                    dg1.DataSource = dtCurrentTable;
                    dg1.DataBind();

                    string boxID = _txtAreaName.ClientID;
                    string script = @"document.getElementById('" + boxID + "').scrollIntoView(true) ; document.getElementById('" + boxID + "').focus();";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "abc", script, true);
                }
            }
            else
            {
                message("Unknown error occurred.", true);


            }
        }
        catch (ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }
    }

    protected void btndeletrow_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            ImageButton btn = (ImageButton)sender;
            int rowIndex = Convert.ToInt32(btn.Attributes["RowIndex"]);
            if (ViewState["GridDataTable"] != null)
            {
                DataTable dtCurrentTable =(DataTable)ViewState["GridDataTable"];
                if (dtCurrentTable.Rows.Count > 0)
                {
                    dtCurrentTable.Rows.RemoveAt(rowIndex);
                    if (dtCurrentTable.Rows.Count == 0)
                    {
                        dtCurrentTable.Rows.Add(dtCurrentTable.NewRow());
                    }
                    ViewState["GridDataTable"] = dtCurrentTable;
                    dg1.DataSource = dtCurrentTable;
                    dg1.DataBind();

                    if (((Label)dg1.Rows[0].Cells[0].Controls[0].FindControl("lblAreaName")).Text == "")
                    {
                        dg1.Rows[0].Visible = false;
                    }
                }
                TextBox tb = (TextBox)dg1.FooterRow.FindControl("txtAreaName");
                tb.Focus();
            }
            else
            {
                message("Unknown error occurred.", true);


            }


        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }
    }
    
    protected void btnback_Click(object sender, EventArgs e)
    {
        StateHelper.QueryCondition = null;
        ViewState["GridDataTable"] = null;
        Response.Redirect("RouteHead.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }

}