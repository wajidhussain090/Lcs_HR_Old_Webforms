using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class salarybank
 : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Salary Bank";
        DataRow dr = LCS.checkrights("002", "003", "011");page_id = "002003011";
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
        var sqlQuery = @"SELECT hs.Code,
       hs.city_id,
       hc.FullName cityname,
       hs.bank_desc,
         hs.bank_glcode,
    hs.name,
  hs.address
 FROM hr_salarybanks hs INNER JOIN hr_city hc ON hs.city_id = hc.Code INNER JOIN lcs_user_location lul
  ON hc.Code = lul.city_code WHERE lul.userid='" + StateHelper.userid + "' order by hs.Code desc";

        /* Binding Grid */
        DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
        if(dt != null)
        {

            if(dt.Rows.Count == 0)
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
    private void BindcityDropDown(MySqlConnection con)
    {
        using(var _connection = DAL.GetConnection())
        {
            var cities = LCS.GetCities(_connection, "001", StateHelper.userid, true);
            if(cities != null)
            {
                ddlcity.DataTextField = "FullName";
                ddlcity.DataValueField = "Code";
                ddlcity.DataSource = cities;
                ddlcity.DataBind();
            }
        }
    }
    protected void getdata()
    {

        txtCode.Text = "Auto Generated";
        txtbankname.Text = "";
        txtaddress.Text = "";
        ddlcity.SelectedIndex = 0;
        ddlBanks.SelectedIndex = 0;
        ddlcity.Enabled = true;

        ModeUpdate.Value = "0";

        try
        {
            using (var con = DAL.GetConnection())
            {
                BindGridData(con);
                BindcityDropDown(con);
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

            LinkButton lnkbtnBankBookID = (LinkButton)sender;

            Label _cityid = (Label)lnkbtnBankBookID.FindControl("lblcityid");
            Label _bankgl = (Label)lnkbtnBankBookID.FindControl("lblbankglcode");
            Label _name = (Label)lnkbtnBankBookID.FindControl("lblname");
            Label _address = (Label)lnkbtnBankBookID.FindControl("lbladdress");


            ModeUpdate.Value = "1";
            ddlcity.SelectedValue = _cityid.Text.Trim();

            txtCode.Text = lnkbtnBankBookID.Text.Trim();
            dropDownCountry_SelectedIndexChanged(null, null);
            ddlBanks.SelectedValue = _bankgl.Text.Trim();
            txtbankname.Text = _name.Text.Trim();
            txtaddress.Text = _address.Text.Trim();
            buttonscheck();
            ddlcity.Enabled = false;
        }
        catch(Exception ex)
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
                string _regionCode = LCS.GetID("hr_salarybanks", "Code");
                string _insertQuery = @"INSERT INTO hr_salarybanks 
VALUES
  (
    @Code,
    @city_id,
    @bank_glcode,
    @bank_desc,
    @bankname,
    @bankaddress,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  )

";

                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						     new MySqlParameter("@Code",_regionCode),
                             new MySqlParameter("@city_id",ddlcity.SelectedValue.Trim()),
                             new MySqlParameter("@bank_glcode",ddlBanks.SelectedValue.Trim()),
                             new MySqlParameter("@bank_desc",ddlBanks.SelectedItem.Text.Trim()),
                             new MySqlParameter("@bankname",txtbankname.Text.Trim()),
                             new MySqlParameter("@bankaddress",txtaddress.Text.Trim()),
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
        MySqlParameter[] _parameters ={        
        new MySqlParameter("@city",ddlcity.SelectedValue)
        };

        var _dataSet = LCS.Exists(
            new List<Tuple<string, string>>
            {
                Tuple.Create("hr_salarybanks","city_id=@city")
            }, con, _parameters
            );

        if (_dataSet != null)
        {

            if (_dataSet.Tables[0].Rows[0][0].ToString() == "1")
            {
                ddlcity.Focus();
                throw new ArgumentException(string.Format("A Bank entry for {0} City already exists in database. Note: Each city can have only a single bank entry.", ddlcity.SelectedItem.Text.ToDQuote()));
            }


        }


    }
    private void ValidateInputsForUpdate(MySqlConnection _connection)
    {

        MySqlParameter[] _parameters ={
        new MySqlParameter("@code",txtCode.Text.Trim()),
        new MySqlParameter("@city_id",ddlcity.SelectedValue)
        };


        var _dataSetResults = LCS.Exists(
            new List<Tuple<string, string>>{
                Tuple.Create("hr_salarybanks","city_id=@city_id and code<>@code")
            }
        , _connection, _parameters);

        if(_dataSetResults != null)
        {

            if(_dataSetResults.Tables[0].Rows[0][0].ToString() == "1")
            {
                // txtFullName.Focus();
                throw new ArgumentException(string.Format("A Bank entry for {0} City already exists in database. Note: Each city can have only a single bank entry.", ddlcity.SelectedItem.Text.ToDQuote()));
            }


        }
    }
    #endregion
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {

            string _sqlQuery = @" UPDATE 
  hr_salarybanks
  SET
  city_id = @city,
  bank_glcode = @bankglcode,
  bank_desc = @bank,
  name = @bankname,
  address = @bankaddress,
  UpdatedBy = @UpdatedBy,
  updateddate= @Updated_Date 
WHERE Code = @Code ";


            using(var _connection = DAL.GetConnection())
            {

                ValidateInputsForUpdate(_connection);
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						new MySqlParameter("@Code",txtCode.Text.Trim()),
                        new MySqlParameter("@city",ddlcity.SelectedValue),
                        new MySqlParameter("@bankglcode",ddlBanks.SelectedValue),
                        new MySqlParameter("@bank",  ddlBanks.SelectedItem.Text.Trim()),
                        new MySqlParameter("@bankname",  txtbankname.Text.Trim()),
                        new MySqlParameter("@bankaddress",  txtaddress.Text.Trim()),
                        new MySqlParameter("@UpdatedBy",StateHelper.userid),
                        new MySqlParameter("@Updated_Date",DateTime.Now)                          
						};



                int noOfRowsUpdated = DAL.ExecuteNonQuery(_connection, CommandType.Text, _sqlQuery, paramaters);

                if(noOfRowsUpdated == -1)
                {
                    throw new ArgumentException("Error while updating data in the database");
                }
                getdata();
                buttonscheck();
                message("Record updated Successfully", false);

            }
        }
        catch(ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch(MySqlException ex)
        {
            ErrorLogger.LogError(ex);
            message("Database Error", true);
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);
        }

    }


    protected void btndelete_Click(object sender, EventArgs e)
    {
        try
        {
            using(var _connection = DAL.GetConnection())
            {
                string deleteQuery = @"DELETE FROM hr_salarybanks WHERE Code=@Code";
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						  new MySqlParameter("@Code",txtCode.Text.Trim())
						};

                if(LCS.CheckReferences("hr_salarybanks", new Dictionary<string, object> { { "Code", txtCode.Text.Trim() } }))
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

    protected void txtProvinceDescription_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txtCountryDescription_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txtZoneDescription_TextChanged(object sender, EventArgs e)
    {

    }
    protected void dropDownCountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            var sqlQuery = "SELECT gcoa.GLcode,gcoa.DESCRIPTION  FROM hr_city hc INNER JOIN lcs_gl.gl_chart_of_acc gcoa ON hc.station_id=gcoa.REMARKS2 WHERE hc.Code=@city";
            using(var con = DAL.GetConnection())
            {

                var provinceList = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@city", ddlcity.SelectedValue.Trim()) });
                if(provinceList != null)
                {
                    ddlBanks.DataSource = provinceList;
                    ddlBanks.DataTextField = "DESCRIPTION";
                    ddlBanks.DataValueField = "GLcode";
                    DataRow row = provinceList.NewRow();
                    row[1] = "Please select a Bank";
                    row[0] = "00";
                    provinceList.Rows.InsertAt(row, 0);
                }
                ddlBanks.DataBind();
            }
        }
        catch(Exception)
        {


        }

    }
    protected void dropDownProvince_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}