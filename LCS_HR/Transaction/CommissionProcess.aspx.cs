using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.IO;
using System.Text;
using System.Configuration;
using Dapper;
using System.Threading.Tasks;
using Newtonsoft.Json;
//using System.Net.Http;
using System.Net;

public partial class ComissionProcess : Page
{
    private int _month;
    private int _year;

    DataTable dt_emproutes = new DataTable();
    DataTable dt_rates = new DataTable();
    DataTable dt_rates_new = new DataTable();
    DataTable dt_comm = new DataTable();
    DateTime todate = new DateTime();
    DateTime fromdate = new DateTime();
    string stationid = "";
    string locationIDs = string.Empty;
    string Locationid = "";
    string overland_zone = "";
    string overnight_zone = "";
    int startday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDay"].ToString());
    int endday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionEndDay"].ToString());
    int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDiff"].ToString());
    DateTime tmpstartdt = new DateTime(); // _year, _month + monthDiff, _dayStart
    DateTime tmpenddt = new DateTime(); // _year, _month, _dayEnd
    string responseText;
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Commission Process";
        DataRow dr = LCS.checkrights("003", "003", "002"); page_id = "003003002";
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
        //btnupdate.Enabled = false;
        //btndelete.Enabled = false;
        if (ModeUpdate.Value == "0")
        {
            if (StateHelper.Insert == "1")
            {
                btnUpload.Enabled = true;
            }

        }
        //else
        //{
        //    btnupdate.Enabled = true;
        //    btndelete.Enabled = true;
        //}
    }
    #endregion


    protected void getZone()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT CODE, FullName  FROM `hr_regionalzones` WHERE CODE IN (SELECT `RZoneCode` FROM `hr_city` WHERE CODE IN  ({0}))", StateHelper.usercities));
            DataRow row = dt.NewRow();
            row[1] = "Please Select";
            row[0] = "00";
            dt.Rows.InsertAt(row, 0);
            ddlZone.DataTextField = "FullName";
            ddlZone.DataValueField = "CODE";
            ddlZone.DataSource = dt;
            ddlZone.DataBind();
            getCity();
        }
    }

    protected void getCity()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city c
                        INNER JOIN `lcs_user_location` ul ON ul.`city_code`=c.`Code`
                       where `RZoneCode`  =  {0} AND ul.`userid` = '{1}' ;", ddlZone.SelectedValue, StateHelper.userid));
            DataRow row = dt.NewRow();
            row[1] = "Please Select";
            row[0] = "00";
            dt.Rows.InsertAt(row, 0);
            dropDownCity.DataTextField = "FullName";
            dropDownCity.DataValueField = "Code";
            dropDownCity.DataSource = dt;
            dropDownCity.DataBind();
        }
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
    private void GetData()
    {
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        //    BindCityCombo();
        getZone();
    }
    //private int DataEntry(DataTable dt, MySqlConnection con)
    //{
    //    string csvFileName = "";
    //    int result = 1;
    //    DateTime _CreatedDate = DateTime.Now;
    //    try
    //    {
    //        try
    //        {
    //            for (int i = 0; i < dt.Rows.Count; i++)
    //            {
    //                //if (dt.Rows[i]["emp_no"].ToString() == "00000000014996")
    //                {
    //                    using (con)
    //                    {
    //                        string _sqlDQuery = @"delete from hr_commissionprocess where year = @Year and month = @Month and emp_no = @Emp_No and citycode = @Citycode and Cour_id = @Cour_id;";
    //                        List<MySqlParameter> Delparam = new List<MySqlParameter>()
    //                            {
    //                              new MySqlParameter("@Year",dt.Rows[i]["year"]),
    //                              new MySqlParameter("@Month",dt.Rows[i]["month"]),
    //                              new MySqlParameter("@Emp_No",dt.Rows[i]["emp_no"]),
    //                              new MySqlParameter("@Cour_id",dt.Rows[i]["Cour_id"]),
    //                              new MySqlParameter("@City",dt.Rows[i]["citycode"])
    //                            };
    //                        int noOfRowsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlDQuery, Delparam.ToArray());

    //                        string _sqlQuery = @"INSERT INTO hr_commissionprocess
    //                        (Year,Month,citycode,Cour_id,emp_no,DOM_CREDIT,LOCAL_CREDIT,LOCAL_DLD,PMCL,INTL_CREDIT,Porter,
    //                        COD,OVERNIGHT,YB1KG,YB2KG,YB5KG,YB10KG,YB25KG,FLAYER,DETAIN,OVERLAND,PREPAID,LOVELINE,INTL_CASH,CreatedDate)  
    //                        VALUES
    //                          (
    //                            @Year,@Month,@citycode,@Cour_id,@emp_no,@DOM_CREDIT,@LOCAL_CREDIT,@LOCAL_DLD,@PMCL,@INTL_CREDIT,@Porter,
    //                        @COD,@OVERNIGHT,@YB1KG,@YB2KG,@YB5KG,@YB10KG,@YB25KG,@FLAYER,@DETAIN,@OVERLAND,@PREPAID,@LOVELINE,@INTL_CASH,@CreatedDate);";
    //                        List<MySqlParameter> paramaters = new List<MySqlParameter>()
    //                            {
    //                                new MySqlParameter("@Year",dt.Rows[i]["Year"]),
    //                                new MySqlParameter("@Month",dt.Rows[i]["Month"]),
    //                                new MySqlParameter("@citycode",dt.Rows[i]["citycode"]),
    //                                new MySqlParameter("@Cour_id",dt.Rows[i]["Cour_id"]),
    //                                new MySqlParameter("@emp_no",dt.Rows[i]["emp_no"]),
    //                                new MySqlParameter("@DOM_CREDIT",dt.Rows[i]["DOM_CREDIT"]),
    //                                new MySqlParameter("@LOCAL_CREDIT",dt.Rows[i]["LOCAL_CREDIT"]),
    //                                new MySqlParameter("@LOCAL_DLD",dt.Rows[i]["LOCAL_DLD"]),
    //                                new MySqlParameter("@PMCL",dt.Rows[i]["PMCL"]),
    //                                new MySqlParameter("@INTL_CREDIT",dt.Rows[i]["INTL_CREDIT"]),
    //                                new MySqlParameter("@Porter",dt.Rows[i]["Porter"]),
    //                                new MySqlParameter("@COD",dt.Rows[i]["COD"].ToString()),
    //                                new MySqlParameter("@OVERNIGHT",dt.Rows[i]["OVERNIGHT"]),
    //                                new MySqlParameter("@YB1KG",dt.Rows[i]["YB1KG"]),
    //                                new MySqlParameter("@YB2KG",dt.Rows[i]["YB2KG"]),
    //                                new MySqlParameter("@YB5KG",dt.Rows[i]["YB5KG"]),
    //                                new MySqlParameter("@YB10KG",dt.Rows[i]["YB10KG"]),
    //                                new MySqlParameter("@YB25KG",dt.Rows[i]["YB25KG"]),
    //                                new MySqlParameter("@FLAYER",dt.Rows[i]["FLAYER"]),
    //                                new MySqlParameter("@DETAIN",dt.Rows[i]["DETAIN"]),
    //                                new MySqlParameter("@OVERLAND",dt.Rows[i]["OVERLAND"]),
    //                                new MySqlParameter("@PREPAID",dt.Rows[i]["PREPAID"]),
    //                                new MySqlParameter("@LOVELINE",dt.Rows[i]["LOVELINE"]),
    //                                new MySqlParameter("@INTL_CASH",dt.Rows[i]["INTL_CASH"]),
    //                                new MySqlParameter("@CreatedDate",_CreatedDate)
    //                            };



    //                        int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());
    //                        result += noOfRowsInserted;
    //                        if (noOfRowsInserted == -1)
    //                        {
    //                            throw new ArgumentException("Error while inserting data in the database.");
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //        catch (ArgumentException ex)
    //        {

    //            ErrorLogger.LogError(ex);
    //            throw;
    //        }
    //        catch (MySqlException ex)
    //        {
    //            ErrorLogger.LogError(ex);
    //            throw;
    //        }
    //        catch (Exception ex)
    //        {

    //            ErrorLogger.LogError(ex);
    //            throw;
    //        }



    //        /*csvFileName = dt.ConvertDtToCsv();
    //        MySqlBulkLoader bcp1 = new MySqlBulkLoader(con);
    //        bcp1.TableName = dt.TableName;
    //        bcp1.FieldTerminator = "\t";
    //        bcp1.LineTerminator = "\n";
    //        bcp1.FileName = csvFileName;
    //        bcp1.NumberOfLinesToSkip = 0;
    //        result = bcp1.Load();*/

    //    }
    //    catch
    //    {
    //        throw;
    //    }
    //    finally
    //    {

    //        /*try
    //        {
    //            File.Delete(csvFileName);
    //        }
    //        catch
    //        {

    //        }*/


    //    }
    //    return result;

    //}
    private void DeleteRecords(MySqlConnection con)
    {

        string query = @"delete from hr_commissionprocess where month=@month and year=@year and citycode=@citycode";


        DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", _month), new MySqlParameter("@year", _year), new MySqlParameter("@citycode", dropDownCity.SelectedValue));

    }
    protected void btnsave_Click(object sender, EventArgs e)
    {


        _year = int.Parse(ddlYear.SelectedValue);
        _month = int.Parse(ddlMonth.SelectedValue);

        //change here
        //tmpstartdt = new DateTime(_year, _month + monthDiff, startday);
        tmpstartdt = new DateTime(_year, _month, startday).AddMonths(monthDiff);
        tmpenddt = new DateTime(_year, _month, endday);

        //todate = new DateTime(_year, _month, 1); //change here
        todate = tmpstartdt;
        //Code for NEW MONTH ORDER
        //fromdate = new DateTime(_year, _month, DateTime.DaysInMonth(_year, _month));//change here
        fromdate = tmpenddt;
        //fromdate = new DateTime(_year, _month, 12);

        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                //  ValidatePage(con);
                if (LCS.Checkprocessesstatus(dropDownCity.SelectedValue, ddlYear.SelectedValue, ddlMonth.SelectedValue))
                {
                    throw new ArgumentException("Commission Process is closed.");
                }

                //change here
                //DateTime salarydate = new DateTime(_year, _month, DateTime.DaysInMonth(_year, _month));
                DateTime salarydate = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue)));
                //DateTime salarydate = new DateTime(_year, _month, 12);
                DateTime currentdate = DateTime.Now;
                //if ((salarydate <= currentdate))
                //{
                //    throw new ArgumentException("Process Can not run on current working Month");
                //}

                dt_comm = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT * FROM hr_commissionprocess where year = " + _year + " and month = " + _month + " and citycode = " + dropDownCity.SelectedItem.Value.Trim().ToUpper());
                if (dt_comm.Rows.Count > 0)
                {
                    throw new ArgumentException("Commission Already Processed.");
                }

                int result = 0;
                stationid = "";
                overland_zone = "";
                overnight_zone = "";

                dt_rates = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT * FROM hr_comm_insentives hci");
                dt_rates_new = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT p.RateID,p.Type,p.Rate,p.RateType,p.IsPercent FROM hr_commissionpolicy p WHERE p.IsDeleted = 0;");

                if ((dt_rates == null || dt_rates.Rows.Count == 0) || (dt_rates_new == null || dt_rates_new.Rows.Count == 0))
                {
                    throw new ArgumentException("Commission Rates not defined.");
                }

                dt_emproutes = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT erc.RouteCode, erc.citycode, erc.emp_no, hrh.porter_comm Porter,IFNULL(erc.CodeType,1) AS CodeType,RBIExclude FROM hr_employeeroutecode erc LEFT JOIN hr_routecodes_hdr hrh ON erc.RouteCode = hrh.RouteCode AND erc.citycode = hrh.CityCode WHERE  ifnull(erc.CodeType,0) NOT IN (3,10,11)  AND erc.citycode=@citycode and @date BETWEEN erc.fromdate AND IFNULL(erc.todate,'2099-08-28')", new MySqlParameter("@date", salarydate), new MySqlParameter("@citycode", dropDownCity.SelectedValue));

                stationid = DAL.ExecuteScalar(con, CommandType.Text, "SELECT hc.station_id  FROM hr_city hc WHERE hc.Code=@citycode", new MySqlParameter("@citycode", dropDownCity.SelectedValue)).ToString();
                if (string.IsNullOrEmpty(stationid))
                {
                    throw new ArgumentException("Station ID is not define for the selected city");
                }

                var loc = con.QueryAsync<string>(@"SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
WHERE lm.GlLocationId IN (SELECT l.LocationID FROM lcs_setup.locations l 
WHERE l.BILLINGCITYID=(SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code=@citycode)); ", new { @citycode = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;

                foreach (var item in loc.ToList())
                {
                    locationIDs += item.ToString() + ",";
                }


                using (var acon = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LHR_Billing"].ConnectionString))
                {
                    DataTable dtx = DAL.ExecuteDataTable(acon, CommandType.Text, "SELECT c.OVERLAND_ZONE, zc.color_zone  FROM lcs.city c LEFT JOIN zone_color zc ON c.ZONE_ID=zc.city_id WHERE c.CITY_ID='" + stationid + "'");
                    if (dtx != null)
                    {
                        if (dtx.Rows.Count > 0)
                        {
                            overland_zone = dtx.Rows[0][0].ToString();
                            overnight_zone = dtx.Rows[0][1].ToString();
                        }
                        else
                        {
                            throw new ArgumentException("Zone not found.");
                        }
                    }
                    else
                    {
                        throw new ArgumentException("Zone not found.");
                    }
                }
                if (dt_emproutes != null)
                {
                    if (dt_emproutes.Rows.Count > 0)
                    {
                        //_transaction = con.BeginTransaction();
                        DeleteRecords(con);
                        DataTable dt = ProcessRecords();
                        ProcessOLERecords(dt).Wait();

                        bool chkBS = chkBillingStatus.Checked ? true : false;
                        bool chkAtt = chkAttendanceStatus.Checked ? true : false;
                        bool chkAl = chkAll.Checked ? true : false;

                        // previous is comment code below
                        //  var sessionID = LCS.GetOddoDBSessionID("http://159.138.89.60:8068/web/session/authenticate", @"{""params"": {""db"": ""Final-Testing"",""login"": ""admin"",""password"": ""admin""}}");
                        //  PushCommissionToOddo("http://159.138.89.60:8068/api/create_commission", sessionID, _month, _year, dropDownCity.SelectedValue.ToString());

                        // New is here  
                        // comment for loralai city

                        // var sessionID1 = LCS.GetOddoDBSessionID("http://159.138.89.60:8069/web/session/authenticate", @"{""params"": {""db"": ""lcs_production_15_01"",""login"": ""sumaira@anaconex.com"",""password"": ""$$#odoo@&769#""}}");
                        // PushCommissionToOddo("http://159.138.89.60:8069/api/create_commission", sessionID1, _month.ToString(), _year.ToString(), dropDownCity.SelectedValue.ToString());

                        string confirmationQuery = @"INSERT INTO `hr_acknowledgment` VALUES(3," + StateHelper.userid + ",Now()," + chkBS + "," + chkAtt + "," + chkAl + ",NULL)";                    //string confirmationQuery = @"INSERT INTO `hr_acknowledgment` VALUES(3," + StateHelper.userid + ",Now()," + chkBS + "," + chkAtt + ",NULL)";
                        DAL.ExecuteNonQuery(con, CommandType.Text, confirmationQuery);

                    }
                    else
                    {
                        throw new ArgumentException("Couriers not found in selected city.");
                    }
                }
                else
                {
                    throw new ArgumentException("Couriers not found in selected city.");
                }

                message("Commission Process Execute Successfully! " + responseText, false);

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
    private void ValidatePage(MySqlConnection con)
    {
        if (LCS.IsProcessesClosed(con, _year, _month, dropDownCity.SelectedValue.Trim()))
        {
            throw new ArgumentException("You cannot run Commission Process for the selected month. All processes for selected month have been locked!");
        }

        MySqlParameter[] _parameters ={
        new MySqlParameter("@year",_year),
        new MySqlParameter("@month",_month),
        new MySqlParameter("@city",dropDownCity.SelectedValue.ToString())

        };

        var _dataSet = LCS.Exists(
            new List<Tuple<string, string>>
            {
                Tuple.Create("hr_cash_consignments","MONTH(billing_date) = @month AND YEAR(billing_date)=@year"),
                Tuple.Create("hr_codcommission","year=@year AND month=@month AND City=@city")

            }, con, _parameters
            );

        if (_dataSet != null)
        {

            if (_dataSet.Tables[0].Rows[0][0].ToString() != "1")
            {
                throw new ArgumentException("Kindly Run Cash Commission before process.");
            }
            if (_dataSet.Tables[1].Rows[0][0].ToString() != "1")
            {
                //   throw new ArgumentException("Kindly Run COD Commission before process.");
            }

        }
    }


    //private  void PushCommissionToOddo(string URL,string SessionID, int month, int year, string ciytID)
    //{

    //    try
    //    {

    //        using (var con = DAL.GetConnection())
    //        {
    //            var rs = con.Query<CommissionParam>($@"CALL SP_GetCommissionForOddo({month},{year},'{ciytID}');"); 
    //            CommissionRequest commissionRequest;
    //            var partionList = LCS.partition(rs.AsList(), 500);        
    //            foreach (var item in partionList)
    //            {
    //                commissionRequest = new CommissionRequest();
    //                commissionRequest.param = item;
    //                string json = JsonConvert.SerializeObject(commissionRequest);
    //                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(URL);
    //                request.ContentType = "application/json";
    //                request.Headers.Add("Cookie", SessionID);
    //                request.Method = "POST";
    //                byte[] requestBody = Encoding.UTF8.GetBytes(json);
    //                request.ContentLength = requestBody.Length;
    //                Stream requestStream = request.GetRequestStream();
    //                requestStream.Write(requestBody, 0, requestBody.Length);
    //                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
    //                if(response.StatusCode==HttpStatusCode.OK)
    //                {
    //                    Stream responseStream = response.GetResponseStream();
    //                    if (responseStream != null)
    //                    {
    //                        StreamReader reader = new StreamReader(responseStream);
    //                        responseText = reader.ReadToEnd();

    //                    }
    //                }
    //                else
    //                {
    //                    throw new ArgumentException("Error while pussing data to oddo :"+response.StatusCode);
    //                }

    //            }
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }




    //}
    private void PushCommissionToOddo(string URL, string sessionID, string month, string year, string cityID)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                if (con != null)
                {
                    var rs = con.Query<CommissionParam>("CALL SP_GetCommissionForOddo(@Month, @Year, @CityID)",
                        new { Month = month, Year = year, CityID = cityID });

                    if (rs != null)
                    {
                        CommissionRequest commissionRequest;
                        var partionList = LCS.partition(rs.AsList(), 500);
                        foreach (var item in partionList)
                        {
                            commissionRequest = new CommissionRequest();
                            commissionRequest.param = item;
                            string json = JsonConvert.SerializeObject(commissionRequest);

                            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(URL);
                            request.ContentType = "application/json";
                            request.Headers.Add("Cookie", sessionID);
                            request.Method = "POST";
                            byte[] requestBody = Encoding.UTF8.GetBytes(json);
                            request.ContentLength = requestBody.Length;

                            using (Stream requestStream = request.GetRequestStream())
                            {
                                requestStream.Write(requestBody, 0, requestBody.Length);
                            }

                            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                            {
                                if (response.StatusCode == HttpStatusCode.OK)
                                {
                                    using (Stream responseStream = response.GetResponseStream())
                                    {
                                        if (responseStream != null)
                                        {
                                            using (StreamReader reader = new StreamReader(responseStream))
                                            {
                                                string responseText = reader.ReadToEnd();
                                                // Handle response if needed
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    throw new WebException($"Error while pushing data to Oddo. Status code: {response.StatusCode}");
                                }
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("No results returned from the database query.");
                    }
                }
                else
                {
                    Console.WriteLine("Failed to establish database connection.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
            throw; // Re-throw the exception to propagate it up the call stack
        }
    }

    //old Method
    //private DataTable ProcessRecords()
    //{
    //    DataSet Ds = new DataSet();
    //    DataTable Data = new DataTable();
    //    double weight = 0;
    //    double r_weight = 0;
    //    decimal dom_credit = 0;
    //    decimal local_credit = 0;
    //    decimal INTL_credit = 0;
    //    decimal dld = 0;
    //    decimal domesticDelivery = 0;
    //    decimal Porter = 0; // Porter Commission
    //    int COD = 0;
    //    decimal overnight = 0;
    //    decimal YB1KG = 0;
    //    decimal YB2KG = 0;
    //    decimal YB5KG = 0;
    //    decimal YB10KG = 0;
    //    decimal YB15KG = 0;
    //    decimal YB25KG = 0;
    //    decimal Flayers = 0;
    //    decimal Detain = 0;
    //    decimal Overland = 0;
    //    decimal Prepaid = 0;
    //    decimal Loveline = 0;
    //    decimal INTL_Cash = 0;
    //    decimal MOTO = 0;
    //    decimal MOTD = 0;
    //    decimal rsmCod = 0;
    //    decimal CASH_EXP_BKG_UpTo_2Kg = 0;
    //    decimal CASH_EXP_BKG_Above_2Kg = 0;
    //    decimal CASH_Leop_BOX_Above_2Kg = 0;
    //    decimal CASH_Economy_Booking = 0;
    //    decimal CASH_OLE_Booking = 0;
    //    decimal retailDeduction = 0;
    //    decimal InsuranceCom = 0;

    //    StringBuilder qry = new StringBuilder();
    //    List<MySqlParameter> _params = new List<MySqlParameter>()
    //        {
    //            new MySqlParameter("@todate",todate),
    //            new MySqlParameter("@fromdate",fromdate),
    //            new MySqlParameter("@stationid",stationid),
    //            new MySqlParameter("@Overnight_Zone",overnight_zone),
    //            new MySqlParameter("@Overland_Zone",overland_zone),
    //            new MySqlParameter("@month",_month),
    //            new MySqlParameter("@year",_year),
    //            new MySqlParameter("@city",dropDownCity.SelectedValue)
    //        };

    //    using (var con = DAL.GetConnection())
    //    {
    //        Data = LCS.GetDataTableSchema(con, "hr_commissionprocess").Tables[0];

    //    }
    //    MySqlCommand cmd = new MySqlCommand();
    //    /* using (var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LHR_Billing"].ConnectionString))
    //     {



    //         cmd.Connection = con;
    //         cmd.CommandText = qry.ToString();
    //         cmd.CommandTimeout = 600000;
    //         cmd.Parameters.AddRange(_params.ToArray());
    //         MySqlDataAdapter da = new MySqlDataAdapter(cmd);
    //         da.Fill(Ds);


    //         // Ds = DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray());
    //     }
    //     qry.Clear();*/

    //    using (var con = DAL.GetConnection())
    //    {
    //        // Domestic Credit
    //        qry.Append("SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID = 6 AND YEAR = " + _year + " AND MONTH = " + _month + " AND  `GlLocationId` IN (" + locationIDs.TrimEnd(',') + "); ");
    //        // Local Credit
    //        qry.Append("SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID = 7 AND YEAR = " + _year + " AND MONTH = " + _month + " AND  `GlLocationId` IN (" + locationIDs.TrimEnd(',') + "); ");
    //        // International
    //        qry.Append("SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID = 8 AND YEAR = " + _year + " AND MONTH = " + _month + " AND  `GlLocationId` IN (" + locationIDs.TrimEnd(',') + "); ");
    //        // Dummy
    //        qry.Append("SELECT 1;");

    //        // COD Commission           
    //        qry.Append("SELECT Cour_id, City, Commission FROM hr_codcommission WHERE YEAR=@year AND MONTH=@month and city=@city; ");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // OVERNIGHT
    //        qry.Append("SELECT hcc.cour_id, IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (17,9,40,41) GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // YELLOWBOX 1KG
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 1001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '21' GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // YELLOWBOX 2KG
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 2001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '22' GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // YELLOWBOX 5KG
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 5001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '23' GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // YELLOWBOX 10KG
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 10001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '24' GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // YELLOWBOX 25KG
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 25001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '25' GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // FLAYER
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id='20' GROUP BY hcc.cour_id, Zone,Service ;");

    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // ECONOMY + Detain25
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (2,39,43,33,42) GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // OVERLAND
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 10001, 'KG', 'ADDKG') AS Service,hcc.Overland_Zone zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (3,8,38) GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // PREPAID
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 251, '250GM', '500GM') AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local','Outstation') AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id ='26' GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // LOVELINE
    //       // qry.Append("SELECT hcc.cour_id,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id ='4' GROUP BY hcc.cour_id;");
    //        //Per Packet Query
    //        qry.Append("SELECT hcc.cour_id,hcc.Net_Amt AS amount,hcc.Insurance_Comm AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id ='4';");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToA
    //        rray()));
    //        // INTERNATIONAL / STUDENT EXPRESS
    //        //Per Packet Query
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,hcc.cn_number as cn_numbers,hcc.Net_Amt AS  amount,hcc.Insurance_Comm AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (6,7,34,47); ");
    //        qry.Append($@"SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID in (11) AND YEAR = {_year} AND MONTH = {_month}  AND `GlLocationId` IN ({locationIDs.TrimEnd(',')});");
    //        qry.Append($@"SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID in (12) AND YEAR = {_year} AND MONTH = {_month}  AND `GlLocationId` IN ({locationIDs.TrimEnd(',')});");

    //        // Mofa Office to Office
    //        qry.Append($@" SELECT hcc.cour_id,'MOFA OFFICE TO OFFICE' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
    //                        IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone
    //                        ,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com
    //                        FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date 
    //                        BETWEEN @todate AND @fromdate AND hcc.Shipment_id =27 GROUP BY hcc.cour_id, Zone ;");
    //        // Mofa Office to DoorStep
    //        qry.Append($@" SELECT hcc.cour_id,'MOFA OFFICE TO DOORSTEP' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
    //                        IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone
    //                        ,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com
    //                    FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date 
    //                        BETWEEN @todate AND @fromdate AND hcc.Shipment_id =28 GROUP BY hcc.cour_id, Zone ;");
    //        // YELLOWBOX 15KG
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = 32 GROUP BY hcc.cour_id, Zone,Service ;");

    //        //rms cod booking 
    //       // qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id,'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Net_Amt) amount, SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = 99 GROUP BY hcc.cour_id, Zone,Service; ");
    //        qry.Append($@"SELECT hcc.cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id,'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Net_Amt) amount, SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = {stationid} AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = 99 GROUP BY hcc.cour_id, Zone,Service; ");

    //        // RBI_CashExpressBooking
    //        qry.Append("SELECT hcc.cour_id,(CASE WHEN(hcc.Shipment_id IN(20, 17, 18, 19, 9, 40, 41) AND(hcc.weight / 1000) <= 2) THEN 79 WHEN(hcc.Shipment_id IN(20, 17, 18, 19, 9, 40, 41) AND(hcc.weight / 1000) > 2) THEN 80 ELSE 0 END)  AS RateID , SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (20,17,18,19,9,40,41) GROUP BY hcc.cour_id, RateID ;");
    //        //RBI CASH LEOPARDS BOX Booking Above 2 KG
    //        qry.Append("SELECT hcc.cour_id, 81  AS RateID,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (23,24,25,32) GROUP BY hcc.cour_id, RateID ;");

    //        //RBI CASH ECONOMY Booking
    //        qry.Append("SELECT hcc.cour_id, 82  AS RateID,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (2,33,39,42,43) GROUP BY hcc.cour_id, RateID ;");
    //        //RBI CASH OVERLAND Booking
    //        qry.Append("SELECT hcc.cour_id, 83  AS RateID,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (3,8,38) GROUP BY hcc.cour_id, RateID ;");


    //        Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        Ds.Tables[0].TableName = "Dom_Cr";
    //        Ds.Tables[1].TableName = "Lcl_Cr";
    //        Ds.Tables[2].TableName = "Intl_Cr";
    //        Ds.Tables[3].TableName = "Porter";
    //        Ds.Tables[4].TableName = "COD";
    //        Ds.Tables[5].TableName = "OVERNIGHT";
    //        Ds.Tables[6].TableName = "YELLOWBOX1KG";
    //        Ds.Tables[7].TableName = "YELLOWBOX2KG";
    //        Ds.Tables[8].TableName = "YELLOWBOX5KG";
    //        Ds.Tables[9].TableName = "YELLOWBOX10KG";
    //        Ds.Tables[10].TableName = "YELLOWBOX25KG";
    //        Ds.Tables[11].TableName = "FLAYER";
    //        Ds.Tables[12].TableName = "ECONOMY";
    //        Ds.Tables[13].TableName = "OVERLAND";
    //        Ds.Tables[14].TableName = "PREPAID";
    //        Ds.Tables[15].TableName = "LOVELINE";
    //        Ds.Tables[16].TableName = "INTERNATIONAL";
    //        Ds.Tables[17].TableName = "LOC_Delivery";
    //        Ds.Tables[18].TableName = "DOM_Delivery";
    //        Ds.Tables[19].TableName = "MOFA_OFFICE_TO_OFFICE";
    //        Ds.Tables[20].TableName = "MOFA_OFFICE_TO_DOORSTEP";
    //        Ds.Tables[21].TableName = "YELLOWBOX15KG";
    //        Ds.Tables[22].TableName = "rmsCodBooking";
    //        Ds.Tables[23].TableName = "RBI_CashExpressBooking";
    //        Ds.Tables[24].TableName = "RBI_Cash_LEOPARDS_BOX_Booking_Above2KG";
    //        Ds.Tables[25].TableName = "RBI_ECONOMY_BOOKING";
    //        Ds.Tables[26].TableName = "RBI_OLE_BOOKING";
    //    }
    //    qry.Clear();

    //    DataRow[] drr = null;
    //    DataRow[] emp_no = null;
    //    decimal tempIncAmt = 0;
    //    foreach (DataRow dr in dt_emproutes.Rows)
    //    {

    //            dom_credit = 0;
    //            local_credit = 0;
    //            dld = 0;
    //            domesticDelivery = 0;
    //            INTL_credit = 0;
    //            COD = 0;
    //            weight = 0;
    //            r_weight = 0;
    //            overnight = 0;
    //            YB1KG = 0;
    //            YB2KG = 0;
    //            YB5KG = 0;
    //            YB10KG = 0;
    //            YB15KG = 0;
    //            YB25KG = 0;
    //            Flayers = 0;
    //            Detain = 0;
    //            Overland = 0;
    //            Prepaid = 0;
    //            Loveline = 0;
    //            INTL_Cash = 0;
    //            MOTO = 0;
    //            MOTD = 0;
    //            rsmCod = 0;
    //            CASH_EXP_BKG_UpTo_2Kg = 0;
    //            CASH_EXP_BKG_Above_2Kg = 0;
    //            CASH_Leop_BOX_Above_2Kg = 0;
    //            CASH_Economy_Booking = 0;
    //            CASH_OLE_Booking = 0;
    //            retailDeduction = 0;
    //            InsuranceCom = 0;
    //        tempIncAmt = 0;
    //        int codetype = Convert.ToInt32(dr["CodeType"]);
    //        bool IsRbiExclude = Convert.ToBoolean(dr["RBIExclude"]);
    //        drr = Ds.Tables["Dom_Cr"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            { 
    //                dom_credit = Convert.ToDecimal(drr[0][2]);
    //            }
    //            drr = null;

    //            drr = Ds.Tables["Lcl_Cr"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //                local_credit = Convert.ToDecimal(drr[0][2]);
    //            }
    //            drr = null;

    //            drr = Ds.Tables["Intl_Cr"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {

    //                INTL_credit = Convert.ToDecimal(drr[0][2]);
    //            }
    //            //  drr = null;


    //            //if (dr["Porter"].ToString() == "Y")
    //            //{
    //            //    drr = Ds.Tables["Porter"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            //    if (drr.Count() > 0)
    //            //    {
    //            //        weight = Convert.ToInt32(drr[0][1]);
    //            //        if (weight > 3000)
    //            //        {
    //            //            r_weight = weight - 3000;
    //            //            weight = 3000;
    //            //        }
    //            //        Porter += Convert.ToDecimal(weight * 0.40);
    //            //        Porter += Convert.ToDecimal(r_weight * 0.20);
    //            //    }
    //            //    drr = null;
    //            //}
    //            drr = null;


    //            drr = Ds.Tables["LOC_Delivery"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //                dld = Convert.ToDecimal(drr[0][2]);

    //            }
    //            drr = null;

    //            drr = Ds.Tables["DOM_Delivery"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //                domesticDelivery = Convert.ToDecimal(drr[0][2]);

    //            }


    //            drr = null;
    //            drr = Ds.Tables["COD"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //                COD = Convert.ToInt32(drr[0][2]);
    //            }
    //            drr = null;



    //        if (!new List<int> { 4,10,11 }.Contains(codetype) && !IsRbiExclude)
    //        {
    //            //RBI CASh Express Booking
    //            drr = Ds.Tables["RBI_CashExpressBooking"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {



    //                foreach (DataRow drt in drr)
    //                {
    //                    switch (Convert.ToInt32(drt["RateID"]))
    //                    {
    //                        case 79:
    //                            CASH_EXP_BKG_UpTo_2Kg += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 79).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
    //                            break;

    //                        case 80:
    //                            CASH_EXP_BKG_Above_2Kg += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 80).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
    //                            break;
    //                    }

    //                }
    //            }
    //        }
    //        else 
    //        {


    //            drr = Ds.Tables["OVERNIGHT"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //                tempIncAmt = 0;
    //                foreach (DataRow drt in drr)
    //                {
    //                    if (drt["Service"].ToString() == "500GM")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_500_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_500_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_500_OTHER"])) / 100;
    //                        }
    //                    }
    //                    else if (drt["Service"].ToString() == "1KG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_KG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                    else if (drt["Service"].ToString() == "ADDKG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_AKG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_AKG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_AKG_OTHER"])) / 100;
    //                        }

    //                    }
    //                    // overnight += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (overnight+tempIncAmt) * 2 / 100;
    //                }

    //            }


    //            drr = null;
    //            drr = Ds.Tables["FLAYER"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //                tempIncAmt = 0;
    //                foreach (DataRow drt in drr)
    //                {
    //                    if (drt["Service"].ToString() == "500GM")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_500_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_500_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_500_OTHER"])) / 100;
    //                        }
    //                    }
    //                    else if (drt["Service"].ToString() == "1KG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_KG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                    else if (drt["Service"].ToString() == "ADDKG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_AKG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_AKG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_AKG_OTHER"])) / 100;
    //                        }

    //                    }
    //                    // Flayers += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (Flayers+tempIncAmt) * 2 / 100;
    //                }
    //            }


    //        }




    //        drr = null;


    //            drr = Ds.Tables["YELLOWBOX1KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //            tempIncAmt = 0;
    //            foreach (DataRow drt in drr)
    //                {
    //                    if (drt["Service"].ToString() == "KG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_1KG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_1KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_1KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                    else if (drt["Service"].ToString() == "ADDKG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A1KG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A1KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A1KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                //YB1KG += (Convert.ToDecimal(drt["Ins_Com"]));
    //                tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));

    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (YB1KG+tempIncAmt) * 2 / 100;
    //            }
    //        }
    //            drr = null;

    //            drr = Ds.Tables["YELLOWBOX2KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //            tempIncAmt = 0;
    //            foreach (DataRow drt in drr)
    //                {
    //                    if (drt["Service"].ToString() == "KG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_2KG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_2KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_2KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                    else if (drt["Service"].ToString() == "ADDKG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A2KG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A2KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A2KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                //YB2KG += (Convert.ToDecimal(drt["Ins_Com"]));
    //                tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));

    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (YB2KG+tempIncAmt) * 2 / 100;
    //            }
    //        }
    //            drr = null;

    //        if (!new List<int> { 4, 10, 11 }.Contains(codetype) && !IsRbiExclude)
    //        {
    //            // RBI RBI_Cash_LEOPARDS_BOX_Booking_Above2KG
    //            drr = Ds.Tables["RBI_Cash_LEOPARDS_BOX_Booking_Above2KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //                foreach (DataRow drt in drr)
    //                {
    //                    CASH_Leop_BOX_Above_2Kg += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 81).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
    //                }

    //            }
    //            drr = null;
    //        }
    //        else
    //        {
    //            drr = Ds.Tables["YELLOWBOX5KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //                tempIncAmt = 0;
    //                foreach (DataRow drt in drr)
    //                {
    //                    if (drt["Service"].ToString() == "KG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_5KG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_5KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_5KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                    else if (drt["Service"].ToString() == "ADDKG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A5KG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A5KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A5KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                    // YB5KG += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (YB5KG+tempIncAmt) * 2 / 100;
    //                }
    //            }
    //            drr = null;

    //            drr = Ds.Tables["YELLOWBOX10KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //                tempIncAmt = 0;
    //                foreach (DataRow drt in drr)
    //                {
    //                    if (drt["Service"].ToString() == "KG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_10KG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_10KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_10KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                    else if (drt["Service"].ToString() == "ADDKG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A10KG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A10KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A10KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                    // YB10KG += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (YB10KG+tempIncAmt) * 2 / 100;
    //                }
    //            }
    //            drr = null;

    //            drr = Ds.Tables["YELLOWBOX15KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //                tempIncAmt = 0;
    //                foreach (DataRow drt in drr)
    //                {
    //                    if (drt["Service"].ToString() == "KG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_15KG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                        YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_15KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                        YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_15KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                    else if (drt["Service"].ToString() == "ADDKG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                        YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A15KG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                        YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A15KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                        YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A15KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                    // YB15KG += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (YB15KG+tempIncAmt) * 2 / 100;
    //                }
    //            }
    //            drr = null;

    //        drr = Ds.Tables["YELLOWBOX25KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //                tempIncAmt = 0;
    //                foreach (DataRow drt in drr)
    //                {
    //                    if (drt["Service"].ToString() == "KG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_25KG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_25KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_25KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                    else if (drt["Service"].ToString() == "ADDKG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A25KG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A25KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A25KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                    // YB25KG += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (YB25KG +tempIncAmt) * 2 / 100;
    //                }
    //            }
    //            drr = null;

    //        }




    //        // RBI
    //        if (!new List<int> { 4, 10, 11 }.Contains(codetype) && !IsRbiExclude)
    //        {
    //            drr = Ds.Tables["RBI_ECONOMY_BOOKING"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //                foreach (DataRow drt in drr)
    //                {
    //                    CASH_Economy_Booking += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 82).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
    //                }
    //            }
    //        }
    //        else
    //        {
    //            drr = Ds.Tables["ECONOMY"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //                tempIncAmt = 0;
    //                foreach (DataRow drt in drr)
    //                {
    //                    if (drt["Service"].ToString() == "KG")
    //                    {
    //                        Detain += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_EC_5KG_ALL"])) / 100;
    //                    }
    //                    else if (drt["Service"].ToString() == "ADDKG")
    //                    {
    //                        Detain += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_EC_AKG_ALL"])) / 100;
    //                    }
    //                    //Detain += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (Detain+tempIncAmt) * 2 / 100;
    //                }
    //            }

    //        }

    //            drr = null;

    //        // RBI



    //        if (!new List<int> { 4, 10, 11 }.Contains(codetype) && !IsRbiExclude)
    //        {

    //            drr = Ds.Tables["RBI_OLE_BOOKING"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //                foreach (DataRow drt in drr)
    //                {
    //                    CASH_OLE_Booking += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 83).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
    //                }
    //            }

    //        }
    //        else
    //        {
    //            drr = Ds.Tables["OVERLAND"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //                tempIncAmt = 0;
    //                foreach (DataRow drt in drr)
    //                {
    //                    if (drt["Service"].ToString() == "KG")
    //                    {
    //                        Overland += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_OL_ZONEA"])) / 100;

    //                    }
    //                    else if (drt["Service"].ToString() == "ADDKG")
    //                    {
    //                        Overland += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_OL_ZONEA"])) / 100;

    //                    }
    //                    //Overland += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (Overland +tempIncAmt) * 2 / 100;
    //                }
    //            }
    //        }

    //            drr = null;





    //        drr = Ds.Tables["PREPAID"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //            tempIncAmt = 0;
    //            foreach (DataRow drt in drr)
    //                {
    //                    if (drt["Service"].ToString() == "250GM")
    //                    {
    //                        if (drt["zone"].ToString() == "Outstation")
    //                        {
    //                            Prepaid += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_PP_250_OTHER"])) / 100;
    //                        }
    //                    }
    //                    else if (drt["Service"].ToString() == "500GM")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            Prepaid += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_PP_500_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Outstation")
    //                        {
    //                            Prepaid += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_PP_500_OTHER"])) / 100;
    //                        }
    //                    }
    //                // Prepaid += (Convert.ToDecimal(drt["Ins_Com"]));
    //                tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (Prepaid+tempIncAmt) * 2 / 100;
    //            }
    //        }
    //            drr = null;


    //            //drr = null;
    //            //CZ_LL_ALL_FIX, CZ_INT_ALL_FIX
    //            drr = Ds.Tables["LOVELINE"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //            tempIncAmt = 0;
    //            foreach (DataRow drt in drr)
    //                {
    //                    if (((Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL"])) / 100) > Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL_FIX"]))
    //                    Loveline += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL"])) / 100;
    //                    Loveline += Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL_FIX"]);
    //                // Loveline += (Convert.ToDecimal(drt["Ins_Com"]));
    //                tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));

    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (Loveline+tempIncAmt) * 2 / 100;
    //            }
    //        }
    //            drr = null;

    //            drr = Ds.Tables["INTERNATIONAL"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //            if (drr.Count() > 0)
    //            {
    //            tempIncAmt = 0;
    //            foreach (DataRow drt in drr)
    //                {
    //                    if (((Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL"])) / 100) > Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL_FIX"]))
    //                        INTL_Cash += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL"])) / 100;
    //                    INTL_Cash += Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL_FIX"]);
    //                //  INTL_Cash += (Convert.ToDecimal(drt["Ins_Com"]));
    //                tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (INTL_Cash+tempIncAmt) * 2 / 100;
    //            }
    //        }
    //        drr = Ds.Tables["MOFA_OFFICE_TO_OFFICE"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //        if (drr.Count() > 0)
    //        {
    //            tempIncAmt = 0;
    //            foreach (DataRow drt in drr)
    //            {
    //                MOTO += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["MofaOTO"])) / 100;
    //                // MOTO += (Convert.ToDecimal(drt["Ins_Com"]));
    //                tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (MOTO+tempIncAmt) * 2 / 100;
    //            }
    //        }
    //        drr = Ds.Tables["MOFA_OFFICE_TO_DOORSTEP"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //        if (drr.Count() > 0)
    //        {
    //            tempIncAmt = 0;
    //            foreach (DataRow drt in drr)
    //            {
    //                MOTD += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["MofaOTD"])) / 100;
    //                //MOTD += (Convert.ToDecimal(drt["Ins_Com"]));
    //                tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (MOTD+tempIncAmt) * 2 / 100;
    //            }
    //        }

    //        drr = null;

    //        drr = Ds.Tables["rmsCodBooking"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //        if (drr.Count() > 0)
    //        {
    //            tempIncAmt = 0;
    //            foreach (DataRow drt in drr)
    //            {

    //                rsmCod += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["Rms_Cod_Booking"])) / 100;
    //                tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (rsmCod+tempIncAmt) * 2 / 100;
    //            }
    //        }


    //        /* drr = null;
    //         if (dr["Porter"].ToString() == "Y" && stationid == "00592")
    //         {
    //             if ((dom_credit + local_credit + dld + pmcl + INTL_credit + Porter + COD + overnight + YB1KG + YB2KG + YB5KG + YB10KG + YB25KG + Flayers + Detain + Overland + Prepaid + Loveline + INTL_Cash) < 5000)
    //             {
    //                 Porter = 5000 - dom_credit + local_credit + dld + pmcl + INTL_credit + COD + overnight + YB1KG + YB2KG + YB5KG + YB10KG + YB25KG + Flayers + Detain + Overland + Prepaid + Loveline + INTL_Cash;
    //             }
    //         }*/
    //        emp_no = null;

    //            // if (dom_credit > 0 || local_credit > 0 || dld > 0 || pmcl > 0 || INTL_Cash > 0 || Porter > 0 || COD > 0)
    //            //if(dom_credit > 0 || local_credit > 0 || dld > 0 || pmcl > 0 || INTL_credit > 0 || Porter > 0 || COD > 0 || weight > 0 || r_weight > 0 || overnight > 0 || YB1KG > 0 || YB2KG > 0 || YB5KG > 0 || YB10KG > 0 || YB25KG > 0 || Flayers > 0 || Detain > 0 || Overland > 0 || Prepaid > 0 || Loveline > 0 || INTL_Cash > 0 )

    //            DataRow row = Data.NewRow();
    //            //  emp_no = dt_emproutes.Select("RouteCode ='" + dr["cour_id"] + "'");

    //            row["Year"] = ddlYear.SelectedValue;
    //            row["Month"] = ddlMonth.SelectedValue;
    //            row["citycode"] = dropDownCity.SelectedValue;
    //            row["Cour_id"] = dr["RouteCode"].ToString();
    //            row["emp_no"] = dr["Emp_No"].ToString();
    //            row["DOM_CREDIT"] = dom_credit;
    //            row["LOCAL_CREDIT"] = local_credit;
    //            row["LOCAL_DLD"] = dld;
    //            row["INTL_CREDIT"] = INTL_credit;
    //            row["DomesticDelivery"] = domesticDelivery;
    //            row["COD"] = COD;
    //            row["OVERNIGHT"] = overnight;
    //            row["YB1KG"] = YB1KG;
    //            row["YB2KG"] = YB2KG;
    //            row["YB5KG"] = YB5KG;
    //            row["YB10KG"] = YB10KG;
    //            row["YB15KG"] = YB15KG;
    //            row["YB25KG"] = YB25KG;
    //            row["FLAYER"] = Flayers;
    //            row["DETAIN"] = Detain;
    //            row["OVERLAND"] = Overland;
    //            row["PREPAID"] = Prepaid;
    //            row["LOVELINE"] = Loveline;
    //            row["INTL_CASH"] = INTL_Cash;
    //            row["MOFA_OTO"] = MOTO;
    //            row["MOFA_OTD"] = MOTD;
    //            row["Rms_Cod_Booking"] = rsmCod;
    //            row["CASH_EXP_BKG_UpTo_2Kg"] =CASH_EXP_BKG_UpTo_2Kg;
    //            row["CASH_EXP_BKG_Above_2Kg"] = CASH_EXP_BKG_Above_2Kg;
    //            row["CASH_Leop_BOX_Above_2Kg"] = CASH_Leop_BOX_Above_2Kg;
    //            row["CASH_Economy_Booking"] = CASH_Economy_Booking;
    //            row["CASH_OLE_Booking"] = CASH_OLE_Booking;
    //            row["Insurance_Com"] = InsuranceCom;
    //           row["Retail_Deduction"] = 0; //retailDeduction;




    //        /*   decimal sum = 0;
    //       // sum with linq
    //       sum = (dom_credit + local_credit + dld + INTL_credit + domesticDelivery + COD + overnight + YB1KG + YB2KG + YB5KG + YB10KG + YB15KG + YB25KG + Flayers
    //              + Detain + Overland + Prepaid + Loveline + INTL_Cash + MOTO + MOTD + rsmCod + CASH_EXP_BKG_UpTo_2Kg + CASH_EXP_BKG_Above_2Kg + CASH_Leop_BOX_Above_2Kg +
    //              CASH_Economy_Booking + CASH_OLE_Booking);

    //       decimal deduction = codetype == 4 ? Math.Round(sum * 2 / 100, 2) : 0; */


    //        row["CreatedBy"] = StateHelper.userid;
    //        row["CreatedDate"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    //        Data.Rows.Add(row);






    //    }


    //    return Data;
    //}

    // private async Task<bool> ProcessOLERecords(DataTable dtCash)
    //{

    //     using (var con = DAL.GetConnection())
    //     {
    //         var trans = await con.BeginTransactionAsync();
    //         try
    //         {



    //             var objOLE_Dispatch_Proper = await con.QueryAsync<OLECommission>(@"SELECT `GlLocationId`,SUM(`OleCommission`) AS OleCommission FROM `hr_olecommissionprocess` WHERE YEAR = @year AND MONTH = @month AND RateId = 2 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
    //                      WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
    //                      WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city))) GROUP BY `GlLocationId`;", new { @year = _year, @month = _month, @city = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue);



    //             // OLE_Transit_Dispatch
    //             var objOLE_Transit_Dispatch = await con.QueryAsync<OLECommission>(@"SELECT `GlLocationId`,SUM(`OleCommission`) AS OleCommission FROM `hr_olecommissionprocess` WHERE YEAR = @year AND MONTH = @month AND RateId = 3 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
    //                      WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
    //                      WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city))) GROUP BY `GlLocationId`;", new { @year = _year, @month = _month, @city = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue);



    //             // OLE_Delivery_OPS
    //             var objOLE_Delivery_OPS = await con.QueryAsync<OLECommission>(@"SELECT `GlLocationId`,SUM(`OleCommission`) AS OleCommission FROM `hr_olecommissionprocess` WHERE YEAR = @year AND MONTH = @month AND RateId = 4 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
    //                      WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
    //                      WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city))) GROUP BY `GlLocationId`;", new { @year = _year, @month = _month, @city = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue);



    //             // OLE_Credit_Booking
    //            var OLE_Credit_Booking = await con.QueryAsync<OLECommission>(@"SELECT RateID, `CourierID` ,rt.`Emp_No` ,`GlLocationId`,OleCommission FROM `hr_olecommissionprocess` cp
    //                       INNER JOIN `hr_employeeroutecode` rt ON rt.`RouteCode`= cp.`CourierID` AND ToDate IS NULL AND cp.`GlLocationId` = rt.`LocationId`
    //                     WHERE  ifnull(rt.CodeType,0)  IN (9) AND YEAR = @year AND MONTH = @month AND RateId = 1 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
    //                      WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
    //                      WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city)));", new { @year = _year, @month = _month, @city = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue);


    //             // OLE_Delivery
    //             var OLE_Delivery = await con.QueryAsync<OLECommission>(@"SELECT RateID, `CourierID` ,rt.`Emp_No` ,`GlLocationId`,OleCommission FROM `hr_olecommissionprocess` cp
    //                       INNER JOIN `hr_employeeroutecode` rt ON rt.`RouteCode`= cp.`CourierID` AND ToDate IS NULL AND cp.`GlLocationId` = rt.`LocationId`
    //                     WHERE ifnull(rt.CodeType,0) NOT IN (3,10,11) AND YEAR = @year AND MONTH = @month AND RateId = 5 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
    //                      WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
    //                      WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city)));", new { @year = _year, @month = _month, @city = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue);




    //             var CorporateRBI = await con.QueryAsync<OLECommission>(@"SELECT DISTINCT RateID, `CourierID` ,rt.`Emp_No` ,`GlLocationId`,OleCommission FROM `hr_olecommissionprocess` cp
    //                       INNER JOIN `hr_employeeroutecode` rt ON rt.`RouteCode`= cp.`CourierID` AND ToDate IS NULL AND cp.`GlLocationId` = rt.`LocationId`
    //                     WHERE  ifnull(rt.CodeType,0) NOT IN (3,10,11) AND YEAR = @year AND MONTH = @month AND RateId IN (8,84,85,86,87,88,89,90,91,92,93,94,95) AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
    //                      WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
    //                      WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city)));", new { @year = _year, @month = _month, @city = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue);




    //             int days = DateTime.DaysInMonth(_year, _month);



    //             var rs = await con.QueryAsync<OLEEmpList>($@"SELECT NULL AS Cour_id, NULL AS CodeType , el.Emp_no,l.`LocationId`
    //                                                         ,((@days-att.`Sundays`+ att.`adjustmentAbsent`) - att.`Absents`) AS WD
    //                                                         ,el.`IsEligible` ,CommissionId FROM `hr_empcommissioneligibility` el
    //                                                         INNER JOIN lcs_hr.`hr_employeelocationdetails` l ON el.`Emp_no` = l.`Emp_No` AND l.`ToDate` IS NULL 
    //                                                         INNER JOIN `hr_employeeattendanceprocess` att ON att.`emp_no` = el.`Emp_no` AND  YEAR = @year AND MONTH = @month
    //                                                         WHERE `CommissionId` IN (2,3,4) AND `IsEligible` = TRUE AND l.`LocationId` IN ({locationIDs.TrimEnd(',')}) 
    //                                                         UNION ALL
    //                                                         SELECT 
    //                                                         rt.`RouteCode` AS Cour_id,
    //                                                         ifnull(rt.CodeType,1) AS CodeType ,
    //                                                         e.EMP_NO,
    //                                                         L.LocationId,
    //                                                         ((@days-att.`Sundays` + att.`adjustmentAbsent`) - att.`Absents`) AS WD,
    //                                                         IF(d.`Courier_Dept` = 'Y',cast_to_bit(1),cast_to_bit(0)) AS `IsEligible`, 0 AS `CommissionId`
    //                                                         FROM lcs_hr.hr_employeepersonaldetail e
    //                                                         INNER JOIN lcs_hr.`hr_employeelocationdetails` l ON e.EMP_NO = l.`Emp_No` AND l.`ToDate` IS NULL 
    //                                                         INNER JOIN `hr_employeedepartmentdetails` dp ON dp.`Emp_No` = e.EMP_NO AND dp.ToDate IS NULL
    //                                                         INNER JOIN `hr_subdepartment` d ON d.`SDID` = dp.`DeptCode` 
    //                                                         LEFT OUTER JOIN `hr_employeeroutecode` rt ON rt.`Emp_No`= e.`Emp_no` AND rt.ToDate IS NULL AND l.`LocationId` = rt.`LocationId`
    //                                                         LEFT JOIN `hr_employeeattendanceprocess` att ON att.`emp_no` = e.EMP_NO AND  YEAR = @year AND MONTH = @month
    //                                                         WHERE IFNULL(rt.CodeType,0) NOT IN (3,10,11) AND e.left_date IS NULL AND l.`LocationId` IN ({locationIDs.TrimEnd(',')}) ", new { @year = _year, @month = _month, @loc = locationIDs.TrimEnd(','), @days = days }, commandTimeout: int.MaxValue);




    //             var allemps = rs.ToList();

    //             foreach (var item in OLE_Credit_Booking)
    //             {
    //                 allemps.Add(new OLEEmpList
    //                 {
    //                     Emp_no = item.Emp_No,
    //                     Cour_id = item.CourierID,

    //                     OLE_Credit_Booking = item.oleCommission
    //                 });
    //             }

    //             foreach (var item in OLE_Delivery)
    //             {
    //                 allemps.Add(new OLEEmpList
    //                 {
    //                     Emp_no = item.Emp_No,
    //                     Cour_id = item.CourierID,
    //                     OLE_Delivery = item.oleCommission,


    //                 });
    //             }


    //             var CommID2To4Emp = new List<OLEEmpList>(); //allemps.Where(x => x.CommissionId == 2 || x.CommissionId == 3 || x.CommissionId == 4).ToList();

    //             foreach (var item in objOLE_Dispatch_Proper)
    //             {
    //                 var emps = allemps.Where(x => x.LocationId == item.GlLocationId && x.CommissionId == 2).ToList();
    //                 if (emps.Count > 0)
    //                 {
    //                     if (emps.Sum(x => x.WD) > 0)
    //                     {
    //                         var comm = item.oleCommission / emps.Sum(x => x.WD);
    //                         emps.ForEach(x =>
    //                         {
    //                             x.OLEDispatchProperAmount = x.WD * comm;
    //                         });
    //                     }

    //                     //CommID2To4Emp.AddRange(emps);
    //                 }

    //             }
    //             foreach (var item in objOLE_Transit_Dispatch)
    //             {
    //                 var emps = allemps.Where(x => x.LocationId == item.GlLocationId && x.CommissionId == 3).ToList();
    //                 if (emps.Count > 0)
    //                 {
    //                     if (emps.Sum(x => x.WD) > 0)
    //                     {
    //                         var comm = item.oleCommission / emps.Sum(x => x.WD);
    //                         emps.ForEach(x =>
    //                         {
    //                             x.OLETransitDispatchAmount = x.WD * comm;
    //                         });
    //                     }
    //                     //CommID2To4Emp.AddRange(emps);
    //                 }

    //             }
    //             foreach (var item in objOLE_Delivery_OPS)
    //             {
    //                 var emps = allemps.Where(x => x.LocationId == item.GlLocationId && x.CommissionId == 4).ToList();
    //                 if (emps.Count > 0)
    //                 {
    //                     if (emps.Sum(x => x.WD) > 0)
    //                     {
    //                         var comm = item.oleCommission / emps.Sum(x => x.WD);
    //                         emps.ForEach(x =>
    //                         {
    //                             x.OLEDeliveryOPSAmount = x.WD * comm;
    //                         });
    //                     }
    //                     //CommID2To4Emp.AddRange(emps);
    //                 }

    //             }

    //             foreach (var item in CorporateRBI)
    //             {
    //                 allemps.Add(new OLEEmpList
    //                 {
    //                     Emp_no = item.Emp_No,
    //                     Cour_id = item.CourierID,
    //                     CEB_Upto_2KG = item.RateID == 75 ? item.oleCommission : 0,
    //                     CEB_Above_2KG = item.RateID == 76 ? item.oleCommission : 0,
    //                     ECON_Credit_Booking = item.RateID == 77 ? item.oleCommission : 0,
    //                     OLE_CORP_Booking = item.RateID == 78 ? item.oleCommission : 0,
    //                     INTL_CREDIT = item.RateID == 8 ? item.oleCommission : 0,

    //                     CEB_Upto_2KG_Exis = item.RateID == 84 ? item.oleCommission : 0,
    //                     CEB_Upto_2KG_New = item.RateID == 85 ? item.oleCommission : 0,
    //                     CEB_Above_2Kg_Exis = item.RateID == 86 ? item.oleCommission : 0,
    //                     CEB_Above_2Kg_New = item.RateID == 87 ? item.oleCommission : 0,

    //                     ECON_Credit_Booking_Exis = item.RateID == 88 ? item.oleCommission : 0,
    //                     ECON_Credit_Booking_New = item.RateID == 89 ? item.oleCommission : 0,

    //                     OLE_CORP_Booking_Exis = item.RateID == 90 ? item.oleCommission : 0,
    //                     OLE_CORP_Booking_New = item.RateID == 91 ? item.oleCommission : 0,

    //                     Project_Local_Exis = item.RateID == 92 ? item.oleCommission : 0,
    //                     Project_Local_New = item.RateID == 93 ? item.oleCommission : 0,
    //                     Project_Domestic_Exis = item.RateID == 94 ? item.oleCommission : 0,
    //                     Project_Domestic_New = item.RateID == 95 ? item.oleCommission : 0,

    //                 });
    //             }

    //             List<OLEEmpList> tempList = new List<OLEEmpList>();


    //             foreach (var item in allemps.GroupBy(x => new { x.Emp_no, x.Cour_id }))
    //             {
    //                 var obj = new OLEEmpList();
    //                 obj.Emp_no = item.Key.Emp_no;

    //                 obj.OLEDispatchProperAmount = item.Sum(x => x.OLEDispatchProperAmount);
    //                 obj.OLETransitDispatchAmount = item.Sum(x => x.OLETransitDispatchAmount);
    //                 obj.OLEDeliveryOPSAmount = item.Sum(x => x.OLEDeliveryOPSAmount);
    //                 obj.OLE_Delivery = item.Sum(x => x.OLE_Delivery);
    //                 obj.OLE_Credit_Booking = item.Sum(x => x.OLE_Credit_Booking);

    //                 obj.CEB_Upto_2KG = item.Sum(x => x.CEB_Upto_2KG);
    //                 obj.CEB_Above_2KG = item.Sum(x => x.CEB_Above_2KG);
    //                 obj.ECON_Credit_Booking = item.Sum(x => x.ECON_Credit_Booking);
    //                 obj.OLE_CORP_Booking = item.Sum(x => x.OLE_CORP_Booking);

    //                 obj.CEB_Upto_2KG_Exis = item.Sum(x => x.CEB_Upto_2KG_Exis);
    //                 obj.CEB_Upto_2KG_New = item.Sum(x => x.CEB_Upto_2KG_New);
    //                 obj.CEB_Above_2Kg_Exis = item.Sum(x => x.CEB_Above_2Kg_Exis);
    //                 obj.CEB_Above_2Kg_New = item.Sum(x => x.CEB_Above_2Kg_New);
    //                 obj.ECON_Credit_Booking_Exis = item.Sum(x => x.ECON_Credit_Booking_Exis);
    //                 obj.ECON_Credit_Booking_New = item.Sum(x => x.ECON_Credit_Booking_New);
    //                 obj.OLE_CORP_Booking_Exis = item.Sum(x => x.OLE_CORP_Booking_Exis);
    //                 obj.OLE_CORP_Booking_New = item.Sum(x => x.OLE_CORP_Booking_New);
    //                 obj.Project_Local_Exis = item.Sum(x => x.Project_Local_Exis);
    //                 obj.Project_Local_New = item.Sum(x => x.Project_Local_New);
    //                 obj.Project_Domestic_Exis = item.Sum(x => x.Project_Domestic_Exis);
    //                 obj.Project_Domestic_New = item.Sum(x => x.Project_Domestic_New);

    //                 obj.Cour_id = item.Key.Cour_id;
    //                // obj.CodeType = item.Key.CodeType;
    //                 obj.IsEligible = item.FirstOrDefault().IsEligible;
    //                 obj.WD = item.FirstOrDefault().WD;
    //                 obj.CodeType = item.First().CodeType;
    //                 tempList.Add(obj);
    //             }

    //             allemps = tempList;



    //             foreach (var item in dtCash.AsEnumerable())
    //             {

    //                 var empNo = item.Field<string>("emp_no");
    //                 var courID = item.Field<string>("Cour_id");
    //                 if (courID=="30073")
    //                 {
    //                     string abc = empNo;
    //                 }


    //                 var emps = allemps.Where(x => x.Emp_no == empNo);

    //                 if (emps.Any())
    //                 {
    //                     foreach (var emp in emps)
    //                     {
    //                         if (emp.Cour_id == courID)
    //                         {
    //                             emp.Cour_id = item.Field<string>("Cour_id");
    //                             emp.DOM_CREDIT = item.Field<decimal>("DOM_CREDIT");
    //                             emp.LOCAL_CREDIT = item.Field<decimal>("LOCAL_CREDIT");
    //                             emp.LOCAL_DLD = item.Field<decimal>("LOCAL_DLD");
    //                             emp.INTL_CREDIT = item.Field<decimal>("INTL_CREDIT");
    //                             emp.DomesticDlivery = item.Field<decimal>("DomesticDelivery");
    //                             emp.COD = item.Field<decimal>("COD");
    //                             emp.OVERNIGHT = item.Field<decimal>("OVERNIGHT");
    //                             emp.YB1KG = item.Field<decimal>("YB1KG");
    //                             emp.YB2KG = item.Field<decimal>("YB2KG");
    //                             emp.YB5KG = item.Field<decimal>("YB5KG");
    //                             emp.YB10KG = item.Field<decimal>("YB10KG");
    //                             emp.YB15KG = item.Field<decimal>("YB15KG");
    //                             emp.YB25KG = item.Field<decimal>("YB25KG");
    //                             emp.FLAYER = item.Field<decimal>("FLAYER");
    //                             emp.DETAIN = item.Field<decimal>("DETAIN");
    //                             emp.OVERLAND = item.Field<decimal>("OVERLAND");
    //                             emp.PREPAID = item.Field<decimal>("PREPAID");
    //                             emp.LOVELINE = item.Field<decimal>("LOVELINE");
    //                             emp.INTL_CASH = item.Field<decimal>("INTL_CASH");
    //                             emp.MOFA_OTO = item.Field<decimal>("MOFA_OTO");
    //                             emp.MOFA_OTD = item.Field<decimal>("MOFA_OTD");
    //                             emp.RMS_COD = item.Field<decimal>("Rms_Cod_Booking");
    //                             emp.CASH_EXP_BKG_UpTo_2Kg = item.Field<decimal>("CASH_EXP_BKG_UpTo_2Kg");
    //                             emp.CASH_EXP_BKG_Above_2Kg = item.Field<decimal>("CASH_EXP_BKG_Above_2Kg");
    //                             emp.CASH_Leop_BOX_Above_2Kg = item.Field<decimal>("CASH_Leop_BOX_Above_2Kg");
    //                             emp.CASH_Economy_Booking = item.Field<decimal>("CASH_Economy_Booking");
    //                             emp.CASH_OLE_Booking = item.Field<decimal>("CASH_OLE_Booking");
    //                             emp.RetailDeduction = item.Field<decimal>("Retail_Deduction");
    //                             emp.Insurance_Com = item.Field<decimal>("Insurance_Com");
    //                         }
    //                     }
    //                 }
    //                 else
    //                 {
    //                     var upemp = new OLEEmpList();
    //                     upemp.Emp_no = empNo.ToString();
    //                     upemp.Cour_id = courID.ToString();
    //                     upemp.DOM_CREDIT = item.Field<decimal>("DOM_CREDIT");
    //                     upemp.LOCAL_CREDIT = item.Field<decimal>("LOCAL_CREDIT");
    //                     upemp.LOCAL_DLD = item.Field<decimal>("LOCAL_DLD");
    //                     upemp.INTL_CREDIT = item.Field<decimal>("INTL_CREDIT");
    //                     upemp.DomesticDlivery = item.Field<decimal>("DomesticDelivery");
    //                     upemp.COD = item.Field<decimal>("COD");
    //                     upemp.OVERNIGHT = item.Field<decimal>("OVERNIGHT");
    //                     upemp.YB1KG = item.Field<decimal>("YB1KG");
    //                     upemp.YB2KG = item.Field<decimal>("YB2KG");
    //                     upemp.YB5KG = item.Field<decimal>("YB5KG");
    //                     upemp.YB10KG = item.Field<decimal>("YB10KG");
    //                     upemp.YB15KG = item.Field<decimal>("YB15KG");
    //                     upemp.YB25KG = item.Field<decimal>("YB25KG");
    //                     upemp.FLAYER = item.Field<decimal>("FLAYER");
    //                     upemp.DETAIN = item.Field<decimal>("DETAIN");
    //                     upemp.OVERLAND = item.Field<decimal>("OVERLAND");
    //                     upemp.PREPAID = item.Field<decimal>("PREPAID");
    //                     upemp.LOVELINE = item.Field<decimal>("LOVELINE");
    //                     upemp.INTL_CASH = item.Field<decimal>("INTL_CASH");
    //                     upemp.MOFA_OTO = item.Field<decimal>("MOFA_OTO");
    //                     upemp.MOFA_OTD = item.Field<decimal>("MOFA_OTD");
    //                     upemp.RMS_COD = item.Field<decimal>("Rms_Cod_Booking");
    //                     upemp.CASH_EXP_BKG_UpTo_2Kg = item.Field<decimal>("CASH_EXP_BKG_UpTo_2Kg");
    //                     upemp.CASH_EXP_BKG_Above_2Kg = item.Field<decimal>("CASH_EXP_BKG_Above_2Kg");
    //                     upemp.CASH_Leop_BOX_Above_2Kg = item.Field<decimal>("CASH_Leop_BOX_Above_2Kg");
    //                     upemp.CASH_Economy_Booking = item.Field<decimal>("CASH_Economy_Booking");
    //                     upemp.CASH_OLE_Booking = item.Field<decimal>("CASH_OLE_Booking");
    //                     upemp.RetailDeduction = item.Field<decimal>("Retail_Deduction");
    //                     upemp.Insurance_Com = item.Field<decimal>("Insurance_Com");
    //                     allemps.Add(upemp);
    //                 }
    //             }

    //             string query = string.Empty;

    //             //old Columns
    //             //allemps.ForEach(w => { if (w.DOM_CREDIT + w.LOCAL_CREDIT + w.OLE_Credit_Booking > w.CEB_Upto_2KG + w.CEB_Above_2KG + w.OLE_CORP_Booking + w.ECON_Credit_Booking) { w.CEB_Upto_2KG = w.CEB_Above_2KG = w.ECON_Credit_Booking = w.OLE_CORP_Booking = 0; } else { w.DOM_CREDIT = w.LOCAL_CREDIT = w.OLE_Credit_Booking = 0; } });

    //             // Comment by Hammad for show all the values
    //             //allemps.ForEach(w => { 
    //             //    if (w.DOM_CREDIT + w.LOCAL_CREDIT + w.OLE_Credit_Booking > w.CEB_Upto_2KG + w.CEB_Above_2KG + w.OLE_CORP_Booking + w.ECON_Credit_Booking + w.CEB_Upto_2KG_Exis + w.CEB_Upto_2KG_New + w.CEB_Above_2Kg_Exis + + w.CEB_Above_2Kg_New + w.ECON_Credit_Booking_Exis + w.ECON_Credit_Booking_New + w.OLE_CORP_Booking_Exis + w.OLE_CORP_Booking_New + w.Project_Local_Exis + w.Project_Local_New + w.Project_Domestic_Exis + w.Project_Domestic_New)
    //             //    { w.CEB_Upto_2KG = w.CEB_Above_2KG = w.ECON_Credit_Booking = w.OLE_CORP_Booking = w.CEB_Upto_2KG_Exis = w.CEB_Upto_2KG_New = w.CEB_Above_2Kg_Exis = w.CEB_Above_2Kg_New = w.ECON_Credit_Booking_Exis = w.ECON_Credit_Booking_New  = w.OLE_CORP_Booking_Exis = w.OLE_CORP_Booking_New = w.Project_Local_Exis = w.Project_Local_New = w.Project_Domestic_Exis = w.Project_Domestic_New = 0; } 
    //             //    else { w.DOM_CREDIT = w.LOCAL_CREDIT = w.OLE_Credit_Booking = 0; } });


    //             query = string.Format(@"

    //                          INSERT INTO hr_commissionprocess
    //                         (Year,Month,citycode,Cour_id,emp_no,DOM_CREDIT,LOCAL_CREDIT,LOCAL_DLD,DomesticDelivery,INTL_CREDIT,
    //                          `OLE_Dispatch_Proper`,`OLE_Transit_Dispatch`,`OLE_Delivery_OPS`,OLE_Credit_Booking,OLE_Delivery, COD,OVERNIGHT,YB1KG,YB2KG,YB5KG,YB10KG,YB15KG,YB25KG,FLAYER,
    //                           DETAIN,OVERLAND,PREPAID,LOVELINE,INTL_CASH,MOFA_OTO,MOFA_OTD,Rms_Cod_Booking,CEB_UpTo_2Kg,CEB_Above_2Kg,Cor_Economy_Booking,Cor_Ole_Booking, CEB_Upto_2KG_Exis,CEB_Upto_2KG_New,CEB_Above_2Kg_Exis,CEB_Above_2Kg_New,ECON_Credit_Booking_Exis,ECON_Credit_Booking_New,OLE_CORP_Booking_Exis ,OLE_CORP_Booking_New ,Project_Local_Exis ,Project_Local_New ,Project_Domestic_Exis,Project_Domestic_New,  
    //                          CASH_EXP_BKG_UpTo_2Kg,CASH_EXP_BKG_Above_2Kg,CASH_Leop_BOX_Above_2Kg,CASH_Economy_Booking,CASH_OLE_Booking,Insurance_Com,Retail_Deduction,`CreatedBy`,CreatedDate)  
    //                         VALUES
    //                           (
    //                             @Year,@Month,@citycode,@Cour_id,@emp_no,@DOM_CREDIT,@LOCAL_CREDIT,@LOCAL_DLD,@DomesticDelivery,@INTL_CREDIT,
    //                             @oleDispatchProper, @oleDispatchTransit,  @oleDeliveryOPS,@oleCreditBooking,@oleDelivery,@COD,@OVERNIGHT,@YB1KG,@YB2KG,@YB5KG,@YB10KG,@YB15KG,@YB25KG,@FLAYER
    //                            ,@DETAIN,@OVERLAND,@PREPAID,@LOVELINE,@INTL_CASH,@mOTO,@mOTD,@rmsCOD, @CEB_Upto_2KG, @CEB_Above_2KG, @ECON_Credit_Booking,@OLE_CORP_Booking, @CEB_Upto_2KG_Exis, @CEB_Upto_2KG_New,@CEB_Above_2Kg_Exis,@CEB_Above_2Kg_New, @ECON_Credit_Booking_Exis,@ECON_Credit_Booking_New,@OLE_CORP_Booking_Exis ,@OLE_CORP_Booking_New ,@Project_Local_Exis ,@Project_Local_New , @Project_Domestic_Exis ,@Project_Domestic_New 
    //                            ,@CASH_EB_Upto_2KG,@CASH_EB_Above_2KG, @CASH_LEOP_BOX,@CASH_Economy_BKG,@CASH_OLE_BKG,@Insurance_Com,@Retail_Deduction,@createdBy,@CreatedDate);");

    //             //             query = string.Format(@"

    //             //                          INSERT INTO hr_commissionprocess
    //             //                         (Year,Month,citycode,Cour_id,emp_no,LOCAL_DLD,DomesticDelivery,INTL_CREDIT,
    //             //                          `OLE_Dispatch_Proper`,`OLE_Transit_Dispatch`,`OLE_Delivery_OPS`,OLE_Delivery, COD,OVERNIGHT,YB1KG,YB2KG,YB5KG,YB10KG,YB15KG,YB25KG,FLAYER,
    //             //                           DETAIN,OVERLAND,PREPAID,LOVELINE,INTL_CASH,MOFA_OTO,MOFA_OTD,Rms_Cod_Booking,CEB_UpTo_2Kg,CEB_Above_2Kg,Cor_Economy_Booking,Cor_Ole_Booking,
    //             //                          CASH_EXP_BKG_UpTo_2Kg,CASH_EXP_BKG_Above_2Kg,CASH_Leop_BOX_Above_2Kg,CASH_Economy_Booking,CASH_OLE_Booking,Insurance_Com,Retail_Deduction,`CreatedBy`,CreatedDate)  
    //             //                         VALUES
    //             //                           (
    //             //                             @Year,@Month,@citycode,@Cour_id,@emp_no,@LOCAL_DLD,@DomesticDelivery,@INTL_CREDIT,
    //             //                             @oleDispatchProper, @oleDispatchTransit,  @oleDeliveryOPS,@oleDelivery,@COD,@OVERNIGHT,@YB1KG,@YB2KG,@YB5KG,@YB10KG,@YB15KG,@YB25KG,@FLAYER
    //             //                            ,@DETAIN,@OVERLAND,@PREPAID,@LOVELINE,@INTL_CASH,@mOTO,@mOTD,@rmsCOD, @CEB_Upto_2KG, @CEB_Above_2KG, @ECON_Credit_Booking,@OLE_CORP_Booking 
    //             //                            ,@CASH_EB_Upto_2KG,@CASH_EB_Above_2KG, @CASH_LEOP_BOX,@CASH_Economy_BKG,@CASH_OLE_BKG,@Insurance_Com,@Retail_Deduction,@createdBy,@CreatedDate);"

    //             //);



    //             // DOM_CREDIT,LOCAL_CREDIT,OLE_Credit_Booking

    //             await con.ExecuteAsync(query, allemps.Select(x => new
    //             {

    //                 @year = _year,
    //                 @month = _month,
    //                 @cityCode = dropDownCity.SelectedValue.ToString(),
    //                 @Cour_id = x.Cour_id,
    //                 @emp_no = x.Emp_no,
    //                 @DOM_CREDIT = x.DOM_CREDIT,
    //                 @LOCAL_CREDIT = x.LOCAL_CREDIT,
    //                 @LOCAL_DLD = x.LOCAL_DLD,
    //                 @DomesticDelivery = x.DomesticDlivery,
    //                 @INTL_CREDIT = x.INTL_CREDIT,
    //                 @oleDispatchProper = x.OLEDispatchProperAmount,
    //                 @oleDispatchTransit = x.OLETransitDispatchAmount,
    //                 @oleDeliveryOPS = x.OLEDeliveryOPSAmount,
    //                 @oleCreditBooking = x.OLE_Credit_Booking,
    //                 @oleDelivery = x.OLE_Delivery,
    //                 @COD = x.COD,
    //                 @OVERNIGHT = x.OVERNIGHT,
    //                 @YB1KG = x.YB1KG,
    //                 @YB2KG = x.YB2KG,
    //                 @YB5KG = x.YB5KG,
    //                 @YB10KG = x.YB10KG,
    //                 @YB15KG = x.YB15KG,
    //                 @YB25KG = x.YB25KG,
    //                 @FLAYER = x.FLAYER,
    //                 @DETAIN = x.DETAIN,
    //                 @OVERLAND = x.OVERLAND,
    //                 @PREPAID = x.PREPAID,
    //                 @LOVELINE = x.LOVELINE,
    //                 @INTL_CASH = x.INTL_CASH,
    //                 @mOTO = x.MOFA_OTO,
    //                 @mOTD = x.MOFA_OTD,
    //                 @rmsCOD = x.RMS_COD,

    //                 @CEB_Upto_2KG = x.CEB_Upto_2KG,
    //                 @CEB_Above_2KG = x.CEB_Above_2KG,
    //                 @ECON_Credit_Booking = x.ECON_Credit_Booking,
    //                 @OLE_CORP_Booking = x.OLE_CORP_Booking,

    //                 @CEB_Upto_2KG_Exis = x.CEB_Upto_2KG_Exis,
    //                 @CEB_Upto_2KG_New = x.CEB_Upto_2KG_New,
    //                 @CEB_Above_2Kg_Exis = x.CEB_Above_2Kg_Exis,
    //                 @CEB_Above_2Kg_New = x.CEB_Above_2Kg_New,
    //                 @ECON_Credit_Booking_Exis = x.ECON_Credit_Booking_Exis,
    //                 @ECON_Credit_Booking_New = x.ECON_Credit_Booking_New,
    //                 @OLE_CORP_Booking_Exis = x.OLE_CORP_Booking_Exis,
    //                 @OLE_CORP_Booking_New = x.OLE_CORP_Booking_New,
    //                 @Project_Local_Exis = x.Project_Local_Exis,
    //                 @Project_Local_New = x.Project_Local_New,
    //                 @Project_Domestic_Exis = x.Project_Domestic_Exis,
    //                 @Project_Domestic_New = x.Project_Domestic_New,

    //                 @CASH_EB_Upto_2KG = x.CASH_EXP_BKG_UpTo_2Kg,
    //                 @CASH_EB_Above_2KG = x.CASH_EXP_BKG_Above_2Kg,
    //                 @CASH_LEOP_BOX = x.CASH_Leop_BOX_Above_2Kg,
    //                 @CASH_Economy_BKG = x.CASH_Economy_Booking,
    //                 @CASH_OLE_BKG = x.CASH_OLE_Booking,
    //                 @Insurance_Com=x.Insurance_Com,
    //                 @Retail_Deduction = x.RetailDeduction, /*x.CodeType == 4 ? ((x.DOM_CREDIT + x.LOCAL_CREDIT + x.LOCAL_DLD + x.DomesticDlivery + x.INTL_CREDIT + x.OLEDispatchProperAmount + x.OLETransitDispatchAmount
    //                 + x.OLEDeliveryOPSAmount + x.OLE_Credit_Booking + x.OLE_Delivery + x.COD + x.OVERNIGHT + x.YB1KG + x.YB2KG + x.YB5KG + x.YB10KG + x.YB15KG + x.YB25KG + x.FLAYER
    //                 + x.DETAIN + x.OVERLAND + x.PREPAID + x.LOVELINE + x.INTL_CASH + x.MOFA_OTD + x.MOFA_OTO + x.RMS_COD + x.CEB_Upto_2KG + x.CEB_Above_2KG + x.ECON_Credit_Booking + x.OLE_CORP_Booking
    //                 + x.CASH_EXP_BKG_Above_2Kg + x.CASH_EXP_BKG_UpTo_2Kg + x.CASH_Leop_BOX_Above_2Kg + x.CASH_Economy_Booking + x.CASH_OLE_Booking) * 2 / 100) : 0,
    //                 */
    //                 @createdBy = StateHelper.userid,
    //                 @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),

    //             }), transaction: trans) ;


    //             var comadj = new List<EmpCommAdjDtl>();

    //             foreach (var item in allemps.GroupBy(x => x.Emp_no))
    //             {
    //                 var obj = new EmpCommAdjDtl();


    //                //var PerShipment   = new List<decimal> {
    //                //             item.Sum(x => x.DOM_CREDIT),
    //                //             item.Sum(x => x.LOCAL_CREDIT),
    //                //             item.Sum(x => x.OLE_Credit_Booking),

    //                //         }.Sum();

    //                // var RBI   = new List<decimal> {
    //                //             item.Sum(x => x.CEB_Upto_2KG),
    //                //             item.Sum(x => x.CEB_Above_2KG),
    //                //             item.Sum(x => x.ECON_Credit_Booking),
    //                //             item.Sum(x => x.OLE_CORP_Booking),

    //                //         }.Sum();



    //                 var total = new List<decimal> {
    //                             item.Sum(x => x.DOM_CREDIT),
    //                             item.Sum(x => x.LOCAL_CREDIT),
    //                             item.Sum(x => x.OLE_Credit_Booking),
    //                             item.Sum(x => x.LOCAL_DLD),
    //                             item.Sum(x => x.INTL_CREDIT),
    //                             item.Sum(x => x.DomesticDlivery),
    //                             item.Sum(x => x.COD),
    //                             item.Sum(x => x.OVERNIGHT),
    //                             item.Sum(x => x.YB1KG),
    //                             item.Sum(x => x.YB2KG),
    //                             item.Sum(x => x.YB5KG),
    //                             item.Sum(x => x.YB10KG),
    //                             item.Sum(x => x.YB15KG),
    //                             item.Sum(x => x.YB25KG),
    //                             item.Sum(x => x.FLAYER),
    //                             item.Sum(x => x.DETAIN),
    //                             item.Sum(x => x.OVERLAND),
    //                             item.Sum(x => x.PREPAID),
    //                             item.Sum(x => x.LOVELINE),
    //                             item.Sum(x => x.INTL_CASH),
    //                             item.Sum(x => x.OLEDeliveryOPSAmount),
    //                             item.Sum(x => x.OLEDispatchProperAmount),
    //                             item.Sum(x => x.OLETransitDispatchAmount),
    //                             item.Sum(x => x.OLE_Delivery),
    //                             item.Sum(x => x.MOFA_OTO),
    //                             item.Sum(x => x.MOFA_OTD),
    //                             item.Sum(x => x.RMS_COD),

    //                             item.Sum(x => x.CEB_Upto_2KG),
    //                             item.Sum(x => x.CEB_Above_2KG),
    //                             item.Sum(x => x.ECON_Credit_Booking),
    //                             item.Sum(x => x.OLE_CORP_Booking),

    //                             item.Sum(x => x.CEB_Upto_2KG_Exis),
    //                             item.Sum(x => x.CEB_Upto_2KG_New),
    //                             item.Sum(x => x.CEB_Above_2Kg_Exis),
    //                             item.Sum(x => x.CEB_Above_2Kg_New),
    //                             item.Sum(x => x.ECON_Credit_Booking_Exis),
    //                             item.Sum(x => x.ECON_Credit_Booking_New ),
    //                             item.Sum(x => x.OLE_CORP_Booking_Exis ),
    //                             item.Sum(x => x.OLE_CORP_Booking_New ),
    //                             item.Sum(x => x.Project_Local_Exis ),
    //                             item.Sum(x => x.Project_Local_New ),
    //                             item.Sum(x => x.Project_Domestic_Exis ),
    //                             item.Sum(x => x.Project_Domestic_New ),

    //                             item.Sum(x => x.CASH_EXP_BKG_UpTo_2Kg),
    //                             item.Sum(x => x.CASH_EXP_BKG_Above_2Kg),
    //                             item.Sum(x => x.CASH_Leop_BOX_Above_2Kg),
    //                             item.Sum(x => x.CASH_Economy_Booking),
    //                             item.Sum(x => x.CASH_OLE_Booking),

    //                         }.Sum();

    //                 // total = total + ( RBI > PerShipment ? RBI : PerShipment );

    //                 // comment below code

    //                 if (total > 0 && total < 1500 && item.FirstOrDefault().IsEligible)
    //                 {
    //                     int workingDAys = item.FirstOrDefault().WD;
    //                     if (workingDAys > 0)
    //                     {
    //                         decimal famount = Convert.ToDecimal(1500) / System.Convert.ToDecimal(25) * item.FirstOrDefault().WD;
    //                         famount = famount > 1500 ? 1500 : famount;
    //                         if (famount > total)
    //                         {

    //                             decimal adjustmentAmount = famount - total;
    //                             var obj1 = new EmpCommAdjDtl();
    //                             obj1.Emp_No = item.Key;
    //                             obj1.Amount = adjustmentAmount;
    //                             obj1.Year = _year;
    //                             obj1.Month = _month;
    //                             obj1.CreatedBy = StateHelper.userid;
    //                             obj1.City_Code = dropDownCity.SelectedValue.ToString();
    //                             comadj.Add(obj1);
    //                         }
    //                     }

    //                 }
    //             }


    //             query = @"DELETE FROM `lcs_hr`.`hr_empcommadjdtl` WHERE `Year` = @year AND `Month` = @month AND `City_Code` = @city;";
    //             await con.ExecuteAsync(query, new { @year = _year, @month = _month, @city = dropDownCity.SelectedValue.ToString() }, transaction: trans);

    //             query = @"INSERT INTO `lcs_hr`.`hr_empcommadjdtl` (
    //                       `Year`,
    //                       `Month`,
    //                       `Emp_No`,
    //                       `Amount`,
    //                       `CreatedBy`,
    //                       `City_Code`
    //                     )
    //                     VALUES
    //                       (
    //                         @Year,
    //                         @Month,
    //                         @Emp_No,
    //                         @Amount,
    //                         @CreatedBy,
    //                         @City_Code
    //                       );";
    //             await con.ExecuteAsync(query, comadj, transaction: trans);

    //             trans.Commit();
    //             await con.CloseAsync();

    //         }
    //         catch (Exception ex)
    //         {
    //             trans.Rollback();
    //             con.CloseAsync().Wait();
    //             throw ex;
    //         }
    //     }



    //     return true;

    // }

    private DataTable ProcessRecords()
    {
        DataSet Ds = new DataSet();
        DataTable Data = new DataTable();
        double weight = 0;
        double r_weight = 0;
        decimal dom_credit = 0;
        decimal local_credit = 0;
        decimal INTL_credit = 0;
        decimal dld = 0;
        decimal domesticDelivery = 0;
        decimal Porter = 0; // Porter Commission
        int COD = 0;
        decimal overnight = 0;
        decimal YB1KG = 0;
        decimal YB2KG = 0;
        decimal YB5KG = 0;
        decimal YB10KG = 0;
        decimal YB15KG = 0;
        decimal YB25KG = 0;
        decimal Flayers = 0;
        decimal Detain = 0;
        decimal Overland = 0;
        decimal Prepaid = 0;
        decimal Loveline = 0;
        decimal INTL_Cash = 0;
        decimal MOTO = 0;
        decimal MOTD = 0;
        decimal rsmCod = 0;
        decimal CASH_EXP_BKG_UpTo_2Kg = 0;
        decimal CASH_EXP_BKG_Above_2Kg = 0;
        decimal CASH_Leop_BOX_Above_2Kg = 0;
        decimal CASH_Economy_Booking = 0;
        decimal CASH_OLE_Booking = 0;
        decimal retailDeduction = 0;
        decimal Insurance_Com = 0;
        decimal Credit_Debit_Card = 0;
        //decimal TGW_Speedaf = 0;
        decimal ECommerce_Zero_COD = 0;
        // decimal Gerry_AEG = 0;
        decimal Passport = 0;
        decimal CNIC_Card = 0;
        decimal Return_E_Com = 0;
        decimal Pickup_Leopard = 0;
        decimal COD_Bonus = 0;
        decimal COD_Deduction = 0;


        decimal AllInOne = 0;
        decimal DocumnetCare = 0;
        decimal MTD = 0;
        decimal VAS = 0;
        decimal IntlDox = 0;
        decimal IntlEconomy = 0;
        decimal IntlParcel = 0;
        decimal ONUpto1kg = 0;
        decimal ONAbove1kg = 0;
        decimal ONUpto1kgRetailCOD = 0;
        decimal ONAbove1kgRetailCOD = 0;
        decimal EconomyRetail = 0;
        decimal YB1KGRetail = 0;
        decimal YB2KGRetail = 0;
        decimal YB5KGRetail = 0;
        decimal YB10KGRetail = 0;
        decimal YB15KGRetail = 0;
        decimal YB25KGRetail = 0;
        decimal MyCollect = 0;
        decimal Attestation = 0;


        StringBuilder qry = new StringBuilder();
        List<MySqlParameter> _params = new List<MySqlParameter>()
            {
                new MySqlParameter("@todate",todate),
                new MySqlParameter("@fromdate",fromdate),
                new MySqlParameter("@stationid",stationid),
                new MySqlParameter("@Overnight_Zone",overnight_zone),
                new MySqlParameter("@Overland_Zone",overland_zone),
                new MySqlParameter("@month",_month),
                new MySqlParameter("@year",_year),
                new MySqlParameter("@city",dropDownCity.SelectedValue)
            };

        using (var con = DAL.GetConnection())
        {
            Data = LCS.GetDataTableSchema(con, "hr_commissionprocess").Tables[0];

        }
        MySqlCommand cmd = new MySqlCommand();
        /* using (var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LHR_Billing"].ConnectionString))
         {



             cmd.Connection = con;
             cmd.CommandText = qry.ToString();
             cmd.CommandTimeout = 600000;
             cmd.Parameters.AddRange(_params.ToArray());
             MySqlDataAdapter da = new MySqlDataAdapter(cmd);
             da.Fill(Ds);


             // Ds = DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray());
         }
         qry.Clear();*/


        using (var con = DAL.GetConnection())
        {
            //Domestic Credit
            qry.Append("SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID = 6 AND YEAR = " + _year + " AND MONTH = " + _month + " AND  `GlLocationId` IN (" + locationIDs.TrimEnd(',') + "); ");
            // Local Credit
            qry.Append("SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID = 7 AND YEAR = " + _year + " AND MONTH = " + _month + " AND  `GlLocationId` IN (" + locationIDs.TrimEnd(',') + "); ");
            // International
            qry.Append("SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID = 8 AND YEAR = " + _year + " AND MONTH = " + _month + " AND  `GlLocationId` IN (" + locationIDs.TrimEnd(',') + "); ");
            // Dummy
            qry.Append("SELECT 1;");

            // COD Commission           
            qry.Append("SELECT Cour_id AS cour_id, City, Commission FROM hr_codcommission WHERE YEAR=@year AND MONTH=@month and city=@city; ");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));

            //  OVERNIGHT upto 1kg DOX
            qry.Append("SELECT hcc.cour_id, IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Gross_Amount) AS amount,SUM(hcc.InsuranceCommission) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (17,9,40,41) GROUP BY hcc.cour_id, Zone,Service ;");

            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // YELLOWBOX 1KG
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 1001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,  SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com FROM hr_cash_consignments hcc  WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN ('21','65','68','71') AND hcc.Billing_Type = 'Cash' GROUP BY hcc.cour_id, Zone,Service; ");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // YELLOWBOX 2KG
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 2001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,   SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN ('22','66','69','72') AND hcc.Billing_Type = 'Cash' GROUP BY hcc.cour_id, Zone,Service; ");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // YELLOWBOX 5KG
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 5001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,    SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate    AND hcc.Shipment_id IN ('23','52','67','70','73') AND hcc.Billing_Type = 'Cash' GROUP BY hcc.cour_id, Zone,Service; ");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // YELLOWBOX 10KG
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 10001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,    SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '24' AND hcc.Billing_Type = 'Cash' GROUP BY hcc.cour_id, Zone,Service; ");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // YELLOWBOX 25KG
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 25001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,    SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate  AND hcc.Shipment_id IN ('25','53')  AND hcc.Billing_Type = 'Cash' GROUP BY hcc.cour_id, Zone,Service; ");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));

            // FLAYER NEW
            qry.Append(" SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount, SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN ('10', '20', '61') AND hcc.vendor_id = 0  GROUP BY hcc.cour_id, Zone, Service ; ");

            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // ECONOMY + Detain25 Cash
            qry.Append($@"
                SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,
                IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,    
                 SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com 
                 FROM hr_cash_consignments hcc
                  WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate   
                AND hcc.Shipment_id IN (2,33,42,55,56,57,58,59,60) 
                AND hcc.Billing_Type = 'Cash'
                GROUP BY hcc.cour_id, Zone,Service;");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // OVERLAND
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 10001, 'KG', 'ADDKG') AS Service,hcc.Overland_Zone zone,SUM(hcc.Gross_Amount) AS amount, SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN(3, 8) GROUP BY hcc.cour_id, Zone, Service ; ");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // PREPAID
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 251, '250GM', '500GM') AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local','Outstation') AS Zone,SUM(hcc.Gross_Amount) AS amount, SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '26' GROUP BY hcc.cour_id, Zone, Service ; ");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // LOVELINE
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,SUM(hcc.Gross_Amount) amount, SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '4' GROUP BY hcc.cour_id; ");

            // Comment by Hammad
            //Per Packet Query
            //qry.Append("SELECT hcc.cour_id,hcc.Net_Amt AS amount,hcc.Insurance_Comm AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id ='4';");


            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // INTERNATIONAL / STUDENT EXPRESS
            //Per Packet Query
            qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,hcc.cn_number as cn_numbers,hcc.Gross_Amount AS  amount,hcc.InsuranceCommission AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (6,7,34,47); ");

            qry.Append($@"SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID in (11) AND YEAR = {_year} AND MONTH = {_month}  AND `GlLocationId` IN ({locationIDs.TrimEnd(',')});");
            qry.Append($@"SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID in (12) AND YEAR = {_year} AND MONTH = {_month}  AND `GlLocationId` IN ({locationIDs.TrimEnd(',')});");

            // Mofa Office to Office
            qry.Append($@" SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'MOFA OFFICE TO OFFICE' AS Service,IF(hcc.Station_id = hcc.dest_City_id,
                'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,
                SUM(hcc.Gross_Amount) AS amount,SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com 
                FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                AND hcc.Shipment_id = 27 AND hcc.vendor_id = 0 GROUP BY hcc.cour_id, Zone ;");
            // Mofa Office to DoorStep
            qry.Append($@" SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'MOFA OFFICE TO DOORSTEP' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                            IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone
                            ,SUM(hcc.Gross_Amount) AS amount,SUM(hcc.InsuranceCommission) AS Ins_Com, 
                            SUM(hcc.BaseCommission) AS Base_Com
                        FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date 
                            BETWEEN @todate AND @fromdate AND hcc.Shipment_id =28 AND hcc.vendor_id = 0 GROUP BY hcc.cour_id, Zone ;");
            // YELLOWBOX 15KG
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
                  SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
                FROM hr_cash_consignments hcc
                WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate
                  AND hcc.Shipment_id = 32 AND hcc.Billing_Type = 'Cash'
                GROUP BY hcc.cour_id, Zone,Service; ");

            //rms cod booking 
            qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id,'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) amount, SUM(hcc.InsuranceCommission) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = 99 GROUP BY hcc.cour_id, Zone,Service; ");

            //RBI_CashExpressBooking
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,(CASE WHEN(hcc.Shipment_id IN(20, 17, 18, 19, 9, 40, 41) AND(hcc.weight / 1000) <= 2) THEN 79 
                        WHEN(hcc.Shipment_id IN(20, 17, 18, 19, 9, 40, 41) AND(hcc.weight / 1000) > 2) THEN 80 ELSE 0 END)  AS RateID,
                         SUM(hcc.Gross_Amount) amount, SUM(hcc.InsuranceCommission) AS Ins_Com
                         FROM hr_cash_consignments hcc
             WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate
               AND hcc.Shipment_id IN(20,17,18,19,9,40,41) 
            GROUP BY hcc.cour_id, RateID; ");

            //RBI CASH LEOPARDS BOX Booking Above 2 KG
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id, 81  AS RateID,SUM(hcc.Gross_Amount) AS amount , 
            SUM(hcc.InsuranceCommission) AS Ins_Com
               FROM hr_cash_consignments hcc 
               WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
               AND hcc.Shipment_id IN (23,24,25,32)
                GROUP BY hcc.cour_id, RateID ;");

            //RBI CASH ECONOMY Booking
            qry.Append($@" SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id, 82  AS RateID,SUM(hcc.Gross_Amount) As amount ,
            SUM(hcc.InsuranceCommission) AS Ins_Com
             FROM hr_cash_consignments hcc 
             WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
             AND hcc.Shipment_id IN (2,33,39,42,43) 
             GROUP BY hcc.cour_id, RateID ;");

            //RBI CASH OVERLAND Booking
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id, 83  AS RateID,SUM(hcc.Gross_Amount) AS amount,
                SUM(hcc.InsuranceCommission) AS Ins_Com               
                    FROM hr_cash_consignments hcc 
                 WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                 AND hcc.Shipment_id IN (3,8,38) 
                 GROUP BY hcc.cour_id, RateID ;");

            // ADD by Hammad
            // All in One
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'ALL IN ONE' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
            IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone
            ,SUM(hcc.Gross_Amount) AS amount,SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
            FROM hr_cash_consignments hcc 
            WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
            AND hcc.Shipment_id = 48 GROUP BY hcc.cour_id, Zone ;");

            // ADD by Hammad
            // DOCUMENT CARE
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'DOCUMENT CARE' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
            IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone
            ,SUM(hcc.Gross_Amount) AS amount,SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
            FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date 
            BETWEEN @todate AND @fromdate AND hcc.Shipment_id =49 GROUP BY hcc.cour_id, Zone ;");

            // ADD by Hammad
            // MTD 
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'MTD' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
            IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone
            ,SUM(hcc.Gross_Amount) AS amount,SUM(hcc.MTDCommission) AS MTD_Com 
            FROM hr_cash_consignments hcc 
            WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
            -- AND hcc.Shipment_id IN (1,9,17, 2,42,33,3,8, 10,20,48,49,21,22,23,24,32,25,7,34,27,28,999,4,6,47,65,68,71,66,69,72,67,70,73) 
            GROUP BY hcc.cour_id, Zone ;");


            // ADD by Hammad
            // Insurance 
            //qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'Insurance' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
            //    IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone
            //    ,SUM(hcc.Gross_Amount) AS amount,SUM(hcc.InsuranceCommission) AS Ins_Com
            //    FROM hr_cash_consignments hcc 
            //    WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
            //    AND hcc.Shipment_id IN (1,9,17, 2,42,33,3,8, 10,20,48,49,21,22,23,24,32,25,7,34,27,28,999, 4,6,47) GROUP BY hcc.cour_id, Zone;");

            // ADD by Hammad
            // VAS 
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'VAS' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone
                ,SUM(hcc.Gross_Amount) AS amount,SUM(hcc.VASCommission) AS Vas_Com 
                FROM hr_cash_consignments hcc 
                WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                -- AND hcc.Shipment_id IN (1,9,17, 2,42,33,3,8, 10,20,48,49,21,22,23,24,32,25,7,34,27,28,999, 4,6,47,65,68,71,66,69,72,67,70,73)
                GROUP BY hcc.cour_id, Zone;");


            // INTERNATIONAL DOX / STUDENT EXPRESS 
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,
                    IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,
                     hcc.cn_number AS cn_numbers, hcc.Gross_Amount AS  amount, 
                     SUM(hcc.InsuranceCommission) AS Ins_Com,
                      SUM(hcc.BaseCommission) AS Base_Com 
                     FROM hr_cash_consignments hcc
                      WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                    AND hcc.Shipment_id IN(7,31,34,62) GROUP BY hcc.cour_id; ");

            // ADD by Hammad
            // INTERNATIONAL ECONOMY
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,
                IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,
                 hcc.cn_number AS cn_numbers, hcc.Gross_Amount AS  amount, 
                 SUM(hcc.InsuranceCommission) AS Ins_Com,
                  SUM(hcc.BaseCommission) AS Base_Com 
                 FROM hr_cash_consignments hcc
                  WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                AND hcc.Shipment_id IN(47)
                GROUP BY hcc.cour_id; ");

            // ADD by Hammad
            // INTERNATIONAL PARCEL
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,
                IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,
                 hcc.cn_number AS cn_numbers, hcc.Gross_Amount AS  amount, 
                 SUM(hcc.InsuranceCommission) AS Ins_Com,
                  SUM(hcc.BaseCommission) AS Base_Com 
                 FROM hr_cash_consignments hcc
                  WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                AND hcc.Shipment_id IN(6,30,63,64)
                GROUP BY hcc.cour_id;");


            //  OVERNIGHT upto 1kg DOX 
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id, IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500
             AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local',
              IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
               SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com 
               FROM hr_cash_consignments hcc 
               WHERE  hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
              AND hcc.Shipment_id IN(1, 9, 17)
            AND hcc.weight_type = 'Dox'
            AND hcc.Billing_Type = 'Cash'
            GROUP BY hcc.cour_id, Zone, Service ;");

            // ADD by Hammad
            // OVERNIGHT Above 1kg
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id, IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500
                 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local',
                  IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
                   SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com 
                   FROM hr_cash_consignments hcc 
                   WHERE  hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                  AND hcc.Shipment_id IN(1, 9, 17)
                AND hcc.weight_type = 'Non Dox'
                AND hcc.Billing_Type = 'Cash'
                GROUP BY hcc.cour_id, Zone, Service ;");


            // ADD by Hammad
            // OVERNIGHT upto 1kg DOX Retail COD

            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id, IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500
                 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local',
                  IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
                   SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com 
                   FROM hr_cash_consignments hcc 
                   WHERE  hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                  AND hcc.Shipment_id IN(1, 9, 17)
                AND hcc.weight_type = 'Dox'
                AND hcc.Billing_Type = 'Retail COD'
                GROUP BY hcc.cour_id, Zone, Service ; ");


            // ADD by Hammad
            // OVERNIGHT Above 1kg Retail COD

            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id, IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500
             AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local',
              IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
               SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com 
               FROM hr_cash_consignments hcc 
               WHERE  hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
              AND hcc.Shipment_id IN(1, 9, 17)
            AND hcc.weight_type = 'Non Dox'
            AND hcc.Billing_Type = 'Retail COD'
            GROUP BY hcc.cour_id, Zone, Service ; ");

            // ADD by Hammad
            // ECONOMY + Detain25 Retail COD
            qry.Append($@"
                SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,
                IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,    
                 SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com 
                 FROM hr_cash_consignments hcc
                  WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate   
                AND hcc.Shipment_id  IN (2,33,42,55,56,57,58,59,60) 
                AND hcc.Billing_Type = 'Retail COD'
                GROUP BY hcc.cour_id, Zone,Service;");

            // ADD by Hammad
            // YELLOWBOX 1kg Retail COD
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
                  SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
                FROM hr_cash_consignments hcc
                WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate
                  AND hcc.Shipment_id = 21 AND hcc.Billing_Type = 'Retail COD'
                GROUP BY hcc.cour_id, Zone,Service; ");

            // ADD by Hammad
            // YELLOWBOX 2kg Retail COD
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
                  SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
                FROM hr_cash_consignments hcc
                WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate
                  AND hcc.Shipment_id = 22 AND hcc.Billing_Type = 'Retail COD'
                GROUP BY hcc.cour_id, Zone,Service; ");

            // ADD by Hammad
            // YELLOWBOX 5kg Retail COD
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
                  SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
                FROM hr_cash_consignments hcc
                WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate
                  AND hcc.Shipment_id IN ('23','52') AND  hcc.Billing_Type = 'Retail COD'
                GROUP BY hcc.cour_id, Zone,Service; ");

            // ADD by Hammad
            // YELLOWBOX 10kg Retail COD
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
                  SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
                FROM hr_cash_consignments hcc
                WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate
                  AND hcc.Shipment_id = 24 AND hcc.Billing_Type = 'Retail COD'
                GROUP BY hcc.cour_id, Zone,Service; ");

            // ADD by Hammad
            // YELLOWBOX 15kg Retail COD
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
                  SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
                FROM hr_cash_consignments hcc
                WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate
                  AND hcc.Shipment_id = 32 AND  hcc.Billing_Type = 'Retail COD'
                GROUP BY hcc.cour_id, Zone,Service; ");

            // ADD by Hammad
            // YELLOWBOX 25kg Retail COD
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
                  SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
                FROM hr_cash_consignments hcc
                WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate
                  AND hcc.Shipment_id IN ('25','53') AND hcc.Billing_Type = 'Retail COD'
                GROUP BY hcc.cour_id, Zone,Service; ");

            // ADD by Hammad
            // My Collect

            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id,'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) amount, 
                SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
                FROM hr_cash_consignments hcc 
                WHERE hcc.Station_id = {stationid} AND hcc.billing_date BETWEEN @todate AND @fromdate 
                AND hcc.Shipment_id = 999 
                GROUP BY hcc.cour_id, Zone,Service;");

            // ADD by Hammad
            //Attestation
            qry.Append($@" SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'ATTESTATION' AS Service,IF(hcc.Station_id = hcc.dest_City_id,
                'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,
                SUM(hcc.Gross_Amount) AS amount,SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com 
                FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                AND hcc.vendor_id <> 0  GROUP BY hcc.cour_id, Zone ;");

            //FOR Insurance Cash

            qry.Append($@" SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'Insurance' AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local',
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone
                 , SUM(hcc.Gross_Amount) AS amount, SUM(hcc.InsuranceCommission) AS Ins_Com
                 FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid
                 AND hcc.billing_date BETWEEN @todate AND @fromdate 
                 GROUP BY hcc.cour_id, Zone;");


            //FOR Credit_Debit_Card VAS_Delivery

            qry.Append($@"SELECT 
                  LPAD(hcc.cour_id, 5, '0') AS cour_id,
                  hcc.Shipment_type AS Service,
                  hcc.IncentiveRate AS Rate,
                  COUNT(hcc.cour_id) AS Total_Entries,      
                  SUM(hcc.Final_Incentive) AS Base_Com
                FROM hr_vas_incentive_detail hcc
                WHERE hcc.Station_id =  {stationid} 
                  AND hcc.Delivery_Date BETWEEN  @todate AND @fromdate 
                        -- AND hcc.Category = 'Credit / Debit Card'
                        AND hcc.RateID = 97
                       -- AND hcc.IncentivePayable = 'YES'
                GROUP BY hcc.cour_id, Service, Rate;");


            //FOR ECommerce_Zero_COD VAS_Delivery

            qry.Append($@" SELECT 
                  LPAD(hcc.cour_id, 5, '0') AS cour_id,
                  hcc.Shipment_type AS Service,
                  hcc.IncentiveRate AS Rate,
                  COUNT(hcc.cour_id) AS Total_Entries,      
                  SUM(hcc.Final_Incentive) AS Base_Com
                FROM hr_vas_incentive_detail hcc
                WHERE hcc.Station_id =  {stationid} 
                  AND hcc.Delivery_Date BETWEEN  @todate AND @fromdate 
                  -- AND hcc.Category = 'ECommerce_Zero_COD'
                        AND hcc.RateID = 98
                 --   AND hcc.IncentivePayable = 'YES'
                GROUP BY hcc.cour_id, Service, Rate; ");

            //FOR Passport VAS_Delivery

            qry.Append($@"SELECT 
                  LPAD(hcc.cour_id, 5, '0') AS cour_id,
                  hcc.Shipment_type AS Service,
                  hcc.IncentiveRate AS Rate,
                  COUNT(hcc.cour_id) AS Total_Entries,       
                  SUM(hcc.Final_Incentive) AS Base_Com
                FROM hr_vas_incentive_detail hcc
                WHERE hcc.Station_id =  {stationid} 
                  AND hcc.Delivery_Date BETWEEN  @todate AND @fromdate 
                -- AND hcc.Category = 'Passport'
                    AND hcc.RateID = 96
               --   AND hcc.IncentivePayable = 'YES'
                GROUP BY hcc.cour_id, Service, Rate; ");

            //FOR CNIC Card VAS_Delivery

            qry.Append($@"SELECT 
                  LPAD(hcc.cour_id, 5, '0') AS cour_id,
                  hcc.Shipment_type AS Service,
                  hcc.IncentiveRate AS Rate,
                  COUNT(hcc.cour_id) AS Total_Entries,       
                  SUM(hcc.Final_Incentive) AS Base_Com
                FROM hr_vas_incentive_detail hcc
                WHERE hcc.Station_id =  {stationid} 
                  AND hcc.Delivery_Date BETWEEN  @todate AND @fromdate 
                -- AND hcc.Category = 'CNIC_Card'
                    AND hcc.RateID = 99
                --  AND hcc.IncentivePayable = 'YES'
                GROUP BY hcc.cour_id, Service, Rate; ");

            // Return COD
            qry.Append($@"SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_codreturncommissionprocess` WHERE  RateID IN (100,101,102,103) AND YEAR = {_year} AND MONTH = {_month}  AND `GlLocationId` IN ({locationIDs.TrimEnd(',')}); ");

            // Pickup_Leopard
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'Pickup_Leopard' AS Service,
                  SUM(hcc.Pickup_Leopard) AS Base_Com
                 FROM lcs_hr.asif_data_sept_oct hcc WHERE hcc.origin_city_id = @stationid
                 AND hcc.RC_date BETWEEN @todate AND @fromdate 
                 GROUP BY hcc.cour_id;");


            // COD_Bonus
            qry.Append($@"SELECT  a.Cour_id AS cour_id,'COD_Bonus' AS Service,a.CODBonus AS Base_Com FROM hr_codcommission a WHERE a.year = @year AND a.month = @month and city=@city;");

            // COD_Deduction
            qry.Append($@"SELECT  a.Cour_id AS cour_id,'COD_Deduction' AS Service,a.CODDeduction AS Base_Com FROM hr_codcommission a WHERE a.year = @year AND a.month = @month and city=@city ;");




            Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            Ds.Tables[0].TableName = "Dom_Cr";
            Ds.Tables[1].TableName = "Lcl_Cr";
            Ds.Tables[2].TableName = "Intl_Cr";
            Ds.Tables[3].TableName = "Porter";
            Ds.Tables[4].TableName = "COD";
            Ds.Tables[5].TableName = "OVERNIGHT";
            Ds.Tables[6].TableName = "YELLOWBOX1KG";
            Ds.Tables[7].TableName = "YELLOWBOX2KG";
            Ds.Tables[8].TableName = "YELLOWBOX5KG";
            Ds.Tables[9].TableName = "YELLOWBOX10KG";
            Ds.Tables[10].TableName = "YELLOWBOX25KG";
            Ds.Tables[11].TableName = "FLAYER";
            Ds.Tables[12].TableName = "ECONOMY";
            Ds.Tables[13].TableName = "OVERLAND";
            Ds.Tables[14].TableName = "PREPAID";
            Ds.Tables[15].TableName = "LOVELINE";
            Ds.Tables[16].TableName = "INTERNATIONAL";
            Ds.Tables[17].TableName = "LOC_Delivery";
            Ds.Tables[18].TableName = "DOM_Delivery";
            Ds.Tables[19].TableName = "MOFA_OFFICE_TO_OFFICE";
            Ds.Tables[20].TableName = "MOFA_OFFICE_TO_DOORSTEP";
            Ds.Tables[21].TableName = "YELLOWBOX15KG";
            Ds.Tables[22].TableName = "rmsCodBooking";
            Ds.Tables[23].TableName = "RBI_CashExpressBooking";
            Ds.Tables[24].TableName = "RBI_Cash_LEOPARDS_BOX_Booking_Above2KG";
            Ds.Tables[25].TableName = "RBI_ECONOMY_BOOKING";
            Ds.Tables[26].TableName = "RBI_OLE_BOOKING";
            Ds.Tables[27].TableName = "AllInOne";
            Ds.Tables[28].TableName = "DocumnetCare";
            Ds.Tables[29].TableName = "MTD";
            Ds.Tables[30].TableName = "VAS";
            Ds.Tables[31].TableName = "IntlDox";
            Ds.Tables[32].TableName = "IntlEconomy";
            Ds.Tables[33].TableName = "IntlParcel";
            Ds.Tables[34].TableName = "ONUpto1kg";
            Ds.Tables[35].TableName = "ONAbove1kg";
            Ds.Tables[36].TableName = "ONUpto1kgRetailCOD";
            Ds.Tables[37].TableName = "ONAbove1kgRetailCOD";
            Ds.Tables[38].TableName = "EconomyRetail";
            Ds.Tables[39].TableName = "YB1KGRetail";
            Ds.Tables[40].TableName = "YB2KGRetail";
            Ds.Tables[41].TableName = "YB5KGRetail";
            Ds.Tables[42].TableName = "YB10KGRetail";
            Ds.Tables[43].TableName = "YB15KGRetail";
            Ds.Tables[44].TableName = "YB25KGRetail";
            Ds.Tables[45].TableName = "MyCollect";
            Ds.Tables[46].TableName = "Attestation";
            Ds.Tables[47].TableName = "Insurance_Com";
            Ds.Tables[48].TableName = "Credit_Debit_Card";
            Ds.Tables[49].TableName = "ECommerce_Zero_COD";
            Ds.Tables[50].TableName = "Passport";
            Ds.Tables[51].TableName = "CNIC_Card";
            Ds.Tables[52].TableName = "Return_E_Com";
            Ds.Tables[53].TableName = "Pickup_Leopard";
            Ds.Tables[54].TableName = "COD_Bonus";
            Ds.Tables[55].TableName = "COD_Deduction";

        }


        qry.Clear();

        DataRow[] drr = null;
        DataRow[] emp_no = null;
        decimal tempIncAmt = 0;
        foreach (DataRow dr in dt_emproutes.Rows)
        {

            dom_credit = 0;
            local_credit = 0;
            dld = 0;
            domesticDelivery = 0;
            INTL_credit = 0;
            COD = 0;
            weight = 0;
            r_weight = 0;
            overnight = 0;
            YB1KG = 0;
            YB2KG = 0;
            YB5KG = 0;
            YB10KG = 0;
            YB15KG = 0;
            YB25KG = 0;
            Flayers = 0;
            Detain = 0;
            Overland = 0;
            Prepaid = 0;
            Loveline = 0;
            INTL_Cash = 0;
            MOTO = 0;
            MOTD = 0;
            rsmCod = 0;
            CASH_EXP_BKG_UpTo_2Kg = 0;
            CASH_EXP_BKG_Above_2Kg = 0;
            CASH_Leop_BOX_Above_2Kg = 0;
            CASH_Economy_Booking = 0;
            CASH_OLE_Booking = 0;
            retailDeduction = 0;
            Insurance_Com = 0;
            AllInOne = 0;
            DocumnetCare = 0;
            MTD = 0;
            VAS = 0;
            IntlDox = 0;
            IntlEconomy = 0;
            IntlParcel = 0;
            ONUpto1kg = 0;
            ONAbove1kg = 0;
            ONUpto1kgRetailCOD = 0;
            ONAbove1kgRetailCOD = 0;
            EconomyRetail = 0;
            YB1KGRetail = 0;
            YB2KGRetail = 0;
            YB5KGRetail = 0;
            YB10KGRetail = 0;
            YB15KGRetail = 0;
            YB25KGRetail = 0;
            MyCollect = 0;
            Attestation = 0;
            tempIncAmt = 0;


            Credit_Debit_Card = 0;
            ECommerce_Zero_COD = 0;
            Passport = 0;
            CNIC_Card = 0;
            Return_E_Com = 0;
            Pickup_Leopard = 0;
            COD_Bonus = 0;
            COD_Deduction = 0;



            int codetype = Convert.ToInt32(dr["CodeType"]);
            bool IsRbiExclude = Convert.ToBoolean(dr["RBIExclude"]);

            drr = Ds.Tables["Dom_Cr"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                dom_credit = Convert.ToDecimal(drr[0][2]);
            }
            drr = null;

            drr = Ds.Tables["Lcl_Cr"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                local_credit = Convert.ToDecimal(drr[0][2]);
            }
            drr = null;

            drr = Ds.Tables["Intl_Cr"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {

                INTL_credit = Convert.ToDecimal(drr[0][2]);
            }
            //  drr = null;


            //if (dr["Porter"].ToString() == "Y")
            //{
            //    drr = Ds.Tables["Porter"].Select("cour_id = '" + dr["RouteCode"] + "'");
            //    if (drr.Count() > 0)
            //    {
            //        weight = Convert.ToInt32(drr[0][1]);
            //        if (weight > 3000)
            //        {
            //            r_weight = weight - 3000;
            //            weight = 3000;
            //        }
            //        Porter += Convert.ToDecimal(weight * 0.40);
            //        Porter += Convert.ToDecimal(r_weight * 0.20);
            //    }
            //    drr = null;
            //}
            drr = null;


            drr = Ds.Tables["LOC_Delivery"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                dld = Convert.ToDecimal(drr[0][2]);

            }
            drr = null;

            drr = Ds.Tables["DOM_Delivery"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                domesticDelivery = Convert.ToDecimal(drr[0][2]);

            }


            drr = null;
            drr = Ds.Tables["COD"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                COD = Convert.ToInt32(drr[0][2]);
            }
            drr = null;



            drr = Ds.Tables["RBI_CashExpressBooking"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {



                foreach (DataRow drt in drr)
                {
                    switch (Convert.ToInt32(drt["RateID"]))
                    {
                        case 79:
                            //CASH_EXP_BKG_UpTo_2Kg += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 79).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
                            CASH_EXP_BKG_UpTo_2Kg += 0;
                            break;

                        case 80:
                            //CASH_EXP_BKG_Above_2Kg += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 80).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
                            CASH_EXP_BKG_Above_2Kg += 0;
                            break;
                    }

                }
            }


            drr = Ds.Tables["OVERNIGHT"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    if (drt["Service"].ToString() == "500GM")
                    {
                        if (drt["zone"].ToString() == "Local")
                        {
                            //overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_500_LCL"])) / 100;
                            overnight += 0;
                        }
                        else if (drt["zone"].ToString() == "Same Zone")
                        {
                            //overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_500_SAME"])) / 100;
                            overnight += 0;
                        }
                        else if (drt["zone"].ToString() == "Other Zone")
                        {
                            //overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_500_OTHER"])) / 100;
                            overnight += 0;
                        }
                    }
                    else if (drt["Service"].ToString() == "1KG")
                    {
                        if (drt["zone"].ToString() == "Local")
                        {
                            //overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_KG_LCL"])) / 100;
                            overnight += 0;
                        }
                        else if (drt["zone"].ToString() == "Same Zone")
                        {
                            //overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_KG_SAME"])) / 100;
                            overnight += 0;
                        }
                        else if (drt["zone"].ToString() == "Other Zone")
                        {
                            //overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_KG_OTHER"])) / 100;
                            overnight += 0;
                        }
                    }
                    else if (drt["Service"].ToString() == "ADDKG")
                    {
                        if (drt["zone"].ToString() == "Local")
                        {
                            //overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_AKG_LCL"])) / 100;
                            overnight += 0;

                        }
                        else if (drt["zone"].ToString() == "Same Zone")
                        {
                            //overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_AKG_SAME"])) / 100;
                            overnight += 0;
                        }
                        else if (drt["zone"].ToString() == "Other Zone")
                        {
                            //overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_AKG_OTHER"])) / 100;
                            overnight += 0;
                        }

                    }
                    // overnight += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += 0;
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));
                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (overnight + tempIncAmt) * 2 / 100;
                //}

            }


            drr = null;
            drr = Ds.Tables["FLAYER"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    if (drt["Service"].ToString() == "500GM")
                    {
                        if (drt["zone"].ToString() == "Local")
                        {
                            Flayers += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Same Zone")
                        {
                            Flayers += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Other Zone")
                        {
                            Flayers += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                    }
                    else if (drt["Service"].ToString() == "1KG")
                    {
                        if (drt["zone"].ToString() == "Local")
                        {
                            Flayers += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Same Zone")
                        {
                            Flayers += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Other Zone")
                        {
                            Flayers += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                    }
                    else if (drt["Service"].ToString() == "ADDKG")
                    {
                        if (drt["zone"].ToString() == "Local")
                        {
                            Flayers += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Same Zone")
                        {
                            Flayers += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Other Zone")
                        {
                            Flayers += (Convert.ToDecimal(drt["Base_Com"]));
                        }

                    }
                    // Flayers += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));
                    //  
                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (Flayers + tempIncAmt) * 2 / 100;
                //}
            }




            drr = null;


            drr = Ds.Tables["YELLOWBOX1KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    if (drt["Service"].ToString() == "KG")
                    {
                        if (drt["zone"].ToString() == "Local")
                        {
                            //YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_1KG_LCL"])) / 100;
                            YB1KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Same Zone")
                        {
                            //YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_1KG_SAME"])) / 100;
                            YB1KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Other Zone")
                        {
                            //YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_1KG_OTHER"])) / 100;
                            YB1KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                    }
                    else if (drt["Service"].ToString() == "ADDKG")
                    {
                        if (drt["zone"].ToString() == "Local")
                        {
                            //YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A1KG_LCL"])) / 100;
                            YB1KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Same Zone")
                        {
                            //YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A1KG_SAME"])) / 100;
                            YB1KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Other Zone")
                        {
                            //YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A1KG_OTHER"])) / 100;
                            YB1KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                    }
                    //YB1KG += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));


                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (YB1KG + tempIncAmt) * 2 / 100;
                //}
            }
            drr = null;

            drr = Ds.Tables["YELLOWBOX2KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    if (drt["Service"].ToString() == "KG")
                    {
                        if (drt["zone"].ToString() == "Local")
                        {
                            //YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_2KG_LCL"])) / 100;
                            YB2KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Same Zone")
                        {
                            //YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_2KG_SAME"])) / 100;
                            YB2KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Other Zone")
                        {
                            //YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_2KG_OTHER"])) / 100;
                            YB2KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                    }
                    else if (drt["Service"].ToString() == "ADDKG")
                    {
                        if (drt["zone"].ToString() == "Local")
                        {
                            //YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A2KG_LCL"])) / 100;
                            YB2KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Same Zone")
                        {
                            //YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A2KG_SAME"])) / 100;
                            YB2KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Other Zone")
                        {
                            //YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A2KG_OTHER"])) / 100;
                            YB2KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                    }
                    //YB2KG += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));


                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (YB2KG + tempIncAmt) * 2 / 100;
                //}
            }

            // old Code
            //drr = null;

            //if (!new List<int> { 4, 10, 11 }.Contains(codetype) && !IsRbiExclude)
            //{
            //    // RBI RBI_Cash_LEOPARDS_BOX_Booking_Above2KG
            //    drr = Ds.Tables["RBI_Cash_LEOPARDS_BOX_Booking_Above2KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
            //    if (drr.Count() > 0)
            //    {
            //        foreach (DataRow drt in drr)
            //        {
            //            CASH_Leop_BOX_Above_2Kg += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 81).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
            //        }

            //    }
            //    drr = null;
            //}
            //else
            //{
            //    drr = Ds.Tables["YELLOWBOX5KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
            //    if (drr.Count() > 0)
            //    {
            //        tempIncAmt = 0;
            //        foreach (DataRow drt in drr)
            //        {
            //            if (drt["Service"].ToString() == "KG")
            //            {
            //                if (drt["zone"].ToString() == "Local")
            //                {
            //                    //YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_5KG_LCL"])) / 100;
            //                    YB5KG += (Convert.ToDecimal(drt["Base_Com"]));
            //                }
            //                else if (drt["zone"].ToString() == "Same Zone")
            //                {
            //                    //YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_5KG_SAME"])) / 100;
            //                    YB5KG += (Convert.ToDecimal(drt["Base_Com"]));
            //                }
            //                else if (drt["zone"].ToString() == "Other Zone")
            //                {
            //                    //YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_5KG_OTHER"])) / 100;
            //                    YB5KG += (Convert.ToDecimal(drt["Base_Com"]));
            //                }
            //            }
            //            else if (drt["Service"].ToString() == "ADDKG")
            //            {
            //                if (drt["zone"].ToString() == "Local")
            //                {
            //                    //YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A5KG_LCL"])) / 100;
            //                    YB5KG += (Convert.ToDecimal(drt["Base_Com"]));
            //                }
            //                else if (drt["zone"].ToString() == "Same Zone")
            //                {
            //                    //YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A5KG_SAME"])) / 100;
            //                    YB5KG += (Convert.ToDecimal(drt["Base_Com"]));
            //                }
            //                else if (drt["zone"].ToString() == "Other Zone")
            //                {
            //                    //YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A5KG_OTHER"])) / 100;
            //                    YB5KG += (Convert.ToDecimal(drt["Base_Com"]));
            //                }
            //            }
            //            // YB5KG += (Convert.ToDecimal(drt["Ins_Com"]));
            //            tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
            //            //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));
            //             
            //        }
            //        if (codetype == 4)
            //        {
            //            retailDeduction += (YB5KG + tempIncAmt) * 2 / 100;
            //        }
            //    }

            drr = Ds.Tables["RBI_Cash_LEOPARDS_BOX_Booking_Above2KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                foreach (DataRow drt in drr)
                {
                    //CASH_Leop_BOX_Above_2Kg += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 81).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);.
                    CASH_Leop_BOX_Above_2Kg += 0;
                }

            }
            drr = null;

            drr = Ds.Tables["YELLOWBOX5KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    if (drt["Service"].ToString() == "KG")
                    {
                        if (drt["zone"].ToString() == "Local")
                        {
                            //YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_5KG_LCL"])) / 100;
                            YB5KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Same Zone")
                        {
                            //YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_5KG_SAME"])) / 100;
                            YB5KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Other Zone")
                        {
                            //YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_5KG_OTHER"])) / 100;
                            YB5KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                    }
                    else if (drt["Service"].ToString() == "ADDKG")
                    {
                        if (drt["zone"].ToString() == "Local")
                        {
                            //YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A5KG_LCL"])) / 100;
                            YB5KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Same Zone")
                        {
                            //YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A5KG_SAME"])) / 100;
                            YB5KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                        else if (drt["zone"].ToString() == "Other Zone")
                        {
                            //YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A5KG_OTHER"])) / 100;
                            YB5KG += (Convert.ToDecimal(drt["Base_Com"]));
                        }
                    }
                    // YB5KG += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (YB5KG + tempIncAmt) * 2 / 100;
                //}

                drr = null;

                drr = Ds.Tables["YELLOWBOX10KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
                if (drr.Count() > 0)
                {
                    tempIncAmt = 0;
                    foreach (DataRow drt in drr)
                    {
                        if (drt["Service"].ToString() == "KG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                //YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_10KG_LCL"])) / 100;
                                YB10KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                //YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_10KG_SAME"])) / 100;
                                YB10KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                //YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_10KG_OTHER"])) / 100;
                                YB10KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                        }
                        else if (drt["Service"].ToString() == "ADDKG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                //YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A10KG_LCL"])) / 100;
                                YB10KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                //YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A10KG_SAME"])) / 100;
                                YB10KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                //YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A10KG_OTHER"])) / 100;
                                YB10KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                        }
                        // YB10KG += (Convert.ToDecimal(drt["Ins_Com"]));
                        tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                        //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                    }
                    //if (codetype == 4)
                    //{
                    //    retailDeduction += (YB10KG + tempIncAmt) * 2 / 100;
                    //}
                }
                drr = null;

                drr = Ds.Tables["YELLOWBOX15KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
                if (drr.Count() > 0)
                {
                    tempIncAmt = 0;
                    foreach (DataRow drt in drr)
                    {
                        if (drt["Service"].ToString() == "KG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                //YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_15KG_LCL"])) / 100;
                                YB15KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                //YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_15KG_SAME"])) / 100;
                                YB15KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                //YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_15KG_OTHER"])) / 100;
                                YB15KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                        }
                        else if (drt["Service"].ToString() == "ADDKG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                //YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A15KG_LCL"])) / 100;
                                YB15KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                //YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A15KG_SAME"])) / 100;
                                YB15KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                //YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A15KG_OTHER"])) / 100;
                                YB15KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                        }
                        // YB15KG += (Convert.ToDecimal(drt["Ins_Com"]));
                        tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                        //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                    }
                    //if (codetype == 4)
                    //{
                    //    retailDeduction += (YB15KG + tempIncAmt) * 2 / 100;
                    //}
                }
                drr = null;

                drr = Ds.Tables["YELLOWBOX25KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
                if (drr.Count() > 0)
                {
                    tempIncAmt = 0;
                    foreach (DataRow drt in drr)
                    {
                        if (drt["Service"].ToString() == "KG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                //YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_25KG_LCL"])) / 100;
                                YB25KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                //YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_25KG_SAME"])) / 100;
                                YB25KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                //YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_25KG_OTHER"])) / 100;
                                YB25KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                        }
                        else if (drt["Service"].ToString() == "ADDKG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                //YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A25KG_LCL"])) / 100;
                                YB25KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                //YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A25KG_SAME"])) / 100;
                                YB25KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                //YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A25KG_OTHER"])) / 100;
                                YB25KG += (Convert.ToDecimal(drt["Base_Com"]));
                            }
                        }
                        // YB25KG += (Convert.ToDecimal(drt["Ins_Com"]));
                        tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                        //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                    }
                    //if (codetype == 4)
                    //{
                    //    retailDeduction += (YB25KG + tempIncAmt) * 2 / 100;
                    //}
                }
                drr = null;

            }


            //old code RBI
            //if (!new List<int> { 4, 10, 11 }.Contains(codetype) && !IsRbiExclude)
            //{
            //    drr = Ds.Tables["RBI_ECONOMY_BOOKING"].Select("cour_id = '" + dr["RouteCode"] + "'");
            //    if (drr.Count() > 0)
            //    {
            //        foreach (DataRow drt in drr)
            //        {
            //            //CASH_Economy_Booking += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 82).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
            //            CASH_Economy_Booking += 0;
            //        }
            //    }
            //}
            //else
            //{
            //    drr = Ds.Tables["ECONOMY"].Select("cour_id = '" + dr["RouteCode"] + "'");
            //    if (drr.Count() > 0)
            //    {
            //        tempIncAmt = 0;
            //        foreach (DataRow drt in drr)
            //        {
            //            if (drt["Service"].ToString() == "KG")
            //            {
            //                //Detain += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_EC_5KG_ALL"])) / 100;
            //                Detain += (Convert.ToDecimal(drt["Base_Com"]));
            //            }
            //            else if (drt["Service"].ToString() == "ADDKG")
            //            {
            //                //Detain += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_EC_AKG_ALL"])) / 100;
            //                Detain += (Convert.ToDecimal(drt["Base_Com"]));
            //            }
            //            //Detain += (Convert.ToDecimal(drt["Ins_Com"]));
            //            tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
            //            //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));
            //             
            //        }
            //        if (codetype == 4)
            //        {
            //            retailDeduction += (Detain + tempIncAmt) * 2 / 100;
            //        }
            //    }

            //}


            drr = Ds.Tables["RBI_ECONOMY_BOOKING"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                foreach (DataRow drt in drr)
                {
                    //CASH_Economy_Booking += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 82).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
                    CASH_Economy_Booking += 0;
                }
            }

            drr = Ds.Tables["ECONOMY"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    if (drt["Service"].ToString() == "KG")
                    {
                        //Detain += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_EC_5KG_ALL"])) / 100;
                        Detain += (Convert.ToDecimal(drt["Base_Com"]));
                    }
                    else if (drt["Service"].ToString() == "ADDKG")
                    {
                        //Detain += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_EC_AKG_ALL"])) / 100;
                        Detain += (Convert.ToDecimal(drt["Base_Com"]));
                    }
                    //Detain += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (Detain + tempIncAmt) * 2 / 100;
                //}
            }

            drr = null;

            // RBI
            //old Code
            //if (!new List<int> { 4, 10, 11 }.Contains(codetype) && !IsRbiExclude)
            //{

            //    drr = Ds.Tables["RBI_OLE_BOOKING"].Select("cour_id = '" + dr["RouteCode"] + "'");
            //    if (drr.Count() > 0)
            //    {
            //        foreach (DataRow drt in drr)
            //        {
            //            //CASH_OLE_Booking += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 83).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
            //            CASH_OLE_Booking += 0;
            //        }
            //    }

            //}
            //else
            //{
            //    drr = Ds.Tables["OVERLAND"].Select("cour_id = '" + dr["RouteCode"] + "'");
            //    if (drr.Count() > 0)
            //    {
            //        tempIncAmt = 0;
            //        foreach (DataRow drt in drr)
            //        {
            //            if (drt["Service"].ToString() == "KG")
            //            {
            //                //Overland += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_OL_ZONEA"])) / 100;
            //                Overland += (Convert.ToDecimal(drt["Base_Com"]));

            //            }
            //            else if (drt["Service"].ToString() == "ADDKG")
            //            {
            //                //Overland += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_OL_ZONEA"])) / 100;
            //                Overland += (Convert.ToDecimal(drt["Base_Com"]));

            //            }
            //            //Overland += (Convert.ToDecimal(drt["Ins_Com"]));
            //            tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
            //            //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));
            //             
            //        }
            //        if (codetype == 4)
            //        {
            //            retailDeduction += (Overland + tempIncAmt) * 2 / 100;
            //        }
            //    }
            //}


            drr = Ds.Tables["RBI_OLE_BOOKING"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                foreach (DataRow drt in drr)
                {
                    //CASH_OLE_Booking += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 83).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
                    CASH_OLE_Booking += 0;
                }
            }

            drr = Ds.Tables["OVERLAND"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    if (drt["Service"].ToString() == "KG")
                    {
                        //Overland += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_OL_ZONEA"])) / 100;
                        Overland += (Convert.ToDecimal(drt["Base_Com"]));

                    }
                    else if (drt["Service"].ToString() == "ADDKG")
                    {
                        //Overland += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_OL_ZONEA"])) / 100;
                        Overland += (Convert.ToDecimal(drt["Base_Com"]));

                    }
                    //Overland += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (Overland + tempIncAmt) * 2 / 100;
                //}
            }

            drr = null;





            drr = Ds.Tables["PREPAID"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    if (drt["Service"].ToString() == "250GM")
                    {
                        if (drt["zone"].ToString() == "Outstation")
                        {

                            // Prepaid += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_PP_250_OTHER"])) / 100;
                            Prepaid += 0;
                        }
                    }
                    else if (drt["Service"].ToString() == "500GM")
                    {
                        if (drt["zone"].ToString() == "Local")
                        {
                            // Prepaid += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_PP_250_OTHER"])) / 100;
                            Prepaid += 0;
                        }
                        else if (drt["zone"].ToString() == "Outstation")
                        {
                            // Prepaid += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_PP_250_OTHER"])) / 100;
                            Prepaid += 0;
                        }
                    }
                    // Prepaid += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += 0;
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));
                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (Prepaid + tempIncAmt) * 2 / 100;
                //}
            }
            drr = null;


            //drr = null;
            //CZ_LL_ALL_FIX, CZ_INT_ALL_FIX
            drr = Ds.Tables["LOVELINE"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {

                    // Comment by Hammad
                    //if (((Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL"])) / 100) > Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL_FIX"]))
                    //Loveline += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL"])) / 100;
                    //Loveline += Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL_FIX"]);
                    //
                    Loveline += (Convert.ToDecimal(drt["Base_Com"]));

                    // Loveline += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));


                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (Loveline + tempIncAmt) * 2 / 100;
                //}
            }
            drr = null;

            drr = Ds.Tables["INTERNATIONAL"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    // Comment by Hammad
                    //if (((Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL"])) / 100) > Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL_FIX"]))
                    //    INTL_Cash += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL"])) / 100;
                    //INTL_Cash += Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL_FIX"]);
                    //
                    INTL_Cash += 0;
                    //  INTL_Cash += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += 0;
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));
                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (INTL_Cash + tempIncAmt) * 2 / 100;
                //}
            }
            drr = Ds.Tables["MOFA_OFFICE_TO_OFFICE"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    //MOTO += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["MofaOTO"])) / 100;
                    MOTO += (Convert.ToDecimal(drt["Base_Com"]));

                    // MOTO += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (MOTO + tempIncAmt) * 2 / 100;
                //}
            }
            drr = Ds.Tables["MOFA_OFFICE_TO_DOORSTEP"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {

                    //MOTD += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["MofaOTD"])) / 100;
                    MOTD += (Convert.ToDecimal(drt["Base_Com"]));

                    //MOTD += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (MOTD + tempIncAmt) * 2 / 100;
                //}
            }

            drr = null;

            drr = Ds.Tables["rmsCodBooking"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {

                    //rsmCod += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["Rms_Cod_Booking"])) / 100;
                    rsmCod += 0;

                    tempIncAmt += 0;
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));
                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (rsmCod + tempIncAmt) * 2 / 100;
                //}
            }



            drr = Ds.Tables["AllInOne"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    AllInOne += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (AllInOne + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["DocumnetCare"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    DocumnetCare += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (DocumnetCare + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["MTD"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    MTD += (Convert.ToDecimal(drt["MTD_Com"]));

                    //  tempIncAmt += (Convert.ToDecimal(drt["MTD_Com"]));
                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (MTD + tempIncAmt) * 2 / 100;
                //}
            }

            //drr = Ds.Tables["Insurance"].Select("cour_id = '" + dr["RouteCode"] + "'");
            //if (drr.Count() > 0)
            //{
            //    tempIncAmt = 0;
            //    foreach (DataRow drt in drr)
            //    {
            //        Insurance += (Convert.ToDecimal(drt["Ins_Com"]));

            //        tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
            //        //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));
            //         
            //    }
            //    if (codetype == 4)
            //    {
            //        retailDeduction += (Insurance + tempIncAmt) * 2 / 100;
            //    }
            //}

            drr = Ds.Tables["VAS"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    VAS += (Convert.ToDecimal(drt["Vas_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Vas_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));
                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (VAS + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["IntlDox"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    IntlDox += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (IntlDox + tempIncAmt) * 2 / 100;
                //}
            }


            drr = Ds.Tables["IntlEconomy"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    IntlEconomy += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (IntlEconomy + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["IntlParcel"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    IntlParcel += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (IntlParcel + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["ONUpto1kg"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    ONUpto1kg += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (ONUpto1kg + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["ONAbove1kg"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    ONAbove1kg += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (ONAbove1kg + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["ONUpto1kgRetailCOD"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    ONUpto1kgRetailCOD += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (ONUpto1kgRetailCOD + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["ONAbove1kgRetailCOD"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    ONAbove1kgRetailCOD += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (ONAbove1kgRetailCOD + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["EconomyRetail"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    EconomyRetail += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (EconomyRetail + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["YB1KGRetail"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    YB1KGRetail += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (YB1KGRetail + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["YB2KGRetail"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    YB2KGRetail += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (YB2KGRetail + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["YB5KGRetail"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    YB5KGRetail += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (YB5KGRetail + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["YB10KGRetail"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    YB10KGRetail += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (YB10KGRetail + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["YB15KGRetail"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    YB15KGRetail += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (YB15KGRetail + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["YB25KGRetail"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    YB25KGRetail += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (YB25KGRetail + tempIncAmt) * 2 / 100;
                //}
            }

            drr = null;

            drr = Ds.Tables["MyCollect"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {

                    //rsmCod += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["Rms_Cod_Booking"])) / 100;
                    MyCollect += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));

                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (MyCollect + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["Attestation"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    Attestation += (Convert.ToDecimal(drt["Base_Com"]));

                    tempIncAmt += (Convert.ToDecimal(drt["Base_Com"]));
                    //InsuranceCom += (Convert.ToDecimal(drt["Base_Com"]));
                }
                //if (codetype == 4)
                //{
                //    retailDeduction += (Attestation + tempIncAmt) * 2 / 100;
                //}
            }

            drr = Ds.Tables["Insurance_Com"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    Insurance_Com += (Convert.ToDecimal(drt["Ins_Com"]));
                }
            }


            drr = Ds.Tables["Credit_Debit_Card"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    Credit_Debit_Card += (Convert.ToDecimal(drt["Base_Com"]));
                }
            }


            drr = Ds.Tables["ECommerce_Zero_COD"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    ECommerce_Zero_COD += (Convert.ToDecimal(drt["Base_Com"]));
                }
            }

            drr = Ds.Tables["Passport"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    Passport += (Convert.ToDecimal(drt["Base_Com"]));
                }
            }

            drr = Ds.Tables["CNIC_Card"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    CNIC_Card += (Convert.ToDecimal(drt["Base_Com"]));
                }
            }

            drr = null;


            drr = Ds.Tables["Return_E_Com"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    Return_E_Com += (Convert.ToDecimal(drt["OleCommission"]));
                }
            }

            drr = Ds.Tables["Pickup_Leopard"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    Pickup_Leopard += (Convert.ToDecimal(drt["Base_Com"]));
                }
            }

            drr = Ds.Tables["COD_Bonus"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    COD_Bonus += (Convert.ToDecimal(drt["Base_Com"]));
                }
            }

            drr = Ds.Tables["COD_Deduction"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    COD_Deduction += (Convert.ToDecimal(drt["Base_Com"]));
                }
            }


            /* drr = null;
             if (dr["Porter"].ToString() == "Y" && stationid == "00592")
             {
                 if ((dom_credit + local_credit + dld + pmcl + INTL_credit + Porter + COD + overnight + YB1KG + YB2KG + YB5KG + YB10KG + YB25KG + Flayers + Detain + Overland + Prepaid + Loveline + INTL_Cash) < 5000)
                 {
                     Porter = 5000 - dom_credit + local_credit + dld + pmcl + INTL_credit + COD + overnight + YB1KG + YB2KG + YB5KG + YB10KG + YB25KG + Flayers + Detain + Overland + Prepaid + Loveline + INTL_Cash;
                 }
             }*/
            emp_no = null;

            // if (dom_credit > 0 || local_credit > 0 || dld > 0 || pmcl > 0 || INTL_Cash > 0 || Porter > 0 || COD > 0)
            //if(dom_credit > 0 || local_credit > 0 || dld > 0 || pmcl > 0 || INTL_credit > 0 || Porter > 0 || COD > 0 || weight > 0 || r_weight > 0 || overnight > 0 || YB1KG > 0 || YB2KG > 0 || YB5KG > 0 || YB10KG > 0 || YB25KG > 0 || Flayers > 0 || Detain > 0 || Overland > 0 || Prepaid > 0 || Loveline > 0 || INTL_Cash > 0 )

            DataRow row = Data.NewRow();
            //  emp_no = dt_emproutes.Select("RouteCode ='" + dr["cour_id"] + "'");

            row["Year"] = ddlYear.SelectedValue;
            row["Month"] = ddlMonth.SelectedValue;
            row["citycode"] = dropDownCity.SelectedValue;
            row["Cour_id"] = dr["RouteCode"].ToString();
            row["emp_no"] = dr["Emp_No"].ToString();
            row["DOM_CREDIT"] = dom_credit;
            row["LOCAL_CREDIT"] = local_credit;
            row["LOCAL_DLD"] = dld;
            row["INTL_CREDIT"] = INTL_credit;
            row["DomesticDelivery"] = domesticDelivery;
            row["COD"] = COD;
            row["OVERNIGHT"] = overnight;
            row["YB1KG"] = YB1KG;
            row["YB2KG"] = YB2KG;
            row["YB5KG"] = YB5KG;
            row["YB10KG"] = YB10KG;
            row["YB15KG"] = YB15KG;
            row["YB25KG"] = YB25KG;
            row["FLAYER"] = Flayers;
            row["DETAIN"] = Detain;
            row["OVERLAND"] = Overland;
            row["PREPAID"] = Prepaid;
            row["LOVELINE"] = Loveline;
            row["INTL_CASH"] = INTL_Cash;
            row["MOFA_OTO"] = MOTO;
            row["MOFA_OTD"] = MOTD;
            row["Rms_Cod_Booking"] = rsmCod;
            row["CASH_EXP_BKG_UpTo_2Kg"] = CASH_EXP_BKG_UpTo_2Kg;
            row["CASH_EXP_BKG_Above_2Kg"] = CASH_EXP_BKG_Above_2Kg;
            row["CASH_Leop_BOX_Above_2Kg"] = CASH_Leop_BOX_Above_2Kg;
            row["CASH_Economy_Booking"] = CASH_Economy_Booking;
            row["CASH_OLE_Booking"] = CASH_OLE_Booking;
            row["Insurance_Com"] = Insurance_Com;
            row["AllInOne"] = AllInOne;
            row["DocumnetCare"] = DocumnetCare;
            row["MTD"] = MTD;
            row["VAS"] = VAS;
            row["IntlDox"] = IntlDox;
            row["IntlEconomy"] = IntlEconomy;
            row["IntlParcel"] = IntlParcel;
            row["ONUpto1kg"] = ONUpto1kg;
            row["ONAbove1kg"] = ONAbove1kg;
            row["ONUpto1kgRetailCOD"] = ONUpto1kgRetailCOD;
            row["ONAbove1kgRetailCOD"] = ONAbove1kgRetailCOD;
            row["EconomyRetail"] = EconomyRetail;
            row["YB1KGRetail"] = YB1KGRetail;
            row["YB2KGRetail"] = YB2KGRetail;
            row["YB5KGRetail"] = YB5KGRetail;
            row["YB10KGRetail"] = YB10KGRetail;
            row["YB15KGRetail"] = YB15KGRetail;
            row["YB25KGRetail"] = YB25KGRetail;
            row["MyCollect"] = MyCollect;
            row["Attestation"] = Attestation;
            row["Retail_Deduction"] = 0; //retailDeduction;


            row["Credit_Debit_Card"] = Credit_Debit_Card;
            row["ECommerce_Zero_COD"] = ECommerce_Zero_COD;
            row["Passport"] = Passport;
            row["CNIC_Card"] = CNIC_Card;
            row["Return_E_Com"] = Return_E_Com;
            row["Pickup_Leopard"] = Pickup_Leopard;
            row["COD_Bonus"] = COD_Bonus;
            row["COD_Deduction"] = COD_Deduction;





            /*   decimal sum = 0;
           // sum with linq
           sum = (dom_credit + local_credit + dld + INTL_credit + domesticDelivery + COD + overnight + YB1KG + YB2KG + YB5KG + YB10KG + YB15KG + YB25KG + Flayers
                  + Detain + Overland + Prepaid + Loveline + INTL_Cash + MOTO + MOTD + rsmCod + CASH_EXP_BKG_UpTo_2Kg + CASH_EXP_BKG_Above_2Kg + CASH_Leop_BOX_Above_2Kg +
                  CASH_Economy_Booking + CASH_OLE_Booking);

           decimal deduction = codetype == 4 ? Math.Round(sum * 2 / 100, 2) : 0; */


            row["CreatedBy"] = StateHelper.userid;
            row["CreatedDate"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Data.Rows.Add(row);






        }


        return Data;
    }
    private async Task<bool> ProcessOLERecords(DataTable dtCash)
    {

        using (var con = DAL.GetConnection())
        {
            var trans = await con.BeginTransactionAsync();
            try
            {



                var objOLE_Dispatch_Proper = await con.QueryAsync<OLECommission>(@"SELECT `GlLocationId`,SUM(`OleCommission`) AS OleCommission FROM `hr_olecommissionprocess` WHERE YEAR = @year AND MONTH = @month AND RateId = 2 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
                         WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
                         WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city))) GROUP BY `GlLocationId`;", new { @year = _year, @month = _month, @city = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue);



                // OLE_Transit_Dispatch
                var objOLE_Transit_Dispatch = await con.QueryAsync<OLECommission>(@"SELECT `GlLocationId`,SUM(`OleCommission`) AS OleCommission FROM `hr_olecommissionprocess` WHERE YEAR = @year AND MONTH = @month AND RateId = 3 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
                         WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
                         WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city))) GROUP BY `GlLocationId`;", new { @year = _year, @month = _month, @city = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue);



                // OLE_Delivery_OPS
                var objOLE_Delivery_OPS = await con.QueryAsync<OLECommission>(@"SELECT `GlLocationId`,SUM(`OleCommission`) AS OleCommission FROM `hr_olecommissionprocess` WHERE YEAR = @year AND MONTH = @month AND RateId = 4 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
                         WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
                         WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city))) GROUP BY `GlLocationId`;", new { @year = _year, @month = _month, @city = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue);



                // OLE_Credit_Booking
                var OLE_Credit_Booking = await con.QueryAsync<OLECommission>(@"SELECT RateID, `CourierID` ,rt.`Emp_No` ,`GlLocationId`,OleCommission FROM `hr_olecommissionprocess` cp
                          INNER JOIN `hr_employeeroutecode` rt ON rt.`RouteCode`= cp.`CourierID` AND ToDate IS NULL AND cp.`GlLocationId` = rt.`LocationId`
                        WHERE  ifnull(rt.CodeType,0)  IN (9) AND YEAR = @year AND MONTH = @month AND RateId = 1 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
                         WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
                         WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city)));", new { @year = _year, @month = _month, @city = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue);


                // OLE_Delivery
                var OLE_Delivery = await con.QueryAsync<OLECommission>(@"SELECT RateID, `CourierID` ,rt.`Emp_No` ,`GlLocationId`,OleCommission FROM `hr_olecommissionprocess` cp
                          INNER JOIN `hr_employeeroutecode` rt ON rt.`RouteCode`= cp.`CourierID` AND ToDate IS NULL AND cp.`GlLocationId` = rt.`LocationId`
                        WHERE ifnull(rt.CodeType,0) NOT IN (3,10,11) AND YEAR = @year AND MONTH = @month AND RateId = 5 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
                         WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
                         WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city)));", new { @year = _year, @month = _month, @city = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue);




                var CorporateRBI = await con.QueryAsync<OLECommission>(@"SELECT DISTINCT RateID, `CourierID` ,rt.`Emp_No` ,`GlLocationId`,OleCommission FROM `hr_olecommissionprocess` cp
                          INNER JOIN `hr_employeeroutecode` rt ON rt.`RouteCode`= cp.`CourierID` AND ToDate IS NULL AND cp.`GlLocationId` = rt.`LocationId`
                        WHERE  ifnull(rt.CodeType,0) NOT IN (3,10,11) AND YEAR = @year AND MONTH = @month AND RateId IN (8,84,85,86,87,88,89,90,91,92,93,94,95) AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
                         WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
                         WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city)));", new { @year = _year, @month = _month, @city = dropDownCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue);




                int days = DateTime.DaysInMonth(_year, _month);



                var rs = await con.QueryAsync<OLEEmpList>($@"SELECT NULL AS Cour_id, NULL AS CodeType , el.Emp_no,l.`LocationId`
                                                            ,((@days-att.`Sundays`+ att.`adjustmentAbsent`) - att.`Absents`) AS WD
                                                            ,el.`IsEligible` ,CommissionId FROM `hr_empcommissioneligibility` el
                                                            INNER JOIN lcs_hr.`hr_employeelocationdetails` l ON el.`Emp_no` = l.`Emp_No` AND l.`ToDate` IS NULL 
                                                            INNER JOIN `hr_employeeattendanceprocess` att ON att.`emp_no` = el.`Emp_no` AND  YEAR = @year AND MONTH = @month
                                                            WHERE `CommissionId` IN (2,3,4) AND `IsEligible` = TRUE AND l.`LocationId` IN ({locationIDs.TrimEnd(',')}) 
                                                            UNION ALL
                                                            SELECT 
                                                            rt.`RouteCode` AS Cour_id,
                                                            ifnull(rt.CodeType,1) AS CodeType ,
                                                            e.EMP_NO,
                                                            L.LocationId,
                                                            ((@days-att.`Sundays` + att.`adjustmentAbsent`) - att.`Absents`) AS WD,
                                                            IF(d.`Courier_Dept` = 'Y',cast_to_bit(1),cast_to_bit(0)) AS `IsEligible`, 0 AS `CommissionId`
                                                            FROM lcs_hr.hr_employeepersonaldetail e
                                                            INNER JOIN lcs_hr.`hr_employeelocationdetails` l ON e.EMP_NO = l.`Emp_No` AND l.`ToDate` IS NULL 
                                                            INNER JOIN `hr_employeedepartmentdetails` dp ON dp.`Emp_No` = e.EMP_NO AND dp.ToDate IS NULL
                                                            INNER JOIN `hr_subdepartment` d ON d.`SDID` = dp.`DeptCode` 
                                                            LEFT OUTER JOIN `hr_employeeroutecode` rt ON rt.`Emp_No`= e.`Emp_no` AND rt.ToDate IS NULL AND l.`LocationId` = rt.`LocationId`
                                                            LEFT JOIN `hr_employeeattendanceprocess` att ON att.`emp_no` = e.EMP_NO AND  YEAR = @year AND MONTH = @month
                                                            WHERE IFNULL(rt.CodeType,0) NOT IN (3,10,11) AND e.left_date IS NULL AND l.`LocationId` IN ({locationIDs.TrimEnd(',')}) ", new { @year = _year, @month = _month, @loc = locationIDs.TrimEnd(','), @days = days }, commandTimeout: int.MaxValue);




                var allemps = rs.ToList();

                foreach (var item in OLE_Credit_Booking)
                {
                    allemps.Add(new OLEEmpList
                    {
                        Emp_no = item.Emp_No,
                        Cour_id = item.CourierID,

                        OLE_Credit_Booking = item.oleCommission
                    });
                }

                foreach (var item in OLE_Delivery)
                {
                    allemps.Add(new OLEEmpList
                    {
                        Emp_no = item.Emp_No,
                        Cour_id = item.CourierID,
                        OLE_Delivery = item.oleCommission,


                    });
                }


                var CommID2To4Emp = new List<OLEEmpList>(); //allemps.Where(x => x.CommissionId == 2 || x.CommissionId == 3 || x.CommissionId == 4).ToList();

                foreach (var item in objOLE_Dispatch_Proper)
                {
                    var emps = allemps.Where(x => x.LocationId == item.GlLocationId && x.CommissionId == 2).ToList();
                    if (emps.Count > 0)
                    {
                        if (emps.Sum(x => x.WD) > 0)
                        {
                            var comm = item.oleCommission / emps.Sum(x => x.WD);
                            emps.ForEach(x =>
                            {
                                x.OLEDispatchProperAmount = x.WD * comm;
                            });
                        }

                        //CommID2To4Emp.AddRange(emps);
                    }

                }
                foreach (var item in objOLE_Transit_Dispatch)
                {
                    var emps = allemps.Where(x => x.LocationId == item.GlLocationId && x.CommissionId == 3).ToList();
                    if (emps.Count > 0)
                    {
                        if (emps.Sum(x => x.WD) > 0)
                        {
                            var comm = item.oleCommission / emps.Sum(x => x.WD);
                            emps.ForEach(x =>
                            {
                                x.OLETransitDispatchAmount = x.WD * comm;
                            });
                        }
                        //CommID2To4Emp.AddRange(emps);
                    }

                }
                foreach (var item in objOLE_Delivery_OPS)
                {
                    var emps = allemps.Where(x => x.LocationId == item.GlLocationId && x.CommissionId == 4).ToList();
                    if (emps.Count > 0)
                    {
                        if (emps.Sum(x => x.WD) > 0)
                        {
                            var comm = item.oleCommission / emps.Sum(x => x.WD);
                            emps.ForEach(x =>
                            {
                                x.OLEDeliveryOPSAmount = x.WD * comm;
                            });
                        }
                        //CommID2To4Emp.AddRange(emps);
                    }

                }

                foreach (var item in CorporateRBI)
                {
                    allemps.Add(new OLEEmpList
                    {
                        Emp_no = item.Emp_No,
                        Cour_id = item.CourierID,
                        INTL_CREDIT = item.RateID == 8 ? item.oleCommission : 0,

                        CEB_Upto_2KG = item.RateID == 75 ? item.oleCommission : 0,
                        CEB_Above_2KG = item.RateID == 76 ? item.oleCommission : 0,
                        ECON_Credit_Booking = item.RateID == 77 ? item.oleCommission : 0,
                        OLE_CORP_Booking = item.RateID == 78 ? item.oleCommission : 0,

                        CEB_Upto_2KG_Exis = item.RateID == 84 ? item.oleCommission : 0,
                        CEB_Upto_2KG_New = item.RateID == 85 ? item.oleCommission : 0,
                        CEB_Above_2Kg_Exis = item.RateID == 86 ? item.oleCommission : 0,
                        CEB_Above_2Kg_New = item.RateID == 87 ? item.oleCommission : 0,

                        ECON_Credit_Booking_Exis = item.RateID == 88 ? item.oleCommission : 0,
                        ECON_Credit_Booking_New = item.RateID == 89 ? item.oleCommission : 0,

                        OLE_CORP_Booking_Exis = item.RateID == 90 ? item.oleCommission : 0,
                        OLE_CORP_Booking_New = item.RateID == 91 ? item.oleCommission : 0,

                        Project_Local_Exis = item.RateID == 92 ? item.oleCommission : 0,
                        Project_Local_New = item.RateID == 93 ? item.oleCommission : 0,
                        Project_Domestic_Exis = item.RateID == 94 ? item.oleCommission : 0,
                        Project_Domestic_New = item.RateID == 95 ? item.oleCommission : 0,


                    });
                }

                List<OLEEmpList> tempList = new List<OLEEmpList>();


                foreach (var item in allemps.GroupBy(x => new { x.Emp_no, x.Cour_id }))
                {
                    var obj = new OLEEmpList();
                    obj.Emp_no = item.Key.Emp_no;

                    obj.OLEDispatchProperAmount = item.Sum(x => x.OLEDispatchProperAmount);
                    obj.OLETransitDispatchAmount = item.Sum(x => x.OLETransitDispatchAmount);
                    obj.OLEDeliveryOPSAmount = item.Sum(x => x.OLEDeliveryOPSAmount);
                    obj.OLE_Delivery = item.Sum(x => x.OLE_Delivery);
                    obj.OLE_Credit_Booking = item.Sum(x => x.OLE_Credit_Booking);

                    obj.CEB_Upto_2KG = item.Sum(x => x.CEB_Upto_2KG);
                    obj.CEB_Above_2KG = item.Sum(x => x.CEB_Above_2KG);
                    obj.ECON_Credit_Booking = item.Sum(x => x.ECON_Credit_Booking);
                    obj.OLE_CORP_Booking = item.Sum(x => x.OLE_CORP_Booking);

                    obj.CEB_Upto_2KG_Exis = item.Sum(x => x.CEB_Upto_2KG_Exis);
                    obj.CEB_Upto_2KG_New = item.Sum(x => x.CEB_Upto_2KG_New);
                    obj.CEB_Above_2Kg_Exis = item.Sum(x => x.CEB_Above_2Kg_Exis);
                    obj.CEB_Above_2Kg_New = item.Sum(x => x.CEB_Above_2Kg_New);
                    obj.ECON_Credit_Booking_Exis = item.Sum(x => x.ECON_Credit_Booking_Exis);
                    obj.ECON_Credit_Booking_New = item.Sum(x => x.ECON_Credit_Booking_New);
                    obj.OLE_CORP_Booking_Exis = item.Sum(x => x.OLE_CORP_Booking_Exis);
                    obj.OLE_CORP_Booking_New = item.Sum(x => x.OLE_CORP_Booking_New);
                    obj.Project_Local_Exis = item.Sum(x => x.Project_Local_Exis);
                    obj.Project_Local_New = item.Sum(x => x.Project_Local_New);
                    obj.Project_Domestic_Exis = item.Sum(x => x.Project_Domestic_Exis);
                    obj.Project_Domestic_New = item.Sum(x => x.Project_Domestic_New);


                    obj.Cour_id = item.Key.Cour_id;
                    // obj.CodeType = item.Key.CodeType;
                    obj.IsEligible = item.FirstOrDefault().IsEligible;
                    obj.WD = item.FirstOrDefault().WD;
                    obj.CodeType = item.First().CodeType;
                    tempList.Add(obj);
                }

                allemps = tempList;



                foreach (var item in dtCash.AsEnumerable())
                {

                    var empNo = item.Field<string>("emp_no");
                    var courID = item.Field<string>("Cour_id");
                    if (courID == "30073")
                    {
                        string abc = empNo;
                    }


                    var emps = allemps.Where(x => x.Emp_no == empNo);

                    if (emps.Any())
                    {
                        foreach (var emp in emps)
                        {
                            if (emp.Cour_id == courID)
                            {
                                emp.Cour_id = item.Field<string>("Cour_id");
                                emp.DOM_CREDIT = item.Field<decimal>("DOM_CREDIT");
                                emp.LOCAL_CREDIT = item.Field<decimal>("LOCAL_CREDIT");
                                emp.LOCAL_DLD = item.Field<decimal>("LOCAL_DLD");
                                emp.INTL_CREDIT = item.Field<decimal>("INTL_CREDIT");
                                emp.DomesticDlivery = item.Field<decimal>("DomesticDelivery");
                                emp.COD = item.Field<decimal>("COD");
                                emp.OVERNIGHT = item.Field<decimal>("OVERNIGHT");
                                emp.YB1KG = item.Field<decimal>("YB1KG");
                                emp.YB2KG = item.Field<decimal>("YB2KG");
                                emp.YB5KG = item.Field<decimal>("YB5KG");
                                emp.YB10KG = item.Field<decimal>("YB10KG");
                                emp.YB15KG = item.Field<decimal>("YB15KG");
                                emp.YB25KG = item.Field<decimal>("YB25KG");
                                emp.FLAYER = item.Field<decimal>("FLAYER");
                                emp.DETAIN = item.Field<decimal>("DETAIN");
                                emp.OVERLAND = item.Field<decimal>("OVERLAND");
                                emp.PREPAID = item.Field<decimal>("PREPAID");
                                emp.LOVELINE = item.Field<decimal>("LOVELINE");
                                emp.INTL_CASH = item.Field<decimal>("INTL_CASH");
                                emp.MOFA_OTO = item.Field<decimal>("MOFA_OTO");
                                emp.MOFA_OTD = item.Field<decimal>("MOFA_OTD");
                                emp.RMS_COD = item.Field<decimal>("Rms_Cod_Booking");
                                emp.CASH_EXP_BKG_UpTo_2Kg = item.Field<decimal>("CASH_EXP_BKG_UpTo_2Kg");
                                emp.CASH_EXP_BKG_Above_2Kg = item.Field<decimal>("CASH_EXP_BKG_Above_2Kg");
                                emp.CASH_Leop_BOX_Above_2Kg = item.Field<decimal>("CASH_Leop_BOX_Above_2Kg");
                                emp.CASH_Economy_Booking = item.Field<decimal>("CASH_Economy_Booking");
                                emp.CASH_OLE_Booking = item.Field<decimal>("CASH_OLE_Booking");
                                emp.RetailDeduction = item.Field<decimal>("Retail_Deduction");
                                emp.Insurance_Com = item.Field<decimal>("Insurance_Com");
                                emp.AllInOne = item.Field<decimal>("AllInOne");
                                emp.DocumnetCare = item.Field<decimal>("DocumnetCare");
                                emp.MTD = item.Field<decimal>("MTD");
                                emp.VAS = item.Field<decimal>("VAS");
                                emp.IntlDox = item.Field<decimal>("IntlDox");
                                emp.IntlEconomy = item.Field<decimal>("IntlEconomy");
                                emp.IntlParcel = item.Field<decimal>("IntlParcel");
                                emp.ONUpto1kg = item.Field<decimal>("ONUpto1kg");
                                emp.ONAbove1kg = item.Field<decimal>("ONAbove1kg");
                                //emp.ONUpto1kgRetailCOD = item.Field<decimal>("ONUpto1kgRetailCOD");
                                //emp.ONAbove1kgRetailCOD = item.Field<decimal>("ONAbove1kgRetailCOD");
                                emp.ONUpto1kgRetailCOD = item.Field<decimal?>("ONUpto1kgRetailCOD") ?? 0M;
                                emp.ONAbove1kgRetailCOD = item.Field<decimal?>("ONAbove1kgRetailCOD") ?? 0M;
                                emp.EconomyRetail = item.Field<decimal>("EconomyRetail");
                                emp.YB1KGRetail = item.Field<decimal>("YB1KGRetail");
                                emp.YB2KGRetail = item.Field<decimal>("YB2KGRetail");
                                emp.YB5KGRetail = item.Field<decimal>("YB5KGRetail");
                                emp.YB10KGRetail = item.Field<decimal>("YB10KGRetail");
                                emp.YB15KGRetail = item.Field<decimal>("YB15KGRetail");
                                emp.YB25KGRetail = item.Field<decimal>("YB25KGRetail");
                                emp.MyCollect = item.Field<decimal>("MyCollect");
                                emp.Attestation = item.Field<decimal>("Attestation");


                                emp.Credit_Debit_Card = item.Field<decimal>("Credit_Debit_Card");
                                emp.ECommerce_Zero_COD = item.Field<decimal>("ECommerce_Zero_COD");
                                emp.Passport = item.Field<decimal>("Passport");
                                emp.CNIC_Card = item.Field<decimal>("CNIC_Card");
                                emp.Return_E_Com = item.Field<decimal>("Return_E_Com");
                                emp.Pickup_Leopard = item.Field<decimal>("Pickup_Leopard");
                                emp.COD_Bonus = item.Field<decimal>("COD_Bonus");
                                emp.COD_Deduction = item.Field<decimal>("COD_Deduction");

                            }
                        }
                    }
                    else
                    {
                        var upemp = new OLEEmpList();
                        upemp.Emp_no = empNo.ToString();
                        upemp.Cour_id = courID.ToString();
                        upemp.DOM_CREDIT = item.Field<decimal>("DOM_CREDIT");
                        upemp.LOCAL_CREDIT = item.Field<decimal>("LOCAL_CREDIT");
                        upemp.LOCAL_DLD = item.Field<decimal>("LOCAL_DLD");
                        upemp.INTL_CREDIT = item.Field<decimal>("INTL_CREDIT");
                        upemp.DomesticDlivery = item.Field<decimal>("DomesticDelivery");
                        upemp.COD = item.Field<decimal>("COD");
                        upemp.OVERNIGHT = item.Field<decimal>("OVERNIGHT");
                        upemp.YB1KG = item.Field<decimal>("YB1KG");
                        upemp.YB2KG = item.Field<decimal>("YB2KG");
                        upemp.YB5KG = item.Field<decimal>("YB5KG");
                        upemp.YB10KG = item.Field<decimal>("YB10KG");
                        upemp.YB15KG = item.Field<decimal>("YB15KG");
                        upemp.YB25KG = item.Field<decimal>("YB25KG");
                        upemp.FLAYER = item.Field<decimal>("FLAYER");
                        upemp.DETAIN = item.Field<decimal>("DETAIN");
                        upemp.OVERLAND = item.Field<decimal>("OVERLAND");
                        upemp.PREPAID = item.Field<decimal>("PREPAID");
                        upemp.LOVELINE = item.Field<decimal>("LOVELINE");
                        upemp.INTL_CASH = item.Field<decimal>("INTL_CASH");
                        upemp.MOFA_OTO = item.Field<decimal>("MOFA_OTO");
                        upemp.MOFA_OTD = item.Field<decimal>("MOFA_OTD");
                        upemp.RMS_COD = item.Field<decimal>("Rms_Cod_Booking");
                        upemp.CASH_EXP_BKG_UpTo_2Kg = item.Field<decimal>("CASH_EXP_BKG_UpTo_2Kg");
                        upemp.CASH_EXP_BKG_Above_2Kg = item.Field<decimal>("CASH_EXP_BKG_Above_2Kg");
                        upemp.CASH_Leop_BOX_Above_2Kg = item.Field<decimal>("CASH_Leop_BOX_Above_2Kg");
                        upemp.CASH_Economy_Booking = item.Field<decimal>("CASH_Economy_Booking");
                        upemp.CASH_OLE_Booking = item.Field<decimal>("CASH_OLE_Booking");
                        upemp.RetailDeduction = item.Field<decimal>("Retail_Deduction");
                        upemp.Insurance_Com = item.Field<decimal>("Insurance_Com");


                        upemp.AllInOne = item.Field<decimal>("AllInOne");
                        upemp.DocumnetCare = item.Field<decimal>("DocumnetCare");
                        upemp.MTD = item.Field<decimal>("MTD");
                        upemp.VAS = item.Field<decimal>("VAS");
                        upemp.IntlDox = item.Field<decimal>("IntlDox");
                        upemp.IntlEconomy = item.Field<decimal>("IntlEconomy");
                        upemp.IntlParcel = item.Field<decimal>("IntlParcel");
                        upemp.ONUpto1kg = item.Field<decimal>("ONUpto1kg");
                        upemp.ONAbove1kg = item.Field<decimal>("ONAbove1kg");
                        //upemp.ONUpto1kgRetailCOD = item.Field<decimal>("ONUpto1kgRetailCOD");
                        //upemp.ONAbove1kgRetailCOD = item.Field<decimal>("ONAbove1kgRetailCOD");
                        upemp.ONUpto1kgRetailCOD = item.Field<decimal?>("ONUpto1kgRetailCOD") ?? 0M;
                        upemp.ONAbove1kgRetailCOD = item.Field<decimal?>("ONAbove1kgRetailCOD") ?? 0M;
                        upemp.EconomyRetail = item.Field<decimal>("EconomyRetail");
                        upemp.YB1KGRetail = item.Field<decimal>("YB1KGRetail");
                        upemp.YB2KGRetail = item.Field<decimal>("YB2KGRetail");
                        upemp.YB5KGRetail = item.Field<decimal>("YB5KGRetail");
                        upemp.YB10KGRetail = item.Field<decimal>("YB10KGRetail");
                        upemp.YB15KGRetail = item.Field<decimal>("YB15KGRetail");
                        upemp.YB25KGRetail = item.Field<decimal>("YB25KGRetail");
                        upemp.MyCollect = item.Field<decimal>("MyCollect");
                        upemp.Attestation = item.Field<decimal>("Attestation");

                        upemp.Credit_Debit_Card = item.Field<decimal>("Credit_Debit_Card");
                        upemp.ECommerce_Zero_COD = item.Field<decimal>("ECommerce_Zero_COD");
                        upemp.Passport = item.Field<decimal>("Passport");
                        upemp.CNIC_Card = item.Field<decimal>("CNIC_Card");
                        upemp.Return_E_Com = item.Field<decimal>("Return_E_Com");
                        upemp.Pickup_Leopard = item.Field<decimal>("Pickup_Leopard");
                        upemp.COD_Bonus = item.Field<decimal>("COD_Bonus");
                        upemp.COD_Deduction = item.Field<decimal>("COD_Deduction");

                        allemps.Add(upemp);
                    }
                }

                string query = string.Empty;


                // Comment by Hammad for show all the values
                //allemps.ForEach(w => { 
                //    if (w.DOM_CREDIT + w.LOCAL_CREDIT + w.OLE_Credit_Booking > w.CEB_Upto_2KG + w.CEB_Above_2KG + w.OLE_CORP_Booking + w.ECON_Credit_Booking + w.CEB_Upto_2KG_Exis + w.CEB_Upto_2KG_New + w.CEB_Above_2Kg_Exis + + w.CEB_Above_2Kg_New + w.ECON_Credit_Booking_Exis + w.ECON_Credit_Booking_New + w.OLE_CORP_Booking_Exis + w.OLE_CORP_Booking_New + w.Project_Local_Exis + w.Project_Local_New + w.Project_Domestic_Exis + w.Project_Domestic_New)
                //    { w.CEB_Upto_2KG = w.CEB_Above_2KG = w.ECON_Credit_Booking = w.OLE_CORP_Booking = w.CEB_Upto_2KG_Exis = w.CEB_Upto_2KG_New = w.CEB_Above_2Kg_Exis = w.CEB_Above_2Kg_New = w.ECON_Credit_Booking_Exis = w.ECON_Credit_Booking_New  = w.OLE_CORP_Booking_Exis = w.OLE_CORP_Booking_New = w.Project_Local_Exis = w.Project_Local_New = w.Project_Domestic_Exis = w.Project_Domestic_New = 0; } 
                //    else { w.DOM_CREDIT = w.LOCAL_CREDIT = w.OLE_Credit_Booking = 0; } });


                query = string.Format(@"

                             INSERT INTO hr_commissionprocess
                            (Year,Month,citycode,Cour_id,emp_no,DOM_CREDIT,LOCAL_CREDIT,LOCAL_DLD,DomesticDelivery,INTL_CREDIT,
                             `OLE_Dispatch_Proper`,`OLE_Transit_Dispatch`,`OLE_Delivery_OPS`,OLE_Credit_Booking,OLE_Delivery, COD,OVERNIGHT,YB1KG,YB2KG,YB5KG,YB10KG,YB15KG,YB25KG,FLAYER,
                              DETAIN,OVERLAND,PREPAID,LOVELINE,INTL_CASH,MOFA_OTO,MOFA_OTD,Rms_Cod_Booking,CEB_UpTo_2Kg,CEB_Above_2Kg,Cor_Economy_Booking,Cor_Ole_Booking,AllInOne,DocumnetCare,MTD,VAS,IntlDox,IntlEconomy,IntlParcel,ONUpto1kg,ONAbove1kg,ONUpto1kgRetailCOD,ONAbove1kgRetailCOD,EconomyRetail,YB1KGRetail,YB2KGRetail,YB5KGRetail,YB10KGRetail,YB15KGRetail,YB25KGRetail,MyCollect,Attestation,
                                CEB_Upto_2KG_Exis,CEB_Upto_2KG_New,CEB_Above_2Kg_Exis,CEB_Above_2Kg_New,ECON_Credit_Booking_Exis,ECON_Credit_Booking_New,OLE_CORP_Booking_Exis ,OLE_CORP_Booking_New ,Project_Local_Exis ,Project_Local_New ,Project_Domestic_Exis,Project_Domestic_New,  
                             CASH_EXP_BKG_UpTo_2Kg,CASH_EXP_BKG_Above_2Kg,CASH_Leop_BOX_Above_2Kg,CASH_Economy_Booking,CASH_OLE_Booking,Insurance_Com,Retail_Deduction,

Credit_Debit_Card,ECommerce_Zero_COD,Passport,CNIC_Card,Return_E_Com,Pickup_Leopard,COD_Bonus,COD_Deduction,

`CreatedBy`,CreatedDate)  
                            VALUES
                              (
                                @Year,@Month,@citycode,@Cour_id,@emp_no,@DOM_CREDIT,@LOCAL_CREDIT,@LOCAL_DLD,@DomesticDelivery,@INTL_CREDIT,
                                @oleDispatchProper, @oleDispatchTransit,  @oleDeliveryOPS,@oleCreditBooking,@oleDelivery,@COD,@OVERNIGHT,@YB1KG,@YB2KG,@YB5KG,@YB10KG,@YB15KG,@YB25KG,@FLAYER,
                                @DETAIN,@OVERLAND,@PREPAID,@LOVELINE,@INTL_CASH,@mOTO,@mOTD,@rmsCOD, @CEB_Upto_2KG, @CEB_Above_2KG, @ECON_Credit_Booking,@OLE_CORP_Booking,@AllInOne,@DocumnetCare,@MTD,@VAS,@IntlDox,@IntlEconomy,@IntlParcel,@ONUpto1kg,@ONAbove1kg,@ONUpto1kgRetailCOD,@ONAbove1kgRetailCOD,@EconomyRetail,@YB1KGRetail,@YB2KGRetail,@YB5KGRetail,@YB10KGRetail,@YB15KGRetail,@YB25KGRetail,@MyCollect,@Attestation,
                                @CEB_Upto_2KG_Exis, @CEB_Upto_2KG_New,@CEB_Above_2Kg_Exis,@CEB_Above_2Kg_New, @ECON_Credit_Booking_Exis,@ECON_Credit_Booking_New,@OLE_CORP_Booking_Exis ,@OLE_CORP_Booking_New ,@Project_Local_Exis ,@Project_Local_New , @Project_Domestic_Exis ,@Project_Domestic_New,
                                @CASH_EB_Upto_2KG,@CASH_EB_Above_2KG, @CASH_LEOP_BOX,@CASH_Economy_BKG,@CASH_OLE_BKG,@Insurance_Com,@Retail_Deduction,

@Credit_Debit_Card,@ECommerce_Zero_COD,@Passport,@CNIC_Card,@Return_E_Com,@Pickup_Leopard,@COD_Bonus,@COD_Deduction,
@createdBy,@CreatedDate);"

    );



                // DOM_CREDIT,LOCAL_CREDIT,OLE_Credit_Booking

                await con.ExecuteAsync(query, allemps.Select(x => new
                {

                    @year = _year,
                    @month = _month,
                    @cityCode = dropDownCity.SelectedValue.ToString(),
                    @Cour_id = x.Cour_id,
                    @emp_no = x.Emp_no,
                    @DOM_CREDIT = x.DOM_CREDIT,
                    @LOCAL_CREDIT = x.LOCAL_CREDIT,
                    @LOCAL_DLD = x.LOCAL_DLD,
                    @DomesticDelivery = x.DomesticDlivery,
                    @INTL_CREDIT = x.INTL_CREDIT,
                    @oleDispatchProper = x.OLEDispatchProperAmount,
                    @oleDispatchTransit = x.OLETransitDispatchAmount,
                    @oleDeliveryOPS = x.OLEDeliveryOPSAmount,
                    @oleCreditBooking = x.OLE_Credit_Booking,
                    @oleDelivery = x.OLE_Delivery,
                    @COD = x.COD,
                    @OVERNIGHT = x.OVERNIGHT,
                    @YB1KG = x.YB1KG,
                    @YB2KG = x.YB2KG,
                    @YB5KG = x.YB5KG,
                    @YB10KG = x.YB10KG,
                    @YB15KG = x.YB15KG,
                    @YB25KG = x.YB25KG,
                    @FLAYER = x.FLAYER,
                    @DETAIN = x.DETAIN,
                    @OVERLAND = x.OVERLAND,
                    @PREPAID = x.PREPAID,
                    @LOVELINE = x.LOVELINE,
                    @INTL_CASH = x.INTL_CASH,
                    @mOTO = x.MOFA_OTO,
                    @mOTD = x.MOFA_OTD,
                    @rmsCOD = x.RMS_COD,

                    @CEB_Upto_2KG = x.CEB_Upto_2KG,
                    @CEB_Above_2KG = x.CEB_Above_2KG,
                    @ECON_Credit_Booking = x.ECON_Credit_Booking,
                    @OLE_CORP_Booking = x.OLE_CORP_Booking,

                    @AllInOne = x.AllInOne,
                    @DocumnetCare = x.DocumnetCare,
                    @MTD = x.MTD,
                    @VAS = x.VAS,
                    @IntlDox = x.IntlDox,
                    @IntlEconomy = x.IntlEconomy,
                    @IntlParcel = x.IntlParcel,
                    @ONUpto1kg = x.ONUpto1kg,
                    @ONAbove1kg = x.ONAbove1kg,
                    @ONUpto1kgRetailCOD = x.ONUpto1kgRetailCOD,
                    @ONAbove1kgRetailCOD = x.ONAbove1kgRetailCOD,
                    @EconomyRetail = x.EconomyRetail,
                    @YB1KGRetail = x.YB1KGRetail,
                    @YB2KGRetail = x.YB2KGRetail,
                    @YB5KGRetail = x.YB5KGRetail,
                    @YB10KGRetail = x.YB10KGRetail,
                    @YB15KGRetail = x.YB15KGRetail,
                    @YB25KGRetail = x.YB25KGRetail,
                    @MyCollect = x.MyCollect,
                    @Attestation = x.Attestation,

                    @CEB_Upto_2KG_Exis = x.CEB_Upto_2KG_Exis,
                    @CEB_Upto_2KG_New = x.CEB_Upto_2KG_New,
                    @CEB_Above_2Kg_Exis = x.CEB_Above_2Kg_Exis,
                    @CEB_Above_2Kg_New = x.CEB_Above_2Kg_New,
                    @ECON_Credit_Booking_Exis = x.ECON_Credit_Booking_Exis,
                    @ECON_Credit_Booking_New = x.ECON_Credit_Booking_New,
                    @OLE_CORP_Booking_Exis = x.OLE_CORP_Booking_Exis,
                    @OLE_CORP_Booking_New = x.OLE_CORP_Booking_New,
                    @Project_Local_Exis = x.Project_Local_Exis,
                    @Project_Local_New = x.Project_Local_New,
                    @Project_Domestic_Exis = x.Project_Domestic_Exis,
                    @Project_Domestic_New = x.Project_Domestic_New,

                    @CASH_EB_Upto_2KG = x.CASH_EXP_BKG_UpTo_2Kg,
                    @CASH_EB_Above_2KG = x.CASH_EXP_BKG_Above_2Kg,
                    @CASH_LEOP_BOX = x.CASH_Leop_BOX_Above_2Kg,
                    @CASH_Economy_BKG = x.CASH_Economy_Booking,
                    @CASH_OLE_BKG = x.CASH_OLE_Booking,
                    @Insurance_Com = x.Insurance_Com,
                    @Retail_Deduction = x.RetailDeduction, /*x.CodeType == 4 ? ((x.DOM_CREDIT + x.LOCAL_CREDIT + x.LOCAL_DLD + x.DomesticDlivery + x.INTL_CREDIT + x.OLEDispatchProperAmount + x.OLETransitDispatchAmount
                    + x.OLEDeliveryOPSAmount + x.OLE_Credit_Booking + x.OLE_Delivery + x.COD + x.OVERNIGHT + x.YB1KG + x.YB2KG + x.YB5KG + x.YB10KG + x.YB15KG + x.YB25KG + x.FLAYER
                    + x.DETAIN + x.OVERLAND + x.PREPAID + x.LOVELINE + x.INTL_CASH + x.MOFA_OTD + x.MOFA_OTO + x.RMS_COD + x.CEB_Upto_2KG_Exis + x.CEB_Upto_2KG_New + x.ECON_Credit_Booking + x.OLE_CORP_Booking
                    + x.CASH_EXP_BKG_Above_2Kg + x.CASH_EXP_BKG_UpTo_2Kg + x.CASH_Leop_BOX_Above_2Kg + x.CASH_Economy_Booking + x.CASH_OLE_Booking) * 2 / 100) : 0,
                    */

                    @Credit_Debit_Card = x.Credit_Debit_Card,
                    @ECommerce_Zero_COD = x.ECommerce_Zero_COD,
                    @Passport = x.Passport,
                    @CNIC_Card = x.CNIC_Card,
                    @Return_E_Com = x.Return_E_Com,
                    @Pickup_Leopard = x.Pickup_Leopard,
                    @COD_Bonus = x.COD_Bonus,
                    COD_Deduction = x.COD_Deduction,


                    @createdBy = StateHelper.userid,
                    @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),

                }), transaction: trans);


                var comadj = new List<EmpCommAdjDtl>();

                foreach (var item in allemps.GroupBy(x => x.Emp_no))
                {
                    decimal Rbi_Adj;
                    var obj = new EmpCommAdjDtl();


                    //var PerShipment   = new List<decimal> {
                    //             item.Sum(x => x.DOM_CREDIT),
                    //             item.Sum(x => x.LOCAL_CREDIT),
                    //             item.Sum(x => x.OLE_Credit_Booking),

                    //         }.Sum();

                    // var RBI   = new List<decimal> {
                    //             item.Sum(x => x.CEB_Upto_2KG_Exis),
                    //             item.Sum(x => x.CEB_Upto_2KG_New),
                    //             item.Sum(x => x.ECON_Credit_Booking),
                    //             item.Sum(x => x.OLE_CORP_Booking),

                    //         }.Sum();



                    var total = new List<decimal> {
                                item.Sum(x => x.DOM_CREDIT),
                                item.Sum(x => x.LOCAL_CREDIT),
                                item.Sum(x => x.OLE_Credit_Booking),
                                item.Sum(x => x.LOCAL_DLD),
                                item.Sum(x => x.INTL_CREDIT),
                                item.Sum(x => x.DomesticDlivery),
                                item.Sum(x => x.COD),
                                item.Sum(x => x.OVERNIGHT),
                                item.Sum(x => x.YB1KG),
                                item.Sum(x => x.YB2KG),
                                item.Sum(x => x.YB5KG),
                                item.Sum(x => x.YB10KG),
                                item.Sum(x => x.YB15KG),
                                item.Sum(x => x.YB25KG),
                                item.Sum(x => x.FLAYER),
                                item.Sum(x => x.DETAIN),
                                item.Sum(x => x.OVERLAND),
                                item.Sum(x => x.PREPAID),
                                item.Sum(x => x.LOVELINE),
                                item.Sum(x => x.INTL_CASH),
                                item.Sum(x => x.OLEDeliveryOPSAmount),
                                item.Sum(x => x.OLEDispatchProperAmount),
                                item.Sum(x => x.OLETransitDispatchAmount),
                                item.Sum(x => x.OLE_Delivery),
                                item.Sum(x => x.MOFA_OTO),
                                item.Sum(x => x.MOFA_OTD),
                                item.Sum(x => x.RMS_COD),

                                item.Sum(x => x.CEB_Upto_2KG),
                                item.Sum(x => x.CEB_Above_2KG),
                                item.Sum(x => x.ECON_Credit_Booking),
                                item.Sum(x => x.OLE_CORP_Booking),


                                item.Sum(x => x.AllInOne),
                                item.Sum(x => x.DocumnetCare),
                                item.Sum(x => x.MTD),
                                item.Sum(x => x.VAS),
                                item.Sum(x => x.IntlDox),
                                item.Sum(x => x.IntlEconomy),
                                item.Sum(x => x.IntlParcel),
                                item.Sum(x => x.ONUpto1kg),
                                item.Sum(x => x.ONAbove1kg),
                                item.Sum(x => x.ONUpto1kgRetailCOD),
                                item.Sum(x => x.ONAbove1kgRetailCOD),
                                item.Sum(x => x.EconomyRetail),
                                item.Sum(x => x.YB1KGRetail),
                                item.Sum(x => x.YB2KGRetail),
                                item.Sum(x => x.YB5KGRetail),
                                item.Sum(x => x.YB10KGRetail),
                                item.Sum(x => x.YB15KGRetail),
                                item.Sum(x => x.YB25KGRetail),
                                item.Sum(x => x.MyCollect),
                                item.Sum(x => x.Attestation),
                                item.Sum(x => x.Insurance_Com),

                                item.Sum(x => x.CEB_Upto_2KG_Exis),
                                item.Sum(x => x.CEB_Upto_2KG_New),
                                item.Sum(x => x.CEB_Above_2Kg_Exis),
                                item.Sum(x => x.CEB_Above_2Kg_New),
                                item.Sum(x => x.ECON_Credit_Booking_Exis),
                                item.Sum(x => x.ECON_Credit_Booking_New ),
                                item.Sum(x => x.OLE_CORP_Booking_Exis ),
                                item.Sum(x => x.OLE_CORP_Booking_New ),
                                item.Sum(x => x.Project_Local_Exis ),
                                item.Sum(x => x.Project_Local_New ),
                                item.Sum(x => x.Project_Domestic_Exis ),
                                item.Sum(x => x.Project_Domestic_New ),

                                item.Sum(x => x.CASH_EXP_BKG_UpTo_2Kg),
                                item.Sum(x => x.CASH_EXP_BKG_Above_2Kg),
                                item.Sum(x => x.CASH_Leop_BOX_Above_2Kg),
                                item.Sum(x => x.CASH_Economy_Booking),
                                item.Sum(x => x.CASH_OLE_Booking),

                                item.Sum(x => x.Credit_Debit_Card),
                                item.Sum(x => x.ECommerce_Zero_COD),
                                item.Sum(x => x.Passport),
                                item.Sum(x => x.CNIC_Card),
                                item.Sum(x => x.Return_E_Com),
                                item.Sum(x => x.Pickup_Leopard),
                                item.Sum(x => x.COD_Bonus),
                                item.Sum(x => x.COD_Deduction),


                            }.Sum();


                    // For Greater than 100k RBI
                    var RBI_total = new List<decimal> {
                        item.Sum(x => x.DOM_CREDIT),
                        item.Sum(x => x.LOCAL_CREDIT),
                        item.Sum(x => x.OLE_Credit_Booking),
                        item.Sum(x => x.CEB_Upto_2KG),
                        item.Sum(x => x.CEB_Above_2KG),
                        item.Sum(x => x.ECON_Credit_Booking),
                        item.Sum(x => x.OLE_CORP_Booking),
                        item.Sum(x => x.CEB_Upto_2KG_Exis),
                        item.Sum(x => x.CEB_Upto_2KG_New),
                        item.Sum(x => x.CEB_Above_2Kg_Exis),
                        item.Sum(x => x.CEB_Above_2Kg_New),
                        item.Sum(x => x.ECON_Credit_Booking_Exis),
                        item.Sum(x => x.ECON_Credit_Booking_New),
                        item.Sum(x => x.OLE_CORP_Booking_Exis),
                        item.Sum(x => x.OLE_CORP_Booking_New),
                        item.Sum(x => x.Project_Local_Exis),
                        item.Sum(x => x.Project_Local_New),
                        item.Sum(x => x.Project_Domestic_Exis),
                        item.Sum(x => x.Project_Domestic_New),
                    }.Sum();




                    // total = total + ( RBI > PerShipment ? RBI : PerShipment );


                    if (total > 0 && total < 1500 && item.FirstOrDefault().IsEligible)
                    {
                        int workingDAys = item.FirstOrDefault().WD;
                        if (workingDAys > 0)
                        {
                            decimal famount = Convert.ToDecimal(1500) / System.Convert.ToDecimal(25) * item.FirstOrDefault().WD;
                            famount = famount > 1500 ? 1500 : famount;
                            if (famount > total)
                            {

                                decimal adjustmentAmount = famount - total;
                                var obj1 = new EmpCommAdjDtl();
                                obj1.Emp_No = item.Key;
                                obj1.Amount = adjustmentAmount;
                                obj1.Year = _year;
                                obj1.Month = _month;
                                obj1.CreatedBy = StateHelper.userid;
                                obj1.City_Code = dropDownCity.SelectedValue.ToString();
                                comadj.Add(obj1);
                            }
                        }

                    }

                    // For Greater than 100k RBI
                    if (RBI_total > 100000)
                    {
                        //int workingDAys = item.FirstOrDefault().WD;
                        //if (workingDAys > 0)
                        //{
                        decimal famount = Convert.ToDecimal(1500) / System.Convert.ToDecimal(25) * item.FirstOrDefault().WD;
                        //famount = famount > 1500 ? 1500 : famount;
                        //if (famount > total)
                        //{
                        Rbi_Adj = (RBI_total - 100000) * -1;
                        decimal adjustmentAmount = Rbi_Adj;
                        var obj1 = new EmpCommAdjDtl();
                        obj1.Emp_No = item.Key;
                        obj1.Amount = adjustmentAmount;
                        obj1.Year = _year;
                        obj1.Month = _month;
                        obj1.CreatedBy = StateHelper.userid;
                        obj1.City_Code = dropDownCity.SelectedValue.ToString();
                        comadj.Add(obj1);
                        //}
                        // }

                    }
                }


                query = @"DELETE FROM `lcs_hr`.`hr_empcommadjdtl` WHERE `Year` = @year AND `Month` = @month AND `City_Code` = @city AND Adjusment_Type_id NOT IN (1,2);";
                await con.ExecuteAsync(query, new { @year = _year, @month = _month, @city = dropDownCity.SelectedValue.ToString() }, transaction: trans);

                query = @"INSERT INTO `lcs_hr`.`hr_empcommadjdtl` (
                          `Year`,
                          `Month`,
                          `Emp_No`,
                          `Amount`,
                          `CreatedBy`,
                          `City_Code`
                        )
                        VALUES
                          (
                            @Year,
                            @Month,
                            @Emp_No,
                            @Amount,
                            @CreatedBy,
                            @City_Code
                          );";
                await con.ExecuteAsync(query, comadj, transaction: trans);

                trans.Commit();
                await con.CloseAsync();

            }
            catch (Exception ex)
            {
                trans.Rollback();
                con.CloseAsync().Wait();
                throw ex;
            }
        }



        return true;

    }


    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();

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

    protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        getCity();
    }
}


public class CommissionRequest
{
    public List<CommissionParam> param { get; set; }
}

public class CommissionParam
{
    public string emp_code { get; set; }
    public string emp_route_code { get; set; }
    public string commission_name { get; set; }
    public string month { get; set; }
    public string year { get; set; }
    public decimal amount { get; set; }

}

public class OLECommission
{
    public int GlLocationId { get; set; }
    public decimal oleCommission { get; set; }
    public int RateID { get; set; }
    public string CourierID { get; set; }
    public string Emp_No { get; set; }
}


public class EmpCommAdjDtl
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string Emp_No { get; set; }
    public decimal Amount { get; set; }
    public string CreatedBy { get; set; }
    public string City_Code { get; set; }
}

//old Model
//public class OLEEmpList
//{
//    public int LocationId { get; set; }
//    public string Emp_no { get; set; }
//    public int WD { get; set; }
//    public bool IsEligible { get; set; }
//    public string Courier_Dept { get; set; }

//    public decimal OLEDispatchProperAmount { get; set; }
//    public decimal OLETransitDispatchAmount { get; set; }
//    public decimal OLEDeliveryOPSAmount { get; set; }
//    public string Cour_id { get; set; }
//    public int CodeType { get; set; }
//    public decimal DOM_CREDIT { get; set; }
//    public decimal LOCAL_CREDIT { get; set; }
//    public decimal LOCAL_DLD { get; set; }
//    public decimal DomesticDlivery { get; set; }
//    public decimal INTL_CREDIT { get; set; }
//    public decimal COD { get; set; }
//    public decimal OVERNIGHT { get; set; }
//    public decimal YB1KG { get; set; }
//    public decimal YB2KG { get; set; }
//    public decimal YB5KG { get; set; }
//    public decimal YB10KG { get; set; }
//    public decimal YB15KG { get; set; }
//    public decimal YB25KG { get; set; }
//    public decimal FLAYER { get; set; }
//    public decimal DETAIN { get; set; }
//    public decimal OVERLAND { get; set; }
//    public decimal PREPAID { get; set; }
//    public decimal LOVELINE { get; set; }
//    public decimal INTL_CASH { get; set; }
//    public decimal MOFA_OTO { get; set; }
//    public decimal MOFA_OTD { get; set; }
//    public decimal RMS_COD { get; set; }

//    public decimal OLE_Credit_Booking { get; set; }
//    public decimal OLE_Delivery { get; set; }
//    public decimal CEB_Upto_2KG { get; set; }
//    public decimal CEB_Above_2KG { get; set; }
//    public decimal ECON_Credit_Booking { get; set; }
//    public decimal OLE_CORP_Booking { get; set; }

//    public decimal CASH_EXP_BKG_UpTo_2Kg { get; set; }
//    public decimal CASH_EXP_BKG_Above_2Kg { get; set; }
//    public decimal CASH_Leop_BOX_Above_2Kg { get; set; }
//    public decimal CASH_Economy_Booking { get; set; }
//    public decimal CASH_OLE_Booking { get; set; }


//    public decimal Adjustment { get; set; }
//    public int CommissionId { get; set; }
//    public decimal RetailDeduction { get; set; }
//    public decimal Insurance_Com { get; set; }


//    public decimal CEB_Upto_2KG_Exis { get; set; }
//    public decimal CEB_Upto_2KG_New { get; set; }
//    public decimal CEB_Above_2Kg_Exis { get; set; }
//    public decimal CEB_Above_2Kg_New { get; set; }
//    public decimal ECON_Credit_Booking_Exis { get; set; }
//    public decimal ECON_Credit_Booking_New { get; set; }
//    public decimal OLE_CORP_Booking_Exis { get; set; }
//    public decimal OLE_CORP_Booking_New { get; set; }
//    public decimal Project_Local_Exis { get; set; }
//    public decimal Project_Local_New { get; set; }
//    public decimal Project_Domestic_Exis { get; set; }
//    public decimal Project_Domestic_New { get; set; }


//}

public class OLEEmpList
{
    public int LocationId { get; set; }
    public string Emp_no { get; set; }
    public int WD { get; set; }
    public bool IsEligible { get; set; }
    public string Courier_Dept { get; set; }

    public decimal OLEDispatchProperAmount { get; set; }
    public decimal OLETransitDispatchAmount { get; set; }
    public decimal OLEDeliveryOPSAmount { get; set; }
    public string Cour_id { get; set; }
    public int CodeType { get; set; }
    public decimal DOM_CREDIT { get; set; }
    public decimal LOCAL_CREDIT { get; set; }
    public decimal LOCAL_DLD { get; set; }
    public decimal DomesticDlivery { get; set; }
    public decimal INTL_CREDIT { get; set; }
    public decimal COD { get; set; }
    public decimal OVERNIGHT { get; set; }
    public decimal YB1KG { get; set; }
    public decimal YB2KG { get; set; }
    public decimal YB5KG { get; set; }
    public decimal YB10KG { get; set; }
    public decimal YB15KG { get; set; }
    public decimal YB25KG { get; set; }
    public decimal FLAYER { get; set; }
    public decimal DETAIN { get; set; }
    public decimal OVERLAND { get; set; }
    public decimal PREPAID { get; set; }
    public decimal LOVELINE { get; set; }
    public decimal INTL_CASH { get; set; }
    public decimal MOFA_OTO { get; set; }
    public decimal MOFA_OTD { get; set; }
    public decimal RMS_COD { get; set; }

    public decimal CEB_Upto_2KG { get; set; }
    public decimal CEB_Above_2KG { get; set; }
    public decimal ECON_Credit_Booking { get; set; }
    public decimal OLE_CORP_Booking { get; set; }


    public decimal OLE_Credit_Booking { get; set; }
    public decimal OLE_Delivery { get; set; }

    public decimal CEB_Upto_2KG_Exis { get; set; }
    public decimal CEB_Upto_2KG_New { get; set; }
    public decimal CEB_Above_2Kg_Exis { get; set; }
    public decimal CEB_Above_2Kg_New { get; set; }
    public decimal ECON_Credit_Booking_Exis { get; set; }
    public decimal ECON_Credit_Booking_New { get; set; }
    public decimal OLE_CORP_Booking_Exis { get; set; }
    public decimal OLE_CORP_Booking_New { get; set; }
    public decimal Project_Local_Exis { get; set; }
    public decimal Project_Local_New { get; set; }
    public decimal Project_Domestic_Exis { get; set; }
    public decimal Project_Domestic_New { get; set; }





    public decimal CASH_EXP_BKG_UpTo_2Kg { get; set; }
    public decimal CASH_EXP_BKG_Above_2Kg { get; set; }
    public decimal CASH_Leop_BOX_Above_2Kg { get; set; }
    public decimal CASH_Economy_Booking { get; set; }
    public decimal CASH_OLE_Booking { get; set; }


    public decimal Adjustment { get; set; }
    public int CommissionId { get; set; }
    public decimal RetailDeduction { get; set; }
    public decimal Insurance_Com { get; set; }
    public decimal AllInOne { get; set; }
    public decimal DocumnetCare { get; set; }
    public decimal MTD { get; set; }
    public decimal VAS { get; set; }
    public decimal IntlDox { get; set; }
    public decimal IntlEconomy { get; set; }
    public decimal IntlParcel { get; set; }
    public decimal ONUpto1kg { get; set; }
    public decimal ONAbove1kg { get; set; }
    public decimal ONUpto1kgRetailCOD { get; set; }
    public decimal ONAbove1kgRetailCOD { get; set; }
    public decimal EconomyRetail { get; set; }
    public decimal YB1KGRetail { get; set; }
    public decimal YB2KGRetail { get; set; }
    public decimal YB5KGRetail { get; set; }
    public decimal YB10KGRetail { get; set; }
    public decimal YB15KGRetail { get; set; }
    public decimal YB25KGRetail { get; set; }
    public decimal MyCollect { get; set; }
    public decimal Attestation { get; set; }



    public decimal Credit_Debit_Card { get; set; }
    public decimal ECommerce_Zero_COD { get; set; }
    public decimal Passport { get; set; }
    public decimal CNIC_Card { get; set; }
    public decimal Return_E_Com { get; set; }
    public decimal Pickup_Leopard { get; set; }
    public decimal COD_Bonus { get; set; }
    public decimal COD_Deduction { get; set; }



}

