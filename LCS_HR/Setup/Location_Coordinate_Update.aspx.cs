using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using AjaxControlToolkit;
using System.Web.Services;
//using DocumentFormat.OpenXml.Drawing.Charts;

public partial class Location_Coordinate_Update : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Location Coordinate";
        DataRow dr = LCS.checkrights("002", "001", "006"); page_id = "002001006";
        if (dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
        }
        else
        {
            Response.Redirect("~/home.aspx", false); Context.ApplicationInstance.CompleteRequest();
        }
    }
    #region Common Function
    public void SetColumns()
    {
        System.Data.DataTable dt = new System.Data.DataTable();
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
        btnupdate.Enabled = false;
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        if (ModeUpdate.Value == "0")
        {
            if (StateHelper.Insert == "1")
            {
                btnupdate.Enabled = true;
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
        var sqlQuery = @"SELECT z.fullname AS ZoneName, z.code AS ZCode,
                        -- c.Code AS CityCode,
                        ct.CityID as CityCode,
                        c.FullName AS CityName,
                        l.LocationName, l.LandLine, l.PostalCode,
                        l.LATITUDE, l.LONGITUDE , l.LocationCode, l.LocationID
                        -- Select *   from lcs_Setup.locations
                        FROM hr_city c
                        INNER JOIN lcs_Setup.citytest ct ON ct.cityid = c.station_id
                        INNER JOIN hr_regionalzones z ON z.code = c.rzonecode
                        Inner JOIN lcs_Setup.locations l ON l.CityID = ct.cityid
                        Where l.LocationTypeID not in (1,2)
                        ORDER BY z.Fullname , C.FullName,l.LocationName ASC;";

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
        //txtstation.Text = "";
        dropDownZone.SelectedIndex = 0;


        ModeUpdate.Value = "0";

        try
        {
            using (var con = DAL.GetConnection())
            {
                BindGridData(con);
                BindZoneDropDown(con);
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

            string _cityCode = lnkbtnBankBookID.Text.Trim();
            LinkButton lblLocationID = (LinkButton)lnkbtnBankBookID.FindControl("lblLocationID");
            Label lblLocationName = (Label)lnkbtnBankBookID.FindControl("lblLocationName");
            Label lblZCode = (Label)lnkbtnBankBookID.FindControl("lblZCode");
            Label lnkZoneName = (Label)lnkbtnBankBookID.FindControl("lnkZoneName");
            Label lblCityName = (Label)lnkbtnBankBookID.FindControl("lblCityName");
            Label lblCityCode = (Label)lnkbtnBankBookID.FindControl("lblCityCode");
            Label lblLONGITUDE = (Label)lnkbtnBankBookID.FindControl("lblLONGITUDE");
            Label lblLATITUDE = (Label)lnkbtnBankBookID.FindControl("lblLATITUDE");


            int extraFixedDaysValue = 0;

            ModeUpdate.Value = "1";
            dropDownZone.SelectedValue = lblZCode.Text.Trim();
            txt_Logitude.Text = lblLONGITUDE.Text.Trim();
            txt_latitude.Text = lblLATITUDE.Text.Trim();
            using (var con = DAL.GetConnection())
            {
                BindCityDropDown(con, lblZCode.Text.ToString());
            }
            ddlCity.SelectedItem.Text = lblCityName.Text.ToString();
            ddlCity.SelectedValue = lblCityCode.Text.ToString();
            using (var con = DAL.GetConnection())
            {
                BindLocationDropDown(con, lblCityCode.Text.ToString());
            }
            ddl_location.SelectedItem.Text = lblLocationName.Text.ToString();
            ddl_location.SelectedValue = lblLocationID.Text.ToString();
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
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  )

";

                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                        new MySqlParameter("@Code",_regionCode),
                             //new MySqlParameter("@ProvCode",dropDownProvince.SelectedValue.Trim()),
                             //new MySqlParameter("@CountryCode",dropDownCountry.SelectedValue.Trim()),
                             new MySqlParameter("@RZoneCode",dropDownZone.SelectedValue.Trim()),
                             //new MySqlParameter("@FullName",txtFullName.Text.Trim()),
                             //new MySqlParameter("@ShortName",txtShortName.Text.Trim()),
                             //new MySqlParameter("@station_id",txtstation.Text.Trim()),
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
        //new MySqlParameter("@FullName",txtFullName.Text.Trim()),
        //new MySqlParameter("@ShortName",txtShortName.Text.Trim())		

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
                //txtFullName.Focus();
                throw new ArgumentException("Full Name already exists in database.");
            }
            if (_dataSet.Tables[1].Rows[0][0].ToString() == "1")
            {
                //txtShortName.Focus();
                throw new ArgumentException("Short Name already exists in database.");
            }

        }


    }
    private void ValidateInputsForUpdate(MySqlConnection _connection)
    {

        MySqlParameter[] _parameters ={
        //new MySqlParameter("@code",txtCityCode.Text.Trim()),
        //new MySqlParameter("@FullName",txtFullName.Text.Trim()),
        //new MySqlParameter("@ShortName",txtShortName.Text.Trim())		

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
                //txtFullName.Focus();
                throw new ArgumentException("Full Name already exists in database.");
            }
            if (_dataSetResults.Tables[1].Rows[0][0].ToString() == "1")
            {
                //txtShortName.Focus();
                throw new ArgumentException("Short Name already exists in database.");
            }

        }
    }
    #endregion
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {

            string _sqlQuery = @" UPDATE lcs_setup.locations l SET 
                                    l.LONGITUDE = @LONGITUDE , 
                                    l.LATITUDE = @LATITUDE 
                                    WHERE l.locationid = @locationID 
                                    AND l.CityID = @CityID ";


            using (var _connection = DAL.GetConnection())
            {

                //ValidateInputsForUpdate(_connection);
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                        new MySqlParameter("@LONGITUDE",txt_Logitude.Text.Trim()),
                        new MySqlParameter("@LATITUDE",txt_latitude.Text.Trim()),
                        new MySqlParameter("@locationID",ddl_location.SelectedValue.Trim()),
                        new MySqlParameter("@CityID",ddlCity.SelectedValue.Trim()),
                        new MySqlParameter("@UpdatedBy",StateHelper.userid),
                        new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                paramaters[5].MySqlDbType = MySqlDbType.DateTime;

                int noOfRowsUpdated = DAL.ExecuteNonQuery(_connection, CommandType.Text, _sqlQuery, paramaters);

                if (noOfRowsUpdated == -1)
                {
                    throw new ArgumentException("Error while updating data in the database");
                }
                getdata();
                buttonscheck();
                message("Record updated Successfully", false);
                txt_latitude.Text = string.Empty;
                txt_Logitude.Text = string.Empty;
                //btnreset_Click(null, null);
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
						  //new MySqlParameter("@Code",txtCityCode.Text.Trim())
						};

                //if (LCS.CheckReferences("hr_city", new Dictionary<string, object> { { "Code", txtCityCode.Text.Trim() } }))
                //{
                //    throw new ArgumentException("Cannot delete selected record.");
                //}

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

                //var provinceList = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@CountryCode", dropDownCountry.SelectedValue.Trim()) });
                //if (provinceList != null)
                //{
                //    dropDownProvince.DataSource = provinceList;
                //    dropDownProvince.DataTextField = "FullName";
                //    dropDownProvince.DataValueField = "CODE";
                //    DataRow row = provinceList.NewRow();
                //    row[1] = "Please select a province";
                //    row[0] = "00";
                //    provinceList.Rows.InsertAt(row, 0);
                //}
                //dropDownProvince.DataBind();
            }
        }
        catch (Exception)
        {


        }

    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();
        using (var con = DAL.GetConnection())
        {
            var zoneCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT ct.cityid as CODE, c.FullName, ct.CityCode, ct.CityID, c.station_id, ct.CityID
                                                           -- Select * 
                                                           FROM hr_city c
                                                           Inner JOIN lcs_Setup.citytest ct ON ct.cityid = c.station_id
                                                           INNER JOIN hr_regionalzones z ON z.code = c.rzonecode where c.RZoneCode  =  {0}  Order By c.FullName", zoneCode["undefined"]));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }
        return _cities.ToArray();

    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetLocations(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _location = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var CityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT l.locationid as Code, l.LocationName as FullName  FROM lcs_setup.locations l where l.LocationTypeID not in (1,2) AND l.CityID  =  {0} Order By l.LocationName", CityCode["city"]));
            while (reader.Read())
            {
                _location.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _location.ToArray();

    }

    //protected void dropDownZone_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (dropDownZone.SelectedValue != "00" && dropDownZone.SelectedValue != "")
    //    {
    //        using (var con = DAL.GetConnection())
    //        {
    //            BindCityDropDown(con, dropDownZone.SelectedValue.ToString());
    //        }
    //    }
    //    else
    //    {
    //        ddlCity.ClearSelection();
    //        ddlCity.DataSource = null;
    //        ddlCity.DataBind();
    //    }
    //}

    //protected void ddlCity_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (ddlCity.SelectedValue != "00" && ddlCity.SelectedValue != "")
    //    {
    //        using (var con = DAL.GetConnection())
    //        {
    //            BindLocationDropDown(con, ddlCity.SelectedValue.ToString());
    //        }
    //    }
    //    else
    //    {
    //        ddl_location.ClearSelection();
    //        ddl_location.DataSource = null;
    //        ddl_location.DataBind();
    //    }
    //}

    private void BindCityDropDown(MySqlConnection con, string zonecode)
    {
        DataTable dt;
        StringBuilder sb = new StringBuilder();
        /* Binding Zone DropDown */
        string sqlQueryResult = @"SELECT ct.cityid as CODE, c.FullName, ct.CityCode, ct.CityID, c.station_id, ct.CityID
                                                           -- Select * 
                                                           FROM hr_city c
                                                           Inner JOIN lcs_Setup.citytest ct ON ct.cityid = c.station_id
                                                           INNER JOIN hr_regionalzones z ON z.code = c.rzonecode where c.RZoneCode  =  {0} Order By c.FullName";
        if (zonecode != "" && zonecode != "00")
        {
            sb.Append(zonecode);
        }
        else
        {
            sb.Append("00");
        }
        dt = null;
        dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(sqlQueryResult, sb.ToString()));
        if (dt != null)
        {
            ddlCity.DataSource = dt;
            ddlCity.DataTextField = "FullName";
            ddlCity.DataValueField = "CODE";
            DataRow row = dt.NewRow();
            row[1] = "Please select a City";
            row[0] = "00";
            dt.Rows.InsertAt(row, 0);
        }
        ddlCity.DataBind();

    }

    private void BindLocationDropDown(MySqlConnection con, string cityCode)
    {
        DataTable dt;
        /* Binding Zone DropDown */

        string sqlQueryResult = @"SELECT l.locationid as CODE, l.LocationName as FullName  FROM lcs_setup.locations l where l.LocationTypeID not in (1,2) AND l.CityID  ="+ cityCode.ToString() + " Order BY l.LocationName";
        dt = null;
        dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQueryResult);
        if (dt != null)
        {
            ddl_location.DataSource = dt;
            ddl_location.DataTextField = "FullName";
            ddl_location.DataValueField = "CODE";
            DataRow row = dt.NewRow();
            row[1] = "Please select a Location";
            row[0] = "00";
            dt.Rows.InsertAt(row, 0);
        }
        ddl_location.DataBind();

    }
}