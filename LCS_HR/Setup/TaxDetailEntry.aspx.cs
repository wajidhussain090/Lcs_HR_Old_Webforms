using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;

public partial class TaxDetailEntry : Page
{
    string _taxCodeFromSession = "";
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Tax Entry";
        DataRow dr = LCS.checkrights("002", "003", "005");page_id = "002003005";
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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ddd", "$('#txtdebit').numeric();$('#txtcredit').numeric();$('#txtquantity').numeric();", true);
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
                        if (controlName.Substring(controlName.LastIndexOf("$")) == "$txtGridComments")
                        {
                            txtGridComments_TextChanged(dg1.FooterRow.FindControl("txtGridComments"), null);
                        }
                    }

                    if (Request[txtFromDate.UniqueID].Length > 0)
                    {
                        txtFromDate.Text = Request[txtFromDate.UniqueID];
                        _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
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
            Response.Redirect(redirectPath, true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }
    protected void reset()
    {
        Session[page_id] = null;

        SetInitialRow();
        buttonscheck();
        _ToDate.SelectedDate = null;
        _FromDate.SelectedDate = null;
        txtFromDate.Text = "";
        txtToDate.Text = "";

        txtTaxCode.Text = "Auto Generated";
        txtTaxYear.Text = "";
        txtComments.Text = "";
    }
    protected void getdata()
    {
        try
        {
            DataTable taxHeadData = new DataTable();
            DataTable taxDetailData = new DataTable();
            _taxCodeFromSession = StateHelper.QueryCondition;
            using (var con = DAL.GetConnection())
            {
                ///#### Set Head Values
                taxHeadData = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT   `TaxYear`,`DateFrom`,`DateTo`,`Comments`FROM `hr_tax_hdr` where Code='" + _taxCodeFromSession + "'");
                if (taxHeadData.Rows.Count > 0 && taxHeadData != null)
                {
                    txtTaxCode.Text = _taxCodeFromSession;
                    txtTaxYear.Text = taxHeadData.Rows[0]["TaxYear"].ToString();
                    _FromDate.SelectedDate = Convert.ToDateTime(taxHeadData.Rows[0]["DateFrom"]);
                    _ToDate.SelectedDate = Convert.ToDateTime(taxHeadData.Rows[0]["DateTo"]);
                    txtComments.Text = taxHeadData.Rows[0]["Comments"].ToString();

                    //### Set Detail Values
                    string qry = @"SELECT `LimitFrom`,`LimitTo`,`Pct_Amount`,`Fix_Amount`,`Comments` FROM `hr_tax_dtl` 
WHERE 	TaxCode='" + _taxCodeFromSession + "'";
                    taxDetailData = DAL.ExecuteDataTable(con, CommandType.Text, qry);
                    dg1.DataSource = taxDetailData;
                    dg1.DataBind();
                    Session[page_id] = taxDetailData;

                    buttonscheck();
                }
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
        dt.Columns.Add(new DataColumn("LimitFrom", typeof(decimal)));
        dt.Columns.Add(new DataColumn("LimitTo", typeof(decimal)));
        dt.Columns.Add(new DataColumn("Pct_Amount", typeof(decimal)));
        dt.Columns.Add(new DataColumn("Fix_Amount", typeof(decimal)));
        dt.Columns.Add(new DataColumn("Comments", typeof(string)));
        dt.Rows.Add(dt.NewRow());

        //Store the DataTable in ViewState
        Session[page_id] = dt;
        dg1.DataSource = dt;
        dg1.DataBind();
        dg1.Rows[0].Visible = false;
        dg1.Rows[0].Controls.Clear();

    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        StateHelper.QueryCondition = null;
        Response.Redirect(Request.RawUrl, false);
 Context.ApplicationInstance.CompleteRequest();
    }
    private void DataInsertionValidation(MySqlConnection _connection)
    {

        var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
                Tuple.Create<string,string>("hr_tax_hdr","TaxYear=@TaxYear")            
        
        }, _connection, new MySqlParameter[] {new MySqlParameter("@TaxYear",int.Parse(txtTaxYear.Text.Trim()))
        
        });

        if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
        {

            txtTaxYear.Focus();
            throw new ArgumentException(string.Format("Tax for the year {0} already has been defined.", txtTaxYear.Text.Trim()));
        }
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            ValidatePage();
            using (var con = DAL.GetConnection())
            {
                DataInsertionValidation(con);
                _transaction = con.BeginTransaction();
                InsertMasterData(con);
                InsertDetailData(con);
                _transaction.Commit();
                message(string.Format("Tax No {0} for the year \"{1}\" Saved Successfully", _taxCodeFromSession, txtTaxYear.Text.Trim()), false);
                _taxCodeFromSession = "";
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

        _taxCodeFromSession = LCS.GetID("hr_tax_hdr", "Code");

        string sqlQuery = @"
INSERT INTO hr_tax_hdr (
  Code,
  TaxYear,
  DateFrom,
  DateTo,
  Comments,
  CreatedBy,
  Created_Date,
  UpdatedBy,
  Updated_Date
) 
VALUES
  (
    @Code,
    @TaxYear,
    @DateFrom,
    @DateTo,
    @Comments,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) 

";

        List<MySqlParameter> paramaters = new List<MySqlParameter>
                {
                    new MySqlParameter("@Code",_taxCodeFromSession),
                    new MySqlParameter("@TaxYear",txtTaxYear.Text.Trim()),
                    new MySqlParameter("@DateFrom",_FromDate.SelectedDate),
                    new MySqlParameter("@DateTo",_ToDate.SelectedDate),
                    new MySqlParameter("@Comments",txtComments.Text.Trim()),    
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

        sqlQuery.Append(@"INSERT INTO hr_tax_dtl (
  TaxCode,
  sno,
  LimitFrom,
  LimitTo,
  Pct_Amount,
  Fix_Amount,
  Comments,
  CreatedBy,
  Created_Date,
  UpdatedBy,
  Updated_Date
) 
VALUES ");



        foreach (GridViewRow dataRow in dg1.Rows)
        {

            Label _lblLimitFrom = (Label)dataRow.FindControl("lblLimitFrom");
            Label _lblLimitTo = (Label)dataRow.FindControl("lblLimitTo");
            Label _lblPctAmount = (Label)dataRow.FindControl("lblPctAmount");
            Label _lblFixAmount = (Label)dataRow.FindControl("lblFixAmount");
            Label _lblGridComment = (Label)dataRow.FindControl("lblGridComments");


            sqlQuery.Append("(");
            int paramCount = _params.Count;

            sqlQuery.Append("@" + ++paramCount + ",");
            _params.Add(new MySqlParameter("@" + paramCount, _taxCodeFromSession));

            sqlQuery.Append("@" + ++paramCount + ",");
            _params.Add(new MySqlParameter("@" + paramCount, serialNo++));

            sqlQuery.Append("@" + ++paramCount + ",");
            _params.Add(new MySqlParameter("@" + paramCount, decimal.Parse(_lblLimitFrom.Text.Trim())));

            sqlQuery.Append("@" + ++paramCount + ",");
            _params.Add(new MySqlParameter("@" + paramCount, decimal.Parse(_lblLimitTo.Text.Trim())));

            sqlQuery.Append("@" + ++paramCount + ",");
            _params.Add(new MySqlParameter("@" + paramCount, decimal.Parse(_lblPctAmount.Text.Trim())));

            sqlQuery.Append("@" + ++paramCount + ",");
            _params.Add(new MySqlParameter("@" + paramCount, decimal.Parse(_lblFixAmount.Text.Trim())));

            sqlQuery.Append("@" + ++paramCount + ",");
            _params.Add(new MySqlParameter("@" + paramCount, _lblGridComment.Text.Trim()));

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
        if (sqlQuery.Length > 187)
        {
            sqlQuery.Remove(sqlQuery.Length - 1, 1);
            sqlQuery.Append(";");
            DAL.ExecuteNonQuery(connection, CommandType.Text, sqlQuery.ToString(), _params.ToArray());
        }
    }


    private void ValidatePage()
    {


        int tempYear;

        if (!int.TryParse(txtTaxYear.Text.Trim(), out tempYear))
        {
            throw new ArgumentException("Please enter a valid 4 digit integer number.");
        }

        int totalRows = 0;
        foreach (GridViewRow dataRow in dg1.Rows)
        {
            if (dataRow.RowType == DataControlRowType.DataRow)
            {
                totalRows++;
                Label _lblLimitFrom = (Label)dataRow.FindControl("lblLimitFrom");
                Label _lblLimitTo = (Label)dataRow.FindControl("lblLimitTo");
                Label _lblPctAmount = (Label)dataRow.FindControl("lblPctAmount");
                Label _lblFixAmount = (Label)dataRow.FindControl("lblFixAmount");


                decimal limitFrom = 0, limitTo = 0, pctAmount = 0, fixAmount = 0;

                if (!decimal.TryParse(_lblLimitFrom.Text.Trim(), out limitFrom))
                {
                    throw new ArgumentException("Invalid value for Limit From.");
                }
                if (!decimal.TryParse(_lblLimitTo.Text.Trim(), out limitTo))
                {
                    throw new ArgumentException("Invalid value for Limit To.");
                }
                if (!decimal.TryParse(_lblPctAmount.Text.Trim(), out pctAmount))
                {
                    throw new ArgumentException("Invalid value for Percent Amount.");
                }
                if (!decimal.TryParse(_lblFixAmount.Text.Trim(), out fixAmount))
                {
                    throw new ArgumentException("Invalid value for Fix Amount.");

                }

                if (decimal.Parse(_lblLimitFrom.Text.Trim()) >= decimal.Parse(_lblLimitTo.Text.Trim()))
                {
                    throw new ArgumentException("Limit from cannot be greater or equal to Limit to.");

                }

                if (decimal.Parse(_lblPctAmount.Text.Trim()) >= 100)
                {

                    throw new ArgumentException("Pecernt Amount should be smaller than 100.");
                }

                if (decimal.Parse(_lblFixAmount.Text.Trim()) >= decimal.Parse(_lblLimitFrom.Text.Trim()))
                {
                    throw new ArgumentException("Fix amount cannot be smaller or equal to Limit from.");
                }

            }

        }

        if (totalRows == 0)
        {
            throw new ArgumentException("Grid is empty.");
        }


    }
    private void ValidateForUpdation(MySqlConnection _connection, string taxCode)
    {
        var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
                Tuple.Create<string,string>("hr_tax_hdr","TaxYear=@TaxYear and code<>@code")            
        
        }, _connection, new MySqlParameter[] {new MySqlParameter("@TaxYear",int.Parse(txtTaxYear.Text.Trim())),new MySqlParameter("@code",taxCode)        
        });

        if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
        {

            txtTaxYear.Focus();
            throw new ArgumentException(string.Format("Tax for the year {0} already has been defined.", txtTaxYear.Text.Trim()));
        }
    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            ValidatePage();
            using (var con = DAL.GetConnection())
            {

                _taxCodeFromSession = txtTaxCode.Text.Trim();
                ValidateForUpdation(con, _taxCodeFromSession);
                _transaction = con.BeginTransaction();

                DeleteDetailData(con);
                UpdateMasterData(con);
                InsertDetailData(con);
                _transaction.Commit();
                message(string.Format("Tax No. {0} for the year \"{1}\" updated Successfully", _taxCodeFromSession, txtTaxYear.Text.Trim()), false);
                _taxCodeFromSession = "";
                reset();
                buttonscheck();
                StateHelper.QueryCondition = null;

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
  hr_tax_hdr 
SET  
  TaxYear = @TaxYear,
  DateFrom = @DateFrom,
  DateTo = @DateTo,
Comments = @Comments, 
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE Code = @Code 

";

        List<MySqlParameter> paramaters = new List<MySqlParameter>
                {
                    new MySqlParameter("@Code",_taxCodeFromSession),
                    new MySqlParameter("@TaxYear",txtTaxYear.Text.Trim()),
                    new MySqlParameter("@DateFrom",_FromDate.SelectedDate),
                    new MySqlParameter("@DateTo",_ToDate.SelectedDate),
                    new MySqlParameter("@Comments",txtComments.Text.Trim()),                       
                    new MySqlParameter("@UpdatedBy",StateHelper.userid),
                    new MySqlParameter("@Updated_Date",StateHelper.workingdate)
				  
                };

        DAL.ExecuteNonQuery(connection, CommandType.Text, updateQuery, paramaters.ToArray());
    }
    private void DeleteDetailAndMasterData(MySqlConnection connection)
    {
        string sqlQuery = @"delete from hr_tax_dtl where taxcode=@taxCode;
                            delete from hr_tax_hdr where code=@taxCode;";

        List<MySqlParameter> paramaters = new List<MySqlParameter>
				{
					new MySqlParameter("@taxCode",_taxCodeFromSession),			  
				};

        DAL.ExecuteNonQuery(connection, CommandType.Text, sqlQuery, paramaters.ToArray());
    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                _taxCodeFromSession = txtTaxCode.Text.Trim();
                _transaction = con.BeginTransaction();

                DeleteDetailData(con);
                DeleteDetailAndMasterData(con);
                _transaction.Commit();
                message("Tax No. " + _taxCodeFromSession + "  deleted Successfully", false);
                _taxCodeFromSession = "";
                reset();
                StateHelper.QueryCondition = null;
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

    private void DeleteDetailData(MySqlConnection connection)
    {
        string sqlQuery = @"DELETE FROM `hr_tax_dtl` WHERE `TaxCode` = @TaxCode ";

        List<MySqlParameter> paramaters = new List<MySqlParameter>
				{
					new MySqlParameter("@TaxCode",_taxCodeFromSession),		  
				};

        DAL.ExecuteNonQuery(connection, CommandType.Text, sqlQuery, paramaters.ToArray());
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
            message("Unknown Error.", true);
        }

    }

    protected void txtGridComments_TextChanged(object sender, EventArgs e)
    {
        try
        {
            TextBox _txtLimitFrom = new TextBox();
            TextBox _txtLimitTo = new TextBox();
            TextBox _txtPctAmount = new TextBox();
            TextBox _txtFixAmount = new TextBox();
            TextBox _txtGridComments = new TextBox();

            var orginalGridData = Session[page_id];

            if (Session[page_id] != null)
            {
                DataTable dtCurrentTable =((DataTable)orginalGridData).Copy();
                if (dtCurrentTable.Rows.Count > 0)
                {


                    _txtLimitFrom = (TextBox)dg1.FooterRow.FindControl("txtLimitFrom");
                    _txtLimitTo = (TextBox)dg1.FooterRow.FindControl("txtLimitTo");
                    _txtPctAmount = (TextBox)dg1.FooterRow.FindControl("txtPctAmount");
                    _txtFixAmount = (TextBox)dg1.FooterRow.FindControl("txtFixAmount");
                    _txtGridComments = (TextBox)dg1.FooterRow.FindControl("txtGridComments");

                    if (string.IsNullOrEmpty(_txtFixAmount.Text)) _txtFixAmount.Text = "0";
                    if (string.IsNullOrEmpty(_txtPctAmount.Text)) _txtPctAmount.Text = "0";
                    decimal tempFixAmount = -1;
                    decimal tempPctAmount = -1;
                    decimal tempLimitFrom = -1;
                    decimal tempLimitTo = -1;
                    if (!decimal.TryParse(_txtFixAmount.Text, out tempFixAmount))
                    {
                        _txtFixAmount.Focus();
                        throw new ArgumentException("Please enter a valid decimal value for Fix Amount Field.");

                    }
                    if (!decimal.TryParse(_txtPctAmount.Text.Trim(), out tempPctAmount))
                    {
                        _txtPctAmount.Focus();
                        throw new ArgumentException("Please enter a valid decimal value for Percentage Amount Field.");
                    }
                    if (!decimal.TryParse(_txtLimitFrom.Text.Trim(), out tempLimitFrom))
                    {
                        _txtLimitFrom.Focus();
                        throw new ArgumentException("Please enter a valid decimal value for Limit From Field.");
                    }
                    if (!decimal.TryParse(_txtLimitTo.Text.Trim(), out tempLimitTo))
                    {
                        _txtLimitTo.Focus();
                        throw new ArgumentException("Please enter a valid decimal value for Limit To Field.");
                    }

                    if (tempLimitFrom > 0 && tempLimitTo > 0 && tempFixAmount > 0 || tempPctAmount >= 0)
                    {
                        if (dtCurrentTable.Rows[0][0].ToString() == "")
                        {
                            dtCurrentTable.Rows.RemoveAt(0);
                        }

                        if (tempLimitFrom >= tempLimitTo)
                        {
                            _txtLimitFrom.Focus();
                            throw new ArgumentException("Limit From should be smaller than Limit To.");
                        }
                        if (tempPctAmount >= 100)
                        {
                            _txtPctAmount.Focus();
                            throw new ArgumentException("Percent Amount should be smaller than 100.");

                        }
                        else if (tempPctAmount < 0)
                        {
                            _txtPctAmount.Focus();
                            throw new ArgumentException("Percent Amount cannot be smaller than \"0\".");
                        }

                        if (tempFixAmount >= tempLimitFrom)
                        {
						 // ** todo : to and from validate By faheem
                            _txtFixAmount.Focus();
                            throw new ArgumentException("Fix Amount should be smaller than Limit From.");
                        }



                        /*  Checking Range of "Limit To " or "Limit From" 
                         *  IF they exist in the range which has been defined before
                         */
                        var _gridData = dtCurrentTable.AsEnumerable();
                        var rangeResult = _gridData.Where(a =>
                            Range.Decimal(a.Field<decimal>("LimitFrom"), a.Field<decimal>("LimitTo")).Contains(decimal.Parse(_txtLimitFrom.Text.Trim()))
                            ||
                            Range.Decimal(a.Field<decimal>("LimitFrom"), a.Field<decimal>("LimitTo")).Contains(decimal.Parse(_txtLimitTo.Text.Trim()))

                            );
                        var seconbRangeResult = _gridData.Where(a =>
                            Range.Decimal(decimal.Parse(_txtLimitFrom.Text.Trim()), decimal.Parse(_txtLimitTo.Text.Trim())).Contains(a.Field<decimal>("LimitFrom"))
                            ||
                            Range.Decimal(decimal.Parse(_txtLimitFrom.Text.Trim()), decimal.Parse(_txtLimitTo.Text.Trim())).Contains(a.Field<decimal>("LimitTo"))

                            );

                        if (rangeResult != null)
                        {
                            if (rangeResult.Count() > 0)
                            {
                                _txtLimitFrom.Focus();
                                throw new ArgumentException("Limit to or Limit from should not lie between the range defined before.");
                            }
                            else if (seconbRangeResult != null)
                            {
                                if (seconbRangeResult.Count() > 0)
                                {
                                    _txtLimitFrom.Focus();
                                    throw new ArgumentException("Limit to or Limit from should not lie between the range defined before.");
                                }
                            }
                        }

                        DataRow dr = dtCurrentTable.NewRow();
                        dr[0] = _txtLimitFrom.Text.Trim();
                        dr[1] = _txtLimitTo.Text.Trim();
                        dr[2] = _txtPctAmount.Text.Trim();
                        dr[3] = _txtFixAmount.Text.Trim();
                        dr[4] = _txtGridComments.Text.Trim();
                        dtCurrentTable.Rows.Add(dr);
                        Session[page_id] = dtCurrentTable;

                        dg1.DataSource = dtCurrentTable;
                        dg1.DataBind();
                        orginalGridData = dtCurrentTable.Copy();
                    }

                    string boxID = _txtLimitFrom.ClientID;
                    string script = @"document.getElementById('" + boxID + "').scrollIntoView(true) ; document.getElementById('" + boxID + "').focus();";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "abc", script, true);
                }
            }
            else
            {
                message("ViewState is null", true);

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
            if (Session[page_id] != null)
            {
                DataTable dtCurrentTable = (DataTable)Session[page_id];
                if (dtCurrentTable.Rows.Count > 0)
                {
                    dtCurrentTable.Rows.RemoveAt(rowIndex);
                    if (dtCurrentTable.Rows.Count == 0)
                    {
                        dtCurrentTable.Rows.Add(dtCurrentTable.NewRow());
                    }
                    Session[page_id] = dtCurrentTable;
                    dg1.DataSource = dtCurrentTable;
                    dg1.DataBind();

                    if (((Label)dg1.Rows[0].Cells[0].Controls[0].FindControl("lblLimitFrom")).Text == "")
                    {
                        dg1.Rows[0].Visible = false;
                    }
                }
                TextBox tb = (TextBox)dg1.FooterRow.FindControl("txtLimitFrom");
                tb.Focus();
            }
            else
            {
                message("ViewState is null", true);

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
        Response.Redirect("TaxHead.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }

    private void ClearDateTimeFields()
    {
        _FromDate.SelectedDate = null;
        txtFromDate.Text = "";
        _ToDate.SelectedDate = null;
        txtToDate.Text = "";
    }
    protected void txtTaxYear_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(txtTaxYear.Text.Trim()))
            {
                int tempYear;
                if (int.TryParse(txtTaxYear.Text.Trim(), out tempYear))
                {
                    var startDate = new DateTime(tempYear, 7, 1);
                    var endDate = (new DateTime(tempYear + 1, 7, 1).AddDays(-1));
                    _FromDate.SelectedDate = startDate;
                    _ToDate.SelectedDate = endDate;
                    txtComments.Focus();
                }
                else
                {
                    ClearDateTimeFields();
                    message("Please enter a four digit valid integer value.", true);


                }
            }
            else
            {
                ClearDateTimeFields();
                message("Tax year cannot be left empty.", true);

            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown error occurred.", true);
        }
    }
}