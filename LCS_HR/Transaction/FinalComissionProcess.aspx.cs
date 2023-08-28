using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Transaction_FinalComissionProcess : System.Web.UI.Page
{

    private int _month;
    private int _year;
    DateTime todate = new DateTime();
    DateTime fromdate = new DateTime();
    int startday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDay"].ToString());
    int endday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionEndDay"].ToString());
    int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDiff"].ToString());
    string stationIDS =string.Empty;
    List<string> StationList = new List<string>();
    string page_id = "";
   
    protected void Page_PreInit(object sender, EventArgs e)
    {
        //if (new List<string> { "124", "133", "129", "122", "010", "127", "031", "135", "125", "144", "110", "105", "118","135" }.Contains(StateHelper.userid))
        //{


        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Final Commission Process";
        DataRow dr = LCS.checkrights("003", "003", "012"); page_id = "003003012";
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
        btnUpload.Enabled = false;

        if (ModeUpdate.Value == "0")
        {
            btnUpload.Enabled = true;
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
    private void GetData()
    {
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        BindCityCombo();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {

                    GetData();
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
    private void ValidatePage(MySqlConnection con)
    {
        if (LCS.IsProcessesClosed(con, _year, _month, dropDownCity.SelectedValue.Trim()))
        {
            throw new ArgumentException("You cannot run Commission Process for the selected month. All processes for selected month have been locked!");
        }
        if (LCS.isFinalCommssionProcess(con, _month, _year, dropDownCity.SelectedValue.Trim()))
        {
            throw new ArgumentException("Comission Already Process");
        }
    }
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        _year = int.Parse(ddlYear.SelectedValue);
        _month = int.Parse(ddlMonth.SelectedValue);
        fromdate = new DateTime(_year, _month, startday).AddMonths(monthDiff);
        todate = new DateTime(_year, _month, endday);
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                if (LCS.Checkprocessesstatus(dropDownCity.SelectedValue, ddlYear.SelectedValue, ddlMonth.SelectedValue))
                {
                    throw new ArgumentException("Commission Process is closed.");
                }
                ValidatePage(con);
                DateTime salarydate = new DateTime(_year, _month, endday);
                DateTime currentdate = DateTime.Now;
                if (!(salarydate <= currentdate))
                {
                    throw new ArgumentException("Process Can not run on current working Month");
                }
                var rs = con.QueryAsync<string>(@"SELECT DISTINCT `BStationId` FROM lcs_hr.`hr_locationmapping` lm 
                WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
                WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @citycode)) AND BStationId IS NOT NULL; ", new { @citycode = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;
             
                foreach (var item in rs.ToList())
                {
                    StationList.Add(item);
                }
                if (StationList.Count == 0)
                {
                    throw new ArgumentException("Station ID is not define for the selected city");
                }
                int result = ProcessFinalCommssion().Result;
                if (result > 0)
                {   
                    string confirmationQuery = $@"INSERT INTO  is_final_commission_process VALUES (null,'{dropDownCity.SelectedValue.Trim()}',{_month},{_year},{StateHelper.userid},null);";
                    DAL.ExecuteNonQuery(con, CommandType.Text, confirmationQuery);
                    message( result +" Record Process Successfully!", false);
                }
                else
                {

                }
            
            }

        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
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
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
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
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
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
    private async Task<int> ProcessFinalCommssion()
    {
        int isprocess = 0;
        var _con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["MIS"].ConnectionString);
        await _con.OpenAsync();
        var _transanction = await _con.BeginTransactionAsync();
        try
        { string query = $@"CALL lcs_incentive.ProcessFinalCommission('{dropDownCity.SelectedValue.Trim()}','{ string.Join(",", StationList)}','{fromdate.ToString("yyyy-MM-dd")}','{todate.ToString("yyyy-MM-dd")}',{StateHelper.userid});";                
            var rs= await _con.ExecuteAsync(query, commandTimeout: int.MaxValue, transaction: _transanction); 
            if (rs > 0)
            {
                _transanction.Commit();  
                isprocess = rs;
            }
            await _con.CloseAsync();
        }
        catch (Exception ex)
        {
            _transanction.Rollback();
            _con.CloseAsync().Wait();
            isprocess = 0;
            throw ex;
        }
        return isprocess;
    }

}