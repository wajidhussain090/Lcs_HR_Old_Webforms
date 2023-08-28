using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
//using DocumentFormat.OpenXml.Drawing.Charts;

public partial class City: Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Cities";
        DataRow dr = LCS.checkrights("002", "001", "003");page_id = "002001003";
        if (dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
        }
        else
        {
            Response.Redirect("~/home.aspx",false);Context.ApplicationInstance.CompleteRequest();
        }
    }
    #region Common Function
    public void SetColumns()
    {
       System.Data.DataTable  dt = new System.Data.DataTable();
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
            var test = StateHelper.userid;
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
        var sqlQuery = @"SELECT 
  city.Code,
  prv.`FullName` province,
  prv.`Code` ProvinceCode,
  coun.`FullName` country,
  coun.`Code` CountryCode,
  zone.`FullName` zone,
  zone.`Code` ZoneCode,
  city.FullName,
  city.ShortName,
  city.station_id 
FROM
  hr_city city 
  INNER JOIN `hr_provinces` prv 
    ON city.`ProvCode` = prv.`Code` 
  INNER JOIN `hr_country` coun 
    ON city.`CountryCode` = coun.`Code` 
  INNER JOIN `hr_regionalzones` zone 
    ON city.`RZoneCode` = zone.`Code`

order by city.Code desc
";

        /* Binding Grid */
        DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
        if (dt != null)
        {
            if (dt.Rows.Count == 0)
            {
                dt.Rows.Add(dt.NewRow());
            }
        }
        dg1.DataSource = dt;
        dg1.DataBind();
        Session[page_id] = dt;
    }
    private void BindCountryDropDown(MySqlConnection con)
    {
        DataTable dt;

        /* Binding Country DropDown */
        string sqlQueryResult = @"SELECT CODE,FullName FROM hr_country ";
        dt = null;
        dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQueryResult);
        if (dt != null)
        {
            dropDownCountry.DataTextField = "FullName";
            dropDownCountry.DataValueField = "CODE";
            dropDownCountry.DataSource = dt;
            
            DataRow row = dt.NewRow();
            row[1] = "Please select a country";
            row[0] = "00";
            dt.Rows.InsertAt(row, 0);
        }

        dropDownCountry.DataBind();
    }
    private void BindZoneDropDown(MySqlConnection con)
    {
        DataTable dt;
        /* Binding Zone DropDown */

        string sqlQueryResult = @"SELECT CODE,FullName FROM hr_regionalzones ";
        dt = null;
        dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQueryResult);
        if (dt != null)
        {
            dropDownZone.DataSource = dt;
            dropDownZone.DataTextField = "FullName";
            dropDownZone.DataValueField = "CODE";
            DataRow row = dt.NewRow();
            row[1] = "Please select a zone";
            row[0] = "00";
            dt.Rows.InsertAt(row, 0);
        }
        dropDownZone.DataBind();

    }
    protected void getdata()
    {

        txtCityCode.Text = "Auto Generated";
        txtFullName.Text = "";
        txtShortName.Text = "";
        txtstation.Text = "";
        dropDownCountry.SelectedIndex = 0;
        dropDownProvince.SelectedIndex = 0;
        dropDownZone.SelectedIndex = 0;


        ModeUpdate.Value = "0";

        try
        {
            using (var con = DAL.GetConnection())
            {
                BindGridData(con);
                BindCountryDropDown(con);
                BindZoneDropDown(con);
            }
        }
        catch (Exception)
        {
            throw new ArgumentException("Error while fetching data from database.");
        }

    }
    private void BindProvinceDropDown(MySqlConnection _Connection, string countryCode)
    {
        
        var sqlQuery = "SELECT CODE ,FullName FROM hr_provinces WHERE CountryCode=@CountryCode";


        var provinceList = DAL.ExecuteDataTable(_Connection, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@CountryCode", countryCode) });
        if (provinceList != null)
        {
            dropDownProvince.DataSource = provinceList;
            dropDownProvince.DataTextField = "FullName";
            dropDownProvince.DataValueField = "CODE";
            DataRow row = provinceList.NewRow();
            row[1] = "Please select a province";
            row[0] = "00";
            provinceList.Rows.InsertAt(row, 0);
        }
        dropDownProvince.DataBind();


    }
    protected void lnkCode_Click(object sender, EventArgs e)
    {
        try
        {

            LinkButton lnkbtnBankBookID = (LinkButton)sender;

            string _cityCode = lnkbtnBankBookID.Text.Trim();
            Label _countryCode = (Label)lnkbtnBankBookID.FindControl("lblCountryCode");
            Label _provinceCode = (Label)lnkbtnBankBookID.FindControl("lblProvinceCode");
            Label _zoneCode = (Label)lnkbtnBankBookID.FindControl("lblZoneCode");
            Label _FullName = (Label)lnkbtnBankBookID.FindControl("lblFullName");
            Label _ShortName = (Label)lnkbtnBankBookID.FindControl("lblShortName");
            Label _stationid = (Label)lnkbtnBankBookID.FindControl("lblstation");

            int extraFixedDaysValue = 0;

            ModeUpdate.Value = "1";
            var sqlQuery = "SELECT CODE ,FullName FROM hr_provinces WHERE CountryCode=@CountryCode";
            var FDsqlQuery = "SELECT a.Value FROM  lcs_hr.hr_employee_extrasdays_fixed a WHERE a.City_id=@cityID";

            System.Data.DataTable EFD = null;

            using (var _connection = DAL.GetConnection())
            {
                var provinceList = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@CountryCode", _countryCode.Text.Trim()) });
               EFD = DAL.ExecuteDataTable(_connection, CommandType.Text, FDsqlQuery, new MySqlParameter[] { new MySqlParameter("@cityID", _cityCode.Trim()) });
                if (provinceList != null)
                {
                    dropDownProvince.DataSource = provinceList;
                    dropDownProvince.DataTextField = "FullName";
                    dropDownProvince.DataValueField = "CODE";
                    DataRow row = provinceList.NewRow();
                    row[1] = "Please select a province";
                    row[0] = "00";
                    provinceList.Rows.InsertAt(row, 0);
                }
                dropDownProvince.DataBind();
            }

            txtCityCode.Text = _cityCode;
            txtFullName.Text = _FullName.Text.Trim();
            txtShortName.Text = _ShortName.Text.Trim();
            txtstation.Text = _stationid.Text.Trim();
            dropDownCountry.SelectedValue = _countryCode.Text.Trim();
            dropDownProvince.SelectedValue = _provinceCode.Text.Trim();
            dropDownZone.SelectedValue = _zoneCode.Text.Trim();

            if (EFD!=null&&EFD.Rows.Count>0)
            {

                txtExtraFixedDays.Text = EFD.Rows[0]["Value"].ToString();
            }
            else {
                txtExtraFixedDays.Text = "0";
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
                string _regionCode = LCS.GetID("hr_city", "Code");
                string _insertQuery = @"INSERT INTO hr_city 
VALUES
  (
    @Code,
    @ProvCode,
    @CountryCode,
    @RZoneCode,
    @FullName,
    @ShortName,
    @station_id,
    @branch_id,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  )

";

                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						new MySqlParameter("@Code",_regionCode),
                             new MySqlParameter("@ProvCode",dropDownProvince.SelectedValue.Trim()),
                             new MySqlParameter("@CountryCode",dropDownCountry.SelectedValue.Trim()),
                             new MySqlParameter("@RZoneCode",dropDownZone.SelectedValue.Trim()),
                             new MySqlParameter("@FullName",txtFullName.Text.Trim()),
                             new MySqlParameter("@ShortName",txtShortName.Text.Trim()),
                             new MySqlParameter("@station_id",txtstation.Text.Trim()),
                             new MySqlParameter("@branch_id",txtBranch.Text.Trim()),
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
        new MySqlParameter("@FullName",txtFullName.Text.Trim()),
        new MySqlParameter("@ShortName",txtShortName.Text.Trim())		

        };

        var _dataSet = LCS.Exists(
            new List<Tuple<string, string>>
            {
                Tuple.Create("hr_city","FullName=@FullName"),
                Tuple.Create("hr_city","ShortName=@ShortName")                
                
            }, con, _parameters
            );

        if (_dataSet != null)
        {

            if (_dataSet.Tables[0].Rows[0][0].ToString() == "1")
            {
                txtFullName.Focus();
                throw new ArgumentException("Full Name already exists in database.");
            }
            if (_dataSet.Tables[1].Rows[0][0].ToString() == "1")
            {
                txtShortName.Focus();
                throw new ArgumentException("Short Name already exists in database.");
            }

        }


    }
    private void ValidateInputsForUpdate(MySqlConnection _connection)
    {

        MySqlParameter[] _parameters ={
        new MySqlParameter("@code",txtCityCode.Text.Trim()),
        new MySqlParameter("@FullName",txtFullName.Text.Trim()),
        new MySqlParameter("@ShortName",txtShortName.Text.Trim())		

        };


        var _dataSetResults = LCS.Exists(
            new List<Tuple<string, string>>{
                Tuple.Create("hr_city","FullName=@FullName and code<>@code"),
                Tuple.Create("hr_city","ShortName=@ShortName and code<>@code")
            }
        , _connection, _parameters);

        if (_dataSetResults != null)
        {

            if (_dataSetResults.Tables[0].Rows[0][0].ToString() == "1")
            {
                txtFullName.Focus();
                throw new ArgumentException("Full Name already exists in database.");
            }
            if (_dataSetResults.Tables[1].Rows[0][0].ToString() == "1")
            {
                txtShortName.Focus();
                throw new ArgumentException("Short Name already exists in database.");
            }

        }
    }
    #endregion
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {

            string _sqlQuery = @" UPDATE 
  hr_city
  SET
  ProvCode = @ProvCode,
  CountryCode = @CountryCode,
  RZoneCode = @RZoneCode,
  FullName = @FullName,
  ShortName = @ShortName,
  station_id = @station_id,    
  UpdatedBy = @UpdatedBy,
  Updated_Date= @Updated_Date 
WHERE Code = @Code ";


            using (var _connection = DAL.GetConnection())
            {

                ValidateInputsForUpdate(_connection);
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						new MySqlParameter("@Code",txtCityCode.Text.Trim()),
                        new MySqlParameter("@ProvCode",dropDownProvince.SelectedValue.Trim()),
                        new MySqlParameter("@CountryCode",dropDownCountry.SelectedValue.Trim()),
                        new MySqlParameter("@RZoneCode",dropDownZone.SelectedValue.Trim()),
                        new MySqlParameter("@FullName",txtFullName.Text.Trim()),
                        new MySqlParameter("@ShortName",  txtShortName.Text.Trim()),
                        new MySqlParameter("@station_id",  txtstation.Text.Trim()),
                        new MySqlParameter("@UpdatedBy",StateHelper.userid),
                        new MySqlParameter("@Updated_Date",DateTime.Now)                          
						};

                paramaters[8].MySqlDbType = MySqlDbType.DateTime;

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
                string deleteQuery = @"DELETE FROM hr_city WHERE Code = @Code";
                MySqlParameter[] paramaters = new MySqlParameter[]
						{
						  new MySqlParameter("@Code",txtCityCode.Text.Trim())
						};

                if (LCS.CheckReferences("hr_city", new Dictionary<string, object> { { "Code", txtCityCode.Text.Trim() } }))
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
    
    
    protected void dropDownCountry_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            var sqlQuery = "SELECT CODE ,FullName FROM hr_provinces WHERE CountryCode=@CountryCode";
            using (var con = DAL.GetConnection())
            {

                var provinceList = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@CountryCode", dropDownCountry.SelectedValue.Trim()) });
                if (provinceList != null)
                {
                    dropDownProvince.DataSource = provinceList;
                    dropDownProvince.DataTextField = "FullName";
                    dropDownProvince.DataValueField = "CODE";
                    DataRow row = provinceList.NewRow();
                    row[1] = "Please select a province";
                    row[0] = "00";
                    provinceList.Rows.InsertAt(row, 0);
                }
                dropDownProvince.DataBind();
            }
        }
        catch (Exception)
        {


        }

    }  
}