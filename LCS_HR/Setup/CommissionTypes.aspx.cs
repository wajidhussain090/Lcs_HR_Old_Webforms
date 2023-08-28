using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class CommissionTypes : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Commission Rates";
        DataRow dr = LCS.checkrights("002", "003", "002"); page_id = "002003002";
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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ddd", "$('#txtdomcash').numeric();$('#txtdomcr').numeric();$('#txtlclcash').numeric();$('#txtlclcr').numeric();$('#txtlcldld').numeric();$('#txtpmcl').numeric();$('#txtintl').numeric();$('#txtporter').numeric();$('#txtcod').numeric();", true);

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
        var sqlQuery = @"SELECT hcr.Code, hc.FullName city FROM hr_comm_rates hcr INNER JOIN hr_city hc ON hcr.Citycode = hc.Code INNER JOIN lcs_user_location lul ON hcr.Citycode = lul.city_code WHERE lul.USERID = '" + StateHelper.userid + @"' order by hcr.Code desc";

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
        BindCityCombo();
        txtCommissionTypeCode.Text = "Auto Generated";
        dropDownCity.Enabled = true;
        txtdomcash.Text = "";
        txtdomcr.Text = "";
        txtlclcash.Text = "";
        txtlclcr.Text = "";
        txtlcldld.Text = "";
        txtpmcl.Text = "";
        txtintl.Text = "";
        txtporter.Text = "";
        txtcod.Text = "";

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


            LinkButton lnkBtnLoanCode = (LinkButton)sender;

            string _employeeTypeCode = lnkBtnLoanCode.Text.Trim();

            ModeUpdate.Value = "1";
            using (var _connection = DAL.GetConnection())
            {
                string sqlQuery = @"SELECT * FROM hr_comm_rates where Code=@Code";

                var sqlReader = DAL.ExecuteReader(_connection, CommandType.Text, sqlQuery, new MySqlParameter("@Code", _employeeTypeCode));
                if (sqlReader != null)
                {
                    while (sqlReader.Read())
                    {
                        txtCommissionTypeCode.Text = _employeeTypeCode;
                        dropDownCity.SelectedValue = sqlReader[("Citycode")].ToString();
                        txtdomcash.Text = sqlReader.GetDecimal("DOM_Cash").ToString();
                        txtdomcr.Text = sqlReader.GetDecimal("DOM_Credit").ToString();
                        txtlclcash.Text = sqlReader.GetDecimal("LCL_Cash").ToString();
                        txtlclcr.Text = sqlReader.GetDecimal("LCL_Credit").ToString();
                        txtlcldld.Text = sqlReader.GetDecimal("LCL_DLD").ToString();
                        txtpmcl.Text = sqlReader.GetDecimal("PMCL").ToString();
                        txtintl.Text = sqlReader.GetDecimal("INTL").ToString();
                        txtporter.Text = sqlReader.GetDecimal("Porter").ToString();
                        txtcod.Text = sqlReader.GetDecimal("COD").ToString();
                    }
                }

            }
            buttonscheck();
            dropDownCity.Enabled = false;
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

    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {

                ValidateInuptsInsert(con);
                string _commissionType = LCS.GetID("hr_comm_rates", "Code");
                string _insertQuery = @"INSERT INTO hr_comm_rates 
VALUES
  (
       @Code,
       @Citycode,
       @DOM_Cash,
       @DOM_Credit,
       @LCL_Cash,
       @LCL_Credit,
       @LCL_DLD,
       @PMCL,
       @INTL,
       @Porter,
       @COD,
       @CreatedBy,
       @Created_Date,
       @UpdatedBy,
       @Updated_Date
  ) ";

                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						    new MySqlParameter("@Code",_commissionType),
                            new MySqlParameter("@Citycode",dropDownCity.SelectedValue),
                            new MySqlParameter("@DOM_Cash",txtdomcash.Text.Trim()),
                            new MySqlParameter("@DOM_Credit",txtdomcr.Text.Trim()),
                            new MySqlParameter("@LCL_Cash",txtlclcash.Text.Trim()),
                            new MySqlParameter("@LCL_Credit",txtlclcr.Text.Trim()),
                            new MySqlParameter("@LCL_DLD",txtlcldld.Text.Trim()),
                            new MySqlParameter("@PMCL",txtpmcl.Text.Trim()),
                            new MySqlParameter("@INTL",txtintl.Text.Trim()),
                            new MySqlParameter("@Porter",txtporter.Text.Trim()),
                            new MySqlParameter("@COD",txtcod.Text.Trim()),
                            new MySqlParameter("@CreatedBy",StateHelper.userid),
                            new MySqlParameter("@Created_Date",DateTime.Now),
                            new MySqlParameter("@UpdatedBy",StateHelper.userid),
                            new MySqlParameter("@Updated_Date",DateTime.Now)
						 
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
        MySqlParameter[] _parameters ={        
        new MySqlParameter("@Citycode",dropDownCity.SelectedValue),
        };

        var _dataSet = LCS.Exists(
            new List<Tuple<string, string>>
            {
                Tuple.Create("hr_comm_rates","Citycode=@Citycode")
            }, con, _parameters
            );

        if (_dataSet != null)
        {

            if (_dataSet.Tables[0].Rows[0][0].ToString() == "1")
            {
                throw new ArgumentException("City already exists in database.");
            }
            //if (_dataSet.Tables[1].Rows[0][0].ToString() == "1")
            //{
            //    txtShortName.Focus();
            //    throw new ArgumentException("Short Name already exists in database.");
            //}

        }


    }
    private void ValidateInputsForUpdate(MySqlConnection _connection)
    {

        //MySqlParameter[] _parameters ={
        //new MySqlParameter("@code",txtCommissionTypeCode.Text.Trim()),
        //new MySqlParameter("@FullName",txtdomcash.Text.Trim()),
        //new MySqlParameter("@ShortName",txtShortName.Text.Trim())		

        //};


        //var _dataSetResults = LCS.Exists(
        //    new List<Tuple<string, string>>{
        //        Tuple.Create("hr_commtypes","FullName=@FullName and code<>@code"),
        //        Tuple.Create("hr_commtypes","ShortName=@ShortName and code<>@code")
        //    }
        //, _connection, _parameters);

        //if (_dataSetResults != null)
        //{

        //    if (_dataSetResults.Tables[0].Rows[0][0].ToString() == "1")
        //    {
        //        txtdomcash.Focus();
        //        throw new ArgumentException("Full Name already exists in database.");
        //    }
        //    if (_dataSetResults.Tables[1].Rows[0][0].ToString() == "1")
        //    {
        //        txtShortName.Focus();
        //        throw new ArgumentException("Short Name already exists in database.");
        //    }

        //}
    }
    #endregion
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {

            string _sqlQuery = @" UPDATE 
  hr_comm_rates 
SET
    DOM_Cash = @DOM_Cash,
    DOM_Credit = @DOM_Credit,
    LCL_Cash = @LCL_Cash,
    LCL_Credit = @LCL_Credit,
    LCL_DLD = @LCL_DLD,
    PMCL = @PMCL,
    INTL = @INTL,
    Porter = @Porter,
    COD = @COD,
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE Code = @Code";

            using (var _connection = DAL.GetConnection())
            {

                ValidateInputsForUpdate(_connection);
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						    new MySqlParameter("@Code",txtCommissionTypeCode.Text.Trim()),
                            new MySqlParameter("@DOM_Cash",txtdomcash.Text.Trim()),
                            new MySqlParameter("@DOM_Credit",txtdomcr.Text.Trim()),
                            new MySqlParameter("@LCL_Cash",txtlclcash.Text.Trim()),
                            new MySqlParameter("@LCL_Credit",txtlclcr.Text.Trim()),
                            new MySqlParameter("@LCL_DLD",txtlcldld.Text.Trim()),
                            new MySqlParameter("@PMCL",txtpmcl.Text.Trim()),
                            new MySqlParameter("@INTL",txtintl.Text.Trim()),
                            new MySqlParameter("@Porter",txtporter.Text.Trim()),
                            new MySqlParameter("@COD",txtcod.Text.Trim()),
                            new MySqlParameter("@UpdatedBy",StateHelper.userid),
                            new MySqlParameter("@Updated_Date",DateTime.Now)                       
						};

                LCS.AuditChanges(_connection,"hr_comm_rates","U",new MySqlParameter("@Code",txtCommissionTypeCode.Text.Trim()));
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
                string deleteQuery = @"DELETE FROM hr_commtypes WHERE Code = @Code";
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						  new MySqlParameter("@Code",txtCommissionTypeCode.Text.Trim())
						};

                if (LCS.CheckReferences("hr_commtypes", new Dictionary<string, object> { { "Code", txtCommissionTypeCode.Text.Trim() } }))
                {
                    throw new ArgumentException("Cannot delete selected record.");
                }

                LCS.AuditChanges(_connection,"hr_comm_rates","D",new MySqlParameter("@Code",txtCommissionTypeCode.Text.Trim()));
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
    private void BindCityCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            var cities = LCS.GetCities(_connection, "001", StateHelper.userid, true);
            if (cities != null)
            {
                dropDownCity.DataTextField = "FullName";
                dropDownCity.DataValueField = "Code";
                dropDownCity.DataSource = cities;
                dropDownCity.DataBind();
            }
        }
    }


}