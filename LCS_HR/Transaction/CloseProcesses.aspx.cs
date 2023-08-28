using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;
using System.Web.Services;
using AjaxControlToolkit;

public partial class CloseProcesses : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Close Processes";
        DataRow dr = LCS.checkrights("003", "003", "008"); page_id = "003003008";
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
        var sqlQuery = @"SELECT CONVERT(CONCAT(hc.City,hc.year,hc.Month),CHAR) CODE, hc1.FullName city,hc.year,hc.Month,DATE_FORMAT(hc.Updated_Date, '%d/%m/%Y') Date  FROM hr_closeprocesses hc INNER JOIN hr_city hc1 ON hc.City = hc1.Code
   INNER JOIN lcs_user_location lul
    ON hc.City = lul.city_code
WHERE lul.USERID = '" + StateHelper.userid + @"' ORDER BY hc.year DESC, hc.Month DESC";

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
        getZone();
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        ModeUpdate.Value = "0";
      
        ddlYear.Enabled = true;
        ddlMonth.Enabled = true;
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

            LinkButton lnkBtnFuelCode = (LinkButton)sender;

            string city = lnkBtnFuelCode.Text.Substring(0, 3);
            int year = Convert.ToInt32(lnkBtnFuelCode.Text.Substring(3, 4));
            int month;
            if (lnkBtnFuelCode.Text.Length == 8)
            {
                month = Convert.ToInt32(lnkBtnFuelCode.Text.Substring(7, 1));
            }
            else
            {
                month = Convert.ToInt32(lnkBtnFuelCode.Text.Substring(7, 2));
            }
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT c.`RZoneCode` FROM hr_city c WHERE c.`Code`='" + city + "'");
                ddlZone.SelectedValue = dt.Rows[0]["RZoneCode"].ToString();
                ddlZone_SelectedIndexChanged(null, null);
            }
            LCS.BindMonthDropDown(ddlMonth, year);
            
            ddlCity.SelectedValue = city;
            ddlYear.SelectedValue = year.ToString();
            ddlMonth.SelectedValue = month.ToString();
            ddlMonth.Enabled = false;
            ddlYear.Enabled = false;
            ddlCity.Enabled = false;
            ModeUpdate.Value = "1";
            buttonscheck();
            btnupdate.Enabled = false;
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
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                int NoOfRowsInserted=-1;
                string _insertQuery="";
                string query = " SELECT c.`Code` FROM `hr_city` c ";
                 if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "0")
                {
                    if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "0")
                    {
                        query += " WHERE c.`Code`='" + ddlCity.SelectedValue+"' ;";
                    }
                    else
                    {
                        query += "  WHERE c.`RZoneCode`='" + ddlZone.SelectedValue+"';";
                    }
                }

                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, query);
                if(dt.Rows.Count>0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        _insertQuery += @"INSERT INTO hr_closeprocesses   
                                        VALUES
                                        ('" + dt.Rows[i][0] + "','" + ddlYear.SelectedValue.Trim() + "','" + ddlMonth.SelectedValue.Trim() + "','" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd") + "');";
                        ValidateInuptsInsert(con, dt.Rows[i][0].ToString());
                    }
                }
                _transaction = con.BeginTransaction();
                NoOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _insertQuery);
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
                    if(_transaction.Connection!=null)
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
                    if(_transaction.Connection!=null)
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
                    if(_transaction.Connection!=null)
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

    private void ValidateInuptsInsert(MySqlConnection con,string cityID)
    {
        var curmonth = DateTime.Now.Month;
        var year = DateTime.Now.Year;
        var previous_month = Convert.ToInt32(ddlMonth.SelectedValue) - 1;

        if (year == Convert.ToInt32(ddlYear.SelectedValue.Trim()) && curmonth == Convert.ToInt32(ddlMonth.SelectedValue.Trim()))
        {
            throw new ArgumentException("You can not close current working month.");
        }


        var sqlQuery = @"SELECT 1 FROM hr_closeprocesses WHERE city=@City and Year=@Year and Month=@Month LIMIT 0,1";

        var lastCategoryDate = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@City", cityID), new MySqlParameter("@Year", ddlYear.SelectedValue.Trim()), new MySqlParameter("@Month", ddlMonth.SelectedValue.Trim()) });


        if (lastCategoryDate != null)
        {
            throw new ArgumentException("Record Already Exist.");
        }

        //sqlQuery = "SELECT 1 from hr_closeprocesses where City=@City and year=@Year and Month=@Month";
        //lastCategoryDate = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@City", dropDownCity.SelectedValue.Trim()), new MySqlParameter("@Year", ddlYear.SelectedValue.Trim()), new MySqlParameter("@Month", previous_month) });

        //if (lastCategoryDate == null)
        //{
        //    throw new ArgumentException("You must close previous month first.");
        //}




    }
    #endregion

    private void ValidationForDelete(MySqlConnection con)
    {
        var curmonth = DateTime.Now.Month - 1;
        var year = DateTime.Now.Year;
        if (curmonth == 0)
        {
            curmonth = 12;
            year = year - 1;
        }
        

        if (year == Convert.ToInt32(ddlYear.SelectedValue.Trim()) && curmonth == Convert.ToInt32(ddlMonth.SelectedValue.Trim()))
        {
        }
        else
        {
            throw new ArgumentException("You can Delete only Last month record.");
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

                List<MySqlParameter> _params = new List<MySqlParameter>();


                string deleteQuery = @"DELETE FROM hr_closeprocesses WHERE City = @City and Year = @Year and Month=@Month ;";

                
                _params.Add(new MySqlParameter("@Year", ddlYear.SelectedValue.Trim()));
                _params.Add(new MySqlParameter("@Month", ddlMonth.SelectedValue.Trim()));
                _params.Add(new MySqlParameter("@City", ddlCity.SelectedValue));

                _transaction = _connection.BeginTransaction();

                int noOfRowsDeleted = DAL.ExecuteNonQuery(_connection, CommandType.Text, deleteQuery, _params.ToArray());

               // deleteQuery = "UPDATE hr_employeepersonaldetail perDet, hr_employeeterminationdetails ter SET perDet.EMP_STATUS='S', perDet.generate_salary='Y' WHERE perDet.EMP_NO=ter.Emp_No AND perDet.P_CITY_CODE=@City AND ter.Settlement='Y' AND YEAR(ter.TerminationDate)=@Year AND MONTH(ter.TerminationDate)=@Month";
               // int NoOfRowsupdated = DAL.ExecuteNonQuery(_connection, CommandType.Text, deleteQuery, _params.ToArray());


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
                    if(_transaction.Connection!=null)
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
                    if(_transaction.Connection!=null)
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
                    if(_transaction.Connection!=null)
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
    private void BindCityCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            var cities = LCS.GetCities(_connection, "001", StateHelper.userid, true);
       
            if (cities != null)
            {
            //    cities.Rows[0][1] = "All Cities";
                //dropDownCity.DataTextField = "FullName";
                //dropDownCity.DataValueField = "Code";
                //dropDownCity.DataSource = cities;
                //dropDownCity.DataBind();
                
            }
        }
    }
    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
        {
            LCS.BindMonthDropDown(ddlMonth);
        }
        else
        {
            LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        }
    }

    protected void dropDownCity_SelectedIndexChanged(object sender, EventArgs e)
    {

    }


    protected void getZone()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT CODE, FullName  FROM `hr_regionalzones` WHERE CODE IN (SELECT `RZoneCode` FROM `hr_city` WHERE CODE IN  ({0}))", StateHelper.usercities));
            DataRow row = dt.NewRow();
            row[1] = "All";
            row[0] = "0";
            dt.Rows.InsertAt(row, 0);
            ddlZone.DataTextField = "FullName";
            ddlZone.DataValueField = "CODE";
            ddlZone.DataSource = dt;
            ddlZone.DataBind();
        }
    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetZones(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _Zones = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT CODE, FullName  FROM `hr_regionalzones` WHERE CODE IN (SELECT `RZoneCode` FROM `hr_city` WHERE CODE IN  ({0}))", StateHelper.usercities));
            while (reader.Read())
            {
                _Zones.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _Zones.ToArray();

    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var zoneCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city c
                        INNER JOIN `lcs_user_location` ul ON ul.`city_code`=c.`Code`
                       where `RZoneCode`  =  {0} AND ul.`userid` = '{1}' ;", zoneCode["Zone"], StateHelper.userid));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();

    }

    protected void getCity()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city c
                        INNER JOIN `lcs_user_location` ul ON ul.`city_code`=c.`Code`
                       where `RZoneCode`  =  {0} AND ul.`userid` = '{1}' ;", ddlZone.SelectedValue, StateHelper.userid));
            DataRow row = dt.NewRow();
            row[1] = "All";
            row[0] = "0";
            dt.Rows.InsertAt(row, 0);
            ddlCity.DataTextField = "FullName";
            ddlCity.DataValueField = "Code";
            ddlCity.DataSource = dt;
            ddlCity.DataBind();
        }
    }

    protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        getCity();
    }
}