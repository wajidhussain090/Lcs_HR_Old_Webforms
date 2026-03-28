using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Transaction_EmployeeCommissionProcess : System.Web.UI.Page
{
    string page_id = string.Empty;
    private int _month;
    private int _year;
    DataTable dt_emproutes = new DataTable();
    DataTable dt_rates = new DataTable();
    DataTable dt_rates_new = new DataTable();
    DataTable dt_ratesPolicy = new DataTable();
    DataTable dt_comm = new DataTable();
    DateTime todate = new DateTime();
    DateTime fromdate = new DateTime();
    string stationid = "";
    string CityId = string.Empty;
    string CityName = string.Empty;
    string routeIds = string.Empty;
    string locationIDs = string.Empty;
    string routecodes = string.Empty;
    string Locationid = "";
    string overland_zone = "";
    string overnight_zone = "";
    int startday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDay"].ToString());
    int endday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionEndDay"].ToString());
    int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDiff"].ToString());
    DateTime tmpstartdt = new DateTime(); // _year, _month + monthDiff, _dayStart
    DateTime tmpenddt = new DateTime(); // _year, _month, _dayEnd
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Commission Process";
        DataRow dr = LCS.checkrights("003", "003", "019");
        page_id = "003003019";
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
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {

                    GetData();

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
                CityId = LCS.GetEmployeeCityCode(con, txtEmployeeCode.Text);
                CityName = LCS.GetCityName(con, CityId);
                routeIds = LCS.GetEmployeeRouteCodes(con, txtEmployeeCode.Text);
                if (string.IsNullOrEmpty(routeIds))
                {
                    routeIds = "0";
                }

                // below validatepage comment for cash manually run
                //  ValidatePage(con);

                //Comment by Hammad Shah
                //if (LCS.Checkprocessesstatus(CityId, ddlYear.SelectedValue, ddlMonth.SelectedValue))
                //{
                //    throw new ArgumentException("Commission Process is closed.");
                //}

                //change here
                //DateTime salarydate = new DateTime(_year, _month, DateTime.DaysInMonth(_year, _month));
                DateTime salarydate = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue)));
                //DateTime salarydate = new DateTime(_year, _month, 12);
                DateTime currentdate = DateTime.Now;
                //if ((salarydate <= currentdate))
                //{
                //    throw new ArgumentException("Process Can not run on current working Month");
                //}

                //dt_comm = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT * FROM hr_commissionprocess where year = " + _year + " and month = " + _month + " and citycode = " + CityId);
                //if (dt_comm.Rows.Count > 0)
                //{
                //    throw new ArgumentException("Commission Already Processed.");
                //}

                int result = 0;
                stationid = "";
                overland_zone = "";
                overnight_zone = "";

                dt_rates = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT * FROM hr_comm_insentives hci");

                dt_rates_new = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT p.RateID,p.Type,p.Rate,p.RateType,p.IsPercent FROM hr_commissionpolicy p WHERE p.IsDeleted = 0;");

                dt_ratesPolicy = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT RateID,`Type`,`RateType`,Rate FROM hr_commissionpolicy  WHERE  `RateID` BETWEEN 1 AND 12;");
                if (dt_rates == null || dt_rates.Rows.Count == 0)
                {
                    throw new ArgumentException("Commission Rates not defined.");
                }

                dt_emproutes = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT erc.RouteCode, erc.citycode, erc.emp_no, hrh.porter_comm Porter,IFNULL(erc.CodeType,1) AS CodeType,RBIExclude FROM hr_employeeroutecode erc LEFT JOIN hr_routecodes_hdr hrh ON erc.RouteCode = hrh.RouteCode AND erc.citycode = hrh.CityCode WHERE  ifnull(erc.CodeType,0) NOT IN (3,10,11) AND erc.citycode=@citycode AND erc.Emp_no = @empNO and @date BETWEEN erc.fromdate AND IFNULL(erc.todate,'2099-08-28')", new MySqlParameter("@date", salarydate), new MySqlParameter("@citycode", CityId), new MySqlParameter("@empNO", txtEmployeeCode.Text.ToString()));

                stationid = DAL.ExecuteScalar(con, CommandType.Text, "SELECT hc.station_id  FROM hr_city hc WHERE hc.Code=@citycode", new MySqlParameter("@citycode", CityId)).ToString();
                if (string.IsNullOrEmpty(stationid))
                {
                    throw new ArgumentException("Station ID is not define for the selected city");
                }

                var loc = con.QueryAsync<string>(@"SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
WHERE lm.GlLocationId IN (SELECT l.LocationID FROM lcs_setup.locations l 
WHERE l.BILLINGCITYID=(SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code=@citycode)); ", new { @citycode = CityId }, commandTimeout: int.MaxValue).Result;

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

                DeleteRecords(con);
                DataTable dt = new DataTable();
                if (dt_emproutes.Rows.Count > 0)
                {
                    GetOleCommissionDataFromMIS().Wait();
                    GetRBICreditCommissionDataFromMIS().Wait();

                    CalculateCommissionOLE_Leopards().Wait();
                    CalculateCommissionExpressBookingCreditINTL().Wait();
                    CalculateCommissionRBICredit().Wait();
                    // CalculateCommissionExpressBookingCreditProject().Wait();
                    CalculateCommissionDeliveryCredit().Wait();


                    List<CashConsimentsModel> listCash = ProcessRecordsEmployeWise().Result;
                    result = DataEntry(listCash, con).Result;


                    // dt = ProcessRecords();

                }

                //when it comes to Just COD
                dt = ProcessRecords();
                ProcessOLERecords(dt).Wait();



                bool chkBS = chkBillingStatus.Checked ? true : false;
                bool chkAtt = chkAttendanceStatus.Checked ? true : false;
                bool chkAl = chkAll.Checked ? true : false;

                string confirmationQuery = @"INSERT INTO `hr_acknowledgment` VALUES(3," + StateHelper.userid + ",Now()," + chkBS + "," + chkAtt + "," + chkAl + ",NULL)";
                DAL.ExecuteNonQuery(con, CommandType.Text, confirmationQuery);






                message("Commission Process Execute Successfully!", false);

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
    private void GetData()
    {
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);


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
    protected void txtEmployeeDescription_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtEmployeeDescription.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {


                    if (result[0].Split('~').Count() == 2)
                    {
                        if (LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
                        {
                            txtEmployeeDescription.Text = result[0].Split('~')[1];
                            txtEmployeeCode.Text = result[1];

                        }
                        else
                        {
                            CleanUp();
                        }
                    }
                    else
                    {
                        CleanUp();
                    }
                }
                else
                {
                    CleanUp();
                }
            }
            else
            {
                CleanUp();
            }
        }
        catch
        {
            CleanUp();
        }
    }
    private void DeleteRecords(MySqlConnection con)
    {

        string query = $@"delete from hr_commissionprocess where month=@month and year=@year and emp_no=@empcode";


        DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", _month), new MySqlParameter("@year", _year), new MySqlParameter("@empcode", txtEmployeeCode.Text));

    }
    private void ValidatePage(MySqlConnection con)
    {
        if (LCS.IsProcessesClosed(con, _year, _month, CityId))
        {
            throw new ArgumentException("You cannot run Commission Process for the selected month. All processes for selected month have been locked!");
        }

        MySqlParameter[] _parameters ={
        new MySqlParameter("@year",_year),
        new MySqlParameter("@month",_month),
        new MySqlParameter("@city",CityId)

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
    private void CleanUp()
    {
        txtEmployeeDescription.Clear();
        txtEmployeeCode.Clear();
        txtEmployeeDescription.Focus();
    }


    private async Task<List<CashConsimentsModel>> ProcessRecordsEmployeWise()
    {
        string GetDataquery = string.Empty;

        GetDataquery = $@"SELECT
    Billing_Type,
    cn_number,
    Station_id,
    Station,
    billing_date,
    no_of_peices,
    weight,
    Weight_KG,
    Weight_Type,
    Weight_Bucket,
    shipment_id,
    shipment_type,
    dest_City_id,
    Overnight_Zone,
    Overland_Zone,
    Destination,
    Dest_P,
    vendor_id,
    vendor_name,
    Leopard_id,
    Leopard_Name,
    express_id,
    express_name,
    remarks,
    client_id,
    company_id,
    activity_date,
    rate,
    dec_value,
    Insurance_Rate,
    Insurance_Premium_Amt,
    Gross_Amount,
    STATUS,
    Criteria,
    Commission_Rate,
    BaseCommission,
    MTDWeight_Bucket,
    MTDCommission,
    InsuranceCommission,
    VASCommission_Rate,
    VASAmount,
    VASShipment,
    VASCommission,
    mtd_Amount,
    (BaseCommission + MTDCommission + InsuranceCommission + VASCommission) AS TotalCommission
FROM
(
SELECT 
xb.Billing_Type,
xb.cn_number,
xb.Station_id,
o.CITY_NAME AS Station,
xb.billing_date,
xb.no_of_peices,
xb.weight,
xb.Weight_KG,
IF( xb.shipment_id=4 , 'Item', 
IF(xb.shipment_id IN (7,27,28,31,34,37,44), 'Dox',
IF(xb.shipment_id IN (2,3,6,8,11,13,14,15,16,21,22,23,24,25,30,32,33,38,39,40,41,42,43,45,47,52,53,62,63,64), 'Non Dox',
IF(xb.shipment_id IN (1,9,10,17,18,19,20,48,49,61) AND xb.weight<=1000 , 'Dox',
IF(xb.shipment_id IN (1,9,10,17,18,19,20,48,49,61) AND xb.weight>1000 , 'Non Dox', ''))))) Weight_Type,
  IF(xb.Weight <= 500, '0.5 KG', 
  IF(xb.Weight > 500 AND xb.Weight < 1001, '1 KG',  
  IF(xb.Weight > 1000 AND xb.Weight < 2001, '2 KG',
  IF(xb.Weight > 2000 AND xb.Weight < 5001, '5 KG',  
  IF(xb.Weight > 5000 AND xb.Weight < 10001, '10 KG',
  IF(xb.Weight > 10000 AND xb.Weight < 15001, '15 KG', 
  '25 KG & Above'  )))))) AS Weight_Bucket,
xb.shipment_id,
 CASE 
     WHEN xb.shipment_id = 999 THEN 'My Collect'
     ELSE sc.shipment_type
END AS shipment_type,
xb.dest_City_id,
zc.color_zone AS Overnight_Zone,
o.OVERLAND_ZONE AS Overland_Zone,
d.CITY_NAME AS Destination,
d.PROVINCE Dest_P,
   sa.vendor_id,
   v.vendor_name,
xb.Leopard_id,
xb.Leopard_Name,
 CASE 
    WHEN xb.shipment_id = 999 THEN xb.ec_number
    ELSE b.express_id
 END AS express_id,
-- b.express_id,
b.express_name,
b.remarks,
xb.client_id,
xb.company_id,
xb.activity_date,
xb.rate,
IFNULL(b.dec_value,0) AS dec_value, 
CONCAT (ROUND((b.Insurance_Amount/b.dec_value)*100,2),'%') AS Insurance_Rate,
IFNULL(b.Insurance_Amount,0)  AS Insurance_Premium_Amt,
xb.Gross_Amount,
b.status,

IF(sa.booking_type <> '' ,  'Per Shipment', 
IF(xb.weight <= 1000 AND  xb.shipment_id IN (1,9,17),  'Per Shipment',
IF(xb.weight > 1000 AND  xb.shipment_id IN (1,9,17),  'PER KG',
IF(xb.shipment_id IN (2,42,33,3,8,55,56,57,58,59,60),  'PER KG', 
IF(xb.shipment_id IN (10,20,48,49,21,22,23,24,32,25,7,34,27,28,999,52,53,61,6,47,62,63,64,65,66,67,68,69,70,71,72,73),  'Per Shipment', 
 IF(xb.shipment_id IN (4),  'On Revenue',
   '')))))) 'Criteria',

   
IF(sa.vendor_id <> '' ,  10 , 
IF(xb.weight <= 1000 AND  xb.shipment_id IN (1,9,17),  3 ,
IF(xb.weight > 1000 AND  xb.shipment_id IN (1,9,17),  5,
IF(xb.shipment_id IN (2,42,33,55,56,57,58,59,60),  3,
IF(xb.shipment_id IN (10,20,61),  8,
IF(xb.shipment_id IN (48,49),  8,
IF(xb.shipment_id IN (21),  4,
IF(xb.shipment_id IN (22),  8,
IF(xb.shipment_id IN (23),  20,
IF(xb.shipment_id IN (24),  40,
IF(xb.shipment_id IN (32),  60,
IF(xb.shipment_id IN (25),  100,
IF(xb.shipment_id IN (7,34,62), 200,
IF(xb.shipment_id IN (6,63,64),  300,
IF(xb.shipment_id IN (47),  250,
IF(xb.shipment_id IN (4),  '3%',
IF(xb.shipment_id IN (3,8),  2,
IF(xb.shipment_id IN (999),  3,
IF(xb.shipment_id IN (52),  12,
IF(xb.shipment_id IN (53),  100,
IF(xb.shipment_id IN (27,28),  10,

IF(xb.shipment_id IN (65),  2,
IF(xb.shipment_id IN (66),  4,
IF(xb.shipment_id IN (67),  6,
IF(xb.shipment_id IN (68),  4,
IF(xb.shipment_id IN (69),  8,
IF(xb.shipment_id IN (70),  12,
IF(xb.shipment_id IN (71),  2,
IF(xb.shipment_id IN (72),  7,
IF(xb.shipment_id IN (73),  0,
    '')))))))))))))))))))))))))))))) Commission_Rate ,

    
IF(sa.vendor_id <> '' ,  10 , 
IF(xb.weight <= 1000 AND  xb.shipment_id IN (1,9,17), 3,
-- IF(xb.weight > 1000 AND  xb.shipment_id IN (1,9,17),  IF( IF(MOD((xb.weight/1000), 1) = 0.5 ,0.5 , '') = 0.5 , ROUND((xb.weight/1000),0)-1 , ROUND((xb.weight/1000) ,0))*5,

 IF(xb.weight > 1000 AND xb.shipment_id IN (1,9,17), 
 IF(MOD(xb.weight / 1000, 1) <= 0.5, FLOOR(xb.weight / 1000) * 5,CEIL(xb.weight / 1000) * 5),

-- IF(xb.shipment_id IN (2,42,33),  (xb.weight/1000)*3,
-- For Economy
IF(xb.shipment_id IN (2) AND xb.weight <= 5000 ,   15,
IF(xb.shipment_id IN (2) AND xb.weight > 5000 ,  (xb.weight/1000)*3,

IF(xb.shipment_id IN (42) AND xb.weight <= 10000 ,   30,
IF(xb.shipment_id IN (42) AND xb.weight > 10000 ,  (xb.weight/1000)*3,

IF(xb.shipment_id IN (33) AND xb.weight <= 25000 ,   75,
IF(xb.shipment_id IN (33) AND xb.weight > 25000 ,  (xb.weight/1000)*3,


IF(xb.shipment_id IN (55) AND xb.weight <= 2000 ,   6,
IF(xb.shipment_id IN (55) AND xb.weight > 2000 ,  (xb.weight/1000)*3,

IF(xb.shipment_id IN (56) AND xb.weight <= 3000 ,   9,
IF(xb.shipment_id IN (56) AND xb.weight > 3000 ,  (xb.weight/1000)*3,

IF(xb.shipment_id IN (57) AND xb.weight <= 15000 ,   45,
IF(xb.shipment_id IN (57) AND xb.weight > 15000 ,  (xb.weight/1000)*3,

IF(xb.shipment_id IN (58) AND xb.weight <= 20000 ,   60,
IF(xb.shipment_id IN (58) AND xb.weight > 20000 ,  (xb.weight/1000)*3,

IF(xb.shipment_id IN (59) AND xb.weight <= 50000 ,   150,
IF(xb.shipment_id IN (59) AND xb.weight > 50000 ,  (xb.weight/1000)*3,

IF(xb.shipment_id IN (60) AND xb.weight <= 100000 ,   300,
IF(xb.shipment_id IN (60) AND xb.weight > 100000 ,  (xb.weight/1000)*3,


IF(xb.shipment_id IN (10,20,61),  8,
IF(xb.shipment_id IN (48,49),  8,
IF(xb.shipment_id IN (21),  4,
IF(xb.shipment_id IN (22),  8,
IF(xb.shipment_id IN (23),  20,
IF(xb.shipment_id IN (24),  40,
IF(xb.shipment_id IN (32),  60,
IF(xb.shipment_id IN (25),  100,
IF(xb.shipment_id IN (7,34,62),  200,
-- IF(xb.shipment_id IN (6), xb.rate*(4/100),
-- IF(xb.shipment_id IN (47), xb.rate*(4/100),
-- IF(xb.shipment_id IN (4),  xb.rate*(3/100),

-- Cooment by hammad now 6 and 47 pershipment
-- IF(xb.shipment_id IN (6), (COALESCE(xb.Gross_Amount,0) - COALESCE(b.Insurance_Amount,0) - COALESCE(VASAmount,0) - COALESCE(mtd_Amount,0)) * (4 / 100),
-- IF(xb.shipment_id IN (47), (COALESCE(xb.Gross_Amount,0) - COALESCE(b.Insurance_Amount,0) - COALESCE(VASAmount,0) - COALESCE(mtd_Amount,0)) * (4 / 100),

 IF(xb.shipment_id IN (6,63,64), 300,
 IF(xb.shipment_id IN (47), 250,
IF(xb.shipment_id IN (4), (COALESCE(xb.Gross_Amount,0) - COALESCE(b.Insurance_Amount,0) - COALESCE(VASAmount,0)  - COALESCE(mtd_Amount,0)) * (3 / 100),

IF(xb.shipment_id IN (3,8) AND xb.weight <= 10000 ,   20,
IF(xb.shipment_id IN (3,8) AND xb.weight > 10000 ,  (xb.weight/1000)*2,
IF(xb.shipment_id IN (999) ,  3,
IF(xb.shipment_id IN (52) ,  12,
IF(xb.shipment_id IN (53) ,  100,
IF(xb.shipment_id IN (27,28) ,  10,

    IF(xb.shipment_id IN (65),  2,
    IF(xb.shipment_id IN (66),  4,
    IF(xb.shipment_id IN (67),  6,
    IF(xb.shipment_id IN (68),  4,
    IF(xb.shipment_id IN (69),  8,
    IF(xb.shipment_id IN (70),  12,
    IF(xb.shipment_id IN (71),  2,
    IF(xb.shipment_id IN (72),  7,
    IF(xb.shipment_id IN (73),  0,

    0 )))))))))))))))))))))))))))))))))))))))))))))))) 
   
    BaseCommission,

   
  IF(mtd.CN_Number <> '' AND xb.Weight <= 500, '0.5 KG', 
  IF(mtd.CN_Number <> '' AND xb.Weight > 500 AND xb.Weight < 1001, '1 KG',  
  IF(mtd.CN_Number <> '' AND xb.Weight > 1000 AND xb.Weight < 2001, '2 KG',
  IF(mtd.CN_Number <> '' AND xb.Weight > 2000 AND xb.Weight < 5001, '5 KG',  
  IF(mtd.CN_Number <> '' AND xb.Weight > 5000 AND xb.Weight < 10001, '10 KG',
  IF(mtd.CN_Number <> '' AND xb.Weight > 10000 AND xb.Weight < 15001, '15 KG', 
  IF(mtd.CN_Number <> '' AND xb.Weight >= 15001, '25 KG & Above', 
  ''  ))))))) MTDWeight_Bucket,
  
  IF(mtd.CN_Number <> '' AND xb.Weight <= 500, 3, 
  IF(mtd.CN_Number <> '' AND xb.Weight > 500 AND xb.Weight < 1001, 3,  
  IF(mtd.CN_Number <> '' AND xb.Weight > 1000 AND xb.Weight < 2001, 3,
  IF(mtd.CN_Number <> '' AND xb.Weight > 2000 AND xb.Weight < 5001, 15,  
  IF(mtd.CN_Number <> '' AND xb.Weight > 5000 AND xb.Weight < 10001, 30,
  IF(mtd.CN_Number <> '' AND xb.Weight > 10000 AND xb.Weight < 15001, 45, 
  IF(mtd.CN_Number <> '' AND xb.Weight >= 15001, 75, 
  0  ))))))) MTDCommission,
   /*
   Comment by hammad now all zone has 3%
    CASE 
        WHEN o.ZONE_NAME IN ('KHI Zone','HYD Zone','SKZ Zone','UET Zone') THEN IFNULL(b.Insurance_Amount,0) * (7 / 100)
        ELSE IFNULL(b.Insurance_Amount,0) * (3 / 100)
    END AS InsuranceCommission,  
    */
    
  IFNULL(b.Insurance_Amount,0) * (3 / 100) AS InsuranceCommission,  
  IF(vas.CN_NUMBER <> '',10,0) AS VASCommission_Rate,
  -- vas.VASAmount,
IF(vas.VASAmount <> '' AND vas.VASAmount IS NOT NULL, vas.VASAmount, 0) AS VASAmount,
 --  vas.VASShipment,
  IF(vas.VASShipment <> '' AND vas.VASShipment IS NOT NULL, vas.VASShipment, 0) AS VASShipment,
  IF(vas.CN_NUMBER <> '' AND vas.VASAmount <> 0 ,VASShipment*10,0) VASCommission,
  IF(mtd.mtd_Amount <> '' AND mtd.mtd_Amount IS NOT NULL, mtd.mtd_Amount, 0) AS mtd_Amount


FROM (

SELECT   
a.Billing_Type,
a.cn_number,
a.Station_id,
a.billing_date,
a.no_of_peices,
a.weight,
(a.weight/1000) Weight_KG,
a.shipment_type_id shipment_id,
a.dest_City_id,
a.cour_id Leopard_id,
a.cour_name  Leopard_Name,
 '' AS ec_number,
a.remarks,
'' AS client_id,
'' AS company_id,
a.activity_date,
a.rate,
a.amount Gross_Amount,
'billing_details' AS Table_Name

   
 FROM lcs_billing.billing_details a   

WHERE   
 a.Billing_Type = 'CASH'    
AND a.BILLING_DATE  BETWEEN  @toDate  AND @fromDate
AND a.Amount != 0  
AND a.is_deleted=0  
 AND a.station_id = {stationid} 
 AND a.cour_id IN ({routeIds})
AND a.shipment_type_id NOT IN (43,38)

UNION 

SELECT 
  
a.Billing_Type,
a.cn_number,
a.Station_id,
a.billing_date,
a.no_of_peices,
a.weight,
(a.weight/1000) Weight_KG,
a.shipment_type_id AS shipment_id,
a.dest_City_id,
a.cour_id Leopard_id,
a.cour_name  Leopard_Name,
'' AS ec_number,
a.remarks,
'' AS client_id,
'' AS company_id,
a.activity_date,
a.rate,
a.amount Gross_Amount,
   'billing_details_hist' AS Table_Name

   
 FROM lcs_billing.billing_details_hist a   

WHERE   
 a.Billing_Type = 'CASH'   
AND a.BILLING_DATE BETWEEN @toDate  AND @fromDate
AND a.Amount != 0  
 AND a.is_deleted=0  
 AND a.station_id = {stationid} 
  AND a.cour_id IN ({routeIds})
 AND a.shipment_type_id NOT IN (43,38)
 -- and a.shipment_type_id IN (3,8,2,42,33)
 
 UNION 

SELECT 
  
'Retail COD' AS Billing_Type,
a.cn_number,
LPAD(a.origin_id, 5, 0),
a.Book_date,
a.pcs AS no_of_peices,
a.weight,
(a.weight/1000) Weight_KG,
a.shipment_type_id AS shipment_id,
 LPAD(a.dest_id, 5, 0) AS dest_id,
 LPAD(a.cour_id, 5, 0) AS Leopard_id,
a.cour_name  Leopard_Name,
'' AS ec_number,
a.remarks,
'' AS client_id,
'' AS company_id,
a.activity,
a.rate,
a.leopard_total_charges AS Gross_Amount,
   'rms_cod_booking' AS Table_Name

   FROM lcs.rms_cod_booking a

WHERE 
  a.origin_id = {stationid} 
  AND a.cour_id IN ({routeIds})
  AND a.is_deleted = 0
  AND a.status <> 'CL'  
  AND a.express_id NOT IN (41,658)
  AND a.Book_date BETWEEN  @toDate  AND @fromDate
  AND a.shipment_type_id NOT IN (43,38)
  
  UNION 

SELECT 
  
'My Collect' AS Billing_Type,
da.booked_packet_cn AS cn_number,
LPAD(da.express_city_id, 5, 0),
da.created_date AS Book_date,
da.booked_packet_no_piece AS no_of_peices,
da.booked_packet_weight AS weight,
(da.booked_packet_weight/1000) Weight_KG,
999 AS shipment_id,
 LPAD(da.destination_city_id, 5, 0) AS dest_id,
 LPAD(da.staff_id, 5, 0) AS Leopard_id,
e.name AS Leopard_Name,
da.ec_number AS ec_number,
'' AS remarks,
da.client_id,
da.company_id,
da.booked_packet_date AS activity,
0 AS rate,
da.booked_packet_collect_amount AS Gross_Amount,
   'rms_cod_booking_dropship' AS Table_Name

   FROM lcs_eshipment.rms_cod_booking_dropship da
   LEFT JOIN lcs_hr.hr_employeepersonaldetail e 
   ON LPAD(da.staff_id, 14, '0') = e.emp_no

WHERE 
 da.express_city_id = {stationid} 
AND CAST(da.staff_id AS UNSIGNED) IN ({routeIds})
AND da.ec_number NOT IN (41,658)
AND da.ec_number IS NOT NULL AND da.ec_number <> 0  AND  da.ec_number <> ''  
-- AND da.screen_type NOT IN ('RETURN', 'RETURN-RMS_ANDROID')
AND da.created_date BETWEEN  @toDate  AND @fromDate

) xb 

LEFT JOIN lcs.booking_info b ON xb.cn_number=b.CN_NUMBER AND b.is_deleted=0  AND b.status <> 'CL'
LEFT JOIN lcs_billing.shipment_codes sc ON xb.shipment_id=sc.shipment_code_id   

LEFT JOIN lcs.rms_mtd_booking mtd ON xb.cn_number=mtd.CN_Number 
LEFT JOIN lcs.rms_mtd_times mtdt ON mtd.Mtd_Time_Id=mtdt.Mtd_Time_Id
LEFT JOIN lcs.city o ON xb.Station_id=o.CITY_ID
LEFT JOIN lcs.city d ON xb.dest_City_id=d.CITY_ID
LEFT JOIN lcs_billing.zone_color zc ON zc.city_id = d.ZONE_ID   
LEFT JOIN lcs.rms_service_attest_booking sa ON  xb.cn_number=sa.CN_Number AND sa.is_deleted=0
LEFT JOIN lcs.rms_noncore_vendors v ON sa.vendor_id=v.vendor_id
LEFT JOIN 
(SELECT 
	vas.CN_NUMBER,
	-- IFNULL(COUNT(vas.CN_NUMBER), 0) AS VASShipment,
    CASE 
		WHEN COALESCE(SUM(vas.vas_amount), 0) = 0 THEN 0
		ELSE COUNT(vas.CN_NUMBER) 
	END AS VASShipment,  
	COALESCE(SUM(vas.vas_amount), 0) AS VASAmount 
	FROM lcs.booking_info b 
INNER JOIN lcs.rms_vas_booking_detail vas ON b.CN_NUMBER=vas.CN_NUMBER
INNER JOIN lcs.rms_vas v ON vas.vas_id=v.id AND v.is_active=1  AND v.is_deleted=0 AND v.id NOT IN (5,6,12,13,15,16,31,32,48)
WHERE 1=1
AND b.is_deleted=0
-- AND b.Book_date ='2024-06-21' 
AND b.Book_date BETWEEN @toDate  AND @fromDate
AND b.Amount != 0   
AND b.station_id = {stationid} 
 AND b.cour_id IN ({routeIds})
 AND b.shipment_type_id NOT IN (43,38)
-- and b.shipment_type_id in (3,8,2,42,33)


GROUP BY vas.CN_NUMBER) vas ON xb.cn_number=vas.CN_NUMBER
) AS CalculatedCommissions;";



        //        GetDataquery = $@"SELECT
        //    Billing_Type,
        //    cn_number,
        //    Station_id,
        //    Station,
        //    billing_date,
        //    no_of_peices,
        //    weight,
        //    Weight_KG,
        //    Weight_Type,
        //    Weight_Bucket,
        //    shipment_id,
        //    shipment_type,
        //    dest_City_id,
        //    Overnight_Zone,
        //    Overland_Zone,
        //    Destination,
        //    Dest_P,
        //    vendor_id,
        //    vendor_name,
        //    Leopard_id,
        //    Leopard_Name,
        //    express_id,
        //    express_name,
        //    remarks,
        //    client_id,
        //    company_id,
        //    activity_date,
        //    rate,
        //    dec_value,
        //    Insurance_Rate,
        //    Insurance_Premium_Amt,
        //    Gross_Amount,
        //    STATUS,
        //    Criteria,
        //    Commission_Rate,
        //    BaseCommission,
        //    MTDWeight_Bucket,
        //    MTDCommission,
        //    InsuranceCommission,
        //    VASCommission_Rate,
        //    VASAmount,
        //    VASShipment,
        //    VASCommission,
        //    mtd_Amount,
        //    (BaseCommission + MTDCommission + InsuranceCommission + VASCommission) AS TotalCommission
        //FROM
        //(
        //SELECT 
        //xb.Billing_Type,
        //xb.cn_number,
        //xb.Station_id,
        //o.CITY_NAME AS Station,
        //xb.billing_date,
        //xb.no_of_peices,
        //xb.weight,
        //xb.Weight_KG,
        //IF( xb.shipment_id=4 , 'Item', 
        //IF(xb.shipment_id IN (7,27,28,31,34,37,44), 'Dox',
        //IF(xb.shipment_id IN (2,3,6,8,11,13,14,15,16,21,22,23,24,25,30,32,33,38,39,40,41,42,43,45,47,52,53), 'Non Dox',
        //IF(xb.shipment_id IN (1,9,10,17,18,19,20,48,49,61) AND xb.weight<=1000 , 'Dox',
        //IF(xb.shipment_id IN (1,9,10,17,18,19,20,48,49,61) AND xb.weight>1000 , 'Non Dox', ''))))) Weight_Type,
        //  IF(xb.Weight <= 500, '0.5 KG', 
        //  IF(xb.Weight > 500 AND xb.Weight < 1001, '1 KG',  
        //  IF(xb.Weight > 1000 AND xb.Weight < 2001, '2 KG',
        //  IF(xb.Weight > 2000 AND xb.Weight < 5001, '5 KG',  
        //  IF(xb.Weight > 5000 AND xb.Weight < 10001, '10 KG',
        //  IF(xb.Weight > 10000 AND xb.Weight < 15001, '15 KG', 
        //  '25 KG & Above'  )))))) AS Weight_Bucket,
        //xb.shipment_id,
        // CASE 
        //     WHEN xb.shipment_id = 999 THEN 'My Collect'
        //     ELSE sc.shipment_type
        //END AS shipment_type,
        //xb.dest_City_id,
        //zc.color_zone AS Overnight_Zone,
        //o.OVERLAND_ZONE AS Overland_Zone,
        //d.CITY_NAME AS Destination,
        //d.PROVINCE Dest_P,
        //   sa.vendor_id,
        //   v.vendor_name,
        //xb.Leopard_id,
        //xb.Leopard_Name,
        // CASE 
        //    WHEN xb.shipment_id = 999 THEN xb.ec_number
        //    ELSE b.express_id
        // END AS express_id,
        //-- b.express_id,
        //b.express_name,
        //b.remarks,
        //xb.client_id,
        //xb.company_id,
        //xb.activity_date,
        //xb.rate,
        //IFNULL(b.dec_value,0) AS dec_value, 
        //CONCAT (ROUND((b.Insurance_Amount/b.dec_value)*100,2),'%') AS Insurance_Rate,
        //IFNULL(b.Insurance_Amount,0)  AS Insurance_Premium_Amt,
        //xb.Gross_Amount,
        //b.status,

        //IF(sa.booking_type <> '' ,  'Per Shipment', 
        //IF(xb.weight <= 1000 AND  xb.shipment_id IN (1,9,17),  'Per Shipment',
        //IF(xb.weight > 1000 AND  xb.shipment_id IN (1,9,17),  'PER KG',
        //IF(xb.shipment_id IN (2,42,33,3,8,55,56,57,58,59,60),  'PER KG', 
        //IF(xb.shipment_id IN (10,20,48,49,21,22,23,24,32,25,7,34,27,28,999,52,53,61),  'Per Shipment', 
        // IF(xb.shipment_id IN (4,6,47),  'On Revenue',
        //   '')))))) 'Criteria',


        //IF(sa.vendor_id <> '' ,  10 , 
        //IF(xb.weight <= 1000 AND  xb.shipment_id IN (1,9,17),  3 ,
        //IF(xb.weight > 1000 AND  xb.shipment_id IN (1,9,17),  5,
        //IF(xb.shipment_id IN (2,42,33,55,56,57,58,59,60),  3,
        //IF(xb.shipment_id IN (10,20,61),  8,
        //IF(xb.shipment_id IN (48,49),  8,
        //IF(xb.shipment_id IN (21),  4,
        //IF(xb.shipment_id IN (22),  8,
        //IF(xb.shipment_id IN (23),  20,
        //IF(xb.shipment_id IN (24),  40,
        //IF(xb.shipment_id IN (32),  60,
        //IF(xb.shipment_id IN (25),  100,
        //IF(xb.shipment_id IN (7,34), 200,
        //IF(xb.shipment_id IN (6),  '4%',
        //IF(xb.shipment_id IN (47),  '4%',
        //IF(xb.shipment_id IN (4),  '3%',
        //IF(xb.shipment_id IN (3,8),  2,
        //IF(xb.shipment_id IN (999),  3,
        //IF(xb.shipment_id IN (52),  12,
        //IF(xb.shipment_id IN (53),  100,
        //IF(xb.shipment_id IN (27,28),  10,
        //    ''))))))))))))))))))))) Commission_Rate ,


        //IF(sa.vendor_id <> '' ,  10 , 
        //IF(xb.weight <= 1000 AND  xb.shipment_id IN (1,9,17), 3,
        //-- IF(xb.weight > 1000 AND  xb.shipment_id IN (1,9,17),  IF( IF(MOD((xb.weight/1000), 1) = 0.5 ,0.5 , '') = 0.5 , ROUND((xb.weight/1000),0)-1 , ROUND((xb.weight/1000) ,0))*5,

        // IF(xb.weight > 1000 AND xb.shipment_id IN (1,9,17), 
        // IF(MOD(xb.weight / 1000, 1) <= 0.5, FLOOR(xb.weight / 1000) * 5,CEIL(xb.weight / 1000) * 5),

        //-- IF(xb.shipment_id IN (2,42,33),  (xb.weight/1000)*3,
        //-- For Economy
        //IF(xb.shipment_id IN (2) AND xb.weight <= 5000 ,   15,
        //IF(xb.shipment_id IN (2) AND xb.weight > 5000 ,  (xb.weight/1000)*3,

        //IF(xb.shipment_id IN (42) AND xb.weight <= 10000 ,   30,
        //IF(xb.shipment_id IN (42) AND xb.weight > 10000 ,  (xb.weight/1000)*3,

        //IF(xb.shipment_id IN (33) AND xb.weight <= 25000 ,   75,
        //IF(xb.shipment_id IN (33) AND xb.weight > 25000 ,  (xb.weight/1000)*3,


        //IF(xb.shipment_id IN (55) AND xb.weight <= 2000 ,   6,
        //IF(xb.shipment_id IN (55) AND xb.weight > 2000 ,  (xb.weight/1000)*3,

        //IF(xb.shipment_id IN (56) AND xb.weight <= 3000 ,   9,
        //IF(xb.shipment_id IN (56) AND xb.weight > 3000 ,  (xb.weight/1000)*3,

        //IF(xb.shipment_id IN (57) AND xb.weight <= 15000 ,   45,
        //IF(xb.shipment_id IN (57) AND xb.weight > 15000 ,  (xb.weight/1000)*3,

        //IF(xb.shipment_id IN (58) AND xb.weight <= 20000 ,   60,
        //IF(xb.shipment_id IN (58) AND xb.weight > 20000 ,  (xb.weight/1000)*3,

        //IF(xb.shipment_id IN (59) AND xb.weight <= 50000 ,   150,
        //IF(xb.shipment_id IN (59) AND xb.weight > 50000 ,  (xb.weight/1000)*3,

        //IF(xb.shipment_id IN (60) AND xb.weight <= 100000 ,   300,
        //IF(xb.shipment_id IN (60) AND xb.weight > 100000 ,  (xb.weight/1000)*3,


        //IF(xb.shipment_id IN (10,20,61),  8,
        //IF(xb.shipment_id IN (48,49),  8,
        //IF(xb.shipment_id IN (21),  4,
        //IF(xb.shipment_id IN (22),  8,
        //IF(xb.shipment_id IN (23),  20,
        //IF(xb.shipment_id IN (24),  40,
        //IF(xb.shipment_id IN (32),  60,
        //IF(xb.shipment_id IN (25),  100,
        //IF(xb.shipment_id IN (7,34),  200,
        //-- IF(xb.shipment_id IN (6), xb.rate*(4/100),
        //-- IF(xb.shipment_id IN (47), xb.rate*(4/100),
        //-- IF(xb.shipment_id IN (4),  xb.rate*(3/100),

        //IF(xb.shipment_id IN (6), (COALESCE(xb.Gross_Amount,0) - COALESCE(b.Insurance_Amount,0) - COALESCE(VASAmount,0) - COALESCE(mtd_Amount,0)) * (4 / 100),
        //IF(xb.shipment_id IN (47), (COALESCE(xb.Gross_Amount,0) - COALESCE(b.Insurance_Amount,0) - COALESCE(VASAmount,0) - COALESCE(mtd_Amount,0)) * (4 / 100),
        //IF(xb.shipment_id IN (4), (COALESCE(xb.Gross_Amount,0) - COALESCE(b.Insurance_Amount,0) - COALESCE(VASAmount,0)  - COALESCE(mtd_Amount,0)) * (3 / 100),

        //IF(xb.shipment_id IN (3,8) AND xb.weight <= 10000 ,   20,
        //IF(xb.shipment_id IN (3,8) AND xb.weight > 10000 ,  (xb.weight/1000)*2,
        //IF(xb.shipment_id IN (999) ,  3,
        //IF(xb.shipment_id IN (52) ,  12,
        //IF(xb.shipment_id IN (53) ,  100,
        //IF(xb.shipment_id IN (27,28) ,  10,

        //    0 ))))))))))))))))))))))))))))))))))))))) 

        //    BaseCommission,


        //  IF(mtd.CN_Number <> '' AND xb.Weight <= 500, '0.5 KG', 
        //  IF(mtd.CN_Number <> '' AND xb.Weight > 500 AND xb.Weight < 1001, '1 KG',  
        //  IF(mtd.CN_Number <> '' AND xb.Weight > 1000 AND xb.Weight < 2001, '2 KG',
        //  IF(mtd.CN_Number <> '' AND xb.Weight > 2000 AND xb.Weight < 5001, '5 KG',  
        //  IF(mtd.CN_Number <> '' AND xb.Weight > 5000 AND xb.Weight < 10001, '10 KG',
        //  IF(mtd.CN_Number <> '' AND xb.Weight > 10000 AND xb.Weight < 15001, '15 KG', 
        //  IF(mtd.CN_Number <> '' AND xb.Weight >= 15001, '25 KG & Above', 
        //  ''  ))))))) MTDWeight_Bucket,

        //  IF(mtd.CN_Number <> '' AND xb.Weight <= 500, 3, 
        //  IF(mtd.CN_Number <> '' AND xb.Weight > 500 AND xb.Weight < 1001, 3,  
        //  IF(mtd.CN_Number <> '' AND xb.Weight > 1000 AND xb.Weight < 2001, 3,
        //  IF(mtd.CN_Number <> '' AND xb.Weight > 2000 AND xb.Weight < 5001, 15,  
        //  IF(mtd.CN_Number <> '' AND xb.Weight > 5000 AND xb.Weight < 10001, 30,
        //  IF(mtd.CN_Number <> '' AND xb.Weight > 10000 AND xb.Weight < 15001, 45, 
        //  IF(mtd.CN_Number <> '' AND xb.Weight >= 15001, 75, 
        //  0  ))))))) MTDCommission,
        //    CASE 
        //        WHEN o.ZONE_NAME IN ('KHI Zone','HYD Zone','SKZ Zone','UET Zone') THEN IFNULL(b.Insurance_Amount,0) * (7 / 100)
        //        ELSE IFNULL(b.Insurance_Amount,0) * (3 / 100)
        //    END AS InsuranceCommission,  
        //  -- IFNULL(b.Insurance_Amount,0)*(3/100)InsuranceCommission,  
        //  IF(vas.CN_NUMBER <> '',10,0) AS VASCommission_Rate,
        //  -- vas.VASAmount,
        //IF(vas.VASAmount <> '' AND vas.VASAmount IS NOT NULL, vas.VASAmount, 0) AS VASAmount,
        // --  vas.VASShipment,
        //  IF(vas.VASShipment <> '' AND vas.VASShipment IS NOT NULL, vas.VASShipment, 0) AS VASShipment,
        //  IF(vas.CN_NUMBER <> '' AND vas.VASAmount <> 0 ,VASShipment*10,0) VASCommission,
        //  IF(mtd.mtd_Amount <> '' AND mtd.mtd_Amount IS NOT NULL, mtd.mtd_Amount, 0) AS mtd_Amount


        //FROM (

        //SELECT   
        //a.Billing_Type,
        //a.cn_number,
        //a.Station_id,
        //a.billing_date,
        //a.no_of_peices,
        //a.weight,
        //(a.weight/1000) Weight_KG,
        //a.shipment_type_id shipment_id,
        //a.dest_City_id,
        //a.cour_id Leopard_id,
        //a.cour_name  Leopard_Name,
        // '' AS ec_number,
        //a.remarks,
        //'' AS client_id,
        //'' AS company_id,
        //a.activity_date,
        //a.rate,
        //a.amount Gross_Amount,
        //'billing_details' AS Table_Name


        // FROM lcs_billing.billing_details a   

        //WHERE   
        // a.Billing_Type = 'CASH'    
        //AND a.BILLING_DATE  BETWEEN  @toDate  AND @fromDate
        //AND a.Amount != 0  
        //AND a.is_deleted=0  
        // AND a.station_id = {stationid} 
        // AND a.cour_id IN ({routeIds})
        //AND a.shipment_type_id NOT IN (43,38)

        //UNION 

        //SELECT 

        //a.Billing_Type,
        //a.cn_number,
        //a.Station_id,
        //a.billing_date,
        //a.no_of_peices,
        //a.weight,
        //(a.weight/1000) Weight_KG,
        //a.shipment_type_id AS shipment_id,
        //a.dest_City_id,
        //a.cour_id Leopard_id,
        //a.cour_name  Leopard_Name,
        //'' AS ec_number,
        //a.remarks,
        //'' AS client_id,
        //'' AS company_id,
        //a.activity_date,
        //a.rate,
        //a.amount Gross_Amount,
        //   'billing_details_hist' AS Table_Name


        // FROM lcs_billing.billing_details_hist a   

        //WHERE   
        // a.Billing_Type = 'CASH'   
        //AND a.BILLING_DATE BETWEEN @toDate  AND @fromDate
        //AND a.Amount != 0  
        // AND a.is_deleted=0  
        // AND a.station_id = {stationid} 
        //  AND a.cour_id IN ({routeIds})
        // AND a.shipment_type_id NOT IN (43,38)
        // -- and a.shipment_type_id IN (3,8,2,42,33)

        // UNION 

        //SELECT 

        //'Retail COD' AS Billing_Type,
        //a.cn_number,
        //LPAD(a.origin_id, 5, 0),
        //a.Book_date,
        //a.pcs AS no_of_peices,
        //a.weight,
        //(a.weight/1000) Weight_KG,
        //a.shipment_type_id AS shipment_id,
        // LPAD(a.dest_id, 5, 0) AS dest_id,
        // LPAD(a.cour_id, 5, 0) AS Leopard_id,
        //a.cour_name  Leopard_Name,
        //'' AS ec_number,
        //a.remarks,
        //'' AS client_id,
        //'' AS company_id,
        //a.activity,
        //a.rate,
        //a.leopard_total_charges AS Gross_Amount,
        //   'rms_cod_booking' AS Table_Name

        //   FROM lcs.rms_cod_booking a

        //WHERE 
        //  a.origin_id = {stationid} 
        //  AND a.cour_id IN ({routeIds})
        //  AND a.is_deleted = 0
        //  AND a.status <> 'CL'  
        //  AND a.express_id NOT IN (41,658)
        //  AND a.Book_date BETWEEN  @toDate  AND @fromDate
        //  AND a.shipment_type_id NOT IN (43,38)

        //  UNION 

        //SELECT 

        //'My Collect' AS Billing_Type,
        //da.booked_packet_cn AS cn_number,
        //LPAD(da.express_city_id, 5, 0),
        //da.created_date AS Book_date,
        //da.booked_packet_no_piece AS no_of_peices,
        //da.booked_packet_weight AS weight,
        //(da.booked_packet_weight/1000) Weight_KG,
        //999 AS shipment_id,
        // LPAD(da.destination_city_id, 5, 0) AS dest_id,
        // LPAD(da.staff_id, 5, 0) AS Leopard_id,
        //e.name AS Leopard_Name,
        //da.ec_number AS ec_number,
        //'' AS remarks,
        //da.client_id,
        //da.company_id,
        //da.booked_packet_date AS activity,
        //0 AS rate,
        //da.booked_packet_collect_amount AS Gross_Amount,
        //   'rms_cod_booking_dropship' AS Table_Name

        //   FROM lcs_eshipment.rms_cod_booking_dropship da
        //   LEFT JOIN lcs_hr.hr_employeepersonaldetail e 
        //   ON LPAD(da.staff_id, 14, '0') = e.emp_no

        //WHERE 
        // da.express_city_id = {stationid} 
        //AND CAST(da.staff_id AS UNSIGNED) IN ({routeIds})
        //AND da.ec_number NOT IN (41,658)
        //AND da.ec_number IS NOT NULL AND da.ec_number <> 0  AND  da.ec_number <> ''  
        //-- AND da.screen_type NOT IN ('RETURN', 'RETURN-RMS_ANDROID')
        //AND da.created_date BETWEEN  @toDate  AND @fromDate

        //) xb 

        //LEFT JOIN lcs.booking_info b ON xb.cn_number=b.CN_NUMBER AND b.is_deleted=0  AND b.status <> 'CL'
        //LEFT JOIN lcs_billing.shipment_codes sc ON xb.shipment_id=sc.shipment_code_id   

        //LEFT JOIN lcs.rms_mtd_booking mtd ON xb.cn_number=mtd.CN_Number 
        //LEFT JOIN lcs.rms_mtd_times mtdt ON mtd.Mtd_Time_Id=mtdt.Mtd_Time_Id
        //LEFT JOIN lcs.city o ON xb.Station_id=o.CITY_ID
        //LEFT JOIN lcs.city d ON xb.dest_City_id=d.CITY_ID
        //LEFT JOIN lcs_billing.zone_color zc ON zc.city_id = d.ZONE_ID   
        //LEFT JOIN lcs.rms_service_attest_booking sa ON  xb.cn_number=sa.CN_Number AND sa.is_deleted=0
        //LEFT JOIN lcs.rms_noncore_vendors v ON sa.vendor_id=v.vendor_id
        //LEFT JOIN 
        //(SELECT 
        //	vas.CN_NUMBER,
        //	-- IFNULL(COUNT(vas.CN_NUMBER), 0) AS VASShipment,
        //    CASE 
        //		WHEN COALESCE(SUM(vas.vas_amount), 0) = 0 THEN 0
        //		ELSE COUNT(vas.CN_NUMBER) 
        //	END AS VASShipment,  
        //	COALESCE(SUM(vas.vas_amount), 0) AS VASAmount 
        //	FROM lcs.booking_info b 
        //INNER JOIN lcs.rms_vas_booking_detail vas ON b.CN_NUMBER=vas.CN_NUMBER
        //INNER JOIN lcs.rms_vas v ON vas.vas_id=v.id AND v.is_active=1  AND v.is_deleted=0 AND v.id NOT IN (5,6,12,13,15,16,31,32,48)
        //WHERE 1=1
        //AND b.is_deleted=0
        //-- AND b.Book_date ='2024-06-21' 
        //AND b.Book_date BETWEEN @toDate  AND @fromDate
        //AND b.Amount != 0   
        //AND b.station_id = {stationid} 
        // AND b.cour_id IN ({routeIds})
        // AND b.shipment_type_id NOT IN (43,38)
        //-- and b.shipment_type_id in (3,8,2,42,33)


        //GROUP BY vas.CN_NUMBER) vas ON xb.cn_number=vas.CN_NUMBER
        //) AS CalculatedCommissions;";


        using (var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LHR_Billing"].ConnectionString))
        {
            await con.OpenAsync();
            var cashConsimentData = await con.QueryAsync<CashConsimentsModel>(GetDataquery,
                new
                {
                    @todate = todate,
                    @fromdate = fromdate,
                    @cityID = stationid.ToList(),
                    @CourID = routeIds.ToList()
                }, commandTimeout: int.MaxValue);

            await con.CloseAsync();
            return cashConsimentData.GroupBy(x => x.cn_number).Select(y => y.First()).ToList();
        }


    }

    private async Task<int> DataEntry(List<CashConsimentsModel> dt, MySqlConnection con)
    {
        int noOfRowsInserted = 0;
        MySqlTransaction trans = await con.BeginTransactionAsync(); // Transaction is started asynchronously
        int batchSize = 1000;
        DateTime currentDateTime = DateTime.Now; // Get the current DateTime

        try
        {
            // Delete existing data based on your conditions
            await con.ExecuteAsync($@"DELETE FROM `lcs_hr`.`hr_cash_consignments` WHERE `Station_id` = @city AND cour_id IN (" + string.Join(",", routeIds) + ") AND billing_date BETWEEN @todate AND @fromdate; ",
                new { @todate = todate, @fromdate = fromdate, @city = stationid }, transaction: trans, commandTimeout: int.MaxValue);

            // Prepare the insert query with the @CreatedDate parameter
            string query = @"INSERT INTO `lcs_hr`.`hr_cash_consignments` (
                        Billing_Type,
                        cn_number,
                        Station_id,
                        Station,
                        billing_date,
                        no_of_peices,
                        weight,
                        Weight_KG,
                        Weight_Type,
                        Weight_Bucket,
                        Shipment_id,
                        shipment_type,
                        dest_City_id,
                        Overnight_Zone,
                        Overland_Zone,
                        Destination,
                        Dest_P,
                        vendor_id,
                        vendor_name,
                        cour_id,
                        cour_Name,
                        express_id,
                        express_name,
                        remarks,
                        client_id,
                        company_id,
                        activity_date,
                        rate,
                        dec_value,
                        Insurance_Rate,
                        Insurance_Premium_Amt,
                        Gross_Amount,
                        status,
                        Criteria,
                        Commission_Rate,
                        BaseCommission,
                        MTDWeight_Bucket,
                        MTDCommission,
                        InsuranceCommission,
                        VASCommission_Rate,
                        VASAmount,
                        VASShipment,
                        VASCommission,
                        mtd_Amount,
                        TotalCommission,
                        CreatedDate
                      )
                      VALUES
                      (
                        @Billing_Type,
                        @cn_number,
                        @Station_id,
                        @Station,
                        @billing_date,
                        @no_of_peices,
                        @weight,
                        @Weight_KG,
                        @Weight_Type,
                        @Weight_Bucket,
                        @Shipment_id,
                        @shipment_type,
                        @dest_City_id,
                        @Overnight_Zone,
                        @Overland_Zone,
                        @Destination,
                        @Dest_P,
                        @vendor_id,
                        @vendor_name,
                        @Leopard_id,
                        @Leopard_Name,
                        @express_id,
                        @express_name,
                        @remarks,
                        @client_id,
                        @company_id,
                        @activity_date,
                        @rate,
                        @dec_value,
                        @Insurance_Rate,
                        @Insurance_Premium_Amt,
                        @Gross_Amount,
                        @status,
                        @Criteria,
                        @Commission_Rate,
                        @BaseCommission,
                        @MTDWeight_Bucket,
                        @MTDCommission,
                        @InsuranceCommission,
                        @VASCommission_Rate,
                        @VASAmount,
                        @VASShipment,
                        @VASCommission,
                        @mtd_Amount,
                        @TotalCommission,
                        @CreatedDate
                      );";

            // Insert data in chunks of 1000 rows
            for (int i = 0; i < dt.Count; i += batchSize)
            {
                var chunk = dt.Skip(i).Take(batchSize).ToList();
                noOfRowsInserted += await con.ExecuteAsync(query, chunk.Select(item => new
                {
                    item.Billing_Type,
                    item.cn_number,
                    item.Station_id,
                    item.Station,
                    item.billing_date,
                    item.no_of_peices,
                    item.weight,
                    item.Weight_KG,
                    item.Weight_Type,
                    item.Weight_Bucket,
                    item.Shipment_id,
                    item.shipment_type,
                    item.dest_City_id,
                    item.Overnight_Zone,
                    item.Overland_Zone,
                    item.Destination,
                    item.Dest_P,
                    item.vendor_id,
                    item.vendor_name,
                    item.Leopard_id,
                    item.Leopard_Name,
                    item.express_id,
                    item.express_name,
                    item.remarks,
                    item.client_id,
                    item.company_id,
                    item.activity_date,
                    item.rate,
                    item.dec_value,
                    item.Insurance_Rate,
                    item.Insurance_Premium_Amt,
                    item.Gross_Amount,
                    item.status,
                    item.Criteria,
                    item.Commission_Rate,
                    item.BaseCommission,
                    item.MTDWeight_Bucket,
                    item.MTDCommission,
                    item.InsuranceCommission,
                    item.VASCommission_Rate,
                    item.VASAmount,
                    item.VASShipment,
                    item.VASCommission,
                    item.mtd_Amount,
                    item.TotalCommission,
                    CreatedDate = currentDateTime // Pass the current datetime
                }), transaction: trans);
            }


            // Commit the transaction after all chunks are inserted
            trans.Commit(); // Use synchronous Commit() instead of CommitAsync()

            // Log the acknowledgment with the checked status
            bool chk = chkBillingStatus.Checked ? true : false;
            string confirmationQuery = @"INSERT INTO `hr_acknowledgment` VALUES(1," + StateHelper.userid + ",Now()," + chk + ",NULL,NULL,NULL)";
            DAL.ExecuteNonQuery(con, CommandType.Text, confirmationQuery);

            await con.CloseAsync();
        }
        catch (MySqlException ex)
        {
            // Rollback the transaction in case of an error
            Console.WriteLine("Hello World");
            trans.Rollback(); // Use synchronous Rollback() instead of RollbackAsync()
            ErrorLogger.LogError(ex.InnerException);
            throw;
        }

        return noOfRowsInserted;
    }

    // Old Method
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
    //            new MySqlParameter("@city",CityId),
    //            new MySqlParameter("@cityName",CityName.ToUpper()),
    //            new MySqlParameter("@empNo",txtEmployeeCode.Text),
    //            new MySqlParameter("@routeCodes",routeIds)
    //        };

    //    using (var con = DAL.GetConnection())
    //    {
    //        Data = LCS.GetDataTableSchema(con, "hr_commissionprocess").Tables[0];

    //    }
    //    MySqlCommand cmd = new MySqlCommand();


    //    using (var con = DAL.GetConnection())
    //    {
    //        // Domestic Credit
    //        qry.Append("SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID = 6 AND YEAR = " + _year + " AND MONTH = " + _month + " AND  `GlLocationId` IN (" + locationIDs.TrimEnd(',') + ") AND CourierID IN ("+ routeIds + "); ");
    //        // Local Credit
    //        qry.Append("SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID = 7 AND YEAR = " + _year + " AND MONTH = " + _month + " AND  `GlLocationId` IN (" + locationIDs.TrimEnd(',') + ") AND CourierID IN (" + routeIds + "); ");
    //        // International
    //        qry.Append("SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID = 8 AND YEAR = " + _year + " AND MONTH = " + _month + " AND  `GlLocationId` IN (" + locationIDs.TrimEnd(',') + ") AND CourierID IN (" + routeIds + "); ");
    //        // Dummy
    //        qry.Append("SELECT 1;");

    //        // COD Commission           
    //        qry.Append("SELECT Cour_id, City, Commission FROM hr_codcommission WHERE YEAR=@year AND MONTH=@month and city=@city And Cour_id IN (" + routeIds + "); ");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // OVERNIGHT
    //        qry.Append("SELECT hcc.cour_id, IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (17,9,40,41)  AND Cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // YELLOWBOX 1KG
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 1001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '21'  AND Cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // YELLOWBOX 2KG
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 2001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '22'  AND Cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // YELLOWBOX 5KG
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 5001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '23'  AND Cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // YELLOWBOX 10KG
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 10001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '24'  AND Cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // YELLOWBOX 25KG
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 25001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '25'  AND Cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // FLAYER
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id='20'  AND Cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service ;");

    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // ECONOMY
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (2,39,43,33,42)  AND Cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // OVERLAND
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 10001, 'KG', 'ADDKG') AS Service,hcc.Overland_Zone zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (3,8,38)  AND Cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // PREPAID
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 251, '250GM', '500GM') AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local','Outstation') AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id ='26'  AND Cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service ;");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // LOVELINE
    //        //qry.Append("SELECT hcc.cour_id,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id ='4' GROUP BY hcc.cour_id;");
    //        //Per Packet Query
    //        qry.Append("SELECT hcc.cour_id,hcc.Net_Amt AS amount,hcc.Insurance_Comm AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id ='4'  AND Cour_id IN (" + routeIds + ");");
    //        //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
    //        // INTERNATIONAL
    //        //-- Old Commisson query qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,COUNT(hcc.cn_number) Cn_numbers,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN ('6','7') GROUP BY hcc.cour_id, Service ;");
    //        //qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,COUNT(hcc.cn_number) Cn_numbers,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN ('6','7') GROUP BY hcc.cour_id ;");
    //        //Per Packet Query
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,hcc.cn_number as cn_numbers,hcc.Net_Amt AS  amount,hcc.Insurance_Comm AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (6,7,34,47)  AND Cour_id IN (" + routeIds + ") ;");
    //        qry.Append($@"SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID in (11) AND YEAR = {_year} AND MONTH = {_month}  AND `GlLocationId` IN ({locationIDs.TrimEnd(',')})  AND CourierID IN (" + routeIds + ");");
    //        qry.Append($@"SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID in (12) AND YEAR = {_year} AND MONTH = {_month}  AND `GlLocationId` IN ({locationIDs.TrimEnd(',')})  AND CourierID IN (" + routeIds + ");");

    //        // Mofa Office to Office
    //        qry.Append($@" SELECT hcc.cour_id,'MOFA OFFICE TO OFFICE' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
    //                        IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,
    //                        SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com
    //                         FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date 
    //                        BETWEEN @todate AND @fromdate AND hcc.Shipment_id =27  AND Cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone ;");
    //        // Mofa Office to DoorStep
    //        qry.Append($@" SELECT hcc.cour_id,'MOFA OFFICE TO DOORSTEP' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
    //                        IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,
    //                        SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com
    //                         FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date 
    //                        BETWEEN @todate AND @fromdate AND hcc.Shipment_id =28  AND Cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone ;");
    //        // YELLOWBOX 15KG
    //        qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Net_Amt) AS amount,SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = 32 AND Cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service ;");

    //        //rms cod booking 
    //        qry.Append($@"SELECT hcc.cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id,'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Net_Amt) amount, SUM(hcc.Insurance_Comm) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id ={stationid}  AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = 99 GROUP BY hcc.cour_id, Zone,Service; ");


    //        // RBI_CashExpressBooking
    //        qry.Append("SELECT hcc.cour_id,(CASE WHEN(hcc.Shipment_id IN(20, 17, 18, 19, 9, 40, 41) AND(hcc.weight / 1000) <= 2) THEN 79 WHEN(hcc.Shipment_id IN(20, 17, 18, 19, 9, 40, 41) AND(hcc.weight / 1000) > 2) THEN 80 ELSE 0 END)  AS RateID , SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid and  hcc.cour_id IN (" + routeIds + ") AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (20,17,18,19,9,40,41) GROUP BY hcc.cour_id, RateID ;");
    //        //RBI CASH LEOPARDS BOX Booking Above 2 KG
    //        qry.Append("SELECT hcc.cour_id, 81  AS RateID,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND  hcc.cour_id IN (" + routeIds + ") AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (23,24,25,32) GROUP BY hcc.cour_id, RateID ;");

    //        //RBI CASH ECONOMY Booking
    //        qry.Append("SELECT hcc.cour_id, 82  AS RateID,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND  hcc.cour_id IN (" + routeIds + ") AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (2,33,39,42,43) GROUP BY hcc.cour_id, RateID ;");
    //        //RBI CASH OVERLAND Booking
    //        qry.Append("SELECT hcc.cour_id, 83  AS RateID,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.cour_id IN (" + routeIds + ") AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (3,8,38) GROUP BY hcc.cour_id, RateID ;");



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

    //        dom_credit = 0;
    //        local_credit = 0;
    //        dld = 0;
    //        domesticDelivery = 0;
    //        INTL_credit = 0;
    //        COD = 0;
    //        weight = 0;
    //        r_weight = 0;
    //        overnight = 0;
    //        YB1KG = 0;
    //        YB2KG = 0;
    //        YB5KG = 0;
    //        YB10KG = 0;
    //        YB15KG = 0;
    //        YB25KG = 0;
    //        Flayers = 0;
    //        Detain = 0;
    //        Overland = 0;
    //        Prepaid = 0;
    //        Loveline = 0;
    //        INTL_Cash = 0;
    //        MOTO = 0;
    //        MOTD = 0;
    //        rsmCod = 0;
    //        CASH_EXP_BKG_UpTo_2Kg = 0;
    //        CASH_EXP_BKG_Above_2Kg = 0;
    //        CASH_Leop_BOX_Above_2Kg = 0;
    //        CASH_Economy_Booking = 0;
    //        CASH_OLE_Booking = 0;
    //        retailDeduction = 0;
    //        InsuranceCom = 0;
    //        tempIncAmt = 0;
    //        int codetype = Convert.ToInt32(dr["CodeType"]);
    //        bool IsRbiExclude = Convert.ToBoolean(dr["RBIExclude"]);
    //        drr = Ds.Tables["Dom_Cr"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //        if (drr.Count() > 0)
    //        {
    //            dom_credit = Convert.ToDecimal(drr[0][2]);
    //        }
    //        drr = null;

    //        drr = Ds.Tables["Lcl_Cr"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //        if (drr.Count() > 0)
    //        {
    //            local_credit = Convert.ToDecimal(drr[0][2]);
    //        }
    //        drr = null;

    //        drr = Ds.Tables["Intl_Cr"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //        if (drr.Count() > 0)
    //        {

    //            INTL_credit = Convert.ToDecimal(drr[0][2]);
    //        }
    //        //  drr = null;


    //        //if (dr["Porter"].ToString() == "Y")
    //        //{
    //        //    drr = Ds.Tables["Porter"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //        //    if (drr.Count() > 0)
    //        //    {
    //        //        weight = Convert.ToInt32(drr[0][1]);
    //        //        if (weight > 3000)
    //        //        {
    //        //            r_weight = weight - 3000;
    //        //            weight = 3000;
    //        //        }
    //        //        Porter += Convert.ToDecimal(weight * 0.40);
    //        //        Porter += Convert.ToDecimal(r_weight * 0.20);
    //        //    }
    //        //    drr = null;
    //        //}
    //        drr = null;


    //        drr = Ds.Tables["LOC_Delivery"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //        if (drr.Count() > 0)
    //        {
    //            dld = Convert.ToDecimal(drr[0][2]);

    //        }
    //        drr = null;

    //        drr = Ds.Tables["DOM_Delivery"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //        if (drr.Count() > 0)
    //        {
    //            domesticDelivery = Convert.ToDecimal(drr[0][2]);

    //        }


    //        drr = null;
    //        drr = Ds.Tables["COD"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //        if (drr.Count() > 0)
    //        {
    //            COD = Convert.ToInt32(drr[0][2]);
    //        }
    //        drr = null;



    //        if (!new List<int> { 4, 10, 11 }.Contains(codetype) && !IsRbiExclude)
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
    //                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                     
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (overnight + tempIncAmt) * 2 / 100;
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
    //                     
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (Flayers + tempIncAmt) * 2 / 100;
    //                }
    //            }


    //        }




    //        drr = null;


    //        drr = Ds.Tables["YELLOWBOX1KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //        if (drr.Count() > 0)
    //        {
    //            tempIncAmt = 0;
    //            foreach (DataRow drt in drr)
    //            {
    //                if (drt["Service"].ToString() == "KG")
    //                {
    //                    if (drt["zone"].ToString() == "Local")
    //                    {
    //                        YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_1KG_LCL"])) / 100;
    //                    }
    //                    else if (drt["zone"].ToString() == "Same Zone")
    //                    {
    //                        YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_1KG_SAME"])) / 100;
    //                    }
    //                    else if (drt["zone"].ToString() == "Other Zone")
    //                    {
    //                        YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_1KG_OTHER"])) / 100;
    //                    }
    //                }
    //                else if (drt["Service"].ToString() == "ADDKG")
    //                {
    //                    if (drt["zone"].ToString() == "Local")
    //                    {
    //                        YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A1KG_LCL"])) / 100;
    //                    }
    //                    else if (drt["zone"].ToString() == "Same Zone")
    //                    {
    //                        YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A1KG_SAME"])) / 100;
    //                    }
    //                    else if (drt["zone"].ToString() == "Other Zone")
    //                    {
    //                        YB1KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A1KG_OTHER"])) / 100;
    //                    }
    //                }
    //                //YB1KG += (Convert.ToDecimal(drt["Ins_Com"]));
    //                tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                 

    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (YB1KG + tempIncAmt) * 2 / 100;
    //            }
    //        }
    //        drr = null;

    //        drr = Ds.Tables["YELLOWBOX2KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //        if (drr.Count() > 0)
    //        {
    //            tempIncAmt = 0;
    //            foreach (DataRow drt in drr)
    //            {
    //                if (drt["Service"].ToString() == "KG")
    //                {
    //                    if (drt["zone"].ToString() == "Local")
    //                    {
    //                        YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_2KG_LCL"])) / 100;
    //                    }
    //                    else if (drt["zone"].ToString() == "Same Zone")
    //                    {
    //                        YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_2KG_SAME"])) / 100;
    //                    }
    //                    else if (drt["zone"].ToString() == "Other Zone")
    //                    {
    //                        YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_2KG_OTHER"])) / 100;
    //                    }
    //                }
    //                else if (drt["Service"].ToString() == "ADDKG")
    //                {
    //                    if (drt["zone"].ToString() == "Local")
    //                    {
    //                        YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A2KG_LCL"])) / 100;
    //                    }
    //                    else if (drt["zone"].ToString() == "Same Zone")
    //                    {
    //                        YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A2KG_SAME"])) / 100;
    //                    }
    //                    else if (drt["zone"].ToString() == "Other Zone")
    //                    {
    //                        YB2KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A2KG_OTHER"])) / 100;
    //                    }
    //                }
    //                //YB2KG += (Convert.ToDecimal(drt["Ins_Com"]));
    //                tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                 

    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (YB2KG + tempIncAmt) * 2 / 100;
    //            }
    //        }
    //        drr = null;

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
    //                     
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (YB5KG + tempIncAmt) * 2 / 100;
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
    //                     
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (YB10KG + tempIncAmt) * 2 / 100;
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
    //                            YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_15KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_15KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                    else if (drt["Service"].ToString() == "ADDKG")
    //                    {
    //                        if (drt["zone"].ToString() == "Local")
    //                        {
    //                            YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A15KG_LCL"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Same Zone")
    //                        {
    //                            YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A15KG_SAME"])) / 100;
    //                        }
    //                        else if (drt["zone"].ToString() == "Other Zone")
    //                        {
    //                            YB15KG += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_YB_A15KG_OTHER"])) / 100;
    //                        }
    //                    }
    //                    // YB15KG += (Convert.ToDecimal(drt["Ins_Com"]));
    //                    tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                     
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (YB15KG + tempIncAmt) * 2 / 100;
    //                }
    //            }
    //            drr = null;

    //            drr = Ds.Tables["YELLOWBOX25KG"].Select("cour_id = '" + dr["RouteCode"] + "'");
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
    //                     
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (YB25KG + tempIncAmt) * 2 / 100;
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
    //                     
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (Detain + tempIncAmt) * 2 / 100;
    //                }
    //            }

    //        }

    //        drr = null;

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
    //                     
    //                }
    //                if (codetype == 4)
    //                {
    //                    retailDeduction += (Overland + tempIncAmt) * 2 / 100;
    //                }
    //            }
    //        }

    //        drr = null;





    //        drr = Ds.Tables["PREPAID"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //        if (drr.Count() > 0)
    //        {
    //            tempIncAmt = 0;
    //            foreach (DataRow drt in drr)
    //            {
    //                if (drt["Service"].ToString() == "250GM")
    //                {
    //                    if (drt["zone"].ToString() == "Outstation")
    //                    {
    //                        Prepaid += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_PP_250_OTHER"])) / 100;
    //                    }
    //                }
    //                else if (drt["Service"].ToString() == "500GM")
    //                {
    //                    if (drt["zone"].ToString() == "Local")
    //                    {
    //                        Prepaid += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_PP_500_LCL"])) / 100;
    //                    }
    //                    else if (drt["zone"].ToString() == "Outstation")
    //                    {
    //                        Prepaid += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_PP_500_OTHER"])) / 100;
    //                    }
    //                }
    //                // Prepaid += (Convert.ToDecimal(drt["Ins_Com"]));
    //                tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                 
    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (Prepaid + tempIncAmt) * 2 / 100;
    //            }
    //        }
    //        drr = null;


    //        //drr = null;
    //        //CZ_LL_ALL_FIX, CZ_INT_ALL_FIX
    //        drr = Ds.Tables["LOVELINE"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //        if (drr.Count() > 0)
    //        {
    //            tempIncAmt = 0;
    //            foreach (DataRow drt in drr)
    //            {
    //                if (((Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL"])) / 100) > Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL_FIX"]))
    //                    Loveline += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL"])) / 100;
    //                Loveline += Convert.ToDecimal(dt_rates.Rows[0]["CZ_LL_ALL_FIX"]);
    //                // Loveline += (Convert.ToDecimal(drt["Ins_Com"]));
    //                tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                 

    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (Loveline + tempIncAmt) * 2 / 100;
    //            }
    //        }
    //        drr = null;

    //        drr = Ds.Tables["INTERNATIONAL"].Select("cour_id = '" + dr["RouteCode"] + "'");
    //        if (drr.Count() > 0)
    //        {
    //            tempIncAmt = 0;
    //            foreach (DataRow drt in drr)
    //            {
    //                if (((Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL"])) / 100) > Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL_FIX"]))
    //                    INTL_Cash += (Convert.ToDecimal(drt["amount"]) * Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL"])) / 100;
    //                INTL_Cash += Convert.ToDecimal(dt_rates.Rows[0]["CZ_INT_ALL_FIX"]);
    //                //  INTL_Cash += (Convert.ToDecimal(drt["Ins_Com"]));
    //                tempIncAmt += (Convert.ToDecimal(drt["Ins_Com"]));
    //                 
    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (INTL_Cash + tempIncAmt) * 2 / 100;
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
    //                 
    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (MOTO + tempIncAmt) * 2 / 100;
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
    //                 
    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (MOTD + tempIncAmt) * 2 / 100;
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
    //                 
    //            }
    //            if (codetype == 4)
    //            {
    //                retailDeduction += (rsmCod + tempIncAmt) * 2 / 100;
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

    //        // if (dom_credit > 0 || local_credit > 0 || dld > 0 || pmcl > 0 || INTL_Cash > 0 || Porter > 0 || COD > 0)
    //        //if(dom_credit > 0 || local_credit > 0 || dld > 0 || pmcl > 0 || INTL_credit > 0 || Porter > 0 || COD > 0 || weight > 0 || r_weight > 0 || overnight > 0 || YB1KG > 0 || YB2KG > 0 || YB5KG > 0 || YB10KG > 0 || YB25KG > 0 || Flayers > 0 || Detain > 0 || Overland > 0 || Prepaid > 0 || Loveline > 0 || INTL_Cash > 0 )

    //        DataRow row = Data.NewRow();
    //        //  emp_no = dt_emproutes.Select("RouteCode ='" + dr["cour_id"] + "'");

    //        row["Year"] = ddlYear.SelectedValue;
    //        row["Month"] = ddlMonth.SelectedValue;
    //        row["citycode"] = CityId;
    //        row["Cour_id"] = dr["RouteCode"].ToString();
    //        row["emp_no"] = dr["Emp_No"].ToString();
    //        row["DOM_CREDIT"] = dom_credit;
    //        row["LOCAL_CREDIT"] = local_credit;
    //        row["LOCAL_DLD"] = dld;
    //        row["INTL_CREDIT"] = INTL_credit;
    //        row["DomesticDelivery"] = domesticDelivery;
    //        row["COD"] = COD;
    //        row["OVERNIGHT"] = overnight;
    //        row["YB1KG"] = YB1KG;
    //        row["YB2KG"] = YB2KG;
    //        row["YB5KG"] = YB5KG;
    //        row["YB10KG"] = YB10KG;
    //        row["YB15KG"] = YB15KG;
    //        row["YB25KG"] = YB25KG;
    //        row["FLAYER"] = Flayers;
    //        row["DETAIN"] = Detain;
    //        row["OVERLAND"] = Overland;
    //        row["PREPAID"] = Prepaid;
    //        row["LOVELINE"] = Loveline;
    //        row["INTL_CASH"] = INTL_Cash;
    //        row["MOFA_OTO"] = MOTO;
    //        row["MOFA_OTD"] = MOTD;
    //        row["Rms_Cod_Booking"] = rsmCod;
    //        row["CASH_EXP_BKG_UpTo_2Kg"] = CASH_EXP_BKG_UpTo_2Kg;
    //        row["CASH_EXP_BKG_Above_2Kg"] = CASH_EXP_BKG_Above_2Kg;
    //        row["CASH_Leop_BOX_Above_2Kg"] = CASH_Leop_BOX_Above_2Kg;
    //        row["CASH_Economy_Booking"] = CASH_Economy_Booking;
    //        row["CASH_OLE_Booking"] = CASH_OLE_Booking;
    //        row["Insurance_Com"] = InsuranceCom;
    //        row["Retail_Deduction"] = 0; //retailDeduction;
    //        row["CreatedBy"] = StateHelper.userid;
    //        row["CreatedDate"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");



    //        Data.Rows.Add(row);
    //    }

    //    return Data;
    //}
    //private async Task<bool> ProcessOLERecords(DataTable dtCash)
    //{

    //    using (var con = DAL.GetConnection())
    //    {
    //        var trans = await con.BeginTransactionAsync();
    //        try
    //        {



    //            var objOLE_Dispatch_Proper = await con.QueryAsync<OLECommission>(@"SELECT `GlLocationId`,SUM(`OleCommission`) AS OleCommission FROM `hr_olecommissionprocess` WHERE YEAR = @year AND MONTH = @month AND RateId = 2 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
    //                     WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
    //                     WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city))) GROUP BY `GlLocationId`;", new { @year = _year, @month = _month, @city = CityId }, commandTimeout: int.MaxValue);



    //            // OLE_Transit_Dispatch
    //            var objOLE_Transit_Dispatch = await con.QueryAsync<OLECommission>(@"SELECT `GlLocationId`,SUM(`OleCommission`) AS OleCommission FROM `hr_olecommissionprocess` WHERE YEAR = @year AND MONTH = @month AND RateId = 3 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
    //                     WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
    //                     WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city))) GROUP BY `GlLocationId`;", new { @year = _year, @month = _month, @city = CityId }, commandTimeout: int.MaxValue);



    //            // OLE_Delivery_OPS
    //            var objOLE_Delivery_OPS = await con.QueryAsync<OLECommission>(@"SELECT `GlLocationId`,SUM(`OleCommission`) AS OleCommission FROM `hr_olecommissionprocess` WHERE YEAR = @year AND MONTH = @month AND RateId = 4 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
    //                     WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
    //                     WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city))) GROUP BY `GlLocationId`;", new { @year = _year, @month = _month, @city = CityId }, commandTimeout: int.MaxValue);



    //            // OLE_Credit_Booking
    //            var OLE_Credit_Booking = await con.QueryAsync<OLECommission>($@"SELECT RateID, `CourierID` ,rt.`Emp_No` ,`GlLocationId`,OleCommission FROM `hr_olecommissionprocess` cp
    //                      INNER JOIN `hr_employeeroutecode` rt ON rt.`RouteCode`= cp.`CourierID` AND ToDate IS NULL AND cp.`GlLocationId` = rt.`LocationId`
    //                    WHERE  ifnull(rt.CodeType,0)  IN (9) AND YEAR = @year AND MONTH = @month AND RateId = 1 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
    //                     WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
    //                     WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city)))  AND rt.`Emp_No` = @emp AND rt.`RouteCode` IN ({routeIds});", new { @year = _year, @month = _month, @city = CityId,@emp=txtEmployeeCode.Text,@routeCode = routeIds }, commandTimeout: int.MaxValue);


    //            // OLE_Delivery
    //            var OLE_Delivery = await con.QueryAsync<OLECommission>($@"SELECT RateID, `CourierID` ,rt.`Emp_No` ,`GlLocationId`,OleCommission FROM `hr_olecommissionprocess` cp
    //                      INNER JOIN `hr_employeeroutecode` rt ON rt.`RouteCode`= cp.`CourierID` AND ToDate IS NULL AND cp.`GlLocationId` = rt.`LocationId`
    //                    WHERE ifnull(rt.CodeType,0) NOT IN (3,10,11) AND YEAR = @year AND MONTH = @month AND RateId = 5 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
    //                     WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
    //                     WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city))) AND rt.`Emp_No` = @emp AND rt.`RouteCode` IN ({routeIds});", new { @year = _year, @month = _month, @city = CityId, @emp = txtEmployeeCode.Text, @routeCode = routeIds }, commandTimeout: int.MaxValue);

    //            var CorporateRBI = await con.QueryAsync<OLECommission>($@"SELECT DISTINCT RateID, `CourierID` ,rt.`Emp_No` ,`GlLocationId`,OleCommission FROM `hr_olecommissionprocess` cp
    //                INNER JOIN `hr_employeeroutecode` rt ON rt.`RouteCode`= cp.`CourierID` AND ToDate IS NULL AND cp.`GlLocationId` = rt.`LocationId`
    //                WHERE  IFNULL(rt.CodeType,0) NOT IN (3,10,11) AND YEAR = @year AND MONTH = @month AND rt.Emp_No=@emp  AND rt.`RouteCode` IN ({routeIds}) AND RateId IN (8,84,85,86,87,88,89,90,91,92,93,94,95)
    //                AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
    //                WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
    //                WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city)));", new { @year = _year, @month = _month,@city=CityId, @emp = txtEmployeeCode.Text }, commandTimeout: int.MaxValue);



    //            int days = DateTime.DaysInMonth(_year, _month);



    //            var rs = await con.QueryAsync<OLEEmpList>($@"SELECT NULL AS Cour_id, NULL AS CodeType, el.Emp_no,l.`LocationId`
    //                                                        ,((@days-att.`Sundays` + att.`adjustmentAbsent`) - att.`Absents`) AS WD
    //                                                        ,el.`IsEligible` ,CommissionId FROM `hr_empcommissioneligibility` el
    //                                                        INNER JOIN lcs_hr.`hr_employeelocationdetails` l ON el.`Emp_no` = l.`Emp_No` AND l.`ToDate` IS NULL 
    //                                                        INNER JOIN `hr_employeeattendanceprocess` att ON att.`emp_no` = el.`Emp_no` AND YEAR = @year AND MONTH = @month
    //                                                        WHERE `CommissionId` IN (2,3,4) AND `IsEligible` = TRUE AND l.`LocationId` IN ({locationIDs.TrimEnd(',')})  
    //                                                        UNION ALL
    //                                                        SELECT 
    //                                                            rt.`RouteCode` AS Cour_id,
    //                                                            rt.CodeType ,
    //                                                            e.EMP_NO,
    //                                                            L.LocationId,
    //                                                           ((@days-att.`Sundays` + att.`adjustmentAbsent`) - att.`Absents`) AS WD,
    //                                                            IF(d.`Courier_Dept` = 'Y',cast_to_bit(1),cast_to_bit(0)) AS `IsEligible`, 0 AS `CommissionId`
    //                                                            FROM lcs_hr.hr_employeepersonaldetail e
    //                                                            INNER JOIN lcs_hr.`hr_employeelocationdetails` l ON e.EMP_NO = l.`Emp_No` AND l.`ToDate` IS NULL 
    //                                                            INNER JOIN `hr_employeedepartmentdetails` dp ON dp.`Emp_No` = e.EMP_NO AND dp.ToDate IS NULL
    //                                                            INNER JOIN `hr_subdepartment` d ON d.`SDID` = dp.`DeptCode` 
    //                                                            LEFT OUTER JOIN `hr_employeeroutecode` rt ON rt.`Emp_No`= e.`Emp_no` AND rt.ToDate IS NULL AND l.`LocationId` = rt.`LocationId`
    //                                                        left JOIN `hr_employeeattendanceprocess` att ON att.`emp_no` = e.EMP_NO AND YEAR = @year AND MONTH = @month
    //                                                        WHERE ifnull(rt.CodeType,0) NOT IN (3,10,11) AND e.left_date IS NULL AND l.`LocationId` IN ({locationIDs.TrimEnd(',')}) And e.Emp_no = @empNo  ", new { @year = _year, @month = _month, @loc = locationIDs.TrimEnd(','), @days = days,@empNo = txtEmployeeCode.Text }, commandTimeout: int.MaxValue);




    //            var allemps = rs.ToList();

    //         foreach (var item in OLE_Credit_Booking)
    //            {
    //                allemps.Add(new OLEEmpList
    //                {
    //                    Emp_no = item.Emp_No,
    //                    Cour_id = item.CourierID,
    //                    OLE_Credit_Booking = item.oleCommission
    //                });
    //            }  

    //            foreach (var item in OLE_Delivery)
    //            {
    //                allemps.Add(new OLEEmpList
    //                {
    //                    Emp_no = item.Emp_No,
    //                    Cour_id = item.CourierID,
    //                    OLE_Delivery = item.oleCommission
    //                });
    //            }


    //            var CommID2To4Emp = new List<OLEEmpList>(); //allemps.Where(x => x.CommissionId == 2 || x.CommissionId == 3 || x.CommissionId == 4).ToList();

    //            foreach (var item in objOLE_Dispatch_Proper)
    //            {
    //                var emps = allemps.Where(x => x.LocationId == item.GlLocationId && x.CommissionId == 2).ToList();
    //                if (emps.Count > 0)
    //                {
    //                    if (emps.Sum(x => x.WD) > 0)
    //                    {
    //                        var comm = item.oleCommission / emps.Sum(x => x.WD);
    //                        emps.ForEach(x =>
    //                        {
    //                            x.OLEDispatchProperAmount = x.WD * comm;
    //                        });
    //                    }

    //                    //CommID2To4Emp.AddRange(emps);
    //                }

    //            }

    //            foreach (var item in objOLE_Transit_Dispatch)
    //            {
    //                var emps = allemps.Where(x => x.LocationId == item.GlLocationId && x.CommissionId == 3).ToList();
    //                if (emps.Count > 0)
    //                {
    //                    if (emps.Sum(x => x.WD) > 0)
    //                    {
    //                        var comm = item.oleCommission / emps.Sum(x => x.WD);
    //                        emps.ForEach(x =>
    //                        {
    //                            x.OLETransitDispatchAmount = x.WD * comm;
    //                        });
    //                    }
    //                    //CommID2To4Emp.AddRange(emps);
    //                }

    //            }

    //            foreach (var item in objOLE_Delivery_OPS)
    //            {
    //                var emps = allemps.Where(x => x.LocationId == item.GlLocationId && x.CommissionId == 4).ToList();
    //                if (emps.Count > 0)
    //                {
    //                    if (emps.Sum(x => x.WD) > 0)
    //                    {
    //                        var comm = item.oleCommission / emps.Sum(x => x.WD);
    //                        emps.ForEach(x =>
    //                        {
    //                            x.OLEDeliveryOPSAmount = x.WD * comm;
    //                        });
    //                    }
    //                    //CommID2To4Emp.AddRange(emps);
    //                }

    //            }

    //            foreach (var item in CorporateRBI)
    //            {
    //                allemps.Add(new OLEEmpList
    //                {
    //                    Emp_no = item.Emp_No,
    //                    Cour_id = item.CourierID,
    //                    CEB_Upto_2KG = item.RateID == 75 ? item.oleCommission : 0,
    //                    CEB_Above_2KG = item.RateID == 76 ? item.oleCommission : 0,
    //                    ECON_Credit_Booking = item.RateID == 77 ? item.oleCommission : 0,
    //                    OLE_CORP_Booking = item.RateID == 78 ? item.oleCommission : 0,

    //                    CEB_Upto_2KG_Exis = item.RateID == 84 ? item.oleCommission : 0,
    //                    CEB_Upto_2KG_New = item.RateID == 85 ? item.oleCommission : 0,
    //                    CEB_Above_2Kg_Exis = item.RateID == 86 ? item.oleCommission : 0,
    //                    CEB_Above_2Kg_New = item.RateID == 87 ? item.oleCommission : 0,

    //                    ECON_Credit_Booking_Exis = item.RateID == 88 ? item.oleCommission : 0,
    //                    ECON_Credit_Booking_New = item.RateID == 89 ? item.oleCommission : 0,

    //                    OLE_CORP_Booking_Exis = item.RateID == 90 ? item.oleCommission : 0,
    //                    OLE_CORP_Booking_New = item.RateID == 91 ? item.oleCommission : 0,

    //                    Project_Local_Exis = item.RateID == 92 ? item.oleCommission : 0,
    //                    Project_Local_New = item.RateID == 93 ? item.oleCommission : 0,
    //                    Project_Domestic_Exis = item.RateID == 94 ? item.oleCommission : 0,
    //                    Project_Domestic_New = item.RateID == 95 ? item.oleCommission : 0,

    //                });
    //            }

    //            //CommID2To4Emp.AddRange(rs.Where(x => x.IsEligible && x.CommissionId == 0));

    //            List<OLEEmpList> tempList = new List<OLEEmpList>();

    //            foreach (var item in allemps.GroupBy(x => new { x.Emp_no, x.Cour_id}))
    //            {
    //                var obj = new OLEEmpList();
    //                obj.Emp_no = item.Key.Emp_no;
    //                obj.OLEDispatchProperAmount = item.Sum(x => x.OLEDispatchProperAmount);
    //                obj.OLETransitDispatchAmount = item.Sum(x => x.OLETransitDispatchAmount);
    //                obj.OLEDeliveryOPSAmount = item.Sum(x => x.OLEDeliveryOPSAmount);
    //                obj.OLE_Delivery = item.Sum(x => x.OLE_Delivery);
    //                obj.OLE_Credit_Booking = item.Sum(x => x.OLE_Credit_Booking);
    //                obj.CEB_Upto_2KG = item.Sum(x => x.CEB_Upto_2KG);
    //                obj.CEB_Above_2KG = item.Sum(x => x.CEB_Above_2KG);
    //                obj.ECON_Credit_Booking = item.Sum(x => x.ECON_Credit_Booking);
    //                obj.OLE_CORP_Booking = item.Sum(x => x.OLE_CORP_Booking);

    //                obj.CEB_Upto_2KG_Exis = item.Sum(x => x.CEB_Upto_2KG_Exis);
    //                obj.CEB_Upto_2KG_New = item.Sum(x => x.CEB_Upto_2KG_New);
    //                obj.CEB_Above_2Kg_Exis = item.Sum(x => x.CEB_Above_2Kg_Exis);
    //                obj.CEB_Above_2Kg_New = item.Sum(x => x.CEB_Above_2Kg_New);
    //                obj.ECON_Credit_Booking_Exis = item.Sum(x => x.ECON_Credit_Booking_Exis);
    //                obj.ECON_Credit_Booking_New = item.Sum(x => x.ECON_Credit_Booking_New);
    //                obj.OLE_CORP_Booking_Exis = item.Sum(x => x.OLE_CORP_Booking_Exis);
    //                obj.OLE_CORP_Booking_New = item.Sum(x => x.OLE_CORP_Booking_New);
    //                obj.Project_Local_Exis = item.Sum(x => x.Project_Local_Exis);
    //                obj.Project_Local_New = item.Sum(x => x.Project_Local_New);
    //                obj.Project_Domestic_Exis = item.Sum(x => x.Project_Domestic_Exis);
    //                obj.Project_Domestic_New = item.Sum(x => x.Project_Domestic_New);

    //                obj.Cour_id = item.Key.Cour_id;
    //              //  obj.CodeType = item.Key.CodeType;
    //                obj.IsEligible = item.FirstOrDefault().IsEligible;
    //                obj.CodeType = item.First().CodeType;
    //                obj.WD = item.FirstOrDefault().WD;
    //                tempList.Add(obj);
    //            }

    //            allemps = tempList;

    //            foreach (var item in dtCash.AsEnumerable())
    //            {

    //                var empNo = item.Field<string>("emp_no");
    //                var courID = item.Field<string>("Cour_id");



    //              //  var emps = allemps.Where(x => x.Emp_no == empNo);
    //                allemps = allemps.Where(x => x.Emp_no == empNo).ToList();

    //                if (allemps.Any())
    //                {
    //                    foreach (var emp in allemps)
    //                    {
    //                        if (emp.Cour_id == courID)
    //                        {
    //                            emp.Cour_id = item.Field<string>("Cour_id");
    //                            emp.DOM_CREDIT = item.Field<decimal>("DOM_CREDIT");
    //                            emp.LOCAL_CREDIT = item.Field<decimal>("LOCAL_CREDIT");
    //                            emp.LOCAL_DLD = item.Field<decimal>("LOCAL_DLD");
    //                            emp.INTL_CREDIT = item.Field<decimal>("INTL_CREDIT");
    //                            emp.DomesticDlivery = item.Field<decimal>("DomesticDelivery");
    //                            emp.COD = item.Field<decimal>("COD");
    //                            emp.OVERNIGHT = item.Field<decimal>("OVERNIGHT");
    //                            emp.YB1KG = item.Field<decimal>("YB1KG");
    //                            emp.YB2KG = item.Field<decimal>("YB2KG");
    //                            emp.YB5KG = item.Field<decimal>("YB5KG");
    //                            emp.YB10KG = item.Field<decimal>("YB10KG");
    //                            emp.YB15KG = item.Field<decimal>("YB15KG");
    //                            emp.YB25KG = item.Field<decimal>("YB25KG");
    //                            emp.FLAYER = item.Field<decimal>("FLAYER");
    //                            emp.DETAIN = item.Field<decimal>("DETAIN");
    //                            emp.OVERLAND = item.Field<decimal>("OVERLAND");
    //                            emp.PREPAID = item.Field<decimal>("PREPAID");
    //                            emp.LOVELINE = item.Field<decimal>("LOVELINE");
    //                            emp.INTL_CASH = item.Field<decimal>("INTL_CASH");
    //                            emp.MOFA_OTO = item.Field<decimal>("MOFA_OTO");
    //                            emp.MOFA_OTD = item.Field<decimal>("MOFA_OTD");
    //                            emp.RMS_COD = item.Field<decimal>("Rms_Cod_Booking");
    //                            emp.CASH_EXP_BKG_UpTo_2Kg = item.Field<decimal>("CASH_EXP_BKG_UpTo_2Kg");
    //                            emp.CASH_EXP_BKG_Above_2Kg = item.Field<decimal>("CASH_EXP_BKG_Above_2Kg");
    //                            emp.CASH_Leop_BOX_Above_2Kg = item.Field<decimal>("CASH_Leop_BOX_Above_2Kg");
    //                            emp.CASH_Economy_Booking = item.Field<decimal>("CASH_Economy_Booking");
    //                            emp.CASH_OLE_Booking = item.Field<decimal>("CASH_OLE_Booking");
    //                            emp.RetailDeduction = item.Field<decimal>("Retail_Deduction");
    //                            emp.Insurance_Com = item.Field<decimal>("Insurance_Com");
    //                        }
    //                    }
    //                }
    //                else
    //                {
    //                    var upemp = new OLEEmpList();
    //                    upemp.Emp_no = empNo.ToString();
    //                    upemp.Cour_id = courID.ToString();
    //                    upemp.DOM_CREDIT = item.Field<decimal>("DOM_CREDIT");
    //                    upemp.LOCAL_CREDIT = item.Field<decimal>("LOCAL_CREDIT");
    //                    upemp.LOCAL_DLD = item.Field<decimal>("LOCAL_DLD");
    //                    upemp.INTL_CREDIT = item.Field<decimal>("INTL_CREDIT");
    //                    upemp.DomesticDlivery = item.Field<decimal>("DomesticDelivery");
    //                    upemp.COD = item.Field<decimal>("COD");
    //                    upemp.OVERNIGHT = item.Field<decimal>("OVERNIGHT");
    //                    upemp.YB1KG = item.Field<decimal>("YB1KG");
    //                    upemp.YB2KG = item.Field<decimal>("YB2KG");
    //                    upemp.YB5KG = item.Field<decimal>("YB5KG");
    //                    upemp.YB10KG = item.Field<decimal>("YB10KG");
    //                    upemp.YB15KG = item.Field<decimal>("YB15KG");
    //                    upemp.YB25KG = item.Field<decimal>("YB25KG");
    //                    upemp.FLAYER = item.Field<decimal>("FLAYER");
    //                    upemp.DETAIN = item.Field<decimal>("DETAIN");
    //                    upemp.OVERLAND = item.Field<decimal>("OVERLAND");
    //                    upemp.PREPAID = item.Field<decimal>("PREPAID");
    //                    upemp.LOVELINE = item.Field<decimal>("LOVELINE");
    //                    upemp.INTL_CASH = item.Field<decimal>("INTL_CASH");
    //                    upemp.MOFA_OTO = item.Field<decimal>("MOFA_OTO");
    //                    upemp.MOFA_OTD = item.Field<decimal>("MOFA_OTD");
    //                    upemp.RMS_COD = item.Field<decimal>("Rms_Cod_Booking");
    //                    upemp.CASH_EXP_BKG_UpTo_2Kg = item.Field<decimal>("CASH_EXP_BKG_UpTo_2Kg");
    //                    upemp.CASH_EXP_BKG_Above_2Kg = item.Field<decimal>("CASH_EXP_BKG_Above_2Kg");
    //                    upemp.CASH_Leop_BOX_Above_2Kg = item.Field<decimal>("CASH_Leop_BOX_Above_2Kg");
    //                    upemp.CASH_Economy_Booking = item.Field<decimal>("CASH_Economy_Booking");
    //                    upemp.CASH_OLE_Booking = item.Field<decimal>("CASH_OLE_Booking");
    //                    upemp.RetailDeduction = item.Field<decimal>("Retail_Deduction");
    //                    upemp.Insurance_Com = item.Field<decimal>("Insurance_Com");
    //                    allemps.Add(upemp);
    //                }
    //            }

    //            //old Columns
    //            //allemps.ForEach(w => { if (w.DOM_CREDIT + w.LOCAL_CREDIT + w.OLE_Credit_Booking > w.CEB_Upto_2KG + w.CEB_Above_2KG + w.OLE_CORP_Booking + w.ECON_Credit_Booking) { w.CEB_Upto_2KG = w.CEB_Above_2KG = w.ECON_Credit_Booking = w.OLE_CORP_Booking = 0; } else { w.DOM_CREDIT = w.LOCAL_CREDIT = w.OLE_Credit_Booking = 0; } });

    //            // Comment by Hammad for show all the values
    //            //allemps.ForEach(w => { 
    //            //    if (w.DOM_CREDIT + w.LOCAL_CREDIT + w.OLE_Credit_Booking > w.CEB_Upto_2KG + w.CEB_Above_2KG + w.OLE_CORP_Booking + w.ECON_Credit_Booking + w.CEB_Upto_2KG_Exis + w.CEB_Upto_2KG_New + w.CEB_Above_2Kg_Exis + + w.CEB_Above_2Kg_New + w.ECON_Credit_Booking_Exis + w.ECON_Credit_Booking_New + w.OLE_CORP_Booking_Exis + w.OLE_CORP_Booking_New + w.Project_Local_Exis + w.Project_Local_New + w.Project_Domestic_Exis + w.Project_Domestic_New)
    //            //    { w.CEB_Upto_2KG = w.CEB_Above_2KG = w.ECON_Credit_Booking = w.OLE_CORP_Booking = w.CEB_Upto_2KG_Exis = w.CEB_Upto_2KG_New = w.CEB_Above_2Kg_Exis = w.CEB_Above_2Kg_New = w.ECON_Credit_Booking_Exis = w.ECON_Credit_Booking_New  = w.OLE_CORP_Booking_Exis = w.OLE_CORP_Booking_New = w.Project_Local_Exis = w.Project_Local_New = w.Project_Domestic_Exis = w.Project_Domestic_New = 0; } 
    //            //    else { w.DOM_CREDIT = w.LOCAL_CREDIT = w.OLE_Credit_Booking = 0; } });

    //            string query = string.Empty;

    //            query = string.Format(@"

    //                        INSERT INTO hr_commissionprocess
    //                        (Year,Month,citycode,Cour_id,emp_no,DOM_CREDIT,LOCAL_CREDIT,LOCAL_DLD,DomesticDelivery,INTL_CREDIT,
    //                         `OLE_Dispatch_Proper`,`OLE_Transit_Dispatch`,`OLE_Delivery_OPS`,OLE_Credit_Booking,OLE_Delivery, COD,OVERNIGHT,YB1KG,YB2KG,YB5KG,YB10KG,YB15KG,YB25KG,FLAYER,
    //                          DETAIN,OVERLAND,PREPAID,LOVELINE,INTL_CASH,MOFA_OTO,MOFA_OTD,Rms_Cod_Booking,CEB_UpTo_2Kg,CEB_Above_2Kg,Cor_Economy_Booking,Cor_Ole_Booking,CEB_Upto_2KG_Exis,CEB_Upto_2KG_New,CEB_Above_2Kg_Exis,CEB_Above_2Kg_New,ECON_Credit_Booking_Exis,ECON_Credit_Booking_New,OLE_CORP_Booking_Exis ,OLE_CORP_Booking_New ,Project_Local_Exis ,Project_Local_New ,Project_Domestic_Exis,Project_Domestic_New,  
    //                         CASH_EXP_BKG_UpTo_2Kg,CASH_EXP_BKG_Above_2Kg,CASH_Leop_BOX_Above_2Kg,CASH_Economy_Booking,CASH_OLE_Booking,Insurance_Com,Retail_Deduction,`CreatedBy`,CreatedDate)  
    //                        VALUES
    //                          (
    //                            @Year,@Month,@citycode,@Cour_id,@emp_no,@DOM_CREDIT,@LOCAL_CREDIT,@LOCAL_DLD,@DomesticDelivery,@INTL_CREDIT,
    //                            @oleDispatchProper, @oleDispatchTransit,  @oleDeliveryOPS,@oleCreditBooking,@oleDelivery,@COD,@OVERNIGHT,@YB1KG,@YB2KG,@YB5KG,@YB10KG,@YB15KG,@YB25KG,@FLAYER
    //                           ,@DETAIN,@OVERLAND,@PREPAID,@LOVELINE,@INTL_CASH,@mOTO,@mOTD,@rmsCOD, @CEB_Upto_2KG, @CEB_Above_2KG, @ECON_Credit_Booking,@OLE_CORP_Booking, @CEB_Upto_2KG_Exis, @CEB_Upto_2KG_New,@CEB_Above_2Kg_Exis,@CEB_Above_2Kg_New, @ECON_Credit_Booking_Exis,@ECON_Credit_Booking_New,@OLE_CORP_Booking_Exis ,@OLE_CORP_Booking_New ,@Project_Local_Exis ,@Project_Local_New , @Project_Domestic_Exis ,@Project_Domestic_New 
    //                           ,@CASH_EB_Upto_2KG,@CASH_EB_Above_2KG, @CASH_LEOP_BOX,@CASH_Economy_BKG,@CASH_OLE_BKG,@Insurance_Com,@Retail_Deduction,@createdBy,@CreatedDate);"

    ////  INSERT INTO hr_commissionprocess(YEAR,MONTH,citycode,emp_no,`OLE_Dispatch_Proper`,`OLE_Transit_Dispatch`,`OLE_Delivery`,`CreatedBy`,`CreatedDate`) 
    ////VALUES ( @year,@month,@cityCode,@emp_no,@oleDispatchProper, @oleDispatchTransit,  @oleDeliveryOPS, @createdBy ,@createdDate);
    //);



    //            await con.ExecuteAsync(query, allemps.Where(j=>j.Emp_no== txtEmployeeCode.Text.ToString()).Select(x => new
    //            {
    //                @year = _year,
    //                @month = _month,
    //                @cityCode = CityId,
    //                @Cour_id = x.Cour_id,
    //                @emp_no = x.Emp_no,
    //                @DOM_CREDIT = x.DOM_CREDIT,
    //                @LOCAL_CREDIT = x.LOCAL_CREDIT,
    //                @LOCAL_DLD = x.LOCAL_DLD,
    //                @DomesticDelivery = x.DomesticDlivery,
    //                @INTL_CREDIT = x.INTL_CREDIT,
    //                @oleDispatchProper = x.OLEDispatchProperAmount,
    //                @oleDispatchTransit = x.OLETransitDispatchAmount,
    //                @oleDeliveryOPS = x.OLEDeliveryOPSAmount,
    //                @oleCreditBooking =  x.OLE_Credit_Booking,
    //                @oleDelivery =   x.OLE_Delivery,
    //                @COD = x.COD,
    //                @OVERNIGHT = x.OVERNIGHT,
    //                @YB1KG = x.YB1KG,
    //                @YB2KG = x.YB2KG,
    //                @YB5KG = x.YB5KG,
    //                @YB10KG = x.YB10KG,
    //                @YB15KG = x.YB15KG,
    //                @YB25KG = x.YB25KG,
    //                @FLAYER = x.FLAYER,
    //                @DETAIN = x.DETAIN,
    //                @OVERLAND = x.OVERLAND,
    //                @PREPAID = x.PREPAID,
    //                @LOVELINE = x.LOVELINE,
    //                @INTL_CASH = x.INTL_CASH,
    //                @mOTO = x.MOFA_OTO,
    //                @mOTD = x.MOFA_OTD,
    //                @rmsCOD = x.RMS_COD,

    //                @CEB_Upto_2KG = x.CEB_Upto_2KG,
    //                @CEB_Above_2KG = x.CEB_Above_2KG,
    //                @ECON_Credit_Booking = x.ECON_Credit_Booking,
    //                @OLE_CORP_Booking = x.OLE_CORP_Booking,

    //                @CEB_Upto_2KG_Exis = x.CEB_Upto_2KG_Exis,
    //                @CEB_Upto_2KG_New = x.CEB_Upto_2KG_New,
    //                @CEB_Above_2Kg_Exis = x.CEB_Above_2Kg_Exis,
    //                @CEB_Above_2Kg_New = x.CEB_Above_2Kg_New,
    //                @ECON_Credit_Booking_Exis = x.ECON_Credit_Booking_Exis,
    //                @ECON_Credit_Booking_New = x.ECON_Credit_Booking_New,
    //                @OLE_CORP_Booking_Exis = x.OLE_CORP_Booking_Exis,
    //                @OLE_CORP_Booking_New = x.OLE_CORP_Booking_New,
    //                @Project_Local_Exis = x.Project_Local_Exis,
    //                @Project_Local_New = x.Project_Local_New,
    //                @Project_Domestic_Exis = x.Project_Domestic_Exis,
    //                @Project_Domestic_New = x.Project_Domestic_New,

    //                @CASH_EB_Upto_2KG = x.CASH_EXP_BKG_UpTo_2Kg,
    //                @CASH_EB_Above_2KG = x.CASH_EXP_BKG_Above_2Kg,
    //                @CASH_LEOP_BOX = x.CASH_Leop_BOX_Above_2Kg,
    //                @CASH_Economy_BKG = x.CASH_Economy_Booking,
    //                @CASH_OLE_BKG = x.CASH_OLE_Booking,
    //                @Insurance_Com = x.Insurance_Com,
    //                @Retail_Deduction = x.RetailDeduction,
    //                /*x.CodeType == 4 ? ((x.DOM_CREDIT + x.LOCAL_CREDIT + x.LOCAL_DLD + x.DomesticDlivery + x.INTL_CREDIT + x.OLEDispatchProperAmount + x.OLETransitDispatchAmount
    //                + x.OLEDeliveryOPSAmount + x.OLE_Credit_Booking + x.OLE_Delivery + x.COD + x.OVERNIGHT + x.YB1KG + x.YB2KG + x.YB5KG + x.YB10KG + x.YB15KG + x.YB25KG + x.FLAYER
    //                + x.DETAIN + x.OVERLAND + x.PREPAID + x.LOVELINE + x.INTL_CASH + x.MOFA_OTD + x.MOFA_OTO + x.RMS_COD + x.CEB_Upto_2KG + x.CEB_Above_2KG + x.ECON_Credit_Booking + x.OLE_CORP_Booking
    //                + x.CASH_EXP_BKG_Above_2Kg + x.CASH_EXP_BKG_UpTo_2Kg + x.CASH_Leop_BOX_Above_2Kg + x.CASH_Economy_Booking + x.CASH_OLE_Booking) * 2 / 100) : 0,
    //                */

    //                @createdBy = StateHelper.userid,
    //                @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
    //            }), transaction: trans);


    //            var comadj = new List<EmpCommAdjDtl>();

    //            foreach (var item in allemps.Where(j => j.Emp_no == txtEmployeeCode.Text.ToString()).GroupBy(x => x.Emp_no))
    //            {
    //                var obj = new EmpCommAdjDtl();
    //                var total = new List<decimal> {
    //                            item.Sum(x => x.DOM_CREDIT),
    //                            item.Sum(x => x.LOCAL_CREDIT),
    //                            item.Sum(x => x.LOCAL_DLD),
    //                            item.Sum(x => x.INTL_CREDIT),
    //                            item.Sum(x => x.DomesticDlivery),
    //                            item.Sum(x => x.COD),
    //                            item.Sum(x => x.OVERNIGHT),
    //                            item.Sum(x => x.YB1KG),
    //                            item.Sum(x => x.YB2KG),
    //                            item.Sum(x => x.YB5KG),
    //                            item.Sum(x => x.YB10KG),
    //                            item.Sum(x => x.YB15KG),
    //                            item.Sum(x => x.YB25KG),
    //                            item.Sum(x => x.FLAYER),
    //                            item.Sum(x => x.DETAIN),
    //                            item.Sum(x => x.OVERLAND),
    //                            item.Sum(x => x.PREPAID),
    //                            item.Sum(x => x.LOVELINE),
    //                            item.Sum(x => x.INTL_CASH),
    //                            item.Sum(x => x.OLEDeliveryOPSAmount),
    //                            item.Sum(x => x.OLEDispatchProperAmount),
    //                            item.Sum(x => x.OLETransitDispatchAmount),
    //                            item.Sum(x => x.OLE_Credit_Booking),
    //                            item.Sum(x => x.OLE_Delivery),
    //                            item.Sum(x => x.MOFA_OTO),
    //                            item.Sum(x => x.MOFA_OTD),
    //                            item.Sum(x => x.RMS_COD),
    //                            item.Sum(x => x.CEB_Upto_2KG),
    //                            item.Sum(x => x.CEB_Above_2KG),
    //                            item.Sum(x => x.ECON_Credit_Booking),
    //                            item.Sum(x => x.OLE_CORP_Booking),

    //                            item.Sum(x => x.CEB_Upto_2KG_Exis),
    //                            item.Sum(x => x.CEB_Upto_2KG_New),
    //                            item.Sum(x => x.CEB_Above_2Kg_Exis),
    //                            item.Sum(x => x.CEB_Above_2Kg_New),
    //                            item.Sum(x => x.ECON_Credit_Booking_Exis),
    //                            item.Sum(x => x.ECON_Credit_Booking_New ),
    //                            item.Sum(x => x.OLE_CORP_Booking_Exis ),
    //                            item.Sum(x => x.OLE_CORP_Booking_New ),
    //                            item.Sum(x => x.Project_Local_Exis ),
    //                            item.Sum(x => x.Project_Local_New ),
    //                            item.Sum(x => x.Project_Domestic_Exis ),
    //                            item.Sum(x => x.Project_Domestic_New ),

    //                            item.Sum(x => x.CASH_EXP_BKG_UpTo_2Kg),
    //                            item.Sum(x => x.CASH_EXP_BKG_Above_2Kg),
    //                            item.Sum(x => x.CASH_Leop_BOX_Above_2Kg),
    //                            item.Sum(x => x.CASH_Economy_Booking),
    //                            item.Sum(x => x.CASH_OLE_Booking),


    //                        }.Sum();

    //           /*     string rbiQuery = "SELECT IFNULL(t.RBIAmt,0) AS RBIAmt FROM temp_rbi t WHERE t.EmpNo = '" + item.FirstOrDefault().Emp_no + "';";
    //                DataTable RBI = DAL.ExecuteDataTable(con, CommandType.Text, rbiQuery);
    //                if (RBI != null && RBI.Rows.Count > 0)
    //                {
    //                    total = total + Convert.ToDecimal(RBI.Rows[0][0]);
    //                } */

    //                //if (total > 0 && total < 1500 && eligibleemps.Select(x => x.Emp_no).Contains(item.Emp_no))
    //                if (total > 0 && total < 1500 && item.FirstOrDefault().IsEligible)
    //                {
    //                    int workingDAys = item.FirstOrDefault().WD;
    //                    if (workingDAys > 0)
    //                    {
    //                        decimal famount = Convert.ToDecimal(1500) / System.Convert.ToDecimal(25) * item.FirstOrDefault().WD;
    //                        famount = famount > 1500 ? 1500 : famount;
    //                        if (famount > total)
    //                        {

    //                            decimal adjustmentAmount = famount - total;
    //                            var obj1 = new EmpCommAdjDtl();
    //                            obj1.Emp_No = item.Key;
    //                            obj1.Amount = adjustmentAmount;
    //                            obj1.Year = _year;
    //                            obj1.Month = _month;
    //                            obj1.CreatedBy = StateHelper.userid;
    //                            obj1.City_Code = CityId;
    //                            comadj.Add(obj1);
    //                        }
    //                    }

    //                }
    //            }


    //            query = @"DELETE FROM `lcs_hr`.`hr_empcommadjdtl` WHERE `Year` = @year AND `Month` = @month AND `City_Code` = @city And emp_no =@empNO ;";
    //            await con.ExecuteAsync(query, new { @year = _year, @month = _month, @city = CityId ,@empNO = txtEmployeeCode.Text.ToString() }, transaction: trans);

    //            query = @"INSERT INTO `lcs_hr`.`hr_empcommadjdtl` (
    //                      `Year`,
    //                      `Month`,
    //                      `Emp_No`,
    //                      `Amount`,
    //                      `CreatedBy`,
    //                      `City_Code`
    //                    )
    //                    VALUES
    //                      (
    //                        @Year,
    //                        @Month,
    //                        @Emp_No,
    //                        @Amount,
    //                        @CreatedBy,
    //                        @City_Code
    //                      );";
    //            await con.ExecuteAsync(query, comadj, transaction: trans);

    //            trans.Commit();
    //            await con.CloseAsync();

    //        }
    //        catch (Exception ex)
    //        {
    //            trans.Rollback();
    //            con.CloseAsync().Wait();
    //            throw ex;
    //        }
    //    }



    //    return true;

    //}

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
        decimal ECommerce_Zero_COD = 0;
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
                new MySqlParameter("@city",CityId),
                new MySqlParameter("@cityName",CityName.ToUpper()),
                new MySqlParameter("@empNo",txtEmployeeCode.Text),
                new MySqlParameter("@routeCodes",routeIds)
            };

        using (var con = DAL.GetConnection())
        {
            Data = LCS.GetDataTableSchema(con, "hr_commissionprocess").Tables[0];

        }
        MySqlCommand cmd = new MySqlCommand();


        using (var con = DAL.GetConnection())
        {
            // Domestic Credit
            qry.Append("SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID = 6 AND YEAR = " + _year + " AND MONTH = " + _month + " AND  `GlLocationId` IN (" + locationIDs.TrimEnd(',') + ") AND CourierID IN (" + routeIds + "); ");
            // Local Credit
            qry.Append("SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID = 7 AND YEAR = " + _year + " AND MONTH = " + _month + " AND  `GlLocationId` IN (" + locationIDs.TrimEnd(',') + ") AND CourierID IN (" + routeIds + "); ");
            // International
            qry.Append("SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID = 8 AND YEAR = " + _year + " AND MONTH = " + _month + " AND  `GlLocationId` IN (" + locationIDs.TrimEnd(',') + ") AND CourierID IN (" + routeIds + "); ");
            // Dummy
            qry.Append("SELECT 1;");

            // COD Commission           
            qry.Append("SELECT Cour_id, City, Commission FROM hr_codcommission WHERE YEAR=@year AND MONTH=@month and city=@city And Cour_id IN (" + routeIds + "); ");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));


            // OVERNIGHT OLD where DOX and Non Dox
            qry.Append("SELECT hcc.cour_id, IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Gross_Amount) AS amount,SUM(hcc.InsuranceCommission) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (17,9,40,41)  AND Cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service ;");

            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // YELLOWBOX 1KG CASH
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 1001, 'KG','ADDKG') AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local',  IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Gross_Amount) AS amount, SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com  FROM hr_cash_consignments hcc   WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate   AND hcc.Shipment_id IN ('21','65','68','71')   AND hcc.cour_id IN (" + routeIds + ")  AND hcc.Billing_Type = 'Cash'   GROUP BY hcc.cour_id, Zone,Service ; ");

            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // YELLOWBOX 2KG CASH
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 1001, 'KG','ADDKG') AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local',  IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Gross_Amount) AS amount, SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com  FROM hr_cash_consignments hcc   WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate   AND hcc.Shipment_id IN ('22','66','69','72')    AND hcc.cour_id IN (" + routeIds + ")  AND hcc.Billing_Type = 'Cash'   GROUP BY hcc.cour_id, Zone,Service ; ");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));

            // YELLOWBOX 5KG CASH
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 1001, 'KG','ADDKG') AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local',  IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Gross_Amount) AS amount, SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com  FROM hr_cash_consignments hcc   WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate   AND hcc.Shipment_id IN ('23','52','67','70','73')    AND hcc.cour_id IN (" + routeIds + ")  AND hcc.Billing_Type = 'Cash'   GROUP BY hcc.cour_id, Zone,Service ; ");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // YELLOWBOX 10KG CASH
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 1001, 'KG','ADDKG') AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local',  IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Gross_Amount) AS amount, SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com  FROM hr_cash_consignments hcc   WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate   AND hcc.Shipment_id = '24'    AND hcc.cour_id IN (" + routeIds + ")  AND hcc.Billing_Type = 'Cash'   GROUP BY hcc.cour_id, Zone,Service ; ");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // YELLOWBOX 25KG CASH
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 1001, 'KG','ADDKG') AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local',  IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Gross_Amount) AS amount, SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com  FROM hr_cash_consignments hcc   WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate   AND hcc.Shipment_id IN ('25','53')   AND hcc.cour_id IN (" + routeIds + ")  AND hcc.Billing_Type = 'Cash'   GROUP BY hcc.cour_id, Zone,Service ; ");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));

            // FLAYER NEW
            qry.Append(" SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount, SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN ('10', '20', '61')  AND hcc.cour_id IN (" + routeIds + ")  AND hcc.vendor_id = 0   GROUP BY hcc.cour_id, Zone, Service ; ");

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
                AND hcc.cour_id IN (" + routeIds + ")  GROUP BY hcc.cour_id, Zone,Service;");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // OVERLAND
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 10001, 'KG', 'ADDKG') AS Service,hcc.Overland_Zone zone,SUM(hcc.Gross_Amount) AS amount, SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN(3, 8)   AND hcc.cour_id IN (" + routeIds + ")   GROUP BY hcc.cour_id, Zone, Service ; ");

            // PREPAID
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 251, '250GM', '500GM') AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local','Outstation') AS Zone,SUM(hcc.Gross_Amount) AS amount, SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '26' AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone, Service ; ");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));
            // LOVELINE
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,SUM(hcc.Gross_Amount) amount, SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = '4' AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id; ");

            //Per Packet Query Comment by Hammad
            //qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,hcc.Net_Amt AS amount,hcc.Insurance_Comm AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id ='4'  AND Cour_id IN (" + routeIds + ");");
            //Ds.Merge(DAL.ExecuteDataset(con, CommandType.Text, qry.ToString(), _params.ToArray()));

            // INTERNATIONAL
            //-- Old Commisson query qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,COUNT(hcc.cn_number) Cn_numbers,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN ('6','7') GROUP BY hcc.cour_id, Service ;");
            //qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,COUNT(hcc.cn_number) Cn_numbers,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN ('6','7') GROUP BY hcc.cour_id ;");
            //Per Packet Query

            // INTERNATIONAL / STUDENT EXPRESS
            //Per Packet Query
            qry.Append("SELECT hcc.cour_id,IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,hcc.cn_number as cn_numbers,hcc.Gross_Amount AS  amount,hcc.InsuranceCommission AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (6,7,34,47); ");

            qry.Append($@"SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID in (11) AND YEAR = {_year} AND MONTH = {_month}  AND `GlLocationId` IN ({locationIDs.TrimEnd(',')})  AND CourierID IN (" + routeIds + ");");
            qry.Append($@"SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_olecommissionprocess` WHERE  RateID in (12) AND YEAR = {_year} AND MONTH = {_month}  AND `GlLocationId` IN ({locationIDs.TrimEnd(',')})  AND CourierID IN (" + routeIds + ");");

            // Mofa Office to Office
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'MOFA OFFICE TO OFFICE' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = 27 AND hcc.vendor_id = 0 AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone ;");
            // Mofa Office to DoorStep
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'MOFA OFFICE TO OFFICE' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = 28  AND hcc.vendor_id = 0 AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone ;");

            // YELLOWBOX 15KG Cash
            qry.Append("SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 1001, 'KG','ADDKG') AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local',  IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,SUM(hcc.Gross_Amount) AS amount, SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com  FROM hr_cash_consignments hcc   WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate   AND hcc.Shipment_id = '32'  AND hcc.cour_id IN (" + routeIds + ")  AND hcc.Billing_Type = 'Cash'   GROUP BY hcc.cour_id, Zone,Service ; ");

            //old rms cod booking 
            qry.Append($@"SELECT hcc.cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id,'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) amount, SUM(hcc.InsuranceCommission) AS Ins_Com FROM hr_cash_consignments hcc WHERE hcc.Station_id ={stationid}  AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = 99 GROUP BY hcc.cour_id, Zone,Service; ");


            // OLD RBI_CashExpressBooking
            // qry.Append("SELECT hcc.cour_id,(CASE WHEN(hcc.Shipment_id IN(20, 17, 18, 19, 9, 40, 41) AND(hcc.weight / 1000) <= 2) THEN 79 WHEN(hcc.Shipment_id IN(20, 17, 18, 19, 9, 40, 41) AND(hcc.weight / 1000) > 2) THEN 80 ELSE 0 END)  AS RateID , SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid and  hcc.cour_id IN (" + routeIds + ") AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (20,17,18,19,9,40,41) GROUP BY hcc.cour_id, RateID ;");
            // OLD RBI CASH LEOPARDS BOX Booking Above 2 KG
            //qry.Append("SELECT hcc.cour_id, 81  AS RateID,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND  hcc.cour_id IN (" + routeIds + ") AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (23,24,25,32) GROUP BY hcc.cour_id, RateID ;");

            // OLD RBI CASH ECONOMY Booking
            //qry.Append("SELECT hcc.cour_id, 82  AS RateID,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND  hcc.cour_id IN (" + routeIds + ") AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (2,33,39,42,43) GROUP BY hcc.cour_id, RateID ;");
            // OLD RBI CASH OVERLAND Booking
            //qry.Append("SELECT hcc.cour_id, 83  AS RateID,SUM(hcc.amount) amount FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.cour_id IN (" + routeIds + ") AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id IN (3,8,38) GROUP BY hcc.cour_id, RateID ;");


            //RBI_CashExpressBooking
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,(CASE WHEN(hcc.Shipment_id IN(20, 17, 18, 19, 9, 40, 41) AND(hcc.weight / 1000) <= 2) THEN 79 
                        WHEN(hcc.Shipment_id IN(20, 17, 18, 19, 9, 40, 41) AND(hcc.weight / 1000) > 2) THEN 80 ELSE 0 END)  AS RateID,
                         SUM(hcc.Gross_Amount) amount,SUM(hcc.InsuranceCommission) AS Ins_Com
                         FROM hr_cash_consignments hcc
             WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate
               AND hcc.Shipment_id IN(20,17,18,19,9,40,41) AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, RateID; ");

            //RBI CASH LEOPARDS BOX Booking Above 2 KG
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id, 81  AS RateID,SUM(hcc.Gross_Amount) AS amount,
            SUM(hcc.InsuranceCommission) AS Ins_Com
               FROM hr_cash_consignments hcc 
               WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
               AND hcc.Shipment_id IN (23,24,25,32) AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, RateID ;");

            //RBI CASH ECONOMY Booking
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id, 82  AS RateID,SUM(hcc.Gross_Amount) As amount, 
             SUM(hcc.InsuranceCommission) AS Ins_Com FROM hr_cash_consignments hcc 
             WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
             AND hcc.Shipment_id IN (2,33,39,42,43) AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, RateID ;");

            //RBI CASH OVERLAND Booking
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id, 83  AS RateID,SUM(hcc.Gross_Amount) AS amount ,
                SUM(hcc.InsuranceCommission) AS Ins_Com
                 FROM hr_cash_consignments hcc 
                 WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                 AND hcc.Shipment_id IN (3,8,38) AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, RateID ;");


            //20
            // ADD by Hammad
            // All in One
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'ALL IN ONE' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
            IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone
            ,SUM(hcc.Gross_Amount) AS amount,SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
            FROM hr_cash_consignments hcc 
            WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = 48 AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone ;");

            // ADD by Hammad
            // DOCUMENT CARE
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'DOCUMENT CARE' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
            IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone
            ,SUM(hcc.Gross_Amount) AS amount,SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
            FROM hr_cash_consignments hcc WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate AND hcc.Shipment_id = 49 
                AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone ;");

            // ADD by Hammad
            // MTD 
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'MTD' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
            IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone
            ,SUM(hcc.Gross_Amount) AS amount,SUM(hcc.MTDCommission) AS MTD_Com
            FROM hr_cash_consignments hcc 
            WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
            -- AND hcc.Shipment_id IN (1,9,17, 2,42,33,3,8, 10,20,48,49,21,22,23,24,32,25,7,34,27,28,999, 4,6,47) 
            AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone ;");


            // ADD by Hammad
            // Insurance 
            //qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'Insurance' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
            //    IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone
            //    ,SUM(hcc.Gross_Amount) AS amount,SUM(hcc.InsuranceCommission) AS Ins_Com
            //    FROM hr_cash_consignments hcc 
            //    WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
            //    AND hcc.Shipment_id IN (1,9,17, 2,42,33,3,8, 10,20,48,49,21,22,23,24,32,25,7,34,27,28,999, 4,6,47) AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone;");

            // ADD by Hammad
            // VAS 
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'VAS' AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone
                ,SUM(hcc.Gross_Amount) AS amount ,SUM(hcc.VASCommission) AS Vas_Com
                FROM hr_cash_consignments hcc 
                WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                -- AND hcc.Shipment_id IN (1,9,17, 2,42,33,3,8, 10,20,48,49,21,22,23,24,32,25,7,34,27,28,999, 4,6,47) 
                AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone;");


            // ADD by Hammad
            // INTERNATIONAL DOX / STUDENT EXPRESS
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id, IF(hcc.Weight < 501, '500GM',
            IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,hcc.cn_number AS cn_numbers, 
            hcc.Gross_Amount AS  amount, SUM(hcc.InsuranceCommission) AS Ins_Com,SUM(hcc.BaseCommission) AS Base_Com
            FROM hr_cash_consignments hcc
            WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
            AND hcc.Shipment_id IN(7,31,34,62)  AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id;");



            // ADD by Hammad
            // INTERNATIONAL ECONOMY
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,
                IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,
                 hcc.cn_number AS cn_numbers, hcc.Gross_Amount AS  amount, 
                 SUM(hcc.InsuranceCommission) AS Ins_Com,
                  SUM(hcc.BaseCommission) AS Base_Com 
                 FROM hr_cash_consignments hcc
                  WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                AND hcc.Shipment_id IN (47) AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id; ");

            // ADD by Hammad
            // INTERNATIONAL PARCEL
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,
                IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service,
                 hcc.cn_number AS cn_numbers, hcc.Gross_Amount AS  amount, 
                 SUM(hcc.InsuranceCommission) AS Ins_Com,
                  SUM(hcc.BaseCommission) AS Base_Com 
                 FROM hr_cash_consignments hcc
                  WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                AND hcc.Shipment_id IN(6,30,63,64) AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id;");

            // ADD by Hammad
            // OVERNIGHT Upto 1kg
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id, IF(hcc.Weight < 501, '500GM', 
                    IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, 
                    IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                    IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone, 
                    SUM(hcc.Gross_Amount) AS amount, SUM(hcc.InsuranceCommission) AS Ins_Com, 
                        SUM(hcc.BaseCommission) AS Base_Com 
                    FROM hr_cash_consignments hcc
                    WHERE hcc.Station_id=@stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                    AND hcc.Shipment_id IN(1, 9, 17) 
                    AND hcc.weight_type = 'Dox' AND hcc.Billing_Type = 'Cash' 
                    AND hcc.cour_id IN  (" + routeIds + ") GROUP BY hcc.cour_id, Zone, Service ; ");

            // ADD by Hammad
            // OVERNIGHT Above 1kg 
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id, 
            IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, 
                IF(hcc.Station_id = hcc.dest_City_id, 'Local',IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, 
                    SUM(hcc.Gross_Amount) AS amount,
                   SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com 
                   FROM hr_cash_consignments hcc 
                   WHERE  hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                  AND hcc.Shipment_id IN(1, 9, 17)
                AND hcc.weight_type = 'Non Dox'
                AND hcc.Billing_Type = 'Cash' AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone, Service ;");


            // ADD by Hammad
            // OVERNIGHT upto 1kg DOX Retail COD

            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,
            IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, 
                IF(hcc.Station_id = hcc.dest_City_id, 'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, 
                    SUM(hcc.Gross_Amount) AS amount,
                   SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com 
                   FROM hr_cash_consignments hcc 
                   WHERE  hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
                  AND hcc.Shipment_id IN(1, 9, 17)
                AND hcc.weight_type = 'Dox'
                AND hcc.Billing_Type = 'Retail COD' AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone, Service ; ");


            // ADD by Hammad
            // OVERNIGHT Above 1kg Retail COD

            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,
        IF(hcc.Weight < 501, '500GM', IF(hcc.Weight > 500 AND hcc.Weight < 1001, '1KG', 'ADDKG')) AS Service, 
            IF(hcc.Station_id = hcc.dest_City_id, 'Local',IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone,
                SUM(hcc.Gross_Amount) AS amount,
               SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com 
               FROM hr_cash_consignments hcc 
               WHERE  hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate 
              AND hcc.Shipment_id IN(1, 9, 17)
            AND hcc.weight_type = 'Non Dox'
            AND hcc.Billing_Type = 'Retail COD'  AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone, Service ; ");


            // ECONOMY + Detain25 Retail COD
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,
                IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,    
                 SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com 
                 FROM hr_cash_consignments hcc
                  WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate   
                AND hcc.Shipment_id IN (2,33,42,55,56,57,58,59,60) 
                AND hcc.Billing_Type = 'Retail COD'  AND hcc.cour_id IN (" + routeIds + ")GROUP BY hcc.cour_id, Zone,Service;");

            // YELLOWBOX 1kg Retail COD
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
                  SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
                FROM hr_cash_consignments hcc
                WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate
                  AND hcc.Shipment_id = 21 AND hcc.Billing_Type = 'Retail COD'  AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service; ");


            // YELLOWBOX 2kg Retail COD
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
                  SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
                FROM hr_cash_consignments hcc
                WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate
                  AND hcc.Shipment_id = 22 AND hcc.Billing_Type = 'Retail COD'  AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service; ");


            // YELLOWBOX 5kg Retail COD
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
                  SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
                FROM hr_cash_consignments hcc
                WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate
                  AND hcc.Shipment_id IN ('23','52') AND  hcc.Billing_Type = 'Retail COD'  AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service; ");


            // YELLOWBOX 10kg Retail COD
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
                  SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
                FROM hr_cash_consignments hcc
                WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate
                  AND hcc.Shipment_id = 24 AND hcc.Billing_Type = 'Retail COD'  AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service; ");


            // YELLOWBOX 15kg Retail COD
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
                  SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
                FROM hr_cash_consignments hcc
                WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate
                  AND hcc.Shipment_id = 32 AND  hcc.Billing_Type = 'Retail COD'  AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service; ");


            // YELLOWBOX 25kg Retail COD
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 15001, 'KG','ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id, 'Local', 
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) AS amount,
                  SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com
                FROM hr_cash_consignments hcc
                WHERE hcc.Station_id = @stationid AND hcc.billing_date BETWEEN @todate AND @fromdate
                  AND hcc.Shipment_id IN ('25','53') AND hcc.Billing_Type = 'Retail COD'  AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service; ");

            //My Collect
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,IF(hcc.Weight < 5001, 'KG', 'ADDKG') AS Service,IF(hcc.Station_id = hcc.dest_City_id,'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone, SUM(hcc.Gross_Amount) amount, SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com 
                FROM hr_cash_consignments hcc 
                WHERE hcc.Station_id = {stationid} AND hcc.billing_date BETWEEN @todate AND @fromdate 
                AND hcc.Shipment_id = 999 
                AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone,Service;");


            // ADD by Hammad
            //Attestation
            qry.Append($@" SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'ATTESTATION' AS Service,IF(hcc.Station_id = hcc.dest_City_id,
                'Local', IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone','Other Zone')) AS Zone,
                SUM(hcc.Gross_Amount) AS amount,SUM(hcc.InsuranceCommission) AS Ins_Com, SUM(hcc.BaseCommission) AS Base_Com 
                FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid
                AND hcc.billing_date BETWEEN @todate AND @fromdate 
                AND hcc.vendor_id <> 0  AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone ;");

            //FOR Insurance Cash

            qry.Append($@" SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'Insurance' AS Service, IF(hcc.Station_id = hcc.dest_City_id, 'Local',
                IF(hcc.Overnight_Zone = @Overnight_Zone, 'Same Zone', 'Other Zone')) AS Zone
                 , SUM(hcc.Gross_Amount) AS amount, SUM(hcc.InsuranceCommission) AS Ins_Com
                 FROM hr_cash_consignments hcc WHERE hcc.Station_id = @stationid
                 AND hcc.billing_date BETWEEN @todate AND @fromdate 
                 AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Zone;");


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
                        AND hcc.cour_id IN (" + routeIds + ")  GROUP BY hcc.cour_id, Service, Rate;");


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
                       AND hcc.cour_id IN (" + routeIds + ")  GROUP BY hcc.cour_id, Service, Rate; ");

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
                AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id, Service, Rate; ");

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
                AND hcc.cour_id IN (" + routeIds + ")  GROUP BY hcc.cour_id, Service, Rate; ");

            // Return COD
            qry.Append($@"SELECT `GlLocationId`, CourierID AS cour_id,OleCommission FROM `hr_codreturncommissionprocess` WHERE  RateID IN (100,101,102,103) AND YEAR = {_year} AND MONTH = {_month}  AND `GlLocationId` IN ({locationIDs.TrimEnd(',')})  AND CourierID IN (" + routeIds + "); ");

            // Pickup_Leopard
            qry.Append($@"SELECT LPAD(hcc.cour_id, 5, '0') AS cour_id,'Pickup_Leopard' AS Service,
                  SUM(hcc.Pickup_Leopard) AS Base_Com
                 FROM lcs_hr.asif_data_sept_oct hcc WHERE hcc.origin_city_id = @stationid
                 AND hcc.RC_date BETWEEN @todate AND @fromdate 
                AND hcc.cour_id IN (" + routeIds + ") GROUP BY hcc.cour_id;");


            // COD_Bonus
            qry.Append($@"SELECT  a.Cour_id AS cour_id,'COD_Bonus' AS Service,a.CODBonus AS Base_Com FROM hr_codcommission a WHERE a.year = @year AND a.month = @month and city=@city  AND a.Cour_id IN (" + routeIds + ");");

            // COD_Deduction
            qry.Append($@"SELECT  a.Cour_id AS cour_id,'COD_Deduction' AS Service,a.CODDeduction AS Base_Com FROM hr_codcommission a WHERE a.year = @year AND a.month = @month and city=@city  AND a.Cour_id IN (" + routeIds + ");");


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

            drr = null;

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
            row["citycode"] = CityId;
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
                         WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city))) GROUP BY `GlLocationId`;", new { @year = _year, @month = _month, @city = CityId }, commandTimeout: int.MaxValue);



                // OLE_Transit_Dispatch
                var objOLE_Transit_Dispatch = await con.QueryAsync<OLECommission>(@"SELECT `GlLocationId`,SUM(`OleCommission`) AS OleCommission FROM `hr_olecommissionprocess` WHERE YEAR = @year AND MONTH = @month AND RateId = 3 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
                         WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
                         WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city))) GROUP BY `GlLocationId`;", new { @year = _year, @month = _month, @city = CityId }, commandTimeout: int.MaxValue);



                // OLE_Delivery_OPS
                var objOLE_Delivery_OPS = await con.QueryAsync<OLECommission>(@"SELECT `GlLocationId`,SUM(`OleCommission`) AS OleCommission FROM `hr_olecommissionprocess` WHERE YEAR = @year AND MONTH = @month AND RateId = 4 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
                         WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
                         WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city))) GROUP BY `GlLocationId`;", new { @year = _year, @month = _month, @city = CityId }, commandTimeout: int.MaxValue);



                // OLE_Credit_Booking
                var OLE_Credit_Booking = await con.QueryAsync<OLECommission>($@"SELECT RateID, `CourierID` ,rt.`Emp_No` ,`GlLocationId`,OleCommission FROM `hr_olecommissionprocess` cp
                          INNER JOIN `hr_employeeroutecode` rt ON rt.`RouteCode`= cp.`CourierID` AND ToDate IS NULL AND cp.`GlLocationId` = rt.`LocationId`
                        WHERE  ifnull(rt.CodeType,0)  IN (9) AND YEAR = @year AND MONTH = @month AND RateId = 1 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
                         WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
                         WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city)))  AND rt.`Emp_No` = @emp AND rt.`RouteCode` IN ({routeIds});", new { @year = _year, @month = _month, @city = CityId, @emp = txtEmployeeCode.Text, @routeCode = routeIds }, commandTimeout: int.MaxValue);


                // OLE_Delivery
                var OLE_Delivery = await con.QueryAsync<OLECommission>($@"SELECT RateID, `CourierID` ,rt.`Emp_No` ,`GlLocationId`,OleCommission FROM `hr_olecommissionprocess` cp
                          INNER JOIN `hr_employeeroutecode` rt ON rt.`RouteCode`= cp.`CourierID` AND ToDate IS NULL AND cp.`GlLocationId` = rt.`LocationId`
                        WHERE ifnull(rt.CodeType,0) NOT IN (3,10,11) AND YEAR = @year AND MONTH = @month AND RateId = 5 AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
                         WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
                         WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city))) AND rt.`Emp_No` = @emp AND rt.`RouteCode` IN ({routeIds});", new { @year = _year, @month = _month, @city = CityId, @emp = txtEmployeeCode.Text, @routeCode = routeIds }, commandTimeout: int.MaxValue);

                var CorporateRBI = await con.QueryAsync<OLECommission>($@"SELECT DISTINCT RateID, `CourierID` ,rt.`Emp_No` ,`GlLocationId`,OleCommission FROM `hr_olecommissionprocess` cp
                    INNER JOIN `hr_employeeroutecode` rt ON rt.`RouteCode`= cp.`CourierID` AND ToDate IS NULL AND cp.`GlLocationId` = rt.`LocationId`
                    WHERE  IFNULL(rt.CodeType,0) NOT IN (3,10,11) AND YEAR = @year AND MONTH = @month AND rt.Emp_No=@emp  AND rt.`RouteCode` IN ({routeIds}) AND RateId IN (8,84,85,86,87,88,89,90,91,92,93,94,95)
                    AND `GlLocationId` IN (SELECT DISTINCT lm.`GlLocationId` FROM lcs_hr.`hr_locationmapping` lm 
                    WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
                    WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @city)));", new { @year = _year, @month = _month, @city = CityId, @emp = txtEmployeeCode.Text }, commandTimeout: int.MaxValue);



                int days = DateTime.DaysInMonth(_year, _month);



                var rs = await con.QueryAsync<OLEEmpList>($@"SELECT NULL AS Cour_id, NULL AS CodeType, el.Emp_no,l.`LocationId`
                                                            ,((@days-att.`Sundays` + att.`adjustmentAbsent`) - att.`Absents`) AS WD
                                                            ,el.`IsEligible` ,CommissionId FROM `hr_empcommissioneligibility` el
                                                            INNER JOIN lcs_hr.`hr_employeelocationdetails` l ON el.`Emp_no` = l.`Emp_No` AND l.`ToDate` IS NULL 
                                                            INNER JOIN `hr_employeeattendanceprocess` att ON att.`emp_no` = el.`Emp_no` AND YEAR = @year AND MONTH = @month
                                                            WHERE `CommissionId` IN (2,3,4) AND `IsEligible` = TRUE AND l.`LocationId` IN ({locationIDs.TrimEnd(',')})  
                                                            UNION ALL
                                                            SELECT 
                                                                rt.`RouteCode` AS Cour_id,
                                                                rt.CodeType ,
                                                                e.EMP_NO,
                                                                L.LocationId,
                                                               ((@days-att.`Sundays` + att.`adjustmentAbsent`) - att.`Absents`) AS WD,
                                                                IF(d.`Courier_Dept` = 'Y',cast_to_bit(1),cast_to_bit(0)) AS `IsEligible`, 0 AS `CommissionId`
                                                                FROM lcs_hr.hr_employeepersonaldetail e
                                                                INNER JOIN lcs_hr.`hr_employeelocationdetails` l ON e.EMP_NO = l.`Emp_No` AND l.`ToDate` IS NULL 
                                                                INNER JOIN `hr_employeedepartmentdetails` dp ON dp.`Emp_No` = e.EMP_NO AND dp.ToDate IS NULL
                                                                INNER JOIN `hr_subdepartment` d ON d.`SDID` = dp.`DeptCode` 
                                                                LEFT OUTER JOIN `hr_employeeroutecode` rt ON rt.`Emp_No`= e.`Emp_no` AND rt.ToDate IS NULL AND l.`LocationId` = rt.`LocationId`
                                                            left JOIN `hr_employeeattendanceprocess` att ON att.`emp_no` = e.EMP_NO AND YEAR = @year AND MONTH = @month
                                                            WHERE ifnull(rt.CodeType,0) NOT IN (3,10,11) AND e.left_date IS NULL AND l.`LocationId` IN ({locationIDs.TrimEnd(',')}) And e.Emp_no = @empNo  ", new { @year = _year, @month = _month, @loc = locationIDs.TrimEnd(','), @days = days, @empNo = txtEmployeeCode.Text }, commandTimeout: int.MaxValue);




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
                        OLE_Delivery = item.oleCommission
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

                //CommID2To4Emp.AddRange(rs.Where(x => x.IsEligible && x.CommissionId == 0));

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
                    //  obj.CodeType = item.Key.CodeType;
                    obj.IsEligible = item.FirstOrDefault().IsEligible;
                    obj.CodeType = item.First().CodeType;
                    obj.WD = item.FirstOrDefault().WD;
                    tempList.Add(obj);
                }

                allemps = tempList;

                foreach (var item in dtCash.AsEnumerable())
                {

                    var empNo = item.Field<string>("emp_no");
                    var courID = item.Field<string>("Cour_id");



                    //  var emps = allemps.Where(x => x.Emp_no == empNo);
                    allemps = allemps.Where(x => x.Emp_no == empNo).ToList();

                    if (allemps.Any())
                    {
                        foreach (var emp in allemps)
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

                //allemps.ForEach(w => { if (w.DOM_CREDIT + w.LOCAL_CREDIT + w.OLE_Credit_Booking > w.CEB_Upto_2KG + w.CEB_Above_2KG + w.OLE_CORP_Booking + w.ECON_Credit_Booking) { w.CEB_Upto_2KG = w.CEB_Above_2KG = w.ECON_Credit_Booking = w.OLE_CORP_Booking = 0; } else { w.DOM_CREDIT = w.LOCAL_CREDIT = w.OLE_Credit_Booking = 0; } });

                // Comment by Hammad for show all the values
                //allemps.ForEach(w => { 
                //    if (w.DOM_CREDIT + w.LOCAL_CREDIT + w.OLE_Credit_Booking > w.CEB_Upto_2KG + w.CEB_Above_2KG + w.OLE_CORP_Booking + w.ECON_Credit_Booking + w.CEB_Upto_2KG_Exis + w.CEB_Upto_2KG_New + w.CEB_Above_2Kg_Exis + + w.CEB_Above_2Kg_New + w.ECON_Credit_Booking_Exis + w.ECON_Credit_Booking_New + w.OLE_CORP_Booking_Exis + w.OLE_CORP_Booking_New + w.Project_Local_Exis + w.Project_Local_New + w.Project_Domestic_Exis + w.Project_Domestic_New)
                //    { w.CEB_Upto_2KG = w.CEB_Above_2KG = w.ECON_Credit_Booking = w.OLE_CORP_Booking = w.CEB_Upto_2KG_Exis = w.CEB_Upto_2KG_New = w.CEB_Above_2Kg_Exis = w.CEB_Above_2Kg_New = w.ECON_Credit_Booking_Exis = w.ECON_Credit_Booking_New  = w.OLE_CORP_Booking_Exis = w.OLE_CORP_Booking_New = w.Project_Local_Exis = w.Project_Local_New = w.Project_Domestic_Exis = w.Project_Domestic_New = 0; } 
                //    else { w.DOM_CREDIT = w.LOCAL_CREDIT = w.OLE_Credit_Booking = 0; } });


                string query = string.Empty;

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
                                @oleDispatchProper, @oleDispatchTransit,  @oleDeliveryOPS,@oleCreditBooking,@oleDelivery,@COD,@OVERNIGHT,@YB1KG,@YB2KG,@YB5KG,@YB10KG,@YB15KG,@YB25KG,@FLAYER
                               ,@DETAIN,@OVERLAND,@PREPAID,@LOVELINE,@INTL_CASH,@mOTO,@mOTD,@rmsCOD, @CEB_Upto_2KG, @CEB_Above_2KG, @ECON_Credit_Booking,@OLE_CORP_Booking, @AllInOne,@DocumnetCare,@MTD,@VAS,@IntlDox,@IntlEconomy,@IntlParcel,@ONUpto1kg,@ONAbove1kg,@ONUpto1kgRetailCOD,@ONAbove1kgRetailCOD,@EconomyRetail,@YB1KGRetail,@YB2KGRetail,@YB5KGRetail,@YB10KGRetail,@YB15KGRetail,@YB25KGRetail,@MyCollect,@Attestation,
                                @CEB_Upto_2KG_Exis, @CEB_Upto_2KG_New,@CEB_Above_2Kg_Exis,@CEB_Above_2Kg_New, @ECON_Credit_Booking_Exis,@ECON_Credit_Booking_New,@OLE_CORP_Booking_Exis ,@OLE_CORP_Booking_New ,@Project_Local_Exis ,@Project_Local_New , @Project_Domestic_Exis ,@Project_Domestic_New 
                               ,@CASH_EB_Upto_2KG,@CASH_EB_Above_2KG, @CASH_LEOP_BOX,@CASH_Economy_BKG,@CASH_OLE_BKG,@Insurance_Com,@Retail_Deduction,
@Credit_Debit_Card,@ECommerce_Zero_COD,@Passport,@CNIC_Card,@Return_E_Com,@Pickup_Leopard,@COD_Bonus,@COD_Deduction,
@createdBy,@CreatedDate);"

    //  INSERT INTO hr_commissionprocess(YEAR,MONTH,citycode,emp_no,`OLE_Dispatch_Proper`,`OLE_Transit_Dispatch`,`OLE_Delivery`,`CreatedBy`,`CreatedDate`) 
    //VALUES ( @year,@month,@cityCode,@emp_no,@oleDispatchProper, @oleDispatchTransit,  @oleDeliveryOPS, @createdBy ,@createdDate);
    );



                await con.ExecuteAsync(query, allemps.Where(j => j.Emp_no == txtEmployeeCode.Text.ToString()).Select(x => new
                {
                    @year = _year,
                    @month = _month,
                    @cityCode = CityId,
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
                    @Retail_Deduction = x.RetailDeduction,
                    /*x.CodeType == 4 ? ((x.DOM_CREDIT + x.LOCAL_CREDIT + x.LOCAL_DLD + x.DomesticDlivery + x.INTL_CREDIT + x.OLEDispatchProperAmount + x.OLETransitDispatchAmount
                    + x.OLEDeliveryOPSAmount + x.OLE_Credit_Booking + x.OLE_Delivery + x.COD + x.OVERNIGHT + x.YB1KG + x.YB2KG + x.YB5KG + x.YB10KG + x.YB15KG + x.YB25KG + x.FLAYER
                    + x.DETAIN + x.OVERLAND + x.PREPAID + x.LOVELINE + x.INTL_CASH + x.MOFA_OTD + x.MOFA_OTO + x.RMS_COD + x.CEB_Upto_2KG + x.CEB_Above_2KG + x.ECON_Credit_Booking + x.OLE_CORP_Booking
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

                foreach (var item in allemps.Where(j => j.Emp_no == txtEmployeeCode.Text.ToString()).GroupBy(x => x.Emp_no))
                {
                    decimal Rbi_Adj;
                    var obj = new EmpCommAdjDtl();
                    var total = new List<decimal> {
                                item.Sum(x => x.DOM_CREDIT),
                                item.Sum(x => x.LOCAL_CREDIT),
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
                                item.Sum(x => x.OLE_Credit_Booking),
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



                    //// For Greater than 100k RBI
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
                                obj1.City_Code = CityId;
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
                        obj1.City_Code = CityId;
                        comadj.Add(obj1);
                        //}
                        // }

                    }
                }


                query = @"DELETE FROM `lcs_hr`.`hr_empcommadjdtl` WHERE `Year` = @year AND `Month` = @month AND `City_Code` = @city And emp_no =@empNO  AND Adjusment_Type_id NOT IN (1,2);";
                await con.ExecuteAsync(query, new { @year = _year, @month = _month, @city = CityId, @empNO = txtEmployeeCode.Text.ToString() }, transaction: trans);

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

    private async Task<bool> GetOleCommissionDataFromMIS()
    {
        try
        {
            var _con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["MIS"].ConnectionString);
            await _con.OpenAsync();

            string query = $@"
-- OLE Credit Booking
SELECT 
a.Station_id,
a.cour_id,
a.cour_name,
COUNT(DISTINCT(a.cn_number)) AS No_of_Shipment,
COUNT(a.no_of_peices) AS No_of_Pieces ,
SUM(a.weight/1000) AS Total_Weight,
1 AS RateID

FROM lcs_billing_download.billing_details a 
WHERE a.shipment_type_id IN (3,8) 
AND a.client_id<>'999998' 
AND a.Billing_Type='CREDIT'
AND a.billing_date BETWEEN @toDate AND @fromDate AND a.`Station_id` = {stationid} 
AND a.amount !=0 AND a.cour_id<>'00000' and a.is_deleted=0 and a.cour_id IN ({routeIds})

GROUP BY 
a.Station_id,
a.cour_id

/*
UNION 

SELECT
d.Station_id,
'' AS cour_id,
'' AS cour_name,
-- d.ORIGON_CITY_ID,
COUNT(DISTINCT(d.cn_number)) AS No_of_Shipment,
COUNT(d.NUMBER_PIECES) AS No_of_Pieces ,
SUM(b.weight/1000) AS Total_Weight,
-- s.shipment_type,
CASE WHEN d.Station_id=d.ORIGON_CITY_ID THEN 2 ELSE 3 END AS RateID

FROM lcs_db.book_dispatch d
INNER JOIN lcs_billing_download.billing_details b ON d.CN_NUMBER=b.cn_number and b.is_deleted=0
INNER JOIN lcs_billing_download.shipment_codes s ON b.shipment_type_id=s.shipment_code_id

WHERE b.shipment_type_id IN (3,8)
AND d.STATUS_CODE='DP'
AND d.`BOOK_DATE` BETWEEN @toDate AND @fromDate AND d.Station_id = {stationid}
AND d.Station_id NOT IN (IF (@hrcity='001', '00592',IF(@hrcity='002','00789',0)))
GROUP BY 
d.Station_id,RateID

UNION 

SELECT
ar.ARVL_DEST,
'' AS COURIER_ID,
'' AS Cour_Name,
COUNT(DISTINCT(ar.cn_number)) AS No_of_Shipment,
COUNT(ar.PCS) AS No_of_Pieces ,
SUM(b.weight/1000) AS Total_Weight,
4 RateID

FROM lcs_db.arival ar
INNER JOIN lcs_billing_download.billing_details b ON ar.CN_NUMBER=b.cn_number and b.is_deleted=0
INNER JOIN lcs_billing_download.shipment_codes s ON b.shipment_type_id=s.shipment_code_id

WHERE b.shipment_type_id IN (3,8)
AND ar.STATUS='DV'
AND ar.DELIVERY_DATE BETWEEN @toDate AND @fromDate AND ar.ARVL_DEST = {stationid}
GROUP BY 
ar.ARVL_DEST,RateID

*/
-- Credit Booking Incentive
UNION
SELECT 

a.Station_id,
a.cour_id,
a.cour_name,
COUNT(DISTINCT(a.cn_number)) AS No_of_Shipment,
COUNT(a.no_of_peices) AS No_of_Pieces ,
SUM(a.weight/1000) AS Total_Weight,
6 AS RateID

FROM lcs_billing_download.billing_details a 
WHERE a.shipment_type_id NOT IN (3,8,6,7,30,31,34) 
AND a.client_id<>'999998' 
AND a.Billing_Type='CREDIT'
AND a.Station_id<>a.dest_City_id
AND a.billing_date BETWEEN @toDate AND @fromDate AND a.`Station_id` = {stationid}
AND a.amount !=0 AND a.cour_id<>'00000' and a.is_deleted=0 AND a.cour_id IN ({routeIds}) GROUP BY a.cour_id

UNION 

SELECT 

a.Station_id,
a.cour_id,
a.cour_name,
COUNT(DISTINCT(a.cn_number)) AS No_of_Shipment,
COUNT(a.no_of_peices) AS No_of_Pieces ,
SUM(a.weight/1000) AS Total_Weight,
7 AS RateID

FROM lcs_billing_download.billing_details a 
WHERE a.shipment_type_id NOT IN (3,8,6,7,30,31,34) 
AND a.client_id<>'999998' 
AND a.Billing_Type='CREDIT'
AND a.Station_id=a.dest_City_id
AND a.billing_date BETWEEN @toDate AND @fromDate  AND a.`Station_id` = {stationid}
AND a.amount !=0 AND a.cour_id<>'00000' and a.is_deleted=0 AND a.cour_id IN ({routeIds}) GROUP BY a.cour_id


UNION 

SELECT 

a.Station_id,
a.cour_id,
a.cour_name,
COUNT(DISTINCT(a.cn_number)) AS No_of_Shipment,
COUNT(a.no_of_peices) AS No_of_Pieces ,
SUM(a.weight/1000) AS Total_Weight,
8 AS RateID

FROM lcs_billing_download.billing_details a 
WHERE a.shipment_type_id IN (6,7,30,31,34) 
AND a.client_id<>'999998' 
AND a.Billing_Type='CREDIT'

AND a.billing_date BETWEEN @toDate AND @fromDate  AND a.`Station_id` = {stationid}
AND a.amount !=0 AND a.cour_id<>'00000' and a.is_deleted=0 AND a.cour_id IN ({routeIds}) GROUP BY a.cour_id;";

            List<OLECommissionList> objOleComm = (List<OLECommissionList>)(await _con.QueryAsync<OLECommissionList>(query, new { @fromDate = fromdate.ToString("yyyy-MM-dd"), @toDate = todate.ToString("yyyy-MM-dd"), @cityID = stationid, @hrcity = CityId, @CourID = routeIds.ToList() }, commandTimeout: int.MaxValue)); ;



            query = $@"WITH a AS (SELECT cn_number,Arvl_Origin,STATUS,delivery_date,ACTIVITY_DATE,ACTIVITY_TIME,COURIER_ID,Cour_Name,pcs,WEIGHT,ARVL_DEST 
                    FROM lcs_db.arival  WHERE COUR_DATE BETWEEN @fromdate AND @todate AND COURIER_ID IN ({routeIds})
                    AND STATUS IN ('DV','DS','DR','DW')
                    AND ARVL_DEST = {stationid}
                    /*
                    AND `SHART_CN` NOT BETWEEN '750000000' AND '769999999' 
                    AND `SHART_CN` NOT BETWEEN '780000000' AND '799999999' 
                    AND `SHART_CN` NOT BETWEEN '870000000' AND '879999999' 
                    */
    AND NOT EXISTS (
        SELECT 1
        FROM lcs_db.cod_ranges r
        WHERE SHART_CN BETWEEN r.start_range AND r.end_range
  )
AND NOT EXISTS (
    SELECT 1
    FROM lcs_hr.temp_cn tc
    WHERE tc.cn = cn_number
)
                    AND SUBSTR(CN_NUMBER,1,2) <> 'ZZ'
                    AND LENGTH(CN_NUMBER) = 12)
                   SELECT * FROM (
                    SELECT 
                    g.shipment_type_id AS `BillingShipmentTypeId`,
                    a.CN_NUMBER, g.`cn_number` AS `BillingCN`, e.`CN_NUMBER` AS `BookIssueCn`,
                    a.STATUS AS `Status`,delivery_date AS `DeliveryDate`,a.courier_id AS `CourId`,
                    a.cour_name AS `CourName`,a.Pcs AS Pieces,(g.Weight/1000) AS Weight,
                    e.book_type_code AS `IssueBookType`,g.Client_id AS `ClientId`,h.clnt_name AS ClientName,
                    g.amount AS `BillingAmount`,g.`Station_id` AS `BillingOrigin`,g.`dest_City_id` AS 		    `BillingDestination`,
                    e.`ORIGON_CITY_ID` AS `BookTypeOriginCity`,
                    e.`DEST_CITY_ID` AS `BookTypeDestCity`,
                    a.`Arvl_Origin` AS `ArrivalOrgCity`,
                    a.`ARVL_DEST` AS `ArrivalDestCity`,
                    (g.Weight/1000) AS Billing_Weight
                    FROM   a 
                    LEFT JOIN lcs_db.book_dispatch e  ON (a.cn_number=e.cn_number AND a.arvl_origin=e.station_id AND e.STATUS_CODE='CB')
                    LEFT JOIN lcs_billing_download.billing_details g ON ( a.cn_number=g.cn_number 
-- Wrong Clause --
-- AND a.arvl_origin=g.station_id
AND is_deleted=0 )


                    LEFT JOIN lcs_billing_download.client h ON (g.client_id=h.clnt_id AND g.station_id=h.city_id)

-- Exclude VAS Clients for VAS Commission
-- LEFT JOIN lcs_db.client_vas v ON (h.clnt_id=v.CLNT_ID AND h.city_id = v.City_id)
 -- WHERE 
-- v.CLNT_ID  IS NULL

-- Exclude VAS Clients for VAS Commission
  LEFT JOIN lcs_db.client_vas v ON (h.clnt_id=v.CLNT_ID AND h.city_id = v.City_id)
  LEFT JOIN lcs_hr.hr_city c ON a.ARVL_DEST=c.station_id
  LEFT JOIN lcs_hr.hr_employeeroutecode rc ON c.Code = rc.citycode AND a.COURIER_ID = rc.RouteCode AND rc.ToDate IS NULL 
  WHERE 
  (
    (rc.CodeType = 4 AND v.CLNT_ID IS NOT NULL) OR
    (v.CLNT_ID IS NULL)
  )


                    ORDER BY CONCAT(a.`ACTIVITY_DATE`,' ',a.`ACTIVITY_TIME`) DESC
                    ) AS xb GROUP BY xb.CN_NUMBER;";


            var rs = await _con.QueryAsync<DeliveryCommission>(query, new { @fromdate = todate.ToString("yyyy-MM-dd"), @todate = fromdate.ToString("yyyy-MM-dd"), @stations = stationid, @CourID = routeIds.ToList() }, commandTimeout: int.MaxValue);
            await _con.CloseAsync();


            var billed = rs.Where(x => !string.IsNullOrEmpty(x.BillingCN)).ToList();
            var bookissue = rs.Where(x => string.IsNullOrEmpty(x.BillingCN) && !string.IsNullOrEmpty(x.BookIssueCn)).ToList();
            var unbilledorbooked = rs.Where(x => string.IsNullOrEmpty(x.BillingCN) && string.IsNullOrEmpty(x.BookIssueCn)).ToList();


            billed.ForEach(x =>
            {
                if (new List<int> { 3, 8 }.Contains(x.BillingShipmentTypeId))
                {
                    x.RateId = 5;
                }
                else if (x.ArrivalOrgCity == x.ArrivalDestCity)
                {
                    x.RateId = 11;
                }
                else if (x.ArrivalOrgCity != x.ArrivalDestCity)
                {
                    x.RateId = 12;
                }
                else
                {
                    x.RateId = 0;
                }
            });



            bookissue.ForEach(x =>
            {


                if (new List<string> { "OVERLAND", "LOGISTIC OVERLAND" }.Contains(x.IssueBookType))
                {
                    x.RateId = 5;
                }
                else if (x.ArrivalOrgCity == x.ArrivalDestCity)
                {
                    x.RateId = 11;
                }
                else if (x.ArrivalOrgCity != x.ArrivalDestCity)
                {
                    x.RateId = 12;
                }
                else
                {
                    x.RateId = 0;
                }
            });

            unbilledorbooked.ForEach(x =>
            {
                if (x.Weight > 2)
                {
                    x.RateId = 5;
                }
                else if (x.ArrivalOrgCity == x.ArrivalDestCity)
                {
                    x.RateId = 11;
                }
                else if (x.ArrivalOrgCity != x.ArrivalDestCity)
                {
                    x.RateId = 12;
                }
                else
                {
                    x.RateId = 0;
                }
            });

            var deliveryData = new List<DeliveryCommission>();
            deliveryData.AddRange(billed);
            deliveryData.AddRange(bookissue);
            deliveryData.AddRange(unbilledorbooked);

            var deliveryGroupData = deliveryData.GroupBy(x => new { x.ArrivalDestCity, x.CourId, x.RateId });

            foreach (var item in deliveryGroupData)
            {
                var obj = new OLECommissionList();
                obj.Station_id = item.Key.ArrivalDestCity;
                obj.cour_id = item.Key.CourId;
                obj.RateID = item.Key.RateId;
                obj.cour_name = item.FirstOrDefault().CourName;
                obj.No_Of_Shipment = item.Count();
                obj.No_Of_Pieces = item.Sum(x => x.Pieces);
                obj.Total_Weight = item.Sum(x => x.Weight);
                objOleComm.Add(obj);
            }



            await SaveOLECommission(objOleComm);

            return true;
        }

        catch (Exception ex)
        {
            throw ex;
        }
    }

    private async Task<bool> GetRBICreditCommissionDataFromMIS()
    {
        try
        {

            var _con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["MIS"].ConnectionString);
            var conn = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
            //  List<string> clients = conn.QueryAsync<string>(@"SELECT r.ClientId FROM rbi_clients r WHERE r.Station_id='ALL' OR  r.Station_id   IN @STN; ", new { @STN = stationsIDS }, commandTimeout: int.MaxValue).Result.ToList();

            await _con.OpenAsync();


            // Old Method
            //            string query = $@"
            //SELECT xbb.*,IF(OldIncentive>NewIncentive,OldIncentive,NewIncentive) AS FinalIncentive FROM (
            //SELECT xb.*,
            //(
            //CASE WHEN ShipmentType = 'Local' AND RateID IN (75,76,77) THEN 

            //(CASE WHEN xb.client_id = (SELECT Client_ID FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID ) 
            //THEN (SELECT Local_Rate FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID) ELSE 1 END )  


            //WHEN ShipmentType = 'Domestic' AND RateID IN (75,76,77) THEN  

            //(CASE WHEN xb.client_id = (SELECT Client_ID FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID ) 
            //THEN (SELECT Domestic_Rate FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID) ELSE 2 END ) 

            //WHEN RateID = 78 THEN xb.Total_Weight * 0.20 ELSE 0 END
            //) AS OldIncentive,
            //-- if(ShipmentType = 'Local' , xb.No_of_Pieces * 1 , xb.No_of_Pieces * 2 ) As OldIncentive,
            //(CASE WHEN RateID = 75 THEN 

            //(CASE WHEN xb.client_id = (SELECT Client_ID FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID ) 
            //THEN 0 ELSE (xb.Total_Amount * 8/100) END ) 

            //WHEN RateID = 76 THEN 
            //(CASE WHEN xb.client_id = (SELECT Client_ID FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID ) 
            //THEN 0 ELSE (xb.Total_Amount * 2.5/100) END ) 


            //WHEN RateID = 77 THEN
            //(CASE WHEN xb.client_id = (SELECT Client_ID FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID ) 
            //THEN 0 ELSE (xb.Total_Amount * 2/100) END )  


            //WHEN RateID = 78 THEN 
            //(CASE WHEN xb.client_id = (SELECT Client_ID FROM lcs_billing_download.rbi_clients r WHERE r.Client_ID =xb.client_id AND r.Station_Id = xb.Station_ID ) 
            //THEN 0 ELSE (xb.Total_Amount * 2/100) END ) 
            //ELSE 0 END)
            // AS NewIncentive

            // FROM (
            //SELECT 
            //a.Station_id,
            //a.cour_id,
            //a.cour_name,
            //IF(a.Station_Id = a.dest_City_id , 'Local','Domestic') AS ShipmentType,
            //IF(a.weight/1000 <= 2 , 'UpTo2Kg','Above2Kg') AS WeightSlab,
            //a.cn_number  ,
            //a.shipment_type_id,
            //a.client_id,
            //a.amount AS Total_Amount ,
            //a.weight/1000 AS Total_Weight,


            //(CASE WHEN (a.shipment_type_id IN (1,9,10) AND (a.weight/1000) <= 2 ) THEN 75
            //WHEN (a.shipment_type_id IN (1,9,10) AND (a.weight/1000) > 2 ) THEN 76
            //WHEN a.shipment_type_id IN (2)   THEN 77
            //WHEN a.shipment_type_id IN (3,8)   THEN 78
            //ELSE 0 END)
            // AS RateID

            //FROM lcs_billing_download.billing_details a 
            //WHERE a.shipment_type_id IN (1,9,10,2,3,8) 
            //-- AND a.client_id NOT IN ()
            //AND a.Billing_Type='CREDIT'
            //AND a.billing_date BETWEEN @toDate  AND @fromDate  AND a.`Station_id` IN ({stationid})
            //AND a.amount !=0 AND a.cour_id<>'00000' AND a.is_deleted=0  
            // AND a.cour_id IN ({routeIds})

            //GROUP BY 
            //a.cn_number,
            //a.Station_id,
            //a.cour_id,
            //RateID

            //ORDER BY RateID) AS xb ) AS xbb;";

            // Comment by hammad for testing 
            //            string query = $@"
            //WITH incentives AS (
            //    SELECT 
            //        sub.Station_id, 
            //        sub.cour_id, 
            //        sub.cour_name, 
            //        sub.ShipmentType, 
            //        sub.WeightSlab, 
            //        sub.cn_number, 
            //        sub.shipment_type_id,
            //        sub.ShipmentCategory, 
            //        sub.client_id, 
            //        sub.ClientName,
            //        sub.Total_Amount, 
            //        sub.Total_Weight, 
            //        sub.RateID,
            //        sub.OldRateID,
            //        sub.ClientAcntOpen,
            //        sub.ClientStatus,  
            //        sub.code,
            //        sub.CodeType,
            //        sub.RBIClinetID,
            //        sub.Emp_No,
            //        sub.RBIExclude,
            //        (CASE 
            //            WHEN sub.CodeType IN (3, 10, 11) THEN 0
            //            WHEN sub.CodeType = 9 AND sub.RateID IN (84, 85, 86, 87, 88, 89) THEN 0
            //            WHEN sub.ShipmentType = 'Local'  AND (sub.RBIClinetID IS NULL) AND 
            //                  sub.RateID IN (84, 85, 86, 87, 88, 89) THEN 
            //                COALESCE((SELECT Local_Rate FROM lcs_billing_download.rbi_clients rbi 
            //                          WHERE rbi.Client_ID = sub.client_id AND rbi.Station_Id = sub.Station_ID), 1)
            //            WHEN  sub.ShipmentType = 'Domestic' AND  (sub.RBIClinetID IS NULL) AND
            //                  sub.RateID IN (84, 85, 86, 87, 88, 89) THEN 
            //                COALESCE((SELECT Domestic_Rate FROM lcs_billing_download.rbi_clients rbi 
            //                          WHERE rbi.Client_ID = sub.client_id AND rbi.Station_Id = sub.Station_ID), 2)

            //	    WHEN sub.RateID IN (92) THEN 0.2
            //            WHEN sub.RateID IN (93) THEN 0.35
            //            WHEN sub.RateID IN (94) THEN 0.35
            //            WHEN sub.RateID IN (95) THEN 0.5


            //            WHEN sub.RateID IN ( 90, 91 ) AND sub.CodeType IN (4, 9) AND sub.RBIClinetID IS NOT NULL THEN sub.Total_Weight * 0.2
            //            WHEN sub.RateID IN (90, 91) THEN sub.Total_Weight * 0.2
            //            ELSE 0 
            //        END) AS OldIncentive,
            //        (CASE 
            //            WHEN sub.CodeType IN (3, 10, 11) THEN 0
            //            WHEN sub.RateID IN (90, 91) AND sub.CodeType IN (4, 9) THEN 0
            //            WHEN sub.RateID = 90 AND sub.RBIExclude = 0 AND (sub.RBIClinetID IS NULL) THEN sub.Total_Amount * 1.75 / 100
            //            WHEN sub.RateID = 91 AND sub.RBIExclude = 0 AND (sub.RBIClinetID IS NULL) THEN sub.Total_Amount * 2 / 100
            //            WHEN sub.CodeType IN (4) AND sub.RBIClinetID IS NULL THEN 0
            //            WHEN sub.RateID = 84 AND sub.RBIExclude = 0 THEN sub.Total_Amount * 5.5 / 100
            //            WHEN sub.RateID = 85 AND sub.RBIExclude = 0 THEN sub.Total_Amount * 10 / 100
            //            WHEN sub.RateID = 86 AND sub.RBIExclude = 0 THEN sub.Total_Amount * 1.75 / 100
            //            WHEN sub.RateID = 87 AND sub.RBIExclude = 0 THEN sub.Total_Amount * 2.5 / 100
            //            WHEN sub.RateID = 88 AND sub.RBIExclude = 0 THEN sub.Total_Amount * 1.5 / 100
            //            WHEN sub.RateID = 89 AND sub.RBIExclude = 0 THEN sub.Total_Amount * 2 / 100

            //            ELSE 0 
            //        END) AS NewIncentive
            //    FROM (
            //        SELECT 
            //            a.Station_id, 
            //            a.cour_id, 
            //            a.cour_name, 
            //            IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') AS ShipmentType, 
            //            IF(a.weight / 1000 <= 2, 'UpTo2Kg', 'Above2Kg') AS WeightSlab, 
            //            a.cn_number, 
            //            a.shipment_type_id,
            //            CASE 
            //		WHEN a.shipment_type_id = 1 THEN 'Overnight'
            //		WHEN a.shipment_type_id = 2 THEN 'Detain'
            //		WHEN a.shipment_type_id = 3 THEN 'Overland'
            //		WHEN a.shipment_type_id = 8 THEN 'LOGISTIC OVERLAND'
            //		WHEN a.shipment_type_id = 9 THEN 'GR'
            //		WHEN a.shipment_type_id = 10 THEN 'Flyer'
            //		ELSE 'Unknown'
            //	    END AS ShipmentCategory,
            //            a.client_id,
            //            c.clnt_name AS ClientName, 
            //            a.amount AS Total_Amount, 
            //            a.weight / 1000 AS Total_Weight, 
            //            c.acnt_open_date AS ClientAcntOpen,
            //            IF(c.acnt_open_date <= '2023-07-01 00:00:00', 'Existing', 'New Acquisition') AS ClientStatus, 
            //            hr_c.code,
            //            hr_rc.codetype AS CodeType,
            //            r.Client_ID AS RBIClinetID,
            //            hr_rc.EMP_NO AS Emp_No,
            //            hr_rc.rbiexclude AS RBIExclude,
            //            (CASE 
            //                WHEN (a.shipment_type_id IN (3, 8) AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') THEN 90
            //                WHEN (a.shipment_type_id IN (3, 8) AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') THEN 91 

            //  WHEN a.shipment_type_id IN (1, 9, 10) 
            //         AND CodeType NOT IN (9) 
            //         AND (a.weight / 1000) <= 2 
            //         AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00' THEN
            //        CASE
            //            WHEN EXISTS (
            //                SELECT 1
            //                FROM lcs_billing_download.rbi_clients rbi 
            //                WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
            //                  AND a.Station_Id = a.dest_City_id
            //            ) THEN 92
            //            WHEN EXISTS (
            //                SELECT 1
            //                FROM lcs_billing_download.rbi_clients rbi 
            //                WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
            //                  AND a.Station_Id <> a.dest_City_id
            //            ) THEN 94
            //            ELSE 84
            //        END

            //  WHEN (a.shipment_type_id IN (1, 9, 10) 
            //      AND CodeType NOT IN (9) 
            //      AND (a.weight / 1000) <= 2 
            //      AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') 
            //THEN
            //    CASE
            //        WHEN EXISTS (
            //            SELECT 1
            //            FROM lcs_billing_download.rbi_clients rbi 
            //            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
            //              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Local')
            //        ) THEN 93
            //        WHEN EXISTS (
            //            SELECT 1
            //            FROM lcs_billing_download.rbi_clients rbi 
            //            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
            //              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')
            //        ) THEN 95
            //        ELSE 85
            //    END

            //  WHEN (a.shipment_type_id IN (1, 9, 10) 
            //      AND CodeType NOT IN (9) 
            //      AND (a.weight / 1000) > 2 
            //      AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') 
            //THEN
            //    CASE
            //        WHEN EXISTS (
            //            SELECT 1
            //            FROM lcs_billing_download.rbi_clients rbi 
            //            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
            //              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Local')
            //        ) THEN 92
            //        WHEN EXISTS (
            //            SELECT 1
            //            FROM lcs_billing_download.rbi_clients rbi 
            //            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
            //              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')
            //        ) THEN 94
            //        ELSE 86
            //    END


            //    WHEN (a.shipment_type_id IN (1, 9, 10) 
            //      AND CodeType NOT IN (9) 
            //      AND (a.weight / 1000) > 2 
            //      AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') 
            //THEN
            //    CASE
            //        WHEN EXISTS (
            //            SELECT 1
            //            FROM lcs_billing_download.rbi_clients rbi 
            //            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
            //              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Local')
            //        ) THEN 93
            //        WHEN EXISTS (
            //            SELECT 1
            //            FROM lcs_billing_download.rbi_clients rbi 
            //            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
            //              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')
            //        ) THEN 95
            //        ELSE 87
            //    END


            //   WHEN (a.shipment_type_id = 2 
            //      AND CodeType NOT IN (9) 
            //      AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') 
            //THEN
            //    CASE
            //        WHEN EXISTS (
            //            SELECT 1
            //            FROM lcs_billing_download.rbi_clients rbi 
            //            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
            //              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Local')
            //        ) THEN 92
            //        WHEN EXISTS (
            //            SELECT 1
            //            FROM lcs_billing_download.rbi_clients rbi 
            //            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
            //              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')
            //        ) THEN 94
            //        ELSE 88
            //    END


            //    WHEN (a.shipment_type_id = 2 
            //      AND CodeType NOT IN (9) 
            //      AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') 
            //THEN
            //    CASE
            //        WHEN EXISTS (
            //            SELECT 1
            //            FROM lcs_billing_download.rbi_clients rbi 
            //            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
            //              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Local')
            //        ) THEN 93
            //        WHEN EXISTS (
            //            SELECT 1
            //            FROM lcs_billing_download.rbi_clients rbi 
            //            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
            //              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')
            //        ) THEN 95
            //        ELSE 89
            //    END


            //                WHEN (a.shipment_type_id IN (1, 9, 10) 
            //                AND CodeType IN (4, 9) 
            //                AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Local') 
            //                AND (a.weight / 1000) <= 2 
            //                AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') THEN 92

            //                 WHEN (a.shipment_type_id IN (1, 9, 10) 
            //                 AND CodeType IN (4, 9) 
            //                 AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic') 
            //                 AND (a.weight / 1000) <= 2 
            //                 AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') THEN 94

            //                WHEN (a.shipment_type_id IN (1, 9, 10) 
            //                AND CodeType IN (4, 9) 
            //                AND(IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'local')
            //                AND (a.weight / 1000) <= 2 
            //                AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') THEN 93

            //                WHEN (a.shipment_type_id IN (1, 9, 10) 
            //                AND CodeType IN (4, 9) 
            //                AND(IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')  
            //                AND (a.weight / 1000) <= 2 
            //                AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') THEN 95

            //                WHEN (a.shipment_type_id IN (1, 9, 10) 
            //                AND CodeType IN (4, 9)
            //                AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'local')  
            //                AND(a.weight / 1000) > 2 
            //                AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') THEN 92


            //                WHEN (a.shipment_type_id IN (1, 9, 10) 
            //                AND CodeType IN (4, 9) 
            //                AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')  
            //                AND (a.weight / 1000) > 2 
            //                AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') THEN 94


            //                WHEN (a.shipment_type_id IN (1, 9, 10) 
            //                AND CodeType IN (4, 9) 
            //                AND(IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'local')  
            //                AND(a.weight / 1000) > 2 
            //                AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') THEN 93

            //                WHEN (a.shipment_type_id IN (1, 9, 10) 
            //                AND CodeType IN (4, 9) 
            //                AND(IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')  
            //                AND (a.weight / 1000) > 2 
            //                AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') THEN 95


            //                WHEN (a.shipment_type_id = 2 
            //                AND CodeType IN (4, 9) 
            //                AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'local')  
            //                AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') THEN 92

            //                WHEN (a.shipment_type_id = 2 
            //                AND CodeType IN (4, 9) 
            //                AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')  
            //                AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') THEN 94

            //                WHEN (a.shipment_type_id = 2 
            //                AND CodeType IN (4, 9) 
            //                AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'local')  
            //                AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') THEN 93

            //                WHEN (a.shipment_type_id = 2 
            //                AND CodeType IN (4, 9) 
            //                AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')  
            //                AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') THEN 95

            //                ELSE 0 
            //            END) AS RateID,
            //            (CASE 
            //                WHEN (a.shipment_type_id IN (3, 8)) THEN 1
            //                WHEN a.Station_Id = a.dest_City_id
            //		    AND (r.Client_ID IS NULL) 
            //		    AND a.shipment_type_id IN (1, 2, 9, 10)  THEN 7

            //		WHEN a.Station_Id <> a.dest_City_id
            //		    AND (r.Client_ID IS NULL) 
            //		    AND a.shipment_type_id IN (1, 2, 9, 10)  THEN 6
            //                ELSE 0 
            //            END) AS OldRateID
            //        FROM 
            //            lcs_billing_download.billing_details a  
            //        INNER JOIN 
            //            lcs_billing_download.client c ON c.clnt_id = a.client_id AND a.Station_id = c.city_id
            //        INNER JOIN 
            //            lcs_hr.hr_city hr_c ON a.Station_Id = hr_c.Station_Id
            //        LEFT JOIN 
            //            lcs_hr.hr_employeeroutecode hr_rc ON a.cour_id = hr_rc.routecode AND hr_c.code = hr_rc.citycode
            //        LEFT JOIN 
            //            lcs_billing_download.rbi_clients r ON r.Client_ID = a.client_id AND r.Station_Id = a.Station_ID

            //       WHERE a.shipment_type_id IN (1, 9, 10, 2, 3, 8) 
            //		AND hr_rc.todate IS NULL
            //		AND a.Billing_Type = 'CREDIT'  
            //        AND a.billing_date BETWEEN @toDate  AND @fromDate 
            //AND a.`Station_id` IN ({stationid})
            //		AND a.amount != 0 
            //		AND a.cour_id <> '00000' 
            //		AND a.is_deleted = 0  
            //        AND a.cour_id IN ({routeIds})
            //    ) sub
            //)
            //SELECT *,
            //       IF(OldIncentive > NewIncentive, OldIncentive, NewIncentive) AS FinalIncentive
            //FROM incentives;";

            string query = $@"
WITH incentives AS (
    SELECT 
        sub.Station_id, 
        sub.cour_id, 
        sub.cour_name, 
        sub.ShipmentType, 
        sub.WeightSlab, 
        sub.cn_number, 
        sub.shipment_type_id,
        sub.ShipmentCategory, 
        sub.client_id, 
        sub.ClientName,
        sub.Total_Amount, 
        sub.Total_Weight, 
        sub.RateID,
        sub.OldRateID,
        sub.ClientAcntOpen,
        sub.ClientStatus,  
        sub.code,
        sub.CodeType,
        sub.RBIClinetID,
        sub.Emp_No,
        sub.RBIExclude,
        (CASE 
            WHEN sub.CodeType IN (3, 10, 11) THEN 0
            WHEN sub.CodeType = 9 AND sub.RateID IN (84, 85, 86, 87, 88, 89) THEN 0
            WHEN sub.ShipmentType = 'Local'  AND (sub.RBIClinetID IS NULL) AND 
                  sub.RateID IN (84, 85, 86, 87, 88, 89) THEN 
                COALESCE((SELECT Local_Rate FROM lcs_billing_download.rbi_clients rbi 
                          WHERE rbi.Client_ID = sub.client_id AND rbi.Station_Id = sub.Station_ID), 1)
            WHEN  sub.ShipmentType = 'Domestic' AND  (sub.RBIClinetID IS NULL) AND
                  sub.RateID IN (84, 85, 86, 87, 88, 89) THEN 
                COALESCE((SELECT Domestic_Rate FROM lcs_billing_download.rbi_clients rbi 
                          WHERE rbi.Client_ID = sub.client_id AND rbi.Station_Id = sub.Station_ID), 2)
                          
	    WHEN sub.RateID IN (92) THEN 0.2
            WHEN sub.RateID IN (93) THEN 0.35
            WHEN sub.RateID IN (94) THEN 0.35
            WHEN sub.RateID IN (95) THEN 0.5
            
                        
            WHEN sub.RateID IN ( 90, 91 ) AND sub.CodeType IN (4, 9) AND sub.RBIClinetID IS NOT NULL THEN sub.Total_Weight * 0.2
            WHEN sub.RateID IN (90, 91) THEN sub.Total_Weight * 0.2
            ELSE 0 
        END) AS OldIncentive,
        (CASE 
            WHEN sub.CodeType IN (3, 10, 11) THEN 0
            WHEN sub.RateID IN (90, 91) AND sub.CodeType IN (4, 9) THEN 0
            WHEN sub.RateID = 90 AND sub.RBIExclude = 0 AND (sub.RBIClinetID IS NULL) THEN sub.Total_Amount * 1.75 / 100
            WHEN sub.RateID = 91 AND sub.RBIExclude = 0 AND (sub.RBIClinetID IS NULL) THEN sub.Total_Amount * 2 / 100
            WHEN sub.CodeType IN (4) AND sub.RBIClinetID IS NULL THEN 0
            WHEN sub.RateID = 84 AND sub.RBIExclude = 0 THEN sub.Total_Amount * 5.5 / 100
            WHEN sub.RateID = 85 AND sub.RBIExclude = 0 THEN sub.Total_Amount * 10 / 100
            WHEN sub.RateID = 86 AND sub.RBIExclude = 0 THEN sub.Total_Amount * 1.75 / 100
            WHEN sub.RateID = 87 AND sub.RBIExclude = 0 THEN sub.Total_Amount * 2.5 / 100
            WHEN sub.RateID = 88 AND sub.RBIExclude = 0 THEN sub.Total_Amount * 1.5 / 100
            WHEN sub.RateID = 89 AND sub.RBIExclude = 0 THEN sub.Total_Amount * 2 / 100
          
            ELSE 0 
        END) AS NewIncentive
    FROM (
        SELECT 
            a.Station_id, 
            a.cour_id, 
            a.cour_name, 
            IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') AS ShipmentType, 
            IF(a.weight / 1000 <= 2, 'UpTo2Kg', 'Above2Kg') AS WeightSlab, 
            a.cn_number, 
            a.shipment_type_id,
            CASE 
		WHEN a.shipment_type_id = 1 THEN 'Overnight'
		WHEN a.shipment_type_id = 2 THEN 'Detain'
		WHEN a.shipment_type_id = 3 THEN 'Overland'
		WHEN a.shipment_type_id = 8 THEN 'LOGISTIC OVERLAND'
		WHEN a.shipment_type_id = 9 THEN 'GR'
		WHEN a.shipment_type_id = 10 THEN 'Flyer'
		ELSE 'Unknown'
	    END AS ShipmentCategory,
            a.client_id,
            c.clnt_name AS ClientName, 
            a.amount AS Total_Amount, 
            a.weight / 1000 AS Total_Weight, 
            c.acnt_open_date AS ClientAcntOpen,
            IF(c.acnt_open_date <= '2023-07-01 00:00:00', 'Existing', 'New Acquisition') AS ClientStatus, 
            hr_c.code,
            hr_rc.codetype AS CodeType,
            r.Client_ID AS RBIClinetID,
            hr_rc.EMP_NO AS Emp_No,
            hr_rc.rbiexclude AS RBIExclude,
            (CASE 
                WHEN (a.shipment_type_id IN (3, 8) AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') THEN 90
                WHEN (a.shipment_type_id IN (3, 8) AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') THEN 91 
		
  WHEN a.shipment_type_id IN (1, 9, 10) 
         AND CodeType NOT IN (9) 
         AND (a.weight / 1000) <= 2 
         AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00' THEN
        CASE
            WHEN EXISTS (
                SELECT 1
                FROM lcs_billing_download.rbi_clients rbi 
                WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
                  AND a.Station_Id = a.dest_City_id
            ) THEN 92
            WHEN EXISTS (
                SELECT 1
                FROM lcs_billing_download.rbi_clients rbi 
                WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
                  AND a.Station_Id <> a.dest_City_id
            ) THEN 94
            ELSE 84
        END
        
  WHEN (a.shipment_type_id IN (1, 9, 10) 
      AND CodeType NOT IN (9) 
      AND (a.weight / 1000) <= 2 
      AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') 
THEN
    CASE
        WHEN EXISTS (
            SELECT 1
            FROM lcs_billing_download.rbi_clients rbi 
            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Local')
        ) THEN 93
        WHEN EXISTS (
            SELECT 1
            FROM lcs_billing_download.rbi_clients rbi 
            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')
        ) THEN 95
        ELSE 85
    END

  WHEN (a.shipment_type_id IN (1, 9, 10) 
      AND CodeType NOT IN (9) 
      AND (a.weight / 1000) > 2 
      AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') 
THEN
    CASE
        WHEN EXISTS (
            SELECT 1
            FROM lcs_billing_download.rbi_clients rbi 
            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Local')
        ) THEN 92
        WHEN EXISTS (
            SELECT 1
            FROM lcs_billing_download.rbi_clients rbi 
            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')
        ) THEN 94
        ELSE 86
    END

        
    WHEN (a.shipment_type_id IN (1, 9, 10) 
      AND CodeType NOT IN (9) 
      AND (a.weight / 1000) > 2 
      AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') 
THEN
    CASE
        WHEN EXISTS (
            SELECT 1
            FROM lcs_billing_download.rbi_clients rbi 
            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Local')
        ) THEN 93
        WHEN EXISTS (
            SELECT 1
            FROM lcs_billing_download.rbi_clients rbi 
            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')
        ) THEN 95
        ELSE 87
    END

        
   WHEN (a.shipment_type_id = 2 
      AND CodeType NOT IN (9) 
      AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') 
THEN
    CASE
        WHEN EXISTS (
            SELECT 1
            FROM lcs_billing_download.rbi_clients rbi 
            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Local')
        ) THEN 92
        WHEN EXISTS (
            SELECT 1
            FROM lcs_billing_download.rbi_clients rbi 
            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')
        ) THEN 94
        ELSE 88
    END

        
    WHEN (a.shipment_type_id = 2 
      AND CodeType NOT IN (9) 
      AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') 
THEN
    CASE
        WHEN EXISTS (
            SELECT 1
            FROM lcs_billing_download.rbi_clients rbi 
            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Local')
        ) THEN 93
        WHEN EXISTS (
            SELECT 1
            FROM lcs_billing_download.rbi_clients rbi 
            WHERE rbi.Client_ID = a.client_id AND rbi.Station_Id = a.Station_ID
              AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')
        ) THEN 95
        ELSE 89
    END


                WHEN (a.shipment_type_id IN (1, 9, 10) 
                AND CodeType IN (4, 9) 
                AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Local') 
                AND (a.weight / 1000) <= 2 
                AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') THEN 92
                
                 WHEN (a.shipment_type_id IN (1, 9, 10) 
                 AND CodeType IN (4, 9) 
                 AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic') 
                 AND (a.weight / 1000) <= 2 
                 AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') THEN 94
                
                WHEN (a.shipment_type_id IN (1, 9, 10) 
                AND CodeType IN (4, 9) 
                AND(IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'local')
                AND (a.weight / 1000) <= 2 
                AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') THEN 93
                
                WHEN (a.shipment_type_id IN (1, 9, 10) 
                AND CodeType IN (4, 9) 
                AND(IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')  
                AND (a.weight / 1000) <= 2 
                AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') THEN 95
                
                WHEN (a.shipment_type_id IN (1, 9, 10) 
                AND CodeType IN (4, 9)
                AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'local')  
                AND(a.weight / 1000) > 2 
                AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') THEN 92
                
                                
                WHEN (a.shipment_type_id IN (1, 9, 10) 
                AND CodeType IN (4, 9) 
                AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')  
                AND (a.weight / 1000) > 2 
                AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') THEN 94
                
                
                WHEN (a.shipment_type_id IN (1, 9, 10) 
                AND CodeType IN (4, 9) 
                AND(IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'local')  
                AND(a.weight / 1000) > 2 
                AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') THEN 93
                
                WHEN (a.shipment_type_id IN (1, 9, 10) 
                AND CodeType IN (4, 9) 
                AND(IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')  
                AND (a.weight / 1000) > 2 
                AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') THEN 95
                
                
                WHEN (a.shipment_type_id = 2 
                AND CodeType IN (4, 9) 
                AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'local')  
                AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') THEN 92
                
                WHEN (a.shipment_type_id = 2 
                AND CodeType IN (4, 9) 
                AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')  
                AND c.ACNT_OPEN_DATE <= '2023-07-01 00:00:00') THEN 94
                
                WHEN (a.shipment_type_id = 2 
                AND CodeType IN (4, 9) 
                AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'local')  
                AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') THEN 93
                
                WHEN (a.shipment_type_id = 2 
                AND CodeType IN (4, 9) 
                AND (IF(a.Station_Id = a.dest_City_id, 'Local', 'Domestic') = 'Domestic')  
                AND c.ACNT_OPEN_DATE > '2023-07-01 00:00:00') THEN 95
              
                ELSE 0 
            END) AS RateID,
            (CASE 
                WHEN (a.shipment_type_id IN (3, 8)) THEN 1
                WHEN a.Station_Id = a.dest_City_id
		    AND (r.Client_ID IS NULL) 
		    AND a.shipment_type_id IN (1, 2, 9, 10)  THEN 7
		    
		WHEN a.Station_Id <> a.dest_City_id
		    AND (r.Client_ID IS NULL) 
		    AND a.shipment_type_id IN (1, 2, 9, 10)  THEN 6
                ELSE 0 
            END) AS OldRateID
        FROM 
            lcs_billing_download.billing_details a  
        INNER JOIN 
            lcs_billing_download.client c ON c.clnt_id = a.client_id AND a.Station_id = c.city_id
        INNER JOIN 
            lcs_hr.hr_city hr_c ON a.Station_Id = hr_c.Station_Id
        LEFT JOIN 
            lcs_hr.hr_employeeroutecode hr_rc ON a.cour_id = hr_rc.routecode AND hr_c.code = hr_rc.citycode
        LEFT JOIN 
            lcs_billing_download.rbi_clients r ON r.Client_ID = a.client_id AND r.Station_Id = a.Station_ID

       WHERE a.shipment_type_id IN (1, 9, 10, 2, 3, 8) 
		AND hr_rc.todate IS NULL
		AND a.Billing_Type = 'CREDIT'  
        AND a.billing_date BETWEEN @toDate  AND @fromDate 
AND a.`Station_id` IN ({stationid})
		AND a.amount != 0 
		AND a.cour_id <> '00000' 
		AND a.is_deleted = 0  
        AND a.cour_id IN ({routeIds})
    ) sub
),
ranked AS (
    SELECT *,
           ROW_NUMBER() OVER (
               PARTITION BY cn_number
               ORDER BY IF(OldIncentive > NewIncentive, OldIncentive, NewIncentive) DESC
           ) AS rn
    FROM incentives
)
SELECT *,
       IF(OldIncentive > NewIncentive, OldIncentive, NewIncentive) AS FinalIncentive
FROM ranked
WHERE rn = 1;";

            List<Rbi_Incentive_Detail> objRbiIncetive = (List<Rbi_Incentive_Detail>)(await _con.QueryAsync<Rbi_Incentive_Detail>(query, new { @fromDate = fromdate.ToString("yyyy-MM-dd"), @toDate = todate.ToString("yyyy-MM-dd"), @cityID = stationid.ToList(), @CourID = routeIds.ToList() /*, @clnts = clients */}, commandTimeout: int.MaxValue));

            await SaveRBICommission(objRbiIncetive);
            return true;
        }

        catch (Exception ex)
        {
            throw ex;
        }
    }

    public async Task<bool> SaveOLECommission(List<OLECommissionList> objOleComm)
    {
        var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
        await con.OpenAsync();
        var trans = await con.BeginTransactionAsync();

        await con.ExecuteAsync(" DELETE FROM `hr_olecommission` WHERE `ComYear` = " + _year + " AND `ComMonth` =" + _month + " AND  `StationId` IN (" + string.Join(",", stationid) + ") AND CourierId IN (" + string.Join(",", routeIds) + ");", transaction: trans);

        try
        {
            string query = string.Empty;

            query = string.Format(@"
  INSERT INTO `lcs_hr`.`hr_olecommission` VALUES( @stationId,@courierId,@courierName,@NoOfShipment,@NoOfPieces, @TotalWeight, @ratedID, @year, @month,@createdBy ,@createdDate,NULL,NULL)"
);
            await con.ExecuteAsync(query, objOleComm.Select(x => new
            {
                @stationId = x.Station_id,
                @courierId = x.cour_id,
                @courierName = x.cour_name,
                @NoOfShipment = x.No_Of_Shipment,
                @NoOfPieces = x.No_Of_Pieces,
                @TotalWeight = x.Total_Weight,
                @ratedID = x.RateID,
                @year = _year,
                @month = _month,
                @createdBy = StateHelper.userid,
                @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),

            }), transaction: trans);

            trans.Commit();
            await con.CloseAsync();
            return true;

        }
        catch (Exception ex)
        {
            trans.Rollback();
            con.CloseAsync().Wait();
            throw ex;
        }

        //return  true;
    }

    //public async Task<bool> SaveRBICommission(List<Rbi_Incentive_Detail> objRBIComm)
    //{
    //    var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
    //    await con.OpenAsync();

    //    var Deltrans = await con.BeginTransactionAsync();
    //    await con.ExecuteAsync(" DELETE FROM `hr_RBI_Incentive_Detail` WHERE `year` = " + _year + " AND `month` =" + _month + " AND  `Station_id` IN (" + string.Join(",", stationid) + ") AND Cour_Id IN (" + string.Join(",", routeIds) + ");", commandTimeout: int.MaxValue, transaction: Deltrans);
    //    Deltrans.Commit();
    //    MySqlTransaction Inserttrans = null;

    //    try
    //    {


    //        Inserttrans = null;
    //        Inserttrans = await con.BeginTransactionAsync();
    //        string query = string.Empty;
    //        DateTime parsedDate;


    //        query = string.Format(@"
    //              INSERT INTO `lcs_hr`.`hr_RBI_Incentive_Detail` VALUES( @stationId,@courierId,@courierName,@ShipmentType,@WeightSlab, @CnNumber,@ShimentTypeID,@Client_ID,
    //             @ClientName, @ClientStatus, @RBIExclude, @ShipmentCategory,@TotalAmt, @TotalWeight, 
    //            @RateID,@OldRateID, @ClientAcntOpen, @CodeType, @RbiClinetID, @Emp_No,
    //            @OldIncentive,@NewIncentive ,@FinalIncentive,@createBy,@CreateDate,@year,@month)"
    //            );
    //        await con.ExecuteAsync(query, objRBIComm.Select(x => new
    //        {
    //            @stationId = x.Station_Id,
    //            @courierId = x.Cour_Id,
    //            @courierName = x.cour_name,
    //            @ShipmentType = x.ShipmentType,
    //            @WeightSlab = x.WeightSlab,
    //            @CnNumber = x.cn_number,
    //            @ShimentTypeID = x.shipment_type_id,
    //            @Client_ID = x.client_id,
    //            @ClientName = x.ClientName,
    //            @ClientStatus = x.ClientStatus,
    //            @RBIExclude = x.RBIExclude,
    //            @ShipmentCategory = x.ShipmentCategory,
    //            @TotalAmt = x.Total_Amount,
    //            @TotalWeight = x.Total_Weight,
    //            @RateID = x.RateID,
    //            @OldRateID = x.OldRateID,
    //            @OldIncentive = x.OldIncentive,
    //            @NewIncentive = x.NewIncentive,
    //            @ClientAcntOpen = DateTime.TryParse(x.ClientAcntOpen, out parsedDate)
    //                ? parsedDate.ToString("yyyy-MM-dd HH:mm:ss")
    //                : x.ClientAcntOpen,
    //            @CodeType = x.CodeType,
    //            @RBIClinetID = x.RBIClinetID,
    //            @Emp_No = x.Emp_No,
    //            @FinalIncentive = x.FinalIncentive,
    //            @createBy = StateHelper.userid,
    //            @CreateDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
    //            @year = _year,
    //            @month = _month
    //        }), commandTimeout: int.MaxValue, transaction: Inserttrans);

    //        Inserttrans.Commit();




    //        await con.CloseAsync();
    //        return true;

    //    }
    //    catch (Exception ex)
    //    {
    //        Inserttrans.Rollback();
    //        con.CloseAsync().Wait();
    //        throw ex;
    //    }

    //    //return  true;
    //}


    public async Task<bool> SaveRBICommission(List<Rbi_Incentive_Detail> objRBIComm)
    {
        var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);

        // Only Open When Karachi Data is too long 
        //var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["MIS"].ConnectionString);

        await con.OpenAsync();



        var Deltrans = await con.BeginTransactionAsync();
        //await con.ExecuteAsync(" DELETE FROM lcs_hr.hr_RBI_Incentive_Detail WHERE year = " + _year + " AND month =" + _month + " AND  Station_id IN (" + string.Join(",", stationsIDS) + ");", commandTimeout: int.MaxValue, transaction: Deltrans);
        await con.ExecuteAsync(" DELETE FROM `hr_RBI_Incentive_Detail` WHERE `year` = " + _year + " AND `month` =" + _month + " AND  `Station_id` IN (" + string.Join(",", stationid) + ") AND Cour_Id IN (" + string.Join(",", routeIds) + ");", commandTimeout: int.MaxValue, transaction: Deltrans);
        Deltrans.Commit();

        // Insertion part
        MySqlTransaction Inserttrans = null;
        await con.CloseAsync();

        try
        {
            List<Rbi_Incentive_Detail_Chuncked> chunkedData = new List<Rbi_Incentive_Detail_Chuncked>();
            int counter = 0;
            DateTime parsedDate;
            await con.OpenAsync();
            Inserttrans = await con.BeginTransactionAsync();

            foreach (var dt in objRBIComm)
            {
                chunkedData.Add(new Rbi_Incentive_Detail_Chuncked
                {
                    Station_Id = dt.Station_Id,
                    Cour_Id = dt.Cour_Id,
                    cour_name = dt.cour_name,
                    ShipmentType = dt.ShipmentType,
                    WeightSlab = dt.WeightSlab,
                    cn_number = dt.cn_number,
                    shipment_type_id = dt.shipment_type_id,
                    client_id = dt.client_id,
                    ClientName = dt.ClientName,
                    ClientStatus = dt.ClientStatus,
                    RBIExclude = dt.RBIExclude,
                    ShipmentCategory = dt.ShipmentCategory,
                    Total_Amount = dt.Total_Amount,
                    Total_Weight = dt.Total_Weight,
                    RateID = dt.RateID,
                    OldRateID = dt.OldRateID,
                    ClientAcntOpen = DateTime.TryParse(dt.ClientAcntOpen, out parsedDate)
                        ? parsedDate.ToString("yyyy-MM-dd HH:mm:ss")
                        : dt.ClientAcntOpen,
                    CodeType = dt.CodeType,
                    RBIClinetID = dt.RBIClinetID,
                    Emp_No = dt.Emp_No,
                    OldIncentive = dt.OldIncentive,
                    NewIncentive = dt.NewIncentive,
                    FinalIncentive = dt.FinalIncentive,
                    CreatedBy = StateHelper.userid,
                    CreatedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    Year = _year,
                    Month = _month
                });

                counter++;
                if (counter == 1000)
                {
                    string query = @"
                    INSERT INTO lcs_hr.hr_RBI_Incentive_Detail
                    (Station_Id, Cour_Id, cour_name, ShimpmentType, WeightSlab, cn_number, ShipmentTypeID, client_id,
                    ClientName, ClientStatus, RBIExclude, ShipmentCategory,Total_Amount, Total_Weight, RateID, OldRateID,
                    ClientAcntOpen, CodeType, RbiClinetID, Emp_No, OldIncentive, NewIncentive, FinalIncentive, Create_By, Created_Date, Year, Month)
                    VALUES
                    (@stationId, @courierId, @courierName, @ShimpmentType, @WeightSlab, @CnNumber, @ShipmentTypeID,@Client_ID, 
                    @ClientName, @ClientStatus, @RBIExclude, @ShipmentCategory, @TotalAmt, @TotalWeight, @RateID, @OldRateID,
                    @ClientAcntOpen, @CodeType, @RbiClinetID, @Emp_No, @OldIncentive, @NewIncentive, @FinalIncentive,
                    @CreateBy, @CreatedDate, @year, @month);";

                    await con.ExecuteAsync(query, chunkedData.Select(x => new
                    {
                        stationId = x.Station_Id,
                        courierId = x.Cour_Id,
                        courierName = x.cour_name,
                        ShimpmentType = x.ShipmentType,
                        WeightSlab = x.WeightSlab,
                        CnNumber = x.cn_number,
                        ShipmentTypeID = x.shipment_type_id,
                        Client_ID = x.client_id,
                        ClientName = x.ClientName,
                        ClientStatus = x.ClientStatus,
                        RBIExclude = x.RBIExclude,
                        ShipmentCategory = x.ShipmentCategory,
                        TotalAmt = x.Total_Amount,
                        TotalWeight = x.Total_Weight,
                        RateID = x.RateID,
                        OldRateID = x.OldRateID,
                        ClientAcntOpen = x.ClientAcntOpen,
                        CodeType = x.CodeType,
                        RbiClinetID = x.RBIClinetID,
                        Emp_No = x.Emp_No,
                        OldIncentive = x.OldIncentive,
                        NewIncentive = x.NewIncentive,
                        FinalIncentive = x.FinalIncentive,
                        CreateBy = StateHelper.userid,
                        CreatedDate = x.CreatedDate,
                        year = x.Year,
                        month = x.Month
                    }), transaction: Inserttrans, commandTimeout: int.MaxValue);

                    counter = 0;
                    chunkedData.Clear();
                    Inserttrans.Commit();
                    Inserttrans = await con.BeginTransactionAsync();
                }
            }

            // Insert remaining data
            if (counter > 0)
            {
                string query = @"
                INSERT INTO lcs_hr.hr_RBI_Incentive_Detail
                (Station_Id, Cour_Id, cour_name, ShimpmentType, WeightSlab, cn_number, ShipmentTypeID, client_id, 
                ClientName, ClientStatus, RBIExclude, ShipmentCategory,Total_Amount, Total_Weight, RateID, OldRateID,
                ClientAcntOpen, CodeType, RbiClinetID, Emp_No, OldIncentive, NewIncentive, FinalIncentive, Create_By, Created_Date, Year, Month)
                VALUES
                (@stationId, @courierId, @courierName, @ShimpmentType, @WeightSlab, @CnNumber, @ShipmentTypeID, @Client_ID,
                @ClientName, @ClientStatus, @RBIExclude, @ShipmentCategory,@TotalAmt, @TotalWeight, @RateID, @OldRateID,
                @ClientAcntOpen, @CodeType, @RbiClinetID, @Emp_No, @OldIncentive, @NewIncentive, @FinalIncentive, 
                @CreateBy, @CreateDate, @year, @month);";

                await con.ExecuteAsync(query, chunkedData.Select(x => new
                {
                    stationId = x.Station_Id,
                    courierId = x.Cour_Id,
                    courierName = x.cour_name,
                    ShimpmentType = x.ShipmentType,
                    WeightSlab = x.WeightSlab,
                    CnNumber = x.cn_number,
                    ShipmentTypeID = x.shipment_type_id,
                    Client_ID = x.client_id,
                    ClientName = x.ClientName,
                    ClientStatus = x.ClientStatus,
                    RBIExclude = x.RBIExclude,
                    ShipmentCategory = x.ShipmentCategory,
                    TotalAmt = x.Total_Amount,
                    TotalWeight = x.Total_Weight,
                    RateID = x.RateID,
                    OldRateID = x.OldRateID,
                    ClientAcntOpen = x.ClientAcntOpen,
                    CodeType = x.CodeType,
                    RbiClinetID = x.RBIClinetID,
                    Emp_No = x.Emp_No,
                    OldIncentive = x.OldIncentive,
                    NewIncentive = x.NewIncentive,
                    FinalIncentive = x.FinalIncentive,
                    CreateBy = StateHelper.userid,
                    CreateDate = x.CreatedDate,
                    year = x.Year,
                    month = x.Month
                }), transaction: Inserttrans, commandTimeout: int.MaxValue);

                Inserttrans.Commit();
            }

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("153 Records");
            Inserttrans?.Rollback();
            throw;
        }
        finally
        {
            await con.CloseAsync();
        }
    }

    private async Task<bool> CalculateCommissionOLE_Leopards()
    {
        /*Calculate And Save Commission 1,5 RateID*/
        var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
        await con.OpenAsync();

        List<TotalWeightLocationWise> LeopardsTotalWeightRateWise = new List<TotalWeightLocationWise>();

        var rs = con.QueryAsync<TotalWeightLocationWise>(@"SELECT 
                 el.LocationId AS GlLocationId
                 ,l.LocationName
                 ,lm.BStationId
                 ,a.StationId
                 ,a.CourierId
                 ,a.`Courier_Name`
                 ,r.`Emp_No`
                 ,a.`RateID`
                 ,SUM(a.`No_Of_Shipment`) AS No_Of_Shipment
                 ,SUM(a.`No_Of_Pieces`) AS No_Of_Pieces
                 ,SUM(a.`Total_Weight`) AS Total_Weight
                  FROM lcs_hr.hr_olecommission a
                  INNER JOIN hr_locationmapping lm ON a.StationId=lm.BStationId
                  INNER JOIN lcs_hr.hr_employeeroutecode r ON r.LocationId=lm.GlLocationId AND a.CourierId=r.RouteCode AND r.ToDate IS NULL 
                  INNER JOIN lcs_hr.hr_employeepersonaldetail e ON r.Emp_No=e.EMP_NO
                  INNER JOIN lcs_hr.hr_employeelocationdetails el ON e.EMP_NO=el.Emp_No AND el.ToDate IS NULL
                  INNER JOIN lcs_setup.locations l ON l.LocationID=el.LocationId
                  WHERE  a.`ComMonth`=@month AND a.`ComYear`= @year  AND ifnull(r.CodeType,0) NOT IN (3,10,11)
                AND e.`EMP_NO`= @emp
                AND RateID = 5
                 GROUP BY a.StationId,a.CourierId,a.`RateID` 
                 ORDER BY RateID;", new { @year = _year, @month = _month, @emp = txtEmployeeCode.Text }, commandTimeout: int.MaxValue).Result;
        LeopardsTotalWeightRateWise.AddRange(rs);

        rs = con.QueryAsync<TotalWeightLocationWise>(@"SELECT 
                        e.`LocationId` AS `GlLocationId`,
                        f.`LocationName` AS `LocationName`,
                        a.`StationId` AS `StationId`,
                        c.`RouteCode` AS `CourierId`,
                        a.`Courier_Name` AS `Courier_Name`,
                        d.`EMP_NO` AS `Emp_No`,
                        a.`RateID` AS `RateID`,
                        SUM(a.`No_Of_Shipment`) AS No_Of_Shipment,
                        SUM(a.`No_Of_Pieces`) AS No_Of_Pieces,
                        SUM(a.`Total_Weight`) AS Total_Weight
                        FROM hr_olecommission a
                        INNER JOIN lcs_hr.hr_city b ON a.StationId=b.station_id
                        INNER JOIN lcs_hr.hr_employeeroutecode c ON c.`citycode`=b.`Code` AND a.`CourierId`=c.`RouteCode` AND c.`ToDate` IS NULL
                        INNER JOIN lcs_hr.`hr_employeepersonaldetail` d ON c.`Emp_No`=d.`EMP_NO`
                        INNER JOIN lcs_hr.`hr_employeelocationdetails` e ON d.`EMP_NO`=e.`Emp_No` AND e.`ToDate` IS NULL
                        INNER JOIN lcs_setup.`locations` f ON e.`LocationId`=f.`LocationID`
                        WHERE a.`ComMonth`= @month AND a.`ComYear`= @year AND ifnull(c.CodeType,0) NOT IN (3,10,11) 
AND d.`EMP_NO`= @emp
AND a.`RateID` = 1
                        GROUP BY a.StationId,a.CourierId,a.`RateID`;", new { @year = _year, @month = _month, @emp = txtEmployeeCode.Text }, commandTimeout: int.MaxValue).Result;
        LeopardsTotalWeightRateWise.AddRange(rs);


        await con.CloseAsync();
        if (LeopardsTotalWeightRateWise.ToList().Count > 0)
        {
            List<OLECommission> dtList = new List<OLECommission>();
            foreach (var item in LeopardsTotalWeightRateWise.ToList())
            {
                var rateObj = dt_ratesPolicy.AsEnumerable().FirstOrDefault(x => x.Field<int>("RateID") == item.RateID);
                if (rateObj != null)
                {
                    OLECommission objPerKG = new OLECommission();
                    int glLocID = item.GlLocationId;
                    int rateID = item.RateID;
                    string courierID = item.CourierID;
                    var totalweight = item.Total_Weight;
                    var rate = rateObj.Field<decimal>("Rate");
                    var finalAmt = totalweight * rate;
                    objPerKG.GlLocationId = glLocID;
                    objPerKG.RateID = rateID;
                    objPerKG.oleCommission = finalAmt;
                    objPerKG.CourierID = item.CourierID;

                    dtList.Add(objPerKG);
                }
            }

            bool result = await SaveOLECommissionAfterProcess(dtList, "1,5", true);
            return result;
        }
        else
        {
            return false;
        }






    }
    private async Task<bool> CalculateCommissionExpressBookingCreditINTL()
    {

        var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
        await con.OpenAsync();

        var LeopardsTotalShipments = con.QueryAsync<TotalWeightLocationWise>(@"SELECT 
                        e.`LocationId` AS `GlLocationId`,
                        f.`LocationName` AS `LocationName`,
                        a.`StationId` AS `StationId`,
                        c.`RouteCode` AS `CourierId`,
                        a.`Courier_Name` AS `Courier_Name`,
                        d.`EMP_NO` AS `Emp_No`,
                        a.`RateID` AS `RateID`,
                        SUM(a.`No_Of_Shipment`) AS No_Of_Shipment,
                        SUM(a.`No_Of_Pieces`) AS No_Of_Pieces,
                        SUM(a.`Total_Weight`) AS Total_Weight
                        FROM hr_olecommission a
                        INNER JOIN lcs_hr.hr_city b ON a.StationId=b.station_id
                        INNER JOIN lcs_hr.hr_employeeroutecode c ON c.`citycode`=b.`Code` AND a.`CourierId`=c.`RouteCode` AND c.`ToDate` IS NULL
                        INNER JOIN lcs_hr.`hr_employeepersonaldetail` d ON c.`Emp_No`=d.`EMP_NO`
                        INNER JOIN lcs_hr.`hr_employeelocationdetails` e ON d.`EMP_NO`=e.`Emp_No` AND e.`ToDate` IS NULL
                        INNER JOIN lcs_setup.`locations` f ON e.`LocationId`=f.`LocationID`
                        WHERE a.`ComMonth`= @month AND a.`ComYear`= @year AND ifnull(c.CodeType,0) Not IN (3,10,11) 
AND d.`EMP_NO` = @empNO
AND a.`RateID` IN (8)
                        GROUP BY a.StationId,a.CourierId,a.`RateID`;", new { @year = _year, @month = _month, @empNO = txtEmployeeCode.Text }, commandTimeout: int.MaxValue).Result;

        await con.CloseAsync();
        if (LeopardsTotalShipments.ToList().Count > 0)
        {
            List<OLECommission> dtList = new List<OLECommission>();
            foreach (var item in LeopardsTotalShipments.ToList())
            {
                var rateObj = dt_ratesPolicy.AsEnumerable().FirstOrDefault(x => x.Field<int>("RateID") == item.RateID);
                if (rateObj != null)
                {
                    OLECommission objPerKG = new OLECommission();
                    int glLocID = item.GlLocationId;
                    int rateID = item.RateID;
                    string courierID = item.CourierID;
                    var totalShipments = item.No_Of_Shipment;
                    var rate = rateObj.Field<decimal>("Rate");
                    var finalAmt = totalShipments * rate;
                    objPerKG.GlLocationId = glLocID;
                    objPerKG.RateID = rateID;
                    objPerKG.oleCommission = finalAmt;
                    objPerKG.CourierID = item.CourierID;

                    dtList.Add(objPerKG);
                }
            }

            bool result = await SaveOLECommissionAfterProcess(dtList, "8", true);
            return result;
        }
        else
        {
            return false;
        }






    }
    private async Task<bool> CalculateCommissionExpressBookingCreditProject()
    {

        var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
        await con.OpenAsync();

        var LeopardsTotalShipmentsProject = con.QueryAsync<TotalWeightLocationWise>(@"SELECT 
                        e.`LocationId` AS `GlLocationId`,
                        f.`LocationName` AS `LocationName`,
                        a.`StationId` AS `StationId`,
                        c.`RouteCode` AS `CourierId`,
                        a.`Courier_Name` AS `Courier_Name`,
                        d.`EMP_NO` AS `Emp_No`,
                        a.`RateID` AS `RateID`,
                        SUM(a.`No_Of_Shipment`) AS No_Of_Shipment,
                        SUM(a.`No_Of_Pieces`) AS No_Of_Pieces,
                        SUM(a.`Total_Weight`) AS Total_Weight
                        FROM hr_olecommission a
                        INNER JOIN lcs_hr.hr_city b ON a.StationId=b.station_id
                        INNER JOIN lcs_hr.hr_employeeroutecode c ON c.`citycode`=b.`Code` AND a.`CourierId`=c.`RouteCode` AND c.`ToDate` IS NULL
                        INNER JOIN lcs_hr.`hr_employeepersonaldetail` d ON c.`Emp_No`=d.`EMP_NO`
                        INNER JOIN lcs_hr.`hr_employeelocationdetails` e ON d.`EMP_NO`=e.`Emp_No` AND e.`ToDate` IS NULL
                        INNER JOIN lcs_setup.`locations` f ON e.`LocationId`=f.`LocationID`
                        WHERE a.`ComMonth`= @month AND a.`ComYear`= @year AND ifnull(c.CodeType,0) IN (9) 
                       AND d.`EMP_NO` = @emp
                         AND a.`RateID` IN(6,7,8)
                        GROUP BY a.StationId,a.CourierId,a.`RateID`;", new { @year = _year, @month = _month, @emp = txtEmployeeCode.Text }, commandTimeout: int.MaxValue).Result;

        await con.CloseAsync();
        List<string> cour_ids = new List<string>();
        if (LeopardsTotalShipmentsProject.ToList().Count > 0)
        {
            List<OLECommission> dtList = new List<OLECommission>();
            foreach (var item in LeopardsTotalShipmentsProject.ToList())
            {
                OLECommission objPerKG = new OLECommission();
                int glLocID = item.GlLocationId;
                int rateID = item.RateID;
                string courierID = item.CourierID;
                var totalShipments = item.No_Of_Shipment;
                var rate = rateID == 6 ? Convert.ToDecimal(0.5) : rateID == 7 ? Convert.ToDecimal(0.25) : rateID == 8 ? 50 : 0;
                // var rate = rateID == 6 ? 0 : rateID == 7 ? 0 : rateID == 8 ? 50 : 0;
                var finalAmt = totalShipments * rate;
                objPerKG.GlLocationId = glLocID;
                objPerKG.RateID = rateID;
                objPerKG.oleCommission = finalAmt;
                objPerKG.CourierID = item.CourierID;
                cour_ids.Add(item.CourierID);

                dtList.Add(objPerKG);
            }


            await con.ExecuteAsync(" DELETE FROM `hr_olecommissionprocess` WHERE `Year` = " + _year + " AND `Month` =" + _month + " AND GlLocationId IN (" + locationIDs.TrimEnd(',') + ")  AND CourierID  IN (" + routeIds + ")  AND FIND_IN_SET( `RateId`,'6,7,8,75,76,77');");
            bool result = await SaveOLECommissionAfterProcess(dtList, "6,7,8", false);
            return result;
        }
        else
        {
            return false;
        }






    }
    private async Task<bool> CalculateCommissionDeliveryCredit()
    {
        /*Calculate And Save Commission 2,3,4 RateID*/
        var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
        await con.OpenAsync();

        var LeopardsTotalShipments = con.QueryAsync<TotalWeightLocationWise>(@"SELECT 
el.LocationId AS GlLocationId
,l.LocationName
,lm.BStationId
,a.StationId
,a.CourierId
,a.`Courier_Name`
,r.`Emp_No`
,a.`RateID`
,SUM(a.`No_Of_Shipment`) AS No_Of_Shipment
,SUM(a.`No_Of_Pieces`) AS No_Of_Pieces
,SUM(a.`Total_Weight`) AS Total_Weight
 FROM lcs_hr.hr_olecommission a
 INNER JOIN hr_locationmapping lm ON a.StationId=lm.BStationId
 INNER JOIN lcs_hr.hr_employeeroutecode r ON r.LocationId=lm.GlLocationId AND a.CourierId=r.RouteCode AND r.ToDate IS NULL
 INNER JOIN lcs_hr.hr_employeepersonaldetail e ON r.Emp_No=e.EMP_NO
 INNER JOIN lcs_hr.hr_employeelocationdetails el ON e.EMP_NO=el.Emp_No AND el.ToDate IS NULL
 INNER JOIN lcs_setup.locations l ON l.LocationID=el.LocationId
 WHERE  a.`ComMonth`=@month AND a.`ComYear`= @year  AND IFNULL(r.CodeType,0) NOT IN (3,10,11)
AND r.`Emp_No` = @emp  AND RateID IN (11,12) 
GROUP BY a.StationId,a.CourierId,a.`RateID` 
ORDER BY RateID;
;", new { @year = _year, @month = _month, @emp = txtEmployeeCode.Text }, commandTimeout: int.MaxValue).Result;

        await con.CloseAsync();
        if (LeopardsTotalShipments.ToList().Count > 0)
        {
            List<OLECommission> dtList = new List<OLECommission>();
            foreach (var item in LeopardsTotalShipments.ToList())
            {
                var rateObj = dt_ratesPolicy.AsEnumerable().FirstOrDefault(x => x.Field<int>("RateID") == item.RateID);
                if (rateObj != null)
                {
                    OLECommission objPerKG = new OLECommission();
                    int glLocID = item.GlLocationId;
                    int rateID = item.RateID;
                    string courierID = item.CourierID;
                    var totalShipments = item.No_Of_Shipment;
                    var rate = rateObj.Field<decimal>("Rate");
                    var finalAmt = totalShipments * rate;
                    objPerKG.GlLocationId = glLocID;
                    objPerKG.RateID = rateID;
                    objPerKG.oleCommission = finalAmt;
                    objPerKG.CourierID = item.CourierID;

                    dtList.Add(objPerKG);
                }
            }

            bool result = await SaveOLECommissionAfterProcess(dtList, "11,12", true);
            return result;
        }
        else
        {
            return false;
        }






    }
    private async Task<bool> CalculateCommissionRBICredit()
    {

        var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
        await con.OpenAsync();


        var query = @"SELECT 
e.`LocationId` AS `GlLocationId`,
a.`Cour_Id` AS `CourierId`,
a.`RateID` AS `RateID`,
CASE WHEN c.RBIExclude=b'1' OR c.CodeType IN (4,10,11) THEN
SUM(a.OldIncentive)
ELSE
 SUM(a.FinalIncentive) 
END AS oleCommission
FROM hr_rbi_incentive_detail a
INNER JOIN lcs_hr.hr_city b ON a.Station_id=b.station_id
INNER JOIN lcs_hr.hr_employeeroutecode c ON c.`citycode`=b.`Code` AND a.`Cour_Id`=c.`RouteCode` AND c.`ToDate` IS NULL
INNER JOIN lcs_hr.`hr_employeepersonaldetail` d ON c.`Emp_No`=d.`EMP_NO`
INNER JOIN lcs_hr.`hr_employeelocationdetails` e ON d.`EMP_NO`=e.`Emp_No` AND e.`ToDate` IS NULL
INNER JOIN lcs_setup.`locations` f ON e.`LocationId`=f.`LocationID`
                        WHERE a.`Month`= @month AND a.`Year`= @year AND ifnull(c.CodeType,0) Not IN (3,10,11) 
AND d.`EMP_NO` = @empNO
AND a.`RateID` IN (84,85,86,87,88,89,90,91,92,93,94,95)
GROUP BY a.Station_id,a.Cour_Id,a.`RateID`;";
        var objRbiIncetive = await con.QueryAsync<OLECommission>(query, new { @year = _year, @month = _month, @empNO = txtEmployeeCode.Text }, commandTimeout: int.MaxValue);


        await con.CloseAsync();
        if (objRbiIncetive.ToList().Count > 0)
        {
            bool result = await SaveOLECommissionAfterProcess(objRbiIncetive.ToList(), "84,85,86,87,88,89,90,91,92,93,94,95", true);
            return result;
        }
        else
        {
            return false;
        }


    }
    public async Task<bool> SaveOLECommissionAfterProcess(List<OLECommission> objOleComm, string rateID, bool delete)
    {
        var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionstring"].ConnectionString);
        await con.OpenAsync();
        var trans = await con.BeginTransactionAsync();
        //string query = @"delete from hr_cash_consignments where Station_id=@citycode";
        //DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", _month), new MySqlParameter("@year", _year), new MySqlParameter("@citycode", stationid.Trim()));


        try
        {

            if (delete)
            {
                await con.ExecuteAsync(" DELETE FROM `hr_olecommissionprocess` WHERE `Year` = " + _year + " AND `Month` =" + _month + " AND GlLocationId IN (" + locationIDs.TrimEnd(',') + ")  AND CourierId IN (" + routeIds + ")  AND FIND_IN_SET( `RateId`,'" + rateID + "');", transaction: trans);
            }

            string query = string.Empty;

            query = string.Format(@"
  INSERT INTO `lcs_hr`.`hr_olecommissionprocess` VALUES(@year, @month, @glLOCID,@courierId,@ratedID,@TotalAmt, @createdBy ,@createdDate)"
);
            await con.ExecuteAsync(query, objOleComm.Select(x => new
            {
                @year = _year,
                @month = _month,
                @glLOCID = x.GlLocationId,
                @courierId = x.CourierID,
                @ratedID = x.RateID,
                @TotalAmt = x.oleCommission,
                @createdBy = StateHelper.userid,
                @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),


            }), transaction: trans);



            trans.Commit();
            await con.CloseAsync();

            return true;

        }
        catch (Exception ex)
        {
            trans.Rollback();
            con.CloseAsync().Wait();
            throw ex;
        }

        //return  true;
    }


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

// Old Model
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

//    public decimal CEB_Upto_2KG { get; set; }
//    public decimal CEB_Above_2KG { get; set; }
//    public decimal ECON_Credit_Booking { get; set; }
//    public decimal OLE_CORP_Booking { get; set; }


//    public decimal OLE_Credit_Booking { get; set; }
//    public decimal OLE_Delivery { get; set; }

//    public decimal CASH_EXP_BKG_UpTo_2Kg { get; set; }
//    public decimal CASH_EXP_BKG_Above_2Kg { get; set; }
//    public decimal CASH_Leop_BOX_Above_2Kg { get; set; }
//    public decimal CASH_Economy_Booking { get; set; }
//    public decimal CASH_OLE_Booking { get; set; }


//    public decimal Adjustment { get; set; }
//    public int CommissionId { get; set; }

//    public decimal RetailDeduction { get; set; }

//    public decimal  Insurance_Com { get; set; }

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

public class TotalWeightLocationWise
{
    public int GlLocationId { get; set; }
    public string LocationName { get; set; }
    public decimal Total_Weight { get; set; }
    public int No_Of_Shipment { get; set; }
    public int No_Of_Pieces { get; set; }
    public int RateID { get; set; }
    public string CourierID { get; set; }
}

public class OLECommissionList
{
    public string Station_id { get; set; }
    public string cour_id { get; set; }
    public string cour_name { get; set; }
    public int No_Of_Shipment { get; set; }
    public int No_Of_Pieces { get; set; }
    public decimal Total_Weight { get; set; }
    public int RateID { get; set; }
    public int ComYear { get; set; }
    public int ComMonth { get; set; }

}

public class DeliveryCommission
{
    public int BillingShipmentTypeId { get; set; }
    public string CN_NUMBER { get; set; }
    public string BillingCN { get; set; }
    public string BookIssueCn { get; set; }
    public string Status { get; set; }
    public DateTime DeliveryDate { get; set; }
    public string CourId { get; set; }
    public string CourName { get; set; }
    public int Pieces { get; set; }
    public decimal Weight { get; set; }
    public decimal Billing_Weight { get; set; }
    public string IssueBookType { get; set; }
    public string ClientId { get; set; }
    public string ClientName { get; set; }
    public decimal BillingAmount { get; set; }
    public string BillingOrigin { get; set; }
    public string BillingDestination { get; set; }
    public string BookTypeOriginCity { get; set; }
    public string BookTypeDestCity { get; set; }
    public string ArrivalOrgCity { get; set; }
    public string ArrivalDestCity { get; set; }
    public int RateId { get; set; }
}
public class Rbi_Incentive_Detail
{
    public string Station_Id { get; set; }
    public string Cour_Id { get; set; }
    public string cour_name { get; set; }
    public string ShipmentType { get; set; }
    public string WeightSlab { get; set; }
    public string cn_number { get; set; }
    public int shipment_type_id { get; set; }
    public string client_id { get; set; }
    public decimal Total_Amount { get; set; }
    public decimal Total_Weight { get; set; }
    public int RateID { get; set; }
    public decimal OldIncentive { get; set; }
    public decimal NewIncentive { get; set; }
    public decimal FinalIncentive { get; set; }


    public string ClientAcntOpen { get; set; }
    public int CodeType { get; set; }
    public int? RBIClinetID { get; set; }
    public string Emp_No { get; set; }

    public string ClientName { get; set; }
    public string ClientStatus { get; set; }
    public string RBIExclude { get; set; }
    public string ShipmentCategory { get; set; }
    public int? OldRateID { get; set; }

}


public class CashConsimentsModel
{
    public string cn_number { get; set; }
    public string Station_id { get; set; }
    public DateTime billing_date { get; set; }
    public int no_of_peices { get; set; }
    public decimal weight { get; set; }
    //public decimal rate  { get; set; }
    public decimal Net_Amt { get; set; }
    //public decimal dec_value { get; set; }
    //public string Insurance_Rate { get; set; }
    //public decimal Insurance_Premium_Amt { get; set; }
    public decimal amount { get; set; }
    public decimal Insurance_Comm { get; set; }
    //public int shipment_id  { get; set; }
    public string Shipment { get; set; }
    // public string dest_City_id  { get; set; }
    public string Overnight_Zone { get; set; }
    public string Overland_Zone { get; set; }
    public string cour_id { get; set; }
    public DateTime CreatedDate { get; set; }

    public string Billing_Type { get; set; }
    public string Station { get; set; }
    public decimal Weight_KG { get; set; }
    public string Weight_Type { get; set; }
    public string Weight_Bucket { get; set; }

    public int Shipment_id { get; set; }
    public string shipment_type { get; set; }

    public int dest_City_id { get; set; }
    public string Destination { get; set; }
    public string Dest_P { get; set; }

    public int vendor_id { get; set; }
    public string vendor_name { get; set; }

    public string Leopard_id { get; set; }
    public string Leopard_Name { get; set; }
    public int express_id { get; set; }
    public string express_name { get; set; }
    public string remarks { get; set; }
    public DateTime? activity_date { get; set; }
    public decimal? rate { get; set; }
    public decimal dec_value { get; set; }
    public string Insurance_Rate { get; set; }
    public decimal Insurance_Premium_Amt { get; set; }
    public decimal Gross_Amount { get; set; }
    public string status { get; set; }
    public string Criteria { get; set; }
    public string Commission_Rate { get; set; }
    public decimal BaseCommission { get; set; }
    public string MTDWeight_Bucket { get; set; }
    public int MTDCommission { get; set; }
    public decimal InsuranceCommission { get; set; }
    public int VASCommission_Rate { get; set; }
    public int VASAmount { get; set; }
    public int VASShipment { get; set; }
    public int VASCommission { get; set; }

    public string client_id { get; set; }

    public string company_id { get; set; }
    public decimal TotalCommission { get; set; }
    public decimal mtd_Amount { get; set; }

}


public class Rbi_Incentive_Detail_Chuncked
{
    public string Station_Id { get; set; }
    public string Cour_Id { get; set; }
    public string cour_name { get; set; }
    public string ShipmentType { get; set; }
    public string WeightSlab { get; set; }
    public string cn_number { get; set; }
    public int shipment_type_id { get; set; }
    public string client_id { get; set; }
    public decimal Total_Amount { get; set; }
    public decimal Total_Weight { get; set; }
    public int RateID { get; set; }
    public decimal OldIncentive { get; set; }
    public decimal NewIncentive { get; set; }
    public decimal FinalIncentive { get; set; }
    public string CreatedBy { get; set; }
    public string CreatedDate { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }

    public string ClientAcntOpen { get; set; }
    public int CodeType { get; set; }
    public int? RBIClinetID { get; set; }
    public string Emp_No { get; set; }

    public string ClientName { get; set; }
    public string ClientStatus { get; set; }
    public string RBIExclude { get; set; }
    public string ShipmentCategory { get; set; }
    public int? OldRateID { get; set; }



}
