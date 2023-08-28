using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;



public partial class FuelPrices : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Fuel Prices";
        DataRow dr = LCS.checkrights("003", "003", "005");page_id = "003003005";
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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ddd", "$('#txtPrice').numeric();", true);

                if (!IsPostBack)
                {
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();


                }
                else
                {


                    if (Request[txtToDate.UniqueID].Length > 0)
                    {
                        DateTime __toDate;
                        if (!string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
                        {
                            if (DateTime.TryParse(Request[txtToDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out __toDate))
                            {
                                txtToDate.Text = Request[txtToDate.UniqueID];
                                _ToDate.SelectedDate = __toDate;
                            }
                        }

                    }
                    else if (string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
                    {
                        txtToDate.Text = "";
                        _ToDate.SelectedDate = null;
                    }

                    if (Request[txtFromDate.UniqueID].Length > 0)
                    {
                        txtFromDate.Text = Request[txtFromDate.UniqueID];
                        _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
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

    private void BindGridData(MySqlConnection con)
    {
        var sqlQuery = @"SELECT 
  hr.CODE,
  ftypeDet.TYPE,
  DATE_FORMAT(hr.FromDate, '%e/%m/%Y') FromDate,
  DATE_FORMAT(hr.ToDate, '%e/%m/%Y') ToDate,
  hr.Price,
  hr.Comments 
FROM
  hr_fuelprices hr INNER JOIN `hr_fuelType` fTypeDet ON hr.`Type`=ftypeDet.`Code`
ORDER BY CODE ";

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


    private void BindFuelTypeCombo(MySqlConnection con)
    {
        dropDownFuelType.DataSource = LCS.GetFuelTypes(con, true);
        dropDownFuelType.DataTextField = "Type";
        dropDownFuelType.DataValueField = "Code";
        dropDownFuelType.DataBind();

    }
    protected void getdata()
    {

        txtFuelCode.Text = "Auto Generated";
        txtComments.Text = "";
        dropDownFuelType.SelectedIndex = 0;
        txtPrice.Text = "";
        _FromDate.SelectedDate = StateHelper.workingdate;
        _ToDate.SelectedDate = null;



        ModeUpdate.Value = "0";

        try
        {
            using (var con = DAL.GetConnection())
            {
                BindFuelTypeCombo(con);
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

            LinkButton lnkBtnFuelCode = (LinkButton)sender;

            string __fuelCode = lnkBtnFuelCode.Text.Trim();

            ModeUpdate.Value = "1";
            using (var _connection = DAL.GetConnection())
            {
                string sqlQuery = @"Select Code, Type, FromDate, ToDate, Price, Comments from hr_fuelprices where Code=@Code";

                var sqlReader = DAL.ExecuteReader(_connection, CommandType.Text, sqlQuery, new MySqlParameter("@Code", __fuelCode));
                if (sqlReader != null)
                {
                    while (sqlReader.Read())
                    {

                        txtFuelCode.Text = __fuelCode;
                        dropDownFuelType.SelectedValue = sqlReader.GetString("Type");
                        txtPrice.Text = sqlReader.GetDecimal("Price").ToString();
                        _FromDate.SelectedDate = sqlReader.GetDateTime("FromDate");
                        if (sqlReader.IsDBNull(sqlReader.GetOrdinal("ToDate")))
                        {
                            _ToDate.SelectedDate = null;
                            txtToDate.Text = "";
                        }
                        else
                        {
                            _ToDate.SelectedDate = sqlReader.GetDateTime("ToDate");
                        }
                        

                        txtComments.Text = sqlReader.GetString("Comments");
                    }
                }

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

    private string GetLatestFuelCodeID(MySqlConnection _connection, string fuelType)
    {

        string returnResult = "";
        string sqlQuery = "";
        List<MySqlParameter> _params = new List<MySqlParameter>();

        _params.Add(new MySqlParameter("@Type", fuelType));

        if (ModeUpdate.Value == "1")
        {
            sqlQuery = @"SELECT CODE FROM  hr_fuelprices fp
WHERE fp.`Type`=@Type  and code<>@code
ORDER BY fp.`Code` DESC
LIMIT 0,1

";

            _params.Add(new MySqlParameter("@code", txtFuelCode.Text.Trim()));
        }
        else
        {
            sqlQuery = @"SELECT CODE FROM  hr_fuelprices fp
WHERE fp.`Type`=@Type 
ORDER BY fp.`Code` DESC
LIMIT 0,1

";
        }

        var latestCode = DAL.ExecuteScalar(_connection, CommandType.Text, sqlQuery, _params.ToArray());
        if (latestCode != null)
        {
            returnResult = latestCode.ToString();
        }
        return returnResult;
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {


                string latestFuelCodeOFSameType = GetLatestFuelCodeID(con, dropDownFuelType.SelectedValue.Trim());

                string _fuelCode = LCS.GetID("hr_fuelprices", "Code");
                string _insertQuery = @"INSERT INTO hr_fuelprices   
VALUES
  (
    @Code,
    @Type,
    @FromDate,
    @ToDate,
    @Price,
    @Comments,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  );
";


                ValidateInuptsInsert(con);
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
						{
						    new MySqlParameter("@Code",_fuelCode),
                             new MySqlParameter("@Type",dropDownFuelType.SelectedValue.Trim()),
                             new MySqlParameter("@FromDate",_FromDate.SelectedDate),
                             new MySqlParameter("@ToDate",DBNull.Value),
                             new MySqlParameter("@Price",txtPrice.Text.Trim()),
                             new MySqlParameter("@Comments",txtComments.Text.Trim()),
                             new MySqlParameter("@CreatedBy",StateHelper.userid),
                             new MySqlParameter("@Created_Date",DateTime.Now),
                             new MySqlParameter("@UpdatedBy",StateHelper.userid),
                             new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                if (!string.IsNullOrEmpty(latestFuelCodeOFSameType))
                {
                    _insertQuery += "Update hr_fuelprices set ToDate=@toDateLast where code=@latestFuelCode;";
                    paramaters.Add(new MySqlParameter("@latestFuelCode", latestFuelCodeOFSameType));
                    paramaters.Add(new MySqlParameter("@toDateLast", _FromDate.SelectedDate.Value.AddDays(-1)));
                }

                _transaction = con.BeginTransaction();
                int NoOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery, paramaters.ToArray());


                if (NoOfRowsInserted == -1)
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
    #region Custom Functions

    private void ValidateInuptsInsert(MySqlConnection con)
    {
        decimal testDecimal = 0;
        if (!decimal.TryParse(txtPrice.Text.Trim(), out testDecimal))
        {
            throw new ArgumentException("Invalid price.");
        }


        var sqlQuery = @"SELECT FromDate FROM hr_fuelprices WHERE TYPE=@Type
ORDER BY CODE DESC 
LIMIT 0,1

";

        DateTime? latestTime = null;
        var lastCategoryDate = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@Type", dropDownFuelType.SelectedValue.Trim()) });

        if (lastCategoryDate != null)
        {
            latestTime = Convert.ToDateTime(lastCategoryDate);
        }

        if (latestTime.HasValue)
        {
            if (_FromDate.SelectedDate <= latestTime.Value)
            {
                txtFromDate.Focus();
                throw new ArgumentException(string.Format("Date from should be greater than \"{0}\"", latestTime.Value.AddDays(1).ToString("dd/MM/yyyy")));
            }
            if (_FromDate.SelectedDate.Value.AddDays(-1) == latestTime.Value)
            {
                txtFromDate.Focus();
                throw new ArgumentException(string.Format("There should be at least 2 days difference between \"{0}\" and the date you have selected.", latestTime.Value.ToString("dd/MM/yyyy")));
            }
        }



    }
    private void ValidateInputsForUpdate(MySqlConnection _connection)
    {

        decimal testDecimal = 0;
        if (!decimal.TryParse(txtPrice.Text.Trim(), out testDecimal))
        {
            throw new ArgumentException("Invalid price.");
        }
        if (_ToDate.SelectedDate < _FromDate.SelectedDate)
        {
            txtToDate.Focus();
            throw new ArgumentException("To date cannot be smaller than From date.");
        }

        var sqlQuery = @"SELECT FromDate FROM hr_fuelprices WHERE TYPE=@Type and code<>@code
ORDER BY CODE DESC 
LIMIT 0,1

";
        var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
                Tuple.Create<string,string>("hr_fuelprices","code=@code and todate IS NOT NULL")            
        
        }, _connection, new MySqlParameter[] {new MySqlParameter("@code",txtFuelCode.Text.Trim())
        
        });

        if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
        {

            txtComments.Focus();
            throw new ArgumentException("You cannot delete this record.You have to update or delete current Fuel detail record.");
        }



        DateTime? latestTime = null;
        var lastFromDate_db = DAL.ExecuteScalar(_connection, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@Type", dropDownFuelType.SelectedValue.Trim()) 
        ,new MySqlParameter("@code",txtFuelCode.Text.Trim())
        });

        if (lastFromDate_db != null)
        {
            latestTime = Convert.ToDateTime(lastFromDate_db);
        }

        if (latestTime.HasValue)
        {
            if (_FromDate.SelectedDate <= latestTime.Value)
            {
                txtFromDate.Focus();
                throw new ArgumentException(string.Format("Date from should be greater than \"{0}\"", latestTime.Value.AddDays(1).ToString("dd/MM/yyyy")));
            }
            if (_FromDate.SelectedDate.Value.AddDays(-1) == latestTime.Value)
            {
                txtFromDate.Focus();
                throw new ArgumentException(string.Format("There should be at least 2 days difference between \"{0}\" and the date you have selected.", latestTime.Value.ToString("dd/MM/yyyy")));
            }
        }




    }
    #endregion
    protected void btnupdate_Click(object sender, EventArgs e)
    {

        MySqlTransaction _transaction = null; try
        {

            string _sqlQuery = @" UPDATE 
  hr_fuelprices 
SET  
  Type = @Type,
  FromDate = @FromDate,
  ToDate = @ToDate,
  Price = @Price,
  Comments = @Comments,  
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE Code = @Code ;
 ";


            using (var _connection = DAL.GetConnection())
            {

                ValidateInputsForUpdate(_connection);
                string latestFuelCodeOFSameTyp = GetLatestFuelCodeID(_connection, dropDownFuelType.SelectedValue.Trim());
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
						{
						    new MySqlParameter("@Code",txtFuelCode.Text.Trim()),
						     new MySqlParameter("@Type",dropDownFuelType.SelectedValue.Trim()),
                             new MySqlParameter("@FromDate",_FromDate.SelectedDate),
                             new MySqlParameter("@ToDate",DBNull.Value),
                             new MySqlParameter("@Price",txtPrice.Text.Trim()),
                             new MySqlParameter("@Comments",txtComments.Text.Trim()),                       
                             new MySqlParameter("@UpdatedBy",StateHelper.userid),
                             new MySqlParameter("@Updated_Date",DateTime.Now)                     
						};
                if (!string.IsNullOrEmpty(latestFuelCodeOFSameTyp))
                {
                    _sqlQuery += "Update hr_fuelprices set ToDate=@toDateLast where code=@latestFuelCode;";
                    paramaters.Add(new MySqlParameter("@latestFuelCode", latestFuelCodeOFSameTyp));
                    paramaters.Add(new MySqlParameter("@toDateLast", _FromDate.SelectedDate.Value.AddDays(-1)));
                }

                _transaction = _connection.BeginTransaction();
                /* Recording Changes before update */

                var _params = new MySqlParameter[] {
                new MySqlParameter("@Code",txtFuelCode.Text.Trim())
                };

                LCS.AuditChanges(_connection,"hr_fuelprices","U",_params);
                int noOfRowsUpdated = DAL.ExecuteNonQuery(_connection, CommandType.Text, _sqlQuery, paramaters.ToArray());

                if (noOfRowsUpdated == -1)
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

    private void ValidationForDelete(MySqlConnection con)
    {
        string query = @"select ToDate from hr_fuelprices where code=@code";

        var isValide = DAL.ExecuteScalar(con, CommandType.Text, query, new MySqlParameter("@code", txtFuelCode.Text.Trim()));

        if (isValide != DBNull.Value)
        {


            throw new ArgumentException("You cannot delete this record.You have to update or delete Current Fuel detail record.");
        }


    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var _connection = DAL.GetConnection())
            {
                ValidationForDelete(_connection);
                
                /* Checking for References */
                if (LCS.CheckReferences("hr_fuelprices", new Dictionary<string, object> { { "Code", txtFuelCode.Text.Trim() } }))
                {
                    throw new ArgumentException("Cannot delete selected record.");
                }

                /* Fetching latest fuelCode for Updation i-e Setting to Date to NULL */
                string lastFuelCode = GetLatestFuelCodeID(_connection, dropDownFuelType.SelectedValue.Trim());
                List<MySqlParameter> _params = new List<MySqlParameter>();


                string deleteQuery = "";
                if (!string.IsNullOrEmpty(lastFuelCode))
                {
                    deleteQuery += "Update hr_fuelprices set ToDate=@ToDateLatest where code=@CodeLatest;";


                    _params.Add(new MySqlParameter("@ToDateLatest", DBNull.Value));
                    _params.Add(new MySqlParameter("@CodeLatest", lastFuelCode));

                }
                deleteQuery += @"DELETE FROM hr_fuelprices WHERE Code = @Code;";

                _params.Add(new MySqlParameter("@Code", txtFuelCode.Text.Trim()));

                _transaction = _connection.BeginTransaction();
                /* Recording Changes before delete */

                var _params2 = new MySqlParameter[] {
                new MySqlParameter("@Code",txtFuelCode.Text.Trim())				
                };

                LCS.AuditChanges(_connection,"hr_fuelprices","D",_params2);

                int noOfRowsDeleted = DAL.ExecuteNonQuery(_connection, CommandType.Text, deleteQuery, _params.ToArray());
                _transaction.Commit();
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