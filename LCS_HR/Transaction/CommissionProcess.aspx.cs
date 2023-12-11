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
using System.Net.Http;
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
                ValidatePage(con);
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
                    locationIDs +=  item.ToString()  + ",";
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

                      //  var sessionID = LCS.GetOddoDBSessionID("http://159.138.89.60:8068/web/session/authenticate", @"{""params"": {""db"": ""Final-Testing"",""login"": ""admin"",""password"": ""admin""}}");
                      //  PushCommissionToOddo("http://159.138.89.60:8068/api/create_commission", sessionID, _month, _year, dropDownCity.SelectedValue.ToString());
                        string confirmationQuery = @"INSERT INTO `hr_acknowledgment` VALUES(3," + StateHelper.userid + ",Now()," + chkBS + "," + chkAtt + ","+ chkAl + ",NULL)";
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

                message("Commission Process Execute Successfully! "+ responseText, false);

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


    private  void PushCommissionToOddo(string URL,string SessionID, int month, int year, string ciytID)
    {
 
        try
        {
          
            using (var con = DAL.GetConnection())
            {
                var rs = con.Query<CommissionParam>($@"CALL SP_GetCommissionForOddo({month},{year},'{ciytID}');"); 
                CommissionRequest commissionRequest;
                var partionList = LCS.partition(rs.AsList(), 500);        
                foreach (var item in partionList)
                {
                    commissionRequest = new CommissionRequest();
                    commissionRequest.param = item;
                    string json = JsonConvert.SerializeObject(commissionRequest);
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(URL);
                    request.ContentType = "application/json";
                    request.Headers.Add("Cookie", SessionID);
                    request.Method = "POST";
                    byte[] requestBody = Encoding.UTF8.GetBytes(json);
                    request.ContentLength = requestBody.Length;
                    Stream requestStream = request.GetRequestStream();
                    requestStream.Write(requestBody, 0, requestBody.Length);
                    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                    if(response.StatusCode==HttpStatusCode.OK)
                    {
                        Stream responseStream = response.GetResponseStream();
                        if (responseStream != null)
                        {
                            StreamReader reader = new StreamReader(responseStream);
                            responseText = reader.ReadToEnd();
                        
                        }
                    }
                    else
                    {
                        throw new ArgumentException("Error while pussing data to oddo :"+response.StatusCode);
                    }
                    
                }
            }
           
        }
        catch (Exception ex)
        {
            throw ex;
        }

      


    }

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
        decimal InsuranceCom = 0;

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
            // Domestic Credit
            qry.Append("SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID = 6 AND YEAR = " + _year + " AND MONTH = " + _month + " AND  `GlLocationId` IN (" + locationIDs.TrimEnd(',') + "); ");
            // Local Credit
            qry.Append("SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID = 7 AND YEAR = " + _year + " AND MONTH = " + _month + " AND  `GlLocationId` IN (" + locationIDs.TrimEnd(',') + "); ");
            // International
            qry.Append("SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID = 8 AND YEAR = " + _year + " AND MONTH = " + _month + " AND  `GlLocationId` IN (" + locationIDs.TrimEnd(',') + "); ");
            // Dummy
            qry.Append("SELECT 1;");

            // COD Commission           
            qry.Append("SELECT Cour_id, City, Commission FROM hr_codcommission WHERE YEAR=@year AND MONTH=@month and city=@city; ");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // OVERNIGHT
            qry.Append("SELECT hcc.cour_id, IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (17,9,40,41) GROUP BY hcc.cour_id, Zone,Service ;");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // YELLOWBOX 1KG
            qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 1001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '21' GROUP BY hcc.cour_id, Zone,Service ;");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // YELLOWBOX 2KG
            qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 2001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '22' GROUP BY hcc.cour_id, Zone,Service ;");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // YELLOWBOX 5KG
            qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 5001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '23' GROUP BY hcc.cour_id, Zone,Service ;");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // YELLOWBOX 10KG
            qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 10001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '24' GROUP BY hcc.cour_id, Zone,Service ;");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // YELLOWBOX 25KG
            qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 25001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '25' GROUP BY hcc.cour_id, Zone,Service ;");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // FLAYER
            qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id='20' GROUP BY hcc.cour_id, Zone,Service ;");
          
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // ECONOMY + Detain25
            qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (2,39,43,33,42) GROUP BY hcc.cour_id, Zone,Service ;");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // OVERLAND
            qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 10001, 'KG', 'ADDKG') AS Service,hcc.Overland_Zone zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (3,8,38) GROUP BY hcc.cour_id, Zone,Service ;");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // PREPAID
            qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 251, '250GM', '500GM') AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local','Outstation') AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id ='26' GROUP BY hcc.cour_id, Zone,Service ;");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // LOVELINE
           // qry.Append("SELECT hcc.cour_id,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id ='4' GROUP BY hcc.cour_id;");
            //Per Packet Query
            qry.Append("SELECT hcc.cour_id,hcc.Net_Amt AS amount,hcc.Insurance_Comm AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id ='4';");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // INTERNATIONAL / STUDENT EXPRESS
            //Per Packet Query
            qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,hcc.cn_number as cn_numbers,hcc.Net_Amt AS  amount,hcc.Insurance_Comm AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (6,7,34,47); ");
            qry.Append($@"SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID in (11) AND YEAR = {_year} AND MONTH = {_month}  AND `GlLocationId` IN ({locationIDs.TrimEnd(',')});");
            qry.Append($@"SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID in (12) AND YEAR = {_year} AND MONTH = {_month}  AND `GlLocationId` IN ({locationIDs.TrimEnd(',')});");

            // Mofa Office to Office
            qry.Append($@" SELECT hcc.cour_id,'MOFA OFFICE TO OFFICE' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                            IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone
                            ,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com
                            FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date 
                            BETWEEN @todate AND @fromdate AND hcc.Shipment_id =27 GROUP BY hcc.cour_id, Zone ;");
            // Mofa Office to DoorStep
            qry.Append($@" SELECT hcc.cour_id,'MOFA OFFICE TO DOORSTEP' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                            IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone
                            ,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com
                        FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date 
                            BETWEEN @todate AND @fromdate AND hcc.Shipment_id =28 GROUP BY hcc.cour_id, Zone ;");
            // YELLOWBOX 15KG
            qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = 32 GROUP BY hcc.cour_id, Zone,Service ;");

            //rms cod booking 
           // qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id,'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Net_Amt) amount, SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = 99 GROUP BY hcc.cour_id, Zone,Service; ");
            qry.Append($@"SELECT hcc.cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id,'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Net_Amt) amount, SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = {stationid} AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = 99 GROUP BY hcc.cour_id, Zone,Service; ");

            // RBI_CashExpressBooking
            qry.Append("SELECT hcc.cour_id,(CASE WHEN(hcc.Shipment_id IN(20, 17, 18, 19, 9, 40, 41) AND(hcc.weight / 1000) <= 2) THEN 79 WHEN(hcc.Shipment_id IN(20, 17, 18, 19, 9, 40, 41) AND(hcc.weight / 1000) > 2) THEN 80 ELSE 0 END)  AS RateID , SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (20,17,18,19,9,40,41) GROUP BY hcc.cour_id, RateID ;");
            //RBI CASH LEOPARDS BOX Booking Above 2 KG
            qry.Append("SELECT hcc.cour_id, 81  AS RateID,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (23,24,25,32) GROUP BY hcc.cour_id, RateID ;");

            //RBI CASH ECONOMY Booking
            qry.Append("SELECT hcc.cour_id, 82  AS RateID,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (2,33,39,42,43) GROUP BY hcc.cour_id, RateID ;");
            //RBI CASH OVERLAND Booking
            qry.Append("SELECT hcc.cour_id, 83  AS RateID,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (3,8,38) GROUP BY hcc.cour_id, RateID ;");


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
                InsuranceCom = 0;
            tempIncAmt = 0;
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


         
            if (!new List<int> { 4,10,11 }.Contains(codetype) && !IsRbiExclude)
            {
                //RBI CASh Express Booking
                drr = Ds.Tables["RBI_CashExpressBooking"].Select("cour_id = '" + dr["RouteCode"] + "'");
                if (drr.Count() > 0)
                {



                    foreach (DataRow drt in drr)
                    {
                        switch (Convert.ToInt32(drt["RateID"]))
                        {
                            case 79:
                                CASH_EXP_BKG_UpTo_2Kg += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 79).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
                                break;

                            case 80:
                                CASH_EXP_BKG_Above_2Kg += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 80).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
                                break;
                        }

                    }
                }
            }
            else 
            {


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
                                overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_500_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_500_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_500_OTHER"])) / 100;
                            }
                        }
                        else if (drt["Service"].ToString() == "1KG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_KG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_KG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_KG_OTHER"])) / 100;
                            }
                        }
                        else if (drt["Service"].ToString() == "ADDKG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_AKG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_AKG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                overnight += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_ON_AKG_OTHER"])) / 100;
                            }

                        }
                        // overnight += (Convert.ToDecimal(drt["Ins_Com"]));
                        tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                        InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
                    }
                    if (codetype == 4)
                    {
                        retailDeduction += (overnight+tempIncAmt) * 2 / 100;
                    }
                    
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
                                Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_500_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_500_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_500_OTHER"])) / 100;
                            }
                        }
                        else if (drt["Service"].ToString() == "1KG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_KG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_KG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_KG_OTHER"])) / 100;
                            }
                        }
                        else if (drt["Service"].ToString() == "ADDKG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_AKG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_AKG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                Flayers += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_FL_AKG_OTHER"])) / 100;
                            }

                        }
                        // Flayers += (Convert.ToDecimal(drt["Ins_Com"]));
                        tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                        InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
                    }
                    if (codetype == 4)
                    {
                        retailDeduction += (Flayers+tempIncAmt) * 2 / 100;
                    }
                }
             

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
                                YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_1KG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_1KG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_1KG_OTHER"])) / 100;
                            }
                        }
                        else if (drt["Service"].ToString() == "ADDKG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A1KG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A1KG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A1KG_OTHER"])) / 100;
                            }
                        }
                    //YB1KG += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));

                }
                if (codetype == 4)
                {
                    retailDeduction += (YB1KG+tempIncAmt) * 2 / 100;
                }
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
                                YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_2KG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_2KG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_2KG_OTHER"])) / 100;
                            }
                        }
                        else if (drt["Service"].ToString() == "ADDKG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A2KG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A2KG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A2KG_OTHER"])) / 100;
                            }
                        }
                    //YB2KG += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));

                }
                if (codetype == 4)
                {
                    retailDeduction += (YB2KG+tempIncAmt) * 2 / 100;
                }
            }
                drr = null;

            if (!new List<int> { 4, 10, 11 }.Contains(codetype) && !IsRbiExclude)
            {
                // RBI RBI_Cash_LEOPARDS_BOX_Booking_Above2KG
                drr = Ds.Tables["RBI_Cash_LEOPARDS_BOX_Booking_Above2KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
                if (drr.Count() > 0)
                {
                    foreach (DataRow drt in drr)
                    {
                        CASH_Leop_BOX_Above_2Kg += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 81).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
                    }

                }
                drr = null;
            }
            else
            {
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
                                YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_5KG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_5KG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_5KG_OTHER"])) / 100;
                            }
                        }
                        else if (drt["Service"].ToString() == "ADDKG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A5KG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A5KG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                YB5KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A5KG_OTHER"])) / 100;
                            }
                        }
                        // YB5KG += (Convert.ToDecimal(drt["Ins_Com"]));
                        tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                        InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
                    }
                    if (codetype == 4)
                    {
                        retailDeduction += (YB5KG+tempIncAmt) * 2 / 100;
                    }
                }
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
                                YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_10KG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_10KG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_10KG_OTHER"])) / 100;
                            }
                        }
                        else if (drt["Service"].ToString() == "ADDKG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A10KG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A10KG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                YB10KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A10KG_OTHER"])) / 100;
                            }
                        }
                        // YB10KG += (Convert.ToDecimal(drt["Ins_Com"]));
                        tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                        InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
                    }
                    if (codetype == 4)
                    {
                        retailDeduction += (YB10KG+tempIncAmt) * 2 / 100;
                    }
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
                                YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_15KG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                            YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_15KG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                            YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_15KG_OTHER"])) / 100;
                            }
                        }
                        else if (drt["Service"].ToString() == "ADDKG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                            YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A15KG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                            YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A15KG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                            YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A15KG_OTHER"])) / 100;
                            }
                        }
                        // YB15KG += (Convert.ToDecimal(drt["Ins_Com"]));
                        tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                        InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
                    }
                    if (codetype == 4)
                    {
                        retailDeduction += (YB15KG+tempIncAmt) * 2 / 100;
                    }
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
                                YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_25KG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_25KG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_25KG_OTHER"])) / 100;
                            }
                        }
                        else if (drt["Service"].ToString() == "ADDKG")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A25KG_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Same Zone")
                            {
                                YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A25KG_SAME"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Other Zone")
                            {
                                YB25KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A25KG_OTHER"])) / 100;
                            }
                        }
                        // YB25KG += (Convert.ToDecimal(drt["Ins_Com"]));
                        tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                        InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
                    }
                    if (codetype == 4)
                    {
                        retailDeduction += (YB25KG +tempIncAmt) * 2 / 100;
                    }
                }
                drr = null;

            }

          
          
          
            // RBI
            if (!new List<int> { 4, 10, 11 }.Contains(codetype) && !IsRbiExclude)
            {
                drr = Ds.Tables["RBI_ECONOMY_BOOKING"].Select("cour_id = '" + dr["RouteCode"] + "'");
                if (drr.Count() > 0)
                {
                    foreach (DataRow drt in drr)
                    {
                        CASH_Economy_Booking += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 82).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
                    }
                }
            }
            else
            {
                drr = Ds.Tables["ECONOMY"].Select("cour_id = '" + dr["RouteCode"] + "'");
                if (drr.Count() > 0)
                {
                    tempIncAmt = 0;
                    foreach (DataRow drt in drr)
                    {
                        if (drt["Service"].ToString() == "KG")
                        {
                            Detain += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_EC_5KG_ALL"])) / 100;
                        }
                        else if (drt["Service"].ToString() == "ADDKG")
                        {
                            Detain += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_EC_AKG_ALL"])) / 100;
                        }
                        //Detain += (Convert.ToDecimal(drt["Ins_Com"]));
                        tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                        InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
                    }
                    if (codetype == 4)
                    {
                        retailDeduction += (Detain+tempIncAmt) * 2 / 100;
                    }
                }

            }
               
                drr = null;

            // RBI



            if (!new List<int> { 4, 10, 11 }.Contains(codetype) && !IsRbiExclude)
            {

                drr = Ds.Tables["RBI_OLE_BOOKING"].Select("cour_id = '" + dr["RouteCode"] + "'");
                if (drr.Count() > 0)
                {
                    foreach (DataRow drt in drr)
                    {
                        CASH_OLE_Booking += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates_new.AsEnumerable().Where(r => r.Field<int>("RateID") == 83).Select(o => o.Field<decimal>("Rate")).FirstOrDefault()) / 100);
                    }
                }

            }
            else
            {
                drr = Ds.Tables["OVERLAND"].Select("cour_id = '" + dr["RouteCode"] + "'");
                if (drr.Count() > 0)
                {
                    tempIncAmt = 0;
                    foreach (DataRow drt in drr)
                    {
                        if (drt["Service"].ToString() == "KG")
                        {
                            Overland += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_OL_ZONEA"])) / 100;

                        }
                        else if (drt["Service"].ToString() == "ADDKG")
                        {
                            Overland += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_OL_ZONEA"])) / 100;

                        }
                        //Overland += (Convert.ToDecimal(drt["Ins_Com"]));
                        tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                        InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
                    }
                    if (codetype == 4)
                    {
                        retailDeduction += (Overland +tempIncAmt) * 2 / 100;
                    }
                }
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
                                Prepaid += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_PP_250_OTHER"])) / 100;
                            }
                        }
                        else if (drt["Service"].ToString() == "500GM")
                        {
                            if (drt["zone"].ToString() == "Local")
                            {
                                Prepaid += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_PP_500_LCL"])) / 100;
                            }
                            else if (drt["zone"].ToString() == "Outstation")
                            {
                                Prepaid += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_PP_500_OTHER"])) / 100;
                            }
                        }
                    // Prepaid += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
                }
                if (codetype == 4)
                {
                    retailDeduction += (Prepaid+tempIncAmt) * 2 / 100;
                }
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
                        if (((Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL"])) / 100) > Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL_FIX"]))
                        Loveline += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL"])) / 100;
                        Loveline += Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL_FIX"]);
                    // Loveline += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));

                }
                if (codetype == 4)
                {
                    retailDeduction += (Loveline+tempIncAmt) * 2 / 100;
                }
            }
                drr = null;

                drr = Ds.Tables["INTERNATIONAL"].Select("cour_id = '" + dr["RouteCode"] + "'");
                if (drr.Count() > 0)
                {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                    {
                        if (((Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL"])) / 100) > Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL_FIX"]))
                            INTL_Cash += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL"])) / 100;
                        INTL_Cash += Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL_FIX"]);
                    //  INTL_Cash += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
                }
                if (codetype == 4)
                {
                    retailDeduction += (INTL_Cash+tempIncAmt) * 2 / 100;
                }
            }
            drr = Ds.Tables["MOFA_OFFICE_TO_OFFICE"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    MOTO += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["MofaOTO"])) / 100;
                    // MOTO += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
                }
                if (codetype == 4)
                {
                    retailDeduction += (MOTO+tempIncAmt) * 2 / 100;
                }
            }
            drr = Ds.Tables["MOFA_OFFICE_TO_DOORSTEP"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                    MOTD += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["MofaOTD"])) / 100;
                    //MOTD += (Convert.ToDecimal(drt["Ins_Com"]));
                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
                }
                if (codetype == 4)
                {
                    retailDeduction += (MOTD+tempIncAmt) * 2 / 100;
                }
            }

            drr = null;

            drr = Ds.Tables["rmsCodBooking"].Select("cour_id = '" + dr["RouteCode"] + "'");
            if (drr.Count() > 0)
            {
                tempIncAmt = 0;
                foreach (DataRow drt in drr)
                {
                   
                    rsmCod += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["Rms_Cod_Booking"])) / 100;
                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
                    InsuranceCom += (Convert.ToDecimal(drt["Ins_Com"]));
                }
                if (codetype == 4)
                {
                    retailDeduction += (rsmCod+tempIncAmt) * 2 / 100;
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
                row["CASH_EXP_BKG_UpTo_2Kg"] =CASH_EXP_BKG_UpTo_2Kg;
                row["CASH_EXP_BKG_Above_2Kg"] = CASH_EXP_BKG_Above_2Kg;
                row["CASH_Leop_BOX_Above_2Kg"] = CASH_Leop_BOX_Above_2Kg;
                row["CASH_Economy_Booking"] = CASH_Economy_Booking;
                row["CASH_OLE_Booking"] = CASH_OLE_Booking;
                row["Insurance_Com"] = InsuranceCom;
               row["Retail_Deduction"] = 0; //retailDeduction;
            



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
                        WHERE  ifnull(rt.CodeType,0) NOT IN (3,10,11) AND YEAR = @year AND MONTH = @month AND RateId in (75,76,77,78,8) AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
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
                        CEB_Upto_2KG = item.RateID == 75 ? item.oleCommission : 0,
                        CEB_Above_2KG = item.RateID == 76 ? item.oleCommission : 0,
                        ECON_Credit_Booking = item.RateID == 77 ? item.oleCommission : 0,
                        OLE_CORP_Booking = item.RateID == 78 ? item.oleCommission : 0,
                        INTL_CREDIT = item.RateID == 8 ? item.oleCommission : 0,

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
                    if (courID=="30073")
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
                        allemps.Add(upemp);
                    }
                }

                string query = string.Empty;
          

                allemps.ForEach(w => { if (w.DOM_CREDIT + w.LOCAL_CREDIT + w.OLE_Credit_Booking > w.CEB_Upto_2KG + w.CEB_Above_2KG + w.OLE_CORP_Booking + w.ECON_Credit_Booking) { w.CEB_Upto_2KG = w.CEB_Above_2KG = w.ECON_Credit_Booking = w.OLE_CORP_Booking = 0; } else { w.DOM_CREDIT = w.LOCAL_CREDIT = w.OLE_Credit_Booking = 0; } });


                query = string.Format(@"

                             INSERT INTO hr_commissionprocess
                            (Year,Month,citycode,Cour_id,emp_no,DOM_CREDIT,LOCAL_CREDIT,LOCAL_DLD,DomesticDelivery,INTL_CREDIT,
                             `OLE_Dispatch_Proper`,`OLE_Transit_Dispatch`,`OLE_Delivery_OPS`,OLE_Credit_Booking,OLE_Delivery, COD,OVERNIGHT,YB1KG,YB2KG,YB5KG,YB10KG,YB15KG,YB25KG,FLAYER,
                              DETAIN,OVERLAND,PREPAID,LOVELINE,INTL_CASH,MOFA_OTO,MOFA_OTD,Rms_Cod_Booking,CEB_UpTo_2Kg,CEB_Above_2Kg,Cor_Economy_Booking,Cor_Ole_Booking,
                             CASH_EXP_BKG_UpTo_2Kg,CASH_EXP_BKG_Above_2Kg,CASH_Leop_BOX_Above_2Kg,CASH_Economy_Booking,CASH_OLE_Booking,Insurance_Com,Retail_Deduction,`CreatedBy`,CreatedDate)  
                            VALUES
                              (
                                @Year,@Month,@citycode,@Cour_id,@emp_no,@DOM_CREDIT,@LOCAL_CREDIT,@LOCAL_DLD,@DomesticDelivery,@INTL_CREDIT,
                                @oleDispatchProper, @oleDispatchTransit,  @oleDeliveryOPS,@oleCreditBooking,@oleDelivery,@COD,@OVERNIGHT,@YB1KG,@YB2KG,@YB5KG,@YB10KG,@YB15KG,@YB25KG,@FLAYER
                               ,@DETAIN,@OVERLAND,@PREPAID,@LOVELINE,@INTL_CASH,@mOTO,@mOTD,@rmsCOD, @CEB_Upto_2KG, @CEB_Above_2KG, @ECON_Credit_Booking,@OLE_CORP_Booking 
                               ,@CASH_EB_Upto_2KG,@CASH_EB_Above_2KG, @CASH_LEOP_BOX,@CASH_Economy_BKG,@CASH_OLE_BKG,@Insurance_Com,@Retail_Deduction,@createdBy,@CreatedDate);"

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
                    @CASH_EB_Upto_2KG = x.CASH_EXP_BKG_UpTo_2Kg,
                    @CASH_EB_Above_2KG = x.CASH_EXP_BKG_Above_2Kg,
                    @CASH_LEOP_BOX = x.CASH_Leop_BOX_Above_2Kg,
                    @CASH_Economy_BKG = x.CASH_Economy_Booking,
                    @CASH_OLE_BKG = x.CASH_OLE_Booking,
                    @Insurance_Com=x.Insurance_Com,
                    @Retail_Deduction = x.RetailDeduction, /*x.CodeType == 4 ? ((x.DOM_CREDIT + x.LOCAL_CREDIT + x.LOCAL_DLD + x.DomesticDlivery + x.INTL_CREDIT + x.OLEDispatchProperAmount + x.OLETransitDispatchAmount
                    + x.OLEDeliveryOPSAmount + x.OLE_Credit_Booking + x.OLE_Delivery + x.COD + x.OVERNIGHT + x.YB1KG + x.YB2KG + x.YB5KG + x.YB10KG + x.YB15KG + x.YB25KG + x.FLAYER
                    + x.DETAIN + x.OVERLAND + x.PREPAID + x.LOVELINE + x.INTL_CASH + x.MOFA_OTD + x.MOFA_OTO + x.RMS_COD + x.CEB_Upto_2KG + x.CEB_Above_2KG + x.ECON_Credit_Booking + x.OLE_CORP_Booking
                    + x.CASH_EXP_BKG_Above_2Kg + x.CASH_EXP_BKG_UpTo_2Kg + x.CASH_Leop_BOX_Above_2Kg + x.CASH_Economy_Booking + x.CASH_OLE_Booking) * 2 / 100) : 0,
                    */
                    @createdBy = StateHelper.userid,
                    @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),

                }), transaction: trans) ;


                var comadj = new List<EmpCommAdjDtl>();

                foreach (var item in allemps.GroupBy(x => x.Emp_no))
                {
                    var obj = new EmpCommAdjDtl();
 

                   //var PerShipment   = new List<decimal> {
                   //             item.Sum(x => x.DOM_CREDIT),
                   //             item.Sum(x => x.LOCAL_CREDIT),
                   //             item.Sum(x => x.OLE_Credit_Booking),

                   //         }.Sum();

                   // var RBI   = new List<decimal> {
                   //             item.Sum(x => x.CEB_Upto_2KG),
                   //             item.Sum(x => x.CEB_Above_2KG),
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
                                item.Sum(x => x.CASH_EXP_BKG_UpTo_2Kg),
                                item.Sum(x => x.CASH_EXP_BKG_Above_2Kg),
                                item.Sum(x => x.CASH_Leop_BOX_Above_2Kg),
                                item.Sum(x => x.CASH_Economy_Booking),
                                item.Sum(x => x.CASH_OLE_Booking),

                            }.Sum();

                   // total = total + ( RBI > PerShipment ? RBI : PerShipment );

            
                    if (total > 0 && total < 1500 && item.FirstOrDefault().IsEligible)
                    {
                        int workingDAys = item.FirstOrDefault().WD;
                        if (workingDAys>0)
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
                }


                query = @"DELETE FROM `lcs_hr`.`hr_empcommadjdtl` WHERE `Year` = @year AND `Month` = @month AND `City_Code` = @city;";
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

    public decimal OLE_Credit_Booking { get; set; }
    public decimal OLE_Delivery { get; set; }
    public decimal CEB_Upto_2KG { get; set; }
    public decimal CEB_Above_2KG { get; set; }
    public decimal ECON_Credit_Booking { get; set; }
    public decimal OLE_CORP_Booking { get; set; }

    public decimal CASH_EXP_BKG_UpTo_2Kg { get; set; }
    public decimal CASH_EXP_BKG_Above_2Kg { get; set; }
    public decimal CASH_Leop_BOX_Above_2Kg { get; set; }
    public decimal CASH_Economy_Booking { get; set; }
    public decimal CASH_OLE_Booking { get; set; }


    public decimal Adjustment { get; set; }
    public int CommissionId { get; set; }
    public decimal RetailDeduction { get; set; }
    public decimal Insurance_Com { get; set; }
}